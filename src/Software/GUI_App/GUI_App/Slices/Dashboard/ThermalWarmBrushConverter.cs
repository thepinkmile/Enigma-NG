using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Dashboard;

/// <summary>
/// Colours the wireframe-01 "Thermal Monitor" status chip: amber when temperatures are
/// warm (<see cref="DashboardViewModel.IsThermalWarm"/>), calm teal otherwise.
/// </summary>
public sealed class ThermalWarmBrushConverter : IValueConverter
{
    public static readonly ThermalWarmBrushConverter Instance = new();

    private static readonly IBrush WarmBrush = new SolidColorBrush(Color.Parse("#FFB300"));
    private static readonly IBrush NominalBrush = new SolidColorBrush(Color.Parse("#A5D6A7"));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? WarmBrush : NominalBrush;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}