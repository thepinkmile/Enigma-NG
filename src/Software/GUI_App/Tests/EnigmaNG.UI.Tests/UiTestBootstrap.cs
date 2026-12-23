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
    static UiTestBootstrap()
    {
        // The headless platform rasterizes text degenerately; let the TinyFFR 3D machine scene
        // (Live Model slice) build in tests without tripping its production glyph-sanity guard.
        Environment.SetEnvironmentVariable("ENIGMATIC_LENIENT_GLYPH_RASTERIZATION", "1");
    }

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}