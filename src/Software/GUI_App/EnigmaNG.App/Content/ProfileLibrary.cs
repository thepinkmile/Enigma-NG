using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Content;

/// <summary>
/// One paragraph or section heading in a profile biography, with display styling
/// resolved for Avalonia data binding (headings render amber + bold).
/// </summary>
public sealed class BioItem
{
    [JsonPropertyName("text")]
    public string Text { get; init; } = "";

    [JsonPropertyName("heading")]
    public bool Heading { get; init; }

    [JsonIgnore]
    public FontWeight Weight => Heading ? FontWeight.Bold : FontWeight.Normal;

    [JsonIgnore]
    public IBrush Foreground => Heading ? Brush.Parse("#FFB300") : Brush.Parse("#B0BEC5");

    [JsonIgnore]
    public double FontSize => Heading ? 13 : 12;

    [JsonIgnore]
    public Thickness Margin => Heading ? new Thickness(0, 10, 0, 2) : new Thickness(0, 0, 0, 6);
}

/// <summary>One profile as stored in the embedded <c>Content/profiles.json</c>.</summary>
public sealed class LibraryProfile
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = "";

    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("role")]
    public string Role { get; init; } = "";

    [JsonPropertyName("when")]
    public string When { get; init; } = "";

    [JsonPropertyName("where")]
    public string Where { get; init; } = "";

    [JsonPropertyName("image")]
    public string? Image { get; init; }

    [JsonPropertyName("attribution")]
    public string? Attribution { get; init; }

    [JsonPropertyName("bio")]
    public IReadOnlyList<BioItem> Bio { get; init; } = [];
}

/// <summary>
/// Runtime content service for the educational Profiles slice. Loads the embedded
/// <c>profiles.json</c> (generated from the <c>src\Data</c> content library by
/// <c>Content/generate_profiles.py</c> — re-run that script after library edits) and
/// caches it for the process lifetime.
/// </summary>
public static class ProfileLibrary
{
    private const string ResourceUri = "avares://EnigmaNG.App/Content/profiles.json";
    private static IReadOnlyList<LibraryProfile>? _cache;

    public static IReadOnlyList<LibraryProfile> Load()
    {
        if (_cache is not null)
        {
            return _cache;
        }

        using var stream = AssetLoader.Open(new Uri(ResourceUri));
        var doc = JsonSerializer.Deserialize<ProfileDoc>(stream);
        _cache = doc?.Profiles ?? [];
        return _cache;
    }

    private sealed class ProfileDoc
    {
        [JsonPropertyName("profiles")]
        public IReadOnlyList<LibraryProfile>? Profiles { get; init; }
    }
}