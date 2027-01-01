using System.Net;
using System.Text.Json;

namespace ThePinkMile.Enigmatic.Content;

/// <summary>
/// HttpClient-backed <see cref="IContentClient"/> for the Enigma-NG Content REST API
/// (ADR_CONTENT_API.md §7, owner decision 2026-12-31): the API either exists or it
/// doesn't — there is NO fallback chain. When the service is unreachable every read
/// reports <see cref="ContentSource.Unavailable"/> with empty items and
/// <see cref="AvailabilityChanged"/> fires so the dashboard shows a degraded system
/// state and the shell disables the Educational section. Reads never throw.
///
/// The app never opens the ContentApi SQLite file; REST is the only contract.
/// Citations arrive from the unified references table (entityType "topic" /
/// "configuration") and cross-entity chips from the links table, so no embedded
/// corpus is consulted at runtime.
/// </summary>
public sealed class RestContentClient : IContentClient
{
    private readonly HttpClient _http;
    private readonly ContentApiConnectionSettings _settings;
    private bool _isAvailable = true; // optimistic until the first read probes the API

    public event Action<bool>? AvailabilityChanged;

    public RestContentClient(HttpClient http, ContentApiConnectionSettings? settings = null)
    {
        _http = http;
        _settings = settings ?? ContentApiConnectionSettings.Instance;
    }

    public bool IsAvailable => _isAvailable;

    public async Task<ContentRead<LibraryProfile>> GetProfilesAsync(CancellationToken cancellationToken = default)
    {
        using var payload = await FetchAsync("profiles", cancellationToken);
        if (payload is null)
        {
            return new ContentRead<LibraryProfile>([], ContentSource.Unavailable);
        }

        // Image provenance (owner decision 2026-12-31): attribution/licence metadata
        // lives in the API's images table, keyed by filename. A failed images read
        // does not drop the profiles — attribution is metadata, not content — but
        // FetchAsync has already flipped availability on failure.
        using var images = await FetchAsync("images", cancellationToken);
        var attributionByImage = BuildAttributionMap(images);

        return new ContentRead<LibraryProfile>(
            MapProfiles(payload.RootElement, attributionByImage),
            ContentSource.LiveApi);
    }

    public async Task<ContentRead<TopicDoc>> GetTopicsAsync(CancellationToken cancellationToken = default)
    {
        // Topics carry their citations and cross-links in the unified references and
        // links tables, so a topics read fetches all three (plus profiles for chip
        // labels). All are small collections; one failure degrades the whole read.
        using var topics = await FetchAsync("topics", cancellationToken);
        if (topics is null)
        {
            return new ContentRead<TopicDoc>([], ContentSource.Unavailable);
        }

        using var references = await FetchAsync("references", cancellationToken);
        using var links = await FetchAsync("links", cancellationToken);
        using var profilesPayload = await FetchAsync("profiles", cancellationToken);
        if (references is null || links is null || profilesPayload is null)
        {
            return new ContentRead<TopicDoc>([], ContentSource.Unavailable);
        }

        var profiles = MapProfiles(profilesPayload.RootElement, null);
        var refsByEntity = GroupReferences(references.RootElement);
        var linksBySource = GroupLinks(links.RootElement, "topic");

        // Chip labels resolve against the fetched corpus (profiles + topic titles);
        // unresolvable targets fall back to the raw id.
        var labelById = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var profile in profiles)
        {
            labelById[profile.Id] = profile.Name;
        }

        var items = new List<TopicDoc>();
        foreach (var element in EnumerateArray(topics.RootElement))
        {
            var id = GetString(element, "id");
            if (id.Length > 0)
            {
                labelById[id] = NonEmpty(GetString(element, "title"), id);
            }
        }

        foreach (var element in EnumerateArray(topics.RootElement))
        {
            var id = GetString(element, "id");
            var related = linksBySource.TryGetValue(id, out var linksForTopic)
                ? linksForTopic
                    .Select(link => new TopicLink(
                        labelById.TryGetValue(link.TargetId, out var label) ? label : link.TargetId,
                        link.TargetId,
                        MapLinkKind(link.TargetType)))
                    .ToList()
                : [];

            items.Add(new TopicDoc
            {
                Id = id,
                Title = GetString(element, "title"),
                Summary = GetString(element, "summary"),
                When = GetString(element, "whenText"),
                Where = GetString(element, "whereText"),
                Related = related,
                Image = FileNameOrNull(GetString(element, "imagePath")),
                ImageCaption = NullIfEmpty(GetString(element, "imageCaption")),
                Sections = ParseSections(element, GetString(element, "sectionsJson")),
                References = refsByEntity.TryGetValue($"topic:{id}", out var topicRefs) ? topicRefs : [],
            });
        }

        return new ContentRead<TopicDoc>(items, ContentSource.LiveApi);
    }

    public async Task<ContentRead<ConfigurationCitation>> GetConfigurationCitationsAsync(CancellationToken cancellationToken = default)
    {
        using var payload = await FetchAsync("references", cancellationToken);
        if (payload is null)
        {
            return new ContentRead<ConfigurationCitation>([], ContentSource.Unavailable);
        }

        var citations = new List<ConfigurationCitation>();
        foreach (var element in EnumerateArray(payload.RootElement))
        {
            if (!string.Equals(GetString(element, "entityType"), "configuration", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var citation = GetString(element, "citation");
            if (string.IsNullOrWhiteSpace(citation))
            {
                continue;
            }

            citations.Add(new ConfigurationCitation(
                GetString(element, "entityId"),
                citation,
                NullIfEmpty(GetString(element, "url")),
                NullIfEmpty(GetString(element, "license")),
                NullIfEmpty(GetString(element, "note"))));
        }

        return new ContentRead<ConfigurationCitation>(citations, ContentSource.LiveApi);
    }

    private Uri Url(string path) => new(_settings.BaseUrl.TrimEnd('/') + path);

    /// <summary>GET one collection; null (and an availability flip) on any failure.</summary>
    private async Task<JsonDocument?> FetchAsync(string entity, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _http.GetAsync(Url($"/api/content/{entity}"), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                SetAvailable(false);
                return null;
            }

            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            var document = JsonDocument.Parse(text);
            SetAvailable(true);
            return document;
        }
        catch (HttpRequestException)
        {
            SetAvailable(false);
            return null;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Request timeout — the API is effectively unavailable right now.
            SetAvailable(false);
            return null;
        }
        catch (JsonException)
        {
            SetAvailable(false);
            return null;
        }
    }

    private void SetAvailable(bool available)
    {
        if (_isAvailable == available)
        {
            return;
        }

        _isAvailable = available;
        AvailabilityChanged?.Invoke(available);
    }

    // --- API payload → app-shape mapping ---

    private static IReadOnlyList<LibraryProfile> MapProfiles(
        JsonElement payload,
        IReadOnlyDictionary<string, string>? attributionByImage)
    {
        var result = new List<LibraryProfile>();
        foreach (var item in EnumerateArray(payload))
        {
            var image = FileNameOrNull(GetString(item, "imagePath"));
            result.Add(new LibraryProfile
            {
                Id = GetString(item, "id"),
                Name = GetString(item, "name"),
                Role = GetString(item, "summary"),
                When = GetString(item, "whenText"),
                Where = GetString(item, "whereText"),
                Image = image,
                Attribution = image is not null
                    && attributionByImage is not null
                    && attributionByImage.TryGetValue(image, out var attribution)
                    ? attribution
                    : null,
                Bio = ParseBio(GetString(item, "bodyMarkdown")),
            });
        }

        return result;
    }

    /// <summary>Builds the filename → attribution lookup from the API's images table.
    /// Rows whose attribution is empty or the manifest's "None required" sentinel are
    /// omitted, so the app renders no attribution line for them.</summary>
    private static IReadOnlyDictionary<string, string>? BuildAttributionMap(JsonDocument? images)
    {
        if (images is null)
        {
            return null;
        }

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in EnumerateArray(images.RootElement))
        {
            var id = GetString(item, "id");
            var attribution = GetString(item, "attribution").Trim();
            if (id.Length == 0 || attribution.Length == 0
                || attribution.Equals("None required", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            map[id] = attribution;
        }

        return map;
    }

    private static Dictionary<string, IReadOnlyList<TopicReference>> GroupReferences(JsonElement payload)
    {
        var grouped = new Dictionary<string, List<TopicReference>>(StringComparer.Ordinal);
        foreach (var item in EnumerateArray(payload))
        {
            if (!string.Equals(GetString(item, "entityType"), "topic", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var citation = GetString(item, "citation");
            if (string.IsNullOrWhiteSpace(citation))
            {
                continue;
            }

            var key = $"topic:{GetString(item, "entityId")}";
            if (!grouped.TryGetValue(key, out var list))
            {
                grouped[key] = list = [];
            }

            ((List<TopicReference>)list).Add(new TopicReference
            {
                Ordinal = GetInt(item, "ordinal", list.Count + 1),
                Citation = citation,
                Url = NullIfEmpty(GetString(item, "url")),
                License = NullIfEmpty(GetString(item, "license")),
                Note = NullIfEmpty(GetString(item, "note")),
            });
        }

        return grouped.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<TopicReference>)kv.Value, StringComparer.Ordinal);
    }

    private static Dictionary<string, IReadOnlyList<(string TargetType, string TargetId)>> GroupLinks(JsonElement payload, string sourceType)
    {
        var grouped = new Dictionary<string, List<(string, string)>>(StringComparer.Ordinal);
        foreach (var item in EnumerateArray(payload))
        {
            if (!string.Equals(GetString(item, "sourceType"), sourceType, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var sourceId = GetString(item, "sourceId");
            if (!grouped.TryGetValue(sourceId, out var list))
            {
                grouped[sourceId] = list = [];
            }

            list.Add((GetString(item, "targetType"), GetString(item, "targetId")));
        }

        return grouped.ToDictionary(kv => kv.Key, kv => (IReadOnlyList<(string TargetType, string TargetId)>)kv.Value, StringComparer.Ordinal);
    }

    /// <summary>Maps a link target's catalog entity kind onto the slice's chip kind
    /// vocabulary; unknown kinds stay inert chips.</summary>
    private static string MapLinkKind(string targetType) =>
        targetType.ToLowerInvariant() switch
        {
            "profile" => "profile",
            "topic" => "topic",
            "configuration" => "configuration",
            "timeline" => "timeline",
            _ => "related",
        };

    // --- Markdown body parsing (the API serves prose verbatim; the app renders items) ---

    /// <summary>Profile biography: headings (`#`-prefixed lines) and paragraphs, blank-line
    /// separated; image lines are skipped (the portrait travels in the Image field).</summary>
    internal static IReadOnlyList<BioItem> ParseBio(string bodyMarkdown)
    {
        var items = new List<BioItem>();
        var paragraph = new List<string>();

        void Flush()
        {
            if (paragraph.Count > 0)
            {
                items.Add(new BioItem { Text = string.Join(' ', paragraph) });
                paragraph.Clear();
            }
        }

        foreach (var rawLine in (bodyMarkdown ?? "").Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                Flush();
                continue;
            }

            if (line.StartsWith("![", StringComparison.Ordinal))
            {
                continue; // embedded portrait — rendered from the Image field
            }

            if (line.StartsWith('#'))
            {
                Flush();
                items.Add(new BioItem { Text = line.TrimStart('#', ' ').Trim(), Heading = true });
                continue;
            }

            paragraph.Add(line);
        }

        Flush();
        return items;
    }

    /// <summary>Topic sections: prefer the API's SectionsJson when populated, else parse
    /// the body's `## Heading` structure; the Sources/References block is excluded
    /// (its content lives in the structured references table).</summary>
    internal static IReadOnlyList<TopicSection> ParseSections(JsonElement topic, string sectionsJson)
    {
        if (!string.IsNullOrWhiteSpace(sectionsJson) && sectionsJson.TrimStart().StartsWith('['))
        {
            try
            {
                var parsed = JsonSerializer.Deserialize<List<TopicSection>>(sectionsJson);
                if (parsed is { Count: > 0 })
                {
                    return parsed;
                }
            }
            catch (JsonException)
            {
                // Fall through to body parsing.
            }
        }

        if (!topic.TryGetProperty("bodyMarkdown", out var body) || body.ValueKind != JsonValueKind.String)
        {
            return [];
        }

        var sections = new List<TopicSection>();
        var current = new List<string>();
        string heading = "";
        var inSources = false;

        void Flush()
        {
            if (current.Count > 0)
            {
                sections.Add(new TopicSection(heading, current.ToArray()));
                current.Clear();
            }
        }

        foreach (var rawLine in body.GetString()!.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.StartsWith('#'))
            {
                var title = line.TrimStart('#', ' ').Trim();
                inSources = title.Contains("Sources", StringComparison.OrdinalIgnoreCase)
                            || title.Contains("References", StringComparison.OrdinalIgnoreCase);
                if (inSources)
                {
                    Flush();
                    break; // citations travel in the references table, not in sections
                }

                Flush();
                heading = title;
                continue;
            }

            // Blank lines and image lines are paragraph furniture; the prose lines
            // accumulate into the current section.
            if (inSources || line.Length == 0 || line.StartsWith("![", StringComparison.Ordinal))
            {
                continue;
            }

            current.Add(line);
        }

        Flush();
        return sections;
    }

    // --- Small JSON/string helpers ---

    private static IEnumerable<JsonElement> EnumerateArray(JsonElement payload) =>
        payload.ValueKind == JsonValueKind.Array ? payload.EnumerateArray() : [];

    private static string GetString(JsonElement element, string property) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(property, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString() ?? ""
            : "";

    private static int GetInt(JsonElement element, string property, int fallback) =>
        element.ValueKind == JsonValueKind.Object &&
        element.TryGetProperty(property, out var value) &&
        value.ValueKind == JsonValueKind.Number &&
        value.TryGetInt32(out var parsed)
            ? parsed
            : fallback;

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static string NonEmpty(string value, string fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    /// <summary>Markdown image targets are relative paths ("../images/x.jpg"); the app's
    /// embedded assets are flat filenames under Assets/Images.</summary>
    private static string? FileNameOrNull(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var normalized = path.Replace('\\', '/');
        var index = normalized.LastIndexOf('/');
        var name = index >= 0 ? normalized[(index + 1)..] : normalized;
        return name.Length == 0 ? null : name;
    }
}
