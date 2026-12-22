using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Shell;
using ThePinkMile.Enigmatic.Slices.Configuration;
using ThePinkMile.Enigmatic.Slices.Configurations;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using ThePinkMile.Enigmatic.Slices.History;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using ThePinkMile.Enigmatic.Slices.Map;
using ThePinkMile.Enigmatic.Slices.Profiles;
using ThePinkMile.Enigmatic.Slices.Settings;
using ThePinkMile.Enigmatic.Slices.Timeline;
using Xunit;

// xunit.v3 extensibility pattern used by Avalonia.Headless.XUnit 12.x:
// assembly-level framework attribute; the headless app builder is discovered
// from UiTestBootstrap.BuildAvaloniaApp() in the test assembly.
[assembly: AvaloniaTestFramework]

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>In-memory hardware client so shell tests never touch a real port.</summary>
file sealed class StubHardwareClient : IHardwareClient
{
    public bool Detected { get; set; }

    public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Detected);

    public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<HardwareStatus?>(null);

    public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<TelemetryReading>>(Array.Empty<TelemetryReading>());

    public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<SystemStats?>(null);

    public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<string?>(null);

    public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
        Task.FromResult(true);

    public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(new ProgrammingStatus(false, 0, null));

    public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ProgrammingStatus(false, 0, null));
}

public class SmokeUiTests
{
    private static ShellViewModel CreateShell(bool hardwareDetected)
    {
        var client = new StubHardwareClient { Detected = hardwareDetected };
        return new ShellViewModel(
            client,
            new DashboardViewModel(client),
            new HistoryViewModel(),
            new ConfigurationViewModel(client),
            new LiveModelViewModel(),
            new TimelineViewModel(),
            new MapViewModel(),
            new ProfilesViewModel(),
            new ConfigurationsViewModel(),
            new SettingsViewModel());
    }

    [AvaloniaFact]
    public void MainWindow_Opens_With_Title()
    {
        var window = new MainWindow(CreateShell(hardwareDetected: false))
        {
            Width = 1920,
            Height = 1080,
        };
        window.Show();

        Assert.Equal("Enigmatic", window.Title);
        Assert.NotNull(window.Content);

        window.Close();
    }

    [AvaloniaFact]
    public void Shell_Falls_Back_To_NoHardware_Mode_When_Api_Unreachable()
    {
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();

        Assert.False(shell.IsSplashVisible);
        Assert.True(shell.IsNoHardwareMode);
        Assert.False(shell.IsHardwareNavEnabled);
        Assert.Equal(SliceId.Dashboard, shell.ActiveSlice);
        Assert.Equal("No hardware — educational mode", shell.StatusNetwork);
    }

    [AvaloniaFact]
    public void Shell_Refuses_Hardware_Slices_In_NoHardware_Mode()
    {
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();

        // History + Configuration require the physical machine.
        shell.Navigate(SliceId.History);
        shell.Navigate(SliceId.Configuration);
        Assert.Equal(SliceId.Dashboard, shell.ActiveSlice);

        // Live Model runs the pure software model in No-Hardware mode (the owner's
        // exploded-view / signal-path visualisation target), so it stays available.
        shell.Navigate(SliceId.LiveModel);
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);
        Assert.Equal("Live Model", shell.HeaderTitle);

        // Educational slices stay available in No-Hardware mode.
        shell.Navigate(SliceId.Timeline);
        Assert.Equal(SliceId.Timeline, shell.ActiveSlice);
        Assert.Equal("Educational — Timeline", shell.HeaderTitle);
    }

    [AvaloniaFact]
    public void Shell_Navigates_Between_Slices_When_Hardware_Present()
    {
        var shell = CreateShell(hardwareDetected: true);
        shell.InitializeAsync().GetAwaiter().GetResult();

        Assert.False(shell.IsNoHardwareMode);

        shell.Navigate(SliceId.Configuration);
        Assert.Equal(SliceId.Configuration, shell.ActiveSlice);
        Assert.True(shell.HardwareSectionOpen);
        Assert.Equal("Hardware — Configuration", shell.HeaderTitle);

        shell.Navigate(SliceId.Settings);
        Assert.Equal(SliceId.Settings, shell.ActiveSlice);
        Assert.Equal("Settings", shell.HeaderTitle);
    }

    [AvaloniaFact]
    public void Configuration_ApplyToMachine_Builds_Accepted_Definition()
    {
        var vm = new ConfigurationViewModel(new StubHardwareClient { Detected = true });
        vm.ApplyToMachineAsync().GetAwaiter().GetResult();

        // The VM builds a MachineDefinition, serialises it, and the (stub) device accepts it.
        Assert.Contains("accepted", vm.StatusMessage);
    }

    [AvaloniaFact]
    public void LiveModelView_Constructs_Binds_And_Toggles_Exploded()
    {
        // Exercises the M5 SignalPathVisual control: instantiate the slice view, bind it,
        // show it headless, drive a key stroke and the exploded toggle without error.
        var vm = new LiveModelViewModel();
        var view = new LiveModelView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1200, Height = 800 };
        window.Show();

        vm.PressKey('A');
        vm.ToggleExploded();

        Assert.True(vm.IsExploded);
        Assert.NotEmpty(vm.CiphertextLog);
        Assert.Equal(1, vm.CiphertextLog.Length);

        window.Close();
    }

    [AvaloniaFact]
    public void Configurations_Load_Into_Live_Model_And_Navigate()
    {
        // No-Hardware mode: Configurations (educational) and Live Model are both available.
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();

        shell.Navigate(SliceId.Configurations);
        Assert.Equal(SliceId.Configurations, shell.ActiveSlice);

        var configurations = Assert.IsType<ConfigurationsViewModel>(shell.CurrentSlice);
        var config = configurations.Configurations.First(c => c.Definition is not null);
        configurations.Selected = config;

        configurations.LoadSelected();

        // The shell wires LoadAction: the config loads into the Live Model and navigates there.
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);
        var liveModel = Assert.IsType<LiveModelViewModel>(shell.CurrentSlice);
        Assert.Equal(config.Name, liveModel.ConfigurationName);
    }
}