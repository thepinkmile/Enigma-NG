using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using GUI_App.Shell;
using GUI_App.Slices.Configuration;
using GUI_App.Slices.Configurations;
using GUI_App.Slices.Dashboard;
using GUI_App.Slices.Hardware;
using GUI_App.Slices.History;
using GUI_App.Slices.LiveModel;
using GUI_App.Slices.Map;
using GUI_App.Slices.Profiles;
using GUI_App.Slices.Settings;
using GUI_App.Slices.Timeline;
using Microsoft.Extensions.DependencyInjection;

namespace GUI_App;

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
            desktop.MainWindow = Services.GetRequiredService<MainWindow>();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static ServiceProvider BuildServices()
    {
        var services = new ServiceCollection();

        // Hardware client slice: talks to the stand-in REST API (or the real Pi API
        // once it exists). Base URL overridable for deployment targets.
        var apiBase = Environment.GetEnvironmentVariable("ENIGMANG_HARDWARE_API_URL")
                      ?? "http://127.0.0.1:5219";
        services.AddSingleton<IHardwareClient>(_ => new HardwareApiClient(
            new HttpClient
            {
                BaseAddress = new Uri(apiBase),
                Timeout = TimeSpan.FromSeconds(2),
            }));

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
        services.AddSingleton<SettingsViewModel>();

        services.AddSingleton<ShellViewModel>();
        services.AddSingleton<MainWindow>();

        return services.BuildServiceProvider();
    }
}