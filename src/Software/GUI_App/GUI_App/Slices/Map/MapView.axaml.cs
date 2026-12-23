using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Educational Map slice view (wireframe 06), Google-maps style: the embedded
/// equirectangular world topographic map (2048×1024, exact 2:1 full-world extent) is
/// drawn on a world layer with a scale+translate camera; scroll-wheel zooms around the
/// cursor and press-drag pans. Alliance-coloured diamond pins live in a screen-space
/// overlay so they stay a constant size at any zoom, and are repositioned from the
/// camera on every change.
/// </summary>
public partial class MapView : UserControl
{
    private static readonly IBrush SelectedFill = Brush.Parse("#FFB300");
    private static readonly IBrush SelectedStroke = Brush.Parse("#E65100");
    private static readonly IBrush AlliedFill = Brush.Parse("#64B5F6");
    private static readonly IBrush AlliedStroke = Brush.Parse("#1565C0");
    private static readonly IBrush AxisFill = Brush.Parse("#CF6679");
    private static readonly IBrush AxisStroke = Brush.Parse("#C62828");

    private const double ZoomStep = 1.15;

    private readonly ScaleTransform _scale = new(1, 1);
    private readonly TranslateTransform _translate = new();
    private readonly Canvas _pinOverlay = new();
    private readonly List<PinEntry> _pins = [];

    private bool _subscribed;
    private bool _panning;
    private Point _panStart;
    private double _minScale = 0.1;
    private double _maxScale = 20;
    private bool _cameraReady;

    private static Bitmap? _worldMap;

    /// <summary>
    /// Loads the embedded world map. The <see cref="Bitmap"/> string constructor only
    /// accepts filesystem paths, so embedded assets must go through
    /// <see cref="Avalonia.Platform.AssetLoader.Open"/>.
    /// </summary>
    private static Bitmap LoadWorldMap()
    {
        if (_worldMap is not null)
        {
            return _worldMap;
        }

        try
        {
            using var stream = AssetLoader.Open(new Uri("avares://Enigmatic/Assets/Images/equirect-world-topographic.jpg"));
            _worldMap = new Bitmap(stream);
        }
        catch (Exception)
        {
            // Missing-asset fallback: flat dark tile so the UI still renders.
            var fb = new WriteableBitmap(
                new PixelSize(1, 1),
                new Vector(96, 96),
                Avalonia.Platform.PixelFormat.Bgra8888,
                AlphaFormat.Opaque);
            var pixel = new byte[] { 0x12, 0x1A, 0x00, 0xFF };
            using var locked = fb.Lock();
            for (var i = 0; i < pixel.Length; i++)
            {
                System.Runtime.InteropServices.Marshal.WriteByte(
                    new IntPtr(locked.Address.ToInt64() + i), pixel[i]);
            }

            _worldMap = fb;
        }

        return _worldMap;
    }

    private sealed record PinEntry(
        MachineLocation Location,
        Button Pin,
        TextBlock Name,
        TextBlock Count,
        Border? Glow);

    public MapView()
    {
        InitializeComponent();

        // World layer: the base map, scaled/translated by the camera.
        var world = new Canvas { Width = MapViewModel.WorldWidth, Height = MapViewModel.WorldHeight };
        world.RenderTransform = new TransformGroup { Children = { _scale, _translate } };
        var image = new Image
        {
            Source = LoadWorldMap(),
            Width = MapViewModel.WorldWidth,
            Height = MapViewModel.WorldHeight,
            Stretch = Stretch.Fill,
            IsHitTestVisible = false,
        };
        world.Children.Add(image);
        MapCanvas.Children.Add(world);

        // Pin overlay: screen-space so pins/labels keep a constant size at any zoom.
        MapCanvas.Children.Add(_pinOverlay);

        MapCanvas.SizeChanged += (_, _) => FitCameraIfNeeded();
        MapCanvas.PointerWheelChanged += OnWheel;
        MapCanvas.PointerPressed += OnPressed;
        MapCanvas.PointerMoved += OnMoved;
        MapCanvas.PointerReleased += OnReleased;
        Loaded += OnLoaded;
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
                    BuildPins();
                    CentreOnSelected();
                }
                else if (args.PropertyName == nameof(MapViewModel.AllianceFilter))
                {
                    BuildPins();
                }
            };
            _subscribed = true;
        }

        BuildPins();
        FitCameraIfNeeded();
    }

    /// <summary>Recentres the camera on the selected pin (keeping the current zoom),
    /// so list/pin selection brings the location into view.</summary>
    private void CentreOnSelected()
    {
        if (!_cameraReady || DataContext is not MapViewModel viewModel || viewModel.Selected is null)
        {
            return;
        }

        var scale = _scale.ScaleX;
        var screenX = viewModel.WorldX(viewModel.Selected.Longitude) * scale + _translate.X;
        var screenY = viewModel.WorldY(viewModel.Selected.Latitude) * scale + _translate.Y;
        var viewportWidth = MapCanvas.Bounds.Width;
        var viewportHeight = MapCanvas.Bounds.Height;
        if (viewportWidth <= 1 || viewportHeight <= 1)
        {
            return;
        }

        ApplyCamera(scale, viewportWidth / 2 - (screenX - _translate.X), viewportHeight / 2 - (screenY - _translate.Y));
    }

    /// <summary>Fits the European-theatre window (VM constants) to the viewport once.</summary>
    private void FitCameraIfNeeded()
    {
        if (_cameraReady || DataContext is not MapViewModel vm)
        {
            return;
        }

        var viewportWidth = MapCanvas.Bounds.Width;
        var viewportHeight = MapCanvas.Bounds.Height;
        if (viewportWidth <= 1 || viewportHeight <= 1)
        {
            return;
        }

        var x0 = vm.WorldX(MapViewModel.MinLon);
        var x1 = vm.WorldX(MapViewModel.MaxLon);
        var y0 = vm.WorldY(MapViewModel.MaxLat);
        var y1 = vm.WorldY(MapViewModel.MinLat);
        var scale = Math.Min(viewportWidth / (x1 - x0), viewportHeight / (y1 - y0));

        _minScale = scale * 0.6;
        _maxScale = scale * 10;
        ApplyCamera(
            scale,
            (viewportWidth - (x1 - x0) * scale) / 2 - x0 * scale,
            (viewportHeight - (y1 - y0) * scale) / 2 - y0 * scale);
        _cameraReady = true;
    }

    private void ApplyCamera(double scale, double translationX, double translationY)
    {
        _scale.ScaleX = _scale.ScaleY = scale;
        _translate.X = translationX;
        _translate.Y = translationY;
        UpdatePinPositions();
    }

    private void OnWheel(object? sender, PointerWheelEventArgs e)
    {
        var current = _scale.ScaleX;
        if (current <= 0)
        {
            return;
        }

        var factor = e.Delta.Y > 0 ? ZoomStep : 1 / ZoomStep;
        var next = Math.Clamp(current * factor, _minScale, _maxScale);
        if (Math.Abs(next - current) < 1e-6)
        {
            return;
        }

        // Zoom around the cursor: keep the world point under the pointer fixed.
        var pointer = e.GetPosition(MapCanvas);
        var k = next / current;
        ApplyCamera(next, pointer.X - k * (pointer.X - _translate.X), pointer.Y - k * (pointer.Y - _translate.Y));
        e.Handled = true;
    }

    private void OnPressed(object? sender, PointerPressedEventArgs e)
    {
        // Pins are buttons — let their clicks through instead of starting a pan.
        if (e.Source is Button or Border)
        {
            return;
        }

        _panning = true;
        _panStart = e.GetPosition(MapCanvas);
        e.Pointer.Capture(MapCanvas);
    }

    private void OnMoved(object? sender, PointerEventArgs e)
    {
        if (!_panning)
        {
            return;
        }

        var pointer = e.GetPosition(MapCanvas);
        ApplyCamera(_scale.ScaleX, _translate.X + pointer.X - _panStart.X, _translate.Y + pointer.Y - _panStart.Y);
        _panStart = pointer;
    }

    private void OnFilterAll(object? sender, RoutedEventArgs e) => SetFilter("All");

    private void OnFilterAllied(object? sender, RoutedEventArgs e) => SetFilter("Allied");

    private void OnFilterAxis(object? sender, RoutedEventArgs e) => SetFilter("Axis");

    private void SetFilter(string filter)
    {
        if (DataContext is MapViewModel vm)
        {
            vm.AllianceFilter = filter;
        }
    }

    private void OnReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_panning)
        {
            return;
        }

        _panning = false;
        e.Pointer.Capture(null);
    }

    private void BuildPins()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        _pinOverlay.Children.Clear();
        _pins.Clear();

        foreach (var location in vm.VisibleLocations)
        {
            var isSelected = vm.Selected == location;
            var fill = isSelected ? SelectedFill : location.Alliance == Alliance.Axis ? AxisFill : AlliedFill;
            var stroke = isSelected ? SelectedStroke : location.Alliance == Alliance.Axis ? AxisStroke : AlliedStroke;

            Border? glow = null;
            if (isSelected)
            {
                glow = new Border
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
                _pinOverlay.Children.Add(glow);
            }

            var diamond = new Border
            {
                Width = 12,
                Height = 12,
                Background = fill,
                BorderBrush = stroke,
                BorderThickness = new Thickness(1.5),
                RenderTransform = new RotateTransform(45),
            };
            var pin = new Button
            {
                Content = diamond,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(0),
                Width = 22,
                Height = 22,
            };
            ToolTip.SetTip(pin, $"{location.Name}, {location.Country}");
            pin.Click += (_, _) => vm.Selected = location;
            _pinOverlay.Children.Add(pin);

            var name = AddLabel($"{location.Name}", fill, 10, bold: true);
            var count = AddLabel(
                location.EventCount == 1 ? "1 event" : $"{location.EventCount} events",
                Brush.Parse("#78909C"), 8);

            _pins.Add(new PinEntry(location, pin, name, count, glow));
        }

        UpdatePinPositions();
    }

    private TextBlock AddLabel(string text, IBrush foreground, double fontSize, bool bold = false)
    {
        var label = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            FontWeight = bold ? FontWeight.Bold : FontWeight.Normal,
            Foreground = foreground,
            Width = 120,
            TextAlignment = TextAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            IsHitTestVisible = false,
        };

        _pinOverlay.Children.Add(label);
        return label;
    }

    private void UpdatePinPositions()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        var scale = _scale.ScaleX;
        var translationX = _translate.X;
        var translationY = _translate.Y;

        foreach (var entry in _pins)
        {
            var screenX = vm.WorldX(entry.Location.Longitude) * scale + translationX;
            var screenY = vm.WorldY(entry.Location.Latitude) * scale + translationY;

            Canvas.SetLeft(entry.Pin, screenX - 11);
            Canvas.SetTop(entry.Pin, screenY - 11);
            Canvas.SetLeft(entry.Name, screenX - 60);
            Canvas.SetTop(entry.Name, screenY - 32);
            Canvas.SetLeft(entry.Count, screenX - 60);
            Canvas.SetTop(entry.Count, screenY + 14);

            if (entry.Glow is not null)
            {
                Canvas.SetLeft(entry.Glow, screenX - 17);
                Canvas.SetTop(entry.Glow, screenY - 17);
            }
        }
    }
}