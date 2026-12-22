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

        _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _pollTimer.Tick += async (_, _) =>
        {
            if (_vm is not null)
            {
                await _vm.RefreshAsync();
            }
        };
        _pollTimer.Start();
    }

    private void OnUnloaded(object? sender, RoutedEventArgs e)
    {
        _pollTimer?.Stop();
        _pollTimer = null;
        _vm = null;
    }
}