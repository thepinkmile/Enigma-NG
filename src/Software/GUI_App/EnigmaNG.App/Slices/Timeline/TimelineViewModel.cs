using CommunityToolkit.Mvvm.ComponentModel;

namespace ThePinkMile.Enigmatic.Slices.Timeline;

/// <summary>Theatre a timeline event belongs to (drives track + colour).</summary>
public enum Theater
{
    German,
    AsiaPacific,
    Allied,
}

/// <summary>One event on the timeline.</summary>
/// <param name="Year">Era year (1918–1952).</param>
/// <param name="Title">Short event title.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
/// <param name="Theater">Track / colour grouping.</param>
/// <param name="Image">Embedded period photograph (Assets/Images) or null.</param>
/// <param name="ImageCaption">Photo caption for the detail pane.</param>
/// <param name="ImageAttribution">Licence attribution line for the detail pane.</param>
public sealed record TimelineEvent(
    int Year,
    string Title,
    string Description,
    Theater Theater,
    string? Image = null,
    string? ImageCaption = null,
    string? ImageAttribution = null);

/// <summary>A year tick on the shared ruler.</summary>
public sealed record RulerTick(int Year, double LeftOffset);

/// <summary>
/// Educational Timeline slice (wireframe 05): three horizontal, left-to-right ruler-style
/// timelines (top = German, middle = Asian/Pacific, bottom = Allied) over a shared 1918–2025
/// year axis (the axis now carries the post-war Ultra/Turing-rehabilitation legacy events),
/// with theatre filters and an event detail pane. Milestones are curated from the
/// <c>src\Data</c> content library; the full runtime-integration plan is in
/// <c>TASK_LOG/CONTENT_INTEGRATION.md</c>.
/// </summary>
public sealed partial class TimelineViewModel : ObservableObject
{
    public const int StartYear = 1918;
    public const int EndYear = 2025;
    public const double MinPixelsPerYear = 12;
    public const double MaxPixelsPerYear = 120;

    /// <summary>Number of zoom-level indicator dots shown next to the zoom buttons
    /// (wireframe 05: ●●●●○○○ style level indicator).</summary>
    public const int ZoomDotCount = 7;

    /// <summary>Horizontal scale of the year axis; wheel/buttons zoom this. The setter
    /// clamps to [MinPixelsPerYear, MaxPixelsPerYear] and raises the dependents.</summary>
    private double _pixelsPerYear = 30;

    public double PixelsPerYear
    {
        get => _pixelsPerYear;
        set
        {
            var clamped = Math.Clamp(value, MinPixelsPerYear, MaxPixelsPerYear);
            if (Math.Abs(_pixelsPerYear - clamped) < 1e-9)
            {
                return;
            }

            _pixelsPerYear = clamped;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TrackWidth));
            OnPropertyChanged(nameof(Ticks));
            OnPropertyChanged(nameof(ZoomLevelIndex));
        }
    }

    /// <summary>Current zoom level as an index into the <see cref="ZoomDotCount"/> dot
    /// indicator (0 = most zoomed out, ZoomDotCount-1 = most zoomed in), mapped on a
    /// logarithmic scale so each step feels like one "notch" of zoom.</summary>
    public int ZoomLevelIndex
    {
        get
        {
            var t = (Math.Log(PixelsPerYear) - Math.Log(MinPixelsPerYear)) /
                    (Math.Log(MaxPixelsPerYear) - Math.Log(MinPixelsPerYear));
            return (int)Math.Round(Math.Clamp(t, 0, 1) * (ZoomDotCount - 1));
        }
    }

    /// <summary>Track width so the ruler scrolls horizontally; grows with zoom.</summary>
    public double TrackWidth => (EndYear - StartYear) * PixelsPerYear + 60;

    /// <summary>Bindable "Full range: 1918—1952" caption (const years are not bindable).</summary>
    public string RangeLabel => $"Full range: {StartYear}—{EndYear}";

    /// <summary>Shared year ruler ticks; every 2 years, or every year when zoomed in.</summary>
    public IReadOnlyList<RulerTick> Ticks => BuildTicks(PixelsPerYear, PixelsPerYear >= 60 ? 1 : 2);

    [ObservableProperty] private TimelineEvent? _selected;
    [ObservableProperty] private bool _showGerman = true;
    [ObservableProperty] private bool _showAsiaPacific = true;
    [ObservableProperty] private bool _showAllied = true;

    /// <summary>Events on the visible theatre tracks, year-ordered — drives the keyboard-accessible
    /// event list rail (Map slice's ListBox pattern, UX audit N-3). The ListBox binds its
    /// SelectedItem to <see cref="Selected"/>, so arrow-key browsing of the list selects events
    /// exactly like clicking a canvas marker.</summary>
    public IReadOnlyList<TimelineEvent> VisibleEventList =>
        [.. German.Where(e => ShowGerman)
            .Concat(AsiaPacific.Where(e => ShowAsiaPacific))
            .Concat(Allied.Where(e => ShowAllied))
            .OrderBy(e => e.Year)];

    private void RaiseListDependents()
    {
        OnPropertyChanged(nameof(VisibleEventList));

        // Keep the selection meaningful (Map slice pattern): when the current event's track is
        // filtered out, fall back to the first visible event — or clear when none remain.
        if (Selected is not null && !VisibleEventList.Contains(Selected))
        {
            Selected = VisibleEventList.FirstOrDefault();
        }
    }

    partial void OnShowGermanChanged(bool value) => RaiseListDependents();

    partial void OnShowAsiaPacificChanged(bool value) => RaiseListDependents();

    partial void OnShowAlliedChanged(bool value) => RaiseListDependents();

    /// <summary>True when an event is selected. The detail pane collapses entirely while
    /// this is false (owner feedback 2026-12-30: no empty pane on the right).</summary>
    public bool HasSelection => Selected is not null;

    partial void OnSelectedChanged(TimelineEvent? value) => OnPropertyChanged(nameof(HasSelection));

    public IReadOnlyList<TimelineEvent> German { get; } = TimelineEventsData.German;

    public IReadOnlyList<TimelineEvent> AsiaPacific { get; } = TimelineEventsData.AsiaPacific;

    public IReadOnlyList<TimelineEvent> Allied { get; } = TimelineEventsData.Allied;

    /// <summary>Result of an anchored zoom step: the clamped scale plus the horizontal
    /// scroll offset that keeps the anchor year under the pointer.</summary>
    public readonly record struct ZoomOutcome(double PixelsPerYear, double OffsetX);

    /// <summary>
    /// Computes a zoom step anchored at <paramref name="anchorViewportX"/> (viewport-relative).
    /// The scale is clamped to [<see cref="MinPixelsPerYear"/>, <see cref="MaxPixelsPerYear"/>]
    /// and the resulting scroll offset is clamped to the track bounds, so zooming out at
    /// either edge can never fling the content off-screen or collapse the events past the
    /// end of the axis (owner feedback 2026-12-30: edge zoom-out used to smear the markers).
    /// </summary>
    public ZoomOutcome ZoomAnchored(double factor, double anchorViewportX, double viewportWidth, double currentOffsetX)
    {
        var old = PixelsPerYear;
        var next = Math.Clamp(old * factor, MinPixelsPerYear, MaxPixelsPerYear);
        if (Math.Abs(next - old) < 1e-6)
        {
            return new ZoomOutcome(old, currentOffsetX);
        }

        var yearAtCursor = StartYear + (currentOffsetX + anchorViewportX) / old;
        var trackWidth = (EndYear - StartYear) * next + 60;
        var maxOffset = Math.Max(0, trackWidth - viewportWidth);
        var offset = Math.Clamp((yearAtCursor - StartYear) * next - anchorViewportX, 0, maxOffset);
        return new ZoomOutcome(next, offset);
    }

    /// <summary>"All" chip action (wireframe 05 filter row): switch every theatre back on.</summary>
    public void ShowAllTheatres()
    {
        ShowGerman = true;
        ShowAsiaPacific = true;
        ShowAllied = true;
    }

    public IEnumerable<TimelineEvent> VisibleEvents(Theater theater) => theater switch
    {
        Theater.German when ShowGerman => German,
        Theater.AsiaPacific when ShowAsiaPacific => AsiaPacific,
        Theater.Allied when ShowAllied => Allied,
        _ => Array.Empty<TimelineEvent>(),
    };

    private static IReadOnlyList<RulerTick> BuildTicks(double pixelsPerYear, int interval)
    {
        var ticks = new List<RulerTick>();
        for (var year = StartYear; year <= EndYear; year += interval)
        {
            ticks.Add(new RulerTick(year, (year - StartYear) * pixelsPerYear));
        }

        return ticks;
    }
}