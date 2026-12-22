using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Horizontal visual chain of a machine's component pipeline: one rounded chip per stage
/// (colour-coded by kind), connected by arrows — keyboard → plugboard → rotors → reflector
/// → lampboard. Used by the Configurations slice to give each educational configuration a
/// visual representation of its setup.
/// </summary>
public sealed class StageChain : Control
{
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
        var width = 0.0;
        foreach (var stage in Stages ?? [])
        {
            var textWidth = MeasureText(StageLabel(stage)) + ChipPadding * 2;
            width += textWidth;
        }

        var count = (Stages?.Count ?? 0) - 1;
        if (count > 0)
        {
            width += count * ChipGap;
        }

        return new Size(Math.Ceiling(width), ChipHeight);
    }

    public override void Render(DrawingContext context)
    {
        var stages = Stages;
        if (stages is null || stages.Count == 0)
        {
            return;
        }

        var x = 0.0;
        var y = (Bounds.Height - ChipHeight) / 2;
        for (var i = 0; i < stages.Count; i++)
        {
            var stage = stages[i];
            var label = StageLabel(stage);
            var chipWidth = MeasureText(label) + ChipPadding * 2;

            var fill = GetFill(stage, i);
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
            if (i < stages.Count - 1)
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