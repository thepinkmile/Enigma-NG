namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// Educational topic (article) mirroring the Topics pipeline output
/// (EnigmaNG.App\Content\topics.json). Citations live in the unified
/// <see cref="ContentReference"/> table (linked by EntityType/EntityId), so the
/// owner's citation policy — sources per article — survives the generator's
/// inline-link stripping (Rowan N-4/W-1) across every entity type.
/// </summary>
public sealed class Topic : ISeedable
{
    /// <summary>Stable slug id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Display title.</summary>
    public string Title { get; set; } = "";

    /// <summary>One-paragraph summary.</summary>
    public string Summary { get; set; } = "";

    /// <summary>Human-readable date text.</summary>
    public string WhenText { get; set; } = "";

    /// <summary>Human-readable location text.</summary>
    public string WhereText { get; set; } = "";

    /// <summary>Relative image path, if any.</summary>
    public string? ImagePath { get; set; }

    /// <summary>Image caption / attribution.</summary>
    public string? ImageCaption { get; set; }

    /// <summary>Prose body (Markdown); inline links may be stripped by the generator — citations live in ContentReference.</summary>
    public string BodyMarkdown { get; set; } = "";

    /// <summary>CSV of related entity ids (Related metadata field); resolved into
    /// ContentLink rows at seed time.</summary>
    public string RelatedIds { get; set; } = "";

    /// <summary>Source file this row was seeded from (repo-relative).</summary>
    public string SourceFile { get; set; } = "";

    /// <summary>
    /// Serialized section structure (heading + paragraphs), the topics.json
    /// "sections" array form, for typed consumers.
    /// </summary>
    public string SectionsJson { get; set; } = "[]";

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}