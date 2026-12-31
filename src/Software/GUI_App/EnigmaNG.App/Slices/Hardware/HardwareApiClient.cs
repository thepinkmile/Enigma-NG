using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ThePinkMile.Enigmatic.HardwareContracts;

namespace ThePinkMile.Enigmatic.Slices.Hardware;

/// <summary>HttpClient-backed implementation of <see cref="IHardwareClient"/> against
/// the stand-in (or real) Enigma-NG hardware REST API.</summary>
public sealed class HardwareApiClient : IHardwareClient
{
    private readonly HttpClient _http;
    private readonly HardwareConnectionSettings _settings;

    // DTOs carry explicit [JsonPropertyName] attributes, so naming policy is irrelevant;
    // case-insensitive reads are kept as a safety net.
    private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

    public HardwareApiClient(HttpClient http, HardwareConnectionSettings? settings = null)
    {
        _http = http;
        _settings = settings ?? HardwareConnectionSettings.Instance;
    }

    /// <summary>Absolute URI for a path against the live base URL (Settings can change it).</summary>
    private Uri U(string path) => new Uri(_settings.BaseUrl.TrimEnd('/') + path);

    public async Task<bool> ProbeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _http.GetAsync(U("/health"), cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (TaskCanceledException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
        _http.GetFromJsonAsync<HardwareStatus>(U("/api/hardware/status"), Json, cancellationToken);

    public async Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
        await _http.GetFromJsonAsync<IReadOnlyList<TelemetryReading>>(U("/api/telemetry"), Json, cancellationToken)
        ?? Array.Empty<TelemetryReading>();

    public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
        _http.GetFromJsonAsync<SystemStats>(U("/api/system"), Json, cancellationToken);

    public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
        _http.GetFromJsonAsync<EncoderStatus>(U("/api/encoder"), Json, cancellationToken);

    public async Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
        await _http.GetFromJsonAsync<IReadOnlyList<DeviceEvent>>(U("/api/events"), Json, cancellationToken)
        ?? Array.Empty<DeviceEvent>();

    public async Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _http.GetAsync(U("/api/configuration"), cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadAsStringAsync(cancellationToken);
    }

    public async Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default)
    {
        using var content = new StringContent(definitionJson, Encoding.UTF8, "application/json");
        using var response = await _http.PutAsync(U("/api/configuration"), content, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> ApplyConfigurationAsync(string definitionJson, string? profile = null,
        CancellationToken cancellationToken = default)
    {
        // Optional simulated-hardware profile selector (stand-in only; ignored by the real backend).
        var path = string.IsNullOrWhiteSpace(profile)
            ? "/api/configuration/apply"
            : $"/api/configuration/apply?profile={Uri.EscapeDataString(profile)}";
        using var content = new StringContent(definitionJson, Encoding.UTF8, "application/json");
        using var response = await _http.PostAsync(U(path), content, cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        // Documented contract: null when the API is unreachable OR unsupported. GetFromJsonAsync
        // would throw HttpRequestException on unreachable, so honour the contract explicitly
        // (review finding #6) — same shape as GetConfigurationAsync.
        try
        {
            using var response = await _http.GetAsync(U("/api/hardware/health"), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<HardwareHealth>(Json, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<HardwareComponentInfo>> IdentifyComponentsAsync(CancellationToken cancellationToken = default) =>
        // Unreachable API throws HttpRequestException here, matching GetTelemetryAsync /
        // GetRecentEventsAsync (the interface doc states this explicitly).
        await _http.GetFromJsonAsync<IReadOnlyList<HardwareComponentInfo>>(U("/api/hardware/identify"), Json, cancellationToken)
        ?? Array.Empty<HardwareComponentInfo>();

    public async Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default)
    {
        // Contract: a default status when the endpoint is unreachable or unsupported.
        // The previous ContinueWith(t => t.Result ?? …) form rethrew on faulted tasks
        // (the ?? fallback was dead code) and mis-passed cancellation — try/catch
        // honours the contract (review finding, 2026-12-31).
        try
        {
            return await _http.GetFromJsonAsync<ProgrammingStatus>(U("/api/programming/status"), Json, cancellationToken)
                   ?? new ProgrammingStatus(false, 0, null);
        }
        catch (HttpRequestException)
        {
            return new ProgrammingStatus(false, 0, null);
        }
        catch (TaskCanceledException)
        {
            return new ProgrammingStatus(false, 0, null);
        }
    }

    public async Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default)
    {
        using var response = await _http.PostAsJsonAsync(U("/api/programming/start"), new { target }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProgrammingStatus>(Json, cancellationToken)
            ?? new ProgrammingStatus(false, 0, null);
    }
}