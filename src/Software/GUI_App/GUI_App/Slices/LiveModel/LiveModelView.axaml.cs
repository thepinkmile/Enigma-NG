using Avalonia.Controls;
using Avalonia.Interactivity;

namespace GUI_App.Slices.LiveModel;

/// <summary>Live Model slice view. Forwards on-screen key presses / toolbar actions to the
/// view-model, which drives the <c>EnigmaNG.Models</c> simulator.</summary>
public partial class LiveModelView : UserControl
{
    public LiveModelView() => InitializeComponent();

    private void OnKeyClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Content: char c } && DataContext is LiveModelViewModel vm)
        {
            vm.PressKey(c);
        }
    }

    private void OnClear(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.Clear();
    }

    private void OnToggleTrace(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.ToggleSignalTrace();
    }

    private void OnToggleExploded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is LiveModelViewModel vm) vm.ToggleExploded();
    }
}