namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Image provenance metadata (owner decision 2026-12-31: metadata about ALL
/// images stored in the ContentApi — attribution/licence linked to the image).
/// Seeded from src\Data\images\manifest.md, the authoritative licence-tracking
/// document, keyed by filename so a shared image (used by several profiles,
/// topics, or dossiers) carries its licence once (dedup — DEC-111). Consumers
/// (e.g. the app's Profiles slice) join by image filename to restore attribution
/// that API-sourced content would otherwise lose.
/// </summary>
public sealed class ContentImage : ISeedable
{
    /// <summary>Filename id (e.g. "alan-turing.jpg") — the join key content rows use.</summary>
    public string Id { get; set; } = "";

    /// <summary>What the image depicts (manifest Subject column).</summary>
    public string Subject { get; set; } = "";

    /// <summary>Licence identifier (manifest Licence column, e.g. "PD-Art", "CC BY-SA 4.0").</summary>
    public string License { get; set; } = "";

    /// <summary>Attribution text (manifest Attribution column; "None required" when none).</summary>
    public string Attribution { get; set; } = "";

    /// <summary>Commons source URL (parsed from the manifest's markdown source link).</summary>
    public string? SourceUrl { get; set; }

    /// <summary>Source file this row was seeded from (repo-relative).</summary>
    public string SourceFile { get; set; } = "images/manifest.md";

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}