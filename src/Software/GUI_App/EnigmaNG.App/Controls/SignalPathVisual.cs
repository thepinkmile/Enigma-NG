using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Animated Enigma signal-path visualisation (M5, No-Hardware mode). Draws the component
/// chain — keyboard → plugboard → three rotors → reflector → lampboard — as connected nodes
/// that can "explode" (stagger vertically) for an exploded view, plus a glowing pulse that
/// travels the chain to show the signal's forward/return path on each key stroke.
/// </summary>
public sealed class SignalPathVisual : Control
{
    private static readonly string[] Labels =
        ["KEYBOARD", "PLUGBOARD", "ROTOR III", "ROTOR II", "ROTOR I", "UKW-B", "LAMPBOARD"];

    private const double NodeWidth = 100;
    private const double NodeHeight = 46;
    private const double PadX = 56;
    private const double ExplodeStagger = 26;

    private static readonly IBrush NodeFill = Brush.Parse("#002B22");
    private static readonly IBrush NodeBorder = Brush.Parse("#005D4F");
    private static readonly IBrush NodeLabel = Brush.Parse("#80CBC4");
    private static readonly IBrush ActiveFill = Brush.Parse("#1B3A2E");
    private static readonly IBrush ActiveBorder = Brush.Parse("#FFB300");
    private static readonly IBrush ActiveLabel = Brush.Parse("#FFB300");
    private static readonly IBrush LinkBrush = Brush.Parse("#005D4F");
    private static readonly IBrush PulseFill = Brush.Parse("#FFD54F");
    private static readonly IBrush PulseGlow = Brush.Parse("#55FFB300");
    private static readonly Typeface LabelTypeface = Typeface.Default;

    public static readonly StyledProperty<bool> IsExplodedProperty =
        AvaloniaProperty.Register<SignalPathVisual, bool>(nameof(IsExploded));

    /// <summary>Continuous pulse position along the chain (0 = keyboard … 6 = lampboard); negative hides it.</summary>
    public static readonly StyledProperty<double> PulsePositionProperty =
        AvaloniaProperty.Register<SignalPathVisual, double>(nameof(PulsePosition), -1.0);

    /// <summary>Node index to highlight (amber), or -1 for none.</summary>
    public static readonly StyledProperty<int> ActiveNodeProperty =
        AvaloniaProperty.Register<SignalPathVisual, int>(nameof(ActiveNode), -1);

    public bool IsExploded { get => GetValue(IsExplodedProperty); set => SetValue(IsExplodedProperty, value); }
    public double PulsePosition { get => GetValue(PulsePositionProperty); set => SetValue(PulsePositionProperty, value); }
    public int ActiveNode { get => GetValue(ActiveNodeProperty); set => SetValue(ActiveNodeProperty, value); }

    /// <summary>Number of nodes in the chain (7 for the standard Enigma signal path).</summary>
    public int NodeCount => Labels.Length;

    static SignalPathVisual()
    {
        AffectsRender<SignalPathVisual>(IsExplodedProperty, PulsePositionProperty, ActiveNodeProperty);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(default, Bounds.Size);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        // Links between consecutive node centres.
        var linkPen = new Pen(LinkBrush, 2);
        for (var i = 0; i < Labels.Length - 1; i++)
        {
            context.DrawLine(linkPen, NodeCenter(i, bounds), NodeCenter(i + 1, bounds));
        }

        // Nodes.
        for (var i = 0; i < Labels.Length; i++)
        {
            DrawNode(context, i, bounds);
        }

        // Travelling pulse.
        if (PulsePosition >= 0)
        {
            var p = PulsePoint(PulsePosition, bounds);
            context.DrawEllipse(PulseGlow, null, p, 16, 16);
            context.DrawEllipse(PulseFill, null, p, 7, 7);
        }
    }

    private void DrawNode(DrawingContext context, int index, Rect bounds)
    {
        var centre = NodeCenter(index, bounds);
        var active = index == ActiveNode;
        var rect = new Rect(
            centre.X - NodeWidth / 2,
            centre.Y - NodeHeight / 2,
            NodeWidth,
            NodeHeight);

        var geometry = new RectangleGeometry(rect, 8, 8);
        context.DrawGeometry(
            active ? ActiveFill : NodeFill,
            new Pen(active ? ActiveBorder : NodeBorder, active ? 2 : 1),
            geometry);

        var label = Labels[index];
        var formatted = new FormattedText(
            label, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, LabelTypeface,
            9.5, active ? ActiveLabel : NodeLabel);
        context.DrawText(
            formatted,
            new Point(centre.X - formatted.Width / 2, centre.Y - formatted.Height / 2));
    }

    private Point NodeCenter(int index, Rect bounds)
    {
        var cx = PadX + index * (bounds.Width - 2 * PadX) / (Labels.Length - 1);
        var cy = bounds.Height / 2;
        if (IsExploded)
        {
            cy += index % 2 == 0 ? -ExplodeStagger : ExplodeStagger;
        }

        return new Point(cx, cy);
    }

    private Point PulsePoint(double position, Rect bounds)
    {
        var clamped = Math.Clamp(position, 0, Labels.Length - 1);
        var lower = (int)Math.Floor(clamped);
        var upper = Math.Min(lower + 1, Labels.Length - 1);
        var t = clamped - lower;
        var a = NodeCenter(lower, bounds);
        var b = NodeCenter(upper, bounds);
        return new Point(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    }
}