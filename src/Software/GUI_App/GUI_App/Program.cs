using Avalonia;

namespace GUI_App;

internal sealed class Program
{
    // Avalonia configuration; used by the designer and also passed to the desktop backend.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
}