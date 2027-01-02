using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Dashboard;

/// <summary>
/// Colours the Power Sources status readouts (owner A12: the active power state must
/// render in the yellow/orange theme accent, never near-black on the dark canvas).
/// Resolves MaterialDesign theme brushes by resource key at conversion time — no hex
/// literals — so the text stays legible in both states: active → <c>Accent</c>,
/// idle/no-input → <c>MutedText</c> (the same muted tone the sibling USB-C and
/// Battery state rows use).
/// </summary>
public sealed class PowerStateBrushConverter : IValueConverter
{
    public static readonly PowerStateBrushConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var key = value is true ? "Accent" : "MutedText";
        // Same resolution pattern as MapView's ThemeBrushOr: theme keys always
        // resolve in-app; the neutral fallback is a pre-initialisation safety net.
        return Application.Current is { } app
               && app.TryGetResource(key, null, out var found)
               && found is IBrush brush
            ? brush
            : new SolidColorBrush(Colors.Gray);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}