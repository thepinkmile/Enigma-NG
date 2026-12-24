using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Thermal history line graph (wireframe 01 "Thermal Monitor"): plots CPU and eFuse
/// temperature samples left→right over a fixed Y range (default 40–80 °C) with horizontal
/// gridlines. Samples are evenly spaced; the newest sample sits at the right edge.
/// </summary>
public sealed class ThermalGraph : Control
{
    /// <summary>CPU temperature samples (°C), oldest first.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> CpuSamplesProperty =
        AvaloniaProperty.Register<ThermalGraph, IReadOnlyList<double>?>(nameof(CpuSamples));

    /// <summary>eFuse temperature samples (°C), oldest first.</summary>
    public static readonly StyledProperty<IReadOnlyList<double>?> EfuseSamplesProperty =
        AvaloniaProperty.Register<ThermalGraph, IReadOnlyList<double>?>(nameof(EfuseSamples));

    public static readonly StyledProperty<double> YMinProperty =
        AvaloniaProperty.Register<ThermalGraph, double>(nameof(YMin), 40.0);

    public static readonly StyledProperty<double> YMaxProperty =
        AvaloniaProperty.Register<ThermalGraph, double>(nameof(YMax), 80.0);

    public static readonly StyledProperty<IBrush?> CpuBrushProperty =
        AvaloniaProperty.Register<ThermalGraph, IBrush?>(nameof(CpuBrush), Brush.Parse("#FFB300"));

    public static readonly StyledProperty<IBrush?> EfuseBrushProperty =
        AvaloniaProperty.Register<ThermalGraph, IBrush?>(nameof(EfuseBrush), Brush.Parse("#4FC3F7"));

    public IReadOnlyList<double>? CpuSamples { get => GetValue(CpuSamplesProperty); set => SetValue(CpuSamplesProperty, value); }
    public IReadOnlyList<double>? EfuseSamples { get => GetValue(EfuseSamplesProperty); set => SetValue(EfuseSamplesProperty, value); }
    public double YMin { get => GetValue(YMinProperty); set => SetValue(YMinProperty, value); }
    public double YMax { get => GetValue(YMaxProperty); set => SetValue(YMaxProperty, value); }
    public IBrush? CpuBrush { get => GetValue(CpuBrushProperty); set => SetValue(CpuBrushProperty, value); }
    public IBrush? EfuseBrush { get => GetValue(EfuseBrushProperty); set => SetValue(EfuseBrushProperty, value); }

    static ThermalGraph()
    {
        AffectsRender<ThermalGraph>(
            CpuSamplesProperty, EfuseSamplesProperty, YMinProperty, YMaxProperty, CpuBrushProperty, EfuseBrushProperty);
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(default, Bounds.Size);
        if (bounds.Width <= 40 || bounds.Height <= 30)
        {
            return;
        }

        const double leftPad = 30;
        const double rightPad = 8;
        const double topPad = 8;
        const double bottomPad = 6;

        var plot = new Rect(
            leftPad,
            topPad,
            bounds.Width - leftPad - rightPad,
            bounds.Height - topPad - bottomPad);

        var yRange = Math.Max(1, YMax - YMin);
        var gridPen = new Pen(Brush.Parse("#22FFFFFF"), 1);
        var typeface = Typeface.Default;

        // Horizontal gridlines + °C labels every 10°.
        for (var t = Math.Ceiling(YMin / 10) * 10; t <= YMax; t += 10)
        {
            var y = plot.Top + (1 - (t - YMin) / yRange) * plot.Height;
            context.DrawLine(gridPen, new Point(plot.Left, y), new Point(plot.Right, y));

            var formatted = new FormattedText(
                $"{t:0}°", CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 9, Brush.Parse("#607D8B"));
            context.DrawText(formatted, new Point(2, y - formatted.Height / 2));
        }

        DrawSeries(context, CpuSamples, plot, yRange, YMin, CpuBrush);
        DrawSeries(context, EfuseSamples, plot, yRange, YMin, EfuseBrush);
    }

    private static void DrawSeries(
        DrawingContext context, IReadOnlyList<double>? samples, Rect plot, double yRange, double yMin, IBrush? brush)
    {
        if (samples is null || samples.Count < 2 || brush is null)
        {
            return;
        }

        var pen = new Pen(brush, 2) { LineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            for (var i = 0; i < samples.Count; i++)
            {
                var x = plot.Left + (double)i / (samples.Count - 1) * plot.Width;
                var norm = Math.Clamp((samples[i] - yMin) / yRange, 0, 1);
                var y = plot.Top + (1 - norm) * plot.Height;
                if (i == 0)
                {
                    ctx.BeginFigure(new Point(x, y), false);
                }
                else
                {
                    ctx.LineTo(new Point(x, y), true);
                }
            }
        }

        context.DrawGeometry(null, pen, geometry);
    }
}