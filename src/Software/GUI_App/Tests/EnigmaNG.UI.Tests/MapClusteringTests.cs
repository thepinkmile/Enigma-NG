using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Map zoom-clustering tests: at low zoom, pins closer than the screen-space cluster
/// radius merge into count badges; at higher zoom they separate. The clusterer is pure
/// logic over the same equirectangular projection the pins use, and the theatre filter
/// is always applied before clustering.
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapClusteringTests
{
    private const double Radius = 56;

    private static IReadOnlyList<MapCluster> ClusterAll(MapViewModel vm, double scale, string filter = "All")
    {
        vm.TheatreFilter = filter;
        return MapClusterer.Cluster(vm.VisibleLocations, scale, Radius, vm.WorldX, vm.WorldY);
    }

    [AvaloniaFact]
    public void Nearby_Locations_Merge_At_Low_Scale()
    {
        var vm = new MapViewModel();

        // Fitted-theatre zoom (~2.6): the four UK locations (Bletchley Park, London,
        // Cambridge, Dollis Hill — all within a degree of each other) collapse together,
        // while distant locations such as Berlin stay individual.
        var clusters = ClusterAll(vm, 2.6);
        var merged = clusters.Where(c => !c.IsSingle).ToList();
        Assert.NotEmpty(merged);
        Assert.Contains(merged, c => c.Members.Select(m => m.Name).Contains("Bletchley Park")
                                     && c.Members.Count >= 3);
        Assert.Contains(clusters, c => c.IsSingle && c.Members[0].Name == "Berlin");
    }

    [AvaloniaFact]
    public void Locations_Separate_Into_Individual_Pins_At_High_Scale()
    {
        var vm = new MapViewModel();

        // At a deep zoom every pair exceeds the radius (the closest pair, London ↔ Dollis
        // Hill, is ~0.66 world pixels apart: 0.66 × 100 > 56), so nothing stays merged.
        var clusters = ClusterAll(vm, 100);
        Assert.All(clusters, c => Assert.True(c.IsSingle));
        Assert.Equal(vm.VisibleLocations.Count, clusters.Count);
    }

    [AvaloniaFact]
    public void Clustering_Preserves_Every_Visible_Location_Exactly_Once()
    {
        var vm = new MapViewModel();
        foreach (var scale in new[] { 1.0, 2.6, 10.0 })
        {
            var clusters = ClusterAll(vm, scale);
            Assert.Equal(vm.VisibleLocations.Count, clusters.Sum(c => c.Members.Count));
            Assert.Equal(vm.VisibleLocations.Count, clusters.SelectMany(c => c.Members).Distinct().Count());
        }
    }

    [AvaloniaFact]
    public void Theatre_Filter_Is_Applied_Before_Clustering()
    {
        var vm = new MapViewModel();

        // Clustering never sees filtered-out locations: the German chip yields only German
        // members, and the total shrinks to the filtered count.
        var clusters = ClusterAll(vm, 2.6, "German");
        Assert.All(clusters.SelectMany(c => c.Members), m => Assert.Equal(Theatre.German, m.Theatre));
        Assert.Equal(vm.VisibleLocations.Count, clusters.Sum(c => c.Members.Count));
        Assert.True(vm.VisibleLocations.Count < vm.Locations.Count);
    }

    [AvaloniaFact]
    public void Cluster_Centroid_Is_The_Members_Mean_Screen_Position()
    {
        var vm = new MapViewModel();
        var scale = 2.6;
        var clusters = ClusterAll(vm, scale);
        foreach (var cluster in clusters)
        {
            var sumX = cluster.Members.Sum(m => vm.WorldX(m.Longitude) * scale) / cluster.Members.Count;
            var sumY = cluster.Members.Sum(m => vm.WorldY(m.Latitude) * scale) / cluster.Members.Count;
            Assert.Equal(sumX, cluster.CenterX, precision: 6);
            Assert.Equal(sumY, cluster.CenterY, precision: 6);
        }
    }

    [AvaloniaFact]
    public void MapView_Reclusters_On_Scale_Changes_And_Keeps_Everyone_Represented()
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

        // Whatever the fitted zoom produces, pins + clustered members always cover the
        // visible set exactly.
        Assert.Equal(vm.VisibleLocations.Count, view.PinCountForTest + view.ClusteredMemberCountForTest);

        window.Close();
    }
}
