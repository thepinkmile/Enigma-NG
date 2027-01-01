using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// UX audit N-8 / N-9 regression tests for the Map slice:
/// (1) the theatre filter chips are ToggleButtons whose checked state mirrors the
/// single-select <see cref="MapViewModel.TheatreFilter"/> (the same checked visual family
/// the Timeline slice uses), and (2) the standardised scroll convention — plain wheel /
/// two-finger swipe pans the camera (flat) or rotates the sphere (globe) while only
/// Ctrl+wheel zooms (covered by the existing <c>WheelZoomForTest</c> hand-off tests).
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapGestureConsistencyTests
{
    private static (MapView View, Window Window, MapViewModel Vm) ShowMap()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        return (view, window, vm);
    }

    // ---- N-8: theatre chips carry a checked state that mirrors the filter ----

    [AvaloniaFact]
    public void Theatre_Chips_Are_ToggleButtons_That_Mirror_The_Active_Filter()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            ToggleButton Chip(string name) =>
                view.GetLogicalDescendants().OfType<ToggleButton>().Single(t => t.Name == name);

            Assert.Equal("All", vm.TheatreFilter);

            // Initial state: "All" filter — no theatre chip checked.
            Assert.False(Chip("ChipGerman").IsChecked);
            Assert.False(Chip("ChipAllied").IsChecked);

            // VM-side filter change moves the checked state (e.g. list-driven filter).
            vm.TheatreFilter = "German";
            Assert.True(Chip("ChipGerman").IsChecked);
            Assert.False(Chip("ChipAsiaPacific").IsChecked);
            Assert.False(Chip("ChipAllied").IsChecked);
            Assert.False(Chip("ChipOther").IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Clicking_A_Chip_Sets_The_Filter_And_Exactly_One_Chip_Stays_Checked()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            ToggleButton Chip(string name) =>
                view.GetLogicalDescendants().OfType<ToggleButton>().Single(t => t.Name == name);

            // Click the Allied chip: Avalonia toggles IsChecked before Click fires; the
            // code-behind re-syncs so exactly the clicked chip ends up checked.
            Chip("ChipAllied").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("Allied", vm.TheatreFilter);
            Assert.True(Chip("ChipAllied").IsChecked);
            Assert.False(Chip("ChipGerman").IsChecked);

            // Clicking the already-active chip must NOT leave it visually unchecked.
            Chip("ChipAllied").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("Allied", vm.TheatreFilter);
            Assert.True(Chip("ChipAllied").IsChecked);

            // The "All" button clears every theatre chip's checked state.
            var allButton = view.GetLogicalDescendants().OfType<Button>()
                .Single(b => b.GetType() == typeof(Button) && (b.Content as string) == "◇ All");
            allButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal("All", vm.TheatreFilter);
            Assert.False(Chip("ChipAllied").IsChecked);
            Assert.False(Chip("ChipGerman").IsChecked);
        }
        finally
        {
            window.Close();
        }
    }

    // ---- N-9: wheel = pan, Ctrl+wheel = zoom ----

    [AvaloniaFact]
    public void Plain_Wheel_Pan_Moves_The_Flat_Camera_Without_Zooming()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            var bletchley = vm.Locations.First(l => l.Name == "Bletchley Park");
            var scaleBefore = view.FlatScaleForTest;
            var before = view.FlatScreenPositionForTest(bletchley);
            Assert.NotNull(before);

            // Wheel-up pans the viewport up: the world layer moves down on screen.
            view.WheelPanForTest(0, +1);
            var afterUp = view.FlatScreenPositionForTest(bletchley);
            Assert.NotNull(afterUp);
            Assert.Equal(scaleBefore, view.FlatScaleForTest, 9); // no zoom
            Assert.Equal(before!.Value.Y + 40, afterUp!.Value.Y, 6);
            Assert.Equal(before.Value.X, afterUp.Value.X, 6);

            // Wheel-right pans the viewport right: the world layer moves left on screen.
            view.WheelPanForTest(+1, 0);
            var afterRight = view.FlatScreenPositionForTest(bletchley);
            Assert.NotNull(afterRight);
            Assert.Equal(scaleBefore, view.FlatScaleForTest, 9);
            Assert.Equal(afterUp!.Value.X - 40, afterRight!.Value.X, 6);
            Assert.Equal(afterUp.Value.Y, afterRight.Value.Y, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Plain_Wheel_Pan_In_Globe_Mode_Rotates_Without_Changing_Zoom()
    {
        var vm = new MapViewModel { GlobeMode = true };
        var view = new MapView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        try
        {
            var latBefore = vm.GlobeCentreLatitude;
            var zoomBefore = vm.GlobeZoom;

            view.WheelPanForTest(0, +1);

            Assert.Equal(zoomBefore, vm.GlobeZoom, 9); // no zoom on a plain wheel
            Assert.NotEqual(latBefore, vm.GlobeCentreLatitude);
        }
        finally
        {
            window.Close();
        }
    }
}
