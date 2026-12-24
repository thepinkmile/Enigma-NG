using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Content;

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