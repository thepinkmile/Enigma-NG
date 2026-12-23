using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Live Model slice view. Forwards on-screen key presses / toolbar actions to the view-model
/// (which drives the <c>ThePinkMile.Enigmatic.Models</c> simulator) and runs the M5 signal-path animation:
/// on each stroke a pulse travels the component chain along the canonical Enigma forward/return
/// path while the <see cref="Controls.SignalPathVisual"/> highlights the stage in flight.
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

    public LiveModelView()
    {
        InitializeComponent();
        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(TickMilliseconds) };
        _animTimer.Tick += OnAnimTick;

        // Tapping a 3D keyboard key enciphers like the on-screen keyboard.
        Machine3D.KeyPressed += (_, letter) => Press(letter);
    }

    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: char c } && DataContext is LiveModelViewModel vm)
        {
            Press(c);
        }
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
        if (DataContext is not LiveModelViewModel vm)
        {
            return;
        }

        vm.PressKey(c);
        Machine3D?.PressKey(c);
        if (Machine3D is not null && vm.LitLamp.Length == 1)
        {
            Machine3D.LightLamp(vm.LitLamp[0]);
        }

        StartSignalAnimation();
    }

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.Clear();
        Machine3D?.ClearLamps();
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