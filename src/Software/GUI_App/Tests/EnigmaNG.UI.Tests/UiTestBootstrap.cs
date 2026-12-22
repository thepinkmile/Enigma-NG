using Avalonia;
using Avalonia.Headless;
using ThePinkMile.Enigmatic;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Headless test bootstrap: builds the real ThePinkMile.Enigmatic application without a window.
/// Mirrors the Avalonia official headless testing pattern (the Avalonia equivalent
/// of the WinUI-style UI tests used in the Material Design In XAML library).
/// </summary>
public class UiTestBootstrap
{
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}