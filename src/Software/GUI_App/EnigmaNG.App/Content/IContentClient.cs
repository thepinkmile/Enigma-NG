namespace ThePinkMile.Enigmatic.Content;

/// <summary>Where a content read was served from.</summary>
public enum ContentSource
{
    /// <summary>Live Content REST API response (the only production path — owner
    /// decision 2026-12-31: no fallback chain; the API either exists or it doesn't).</summary>
    LiveApi,

    /// <summary>Embedded fixture content (test harness / offline fixtures only;
    /// production reads never fall back to it).</summary>
    Embedded,

    /// <summary>The Content API is unavailable — the app shows a degraded system
    /// state and the Educational section is disabled (ADR_CONTENT_API.md §7).</summary>
    Unavailable,
}

/// <summary>One content read with its provenance. Items are empty when
/// <see cref="Source"/> is not <see cref="ContentSource.LiveApi"/> — there is no
/// silent fallback content to render.</summary>
/// <typeparam name="T">Mapped app-side content item (LibraryProfile, TopicDoc, …).</typeparam>
/// <param name="Items">Content items, already mapped to app shapes.</param>
/// <param name="Source">Live API, harness fixture, or unavailable.</param>
public sealed record ContentRead<T>(IReadOnlyList<T> Items, ContentSource Source);

/// <summary>One machine-dossier citation from the ContentApi references table
/// (entityType "configuration"), keyed by ConfigurationCatalog definition id —
/// the History slice's structured references (owner citation policy, DEC-111).</summary>
/// <param name="DefinitionId">ConfigurationCatalog definition id (references.json machine key).</param>
/// <param name="Citation">Human-readable source citation.</param>
/// <param name="Url">Resolvable link when the source has one.</param>
/// <param name="License">Licence label when declared.</param>
/// <param name="Note">Optional curator note.</param>
public sealed record ConfigurationCitation(
    string DefinitionId,
    string Citation,
    string? Url,
    string? License,
    string? Note);

/// <summary>
/// App-side content service contract (ADR_CONTENT_API.md §7): the app reads all
/// educational content through the Content REST API. There is NO fallback chain
/// (owner decision 2026-12-31): when the API is unavailable the reads report
/// <see cref="ContentSource.Unavailable"/>, <see cref="AvailabilityChanged"/>
/// fires so the dashboard can show a degraded system state and the shell can
/// disable the Educational section. Reads never throw for unreachable content.
/// </summary>
public interface IContentClient
{
    /// <summary>Raised when the API availability state flips (true = serving, false = unavailable).</summary>
    event Action<bool>? AvailabilityChanged;

    /// <summary>True when the last read reached the API (optimistic until the first probe).</summary>
    bool IsAvailable { get; }

    /// <summary>Profile biographies for the Profiles slice.</summary>
    Task<ContentRead<LibraryProfile>> GetProfilesAsync(CancellationToken cancellationToken = default);

    /// <summary>Topic studies (with structured references) for the Topics slice.</summary>
    Task<ContentRead<TopicDoc>> GetTopicsAsync(CancellationToken cancellationToken = default);

    /// <summary>Machine-dossier citations for the History slice.</summary>
    Task<ContentRead<ConfigurationCitation>> GetConfigurationCitationsAsync(CancellationToken cancellationToken = default);
}