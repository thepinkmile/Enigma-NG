using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Educational Map slice view (wireframe 06). The centre pane draws an equirectangular
/// European-theatre graticule with diamond pins projected from each location's lat/long,
/// colour-coded by alliance and highlighted (amber + glow) when selected. Pins and grid are
/// rebuilt on resize and on selection change so positions stay correct.
/// </summary>
public partial class MapView : UserControl
{
    private static readonly IBrush GridLine = Brush.Parse("#2A4A40");
    private static readonly IBrush MutedText = Brush.Parse("#3D6B60");
    private static readonly IBrush SelectedFill = Brush.Parse("#FFB300");
    private static readonly IBrush SelectedStroke = Brush.Parse("#E65100");
    private static readonly IBrush AlliedFill = Brush.Parse("#64B5F6");
    private static readonly IBrush AlliedStroke = Brush.Parse("#1565C0");
    private static readonly IBrush AxisFill = Brush.Parse("#CF6679");
    private static readonly IBrush AxisStroke = Brush.Parse("#C62828");

    private bool _subscribed;

    public MapView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        MapCanvas.SizeChanged += (_, _) => BuildMap();
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        if (!_subscribed)
        {
            vm.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(MapViewModel.Selected))
                {
                    BuildMap();
                }
            };
            _subscribed = true;
        }

        BuildMap();
    }

    private void BuildMap()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        MapCanvas.Children.Clear();

        var width = MapCanvas.Bounds.Width;
        var height = MapCanvas.Bounds.Height;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        DrawGraticule(vm, width, height);

        foreach (var location in vm.Locations)
        {
            DrawPin(vm, location, vm.ProjectX(location.Longitude, width), vm.ProjectY(location.Latitude, height));
        }
    }

    private void DrawGraticule(MapViewModel vm, double width, double height)
    {
        for (var lat = 30; lat <= 60; lat += 10)
        {
            var y = vm.ProjectY(lat, height);
            AddLine(0, y, width, 1);
            AddText($"{lat}°N", 3, y - 11, MutedText, 8);
        }

        for (var lon = -10; lon <= 40; lon += 10)
        {
            var x = vm.ProjectX(lon, width);
            AddLine(x, 0, 1, height);
            var label = lon == 0 ? "0°" : $"{Math.Abs(lon)}°{(lon < 0 ? "W" : "E")}";
            AddText(label, x + 2, height - 13, MutedText, 8);
        }
    }

    private void DrawPin(MapViewModel vm, MachineLocation location, double x, double y)
    {
        var isSelected = vm.Selected == location;
        var fill = isSelected ? SelectedFill : location.Alliance == Alliance.Axis ? AxisFill : AlliedFill;
        var stroke = isSelected ? SelectedStroke : location.Alliance == Alliance.Axis ? AxisStroke : AlliedStroke;

        if (isSelected)
        {
            var glow = new Border
            {
                Width = 34,
                Height = 34,
                CornerRadius = new CornerRadius(17),
                Background = Brushes.Transparent,
                BorderBrush = SelectedFill,
                BorderThickness = new Thickness(2),
                Opacity = 0.5,
                IsHitTestVisible = false,
            };
            Canvas.SetLeft(glow, x - 17);
            Canvas.SetTop(glow, y - 17);
            MapCanvas.Children.Add(glow);
        }

        var diamond = new Border
        {
            Width = 14,
            Height = 14,
            Background = fill,
            BorderBrush = stroke,
            BorderThickness = new Thickness(2),
            RenderTransform = new RotateTransform(45),
        };
        var pin = new Button
        {
            Content = diamond,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(0),
            Width = 26,
            Height = 26,
        };
        ToolTip.SetTip(pin, $"{location.Name}, {location.Country}");
        pin.Click += (_, _) => vm.Selected = location;
        Canvas.SetLeft(pin, x - 13);
        Canvas.SetTop(pin, y - 13);
        MapCanvas.Children.Add(pin);

        AddText($"{location.Name}, {location.Country}", x - 70, y - 32, fill, 9, bold: true, width: 140);
        var suffix = location.EventCount == 1 ? " event" : " events";
        AddText($"{location.EventCount}{suffix}", x - 70, y + 15, fill, 8, width: 140);
    }

    private void AddLine(double left, double top, double width, double height)
    {
        var line = new Border
        {
            Width = Math.Max(1, width),
            Height = Math.Max(1, height),
            Background = GridLine,
            Opacity = 0.35,
            IsHitTestVisible = false,
        };
        Canvas.SetLeft(line, left);
        Canvas.SetTop(line, top);
        MapCanvas.Children.Add(line);
    }

    private void AddText(string text, double left, double top, IBrush foreground, double fontSize,
        bool bold = false, double width = double.NaN)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
            Foreground = foreground,
            IsHitTestVisible = false,
        };

        if (!double.IsNaN(width))
        {
            label.Width = width;
            label.TextAlignment = TextAlignment.Center;
            label.TextWrapping = TextWrapping.Wrap;
        }

        Canvas.SetLeft(label, left);
        Canvas.SetTop(label, top);
        MapCanvas.Children.Add(label);
    }
}