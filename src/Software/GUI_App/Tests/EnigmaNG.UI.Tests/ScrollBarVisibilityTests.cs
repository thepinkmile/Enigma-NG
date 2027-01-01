using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using AvaloniaShapePath = Avalonia.Controls.Shapes.Path;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner feedback B3 (2026-12-31, MAJOR — asked five times): every scrollable region must
/// show a REAL, visible scrollbar. Root cause found while auditing: the Material/Fluent
/// themes ship ScrollBar templates whose part brushes resolve to null, so the bar existed
/// structurally (16 px reserved) but painted nothing — track, thumb and arrows were all
/// transparent ("themed invisible"). The app-wide ScrollBar styles in App.axaml paint the
/// palette-coloured track/thumb and replace the line-button templates so the arrow glyphs
/// render. These tests lock that contract in so a future theme sweep cannot silently
/// re-invisible the scrollbars.
/// </summary>
[Trait("Slice", "Chrome")]
[Trait("Batch", "B2")]
public sealed class ScrollBarVisibilityTests
{
    /// <summary>No-hardware stub (same shape as ConfigurationScrollTests' scroll stub):
    /// the Dashboard renders its educational content and never drives hardware.</summary>
    private sealed class NoHardwareScrollStubClient : IHardwareClient
    {
        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(false);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareStatus?>(null);

        public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<TelemetryReading>>(Array.Empty<TelemetryReading>());

        public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<SystemStats?>(null);

        public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<EncoderStatus?>(null);

        public Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DeviceEvent>>(Array.Empty<DeviceEvent>());

        public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<string?>(null);

        public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }
    /// <summary>Headless never runs the window's automatic layout pass (same manual-layout
    /// pattern as ConfigurationScrollTests): force measure/arrange so template parts get
    /// real bounds before assertions.</summary>
    private static void ForceLayout(Control control, double width, double height)
    {
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    private static (ScrollBar Bar, Thumb Thumb, Border Track, AvaloniaShapePath[] Arrows) InspectScrollBar(ScrollBar bar)
    {
        var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single(t => t.Name == "PART_Thumb");
        var track = bar.GetVisualDescendants().OfType<Border>().First(b => b.Name == "PART_RootBorder");
        var arrows = bar.GetVisualDescendants().OfType<AvaloniaShapePath>().ToArray();
        return (bar, thumb, track, arrows);
    }

    private static void AssertPainted(string what, IBrush? brush)
    {
        Assert.NotNull(brush);
        if (brush is ISolidColorBrush solid)
        {
            Assert.True(solid.Color.A > 0, $"{what} must not be fully transparent");
            Assert.False(solid.Color == Colors.Transparent, $"{what} must not be Transparent");
        }
    }

    [AvaloniaFact]
    public void Vertical_ScrollBar_Is_Visible_With_Painted_Track_Thumb_And_Arrows()
    {
        var viewer = new ScrollViewer
        {
            Width = 300,
            Height = 200,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new StackPanel { Children = { new Border { Height = 2000 } } },
        };
        var window = new Window { Content = viewer, Width = 300, Height = 200 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            ForceLayout(viewer, 300, 200);

            var bar = viewer.GetVisualDescendants().OfType<ScrollBar>()
                .Single(b => b.Orientation == Orientation.Vertical);
            Assert.True(bar.IsVisible, "vertical scrollbar must be visible when content overflows");
            Assert.True(bar.Bounds.Width > 0, $"vertical scrollbar must occupy real space (bounds {bar.Bounds})");

            var (_, thumb, track, arrows) = InspectScrollBar(bar);
            AssertPainted("scrollbar track", track.Background);
            AssertPainted("scrollbar thumb", thumb.Background);
            Assert.True(thumb.Bounds.Height > 0, "thumb must have a real size");

            Assert.NotEmpty(arrows);
            foreach (var arrow in arrows)
            {
                AssertPainted("scrollbar arrow", arrow.Fill);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Horizontal_ScrollBar_Is_Visible_With_Painted_Parts()
    {
        var viewer = new ScrollViewer
        {
            Width = 300,
            Height = 200,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Content = new StackPanel { Children = { new Border { Width = 3000, Height = 50 } } },
        };
        var window = new Window { Content = viewer, Width = 300, Height = 200 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            ForceLayout(viewer, 300, 200);

            var bar = viewer.GetVisualDescendants().OfType<ScrollBar>()
                .Single(b => b.Orientation == Orientation.Horizontal);
            Assert.True(bar.IsVisible, "horizontal scrollbar must be visible when content overflows");
            Assert.True(bar.Bounds.Height > 0, $"horizontal scrollbar must occupy real space (bounds {bar.Bounds})");

            var (_, thumb, track, arrows) = InspectScrollBar(bar);
            AssertPainted("horizontal track", track.Background);
            AssertPainted("horizontal thumb", thumb.Background);
            foreach (var arrow in arrows)
            {
                AssertPainted("horizontal arrow", arrow.Fill);
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dashboard_Slice_Shows_A_Visible_Scrollbar_At_Small_Window_Size()
    {
        // Slice-level guard: the Dashboard is the first screen the owner sees; at the
        // 960x600 minimum its content overflows and the affordance must be a painted bar,
        // not a reserved-but-invisible strip (owner B3: "every scrollable region").
        var vm = new DashboardViewModel(new NoHardwareScrollStubClient());
        var view = new DashboardView { DataContext = vm };
        var window = new Window { Content = view, Width = 900, Height = 500 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            ForceLayout(view, 900, 500);

            var scroller = view.GetLogicalDescendants().OfType<ScrollViewer>().First();
            Assert.True(scroller.Extent.Height > scroller.Viewport.Height,
                $"dashboard content expected to overflow at 500px height (extent {scroller.Extent}, viewport {scroller.Viewport})");

            var bar = scroller.GetVisualDescendants().OfType<ScrollBar>()
                .Single(b => b.Orientation == Orientation.Vertical);
            Assert.True(bar.IsVisible, "dashboard vertical scrollbar must be visible");
            Assert.True(bar.Bounds.Width > 0, "dashboard scrollbar must be a real, space-occupying bar");

            var (_, thumb, track, _) = InspectScrollBar(bar);
            AssertPainted("dashboard track", track.Background);
            AssertPainted("dashboard thumb", thumb.Background);
        }
        finally
        {
            window.Close();
        }
    }
}
