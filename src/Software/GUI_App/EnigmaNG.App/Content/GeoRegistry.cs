using System.Text.Json;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Content;

/// <summary>
/// One canonical location from the shared registry (src\Data\locations.json,
/// embedded as an Avalonia resource). The registry is the single source of truth
/// for map-pin coordinates (owner ruling 2027-01-01): the same file feeds the
/// ContentApi seed loader, so app pins and seeded MachineLocation rows can never
/// drift apart again.
/// </summary>
/// <param name="Slug">Stable registry slug.</param>
/// <param name="Name">Display name of the place.</param>
/// <param name="Latitude">WGS84 latitude (degrees, positive north).</param>
/// <param name="Longitude">WGS84 longitude (degrees, positive east).</param>
/// <param name="SourceUrl">Resolvable source link for the coordinate.</param>
/// <param name="Source">Human-readable coordinate provenance.</param>
/// <param name="Verification">Verification status ("Verified" / "Approximate" / "Unverified") — future UI chip.</param>
/// <param name="Note">Curator note (correction originals, geocoder caveats).</param>
public sealed record GeoLocation(
    string Slug,
    string Name,
    double Latitude,
    double Longitude,
    string SourceUrl,
    string Source,
    string Verification,
    string Note);

/// <summary>
/// Reader for the embedded canonical location registry. Map-slice pins take their
/// coordinates exclusively from here — hardcoded pin constants are banned
/// (the Midway −177.38-vs-content −178.5 drift is the regression this prevents).
/// A missing slug throws loudly at composition time rather than falling back to a
/// stale constant.
/// </summary>
public static class GeoRegistry
{
    private const string ResourceUri = "avares://EnigmaNG.App/Content/locations.json";

    private static readonly Lazy<IReadOnlyDictionary<string, GeoLocation>> Entries = new(Load);

    /// <summary>Number of registry entries (sanity anchor for tests).</summary>
    public static int Count => Entries.Value.Count;

    /// <summary>All registry entries keyed by slug.</summary>
    public static IReadOnlyDictionary<string, GeoLocation> All => Entries.Value;

    /// <summary>Looks one entry up by slug; throws when the registry lacks it (no silent fallback).</summary>
    public static GeoLocation Get(string slug) =>
        Entries.Value.TryGetValue(slug, out var entry)
            ? entry
            : throw new InvalidOperationException(
                $"Location registry has no entry '{slug}'. Map pins must reference registry slugs — hardcoded coordinates are not allowed.");

    private static IReadOnlyDictionary<string, GeoLocation> Load()
    {
        using var stream = AssetLoader.Open(new Uri(ResourceUri));
        // One-off lazy load: reflection-based deserialisation is fine here (no
        // source-gen context needed for a single embedded read).
        var file = JsonSerializer.Deserialize<RegistryFile>(
            stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Embedded location registry is empty.");

        var map = new Dictionary<string, GeoLocation>(StringComparer.Ordinal);
        foreach (var entry in file.Locations)
        {
            map.Add(entry.Slug, entry);
        }

        return map;
    }

    private sealed record RegistryFile
    {
        public List<GeoLocation> Locations { get; init; } = [];
    }
}