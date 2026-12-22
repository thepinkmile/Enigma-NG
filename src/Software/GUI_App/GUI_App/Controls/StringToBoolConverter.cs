using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Converts a string to a bool: true when the value is a non-null, non-blank string.
/// Used to show/hide optional image blocks (e.g. a location with no place photo).
/// </summary>
public sealed class StringToBoolConverter : IValueConverter
{
    public static readonly StringToBoolConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string s && !string.IsNullOrWhiteSpace(s);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}