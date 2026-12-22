namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// Serializable machine configuration: the source-of-truth document for saved components,
/// pre-canned historical replicas and the owner's custom configurations. Stages are listed
/// in signal order; variant-owned data is referenced by id (wiring lives in the variants,
/// never in this document or the REST API).
/// </summary>
public sealed class MachineDefinition
{
    /// <summary>Stable configuration id.</summary>
    public string Id { get; set; } = "";

    /// <summary>Display name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Optional description.</summary>
    public string Description { get; set; } = "";

    /// <summary>Variant the configuration was authored against (informational; stages reference wiring ids explicitly).</summary>
    public string? SourceVariantId { get; set; }

    /// <summary>Signal pipeline stages in order.</summary>
    public List<MachineStageDefinition> Stages { get; set; } = [];

    /// <summary>Stepping rules; null means the variant's default classic stepping for the rotor count.</summary>
    public SteppingRuleSetDefinition? Stepping { get; set; }
}

/// <summary>One stage of a <see cref="MachineDefinition"/>.</summary>
public sealed class MachineStageDefinition
{
    /// <summary>Stage kind.</summary>
    public MachineStageKind Kind { get; set; }

    /// <summary>Variant providing the rotor wiring (Rotor stages).</summary>
    public string? RotorVariantId { get; set; }

    /// <summary>Wiring id within the variant (Rotor stages).</summary>
    public string? RotorWiringId { get; set; }

    /// <summary>Ring setting (Rotor stages).</summary>
    public int RingSetting { get; set; }

    /// <summary>Initial position (Rotor stages).</summary>
    public int Position { get; set; }

    /// <summary>Overrides the variant wiring's turnover when set (Rotor stages).</summary>
    public int? TurnoverOverride { get; set; }

    /// <summary>Position pairs (Plugboard stages); unpaired positions map to themselves.</summary>
    public List<int[]>? PlugboardPairs { get; set; }

    /// <summary>Variant providing the reflector wiring (Reflector stages).</summary>
    public string? ReflectorVariantId { get; set; }

    /// <summary>Wiring id within the variant (Reflector stages).</summary>
    public string? ReflectorWiringId { get; set; }

    /// <summary>Optional display label.</summary>
    public string? Label { get; set; }
}

/// <summary>Serializable stepping rules (mirrors <see cref="SteppingRuleSet"/>).</summary>
public sealed class SteppingRuleSetDefinition
{
    /// <summary>One rule per rotor slot, fastest first.</summary>
    public List<StepRuleDefinition> Rules { get; set; } = [];
}

/// <summary>Serializable step rule (mirrors <see cref="StepRule"/>).</summary>
public sealed class StepRuleDefinition
{
    /// <summary>OR-combined triggers.</summary>
    public List<SteppingTrigger> Triggers { get; set; } = [];

    /// <summary>Step direction.</summary>
    public StepDirection Direction { get; set; }

    /// <summary>Step magnitude.</summary>
    public int Magnitude { get; set; } = 1;
}