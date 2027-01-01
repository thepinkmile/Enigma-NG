using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Dashboard hardware health / fault surface (GET /api/hardware/health, Avery round-1
/// finding #7): status chip states (healthy / degraded / unknown), fault list rendering,
/// graceful degradation when the endpoint is unavailable, and the demo-mode fault-preview
/// cycle over the stand-in's simulated failure profiles.
/// </summary>
[Collection(DemoTelemetryCollection.Name)] // toggles DemoTelemetry.Enabled — must not race (round-6 #5)
[Trait("Slice", "Dashboard")]
[Trait("Batch", "B3")]
public sealed class DashboardHealthTests
{
    /// <summary>Hardware-present stub with a configurable health snapshot.</summary>
    private class HealthStubHardwareClient : IHardwareClient
    {
        public HardwareHealth? Health { get; set; }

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
            Task.FromResult<string?>(null);

        public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public virtual Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Health);

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }

    /// <summary>Hardware-present client (probe true) whose health endpoint throws
    /// NotSupportedException — exercises the refresh swallow path (round-6 #4).</summary>
    private sealed class ThrowingHealthClient : HealthStubHardwareClient
    {
        public override Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    /// <summary>No-hardware stub (demo/educational modes).</summary>
    private sealed class NoHardwareHealthStubClient : IHardwareClient
    {
        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareStatus?>(null);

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

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }

    private static HardwareHealth HealthOf(bool isHealthy, params HardwareFault[] faults) =>
        new(Array.Empty<HardwareComponentInfo>(), faults, isHealthy,
            isHealthy ? HardwareSimulationProfiles.FullyCompatible : HardwareSimulationProfiles.MissingRotorStack,
            DateTime.UtcNow);

    private static HardwareFault MissingRotorFault =>
        new("rotor-mini-stack", "COMPONENT_MISSING", "error",
            "Configuration 'Enigma I — Wehrmacht' requires 3 rotor(s) but no rotor mini-stack was identified.");

    [AvaloniaFact]
    public void Refresh_Healthy_Snapshot_Sets_Healthy_Chip_And_Clears_Faults()
    {
        var client = new HealthStubHardwareClient { Health = HealthOf(isHealthy: true) };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.False(viewModel.IsHardwareDegraded);
        Assert.False(viewModel.HasHardwareFaults);
        Assert.Empty(viewModel.HardwareFaults);
        Assert.StartsWith("● HEALTHY", viewModel.HardwareHealthChip);
        Assert.Contains(HardwareSimulationProfiles.FullyCompatible, viewModel.HardwareHealthChip);
    }

    [AvaloniaFact]
    public void Refresh_Degraded_Snapshot_Exposes_Faults_And_Chip_Count()
    {
        var client = new HealthStubHardwareClient
        {
            Health = HealthOf(isHealthy: false, MissingRotorFault),
        };
        var viewModel = new DashboardViewModel(client);

        viewModel.RefreshAsync().GetAwaiter().GetResult();

        Assert.True(viewModel.IsHardwareDegraded);
        Assert.True(viewModel.HasHardwareFaults);
        Assert.Single(viewModel.HardwareFaults);
        Assert.Equal("rotor-mini-stack", viewModel.HardwareFaults[0].ComponentId);
        Assert.Contains("DEGRADED", viewModel.HardwareHealthChip);
        Assert.Contains("1 fault(s)", viewModel.HardwareHealthChip);
    }

    [AvaloniaFact]
    public void Refresh_Unavailable_Health_Keeps_Placeholder_Chip()
    {
        // Endpoint answers but with no snapshot (unreachable backend): hardware mode must
        // show the endpoint-unavailable placeholder, not the educational-mode label (round-6 #3).
        var nullClient = new HealthStubHardwareClient { Health = null };
        var viewModel = new DashboardViewModel(nullClient);
        viewModel.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("○ Health unknown — endpoint unavailable", viewModel.HardwareHealthChip);

        // Hardware-present clients without the endpoint throw NotSupportedException
        // (IHardwareClient default): probe is true, so the refresh reaches the health
        // try/catch and must swallow the throw, showing the same honest placeholder
        // rather than faulting (round-6 #4 — this is the path the old probe-false stub
        // never exercised).
        var throwingClient = new ThrowingHealthClient();
        var hardwareNoEndpoint = new DashboardViewModel(throwingClient);
        hardwareNoEndpoint.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("○ Health unknown — endpoint unavailable", hardwareNoEndpoint.HardwareHealthChip);

        // No hardware at all: the honest no-hardware chip.
        var minimalClient = new NoHardwareHealthStubClient();
        var educational = new DashboardViewModel(minimalClient);
        educational.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("○ Health unknown — no hardware", educational.HardwareHealthChip);
    }

    [AvaloniaFact]
    public void DashboardView_Renders_Health_Chip_And_Fault_List()
    {
        var client = new HealthStubHardwareClient
        {
            Health = HealthOf(isHealthy: false, MissingRotorFault),
        };
        var viewModel = new DashboardViewModel(client);
        viewModel.RefreshAsync().GetAwaiter().GetResult();

        var view = new DashboardView { DataContext = viewModel };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        try
        {
            var labels = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.TextBlock>()
                .Where(t => t.Text == "HARDWARE HEALTH")
                .ToList();
            Assert.Single(labels);

            // The status chip renders the degraded state with the fault count.
            var texts = view.GetLogicalDescendants().OfType<Avalonia.Controls.TextBlock>()
                .Select(t => t.Text)
                .ToList();
            Assert.Contains(texts, t => t is not null && t.Contains("DEGRADED") && t.Contains("1 fault(s)"));

            // The fault list is bound to the snapshot and carries the fault row
            // (component / severity / message render from the HardwareFault template).
            var faultList = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.ItemsControl>()
                .Single(ic => ReferenceEquals(ic.ItemsSource, viewModel.HardwareFaults));
            Assert.Single(faultList.Items);
            var fault = Assert.IsType<HardwareFault>(faultList.Items[0]);
            Assert.Equal("rotor-mini-stack", fault.ComponentId);
            Assert.Equal("error", fault.Severity);
            Assert.Contains("no rotor mini-stack was identified", fault.Message);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Demo_Mode_Shows_Healthy_State_And_Fault_Preview_Cycle()
    {
        var viewModel = new DashboardViewModel(new NoHardwareHealthStubClient());

        DemoTelemetry.Enabled = true;
        try
        {
            viewModel.RefreshAsync().GetAwaiter().GetResult();
            Assert.True(viewModel.IsDemoHealthPreviewAvailable);
            Assert.False(viewModel.IsHardwareDegraded);
            Assert.Contains("HEALTHY", viewModel.HardwareHealthChip);
            Assert.Contains("(synthetic)", viewModel.HardwareHealthChip);

            // Cycle: healthy → missing-rotor-stack preview → … → back to healthy.
            viewModel.CycleDemoHealthPreview();
            Assert.True(viewModel.IsHardwareDegraded);
            Assert.Single(viewModel.HardwareFaults);
            Assert.Contains("missing-rotor-stack", viewModel.HardwareHealthChip);

            // The remaining profiles advance the cycle back to healthy (4 profiles + healthy).
            for (var i = 0; i < 4; i++)
            {
                viewModel.CycleDemoHealthPreview();
            }

            Assert.False(viewModel.IsHardwareDegraded);
            Assert.False(viewModel.HasHardwareFaults);
            Assert.Contains("HEALTHY", viewModel.HardwareHealthChip);
        }
        finally
        {
            DemoTelemetry.Enabled = false;
        }
    }
}
