using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Maps a <see cref="Theatre"/> to its pin/list-dot colour (wireframe 06 legend):
/// German = red #CF6679, Allied = blue #64B5F6, Asia / Pacific = amber-orange #FFB74D,
/// Other / Neutral = grey #B0BEC5. The selected-pin highlight (#FFB300) is handled
/// separately when the map draws pins.
/// </summary>
public sealed class TheatreToBrushConverter : IValueConverter
{
    public static readonly TheatreToBrushConverter Instance = new();

    private static readonly IBrush German = Brush.Parse("#CF6679");
    private static readonly IBrush Allied = Brush.Parse("#64B5F6");
    private static readonly IBrush AsiaPacific = Brush.Parse("#FFB74D");
    private static readonly IBrush Other = Brush.Parse("#B0BEC5");

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Theatre t ? t switch
        {
            Theatre.German => German,
            Theatre.AsiaPacific => AsiaPacific,
            Theatre.Allied => Allied,
            _ => Other,
        } : Other;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}