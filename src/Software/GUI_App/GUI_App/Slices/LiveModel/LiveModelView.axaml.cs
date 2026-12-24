using System;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Visualization;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Live Model slice view. Hosts the TinyFFR 3D machine scene (<see cref="MachineScene"/>) driven
/// by the <c>ThePinkMile.Enigmatic.Models</c> simulator through the <see cref="LabMachine"/>
/// adapter: on-screen/physical/3D key presses encipher via the view-model and replay in the
/// scene, the exploded toggle separates the assembly, and the M5 signal-path animation runs
/// alongside while <see cref="SignalPathVisual"/> highlights the stage in flight.
/// </summary>
public partial class LiveModelView : UserControl
{
    /// <summary>Canonical Enigma signal path node indices: keyboard → plugboard → rotors
    /// (fast→slow) → reflector, then back through rotors → plugboard → lampboard.</summary>
    private static readonly int[] SignalSequence = [0, 1, 2, 3, 4, 5, 4, 3, 2, 1, 6];

    private const double HopMilliseconds = 130;
    private const double TickMilliseconds = 16;

    private readonly DispatcherTimer _animTimer;
    private int _animStep;
    private double _animT;
    private MachineScene? _scene;
    private IDisposable? _loop;
    private LiveModelViewModel? _viewModel;
    private bool _sceneFailed;
    private bool _xray;

    /// <summary>Cached capability probe: TinyFFR ships native libraries for win-x64, linux-x64
    /// and osx-arm64 only; once a platform fails to load them we stop retrying and keep the
    /// 2D fallback visible for every future view instance.</summary>
    private static bool _capabilityUnavailable;

    public LiveModelView()
    {
        InitializeComponent();
        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(TickMilliseconds) };
        _animTimer.Tick += OnAnimTick;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        DataContextChanged += (_, _) =>
        {
            if (_viewModel is { } previous) previous.PropertyChanged -= OnViewModelPropertyChanged;
            _viewModel = DataContext as LiveModelViewModel;
            if (_viewModel is { } current) current.PropertyChanged += OnViewModelPropertyChanged;
        };
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (_viewModel is null && DataContext is LiveModelViewModel vm) _viewModel = vm;
        if (_scene is null && !_sceneFailed && !_capabilityUnavailable) InitializeScene();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        // Clear the per-instance failure latch so re-navigation retries a transient
        // scene-init failure; genuine native-load failures stay latched via
        // _capabilityUnavailable (review round 2, finding #4).
        _sceneFailed = false;
        ReleaseScene();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LiveModelViewModel.IsExploded) && _scene is not null && _viewModel is { } vm)
            _scene.Exploded = vm.IsExploded;
    }

    /// <summary>Builds the TinyFFR scene, seeds it from the current machine state and starts the
    /// render/tick loop. Renderer failures degrade gracefully — the slice keeps working through
    /// the on-screen keyboard and the signal-path visual.</summary>
    private void InitializeScene()
    {
        if (_viewModel is not { } vm) return;
        try
        {
            _scene = new MachineScene();
            _scene.Reset(vm.Machine.Positions, vm.Machine.Rings, vm.Machine.PlugboardPairs);
            _scene.Exploded = vm.IsExploded;
            _scene.XRay = _xray;
            _scene.KeyPicked += letter => Press(letter);
            SceneView.Renderer = _scene.Renderer;
            _loop = _scene.Start(SceneView, _ => { });
            if (SceneStatus is not null)
            {
                SceneStatus.IsVisible = !vm.VisualizationSupported;
                SceneStatus.Text = vm.VisualizationSupported
                    ? string.Empty
                    : $"\"{vm.ConfigurationName}\" has more stages than the 3D scene can show — the view displays the standard Enigma I machine.";
            }
        }
        catch (Exception ex)
        {
            _sceneFailed = true;
            Console.Error.WriteLine(ex);
            ReleaseScene();
            if (IsNativeLoadFailure(ex, 0))
            {
                // No TinyFFR native library for this architecture (e.g. linux-arm64/CM5,
                // win-arm64, osx-x64): cache the probe result and keep the 2D fallback visible.
                _capabilityUnavailable = true;
                if (SceneView is not null) SceneView.IsVisible = false;
                if (SceneFallback is not null)
                {
                    SceneFallback.IsVisible = true;
                    SceneFallbackReason.Text =
                        "This platform has no TinyFFR native library (3D ships for win-x64, linux-x64 and osx-arm64 only). " +
                        "Encode with the on-screen keyboard and follow the signal path instead.";
                }
            }
            else if (SceneStatus is not null)
            {
                SceneStatus.IsVisible = true;
                SceneStatus.Text = $"3D initialization failed: {ex.Message} — the on-screen keyboard still enciphers.";
            }
        }
    }

    /// <summary>True when the exception chain shows the TinyFFR native runtime could not load
    /// (missing/incompatible native library), as opposed to a transient renderer error.</summary>
    private static bool IsNativeLoadFailure(Exception ex, int depth) =>
        depth < 4 && (ex is DllNotFoundException or EntryPointNotFoundException or PlatformNotSupportedException ||
            ex.InnerException is not null && IsNativeLoadFailure(ex.InnerException, depth + 1));

    private void ReleaseScene()
    {
        _loop?.Dispose();
        _loop = null;
        if (SceneView is not null) SceneView.Renderer = null;
        _scene?.Dispose();
        _scene = null;
    }

    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: char c }) Press(c);
    }

    /// <summary>Physical keyboard support: A–Z keys encode like the on-screen keyboard.</summary>
    private void OnKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key is >= Avalonia.Input.Key.A and <= Avalonia.Input.Key.Z)
        {
            Press(char.ToUpperInvariant((char)('A' + (e.Key - Avalonia.Input.Key.A))));
            e.Handled = true;
        }
    }

    private void Press(char c)
    {
        if (DataContext is not LiveModelViewModel vm) return;

        vm.PressKey(c);
        // Replay the stroke in the 3D scene (rotor step, key press, signal pulse, lamp).
        if (_scene is { } scene && vm.LastStroke is { } stroke) scene.Play(stroke);
        StartSignalAnimation();
    }

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm)
        {
            vm.Clear();
            if (_scene is { } scene)
                scene.Reset(vm.Machine.Positions, vm.Machine.Rings, vm.Machine.PlugboardPairs);
        }

        StopSignalAnimation();
    }

    private void OnToggleTrace(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.ToggleSignalTrace();
    }

    private void OnToggleExploded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.ToggleExploded();
    }

    private void OnToggleXRay(object? sender, RoutedEventArgs e)
    {
        _xray = !_xray;
        if (_scene is not null) _scene.XRay = _xray;
    }

    private void StartSignalAnimation()
    {
        if (MotionPreference.ReducedMotion)
        {
            // Reduced motion: light the final stage directly, no travelling pulse.
            if (SignalPath is not null)
            {
                SignalPath.PulsePosition = -1;
                SignalPath.ActiveNode = SignalSequence[^1];
            }

            return;
        }

        _animStep = 0;
        _animT = 0;
        _animTimer.Start();
    }

    private void StopSignalAnimation()
    {
        _animTimer.Stop();
        if (SignalPath is not null)
        {
            SignalPath.PulsePosition = -1;
            SignalPath.ActiveNode = -1;
        }
    }

    private void OnAnimTick(object? sender, EventArgs e)
    {
        if (SignalPath is null)
        {
            return;
        }

        _animT += TickMilliseconds / HopMilliseconds;
        while (_animT >= 1.0)
        {
            _animStep++;
            _animT -= 1.0;
            if (_animStep >= SignalSequence.Length - 1)
            {
                _animTimer.Stop();
                SignalPath.PulsePosition = -1;
                SignalPath.ActiveNode = SignalSequence[^1]; // lampboard stays lit
                return;
            }
        }

        var from = SignalSequence[_animStep];
        var to = SignalSequence[_animStep + 1];
        SignalPath.PulsePosition = from + (to - from) * _animT;
        SignalPath.ActiveNode = (int)Math.Round(SignalPath.PulsePosition);
    }
}