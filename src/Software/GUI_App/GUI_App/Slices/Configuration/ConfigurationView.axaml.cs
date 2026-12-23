using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThePinkMile.Enigmatic.Slices.Configuration;

/// <summary>Configuration slice view. Forwards Save/Apply to the view-model, which builds a
/// <c>MachineDefinition</c> and applies it through the hardware REST API (the stubbed
/// device-configuration boundary).</summary>
public partial class ConfigurationView : UserControl
{
    public ConfigurationView() => InitializeComponent();

    private void OnSocketClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Button { Tag: string letter } && DataContext is ConfigurationViewModel vm)
        {
            vm.ToggleSocket(letter);
        }
    }

    private async void OnSave(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ConfigurationViewModel vm)
        {
            await vm.SaveConfigAsync();
        }
    }

    private async void OnApply(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ConfigurationViewModel vm)
        {
            await vm.ApplyToMachineAsync();
        }
    }
}