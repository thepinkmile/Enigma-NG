using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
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
using ThePinkMile.Enigmatic.Slices.Topics;
using ThePinkMile.Enigmatic.Content;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>In-memory hardware client so rail-flyout tests never touch a real port.</summary>
file sealed class FlyoutStubHardwareClient : IHardwareClient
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

/// <summary>
/// Collapsed-rail sub-menu flyouts: when the rail is collapsed, the Hardware and
/// Educational section headers carry flyouts listing their sub-items; clicking a
/// sub-item navigates and closes the flyout. Expanded-rail behaviour is unchanged
/// (the section headers toggle the inline sub-nav and no flyout opens).
/// </summary>
public class RailFlyoutTests
{
    private static ShellViewModel CreateShell(bool hardwareDetected)
    {
        var client = new FlyoutStubHardwareClient { Detected = hardwareDetected };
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

    private static (MainWindow Window, ShellViewModel Shell) ShowShell(bool hardwareDetected)
    {
        var shell = CreateShell(hardwareDetected);
        shell.InitializeAsync().GetAwaiter().GetResult();
        var window = new MainWindow(shell) { Width = 1280, Height = 720 };
        window.Show();
        // Let the window's own (idempotent) initialise continuation finish so no
        // pending navigation can race the assertions.
        Dispatcher.UIThread.RunJobs();
        return (window, shell);
    }

    private static Button FindButton(ILogical root, string name) =>
        root.GetLogicalDescendants().OfType<Button>().Single(b => b.Name == name);

    private static Flyout GetRailFlyout(Button button) =>
        Assert.IsType<Flyout>(button.Flyout!);

    private static Control FlyoutContent(Flyout flyout) =>
        (Control)flyout.Content!;

    private static Button FindFlyoutItem(Flyout flyout, string name) =>
        FindButton(FlyoutContent(flyout), name);

    private static int CountFlyoutItems(Flyout flyout) =>
        FlyoutContent(flyout).GetLogicalDescendants().OfType<Button>().Count();

    private static ItemsControl FindNamedItemsControl(ILogical root, string name) =>
        root.GetLogicalDescendants().OfType<ItemsControl>().Single(ic => ic.Name == name);

    /// <summary>
    /// Raises a button click. The headless platform has no IPopupImpl, so showing a
    /// flyout popup throws (wrapped in a TargetInvocationException from the XAML
    /// handler invocation) while its logical state (IsOpen) still transitions; swallow
    /// only that environment limitation so the shell's open/close logic stays testable.
    /// On a real desktop ShowAt/Hide do not throw.
    /// </summary>
    private static void Click(Button button)
    {
        try
        {
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }
        catch (Exception ex) when (IsHeadlessPopupLimitation(ex))
        {
            // Headless popup-render limitation; IsOpen state already updated.
        }
    }

    private static bool IsHeadlessPopupLimitation(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e.Message.Contains("IPopupImpl"))
            {
                return true;
            }
        }

        return false;
    }

    [AvaloniaFact]
    public void Collapsed_Rail_Section_Headers_Carry_Submenu_Flyouts()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            Assert.False(shell.IsRailExpanded);

            var hardwareFlyout = GetRailFlyout(FindButton(window, "HardwareRailButton"));
            var educationalFlyout = GetRailFlyout(FindButton(window, "EducationalRailButton"));

            // Wireframe 00-app-navigation-flow grouping: Hardware = History, Configuration,
            // Custom..., Live Model (+ saved-config list); Educational = Timeline, Map,
            // Profiles, Configurations. The saved-config items materialise when the flyout
            // is measured, so only the static buttons are counted here.
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutHistory"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutConfiguration"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutCustom"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutLiveModel"));
            Assert.Equal(4, CountFlyoutItems(hardwareFlyout));
            Assert.Equal(5, CountFlyoutItems(educationalFlyout)); // Timeline, Map, Profiles, Configurations, Topics
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Hardware_Flyout_And_Rail_Carry_Saved_Configurations_List()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            Assert.NotEmpty(shell.SavedConfigurations);

            var hardwareFlyout = GetRailFlyout(FindButton(window, "HardwareRailButton"));
            var flyoutList = FindNamedItemsControl(FlyoutContent(hardwareFlyout), "HardwareFlyoutSavedConfigs");
            var railList = FindNamedItemsControl(window, "HardwareRailSavedConfigs");

            // Both lists mirror the configurations data source the Configurations view uses.
            Assert.Equal(shell.SavedConfigurations.Count, flyoutList.Items.Count);
            Assert.Equal(shell.SavedConfigurations.Count, railList.Items.Count);
            Assert.Same(shell.SavedConfigurations, flyoutList.ItemsSource);
            Assert.Same(shell.SavedConfigurations, railList.ItemsSource);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Educational_Flyout_No_Longer_Lists_History_Or_LiveModel()
    {
        var (window, _) = ShowShell(hardwareDetected: true);
        try
        {
            var educationalFlyout = GetRailFlyout(FindButton(window, "EducationalRailButton"));
            var hardwareFlyout = GetRailFlyout(FindButton(window, "HardwareRailButton"));

            // History and Live Model moved under Hardware (wireframe tab row:
            // History | Configuration | Live Model).
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutHistory"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutLiveModel"));
            Assert.DoesNotContain(FlyoutContent(educationalFlyout).GetLogicalDescendants().OfType<Button>(),
                b => b.Name is "EducationalFlyoutHistory" or "EducationalFlyoutLiveModel");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Collapsed_Rail_Click_On_Section_Header_Opens_Flyout()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            var hardwareButton = FindButton(window, "HardwareRailButton");
            var flyout = GetRailFlyout(hardwareButton);

            Assert.False(flyout.IsOpen);
            Click(hardwareButton);
            Assert.True(flyout.IsOpen);

            // While collapsed the click opens the flyout rather than toggling the
            // hidden inline sub-nav.
            Assert.False(shell.HardwareSectionOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Expanded_Rail_Click_Still_Toggles_Inline_Subnav_No_Flyout()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            shell.IsRailExpanded = true;
            var educationalButton = FindButton(window, "EducationalRailButton");

            // Collapsed-rail flyouts are detached while the rail is expanded.
            Assert.Null(educationalButton.Flyout);

            Click(educationalButton);
            Assert.True(shell.EducationalSectionOpen);

            Click(educationalButton);
            Assert.False(shell.EducationalSectionOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Flyout_Subitem_Click_Navigates_And_Closes_Flyout()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            // Educational flyout → Timeline (History moved under Hardware).
            var educationalButton = FindButton(window, "EducationalRailButton");
            var educationalFlyout = GetRailFlyout(educationalButton);
            Click(educationalButton);
            Assert.True(educationalFlyout.IsOpen);

            Click(FindFlyoutItem(educationalFlyout, "EducationalFlyoutTimeline"));
            Assert.Equal(SliceId.Timeline, shell.ActiveSlice);
            Assert.Equal("Educational — Timeline", shell.HeaderTitle);
            Assert.False(educationalFlyout.IsOpen);

            // Hardware flyout → History (now grouped under Hardware per the wireframe).
            var hardwareButton = FindButton(window, "HardwareRailButton");
            var hardwareFlyout = GetRailFlyout(hardwareButton);
            Click(hardwareButton);
            Assert.True(hardwareFlyout.IsOpen);

            Click(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutHistory"));
            Assert.Equal(SliceId.History, shell.ActiveSlice);
            // Dynamic "Hardware — <machine>" header (wireframe 02); default active machine.
            Assert.Equal("Hardware — Enigma I — Wehrmacht", shell.HeaderTitle);
            Assert.False(hardwareFlyout.IsOpen);

            // Hardware flyout → Configuration (available because hardware is detected).
            Click(hardwareButton);
            Assert.True(hardwareFlyout.IsOpen);
            Click(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutConfiguration"));
            Assert.Equal(SliceId.Configuration, shell.ActiveSlice);
            Assert.False(hardwareFlyout.IsOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Saved_Configuration_Opens_Hardware_Configuration_With_That_Config_Selected()
    {
        var shell = CreateShell(hardwareDetected: true);
        shell.InitializeAsync().GetAwaiter().GetResult();

        // A library-wired machine (e.g. the M4) hands its definition to the hardware
        // Configuration page — same flow as the Configurations slice handoff.
        var loadable = shell.SavedConfigurations.Single(s => s.CanOpen && s.Config.Name.Contains("M4"));
        shell.OpenSavedConfiguration(loadable);

        Assert.Equal(SliceId.Configuration, shell.ActiveSlice);
        Assert.True(shell.HardwareSectionOpen);
        var hardwareConfig = Assert.IsType<ConfigurationViewModel>(shell.CurrentSlice);
        Assert.True(hardwareConfig.HasCatalogBase);
        Assert.Equal(loadable.Config.Name, hardwareConfig.ConfigName);
    }

    [AvaloniaFact]
    public void Descriptive_Saved_Configuration_Is_Listed_But_Not_Openable()
    {
        var shell = CreateShell(hardwareDetected: true);
        shell.InitializeAsync().GetAwaiter().GetResult();

        // TypeX/SIGABA/NEMA stay listed in the rail (the wireframe lists them) but have no
        // content-library wiring yet, so opening them is a no-op.
        var descriptive = shell.SavedConfigurations.Single(s => s.Config.Name.StartsWith("TypeX"));
        Assert.False(descriptive.CanOpen);

        shell.Navigate(SliceId.Dashboard);
        shell.OpenSavedConfiguration(descriptive);
        Assert.Equal(SliceId.Dashboard, shell.ActiveSlice);
    }

    [AvaloniaFact]
    public void NoHardware_Mode_Hardware_Section_Still_Reachable_For_History_And_LiveModel()
    {
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();

        Assert.True(shell.IsNoHardwareMode);
        Assert.False(shell.IsHardwareNavEnabled);

        // History and Live Model live under Hardware but stay available educational-only.
        shell.Navigate(SliceId.History);
        Assert.Equal(SliceId.History, shell.ActiveSlice);
        Assert.True(shell.HardwareSectionOpen);

        shell.Navigate(SliceId.LiveModel);
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);
        Assert.True(shell.HardwareSectionOpen);

        // Configuration still requires the machine; saved configs cannot open either.
        shell.Navigate(SliceId.Configuration);
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);

        var loadable = shell.SavedConfigurations.First(s => s.CanOpen);
        shell.OpenSavedConfiguration(loadable);
        Assert.Equal(SliceId.LiveModel, shell.ActiveSlice);
    }

    [AvaloniaFact]
    public void Navigate_Expands_Wireframe_Section_For_Each_Slice()
    {
        var shell = CreateShell(hardwareDetected: true);

        // Wireframe 00-app-navigation-flow: HARDWARE = History, Configuration, Live Model;
        // EDUCATIONAL = Timeline, Map, Profiles, Configurations. (Sections are independent
        // toggles: visiting a Hardware slice does not close Educational, and vice versa.)
        shell.Navigate(SliceId.History);
        Assert.True(shell.HardwareSectionOpen);
        Assert.False(shell.EducationalSectionOpen);

        shell.Navigate(SliceId.LiveModel);
        Assert.True(shell.HardwareSectionOpen);

        shell.Navigate(SliceId.Timeline);
        Assert.True(shell.EducationalSectionOpen);

        shell.Navigate(SliceId.Map);
        shell.Navigate(SliceId.Profiles);
        shell.Navigate(SliceId.Configurations);
        Assert.True(shell.EducationalSectionOpen);
    }

    [AvaloniaFact]
    public void History_And_LiveModel_Headers_Track_Active_Machine_With_Fallback()
    {
        var shell = CreateShell(hardwareDetected: true);

        // Default active machine (ConfigurationViewModel.ConfigName).
        shell.Navigate(SliceId.History);
        Assert.Equal("Hardware — Enigma I — Wehrmacht", shell.HeaderTitle);

        // Switch the active machine on the Hardware Configuration page, then revisit: the
        // header follows the active machine (wireframe 02: "Hardware — <machine>").
        shell.Navigate(SliceId.Configuration);
        var config = Assert.IsType<ConfigurationViewModel>(shell.CurrentSlice);
        var m4 = config.CatalogOptions.First(o => o.Definition is not null && o.Definition.Name.Contains("M4"));
        config.LoadDefinition(m4.Definition!);

        shell.Navigate(SliceId.History);
        Assert.Equal($"Hardware — {m4.Definition!.Name}", shell.HeaderTitle);

        // Live update while on the screen: loading another definition refreshes the header
        // without navigation.
        var other = config.CatalogOptions.First(o => o.Definition is not null && o.Definition.Name != m4.Definition!.Name);
        config.LoadDefinition(other.Definition!);
        Assert.Equal($"Hardware — {other.Definition!.Name}", shell.HeaderTitle);

        // No machine configured: the static screen prefix is the fallback.
        config.ConfigName = string.Empty;
        Assert.Equal("Hardware — History", shell.HeaderTitle);
        shell.Navigate(SliceId.LiveModel);
        Assert.Equal("Hardware — Live Model", shell.HeaderTitle);
    }

    [AvaloniaFact]
    public void Topics_Is_Wired_Under_Educational_And_Routes_Deep_Links()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            var educationalButton = FindButton(window, "EducationalRailButton");
            var educationalFlyout = GetRailFlyout(educationalButton);
            Click(educationalButton);
            Assert.True(educationalFlyout.IsOpen);

            Click(FindFlyoutItem(educationalFlyout, "EducationalFlyoutTopics"));
            Assert.Equal(SliceId.Topics, shell.ActiveSlice);
            Assert.True(shell.EducationalSectionOpen);
            Assert.Equal("Educational — Topics", shell.HeaderTitle);
            Assert.False(educationalFlyout.IsOpen);

            var topics = Assert.IsType<TopicsViewModel>(shell.CurrentSlice);

            // Deep-link chips route to the slice the reference resolves to.
            topics.ActivateRelatedLink(new TopicLink("Marian Rejewski", "marian-rejewski", "profile"));
            Assert.Equal(SliceId.Profiles, shell.ActiveSlice);

            shell.Navigate(SliceId.Topics);
            topics.ActivateRelatedLink(new TopicLink("Enigma I", "enigma-i-wehrmacht", "configuration"));
            Assert.Equal(SliceId.Configurations, shell.ActiveSlice);

            shell.Navigate(SliceId.Topics);
            topics.ActivateRelatedLink(new TopicLink("Battle of the Atlantic", "1942-atlantic", "timeline"));
            Assert.Equal(SliceId.Timeline, shell.ActiveSlice);

            // topic→topic links stay on the slice and select the referenced study.
            shell.Navigate(SliceId.Topics);
            Assert.NotEmpty(topics.Topics);
            var target = topics.Topics.First(t => !string.Equals(t.Id, topics.Selected?.Id, StringComparison.OrdinalIgnoreCase));
            topics.ActivateRelatedLink(new TopicLink(target.Title, target.Id, "topic"));
            Assert.Equal(SliceId.Topics, shell.ActiveSlice);
            Assert.Equal(target.Id, topics.Selected?.Id);
        }
        finally
        {
            window.Close();
        }
    }
}