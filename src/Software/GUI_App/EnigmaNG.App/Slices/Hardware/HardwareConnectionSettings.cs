namespace ThePinkMile.Enigmatic.Slices.Hardware;

/// <summary>
/// Mutable hardware-connection preferences (Settings slice): the REST API base URL and the
/// telemetry poll interval. The composition root seeds <see cref="BaseUrl"/> from
/// `ENIGMANG_HARDWARE_API_URL`; the Settings page edits both live — the hardware client
/// resolves the base URL per request and the dashboard re-times its poll timer on the next
/// tick. <see cref="Instance"/> is the process-wide default when nothing is injected.
/// </summary>
public sealed class HardwareConnectionSettings
{
    /// <summary>Process-wide instance used when no DI instance is injected (tests, harness).</summary>
    public static HardwareConnectionSettings Instance { get; } = new();

    public string BaseUrl { get; set; } = "http://127.0.0.1:5219";
    public int PollMs { get; set; } = 1000;
}