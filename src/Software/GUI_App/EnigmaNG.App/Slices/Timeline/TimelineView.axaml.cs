using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Timeline;

/// <summary>
/// Educational Timeline slice view (wireframe 05). The year ruler and the three theatre tracks
/// are laid out year-proportionally on <see cref="Canvas"/> surfaces; markers are built in code
/// so each can be positioned precisely via <see cref="Canvas.SetLeft"/> and made clickable.
/// Scroll conventions (owner feedback 2026-12-30): plain wheel / two-finger swipe pans along
/// the timeline, Ctrl+wheel or trackpad pinch zooms anchored at the cursor (the +/− buttons
/// also zoom), a visible horizontal scrollbar can be dragged, and a press on the timeline
/// background clears the selection. Markers and ruler rebuild on every zoom step.
/// </summary>
public partial class TimelineView : UserControl
{
    private static readonly IBrush GermanBrush = Brush.Parse("#C62828");
    private static readonly IBrush AsiaBrush = Brush.Parse("#E65100");
    private static readonly IBrush AlliedBrush = Brush.Parse("#1565C0");
    private static readonly IBrush RulerLine = Brush.Parse("#44506080");
    private static readonly IBrush AccentDotBrush = Brush.Parse("#FFB300");
    private static readonly IBrush UnfilledDotBrush = Brush.Parse("#6E9C8E");

    /// <summary>Below this scale the markers collapse to plain dots (wireframe legend:
    /// pin-level detail), above it they carry the year label, and at 60+ px/yr the
    /// title joins them (card level).</summary>
    private const double YearLabelZoomThreshold = 24;

    private bool _subscribed;
    private bool _canvasSubscribed;

    public TimelineView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not TimelineViewModel vm)
        {
            return;
        }

        if (!_subscribed)
        {
            vm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName is nameof(TimelineViewModel.PixelsPerYear) or nameof(TimelineViewModel.Selected))
                {
                    Rebuild(vm);
                }

                // Keyboard/list selection (UX audit N-3): when the selection arrives from the
                // event list (arrow keys) rather than a visible marker click, pan the timeline
                // so the selected event is inside the viewport.
                if (args.PropertyName == nameof(TimelineViewModel.Selected) && vm.Selected is { } selected)
                {
                    EnsureEventVisible(vm, selected);
                }
            };
            _subscribed = true;
        }

        // The tracks stretch to fill the available height, so markers must be re-centred
        // whenever a track canvas changes size (first layout, window resize, track toggles).
        if (!_canvasSubscribed)
        {
            void OnTrackSize(object? s, SizeChangedEventArgs e) => Rebuild(vm);
            GermanTrack.SizeChanged += OnTrackSize;
            AsiaTrack.SizeChanged += OnTrackSize;
            AlliedTrack.SizeChanged += OnTrackSize;
            _canvasSubscribed = true;
        }

        Rebuild(vm);
    }

    private void Rebuild(TimelineViewModel vm)
    {
        BuildRuler(vm);
        BuildTrack(vm, GermanTrack, vm.German, GermanBrush);
        BuildTrack(vm, AsiaTrack, vm.AsiaPacific, AsiaBrush);
        BuildTrack(vm, AlliedTrack, vm.Allied, AlliedBrush);
        BuildZoomDots(vm);
    }

    /// <summary>"All" theatre chip (wireframe 05): switch every theatre back on.</summary>
    private void OnFilterAll(object? sender, RoutedEventArgs e)
    {
        if (DataContext is TimelineViewModel vm)
        {
            vm.ShowAllTheatres();
        }
    }

    /// <summary>The wireframe 05 zoom-level indicator: seven dots beside the −/+ buttons,
    /// filled up to the current <see cref="TimelineViewModel.ZoomLevelIndex"/>.</summary>
    private void BuildZoomDots(TimelineViewModel vm)
    {
        ZoomDots.Children.Clear();
        for (var i = 0; i < TimelineViewModel.ZoomDotCount; i++)
        {
            var filled = i <= vm.ZoomLevelIndex;
            var dot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = filled ? AccentDotBrush : Brushes.Transparent,
                Stroke = filled ? AccentDotBrush : UnfilledDotBrush,
                StrokeThickness = 1,
            };
            ZoomDots.Children.Add(dot);
        }
    }

    private void BuildRuler(TimelineViewModel vm)
    {
        RulerCanvas.Children.Clear();
        foreach (var tick in vm.Ticks)
        {
            var line = new Border
            {
                Width = 1,
                Height = 8,
                Background = RulerLine,
            };
            Canvas.SetLeft(line, tick.LeftOffset + 20);
            Canvas.SetTop(line, 16);
            RulerCanvas.Children.Add(line);

            var label = new TextBlock
            {
                Text = tick.Year.ToString(),
                FontSize = 9,
                Opacity = 0.6,
            };
            Canvas.SetLeft(label, tick.LeftOffset + 12);
            Canvas.SetTop(label, 1);
            RulerCanvas.Children.Add(label);
        }
    }

    private static void BuildTrack(TimelineViewModel vm, Canvas canvas, IReadOnlyList<TimelineEvent> events, IBrush color)
    {
        canvas.Children.Clear();

        // Centre the marker row vertically in whatever height the stretched track has.
        // Marker tiers (wireframe 05 legend): dots at low zoom, year + stem mid zoom,
        // and year + title cards once the axis is wide enough.
        var height = canvas.Height > 0 ? canvas.Height : 84;
        var withTitles = vm.PixelsPerYear >= 60;
        var withYears = vm.PixelsPerYear >= YearLabelZoomThreshold;
        var markerHeight = withTitles ? 78 : withYears ? 44 : 20;
        var markerTop = Math.Max(4, (height - markerHeight) / 2);

        // Baseline for the track.
        var baseline = new Border
        {
            Height = 2,
            Width = vm.TrackWidth - 40,
            Background = color,
            Opacity = 0.35,
        };
        Canvas.SetLeft(baseline, 20);
        Canvas.SetTop(baseline, height / 2 - 1);
        canvas.Children.Add(baseline);

        foreach (var evt in events)
        {
            var marker = BuildMarker(vm, evt, color);
            Canvas.SetLeft(marker, (evt.Year - TimelineViewModel.StartYear) * vm.PixelsPerYear + 8);
            Canvas.SetTop(marker, markerTop);
            canvas.Children.Add(marker);
        }
    }

    /// <summary>Zooms the year axis by <paramref name="factor"/>, keeping the world year under
    /// <paramref name="pointerX"/> (viewport-relative) fixed. The VM computes the clamped
    /// scale + offset (<see cref="TimelineViewModel.ZoomAnchored"/>) so zooming out at the
    /// edges can never collapse the events or fling the content off-screen.</summary>
    private void ZoomAt(double factor, double pointerX)
    {
        if (DataContext is not TimelineViewModel vm)
        {
            return;
        }

        var outcome = vm.ZoomAnchored(factor, pointerX, TimelineScroll.Bounds.Width, TimelineScroll.Offset.X);
        if (Math.Abs(outcome.PixelsPerYear - vm.PixelsPerYear) < 1e-9)
        {
            return;
        }

        vm.PixelsPerYear = outcome.PixelsPerYear; // raises PropertyChanged → Rebuild
        TimelineScroll.Offset = new Vector(outcome.OffsetX, TimelineScroll.Offset.Y);
    }

    /// <summary>Pans the timeline (clamped to the track bounds) until <paramref name="evt"/>'s
    /// marker sits inside the viewport. No-op when the marker is already visible.</summary>
    private void EnsureEventVisible(TimelineViewModel vm, TimelineEvent evt)
    {
        var markerX = (evt.Year - TimelineViewModel.StartYear) * vm.PixelsPerYear;
        var viewport = TimelineScroll.Bounds.Width;
        if (viewport <= 0)
        {
            return;
        }

        var offset = TimelineScroll.Offset.X;
        if (markerX < offset)
        {
            offset = markerX - 24; // small left margin so the marker isn't flush with the edge
        }
        else if (markerX > offset + viewport - 40)
        {
            offset = markerX - viewport + 40;
        }

        var maxOffset = Math.Max(0, vm.TrackWidth - viewport);
        TimelineScroll.Offset = new Vector(Math.Clamp(offset, 0, maxOffset), TimelineScroll.Offset.Y);
    }

    /// <summary>Pixels of timeline pan per unit of wheel / trackpad delta.</summary>
    private const double PanPixelsPerDelta = 0.5;

    private void OnTimelineWheel(object? sender, PointerWheelEventArgs e)
    {
        if (DataContext is not TimelineViewModel vm)
        {
            return;
        }

        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            // Ctrl+wheel — and trackpad pinch, which arrives as Ctrl+wheel — is the only
            // wheel gesture that zooms, anchored at the cursor.
            var outcome = vm.ZoomAnchored(
                e.Delta.Y > 0 ? 1.2 : 1 / 1.2,
                e.GetPosition(TimelineScroll).X,
                TimelineScroll.Bounds.Width,
                TimelineScroll.Offset.X);
            if (Math.Abs(outcome.PixelsPerYear - vm.PixelsPerYear) >= 1e-9)
            {
                vm.PixelsPerYear = outcome.PixelsPerYear;
                TimelineScroll.Offset = new Vector(outcome.OffsetX, TimelineScroll.Offset.Y);
            }

            e.Handled = true;
            return;
        }

        // Plain wheel / two-finger swipe pans along the timeline instead of zooming
        // (owner feedback 2026-12-30: a vertical swipe used to zoom, and a horizontal
        // swipe at the edges zoomed out and collapsed the events). Both delta axes feed
        // the horizontal pan; the offset stays clamped to the track bounds.
        var maxOffset = Math.Max(0, vm.TrackWidth - TimelineScroll.Bounds.Width);
        var pan = -(e.Delta.X + e.Delta.Y) * PanPixelsPerDelta;
        if (Math.Abs(pan) > 1e-9)
        {
            TimelineScroll.Offset = new Vector(Math.Clamp(TimelineScroll.Offset.X + pan, 0, maxOffset), 0);
        }

        e.Handled = true;
    }

    private void OnTimelinePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // Owner feedback 2026-12-30: pressing anywhere on the timeline that is not a marker
        // (or scrollbar chrome) clears the current selection.
        if (!ShouldPreserveSelectionOnPress(e.Source) && DataContext is TimelineViewModel vm)
        {
            vm.Selected = null;
        }
    }

    /// <summary>True when a pointer press landed on an event marker button or on scrollbar
    /// chrome — neither may clear the selection; everything else on the timeline is
    /// background. Walks the logical tree so hits on a marker's innards (dot, year label,
    /// title) count as marker hits.</summary>
    public static bool ShouldPreserveSelectionOnPress(object? source)
    {
        for (var node = source as ILogical; node is not null; node = node.GetLogicalParent())
        {
            if (node is Button or ScrollBar)
            {
                return true;
            }
        }

        return false;
    }

    private void OnZoomIn(object? sender, RoutedEventArgs e) => ZoomAt(1.25, TimelineScroll.Bounds.Width / 2);

    private void OnZoomOut(object? sender, RoutedEventArgs e) => ZoomAt(1 / 1.25, TimelineScroll.Bounds.Width / 2);

    private void OnZoomReset(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not TimelineViewModel vm)
        {
            return;
        }

        vm.PixelsPerYear = TimelineViewModel.MinPixelsPerYear;
        TimelineScroll.Offset = new Vector(0, TimelineScroll.Offset.Y);
    }

    private static Button BuildMarker(TimelineViewModel vm, TimelineEvent evt, IBrush color)
    {
        var dot = new Ellipse
        {
            Width = 12,
            Height = 12,
            Fill = color,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
        };

        var stack = new StackPanel { Spacing = 2 };

        if (vm.PixelsPerYear >= YearLabelZoomThreshold)
        {
            // Year label + stem above the dot (mid zoom and up).
            var year = new TextBlock
            {
                Text = evt.Year.ToString(),
                FontSize = 10,
                FontWeight = FontWeight.Bold,
                Foreground = color,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            };

            var stem = new Border
            {
                Width = 2,
                Height = 14,
                Background = color,
                Opacity = 0.5,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            };

            stack.Children.Add(year);
            stack.Children.Add(stem);
            stack.Children.Add(dot);
        }
        else
        {
            // Low zoom: the marker is a plain dot (wireframe legend "pin" level) so a
            // century of events doesn't smear into unreadable labels.
            stack.Children.Add(dot);
        }

        // When zoomed in, show the event title under the marker (wireframe 05 cards).
        if (vm.PixelsPerYear >= 60)
        {
            var title = new TextBlock
            {
                Text = evt.Title,
                FontSize = 8,
                Foreground = Brush.Parse("#B0BEC5"),
                Width = 96,
                MaxLines = 2,
                TextTrimming = TextTrimming.CharacterEllipsis,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            };
            stack.Children.Add(title);
        }

        var isSelected = vm.Selected == evt;
        var marker = new Button
        {
            Content = stack,
            Background = isSelected ? Brush.Parse("#3DFFB300") : Brushes.Transparent,
            BorderBrush = isSelected ? Brush.Parse("#FFB300") : null,
            BorderThickness = new Thickness(isSelected ? 1 : 0),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(4),
        };
        ToolTip.SetTip(marker, evt.Title);
        // Screen-reader name for the Canvas marker (UX audit N-3: shapes carried no name).
        AutomationProperties.SetName(marker, $"{evt.Year} — {evt.Title}");
        marker.Click += (_, _) => vm.Selected = evt;
        return marker;
    }
}