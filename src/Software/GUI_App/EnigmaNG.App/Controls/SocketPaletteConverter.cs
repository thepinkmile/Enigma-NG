using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Steckerbrett socket palette (Configuration screen, wireframe 03): maps the "cabled"
/// boolean to the socket fill or label colour. Parameter "fill" → background; "text" →
/// foreground. Cabled sockets glow amber; uncabled sockets stay dark.
/// </summary>
public sealed class SocketPaletteConverter : IValueConverter
{
    public static readonly SocketPaletteConverter Instance = new();

    private static readonly IBrush CabledFill = Brush.Parse("#FFB300");
    private static readonly IBrush UncabledFill = Brush.Parse("#002B22");
    private static readonly IBrush CabledText = Brush.Parse("#001208");
    private static readonly IBrush UncabledText = Brush.Parse("#80CBC4");

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var cabled = value is true;
        return (parameter as string) == "text"
            ? cabled ? CabledText : UncabledText
            : cabled ? CabledFill : UncabledFill;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}