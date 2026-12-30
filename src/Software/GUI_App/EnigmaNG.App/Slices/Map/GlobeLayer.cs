using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ThePinkMile.Enigmatic.Controls;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Globe view for the Map slice: an orthographic projection of the SAME Natural Earth 110m
/// landmass data as the equirectangular layer (<see cref="WorldMapData"/>) — the embedded
/// pixel rings are unprojected to lat/lon once (cached) and re-projected through
/// <see cref="GlobeProjection"/> on every frame, so coastlines and pins share one source of
/// truth and pins land exactly on the geography in both view modes (owner requirement).
///
/// Renders: a shaded sphere disc (radial gradient, dark-theme palette), the land polygons
/// clipped to the visible hemisphere (edges crossing the limb are slerp-clipped onto it),
/// and a faint 15° graticule. Land/limb geometry is rebuilt per Render call — cheap at
/// Natural Earth 110m resolution (~100 landmasses) and keeps drag-rotation simple.
/// </summary>
public sealed class GlobeLayer : Control
{
    /// <summary>Ocean/sphere shading — radial gradient from a lit teal to near-black teal,
    /// readable against the #001A12 map panel and consistent with the flat-map palette.</summary>
    private static readonly IBrush SphereShade = new RadialGradientBrush
    {
        GradientStops =
        {
            new GradientStop(Color.Parse("#0E3A2C"), 0),
            new GradientStop(Color.Parse("#07271C"), 0.7),
            new GradientStop(Color.Parse("#04160F"), 1),
        },
        Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
        GradientOrigin = new RelativePoint(0.42, 0.36, RelativeUnit.Relative),
        RadiusX = new RelativeScalar(0.65, RelativeUnit.Relative),
        RadiusY = new RelativeScalar(0.65, RelativeUnit.Relative),
    };

    /// <summary>Land fill — identical to the flat map layer so geography reads the same.</summary>
    private static readonly IBrush LandFill = Brush.Parse("#14382B");

    /// <summary>Coastline stroke — identical to the flat map layer.</summary>
    private static readonly IPen CoastPen = new Pen(Brush.Parse("#2E6B52"), 0.8);

    /// <summary>Faint graticule — identical to the flat map layer.</summary>
    private static readonly IPen GraticulePen = new Pen(Brush.Parse("#0F3227"), 0.6);

    /// <summary>Sphere rim stroke, a touch brighter than the graticule.</summary>
    private static readonly IPen RimPen = new Pen(Brush.Parse("#1D5540"), 1.0);

    /// <summary>One landmass: interleaved lat/lon degrees per sub-ring, converted once from
    /// the embedded equirectangular pixel rings (the single source of geography data).</summary>
    private static readonly Lazy<IReadOnlyList<double[][]>> LandmassLatLon = new(ConvertRings);

    // Defaults derive from the theatre-window constants the VM camera also uses, so the
    // layer frames the same European opening view without hard-coding drift-prone literals.
    private double _centreLatitude = (MapViewModel.MinLat + MapViewModel.MaxLat) / 2;
    private double _centreLongitude = (MapViewModel.MinLon + MapViewModel.MaxLon) / 2;
    private double _zoom = 1;

    /// <summary>Sub-camera latitude (degrees, positive north).</summary>
    public double CentreLatitude
    {
        get => _centreLatitude;
        set { _centreLatitude = value; InvalidateVisual(); }
    }

    /// <summary>Sub-camera longitude (degrees, positive east).</summary>
    public double CentreLongitude
    {
        get => _centreLongitude;
        set { _centreLongitude = value; InvalidateVisual(); }
    }

    /// <summary>Disc radius multiplier over the fitted base radius (wheel zoom).</summary>
    public double Zoom
    {
        get => _zoom;
        set { _zoom = value; InvalidateVisual(); }
    }

    /// <summary>Test/geometry hook: the sphere disc radius in pixels for the current bounds
    /// and zoom — computed by the shared <see cref="GlobeProjection.DiscRadius"/> helper so
    /// the view's pin projection can never desync from the drawn sphere.</summary>
    public double SphereRadius => GlobeProjection.DiscRadius(Bounds.Width, Bounds.Height, _zoom);

    private static IReadOnlyList<double[][]> ConvertRings()
    {
        var landmasses = new List<double[][]>(WorldMapData.Rings.Count);
        foreach (var landmass in WorldMapData.Rings)
        {
            var subRings = new double[landmass.Rings.Count][];
            for (var r = 0; r < landmass.Rings.Count; r++)
            {
                var pixels = landmass.Rings[r];
                var latLon = new double[pixels.Length];
                for (var i = 0; i + 1 < pixels.Length; i += 2)
                {
                    latLon[i] = WorldMapData.UnprojectY(pixels[i + 1]);   // latitude
                    latLon[i + 1] = WorldMapData.UnprojectX(pixels[i]);   // longitude
                }

                subRings[r] = latLon;
            }

            landmasses.Add(subRings);
        }

        return landmasses;
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 1 || height <= 1)
        {
            return;
        }

        var centreX = width / 2;
        var centreY = height / 2;
        var radius = SphereRadius;
        if (radius <= 1)
        {
            return;
        }

        var camera = GlobeProjection.OrthographicCamera.Create(_centreLatitude, _centreLongitude);
        var disc = new Rect(centreX - radius, centreY - radius, radius * 2, radius * 2);

        // Shaded sphere disc + rim.
        context.DrawGeometry(SphereShade, null, new EllipseGeometry(disc));

        // Land polygons clipped to the visible hemisphere.
        var land = new StreamGeometry();
        using (var ctx = land.Open())
        {
            ctx.SetFillRule(FillRule.EvenOdd);
            foreach (var subRings in LandmassLatLon.Value)
            {
                foreach (var subRing in subRings)
                {
                    AppendClippedRing(ctx, camera, subRing, centreX, centreY, radius);
                }
            }
        }

        context.DrawGeometry(LandFill, CoastPen, land);

        // Faint 15° graticule (meridians + parallels), split at the limb.
        var graticule = new StreamGeometry();
        using (var ctx = graticule.Open())
        {
            for (var lon = -180; lon < 180; lon += 15)
            {
                AppendClippedPath(ctx, camera,
                    SamplePath(lat => (lat, (double)lon), -90, 90, 3), centreX, centreY, radius);
            }

            for (var lat = -75; lat <= 75; lat += 15)
            {
                AppendClippedPath(ctx, camera,
                    SamplePath(lon => ((double)lat, lon), -180, 180, 3), centreX, centreY, radius);
            }
        }

        context.DrawGeometry(null, GraticulePen, graticule);
        context.DrawGeometry(null, RimPen, new EllipseGeometry(disc));
    }

    /// <summary>Projects one coastline sub-ring, clipping edges that cross the limb onto it
    /// (slerp to the horizon crossing), and emits a closed figure. Rings that fall entirely
    /// on the far side emit nothing.</summary>
    private static void AppendClippedRing(StreamGeometryContext ctx, GlobeProjection.OrthographicCamera camera,
        double[] latLon, double centreX, double centreY, double radius)
    {
        var started = false;
        var vertexCount = latLon.Length / 2;
        for (var i = 0; i < vertexCount; i++)
        {
            var a = GlobeProjection.LatLonToUnitVector(latLon[i * 2], latLon[i * 2 + 1]);
            var projected = camera.ProjectPoint(a);
            if (!projected.Visible)
            {
                continue;
            }

            if (!started)
            {
                ctx.BeginFigure(ToScreen(projected, centreX, centreY, radius), isFilled: true);
                started = true;
            }
            else
            {
                ctx.LineTo(ToScreen(projected, centreX, centreY, radius), isStroked: true);
            }

            // If the next edge crosses the limb, append the horizon-clipped point so the
            // polygon follows the sphere edge instead of cutting a chord across the disc.
            if (i + 1 < vertexCount)
            {
                var b = GlobeProjection.LatLonToUnitVector(latLon[(i + 1) * 2], latLon[(i + 1) * 2 + 1]);
                var t = GlobeProjection.HorizonCrossingT(a, b, camera.Centre);
                if (t is { } crossing)
                {
                    ctx.LineTo(ToScreen(camera.ProjectPoint(GlobeProjection.Slerp(a, b, crossing)), centreX, centreY, radius), isStroked: true);
                }
            }
        }

        if (started)
        {
            ctx.EndFigure(isClosed: true);
        }
    }

    /// <summary>Projects a sampled path (graticule line), splitting into stroked figures at
    /// the limb; hidden runs simply produce no figures.</summary>
    private static void AppendClippedPath(StreamGeometryContext ctx, GlobeProjection.OrthographicCamera camera,
        IReadOnlyList<(double Latitude, double Longitude)> path, double centreX, double centreY, double radius)
    {
        var open = false;
        for (var i = 0; i < path.Count; i++)
        {
            var point = camera.Project(path[i].Latitude, path[i].Longitude);
            if (!point.Visible)
            {
                open = false;
                continue;
            }

            var screen = ToScreen(point, centreX, centreY, radius);
            if (!open)
            {
                ctx.BeginFigure(screen, isFilled: false);
                open = true;
            }
            else
            {
                ctx.LineTo(screen, isStroked: true);
            }
        }

        if (open)
        {
            ctx.EndFigure(isClosed: false);
        }
    }

    private static IReadOnlyList<(double Latitude, double Longitude)> SamplePath(
        Func<double, (double Latitude, double Longitude)> at, double from, double to, double step)
    {
        var points = new List<(double, double)>();
        for (var value = from; value <= to + 1e-9; value += step)
        {
            points.Add(at(Math.Min(value, to)));
        }

        return points;
    }

    /// <summary>Disc-relative projected point → screen pixels (screen y grows downwards, so
    /// the north-positive Y is inverted).</summary>
    private static Point ToScreen(GlobeProjection.ProjectedPoint point, double centreX, double centreY, double radius) =>
        new(centreX + point.X * radius, centreY - point.Y * radius);
}