namespace ThePinkMile.Enigmatic.ContentApi.Entities;

/// <summary>
/// One structured citation for a Topic (or, later wave, other article entities).
/// Machine-readable form of the "## Sources" policy: every article carries its
/// sources as rows, independent of prose rendering.
/// </summary>
public sealed class TopicReference
{
    /// <summary>Unique row id.</summary>
    public int Id { get; set; }

    /// <summary>Owning topic.</summary>
    public string TopicId { get; set; } = "";

    /// <summary>Display order (1-based).</summary>
    public int Ordinal { get; set; }

    /// <summary>Human-readable citation (author/work/source).</summary>
    public string Citation { get; set; } = "";

    /// <summary>Resolvable URL when the source has one.</summary>
    public string? Url { get; set; }

    /// <summary>Source file the citation was harvested from (repo-relative).</summary>
    public string? SourceFile { get; set; }
}