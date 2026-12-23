using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Hardware;

namespace ThePinkMile.Enigmatic.Slices.Dashboard;

/// <summary>
/// Dashboard slice: power sources, live INA219 telemetry dials, system-health gauges
/// (thermal / CPU / RAM), signal-encoder status and recent activity (wireframe
/// 01-main-dashboard). Telemetry and system stats come from the hardware REST API;
/// encoder detail is stubbed until the device API exposes it.
/// </summary>
public sealed partial class DashboardViewModel : ObservableObject
{
    private readonly IHardwareClient _hardware;
    private readonly HardwareConnectionSettings? _connection;

    /// <summary>Telemetry poll interval (ms) honoured by the dashboard poll timer.</summary>
    public int PollMs => _connection?.PollMs ?? 1000;

    [ObservableProperty] private bool _hasHardware;
    [ObservableProperty] private string _poeStateText = "● ACTIVE";
    [ObservableProperty] private string _usbStateText = "○ Standby";
    [ObservableProperty] private string _batteryStateText = "○ Monitoring";
    [ObservableProperty] private string _powerSourcesText = "No hardware — educational mode";
    [ObservableProperty] private string _rotorStackPower = "—";
    [ObservableProperty] private string _rotorStackDetail = "awaiting telemetry";
    [ObservableProperty] private string _powerModuleDetail = "awaiting telemetry";
    [ObservableProperty] private string _encoderBadge = "No encoder data — educational mode";

    // Signal-encoder detail (wireframe 01: CPLD state, message count, last encode).
    [ObservableProperty] private string _cpldState = "○ Not polled";
    [ObservableProperty] private string _encoderMessages = "— messages";
    [ObservableProperty] private string _lastEncode = "—";

    // System-health gauges (thermal / CPU / RAM), driven by /api/system.
    [ObservableProperty] private string _thermalSummary = "No thermal data (stand-in API)";
    [ObservableProperty] private string _cpuTempText = "—";
    [ObservableProperty] private string _efuseTempText = "—";
    [ObservableProperty] private double _cpuUsagePercent;
    [ObservableProperty] private string _cpuUsageText = "—";
    [ObservableProperty] private double _ramUsagePercent;
    [ObservableProperty] private string _ramUsageText = "—";
    [ObservableProperty] private string _ramUsagePercentText = "—";
    [ObservableProperty] private string _activeConfiguration = "No active configuration";

    // Circular dial gauges (wireframe 01 "Live Telemetry").
    [ObservableProperty] private double _rotorStackPowerValue;
    [ObservableProperty] private double _rotorStackPowerMax = 10.0;
    [ObservableProperty] private double _powerModulePercent;
    [ObservableProperty] private string _powerModuleValueText = "—";

    // Thermal history for the line graph (newest sample at the end; ~5 min at 1 s polling).
    [ObservableProperty] private IReadOnlyList<double> _cpuHistory = Array.Empty<double>();
    [ObservableProperty] private IReadOnlyList<double> _efuseHistory = Array.Empty<double>();

    private readonly List<double> _cpuTemps = new();
    private readonly List<double> _efuseTemps = new();
    private const int ThermalHistoryCapacity = 300;
    private const double PowerModuleFullScaleAmps = 1.0;

    /// <summary>Recent-activity feed (stand-in entries; the real feed comes from the device event log).</summary>
    public ObservableCollection<string> ActivityEntries { get; } = new()
    {
        "—  Dashboard loaded (stand-in mode)",
        "—  Telemetry polling ready (1 s cycle)",
        "—  No device events yet",
    };

    public DashboardViewModel(IHardwareClient hardware, HardwareConnectionSettings? connection = null)
    {
        _hardware = hardware;
        _connection = connection;
    }

    /// <summary>Pulls status + telemetry + system stats once; safe to call repeatedly on a timer.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        HardwareStatus? status;
        try
        {
            status = await _hardware.GetStatusAsync(cancellationToken);
        }
        catch
        {
            status = null;
        }

        HasHardware = status?.HardwareDetected ?? false;
        if (!HasHardware)
        {
            if (DemoTelemetry.Enabled)
            {
                SynthesiseDemoTelemetry();
            }
            else
            {
                PowerSourcesText = "No hardware — educational mode";
                PoeStateText = "○ No input";
                UsbStateText = "○ Unavailable";
                BatteryStateText = "○ Not connected";
                RotorStackPower = "—";
                RotorStackDetail = "awaiting telemetry";
                PowerModuleDetail = "awaiting telemetry";
            }

            return;
        }

        PoeStateText = "● ACTIVE";
        UsbStateText = "○ Standby";
        BatteryStateText = "○ Monitoring";

        PowerSourcesText = status is null
            ? "Connected"
            : string.Join(" · ", status.PowerSources);

        try
        {
            var telemetry = await _hardware.GetTelemetryAsync(cancellationToken);

            var rotor = telemetry.FirstOrDefault(t => t.SensorId == "ina219-rotor-stack");
            if (rotor is not null)
            {
                RotorStackPower = $"{rotor.PowerWatts:0.00}W";
                RotorStackDetail = $"{rotor.VoltageVolts:0.00}V / {rotor.CurrentAmps:0.00}A";
                RotorStackPowerValue = rotor.PowerWatts;
            }

            var powerModule = telemetry.FirstOrDefault(t => t.SensorId == "ina219-power-module");
            if (powerModule is not null)
            {
                PowerModuleDetail = $"{powerModule.VoltageVolts:0.00}V — 5V_MAIN Rail";
                PowerModulePercent = Math.Clamp(powerModule.CurrentAmps / PowerModuleFullScaleAmps * 100, 0, 100);
                PowerModuleValueText = $"{PowerModulePercent:0}%";
            }
        }
        catch
        {
            // Telemetry unavailable: keep last-known values.
        }

        try
        {
            var stats = await _hardware.GetSystemStatsAsync(cancellationToken);
            if (stats is not null)
            {
                CpuTempText = $"{stats.CpuTempC:0.0} °C";
                EfuseTempText = $"{stats.EfuseTempC:0.0} °C";
                ThermalSummary = $"CPU {stats.CpuTempC:0.0} °C  ·  eFuse {stats.EfuseTempC:0.0} °C";
                AppendThermalSample(stats.CpuTempC, stats.EfuseTempC);
                CpuUsagePercent = stats.CpuUsagePercent;
                CpuUsageText = $"{stats.CpuUsagePercent:0.#}%";
                RamUsagePercent = stats.RamTotalMb > 0 ? stats.RamUsedMb / stats.RamTotalMb * 100 : 0;
                RamUsageText = $"{stats.RamUsedMb / 1024.0:0.0} GB / {stats.RamTotalMb / 1024.0:0.0} GB";
                RamUsagePercentText = $"{RamUsagePercent:0.#}%";
            }
        }
        catch
        {
            // System stats unavailable: keep last-known values.
        }

        try
        {
            var encoder = await _hardware.GetEncoderStatusAsync(cancellationToken);
            if (encoder is not null)
            {
                EncoderBadge = encoder.CpldOnline ? "All Systems Nominal" : "CPLD fault — check JTAG chain";
                CpldState = encoder.CpldOnline ? "● ON" : "○ OFFLINE";
                EncoderMessages = $"{encoder.MessagesEncoded:N0} messages";
                LastEncode = $"{encoder.LastEncodeLatencyMs:0}ms ago";
            }
        }
        catch
        {
            // Encoder status unavailable: keep last-known values.
        }

        try
        {
            var events = await _hardware.GetRecentEventsAsync(cancellationToken);
            if (events.Count > 0)
            {
                ActivityEntries.Clear();
                foreach (var entry in events.Take(6))
                {
                    ActivityEntries.Add($"{entry.TimestampUtc.ToLocalTime():HH:mm:ss}  —  {entry.Message}");
                }
            }
        }
        catch
        {
            // Event feed unavailable: keep last-known entries.
        }
    }

    /// <summary>Synthetic demo samples (Settings → Demo telemetry): smooth sine-driven
    /// values in plausible INA219 / eFuse / CPU / RAM ranges, labelled as demo so nothing
    /// is mistaken for real hardware data.</summary>
    private void SynthesiseDemoTelemetry()
    {
        var t = Environment.TickCount64 / 1000.0;

        PowerSourcesText = "Demo telemetry — educational mode";
        PoeStateText = "● ACTIVE (demo)";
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

    /// <summary>Appends a thermal sample, trims to the rolling window, and republishes the
    /// history as fresh immutable snapshots so the graph control re-renders each poll.</summary>
    private void AppendThermalSample(double cpuTemp, double efuseTemp)
    {
        _cpuTemps.Add(cpuTemp);
        _efuseTemps.Add(efuseTemp);
        if (_cpuTemps.Count > ThermalHistoryCapacity)
        {
            _cpuTemps.RemoveAt(0);
        }

        if (_efuseTemps.Count > ThermalHistoryCapacity)
        {
            _efuseTemps.RemoveAt(0);
        }

        CpuHistory = _cpuTemps.ToArray();
        EfuseHistory = _efuseTemps.ToArray();
    }
}