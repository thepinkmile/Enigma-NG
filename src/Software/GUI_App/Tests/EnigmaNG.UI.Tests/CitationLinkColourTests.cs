using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner feedback A6 (2026-12-31): citation web links in Topics/History rendered BLACK —
/// "hard to see; must use the theme LinkText resource". Root cause (found empirically):
/// Avalonia 12 renders HyperlinkButton content through an AccessText part whose foreground
/// resolves to black, so the hyperlink's local themed Foreground (LinkText) never reached
/// the painted text. The app-wide style in App.axaml binds the AccessText to the
/// hyperlink's own foreground; these tests lock that contract in so a future theme sweep
/// cannot silently re-black the citation links.
/// </summary>
[Trait("Slice", "Chrome")]
[Trait("Batch", "B2")]
public sealed class CitationLinkColourTests
{
    private static (Window Window, HyperlinkButton Link, AccessText Text) BuildStyledHyperlink(Brush foreground)
    {
        var link = new HyperlinkButton
        {
            Content = "https://en.wikipedia.org/wiki/Enigma_machine",
            NavigateUri = new Uri("https://en.wikipedia.org/wiki/Enigma_machine"),
            FontSize = 11,
            Foreground = foreground,
        };
        var window = new Window { Content = link, Width = 400, Height = 100 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        link.Measure(new Size(400, 100));
        link.Arrange(new Rect(0, 0, 400, 100));
        Dispatcher.UIThread.RunJobs();
        return (window, link, link.GetVisualDescendants().OfType<AccessText>().Single());
    }

    private static ISolidColorBrush Resolve(IBrush? brush, string what)
    {
        Assert.NotNull(brush);
        var solid = Assert.IsAssignableFrom<ISolidColorBrush>(brush!);
        Assert.True(solid.Color.A > 0, $"{what} must not be transparent");
        return solid;
    }

    [AvaloniaFact]
    public void Hyperlink_Paints_Its_Themed_Foreground_Not_Black()
    {
        var app = Application.Current!;
        var linkText = (Brush)app.FindResource("LinkText")!;
        var expected = Resolve(linkText, "LinkText");

        var (window, _, text) = BuildStyledHyperlink(linkText);
        try
        {
            var painted = Resolve(text.Foreground, "citation link text");
            Assert.NotEqual(Colors.Black, painted.Color);
            Assert.Equal(expected.Color, painted.Color);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Hyperlink_Respects_Its_Own_Local_Foreground_Token()
    {
        // The Settings licence links use NavText; the shared style must honour each
        // hyperlink's own foreground rather than forcing one token on all of them.
        var app = Application.Current!;
        var navText = (Brush)app.FindResource("NavText")!;
        var expected = Resolve(navText, "NavText");

        var (window, _, text) = BuildStyledHyperlink(navText);
        try
        {
            var painted = Resolve(text.Foreground, "hyperlink text");
            Assert.Equal(expected.Color, painted.Color);
        }
        finally
        {
            window.Close();
        }
    }
}
