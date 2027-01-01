using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Configuration;
using ThePinkMile.Enigmatic.Slices.Hardware;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// N-1 (UX audit 2026-12-30, Critical): the Hardware Configuration page must stay fully
/// reachable at the 960×600 window minimum. Before the fix the main column had no
/// ScrollViewer, so the plugboard sockets, key-space calc and apply feedback clipped
/// off-screen. Same ForceLayout pattern as DashboardFidelityTests' scroll test.
/// </summary>
[Trait("Slice", "Configuration")]
[Trait("Batch", "B7")]
public sealed class ConfigurationScrollTests
{
    /// <summary>Minimal hardware stub (probe never succeeds); the Configuration view's
    /// layout never drives hardware, this only satisfies the constructor.</summary>
    private sealed class ScrollStubHardwareClient : IHardwareClient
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

    /// <summary>Maps a control's parent-relative bounds up the parent chain into the
    /// coordinate space of <paramref name="ancestor"/> (this Avalonia build has no
    /// Rect.RelativeTo; the walk mirrors what the coordinate transforms do).</summary>
    private static Avalonia.Rect BoundsRelativeTo(Avalonia.Controls.Control control, Avalonia.Controls.Control ancestor)
    {
        var rect = control.Bounds;
        var current = control.Parent as Avalonia.Controls.Control;
        while (current is not null && !ReferenceEquals(current, ancestor))
        {
            rect = new Avalonia.Rect(rect.Position + current.Bounds.Position, rect.Size);
            current = current.Parent as Avalonia.Controls.Control;
        }

        return rect;
    }

    /// <summary>
    /// Forces a full measure/arrange pass on a laid-out control (same manual-layout
    /// pattern as DashboardFidelityTests): headless never runs the window's automatic
    /// layout pass, so a view that is only Show()n measures 0×0 and ScrollViewer.Extent
    /// stays 0; bounds-sensitive assertions need this explicit pass.
    /// </summary>
    private static void ForceLayout(Avalonia.Controls.Control control, double width, double height)
    {
        control.Measure(new Avalonia.Size(width, height));
        control.Arrange(new Avalonia.Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Configuration_Content_Is_Scrollable_At_Small_Window_Size()
    {
        var vm = new ConfigurationViewModel(new ScrollStubHardwareClient());
        var view = new ConfigurationView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 900, Height = 500 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            ForceLayout(view, 900, 500);

            // Pre-order logical walk: the root scroll region is the first ScrollViewer
            // (deeper ones only exist inside templates/popups further down the tree).
            var scroller = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.ScrollViewer>().First();

            // The rotor cards + plugboard + key-space stack is far taller than the
            // ~380 px the main region gets in a 500 px window: it must overflow and
            // accept scrolling instead of clipping.
            Assert.True(scroller.Extent.Height > scroller.Viewport.Height,
                $"expected configuration content to overflow a 500px window (extent {scroller.Extent.Height}, viewport {scroller.Viewport.Height})");

            scroller.Offset = new Avalonia.Vector(0, scroller.Extent.Height);
            Dispatcher.UIThread.RunJobs();
            Assert.True(scroller.Offset.Y > 0, "ScrollViewer should scroll to the bottom");

            // After scrolling down, the key-space panel (bottom of the stack) is
            // inside the viewport — it was clipped and unreachable before the fix.
            var keySpace = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.TextBlock>().Single(t => t.Text == "KEY SPACE CALCULATION");
            // Bounds are parent-relative, so map the title into the scroller's own
            // coordinate space before asserting it sits inside the viewport.
            var ksInScroller = BoundsRelativeTo(keySpace, scroller);
            Assert.True(ksInScroller.Top >= 0 && ksInScroller.Bottom <= scroller.Bounds.Height + 1,
                $"key-space visible in scroller coords: {ksInScroller} (scroller height {scroller.Bounds.Height})");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Configuration_Status_Line_Stays_Pinned_Below_The_Scroll_Region()
    {
        var vm = new ConfigurationViewModel(new ScrollStubHardwareClient());
        var view = new ConfigurationView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 900, Height = 500 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            ForceLayout(view, 900, 500);

            var scroller = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.ScrollViewer>().First();

            // Apply feedback must be visible without scrolling: the status line lives
            // below the scroll region (audit N-1: "cannot ... see apply feedback").
            vm.StatusMessage = "Cable A-Q fitted";
            ForceLayout(view, 900, 500);
            var status = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.TextBlock>().Single(t => t.Text == "Cable A-Q fitted");
            var statusInView = BoundsRelativeTo(status, view);
            var scrollerInView = BoundsRelativeTo(scroller, view);
            Assert.True(statusInView.Top >= scrollerInView.Bottom - 1,
                $"status line should sit pinned below the scroll region (top {statusInView.Top}, scroller bottom {scrollerInView.Bottom})");
            Assert.True(statusInView.Bottom <= view.Bounds.Height + 1,
                "status line should be visible inside the view at the window minimum");
        }
        finally
        {
            window.Close();
        }
    }
}
