using Avalonia;
using Velopack;

namespace ThePinkMile.Enigmatic;

internal sealed class Program
{
    // Avalonia configuration; used by the designer and also passed to the desktop backend.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Any(a => a is "--help" or "-?" or "/?"))
        {
            Console.WriteLine(
                """
                Enigmatic — museum-grade electronic Enigma companion.

                Usage: Enigmatic [options]

                  --slice <id>          Open a screen at startup (after hardware detection):
                                        Dashboard, History, Configuration, LiveModel,
                                        Timeline, Map, Profiles, Configurations, Topics,
                                        Settings.
                                        Configuration requires the hardware API; other
                                        screens work in No-Hardware (educational) mode.
                  --demo-telemetry      Start with synthetic demo telemetry (dashboard
                                        gauges/thermal graph in No-Hardware mode).
                  --help, -?, /?        Show this help.

                Environment:
                  ENIGMANG_HARDWARE_API_URL   Hardware REST API base URL
                                              (default http://127.0.0.1:5219).
                """);
            return 0;
        }

        // Velopack auto-update hook (no-op when the app is not Velopack-installed).
        VelopackApp.Build().Run();
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }
}