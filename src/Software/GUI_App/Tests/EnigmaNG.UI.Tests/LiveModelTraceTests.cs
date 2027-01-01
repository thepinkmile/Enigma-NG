using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Live Model signal-trace behaviour tests (owner feedback 2026-12-31 A1/A2/B1). A1: the trace
/// rework (a13a33f) routed every trace visual exclusively through INPUT/Enter/SEND and left the
/// SIGNAL TRACE toggle inert — key presses showed no trace "regardless of toggle state". These
/// tests pin the contract: with the toggle ON a key press runs the single-pass trace animation;
/// with it OFF the press stays mechanical. A2: the TRACE SPEED slider must stay inside the
/// viewport at the 960px window minimum and clamp to the supported range. B1: the Signal Trace
/// toggle is a check-state ToggleButton with no ON/OFF text.
/// Same ForceLayout/UiTestBootstrap pattern as <see cref="LiveModelLayoutFidelityTests"/>.
/// </summary>
[Trait("Slice", "LiveModel")]
[Trait("Batch", "B4")]
public sealed class LiveModelTraceTests
{
    private static void ForceLayout(Control control, double width, double height)
    {
        control.Measure(new Size(width, height));
        control.Arrange(new Rect(0, 0, width, height));
        Dispatcher.UIThread.RunJobs();
    }

    private static (LiveModelView View, Window Window) BuildView(double width = 1280, double height = 800)
    {
        var view = new LiveModelView { DataContext = new LiveModelViewModel() };
        var window = new Window { Content = view, Width = width, Height = height };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, window);
    }

    private static SignalPathChain ChainOf(LiveModelView view) =>
        view.GetLogicalDescendants().OfType<SignalPathChain>().Single();

    private static Button KeyButtonOf(LiveModelView view, char letter) =>
        view.GetLogicalDescendants().OfType<Button>().Single(b => b.Content is char c && c == letter);

    /// <summary>A1 regression guard: a key press with SIGNAL TRACE on must visibly arm the
    /// single-pass trace (the right-side path walk lights up). Fails on the pre-fix behaviour
    /// where <c>Press</c> only ran the mechanical stroke and never touched the path chain.</summary>
    [AvaloniaFact]
    public void KeyPress_With_Trace_On_Runs_The_Single_Pass_Trace()
    {
        var (view, window) = BuildView();
        try
        {
            ForceLayout(view, 1280, 800);
            var vm = (LiveModelViewModel)view.DataContext!;
            var chain = ChainOf(view);
            Assert.True(vm.SignalTraceOn, "the SIGNAL TRACE toggle defaults to on");

            KeyButtonOf(view, 'A').RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Assert.Single(vm.CiphertextLog); // the stroke enciphered
            Assert.NotEmpty(vm.ActiveTrace); // and produced its text trace
            Assert.True(chain.ActiveNode >= 0,
                $"key press with SIGNAL TRACE on must arm the single-pass trace walk (active node was {chain.ActiveNode})");
            Assert.True(chain.PulsePosition >= 0 || chain.ActiveNode == SignalPathChain.CanonicalNodes.Count - 1,
                "the trace must be travelling or resting lit at the lampboard — never fully hidden");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>The toggle stays meaningful: with SIGNAL TRACE off a key press enciphers but
    /// draws no trace at all.</summary>
    [AvaloniaFact]
    public void KeyPress_With_Trace_Off_Stays_Mechanical_Only()
    {
        var (view, window) = BuildView();
        try
        {
            ForceLayout(view, 1280, 800);
            var vm = (LiveModelViewModel)view.DataContext!;
            vm.ToggleSignalTrace();
            Assert.False(vm.SignalTraceOn);
            var chain = ChainOf(view);

            KeyButtonOf(view, 'B').RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

            Assert.Single(vm.CiphertextLog);
            Assert.Equal(string.Empty, vm.ActiveTrace);
            Assert.Equal(-1, chain.PulsePosition);
            Assert.Equal(-1, chain.ActiveNode);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>B1: Signal Trace is a Material check-state ToggleButton whose label carries no
    /// ON/OFF text, and its check state mirrors the view-model in both directions.</summary>
    [AvaloniaFact]
    public void TraceToggle_Is_A_CheckState_ToggleButton_Without_On_Off_Text()
    {
        var (view, window) = BuildView();
        try
        {
            ForceLayout(view, 1280, 800);
            var vm = (LiveModelViewModel)view.DataContext!;
            var traceToggle = view.GetLogicalDescendants().OfType<ToggleButton>()
                .Single(t => t.Name == "TraceToggle");

            var label = traceToggle.Content as string ?? string.Empty;
            Assert.DoesNotContain("ON", label);
            Assert.DoesNotContain("OFF", label);

            Assert.True(traceToggle.IsChecked, "checked state mirrors vm.SignalTraceOn (default on)");
            traceToggle.IsChecked = false;
            Assert.False(vm.SignalTraceOn, "unchecking the toggle drives the view-model");
            vm.ToggleSignalTrace();
            Assert.True(traceToggle.IsChecked, "view-model changes flow back to the toggle");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A2: at the 960x600 window minimum the TRACE SPEED slider must stay fully inside
    /// the visible area — the old toolbar hint text pushed it past the window edge.</summary>
    [AvaloniaFact]
    public void TraceSpeed_Slider_Stays_Inside_The_Viewport_At_Minimum_Window_Width()
    {
        var (view, window) = BuildView(960, 496);
        try
        {
            ForceLayout(view, 960, 496);
            ForceLayout(view, 960, 496); // second pass applies the scroller's MinHeight sync

            var slider = view.GetLogicalDescendants().OfType<Slider>().Single();
            Assert.True(slider.IsVisible);
            Assert.True(slider.Bounds.Width > 0);
            Assert.True(slider.Bounds.Right <= view.Bounds.Right + 1,
                $"the TRACE SPEED slider must stay visible at the 960px window minimum " +
                $"(slider right {slider.Bounds.Right}, view right {view.Bounds.Right})");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A2: the speed multiplier clamps to the supported 0.25×–4× range and notifies
    /// so the view can re-pace the animation.</summary>
    [Fact]
    public void TraceSpeed_Clamps_To_Supported_Range_And_Raises_PropertyChanged()
    {
        var vm = new LiveModelViewModel();
        var raised = 0;
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(LiveModelViewModel.TraceSpeed)) raised++;
        };

        vm.TraceSpeed = 8;
        Assert.Equal(4.0, vm.TraceSpeed);
        vm.TraceSpeed = 0.01;
        Assert.Equal(0.25, vm.TraceSpeed);
        Assert.Equal(2, raised);
    }
}
