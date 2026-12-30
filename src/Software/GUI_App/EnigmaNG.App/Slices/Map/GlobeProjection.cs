using System;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Orthographic ("globe") projection maths for the Map slice's globe view mode — the
/// Google-Earth-style companion to the equirectangular flat map. Pure static functions,
/// no Avalonia dependencies, so the projection is unit-testable with golden lat/lon cases
/// (see Tests\EnigmaNG.UI.Tests\MapGlobeTests.cs).
///
/// Model: the Earth is a unit sphere; a location (lat, lon) maps to a 3D unit vector with
/// the +Z axis through the North Pole. The globe camera is defined by its centre point
/// (the sub-camera lat/lon); screen axes are the local East and North unit vectors at the
/// centre. A point is visible when its vector has a non-negative dot product with the
/// centre vector (the front hemisphere); the limb is the dot = 0 great circle.
///
/// Pins and coastlines project through THIS class only — the same source data
/// (WorldMapData rings, unprojected to lat/lon) feeds both, so pins land exactly on the
/// geography, satisfying the owner's pin-accuracy requirement in both view modes.
/// </summary>
public static class GlobeProjection
{
    /// <summary>A point on the unit sphere (North Pole = +Z).</summary>
    /// <param name="X">Equatorial x (0° lon, 0° lat → 1).</param>
    /// <param name="Y">Equatorial y (0° lat, 90° lon → 1).</param>
    /// <param name="Z">Polar component (North Pole → 1).</param>
    public readonly record struct UnitVector(double X, double Y, double Z)
    {
        /// <summary>Dot product with another unit vector (1 = same point, −1 = antipode).</summary>
        public double DotWith(UnitVector other) => X * other.X + Y * other.Y + Z * other.Z;
    }

    /// <summary>One orthographic-projected point: disc-relative screen offsets plus visibility.</summary>
    /// <param name="X">Offset right of the sphere centre, in sphere-radius units (−1..1).</param>
    /// <param name="Y">Offset UP (north) of the sphere centre, in sphere-radius units (−1..1).
    /// Screen-y is inverted by the caller (screen y grows downwards).</param>
    /// <param name="Visible">True on the front hemisphere (dot ≥ 0); far-side pins are hidden.</param>
    public readonly record struct ProjectedPoint(double X, double Y, bool Visible);

    /// <summary>An orthographic camera: the sub-camera sphere point plus its local East and
    /// North basis vectors, precomputed once per frame (the coastline/pin hot path).</summary>
    public readonly record struct OrthographicCamera(UnitVector Centre, UnitVector East, UnitVector North)
    {
        /// <summary>Builds the camera for a centre lat/lon (degrees).</summary>
        public static OrthographicCamera Create(double centreLatitude, double centreLongitude)
        {
            var lat = centreLatitude * Math.PI / 180.0;
            var lon = centreLongitude * Math.PI / 180.0;
            var centre = new UnitVector(Math.Cos(lat) * Math.Cos(lon), Math.Cos(lat) * Math.Sin(lon), Math.Sin(lat));
            var east = new UnitVector(-Math.Sin(lon), Math.Cos(lon), 0);
            var north = new UnitVector(-Math.Sin(lat) * Math.Cos(lon), -Math.Sin(lat) * Math.Sin(lon), Math.Cos(lat));
            return new OrthographicCamera(centre, east, north);
        }

        /// <summary>Projects a lat/lon through this camera.</summary>
        public ProjectedPoint Project(double latitude, double longitude) =>
            ProjectPoint(LatLonToUnitVector(latitude, longitude));

        /// <summary>Projects a precomputed unit sphere point through this camera.</summary>
        public ProjectedPoint ProjectPoint(UnitVector point) =>
            new(point.DotWith(East), point.DotWith(North), point.DotWith(Centre) >= 0);
    }

    /// <summary>Lat/lon (degrees) → point on the unit sphere. Z is the polar axis.</summary>
    public static UnitVector LatLonToUnitVector(double latitude, double longitude)
    {
        var lat = latitude * Math.PI / 180.0;
        var lon = longitude * Math.PI / 180.0;
        var cosLat = Math.Cos(lat);
        return new UnitVector(cosLat * Math.Cos(lon), cosLat * Math.Sin(lon), Math.Sin(lat));
    }

    /// <summary>Projects a lat/lon through the orthographic camera centred on
    /// (<paramref name="centreLatitude"/>, <paramref name="centreLongitude"/>).</summary>
    public static ProjectedPoint Project(double latitude, double longitude, double centreLatitude, double centreLongitude) =>
        OrthographicCamera.Create(centreLatitude, centreLongitude).Project(latitude, longitude);

    /// <summary>
    /// Parameter t ∈ [0,1] along the great-circle edge a→b where it crosses the limb
    /// (dot = 0), or null when the edge does not cross (both endpoints on the same side).
    /// </summary>
    public static double? HorizonCrossingT(UnitVector a, UnitVector b, UnitVector centre)
    {
        var dotA = a.DotWith(centre);
        var dotB = b.DotWith(centre);
        if (dotA == 0 || dotB == 0 || (dotA > 0) == (dotB > 0))
        {
            return null; // No crossing (or an endpoint exactly on the limb).
        }

        return dotA / (dotA - dotB);
    }

    /// <summary>Point on the unit sphere a fixed fraction of the way from <paramref name="a"/>
    /// to <paramref name="b"/> along the great circle (slerp), re-normalised. At the
    /// <see cref="HorizonCrossingT"/> parameter the result sits exactly on the limb.</summary>
    public static UnitVector Slerp(UnitVector a, UnitVector b, double t)
    {
        var x = a.X + t * (b.X - a.X);
        var y = a.Y + t * (b.Y - a.Y);
        var z = a.Z + t * (b.Z - a.Z);
        var length = Math.Sqrt(x * x + y * y + z * z);
        return length < 1e-12 ? a : new UnitVector(x / length, y / length, z / length);
    }

    /// <summary>Applies a drag rotation to a camera centre: <paramref name="deltaLongitude"/>
    /// and <paramref name="deltaLatitude"/> in degrees; latitude clamps to ±90 and longitude
    /// wraps to [−180, 180). The floor-mod keeps any input delta in range (C#'s signed %
    /// would return out-of-range results for inputs below −540).</summary>
    public static (double Latitude, double Longitude) RotateCentre(double latitude, double longitude, double deltaLatitude, double deltaLongitude)
    {
        var lat = Math.Clamp(latitude + deltaLatitude, -90, 90);
        var lon = ((longitude + deltaLongitude + 180) % 360 + 360) % 360 - 180;
        return (lat, lon);
    }

    /// <summary>Google-Earth-style fit factor: the disc takes this fraction of the shorter
    /// viewport side (margin included). Single source of truth for the globe disc radius —
    /// the layer's sphere render and the view's pin projection both go through
    /// <see cref="DiscRadius"/> so pins can never desynchronise from the sphere.</summary>
    public const double SphereFitFactor = 0.46;

    /// <summary>Shared globe disc radius in pixels: <see cref="SphereFitFactor"/> of the
    /// shorter viewport side, scaled by the zoom multiplier.</summary>
    public static double DiscRadius(double viewportWidth, double viewportHeight, double zoom) =>
        SphereFitFactor * Math.Min(viewportWidth, viewportHeight) * zoom;

    /// <summary>Screen pixels per degree of arc at the centre of the orthographic globe —
    /// the local scale the flat-map hand-off must match so the geography neither jumps
    /// bigger nor smaller when the view mode switches (owner zoom-transition requirement).
    /// Near the sub-camera point the orthographic projection is locally linear at
    /// radius × radians, hence radius × π/180 per degree.</summary>
    public static double PxPerDegreeAtCentre(double viewportWidth, double viewportHeight, double zoom) =>
        DiscRadius(viewportWidth, viewportHeight, zoom) * Math.PI / 180.0;

    /// <summary>Flat equirectangular camera scale whose local px/degree matches the globe's
    /// centre-scale at <paramref name="globeZoom"/> — the zoom value carried across a
    /// globe → flat-map hand-off. <paramref name="flatPxPerDegreePerScale"/> is the flat
    /// camera's world-pixels-per-degree constant (e.g. 2048/360).</summary>
    public static double EquivalentFlatScale(
        double viewportWidth, double viewportHeight, double globeZoom, double flatPxPerDegreePerScale) =>
        PxPerDegreeAtCentre(viewportWidth, viewportHeight, globeZoom) / flatPxPerDegreePerScale;

    /// <summary>Globe disc zoom whose centre-scale matches a flat camera scale — the zoom
    /// value carried across a flat → globe hand-off (mirror of
    /// <see cref="EquivalentFlatScale"/>).</summary>
    public static double EquivalentGlobeZoom(
        double viewportWidth, double viewportHeight, double flatScale, double flatPxPerDegreePerScale) =>
        flatScale * flatPxPerDegreePerScale /
        (SphereFitFactor * Math.Min(viewportWidth, viewportHeight) * Math.PI / 180.0);
}