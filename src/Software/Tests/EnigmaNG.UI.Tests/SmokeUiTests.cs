using Avalonia.Headless.XUnit;
using GUI_App.Views;
using Xunit;

// xunit.v3 extensibility pattern used by Avalonia.Headless.XUnit 12.x:
// assembly-level framework attribute; the headless app builder is discovered
// from UiTestBootstrap.BuildAvaloniaApp() in the test assembly.
[assembly: AvaloniaTestFramework]

namespace EnigmaNG.UI.Tests;

public class SmokeUiTests
{
    [AvaloniaFact]
    public void MainWindow_Opens_With_Title()
    {
        var window = new MainWindow
        {
            Width = 1920,
            Height = 1080
        };
        window.Show();

        Assert.Equal("Enigma-NG", window.Title);
        Assert.NotNull(window.Content);

        window.Close();
    }
}