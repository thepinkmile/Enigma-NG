using Avalonia;
using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Controls;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Golden geography tests for the Map slice (owner hard requirement: the map must show real
/// geography). Verifies (1) the equirectangular projection against hand-computed golden
/// pixel values for true place coordinates, (2) every pin's stored lat/lon against the
/// place's real coordinates, (3) the coastline data actually puts pins on land and the
/// sea between France and England in the water, and (4) the owner's framing scenario —
/// viewing Paris keeps the English Channel and the English pins on screen — plus the
/// globe ↔ flat-map zoom-transition maths.
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapGeographyTests
{
    /// <summary>World pixels per degree of the 2048×1024 equirectangular canvas.</summary>
    private const double PxPerDeg = WorldMapData.WorldWidth / 360.0;

    [AvaloniaTheory]
    // Golden lat/lon → world-pixel cases, hand-computed from the equirectangular formula
    // for TRUE place coordinates (Bletchley 51.9927N 0.7494W, Cambridge 52.205N 0.119E,
    // Paris 48.857N 2.352E, London 51.503N 0.128W).
    [InlineData(-0.7494, 1019.736747)]  // Bletchley Park longitude
    [InlineData(0.119, 1024.676978)]    // Cambridge longitude (east of Greenwich)
    [InlineData(2.352, 1037.380267)]    // Paris longitude
    [InlineData(-0.128, 1023.271822)]   // London longitude
    public void Golden_Longitude_Projects_To_Expected_World_Pixel(double longitude, double expectedX) =>
        Assert.Equal(expectedX, WorldMapData.ProjectX(longitude), 5);

    [AvaloniaTheory]
    [InlineData(51.9927, 216.219307)]   // Bletchley Park latitude
    [InlineData(52.205, 215.011556)]   // Cambridge latitude
    [InlineData(48.857, 234.057956)]   // Paris latitude
    [InlineData(51.503, 219.005156)]   // London latitude
    public void Golden_Latitude_Projects_To_Expected_World_Pixel(double latitude, double expectedY) =>
        Assert.Equal(expectedY, WorldMapData.ProjectY(latitude), 5);

    [AvaloniaTheory]
    // (latitude, longitude) = the place's real-world coordinates.
    [InlineData("Bletchley Park", 51.9927, -0.7494)]
    [InlineData("Berlin", 52.5200, 13.4050)]
    [InlineData("Warsaw", 52.2297, 21.0122)]
    [InlineData("Paris", 48.8566, 2.3522)]
    [InlineData("Moscow", 55.7558, 37.6173)]
    [InlineData("Rome", 41.8933, 12.4829)]
    [InlineData("Cairo", 30.0444, 31.2357)]
    [InlineData("Gleiwitz", 50.2945, 18.6714)]
    [InlineData("Lorient", 47.7485, -3.3662)]
    [InlineData("London", 51.5074, -0.1278)]
    // Cambridge sits EAST of Greenwich (0.119°E) — the pin data is correct; a review
    // note once quoted "0.119W", which would have misplaced the pin across the country.
    [InlineData("Cambridge", 52.2053, 0.1193)]
    [InlineData("Bydgoszcz", 53.1235, 18.0084)]
    [InlineData("Dollis Hill", 51.5553, -0.2371)]
    [InlineData("Washington, D.C.", 38.8899, -77.0352)]
    [InlineData("Tokyo", 35.6762, 139.6503)]
    [InlineData("Midway Atoll", 28.2006, -177.3753)]
    [InlineData("Bern", 46.9480, 7.4474)]
    [InlineData("Madrid", 40.4168, -3.7038)]
    public void Stored_Coordinates_Match_Real_Place_Coordinates(string name, double trueLat, double trueLon)
    {
        var vm = new MapViewModel();
        var location = vm.Locations.First(l => l.Name == name);
        Assert.InRange(Math.Abs(location.Latitude - trueLat), 0, 0.06);
        Assert.InRange(Math.Abs(location.Longitude - trueLon), 0, 0.06);
    }

    // ---- Point-in-land tests against the embedded Natural Earth 110m data ----

    private static bool IsLand(double longitude, double latitude)
    {
        var x = WorldMapData.ProjectX(longitude);
        var y = WorldMapData.ProjectY(latitude);
        foreach (var landmass in WorldMapData.Rings)
        {
            var crossings = 0;
            foreach (var points in landmass.Rings)
            {
                var n = points.Length / 2;
                for (var i = 0; i < n; i++)
                {
                    var x1 = points[i * 2];
                    var y1 = points[i * 2 + 1];
                    var x2 = points[((i + 1) % n) * 2];
                    var y2 = points[((i + 1) % n) * 2 + 1];
                    if ((y1 > y) != (y2 > y) && x1 + (y - y1) * (x2 - x1) / (y2 - y1) > x)
                    {
                        crossings++;
                    }
                }
            }

            if (crossings % 2 == 1)
            {
                return true;
            }
        }

        return false;
    }

    [AvaloniaTheory]
    // Sea anchors around the British Isles — the "sea between France and England".
    [InlineData(-1.5, 49.9)]    // central English Channel
    [InlineData(-4.0, 50.2)]   // western Channel approaches
    [InlineData(1.4, 51.0)]    // Strait of Dover
    [InlineData(3.0, 56.0)]    // North Sea
    [InlineData(-4.0, 45.0)]   // Bay of Biscay
    public void Channel_And_Adjacent_Waters_Are_Not_Land(double longitude, double latitude) =>
        Assert.False(IsLand(longitude, latitude));

    [AvaloniaTheory]
    [InlineData(-0.74, 51.99)]   // Bletchley Park
    [InlineData(0.12, 52.20)]    // Cambridge
    [InlineData(-0.13, 51.51)]   // London
    [InlineData(-0.2375, 51.555)] // Dollis Hill
    [InlineData(-4.0, 52.0)]     // mid-Wales
    [InlineData(2.35, 48.86)]    // Paris
    [InlineData(13.40, 52.52)]   // Berlin
    [InlineData(-6.2, 53.3)]     // Dublin
    [InlineData(-3.70, 40.42)]   // Madrid
    public void English_And_Continental_Anchors_Are_On_Land(double longitude, double latitude) =>
        Assert.True(IsLand(longitude, latitude));

    [AvaloniaFact]
    public void Every_Pin_Sits_On_Land_Except_Sub_Resolution_Coastal_Details()
    {
        var vm = new MapViewModel();
        // Cape Matapan is a promontory tip and Midway a 2.6 km² atoll — both below what
        // Natural Earth 110m (~1:24M coastline generalisation) can carry; every other
        // pin must fall inside a land polygon.
        var subResolution = new[] { "Cape Matapan", "Midway Atoll" };
        foreach (var location in vm.Locations)
        {
            if (subResolution.Contains(location.Name))
            {
                continue;
            }

            Assert.True(IsLand(location.Longitude, location.Latitude),
                $"{location.Name} ({location.Longitude}, {location.Latitude}) is not on land in the coastline data");
        }
    }

    // ---- Owner framing scenario: viewing Paris keeps the Channel + English pins in view ----

    [AvaloniaFact]
    public void Selecting_Paris_Frames_The_Channel_And_English_Pins()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();

        var paris = vm.Locations.First(l => l.Name == "Paris");
        vm.Selected = paris;

        var canvas = view.CanvasSizeForTest;
        Assert.True(canvas.Width > 1 && canvas.Height > 1);

        // The English pins and the sea between France and England must all be on screen.
        MachineLocation Pin(string name) => vm.Locations.First(l => l.Name == name);
        var bletchley = view.FlatScreenPositionForTest(Pin("Bletchley Park"));
        var cambridge = view.FlatScreenPositionForTest(Pin("Cambridge"));
        var london = view.FlatScreenPositionForTest(Pin("London"));
        var parisPos = view.FlatScreenPositionForTest(paris);
        var channel = view.FlatScreenPositionForTest(new MachineLocation(
            "Channel", "English Channel", "", 49.9, -1.5, Alliance.Allied, Theatre.Other, 0));

        Assert.NotNull(bletchley);
        Assert.NotNull(cambridge);
        Assert.NotNull(london);
        Assert.NotNull(parisPos);
        Assert.NotNull(channel);

        foreach (var p in new[] { bletchley!.Value, cambridge!.Value, london!.Value, parisPos!.Value, channel!.Value })
        {
            Assert.InRange(p.X, 0, canvas.Width);
            Assert.InRange(p.Y, 0, canvas.Height);
        }

        // Geography order on screen: Paris (south), the Channel between, England north.
        Assert.True(channel!.Value.Y < parisPos!.Value.Y, "the Channel must be north of Paris");
        Assert.True(bletchley!.Value.Y < channel.Value.Y, "Bletchley must be north of the Channel");
        Assert.True(cambridge.Value.Y < channel.Value.Y, "Cambridge must be north of the Channel");

        window.Close();
    }

    // ---- Globe ↔ flat-map zoom transition ----

    [AvaloniaFact]
    public void Equivalent_Scale_Maths_Round_Trip_Between_Views()
    {
        const double w = 800, h = 600;
        var flatScale = GlobeProjection.EquivalentFlatScale(w, h, 2.0, MapViewModel.WorldPxPerDegree);
        var globeZoom = GlobeProjection.EquivalentGlobeZoom(w, h, flatScale, MapViewModel.WorldPxPerDegree);
        Assert.Equal(2.0, globeZoom, 9);

        // The globe's centre-scale at zoom 1 on an 800×600 viewport: 0.46 × 600 × π/180.
        Assert.Equal(0.46 * 600 * Math.PI / 180.0,
            GlobeProjection.PxPerDegreeAtCentre(w, h, 1.0), 9);
    }

    [AvaloniaFact]
    public void Zooming_Past_Globe_Max_Switches_To_Flat_Map_Carrying_Centre_And_Scale()
    {
        var vm = new MapViewModel { GlobeMode = true };
        vm.GlobeCentreLatitude = 48.86;   // Paris
        vm.GlobeCentreLongitude = 2.35;
        vm.GlobeZoom = MapViewModel.MaxGlobeZoom;

        var view = new MapView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();

        // One more zoom-in past the globe's max hands off to the flat map.
        view.WheelZoomForTest(+1);

        Assert.False(vm.GlobeMode);
        var paris = vm.Locations.First(l => l.Name == "Paris");
        var pos = view.FlatScreenPositionForTest(paris);
        Assert.NotNull(pos);

        // The carried centre: Paris sits at (or near) the canvas centre after the hand-off.
        Assert.InRange(pos!.Value.X, view.CanvasSizeForTest.Width / 2 - 2, view.CanvasSizeForTest.Width / 2 + 2);
        Assert.InRange(pos.Value.Y, view.CanvasSizeForTest.Height / 2 - 2, view.CanvasSizeForTest.Height / 2 + 2);

        // The carried zoom: the flat scale matches the globe's centre-scale equivalence.
        var expected = GlobeProjection.EquivalentFlatScale(
            view.CanvasSizeForTest.Width, view.CanvasSizeForTest.Height,
            MapViewModel.MaxGlobeZoom, MapViewModel.WorldPxPerDegree);
        Assert.InRange(view.FlatScaleForTest, expected * 0.99, expected * 1.01);

        window.Close();
    }

    [AvaloniaFact]
    public void Zooming_Past_Flat_Min_Switches_Back_To_Globe_Carrying_Centre_And_Scale()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();

        // Zoom out until the flat camera hits its minimum and the hand-off fires.
        for (var i = 0; i < 12 && !vm.GlobeMode; i++)
        {
            view.WheelZoomForTest(-1);
        }

        Assert.True(vm.GlobeMode, "zooming out past the flat map's minimum must switch to the globe");
        Assert.InRange(vm.GlobeZoom, MapViewModel.MinGlobeZoom, MapViewModel.MaxGlobeZoom);

        // The globe centre must sit near the flat camera's former centre point: zooming the
        // fitted European-theatre view out keeps the theatre roughly centred.
        Assert.InRange(vm.GlobeCentreLatitude, 30, 65);
        Assert.InRange(vm.GlobeCentreLongitude, -30, 60);

        window.Close();
    }
}
