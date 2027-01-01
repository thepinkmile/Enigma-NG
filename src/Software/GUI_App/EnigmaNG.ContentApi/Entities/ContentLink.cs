namespace ThePinkMile.Enigmatic.ContentApi.Entities;

using ThePinkMile.Enigmatic.ContentApi.Seeding;

/// <summary>
/// One directed edge between two content-catalog entities (owner decision
/// 2026-12-31: links between all entity types are required — DEC-111). Examples:
/// a profile linked to its birth/death location, a topic study linked to the
/// profile it discusses, a timeline event linked to where it happened.
/// <see cref="Kind"/> names the relationship ("related", "birthplace",
/// "deathplace", "event-location", ...); target resolution happens at seed time
/// so consumers never have to guess entity kinds.
/// </summary>
public sealed class ContentLink : ISeedable
{
    /// <summary>Stable row id: <c>{sourceType}:{sourceId}-{kind}-{targetType}:{targetId}</c>.</summary>
    public string Id { get; set; } = "";

    /// <summary>Entity kind of the link source (e.g. "profile").</summary>
    public string SourceType { get; set; } = "";

    /// <summary>Id of the source entity.</summary>
    public string SourceId { get; set; } = "";

    /// <summary>Relationship name ("related", "birthplace", ...).</summary>
    public string Kind { get; set; } = "related";

    /// <summary>Entity kind of the link target (e.g. "location").</summary>
    public string TargetType { get; set; } = "";

    /// <summary>Id of the target entity.</summary>
    public string TargetId { get; set; } = "";

    /// <summary>Source file the link was derived from (repo-relative).</summary>
    public string? SourceFile { get; set; }

    /// <summary>Bumped by the seed importer whenever the seeded row changes.</summary>
    public int ContentVersion { get; set; } = 1;

    /// <summary>UTC timestamp of the last seed update.</summary>
    public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;
}