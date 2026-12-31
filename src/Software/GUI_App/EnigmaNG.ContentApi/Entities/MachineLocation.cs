namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Named place extracted from profile/timeline Where metadata fields.
/// Drives Map-slice pins beyond the hardcoded set.
/// </summary>
public sealed class MachineLocation : ISeedable
{
    /// <summary>Stable slug id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Display name of the place.</summary>
    public string Name { get; set; } = "";

    /// <summary>Latitude.</summary>
    public double Latitude { get; set; }

    /// <summary>Longitude.</summary>
    public double Longitude { get; set; }

    /// <summary>Short description (origin context: profile/timeline reference).</summary>
    public string Description { get; set; } = "";

    /// <summary>Source file this row was seeded from (repo-relative).</summary>
    public string SourceFile { get; set; } = "";

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}