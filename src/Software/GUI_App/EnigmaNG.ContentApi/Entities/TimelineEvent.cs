namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Timeline event seeded from src\Data\timeline\*.md.
/// </summary>
public sealed class TimelineEvent : ISeedable
{
    /// <summary>Stable slug id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Event title (document H1).</summary>
    public string Title { get; set; } = "";

    /// <summary>Human-readable date text (When metadata field).</summary>
    public string WhenText { get; set; } = "";

    /// <summary>
    /// Sort key for chronology: ISO date prefix parsed from WhenText when possible;
    /// null for fuzzy dates ("c. 9th century") which sort to the bounds client-side.
    /// </summary>
    public string? SortKey { get; set; }

    /// <summary>Human-readable location text (Where metadata field).</summary>
    public string WhereText { get; set; } = "";

    /// <summary>Latitude parsed from WhereText when present.</summary>
    public double? Latitude { get; set; }

    /// <summary>Longitude parsed from WhereText when present.</summary>
    public double? Longitude { get; set; }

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