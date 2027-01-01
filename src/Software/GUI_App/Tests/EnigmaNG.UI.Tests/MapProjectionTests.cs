using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Controls;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Map slice regression tests: the vector coastline layer and the location pins must share
/// one equirectangular projection so pins land on the real geography they represent.
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapProjectionTests
{
    [AvaloniaFact]
    public void Projection_Known_Anchors_Match_Equirectangular_Formula()
    {
        // Full-world extent maps exactly onto the 2048×1024 canvas.
        Assert.Equal(0, WorldMapData.ProjectX(-180));
        Assert.Equal(WorldMapData.WorldWidth, WorldMapData.ProjectX(180));
        Assert.Equal(0, WorldMapData.ProjectY(90));
        Assert.Equal(WorldMapData.WorldHeight, WorldMapData.ProjectY(-90));

        // Prime meridian / equator sit at the canvas centre.
        Assert.Equal(WorldMapData.WorldWidth / 2, WorldMapData.ProjectX(0));
        Assert.Equal(WorldMapData.WorldHeight / 2, WorldMapData.ProjectY(0));
    }

    [AvaloniaTheory]
    [InlineData(51.99, -0.74)]   // Bletchley Park
    [InlineData(35.68, 139.69)]  // Tokyo
    [InlineData(28.20, -177.38)] // Midway
    [InlineData(-21.35, -157.95)] // Sydney (southern hemisphere)
    public void Projection_RoundTrips_Through_Inverse(double latitude, double longitude)
    {
        var x = WorldMapData.ProjectX(longitude);
        var y = WorldMapData.ProjectY(latitude);
        Assert.Equal(longitude, WorldMapData.UnprojectX(x), precision: 6);
        Assert.Equal(latitude, WorldMapData.UnprojectY(y), precision: 6);
    }

    [AvaloniaFact]
    public void Coastline_Data_Parses_To_Fully_Within_Canvas()
    {
        Assert.True(WorldMapData.Rings.Count >= 100, "Expected the full Natural Earth 110m land set.");
        foreach (var ring in WorldMapData.Rings)
        {
            Assert.NotEmpty(ring.Rings);
            foreach (var points in ring.Rings)
            {
                Assert.Equal(0, points.Length % 2);
                for (var i = 0; i < points.Length; i++)
                {
                    Assert.InRange(points[i], 0, i % 2 == 0 ? WorldMapData.WorldWidth : WorldMapData.WorldHeight);
                }
            }
        }
    }

    [AvaloniaFact]
    public void ViewModel_Projection_Matches_Coastline_Layer_Projection()
    {
        var vm = new MapViewModel();

        // Pins must use the exact projection the coastline layer was built with.
        foreach (var location in vm.Locations)
        {
            Assert.Equal(WorldMapData.ProjectX(location.Longitude), vm.WorldX(location.Longitude));
            Assert.Equal(WorldMapData.ProjectY(location.Latitude), vm.WorldY(location.Latitude));
            Assert.InRange(vm.WorldX(location.Longitude), 0, MapViewModel.WorldWidth);
            Assert.InRange(vm.WorldY(location.Latitude), 0, MapViewModel.WorldHeight);
        }
    }

    [AvaloniaFact]
    public void All_Locations_Carry_Real_Coordinates_Within_Valid_Ranges()
    {
        var vm = new MapViewModel();
        Assert.NotEmpty(vm.Locations);
        foreach (var location in vm.Locations)
        {
            Assert.InRange(location.Latitude, -90, 90);
            Assert.InRange(location.Longitude, -180, 180);
            // Reject placeholder (0,0)-style coordinates: every real Enigma-history
            // location is off the Gulf of Guinea.
            Assert.False(location.Latitude == 0 && location.Longitude == 0);
        }
    }

    [AvaloniaTheory]
    [InlineData("German", Theatre.German)]
    [InlineData("Asian / Pacific", Theatre.AsiaPacific)]
    [InlineData("Allied", Theatre.Allied)]
    [InlineData("Other", Theatre.Other)]
    public void Theatre_Filter_Chips_Narrow_Pins_And_Keep_Selection_Valid(string chip, Theatre expected)
    {
        var vm = new MapViewModel();

        vm.TheatreFilter = chip;

        Assert.NotEmpty(vm.VisibleLocations);
        Assert.All(vm.VisibleLocations, l => Assert.Equal(expected, l.Theatre));
        Assert.Equal(vm.VisibleLocations.Count, vm.VisibleLocationCount);
        // Selection falls back into the filtered set (Bletchley starts selected).
        Assert.NotNull(vm.Selected);
        Assert.Contains(vm.Selected, vm.VisibleLocations);
    }

    [AvaloniaFact]
    public void Every_Location_Covers_A_Wireframe_Theatre_And_Projection_Still_Holds()
    {
        var vm = new MapViewModel();

        // Wireframe 06 requires all four theatre categories to carry at least one location,
        // and every location must project inside the world canvas (pins stay on the map).
        foreach (Theatre theatre in Enum.GetValues<Theatre>())
        {
            Assert.Contains(vm.Locations, l => l.Theatre == theatre);
        }

        foreach (var location in vm.Locations)
        {
            Assert.InRange(vm.WorldX(location.Longitude), 0, MapViewModel.WorldWidth);
            Assert.InRange(vm.WorldY(location.Latitude), 0, MapViewModel.WorldHeight);
        }
    }

    [AvaloniaFact]
    public void MapView_Constructs_With_Vector_Base_Layer()
    {
        var vm = new MapViewModel();
        var view = new MapView { DataContext = vm };
        var window = new Avalonia.Controls.Window
        {
            Content = view,
            Width = 1200,
            Height = 700,
        };
        window.Show();

        // Every visible location is represented either as an individual pin or inside a
        // cluster marker (nearby pins merge at the fitted zoom).
        Assert.Equal(vm.VisibleLocations.Count, view.PinCountForTest + view.ClusteredMemberCountForTest);
        Assert.True(view.ClusterCountForTest >= 0);

        window.Close();
    }
}
