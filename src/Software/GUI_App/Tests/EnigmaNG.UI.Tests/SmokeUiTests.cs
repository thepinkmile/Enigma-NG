using Avalonia.Headless.XUnit;
using Microsoft.Extensions.DependencyInjection;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Models;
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
using ThePinkMile.Enigmatic.Slices.Topics;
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

[Collection(DemoTelemetryCollection.Name)] // toggles DemoTelemetry.Enabled — must not race (round-6 #5)
[Trait("Slice", "Shell")]
[Trait("Batch", "B1")]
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
            new TopicsViewModel(),
            new SettingsViewModel());
    }

    [AvaloniaFact]
    public void App_Di_Container_Resolves_Shell_ViewModel()
    {
        // Regression guard for the startup crash: ShellViewModel needs every slice VM
        // registered in App.BuildServices (TopicsViewModel was once missing, so
        // OnFrameworkInitializationCompleted threw InvalidOperationException for every
        // launch). Resolving through the app's real container catches any future
        // unregistered dependency that direct VM construction in tests would miss.
        using var provider = App.BuildServices();
        var shell = provider.GetRequiredService<ShellViewModel>();

        Assert.NotNull(shell);
        Assert.IsType<DashboardViewModel>(shell.CurrentSlice);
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

        // Configuration requires the physical machine.
        shell.Navigate(SliceId.Configuration);
        Assert.Equal(SliceId.Dashboard, shell.ActiveSlice);

        // History is machine dossiers (educational content), so it stays available in
        // No-Hardware mode too.
        shell.Navigate(SliceId.History);
        Assert.Equal(SliceId.History, shell.ActiveSlice);
        // Dynamic "Hardware — <machine>" header: the active machine configuration defaults
        // to the Enigma I — Wehrmacht catalog entry.
        Assert.Equal("Hardware — Enigma I — Wehrmacht", shell.HeaderTitle);

        // Live Model runs the pure software model in No-Hardware mode (the owner's
        // exploded-view / signal-path visualisation target), so it stays available.
        shell.Navigate(SliceId.LiveModel);
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);
        Assert.Equal("Hardware — Enigma I — Wehrmacht", shell.HeaderTitle);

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
    public void Configurations_Set_Current_Hands_Off_To_Hardware_Configuration()
    {
        // Hardware mode: the handoff target (Hardware — Configuration) is available.
        var shell = CreateShell(hardwareDetected: true);
        shell.InitializeAsync().GetAwaiter().GetResult();

        shell.Navigate(SliceId.Configurations);
        Assert.Equal(SliceId.Configurations, shell.ActiveSlice);

        var configurations = Assert.IsType<ConfigurationsViewModel>(shell.CurrentSlice);
        var m4 = configurations.Configurations.First(c => c.Name.Contains("M4"));
        configurations.Selected = m4;
        Assert.True(configurations.CanSetCurrent);

        configurations.SetCurrentSelected();

        // The shell wires SetCurrentAction: the definition is adopted by the hardware
        // Configuration page and navigation happens there, ready to apply.
        Assert.Equal(SliceId.Configuration, shell.ActiveSlice);
        var hardwareConfig = Assert.IsType<ConfigurationViewModel>(shell.CurrentSlice);
        Assert.True(hardwareConfig.HasCatalogBase);
        Assert.Equal(m4.Name, hardwareConfig.ConfigName);
    }

    [AvaloniaFact]
    public void Hardware_Configuration_Catalog_Load_Prefills_And_Locks_Rotor_Types()
    {
        var vm = new ConfigurationViewModel(new StubHardwareClient { Detected = true });
        var m4 = ConfigurationCatalog.All.Single(d => d.Id == "enigma-m4-naval");

        vm.LoadDefinition(m4);

        Assert.True(vm.HasCatalogBase);
        Assert.Equal(m4.Name, vm.ConfigName);
        Assert.Equal("VIII", vm.FastRotor.WiringId);
        Assert.Equal("UKW-C-thin", vm.SelectedReflector);

        // Rotor types lock while a catalog base is selected (even in Custom mode).
        Assert.False(vm.IsRotorTypeEditable);
        vm.IsCustomMode = true;
        Assert.False(vm.IsRotorTypeEditable);
    }

    [AvaloniaFact]
    public void Configurations_Rotor_Spec_Table_Resolves_Turnovers_From_Variants()
    {
        var vm = new ConfigurationsViewModel();
        var m4 = vm.Configurations.First(c => c.Name.Contains("M4"));
        vm.Selected = m4;

        var rows = vm.SelectedRotorSpecs;

        // Rotor rows resolve turnover letters from the M4 variant; VI and the Greek wheel have no notch.
        var rotorRows = rows.Where(r => r.Component.Contains("Rotor")).ToList();
        Assert.Contains(rotorRows, r => r.Wiring == "VI" && r.Turnover == "—" && r.Notes.Contains("no turnover"));
        Assert.Contains(rotorRows, r => r.Wiring == "VII" && r.Turnover == "Z");
        Assert.Contains(rotorRows, r => r.Wiring == "VIII" && r.Turnover == "Z");
        Assert.Contains(rows, r => r.Component.Contains("Greek") && r.Turnover == "—");
        Assert.Contains(rows, r => r.Component.Contains("UKW") && r.Turnover == "—" && r.Notes.Contains("involution"));
        Assert.Contains(rows, r => r.Component.Contains("Plugboard"));
    }

    [AvaloniaFact]
    public void Configuration_Key_Space_Reflects_Plugboard_And_Selection()
    {
        var vm = new ConfigurationViewModel(new StubHardwareClient { Detected = true });

        var manual = vm.KeySpaceText;
        Assert.StartsWith("≈", manual);

        // Fitting cables multiplies the key space.
        vm.PlugboardPairs.Add("A-B");
        var cabled = vm.KeySpaceText;
        Assert.NotEqual(manual, cabled);

        // A catalog base with more rotors widens the space further.
        vm.LoadDefinition(ConfigurationCatalog.All.Single(d => d.Id == "enigma-m4-naval"));
        Assert.StartsWith("≈", vm.KeySpaceText);
        Assert.NotEqual(cabled, vm.KeySpaceText);
    }

    [AvaloniaFact]
    public void History_Machine_Selector_Regenerates_Spec_Table()
    {
        var vm = new HistoryViewModel();
        Assert.Equal("enigma-d-commercial", vm.Selected!.DefinitionId);
        vm.Selected = vm.Machines.Single(m => m.DefinitionId == "enigma-i-wehrmacht");
        var iRows = vm.RotorSpecs;
        Assert.Contains(iRows, r => r.Name == "Rotor I (fast)" || r.Name.Contains("Rotor I"));
        Assert.Contains(iRows, r => r.Turnover == "Q"); // Rotor I turnover Q

        vm.Selected = vm.Machines.Single(m => m.DefinitionId == "enigma-m4-naval");
        var m4Rows = vm.RotorSpecs;
        Assert.Contains(m4Rows, r => r.Name.Contains("VIII"));
        Assert.Contains(m4Rows, r => r.Name.Contains("Greek") && r.Turnover == "—");
        Assert.DoesNotContain(m4Rows, r => r.Name.Contains("Rotor I (fast)"));
        Assert.True(vm.HasImage);

        vm.Selected = vm.Machines.Single(m => m.DefinitionId == "enigma-zaehlwerk-a28");
        Assert.False(vm.HasImage);
        Assert.NotEmpty(vm.RotorSpecs);
    }

    [AvaloniaFact]
    public void History_References_Come_From_Data_File_With_Public_Sources_Only()
    {
        var vm = new HistoryViewModel();

        // Owner citation policy (audit N-4/W-1): references are data-driven from
        // src\Data\history\references.json — every dossier cites at least one
        // public source and no repo-internal path reaches visitor-facing text.
        Assert.NotEmpty(vm.References);
        Assert.All(vm.Machines, m => Assert.NotEmpty(m.References));
        Assert.All(
            vm.Machines.SelectMany(m => m.References),
            r =>
            {
                Assert.DoesNotContain("src/", r.Citation);
                Assert.DoesNotContain("(content library)", r.Citation);
            });

        // URLs are structured data (tappable hyperlinks), not bare <https://…> strings.
        Assert.Contains(
            vm.Machines.Single(m => m.DefinitionId == "enigma-d-commercial").References,
            r => r.Url == "https://cryptomuseum.com/crypto/enigma/wiring.htm#13");
        Assert.All(
            vm.Machines.SelectMany(m => m.References).Where(r => r.Url is not null),
            r =>
            {
                Assert.StartsWith("https://", r.Url);
                Assert.DoesNotContain("<", r.Url!);
            });
    }

    [AvaloniaFact]
    public void Configuration_SocketGrid_Toggles_Pairs()
    {
        var vm = new ConfigurationViewModel(new StubHardwareClient { Detected = false });

        vm.ToggleSocket("A");
        Assert.Equal("A", vm.PendingSocket);
        vm.ToggleSocket("B");
        Assert.Contains("A-B", vm.PlugboardPairs);
        Assert.Null(vm.PendingSocket);

        // Clicking a cabled socket removes its cable.
        vm.ToggleSocket("A");
        Assert.DoesNotContain("A-B", vm.PlugboardPairs);
        Assert.Empty(vm.PlugboardPairs);

        // Clicking the pending socket again cancels it.
        vm.ToggleSocket("Z");
        Assert.Equal("Z", vm.PendingSocket);
        vm.ToggleSocket("Z");
        Assert.Null(vm.PendingSocket);
    }

    [AvaloniaFact]
    public void Settings_ResetToDefaults_Restores_Documented_Values()
    {
        var previousUrl = HardwareConnectionSettings.Instance.BaseUrl;
        var previousPoll = HardwareConnectionSettings.Instance.PollMs;
        try
        {
            var vm = new SettingsViewModel(HardwareConnectionSettings.Instance);
            vm.ApiBaseUrl = "http://127.0.0.1:9999";
            vm.TelemetryPollMs = 2500;
            vm.ReduceMotion = true;
            DemoTelemetry.Enabled = true;

            vm.ResetToDefaults();

            Assert.Equal("http://127.0.0.1:5219", HardwareConnectionSettings.Instance.BaseUrl);
            Assert.Equal(1000, HardwareConnectionSettings.Instance.PollMs);
            Assert.False(MotionPreference.ReducedMotion);
            Assert.False(DemoTelemetry.Enabled);
        }
        finally
        {
            HardwareConnectionSettings.Instance.BaseUrl = previousUrl;
            HardwareConnectionSettings.Instance.PollMs = previousPoll;
            MotionPreference.ReducedMotion = false;
            DemoTelemetry.Enabled = false;
        }
    }

    [AvaloniaFact]
    public void Profiles_Search_Filters_List_And_Keeps_Selection_Valid()
    {
        var vm = new ProfilesViewModel();
        var all = vm.Profiles.Count;

        vm.SearchText = "turing";
        Assert.NotEmpty(vm.FilteredProfiles);
        Assert.All(vm.FilteredProfiles, p =>
            Assert.True(p.Name.Contains("Turing", StringComparison.OrdinalIgnoreCase) ||
                        p.Role.Contains("turing", StringComparison.OrdinalIgnoreCase)));
        Assert.True(vm.Selected is null || vm.FilteredProfiles.Contains(vm.Selected));

        vm.SearchText = string.Empty;
        Assert.Equal(all, vm.FilteredProfiles.Count);
    }

    [AvaloniaFact]
    public void MachineScene_Constructs_And_Exploded_Flag_Toggles()
    {
        // The Live Model screen now hosts a real TinyFFR scene (HeadlessMode factory); prove it
        // builds from the copied OBJ meshes and that the exploded toggle round-trips.
        using var scene = new ThePinkMile.Enigmatic.Visualization.MachineScene();
        scene.Reset("AAA", "AAA");
        scene.Exploded = true;
        Assert.True(scene.Exploded);
        scene.XRay = true;
        scene.Play(new ThePinkMile.Enigmatic.Visualization.KeyStroke(
            'A', 'B', "AAA", "AAB",
            [new(ThePinkMile.Enigmatic.Visualization.SignalStage.Plugboard, 0, 0)]));
        Assert.True(scene.IsAnimating);
        scene.Exploded = false;
        Assert.False(scene.Exploded);
    }

    [AvaloniaFact]
    public void Map_Theatre_Filter_Narrows_Visible_Locations()
    {
        var vm = new MapViewModel();
        var all = vm.VisibleLocations.Count;
        Assert.Equal(all, vm.Locations.Count);
        Assert.Equal(all, vm.VisibleLocationCount);

        vm.TheatreFilter = "German";
        Assert.True(vm.VisibleLocations.Count < all);
        Assert.All(vm.VisibleLocations, l => Assert.Equal(Theatre.German, l.Theatre));
        // Selection stays valid under the filter (falls back to a visible location).
        Assert.True(vm.Selected is null || vm.VisibleLocations.Contains(vm.Selected));

        vm.TheatreFilter = "All";
        Assert.Equal(all, vm.VisibleLocations.Count);
    }

    [AvaloniaFact]
    public void Demo_Telemetry_Fills_Dashboard_Gauges_In_NoHardware_Mode()
    {
        DemoTelemetry.Enabled = true;
        try
        {
            var vm = new DashboardViewModel(new StubHardwareClient { Detected = false });
            vm.RefreshAsync().GetAwaiter().GetResult();

            Assert.False(vm.HasHardware);
            Assert.Contains("demo", vm.RotorStackPower);
            Assert.Contains("Demo", vm.PowerSourcesText);
            Assert.NotEmpty(vm.CpuHistory);
            Assert.InRange(vm.CpuUsagePercent, 0, 100);
            Assert.InRange(vm.RamUsagePercent, 0, 100);
            Assert.Contains("Demo", vm.EncoderBadge);
            Assert.Contains("demo", vm.CpldState);
            Assert.Contains("messages", vm.EncoderMessages);
            Assert.Contains("ago", vm.LastEncode);
            Assert.NotEmpty(vm.ActivityEntries);
            Assert.Contains(vm.ActivityEntries, e => e.Contains("(demo)"));
        }
        finally
        {
            DemoTelemetry.Enabled = false;
        }
    }

    [AvaloniaFact]
    public void Settings_Proxies_Live_Hardware_Connection_Settings()
    {
        var previousUrl = HardwareConnectionSettings.Instance.BaseUrl;
        var previousPoll = HardwareConnectionSettings.Instance.PollMs;
        try
        {
            var vm = new SettingsViewModel(HardwareConnectionSettings.Instance);
            vm.ApiBaseUrl = "http://127.0.0.1:9999";
            vm.TelemetryPollMs = 2500;
            Assert.Equal("http://127.0.0.1:9999", HardwareConnectionSettings.Instance.BaseUrl);
            Assert.Equal(2500, HardwareConnectionSettings.Instance.PollMs);

            var dash = new DashboardViewModel(new StubHardwareClient { Detected = false }, HardwareConnectionSettings.Instance);
            Assert.Equal(2500, dash.PollMs);
        }
        finally
        {
            HardwareConnectionSettings.Instance.BaseUrl = previousUrl;
            HardwareConnectionSettings.Instance.PollMs = previousPoll;
        }
    }
}
