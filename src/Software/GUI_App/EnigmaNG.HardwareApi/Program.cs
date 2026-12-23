using System.Text.Json;
using ThePinkMile.Enigmatic.HardwareApi.Services;

// Enigma-NG stand-in hardware REST API.
//
// Stands in for the real Raspberry Pi Linux REST API that will expose the physical
// hardware (INA219 telemetry, JTAG/CPLD configuration, rotor position feeds) over HTTP.
// Per the task specification the API carries DEVICE/RUNTIME data ONLY: rotor wiring
// definitions belong to the rotor variant plugins in ThePinkMile.Enigmatic.Models, never to this
// service. The stand-in is fully mockable for automated tests (see
// Tests/ThePinkMile.Enigmatic.Integration.Tests); the real Pi implementation slots in behind
// IHardwareService when the hardware exists.

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls(builder.Configuration["EnigmaNg:Url"] ?? "http://127.0.0.1:5219");
builder.Services.AddSingleton<IHardwareService>(_ =>
    new SimulatedHardwareService(jitterSeed: builder.Configuration.GetValue<int?>("EnigmaNg:JitterSeed") ?? 20261222));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    mode = "stand-in",
    service = "ThePinkMile.Enigmatic.HardwareApi"
}));

app.MapGet("/api/hardware/status", (IHardwareService hw) => Results.Ok(hw.GetStatus()));

app.MapGet("/api/telemetry", (IHardwareService hw) => Results.Ok(hw.GetTelemetry()));

app.MapGet("/api/system", (IHardwareService hw) => Results.Ok(hw.GetSystemStats()));

app.MapGet("/api/encoder", (IHardwareService hw) => Results.Ok(hw.GetEncoderStatus()));

app.MapGet("/api/events", (IHardwareService hw) => Results.Ok(hw.GetRecentEvents()));

app.MapGet("/api/configuration", (IHardwareService hw) =>
{
    var config = hw.GetConfiguration();
    return config is null ? Results.NotFound() : Results.Content(config, "application/json");
});

app.MapPut("/api/configuration", (IHardwareService hw, HttpRequest request) =>
{
    // Read the raw body so the exact document is stored verbatim after validation.
    return Task.Run(async () =>
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync(CancellationToken.None);
        try
        {
            hw.SetConfiguration(body);
            return Results.NoContent();
        }
        catch (JsonException e)
        {
            return Results.BadRequest(new { error = "Invalid machine configuration.", detail = e.Message });
        }
    });
});

// Component identification + health: the stand-in derives the inventory from the active
// simulated profile (?profile=... on apply); the real backend reads board IDs live.
app.MapGet("/api/hardware/identify", (IHardwareService hw) => Results.Ok(hw.IdentifyComponents()));

app.MapGet("/api/hardware/health", (IHardwareService hw) => Results.Ok(hw.GetHealth()));

app.MapPost("/api/configuration/apply", (IHardwareService hw, HttpRequest request, string? profile) =>
{
    // Accepts the same MachineDefinition document as PUT /api/configuration; the optional
    // ?profile= query selects the stand-in's simulated hardware profile (see
    // HardwareSimulationProfiles) so tests can drive missing/incompatible component states.
    return Task.Run(async () =>
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync(CancellationToken.None);
        try
        {
            var stored = hw.ApplyConfiguration(body, profile);
            return Results.Content(stored, "application/json");
        }
        catch (JsonException e)
        {
            return Results.BadRequest(new { error = "Invalid machine configuration.", detail = e.Message });
        }
        catch (ArgumentException e)
        {
            return Results.BadRequest(new { error = "Unknown simulated hardware profile.", detail = e.Message });
        }
    });
});

app.MapGet("/api/programming/status", (IHardwareService hw) => Results.Ok(hw.GetProgrammingStatus()));

app.MapPost("/api/programming/start", (IHardwareService hw, ProgrammingStartRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Target))
    {
        return Results.BadRequest(new { error = "A programming target is required." });
    }

    // Stand-in: reports the operation as unsupported (the real API drives the JTAG chain).
    return Results.Ok(hw.StartProgramming(request.Target));
});

app.Run();

/// <summary>Body of POST /api/programming/start.</summary>
/// <param name="Target">Board/target identifier to program.</param>
public record ProgrammingStartRequest(string? Target);

// Exposed for integration tests (WebApplicationFactory).
public partial class Program { }