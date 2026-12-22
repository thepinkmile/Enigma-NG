using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace GUI_App.Views;

public partial class MainWindow : Window
{
    public MainWindow() => AvaloniaXamlLoader.Load(this);
}