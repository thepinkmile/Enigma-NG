namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Machine configuration dossier seeded from src\Data\configurations\*.md.
/// Prose companion to the runnable ConfigurationCatalog entries in EnigmaNG.Models;
/// VariantId links a dossier to the runnable definition when one exists.
/// </summary>
public sealed class MachineConfiguration : ISeedable
{
    /// <summary>Stable slug id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Display name (What metadata field / document H1).</summary>
    public string Name { get; set; } = "";

    /// <summary>Short description.</summary>
    public string Description { get; set; } = "";

    /// <summary>Runnable configuration/variant id in EnigmaNG.Models, when one exists.</summary>
    public string? VariantId { get; set; }

    /// <summary>Prose dossier body (Markdown), verbatim from the source document.</summary>
    public string BodyMarkdown { get; set; } = "";

    /// <summary>Source file this row was seeded from (repo-relative).</summary>
    public string SourceFile { get; set; } = "";

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}