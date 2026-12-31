using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Slices.History;

/// <summary>
/// One visitor-facing citation for a machine dossier (owner citation policy —
/// UX audit N-4/W-1). Sourced from <c>src\Data\history\references.json</c>
/// instead of hardcoded lists, so references carry a tappable URL and never a
/// repo-internal path. Field shape mirrors the Topics <c>TopicReference</c>
/// (and the ContentApi entity) minus the ordinal.
/// </summary>
public sealed class HistoryReference
{
    [JsonPropertyName("citation")] public string Citation { get; init; } = "";
    [JsonPropertyName("url")] public string? Url { get; init; }
    [JsonPropertyName("license")] public string? License { get; init; }
    [JsonPropertyName("note")] public string? Note { get; init; }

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

/// <summary>
/// Loads the History slice's machine-dossier references from the embedded
/// <c>src\Data\history\references.json</c> (linked into the app as
/// Content/history-references.json) and caches them for the process lifetime,
/// mirroring <see cref="Content.TopicLibrary"/>.
/// </summary>
public static class HistoryReferenceLibrary
{
    private const string ResourceUri = "avares://EnigmaNG.App/Content/history-references.json";
    private static IReadOnlyDictionary<string, IReadOnlyList<HistoryReference>>? _cache;

    /// <summary>References for one machine, keyed by ConfigurationCatalog definition id
    /// (empty list when the data file has no entry).</summary>
    public static IReadOnlyList<HistoryReference> For(string definitionId)
    {
        var map = _cache;
        if (map is null)
        {
            using var stream = AssetLoader.Open(new Uri(ResourceUri));
            var file = JsonSerializer.Deserialize<ReferenceFile>(stream, JsonOptions);
            map = file?.Machines
                ?.ToDictionary(
                    kv => kv.Key,
                    kv => (IReadOnlyList<HistoryReference>)kv.Value,
                    StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, IReadOnlyList<HistoryReference>>(StringComparer.OrdinalIgnoreCase);
            _cache = map;
        }

        return map.TryGetValue(definitionId, out var references) ? references : [];
    }

    private sealed class ReferenceFile
    {
        [JsonPropertyName("machines")]
        public Dictionary<string, List<HistoryReference>>? Machines { get; init; }
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}