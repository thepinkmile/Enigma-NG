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
        Assert.IsType<Flyout>(button.Flyout);

    private static Control FlyoutContent(Flyout flyout) =>
        (Control)flyout.Content;

    private static Button FindFlyoutItem(Flyout flyout, string name) =>
        FindButton(FlyoutContent(flyout), name);

    private static int CountFlyoutItems(Flyout flyout) =>
        FlyoutContent(flyout).GetLogicalDescendants().OfType<Button>().Count();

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

            // The flyouts reuse the existing sub-nav items (rail + educational sections).
            Assert.Equal(2, CountFlyoutItems(hardwareFlyout));    // Configuration + Custom...
            Assert.Equal(6, CountFlyoutItems(educationalFlyout)); // History, Timeline, Map, Profiles, Configurations, Live Model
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
            // Educational flyout → History.
            var educationalButton = FindButton(window, "EducationalRailButton");
            var educationalFlyout = GetRailFlyout(educationalButton);
            Click(educationalButton);
            Assert.True(educationalFlyout.IsOpen);

            Click(FindFlyoutItem(educationalFlyout, "EducationalFlyoutHistory"));
            Assert.Equal(SliceId.History, shell.ActiveSlice);
            Assert.Equal("History", shell.HeaderTitle);
            Assert.False(educationalFlyout.IsOpen);

            // Hardware flyout → Configuration (available because hardware is detected).
            var hardwareButton = FindButton(window, "HardwareRailButton");
            var hardwareFlyout = GetRailFlyout(hardwareButton);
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
}