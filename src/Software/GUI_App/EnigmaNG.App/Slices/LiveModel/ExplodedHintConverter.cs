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
            ? "Exploded view — components separated; press a key to trace the signal."
            : "Assembled — press a key to trace the signal through the machine.";

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}