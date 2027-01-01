using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using ThePinkMile.Enigmatic.Controls;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner A8 golden geography tests (2026-12-31 feedback: "Bletchley Park appears to be in
/// the sea around Australia"). These pin down the whole geography chain end-to-end so this
/// CLASS of bug fails loudly: hand-computed equirectangular world pixels for known sites
/// (hemisphere and longitude-sign sensitive), golden orthographic disc coordinates through
/// the view's own camera, the cluster zoom-to-centre path (the shipped bug flung the camera
/// into empty ocean by combining a stale scaled centroid with the new camera scale), the
/// flat to globe hand-off centre (the shipped bug clobbered it with the selected pin), the
/// globe-to-flat hand-off depth (owner A7), and the explicit zoom controls (owner A9).
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapGoldenGeographyTests
{
    private static (MapView View, Window Window, MapViewModel Vm) ShowMap()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        return (view, window, vm);
    }

    private static MachineLocation Pin(MapViewModel vm, string name) =>
        vm.Locations.First(l => l.Name == name);

    // ---- Golden equirectangular projections, hand-computed from the 2048×1024 formula
    // x = (lon + 180) / 360 × 2048, y = (90 − lat) / 180 × 1024.

    [AvaloniaTheory]
    // (longitude, latitude, expected world X, expected world Y)
    [InlineData(-0.74, 51.99, 1019.790222, 216.234667)]    // Bletchley Park — the owner's canary
    [InlineData(151.21, -33.87, 1884.216889, 704.682667)]  // Sydney — southern hemisphere, east lon
    [InlineData(-177.38, 28.20, 14.904889, 351.573333)]    // Midway Atoll — hugging the antimeridian
    [InlineData(139.69, 35.68, 1818.680889, 309.020444)]   // Tokyo — far east
    [InlineData(13.40, 52.52, 1100.231111, 213.219556)]    // Berlin
    public void Golden_Known_Sites_Project_To_Hand_Computed_World_Pixels(
        double longitude, double latitude, double expectedX, double expectedY)
    {
        Assert.Equal(expectedX, WorldMapData.ProjectX(longitude), 4);
        Assert.Equal(expectedY, WorldMapData.ProjectY(latitude), 4);

        // Round trip through the inverse projection.
        Assert.Equal(longitude, WorldMapData.UnprojectX(WorldMapData.ProjectX(longitude)), 9);
        Assert.Equal(latitude, WorldMapData.UnprojectY(WorldMapData.ProjectY(latitude)), 9);
    }

    [AvaloniaFact]
    public void Hemisphere_And_Longitude_Sign_Place_Sites_On_The_Correct_Side()
    {
        // Longitude sign / hemisphere handling (owner A8): a sign flip anywhere in this
        // chain moves a pin to the opposite hemisphere or across the prime meridian —
        // these anchors fail on either flip.
        var halfWidth = WorldMapData.WorldWidth / 2;
        var halfHeight = WorldMapData.WorldHeight / 2;

        // Northern sites above the equator line, southern below.
        Assert.True(WorldMapData.ProjectY(51.99) < halfHeight);   // Bletchley Park
        Assert.True(WorldMapData.ProjectY(-33.87) > halfHeight);  // Sydney

        // East of Greenwich right of centre, west left of it.
        Assert.True(WorldMapData.ProjectX(151.21) > halfWidth);   // Sydney (east)
        Assert.True(WorldMapData.ProjectX(-0.74) < halfWidth);    // Bletchley Park (west)
        Assert.True(WorldMapData.ProjectX(21.01) > halfWidth);    // Warsaw (east)
        Assert.True(WorldMapData.ProjectX(-77.03) < halfWidth);   // Washington, D.C. (west)

        // Antimeridian: Midway (177.38°W) sits at the far-west canvas edge, NOT mirrored
        // to the east edge (a 180−lon flip would put it at ~2033 px).
        Assert.InRange(WorldMapData.ProjectX(-177.38), 0, 50);
    }

    // ---- Golden orthographic disc coordinates through the globe camera, centred on
    // Bletchley Park (the app's default globe framing). Values computed independently
    // from the textbook orthographic formula:
    //   x = cos φ · sin(Δλ)
    //   y = cos φc · sin φ − sin φc · cos φ · cos(Δλ)

    [AvaloniaTheory]
    // (latitude, longitude, expected disc X, expected disc Y)
    [InlineData(51.51, -0.13, 0.006626028, -0.008349691)]   // London
    [InlineData(52.52, 13.40, 0.148647916, 0.023775932)]    // Berlin
    [InlineData(35.68, 139.69, 0.517443550, 0.852514400)]   // Tokyo
    [InlineData(30.04, 31.24, 0.458482167, -0.270281769)]   // Cairo
    public void Golden_Orthographic_Disc_Coordinates_From_Bletchley_Centre(
        double latitude, double longitude, double expectedX, double expectedY)
    {
        var camera = GlobeProjection.OrthographicCamera.Create(51.99, -0.74);
        var projected = camera.Project(latitude, longitude);
        Assert.True(projected.Visible);
        Assert.Equal(expectedX, projected.X, 7);
        Assert.Equal(expectedY, projected.Y, 7);
    }

    // ---- Cluster zoom path: the shipped bug (owner A8) flung the camera into empty
    // ocean — the cluster centroid was in stale scaled pixels but combined with the NEW
    // camera scale, landing the view thousands of pixels away from the cluster.

    [AvaloniaFact]
    public void Cluster_Badge_Click_Centres_The_Cluster_Instead_Of_Jumping_To_Ocean()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            var badge = view.GetLogicalDescendants().OfType<Button>()
                .Single(b => ToolTip.GetTip(b) is string tip &&
                             tip.Contains("Bletchley Park") && tip.Contains("Click to zoom"));

            var scaleBefore = view.FlatScaleForTest;
            badge.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(view.FlatScaleForTest > scaleBefore, "cluster zoom must zoom in");

            var canvas = view.CanvasSizeForTest;

            // The cluster zoom must centre EXACTLY on the cluster: the members' mean
            // screen position lands on the canvas centre. (The shipped bug combined a
            // stale scaled centroid with the new camera scale and threw the view into
            // empty ocean — the mean was thousands of pixels off.)
            var members = new[] { "Bletchley Park", "London", "Cambridge", "Dollis Hill", "Paris" };
            var positions = members
                .Select(name => view.FlatScreenPositionForTest(Pin(vm, name)))
                .ToList();
            Assert.All(positions, p => Assert.NotNull(p));

            var meanX = positions.Sum(p => p!.Value.X) / positions.Count;
            var meanY = positions.Sum(p => p!.Value.Y) / positions.Count;
            Assert.InRange(meanX, canvas.Width / 2 - 2, canvas.Width / 2 + 2);
            Assert.InRange(meanY, canvas.Height / 2 - 2, canvas.Height / 2 + 2);

            // The zoom deep enough that the cluster's closest pair separates: at least
            // the closest pins (London ↔ Dollis Hill) render as individual pins on screen.
            var onCanvas = positions
                .Zip(members, (p, name) => (p, name))
                .Count(x => x.p!.Value.X >= 0 && x.p!.Value.X <= canvas.Width
                         && x.p!.Value.Y >= 0 && x.p!.Value.Y <= canvas.Height);
            Assert.True(onCanvas >= 2,
                $"the cluster zoom must bring the closest pins on screen (only {onCanvas} members visible)");
        }
        finally
        {
            window.Close();
        }
    }

    // ---- Flat → globe hand-off: the shipped bug let the VM's "centre on selection"
    // clobber the computed hand-off centre, snapping the globe to the selected pin
    // instead of carrying the flat camera's centre across.

    [AvaloniaFact]
    public void Flat_To_Globe_Handoff_Carries_The_Flat_Centre_Not_The_Selection()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            // Selected is Bletchley Park (51.99°N, 0.74°W) by default; the fitted flat
            // camera centres the European-theatre window (~47.5°N, ~15°E).
            Assert.Equal("Bletchley Park", vm.Selected!.Name);

            for (var i = 0; i < 16 && !vm.GlobeMode; i++)
            {
                view.WheelZoomForTest(-1);
            }

            Assert.True(vm.GlobeMode, "zooming out past the flat minimum must hand off to the globe");

            // The globe must inherit the flat camera's centre, not the selected pin.
            Assert.InRange(vm.GlobeCentreLatitude, 40, 55);
            Assert.InRange(vm.GlobeCentreLongitude, 5, 25);
            Assert.NotEqual(vm.Selected.Longitude, vm.GlobeCentreLongitude, 2);
            Assert.NotEqual(vm.Selected.Latitude, vm.GlobeCentreLatitude, 2);
        }
        finally
        {
            window.Close();
        }
    }

    // ---- Owner A7: the globe must zoom in DEEP before handing off to the flat map.

    [AvaloniaFact]
    public void Globe_Hands_Off_To_A_Meaningfully_Deeper_Map_Than_The_Fitted_View()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            var fitted = view.FlatScaleForTest;
            var canvas = view.CanvasSizeForTest;

            // At the globe's maximum zoom the equivalent flat scale must be clearly
            // deeper than the initial fitted theatre view (the shipped 3× limit handed
            // off SHALLOWER than fitted — the transition felt like zooming out).
            var handoffScale = GlobeProjection.EquivalentFlatScale(
                canvas.Width, canvas.Height, MapViewModel.MaxGlobeZoom, MapViewModel.WorldPxPerDegree);
            Assert.True(handoffScale >= fitted * 1.5,
                $"globe→flat hand-off scale {handoffScale:F2} must be at least 1.5× the fitted scale {fitted:F2}");

            // The live hand-off must actually land at that depth: zoom in from the
            // globe's default and verify the flat map opens deeper than fitted.
            vm.GlobeMode = true;
            for (var i = 0; i < 60 && vm.GlobeMode; i++)
            {
                view.WheelZoomForTest(+1);
            }

            Assert.False(vm.GlobeMode, "repeated zoom-in must eventually hand off to the flat map");
            Assert.True(view.FlatScaleForTest >= fitted * 1.5,
                $"the flat map after hand-off ({view.FlatScaleForTest:F2}) must be deeper than 1.5× fitted ({fitted:F2})");
        }
        finally
        {
            window.Close();
        }
    }

    // ---- Owner A9: explicit zoom controls, and zoom-out always accepted.

    [AvaloniaFact]
    public void Explicit_Zoom_Buttons_Work_In_Both_Directions_And_Show_Level_Dots()
    {
        var (view, window, vm) = ShowMap();
        try
        {
            Button Btn(string content) => view.GetLogicalDescendants().OfType<Button>()
                .Single(b => (b.Content as string) == content);

            var start = view.FlatScaleForTest;

            Btn("+").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var zoomedIn = view.FlatScaleForTest;
            Assert.True(zoomedIn > start, "the + button must zoom in");

            Btn("−").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(start, view.FlatScaleForTest, 6); // and back out exactly

            // Repeated zoom-out via the button never gets stuck: it walks down to the
            // zoom limit (and then hands off to the globe) instead of dead-clamping.
            for (var i = 0; i < 16 && !vm.GlobeMode; i++)
            {
                Btn("−").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }

            Assert.True(vm.GlobeMode, "the − button must keep zooming out past the flat minimum");

            // The Timeline-family 7-dot level indicator is present.
            var dots = view.GetLogicalDescendants().OfType<Ellipse>().Count(e => e.Width == 8);
            Assert.Equal(7, dots);
        }
        finally
        {
            window.Close();
        }
    }

    // ---- Antimeridian: pins near the seam keep their side of the map.

    [AvaloniaFact]
    public void Antimeridian_Pins_Never_Migrate_Across_The_Seam()
    {
        var vm = new MapViewModel();
        var midway = Pin(vm, "Midway Atoll");
        var tokyo = Pin(vm, "Tokyo");

        // Midway (177.38°W) stays at the far-west edge and Tokyo (139.69°E) in the east
        // for every camera scale — a hemisphere/wrap flip would swap them across the map.
        foreach (var scale in new[] { 1.0, 2.6, 20.0 })
        {
            Assert.InRange(vm.WorldX(midway.Longitude) * scale, 0, 50 * scale);
            Assert.InRange(vm.WorldX(tokyo.Longitude) * scale, 1800 * scale, 2048 * scale);
        }

        // And they never cluster with each other (or with European pins) in the
        // unwrapped single-copy equirectangular projection, at any scale.
        foreach (var scale in new[] { 1.0, 2.6, 20.0, 5000.0 })
        {
            var clusters = MapClusterer.Cluster(vm.Locations, scale, 56, vm.WorldX, vm.WorldY);
            foreach (var cluster in clusters)
            {
                var hasMidway = cluster.Members.Contains(midway);
                var hasTokyo = cluster.Members.Contains(tokyo);
                Assert.False(hasMidway && hasTokyo, "Midway and Tokyo must never share a cluster");
            }
        }
    }
}
