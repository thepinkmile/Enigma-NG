using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Hardware;

namespace ThePinkMile.Enigmatic.Slices.Dashboard;

/// <summary>
/// Demo-telemetry synthesis for the dashboard (Settings -> Demo telemetry, or the
/// --demo-telemetry startup flag): smooth sine-driven power/thermal/CPU/RAM samples,
/// signal-encoder detail and a timestamped activity feed, all labelled as demo so nothing
/// is mistaken for real hardware data. Split out of DashboardViewModel for reviewability.
/// </summary>
public sealed partial class DashboardViewModel
{
    /// <summary>Synthetic demo samples (Settings → Demo telemetry): smooth sine-driven
    /// values in plausible INA219 / eFuse / CPU / RAM ranges, labelled as demo so nothing
    /// is mistaken for real hardware data.</summary>
    private void SynthesiseDemoTelemetry()
    {
        var t = Environment.TickCount64 / 1000.0;

        PowerSourcesText = "Demo telemetry — educational mode";
        // Representative demo configuration (nothing is actually applied): a canned Enigma I
        // description through the same formatter as hardware mode, labelled "(demo)" like the
        // other synthetic readouts.
        ActiveConfiguration = $"{DescribeActiveConfiguration(DemoConfigurationJson)} (demo)";
        PoeStateText = "● ACTIVE (demo)";

        // Dynamic PoE+ readout (wireframe 01 "48V / 0.8A = 38.4W"), demo-synthesised.
        var poeVolts = 48.0 + 0.1 * Math.Sin(t / 13.0);
        var poeAmps = 0.78 + 0.06 * Math.Sin(t / 8.0);
        PoeDetailText = $"{poeVolts:0.0}V / {poeAmps:0.00}A = {poeVolts * poeAmps:0.0}W (demo)";

        // JTAG device rows (wireframe 01), demo-synthesised like the other readouts.
        JtagDeviceText = "3 connected (demo)";
        JtagScanText = "JTAG scan: 3 devices ← Link-Beta (demo)";
        UsbStateText = "○ Standby (demo)";
        BatteryStateText = "○ Not connected (demo)";

        var rotorVolts = 5.02 + 0.03 * Math.Sin(t / 5.0);
        var rotorWatts = 2.6 + 0.8 * Math.Sin(t / 7.0) + 0.15 * Math.Sin(t / 1.3);
        var rotorAmps = rotorWatts / rotorVolts;
        RotorStackPower = $"{rotorWatts:0.00}W (demo)";
        RotorStackDetail = $"{rotorVolts:0.00}V / {rotorAmps:0.00}A — synthetic";
        RotorStackPowerValue = rotorWatts;

        var moduleAmps = 0.55 + 0.10 * Math.Sin(t / 9.0 + 1.7);
        PowerModuleDetail = "5.00V — 5V_MAIN Rail (demo)";
        PowerModulePercent = Math.Clamp(moduleAmps / PowerModuleFullScaleAmps * 100, 0, 100);
        PowerModuleValueText = $"{PowerModulePercent:0}%";

        var cpuTemp = 52 + 6 * Math.Sin(t / 11.0) + 1.5 * Math.Sin(t / 2.1);
        var efuseTemp = 44 + 4 * Math.Sin(t / 13.0 + 0.9);
        CpuTempText = $"{cpuTemp:0.0} °C (demo)";
        EfuseTempText = $"{efuseTemp:0.0} °C (demo)";
        ThermalSummary = $"CPU {cpuTemp:0.0} °C · eFuse {efuseTemp:0.0} °C (demo)";
        IsThermalWarm = cpuTemp >= 60;
        ThermalStatusChip = IsThermalWarm
            ? "⚠ WARM — Monitor temperatures (demo)"
            : "● NOMINAL — temperatures in range (demo)";
        AppendThermalSample(cpuTemp, efuseTemp);

        var cpuUsage = 24 + 10 * Math.Sin(t / 6.0);
        CpuUsagePercent = cpuUsage;
        CpuUsageText = $"{cpuUsage:0.#}% (demo)";

        const double ramTotalMb = 16384;
        var ramUsedMb = 9216 + 512 * Math.Sin(t / 17.0);
        RamUsagePercent = ramUsedMb / ramTotalMb * 100;
        RamUsageText = $"{ramUsedMb / 1024.0:0.0} GB / {ramTotalMb / 1024.0:0.0} GB (demo)";
        RamUsagePercentText = $"{RamUsagePercent:0.#}%";

        SynthesiseDemoEncoder();
        SynthesiseDemoActivity();
        ApplyDemoHealthPreview();
    }

    /// <summary>Canned demo machine definition (Enigma I, Wehrmacht-style): the dashboard's
    /// representative "active configuration" in demo mode, mirroring the synthetic health
    /// preview and the stand-in's failure-profile configuration names. Not a real stored
    /// configuration — nothing is applied to any device in demo mode.</summary>
    private const string DemoConfigurationJson = """
    {
      "name": "Enigma I — Wehrmacht",
      "stages": [
        { "kind": "Keyboard" },
        { "kind": "Plugboard", "plugboardPairs": [[0, 16], [1, 17], [2, 18], [3, 19], [4, 20], [5, 21], [6, 22], [7, 23], [8, 24], [9, 25]] },
        { "kind": "Rotor", "rotorWiringId": "III", "ringSetting": 0, "position": 0 },
        { "kind": "Rotor", "rotorWiringId": "II", "ringSetting": 0, "position": 0 },
        { "kind": "Rotor", "rotorWiringId": "I", "ringSetting": 0, "position": 0 },
        { "kind": "Reflector", "reflectorWiringId": "UKW-B" },
        { "kind": "Lampboard" }
      ]
    }
    """;

    /// <summary>Representative fault samples mirroring the stand-in's simulated failure
    /// profiles (<see cref="HardwareSimulationProfiles"/>), so the degraded health surface
    /// is demo-able without physical hardware (Avery round-1 #7).</summary>
    private static readonly (string Profile, HardwareFault[] Faults)[] _demoHealthProfiles =
    [
        (HardwareSimulationProfiles.MissingRotorStack,
        [
            new HardwareFault("rotor-mini-stack", "COMPONENT_MISSING", "error",
                "Configuration 'Enigma I — Wehrmacht' requires 3 rotor(s) but no rotor mini-stack was identified."),
        ]),
        (HardwareSimulationProfiles.MissingPlugboardBoard,
        [
            new HardwareFault("plugboard-board", "COMPONENT_MISSING", "error",
                "Configuration 'Enigma I — Wehrmacht' includes a plugboard stage but no Cypher-Plugboard board was identified."),
        ]),
        (HardwareSimulationProfiles.IncompatibleReflector,
        [
            new HardwareFault("reflector-cartridge", "INCOMPATIBLE_VARIANT", "error",
                "Configuration 'Enigma I — Wehrmacht' requests reflector wiring 'UKW-B-thin' but the identified cartridge (fixed UKW-C, M3 naval) supports UKW-C wiring only."),
        ]),
        (HardwareSimulationProfiles.IncompatibleRotorStack,
        [
            new HardwareFault("rotor-mini-stack", "INCOMPATIBLE_VARIANT", "error",
                "Configuration 'Enigma M4 — Kriegsmarine' requires 4 rotor(s) but the identified rotor mini-stack supports only 3."),
        ]),
    ];

    private int _demoHealthProfileIndex;

    /// <summary>Demo-only fault-preview cycle: healthy → each simulated failure profile →
    /// healthy again. No-op in hardware mode (real health comes from GET /api/hardware/health).</summary>
    public void CycleDemoHealthPreview()
    {
        if (HasHardware || !DemoTelemetry.Enabled)
        {
            return;
        }

        _demoHealthProfileIndex = (_demoHealthProfileIndex + 1) % (_demoHealthProfiles.Length + 1);
        ApplyDemoHealthPreview();
    }

    /// <summary>Applies the current demo health-preview state (healthy by default, like the
    /// other demo readouts) to the chip + fault list.</summary>
    private void ApplyDemoHealthPreview()
    {
        if (_demoHealthProfileIndex == 0)
        {
            HardwareFaults = Array.Empty<HardwareFault>();
            IsHardwareDegraded = false;
            HardwareHealthChip = "● HEALTHY — demo state (synthetic)";
            return;
        }

        var (profile, faults) = _demoHealthProfiles[_demoHealthProfileIndex - 1];
        HardwareFaults = faults;
        IsHardwareDegraded = true;
        HardwareHealthChip = $"⚠ DEGRADED — {faults.Length} fault(s) · demo preview: {profile}";
    }

    /// <summary>Demo signal-encoder detail: a steadily rising message count and a plausible
    /// "last encode" latency, both labelled as demo.</summary>
    private void SynthesiseDemoEncoder()
    {
        EncoderBadge = "Demo — All Systems Nominal";
        CpldState = "● ON (demo)";
        var messages = (long)(Environment.TickCount64 / 1000) % 100000;
        EncoderMessages = $"{messages} messages (demo)";
        var latencyMs = 9 + 5 * Math.Sin(Environment.TickCount64 / 3000.0);
        LastEncode = $"{latencyMs:0}ms ago (demo)";
    }

    private readonly string[] _demoActivityTemplates =
    [
        "Rotor tilt position updated",
        "Telemetry polling OK (200ms cycle)",
        "RTC alarm set for next encode window",
        "Plugboard pass A verified (64 contacts)",
        "CPLD firmware heartbeat OK",
        "Key event ENCODE 'R' -> lamp B",
        "eFuse temperature within envelope",
        "JTAG chain scan clean (3 devices)",
    ];

    /// <summary>Demo recent-activity feed: timestamped synthetic entries in the wireframe's
    /// two-column feed, newest first and capped to the visible window.</summary>
    private void SynthesiseDemoActivity()
    {
        var cycle = (int)(Environment.TickCount64 / 1000) % _demoActivityTemplates.Length;
        var stamp = DateTime.Now.ToString("HH:mm:ss");
        ActivityEntries.Insert(0, $"{stamp}  —  {_demoActivityTemplates[cycle]} (demo)");
        while (ActivityEntries.Count > 6)
        {
            ActivityEntries.RemoveAt(ActivityEntries.Count - 1);
        }
    }
}
