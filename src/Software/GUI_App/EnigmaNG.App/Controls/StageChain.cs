using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Horizontal visual chain of a machine's signal path: one rounded chip per traversal
/// (colour-coded by kind), connected by arrows. The chain follows the real signal route —
/// keyboard → plugboard → rotors (entry side) → reflector → BACK through the same rotors
/// in reverse (and any plugboard pass) → lampboard — mirroring the return pass the
/// <c>MachineSimulator</c> executes after the reflector reversal. Return traversals are
/// labelled with a "↩ " prefix and keep the colour of their forward traversal.
/// </summary>
public sealed class StageChain : Control
{
    /// <summary>One chip of the rendered chain: a stage traversal plus its signal direction.</summary>
    /// <param name="Stage">The pipeline stage this chip represents.</param>
    /// <param name="IsReturn">True on the post-reflector return pass.</param>
    /// <param name="ForwardIndex">Index of the stage in the definition's forward signal order.</param>
    public readonly record struct ChainNode(MachineStageDefinition Stage, bool IsReturn, int ForwardIndex);

    /// <summary>
    /// Expands a linear stage list into the true signal order: forward stages up to and
    /// including the reflector, then the return pass (the pre-reflector middle stages in
    /// reverse — the signal never goes back to the keyboard), then the lampboard. A
    /// definition without a reflector renders linearly.
    /// </summary>
    public static IReadOnlyList<ChainNode> BuildSignalOrder(IReadOnlyList<MachineStageDefinition>? stages)
    {
        var order = new List<ChainNode>();
        if (stages is null || stages.Count == 0)
        {
            return order;
        }

        var reflector = -1;
        for (var i = 0; i < stages.Count; i++)
        {
            if (stages[i].Kind == MachineStageKind.Reflector)
            {
                reflector = i;
                break;
            }
        }

        if (reflector < 0)
        {
            for (var i = 0; i < stages.Count; i++)
            {
                order.Add(new ChainNode(stages[i], IsReturn: false, ForwardIndex: i));
            }

            return order;
        }

        // Forward pass: keyboard … reflector.
        for (var i = 0; i <= reflector; i++)
        {
            order.Add(new ChainNode(stages[i], IsReturn: false, ForwardIndex: i));
        }

        // Return pass: the same stages in reverse (index 0 is the keyboard — the signal
        // exits to the lampboard instead of returning to the keys).
        for (var i = reflector - 1; i >= 1; i--)
        {
            order.Add(new ChainNode(stages[i], IsReturn: true, ForwardIndex: i));
        }

        // Lampboard last.
        order.Add(new ChainNode(stages[^1], IsReturn: false, ForwardIndex: stages.Count - 1));
        return order;
    }
    private const double ChipHeight = 34;
    private const double ChipGap = 26;
    private const double ChipPadding = 12;
    private const double FontSize = 11;

    public static readonly StyledProperty<IReadOnlyList<MachineStageDefinition>?> StagesProperty =
        AvaloniaProperty.Register<StageChain, IReadOnlyList<MachineStageDefinition>?>(nameof(Stages));

    public IReadOnlyList<MachineStageDefinition>? Stages
    {
        get => GetValue(StagesProperty);
        set => SetValue(StagesProperty, value);
    }

    static StageChain()
    {
        AffectsMeasure<StageChain>(StagesProperty);
        AffectsRender<StageChain>(StagesProperty);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var order = BuildSignalOrder(Stages);
        var width = 0.0;
        foreach (var node in order)
        {
            var textWidth = MeasureText(ChipLabel(node)) + ChipPadding * 2;
            width += textWidth;
        }

        var count = order.Count - 1;
        if (count > 0)
        {
            width += count * ChipGap;
        }

        return new Size(Math.Ceiling(width), ChipHeight);
    }

    public override void Render(DrawingContext context)
    {
        var order = BuildSignalOrder(Stages);
        if (order.Count == 0)
        {
            return;
        }

        var x = 0.0;
        var y = (Bounds.Height - ChipHeight) / 2;
        for (var i = 0; i < order.Count; i++)
        {
            var node = order[i];
            var label = ChipLabel(node);
            var chipWidth = MeasureText(label) + ChipPadding * 2;

            var fill = GetFill(node.Stage, node.ForwardIndex);
            var rect = new Rect(x, y, chipWidth, ChipHeight);
            context.DrawRectangle(fill, null, rect, 8, 8);
            var formatted = new FormattedText(label,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                FontSize,
                Brushes.White);
            context.DrawText(formatted, new Point(x + ChipPadding, y + (ChipHeight - formatted.Height) / 2));

            x += chipWidth;
            if (i < order.Count - 1)
            {
                DrawArrow(context, x + 4, y + ChipHeight / 2, ChipGap - 8);
                x += ChipGap;
            }
        }
    }

    private static void DrawArrow(DrawingContext context, double x, double y, double length)
    {
        var pen = new Pen(Brush.Parse("#3D6B60"), 1.5);
        context.DrawLine(pen, new Point(x, y), new Point(x + length, y));
        var head = new StreamGeometry();
        using (var ctx = head.Open())
        {
            ctx.BeginFigure(new Point(x + length, y), true);
            ctx.LineTo(new Point(x + length - 5, y - 4));
            ctx.LineTo(new Point(x + length - 5, y + 4));
            ctx.EndFigure(true);
        }

        context.DrawGeometry(Brush.Parse("#3D6B60"), null, head);
    }

    private static string ChipLabel(ChainNode node) =>
        (node.IsReturn ? "↩ " : "") + StageLabel(node.Stage);

    private static string StageLabel(MachineStageDefinition stage) =>
        string.IsNullOrWhiteSpace(stage.Label) ? stage.Kind.ToString() : stage.Label;

    private static IBrush GetFill(MachineStageDefinition stage, int rotorIndex) => stage.Kind switch
    {
        MachineStageKind.Keyboard => Brush.Parse("#1565C0"),
        MachineStageKind.Plugboard => Brush.Parse("#B26A00"),
        MachineStageKind.Rotor => Brush.Parse(rotorIndex % 2 == 0 ? "#00695C" : "#00897B"),
        MachineStageKind.Reflector => Brush.Parse("#B03060"),
        MachineStageKind.Lampboard => Brush.Parse("#5D4037"),
        _ => Brush.Parse("#37474F"),
    };

    private double MeasureText(string text)
    {
        var ft = new FormattedText(text,
            System.Globalization.CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            FontSize,
            Brushes.White);
        return ft.Width;
    }
}