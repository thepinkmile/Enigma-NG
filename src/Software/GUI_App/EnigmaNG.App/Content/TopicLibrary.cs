using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Content;

/// <summary>
/// One structured citation for a topic study (owner citation policy — UX audit
/// N-4/W-1). The generator harvests the `## References` / `## Sources` blocks of
/// each study into this shape; the wire fields stay compatible with the
/// EnigmaNG.ContentApi `TopicReference` entity (Ordinal / Citation / Url) so the
/// same data can seed the future content service.
/// </summary>
public sealed record TopicReference
{
    [JsonPropertyName("ordinal")] public int Ordinal { get; init; }
    [JsonPropertyName("citation")] public string Citation { get; init; } = "";
    [JsonPropertyName("url")] public string? Url { get; init; }
    [JsonPropertyName("license")] public string? License { get; init; }
    [JsonPropertyName("note")] public string? Note { get; init; }

    /// <summary>"3. Wikipedia: Atbash" — the numbered display line.</summary>
    public string NumberedLabel => $"{Ordinal}. {Citation}";

    public bool HasUrl => !string.IsNullOrEmpty(Url);

    /// <summary>Licence and/or note as one display string, or null when neither exists.</summary>
    public string? LicenseNote
    {
        get
        {
            var parts = new[] { License, Note }.Where(s => !string.IsNullOrEmpty(s));
            var joined = string.Join("; ", parts);
            return joined.Length > 0 ? joined : null;
        }
    }

    public bool HasLicenseNote => LicenseNote is not null;
}

/// <summary>One cross-reference in a topic study's metadata `Related` row, normalised
/// to a slice kind so the view can deep-link (profile/timeline/configuration/topic) or
/// fall back to a plain reference.</summary>
public sealed record TopicLink(
    [property: JsonPropertyName("label")] string Label,
    [property: JsonPropertyName("target")] string Target,
    [property: JsonPropertyName("kind")] string Kind);

/// <summary>One `## Heading` section of a topic study: prose paragraphs and bullets
/// (inline markdown already stripped by the generator).</summary>
public sealed record TopicSection(
    [property: JsonPropertyName("heading")] string Heading,
    [property: JsonPropertyName("paragraphs")] IReadOnlyList<string> Paragraphs);

/// <summary>One topic study as stored in the embedded <c>Content/topics.json</c>
/// (generated from <c>src\Data\topics</c> by <c>Content/generate_topics.py</c>).</summary>
public sealed class TopicDoc
{
    [JsonPropertyName("id")] public string Id { get; init; } = "";
    [JsonPropertyName("title")] public string Title { get; init; } = "";
    [JsonPropertyName("summary")] public string Summary { get; init; } = "";
    [JsonPropertyName("when")] public string When { get; init; } = "";
    [JsonPropertyName("where")] public string Where { get; init; } = "";
    [JsonPropertyName("related")] public IReadOnlyList<TopicLink> Related { get; init; } = [];
    [JsonPropertyName("image")] public string? Image { get; init; }
    [JsonPropertyName("imageCaption")] public string? ImageCaption { get; init; }
    [JsonPropertyName("sections")] public IReadOnlyList<TopicSection> Sections { get; init; } = [];

    /// <summary>Structured citations harvested from the study's `## References` /
    /// `## Sources` blocks (audit N-4/W-1) — rendered as the article's Sources list.</summary>
    [JsonPropertyName("references")] public IReadOnlyList<TopicReference> References { get; init; } = [];

    /// <summary>Legacy flat sources list — read fallback during migration (audit W-1);
    /// prefer <see cref="References"/> for rendering.</summary>
    [JsonPropertyName("sources")] public IReadOnlyList<string> Sources { get; init; } = [];
}

/// <summary>
/// Runtime content service for the educational Topics ("Learn") slice. Loads the
/// embedded <c>topics.json</c> (generated from the <c>src\Data\topics</c> library by
/// <c>Content/generate_topics.py</c> — re-run that script after library edits) and
/// caches it for the process lifetime, mirroring <see cref="ProfileLibrary"/>.
/// </summary>
public static class TopicLibrary
{
    private const string ResourceUri = "avares://EnigmaNG.App/Content/topics.json";
    private static IReadOnlyList<TopicDoc>? _cache;

    public static IReadOnlyList<TopicDoc> Load()
    {
        if (_cache is not null)
        {
            return _cache;
        }

        using var stream = AssetLoader.Open(new Uri(ResourceUri));
        var doc = JsonSerializer.Deserialize<TopicDocFile>(stream, JsonOptions);
        _cache = doc?.Topics ?? [];
        return _cache;
    }

    private sealed class TopicDocFile
    {
        [JsonPropertyName("topics")]
        public IReadOnlyList<TopicDoc>? Topics { get; init; }
    }

    // The generator writes camelCase keys; the [JsonPropertyName] attributes on the
    // records pin the wire shape, case-insensitivity is belt-and-braces.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}