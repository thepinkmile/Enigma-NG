using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace ThePinkMile.Enigmatic.Slices.Dashboard;

/// <summary>Dashboard slice view. Owns its telemetry polling lifecycle: refresh on load,
/// poll every second while visible, stop when navigated away (vertical slice self-containment).</summary>
public partial class DashboardView : UserControl
{
    private DashboardViewModel? _vm;
    private DispatcherTimer? _pollTimer;

    public DashboardView() => InitializeComponent();

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not DashboardViewModel vm)
        {
            return;
        }

        _vm = vm;
        _ = vm.RefreshAsync();

        _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(vm.PollMs) };
        _pollTimer.Tick += async (_, _) =>
        {
            if (_vm is null)
            {
                return;
            }

            // Honour live Settings changes (Telemetry poll (ms)) without a restart.
            var wanted = TimeSpan.FromMilliseconds(_vm.PollMs);
            if (_pollTimer is not null && _pollTimer.Interval != wanted)
            {
                _pollTimer.Interval = wanted;
            }

            await _vm.RefreshAsync();
        };
        _pollTimer.Start();
    }

    private void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        _pollTimer?.Stop();
        _pollTimer = null;
        _vm = null;
    }

    /// <summary>Demo-only fault-preview cycle button (No-Hardware + demo telemetry).</summary>
    private void OnCycleDemoHealth(object? sender, RoutedEventArgs e)
    {
        if (DataContext is DashboardViewModel vm)
        {
            vm.CycleDemoHealthPreview();
        }
    }
}
