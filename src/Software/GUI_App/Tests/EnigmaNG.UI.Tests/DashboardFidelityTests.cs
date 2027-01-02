using Avalonia;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Slices.Dashboard;
using ThePinkMile.Enigmatic.Slices.Hardware;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Wireframe-01 dashboard fidelity (WIREFRAME_FIDELITY_AUDIT GAP #5): dynamic PoE+
/// readout, JTAG device-count/scan rows, the Thermal Monitor status chip and the
/// two-column Recent Activity split.
/// </summary>
[Collection(DemoTelemetryCollection.Name)] // toggles DemoTelemetry.Enabled — must not race (round-6 #5)
[Trait("Slice", "Dashboard")]
[Trait("Batch", "B3")]
public sealed class DashboardFidelityTests
{
    /// <summary>Configurable hardware stub: detected hardware with canned telemetry,
    /// stats and component inventory (or a NotSupportedException like the
    /// IHardwareClient default when the endpoint is unavailable).</summary>
    private sealed class FidelityStubClient : IHardwareClient
    {
        public IReadOnlyList<TelemetryReading> Telemetry { get; set; } = Array.Empty<TelemetryReading>();
        public SystemStats? Stats { get; set; }
        public IReadOnlyList<HardwareComponentInfo>? Components { get; set; }

        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) => Task.FromResult(true);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareStatus?>(new HardwareStatus(true, ["PoE+"], "stub-0.1", IsSimulated: true));

        public Task<IReadOnlyList<TelemetryReading>> GetTelemetryAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Telemetry);

        public Task<SystemStats?> GetSystemStatsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(Stats);

        public Task<EncoderStatus?> GetEncoderStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<EncoderStatus?>(null);

        public Task<IReadOnlyList<DeviceEvent>> GetRecentEventsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<DeviceEvent>>(Array.Empty<DeviceEvent>());

        public Task<string?> GetConfigurationAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<string?>(null);

        public Task<bool> SetConfigurationAsync(string definitionJson, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);

        public Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareHealth?>(null);

        public Task<IReadOnlyList<HardwareComponentInfo>> IdentifyComponentsAsync(CancellationToken cancellationToken = default) =>
            Components is null
                ? throw new NotSupportedException("endpoint unavailable")
                : Task.FromResult(Components);

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }

    private static TelemetryReading Reading(string sensorId, string rail, double volts, double amps) =>
        new(sensorId, "0x40", rail, volts, amps, volts * amps, DateTime.UtcNow);

    private static HardwareComponentInfo Component(bool present) =>
        new("c1", "Board", "cipher", "rev", "0x30", present, null);

    /// <summary>
    /// Forces a full measure/arrange pass on a laid-out control. The headless
    /// platform does not run the window's automatic layout pass, so a view that
    /// is only Show()n + RunJobs() measures 0×0 and ScrollViewer.Extent stays 0;
    /// bounds-sensitive assertions need this explicit pass (same manual-layout
    /// pattern as MachineLettering's glyph rasterization).
    /// </summary>
    private static void ForceLayout(Avalonia.Controls.Control control, double width, double height)
    {
        control.Measure(new Avalonia.Size(width, height));
        control.Arrange(new Avalonia.Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    [AvaloniaFact]
    public void Poe_Readout_Is_Dynamic_From_Telemetry_With_Honest_Fallback()
    {
        var client = new FidelityStubClient
        {
            Telemetry = [Reading("ina219-poe-input", "48V PoE input", 48.0, 0.80)],
        };
        var vm = new DashboardViewModel(client);
        vm.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("48.0V / 0.80A = 38.4W", vm.PoeDetailText);

        // Without a PoE sensor the card says so instead of faking a readout.
        var fallback = new DashboardViewModel(new FidelityStubClient());
        fallback.RefreshAsync().GetAwaiter().GetResult();
        Assert.Contains("no PoE telemetry sensor", fallback.PoeDetailText);
    }

    [AvaloniaFact]
    public void Jtag_Rows_Show_Identified_Component_Count_Or_Placeholder()
    {
        var client = new FidelityStubClient
        {
            Components = [Component(true), Component(true), Component(false)],
        };
        var vm = new DashboardViewModel(client);
        vm.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("2 connected", vm.JtagDeviceText);
        Assert.Equal("JTAG scan: 2 devices ← Link-Beta", vm.JtagScanText);

        // No identify endpoint (client default throws): keep the honest placeholder.
        var placeholder = new DashboardViewModel(new FidelityStubClient());
        placeholder.RefreshAsync().GetAwaiter().GetResult();
        Assert.Equal("—", placeholder.JtagDeviceText);
        Assert.Contains("—", placeholder.JtagScanText);
    }

    [AvaloniaFact]
    public void Thermal_Monitor_Chip_Flips_Warm_At_The_Threshold()
    {
        var cool = new FidelityStubClient
        {
            Stats = new SystemStats(52, 44, 20, 8192, 16384, DateTime.UtcNow),
        };
        var coolVm = new DashboardViewModel(cool);
        coolVm.RefreshAsync().GetAwaiter().GetResult();
        Assert.False(coolVm.IsThermalWarm);
        Assert.Contains("NOMINAL", coolVm.ThermalStatusChip);

        var warm = new FidelityStubClient
        {
            Stats = new SystemStats(64, 44, 20, 8192, 16384, DateTime.UtcNow),
        };
        var warmVm = new DashboardViewModel(warm);
        warmVm.RefreshAsync().GetAwaiter().GetResult();
        Assert.True(warmVm.IsThermalWarm);
        Assert.Contains("WARM", warmVm.ThermalStatusChip);
    }

    [AvaloniaFact]
    public void Recent_Activity_Splits_Across_Two_Columns_And_Resplits()
    {
        var vm = new DashboardViewModel(new FidelityStubClient());

        // Initial stand-in entries: 3 entries → 2 left, 1 right.
        Assert.Equal(2, vm.ActivityLeft.Count);
        Assert.Single(vm.ActivityRight);
        Assert.Equal(vm.ActivityEntries.Count, vm.ActivityLeft.Count + vm.ActivityRight.Count);

        for (var i = 0; i < 5; i++)
        {
            vm.ActivityEntries.Add($"entry {i}");
        }

        Assert.Equal(vm.ActivityEntries.Count, vm.ActivityLeft.Count + vm.ActivityRight.Count);
        Assert.Equal((vm.ActivityEntries.Count + 1) / 2, vm.ActivityLeft.Count);
    }

    [AvaloniaFact]
    public void Demo_Mode_Labels_Poe_Jtag_And_Thermal_Chip()
    {
        DemoTelemetry.Enabled = true;
        try
        {
            // The demo path runs when no hardware is detected.
            var noHardware = new DashboardViewModel(new NoHardwareClient());
            noHardware.RefreshAsync().GetAwaiter().GetResult();
            Assert.Contains("(demo)", noHardware.PoeDetailText);
            Assert.Contains("(demo)", noHardware.JtagDeviceText);
            Assert.Contains("(demo)", noHardware.JtagScanText);
            Assert.Contains("(demo)", noHardware.ThermalStatusChip);
        }
        finally
        {
            DemoTelemetry.Enabled = false;
        }
    }

    [AvaloniaFact]
    public void DashboardView_Renders_Thermal_Monitor_Title_And_Jtag_Rows()
    {
        var vm = new DashboardViewModel(new FidelityStubClient
        {
            Components = [Component(true), Component(true)],
        });
        vm.RefreshAsync().GetAwaiter().GetResult();

        var view = new DashboardView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            var texts = view.GetLogicalDescendants().OfType<Avalonia.Controls.TextBlock>().Select(t => t.Text).ToList();
            Assert.Contains("Thermal Monitor", texts);
            Assert.DoesNotContain("System Health", texts);
            Assert.Contains("JTAG Devices", texts);
            Assert.Contains(vm.JtagScanText, texts);
            Assert.Contains(vm.PoeDetailText, texts);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Dashboard_Content_Is_Scrollable_At_Small_Window_Size()
    {
        var vm = new DashboardViewModel(new FidelityStubClient());
        vm.RefreshAsync().GetAwaiter().GetResult();

        var view = new DashboardView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 900, Height = 500 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            // Headless never auto-lays-out the window: force the pass or every
            // bound stays 0×0 and Extent/Viewport never get computed.
            ForceLayout(view, 900, 500);

            var scroller = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.ScrollViewer>().Single();

            // The panel stack is far taller than a shrunken window: the ScrollViewer
            // must overflow (Extent > Viewport) and accept scrolling.
            Assert.True(scroller.Extent.Height > scroller.Viewport.Height,
                $"expected dashboard content to overflow a 500px window (extent {scroller.Extent.Height}, viewport {scroller.Viewport.Height})");

            scroller.Offset = new Avalonia.Vector(0, scroller.Extent.Height);
            Dispatcher.UIThread.RunJobs();
            Assert.True(scroller.Offset.Y > 0, "ScrollViewer should scroll to the bottom");

            // After scrolling down, the bottom-full-width Recent Activity title is
            // inside the viewport.
            var recent = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.TextBlock>().Single(t => t.Text == "Recent Activity");
            Assert.True(recent.Bounds.Top >= scroller.Bounds.Top && recent.Bounds.Top <= scroller.Bounds.Bottom,
                $"Recent Activity should be visible after scrolling (top {recent.Bounds.Top}, viewport {scroller.Bounds.Top}..{scroller.Bounds.Bottom})");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Recent_Activity_Is_Bottom_Full_Width_Panel()
    {
        var vm = new DashboardViewModel(new FidelityStubClient());
        vm.RefreshAsync().GetAwaiter().GetResult();

        var view = new DashboardView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            // Bounds-sensitive assertions need a real layout pass (headless has none).
            ForceLayout(view, 1280, 720);

            var scroller = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.ScrollViewer>().Single();
            var content = Assert.IsType<Avalonia.Controls.StackPanel>(scroller.Content);
            var panels = content.Children.OfType<Avalonia.Controls.Border>().ToList();
            Assert.NotEmpty(panels);

            static bool HasTitle(Avalonia.Controls.Control panel, string title) =>
                panel.GetLogicalDescendants().OfType<Avalonia.Controls.TextBlock>().Any(t => t.Text == title);

            // Wireframe 01: Recent Activity is the LAST panel and spans the full
            // content width (not sharing a row with Thermal Monitor). Thermal Monitor
            // lives inside the wireframe's 2-column middle grid, so it is nested one
            // level deeper — search the whole logical tree for it (pre-order walk, so
            // the first Border containing the title is the outermost panel Border).
            var recentPanel = panels.Last();
            Assert.True(HasTitle(recentPanel, "Recent Activity"));
            Assert.Equal(content.Bounds.Width, recentPanel.Bounds.Width, 1);
            Assert.True(content.Bounds.Width > 0, "layout pass should have given the content a real width");

            var thermalPanel = view.GetLogicalDescendants().OfType<Avalonia.Controls.Border>()
                .First(b => HasTitle(b, "Thermal Monitor"));
            Assert.True(content.Children.IndexOf(recentPanel) == content.Children.Count - 1,
                "Recent Activity must be the last panel in the stack");
            Assert.True(recentPanel.Bounds.Top >= thermalPanel.Bounds.Top,
                "Recent Activity must come after Thermal Monitor in the panel stack");
            Assert.True(recentPanel.Bounds.Top >= thermalPanel.Bounds.Bottom,
                "Recent Activity must sit below Thermal Monitor");
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Poe_Status_Foreground_Uses_Theme_Accent_Not_Near_Black()
    {
        // Owner A12: the PoE+ "active" status rendered near-black on the dark dashboard —
        // the plugboard SocketPaletteConverter's cabled-socket label colour (#001208) had
        // leaked onto the Dashboard status text. It must resolve to the theme Accent brush.
        var vm = new DashboardViewModel(new FidelityStubClient());
        vm.RefreshAsync().GetAwaiter().GetResult();
        Assert.True(vm.HasHardware);
        Assert.Equal("● ACTIVE", vm.PoeStateText);

        var view = new DashboardView { DataContext = vm };
        var window = new Avalonia.Controls.Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();

        try
        {
            var app = Avalonia.Application.Current!;
            Assert.True(app.TryGetResource("Accent", null, out var accentValue), "the Accent theme resource must resolve");
            var accent = Assert.IsAssignableFrom<Avalonia.Media.ISolidColorBrush>(accentValue);

            var poeStatus = view.GetLogicalDescendants()
                .OfType<Avalonia.Controls.TextBlock>()
                .Single(t => t.Text == vm.PoeStateText);

            var painted = Assert.IsAssignableFrom<Avalonia.Media.ISolidColorBrush>(poeStatus.Foreground);
            Assert.True(painted.Color.A > 0, "PoE status foreground must not be transparent");
            Assert.NotEqual(Avalonia.Media.Colors.Black, painted.Color);
            Assert.Equal(accent.Color, painted.Color);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Stub reporting no hardware so the demo-telemetry path runs.</summary>
    private sealed class NoHardwareClient : IHardwareClient
    {
        public Task<bool> ProbeAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);

        public Task<HardwareStatus?> GetStatusAsync(CancellationToken cancellationToken = default) =>
            // FirmwareVersion is non-nullable on the wire contract; the dashboard never
            // reads it, so keep the null payload but silence the nullable literal warning.
            Task.FromResult<HardwareStatus?>(new HardwareStatus(false, [], null!, IsSimulated: false));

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

        public Task<HardwareHealth?> GetHealthAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<HardwareHealth?>(null);

        public Task<IReadOnlyList<HardwareComponentInfo>> IdentifyComponentsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<HardwareComponentInfo>>(Array.Empty<HardwareComponentInfo>());

        public Task<ProgrammingStatus> GetProgrammingStatusAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));

        public Task<ProgrammingStatus> StartProgrammingAsync(string target, CancellationToken cancellationToken = default) =>
            Task.FromResult(new ProgrammingStatus(false, 0, null));
    }
}
