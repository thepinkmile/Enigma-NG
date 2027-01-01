using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.Models;
using ThePinkMile.Enigmatic.Slices.Timeline;

namespace ThePinkMile.Enigmatic.Slices.Topics;

/// <summary>A topic study cross-reference with its in-app resolution: when the link
/// target maps to an existing profile / machine / topic / timeline event the chip shows
/// the resolved label ("Profile: Marian Rejewski"); otherwise it stays a plain reference.</summary>
public sealed record ResolvedTopicLink(TopicLink Link, string? ResolvedLabel)
{
    public string DisplayLabel => ResolvedLabel ?? Link.Label;
    public bool IsResolvable => ResolvedLabel is not null;
}

/// <summary>
/// Educational Topics ("Learn") slice: the prepared topic studies from the
/// <c>src\Data\topics</c> content library, loaded through <see cref="IContentClient"/>
/// (Content REST API when reachable, embedded <c>Content/topics.json</c> seed
/// otherwise — ADR_CONTENT_API.md §7), rendered as reading cards with metadata,
/// sections, sources and deep-links to the Profiles / Configurations / Timeline
/// content where it exists.
/// Navigation wiring lives in the shell (a rail item + slice registration); this VM
/// exposes <see cref="RelatedLinkActivation"/> for the shell to hook once wired.
/// </summary>
public sealed partial class TopicsViewModel : ObservableObject
{
    /// <summary>Topic studies — embedded seed at startup, replaced by the Content REST
    /// API content when a client is injected and the refresh lands (ADR §7).</summary>
    [NotifyPropertyChangedFor(nameof(ResolvedRelated))]
    [ObservableProperty]
    private IReadOnlyList<TopicDoc> _topics = [];

    /// <summary>Profiles used to resolve "profile" deep-link chips; refreshed together
    /// with the topics so chips resolve against the same content source.</summary>
    private IReadOnlyList<LibraryProfile> _profiles = [];

    private readonly IContentClient? _content;

    /// <summary>Which link of the fallback chain last served the topic content.</summary>
    public ContentSource ContentSource { get; private set; } = ContentSource.Embedded;

    [ObservableProperty]
    private TopicDoc? _selected;

    partial void OnSelectedChanged(TopicDoc? value) => OnPropertyChanged(nameof(ResolvedRelated));

    /// <summary>
    /// Shell hook: invoked when the user activates a related-link chip. The shell owns
    /// navigation (SliceId routing) and is expected to wire profile/topic navigation
    /// here; unresolved links are inert.
    /// </summary>
    public Action<TopicLink>? RelatedLinkActivation { get; set; }

    /// <summary>Embedded-seed construction (tests, harness, offline floor).</summary>
    public TopicsViewModel()
    {
        Topics = TopicLibrary.Load();
        _profiles = ProfileLibrary.Load();
        Selected = Topics.FirstOrDefault();
    }

    /// <summary>Content-API construction (DI): seeds from the embedded corpus so the
    /// slice renders immediately, then refreshes topics + profiles from the Content
    /// REST API in the background. The refresh never throws (RestContentClient owns
    /// the fallback chain).</summary>
    public TopicsViewModel(IContentClient? content)
        : this()
    {
        _content = content;
        if (_content is not null)
        {
            _ = RefreshSafelyAsync();
        }
    }

    internal TopicsViewModel(IReadOnlyList<TopicDoc> topics)
    {
        Topics = topics;
        _profiles = ProfileLibrary.Load();
        Selected = topics.FirstOrDefault();
    }

    /// <summary>Pulls topics and profiles through the injected client and swaps them in,
    /// preserving the selected topic by id. No-op without a client. When the Content
    /// API is unavailable there is no fallback content (owner decision 2026-12-31):
    /// the source is marked Unavailable and the shell's degraded state takes over.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_content is null)
        {
            return;
        }

        var topicsRead = await _content.GetTopicsAsync(cancellationToken);
        if (topicsRead.Source != ContentSource.LiveApi)
        {
            ContentSource = ContentSource.Unavailable;
            return;
        }

        var profilesRead = await _content.GetProfilesAsync(cancellationToken);
        ContentSource = ContentSource.LiveApi;
        Apply(topicsRead.Items, profilesRead.Items);
    }

    private async Task RefreshSafelyAsync()
    {
        try
        {
            await RefreshAsync();
        }
        catch (Exception)
        {
            // Content stays on the embedded seed; never crash the slice over content.
        }
    }

    private void Apply(IReadOnlyList<TopicDoc> topics, IReadOnlyList<LibraryProfile> profiles)
    {
        var keepId = Selected?.Id;
        Topics = topics;
        _profiles = profiles;
        Selected = string.IsNullOrEmpty(keepId)
            ? topics.FirstOrDefault()
            : topics.FirstOrDefault(t => string.Equals(t.Id, keepId, StringComparison.OrdinalIgnoreCase))
              ?? topics.FirstOrDefault();
        OnPropertyChanged(nameof(ResolvedRelated));
    }

    /// <summary>Resolved deep-links for the selected topic (refreshed on selection).</summary>
    public IReadOnlyList<ResolvedTopicLink> ResolvedRelated
    {
        get
        {
            if (Selected is null)
            {
                return [];
            }

            return Selected.Related.Select(Resolve).ToList();
        }
    }

    /// <summary>Raised when a related-link chip is clicked (the view forwards it).</summary>
    public void ActivateRelatedLink(TopicLink link) => RelatedLinkActivation?.Invoke(link);

    private ResolvedTopicLink Resolve(TopicLink link)
    {
        string? resolved = link.Kind switch
        {
            "profile" => _profiles
                .FirstOrDefault(p => IdEquals(p.Id, link.Target)) is { } profile
                ? $"Profile: {profile.Name}"
                : null,
            "topic" => Topics
                .FirstOrDefault(t => IdEquals(t.Id, link.Target)) is { } topic
                ? $"Topic: {topic.Title}"
                : null,
            "configuration" => ConfigurationCatalog.All
                .FirstOrDefault(c => IdEquals(c.Id, link.Target)) is { } machine
                ? $"Machine: {machine.Name}"
                : null,
            "timeline" => ResolveTimelineEvent(link),
            _ => null,
        };

        return new ResolvedTopicLink(link, resolved);
    }

    /// <summary>
    /// Resolves a timeline deep-link to the single timeline event it targets, so the shell
    /// can select it after navigating (N-5, UX audit 2026-12-30 — the chip's label promises
    /// a specific event). Returns null for non-timeline links, links without a year, or
    /// ambiguous matches.
    /// </summary>
    public TimelineEvent? ResolveTimelineEventTarget(TopicLink link) =>
        link.Kind == "timeline" ? FindTimelineEvent(link) : null;

    /// <summary>Timeline events carry no slugs, so a timeline deep-link resolves by the
    /// year embedded in the link slug plus label-token overlap with event titles; only
    /// an unambiguous single match resolves (honest over speculative).</summary>
    private static string? ResolveTimelineEvent(TopicLink link) =>
        FindTimelineEvent(link) is { } evt ? $"Timeline: {evt.Title}" : null;

    private static TimelineEvent? FindTimelineEvent(TopicLink link)
    {
        var yearMatch = Regex.Match(link.Target, "(\\d{4})");
        if (!yearMatch.Success)
        {
            return null;
        }

        var year = int.Parse(yearMatch.Groups[1].Value);
        var tokens = link.Label
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(w => w.Length > 4)
            .Select(w => w.ToLowerInvariant())
            .ToList();

        var matches = TimelineEventsData.German
            .Concat(TimelineEventsData.AsiaPacific)
            .Concat(TimelineEventsData.Allied)
            .Where(e => e.Year == year && tokens.Any(t => e.Title.Contains(t, StringComparison.OrdinalIgnoreCase)))
            .GroupBy(e => e.Title)
            .Select(g => g.First())
            .ToList();

        return matches.Count == 1 ? matches[0] : null;
    }

    private static bool IdEquals(string left, string right) =>
        string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
}