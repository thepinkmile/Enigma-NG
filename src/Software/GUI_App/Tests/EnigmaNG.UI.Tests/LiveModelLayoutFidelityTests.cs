using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// LiveModel small-window overflow fidelity (UX_AUDIT_2026-12-30 finding N-2): at the
/// 960x600 window minimum the whole slice — toolbar, trace controls, signal path and the
/// on-screen keyboard — must stay reachable via the scrollable fallback, while at normal
/// window sizes the 3D canvas must still fill the available space with no scrollbar.
/// Uses the same ForceLayout/UiTestBootstrap manual-layout pattern as
/// <see cref="DashboardFidelityTests"/>.
/// </summary>
[Trait("Slice", "LiveModel")]
[Trait("Batch", "B4")]
public sealed class LiveModelLayoutFidelityTests
{
    // Window minimum is 960x600; the shell chrome (64px header + 40px status bar)
    // leaves ~496px for the slice content area (audit N-2 arithmetic).
    private const double MinWidth = 960;
    private const double MinHeight = 496;

    /// <summary>
    /// Forces a full measure/arrange pass — the headless platform does not run the
    /// window's automatic layout pass, so bounds-sensitive assertions need this
    /// explicit pass. Run twice: the first pass fires the scroller's SizeChanged,
    /// which syncs the content grid's MinHeight; the second lays out with it applied.
    /// </summary>
    private static void ForceLayout(Control control, double width, double height)
    {
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Hosts the view in a shown window (the headless layout pipeline needs an
    /// attached top level for template/bounds resolution), same shape as the
    /// DashboardFidelityTests view tests. The window is sized to match the forced
    /// layout so the window's own arrange pass agrees with the manual one.</summary>
    private static (LiveModelView View, Window Window) BuildView(double width, double height)
    {
        var view = new LiveModelView { DataContext = new LiveModelViewModel() };
        var window = new Window { Content = view, Width = width, Height = height };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static ScrollViewer PageScrollerOf(Control view) =>
        view.GetLogicalDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PageScroller");

    [AvaloniaFact]
    public void LiveModel_Has_No_Vertical_Clip_At_Minimum_Window_Size()
    {
        var (view, window) = BuildView(MinWidth, MinHeight);
        try
        {
            ForceLayout(view, MinWidth, MinHeight);
            ForceLayout(view, MinWidth, MinHeight);

            var scroller = PageScrollerOf(view);

            // Toolbar controls are hit-test reachable at scroll position 0. The toolbar's
            // toggles became Material Design ToggleButtons (owner directive B1), so the
            // lookup targets ToggleButton rather than Button.
            var exploded = view.GetLogicalDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>()
                .Single(b => b.Content as string == "◈ EXPLODED VIEW");
            Assert.InRange(exploded.Bounds.Top, scroller.Bounds.Top, scroller.Bounds.Bottom);

            // The slice chrome is taller than the 496px minimum viewport: the fallback
            // must actually scroll (Extent > Viewport) rather than clip.
            Assert.True(scroller.Extent.Height > scroller.Viewport.Height,
                $"expected LiveModel chrome to exceed the minimum viewport (extent {scroller.Extent.Height}, viewport {scroller.Viewport.Height})");

            scroller.Offset = new Vector(0, scroller.Extent.Height);
            Dispatcher.UIThread.RunJobs();
            Assert.True(scroller.Offset.Y > 0, "the scroller should accept scrolling to the bottom");

            // After scrolling to the bottom the on-screen keyboard — the main museum
            // interaction the audit found clipped — plus CLEAR must be inside the viewport.
            var clear = view.GetLogicalDescendants().OfType<Button>().Single(b => b.Content as string == "CLEAR");
            var zKey = view.GetLogicalDescendants().OfType<Button>().Single(b => b.Content is 'Z');
            foreach (var button in new Button[] { clear, zKey })
            {
                Assert.True(button.Bounds.Top >= scroller.Bounds.Top && button.Bounds.Bottom <= scroller.Bounds.Bottom + 1,
                    $"{button.Content} must be reachable inside the viewport after scrolling " +
                    $"(button {button.Bounds.Top}..{button.Bounds.Bottom}, viewport {scroller.Bounds.Top}..{scroller.Bounds.Bottom})");
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void LiveModel_3D_Canvas_Fills_Available_Space_At_Normal_Window_Size()
    {
        var (view, window) = BuildView(1280, 800);
        try
        {
            ForceLayout(view, 1280, 800);
            ForceLayout(view, 1280, 800);

            var scroller = PageScrollerOf(view);
            var sceneHost = view.GetLogicalDescendants().OfType<Panel>().Single(p => p.Name == "SceneHost");

            // Content fits the taller viewport: the scrollbar fallback stays dormant.
            Assert.True(scroller.Extent.Height <= scroller.Viewport.Height + 1,
                $"no scrolling should be needed at 1280x800 (extent {scroller.Extent.Height}, viewport {scroller.Viewport.Height})");

            // The 3D canvas row absorbs the spare space well beyond its 240px minimum.
            Assert.True(sceneHost.Bounds.Height > 240,
                $"the 3D canvas should fill the available space at normal size (height {sceneHost.Bounds.Height})");
        }
        finally
        {
            window.Close();
        }
    }
}
