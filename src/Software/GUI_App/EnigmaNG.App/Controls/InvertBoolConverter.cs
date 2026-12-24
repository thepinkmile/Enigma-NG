using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>Inverts a boolean (true → false, false → true).</summary>
public sealed class InvertBoolConverter : IValueConverter
{
    public static readonly InvertBoolConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not true;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not true;
}