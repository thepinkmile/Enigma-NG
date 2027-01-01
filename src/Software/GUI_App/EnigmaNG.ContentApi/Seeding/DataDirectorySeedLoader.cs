using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ThePinkMile.Enigmatic.ContentApi.Entities;

namespace ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Stub-quality seed importer: parses the src\Data\ per-entity Markdown corpus
/// (profiles/, timeline/, configurations/, topics/) into content entities.
/// Tolerant of unknown fields; reports skipped files rather than failing the
/// import (TASK_LOG\ADR_CONTENT_API.md §5). Later waves raise fidelity.
/// </summary>
public sealed partial class DataDirectorySeedLoader(ILogger<DataDirectorySeedLoader> logger)
{
    /// <summary>Result summary of one import run.</summary>
    public sealed record ImportReport(
        int Profiles,
        int Locations,
        int TimelineEvents,
        int Configurations,
        int Topics,
        int ContentReferences,
        int ContentLinks,
        int ContentImages,
        IReadOnlyList<string> Skipped);

    /// <summary>Imports (upserts) every recognized document under dataDirectory.</summary>
    public async Task<ImportReport> ImportAsync(ContentApiDbContext db, string dataDirectory, CancellationToken ct = default)
    {
        if (!Directory.Exists(dataDirectory))
        {
            throw new DirectoryNotFoundException($"Seed directory not found: {dataDirectory}");
        }

        var now = DateTime.UtcNow;
        var skipped = new List<string>();

        var profiles = await ImportProfilesAsync(db, Path.Combine(dataDirectory, "profiles"), now, skipped, ct);
        var timeline = await ImportTimelineAsync(db, Path.Combine(dataDirectory, "timeline"), now, skipped, ct);
        var configurations = await ImportConfigurationsAsync(db, Path.Combine(dataDirectory, "configurations"), now, skipped, ct);
        var topics = await ImportTopicsAsync(db, Path.Combine(dataDirectory, "topics"), now, skipped, ct);
        var configurationReferences = await ImportConfigurationReferencesAsync(db, dataDirectory, now, ct);
        var locations = await UpsertLocationsFromCorpusAsync(db, dataDirectory, now, ct);
        var contentImages = await ImportContentImagesAsync(db, dataDirectory, now, ct);

        // Persist the entity rows before building links: the link builder resolves
        // target entity kinds against the stored catalog.
        await db.SaveChangesAsync(ct);
        var contentLinks = await BuildRelatedLinksAsync(db, now, ct);

        await db.SaveChangesAsync(ct);
        var report = new ImportReport(
            profiles, locations, timeline, configurations, topics,
            await db.ContentReferences.CountAsync(ct), contentLinks, contentImages, skipped);
        logger.LogInformation(
            "Seed import complete: {Profiles} profiles, {Locations} locations, {Timeline} timeline events, {Configs} configurations, {Topics} topics, {References} references, {Links} links, {Images} images, {Skipped} skipped.",
            report.Profiles, report.Locations, report.TimelineEvents, report.Configurations, report.Topics, report.ContentReferences, report.ContentLinks, report.ContentImages, report.Skipped.Count);
        return report;
    }

    /// <summary>
    /// Imports image provenance metadata (attribution/licence) from
    /// src\Data\images\manifest.md — the authoritative licence-tracking document
    /// (owner decision 2026-12-31: metadata about ALL images linked to the image).
    /// Only the five-column <c>| Filename | Subject | Licence | Attribution |
    /// Commons Source |</c> tables are harvested (the manifest's prose and
    /// "no portrait available" tables are skipped). Rows are keyed by filename and
    /// pruned when the manifest drops them, so the store mirrors the file.
    /// </summary>
    private async Task<int> ImportContentImagesAsync(ContentApiDbContext db, string dataDirectory, DateTime now, CancellationToken ct)
    {
        var file = Path.Combine(dataDirectory, "images", "manifest.md");
        if (!File.Exists(file))
        {
            return 0;
        }

        string doc;
        try
        {
            doc = await File.ReadAllTextAsync(file, ct);
        }
        catch (IOException e)
        {
            logger.LogWarning(e, "Seed skip (unreadable): {File}", file);
            return 0;
        }

        var images = ParseImageManifest(doc);
        var existing = await db.ContentImages.ToDictionaryAsync(i => i.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var (filename, image) in images)
        {
            if (!existing.TryGetValue(filename, out var row))
            {
                row = new ContentImage { Id = filename };
                db.ContentImages.Add(row);
                existing[filename] = row;
            }

            ApplyChanged(row, r =>
            {
                r.Subject = image.Subject;
                r.License = image.License;
                r.Attribution = image.Attribution;
                r.SourceUrl = image.SourceUrl;
                r.SourceFile = "images/manifest.md";
            }, now);
            count++;
        }

        // Prune images the manifest no longer lists.
        foreach (var row in existing.Values.Where(r => !images.ContainsKey(r.Id)))
        {
            db.ContentImages.Remove(row);
        }

        return count;
    }

    /// <summary>
    /// Parses the manifest's image tables into (filename → metadata). A table is a
    /// run of <c>|</c>-delimited lines whose header's first cell is "Filename";
    /// the Commons source cell is a markdown link, from which the URL is extracted.
    /// </summary>
    private static Dictionary<string, ContentImage> ParseImageManifest(string doc)
    {
        var images = new Dictionary<string, ContentImage>(StringComparer.Ordinal);
        var inImageTable = false;
        foreach (var raw in doc.Split('\n'))
        {
            var line = raw.Trim();
            if (!line.StartsWith('|'))
            {
                inImageTable = false;
                continue;
            }

            var cells = line.Trim('|').Split('|');
            var first = cells.Length > 0 ? cells[0].Trim() : "";

            if (first.Equals("Filename", StringComparison.OrdinalIgnoreCase))
            {
                inImageTable = true;
                continue;
            }

            if (!inImageTable || first.Length == 0 || first.All(c => c is '-' or ' '))
            {
                continue; // separator row or outside an image table
            }

            // Data row: Filename | Subject | Licence | Attribution | Commons Source
            var filename = first;
            var subject = cells.Length > 1 ? cells[1].Trim() : "";
            var license = cells.Length > 2 ? cells[2].Trim() : "";
            var attribution = cells.Length > 3 ? cells[3].Trim() : "";
            var source = cells.Length > 4 ? cells[4].Trim() : "";

            images[filename] = new ContentImage
            {
                Id = filename,
                Subject = subject,
                License = license,
                Attribution = attribution,
                SourceUrl = ExtractMarkdownLinkUrl(source),
            };
        }

        return images;
    }

    private static string? ExtractMarkdownLinkUrl(string cell)
    {
        var match = MarkdownLinkPattern().Match(cell);
        if (match.Success)
        {
            return match.Groups[1].Value;
        }

        // The manifest writes "None"/"n/a" in cells with no Commons source; those
        // are absence markers, not URLs.
        var trimmed = cell.Trim();
        return trimmed.Length == 0 || trimmed.Equals("None", StringComparison.OrdinalIgnoreCase)
               || trimmed.Equals("N/A", StringComparison.OrdinalIgnoreCase)
            ? null
            : trimmed;
    }

    [GeneratedRegex(@"\[[^\]]*\]\(([^)]+)\)")]
    private static partial Regex MarkdownLinkPattern();

    /// <summary>
    /// Imports the History slice's machine-dossier citations from
    /// src\Data\history\references.json (owner citation policy — citations-for-all-
    /// content, DEC-111) into the unified ContentReference table with
    /// EntityType="configuration". Keys are ConfigurationCatalog definition ids;
    /// stale rows (removed machines or shrunk lists) are deleted so the store
    /// mirrors the file.
    /// </summary>
    private async Task<int> ImportConfigurationReferencesAsync(ContentApiDbContext db, string dataDirectory, DateTime now, CancellationToken ct)
    {
        var file = Path.Combine(dataDirectory, "history", "references.json");
        if (!File.Exists(file))
        {
            return 0;
        }

        ReferenceFile? parsed;
        try
        {
            parsed = JsonSerializer.Deserialize<ReferenceFile>(await File.ReadAllTextAsync(file, ct), JsonOptions);
        }
        catch (IOException e)
        {
            logger.LogWarning(e, "Seed skip (unreadable): {File}", file);
            return 0;
        }
        catch (JsonException e)
        {
            logger.LogWarning(e, "Seed skip (malformed references file): {File}", file);
            return 0;
        }

        var machines = parsed?.Machines
            ?? new Dictionary<string, List<ReferenceEntry>>(StringComparer.OrdinalIgnoreCase);
        var count = 0;
        foreach (var (definitionId, entries) in machines)
        {
            var references = entries
                .Select(e => new SourceEntry(e.Citation, e.Url, e.License, e.Note))
                .ToList();
            count += await UpsertReferencesAsync(
                db, "configuration", definitionId, references, "history/references.json", now, ct);
        }

        // Remove citation rows for machines that left the file entirely.
        var keepers = machines.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var stale = await db.ContentReferences
            .Where(r => r.EntityType == "configuration")
            .ToListAsync(ct);
        foreach (var row in stale.Where(r => !keepers.Contains(r.EntityId)))
        {
            db.ContentReferences.Remove(row);
        }

        return count;
    }

    /// <summary>
    /// Replaces the citation rows for one content entity: upserts by
    /// <c>{entityType}:{entityId}#{ordinal}</c>, bumps ContentVersion on real
    /// changes, and deletes rows whose ordinal the new list no longer reaches.
    /// </summary>
    private async Task<int> UpsertReferencesAsync(
        ContentApiDbContext db,
        string entityType,
        string entityId,
        IReadOnlyList<SourceEntry> entries,
        string sourceFile,
        DateTime now,
        CancellationToken ct)
    {
        var prefix = $"{entityType}:{entityId}#";
        var existing = (await db.ContentReferences.Where(r => r.Id.StartsWith(prefix)).ToListAsync(ct))
            .ToDictionary(r => r.Id, StringComparer.Ordinal);
        var touched = new HashSet<string>(StringComparer.Ordinal);
        var count = 0;

        var ordinal = 0;
        foreach (var entry in entries)
        {
            if (string.IsNullOrWhiteSpace(entry.Citation))
            {
                continue; // a citation without text carries no information
            }

            ordinal++;
            var id = $"{prefix}{ordinal}";
            touched.Add(id);
            if (!existing.TryGetValue(id, out var row))
            {
                row = new ContentReference { Id = id };
                db.ContentReferences.Add(row);
                existing[id] = row;
            }

            ApplyChanged(row, r =>
            {
                r.EntityType = entityType;
                r.EntityId = entityId;
                r.Ordinal = ordinal;
                r.Citation = entry.Citation.Trim();
                r.Url = NullIfEmpty(entry.Url);
                r.License = NullIfEmpty(entry.License);
                r.Note = NullIfEmpty(entry.Note);
                r.SourceFile = sourceFile;
            }, now);
            count++;
        }

        foreach (var row in existing.Values.Where(r => !touched.Contains(r.Id)))
        {
            db.ContentReferences.Remove(row);
        }

        return count;
    }

    /// <summary>
    /// Builds the cross-entity link graph (owner decision 2026-12-31: links between
    /// all entity types are required — DEC-111). First wave: the Related metadata
    /// CSV of profiles/timeline/topics, with target entity kinds resolved against
    /// the imported catalog so consumers never guess. Stale "related" links (targets
    /// or sources that left the corpus) are removed; links of other kinds are left
    /// untouched until their parsers land.
    /// </summary>
    private async Task<int> BuildRelatedLinksAsync(ContentApiDbContext db, DateTime now, CancellationToken ct)
    {
        var idsByType = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal)
        {
            ["profile"] = (await db.Profiles.Select(p => p.Id).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal),
            ["topic"] = (await db.Topics.Select(t => t.Id).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal),
            ["configuration"] = (await db.Configurations.Select(c => c.Id).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal),
            ["timeline"] = (await db.TimelineEvents.Select(t => t.Id).ToListAsync(ct)).ToHashSet(StringComparer.Ordinal),
        };

        var desired = new Dictionary<string, ContentLink>(StringComparer.Ordinal);

        void AddRelatedLinks(string sourceType, string sourceId, string relatedCsv, string sourceFile)
        {
            foreach (var rawTarget in relatedCsv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                foreach (var (targetType, ids) in idsByType)
                {
                    if (!ids.Contains(rawTarget))
                    {
                        continue;
                    }

                    var id = $"{sourceType}:{sourceId}-related-{targetType}:{rawTarget}";
                    desired.TryAdd(id, new ContentLink
                    {
                        Id = id,
                        SourceType = sourceType,
                        SourceId = sourceId,
                        Kind = "related",
                        TargetType = targetType,
                        TargetId = rawTarget,
                        SourceFile = sourceFile,
                    });
                    break;
                }
            }
        }

        foreach (var p in await db.Profiles.Where(p => p.RelatedIds != "").ToListAsync(ct))
        {
            AddRelatedLinks("profile", p.Id, p.RelatedIds, p.SourceFile);
        }

        foreach (var t in await db.Topics.Where(t => t.RelatedIds != "").ToListAsync(ct))
        {
            AddRelatedLinks("topic", t.Id, t.RelatedIds, t.SourceFile);
        }

        foreach (var e in await db.TimelineEvents.Where(t => t.RelatedIds != "").ToListAsync(ct))
        {
            AddRelatedLinks("timeline", e.Id, e.RelatedIds, e.SourceFile);
        }

        var existing = await db.ContentLinks.Where(l => l.Kind == "related").ToListAsync(ct);
        foreach (var link in existing.Where(l => !desired.ContainsKey(l.Id)))
        {
            db.ContentLinks.Remove(link);
        }

        foreach (var (id, link) in desired)
        {
            if (existing.Any(l => l.Id == id))
            {
                continue;
            }

            db.ContentLinks.Add(link);
        }

        return desired.Count;
    }

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? FirstMeta(Dictionary<string, string> meta, params string[] keys)
    {
        foreach (var key in keys)
        {
            if (meta.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }
        }

        return null;
    }

    /// <summary>
    /// Splits a When date span ("3 November 1874 – 14 May 1960") into birth/death
    /// text. Conservative on purpose: the separator must be space-padded, and both
    /// halves must carry a digit — single dates, era labels ("1930s") and fuzzy
    /// spans ("c. 9th century") yield nulls rather than guesses.
    /// </summary>
    private static (string? Birth, string? Death) SplitWhenSpan(string when)
    {
        foreach (var separator in new[] { " – ", " — ", " - ", " to " })
        {
            var index = when.IndexOf(separator, StringComparison.Ordinal);
            if (index <= 0)
            {
                continue;
            }

            var birth = when[..index].Trim();
            var death = when[(index + separator.Length)..].Trim();
            if (birth.Length is >= 4 and <= 60 && death.Length is >= 2 and <= 60 &&
                birth.Any(char.IsDigit) && death.Any(char.IsDigit))
            {
                return (birth, death);
            }
        }

        return (null, null);
    }

    /// <summary>One harvested citation (markdown Sources list or references.json entry).</summary>
    private sealed record SourceEntry(string Citation, string? Url, string? License, string? Note);

    private sealed class ReferenceFile
    {
        public Dictionary<string, List<ReferenceEntry>>? Machines { get; init; }
    }

    private sealed class ReferenceEntry
    {
        public string Citation { get; init; } = "";
        public string? Url { get; init; }
        public string? License { get; init; }
        public string? Note { get; init; }
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private async Task<int> ImportProfilesAsync(ContentApiDbContext db, string dir, DateTime now, List<string> skipped, CancellationToken ct)
    {
        var existing = await db.Profiles.ToDictionaryAsync(p => p.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var (id, doc) in EnumerateDocuments(dir, skipped))
        {
            var meta = ParseMetadata(doc);
            var (lat, lon) = ParseGps(meta.GetValueOrDefault("Where", ""));
            if (!existing.TryGetValue(id, out var profile))
            {
                profile = new Profile { Id = id };
                db.Profiles.Add(profile);
                existing[id] = profile;
            }

            ApplyChanged(profile, p =>
            {
                p.Name = meta.GetValueOrDefault("Who", id);
                p.Summary = meta.GetValueOrDefault("What", "");
                p.WhenText = meta.GetValueOrDefault("When", "");
                p.WhereText = meta.GetValueOrDefault("Where", "");
                p.Latitude = lat;
                p.Longitude = lon;
                // Lifecycle fields (owner decision 2026-12-31): typed columns fed by
                // the Born/Died/Achievements metadata rows where the corpus carries
                // them, falling back to the When date span ("3 November 1874 -
                // 14 May 1960"); birth/death PLACE links are ContentLink rows.
                var (whenBirth, whenDeath) = SplitWhenSpan(meta.GetValueOrDefault("When", ""));
                p.BirthDate = FirstMeta(meta, "Born", "Birth") ?? whenBirth;
                p.DeathDate = FirstMeta(meta, "Died", "Death") ?? whenDeath;
                p.Achievements = FirstMeta(meta, "Achievements", "Achieved");
                p.ImagePath = ExtractFirstImage(doc);
                p.BodyMarkdown = StripMetadataTable(doc);
                p.RelatedIds = RelatedToCsv(meta.GetValueOrDefault("Related", ""));
                p.SourceFile = $"profiles/{id}.md";
            }, now);
            count++;
        }

        return count;
    }

    private async Task<int> ImportTimelineAsync(ContentApiDbContext db, string dir, DateTime now, List<string> skipped, CancellationToken ct)
    {
        var existing = await db.TimelineEvents.ToDictionaryAsync(t => t.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var (id, doc) in EnumerateDocuments(dir, skipped))
        {
            var meta = ParseMetadata(doc);
            var (lat, lon) = ParseGps(meta.GetValueOrDefault("Where", ""));
            if (!existing.TryGetValue(id, out var row))
            {
                row = new TimelineEvent { Id = id };
                db.TimelineEvents.Add(row);
                existing[id] = row;
            }

            ApplyChanged(row, t =>
            {
                t.Title = ExtractTitle(doc, id);
                t.WhenText = meta.GetValueOrDefault("When", "");
                t.SortKey = ExtractSortKey(meta.GetValueOrDefault("When", ""));
                t.WhereText = meta.GetValueOrDefault("Where", "");
                t.Latitude = lat;
                t.Longitude = lon;
                t.BodyMarkdown = StripMetadataTable(doc);
                t.RelatedIds = RelatedToCsv(meta.GetValueOrDefault("Related", ""));
                t.SourceFile = $"timeline/{id}.md";
            }, now);
            count++;
        }

        return count;
    }

    private async Task<int> ImportConfigurationsAsync(ContentApiDbContext db, string dir, DateTime now, List<string> skipped, CancellationToken ct)
    {
        var existing = await db.Configurations.ToDictionaryAsync(c => c.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var (id, doc) in EnumerateDocuments(dir, skipped))
        {
            if (!existing.TryGetValue(id, out var row))
            {
                row = new MachineConfiguration { Id = id };
                db.Configurations.Add(row);
                existing[id] = row;
            }

            ApplyChanged(row, m =>
            {
                m.Name = ExtractTitle(doc, id);
                m.Description = ParseMetadata(doc).GetValueOrDefault("What", "");
                m.VariantId = KnownVariantId(id);
                m.BodyMarkdown = StripMetadataTable(doc);
                m.SourceFile = $"configurations/{id}.md";
            }, now);
            count++;
        }

        return count;
    }

    private async Task<int> ImportTopicsAsync(ContentApiDbContext db, string dir, DateTime now, List<string> skipped, CancellationToken ct)
    {
        var existing = await db.Topics.ToDictionaryAsync(t => t.Id, StringComparer.Ordinal);
        var count = 0;
        foreach (var (id, doc) in EnumerateDocuments(dir, skipped))
        {
            var meta = ParseMetadata(doc);
            if (!existing.TryGetValue(id, out var topic))
            {
                topic = new Topic { Id = id };
                db.Topics.Add(topic);
                existing[id] = topic;
            }

            ApplyChanged(topic, t =>
            {
                t.Title = ExtractTitle(doc, id);
                t.Summary = meta.GetValueOrDefault("What", "");
                t.WhenText = meta.GetValueOrDefault("When", "");
                t.WhereText = meta.GetValueOrDefault("Where", "");
                t.ImagePath = ExtractFirstImage(doc);
                t.BodyMarkdown = StripMetadataTable(doc);
                t.RelatedIds = RelatedToCsv(meta.GetValueOrDefault("Related", ""));
                t.SourceFile = $"topics/{id}.md";
            }, now);

            // Harvest structured citations from the "Sources"/"References" section into
            // the unified ContentReference table so the owner's citation policy survives
            // the generator's inline-link stripping (DEC-111).
            await UpsertReferencesAsync(
                db, "topic", id, HarvestReferences(doc), $"topics/{id}.md", now, ct);

            count++;
        }

        return count;
    }

    /// <summary>
    /// Upserts MachineLocation rows from GPS coordinates found in profile and
    /// timeline Where metadata, deduplicated by normalized place name
    /// (owner decision 2026-12-31: dedup + cross-entity links — DEC-111): many
    /// documents at Bletchley Park collapse into one location row, which the
    /// profile/timeline/birth-death ContentLink rows then point at. Locations
    /// are fully derived from the corpus, so rows the corpus no longer produces
    /// are removed.
    /// </summary>
    private async Task<int> UpsertLocationsFromCorpusAsync(ContentApiDbContext db, string dataDirectory, DateTime now, CancellationToken ct)
    {
        var desired = new Dictionary<string, (string Name, double Lat, double Lon, string Where, string SourceFile)>(StringComparer.Ordinal);
        foreach (var folder in new[] { "profiles", "timeline" })
        {
            var dir = Path.Combine(dataDirectory, folder);
            if (!Directory.Exists(dir))
            {
                continue;
            }

            foreach (var file in Directory.EnumerateFiles(dir, "*.md").OrderBy(f => f, StringComparer.Ordinal))
            {
                var id = Path.GetFileNameWithoutExtension(file);
                string doc;
                try
                {
                    doc = await File.ReadAllTextAsync(file, ct);
                }
                catch (IOException e)
                {
                    logger.LogWarning(e, "Seed skip (unreadable): {Folder}/{File}", folder, file);
                    continue;
                }

                var where = ParseMetadata(doc).GetValueOrDefault("Where", "");
                var (lat, lon) = ParseGps(where);
                if (lat is null || lon is null)
                {
                    continue;
                }

                var place = ExtractPlaceName(where);
                var locId = place is null ? null : Slugify(place);
                if (locId is null)
                {
                    continue; // bare coordinates without a named place are not a location row
                }

                // First document naming the place wins (deterministic: files are ordered).
                if (desired.ContainsKey(locId))
                {
                    continue;
                }

                desired[locId] = (place!, lat.Value, lon.Value, where, $"{folder}/{id}.md");
            }
        }

        var existing = await db.Locations.ToDictionaryAsync(l => l.Id, StringComparer.Ordinal);
        foreach (var (locId, entry) in desired)
        {
            if (!existing.TryGetValue(locId, out var loc))
            {
                loc = new MachineLocation { Id = locId };
                db.Locations.Add(loc);
                existing[locId] = loc;
            }

            ApplyChanged(loc, m =>
            {
                m.Name = entry.Name;
                m.Latitude = entry.Lat;
                m.Longitude = entry.Lon;
                m.Description = Truncate(entry.Where, 300);
                m.SourceFile = entry.SourceFile;
            }, now);
        }

        foreach (var row in existing.Values.Where(r => !desired.ContainsKey(r.Id)))
        {
            db.Locations.Remove(row);
        }

        return desired.Count;
    }

    /// <summary>
    /// Strips the GPS pair, parentheticals and punctuation from a Where string to
    /// leave the named place ("Bletchley Park (51.9981°N, 0.7411°W)" → "Bletchley Park").
    /// Returns null when no place name remains.
    /// </summary>
    private static string? ExtractPlaceName(string where)
    {
        var cleaned = GpsPattern().Replace(where, " ");
        cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"\([^)]*\)", " ");
        cleaned = System.Text.RegularExpressions.Regex.Replace(cleaned, @"[,;:.\s]+", " ").Trim(' ', ',', ';', ':', '.', '-', '(', ')');
        cleaned = Truncate(cleaned, 80).Trim();
        return cleaned.Length == 0 ? null : cleaned;
    }

    private static string? Slugify(string value)
    {
        var slug = new string(value.ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray());
        while (slug.Contains("--"))
        {
            slug = slug.Replace("--", "-");
        }

        slug = slug.Trim('-');
        return slug.Length == 0 ? null : slug;
    }

    /// <summary>Applies mutations, bumping ContentVersion/UpdatedUtc only on real changes.</summary>
    private static void ApplyChanged<T>(T row, Action<T> mutate, DateTime now)
        where T : ISeedable
    {
        var before = JsonSerializer.Serialize(row);
        mutate(row);
        if (!string.Equals(before, JsonSerializer.Serialize(row), StringComparison.Ordinal))
        {
            row.ContentVersion++;
            row.UpdatedUtc = now;
        }
    }

    private IEnumerable<(string Id, string Doc)> EnumerateDocuments(string dir, List<string> skipped)
    {
        if (!Directory.Exists(dir))
        {
            yield break;
        }

        foreach (var file in Directory.EnumerateFiles(dir, "*.md").OrderBy(f => f, StringComparer.Ordinal))
        {
            var id = Path.GetFileNameWithoutExtension(file);
            string doc;
            try
            {
                doc = File.ReadAllText(file);
            }
            catch (IOException e)
            {
                logger.LogWarning(e, "Seed skip (unreadable): {File}", file);
                skipped.Add(id);
                continue;
            }

            yield return (id, doc);
        }
    }

    /// <summary>Parses the "| Field | Value |" metadata table into a dictionary.</summary>
    private static Dictionary<string, string> ParseMetadata(string doc)
    {
        var meta = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in doc.Split('\n'))
        {
            var trimmed = line.Trim();
            if (!trimmed.StartsWith('|'))
            {
                continue;
            }

            var cells = trimmed.Trim('|').Split('|');
            if (cells.Length < 2)
            {
                continue;
            }

            var key = cells[0].Trim();
            if (key.Length == 0 || key.All(c => c is '-' or ' '))
            {
                continue; // separator row
            }

            meta[key] = cells[1].Trim();
        }

        return meta;
    }

    /// <summary>
    /// Parses the first "lat°[NS], lon°[EW]" pair in a Where string.
    /// Returns (null, null) when no coordinates are present.
    /// </summary>
    private static (double? Lat, double? Lon) ParseGps(string where)
    {
        var match = GpsPattern().Match(where);
        if (!match.Success)
        {
            return (null, null);
        }

        double lat, lon;
        try
        {
            lat = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
            lon = double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            return (null, null); // malformed coordinate text — tolerate and skip
        }
        catch (OverflowException)
        {
            return (null, null);
        }

        if (lat is < 0 or > 90 || lon is < 0 or > 180)
        {
            return (null, null); // not a real coordinate pair
        }

        if (match.Groups[2].Value.Contains('S', StringComparison.OrdinalIgnoreCase))
        {
            lat = -lat;
        }

        if (match.Groups[4].Value.Contains('W', StringComparison.OrdinalIgnoreCase))
        {
            lon = -lon;
        }

        return (lat, lon);
    }

    [GeneratedRegex(@"(\d+(?:\.\d+)?)\s*°?\s*([NS]),\s*(\d+(?:\.\d+)?)\s*°?\s*([EW])", RegexOptions.IgnoreCase)]
    private static partial Regex GpsPattern();

    private static string? ExtractFirstImage(string doc)
    {
        var match = ImagePattern().Match(doc);
        return match.Success ? match.Groups[1].Value : null;
    }

    [GeneratedRegex(@"!\[[^\]]*\]\(([^)]+)\)")]
    private static partial Regex ImagePattern();

    private static string ExtractTitle(string doc, string fallbackId)
    {
        foreach (var line in doc.Split('\n'))
        {
            if (line.StartsWith("# "))
            {
                return line[2..].Trim();
            }
        }

        return fallbackId;
    }

    /// <summary>
    /// Chronology sort key: signed ISO year parsed from the first year in the When
    /// text (negative for BC/BCE); null when no year is parseable.
    /// </summary>
    private static string? ExtractSortKey(string when)
    {
        var match = YearPattern().Match(when);
        if (!match.Success)
        {
            return null;
        }

        var year = int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        if (when.Contains("BC", StringComparison.OrdinalIgnoreCase) ||
            when.Contains("BCE", StringComparison.OrdinalIgnoreCase))
        {
            year = -year;
        }

        return year.ToString("D4", CultureInfo.InvariantCulture);
    }

    [GeneratedRegex(@"\b(\d{1,4})\b")]
    private static partial Regex YearPattern();

    /// <summary>Removes the metadata table from the document; the rest becomes the body.</summary>
    private static string StripMetadataTable(string doc)
    {
        var result = new List<string>();
        var inTable = false;
        foreach (var line in doc.Split('\n'))
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('|'))
            {
                inTable = true;
                continue;
            }

            if (inTable && string.IsNullOrWhiteSpace(trimmed))
            {
                inTable = false;
            }

            if (!inTable)
            {
                result.Add(line);
            }
        }

        return string.Join('\n', result).Trim();
    }

    /// <summary>Converts a Related markdown link list to CSV of target slugs.</summary>
    private static string RelatedToCsv(string related)
    {
        var ids = new List<string>();
        foreach (Match m in LinkPattern().Matches(related))
        {
            var target = Path.GetFileNameWithoutExtension(m.Groups[1].Value);
            if (target.Length > 0 && !ids.Contains(target, StringComparer.Ordinal))
            {
                ids.Add(target);
            }
        }

        return string.Join(',', ids);
    }

    [GeneratedRegex(@"\[[^\]]*\]\(([^)]+\.md)\)")]
    private static partial Regex LinkPattern();

    /// <summary>
    /// Harvests citation entries from a "Sources"/"References" heading section,
    /// one per list item (markdown lists carry no licence/note metadata — those
    /// stay null until the authoring format gains them).
    /// </summary>
    private static IReadOnlyList<SourceEntry> HarvestReferences(string doc)
    {
        var results = new List<SourceEntry>();
        var inSources = false;
        foreach (var raw in doc.Split('\n'))
        {
            var line = raw.Trim();
            if (line.StartsWith('#'))
            {
                inSources = line.Contains("Sources", StringComparison.OrdinalIgnoreCase)
                            || line.Contains("References", StringComparison.OrdinalIgnoreCase);
                continue;
            }

            if (!inSources || string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var entry = line.TrimStart('-', '*', ' ', '\t');
            if (entry.StartsWith('['))
            {
                var close = entry.IndexOf(']');
                if (close > 1)
                {
                    entry = entry[(close + 1)..].TrimStart(' ', '\t');
                }
            }

            while (entry.Length > 0 && char.IsDigit(entry[0]))
            {
                entry = entry[1..];
            }

            entry = entry.TrimStart('.', ' ', '\t').Trim();
            if (entry.Length == 0)
            {
                continue;
            }

            var urlMatch = UrlPattern().Match(entry);
            results.Add(new SourceEntry(Truncate(entry, 500), urlMatch.Success ? urlMatch.Value : null, null, null));
        }

        return results;
    }

    [GeneratedRegex(@"https?://[^\s)\]>]+")]
    private static partial Regex UrlPattern();

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

    /// <summary>
    /// Maps configuration dossier slugs to runnable ids in EnigmaNG.Models'
    /// ConfigurationCatalog when a direct correspondence exists (later waves
    /// extend the table).
    /// </summary>
    private static string? KnownVariantId(string slug) => slug switch
    {
        "enigma-i-wehrmacht" => "enigma-i-wehrmacht",
        "enigma-m3-naval" => "enigma-m3-naval",
        "enigma-m4-naval" => "enigma-m4-naval",
        "enigma-kd" => "enigma-kd",
        "enigma-k-swiss" => "enigma-k-swiss",
        "enigma-t-tirpitz" => "enigma-t-tirpitz",
        "enigma-zählwerk-a28" => "enigma-zaehlwerk-a28",
        "enigma-k-railway" => "enigma-k-railway",
        _ => null,
    };
}