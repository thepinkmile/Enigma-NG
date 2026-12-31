using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ThePinkMile.Enigmatic.Content;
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
using Microsoft.Extensions.DependencyInjection;

namespace ThePinkMile.Enigmatic;

public partial class App : Application
{
    /// <summary>Composition root container; built during framework initialisation.</summary>
    public IServiceProvider Services { get; private set; } = null!;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        Services = BuildServices();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Optional startup deep-link: `--slice <SliceId>` opens a specific screen
            // after hardware detection (used by the screenshot harness in docs).
            var shell = Services.GetRequiredService<ShellViewModel>();
            var args = Environment.GetCommandLineArgs();
            for (var i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == "--slice" && Enum.TryParse<SliceId>(args[i + 1], true, out var slice))
                {
                    shell.StartupSlice = slice;
                    break;
                }
            }

            // Optional: start with synthetic demo telemetry (visual demos / screenshot harness).
            if (args.Contains("--demo-telemetry", StringComparer.OrdinalIgnoreCase))
            {
                DemoTelemetry.Enabled = true;
            }

            desktop.MainWindow = Services.GetRequiredService<MainWindow>();

            // Accessibility text scale (Settings → Display): restore the persisted choice and
            // apply it app-wide via a window-level layout transform. Minimal global plumbing —
            // everything else lives in Slices/Settings/TextScalePreference.cs.
            UiSettingsStore.Load();
            TextScaleApplier.Attach(desktop.MainWindow);
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>Builds the app's DI container. Public so the UI test suite can resolve
    /// the exact registration list the app uses (startup-crash regression guard).</summary>
    public static ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        // Hardware client slice: talks to the stand-in REST API (or the real Pi API
        // once it exists). Base URL overridable for deployment targets and editable
        // live from Settings (HardwareConnectionSettings).
        var apiBase = Environment.GetEnvironmentVariable("ENIGMANG_HARDWARE_API_URL")
                      ?? "http://127.0.0.1:5219";
        HardwareConnectionSettings.Instance.BaseUrl = apiBase;
        services.AddSingleton(HardwareConnectionSettings.Instance);
        services.AddSingleton<IHardwareClient>(_ => new HardwareApiClient(
            new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(2),
            },
            HardwareConnectionSettings.Instance));

        // Content client slice: all educational content reads go through the Content
        // REST API (ADR_CONTENT_API.md §7) with the embedded corpus as the offline
        // floor. Base URL overridable for deployment targets (ENIGMANG_CONTENT_API_URL).
        var contentApiBase = Environment.GetEnvironmentVariable("ENIGMANG_CONTENT_API_URL")
                             ?? "http://127.0.0.1:5218";
        ContentApiConnectionSettings.Instance.BaseUrl = contentApiBase;
        services.AddSingleton(ContentApiConnectionSettings.Instance);
        services.AddSingleton<IContentClient>(_ => new RestContentClient(
            new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(2),
            },
            ContentApiConnectionSettings.Instance));

        // Vertical slices: one view-model per screen (each screen is a stand-alone
        // vertical slice under Slices/<Name>/). Registered as singletons so the
        // shell keeps one live instance per screen.
        services.AddSingleton<DashboardViewModel>();
        services.AddSingleton<HistoryViewModel>();
        services.AddSingleton<ConfigurationViewModel>();
        services.AddSingleton<LiveModelViewModel>();
        services.AddSingleton<TimelineViewModel>();
        services.AddSingleton<MapViewModel>();
        services.AddSingleton<ProfilesViewModel>();
        services.AddSingleton<ConfigurationsViewModel>();
        services.AddSingleton<TopicsViewModel>();
        services.AddSingleton<SettingsViewModel>();

        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider();
    }
}