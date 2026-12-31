using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Timeline;

/// <summary>
/// Maps a timeline <see cref="Theater"/> to its track/marker colour so the keyboard-accessible
/// event list dots match the canvas tracks (same palette the TimelineView markers use; the Map
/// slice solves the equivalent problem with its own TheatreToBrushConverter).
/// </summary>
public sealed class TheaterToBrushConverter : IValueConverter
{
    public static readonly TheaterToBrushConverter Instance = new();

    private static readonly IBrush German = Brush.Parse("#C62828");
    private static readonly IBrush AsiaPacific = Brush.Parse("#E65100");
    private static readonly IBrush Allied = Brush.Parse("#1565C0");

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Theater t ? t switch
        {
            Theater.German => German,
            Theater.AsiaPacific => AsiaPacific,
            Theater.Allied => Allied,
            _ => Allied,
        } : Allied;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}