using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Coordinate verification status of a registry entry (owner ruling 2027-01-01):
/// aim for 100% verified facts; where a location could not be verified, the entry
/// is MARKED so the UI can surface a chip later. Unverified entries keep the
/// documented content value — never a guessed coordinate.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<LocationVerification>))]
public enum LocationVerification
{
    /// <summary>Matches an authoritative source (OSM Nominatim / uboat.net / Wikipedia) within settlement tolerance.</summary>
    Verified,

    /// <summary>Area-, district- or sea-region-level marker; not a building-exact site.</summary>
    Approximate,

    /// <summary>Could not be confirmed against any source; owner review pending.</summary>
    Unverified,
}

/// <summary>One canonical location in the registry (src\Data\locations.json).</summary>
public sealed record RegistryLocation
{
    /// <summary>Stable slug — the MachineLocation row id and the reference key content entities use.</summary>
    public string Slug { get; init; } = "";

    /// <summary>Display name of the place.</summary>
    public string Name { get; init; } = "";

    /// <summary>WGS84 latitude (degrees, positive north).</summary>
    public double Latitude { get; init; }

    /// <summary>WGS84 longitude (degrees, positive east).</summary>
    public double Longitude { get; init; }

    /// <summary>Resolvable source link for the coordinate (geocoder query, OSM way, uboat.net, Wikipedia).</summary>
    public string SourceUrl { get; init; } = "";

    /// <summary>Human-readable provenance of the coordinate.</summary>
    public string Source { get; init; } = "";

    /// <summary>Verification status — drives the future UI chip.</summary>
    public LocationVerification Verification { get; init; } = LocationVerification.Verified;

    /// <summary>Curator note (original raw values of corrections, geocoder caveats, convergence notes).</summary>
    public string Note { get; init; } = "";

    /// <summary>Where-text fragments that refer to this location (matched after normalisation).</summary>
    public IReadOnlyList<string> Aliases { get; init; } = [];
}

/// <summary>One parsed GPS pair from a Where string, with its original raw text.</summary>
/// <param name="Latitude">Normalised latitude (degrees, positive north).</param>
/// <param name="Longitude">Normalised longitude (degrees, positive east).</param>
/// <param name="Raw">The exact matched text as written in the content (original raw value).</param>
/// <param name="RejectionReason">Null when the pair is valid; otherwise why it was rejected (never silently dropped — the seed loader logs these).</param>
public sealed record WhereGeoMatch(double Latitude, double Longitude, string Raw, string? RejectionReason)
{
    /// <summary>True when the pair parsed and passed range checks.</summary>
    public bool IsValid => RejectionReason is null;
}

/// <summary>
/// Parses "lat°[NS], lon°[EW]" coordinate pairs out of Where metadata text.
///
/// Corpus convention (owner ruling 2027-01-01): unsigned magnitudes with hemisphere
/// letters — "51.9981°N, 0.7411°W". The parser ALSO accepts the legacy broken
/// double-sign form found in research (e.g. "38.89°N, -77.03°W"): the magnitude is
/// taken as written and the hemisphere letter decides the sign, so the value is
/// normalised to the corpus convention instead of being silently dropped. The raw
/// matched text is always preserved on <see cref="WhereGeoMatch.Raw"/>.
///
/// Deliberately schema-free: this is pure text-in/value-out logic so it survives the
/// upcoming TPH/EAV storage rework unchanged.
/// </summary>
public static partial class WhereGeoParser
{
    /// <summary>
    /// Scans <paramref name="where"/> for every coordinate pair, valid or not.
    /// Bracketed annotation spans ("[corrected ...: raw ...]") are skipped — they
    /// record original raw values for humans and must not become locations.
    /// </summary>
    public static IReadOnlyList<WhereGeoMatch> Scan(string where)
    {
        if (string.IsNullOrWhiteSpace(where))
        {
            return [];
        }

        var results = new List<WhereGeoMatch>();
        foreach (Match match in PairPattern().Matches(AnnotationPattern().Replace(where, " ")))
        {
            double latMagnitude, lonMagnitude;
            try
            {
                latMagnitude = double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                lonMagnitude = double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                results.Add(new WhereGeoMatch(0, 0, match.Value, "unparseable magnitude"));
                continue;
            }
            catch (OverflowException)
            {
                results.Add(new WhereGeoMatch(0, 0, match.Value, "magnitude out of double range"));
                continue;
            }

            // Normalise: magnitude as written, sign from the hemisphere letter. A
            // leading '-' on a magnitude that already carries a hemisphere letter is
            // the legacy double-sign form — accepted, normalised, raw preserved.
            var lat = Math.Abs(latMagnitude) * (match.Groups[2].Value.Contains('S', StringComparison.OrdinalIgnoreCase) ? -1 : 1);
            var lon = Math.Abs(lonMagnitude) * (match.Groups[4].Value.Contains('W', StringComparison.OrdinalIgnoreCase) ? -1 : 1);

            if (Math.Abs(latMagnitude) is > 90 or < 0)
            {
                results.Add(new WhereGeoMatch(lat, lon, match.Value, $"latitude magnitude {latMagnitude:0.####}° exceeds 90°"));
            }
            else if (Math.Abs(lonMagnitude) is > 180 or < 0)
            {
                results.Add(new WhereGeoMatch(lat, lon, match.Value, $"longitude magnitude {lonMagnitude:0.####}° exceeds 180°"));
            }
            else
            {
                results.Add(new WhereGeoMatch(lat, lon, match.Value, null));
            }
        }

        return results;
    }

    /// <summary>First valid pair (used for the entity's own latitude/longitude columns), or (null, null).</summary>
    public static (double? Lat, double? Lon) FirstValidPair(string where)
    {
        var first = Scan(where).FirstOrDefault(m => m.IsValid);
        return first is null ? (null, null) : (first.Latitude, first.Longitude);
    }

    /// <summary>True when the text carries coordinate-looking content ("°" or a hemisphere letter pair) — used to flag unparsed Where rows instead of dropping them silently.</summary>
    public static bool LooksLikeCoordinates(string where) =>
        where.Contains('°') || PairPattern().Matches(where).Count > 0;

    [GeneratedRegex(@"(-?\d+(?:\.\d+)?)\s*°?\s*([NS])\s*,\s*(-?\d+(?:\.\d+)?)\s*°?\s*([EW])", RegexOptions.IgnoreCase)]
    private static partial Regex PairPattern();

    /// <summary>Bracketed curator annotations ("[corrected 2027-01-01: raw ...]") are not data.</summary>
    [GeneratedRegex(@"\[[^\]]*\]")]
    private static partial Regex AnnotationPattern();
}

/// <summary>
/// The canonical location registry (src\Data\locations.json): slug → name + WGS84
/// lat/lon + source URL + verification status. Content entities REFERENCE these
/// entries (owner ruling 2027-01-01) — coordinates live here only, never duplicated
/// per document. The seed loader resolves Where text to registry slugs and upserts
/// one MachineLocation row per entry, converging the historical per-document
/// duplicates (DEC-111 intent).
///
/// TPH/EAV rework note: the registry is plain data + pure resolution logic with no
/// EF/schema coupling — when the storage rework lands, entries reproject onto
/// whatever shape the new model takes without touching this class.
/// </summary>
public sealed partial class LocationRegistry
{
    private readonly IReadOnlyDictionary<string, RegistryLocation> _bySlug;
    private readonly IReadOnlyList<(string Normalised, RegistryLocation Location)> _aliases;

    private LocationRegistry(
        IReadOnlyList<RegistryLocation> locations,
        IReadOnlyDictionary<string, RegistryLocation> bySlug,
        IReadOnlyList<(string Normalised, RegistryLocation Location)> aliases)
    {
        Locations = locations;
        _bySlug = bySlug;
        _aliases = aliases;
    }

    /// <summary>All registry entries, in file order.</summary>
    public IReadOnlyList<RegistryLocation> Locations { get; }

    /// <summary>Parses the registry JSON document.</summary>
    /// <exception cref="JsonException">The document is malformed.</exception>
    public static LocationRegistry Parse(string json)
    {
        var file = JsonSerializer.Deserialize(
            json, RegistryFileContext.Default.RegistryFile)
            ?? throw new JsonException("Empty registry document.");

        var locations = file.Locations;
        var bySlug = new Dictionary<string, RegistryLocation>(StringComparer.Ordinal);
        foreach (var location in locations)
        {
            if (location.Slug.Length == 0)
            {
                throw new JsonException("Registry entry with empty slug.");
            }

            if (!bySlug.TryAdd(location.Slug, location))
            {
                throw new JsonException($"Duplicate registry slug '{location.Slug}'.");
            }
        }

        var aliases = new List<(string, RegistryLocation)>();
        foreach (var location in locations)
        {
            foreach (var alias in location.Aliases.Append(location.Name))
            {
                var normalised = Normalise(alias);
                if (normalised.Length > 0)
                {
                    aliases.Add((normalised, location));
                }
            }
        }

        return new LocationRegistry(locations, bySlug, aliases);
    }

    /// <summary>Loads and parses the registry file; returns null when the file does not exist.</summary>
    public static LocationRegistry? TryLoadFromFile(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        return Parse(File.ReadAllText(path));
    }

    /// <summary>Finds one entry by slug.</summary>
    public RegistryLocation? Find(string slug) =>
        _bySlug.GetValueOrDefault(slug);

    /// <summary>
    /// Resolves a Where string to the registry entries it references, in order of
    /// first appearance and deduplicated by slug.
    ///
    /// Strategy: split into ';'-segments (one place per clause), drop bracketed
    /// curator annotations, scan each segment for coordinate pairs, and match each
    /// pair's segment against registry name/alias fragments. When several named
    /// places share a segment ("Eastcote, then Cheltenham (51.9008°N, ...)"), the
    /// candidate whose registry coordinate is nearest the parsed pair wins — free
    /// text alone cannot tell which clause the coordinates belong to.
    /// </summary>
    public IReadOnlyList<RegistryLocation> ResolveWhere(string where)
    {
        var resolved = new List<RegistryLocation>();
        foreach (var segment in where.Split(';'))
        {
            var text = AnnotationPattern().Replace(segment, " ");
            foreach (var pair in WhereGeoParser.Scan(text).Where(m => m.IsValid))
            {
                var candidate = BestCandidate(text, pair);
                if (candidate is not null && !resolved.Contains(candidate))
                {
                    resolved.Add(candidate);
                }
            }
        }

        return resolved;
    }

    /// <summary>Picks the registry entry named in the segment whose coordinate is nearest the pair.</summary>
    private RegistryLocation? BestCandidate(string segment, WhereGeoMatch pair)
    {
        var normalised = Normalise(segment);
        RegistryLocation? best = null;
        var bestDistance = double.MaxValue;
        var bestLength = -1;

        foreach (var (alias, location) in _aliases)
        {
            if (!normalised.Contains(alias, StringComparison.Ordinal))
            {
                continue;
            }

            // Nearest canonical coordinate wins; ties fall back to the longer (more
            // specific) alias so "Bletchley Park" beats "Bletchley".
            var distance = ApproximateDistanceKm(pair.Latitude, pair.Longitude, location.Latitude, location.Longitude);
            if (distance < bestDistance - 1e-9 || (Math.Abs(distance - bestDistance) <= 1e-9 && alias.Length > bestLength))
            {
                best = location;
                bestDistance = distance;
                bestLength = alias.Length;
            }
        }

        return best;
    }

    /// <summary>Equirectangular approximation — ample for candidate ranking (no polar cases in the corpus).</summary>
    private static double ApproximateDistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = (lat1 - lat2) * 111.195;
        var meanCos = Math.Cos((lat1 + lat2) / 2 * Math.PI / 180);
        var dLon = (lon1 - lon2) * 111.195 * meanCos;
        return Math.Sqrt(dLat * dLat + dLon * dLon);
    }

    /// <summary>
    /// Normalisation for alias matching: case-folded, diacritics stripped
    /// (Poznań ≡ poznan), punctuation collapsed to single spaces.
    /// </summary>
    internal static string Normalise(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);
        var lastWasSpace = false;
        foreach (var c in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsLetterOrDigit(c))
            {
                builder.Append(char.ToLowerInvariant(c));
                lastWasSpace = false;
            }
            else if (!lastWasSpace && builder.Length > 0)
            {
                builder.Append(' ');
                lastWasSpace = true;
            }
        }

        return builder.ToString().Trim(' ');
    }

    [GeneratedRegex(@"\[[^\]]*\]")]
    private static partial Regex AnnotationPattern();

    private sealed record RegistryFile
    {
        public List<RegistryLocation> Locations { get; init; } = [];
    }

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(RegistryFile))]
    private sealed partial class RegistryFileContext : JsonSerializerContext;
}