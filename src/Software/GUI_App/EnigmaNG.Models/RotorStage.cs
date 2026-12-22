namespace ThePinkMile.Enigmatic.Models;

/// <summary>Direction a rotor step moves the rotor.</summary>
public enum StepDirection
{
    /// <summary>Forward (increasing position).</summary>
    Forward,

    /// <summary>Backward (decreasing position) — Enigma-NG multi-bidirectional stepping.</summary>
    Backward
}

/// <summary>
/// A rotor with wiring, turnover and mutable position/ring state. Signal translation is
/// generic over the domain size (10, 26, 64 or any future variant), unlike the
/// 26-only CodeBreakers example this project was specified against.
/// </summary>
public sealed class RotorStage
{
    /// <summary>The rotor's permutation wiring.</summary>
    public Wiring Wiring { get; }

    /// <summary>
    /// Domain position at which this rotor's turnover triggers the stepping rules that
    /// reference <see cref="SteppingTrigger.SelfAtTurnover"/> / next-faster carry.
    /// </summary>
    public int TurnoverIndex { get; }

    private readonly int _size;
    private readonly Wiring _inverse;
    private int _position;
    private int _ringSetting;

    /// <summary>Current position (always within [0, Size)).</summary>
    public int Position
    {
        get => _position;
        set
        {
            if (value < 0 || value >= _size) throw new ArgumentOutOfRangeException(nameof(value), value, $"Position must be within [0,{_size}).");
            _position = value;
        }
    }

    /// <summary>Ring setting (Grundstellung offset between position and wiring).</summary>
    public int RingSetting
    {
        get => _ringSetting;
        set
        {
            if (value < 0 || value >= _size) throw new ArgumentOutOfRangeException(nameof(value), value, $"Ring setting must be within [0,{_size}).");
            _ringSetting = value;
        }
    }

    /// <summary>Domain size of this rotor.</summary>
    public int Size => _size;

    /// <summary>True when the rotor currently sits at its turnover position.</summary>
    public bool IsAtTurnover => _position == TurnoverIndex;

    public RotorStage(Wiring wiring, int turnoverIndex, int position = 0, int ringSetting = 0)
    {
        ArgumentNullException.ThrowIfNull(wiring);
        _size = wiring.Size;
        Wiring = wiring;

        // turnoverIndex == _size is the "no notch" sentinel: positions are 0.._size-1, so a
        // sentinel turnover never matches and the rotor never triggers a step (the historical
        // M4 Greek wheel, and fixed rotors generally, use it).
        if (turnoverIndex < 0 || turnoverIndex > _size)
        {
            throw new ArgumentOutOfRangeException(
                nameof(turnoverIndex), turnoverIndex,
                $"Turnover must be within [0,{_size}] — {_size} means 'no notch' (never triggers a step).");
        }

        TurnoverIndex = turnoverIndex;
        Position = position;
        RingSetting = ringSetting;
        _inverse = wiring.Inverse();
    }

    /// <summary>
    /// Translates a signal position through the rotor in the forward direction
    /// (keyboard-to-reflector pass).
    /// </summary>
    public int Forward(int input)
    {
        var shift = _position - _ringSetting;
        var index = Mod(input + shift);
        return Mod(Wiring[index] - shift);
    }

    /// <summary>
    /// Translates a signal position through the rotor in the backward direction
    /// (reflector-to-lampboard pass).
    /// </summary>
    public int Backward(int input)
    {
        var shift = _position - _ringSetting;
        var shifted = Mod(input + shift);
        var index = _inverse[shifted];
        return Mod(index - shift);
    }

    /// <summary>
    /// Moves the rotor by <paramref name="magnitude"/> positions in the given direction,
    /// wrapping within the domain (multi-bidirectional, multi-position stepping).
    /// </summary>
    public void Step(int magnitude, StepDirection direction)
    {
        if (magnitude < 0) throw new ArgumentOutOfRangeException(nameof(magnitude), magnitude, "Magnitude must not be negative.");
        _position = direction == StepDirection.Forward
            ? Mod(_position + magnitude)
            : Mod(_position - magnitude);
    }

    /// <summary>Resets the rotor to an explicit position.</summary>
    public void Reset(int position) => Position = position;

    private int Mod(int value) => ((value % _size) + _size) % _size;
}