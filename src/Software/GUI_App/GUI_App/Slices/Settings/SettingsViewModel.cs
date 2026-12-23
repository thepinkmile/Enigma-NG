using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ThePinkMile.Enigmatic.Slices.Settings;

/// <summary>
/// Settings slice: application, display and hardware-connection preferences. The hardware
/// API base URL mirrors the <c>ENIGMANG_HARDWARE_API_URL</c> environment override used by the
/// composition root; values here are representative for the M4 framework pass.
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty] private string _apiBaseUrl = "http://127.0.0.1:5219";
    [ObservableProperty] private int _telemetryPollMs = 1000;
    [ObservableProperty] private string _themeMode = "Dark — Enigmatic wireframe palette";

    /// <summary>Proxies the app-wide <see cref="MotionPreference.ReducedMotion"/> flag so the
    /// Live Model signal-path animation can honour it.</summary>
    public bool ReduceMotion
    {
        get => MotionPreference.ReducedMotion;
        set
        {
            if (MotionPreference.ReducedMotion != value)
            {
                MotionPreference.ReducedMotion = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>Proxies the app-wide demo-telemetry flag: synthesised power/thermal/CPU/RAM
    /// samples drive the dashboard gauges in No-Hardware mode (visual demos).</summary>
    public bool DemoTelemetryEnabled
    {
        get => ThePinkMile.Enigmatic.Slices.Hardware.DemoTelemetry.Enabled;
        set
        {
            if (ThePinkMile.Enigmatic.Slices.Hardware.DemoTelemetry.Enabled != value)
            {
                ThePinkMile.Enigmatic.Slices.Hardware.DemoTelemetry.Enabled = value;
                OnPropertyChanged();
            }
        }
    }

    public string AppVersion { get; } = FormatVersion();

    public IReadOnlyList<string> AboutLinks { get; } =
    [
        "Enigmatic — a museum-grade electronic Enigma machine",
        "Design-first repository: design/ is the source of truth",
        "Model layer: ThePinkMile.Enigmatic.Models · API: ThePinkMile.Enigmatic.HardwareApi",
    ];

    private static string FormatVersion()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null ? "v0.0.0" : $"v{version.Major}.{version.Minor}.{version.Build}";
    }
}