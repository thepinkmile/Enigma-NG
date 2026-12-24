using System;
using System.Collections.Generic;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// One cluster of locations that overlap on screen at the current zoom: the member
/// locations plus the cluster's screen-space centroid (world pixels, already scaled).
/// </summary>
/// <param name="Members">Clustered locations (filter already applied by the caller).</param>
/// <param name="CenterX">Centroid x in scaled screen pixels.</param>
/// <param name="CenterY">Centroid y in scaled screen pixels.</param>
public sealed record MapCluster(IReadOnlyList<MachineLocation> Members, double CenterX, double CenterY)
{
    /// <summary>True when the cluster collapses to a single individual pin.</summary>
    public bool IsSingle => Members.Count == 1;
}

/// <summary>
/// Screen-space pin clustering for the Map slice: at low zoom, locations whose projected
/// screen positions fall within <c>clusterRadius</c> pixels merge into a single cluster
/// marker; at higher zoom they separate into individual pins. Pure projection-independent
/// logic — callers pass the same equirectangular projection the pins and coastlines use,
/// so cluster membership is a pure function of (locations, scale) and never of pan.
/// </summary>
public static class MapClusterer
{
    /// <summary>
    /// Greedily groups <paramref name="locations"/> whose projected screen positions are
    /// within <paramref name="clusterRadius"/> pixels of a cluster's centroid.
    /// </summary>
    /// <param name="locations">Filtered (visible) locations — filter before clustering.</param>
    /// <param name="scale">Current camera scale (world pixels → screen pixels).</param>
    /// <param name="clusterRadius">Merge radius in screen pixels.</param>
    /// <param name="worldX">Longitude → world-pixel x projection (e.g. <c>MapViewModel.WorldX</c>).</param>
    /// <param name="worldY">Latitude → world-pixel y projection (e.g. <c>MapViewModel.WorldY</c>).</param>
    public static IReadOnlyList<MapCluster> Cluster(
        IReadOnlyList<MachineLocation> locations,
        double scale,
        double clusterRadius,
        Func<double, double> worldX,
        Func<double, double> worldY)
    {
        var clusters = new List<MapCluster>(locations.Count);
        foreach (var location in locations)
        {
            var x = worldX(location.Longitude) * scale;
            var y = worldY(location.Latitude) * scale;

            MapCluster? host = null;
            var bestDistance = double.PositiveInfinity;
            foreach (var cluster in clusters)
            {
                var dx = x - cluster.CenterX;
                var dy = y - cluster.CenterY;
                var distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance <= clusterRadius && distance < bestDistance)
                {
                    host = cluster;
                    bestDistance = distance;
                }
            }

            if (host is null)
            {
                clusters.Add(new MapCluster([location], x, y));
                continue;
            }

            // Fold the location into the nearest host cluster and slide its centroid.
            var members = new List<MachineLocation>(host.Members) { location };
            var sumX = 0.0;
            var sumY = 0.0;
            foreach (var member in members)
            {
                sumX += worldX(member.Longitude) * scale;
                sumY += worldY(member.Latitude) * scale;
            }

            clusters.Remove(host);
            clusters.Add(new MapCluster(members, sumX / members.Count, sumY / members.Count));
        }

        return clusters;
    }
}