namespace ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Implemented by every seeded content entity so the importer can bump
/// ContentVersion / UpdatedUtc uniformly on real changes.
/// </summary>
public interface ISeedable
{
    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    int ContentVersion { get; set; }

    /// <summary>UTC timestamp of the last seed update.</summary>
    DateTime UpdatedUtc { get; set; }
}