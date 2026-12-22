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
        // Velopack auto-update hook (no-op when the app is not Velopack-installed).
        VelopackApp.Build().Run();
        return BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }
}