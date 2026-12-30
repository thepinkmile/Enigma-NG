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
                  ENIGMANG_HARDWARE_API_EXE  Explicit path to the HardwareApi
                                              executable. By default the app starts the
                                              stand-in API as a background child process
                                              on the URL above when nothing already
                                              serves that port.
                """);
            return 0;
        }

        // Velopack auto-update hook (no-op when the app is not Velopack-installed).
        VelopackApp.Build().Run();

        // Stand-in hardware REST API as a background child process so the dashboard has a
        // live data source on launch. Skipped when the API already serves the configured
        // port; any launcher failure is swallowed and the shell degrades to No-Hardware
        // (educational) mode. Stopped when the app exits.
        using var hardwareApi = HardwareApiLauncher.TryLaunch();
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }
}