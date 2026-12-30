using System.Text.Json.Serialization;
using Avalonia.Platform;
using System.Text.Json;

namespace ThePinkMile.Enigmatic.Slices.Settings;

/// <summary>
/// One NuGet dependency row of the Settings → Dependencies &amp; licenses table, projected
/// from the embedded CycloneDX SBOM (<c>Content/licenses.cdx.json</c>).
/// </summary>
public sealed class DependencyLicense
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = "";

    [JsonPropertyName("version")]
    public string Version { get; init; } = "";

    /// <summary>SPDX license identifier when the package declares one (CycloneDX
    /// <c>licenses[].license.id</c>), otherwise a short pointer to the package page.</summary>
    [JsonPropertyName("license")]
    public string License { get; init; } = "";

    /// <summary>License / package link (nuget.org page derived from the package purl).</summary>
    [JsonPropertyName("licenseUrl")]
    public string? LicenseUrl { get; init; }
}

/// <summary>
/// Loads the dependencies &amp; licenses snapshot shown by the Settings slice.
///
/// Generation mechanism: the CycloneDX tooling (Microsoft-maintained global tool,
/// https://www.nuget.org/packages/CycloneDX) — no hand-maintained list and no bespoke
/// generator. The committed SBOM is produced from the restored graph of the application
/// projects (test projects excluded) with:
///
///   dotnet tool install --global CycloneDX
///   dotnet-CycloneDX Enigmatic.slnx -t -ns -spv 1.6 -o EnigmaNG.App\Content -fn licenses.cdx.json
///
/// Re-run that command after any package version change so the Settings table stays
/// truthful; the file is a generated snapshot — do not hand-edit. Loading mirrors
/// <c>ProfileLibrary</c>: embedded avares resource, cached for the process lifetime.
/// </summary>
public static class DependencyLibrary
{
    private const string ResourceUri = "avares://EnigmaNG.App/Content/licenses.cdx.json";
    private static IReadOnlyList<DependencyLicense>? _cache;

    public static IReadOnlyList<DependencyLicense> Load()
    {
        if (_cache is not null)
        {
            return _cache;
        }

        using var stream = AssetLoader.Open(new Uri(ResourceUri));
        var doc = JsonSerializer.Deserialize<CycloneDxBom>(stream);
        _cache = (doc?.Components ?? [])
            .Where(c => c.Purl?.StartsWith("pkg:nuget/", StringComparison.Ordinal) == true)
            .Select(Project)
            .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
        return _cache;
    }

    private static DependencyLicense Project(CycloneDXComponent component)
    {
        // CycloneDX license entries: { license: { id | name | text } } or { expression }.
        var license = component.Licenses?
            .Select(l => l.License?.Id ?? l.License?.Name ?? l.Expression)
            .FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));

        return new DependencyLicense
        {
            Name = component.Name,
            Version = component.Version,
            License = string.IsNullOrWhiteSpace(license) ? "See package" : license!,
            LicenseUrl = NuGetPageUrl(component.Purl) ?? component.Purl,
        };
    }

    /// <summary>nuget.org package page for a <c>pkg:nuget/Id@Version</c> purl.</summary>
    private static string? NuGetPageUrl(string? purl)
    {
        if (purl is null || !purl.StartsWith("pkg:nuget/", StringComparison.Ordinal))
        {
            return null;
        }
        var idAndVersion = purl["pkg:nuget/".Length..];
        var at = idAndVersion.LastIndexOf('@');
        return at > 0
            ? $"https://www.nuget.org/packages/{idAndVersion[..at]}/{idAndVersion[(at + 1)..]}"
            : $"https://www.nuget.org/packages/{idAndVersion}";
    }

    // --- Minimal CycloneDX 1.6 JSON model (only the fields the table consumes) ---

    private sealed class CycloneDxBom
    {
        [JsonPropertyName("components")]
        public IReadOnlyList<CycloneDXComponent>? Components { get; init; }
    }

    private sealed class CycloneDXComponent
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = "";

        [JsonPropertyName("version")]
        public string Version { get; init; } = "";

        [JsonPropertyName("purl")]
        public string? Purl { get; init; }

        [JsonPropertyName("licenses")]
        public IReadOnlyList<CycloneDXLicense>? Licenses { get; init; }
    }

    private sealed class CycloneDXLicense
    {
        [JsonPropertyName("license")]
        public CycloneDXLicenseEntry? License { get; init; }

        [JsonPropertyName("expression")]
        public string? Expression { get; init; }
    }

    private sealed class CycloneDXLicenseEntry
    {
        [JsonPropertyName("id")]
        public string? Id { get; init; }

        [JsonPropertyName("name")]
        public string? Name { get; init; }
    }
}