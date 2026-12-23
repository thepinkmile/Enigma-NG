using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Dashboard active-configuration population: the dashboard refresh surfaces the stored
/// machine configuration (as served by GET /api/configuration after an apply) as a
/// human-readable summary, and keeps a sensible default when nothing is stored.
/// </summary>
public class DashboardConfigurationTests
{
    /// <summary>Minimal hardware stub: detected hardware with a canned configuration payload.</summary>
    private sealed class ConfigurationStubHardwareClient : IHardwareClient
    {
        public string? ConfigurationJson { get; set; }

        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareStatus?>(new HardwareStatus(true, ["PoE+"], "stub-0.1", IsSimulated: true));

        public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TelemetryReading>>(Array.Empty<TelemetryReading>());

        public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<SystemStats?>(null);

        public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<EncoderStatus?>(null);

        public Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DeviceEvent>>(Array.Empty<DeviceEvent>());

        public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(ConfigurationJson);

        public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareHealth?>(null);

        public Task<IReadOnlyList<HardwareComponentInfo>> IdentifyComponentsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<HardwareComponentInfo>>(Array.Empty<HardwareComponentInfo>());

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }

    private const string ThreeRotorDefinition = """
    {
      "id": "enigma-i-dashboard-test",
      "name": "Enigma I (dashboard test)",
      "stages": [
        { "kind": "Keyboard" },
        { "kind": "Plugboard", "plugboardPairs": [] },
        { "kind": "Rotor", "rotorWiringId": "III", "ringSetting": 0, "position": 0 },
        { "kind": "Rotor", "rotorWiringId": "II", "ringSetting": 0, "position": 0 },
        { "kind": "Rotor", "rotorWiringId": "I", "ringSetting": 0, "position": 0 },
        { "kind": "Reflector", "reflectorWiringId": "UKW-B" },
        { "kind": "Lampboard" }
      ]
    }
    """;

    [AvaloniaFact]
    public void Refresh_Populates_ActiveConfiguration_From_Stored_Definition()
    {
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = ThreeRotorDefinition };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal("Enigma I (dashboard test) — 3 rotor(s)", viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_Keeps_Default_When_No_Configuration_Is_Stored()
    {
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = null };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal("No active configuration", viewModel.ActiveConfiguration);
    }
}