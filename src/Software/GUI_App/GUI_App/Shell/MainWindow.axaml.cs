using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThePinkMile.Enigmatic.Shell;

/// <summary>Application shell: collapsible nav rail, header, content host and status bar.
/// Screens are stand-alone vertical slices resolved via DataTemplates.</summary>
public partial class MainWindow : Window
{
    private readonly ShellViewModel _shell;

    public MainWindow(ShellViewModel shell)
    {
        _shell = shell;
        InitializeComponent();
        DataContext = shell;

        // Splash → hardware detection → dashboard (or No-Hardware educational mode).
        _ = shell.InitializeAsync();
    }

    private void OnToggleRail(object? sender, RoutedEventArgs e) =>
        _shell.IsRailExpanded = !_shell.IsRailExpanded;

    private void OnToggleHardware(object? sender, RoutedEventArgs e) =>
        _shell.HardwareSectionOpen = !_shell.HardwareSectionOpen;

    private void OnToggleEducational(object? sender, RoutedEventArgs e) =>
        _shell.EducationalSectionOpen = !_shell.EducationalSectionOpen;

    private void OnNavDashboard(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Dashboard);

    private void OnNavHistory(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.History);

    private void OnNavConfiguration(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Configuration);

    private void OnNavLiveModel(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.LiveModel);

    private void OnNavCustom(object? sender, RoutedEventArgs e) =>
        // Custom mode is the Configuration screen with the custom sub-mode selected (M4).
        _shell.Navigate(SliceId.Configuration);

    private void OnNavTimeline(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Timeline);

    private void OnNavMap(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Map);

    private void OnNavProfiles(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Profiles);

    private void OnNavConfigurations(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Configurations);

    private void OnNavSettings(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Settings);
}