using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;

namespace GUI_App.Slices.Settings;

/// <summary>
/// Settings slice: application, display and hardware-connection preferences. The hardware
/// API base URL mirrors the <c>ENIGMANG_HARDWARE_API_URL</c> environment override used by the
/// composition root; values here are representative for the M4 framework pass.
/// </summary>
public sealed partial class SettingsViewModel : ObservableObject
{
    [ObservableProperty] private string _apiBaseUrl = "http://127.0.0.1:5219";
    [ObservableProperty] private int _telemetryPollMs = 1000;
    [ObservableProperty] private string _themeMode = "Dark — Enigma-NG wireframe palette";
    [ObservableProperty] private bool _reduceMotion;

    public string AppVersion { get; } = FormatVersion();

    public IReadOnlyList<string> AboutLinks { get; } =
    [
        "Enigma-NG — a museum-grade electronic Enigma machine",
        "Design-first repository: design/ is the source of truth",
        "Model layer: EnigmaNG.Models · API: EnigmaNG.HardwareApi",
    ];

    private static string FormatVersion()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null ? "v0.0.0" : $"v{version.Major}.{version.Minor}.{version.Build}";
    }
}