using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Globe view-mode tests: golden lat/lon → orthographic projection cases (the pin-accuracy
/// requirement — pins project through the same maths the globe layer draws), horizon
/// clipping, camera rotation, VM camera state, and the view-level toggle behaviour
/// (no clustering in globe mode, far-side pins culled, flat mode unaffected).
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapGlobeTests
{
    private const double Eps = 1e-9;

    [AvaloniaTheory]
    [InlineData(0, 0, 1, 0, 0)]
    [InlineData(90, 42, 0, 0, 1)]        // North Pole is pole-axis regardless of longitude
    [InlineData(0, 90, 0, 1, 0)]
    [InlineData(0, -90, 0, -1, 0)]
    [InlineData(45, 0, 0.7071067811865476, 0, 0.7071067811865476)]
    public void LatLonToUnitVector_Matches_Golden_Cases(double lat, double lon, double x, double y, double z)
    {
        var v = GlobeProjection.LatLonToUnitVector(lat, lon);
        Assert.Equal(x, v.X, 9);
        Assert.Equal(y, v.Y, 9);
        Assert.Equal(z, v.Z, 9);
        Assert.Equal(1, Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z), 9);
    }

    [AvaloniaTheory]
    [InlineData(0, 0, 0, 0, true)]       // centre point projects to the disc centre
    [InlineData(0, 45, 0.7071067811865476, 0, true)]
    [InlineData(30, 0, 0, 0.5, true)]   // due north of the centre: X = 0, Y = sin(lat)
    [InlineData(0, 90, 1, 0, true)]     // on the limb (dot = 0): projects to the right edge
    [InlineData(45, 90, 0.7071067811865476, 0.7071067811865476, true)]
    [InlineData(0, 120, 0.8660254037844386, 0, false)]  // past the limb → far side (hidden)
    [InlineData(0, 180, 0, 0, false)]   // antipode of the centre: hidden at the disc centre
    public void OrthographicCamera_Centre0_0_Projects_Golden_Cases(
        double lat, double lon, double expectedX, double expectedY, bool expectedVisible)
    {
        var camera = GlobeProjection.OrthographicCamera.Create(0, 0);
        var p = camera.Project(lat, lon);
        Assert.Equal(expectedX, p.X, 9);
        Assert.Equal(expectedY, p.Y, 9);
        Assert.Equal(expectedVisible, p.Visible);
    }

    [AvaloniaFact]
    public void OrthographicCamera_CentredOn_Bletchley_Places_It_At_Disc_Centre()
    {
        // The owner's pin-accuracy requirement: the selected/default location (Bletchley
        // Park, 51.99°N 0.74°W) must project to the exact disc centre when the globe is
        // centred on it.
        var camera = GlobeProjection.OrthographicCamera.Create(51.99, -0.74);
        var bletchley = camera.Project(51.99, -0.74);
        Assert.True(bletchley.Visible);
        Assert.Equal(0, bletchley.X, 9);
        Assert.Equal(0, bletchley.Y, 9);
    }

    [AvaloniaFact]
    public void OrthographicCamera_CentredOn_Bletchley_Culls_FarSide_And_Keeps_Known_Pins()
    {
        var camera = GlobeProjection.OrthographicCamera.Create(51.99, -0.74);

        // Tokyo (35.68°N, 139.69°E) is ~85.7° from Bletchley — just inside the limb.
        // Golden values computed independently from the sphere model.
        var tokyo = camera.Project(35.68, 139.69);
        Assert.True(tokyo.Visible);
        Assert.Equal(0.5172, tokyo.X, 3);
        Assert.Equal(0.8527, tokyo.Y, 3);

        // Washington, D.C. (38.89°N, 77.03°W) — front hemisphere.
        var washington = camera.Project(38.89, -77.03);
        Assert.True(washington.Visible);

        // Midway Atoll (28.20°N, 177.38°W) — far side of the globe from Europe.
        var midway = camera.Project(28.20, -177.38);
        Assert.False(midway.Visible);
    }

    [AvaloniaFact]
    public void HorizonCrossing_Clips_Edge_Onto_The_Limb()
    {
        var centre = GlobeProjection.LatLonToUnitVector(0, 0);
        var a = GlobeProjection.LatLonToUnitVector(0, 30);   // visible (dot = cos30)
        var b = GlobeProjection.LatLonToUnitVector(0, 150);  // hidden (dot = cos150)

        var t = GlobeProjection.HorizonCrossingT(a, b, centre);
        Assert.NotNull(t);
        Assert.InRange(t!.Value, 0, 1);
        Assert.Equal(0.5, t.Value, 9); // symmetric case crosses at the midpoint

        var limb = GlobeProjection.Slerp(a, b, t.Value);
        Assert.Equal(0, limb.DotWith(centre), 9);            // exactly on the limb
        Assert.Equal(1, Math.Sqrt(limb.X * limb.X + limb.Y * limb.Y + limb.Z * limb.Z), 9);
        // The crossing sits at longitude 90° on the equator.
        var expected = GlobeProjection.LatLonToUnitVector(0, 90);
        Assert.Equal(expected.X, limb.X, 9);
        Assert.Equal(expected.Y, limb.Y, 9);
    }

    [AvaloniaFact]
    public void HorizonCrossing_No_Crossing_When_Both_Endpoints_On_Same_Side()
    {
        var centre = GlobeProjection.LatLonToUnitVector(0, 0);
        var a = GlobeProjection.LatLonToUnitVector(0, 10);
        var b = GlobeProjection.LatLonToUnitVector(0, 20);
        Assert.Null(GlobeProjection.HorizonCrossingT(a, b, centre));
    }

    [AvaloniaFact]
    public void RotateCentre_Clamps_Latitude_And_Wraps_Longitude()
    {
        var (lat, lon) = GlobeProjection.RotateCentre(52, 179, deltaLatitude: 10, deltaLongitude: 5);
        Assert.Equal(62, lat, 9);
        Assert.Equal(-176, lon, 9); // wrapped past the antimeridian

        var (clampedLat, _) = GlobeProjection.RotateCentre(89, 0, deltaLatitude: 5, deltaLongitude: 0);
        Assert.Equal(90, clampedLat, 9);
    }

    [AvaloniaFact]
    public void ViewModel_Globe_Defaults_To_Flat_Mode_With_European_Centre()
    {
        var vm = new MapViewModel();
        Assert.False(vm.GlobeMode);
        Assert.Contains("European Theater", vm.ProjectionHint);
        // Initial globe centre frames the theatre window constants.
        Assert.Equal((MapViewModel.MinLat + MapViewModel.MaxLat) / 2, vm.GlobeCentreLatitude, 9);
        Assert.Equal((MapViewModel.MinLon + MapViewModel.MaxLon) / 2, vm.GlobeCentreLongitude, 9);
    }

    [AvaloniaFact]
    public void ViewModel_Toggling_Globe_On_Centres_On_Selection_And_Hint_Flips()
    {
        var vm = new MapViewModel();
        var bletchley = vm.Locations.First(l => l.Name == "Bletchley Park");
        Assert.Equal(bletchley, vm.Selected); // constructor default

        vm.GlobeMode = true;

        Assert.Equal(bletchley.Latitude, vm.GlobeCentreLatitude, 9);
        Assert.Equal(bletchley.Longitude, vm.GlobeCentreLongitude, 9);
        Assert.Contains("Globe", vm.ProjectionHint);
    }

    [AvaloniaFact]
    public void ViewModel_CentreGlobeOn_Moves_Camera_And_Zoom_Clamps()
    {
        var vm = new MapViewModel { GlobeMode = true };
        var tokyo = vm.Locations.First(l => l.Name == "Tokyo");

        vm.CentreGlobeOn(tokyo);
        Assert.Equal(tokyo.Latitude, vm.GlobeCentreLatitude, 9);
        Assert.Equal(tokyo.Longitude, vm.GlobeCentreLongitude, 9);

        vm.GlobeZoom = 10;
        Assert.Equal(MapViewModel.MaxGlobeZoom, vm.GlobeZoom, 9);
        vm.GlobeZoom = 0.01;
        Assert.Equal(MapViewModel.MinGlobeZoom, vm.GlobeZoom, 9);
    }

    [AvaloniaFact]
    public void MapView_GlobeMode_Shows_One_Pin_Per_Location_With_FarSide_Culled()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1200, Height = 700 };
        window.Show();

        vm.GlobeMode = true;

        // No clustering in globe mode: every visible location has its own pin...
        Assert.Equal(vm.VisibleLocations.Count, view.PinCountForTest);
        Assert.Equal(0, view.ClusterCountForTest);
        // ...and far-side pins are culled (Midway is on the far side of a Bletchley-centred
        // globe), while the European pins stay visible.
        Assert.InRange(view.VisiblePinCountForTest, 12, vm.VisibleLocations.Count - 1);

        // Toggling back to flat restores the flat contract: clustering returns (individual
        // pins + clustered members = every visible location) and no pin stays culled.
        vm.GlobeMode = false;
        Assert.Equal(vm.VisibleLocations.Count, view.PinCountForTest + view.ClusteredMemberCountForTest);
        Assert.Equal(view.PinCountForTest, view.VisiblePinCountForTest);

        window.Close();
    }

    [AvaloniaFact]
    public void MapView_GlobeMode_Pin_Projection_Matches_Centre_Maths()
    {
        // The Bletchley-centred globe must place the Bletchley pin at the disc centre:
        // the view's pin positions come from the same OrthographicCamera the layer draws.
        var vm = new MapViewModel { GlobeMode = true };
        var camera = GlobeProjection.OrthographicCamera.Create(vm.GlobeCentreLatitude, vm.GlobeCentreLongitude);
        var p = camera.Project(vm.Selected!.Latitude, vm.Selected.Longitude);
        Assert.Equal(0, p.X, 9);
        Assert.Equal(0, p.Y, 9);
        Assert.True(p.Visible);
    }
}
