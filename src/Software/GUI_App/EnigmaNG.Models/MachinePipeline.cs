namespace ThePinkMile.Enigmatic.Models;

/// <summary>Kinds of stage a configurable signal pipeline can contain.</summary>
public enum MachineStageKind
{
    /// <summary>Signal entry point (exactly one, first in the pipeline).</summary>
    Keyboard,

    /// <summary>A rotor (wiring + stepping slot). One or more, 3-30 in shipped presets.</summary>
    Rotor,

    /// <summary>A plugboard pairing stage (involutive wiring). One or more passes may be placed anywhere between keyboard and lampboard.</summary>
    Plugboard,

    /// <summary>A reflector (involutive wiring). Zero or one; the signal reverses here.</summary>
    Reflector,

    /// <summary>Signal exit point (exactly one, last in the pipeline).</summary>
    Lampboard
}

/// <summary>
/// One stage of the configurable signal pipeline. The payload matches <see cref="Kind"/>:
/// rotors carry a <see cref="RotorStage"/>, plugboards and reflectors carry an involutive
/// <see cref="Wiring"/>.
/// </summary>
public sealed class MachineStage
{
    /// <summary>Stage kind.</summary>
    public MachineStageKind Kind { get; }

    /// <summary>Rotor payload (Rotor stages only).</summary>
    public RotorStage? Rotor { get; }

    /// <summary>
    /// Pairing payload (Plugboard and Reflector stages only). A reflector must be an involution;
    /// a plugboard may be any permutation (one-way or symmetric — see <see cref="Plugboard"/>).
    /// </summary>
    public Wiring? Pairing { get; }

    /// <summary>Optional display label.</summary>
    public string? Label { get; }

    private MachineStage(MachineStageKind kind, RotorStage? rotor, Wiring? pairing, string? label)
    {
        Kind = kind;
        Rotor = rotor;
        Pairing = pairing;
        Label = label;
    }

    public static MachineStage Keyboard(string? label = null) => new(MachineStageKind.Keyboard, null, null, label);

    public static MachineStage Lampboard(string? label = null) => new(MachineStageKind.Lampboard, null, null, label);

    public static MachineStage RotorStage_(RotorStage rotor, string? label = null)
    {
        ArgumentNullException.ThrowIfNull(rotor);
        return new MachineStage(MachineStageKind.Rotor, rotor, null, label);
    }

    /// <summary>
    /// Adds a plugboard stage. The wiring may be <b>any permutation</b>: the owner's physical
    /// plugboard is a one-way (directed) traversal, and historical machines are mimicked by
    /// configuring two passes with opposing (inverse) wirings (TASK_LOG A-006). A symmetric
    /// involution (e.g. <see cref="Wiring.FromPairs"/>) remains the historical convenience;
    /// one-way wirings are equally valid and let custom builds route the passes independently.
    /// </summary>
    public static MachineStage Plugboard(Wiring pairing, string? label = null)
    {
        ArgumentNullException.ThrowIfNull(pairing);
        return new MachineStage(MachineStageKind.Plugboard, null, pairing, label);
    }

    public static MachineStage Reflector(Wiring pairing, string? label = null)
    {
        ArgumentNullException.ThrowIfNull(pairing);
        if (!pairing.IsInvolution) throw new ArgumentException("Reflector wiring must be an involution.", nameof(pairing));
        return new MachineStage(MachineStageKind.Reflector, null, pairing, label);
    }
}

/// <summary>
/// The ordered signal pipeline: [Keyboard] ... stages ... [Lampboard], with an optional
/// single Reflector and any number of Rotor/Plugboard stages between the endpoints.
/// Plugboard stages may sit anywhere between keyboard and lampboard (including after the
/// reflector) and multiple passes are supported — the Enigma-NG configurable-path model.
/// Rotor slots are numbered in signal order (slot 0 = fastest, first rotor the signal meets).
/// </summary>
public sealed class MachinePipeline
{
    /// <summary>Stages in signal order.</summary>
    public IReadOnlyList<MachineStage> Stages { get; }

    /// <summary>Rotor stages in signal order (fastest first) — the stepping-engine slot order.</summary>
    public IReadOnlyList<RotorStage> Rotors { get; }

    public MachinePipeline(IReadOnlyList<MachineStage> stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        if (stages.Count < 3) throw new ArgumentException("A pipeline needs at least Keyboard, one middle stage and Lampboard.", nameof(stages));
        if (stages[0].Kind != MachineStageKind.Keyboard) throw new ArgumentException("The first stage must be the Keyboard.", nameof(stages));
        if (stages[^1].Kind != MachineStageKind.Lampboard) throw new ArgumentException("The last stage must be the Lampboard.", nameof(stages));
        if (stages.Count(s => s.Kind == MachineStageKind.Keyboard) != 1) throw new ArgumentException("Exactly one Keyboard stage is allowed.", nameof(stages));
        if (stages.Count(s => s.Kind == MachineStageKind.Lampboard) != 1) throw new ArgumentException("Exactly one Lampboard stage is allowed.", nameof(stages));
        if (stages.Count(s => s.Kind == MachineStageKind.Reflector) > 1) throw new ArgumentException("At most one Reflector stage is allowed.", nameof(stages));
        if (stages.Any(s => s.Kind == MachineStageKind.Reflector && (ReferenceEquals(s, stages[0]) || ReferenceEquals(s, stages[^1]))))
        {
            throw new ArgumentException("The Reflector cannot be an endpoint stage.", nameof(stages));
        }

        Stages = stages;
        Rotors = stages.Where(s => s.Kind == MachineStageKind.Rotor).Select(s => s.Rotor!).ToList();
    }

    /// <summary>Number of rotor stages.</summary>
    public int RotorCount => Rotors.Count;
}