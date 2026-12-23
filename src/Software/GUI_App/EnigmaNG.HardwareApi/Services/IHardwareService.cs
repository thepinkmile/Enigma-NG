using ThePinkMile.Enigmatic.HardwareContracts;

namespace ThePinkMile.Enigmatic.HardwareApi.Services;

/// <summary>
/// Device/runtime hardware abstraction. The stand-in implementation simulates a connected
/// machine; the future Raspberry Pi Linux implementation will read the physical components
/// (INA219 telemetry, JTAG/CPLD state, rotor position feeds) through custom drivers.
/// Per the task boundary this service carries DEVICE/RUNTIME data only — rotor wiring
/// definitions live in the variant plugins (ThePinkMile.Enigmatic.Models), never here.
/// </summary>
public interface IHardwareService
{
    /// <summary>Current hardware presence/power status.</summary>
    HardwareStatus GetStatus();

    /// <summary>Latest telemetry readings from all monitored sensors.</summary>
    IReadOnlyList<TelemetryReading> GetTelemetry();

    /// <summary>Current system health (thermal, CPU, RAM) for dashboard gauges.</summary>
    SystemStats GetSystemStats();

    /// <summary>Current signal-encoder (CPLD) status for the dashboard Signal Encoder panel.</summary>
    EncoderStatus GetEncoderStatus();

    /// <summary>Recent device events (newest first) for the dashboard activity feed.</summary>
    IReadOnlyList<DeviceEvent> GetRecentEvents();

    /// <summary>
    /// The active machine configuration as a serialised ThePinkMile.Enigmatic.Models.MachineDefinition
    /// JSON document, or null when none has been set.
    /// </summary>
    string? GetConfiguration();

    /// <summary>
    /// Replaces the active machine configuration. Throws <see cref="System.Text.Json.JsonException"/>
    /// (mapped to HTTP 400) when the document is not a valid MachineDefinition.
    /// </summary>
    void SetConfiguration(string definitionJson);

    /// <summary>
    /// Applies a machine configuration and (optionally) switches the stand-in's simulated
    /// hardware profile. Validates the definition first, so a rejected payload leaves both
    /// the stored configuration and the profile untouched. Returns the stored canonical
    /// configuration JSON. Throws <see cref="System.Text.Json.JsonException"/> for an invalid
    /// definition and <see cref="System.ArgumentException"/> for an unknown profile (both
    /// mapped to HTTP 400).
    /// </summary>
    string ApplyConfiguration(string definitionJson, string? profile);

    /// <summary>
    /// The identified component inventory (board IDs / variants as a real backend would read
    /// them from board-ID straps and EEPROMs). The stand-in derives it from the active
    /// simulated profile.
    /// </summary>
    IReadOnlyList<HardwareComponentInfo> IdentifyComponents();

    /// <summary>
    /// Health snapshot: identified components plus faults raised when an identified component
    /// or variant is incompatible with the stored active configuration (or missing entirely).
    /// </summary>
    HardwareHealth GetHealth();

    /// <summary>
    /// Switches the stand-in's simulated hardware profile (see
    /// <see cref="HardwareSimulationProfiles"/>). Null/empty selects the fully-compatible
    /// default. Throws <see cref="System.ArgumentException"/> for an unknown profile name.
    /// No-op semantics on the real backend (components are identified live).
    /// </summary>
    void SetSimulationProfile(string? profile);

    /// <summary>Current programming (JTAG/CPLD) status; stubbed in the stand-in.</summary>
    ProgrammingStatus GetProgrammingStatus();

    /// <summary>
    /// Requests a programming operation. The stand-in reports the operation as unsupported;
    /// the real implementation will drive the JTAG chain.
    /// </summary>
    ProgrammingStatus StartProgramming(string target);
}