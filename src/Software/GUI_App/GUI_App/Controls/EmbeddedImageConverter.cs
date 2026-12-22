using System;
using System.Collections.Concurrent;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;

namespace GUI_App.Controls;

/// <summary>
/// Converts an embedded image filename (e.g. "alan-turing.jpg") into a <see cref="Bitmap"/>
/// loaded from the app's Assets/Images avares bundle (see GUI_App.csproj). Returns null for
/// missing/blank/unreadable files so views can fall back to a placeholder. Bitmaps are cached
/// per filename to avoid re-decoding on every list virtualisation pass.
/// </summary>
public sealed class EmbeddedImageConverter : IValueConverter
{
    public static readonly EmbeddedImageConverter Instance = new();

    private const string AvaresPrefix = "avares://GUI_App/Assets/Images/";
    private static readonly ConcurrentDictionary<string, Bitmap?> Cache = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string fileName || string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        return Cache.GetOrAdd(fileName, Load);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static Bitmap? Load(string fileName)
    {
        try
        {
            return new Bitmap(AvaresPrefix + fileName);
        }
        catch
        {
            // Missing or corrupt asset: cache null so the view shows its placeholder.
            return null;
        }
    }
}