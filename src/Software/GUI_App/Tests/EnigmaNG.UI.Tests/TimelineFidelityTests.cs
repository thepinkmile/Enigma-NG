using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Shapes;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Slices.Timeline;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Wireframe-05 timeline fidelity (WIREFRAME_FIDELITY_AUDIT GAP #2): right-side detail
/// pane, chip filters (All + theatres), the 7-dot zoom-level indicator, and zoom-tiered
/// markers (dots at low zoom, year labels mid zoom, titles at 60+ px/yr).
/// </summary>
[Trait("Slice", "Timeline")]
[Trait("Batch", "B6")]
public sealed class TimelineFidelityTests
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

    private static void Click(Button button) =>
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static void Click(ToggleButton toggle) =>
        toggle.RaiseEvent(new RoutedEventArgs(ToggleButton.ClickEvent));

    [AvaloniaFact]
    public void ZoomLevelIndex_Spans_The_Seven_Dots_Monotonically()
    {
        var vm = new TimelineViewModel();
        vm.PixelsPerYear = TimelineViewModel.MinPixelsPerYear;
        Assert.Equal(0, vm.ZoomLevelIndex);

        vm.PixelsPerYear = TimelineViewModel.MaxPixelsPerYear;
        Assert.Equal(TimelineViewModel.ZoomDotCount - 1, vm.ZoomLevelIndex);

        // Monotonic across the range.
        var previous = -1;
        for (var ppy = TimelineViewModel.MinPixelsPerYear; ppy <= TimelineViewModel.MaxPixelsPerYear; ppy += 2)
        {
            vm.PixelsPerYear = ppy;
            Assert.InRange(vm.ZoomLevelIndex, previous, TimelineViewModel.ZoomDotCount - 1);
            previous = vm.ZoomLevelIndex;
        }
    }

    [AvaloniaFact]
    public void ShowAllTheatres_Restores_Every_Track()
    {
        var vm = new TimelineViewModel();
        vm.ShowGerman = false;
        vm.ShowAsiaPacific = false;
        vm.ShowAllied = false;

        vm.ShowAllTheatres();

        Assert.True(vm.ShowGerman);
        Assert.True(vm.ShowAsiaPacific);
        Assert.True(vm.ShowAllied);
    }

    [AvaloniaFact]
    public void View_Renders_Seven_Zoom_Dots_And_Three_Theatre_Chips()
    {
        var (view, _, window) = ShowView();
        try
        {
            var dots = view.GetLogicalDescendants()
                .OfType<StackPanel>()
                .Single(p => p.Name == "ZoomDots");
            Assert.Equal(TimelineViewModel.ZoomDotCount, dots.Children.Count);

            // Three enabled theatre chips plus the disabled "Other" placeholder.
            var chips = view.GetLogicalDescendants().OfType<ToggleButton>().ToList();
            Assert.Equal(4, chips.Count);
            Assert.All(chips.Take(3), c => Assert.True(c.IsChecked));
            Assert.False(chips[3].IsEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void All_Chip_Restores_Tracks_And_Toggling_A_Chip_Filters_It()
    {
        var (view, vm, window) = ShowView();
        try
        {
            vm.ShowGerman = false;

            var allButton = view.GetLogicalDescendants()
                .OfType<Button>()
                .Single(b => (b.Content as string) == "◇ All");
            Click(allButton);
            Assert.True(vm.ShowGerman);

            // The theatre chip mirrors the VM flag and writes back (two-way IsChecked
            // binding). Toggling is driven by the VM here because ToggleButton's flip
            // happens in its protected pointer-release handler, not on the routed click.
            var germanChip = view.GetLogicalDescendants().OfType<ToggleButton>().First();
            Assert.True(germanChip.IsChecked);

            vm.ShowGerman = false;
            Dispatcher.UIThread.RunJobs();
            Assert.False(germanChip.IsChecked);

            germanChip.IsChecked = false;
            Assert.False(vm.ShowGerman);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Detail_Pane_Collapses_When_Nothing_Selected_And_Shows_The_Selection()
    {
        var (view, vm, window) = ShowView();
        try
        {
            var pane = view.GetLogicalDescendants()
                .OfType<Border>()
                .Single(b => b.Classes.Contains("panel"));

            // Owner feedback 2026-12-30: the timeline starts with nothing selected and the
            // pane is collapsed — no empty detail pane on the right.
            Assert.Null(vm.Selected);
            Assert.False(vm.HasSelection);
            Assert.False(pane.IsVisible);

            // Selecting an event opens the pane and renders the title.
            var next = vm.Allied[0];
            vm.Selected = next;
            Dispatcher.UIThread.RunJobs();
            Assert.True(vm.HasSelection);
            Assert.True(pane.IsVisible);
            Assert.Contains(view.GetLogicalDescendants().OfType<TextBlock>(),
                t => t.Text == next.Title);

            // Deselecting (e.g. a background press) collapses the pane again.
            vm.Selected = null;
            Dispatcher.UIThread.RunJobs();
            Assert.False(vm.HasSelection);
            Assert.False(pane.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Markers_Are_Tiered_By_Zoom_Level()
    {
        var (view, vm, window) = ShowView();
        try
        {
            // Low zoom: plain dots (single-element marker stacks).
            vm.PixelsPerYear = TimelineViewModel.MinPixelsPerYear;
            Dispatcher.UIThread.RunJobs();
            var lowMarkers = MarkerStacks();
            Assert.NotEmpty(lowMarkers);
            Assert.All(lowMarkers, stack => Assert.Single(stack.Children));

            // Mid zoom: year label + stem + dot.
            vm.PixelsPerYear = 30;
            Dispatcher.UIThread.RunJobs();
            Assert.All(MarkerStacks(), stack => Assert.Equal(3, stack.Children.Count));

            // Card zoom (>= 60 px/yr): the title joins the marker.
            vm.PixelsPerYear = 70;
            Dispatcher.UIThread.RunJobs();
            Assert.All(MarkerStacks(), stack => Assert.Equal(4, stack.Children.Count));

            IEnumerable<StackPanel> MarkerStacks() =>
                view.GetLogicalDescendants()
                    .OfType<Button>()
                    .Select(b => b.Content as StackPanel)
                    .OfType<StackPanel>();
        }
        finally
        {
            window.Close();
        }
    }
}
