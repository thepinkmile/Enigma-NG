// Enigma-NG stand-in hardware REST API (scaffold milestone).
//
// This process stands in for the real Raspberry Pi Linux REST API that will
// expose the physical hardware (INA219 telemetry, JTAG/CPLD configuration,
// rotor position feeds) over HTTP. Per the task specification the API is
// device/runtime data ONLY: rotor wiring definitions belong to the rotor
// variant plugins in EnigmaNG.Models, never to this service.
//
// TODO(M2): full endpoint set — /health, /telemetry, /hardware/status,
// /configuration (get/set), /programming, plus a mock mode for automated tests.

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://127.0.0.1:5219");

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    mode = "stand-in",
    service = "EnigmaNG.HardwareApi"
}));

app.Run();

// Exposed for integration tests (WebApplicationFactory / direct in-memory host).
public partial class Program { }