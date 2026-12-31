using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using ThePinkMile.Enigmatic.Controls;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>
/// Educational Map slice view (wireframe 06), Google-maps style: a vector world base map
/// (Natural Earth 110m coastlines, public domain — see <see cref="WorldMapLayer"/>) is drawn
/// on a 2048×1024 equirectangular world layer with a scale+translate camera; plain wheel /
/// two-finger swipe pans and Ctrl+wheel (or pinch) zooms around the cursor (UX audit N-9:
/// one scroll convention shared with the Timeline and LiveModel slices), and press-drag
/// pans too. Theatre-coloured diamond pins (wireframe 06
/// legend) live in a screen-space overlay so they stay a constant size at any zoom, and are
/// repositioned from
/// the camera on every change — using the same projection as the coastline layer, so pins
/// land exactly on the geography they represent.
/// </summary>
public partial class MapView : UserControl
{
    private static readonly IBrush SelectedFill = Brush.Parse("#FFB300");
    private static readonly IBrush SelectedStroke = Brush.Parse("#E65100");

    /// <summary>Pin fill/stroke per theatre (wireframe 06 legend colours).</summary>
    private static (IBrush Fill, IBrush Stroke) TheatreColors(Theatre theatre) => theatre switch
    {
        Theatre.German => (Brush.Parse("#CF6679"), Brush.Parse("#C62828")),
        Theatre.AsiaPacific => (Brush.Parse("#FFB74D"), Brush.Parse("#E65100")),
        Theatre.Allied => (Brush.Parse("#64B5F6"), Brush.Parse("#1565C0")),
        _ => (Brush.Parse("#B0BEC5"), Brush.Parse("#546E7A")),
    };

    private const double ZoomStep = 1.15;

    /// <summary>Owner A7: the globe → flat hand-off fires as soon as the flat scale
    /// equivalent to the globe's centre-scale reaches this multiple of the fitted
    /// European-theatre scale, so the flat map always opens DEEPER than the initial
    /// fitted view instead of feeling like a zoom-out.</summary>
    private const double GlobeToFlatHandoffDepth = 2.0;

    /// <summary>Zoom-level indicator dot count — the same 7-dot family the Timeline
    /// slice's zoom controls use (owner A9: explicit zoom controls on the Map).</summary>
    private const int ZoomDotCount = 7;

    private static readonly IBrush ZoomDotFilled = ThemeBrushOr("Accent", Brushes.Transparent);
    private static readonly IBrush ZoomDotEmpty = ThemeBrushOr("MutedText", Brushes.Transparent);

    /// <summary>Screen-space merge radius: locations whose projected positions fall within
    /// this many pixels of a cluster centroid share one cluster marker at the current zoom.</summary>
    private const double ClusterRadius = 56;

    private readonly ScaleTransform _scale = new(1, 1);
    private readonly TranslateTransform _translate = new();
    private readonly Canvas _worldLayer;
    private readonly GlobeLayer _globeLayer = new() { IsVisible = false };
    private readonly Canvas _pinOverlay = new();
    private readonly List<PinEntry> _pins = [];
    private readonly List<ClusterEntry> _clusters = [];

    private bool _subscribed;
    private bool _panning;
    private Point _panStart;
    private double _minScale = 0.1;
    private double _maxScale = 20;
    private bool _cameraReady;

    /// <summary>The fitted European-theatre camera scale (owner A7: the globe → flat
    /// hand-off depth is expressed as a multiple of this).</summary>
    private double _fittedScale = 1;

    /// <summary>Current zoom-level dot index (−1 until first sync); dots rebuild only
    /// when the level changes.</summary>
    private int _zoomDotLevel = -1;

    /// <summary>Resolves a theme brush by resource key (MaterialDesign theme colours
    /// only — never hex literals in new code), falling back to transparent when the
    /// resource is unavailable (e.g. bare headless tests).</summary>
    private static IBrush ThemeBrushOr(string key, IBrush fallback) =>
        Application.Current is { } app && app.TryGetResource(key, null, out var value) && value is IBrush brush
            ? brush
            : fallback;

    /// <summary>Scale at which the current markers were clustered; a different scale means
    /// markers must be rebuilt (clustering is a pure function of zoom, never of pan).</summary>
    private double _clusterScale = double.NaN;

    private sealed record PinEntry(
        MachineLocation Location,
        Button Pin,
        TextBlock Name,
        TextBlock Count,
        Border? Glow);

    private sealed record ClusterEntry(MapCluster Cluster, Button Badge);

    /// <summary>Test hook: number of individual pins currently placed on the overlay.</summary>
    public int PinCountForTest => _pins.Count;

    /// <summary>Test hook: number of cluster markers currently placed on the overlay.</summary>
    public int ClusterCountForTest => _clusters.Count;

    /// <summary>Test hook: locations absorbed into cluster markers (pins + these equals the visible count).</summary>
    public int ClusteredMemberCountForTest => _clusters.Sum(c => c.Cluster.Members.Count);

    /// <summary>Test hook: pins currently visible on the overlay (globe mode hides far-side
    /// pins via back-face culling; flat mode shows all).</summary>
    public int VisiblePinCountForTest => _pins.Count(p => p.Pin.IsVisible);

    /// <summary>Test hook: current flat-map camera scale (world pixels → screen pixels).</summary>
    public double FlatScaleForTest => _scale.ScaleX;

    /// <summary>Test hook: canvas size the flat camera frames.</summary>
    public Size CanvasSizeForTest => MapCanvas.Bounds.Size;

    /// <summary>Test hook: screen position (canvas pixels) of a location under the flat
    /// camera, or null while in globe mode. Used by the golden geography-framing tests
    /// (owner: viewing Paris must keep the Channel and the English pins in view).</summary>
    public Point? FlatScreenPositionForTest(MachineLocation location)
    {
        if (DataContext is not MapViewModel vm || vm.GlobeMode)
        {
            return null;
        }

        return new Point(
            vm.WorldX(location.Longitude) * _scale.ScaleX + _translate.X,
            vm.WorldY(location.Latitude) * _scale.ScaleY + _translate.Y);
    }

    public MapView()
    {
        InitializeComponent();

        // World layer: the vector coastline map, scaled/translated by the camera.
        _worldLayer = new Canvas { Width = MapViewModel.WorldWidth, Height = MapViewModel.WorldHeight };
        _worldLayer.RenderTransform = new TransformGroup { Children = { _scale, _translate } };
        _worldLayer.Children.Add(new WorldMapLayer());
        MapCanvas.Children.Add(_worldLayer);

        // Globe layer (view-mode toggle): orthographic sphere of the SAME geography data;
        // sized to the canvas and hidden until globe mode is enabled.
        MapCanvas.Children.Add(_globeLayer);

        // Pin overlay: screen-space so pins/labels keep a constant size at any zoom.
        MapCanvas.Children.Add(_pinOverlay);

        MapCanvas.SizeChanged += (_, _) =>
        {
            FitCameraIfNeeded();
            _globeLayer.Width = MapCanvas.Bounds.Width;
            _globeLayer.Height = MapCanvas.Bounds.Height;
            if (DataContext is MapViewModel { GlobeMode: true })
            {
                UpdateGlobeVisuals();
            }
        };
        MapCanvas.PointerWheelChanged += OnWheel;
        MapCanvas.PointerPressed += OnPressed;
        MapCanvas.PointerMoved += OnMoved;
        MapCanvas.PointerReleased += OnReleased;
        DataContextChanged += OnDataContextChanged;
        Loaded += OnLoaded;
    }

    private void OnDataContextChanged(object? sender, EventArgs e) => InitializeFromViewModel();

    private void OnLoaded(object? sender, RoutedEventArgs e) => InitializeFromViewModel();

    private void InitializeFromViewModel()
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
                    // Owner requirement: selecting a location brings it into view in BOTH
                    // views — CentreGlobeOn recentres the sphere in globe mode (no-op in
                    // flat mode, where CentreOnSelected above already framed the camera).
                    if (vm.Selected is { } selected)
                    {
                        vm.CentreGlobeOn(selected);
                    }
                }
                else if (args.PropertyName == nameof(MapViewModel.TheatreFilter))
                {
                    BuildPins();
                    SyncFilterChips();
                }
                else if (args.PropertyName == nameof(MapViewModel.GlobeMode))
                {
                    ApplyViewMode();
                }
                else if (args.PropertyName is nameof(MapViewModel.GlobeCentreLatitude)
                    or nameof(MapViewModel.GlobeCentreLongitude)
                    or nameof(MapViewModel.GlobeZoom))
                {
                    if (vm.GlobeMode)
                    {
                        UpdateGlobeVisuals();
                    }
                }
            };
            _subscribed = true;
        }

        BuildPins();
        FitCameraIfNeeded();
        SyncFilterChips();
        SyncZoomDots();
    }

    /// <summary>UX audit N-8: keeps the ToggleButton chips' checked states in sync with the
    /// single-select <see cref="MapViewModel.TheatreFilter"/> — the same checked visual
    /// family (ChipCheckedBg + Accent border) the Timeline slice's chips use. Called after
    /// every filter change AND after each chip click, because clicking a chip Avalonia
    /// toggles its IsChecked before the Click handler runs (clicking the already-active
    /// chip would otherwise leave it visually unchecked while the filter stays active).</summary>
    private void SyncFilterChips()
    {
        var filter = DataContext is MapViewModel vm ? vm.TheatreFilter : "All";
        if (ChipGerman is not null)
        {
            ChipGerman.IsChecked = filter == "German";
        }

        if (ChipAsiaPacific is not null)
        {
            ChipAsiaPacific.IsChecked = filter == "Asian / Pacific";
        }

        if (ChipAllied is not null)
        {
            ChipAllied.IsChecked = filter == "Allied";
        }

        if (ChipOther is not null)
        {
            ChipOther.IsChecked = filter == "Other";
        }
    }

    /// <summary>Swaps between the flat equirectangular world layer and the globe layer and
    /// rebuilds the pin markers for the active mode (flat: screen-space clustered; globe:
    /// one pin per visible location, far-side pins hidden).</summary>
    private void ApplyViewMode()
    {
        var globe = DataContext is MapViewModel vm && vm.GlobeMode;
        _worldLayer.IsVisible = !globe;
        _globeLayer.IsVisible = globe;

        if (GlobeToggleLabel is not null)
        {
            GlobeToggleLabel.Text = globe ? "Map" : "Globe";
            GlobeToggleIcon.Text = globe ? "▦ " : "◉ ";
        }

        if (globe)
        {
            UpdateGlobeVisuals();
        }

        BuildPins();
    }

    /// <summary>Pushes the globe camera state (centre + zoom) into the globe layer and
    /// repositions the pins through the orthographic projection.</summary>
    private void UpdateGlobeVisuals()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        _globeLayer.CentreLatitude = vm.GlobeCentreLatitude;
        _globeLayer.CentreLongitude = vm.GlobeCentreLongitude;
        _globeLayer.Zoom = vm.GlobeZoom;
        UpdatePinPositions();
        SyncZoomDots();
    }

    /// <summary>Sphere disc radius in canvas pixels for the current viewport and zoom —
    /// shared by the globe layer render and the pin projection so pins sit on the sphere.</summary>
    private double GlobeRadius()
    {
        var bounds = MapCanvas.Bounds;
        return GlobeProjection.DiscRadius(bounds.Width, bounds.Height, DataContext is MapViewModel vm ? vm.GlobeZoom : 1);
    }

    /// <summary>Owner geography-framing rule for selection: the selected location's three
    /// nearest neighbours (and the geography between them — e.g. the English Channel when
    /// viewing Paris) must stay within this fraction of the viewport's shorter side, so a
    /// selection never crops the region the pin sits in.</summary>
    private const double SelectionContextFraction = 0.42;

    /// <summary>Recentres the camera on the selected pin, zooming in just far enough to
    /// break it out of any cluster it currently sits in — but never so far that the
    /// location's nearest neighbours fall off-screen (owner feedback: viewing Paris must
    /// still show the sea between France and England and the English pins).</summary>
    private void CentreOnSelected()
    {
        // Globe mode recentres through the VM camera (CentreGlobeOn on pin click); the flat
        // camera is irrelevant there.
        if (DataContext is MapViewModel { GlobeMode: true })
        {
            return;
        }

        if (!_cameraReady || DataContext is not MapViewModel viewModel || viewModel.Selected is null)
        {
            return;
        }

        var viewportWidth = MapCanvas.Bounds.Width;
        var viewportHeight = MapCanvas.Bounds.Height;
        if (viewportWidth <= 1 || viewportHeight <= 1)
        {
            return;
        }

        var separation = Math.Min(SeparationScaleFor(viewModel.Selected), _maxScale);
        var contextCap = ContextCapFor(viewModel.Selected, viewportWidth, viewportHeight);

        // Zoom in to separate the pin from its cluster, but cap the zoom so the neighbourhood
        // stays framed: when the camera was already deeper than the cap (e.g. after a cluster
        // zoom), selecting pulls back out to the context scale instead of cropping England.
        var scale = Math.Clamp(
            Math.Min(separation, Math.Max(contextCap, _minScale)), _minScale, _maxScale);

        var screenX = viewModel.WorldX(viewModel.Selected.Longitude) * scale;
        var screenY = viewModel.WorldY(viewModel.Selected.Latitude) * scale;

        ApplyCamera(scale, viewportWidth / 2 - screenX, viewportHeight / 2 - screenY);
    }

    /// <summary>Largest camera scale at which the selected location's three nearest visible
    /// neighbours all stay within <see cref="SelectionContextFraction"/> of the viewport's
    /// shorter side — the anti-cropping ceiling for selection zoom. Returns positive
    /// infinity when there are fewer than three neighbours to frame against.</summary>
    private double ContextCapFor(MachineLocation location, double viewportWidth, double viewportHeight)
    {
        if (DataContext is not MapViewModel vm)
        {
            return double.PositiveInfinity;
        }

        var x = vm.WorldX(location.Longitude);
        var y = vm.WorldY(location.Latitude);
        var distances = new List<double>();
        foreach (var other in vm.VisibleLocations)
        {
            if (ReferenceEquals(other, location))
            {
                continue;
            }

            var dx = vm.WorldX(other.Longitude) - x;
            var dy = vm.WorldY(other.Latitude) - y;
            distances.Add(Math.Sqrt(dx * dx + dy * dy));
        }

        if (distances.Count == 0)
        {
            return double.PositiveInfinity;
        }

        distances.Sort();
        var nearestThree = distances[Math.Min(2, distances.Count - 1)];
        if (nearestThree < 1e-9)
        {
            return double.PositiveInfinity;
        }

        return SelectionContextFraction * Math.Min(viewportWidth, viewportHeight) / nearestThree;
    }

    /// <summary>Smallest camera scale at which <paramref name="location"/> is more than
    /// <see cref="ClusterRadius"/> screen pixels from every other visible location (i.e.
    /// renders as an individual pin rather than inside a cluster).</summary>
    private double SeparationScaleFor(MachineLocation location)
    {
        if (DataContext is not MapViewModel vm)
        {
            return _scale.ScaleX;
        }

        var x = vm.WorldX(location.Longitude);
        var y = vm.WorldY(location.Latitude);
        var minDistance = double.PositiveInfinity;
        foreach (var other in vm.VisibleLocations)
        {
            if (ReferenceEquals(other, location))
            {
                continue;
            }

            var dx = vm.WorldX(other.Longitude) - x;
            var dy = vm.WorldY(other.Latitude) - y;
            minDistance = Math.Min(minDistance, Math.Sqrt(dx * dx + dy * dy));
        }

        if (double.IsPositiveInfinity(minDistance) || minDistance < 1e-9)
        {
            return _scale.ScaleX;
        }

        return Math.Max(_scale.ScaleX, ClusterRadius / minDistance * 1.05);
    }

    /// <summary>Zooms into a cluster's region: centres the camera on the cluster centroid
    /// and raises the zoom until the members separate into individual pins.</summary>
    private void ZoomToCluster(MapCluster cluster)
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        // Scale needed to separate the cluster's closest pair, plus one zoom step of margin.
        // (The old clamp to _maxScale silently defeated this — the required separation scale
        // was ~4× the manual-zoom ceiling, so clicking a badge "zoomed" without ever
        // separating the members.)
        double required = _scale.ScaleX * ZoomStep;
        for (var i = 0; i < cluster.Members.Count; i++)
        {
            for (var j = i + 1; j < cluster.Members.Count; j++)
            {
                var dx = vm.WorldX(cluster.Members[j].Longitude) - vm.WorldX(cluster.Members[i].Longitude);
                var dy = vm.WorldY(cluster.Members[j].Latitude) - vm.WorldY(cluster.Members[i].Latitude);
                var distance = Math.Sqrt(dx * dx + dy * dy);
                if (distance > 1e-9)
                {
                    required = Math.Max(required, ClusterRadius / distance * 1.05);
                }
            }
        }

        var scale = Math.Max(required, _minScale);

        // Never clamp below the separation scale, but keep the manual-zoom ceiling
        // consistent with the camera we are about to set (stretched, never shrunk —
        // the Fit button resets everything).
        _maxScale = Math.Max(_maxScale, scale);

        var viewportWidth = MapCanvas.Bounds.Width;
        var viewportHeight = MapCanvas.Bounds.Height;
        if (viewportWidth <= 1 || viewportHeight <= 1)
        {
            return;
        }

        // Owner A8 (geography jump): the cluster record's centroid is in the pixel scale
        // it was computed at; re-centring must combine the centroid in WORLD pixels with
        // the NEW camera scale. Multiplying the stale scaled centroid by the new scale's
        // translate flung the camera away from the cluster into empty ocean (the map
        // "jumped to the sea" when a cluster badge was clicked).
        var centreWorldX = cluster.Members.Average(m => vm.WorldX(m.Longitude));
        var centreWorldY = cluster.Members.Average(m => vm.WorldY(m.Latitude));
        ApplyCamera(scale, viewportWidth / 2 - centreWorldX * scale, viewportHeight / 2 - centreWorldY * scale);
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

        _fittedScale = scale;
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

        // Cluster membership depends only on zoom: pan moves markers without rebuilding,
        // a scale change re-clusters.
        if (Math.Abs(scale - _clusterScale) > 1e-9)
        {
            BuildPins();
        }
        else
        {
            UpdatePinPositions();
        }

        SyncZoomDots();
    }

    private void OnToggleGlobe(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MapViewModel vm)
        {
            vm.GlobeMode = !vm.GlobeMode;
        }
    }

    private void OnWheel(object? sender, PointerWheelEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            // Ctrl+wheel — and trackpad pinch, which arrives as Ctrl+wheel — is the only
            // wheel gesture that zooms (UX audit N-9, the convention the Timeline slice
            // established and Map/LiveModel now standardise on).
            ZoomAt(e.Delta.Y, e.GetPosition(MapCanvas));
        }
        else
        {
            // Plain wheel / two-finger swipe pans instead of zooming (owner laptop-pad
            // feedback via UX audit N-9); both delta axes feed the 2D camera pan.
            PanByWheel(e.Delta);
        }

        e.Handled = true;
    }

    /// <summary>Test hook: wheel-zoom (the Ctrl+wheel gesture) as if the cursor were at the
    /// canvas centre.</summary>
    public void WheelZoomForTest(double deltaY) =>
        ZoomAt(deltaY, new Point(MapCanvas.Bounds.Width / 2, MapCanvas.Bounds.Height / 2));

    // ---- Explicit zoom controls (owner A9): the same − / + button family the Timeline
    // slice uses, so zoom-out is always available even when a pinch gesture stops being
    // accepted at the zoom limits. Zoom happens around the canvas centre.

    private void OnZoomInClick(object? sender, RoutedEventArgs e) =>
        ZoomAt(+1, new Point(MapCanvas.Bounds.Width / 2, MapCanvas.Bounds.Height / 2));

    private void OnZoomOutClick(object? sender, RoutedEventArgs e) =>
        ZoomAt(-1, new Point(MapCanvas.Bounds.Width / 2, MapCanvas.Bounds.Height / 2));

    /// <summary>"Fit" resets the camera to the fitted European-theatre window (and leaves
    /// globe mode if active), the map counterpart of the Timeline's "Full range" button.</summary>
    private void OnZoomFitClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        vm.GlobeZoom = 1;
        if (vm.GlobeMode)
        {
            vm.GlobeMode = false;
        }

        _cameraReady = false;
        FitCameraIfNeeded();
    }

    /// <summary>Rebuilds the 7-dot zoom-level indicator (Timeline family) from the current
    /// camera: log-scale position between the flat zoom limits, or the globe zoom range.
    /// Dots only rebuild when the level index changes.</summary>
    private void SyncZoomDots()
    {
        if (ZoomDots is null || DataContext is not MapViewModel vm)
        {
            return;
        }

        var t = vm.GlobeMode
            ? Math.Log(vm.GlobeZoom / MapViewModel.MinGlobeZoom) /
              Math.Log(MapViewModel.MaxGlobeZoom / MapViewModel.MinGlobeZoom)
            : _minScale > 0
                ? Math.Log(_scale.ScaleX / _minScale) / Math.Log(Math.Max(_maxScale / _minScale, 1 + 1e-9))
                : 0;
        var level = (int)Math.Round(Math.Clamp(t, 0, 1) * (ZoomDotCount - 1));
        if (level == _zoomDotLevel)
        {
            return;
        }

        _zoomDotLevel = level;
        ZoomDots.Children.Clear();
        for (var i = 0; i < ZoomDotCount; i++)
        {
            var filled = i <= level;
            ZoomDots.Children.Add(new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = filled ? ZoomDotFilled : Brushes.Transparent,
                Stroke = filled ? ZoomDotFilled : ZoomDotEmpty,
                StrokeThickness = 1,
            });
        }
    }

    /// <summary>Test hook: plain-wheel pan (the standard wheel gesture) with the given
    /// delta, independent of canvas size.</summary>
    public void WheelPanForTest(double deltaX, double deltaY) => PanByWheel(new Vector(deltaX, deltaY));

    /// <summary>Screen pixels of camera pan per unit of wheel / trackpad delta
    /// (UX audit N-9: wheel = pan convention).</summary>
    private const double WheelPanPixels = 40;

    /// <summary>Pans the active view with a plain wheel / two-finger swipe. Flat mode
    /// shifts the camera (scroll up/right moves the viewport up/right, so the world layer
    /// moves down/left on screen); globe mode rotates the sphere along the same axis the
    /// drag-pan uses, so wheel-up reveals more northern content.</summary>
    private void PanByWheel(Vector delta)
    {
        if (delta.X == 0 && delta.Y == 0)
        {
            return;
        }

        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        if (vm.GlobeMode)
        {
            var degreesPerPixel = 90 / Math.Max(GlobeRadius(), 1);
            var (lat, lon) = GlobeProjection.RotateCentre(
                vm.GlobeCentreLatitude, vm.GlobeCentreLongitude,
                delta.Y * WheelPanPixels * degreesPerPixel, 0);
            vm.GlobeCentreLatitude = lat;
            vm.GlobeCentreLongitude = lon;
            return;
        }

        ApplyCamera(_scale.ScaleX,
            _translate.X - delta.X * WheelPanPixels,
            _translate.Y + delta.Y * WheelPanPixels);
    }

    /// <summary>
    /// Wheel-zoom for the active view. The two views hand off to each other at their zoom
    /// limits so zooming feels continuous instead of hitting a dead clamp (owner zoom-
    /// transition requirement): zooming IN past the globe's maximum switches to the flat
    /// map centred on the globe's sub-camera point at the equivalent scale, and zooming OUT
    /// past the flat map's minimum switches back to the globe at the equivalent zoom — both
    /// carrying centre and scale across so the geography never jumps.
    /// </summary>
    private void ZoomAt(double deltaY, Point anchor)
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        if (deltaY == 0)
        {
            return; // A zero delta is not a zoom gesture in either direction (owner A9).
        }

        var factor = deltaY > 0 ? ZoomStep : 1 / ZoomStep;

        if (vm.GlobeMode)
        {
            // Past the globe's max zoom-in threshold — or, earlier, once the flat scale
            // equivalent to the globe's centre-scale is deep enough (owner A7: the globe
            // must zoom in DEEP before the flat-map transition) → hand off to the flat map.
            var width = MapCanvas.Bounds.Width;
            var height = MapCanvas.Bounds.Height;
            var equivalentFlat = width > 1 && height > 1
                ? GlobeProjection.EquivalentFlatScale(width, height, vm.GlobeZoom, MapViewModel.WorldPxPerDegree)
                : double.PositiveInfinity;
            if (deltaY > 0 &&
                (vm.GlobeZoom >= MapViewModel.MaxGlobeZoom - 1e-6 ||
                 equivalentFlat >= GlobeToFlatHandoffDepth * _fittedScale))
            {
                SwitchGlobeToFlat();
                return;
            }

            vm.GlobeZoom = vm.GlobeZoom * factor; // VM clamps to the zoom range
            return;
        }

        var current = _scale.ScaleX;
        if (current <= 0)
        {
            return;
        }

        var next = current * factor;

        // Past the flat map's min zoom-out threshold → hand off back to the globe.
        if (deltaY < 0 && next < _minScale)
        {
            SwitchFlatToGlobe();
            return;
        }

        next = Math.Clamp(next, _minScale, _maxScale);
        if (Math.Abs(next - current) < 1e-6)
        {
            return;
        }

        // Zoom around the cursor: keep the world point under the pointer fixed.
        var k = next / current;
        ApplyCamera(next, anchor.X - k * (anchor.X - _translate.X), anchor.Y - k * (anchor.Y - _translate.Y));
    }

    /// <summary>Globe → flat-map hand-off: switches to the flat view centred on the globe's
    /// sub-camera point at the scale whose px/degree matches the globe's centre-scale, so
    /// the geography neither jumps bigger nor smaller across the transition.</summary>
    private void SwitchGlobeToFlat()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        var width = MapCanvas.Bounds.Width;
        var height = MapCanvas.Bounds.Height;
        if (width <= 1 || height <= 1)
        {
            vm.GlobeMode = false;
            return;
        }

        var scale = Math.Clamp(
            GlobeProjection.EquivalentFlatScale(width, height, vm.GlobeZoom, MapViewModel.WorldPxPerDegree),
            _minScale, _maxScale);
        var centreX = vm.WorldX(vm.GlobeCentreLongitude);
        var centreY = vm.WorldY(vm.GlobeCentreLatitude);

        vm.GlobeMode = false;
        ApplyCamera(scale, width / 2 - centreX * scale, height / 2 - centreY * scale);
    }

    /// <summary>Flat-map → globe hand-off: switches to the globe centred on the flat
    /// camera's centre point at the disc zoom whose centre-scale matches the flat camera's
    /// px/degree, so the geography neither jumps bigger nor smaller across the transition.</summary>
    private void SwitchFlatToGlobe()
    {
        if (DataContext is not MapViewModel vm)
        {
            return;
        }

        var width = MapCanvas.Bounds.Width;
        var height = MapCanvas.Bounds.Height;
        if (width <= 1 || height <= 1)
        {
            return;
        }

        var scale = _scale.ScaleX;
        var longitude = ((WorldMapData.UnprojectX((width / 2 - _translate.X) / scale) + 180) % 360 + 360) % 360 - 180;
        var latitude = Math.Clamp(WorldMapData.UnprojectY((height / 2 - _translate.Y) / scale), -89, 89);
        var globeZoom = Math.Clamp(
            GlobeProjection.EquivalentGlobeZoom(width, height, scale, MapViewModel.WorldPxPerDegree),
            MapViewModel.MinGlobeZoom, MapViewModel.MaxGlobeZoom);

        // Order matters (owner A8 geography-jump class): the VM recentres the globe on the
        // selected pin whenever GlobeMode flips to true, so the hand-off centre must be
        // applied AFTER the mode switch or the computed flat-camera centre is clobbered.
        vm.GlobeZoom = globeZoom;
        vm.GlobeMode = true;
        vm.GlobeCentreLatitude = latitude;
        vm.GlobeCentreLongitude = longitude;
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

        // Globe mode: drag rotates the sphere (content follows the pointer); degrees-per-
        // pixel scale with the disc radius so rotation feels 1:1 at any zoom.
        if (DataContext is MapViewModel { GlobeMode: true } globeVm)
        {
            var degreesPerPixel = 90 / Math.Max(GlobeRadius(), 1);
            var (lat, lon) = GlobeProjection.RotateCentre(
                globeVm.GlobeCentreLatitude, globeVm.GlobeCentreLongitude,
                (pointer.Y - _panStart.Y) * degreesPerPixel,
                -(pointer.X - _panStart.X) * degreesPerPixel);
            globeVm.GlobeCentreLatitude = lat;
            globeVm.GlobeCentreLongitude = lon;
            _panStart = pointer;
            return;
        }

        ApplyCamera(_scale.ScaleX, _translate.X + pointer.X - _panStart.X, _translate.Y + pointer.Y - _panStart.Y);
        _panStart = pointer;
    }

    private void OnFilterAll(object? sender, RoutedEventArgs e) => SetFilter("All");

    private void OnFilterGerman(object? sender, RoutedEventArgs e) => SetFilter("German");

    private void OnFilterAsiaPacific(object? sender, RoutedEventArgs e) => SetFilter("Asian / Pacific");

    private void OnFilterAllied(object? sender, RoutedEventArgs e) => SetFilter("Allied");

    private void OnFilterOther(object? sender, RoutedEventArgs e) => SetFilter("Other");

    private void SetFilter(string filter)
    {
        if (DataContext is MapViewModel vm)
        {
            vm.TheatreFilter = filter;
        }

        // Re-assert the chip states even when the filter value did not change (clicking
        // the already-active chip toggles its IsChecked off before Click fires).
        SyncFilterChips();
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
        _clusters.Clear();

        // Globe mode: clustering is disabled — screen-space clustering is defined against
        // equirectangular pixels and is meaningless on the orthographic disc; at the globe's
        // fitted zoom the (few) nearby pins separate naturally and every location gets its
        // own pin, with far-side pins hidden by back-face culling in UpdatePinPositions.
        if (vm.GlobeMode)
        {
            _clusterScale = double.NaN;
            foreach (var location in vm.VisibleLocations)
            {
                AddSinglePin(vm, location);
            }

            UpdatePinPositions();
            return;
        }

        _clusterScale = _scale.ScaleX;

        // Filter first (VisibleLocations honours the theatre chips), then cluster the
        // surviving locations in screen space at the current zoom.
        foreach (var cluster in MapClusterer.Cluster(
                     vm.VisibleLocations, _scale.ScaleX, ClusterRadius, vm.WorldX, vm.WorldY))
        {
            if (cluster.IsSingle)
            {
                AddSinglePin(vm, cluster.Members[0]);
            }
            else
            {
                AddClusterBadge(vm, cluster);
            }
        }

        UpdatePinPositions();
    }

    /// <summary>Places the individual diamond pin + labels for a lone (unclustered) location.</summary>
    private void AddSinglePin(MapViewModel vm, MachineLocation location)
    {
        var isSelected = vm.Selected == location;
        var (theatreFill, theatreStroke) = TheatreColors(location.Theatre);
        var fill = isSelected ? SelectedFill : theatreFill;
        var stroke = isSelected ? SelectedStroke : theatreStroke;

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
        pin.Click += (_, _) =>
        {
            vm.Selected = location;
            // Globe mode: recentre the sphere on the clicked pin (owner requirement).
            if (vm.GlobeMode)
            {
                vm.CentreGlobeOn(location);
            }
        };
        _pinOverlay.Children.Add(pin);

        var name = AddLabel($"{location.Name}", fill, 10, bold: true);
        var count = AddLabel(
            location.EventCount == 1 ? "1 event" : $"{location.EventCount} events",
            Brush.Parse("#78909C"), 8);

        _pins.Add(new PinEntry(location, pin, name, count, glow));
    }

    /// <summary>Places the amber count badge for a merged cluster; clicking it zooms into
    /// the cluster region (centred, zoomed until the members separate).</summary>
    private void AddClusterBadge(MapViewModel vm, MapCluster cluster)
    {
        var names = string.Join(", ", cluster.Members.Select(m => m.Name));
        var badge = new Button
        {
            Width = 30,
            Height = 30,
            CornerRadius = new CornerRadius(15),
            Background = Brush.Parse("#003D33"),
            BorderBrush = SelectedFill,
            BorderThickness = new Thickness(2),
            Padding = new Thickness(0),
            Content = new TextBlock
            {
                Text = cluster.Members.Count.ToString(),
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                Foreground = SelectedFill,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            },
        };
        ToolTip.SetTip(badge, $"{cluster.Members.Count} locations — {names}. Click to zoom in.");
        badge.Click += (_, _) => ZoomToCluster(cluster);
        _pinOverlay.Children.Add(badge);

        _clusters.Add(new ClusterEntry(cluster, badge));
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

        // Globe mode: project every pin through the SAME orthographic camera as the globe
        // layer; far-side pins (back hemisphere) are hidden — back-face culling.
        if (vm.GlobeMode)
        {
            var camera = GlobeProjection.OrthographicCamera.Create(vm.GlobeCentreLatitude, vm.GlobeCentreLongitude);
            var bounds = MapCanvas.Bounds;
            var radius = GlobeRadius();
            var centreX = bounds.Width / 2;
            var centreY = bounds.Height / 2;

            foreach (var entry in _pins)
            {
                var projected = camera.Project(entry.Location.Latitude, entry.Location.Longitude);
                var visible = projected.Visible;
                entry.Pin.IsVisible = visible;
                entry.Name.IsVisible = visible;
                entry.Count.IsVisible = visible;
                if (entry.Glow is not null)
                {
                    entry.Glow.IsVisible = visible;
                }

                var globeX = centreX + projected.X * radius;
                var globeY = centreY - projected.Y * radius;
                Canvas.SetLeft(entry.Pin, globeX - 11);
                Canvas.SetTop(entry.Pin, globeY - 11);
                Canvas.SetLeft(entry.Name, globeX - 60);
                Canvas.SetTop(entry.Name, globeY - 32);
                Canvas.SetLeft(entry.Count, globeX - 60);
                Canvas.SetTop(entry.Count, globeY + 14);

                if (entry.Glow is not null)
                {
                    Canvas.SetLeft(entry.Glow, globeX - 17);
                    Canvas.SetTop(entry.Glow, globeY - 17);
                }
            }

            return;
        }

        var scale = _scale.ScaleX;
        var translationX = _translate.X;
        var translationY = _translate.Y;

        foreach (var entry in _pins)
        {
            // Flat mode shows every pin (visibility was only ever toggled by globe culling).
            entry.Pin.IsVisible = true;
            entry.Name.IsVisible = true;
            entry.Count.IsVisible = true;
            if (entry.Glow is not null)
            {
                entry.Glow.IsVisible = true;
            }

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

        foreach (var cluster in _clusters)
        {
            // Centroids were computed in scaled screen pixels at cluster time; panning only
            // adds the translation (scale changes rebuild the markers instead).
            Canvas.SetLeft(cluster.Badge, cluster.Cluster.CenterX + translationX - 15);
            Canvas.SetTop(cluster.Badge, cluster.Cluster.CenterY + translationY - 15);
        }
    }
}