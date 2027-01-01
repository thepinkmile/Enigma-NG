using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThePinkMile.Enigmatic.Slices.Configurations;
using ThePinkMile.Enigmatic.Slices.Profiles;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner feedback A10/A11 (2026-12-31): the Profiles portrait bar and the Configurations
/// photo bar showed the resize cursor but could not resize.
///
/// Root causes (Avalonia 12 GridSplitter, empirically probed):
///  - Configurations: the photo/splitter lived in a two-row grid with the splitter in the
///    LAST row. The default ResizeBehavior (BasedOnAlignment → stretch/stretch →
///    PreviousAndNext) then looks for a "next" row that does not exist, so
///    SetupDefinitionsToResize() silently fails and every drag is inert. The pane is now a
///    four-row grid (header / photo / splitter / rest) with explicit
///    ResizeDirection=Rows + ResizeBehavior=PreviousAndNext, so the pair is the bound photo
///    track and the real content row below it.
///  - Profiles: same default-dependent wiring (Auto direction via a bounds-aspect heuristic,
///    PreviousAndNext by luck of there being a third column). Now pinned explicitly to
///    ResizeDirection=Columns + ResizeBehavior=PreviousAndNext (columns 0 ↔ 2).
///  - Caution encoded by these tests: the splitter must never share its own track with the
///    resize pair (PreviousAndCurrent): the algorithm floors the pair's min at the
///    splitter's own rendered height, capping growth at ~3px per drag.
///
/// Drag harness: raises the Thumb.DragStarted/DragDelta/DragCompleted routed events the
/// same way Avalonia's own GridSplitterTests do — the GridSplitter IS a Thumb and resizes
/// off those events; headless has no real pointer.
/// </summary>
[Trait("Slice", "Configurations")]
[Trait("Batch", "B7")]
public sealed class GridSplitterResizeTests
{
    private static void ForceLayout(Control control, double width, double height)
    {
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    private static void Drag(GridSplitter splitter, double dx, double dy)
    {
        splitter.RaiseEvent(new VectorEventArgs { RoutedEvent = Thumb.DragStartedEvent, Vector = new Vector(0, 0) });
        splitter.RaiseEvent(new VectorEventArgs { RoutedEvent = Thumb.DragDeltaEvent, Vector = new Vector(dx, dy) });
        splitter.RaiseEvent(new VectorEventArgs { RoutedEvent = Thumb.DragCompletedEvent, Vector = new Vector(dx, dy) });
        Dispatcher.UIThread.RunJobs();
    }

    private static (ConfigurationsView View, ConfigurationsViewModel Vm, Window Window) ShowConfigurations()
    {
        var vm = new ConfigurationsViewModel();
        var view = new ConfigurationsView { DataContext = vm };
        var window = new Window { Content = view, Width = 900, Height = 700 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        ForceLayout(view, 900, 700);
        return (view, vm, window);
    }

    private static (ProfilesView View, ProfilesViewModel Vm, Window Window) ShowProfiles()
    {
        var vm = new ProfilesViewModel();
        var view = new ProfilesView { DataContext = vm };
        var window = new Window { Content = view, Width = 900, Height = 700 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        ForceLayout(view, 900, 700);
        return (view, vm, window);
    }

    [AvaloniaFact]
    public void Configurations_Photo_Splitter_Grows_And_Shrinks_The_Photo_Row()
    {
        var (view, vm, window) = ShowConfigurations();
        try
        {
            Assert.True(vm.HasPhoto, "the default configuration carries a period photograph");
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            var grid = (Grid)splitter.Parent!;

            var before = vm.PhotoTrackHeight.Value;
            Drag(splitter, 0, 40);
            Assert.True(vm.PhotoTrackHeight.Value >= before + 39,
                $"dragging the bar down 40px should grow the photo row (was {before}, now {vm.PhotoTrackHeight.Value})");
            Assert.Equal(vm.PhotoTrackHeight.Value, grid.RowDefinitions[1].ActualHeight, 1);

            Drag(splitter, 0, -100);
            Assert.True(vm.PhotoTrackHeight.Value < before,
                $"dragging the bar up should shrink the photo row (now {vm.PhotoTrackHeight.Value})");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Configurations_Photo_Splitter_Honours_The_Vm_Clamp()
    {
        var (view, vm, window) = ShowConfigurations();
        try
        {
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            // Each drag grows at most to the neighbour row's height, so drag repeatedly
            // to force the VM ceiling/floor to engage.
            for (var i = 0; i < 4; i++)
            {
                Drag(splitter, 0, 5000);
            }

            Assert.True(vm.PhotoTrackHeight.Value <= 900,
                $"photo height must clamp at MaxPhotoHeight 900 (got {vm.PhotoTrackHeight.Value})");
            Drag(splitter, 0, -10000);
            Assert.True(vm.PhotoTrackHeight.Value >= 120,
                $"photo height must clamp at MinPhotoHeight 120 (got {vm.PhotoTrackHeight.Value})");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Configurations_PhotoLess_Selection_Collapses_The_Photo_Track()
    {
        var (view, vm, window) = ShowConfigurations();
        try
        {
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            var grid = (Grid)splitter.Parent!;
            var photoLess = vm.Configurations.First(c => string.IsNullOrEmpty(c.Photo));
            vm.Selected = photoLess;
            Dispatcher.UIThread.RunJobs();
            ForceLayout(view, 900, 700);

            Assert.False(vm.HasPhoto);
            Assert.False(splitter.IsVisible, "no bar without a photograph to resize");
            Assert.Equal(0, vm.PhotoTrackHeight.Value);
            // The photo track is pane-grid row 1 (header / photo / splitter / rest).
            Assert.True(grid.RowDefinitions[1].ActualHeight <= 1,
                $"the bound photo track must collapse to ~0 for a photo-less configuration (got {grid.RowDefinitions[1].ActualHeight})");

            // And back: selecting a configuration WITH a photo restores a usable track.
            vm.Selected = vm.Configurations.First(c => !string.IsNullOrEmpty(c.Photo));
            Dispatcher.UIThread.RunJobs();
            ForceLayout(view, 900, 700);
            Assert.True(vm.PhotoTrackHeight.Value >= 120);
            Assert.True(grid.RowDefinitions[1].ActualHeight >= 119,
                $"re-selecting a photo configuration must restore the track (got {grid.RowDefinitions[1].ActualHeight})");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Profiles_Portrait_Splitter_Grows_And_Shrinks_The_Portrait_Column()
    {
        var (view, vm, window) = ShowProfiles();
        try
        {
            Assert.True(vm.HasImage, "the default profile carries a portrait");
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            var grid = (Grid)splitter.Parent!;

            var before = vm.PhotoTrackWidth.Value;
            Drag(splitter, 40, 0);
            Assert.True(vm.PhotoTrackWidth.Value >= before + 39,
                $"dragging the bar right 40px should grow the portrait column (was {before}, now {vm.PhotoTrackWidth.Value})");
            Assert.Equal(vm.PhotoTrackWidth.Value, grid.ColumnDefinitions[0].ActualWidth, 1);

            Drag(splitter, -50, 0);
            Assert.True(vm.PhotoTrackWidth.Value < before,
                $"dragging the bar left should shrink the portrait column (now {vm.PhotoTrackWidth.Value})");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void Profiles_Portrait_Splitter_Honours_The_Vm_Clamp()
    {
        // Wide window: the content column has enough slack that a single drag can reach
        // (and overshoot) the VM ceiling, so the clamp is genuinely exercised.
        var vm = new ProfilesViewModel();
        var view = new ProfilesView { DataContext = vm };
        var window = new Window { Content = view, Width = 1600, Height = 700 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            ForceLayout(view, 1600, 700);
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            Drag(splitter, 5000, 0);
            Assert.True(vm.PhotoTrackWidth.Value <= 560,
                $"portrait width must clamp at MaxPhotoTrackWidth 560 (got {vm.PhotoTrackWidth.Value})");
            Drag(splitter, -10000, 0);
            Assert.True(vm.PhotoTrackWidth.Value >= 96,
                $"portrait width must clamp at MinPhotoTrackWidth 96 (got {vm.PhotoTrackWidth.Value})");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void GridSplitters_Render_The_3D_Bevel_Template()
    {
        // Owner feedback B2: the bar must be a 3D bevel (light top/left edge, dark
        // bottom/right edge on the palette face), not the old flat RailBg rectangle.
        var (view, _, window) = ShowConfigurations();
        try
        {
            var splitter = view.GetLogicalDescendants().OfType<GridSplitter>().Single();
            var borders = splitter.GetVisualDescendants().OfType<Border>().ToList();
            Assert.NotEmpty(borders);

            var face = (IBrush)Application.Current!.Resources["SplitterFace"]!;
            var light = (IBrush)Application.Current.Resources["SplitterBevelLight"]!;
            var dark = (IBrush)Application.Current.Resources["SplitterBevelDark"]!;

            Assert.Contains(borders, b => ReferenceEquals(b.Background, face));
            Assert.Contains(borders, b => ReferenceEquals(b.BorderBrush, light));
            Assert.Contains(borders, b => ReferenceEquals(b.BorderBrush, dark));
            Assert.DoesNotContain(borders, b => ReferenceEquals(b.Background, (IBrush)Application.Current.Resources["RailBg"]!));
        }
        finally { window.Close(); }
    }
}
