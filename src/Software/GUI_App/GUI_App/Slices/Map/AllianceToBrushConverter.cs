using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Maps an <see cref="Alliance"/> to its pin/list-dot colour (wireframe 06):
/// Allied = blue #64B5F6, Axis = red #CF6679. The selected-pin amber highlight is
/// handled separately when the map draws pins.
/// </summary>
public sealed class AllianceToBrushConverter : IValueConverter
{
    public static readonly AllianceToBrushConverter Instance = new();

    private static readonly IBrush Allied = Brush.Parse("#64B5F6");
    private static readonly IBrush Axis = Brush.Parse("#CF6679");

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Alliance a && a == Alliance.Axis ? Axis : Allied;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}