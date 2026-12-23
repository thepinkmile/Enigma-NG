using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Vector world base map for the Map slice: draws the embedded public-domain
/// Natural Earth 110m coastlines (<see cref="WorldMapData"/>) on a full-world
/// equirectangular canvas (2048×1024) plus a faint 15° graticule. Land polygons
/// use the same projection as the location pins
/// (<see cref="WorldMapData.ProjectX"/>, <see cref="WorldMapData.ProjectY"/>),
/// so pins land exactly on the geography they represent at any zoom or pan.
/// </summary>
public sealed class WorldMapLayer : Control
{
    /// <summary>Subtle land fill — light enough to read against the #001A12 map panel,
    /// dark enough to stay behind the alliance-coloured pins.</summary>
    private static readonly IBrush LandFill = Brush.Parse("#14382B");

    /// <summary>Coastline stroke, a step brighter than the land fill.</summary>
    private static readonly IPen CoastPen = new Pen(Brush.Parse("#2E6B52"), 0.8);

    /// <summary>Faint 15° graticule.</summary>
    private static readonly IPen GraticulePen = new Pen(Brush.Parse("#0F3227"), 0.6);

    private static readonly Lazy<IReadOnlyList<Geometry>> Geometries = new(BuildGeometries);

    public WorldMapLayer()
    {
        Width = WorldMapData.WorldWidth;
        Height = WorldMapData.WorldHeight;
        IsHitTestVisible = false;
    }

    private static IReadOnlyList<Geometry> BuildGeometries()
    {
        var geometries = new List<Geometry>(WorldMapData.Rings.Count);
        foreach (var ring in WorldMapData.Rings)
        {
            // One StreamGeometry per landmass with the EvenOdd fill rule so interior
            // rings (e.g. Lesotho inside South Africa) render as holes.
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.SetFillRule(FillRule.EvenOdd);
                foreach (var ringPoints in ring.Rings)
                {
                    ctx.BeginFigure(new Point(ringPoints[0], ringPoints[1]), isFilled: true);
                    for (var i = 2; i + 1 < ringPoints.Length; i += 2)
                    {
                        ctx.LineTo(new Point(ringPoints[i], ringPoints[i + 1]), isStroked: true);
                    }
                    ctx.EndFigure(isClosed: true);
                }
            }

            geometries.Add(geometry);
        }

        return geometries;
    }

    public override void Render(DrawingContext context)
    {
        // Land polygons in world coordinates; the camera transform on the parent
        // world layer handles zoom/pan.
        foreach (var geometry in Geometries.Value)
        {
            context.DrawGeometry(LandFill, CoastPen, geometry);
        }

        // Faint graticule: meridians and parallels every 15°.
        var graticule = new StreamGeometry();
        using (var ctx = graticule.Open())
        {
            for (var lon = -180; lon <= 180; lon += 15)
            {
                var x = WorldMapData.ProjectX(lon);
                ctx.BeginFigure(new Point(x, 0), isFilled: false);
                ctx.LineTo(new Point(x, WorldMapData.WorldHeight), isStroked: true);
                ctx.EndFigure(isClosed: false);
            }

            for (var lat = -75; lat <= 75; lat += 15)
            {
                var y = WorldMapData.ProjectY(lat);
                ctx.BeginFigure(new Point(0, y), isFilled: false);
                ctx.LineTo(new Point(WorldMapData.WorldWidth, y), isStroked: true);
                ctx.EndFigure(isClosed: false);
            }
        }

        context.DrawGeometry(null, GraticulePen, graticule);
    }
}
