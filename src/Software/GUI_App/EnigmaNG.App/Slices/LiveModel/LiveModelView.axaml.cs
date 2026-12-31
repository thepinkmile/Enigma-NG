using System;
using System.Linq;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Visualization;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Live Model slice view. Hosts the TinyFFR 3D machine scene (<see cref="MachineScene"/>) driven
/// by the <c>ThePinkMile.Enigmatic.Models</c> simulator through the <see cref="LabMachine"/>
/// adapter: every key press enciphers via the view-model and — while the SIGNAL TRACE toggle is
/// on — runs the stroke's SINGLE PASS trace animation (the 3D route pulse and the right-side
/// <see cref="SignalPathChain"/> walk); with the toggle off, presses stay mechanical only. The
/// INPUT box's Enter / SEND runs the same single-pass animation for the submitted text. Traces
/// never loop and never replay; the trace speed slider scales both animations live.
/// </summary>
public partial class LiveModelView : UserControl
{
    // The right-side chain is walked linearly: KEYBOARD → … → UKW-B → … → LAMPBOARD.
    private static readonly int[] SignalSequence =
        [.. Enumerable.Range(0, SignalPathChain.CanonicalNodes.Count)];

    private const double BaseHopMilliseconds = 130;
    private const double TickMilliseconds = 16;

    private readonly DispatcherTimer _animTimer;
    private readonly Queue<KeyStroke> _pendingTraces = new();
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

        // UX audit N-2: the slice lives inside a vertical ScrollViewer so nothing clips at the
        // 960x600 window minimum. Track the host height into the content grid's MinHeight (minus
        // its vertical margin) so at normal window sizes the grid fills the viewport and the 3D
        // canvas row absorbs all spare space; the scrollbar only appears when the layout's own
        // minimum height exceeds the viewport.
        PageScroller.SizeChanged += (_, e) =>
            LayoutRoot.MinHeight = Math.Max(0, e.NewSize.Height - LayoutRoot.Margin.Top - LayoutRoot.Margin.Bottom);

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
        _pendingTraces.Clear();
        _animTimer.Stop();
        ReleaseScene();
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_viewModel is not { } vm) return;
        if (e.PropertyName == nameof(LiveModelViewModel.IsExploded))
        {
            if (_scene is not null) _scene.Exploded = vm.IsExploded;
        }
        else if (e.PropertyName == nameof(LiveModelViewModel.SignalTraceOn))
        {
            if (_scene is not null) _scene.TraceEnabled = vm.SignalTraceOn;
            if (!vm.SignalTraceOn)
            {
                // Toggling the trace off rests any in-flight trace immediately.
                _pendingTraces.Clear();
                ResetPathVisual();
            }
        }
        else if (e.PropertyName == nameof(LiveModelViewModel.TraceSpeed) && _scene is { } scene && vm.SignalTraceOn)
        {
            // Live re-pace: moving the slider retimes an in-flight 3D pulse immediately
            // instead of only affecting the next stroke (owner feedback A2: the speed
            // control "doesn't work").
            scene.CycleSeconds = TraceCycleSeconds(vm.TraceSpeed);
        }
    }

    /// <summary>Full stroke cycle (key → lamp → hold) for the 3D pulse at a given speed
    /// multiplier, paced so the 3D pulse and the right-side path walk finish together.</summary>
    private static float TraceCycleSeconds(double speed) =>
        (float)((SignalSequence.Length - 1) * BaseHopMilliseconds / 1000.0 / Math.Max(speed, 0.01));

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
            _scene.TraceEnabled = vm.SignalTraceOn;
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

    /// <summary>Physical keyboard support: A–Z keys encode like the on-screen keyboard. Keys
    /// consumed by the INPUT text box (handled events) are left alone.</summary>
    private void OnKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Handled) return;
        if (e.Key is >= Avalonia.Input.Key.A and <= Avalonia.Input.Key.Z)
        {
            Press(char.ToUpperInvariant((char)('A' + (e.Key - Avalonia.Input.Key.A))));
            e.Handled = true;
        }
    }

    /// <summary>
    /// One key press enciphers (mechanical stroke, rotor step, lamp) and — while the SIGNAL TRACE
    /// toggle is on — runs that stroke's single-pass trace animation (3D route pulse + right-side
    /// path walk) straight away; with the toggle off the press stays mechanical only. This is the
    /// A1 regression fix (2026-12-31): the trace rework had routed every trace visual exclusively
    /// through INPUT/Enter/SEND and left the toggle inert, so key presses showed no trace
    /// "regardless of toggle state". Single-pass, never-looping timing is unchanged.
    /// </summary>
    private void Press(char c)
    {
        if (DataContext is not LiveModelViewModel vm) return;

        vm.PressKey(c);
        if (vm.LastStroke is not { } stroke) return;

        if (vm.SignalTraceOn && MotionPreference.ReducedMotion)
        {
            // Reduced motion: light the final stage directly, no travelling pulse.
            if (_scene is { } scene) scene.Play(stroke, trace: false);
            if (SignalPath is not null)
            {
                SignalPath.PulsePosition = -1;
                SignalPath.ActiveNode = SignalSequence[^1];
            }

            return;
        }

        if (vm.SignalTraceOn)
        {
            _pendingTraces.Enqueue(stroke);
            AnimateNextTrace();
            return;
        }

        if (_scene is { } mechanicalScene) mechanicalScene.Play(stroke, trace: false);
    }

    private void OnInputKeyDown(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key is Avalonia.Input.Key.Enter)
        {
            SendText();
            e.Handled = true;
        }
    }

    private void OnSend(object? sender, RoutedEventArgs e) => SendText();

    /// <summary>Enciphers the INPUT text and queues one single-pass trace animation per letter.</summary>
    private void SendText()
    {
        if (DataContext is not LiveModelViewModel vm) return;
        var strokes = vm.Submit(InputBox?.Text);
        if (InputBox is not null) InputBox.Text = string.Empty;
        if (strokes.Count == 0) return;
        foreach (var stroke in strokes) _pendingTraces.Enqueue(stroke);
        AnimateNextTrace();
    }

    /// <summary>Plays the next queued stroke: the 3D scene runs its single-pass pulse (paced to
    /// the right-side chain so both animations finish together) and the path boxes walk once.
    /// With the trace off or reduced motion, the queue drains without animation.</summary>
    private void AnimateNextTrace()
    {
        if (_viewModel is not { } vm || _pendingTraces.Count == 0) return;
        var stroke = _pendingTraces.Dequeue();
        if (_scene is { } scene)
        {
            if (vm.SignalTraceOn)
                scene.CycleSeconds = TraceCycleSeconds(vm.TraceSpeed);
            scene.Play(stroke, trace: vm.SignalTraceOn && !MotionPreference.ReducedMotion);
        }

        if (!vm.SignalTraceOn)
        {
            ResetPathVisual();
            AnimateNextTrace(); // drain the remaining strokes without animation
            return;
        }

        if (MotionPreference.ReducedMotion)
        {
            // Reduced motion: light the final stage directly, no travelling pulse.
            if (SignalPath is not null)
            {
                SignalPath.PulsePosition = -1;
                SignalPath.ActiveNode = SignalSequence[^1];
            }

            AnimateNextTrace();
            return;
        }

        _animStep = 0;
        _animT = 0;
        if (SignalPath is not null)
        {
            // Immediate feedback: the walk visibly starts at the keyboard instead of waiting
            // for the first 16ms tick.
            SignalPath.PulsePosition = 0;
            SignalPath.ActiveNode = 0;
        }

        _animTimer.Start();
    }

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm)
        {
            vm.Clear();
            if (_scene is { } scene)
                scene.Reset(vm.Machine.Positions, vm.Machine.Rings, vm.Machine.PlugboardPairs);
        }

        _pendingTraces.Clear();
        if (InputBox is not null) InputBox.Text = string.Empty;
        ResetPathVisual();
    }

    /// <summary>X-Ray is view-local (not view-model state): mirror the toggle's check state
    /// onto the 3D scene (Click fires after Avalonia's ToggleButton has flipped IsChecked).
    /// EXPLODED VIEW and SIGNAL TRACE toggle their view-model properties through two-way
    /// IsChecked bindings instead.</summary>
    private void OnXRayChanged(object? sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton toggle) return;
        _xray = toggle.IsChecked.GetValueOrDefault();
        if (_scene is not null) _scene.XRay = _xray;
    }

    private void ResetPathVisual()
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
            return;

        var speed = Math.Max(_viewModel?.TraceSpeed ?? 1.0, 0.01);
        _animT += TickMilliseconds / (BaseHopMilliseconds / speed);
        while (_animT >= 1.0)
        {
            _animStep++;
            _animT -= 1.0;
            if (_animStep >= SignalSequence.Length - 1)
            {
                // Single pass complete: rest on the lampboard, then play the next queued stroke.
                _animTimer.Stop();
                SignalPath.PulsePosition = -1;
                SignalPath.ActiveNode = SignalSequence[^1]; // lampboard stays lit
                AnimateNextTrace();
                return;
            }
        }

        var from = SignalSequence[_animStep];
        var to = SignalSequence[_animStep + 1];
        SignalPath.PulsePosition = from + (to - from) * _animT;
        SignalPath.ActiveNode = (int)Math.Round(SignalPath.PulsePosition);
    }
}