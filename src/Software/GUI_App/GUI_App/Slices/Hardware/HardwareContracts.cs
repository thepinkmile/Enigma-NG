using ThePinkMile.Enigmatic.HardwareContracts;

namespace ThePinkMile.Enigmatic.Slices.Hardware;

/// <summary>
/// GUI-side client contract for the Enigma-NG hardware REST API (stand-in now, real
/// Raspberry Pi service later). Wire DTOs are shared with the server via
/// <c>ThePinkMile.Enigmatic.HardwareContracts</c> so both sides serialise/deserialise the identical
/// camelCase format (including the `i2CAddress` quirk). Rotor wiring definitions are NEVER
/// carried by this API — they belong to the rotor variant plugins in ThePinkMile.Enigmatic.Models.
/// </summary>
public interface IHardwareClient
{
    /// <summary>True when the API answers /health within the client timeout.</summary>
    Task<bool> ProbeAsync(CancellationToken cancellationToken = default);

    Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default);

    /// <summary>System health (thermal, CPU, RAM) for the dashboard gauges.</summary>
    Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default);

    /// <summary>Signal-encoder (CPLD) status for the dashboard Signal Encoder panel.</summary>
    Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>Recent device events (newest first) for the dashboard activity feed.</summary>
    Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default);

    /// <summary>Raw canonical machine-definition JSON, or null when none is stored.</summary>
    Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default);

    /// <summary>True when the device accepted and stored the definition.</summary>
    Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default);

    Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default);

    Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default);
}