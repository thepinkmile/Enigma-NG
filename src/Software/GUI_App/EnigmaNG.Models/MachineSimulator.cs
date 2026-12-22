namespace ThePinkMile.Enigmatic.Models;

/// <summary>One hop of the signal path, for trace visualisation (light-trail animation).</summary>
/// <param name="Stage">Stage kind the signal passed through.</param>
/// <param name="RotorSlot">Rotor slot index (signal order) when <paramref name="Stage"/> is Rotor.</param>
/// <param name="From">Input domain position.</param>
/// <param name="To">Output domain position.</param>
/// <param name="IsReturn">True on the reflector-to-lampboard pass.</param>
public readonly record struct SignalHop(MachineStageKind Stage, int? RotorSlot, int From, int To, bool IsReturn);

/// <summary>Result of one simulated key press.</summary>
/// <param name="Input">Input character.</param>
/// <param name="Output">Lamp output character.</param>
/// <param name="PositionsAfter">Rotor positions after stepping (signal order, fastest first).</param>
/// <param name="Trace">Signal hops for visualisation.</param>
public sealed record SimulatedKeyStroke(char Input, char Output, IReadOnlyList<int> PositionsAfter, IReadOnlyList<SignalHop> Trace);

/// <summary>
/// Executes key presses through a <see cref="MachinePipeline"/>: stepping first (per the
/// configured <see cref="SteppingRuleSet"/>), then the forward pass through the stages in
/// order, the reflector reversal (if present), then the return pass through the remaining
/// stages in reverse order. Plugboard stages are traversed on both passes, exactly where
/// the configuration places them.
/// </summary>
public sealed class MachineSimulator
{
    private readonly MachinePipeline _pipeline;
    private readonly SteppingRuleSet _stepping;
    private readonly MachineAlphabet _alphabet;
    private readonly SteppingEngine _engine = new();

    public MachinePipeline Pipeline => _pipeline;
    public SteppingRuleSet Stepping => _stepping;
    public MachineAlphabet Alphabet => _alphabet;

    public MachineSimulator(MachinePipeline pipeline, SteppingRuleSet stepping, MachineAlphabet alphabet)
    {
        ArgumentNullException.ThrowIfNull(pipeline);
        ArgumentNullException.ThrowIfNull(stepping);
        ArgumentNullException.ThrowIfNull(alphabet);
        if (pipeline.RotorCount != stepping.RotorCount)
        {
            throw new ArgumentException($"Pipeline has {pipeline.RotorCount} rotors but the rule set has {stepping.RotorCount} slots.", nameof(stepping));
        }

        _pipeline = pipeline;
        _stepping = stepping;
        _alphabet = alphabet;
    }

    /// <summary>Simulates one key press and returns the lamp output plus the full signal trace.</summary>
    public SimulatedKeyStroke ExecuteKey(char input)
    {
        var index = _alphabet.IndexOf(input);
        if (index < 0) throw new ArgumentException($"Character '{input}' is not in alphabet '{_alphabet.Id}'.", nameof(input));

        // 1. Step the rotors (pre-signal, mechanical).
        _engine.StepKey(_pipeline.Rotors, _stepping);

        var trace = new List<SignalHop>();
        var position = index;

        // 2. Forward pass: middle stages in signal order.
        for (var i = 1; i < _pipeline.Stages.Count - 1; i++)
        {
            var stage = _pipeline.Stages[i];
            var from = position;
            position = stage.Kind switch
            {
                MachineStageKind.Rotor => stage.Rotor!.Forward(position),
                MachineStageKind.Plugboard => stage.Pairing![position],
                MachineStageKind.Reflector => stage.Pairing![position],
                _ => throw new InvalidOperationException($"Unexpected stage kind {stage.Kind} in pipeline.")
            };
            trace.Add(new SignalHop(stage.Kind, stage.Kind == MachineStageKind.Rotor ? RotorSlotOf(stage) : null, from, position, IsReturn: false));
        }

        // 3. Return pass: remaining middle stages in reverse order (reflector already applied).
        for (var i = _pipeline.Stages.Count - 2; i >= 1; i--)
        {
            var stage = _pipeline.Stages[i];
            if (stage.Kind == MachineStageKind.Reflector) continue;
            var from = position;
            position = stage.Kind switch
            {
                MachineStageKind.Rotor => stage.Rotor!.Backward(position),
                MachineStageKind.Plugboard => stage.Pairing![position],
                _ => throw new InvalidOperationException($"Unexpected stage kind {stage.Kind} in pipeline.")
            };
            trace.Add(new SignalHop(stage.Kind, stage.Kind == MachineStageKind.Rotor ? RotorSlotOf(stage) : null, from, position, IsReturn: true));
        }

        var output = _alphabet.At(position);
        var positionsAfter = _pipeline.Rotors.Select(r => r.Position).ToList();
        return new SimulatedKeyStroke(char.ToUpperInvariant(input), output, positionsAfter, trace);
    }

    /// <summary>Simulates a whole string (one key press per character).</summary>
    public string ExecuteText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var chars = new char[text.Length];
        for (var i = 0; i < text.Length; i++) chars[i] = ExecuteKey(text[i]).Output;
        return new string(chars);
    }

    /// <summary>Resets every rotor to its given position (signal order).</summary>
    public void ResetRotorPositions(params int[] positions)
    {
        ArgumentNullException.ThrowIfNull(positions);
        if (positions.Length != _pipeline.RotorCount)
        {
            throw new ArgumentException($"Expected {_pipeline.RotorCount} positions, got {positions.Length}.", nameof(positions));
        }

        for (var i = 0; i < positions.Length; i++) _pipeline.Rotors[i].Reset(positions[i]);
    }

    private int? RotorSlotOf(MachineStage stage)
    {
        for (var i = 0; i < _pipeline.Rotors.Count; i++)
        {
            if (ReferenceEquals(_pipeline.Rotors[i], stage.Rotor)) return i;
        }

        return null;
    }
}