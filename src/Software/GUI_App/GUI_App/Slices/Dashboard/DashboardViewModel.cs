using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using EnigmaNG.HardwareContracts;
using GUI_App.Slices.Hardware;

namespace GUI_App.Slices.Dashboard;

/// <summary>
/// Dashboard slice: power sources, live INA219 telemetry dials, system-health gauges
/// (thermal / CPU / RAM), signal-encoder status and recent activity (wireframe
/// 01-main-dashboard). Telemetry and system stats come from the hardware REST API;
/// encoder detail is stubbed until the device API exposes it.
/// </summary>
public sealed partial class DashboardViewModel : ObservableObject
{
    private readonly IHardwareClient _hardware;

    [ObservableProperty] private bool _hasHardware;
    [ObservableProperty] private string _powerSourcesText = "No hardware — educational mode";
    [ObservableProperty] private string _rotorStackPower = "—";
    [ObservableProperty] private string _rotorStackDetail = "awaiting telemetry";
    [ObservableProperty] private string _powerModuleDetail = "awaiting telemetry";
    [ObservableProperty] private string _encoderBadge = "Stand-in — encoder telemetry not wired";

    // System-health gauges (thermal / CPU / RAM), driven by /api/system.
    [ObservableProperty] private string _thermalSummary = "No thermal data (stand-in API)";
    [ObservableProperty] private string _cpuTempText = "—";
    [ObservableProperty] private string _efuseTempText = "—";
    [ObservableProperty] private double _cpuUsagePercent;
    [ObservableProperty] private string _cpuUsageText = "—";
    [ObservableProperty] private double _ramUsagePercent;
    [ObservableProperty] private string _ramUsageText = "—";
    [ObservableProperty] private string _activeConfiguration = "No active configuration";

    /// <summary>Recent-activity feed (stand-in entries; the real feed comes from the device event log).</summary>
    public ObservableCollection<string> ActivityEntries { get; } = new()
    {
        "—  Dashboard loaded (stand-in mode)",
        "—  Telemetry polling ready (1 s cycle)",
        "—  No device events yet",
    };

    public DashboardViewModel(IHardwareClient hardware) => _hardware = hardware;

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
            PowerSourcesText = "No hardware — educational mode";
            RotorStackPower = "—";
            RotorStackDetail = "awaiting telemetry";
            PowerModuleDetail = "awaiting telemetry";
            return;
        }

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
            }

            var powerModule = telemetry.FirstOrDefault(t => t.SensorId == "ina219-power-module");
            if (powerModule is not null)
            {
                PowerModuleDetail = $"{powerModule.VoltageVolts:0.00}V — 5V_MAIN Rail";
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
                CpuUsagePercent = stats.CpuUsagePercent;
                CpuUsageText = $"{stats.CpuUsagePercent:0.#}%";
                RamUsagePercent = stats.RamTotalMb > 0 ? stats.RamUsedMb / stats.RamTotalMb * 100 : 0;
                RamUsageText = $"{stats.RamUsedMb / 1024.0:0.0} GB / {stats.RamTotalMb / 1024.0:0.0} GB";
            }
        }
        catch
        {
            // System stats unavailable: keep last-known values.
        }
    }
}