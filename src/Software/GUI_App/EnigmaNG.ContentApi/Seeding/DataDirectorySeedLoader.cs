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
        var locations = await UpsertLocationsFromCorpusAsync(db, dataDirectory, now, ct);

        await db.SaveChangesAsync(ct);
        var report = new ImportReport(profiles, locations, timeline, configurations, topics, skipped);
        logger.LogInformation(
            "Seed import complete: {Profiles} profiles, {Locations} locations, {Timeline} timeline events, {Configs} configurations, {Topics} topics, {Skipped} skipped.",
            report.Profiles, report.Locations, report.TimelineEvents, report.Configurations, report.Topics, report.Skipped.Count);
        return report;
    }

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
        var existing = await db.Topics
            .Include(t => t.References)
            .ToDictionaryAsync(t => t.Id, StringComparer.Ordinal);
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
            }, now);

            // Harvest structured references from the "Sources"/"References" section
            // so the owner's citation policy survives the generator's inline-link stripping.
            var references = HarvestReferences(doc);
            var current = topic.References
                .OrderBy(r => r.Ordinal)
                .Select(r => (r.Citation, r.Url))
                .ToArray();
            if (!current.Select(c => c.Item1).SequenceEqual(references.Select(r => r.Citation)) ||
                !current.Select(c => c.Item2).SequenceEqual(references.Select(r => r.Url)))
            {
                foreach (var old in topic.References)
                {
                    db.TopicReferences.Remove(old);
                }

                topic.References.Clear();
                for (var i = 0; i < references.Length; i++)
                {
                    var reference = new TopicReference
                    {
                        TopicId = topic.Id,
                        Ordinal = i + 1,
                        Citation = references[i].Citation,
                        Url = references[i].Url,
                    };
                    topic.References.Add(reference);
                    db.TopicReferences.Add(reference);
                }

                topic.ContentVersion++;
                topic.UpdatedUtc = now;
            }

            count++;
        }

        return count;
    }

    /// <summary>
    /// Upserts MachineLocation rows from GPS coordinates found in profile and
    /// timeline Where metadata. Stub heuristic: one row per source document that
    /// carries coordinates; later waves dedupe named places properly.
    /// </summary>
    private async Task<int> UpsertLocationsFromCorpusAsync(ContentApiDbContext db, string dataDirectory, DateTime now, CancellationToken ct)
    {
        var existing = await db.Locations.ToDictionaryAsync(l => l.Id, StringComparer.Ordinal);
        var count = 0;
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

                var locId = $"{folder}-{id}";
                if (!existing.TryGetValue(locId, out var loc))
                {
                    loc = new MachineLocation { Id = locId };
                    db.Locations.Add(loc);
                    existing[locId] = loc;
                }

                ApplyChanged(loc, m =>
                {
                    m.Name = id;
                    m.Latitude = lat.Value;
                    m.Longitude = lon.Value;
                    m.Description = Truncate(where, 300);
                    m.SourceFile = $"{folder}/{id}.md";
                }, now);
                count++;
            }
        }

        return count;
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
    /// Harvests (citation, url) entries from a "Sources"/"References" heading
    /// section, one per list item.
    /// </summary>
    private static (string Citation, string? Url)[] HarvestReferences(string doc)
    {
        var results = new List<(string Citation, string? Url)>();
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
            results.Add((Truncate(entry, 500), urlMatch.Success ? urlMatch.Value : null));
        }

        return results.ToArray();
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