using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Slices.Timeline;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner-feedback 2026-12-30 scroll/selection UX: the anchored-zoom clamps (edge zoom-out
/// can no longer fling or collapse the events), the always-visible draggable horizontal
/// scrollbar, and the background-press deselect targeting (marker/scrollbar presses keep
/// the selection, everything else clears it).
/// </summary>
[Trait("Slice", "Timeline")]
[Trait("Batch", "B6")]
public sealed class TimelineInteractionTests
{
    private static (TimelineView View, TimelineViewModel Vm, Window Window) ShowView()
    {
        var vm = new TimelineViewModel();
        var view = new TimelineView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, vm, window);
    }

    [AvaloniaFact]
    public void Horizontal_Scrollbar_Is_Always_Visible()
    {
        var (view, _, window) = ShowView();
        try
        {
            var scroll = view.GetLogicalDescendants()
                .OfType<ScrollViewer>()
                .Single(sv => sv.Name == "TimelineScroll");
            Assert.Equal(ScrollBarVisibility.Visible, scroll.HorizontalScrollBarVisibility);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void ZoomAnchored_Keeps_The_Anchor_Year_Under_The_Pointer()
    {
        var vm = new TimelineViewModel { PixelsPerYear = 30 };
        const double viewportWidth = 800, anchor = 250, offset = 400;

        var outcome = vm.ZoomAnchored(1.5, anchor, viewportWidth, offset);

        Assert.Equal(45, outcome.PixelsPerYear);
        var yearBefore = TimelineViewModel.StartYear + (offset + anchor) / 30;
        var yearAfter = TimelineViewModel.StartYear + (outcome.OffsetX + anchor) / outcome.PixelsPerYear;
        Assert.Equal(yearBefore, yearAfter, 6);
    }

    [AvaloniaFact]
    public void ZoomAnchored_Clamps_Scale_And_Offset_At_The_Edges()
    {
        var vm = new TimelineViewModel { PixelsPerYear = TimelineViewModel.MinPixelsPerYear };

        // Zooming out at min scale is a no-op: the offset stays put (no edge collapse).
        var noop = vm.ZoomAnchored(1 / 1.2, 0, 800, 0);
        Assert.Equal(TimelineViewModel.MinPixelsPerYear, noop.PixelsPerYear);
        Assert.Equal(0, noop.OffsetX);

        // A hard zoom-out from the right edge lands on the min scale with the offset
        // clamped inside the (shrunken) track bounds.
        vm.PixelsPerYear = 60;
        var edge = vm.ZoomAnchored(1 / 100, 800, 800, Math.Max(0, vm.TrackWidth - 800));
        Assert.Equal(TimelineViewModel.MinPixelsPerYear, edge.PixelsPerYear);
        Assert.InRange(edge.OffsetX, 0, Math.Max(0, vm.TrackWidth - 800));

        // Zooming in at the left edge keeps 1918 pinned under the pointer (offset stays 0).
        vm.PixelsPerYear = 30;
        var left = vm.ZoomAnchored(2, 0, 800, 0);
        Assert.Equal(60, left.PixelsPerYear);
        Assert.Equal(0, left.OffsetX);
    }

    [AvaloniaFact]
    public void Marker_Presses_Preserve_Selection_Background_Presses_Clear_It()
    {
        var (view, vm, window) = ShowView();
        try
        {
            vm.Selected = vm.German[0];
            Dispatcher.UIThread.RunJobs();

            // The marker button and its innards (dot / label) all count as marker hits.
            var marker = view.GetLogicalDescendants()
                .OfType<Button>()
                .First(b => (b.Content as StackPanel) is not null);
            var dot = Assert.IsType<Ellipse>(Assert.Single(
                ((StackPanel)marker.Content!).Children.OfType<Ellipse>()));
            Assert.True(TimelineView.ShouldPreserveSelectionOnPress(marker));
            Assert.True(TimelineView.ShouldPreserveSelectionOnPress(dot));

            // Ruler ticks and other timeline background clear the selection instead.
            // (First(): a 1918 marker year label may share the text at mid zoom.)
            var rulerTick = view.GetLogicalDescendants()
                .OfType<TextBlock>()
                .First(t => t.Text == TimelineViewModel.StartYear.ToString());
            Assert.False(TimelineView.ShouldPreserveSelectionOnPress(rulerTick));
            Assert.False(TimelineView.ShouldPreserveSelectionOnPress(null));

            // Scrollbar chrome never clears the selection (dragging it shouldn't deselect).
            var scrollBar = view.GetLogicalDescendants().OfType<ScrollBar>().FirstOrDefault();
            if (scrollBar is not null)
            {
                Assert.True(TimelineView.ShouldPreserveSelectionOnPress(scrollBar));
            }
        }
        finally
        {
            window.Close();
        }
    }
}
