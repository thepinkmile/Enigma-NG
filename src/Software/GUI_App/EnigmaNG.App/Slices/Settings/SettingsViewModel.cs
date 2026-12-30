using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Slices.Hardware;

namespace ThePinkMile.Enigmatic.Slices.Settings;

/// <summary>
/// Settings slice: application, display and hardware-connection preferences. The hardware
/// API base URL mirrors the <c>ENIGMANG_HARDWARE_API_URL</c> environment override used by the
/// composition root; values here are representative for the M4 framework pass.
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly HardwareConnectionSettings _settings;

    public SettingsViewModel(HardwareConnectionSettings? settings = null) =>
        _settings = settings ?? HardwareConnectionSettings.Instance;

    /// <summary>Live REST API base URL — the hardware client resolves it per request.</summary>
    public string ApiBaseUrl
    {
        get => _settings.BaseUrl;
        set
        {
            if (_settings.BaseUrl != value)
            {
                _settings.BaseUrl = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>Telemetry poll interval (ms) — the dashboard re-times its poll timer on the
    /// next tick.</summary>
    public int TelemetryPollMs
    {
        get => _settings.PollMs;
        set
        {
            if (_settings.PollMs != value)
            {
                _settings.PollMs = value;
                OnPropertyChanged();
            }
        }
    }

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

    /// <summary>App-wide UI text scale (accessibility). Backed by <see cref="UiSettingsStore"/>,
    /// which applies the scale and persists the choice; <see cref="TextScaleOptions"/> feeds
    /// the Display panel's selector.</summary>
    public UiTextScale TextScale
    {
        get => UiSettingsStore.Current;
        set
        {
            if (UiSettingsStore.Current != value)
            {
                UiSettingsStore.Current = value;
                OnPropertyChanged();
            }
        }
    }

    public IReadOnlyList<UiTextScale> TextScaleOptions => UiSettingsStore.Options;

    /// <summary>NuGet dependencies &amp; licenses table data (embedded generated snapshot —
    /// see <see cref="DependencyLibrary"/> and Slices/Settings/GenerateLicenses.ps1).</summary>
    public IReadOnlyList<DependencyLicense> Dependencies { get; } = DependencyLibrary.Load();

    /// <summary>Restores the documented defaults: stand-in API URL, 1 s polling, motion and
    /// demo telemetry off, default text scale.</summary>
    public void ResetToDefaults()
    {
        _settings.BaseUrl = "http://127.0.0.1:5219";
        _settings.PollMs = 1000;
        MotionPreference.ReducedMotion = false;
        ThePinkMile.Enigmatic.Slices.Hardware.DemoTelemetry.Enabled = false;
        UiSettingsStore.Current = UiTextScale.Default;
        OnPropertyChanged(nameof(ApiBaseUrl));
        OnPropertyChanged(nameof(TelemetryPollMs));
        OnPropertyChanged(nameof(ReduceMotion));
        OnPropertyChanged(nameof(DemoTelemetryEnabled));
        OnPropertyChanged(nameof(TextScale));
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