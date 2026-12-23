using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>One shaded polygon of the 3D machine (world-space vertices + base colour).</summary>
/// <param name="Points">Polygon vertices in world space (Z up, front = −Y).</param>
/// <param name="R">Base colour red.</param>
/// <param name="G">Base colour green.</param>
/// <param name="B">Base colour blue.</param>
/// <param name="Key">When set, the face belongs to this keyboard key or lamp (animation).</param>
/// <param name="Lamp">True for lampboard lamps (light up amber when enciphered).</param>
internal sealed class Face3(V3[] points, byte r, byte g, byte b, char? key = null, bool lamp = false)
{
    public V3[] Points { get; } = points;
    public byte R { get; } = r;
    public byte G { get; } = g;
    public byte B { get; } = b;
    public char? Key { get; } = key;
    public bool Lamp { get; } = lamp;
}

/// <summary>Minimal 3D vector with the operations the software renderer needs.</summary>
internal readonly record struct V3(double X, double Y, double Z)
{
    public static V3 operator +(V3 a, V3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static V3 operator -(V3 a, V3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static V3 operator *(V3 a, double s) => new(a.X * s, a.Y * s, a.Z * s);

    public static double Dot(V3 a, V3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static V3 Cross(V3 a, V3 b) =>
        new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);

    public V3 Normalised()
    {
        var len = Math.Sqrt(Dot(this, this));
        return len < 1e-9 ? this : this * (1 / len);
    }
}

/// <summary>
/// Self-contained software 3D viewport rendering a low-poly Enigma machine: perspective
/// projection, painter's-algorithm depth sort, normal-based back-face culling and
/// Lambertian flat shading on Avalonia's <see cref="DrawingContext"/>. Drag to orbit,
/// scroll to zoom. Pure managed code — no native 3D dependency, so headless tests stay
/// safe. Keyboard keys depress and lampboard lamps light via <see cref="PressKey"/> /
/// <see cref="LightLamp"/>, wired to the Live Model simulator.
/// </summary>
public sealed class MachineViewport3D : Control
{
    // QWERTZ rows as on the historical machine (row letter counts 10/9/7).
    private const string Row1 = "QWERTZUIO";
    private const string Row2 = "ASDFGHJK";
    private const string Row3 = "PYXCVBN";
    private const double KeySpacing = 2.4;
    private const double KeyRadius = 0.85;
    private const double DeckZ = 9.0;

    private static readonly V3 LightDir = new V3(0.35, -0.55, 0.75).Normalised();
    private static readonly V3 FillDir = new V3(-0.45, -0.25, 0.30).Normalised();
    private static readonly IBrush Backdrop = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse("#0A2A21"), 0),
            new GradientStop(Color.Parse("#001410"), 1),
        },
    };
    private const double CameraDistance = 55;
    private double _targetZ = 7;

    /// <summary>Exploded-view flag: floats the rotor drums above the deck and opens the lid
    /// wider so the lampboard stays visible (wired to the Live Model toggle).</summary>
    public static readonly StyledProperty<bool> IsExplodedProperty =
        AvaloniaProperty.Register<MachineViewport3D, bool>(nameof(IsExploded));

    public bool IsExploded
    {
        get => GetValue(IsExplodedProperty);
        set => SetValue(IsExplodedProperty, value);
    }

    private readonly List<Face3> _faces = [];
    private readonly Dictionary<(byte, byte, byte), IBrush> _brushCache = [];
    private readonly DispatcherTimer _releaseTimer;

    private double _yaw = -0.62;
    private double _pitch = 0.42;
    private double _zoom = 1.0;
    private bool _dragging;
    private Point _dragStart;
    private double _totalDrag;
    private char? _pressedKey;
    private char? _litLamp;

    /// <summary>Screen-space hit regions for the keyboard keys (collected during Render).</summary>
    private readonly Dictionary<char, List<(Point[] Poly, double Depth)>> _keyHit = new();

    /// <summary>Raised when a tap (press without drag) lands on a 3D keyboard key.</summary>
    public event EventHandler<char>? KeyPressed;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _idleDrift.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _idleDrift.Stop();
    }

    static MachineViewport3D()
    {
        AffectsRender<MachineViewport3D>(IsExplodedProperty);
        IsExplodedProperty.Changed.AddClassHandler<MachineViewport3D>((c, _) => c.OnIsExplodedChanged());
    }

    private void OnIsExplodedChanged()
    {
        _targetZ = IsExploded ? 11 : 7;
        _faces.Clear();
        BuildEnigmaMesh();
        InvalidateVisual();
    }

    private readonly DispatcherTimer _idleDrift;

    public MachineViewport3D()
    {
        BuildEnigmaMesh();

        // Slow idle drift so the machine reads as a live 3D object (suppressed by
        // Settings → Reduce motion; paused while dragging).
        _idleDrift = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
        _idleDrift.Tick += (_, _) =>
        {
            if (_dragging || MotionPreference.ReducedMotion)
            {
                return;
            }

            _yaw += 0.0009;
            InvalidateVisual();
        };

        _releaseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(180) };
        _releaseTimer.Tick += (_, _) =>
        {
            _releaseTimer.Stop();
            _pressedKey = null;
            InvalidateVisual();
        };
    }

    /// <summary>Depresses the 3D key for <paramref name="letter"/> briefly (key-press animation).</summary>
    public void PressKey(char letter)
    {
        letter = char.ToUpperInvariant(letter);
        if (!char.IsLetter(letter))
        {
            return;
        }

        if (MotionPreference.ReducedMotion)
        {
            return; // decorative key-depress animation suppressed (Settings → Reduce motion)
        }

        _pressedKey = letter;
        _releaseTimer.Stop();
        _releaseTimer.Start();
        InvalidateVisual();
    }

    /// <summary>Lights the 3D lampboard lamp for <paramref name="letter"/> (output animation).</summary>
    public void LightLamp(char letter)
    {
        _litLamp = char.IsLetter(letter) ? char.ToUpperInvariant(letter) : null;
        InvalidateVisual();
    }

    /// <summary>Extinguishes all lamps (Clear).</summary>
    public void ClearLamps()
    {
        _litLamp = null;
        InvalidateVisual();
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        _dragging = true;
        _dragStart = e.GetPosition(this);
        _totalDrag = 0;
        e.Pointer.Capture(this);
        Cursor = new Cursor(StandardCursorType.Hand);
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        if (!_dragging)
        {
            return;
        }

        var now = e.GetPosition(this);
        _totalDrag += Math.Abs(now.X - _dragStart.X) + Math.Abs(now.Y - _dragStart.Y);
        _yaw += (now.X - _dragStart.X) * 0.008;
        _pitch = Math.Clamp(_pitch + (now.Y - _dragStart.Y) * 0.008, -0.25, 1.35);
        _dragStart = now;
        InvalidateVisual();
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        _dragging = false;
        e.Pointer.Capture(null);
        Cursor = null;

        // Tap (press without meaningful drag) on a visible 3D key enciphers that letter.
        if (_totalDrag < 5)
        {
            var letter = HitTestKey(e.GetPosition(this));
            if (letter is char hit)
            {
                KeyPressed?.Invoke(this, hit);
            }
        }
    }

    /// <summary>Returns the frontmost keyboard key whose visible faces contain <paramref name="p"/>.</summary>
    private char? HitTestKey(Point p)
    {
        char? best = null;
        var bestDepth = double.MaxValue;

        foreach (var (letter, faces) in _keyHit)
        {
            foreach (var (poly, depth) in faces)
            {
                if (depth < bestDepth && PointInPolygon(p, poly))
                {
                    best = letter;
                    bestDepth = depth;
                }
            }
        }

        return best;
    }

    /// <summary>Standard ray-cast point-in-polygon test.</summary>
    private static bool PointInPolygon(Point p, Point[] poly)
    {
        var inside = false;
        for (var i = 0; i < poly.Length; i++)
        {
            var a = poly[i];
            var b = poly[(i + 1) % poly.Length];
            if ((a.Y > p.Y) != (b.Y > p.Y) &&
                p.X < (b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y) + a.X)
            {
                inside = !inside;
            }
        }

        return inside;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        _zoom = Math.Clamp(_zoom * (e.Delta.Y > 0 ? 1.1 : 1 / 1.1), 0.55, 3.0);
        InvalidateVisual();
        e.Handled = true;
    }

    public override void Render(DrawingContext context)
    {
        var width = Bounds.Width;
        var height = Bounds.Height;
        if (width <= 1 || height <= 1)
        {
            return;
        }

        context.DrawRectangle(Backdrop, null, new Rect(0, 0, width, height), 8, 8);

        var centre = new Point(width / 2, height / 2 + height * 0.06);
        var focal = Math.Min(width, height) * 1.6 * _zoom;
        var cosYaw = Math.Cos(_yaw);
        var sinYaw = Math.Sin(_yaw);
        var cosPitch = Math.Cos(_pitch);
        var sinPitch = Math.Sin(_pitch);

        var screenPts = new Point[_faces.Count][];
        var faceDepths = new double[_faces.Count];

        for (var i = 0; i < _faces.Count; i++)
        {
            var face = _faces[i];
            var pts = new Point[face.Points.Length];
            var depthSum = 0.0;

            for (var p = 0; p < face.Points.Length; p++)
            {
                var v = face.Points[p];
                if (_pressedKey is char pressed && face.Key == pressed)
                {
                    v += new V3(0, 0, -0.4); // key-press animation
                }

                // Orbit: yaw about Z (up), then pitch about X.
                var x1 = v.X * cosYaw - v.Y * sinYaw;
                var y1 = v.X * sinYaw + v.Y * cosYaw;
                var z1 = v.Z - _targetZ;
                var y2 = y1 * cosPitch - z1 * sinPitch;
                var z2 = y1 * sinPitch + z1 * cosPitch;

                var viewY = Math.Max(1, y2 + CameraDistance);
                var s = focal / viewY;
                pts[p] = new Point(centre.X + x1 * s, centre.Y - z2 * s);
                depthSum += viewY;
            }

            screenPts[i] = pts;
            faceDepths[i] = depthSum / face.Points.Length;
        }

        // Camera position in world space (for back-face culling).
        var camPos = RotateForCamera(new V3(0, -CameraDistance, 0)) + new V3(0, 0, _targetZ);

        var order = Enumerable.Range(0, _faces.Count)
            .OrderByDescending(i => faceDepths[i])
            .ToList();

        _keyHit.Clear();

        foreach (var i in order)
        {
            var face = _faces[i];

            // Normal-based back-face culling.
            var normal = FaceNormal(face);
            var centreFace = FaceCentre(face);
            if (V3.Dot(normal, centreFace - camPos) >= 0)
            {
                continue;
            }

            // Collect visible keyboard-key faces for tap hit-testing (not the lampboard).
            if (face.Key is char keyChar && !face.Lamp)
            {
                if (!_keyHit.TryGetValue(keyChar, out var polys))
                {
                    polys = [];
                    _keyHit[keyChar] = polys;
                }

                polys.Add((screenPts[i], faceDepths[i]));
            }

            // Lambertian flat shading: key light + cool fill + ambient.
            var diffuse = Math.Max(0, V3.Dot(normal, LightDir));
            var fill = Math.Max(0, V3.Dot(normal, FillDir));
            var brightness = 0.40 + 0.55 * diffuse + 0.22 * fill;

            var r = face.R;
            var g = face.G;
            var b = face.B;
            if (face.Lamp && _litLamp == face.Key)
            {
                r = 255;
                g = 179;
                b = 0;
                brightness = 1.0;
            }

            context.DrawGeometry(GetBrush(r, g, b, brightness), null, MakePolygon(screenPts[i]));
        }
    }

    private static StreamGeometry MakePolygon(Point[] pts)
    {
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            ctx.BeginFigure(pts[0], true);
            for (var i = 1; i < pts.Length; i++)
            {
                ctx.LineTo(pts[i]);
            }

            ctx.EndFigure(true);
        }

        return geo;
    }

    /// <summary>Inverse of the view rotation: world position of a camera-space offset.</summary>
    private V3 RotateForCamera(V3 v)
    {
        // Undo pitch (about X), then undo yaw (about Z).
        var cosPitch = Math.Cos(-_pitch);
        var sinPitch = Math.Sin(-_pitch);
        var y1 = v.Y * cosPitch - v.Z * sinPitch;
        var z1 = v.Y * sinPitch + v.Z * cosPitch;

        var cosYaw = Math.Cos(-_yaw);
        var sinYaw = Math.Sin(-_yaw);
        return new V3(v.X * cosYaw - y1 * sinYaw, v.X * sinYaw + y1 * cosYaw, z1);
    }

    private static V3 FaceNormal(Face3 face) =>
        V3.Cross(face.Points[1] - face.Points[0], face.Points[^1] - face.Points[0]).Normalised();

    private static V3 FaceCentre(Face3 face)
    {
        var sum = new V3(0, 0, 0);
        foreach (var p in face.Points)
        {
            sum += p;
        }

        return sum * (1 / face.Points.Length);
    }

    private IBrush GetBrush(byte r, byte g, byte b, double brightness)
    {
        var sr = (byte)Math.Clamp(r * brightness, 0, 255);
        var sg = (byte)Math.Clamp(g * brightness, 0, 255);
        var sb = (byte)Math.Clamp(b * brightness, 0, 255);
        var key = (sr, sg, sb);
        if (!_brushCache.TryGetValue(key, out var brush))
        {
            brush = new SolidColorBrush(Color.FromRgb(sr, sg, sb));
            _brushCache[key] = brush;
        }

        return brush;
    }

    // ------------------------------------------------------------------
    // Procedural Enigma mesh
    // ------------------------------------------------------------------

    private static (char Letter, double X)[] RowLayout(string row)
    {
        var start = -(row.Length - 1) * KeySpacing / 2;
        return [.. row.Select((c, i) => (c, start + i * KeySpacing))];
    }

    private void BuildEnigmaMesh()
    {
        // Ground shadow (flat dark quad under the machine, painter-sorted behind everything).
        _faces.Add(new Face3(
            [V(-15, -12, -0.75), V(15, -12, -0.75), V(15, 12, -0.75), V(-15, 12, -0.75)],
            8, 20, 15));

        // Body (dark gunmetal sheet metal, as the historical lacquered cases).
        AddBox(-13, 13, -10, 10, 0, DeckZ, 52, 56, 62);

        // Feet.
        foreach (var (fx, fy) in new[] { (-11, -8), (11, -8), (-11, 8), (11, 8) })
        {
            AddBox(fx - 1, fx + 1, fy - 1, fy + 1, -0.7, 0, 30, 32, 36);
        }

        // Rotor indicator windows on the front face (dark frame + lit letter disc).
        foreach (var wx in new[] { -3.2, 0, 3.2 })
        {
            AddBox(wx - 1.0, wx + 1.0, -10.15, -9.95, 5.8, 7.8, 12, 14, 16);
            _faces.Add(new Face3(
                [V(wx - 0.7, -10.18, 6.1), V(wx + 0.7, -10.18, 6.1),
                 V(wx + 0.7, -10.18, 7.5), V(wx - 0.7, -10.18, 7.5)],
                205, 195, 165));
        }

        // Nameplate strip (brass).
        AddBox(-5, 5, -10.1, -9.95, 8.3, 8.9, 166, 130, 66);

        // Plugboard sockets (decorative quads on the front face, two rows).
        foreach (var sz in new[] { 2.0, 4.4 })
        {
            for (var i = 0; i < 10; i++)
            {
                var sx = -9.9 + i * 2.2;
                _faces.Add(new Face3(
                    [V(sx - 0.28, -10.02, sz - 0.28), V(sx + 0.28, -10.02, sz - 0.28),
                     V(sx + 0.28, -10.02, sz + 0.28), V(sx - 0.28, -10.02, sz + 0.28)],
                    15, 16, 18));
            }
        }

        AddPlugCables();

        // Keyboard: three QWERTZ rows of round keys on the front deck.
        AddKeyRow(Row1, -4.0);
        AddKeyRow(Row2, -6.2);
        AddKeyRow(Row3, -8.4);

        // Exploded view: the three rotor drums float above the deck, nickel/brass/ivory.
        if (IsExploded)
        {
            AddExplodedRotors();
        }

        // Lid, hinged at the rear top edge (opened wider in exploded view so the lampboard
        // stays visible); lampboard on its inner face.
        BuildLid(IsExploded ? -130 : -100);
    }

    /// <summary>Exploded-view rotor drums: three stepped cylinders hovering over the top
    /// deck in the fast/middle/slow positions, each with a dark index ring.</summary>
    private void AddExplodedRotors()
    {
        var drums = new (double X, byte R, byte G, byte B)[]
        {
            (-4.2, 166, 130, 66),  // fast — brass
            (0, 182, 188, 194),    // middle — nickel
            (4.2, 205, 195, 165),  // slow — ivory
        };

        foreach (var (x, r, g, b) in drums)
        {
            AddCylinder(x, -2.0, 1.7, DeckZ + 6.0, DeckZ + 10.5, 14, r, g, b, cap: true);
            // Index ring (dark band near the top of the drum).
            AddCylinder(x, -2.0, 1.78, DeckZ + 9.8, DeckZ + 10.2, 14, 24, 26, 28, cap: false);
        }
    }

    private void AddKeyRow(string row, double y)
    {
        foreach (var (letter, x) in RowLayout(row))
        {
            AddCylinder(x, y, KeyRadius, DeckZ, DeckZ + 1.15, 8, 38, 40, 44, key: letter, cap: true);
        }
    }

    /// <summary>Decorative Steckerbrett plug cables: sagging ribbons in front of the
    /// front panel, connecting socket pairs in mixed colours.</summary>
    private void AddPlugCables()
    {
        var colors = new (byte R, byte G, byte B)[]
        {
            (192, 57, 43), (21, 101, 192), (46, 125, 50), (251, 192, 45), (226, 226, 226),
        };
        var pairs = new (int A, double Za, int B, double Zb)[]
        {
            (0, 2.0, 4, 4.4), (2, 4.4, 7, 2.0), (5, 2.0, 9, 4.4), (1, 2.0, 6, 4.4), (3, 4.4, 8, 2.0),
        };
        const double cableY = -10.45;

        for (var c = 0; c < pairs.Length; c++)
        {
            var (a, za, b, zb) = pairs[c];
            var ax = -9.9 + a * 2.2;
            var bx = -9.9 + b * 2.2;
            var sag = 1.1 + Math.Abs(bx - ax) * 0.05;
            var (cr, cg, cb) = colors[c % colors.Length];

            V3 At(double t) =>
                V(ax + (bx - ax) * t, cableY, za + (zb - za) * t - sag * Math.Sin(Math.PI * t));

            const int segments = 9;
            var previous = At(0);
            for (var s = 1; s <= segments; s++)
            {
                var current = At(s / (double)segments);
                var dx = current.X - previous.X;
                var dz = current.Z - previous.Z;
                var len = Math.Sqrt(dx * dx + dz * dz);
                if (len > 1e-9)
                {
                    var px = -dz / len * 0.11;
                    var pz = dx / len * 0.11;
                    _faces.Add(new Face3(
                        [V(previous.X - px, cableY, previous.Z - pz),
                         V(current.X - px, cableY, current.Z - pz),
                         V(current.X + px, cableY, current.Z + pz),
                         V(previous.X + px, cableY, previous.Z + pz)],
                        cr, cg, cb));
                }

                previous = current;
            }
        }
    }

    private void BuildLid(double openDegrees)
    {
        const double hingeY = 10;
        const double hingeZ = DeckZ;
        var theta = openDegrees * Math.PI / 180;
        var cos = Math.Cos(theta);
        var sin = Math.Sin(theta);

        V3 RotateLid(V3 v)
        {
            var dy = v.Y - hingeY;
            var dz = v.Z - hingeZ;
            return new V3(v.X, hingeY + dy * cos - dz * sin, hingeZ + dy * sin + dz * cos);
        }

        // Lid shell (closed-position coords, then rotated about the hinge).
        AddBoxTransformed(-13, 13, -3, 10, DeckZ, DeckZ + 1.4, 52, 56, 62, RotateLid);

        // Lampboard lamps on the inner face (ivory glass quads just below the lid underside;
        // they flash amber when the enciphered letter lights).
        var rows = new (string Row, double Y)[] { (Row1, 0.0), (Row2, 2.6), (Row3, 5.2) };
        foreach (var (row, y) in rows)
        {
            foreach (var (letter, x) in RowLayout(row))
            {
                var z = DeckZ - 0.06;
                var pts = new[]
                {
                    // Reversed winding so the face normal points out of the opened lid
                    // (toward the camera); otherwise back-face culling hides the lampboard.
                    RotateLid(V(x - 0.5, y - 0.5, z)),
                    RotateLid(V(x - 0.5, y + 0.5, z)),
                    RotateLid(V(x + 0.5, y + 0.5, z)),
                    RotateLid(V(x + 0.5, y - 0.5, z)),
                };
                _faces.Add(new Face3(pts, 214, 208, 192, key: letter, lamp: true));
            }
        }
    }

    // ------------------------------------------------------------------
    // Primitive builders (CCW-outward winding)
    // ------------------------------------------------------------------

    private void AddBox(double x0, double x1, double y0, double y1, double z0, double z1,
        byte r, byte g, byte b, char? key = null)
    {
        // +Z top
        _faces.Add(new Face3([V(x0, y0, z1), V(x1, y0, z1), V(x1, y1, z1), V(x0, y1, z1)], r, g, b, key));
        // -Z bottom
        _faces.Add(new Face3([V(x0, y1, z0), V(x1, y1, z0), V(x1, y0, z0), V(x0, y0, z0)], r, g, b, key));
        // +Y back
        _faces.Add(new Face3([V(x1, y1, z0), V(x0, y1, z0), V(x0, y1, z1), V(x1, y1, z1)], r, g, b, key));
        // -Y front
        _faces.Add(new Face3([V(x0, y0, z0), V(x1, y0, z0), V(x1, y0, z1), V(x0, y0, z1)], r, g, b, key));
        // +X right
        _faces.Add(new Face3([V(x1, y0, z0), V(x1, y1, z0), V(x1, y1, z1), V(x1, y0, z1)], r, g, b, key));
        // -X left
        _faces.Add(new Face3([V(x0, y0, z0), V(x0, y0, z1), V(x0, y1, z1), V(x0, y1, z0)], r, g, b, key));
    }

    private void AddBoxTransformed(double x0, double x1, double y0, double y1, double z0, double z1,
        byte r, byte g, byte b, Func<V3, V3> transform)
    {
        V3 T(double x, double y, double z) => transform(new V3(x, y, z));
        _faces.Add(new Face3([T(x0, y0, z1), T(x1, y0, z1), T(x1, y1, z1), T(x0, y1, z1)], r, g, b));
        _faces.Add(new Face3([T(x0, y1, z0), T(x1, y1, z0), T(x1, y0, z0), T(x0, y0, z0)], r, g, b));
        _faces.Add(new Face3([T(x1, y1, z0), T(x0, y1, z0), T(x0, y1, z1), T(x1, y1, z1)], r, g, b));
        _faces.Add(new Face3([T(x0, y0, z0), T(x1, y0, z0), T(x1, y0, z1), T(x0, y0, z1)], r, g, b));
        _faces.Add(new Face3([T(x1, y0, z0), T(x1, y1, z0), T(x1, y1, z1), T(x1, y0, z1)], r, g, b));
        _faces.Add(new Face3([T(x0, y0, z0), T(x0, y0, z1), T(x0, y1, z1), T(x0, y1, z0)], r, g, b));
    }

    private void AddCylinder(double cx, double cy, double radius, double z0, double z1, int sides,
        byte r, byte g, byte b, char? key = null, bool cap = false)
    {
        for (var i = 0; i < sides; i++)
        {
            var a0 = 2 * Math.PI * i / sides;
            var a1 = 2 * Math.PI * (i + 1) / sides;
            var b0 = V(cx + radius * Math.Cos(a0), cy + radius * Math.Sin(a0), z0);
            var b1 = V(cx + radius * Math.Cos(a1), cy + radius * Math.Sin(a1), z0);
            var t1 = V(cx + radius * Math.Cos(a1), cy + radius * Math.Sin(a1), z1);
            var t0 = V(cx + radius * Math.Cos(a0), cy + radius * Math.Sin(a0), z1);
            _faces.Add(new Face3([b0, b1, t1, t0], r, g, b, key));
        }

        if (cap)
        {
            var top = new V3[sides];
            for (var i = 0; i < sides; i++)
            {
                var a = 2 * Math.PI * i / sides;
                top[i] = V(cx + radius * Math.Cos(a), cy + radius * Math.Sin(a), z1);
            }

            _faces.Add(new Face3(top, (byte)Math.Min(255, r + 18), (byte)Math.Min(255, g + 18),
                (byte)Math.Min(255, b + 18), key));
        }
    }

    private static V3 V(double x, double y, double z) => new(x, y, z);
}