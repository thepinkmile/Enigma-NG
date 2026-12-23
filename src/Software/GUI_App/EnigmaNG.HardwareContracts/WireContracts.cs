using System.Text.Json.Serialization;

namespace ThePinkMile.Enigmatic.HardwareContracts;

// Wire-format DTOs for the Enigma-NG hardware REST API. Defined ONCE here and referenced by
// both the stand-in/real API (ThePinkMile.Enigmatic.HardwareApi) and the GUI client (ThePinkMile.Enigmatic), so the
// camelCase wire contract — including the `I2CAddress` -> `i2CAddress` camelCase quirk — is
// authoritative in a single place (TASK_LOG A-008 / A-011). Rotor wiring definitions are NEVER
// carried over this contract; they belong to the rotor variant plugins in ThePinkMile.Enigmatic.Models.

/// <summary>Hardware presence and power-source status.</summary>
public sealed record HardwareStatus(
    [property: JsonPropertyName("hardwareDetected")] bool HardwareDetected,
    [property: JsonPropertyName("powerSources")] IReadOnlyList<string> PowerSources,
    [property: JsonPropertyName("firmwareVersion")] string FirmwareVersion,
    [property: JsonPropertyName("isSimulated")] bool IsSimulated);

/// <summary>One telemetry reading from a monitored rail/sensor (INA219).</summary>
public sealed record TelemetryReading(
    [property: JsonPropertyName("sensorId")] string SensorId,
    // camelCase policy maps "I2CAddress" -> "i2CAddress" (only the leading uppercase run is
    // lowercased); the explicit attribute pins the wire key regardless of naming policy.
    [property: JsonPropertyName("i2CAddress")] string I2CAddress,
    [property: JsonPropertyName("rail")] string Rail,
    [property: JsonPropertyName("voltageVolts")] double VoltageVolts,
    [property: JsonPropertyName("currentAmps")] double CurrentAmps,
    [property: JsonPropertyName("powerWatts")] double PowerWatts,
    [property: JsonPropertyName("timestampUtc")] DateTime TimestampUtc);

/// <summary>JTAG/CPLD programming status (stubbed in the stand-in).</summary>
public sealed record ProgrammingStatus(
    [property: JsonPropertyName("isProgramming")] bool IsProgramming,
    [property: JsonPropertyName("progressPercent")] double ProgressPercent,
    [property: JsonPropertyName("currentTarget")] string? CurrentTarget);

/// <summary>One recent device event for the dashboard Recent Activity feed.</summary>
public sealed record DeviceEvent(
    [property: JsonPropertyName("timestampUtc")] DateTime TimestampUtc,
    [property: JsonPropertyName("message")] string Message);

/// <summary>Signal-encoder (CPLD) status for the dashboard Signal Encoder panel.</summary>
public sealed record EncoderStatus(
    [property: JsonPropertyName("cpldOnline")] bool CpldOnline,
    [property: JsonPropertyName("messagesEncoded")] long MessagesEncoded,
    [property: JsonPropertyName("lastEncodeLatencyMs")] double LastEncodeLatencyMs,
    [property: JsonPropertyName("timestampUtc")] DateTime TimestampUtc);

/// <summary>
/// Dynamic system health for dashboard gauges (thermal + CPU + RAM). Values are simulated in
/// the stand-in (plausible, time-varying) and read from real sensors in the Pi implementation.
/// </summary>
public sealed record SystemStats(
    [property: JsonPropertyName("cpuTempC")] double CpuTempC,
    [property: JsonPropertyName("efuseTempC")] double EfuseTempC,
    [property: JsonPropertyName("cpuUsagePercent")] double CpuUsagePercent,
    [property: JsonPropertyName("ramUsedMb")] double RamUsedMb,
    [property: JsonPropertyName("ramTotalMb")] double RamTotalMb,
    [property: JsonPropertyName("timestampUtc")] DateTime TimestampUtc);