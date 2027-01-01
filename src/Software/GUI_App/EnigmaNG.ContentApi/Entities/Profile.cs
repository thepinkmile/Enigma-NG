namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Educational profile (person) seeded from src\Data\profiles\*.md.
/// Maps 1:1 to a profile document; GPS fields are parsed from the Where metadata field.
/// </summary>
public sealed class Profile : ISeedable
{
    /// <summary>Stable slug id (source file name without extension).</summary>
    public string Id { get; set; } = "";

    /// <summary>Display name (Who metadata field).</summary>
    public string Name { get; set; } = "";

    /// <summary>One-line summary (What metadata field).</summary>
    public string Summary { get; set; } = "";

    /// <summary>Human-readable date span (When metadata field).</summary>
    public string WhenText { get; set; } = "";

    /// <summary>
    /// Date of birth as authored text (Born metadata field or biography prose);
    /// historical dates are frequently fuzzy ("c. 1899", "23 June 1912"), so this
    /// stays text. Birth/death PLACE links live in <c>ContentLink</c> rows.
    /// </summary>
    public string? BirthDate { get; set; }

    /// <summary>Date of death as authored text (Died metadata field); null for living figures.</summary>
    public string? DeathDate { get; set; }

    /// <summary>
    /// Key achievements as authored prose/list text (Achievements metadata field),
    /// kept verbatim — achievements are content, not presentation.
    /// </summary>
    public string? Achievements { get; set; }

    /// <summary>Human-readable location text (Where metadata field).</summary>
    public string WhereText { get; set; } = "";

    /// <summary>Latitude parsed from WhereText when present.</summary>
    public double? Latitude { get; set; }

    /// <summary>Longitude parsed from WhereText when present.</summary>
    public double? Longitude { get; set; }

    /// <summary>Relative image path from the source document, if any.</summary>
    public string? ImagePath { get; set; }

    /// <summary>Image caption / attribution.</summary>
    public string? ImageCaption { get; set; }

    /// <summary>Prose body (Markdown), verbatim from the source document.</summary>
    public string BodyMarkdown { get; set; } = "";

    /// <summary>CSV of related entity ids (Related metadata field).</summary>
    public string RelatedIds { get; set; } = "";

    /// <summary>Source file this row was seeded from (repo-relative).</summary>
    public string SourceFile { get; set; } = "";

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}