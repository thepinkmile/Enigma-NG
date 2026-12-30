using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Compact Enigma signal-path diagram for the Live Model side panel. Draws the canonical
/// keyboard → plugboard → stator → rotor III → rotor II → rotor I → UKW-B → rotor I → rotor II
/// → rotor III → stator → plugboard → lampboard chain as small connected nodes wrapped over
/// rows, plus a glowing pulse that travels the chain once per stroke (single pass, driven by
/// the host view). The signal enters the rotor stack from the right (rotor III first) and the
/// return path runs back through every rotor, the stator and the plugboard before the lamp.
/// </summary>
public sealed class SignalPathChain : Control
{
    /// <summary>Canonical Enigma I signal chain in signal order.</summary>
    public static readonly IReadOnlyList<string> CanonicalNodes =
    [
        "KEYBOARD", "PLUGBOARD", "STATOR", "ROTOR III", "ROTOR II", "ROTOR I", "UKW-B",
        "ROTOR I", "ROTOR II", "ROTOR III", "STATOR", "PLUGBOARD", "LAMPBOARD",
    ];

    private const double NodeWidth = 46;
    private const double NodeHeight = 18;
    private const double GapX = 5;
    private const double GapY = 12;
    private const double Pad = 2;
    private const double ExplodeStagger = 5;
    private const double LabelSize = 6.5;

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
        AvaloniaProperty.Register<SignalPathChain, bool>(nameof(IsExploded));

    /// <summary>Continuous pulse position along the chain (0 = keyboard … NodeCount-1 = lampboard); negative hides it.</summary>
    public static readonly StyledProperty<double> PulsePositionProperty =
        AvaloniaProperty.Register<SignalPathChain, double>(nameof(PulsePosition), -1.0);

    /// <summary>Node index to highlight (amber), or -1 for none.</summary>
    public static readonly StyledProperty<int> ActiveNodeProperty =
        AvaloniaProperty.Register<SignalPathChain, int>(nameof(ActiveNode), -1);

    public bool IsExploded { get => GetValue(IsExplodedProperty); set => SetValue(IsExplodedProperty, value); }
    public double PulsePosition { get => GetValue(PulsePositionProperty); set => SetValue(PulsePositionProperty, value); }
    public int ActiveNode { get => GetValue(ActiveNodeProperty); set => SetValue(ActiveNodeProperty, value); }

    /// <summary>Number of nodes in the chain.</summary>
    public int NodeCount => CanonicalNodes.Count;

    static SignalPathChain()
    {
        AffectsRender<SignalPathChain>(IsExplodedProperty, PulsePositionProperty, ActiveNodeProperty);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(default, Bounds.Size);
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        // Links between consecutive node centres.
        var linkPen = new Pen(LinkBrush, 1.5);
        for (var i = 0; i < CanonicalNodes.Count - 1; i++)
            context.DrawLine(linkPen, NodeCenter(i, bounds), NodeCenter(i + 1, bounds));

        for (var i = 0; i < CanonicalNodes.Count; i++)
            DrawNode(context, i, bounds);

        // Travelling pulse.
        if (PulsePosition >= 0)
        {
            var p = PulsePoint(PulsePosition, bounds);
            context.DrawEllipse(PulseGlow, null, p, 10, 10);
            context.DrawEllipse(PulseFill, null, p, 4.5, 4.5);
        }
    }

    private void DrawNode(DrawingContext context, int index, Rect bounds)
    {
        var centre = NodeCenter(index, bounds);
        var active = index == ActiveNode;
        var rect = new Rect(centre.X - NodeWidth / 2, centre.Y - NodeHeight / 2, NodeWidth, NodeHeight);
        context.DrawGeometry(
            active ? ActiveFill : NodeFill,
            new Pen(active ? ActiveBorder : NodeBorder, active ? 1.5 : 1),
            new RectangleGeometry(rect, 4, 4));

        var formatted = new FormattedText(
            CanonicalNodes[index], CultureInfo.InvariantCulture, FlowDirection.LeftToRight, LabelTypeface,
            LabelSize, active ? ActiveLabel : NodeLabel);
        context.DrawText(
            formatted,
            new Point(centre.X - formatted.Width / 2, centre.Y - formatted.Height / 2));
    }

    // Nodes wrap over as many compact rows as fit the available width.
    private static int ColumnsPerRow(Rect bounds)
    {
        var step = NodeWidth + GapX;
        var fit = (int)Math.Floor((bounds.Width - 2 * Pad + GapX) / step);
        return Math.Clamp(fit, 1, CanonicalNodes.Count);
    }

    private Point NodeCenter(int index, Rect bounds)
    {
        var perRow = ColumnsPerRow(bounds);
        var row = index / perRow;
        var column = index % perRow;
        var rowCount = Math.Min(perRow, CanonicalNodes.Count - row * perRow);
        var rows = (CanonicalNodes.Count + perRow - 1) / perRow;
        var step = NodeWidth + GapX;
        var startX = (bounds.Width - (rowCount * step - GapX)) / 2 + NodeWidth / 2;
        var cy = bounds.Height / 2 + (row - (rows - 1) / 2.0) * (NodeHeight + GapY);
        if (IsExploded)
            cy += index % 2 == 0 ? -ExplodeStagger : ExplodeStagger;
        return new Point(startX + column * step, cy);
    }

    private Point PulsePoint(double position, Rect bounds)
    {
        var clamped = Math.Clamp(position, 0, CanonicalNodes.Count - 1);
        var lower = (int)Math.Floor(clamped);
        var upper = Math.Min(lower + 1, CanonicalNodes.Count - 1);
        var t = clamped - lower;
        var a = NodeCenter(lower, bounds);
        var b = NodeCenter(upper, bounds);
        return new Point(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);
    }
}