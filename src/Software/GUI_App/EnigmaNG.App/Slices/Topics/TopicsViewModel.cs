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
/// Educational Topics ("Learn") slice: the six prepared topic studies from the
/// <c>src\Data\topics</c> content library (embedded via Content/topics.json and
/// TopicLibrary), rendered as reading cards with metadata, sections, sources and
/// deep-links to the Profiles / Configurations / Timeline content where it exists.
/// Navigation wiring lives in the shell (a rail item + slice registration); this VM
/// exposes <see cref="RelatedLinkActivation"/> for the shell to hook once wired.
/// </summary>
public sealed partial class TopicsViewModel : ObservableObject
{
    public IReadOnlyList<TopicDoc> Topics { get; }

    [ObservableProperty]
    private TopicDoc? _selected;

    partial void OnSelectedChanged(TopicDoc? value) => OnPropertyChanged(nameof(ResolvedRelated));

    /// <summary>
    /// Shell hook: invoked when the user activates a related-link chip. The shell owns
    /// navigation (SliceId routing) and is expected to wire profile/topic navigation
    /// here; unresolved links are inert.
    /// </summary>
    public Action<TopicLink>? RelatedLinkActivation { get; set; }

    public TopicsViewModel()
        : this(TopicLibrary.Load())
    {
    }

    internal TopicsViewModel(IReadOnlyList<TopicDoc> topics)
    {
        Topics = topics;
        Selected = topics.FirstOrDefault();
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
            "profile" => ProfileLibrary.Load()
                .FirstOrDefault(p => IdEquals(p.Id, link.Target)) is { } profile
                ? $"Profile: {profile.Name}"
                : null,
            "topic" => TopicLibrary.Load()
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