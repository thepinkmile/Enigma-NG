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

    // The three members below carry default implementations that THROW NotSupportedException
    // (as a faulted task) so a forgotten override fails loudly instead of masquerading as a
    // genuine device rejection/unreachable answer (review finding #5). The defaults exist
    // only so existing in-memory test stubs keep compiling; every production client
    // (HardwareApiClient) overrides them with the real HTTP calls. Test stubs that do not
    // exercise these members may still skip the override.

    /// <summary>
    /// Applies a machine configuration via POST /api/configuration/apply. The optional
    /// <paramref name="profile"/> selects the stand-in's simulated hardware profile
    /// (see <see cref="HardwareSimulationProfiles"/>); the real backend ignores it.
    /// True when the device accepted and stored the definition.
    /// </summary>
    /// <exception cref="NotSupportedException">Thrown when the implementation does not override this member.</exception>
    Task<bool> ApplyConfigurationAsync(string definitionJson, string? profile = null,
        CancellationToken cancellationToken = default) =>
        Task.FromException<bool>(new NotSupportedException(
            $"{nameof(IHardwareClient)}.{nameof(ApplyConfigurationAsync)} is not implemented by this client."));

    /// <summary>
    /// Health snapshot: identified components plus faults raised against the stored active
    /// configuration. Null when the API is unreachable or unsupported.
    /// </summary>
    /// <exception cref="NotSupportedException">Thrown when the implementation does not override this member.</exception>
    Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
        Task.FromException<HardwareHealth?>(new NotSupportedException(
            $"{nameof(IHardwareClient)}.{nameof(GetHealthAsync)} is not implemented by this client."));

    /// <summary>
    /// Identified component inventory (board IDs / variants). Like <see cref="GetTelemetryAsync"/>
    /// and <see cref="GetRecentEventsAsync"/>, an unreachable API surfaces as
    /// <see cref="HttpRequestException"/> rather than an empty list.
    /// </summary>
    /// <exception cref="NotSupportedException">Thrown when the implementation does not override this member.</exception>
    Task<IReadOnlyList<HardwareComponentInfo>> IdentifyComponentsAsync(CancellationToken cancellationToken = default) =>
        Task.FromException<IReadOnlyList<HardwareComponentInfo>>(new NotSupportedException(
            $"{nameof(IHardwareClient)}.{nameof(IdentifyComponentsAsync)} is not implemented by this client."));

    Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default);

    Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default);
}