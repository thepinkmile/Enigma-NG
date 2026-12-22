using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThePinkMile.Enigmatic.Slices.Configurations;

/// <summary>Educational Configurations slice view.</summary>
public partial class ConfigurationsView : UserControl
{
    public ConfigurationsView() => InitializeComponent();

    private void OnLoadIntoLiveModel(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ConfigurationsViewModel vm)
        {
            vm.LoadSelected();
        }
    }
}