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

    [NotifyPropertyChangedFor(nameof(IsDemoHealthPreviewAvailable))]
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

    // Wireframe 01: dynamic PoE+ readout ("48V / 0.8A = 38.4W"), JTAG device-count rows
    // ("JTAG Devices — N connected" + "JTAG scan: N devices ← Link-Beta") and the
    // Thermal Monitor status chip (● NOMINAL / ⚠ WARM — Monitor temperatures).
    [ObservableProperty] private string _poeDetailText = "awaiting telemetry";
    [ObservableProperty] private string _jtagDeviceText = "—";
    [ObservableProperty] private string _jtagScanText = "JTAG scan: — ← Link-Beta";
    [ObservableProperty] private string _thermalStatusChip = "○ Awaiting thermal data";
    [ObservableProperty] private bool _isThermalWarm;

    // Hardware health / fault surface (GET /api/hardware/health): status chip + compact
    // fault list (Avery round-1 #7). Hardware mode polls the endpoint with the normal
    // refresh cycle (showing an endpoint-unavailable placeholder until the first snapshot);
    // demo mode shows a healthy synthetic state with an optional fault-preview cycle;
    // educational mode shows the unknown placeholder.
    [ObservableProperty] private string _hardwareHealthChip = "○ Health unknown — educational mode";

    /// <summary>True once a hardware health snapshot has been applied; gates the
    /// endpoint-unavailable placeholder so a good reading is never overwritten (round-6 #3).</summary>
    private bool _healthSnapshotApplied;

    /// <summary>True once a configuration snapshot has been applied; gates the config
    /// endpoint-unavailable placeholder (same pattern as the health chip).</summary>
    private bool _configSnapshotApplied;

    [NotifyPropertyChangedFor(nameof(HasHardwareFaults))]
    [ObservableProperty] private IReadOnlyList<HardwareFault> _hardwareFaults = Array.Empty<HardwareFault>();

    [ObservableProperty] private bool _isHardwareDegraded;

    /// <summary>True when the fault list carries at least one entry.</summary>
    public bool HasHardwareFaults => HardwareFaults.Count > 0;

    /// <summary>True when the demo fault-preview button should be offered
    /// (No-Hardware mode with demo telemetry enabled).</summary>
    public bool IsDemoHealthPreviewAvailable => !HasHardware && DemoTelemetry.Enabled;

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

    // Wireframe 01 lays Recent Activity out in two columns; the feed is split across
    // them (first half left, second half right) and re-split on every change.
    public ObservableCollection<string> ActivityLeft { get; } = new();
    public ObservableCollection<string> ActivityRight { get; } = new();

    public DashboardViewModel(
        IHardwareClient hardware,
        HardwareConnectionSettings? connection = null,
        global::ThePinkMile.Enigmatic.Content.IContentClient? content = null)
    {
        _hardware = hardware;
        _connection = connection;
        ActivityEntries.CollectionChanged += (_, _) => RebuildActivityColumns();
        RebuildActivityColumns();

        // Content-API degraded state (owner decision 2026-12-31 — no fallback chain):
        // when the Content REST API is unavailable the dashboard reports it and the
        // shell disables the Educational section.
        if (content is not null)
        {
            content.AvailabilityChanged += available =>
            {
                void Apply() => SetContentApiState(available);
                if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                {
                    Apply();
                }
                else
                {
                    Avalonia.Threading.Dispatcher.UIThread.Post(Apply);
                }
            };
        }
    }

    /// <summary>True while the Content API is unreachable — the dashboard's degraded
    /// system state for the content service (the Educational section is disabled
    /// with it; ADR_CONTENT_API.md §7).</summary>
    [ObservableProperty] private bool _isContentApiDegraded;

    [ObservableProperty] private string _contentApiStatusText = "Content API: connected";

    private void SetContentApiState(bool available)
    {
        IsContentApiDegraded = !available;
        ContentApiStatusText = available
            ? "Content API: connected"
            : "Content API unavailable — Educational content is offline";
    }

    private void RebuildActivityColumns()
    {
        var half = (ActivityEntries.Count + 1) / 2;
        ActivityLeft.Clear();
        foreach (var entry in ActivityEntries.Take(half))
        {
            ActivityLeft.Add(entry);
        }

        ActivityRight.Clear();
        foreach (var entry in ActivityEntries.Skip(half))
        {
            ActivityRight.Add(entry);
        }
    }

    /// <summary>Pulls status + telemetry + system stats once; safe to call repeatedly on a timer.
    /// A tick is skipped while a previous refresh is still in flight, so a slow endpoint can't
    /// overlap polls and pile up requests.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_refreshInFlight)
        {
            return;
        }

        _refreshInFlight = true;
        try
        {
            await RefreshCoreAsync(cancellationToken);
        }
        finally
        {
            _refreshInFlight = false;
        }
    }

    private bool _refreshInFlight;

    private async Task RefreshCoreAsync(CancellationToken cancellationToken = default)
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
                PoeDetailText = "— unavailable";
                RotorStackPower = "—";
                RotorStackDetail = "awaiting telemetry";
                PowerModuleDetail = "awaiting telemetry";
                JtagDeviceText = "—";
                JtagScanText = "JTAG scan: — ← Link-Beta";
                ThermalStatusChip = "○ No thermal data";
                IsThermalWarm = false;
                HardwareFaults = Array.Empty<HardwareFault>();
                IsHardwareDegraded = false;
                HardwareHealthChip = "○ Health unknown — no hardware";
                _healthSnapshotApplied = false;
                ActiveConfiguration = "○ Configuration unknown — no hardware";
                _configSnapshotApplied = false;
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

            // Dynamic PoE+ readout (wireframe 01: "48V / 0.8A = 38.4W"): driven by a PoE
            // telemetry sensor once the device API exposes one; an honest fallback until
            // then (the stand-in API currently carries rotor-stack + power-module only).
            var poe = telemetry.FirstOrDefault(t =>
                t.SensorId.Contains("poe", StringComparison.OrdinalIgnoreCase) ||
                t.Rail.Contains("48", StringComparison.Ordinal));
            PoeDetailText = poe is null
                ? "48V nominal — no PoE telemetry sensor"
                : $"{poe.VoltageVolts:0.0}V / {poe.CurrentAmps:0.00}A = {poe.PowerWatts:0.0}W";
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
                // Wireframe 01 "Thermal Monitor" chip: ⚠ WARM once temperatures approach
                // the envelope (CPU ≥ 60 °C — the event-log threshold — or eFuse ≥ 55 °C).
                IsThermalWarm = stats.CpuTempC >= 60 || stats.EfuseTempC >= 55;
                ThermalStatusChip = IsThermalWarm
                    ? "⚠ WARM — Monitor temperatures"
                    : "● NOMINAL — temperatures in range";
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
            // JTAG device rows (wireframe 01: "JTAG Devices — N connected" +
            // "JTAG scan: N devices ← Link-Beta"): the component-identification scan
            // doubles as the JTAG/link inventory count. Clients without the endpoint
            // throw NotSupportedException (IHardwareClient default) — keep the placeholder.
            var components = await _hardware.IdentifyComponentsAsync(cancellationToken);
            var present = components.Count(c => c.Present);
            JtagDeviceText = $"{present} connected";
            JtagScanText = $"JTAG scan: {present} devices ← Link-Beta";
        }
        catch
        {
            // Component identification unavailable: keep last-known values.
        }

        try
        {
            // Hardware health snapshot (GET /api/hardware/health): identified components
            // plus faults raised against the stored active configuration. Clients without
            // the endpoint throw NotSupportedException (IHardwareClient default) or return
            // null when unreachable — show the hardware-mode placeholder until the first
            // snapshot lands, then keep the last-known chip.
            var health = await _hardware.GetHealthAsync(cancellationToken);
            if (health is not null)
            {
                ApplyHealth(health);
                _healthSnapshotApplied = true;
            }
            else
            {
                MarkHealthUnavailable();
            }
        }
        catch
        {
            // Health unavailable: placeholder until the first snapshot, then last-known.
            MarkHealthUnavailable();
        }

        try
        {
            // Active machine configuration (GET /api/configuration reflects whatever was
            // last applied via PUT /api/configuration or POST /api/configuration/apply).
            // Same placeholder-gating pattern as the health chip: an unreachable endpoint
            // shows an honest "config unknown" until the first snapshot lands, then keeps
            // the last-known value.
            var definition = await _hardware.GetConfigurationAsync(cancellationToken);
            ActiveConfiguration = DescribeActiveConfiguration(definition);
            _configSnapshotApplied = true;
        }
        catch
        {
            MarkConfigUnavailable();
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

    /// <summary>Hardware mode, health endpoint unreachable (null snapshot or throw): while
    /// no snapshot has landed, replace the educational-mode placeholder with an honest
    /// endpoint-unavailable state (round-6 #3); once a snapshot has been applied, keep the
    /// last-known chip.</summary>
    private void MarkHealthUnavailable()
    {
        if (!_healthSnapshotApplied)
        {
            HardwareHealthChip = "○ Health unknown — endpoint unavailable";
        }
    }

    /// <summary>Applies a health snapshot to the chip + fault list. The stand-in's
    /// simulated profile name is shown alongside the chip so failure profiles are
    /// self-describing during demos; real backends leave it empty.</summary>
    private void ApplyHealth(HardwareHealth health)
    {
        HardwareFaults = health.Faults;
        IsHardwareDegraded = !health.IsHealthy;
        var profile = string.IsNullOrWhiteSpace(health.ActiveProfile)
            ? string.Empty
            : $" · {health.ActiveProfile}";
        HardwareHealthChip = health.IsHealthy
            ? $"● HEALTHY — all components compatible{profile}"
            : $"⚠ DEGRADED — {health.Faults.Count} fault(s){profile}";
    }

    /// <summary>Hardware mode, configuration endpoint unreachable (throw): while no
    /// snapshot has landed, replace the default placeholder with an honest
    /// endpoint-unavailable state (mirrors <see cref="MarkHealthUnavailable"/>); once a
    /// snapshot has been applied, keep the last-known value.</summary>
    private void MarkConfigUnavailable()
    {
        if (!_configSnapshotApplied)
        {
            ActiveConfiguration = "○ Configuration unknown — endpoint unavailable";
        }
    }

    /// <summary>
    /// Human-readable summary of the stored machine-definition JSON: the configuration name
    /// plus the key settings the payload carries — rotor base order, reflector wiring and
    /// plugboard state (e.g. "Enigma I — 3 rotor(s) (III II I) · UKW-B · plugboard 10");
    /// "No active configuration" when nothing is stored.
    /// </summary>
    internal static string DescribeActiveConfiguration(string? definitionJson)
    {
        if (string.IsNullOrWhiteSpace(definitionJson))
        {
            return "No active configuration";
        }

        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(definitionJson);
            var root = doc.RootElement;
            var name = root.TryGetProperty("name", out var nameElement) &&
                       nameElement.ValueKind == System.Text.Json.JsonValueKind.String
                ? nameElement.GetString()
                : null;

            var rotors = new List<string>();
            string? reflector = null;
            int? plugboardPairs = null;
            if (root.TryGetProperty("stages", out var stages) &&
                stages.ValueKind == System.Text.Json.JsonValueKind.Array)
            {
                foreach (var stage in stages.EnumerateArray())
                {
                    if (stage.ValueKind != System.Text.Json.JsonValueKind.Object ||
                        !stage.TryGetProperty("kind", out var kind) ||
                        kind.ValueKind != System.Text.Json.JsonValueKind.String)
                    {
                        continue;
                    }

                    switch (kind.GetString())
                    {
                        case "Rotor":
                            // Round-7 L-1: a Rotor stage with a missing/non-string rotorWiringId still
                            // counts toward the rotor total but renders a "?" placeholder token, so the
                            // summary can't understate physical rotors or append an empty token.
                            var wiringId = stage.TryGetProperty("rotorWiringId", out var wiring) &&
                                           wiring.ValueKind == System.Text.Json.JsonValueKind.String
                                ? wiring.GetString()
                                : null;
                            rotors.Add(string.IsNullOrWhiteSpace(wiringId) ? "?" : wiringId!);
                            break;
                        case "Reflector" when stage.TryGetProperty("reflectorWiringId", out var refl) &&
                                              refl.ValueKind == System.Text.Json.JsonValueKind.String:
                            reflector = refl.GetString();
                            break;
                        case "Plugboard":
                            plugboardPairs = stage.TryGetProperty("plugboardPairs", out var pairs) &&
                                             pairs.ValueKind == System.Text.Json.JsonValueKind.Array
                                ? pairs.EnumerateArray().Count()
                                : 0;
                            break;
                    }
                }
            }

            var details = new List<string>();
            if (rotors.Count > 0)
            {
                details.Add($"{rotors.Count} rotor(s) ({string.Join(' ', rotors)})");
            }

            if (!string.IsNullOrWhiteSpace(reflector))
            {
                details.Add(reflector!);
            }

            if (plugboardPairs is not null)
            {
                details.Add(plugboardPairs > 0 ? $"plugboard {plugboardPairs}" : "plugboard off");
            }

            var headline = string.IsNullOrWhiteSpace(name) ? "Active configuration" : name!;
            return details.Count > 0 ? $"{headline} — {string.Join(" · ", details)}" : headline;
        }
        catch (System.Text.Json.JsonException)
        {
            return "Active configuration (unreadable)";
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