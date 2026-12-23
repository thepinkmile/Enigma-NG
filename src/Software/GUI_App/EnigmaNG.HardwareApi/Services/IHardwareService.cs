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

    /// <summary>Current programming (JTAG/CPLD) status; stubbed in the stand-in.</summary>
    ProgrammingStatus GetProgrammingStatus();

    /// <summary>
    /// Requests a programming operation. The stand-in reports the operation as unsupported;
    /// the real implementation will drive the JTAG chain.
    /// </summary>
    ProgrammingStatus StartProgramming(string target);
}