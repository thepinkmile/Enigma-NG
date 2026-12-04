using System;

using Avalonia;

using Velopack;

namespace CodeBreakers.Desktop;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static async Task Main(string[] args)
    {
        VelopackApp.Build().Run();

        await PerformUpdateIfNeeded();

        Views.MachineLabView.SmokeTest = Array.IndexOf(args, "--smoke-test") >= 0;
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
    {
        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
    }

    private static async Task PerformUpdateIfNeeded()
    {
        UpdateManager manager = new(new Velopack.Sources.VelopackFlowSource());

        if (!manager.IsInstalled) return;

        // check for new version
        var newVersion = await manager.CheckForUpdatesAsync();
        if (newVersion == null)
            return; // no update available

        // download new version
        await manager.DownloadUpdatesAsync(newVersion);

        // install new version and restart app
        manager.ApplyUpdatesAndRestart(newVersion);
    }

}
