using System.Text.Json;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.HardwareApi.Services;

/// <summary>
/// Stand-in hardware service: simulates a connected Enigma-NG machine entirely in memory so
/// the app can be built and fully automated-tested before the physical hardware exists.
/// Telemetry magnitudes follow the design spec (rotor-stack INA219 at 0x45, 10 mΩ shunt,
/// 0-3 A range typical 1-2.05 A; power-module INA219 at 0x40 on 5V_MAIN). Values carry a
/// seeded, reproducible jitter so UI/test behaviour is stable per seed.
/// </summary>
public sealed class SimulatedHardwareService : IHardwareService
{
    private readonly Random _jitter;
    private readonly object _gate = new();
    private string? _configurationJson;
    private string? _programmingTarget;

    /// <summary>Creates the service with a fixed jitter seed (reproducible readings).</summary>
    public SimulatedHardwareService(int jitterSeed = 20261222)
    {
        _jitter = new Random(jitterSeed);
    }

    public HardwareStatus GetStatus() => new(
        HardwareDetected: true,
        PowerSources: ["PoE+", "USB-C"],
        FirmwareVersion: "stand-in-0.1.0",
        IsSimulated: true);

    public IReadOnlyList<TelemetryReading> GetTelemetry()
    {
        var now = DateTime.UtcNow;
        lock (_gate)
        {
            // Rotor stack (0x45): shunt-side measurement, typical 1-2.05 A at ~5 V rail side.
            var rotorCurrent = 1.5 + (_jitter.NextDouble() - 0.5) * 0.4;   // 1.3-1.7 A
            var rotorVoltage = 5.0 + (_jitter.NextDouble() - 0.5) * 0.1;
            // Power module (0x40): 5V_MAIN rail monitor.
            var mainVoltage = 5.05 + (_jitter.NextDouble() - 0.5) * 0.06;
            var mainCurrent = 0.8 + (_jitter.NextDouble() - 0.5) * 0.2;

            return
            [
                new TelemetryReading("ina219-rotor-stack", "0x45", "Rotor stack supply",
                    Math.Round(rotorVoltage, 3), Math.Round(rotorCurrent, 3),
                    Math.Round(rotorVoltage * rotorCurrent, 3), now),
                new TelemetryReading("ina219-power-module", "0x40", "5V_MAIN",
                    Math.Round(mainVoltage, 3), Math.Round(mainCurrent, 3),
                    Math.Round(mainVoltage * mainCurrent, 3), now)
            ];
        }
    }

    /// <summary>
    /// Dynamic system health for the dashboard gauges. Values drift on slow (60 s) and fast
    /// (7 s) sine waves plus seeded jitter so they look like genuine telemetry between polls,
    /// clamped to plausible physical ranges (owner: nothing above 100 °C, realistically not
    /// below ~15 °C; CPU% and RAM likewise believable for a Compute Module 5).
    /// </summary>
    public SystemStats GetSystemStats()
    {
        var now = DateTime.UtcNow;
        var seconds = now.TimeOfDay.TotalSeconds;
        var slow = Math.Sin(seconds / 60.0 * 2 * Math.PI);
        var fast = Math.Sin(seconds / 7.0 * 2 * Math.PI);

        lock (_gate)
        {
            var cpuTemp = Math.Clamp(52 + slow * 9 + (_jitter.NextDouble() - 0.5) * 4, 38, 74);
            var efuseTemp = Math.Clamp(60 + slow * 7 + fast * 3 + (_jitter.NextDouble() - 0.5) * 4, 45, 82);
            var cpuUsage = Math.Clamp(32 + slow * 18 + fast * 7 + (_jitter.NextDouble() - 0.5) * 8, 4, 82);
            var ramUsed = Math.Clamp(2200 + slow * 600 + (_jitter.NextDouble() - 0.5) * 240, 1400, 3600);

            return new SystemStats(
                Math.Round(cpuTemp, 1),
                Math.Round(efuseTemp, 1),
                Math.Round(cpuUsage, 1),
                Math.Round(ramUsed, 0),
                RamTotalMb: 8192, // Compute Module 5, 8 GB
                now);
        }
    }

    /// <summary>
    /// Simulated signal-encoder status: the CPLD is online, the message counter climbs with
    /// elapsed time and the last-encode latency drifts on a fast sine around ~12 ms.
    /// </summary>
    public EncoderStatus GetEncoderStatus()
    {
        var now = DateTime.UtcNow;
        var seconds = now.TimeOfDay.TotalSeconds;

        lock (_gate)
        {
            var messages = (long)(seconds * 0.8) + _jitter.Next(0, 40);
            var latency = Math.Clamp(12 + Math.Sin(seconds / 3.0 * 2 * Math.PI) * 4 + (_jitter.NextDouble() - 0.5) * 2, 4, 30);

            return new EncoderStatus(
                CpldOnline: true,
                MessagesEncoded: messages,
                LastEncodeLatencyMs: Math.Round(latency, 1),
                now);
        }
    }

    /// <summary>
    /// Simulated device event feed: a stable set of plausible recent events with timestamps
    /// anchored to the current time (dashboard poll, JTAG scan, telemetry nominal, config
    /// applied), newest first.
    /// </summary>
    public IReadOnlyList<DeviceEvent> GetRecentEvents()
    {
        var now = DateTime.UtcNow;
        return
        [
            new(now.AddSeconds(-12), "Telemetry polling OK (INA219 rotor stack + power module)"),
            new(now.AddSeconds(-45), "JTAG chain scan clean (CPLD, FPGA targets)"),
            new(now.AddMinutes(-2), "Rotor position feed nominal (3 rotors)"),
            new(now.AddMinutes(-5), "eFuse temperature within envelope"),
            new(now.AddMinutes(-9), "Configuration store heartbeat OK"),
            new(now.AddMinutes(-14), "Boot completed — stand-in hardware service"),
        ];
    }

    public string? GetConfiguration()
    {
        lock (_gate) return _configurationJson;
    }

    /// <summary>
    /// Machine definitions serialise stage kinds as strings ("Keyboard", "Rotor", ...),
    /// so validation must use the string-enum converter (the API default is numeric).
    /// </summary>
    private static readonly JsonSerializerOptions DefinitionOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public void SetConfiguration(string definitionJson)
    {
        ArgumentNullException.ThrowIfNull(definitionJson);
        // Validate against the real schema before accepting (400 on bad JSON/schema).
        var definition = JsonSerializer.Deserialize<MachineDefinition>(definitionJson, DefinitionOptions)
            ?? throw new JsonException("Configuration document is empty.");
        // Store the canonically re-serialised document (Web defaults: camelCase property
        // names, string enums) so GET always returns the same canonical shape regardless
        // of how the client spelled the payload.
        lock (_gate) _configurationJson = JsonSerializer.Serialize(definition, DefinitionOptions);
    }

    public ProgrammingStatus GetProgrammingStatus()
    {
        lock (_gate)
        {
            return _programmingTarget is null
                ? new ProgrammingStatus(false, 0, null)
                : new ProgrammingStatus(false, 0, _programmingTarget);
        }
    }

    public ProgrammingStatus StartProgramming(string target)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(target);
        // Stand-in: programming is not supported; the real API will drive the JTAG chain.
        lock (_gate) _programmingTarget = null;
        return new ProgrammingStatus(false, 0, null);
    }
}