namespace ThePinkMile.Enigmatic.Content;

/// <summary>
/// Mutable Content API connection preference, mirroring
/// <see cref="Slices.Hardware.HardwareConnectionSettings"/>: the composition root
/// seeds <see cref="BaseUrl"/> from `ENIGMANG_CONTENT_API_URL`; the content client
/// resolves the base URL per request. <see cref="Instance"/> is the process-wide
/// default when nothing is injected (tests, harness).
/// </summary>
public sealed class ContentApiConnectionSettings
{
    /// <summary>Process-wide instance used when no DI instance is injected (tests, harness).</summary>
    public static ContentApiConnectionSettings Instance { get; } = new();

    /// <summary>ContentApi base URL (the service owns 5218; HardwareApi owns 5219).</summary>
    public string BaseUrl { get; set; } = "http://127.0.0.1:5218";
}