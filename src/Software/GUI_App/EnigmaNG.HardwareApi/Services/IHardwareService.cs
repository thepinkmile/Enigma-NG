namespace EnigmaNG.HardwareApi.Services;

/// <summary>One telemetry reading from a monitored rail/sensor.</summary>
/// <param name="SensorId">Logical sensor id (e.g. "ina219-rotor-stack" / "ina219-power-module").</param>
/// <param name="I2CAddress">I2C address string as fitted on the board (e.g. "0x45").</param>
/// <param name="Rail">Rail or measurement description.</param>
/// <param name="VoltageVolts">Measured voltage.</param>
/// <param name="CurrentAmps">Measured current (rotor-stack sensor).</param>
/// <param name="PowerWatts">Derived power.</param>
/// <param name="TimestampUtc">Reading time.</param>
public sealed record TelemetryReading(
    string SensorId, string I2CAddress, string Rail,
    double VoltageVolts, double CurrentAmps, double PowerWatts, DateTime TimestampUtc);

/// <summary>Hardware presence and power-source status.</summary>
/// <param name="HardwareDetected">Whether a physical machine is attached (false = No-Hardware mode).</param>
/// <param name="PowerSources">Active power sources (e.g. "PoE+", "USB-C", "Battery").</param>
/// <param name="FirmwareVersion">Controller firmware version string.</param>
/// <param name="IsSimulated">True for the stand-in service; false for the real Pi implementation.</param>
public sealed record HardwareStatus(
    bool HardwareDetected, IReadOnlyList<string> PowerSources, string FirmwareVersion, bool IsSimulated);

/// <summary>JTAG/CPLD programming status (stub in the stand-in).</summary>
/// <param name="IsProgramming">Whether a programming operation is in progress.</param>
/// <param name="ProgressPercent">0-100 progress.</param>
/// <param name="CurrentTarget">Target board currently being programmed, if any.</param>
public sealed record ProgrammingStatus(bool IsProgramming, double ProgressPercent, string? CurrentTarget);

/// <summary>
/// Device/runtime hardware abstraction. The stand-in implementation simulates a connected
/// machine; the future Raspberry Pi Linux implementation will read the physical components
/// (INA219 telemetry, JTAG/CPLD state, rotor position feeds) through custom drivers.
/// Per the task boundary this service carries DEVICE/RUNTIME data only — rotor wiring
/// definitions live in the variant plugins (EnigmaNG.Models), never here.
/// </summary>
public interface IHardwareService
{
    /// <summary>Current hardware presence/power status.</summary>
    HardwareStatus GetStatus();

    /// <summary>Latest telemetry readings from all monitored sensors.</summary>
    IReadOnlyList<TelemetryReading> GetTelemetry();

    /// <summary>
    /// The active machine configuration as a serialised EnigmaNG.Models.MachineDefinition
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