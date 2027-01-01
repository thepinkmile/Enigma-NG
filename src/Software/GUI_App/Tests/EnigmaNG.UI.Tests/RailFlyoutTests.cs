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
[Trait("Slice", "Chrome")]
[Trait("Batch", "B2")]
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

            // Owner-approved grouping (2026-12-30): Hardware = Configuration, Custom...,
            // Live Model (+ saved-config list); Educational = History, Timeline, Map,
            // Profiles, Configurations, Topics (History re-parented from Hardware). The
            // saved-config items materialise when the flyout is measured, so only the
            // static buttons are counted here.
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutConfiguration"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutCustom"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutLiveModel"));
            Assert.Equal(3, CountFlyoutItems(hardwareFlyout));
            Assert.NotNull(FindFlyoutItem(educationalFlyout, "EducationalFlyoutHistory"));
            Assert.Equal(6, CountFlyoutItems(educationalFlyout)); // History, Timeline, Map, Profiles, Configurations, Topics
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
    public void History_Lives_Under_Educational_LiveModel_Stays_Under_Hardware()
    {
        var (window, _) = ShowShell(hardwareDetected: true);
        try
        {
            var educationalFlyout = GetRailFlyout(FindButton(window, "EducationalRailButton"));
            var hardwareFlyout = GetRailFlyout(FindButton(window, "HardwareRailButton"));

            // Owner feedback (2026-12-30): History re-parented from Hardware to the
            // Educational header; Live Model remains under Hardware.
            Assert.NotNull(FindFlyoutItem(educationalFlyout, "EducationalFlyoutHistory"));
            Assert.NotNull(FindFlyoutItem(hardwareFlyout, "HardwareFlyoutLiveModel"));
            Assert.DoesNotContain(FlyoutContent(hardwareFlyout).GetLogicalDescendants().OfType<Button>(),
                b => b.Name == "HardwareFlyoutHistory");
            Assert.DoesNotContain(FlyoutContent(educationalFlyout).GetLogicalDescendants().OfType<Button>(),
                b => b.Name == "EducationalFlyoutLiveModel");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Section_Headers_With_Subitems_Carry_Persistent_Expand_Chevron()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            // Owner feedback A4 (2026-12-31): the hover-only ▸ was never noticed, so
            // the chevron is a persistent affordance while the rail is expanded.
            // Collapsed, the 72 px rail is icon-only and the chevron stays hidden.
            static TextBlock[] ArrowsOf(Control root) =>
                root.GetLogicalDescendants().OfType<TextBlock>()
                    .Where(t => t.Classes.Contains("expandArrow"))
                    .ToArray();

            foreach (var name in new[] { "HardwareRailButton", "EducationalRailButton" })
            {
                var arrows = ArrowsOf(FindButton(window, name));
                Assert.Single(arrows);
                Assert.Equal("▸", arrows[0].Text);
                Assert.False(arrows[0].IsVisible); // collapsed rail: no chevron
            }

            shell.IsRailExpanded = true;
            foreach (var name in new[] { "HardwareRailButton", "EducationalRailButton" })
            {
                Assert.All(ArrowsOf(FindButton(window, name)), a => Assert.True(a.IsVisible));
            }

            // Items without sub-items (Dashboard/Settings) carry no chevron: exactly
            // the two section headers own an affordance.
            var totalArrows = window.GetLogicalDescendants().OfType<TextBlock>()
                .Count(t => t.Classes.Contains("expandArrow"));
            Assert.Equal(2, totalArrows);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Rail_Flyouts_Let_Hover_Reach_The_Other_Header_So_It_Can_Switch()
    {
        var (window, _) = ShowShell(hardwareDetected: true);
        try
        {
            // Owner feedback A5 (2026-12-31): the light-dismiss overlay swallowed
            // pointer moves while a flyout was open, so hovering the other section
            // header never switched the flyout without a click. Each flyout must keep
            // the OTHER header in its input pass-through path and pass outside clicks
            // through to the window (dismissal stays timer/pointer-rest owned).
            var hardware = FindButton(window, "HardwareRailButton");
            var educational = FindButton(window, "EducationalRailButton");

            var hardwareFlyout = Assert.IsType<Flyout>(hardware.Flyout);
            var educationalFlyout = Assert.IsType<Flyout>(educational.Flyout);

            Assert.Same(educational, hardwareFlyout.OverlayInputPassThroughElement);
            Assert.Same(hardware, educationalFlyout.OverlayInputPassThroughElement);
            Assert.True(hardwareFlyout.OverlayDismissEventPassThrough);
            Assert.True(educationalFlyout.OverlayDismissEventPassThrough);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A3 regression guard (owner feedback 2026-12-31): the f790dfa fix bound the icon
    /// row's HorizontalAlignment to RailContentAlignment, but the Button.railNav style
    /// kept HorizontalContentAlignment=Left, so the ContentPresenter never stretched the
    /// row and the collapsed icons stayed left-justified — the VM-only assertion above
    /// stayed green while the UI was still wrong. This asserts the *arranged* geometry:
    /// collapsed, the icon must centre in the button; expanded, it must left-align.
    /// </summary>
    [AvaloniaFact]
    public void Collapsed_Rail_Icon_Is_Arranged_Centred_Expanded_Left_Aligned()
    {
        var (window, shell) = ShowShell(hardwareDetected: true);
        try
        {
            window.Measure(new Avalonia.Size(1280, 720));
            window.Arrange(new Avalonia.Rect(0, 0, 1280, 720));
            Dispatcher.UIThread.RunJobs();

            var hardwareButton = FindButton(window, "HardwareRailButton");
            var icon = hardwareButton.GetLogicalDescendants().OfType<TextBlock>()
                .First(t => t.FontSize == 18); // the ⚙ glyph row icon

            // Icon bounds mapped into the button's coordinate space by walking the
            // parent chain (this Avalonia build has no TransformToVisual; same pattern
            // as ConfigurationScrollTests.BoundsRelativeTo).
            Avalonia.Rect IconBoundsInButton()
            {
                var rect = icon.Bounds;
                var current = icon.Parent as Avalonia.Controls.Control;
                while (current is not null && !ReferenceEquals(current, hardwareButton))
                {
                    rect = new Avalonia.Rect(rect.Position + current.Bounds.Position, rect.Size);
                    current = current.Parent as Avalonia.Controls.Control;
                }

                return rect;
            }

            // Collapsed: 72 px rail, symmetric 16 px padding — icon centre ≈ button centre.
            Assert.False(shell.IsRailExpanded);
            var collapsedIcon = IconBoundsInButton();
            var collapsedCentre = collapsedIcon.Position.X + collapsedIcon.Width / 2;
            Assert.InRange(collapsedCentre, hardwareButton.Bounds.Width / 2 - 3, hardwareButton.Bounds.Width / 2 + 3);

            // Expanded: 240 px rail — icon left edge sits at the button's left padding.
            shell.IsRailExpanded = true;
            window.Measure(new Avalonia.Size(1280, 720));
            window.Arrange(new Avalonia.Rect(0, 0, 1280, 720));
            Dispatcher.UIThread.RunJobs();

            Assert.InRange(IconBoundsInButton().Position.X, 14, 18); // 16 px padding ± side-bearing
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
            // Educational flyout → History (re-parented under Educational, owner
            // feedback 2026-12-30) and → Timeline.
            var educationalButton = FindButton(window, "EducationalRailButton");
            var educationalFlyout = GetRailFlyout(educationalButton);
            Click(educationalButton);
            Assert.True(educationalFlyout.IsOpen);

            Click(FindFlyoutItem(educationalFlyout, "EducationalFlyoutHistory"));
            Assert.Equal(SliceId.History, shell.ActiveSlice);
            // Dynamic "Hardware — <machine>" header retained (machine dossier screen);
            // default active machine.
            Assert.Equal("Hardware — Enigma I — Wehrmacht", shell.HeaderTitle);
            Assert.False(educationalFlyout.IsOpen);

            Click(educationalButton);
            Assert.True(educationalFlyout.IsOpen);
            Click(FindFlyoutItem(educationalFlyout, "EducationalFlyoutTimeline"));
            Assert.Equal(SliceId.Timeline, shell.ActiveSlice);
            Assert.Equal("Educational — Timeline", shell.HeaderTitle);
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
    public void NoHardware_Mode_Hardware_Section_Still_Reachable_For_LiveModel()
    {
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();

        Assert.True(shell.IsNoHardwareMode);
        Assert.False(shell.IsHardwareNavEnabled);

        // History lives under Educational (owner feedback 2026-12-30) and stays
        // available educational-only.
        shell.Navigate(SliceId.History);
        Assert.Equal(SliceId.History, shell.ActiveSlice);
        Assert.True(shell.EducationalSectionOpen);

        // Live Model lives under Hardware and stays available without hardware, so the
        // Hardware section itself must remain openable in No-Hardware mode.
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
    public void Navigate_Expands_Section_For_Each_Slice_As_An_Accordion()
    {
        var shell = CreateShell(hardwareDetected: true);

        // Owner-approved grouping (2026-12-30): HARDWARE = Configuration, Live Model;
        // EDUCATIONAL = History, Timeline, Map, Profiles, Configurations, Topics.
        // Accordion: opening one section collapses the other (one open at a time).
        shell.Navigate(SliceId.History);
        Assert.True(shell.EducationalSectionOpen);
        Assert.False(shell.HardwareSectionOpen);

        shell.Navigate(SliceId.LiveModel);
        Assert.True(shell.HardwareSectionOpen);
        Assert.False(shell.EducationalSectionOpen);

        shell.Navigate(SliceId.Configuration);
        Assert.True(shell.HardwareSectionOpen);

        shell.Navigate(SliceId.Timeline);
        Assert.True(shell.EducationalSectionOpen);
        Assert.False(shell.HardwareSectionOpen);

        shell.Navigate(SliceId.Map);
        shell.Navigate(SliceId.Profiles);
        shell.Navigate(SliceId.Configurations);
        Assert.True(shell.EducationalSectionOpen);
    }

    [AvaloniaFact]
    public void Opening_One_Section_Collapses_The_Other()
    {
        var shell = CreateShell(hardwareDetected: true);

        shell.HardwareSectionOpen = true;
        shell.EducationalSectionOpen = true;
        Assert.False(shell.HardwareSectionOpen);
        Assert.True(shell.EducationalSectionOpen);

        // Closing a section never disturbs the other.
        shell.EducationalSectionOpen = false;
        Assert.False(shell.EducationalSectionOpen);
        Assert.False(shell.HardwareSectionOpen);

        // Re-opening Hardware collapses Educational again (last one opened wins).
        shell.HardwareSectionOpen = true;
        Assert.True(shell.HardwareSectionOpen);
        shell.EducationalSectionOpen = true;
        Assert.True(shell.EducationalSectionOpen);
        Assert.False(shell.HardwareSectionOpen);
    }

    [AvaloniaFact]
    public void Collapsed_Rail_Icons_Centre_When_Expanded_They_Left_Align()
    {
        var shell = CreateShell(hardwareDetected: true);

        // Owner feedback (2026-12-30): collapsed-rail icons must be centred, not
        // left-justified; expanded rows are left-aligned with their labels.
        Assert.False(shell.IsRailExpanded);
        Assert.Equal(Avalonia.Layout.HorizontalAlignment.Center, shell.RailContentAlignment);

        shell.IsRailExpanded = true;
        Assert.Equal(Avalonia.Layout.HorizontalAlignment.Left, shell.RailContentAlignment);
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

    /// <summary>
    /// N-5 (UX audit 2026-12-30): a resolved deep-link chip must not merely navigate —
    /// the target slice must show the promised profile / machine / event as selected,
    /// so the Topics → Profiles/Configurations/Timeline reading flow never dead-ends on
    /// a slice's default first entry.
    /// </summary>
    [AvaloniaFact]
    public void DeepLink_Chips_Select_The_Promised_Entity_In_The_Target_Slice()
    {
        var shell = CreateShell(hardwareDetected: false);
        shell.InitializeAsync().GetAwaiter().GetResult();
        shell.Navigate(SliceId.Topics);
        var topics = Assert.IsType<TopicsViewModel>(shell.CurrentSlice);

        // Profile chip: the promised profile is selected, not the default first entry.
        topics.ActivateRelatedLink(new TopicLink("Marian Rejewski", "marian-rejewski", "profile"));
        var profiles = Assert.IsType<ProfilesViewModel>(shell.CurrentSlice);
        Assert.Equal(SliceId.Profiles, shell.ActiveSlice);
        Assert.Equal("Marian Rejewski", profiles.Selected?.Name);

        // A search that would hide the target is cleared so the selection is visible.
        profiles.SearchText = "zzz-no-match";
        shell.Navigate(SliceId.Topics);
        topics.ActivateRelatedLink(new TopicLink("Marian Rejewski", "marian-rejewski", "profile"));
        Assert.Equal(string.Empty, profiles.SearchText);
        Assert.Equal("Marian Rejewski", profiles.Selected?.Name);

        // Configuration chip: the promised machine is selected by its catalog id.
        shell.Navigate(SliceId.Topics);
        topics.ActivateRelatedLink(new TopicLink("Enigma I", "enigma-i-wehrmacht", "configuration"));
        var configurations = Assert.IsType<ConfigurationsViewModel>(shell.CurrentSlice);
        Assert.Equal(SliceId.Configurations, shell.ActiveSlice);
        Assert.Equal("enigma-i-wehrmacht", configurations.Selected?.Definition?.Id);

        // Timeline chip: the single event the link resolves to is selected.
        shell.Navigate(SliceId.Topics);
        topics.ActivateRelatedLink(new TopicLink("U-559 capture", "1942-u559-capture", "timeline"));
        var timeline = Assert.IsType<TimelineViewModel>(shell.CurrentSlice);
        Assert.Equal(SliceId.Timeline, shell.ActiveSlice);
        Assert.Equal(1942, timeline.Selected?.Year);
        Assert.Equal("U-559 capture", timeline.Selected?.Title);
    }
}
