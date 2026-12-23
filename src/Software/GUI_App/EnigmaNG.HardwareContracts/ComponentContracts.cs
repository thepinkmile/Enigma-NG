using System.Text.Json.Serialization;

namespace ThePinkMile.Enigmatic.HardwareContracts;

// Component identification + health wire contracts for the Enigma-NG hardware REST API.
// Defined alongside the telemetry DTOs in WireContracts.cs so the stand-in API, the future
// Raspberry Pi implementation and the GUI client all serialise the identical camelCase shape.
// Component names/variants follow the board naming in design\Electronics (Controller, Power
// Module, Cypher board rotor stack, Cypher-Input/Output/Plugboard, Encoder Module).

/// <summary>One identified hardware component and its variant (as read from board-ID straps / EEPROMs).</summary>
public sealed record HardwareComponentInfo(
    [property: JsonPropertyName("componentId")] string ComponentId,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("variant")] string Variant,
    [property: JsonPropertyName("i2CAddress")] string? I2CAddress,
    [property: JsonPropertyName("present")] bool Present,
    [property: JsonPropertyName("detail")] string? Detail);

/// <summary>One hardware fault or compatibility warning for the current configuration.</summary>
public sealed record HardwareFault(
    [property: JsonPropertyName("componentId")] string ComponentId,
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("severity")] string Severity,
    [property: JsonPropertyName("message")] string Message);

/// <summary>
/// Hardware health snapshot: the identified component inventory plus any faults raised by
/// comparing the inventory against the stored active machine configuration.
/// </summary>
public sealed record HardwareHealth(
    [property: JsonPropertyName("components")] IReadOnlyList<HardwareComponentInfo> Components,
    [property: JsonPropertyName("faults")] IReadOnlyList<HardwareFault> Faults,
    [property: JsonPropertyName("isHealthy")] bool IsHealthy,
    [property: JsonPropertyName("activeProfile")] string ActiveProfile,
    [property: JsonPropertyName("timestampUtc")] DateTime TimestampUtc);

/// <summary>
/// Simulated-hardware profile names accepted by POST /api/configuration/apply (?profile=...)
/// and reported by GET /api/hardware/health. The stand-in uses them to fake component
/// inventories deterministically so tests can drive missing/incompatible hardware states;
/// the real backend ignores the concept (all physical components are identified live).
/// </summary>
public static class HardwareSimulationProfiles
{
    /// <summary>Default: every component present with variants compatible with a classic 3-rotor machine.</summary>
    public const string FullyCompatible = "fully-compatible";

    /// <summary>Cypher-Plugboard board absent (configurations needing a plugboard fault).</summary>
    public const string MissingPlugboardBoard = "missing-plugboard-board";

    /// <summary>Rotor mini-stack (Cypher board) absent (rotor configurations fault).</summary>
    public const string MissingRotorStack = "missing-rotor-stack";

    /// <summary>Reflector cartridge fixed to UKW-C only (UKW-B configurations fault).</summary>
    public const string IncompatibleReflector = "incompatible-reflector";

    /// <summary>Rotor mini-stack limited to 2 rotor slots (3-rotor configurations fault).</summary>
    public const string IncompatibleRotorStack = "incompatible-rotor-stack";

    /// <summary>All profile names accepted by the stand-in (null/empty selects <see cref="FullyCompatible"/>).</summary>
    public static readonly IReadOnlyList<string> All =
    [
        FullyCompatible,
        MissingPlugboardBoard,
        MissingRotorStack,
        IncompatibleReflector,
        IncompatibleRotorStack,
    ];
}