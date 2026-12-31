namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// One structured citation, in its own table, linked to the content entity it
/// supports (owner decision 2026-12-31: citations-for-all-content plus references
/// as a first-class catalog entity — DEC-111). <see cref="EntityType"/> /
/// <see cref="EntityId"/> point at any row in the content catalog ("topic",
/// "configuration", and — as the parser gains fidelity — "profile", ...), so the
/// citation policy is enforced across every entity type, not just topics.
/// </summary>
public sealed class ContentReference : ISeedable
{
    /// <summary>Stable row id: <c>{entityType}:{entityId}#{ordinal}</c>.</summary>
    public string Id { get; set; } = "";

    /// <summary>Content-catalog entity kind this citation belongs to (e.g. "topic").</summary>
    public string EntityType { get; set; } = "";

    /// <summary>Id of the cited entity within <see cref="EntityType"/>.</summary>
    public string EntityId { get; set; } = "";

    /// <summary>Display order (1-based) within the cited entity.</summary>
    public int Ordinal { get; set; }

    /// <summary>Human-readable citation (author/work/source).</summary>
    public string Citation { get; set; } = "";

    /// <summary>Resolvable URL when the source has one.</summary>
    public string? Url { get; set; }

    /// <summary>Licence label (e.g. "CC BY-SA 4.0") when the source declares one.</summary>
    public string? License { get; set; }

    /// <summary>Optional curator note about the source.</summary>
    public string? Note { get; set; }

    /// <summary>Source file the citation was harvested from (repo-relative).</summary>
    public string? SourceFile { get; set; }

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}