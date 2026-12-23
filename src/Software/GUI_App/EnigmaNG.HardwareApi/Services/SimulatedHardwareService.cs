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
    private string _profile = HardwareSimulationProfiles.FullyCompatible;

    // Component ids used by the identification/health contracts (names follow the board
    // naming in design\Electronics: Controller, Power Module, Cypher board rotor stack,
    // Cypher-Input/Output/Plugboard, Encoder Module).
    internal const string ControllerBoardId = "controller-board";
    internal const string PowerModuleId = "power-module";
    internal const string RotorStackId = "rotor-mini-stack";
    internal const string ReflectorCartridgeId = "reflector-cartridge";
    internal const string CypherInputId = "cypher-input-board";
    internal const string CypherOutputId = "cypher-output-board";
    internal const string PlugboardBoardId = "plugboard-board";
    internal const string EncoderModuleId = "encoder-module";

    // Reflector cartridge variants: the default adapter holds any wiring; the incompatible
    // profile fakes a fixed UKW-C cartridge (M3 naval) that only matches UKW-C wiring ids.
    private const string ReflectorAdapterVariant = "ENIG-REFL-ADAPT";
    private const string ReflectorUkwCOnlyVariant = "ENIG-REFL-UKWC";
    private const string RotorStack3SlotVariant = "ENIG-CYP-3ROTOR";
    private const string RotorStack2SlotVariant = "ENIG-CYP-2ROTOR";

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

    public string ApplyConfiguration(string definitionJson, string? profile)
    {
        // Validate the definition FIRST so a rejected payload leaves stored state and the
        // simulated profile untouched, then switch profile, then store.
        var definition = JsonSerializer.Deserialize<MachineDefinition>(
            GuardedJson(definitionJson), DefinitionOptions) ?? throw new JsonException("Configuration document is empty.");
        ValidateProfile(profile);
        lock (_gate)
        {
            _profile = NormaliseProfile(profile);
            _configurationJson = JsonSerializer.Serialize(definition, DefinitionOptions);
            return _configurationJson;
        }
    }

    /// <summary>
    /// Simulated component inventory. A real backend reads board-ID straps (e.g.
    /// BOARD_ROLE_ID[3:0] on the Cypher-Input PCA9534A @ 0x38) and EEPROM identity pages;
    /// the stand-in derives presence/variants from the active simulated profile.
    /// </summary>
    public IReadOnlyList<HardwareComponentInfo> IdentifyComponents()
    {
        lock (_gate) return BuildInventory(_profile);
    }

    /// <summary>
    /// Health snapshot: the current inventory plus faults raised by comparing it against the
    /// stored active configuration (missing component, variant mismatch, capacity exceeded).
    /// </summary>
    public HardwareHealth GetHealth()
    {
        MachineDefinition? definition = null;
        string profile;
        IReadOnlyList<HardwareComponentInfo> inventory;
        lock (_gate)
        {
            profile = _profile;
            inventory = BuildInventory(profile);
            if (_configurationJson is not null)
            {
                definition = JsonSerializer.Deserialize<MachineDefinition>(_configurationJson, DefinitionOptions);
            }
        }

        var faults = EvaluateFaults(inventory, definition);
        return new HardwareHealth(inventory, faults, faults.Count == 0, profile, DateTime.UtcNow);
    }

    public void SetSimulationProfile(string? profile)
    {
        ValidateProfile(profile);
        lock (_gate) _profile = NormaliseProfile(profile);
    }

    private static string GuardedJson(string definitionJson)
    {
        ArgumentNullException.ThrowIfNull(definitionJson);
        return definitionJson;
    }

    /// <summary>Normalises null/empty to the fully-compatible default.</summary>
    private static string NormaliseProfile(string? profile) =>
        string.IsNullOrWhiteSpace(profile) ? HardwareSimulationProfiles.FullyCompatible : profile;

    private static void ValidateProfile(string? profile)
    {
        if (!string.IsNullOrWhiteSpace(profile) && !HardwareSimulationProfiles.All.Contains(profile))
        {
            throw new ArgumentException(
                $"Unknown simulated hardware profile '{profile}'. Valid profiles: {string.Join(", ", HardwareSimulationProfiles.All)}.",
                nameof(profile));
        }
    }

    /// <summary>Builds the component inventory for a profile. Callers must hold <see cref="_gate"/>.</summary>
    private static IReadOnlyList<HardwareComponentInfo> BuildInventory(string profile)
    {
        var stackVariant = profile == HardwareSimulationProfiles.IncompatibleRotorStack
            ? RotorStack2SlotVariant
            : RotorStack3SlotVariant;
        var reflectorVariant = profile == HardwareSimulationProfiles.IncompatibleReflector
            ? ReflectorUkwCOnlyVariant
            : ReflectorAdapterVariant;

        return
        [
            new HardwareComponentInfo(ControllerBoardId, "Controller Board (CM5 carrier)", "controller",
                "ENIG-CTL-R1", null, Present: true, Detail: "Compute Module 5 carrier; Link-Alpha/Link-Beta host"),
            new HardwareComponentInfo(PowerModuleId, "Power Module", "power", "ENIG-PM-R1", "0x40",
                Present: true, Detail: "INA219 U10 on I2C0 monitoring 5V_MAIN"),
            new HardwareComponentInfo(RotorStackId, "Rotor mini-stack (Cypher board)", "cipher",
                stackVariant, "0x40",
                Present: profile != HardwareSimulationProfiles.MissingRotorStack,
                Detail: profile == HardwareSimulationProfiles.MissingRotorStack
                    ? "Rotor mini-stack not detected on the Cypher board"
                    : $"INA219 U2 on I2C1; {RotorStackCapacity(stackVariant)} rotor slots"),
            new HardwareComponentInfo(ReflectorCartridgeId, "Reflector cartridge", "reflector",
                reflectorVariant, null, Present: true,
                Detail: reflectorVariant == ReflectorUkwCOnlyVariant
                    ? "Fixed UKW-C cartridge (M3 naval) — UKW-C wiring only"
                    : "Adjustable cartridge — any reflector wiring"),
            new HardwareComponentInfo(CypherInputId, "Cypher-Input keyboard board", "input", "ENIG-CYPI-26", "0x38",
                Present: true, Detail: "26-character variant; PCA9534A U4 @ 0x38"),
            new HardwareComponentInfo(CypherOutputId, "Cypher-Output lamp board", "output", "ENIG-CYPO-26", "0x38",
                Present: true, Detail: "26-lamp variant"),
            new HardwareComponentInfo(PlugboardBoardId, "Cypher-Plugboard board", "plugboard", "ENIG-CYPLUG-64", "0x38",
                Present: profile != HardwareSimulationProfiles.MissingPlugboardBoard,
                Detail: profile == HardwareSimulationProfiles.MissingPlugboardBoard
                    ? "Plugboard board not detected"
                    : "64-contact plugboard variant"),
            new HardwareComponentInfo(EncoderModuleId, "Encoder Module (CPLD)", "encoder", "ENIG-ENC-CPLD-R1", null,
                Present: true, Detail: "Signal-encoder CPLD online"),
        ];
    }

    /// <summary>Rotor slot capacity of an identified rotor mini-stack variant.</summary>
    private static int RotorStackCapacity(string stackVariant) =>
        stackVariant == RotorStack2SlotVariant ? 2 : 3;

    /// <summary>
    /// Compatibility evaluation: missing components or incompatible variants that prevent the
    /// stored configuration from running on the identified hardware.
    /// </summary>
    private static IReadOnlyList<HardwareFault> EvaluateFaults(
        IReadOnlyList<HardwareComponentInfo> inventory, MachineDefinition? definition)
    {
        var faults = new List<HardwareFault>();
        if (definition is null)
        {
            return faults;
        }

        var rotorStages = definition.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
        var needsPlugboard = definition.Stages.Any(s => s.Kind == MachineStageKind.Plugboard);
        var reflectorStages = definition.Stages.Where(s => s.Kind == MachineStageKind.Reflector).ToList();

        var stack = inventory.First(c => c.ComponentId == RotorStackId);
        if (!stack.Present && rotorStages > 0)
        {
            faults.Add(new HardwareFault(RotorStackId, "COMPONENT_MISSING", "error",
                $"Configuration '{definition.Name}' requires {rotorStages} rotor(s) but no rotor mini-stack was identified."));
        }
        else if (stack.Present && rotorStages > RotorStackCapacity(stack.Variant))
        {
            faults.Add(new HardwareFault(RotorStackId, "INCOMPATIBLE_VARIANT", "error",
                $"Configuration '{definition.Name}' requires {rotorStages} rotor(s) but the identified rotor mini-stack ({stack.Variant}) supports only {RotorStackCapacity(stack.Variant)}."));
        }

        var plugboard = inventory.First(c => c.ComponentId == PlugboardBoardId);
        if (!plugboard.Present && needsPlugboard)
        {
            faults.Add(new HardwareFault(PlugboardBoardId, "COMPONENT_MISSING", "error",
                $"Configuration '{definition.Name}' includes a plugboard stage but no Cypher-Plugboard board was identified."));
        }

        var reflector = inventory.First(c => c.ComponentId == ReflectorCartridgeId);
        if (reflector.Variant == ReflectorUkwCOnlyVariant)
        {
            // Fixed UKW-C cartridge: only UKW-C wiring ids can run on it.
            var unsupported = reflectorStages
                .Where(s => !string.Equals(s.ReflectorWiringId, "UKW-C", StringComparison.OrdinalIgnoreCase)
                         && !string.Equals(s.ReflectorWiringId, "UKW-C-thin", StringComparison.OrdinalIgnoreCase))
                .ToList();
            foreach (var stage in unsupported)
            {
                faults.Add(new HardwareFault(ReflectorCartridgeId, "INCOMPATIBLE_VARIANT", "error",
                    $"Configuration '{definition.Name}' requests reflector wiring '{stage.ReflectorWiringId}' but the identified cartridge ({reflector.Variant}) supports UKW-C wiring only."));
            }
        }

        return faults;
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