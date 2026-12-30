using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Converts any object to a bool: true when the value is non-null. Used to collapse the
/// Map slice's right-hand detail pane when no location is selected (owner layout
/// requirement: the pane shows ONLY the selected location's content and hides otherwise).
/// </summary>
public sealed class NotNullToBoolConverter : IValueConverter
{
    public static readonly NotNullToBoolConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}