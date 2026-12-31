using System.Reflection;
using System.Text.Json;
using Avalonia.Layout;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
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

namespace ThePinkMile.Enigmatic.Shell;

/// <summary>Top-level navigation areas of the app (one per screen / vertical slice).</summary>
public enum SliceId
{
    Dashboard,
    History,
    Configuration,
    LiveModel,
    Timeline,
    Map,
    Profiles,
    Configurations,
    Topics,
    Settings,
}

/// <summary>
/// One saved configuration listed inline in the expanded Hardware rail (wireframe
/// 00-app-shell: "Nav rail shows saved configs"), sourced from the educational
/// Configurations slice's configuration catalog. <see cref="CanOpen"/> is false for
/// machines whose wiring is not in the content library yet — they stay listed (the
/// wireframe lists them) but cannot be handed to the hardware Configuration page.
/// </summary>
public sealed record SavedConfigurationItem(MachineConfiguration Config)
{
    public string Label => Config.Name;

    public bool CanOpen => Config.Definition is not null;

    public string ToolTip => CanOpen
        ? $"Open {Config.Name} in Hardware Configuration"
        : $"{Config.Name} — wiring pending in the content library";
}

/// <summary>
/// Shell state: collapsible nav rail, splash → hardware-detection → dashboard flow,
/// No-Hardware (educational-only) mode, header and status-bar content. Screens are
/// stand-alone vertical slices under Slices/&lt;Name&gt;/; the shell only routes to them.
/// Per wireframe 00-app-navigation-flow, Hardware carries Configuration and Live Model
/// (plus the saved-config list); Educational carries History (re-parented from Hardware
/// per owner feedback, 2026-12-30), Timeline, Map, Profiles and Configurations.
/// </summary>
public sealed partial class ShellViewModel : ObservableObject
{
    private readonly IHardwareClient _hardware;
    private readonly ConfigurationViewModel _configuration;
    private readonly Dictionary<SliceId, object> _slices;
    private readonly DispatcherTimer _clockTimer;

    [ObservableProperty] private bool _isRailExpanded;
    [ObservableProperty] private bool _isSplashVisible = true;
    [ObservableProperty] private bool _isNoHardwareMode;
    [ObservableProperty] private SliceId _activeSlice = SliceId.Dashboard;

    /// <summary>
    /// Optional startup deep-link (`--slice <id>`); honoured by <see cref="InitializeAsync"/>
    /// so hardware detection does not clobber the requested screen.
    /// </summary>
    public SliceId? StartupSlice { get; set; }
    [ObservableProperty] private object? _currentSlice;
    [ObservableProperty] private string _headerTitle = "Dashboard";
    [ObservableProperty] private string _headerTagline = "System power, telemetry and hardware status";
    [ObservableProperty] private string _statusClock = "";
    [ObservableProperty] private string _statusNetwork = "Offline";
    [ObservableProperty] private string _activeConfiguration = "—";
    [ObservableProperty] private string _programmingLabel = "Ready";
    [ObservableProperty] private double _programmingProgress;

    private int _statusTick;
    [ObservableProperty] private bool _hardwareSectionOpen;
    [ObservableProperty] private bool _educationalSectionOpen;

    /// <summary>True while the Content API is serving content (optimistic until the
    /// first read probes it). Flips to false when the API becomes unreachable.</summary>
    [ObservableProperty] private bool _isContentAvailable = true;

    /// <summary>The Educational section carries the Content API's content; with the API
    /// unavailable there is nothing to view there, so the section is disabled
    /// (owner decision 2026-12-31 — no fallback chain; ADR_CONTENT_API.md §7).</summary>
    public bool IsEducationalNavEnabled => IsContentAvailable;

    /// <summary>Rail width: 72 px collapsed, 240 px expanded (wireframe 00-app-shell).</summary>
    public double RailWidth => IsRailExpanded ? 240 : 72;

    /// <summary>Content alignment for the rail buttons: icons centre in the collapsed
    /// 72 px rail (owner feedback: left-justified collapsed icons "look wrong"); the
    /// icon + label row left-aligns when the rail is expanded.</summary>
    public HorizontalAlignment RailContentAlignment =>
        IsRailExpanded ? HorizontalAlignment.Left : HorizontalAlignment.Center;

    /// <summary>Hardware nav items that require the physical machine (Configuration and the
    /// saved-config list) are locked in No-Hardware mode (educational-only).</summary>
    public bool IsHardwareNavEnabled => !IsNoHardwareMode;

    /// <summary>Configuration and Live Model live under Hardware (wireframe
    /// 00-app-navigation-flow; History moved to Educational per owner feedback), and
    /// Live Model stays available in No-Hardware mode — so the section itself must remain
    /// openable without hardware; only the Configuration items gate on
    /// <see cref="IsHardwareNavEnabled"/>.</summary>
    public bool HardwareSubNavVisible => IsRailExpanded && HardwareSectionOpen;

    public bool EducationalSubNavVisible => IsRailExpanded && EducationalSectionOpen;

    public string VersionText { get; } = FormatVersion();

    /// <summary>Saved configurations shown inline in the expanded Hardware rail, sourced
    /// from the same configuration catalog the educational Configurations slice uses.</summary>
    public IReadOnlyList<SavedConfigurationItem> SavedConfigurations { get; }

    partial void OnIsRailExpandedChanged(bool value)
    {
        OnPropertyChanged(nameof(RailWidth));
        OnPropertyChanged(nameof(RailContentAlignment));
        OnPropertyChanged(nameof(HardwareSubNavVisible));
        OnPropertyChanged(nameof(EducationalSubNavVisible));
    }

    // Accordion: opening one section collapses the other (owner feedback, 2026-12-30 —
    // one top-level header open at a time). Closing a section never touches the other.
    partial void OnHardwareSectionOpenChanged(bool value)
    {
        OnPropertyChanged(nameof(HardwareSubNavVisible));
        if (value)
        {
            EducationalSectionOpen = false;
        }
    }

    partial void OnEducationalSectionOpenChanged(bool value)
    {
        OnPropertyChanged(nameof(EducationalSubNavVisible));
        if (value)
        {
            HardwareSectionOpen = false;
        }
    }

    partial void OnIsNoHardwareModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsHardwareNavEnabled));
        OnPropertyChanged(nameof(HardwareSubNavVisible));
    }

    public ShellViewModel(
        IHardwareClient hardware,
        DashboardViewModel dashboard,
        HistoryViewModel history,
        ConfigurationViewModel configuration,
        LiveModelViewModel liveModel,
        TimelineViewModel timeline,
        MapViewModel map,
        ProfilesViewModel profiles,
        ConfigurationsViewModel configurations,
        TopicsViewModel topics,
        SettingsViewModel settings,
        global::ThePinkMile.Enigmatic.Content.IContentClient? content = null)
    {
        _hardware = hardware;
        _configuration = configuration;
        _slices = new Dictionary<SliceId, object>
        {
            [SliceId.Dashboard] = dashboard,
            [SliceId.History] = history,
            [SliceId.Configuration] = configuration,
            [SliceId.LiveModel] = liveModel,
            [SliceId.Timeline] = timeline,
            [SliceId.Map] = map,
            [SliceId.Profiles] = profiles,
            [SliceId.Configurations] = configurations,
            [SliceId.Topics] = topics,
            [SliceId.Settings] = settings,
        };
        CurrentSlice = dashboard;
        SavedConfigurations = configurations.Configurations.Select(c => new SavedConfigurationItem(c)).ToList();

        // Wire "Set as Current Configuration" from the educational Configurations slice:
        // hand the chosen definition to the hardware Configuration page and navigate there
        // (owner-specified flow — the configuration arrives ready to apply). The expanded
        // Hardware rail's saved-config list (wireframe 00-app-shell) reuses this same flow.
        configurations.SetCurrentAction = config =>
        {
            if (config.Definition is not null)
            {
                configuration.LoadDefinition(config.Definition);
                Navigate(SliceId.Configuration);
            }
        };

        // Topics deep-link chips: route to the slice the reference resolves to AND select
        // the promised entity there (N-5, UX audit 2026-12-30 — navigating without the
        // selection left the reading flow dead-ended on the target slice's default entry);
        // topic→topic links stay on the Topics slice and select the referenced study.
        // Unresolvable links never fire (the view disables unresolvable chips).
        topics.RelatedLinkActivation = link =>
        {
            switch (link.Kind)
            {
                case "profile":
                    Navigate(SliceId.Profiles);
                    profiles.SelectById(link.Target);
                    break;
                case "configuration":
                    Navigate(SliceId.Configurations);
                    configurations.SelectById(link.Target);
                    break;
                case "timeline":
                    // Resolve before navigating: the chip's label promises one specific
                    // event; select it in the Timeline slice once we land there.
                    var targetEvent = topics.ResolveTimelineEventTarget(link);
                    Navigate(SliceId.Timeline);
                    if (targetEvent is not null)
                    {
                        timeline.Selected = targetEvent;
                    }

                    break;
                case "topic":
                    var target = topics.Topics.FirstOrDefault(t =>
                        string.Equals(t.Id, link.Target, StringComparison.OrdinalIgnoreCase));
                    if (target is not null)
                    {
                        topics.Selected = target;
                    }

                    break;
            }
        };

        // Wireframe 02/04 headers are dynamic ("Hardware — <machine>"): keep the History /
        // Live Model header in sync with the active machine configuration (the Hardware
        // Configuration catalog selection / Configurations-slice handoff state).
        _configuration.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ConfigurationViewModel.ConfigName) &&
                ActiveSlice is SliceId.History or SliceId.LiveModel)
            {
                HeaderTitle = HardwareMachineHeader(ActiveSlice);
            }
        };

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += async (_, _) =>
        {
            StatusClock = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");

            // Refresh the device status-bar extras (programming + active configuration)
            // every 5 s while a machine is connected.
            if (!IsNoHardwareMode && ++_statusTick % 5 == 0)
            {
                await RefreshDeviceStatusAsync();
            }
        };
        StatusClock = DateTime.Now.ToString("dd MMM yyyy  HH:mm:ss");
        _clockTimer.Start();

        // Content-API availability (owner decision 2026-12-31): when the service is
        // unreachable the Educational section is disabled and, if the user is inside
        // it, they are returned to the Dashboard — there is no content to view.
        if (content is not null)
        {
            content.AvailabilityChanged += OnContentAvailabilityChanged;
        }
    }

    private void OnContentAvailabilityChanged(bool available)
    {
        // The event can be raised off the UI thread (background content refresh);
        // nav state only ever changes on the UI thread.
        void Apply()
        {
            IsContentAvailable = available;
            OnPropertyChanged(nameof(IsEducationalNavEnabled));
            if (!available)
            {
                EducationalSectionOpen = false;
                if (ActiveSlice is SliceId.History or SliceId.Timeline or SliceId.Map
                    or SliceId.Profiles or SliceId.Configurations or SliceId.Topics)
                {
                    Navigate(SliceId.Dashboard);
                }
            }
        }

        if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
        {
            Apply();
        }
        else
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(Apply);
        }
    }

    /// <summary>Polls /api/programming/status and /api/configuration for the status bar;
    /// failures keep the last-known values (the status bar is informational only).</summary>
    private async Task RefreshDeviceStatusAsync()
    {
        try
        {
            var programming = await _hardware.GetProgrammingStatusAsync();
            if (programming is not null)
            {
                ProgrammingProgress = programming.ProgressPercent;
                ProgrammingLabel = programming.IsProgramming
                    ? $"Programming {programming.CurrentTarget ?? "target"} {programming.ProgressPercent:0}%"
                    : "Ready";
            }
        }
        catch
        {
            // Programming status unavailable: keep last-known values.
        }

        try
        {
            var json = await _hardware.GetConfigurationAsync();
            if (string.IsNullOrWhiteSpace(json))
            {
                ActiveConfiguration = "—";
                return;
            }

            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String)
            {
                ActiveConfiguration = name.GetString() ?? "—";
            }
        }
        catch
        {
            // Configuration unavailable: keep last-known value.
        }
    }

    /// <summary>
    /// Routes to a screen. Configuration requires the physical machine; History (machine
    /// dossiers), Live Model and the educational slices are available in both modes — Live
    /// Model mirrors the machine when connected and runs the pure software model
    /// (the owner's exploded-view / signal-path visualisation) in No-Hardware mode, per the
    /// owner's request and the LiveModelViewModel design note. Section expansion follows
    /// the owner-approved grouping: Hardware = Configuration / Live Model,
    /// Educational = History / Timeline / Map / Profiles / Configurations (History
    /// re-parented from Hardware, 2026-12-30). Opening one section collapses the other.
    /// </summary>
    public void Navigate(SliceId slice)
    {
        if (!IsHardwareNavEnabled && slice is SliceId.Configuration)
        {
            return;
        }

        ActiveSlice = slice;
        CurrentSlice = _slices[slice];
        (HeaderTitle, HeaderTagline) = slice switch
        {
            SliceId.Dashboard => ("Dashboard", "System power, telemetry and hardware status"),
            // Dynamic "Hardware — <machine>" headers per wireframe 02-hardware-history /
            // 04-hardware-live-model; the static prefix is the no-machine fallback.
            SliceId.History => (HardwareMachineHeader(SliceId.History), "Machine dossiers — wiring, rotor specifications and references"),
            SliceId.Configuration => ("Hardware — Configuration", "Configure rotors, plugboard and reflector for your Enigmatic build"),
            SliceId.LiveModel => (HardwareMachineHeader(SliceId.LiveModel), "Interactive Enigma simulator — mirrors the machine when connected"),
            SliceId.Timeline => ("Educational — Timeline", "The history of cipher machines, era by era"),
            SliceId.Map => ("Educational — Map", "Where the machines were built, used and broken"),
            SliceId.Profiles => ("Educational — Profiles", "The people and operators behind the machines"),
            SliceId.Configurations => ("Educational — Configurations", "Pre-canned machine configurations to explore"),
            SliceId.Topics => ("Educational — Topics", "Prepared topic studies with deep-links into profiles, machines and the timeline"),
            SliceId.Settings => ("Settings", "Application, display and hardware connection settings"),
            _ => (slice.ToString(), string.Empty),
        };

        if (slice is SliceId.Configuration or SliceId.LiveModel)
        {
            HardwareSectionOpen = true;
        }

        if (slice is SliceId.History or SliceId.Timeline or SliceId.Map or SliceId.Profiles or SliceId.Configurations or SliceId.Topics)
        {
            EducationalSectionOpen = true;
        }
    }

    /// <summary>
    /// Dynamic "Hardware — &lt;machine&gt;" header title for the History and Live Model
    /// screens (wireframes 02-hardware-history / 04-hardware-live-model). The machine name
    /// comes from the active machine-configuration state (<see cref="ConfigurationViewModel.ConfigName"/>,
    /// updated by the Hardware Configuration catalog selection and the Configurations-slice
    /// handoff); falls back to the static screen prefix when no machine is configured.
    /// </summary>
    private string HardwareMachineHeader(SliceId slice)
    {
        var fallback = slice == SliceId.History ? "Hardware — History" : "Hardware — Live Model";
        var machine = _configuration.ConfigName;
        return string.IsNullOrWhiteSpace(machine) ? fallback : $"Hardware — {machine}";
    }

    /// <summary>
    /// Opens a saved configuration from the expanded Hardware rail (wireframe 00-app-shell)
    /// in Hardware Configuration with that configuration selected. Reuses the educational
    /// Configurations slice's "Set as Current Configuration" handoff; machines whose wiring
    /// is not in the content library yet are listed but not openable.
    /// </summary>
    public void OpenSavedConfiguration(SavedConfigurationItem item)
    {
        if (!IsHardwareNavEnabled || item.Config.Definition is not { } definition)
        {
            return;
        }

        _configuration.LoadDefinition(definition);
        Navigate(SliceId.Configuration);
    }

    /// <summary>
    /// Splash → hardware detection → dashboard (or No-Hardware educational-only mode),
    /// per design/Software/ThePinkMile.Enigmatic/Wireframes/00-app-navigation-flow.drawio.
    /// </summary>
    public async Task InitializeAsync()
    {
        var detected = false;
        try
        {
            detected = await _hardware.ProbeAsync();
        }
        catch
        {
            detected = false;
        }

        IsNoHardwareMode = !detected;

        if (detected)
        {
            try
            {
                var status = await _hardware.GetStatusAsync();
                StatusNetwork = status is null
                    ? "Connected"
                    : $"{string.Join(" · ", status.PowerSources)}{(status.IsSimulated ? " (simulated)" : string.Empty)}";
            }
            catch
            {
                StatusNetwork = "Status unavailable";
            }
        }
        else
        {
            StatusNetwork = "No hardware — educational mode";
        }

        if (detected)
        {
            await RefreshDeviceStatusAsync();
        }

        IsSplashVisible = false;
        Navigate(StartupSlice ?? SliceId.Dashboard);
    }

    private static string FormatVersion()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is null ? "v0.0.0" : $"v{version.Major}.{version.Minor}.{version.Build}";
    }
}