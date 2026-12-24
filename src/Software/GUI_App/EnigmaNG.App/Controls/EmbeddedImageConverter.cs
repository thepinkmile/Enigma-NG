using System;
using System.Collections.Concurrent;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Converts an embedded image filename (e.g. "alan-turing.jpg") into a <see cref="Bitmap"/>
/// loaded from the app's Assets/Images avares bundle (see EnigmaNG.Desktop.csproj). Returns null for
/// missing/blank/unreadable files so views can fall back to a placeholder. Bitmaps are cached
/// per filename to avoid re-decoding on every list virtualisation pass.
/// </summary>
public sealed class EmbeddedImageConverter : IValueConverter
{
    public static readonly EmbeddedImageConverter Instance = new();

    // Assembly-qualified: embedded educational images live in the EnigmaNG.App core library
    // (PER_OS_BUILD_PLAN.md split); the head exe (Enigmatic.exe) carries no Avalonia resources.
    private const string AvaresPrefix = "avares://EnigmaNG.App/Assets/Images/";
    private static readonly ConcurrentDictionary<string, Bitmap> Cache = new();

    /// <summary>Filenames whose asset could not be loaded. ConcurrentDictionary cannot store
    /// null values, so misses are tracked separately (and never retried per virtualisation).</summary>
    private static readonly ConcurrentDictionary<string, byte> Misses = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string fileName || string.IsNullOrWhiteSpace(fileName))
        {
            return null;
        }

        if (Misses.ContainsKey(fileName))
        {
            return null;
        }

        if (Cache.TryGetValue(fileName, out var cached))
        {
            return cached;
        }

        try
        {
            // Load via AssetLoader: the Bitmap(string) constructor treats the value as a
            // FILESYSTEM path and silently yields nothing for avares:// URIs. Open the
            // embedded stream and decode from it (also serves as the existence probe —
            // AssetLoader.Open throws synchronously for a missing resource).
            using var stream = AssetLoader.Open(new Uri(AvaresPrefix + fileName));
            var bitmap = new Bitmap(stream);
            Cache[fileName] = bitmap;
            return bitmap;
        }
        catch
        {
            // Missing or corrupt asset: remember the miss so the view shows its placeholder.
            Misses[fileName] = 0;
            return null;
        }
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}