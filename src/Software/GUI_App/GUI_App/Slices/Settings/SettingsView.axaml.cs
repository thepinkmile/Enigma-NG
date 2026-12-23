using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThePinkMile.Enigmatic.Slices.Settings;

/// <summary>Settings slice view.</summary>
public partial class SettingsView : UserControl
{
    public SettingsView() => InitializeComponent();

    private void OnResetDefaults(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SettingsViewModel vm)
        {
            vm.ResetToDefaults();
        }
    }
}