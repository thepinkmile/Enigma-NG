using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Shell;

/// <summary>
/// Colours a nav icon/label amber when the bound <see cref="SliceId"/> equals the
/// ConverterParameter slice name, otherwise the inactive teal. Keeps the rail's
/// active-item highlight declarative (wireframe: amber #FFB300 on #80CBC4).
/// NOTE: Avalonia has no tri-state Visibility enum — IsVisible is a plain bool,
/// so show/hide bindings bind booleans directly with no converter.
/// </summary>
public sealed class SliceToForegroundConverter : IValueConverter
{
    public static readonly SliceToForegroundConverter Instance = new();

    private static readonly IBrush ActiveBrush = new SolidColorBrush(Color.Parse("#FFB300"));
    private static readonly IBrush InactiveBrush = new SolidColorBrush(Color.Parse("#80CBC4"));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isActive = value is SliceId slice
            && string.Equals(slice.ToString(), parameter as string, StringComparison.Ordinal);
        return isActive ? ActiveBrush : InactiveBrush;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}