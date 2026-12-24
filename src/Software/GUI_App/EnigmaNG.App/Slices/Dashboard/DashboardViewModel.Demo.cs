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
        // The active-config strip stays visible in demo mode but is clearly labelled
        // (no machine is applied), consistent with the other demo readouts.
        ActiveConfiguration = "No configuration applied (demo)";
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
