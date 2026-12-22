namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// Condition that can make a rotor step on a key press. Multiple triggers per rule are
/// OR-combined. Triggers are evaluated against the PRE-STEP state of every rotor
/// (all directives are computed first, then applied — this reproduces the classic
/// middle-rotor double-step anomaly).
/// </summary>
public enum SteppingTrigger
{
    /// <summary>The rotor always steps on every key press (the fast/rightmost rotor).</summary>
    Always,

    /// <summary>The next-faster rotor (the rotor stage before this one in signal order) sits at its turnover.</summary>
    NextFasterAtTurnover,

    /// <summary>This rotor itself sits at its turnover (the classic anomaly when combined with carry).</summary>
    SelfAtTurnover
}

/// <summary>
/// One position's step directive: the direction and magnitude a rotor moves when it steps
/// from that position. Models the owner's rotor EEPROM, which stores step direction/magnitude
/// bits alongside the 6-bit character index for each position (TASK_LOG A-007).
/// </summary>
/// <param name="Direction">Step direction (forward or backward).</param>
/// <param name="Magnitude">Number of positions to step (0..PositionCount-1).</param>
public readonly record struct PositionalStep(StepDirection Direction, int Magnitude);

/// <summary>
/// One rotor slot's stepping rule: when any <see cref="StepRule.Triggers"/> condition holds,
/// move the rotor by the resolved step delta. The delta is uniform
/// (<see cref="Direction"/>/<see cref="Magnitude"/>) unless a per-position profile
/// (<see cref="PositionalSteps"/>) is set, in which case the entry for the rotor's current
/// position wins — matching the owner's per-position EEPROM bits while staying fully
/// backward-compatible with the historical single-step-forwards configuration.
/// </summary>
public sealed class StepRule
{
    /// <summary>OR-combined step conditions.</summary>
    public IReadOnlyList<SteppingTrigger> Triggers { get; }

    /// <summary>Uniform step direction (used when no per-position profile applies).</summary>
    public StepDirection Direction { get; }

    /// <summary>Uniform number of positions stepped (used when no per-position profile applies).</summary>
    public int Magnitude { get; }

    /// <summary>
    /// Optional per-position step directives, indexed by rotor position. When set and the
    /// rotor's current position is in range, that entry overrides the uniform
    /// <see cref="Direction"/>/<see cref="Magnitude"/>. Null = uniform stepping.
    /// </summary>
    public IReadOnlyList<PositionalStep>? PositionalSteps { get; }

    public StepRule(
        IEnumerable<SteppingTrigger> triggers,
        StepDirection direction = StepDirection.Forward,
        int magnitude = 1,
        IReadOnlyList<PositionalStep>? positionalSteps = null)
    {
        ArgumentNullException.ThrowIfNull(triggers);
        var list = triggers.Distinct().ToList();
        if (list.Count == 0) throw new ArgumentException("A step rule needs at least one trigger.", nameof(triggers));
        if (magnitude < 0) throw new ArgumentOutOfRangeException(nameof(magnitude), magnitude, "Magnitude must not be negative.");
        if (positionalSteps is not null)
        {
            for (var i = 0; i < positionalSteps.Count; i++)
            {
                if (positionalSteps[i].Magnitude < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(positionalSteps), $"Positional step at index {i} has a negative magnitude.");
                }
            }
        }

        Triggers = list;
        Direction = direction;
        Magnitude = magnitude;
        PositionalSteps = positionalSteps;
    }

    /// <summary>
    /// Resolves the step directive for a rotor currently at <paramref name="position"/>: the
    /// per-position entry when a profile is set and the position is in range, otherwise the
    /// uniform <see cref="Direction"/>/<see cref="Magnitude"/>.
    /// </summary>
    public PositionalStep StepDelta(int position)
    {
        if (PositionalSteps is { Count: > 0 } && position >= 0 && position < PositionalSteps.Count)
        {
            return PositionalSteps[position];
        }

        return new PositionalStep(Direction, Magnitude);
    }
}

/// <summary>
/// Per-slot stepping rules for a machine configuration. Slot 0 is the FASTEST rotor
/// (first rotor encountered in signal order from the keyboard); slot i-1 is faster than
/// slot i. The owner's custom machine expresses multi-bidirectional and externally
/// coupled (Sigaba-style) stepping as data through these rules — the historical
/// Enigma behaviour is one configuration, not hardwired logic.
/// </summary>
public sealed class SteppingRuleSet
{
    /// <summary>One rule per rotor slot (signal order, fastest first).</summary>
    public IReadOnlyList<StepRule> Rules { get; }

    public int RotorCount => Rules.Count;

    public SteppingRuleSet(IReadOnlyList<StepRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Count == 0) throw new ArgumentException("A rule set needs at least one rotor slot.", nameof(rules));
        Rules = rules;
    }

    /// <summary>
    /// The classic Enigma carry formula (matches the CodeBreakers reference for 3-rotor
    /// machines and the historical anomaly): the fast rotor always steps; every other
    /// rotor steps when the next-faster rotor is at its turnover OR when it is itself at
    /// its turnover.
    /// </summary>
    public static SteppingRuleSet HistoricalClassic(int rotorCount)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rotorCount, 1);
        var rules = new List<StepRule>(rotorCount);
        rules.Add(new StepRule([SteppingTrigger.Always]));
        for (var i = 1; i < rotorCount; i++)
        {
            rules.Add(new StepRule([SteppingTrigger.NextFasterAtTurnover, SteppingTrigger.SelfAtTurnover]));
        }

        return new SteppingRuleSet(rules);
    }
}

/// <summary>
/// Executes a <see cref="SteppingRuleSet"/> against the rotor slots of a machine.
/// All directives are computed from the pre-step state and then applied together, so
/// carry and anomaly interactions match the mechanical behaviour they model.
/// </summary>
public sealed class SteppingEngine
{
    /// <summary>
    /// Applies one key-press stepping event to the rotor slots (signal order, fastest first).
    /// </summary>
    public void StepKey(IReadOnlyList<RotorStage> rotors, SteppingRuleSet rules)
    {
        ArgumentNullException.ThrowIfNull(rotors);
        ArgumentNullException.ThrowIfNull(rules);
        if (rotors.Count != rules.RotorCount)
        {
            throw new ArgumentException($"Rotor count {rotors.Count} does not match rule set slot count {rules.RotorCount}.", nameof(rotors));
        }

        // 1. Compute every directive from the PRE-STEP state.
        var steps = new (int Magnitude, StepDirection Direction)?[rotors.Count];
        for (var slot = 0; slot < rotors.Count; slot++)
        {
            var rotor = rotors[slot];
            var rule = rules.Rules[slot];
            var shouldStep = false;
            foreach (var trigger in rule.Triggers)
            {
                shouldStep |= trigger switch
                {
                    SteppingTrigger.Always => true,
                    SteppingTrigger.NextFasterAtTurnover => slot > 0 && rotors[slot - 1].IsAtTurnover,
                    SteppingTrigger.SelfAtTurnover => rotor.IsAtTurnover,
                    _ => false
                };
                if (shouldStep) break;
            }

            if (shouldStep)
            {
                // Per-position profile (owner's EEPROM bits) wins over the uniform direction/
                // magnitude; resolved against the PRE-STEP position.
                var delta = rule.StepDelta(rotor.Position);
                steps[slot] = (delta.Magnitude, delta.Direction);
            }
        }

        // 2. Apply all directives.
        for (var slot = 0; slot < rotors.Count; slot++)
        {
            if (steps[slot] is { } step) rotors[slot].Step(step.Magnitude, step.Direction);
        }
    }
}