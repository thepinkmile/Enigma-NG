using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Circular ring gauge (wireframe 01 "Live Telemetry" dials): a muted track ring with a
/// coloured progress arc sweeping clockwise from 12 o'clock, sized to the smaller of the
/// control's dimensions. Centre text is overlaid by the caller (see DashboardView).
/// </summary>
public sealed class RingGauge : Control
{
    /// <summary>Current value the arc represents.</summary>
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<RingGauge, double>(nameof(Value));

    /// <summary>Full-scale value (arc sweeps 360° at Maximum).</summary>
    public static readonly StyledProperty<double> MaximumProperty =
        AvaloniaProperty.Register<RingGauge, double>(nameof(Maximum), 100.0);

    /// <summary>Brush for the progress arc.</summary>
    public static readonly StyledProperty<IBrush?> RingBrushProperty =
        AvaloniaProperty.Register<RingGauge, IBrush?>(nameof(RingBrush));

    /// <summary>Brush for the background track ring.</summary>
    public static readonly StyledProperty<IBrush?> TrackBrushProperty =
        AvaloniaProperty.Register<RingGauge, IBrush?>(nameof(TrackBrush), Brush.Parse("#003D33"));

    /// <summary>Stroke thickness of both rings, in pixels.</summary>
    public static readonly StyledProperty<double> StrokeThicknessProperty =
        AvaloniaProperty.Register<RingGauge, double>(nameof(StrokeThickness), 14.0);

    public double Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double Maximum { get => GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public IBrush? RingBrush { get => GetValue(RingBrushProperty); set => SetValue(RingBrushProperty, value); }
    public IBrush? TrackBrush { get => GetValue(TrackBrushProperty); set => SetValue(TrackBrushProperty, value); }
    public double StrokeThickness { get => GetValue(StrokeThicknessProperty); set => SetValue(StrokeThicknessProperty, value); }

    static RingGauge()
    {
        AffectsRender<RingGauge>(ValueProperty, MaximumProperty, RingBrushProperty, TrackBrushProperty, StrokeThicknessProperty);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(default, Bounds.Size);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        var stroke = Math.Max(1, StrokeThickness);
        var radius = Math.Min(bounds.Width, bounds.Height) / 2 - stroke / 2;
        if (radius <= 0)
        {
            return;
        }

        var center = bounds.Center;

        // Track ring (full circle).
        if (TrackBrush is not null)
        {
            context.DrawEllipse(null, new Pen(TrackBrush, stroke), center, radius, radius);
        }

        // Progress arc (clockwise from 12 o'clock).
        var fraction = Maximum > 0 ? Math.Clamp(Value / Maximum, 0, 1) : 0;
        if (fraction > 0 && RingBrush is not null)
        {
            var sweep = 360 * fraction;
            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(PointOnCircle(center, radius, -90), false);
                ctx.ArcTo(
                    PointOnCircle(center, radius, -90 + sweep),
                    new Size(radius, radius),
                    0,
                    sweep > 180,
                    SweepDirection.Clockwise,
                    true);
            }

            context.DrawGeometry(null, new Pen(RingBrush, stroke) { LineCap = PenLineCap.Round }, geometry);
        }
    }

    private static Point PointOnCircle(Point center, double radius, double degrees)
    {
        var rad = degrees * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(rad), center.Y + radius * Math.Sin(rad));
    }
}