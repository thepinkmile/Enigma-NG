using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Maps the exploded-view toggle to a short hint caption under the signal-path visual.
/// </summary>
public sealed class ExplodedHintConverter : IValueConverter
{
    public static readonly ExplodedHintConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true
            ? "Exploded view — components separated; Enter or SEND traces the signal once."
            : "Assembled — type into INPUT, then Enter or SEND traces the signal once.";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}