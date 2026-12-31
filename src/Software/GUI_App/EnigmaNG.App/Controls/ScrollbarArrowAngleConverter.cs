using System;
using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Layout;

namespace ThePinkMile.Enigmatic.Controls;

/// <summary>
/// Orients the scrollbar line-button arrow glyphs (App.axaml ScrollBarLineUp/DownTemplate)
/// to match the ScrollBar's orientation. The theme's ScrollBar template reuses the same
/// part names (PART_LineUpButton / PART_LineDownButton) for both orientations with no
/// rotation transform, and Shape/Path elements cannot be styled from app-level styles,
/// so the arrow templates carry this converter on the glyph's RotateTransform.
/// ConverterParameter: "Up" (decrease) or "Down" (increase).
/// </summary>
public sealed class ScrollbarArrowAngleConverter : IValueConverter
{
    public static readonly ScrollbarArrowAngleConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var horizontal = value is Orientation.Horizontal;
        var isDown = parameter as string == "Down";
        if (!horizontal)
        {
            return 0d; // vertical arrows already point up/down in the template geometry
        }

        // Horizontal: "Up"/decrease sits on the left edge (point left), "Down"/increase
        // on the right edge (point right).
        return isDown ? 90d : 270d;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}