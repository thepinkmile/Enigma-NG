using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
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
[Collection(DemoTelemetryCollection.Name)] // toggles DemoTelemetry.Enabled — must not race (round-6 #5)
[Trait("Slice", "Dashboard")]
[Trait("Batch", "B3")]
public class DashboardConfigurationTests
{
    /// <summary>Minimal hardware stub: detected hardware with a canned configuration payload.</summary>
    private sealed class ConfigurationStubHardwareClient : IHardwareClient
    {
        public string? ConfigurationJson { get; set; }

        /// <summary>When true, GetConfigurationAsync throws (unreachable-endpoint simulation).</summary>
        public bool ThrowOnConfiguration { get; set; }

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
            ThrowOnConfiguration
                ? throw new HttpRequestException("connection refused")
                : Task.FromResult(ConfigurationJson);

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

    private const string TwoPairDefinition = """
    {
      "name": "Custom (dashboard test)",
      "stages": [
        { "kind": "Plugboard", "plugboardPairs": [[0, 13], [1, 14]] }
      ]
    }
    """;

    [AvaloniaFact]
    public void Refresh_Populates_ActiveConfiguration_From_Stored_Definition()
    {
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = ThreeRotorDefinition };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        // Name + the key settings the payload carries: rotor base order, reflector,
        // plugboard state (empty pair list => off).
        Assert.Equal(
            "Enigma I (dashboard test) — 3 rotor(s) (III II I) · UKW-B · plugboard off",
            viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_Shows_Plugboard_Pair_Count()
    {
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = TwoPairDefinition };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal("Custom (dashboard test) — plugboard 2", viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_Rotor_Without_String_WiringId_Counts_With_Placeholder_Token()
    {
        // Round-7 L-1: a Rotor stage with a missing/non-string rotorWiringId must not be
        // silently skipped — the rotor total stays honest and the token renders as "?".
        const string degraded = """
        {
          "name": "Degraded (dashboard test)",
          "stages": [
            { "kind": "Rotor", "rotorWiringId": "III", "ringSetting": 0, "position": 0 },
            { "kind": "Rotor" },
            { "kind": "Rotor", "rotorWiringId": 42 }
          ]
        }
        """;
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = degraded };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal("Degraded (dashboard test) — 3 rotor(s) (III ? ?)", viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_Unreachable_Configuration_Shows_Unknown_Until_First_Snapshot()
    {
        // Hardware mode, endpoint unreachable on first refresh: honest unknown placeholder
        // (consistent with the health-unknown chip), not the stored/default label.
        var client = new ConfigurationStubHardwareClient { ThrowOnConfiguration = true };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("○ Configuration unknown — endpoint unavailable", viewModel.ActiveConfiguration);

        // Once a snapshot has landed, a later failure keeps the last-known value.
        client.ThrowOnConfiguration = false;
        client.ConfigurationJson = ThreeRotorDefinition;
        viewModel.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal(
            "Enigma I (dashboard test) — 3 rotor(s) (III II I) · UKW-B · plugboard off",
            viewModel.ActiveConfiguration);

        client.ThrowOnConfiguration = true;
        viewModel.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal(
            "Enigma I (dashboard test) — 3 rotor(s) (III II I) · UKW-B · plugboard off",
            viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_No_Hardware_Educational_Mode_Shows_Configuration_Unknown()
    {
        // Educational mode (no hardware, demo telemetry off): the config strip shows the
        // honest no-hardware unknown, mirroring the health chip.
        var viewModel = new DashboardViewModel(new NoHardwareStubClient());

        // Round-7 L-2: save/restore the flag so the test stays order-independent
        // within the DemoTelemetryCollection regardless of prior test state.
        var originalDemoEnabled = DemoTelemetry.Enabled;
        DemoTelemetry.Enabled = false;
        try
        {
            viewModel.RefreshAsync().GetAwaiter().GetResult();
            Assert.Equal("○ Configuration unknown — no hardware", viewModel.ActiveConfiguration);
        }
        finally
        {
            DemoTelemetry.Enabled = originalDemoEnabled;
        }
    }

    [AvaloniaFact]
    public void Refresh_Keeps_Default_When_No_Configuration_Is_Stored()
    {
        var client = new ConfigurationStubHardwareClient { ConfigurationJson = null };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.Equal("No active configuration", viewModel.ActiveConfiguration);
    }

    [AvaloniaFact]
    public void Refresh_Demo_Telemetry_Labels_ActiveConfiguration_As_Demo()
    {
        // No-hardware client: demo synthesis kicks in and shows a representative demo
        // profile (nothing is actually applied), labelled as demo like the other
        // synthetic readouts.
        var client = new NoHardwareStubClient();
        var viewModel = new DashboardViewModel(client);

        DemoTelemetry.Enabled = true;
        try
        {
            viewModel.RefreshAsync().GetAwaiter().GetResult();
            Assert.Contains("Enigma I — Wehrmacht", viewModel.ActiveConfiguration);
            Assert.Contains("(demo)", viewModel.ActiveConfiguration);
        }
        finally
        {
            DemoTelemetry.Enabled = false;
        }
    }

    [AvaloniaFact]
    public void DashboardView_Renders_ActiveConfiguration_Strip()
    {
        // The dashboard body carries an "ACTIVE CONFIGURATION" strip bound to the VM.
        var viewModel = new DashboardViewModel(new ConfigurationStubHardwareClient
        {
            ConfigurationJson = ThreeRotorDefinition,
        });
        viewModel.RefreshAsync().GetAwaiter().GetResult();

        var view = new ThePinkMile.Enigmatic.Slices.Dashboard.DashboardView
        {
            DataContext = viewModel,
        };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var labels = view.GetLogicalDescendants()
            .OfType<Avalonia.Controls.TextBlock>()
            .Where(t => t.Text == "ACTIVE CONFIGURATION")
            .ToList();
        Assert.Single(labels);

        var valueBlock = view.GetLogicalDescendants()
            .OfType<Avalonia.Controls.TextBlock>()
            .SingleOrDefault(t => t.Text == viewModel.ActiveConfiguration);
        Assert.NotNull(valueBlock);

        window.Close();
    }

    /// <summary>Stub that reports no hardware so the demo-telemetry path runs.</summary>
    private sealed class NoHardwareStubClient : IHardwareClient
    {
        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareStatus?>(new HardwareStatus(false, [], null!, IsSimulated: false));

        public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TelemetryReading>>(Array.Empty<TelemetryReading>());

        public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<SystemStats?>(null);

        public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<EncoderStatus?>(null);

        public Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DeviceEvent>>(Array.Empty<DeviceEvent>());

        public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<string?>(null);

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
}
