using System.Text.Json.Serialization;

namespace GUI_App.Slices.Hardware;

/// <summary>
/// GUI-side client contract for the Enigma-NG hardware REST API (stand-in now, real
/// Raspberry Pi service later). Wire format is camelCase JSON; note the .NET camelCase
/// quirk that <c>I2cAddress</c> serialises as <c>i2CAddress</c> (see TASK_LOG A-008).
/// Rotor wiring definitions are NEVER carried by this API — they belong to the rotor
/// variant plugins in EnigmaNG.Models (owner directive).
/// </summary>
public interface IHardwareClient
{
    /// <summary>True when the API answers /health within the client timeout.</summary>
    Task<bool> ProbeAsync(CancellationToken cancellationToken = default);

    Task<HardwareStatusDto?> GetStatusAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelemetryDto>> GetTelemetryAsync(CancellationToken cancellationToken = default);

    /// <summary>Raw canonical machine-definition JSON, or null when none is stored.</summary>
    Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>True when the device accepted and stored the definition.</summary>
    Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default);

    Task<ProgrammingStatusDto> GetProgrammingStatusAsync(CancellationToken cancellationToken = default);

    Task<ProgrammingStatusDto> StartProgrammingAsync(string target, CancellationToken cancellationToken = default);
}

/// <summary>GET /api/hardware/status payload.</summary>
public record HardwareStatusDto(
    [property: JsonPropertyName("hardwareDetected")] bool HardwareDetected,
    [property: JsonPropertyName("powerSources")] IReadOnlyList<string> PowerSources,
    [property: JsonPropertyName("firmwareVersion")] string FirmwareVersion,
    [property: JsonPropertyName("isSimulated")] bool IsSimulated);

/// <summary>GET /api/telemetry payload item.</summary>
public record TelemetryDto(
    [property: JsonPropertyName("sensorId")] string SensorId,
    // Wire key is "i2CAddress": System.Text.Json's camelCase policy only lowercases the
    // leading uppercase run of "I2cAddress" (TASK_LOG A-008).
    [property: JsonPropertyName("i2CAddress")] string I2cAddress,
    [property: JsonPropertyName("rail")] string Rail,
    [property: JsonPropertyName("voltageVolts")] double VoltageVolts,
    [property: JsonPropertyName("currentAmps")] double CurrentAmps,
    [property: JsonPropertyName("powerWatts")] double PowerWatts,
    [property: JsonPropertyName("timestampUtc")] DateTimeOffset TimestampUtc);

/// <summary>GET /api/programming/status and POST /api/programming/start payload.</summary>
public record ProgrammingStatusDto(
    [property: JsonPropertyName("isProgramming")] bool IsProgramming,
    [property: JsonPropertyName("progressPercent")] double ProgressPercent,
    [property: JsonPropertyName("target")] string? Target);