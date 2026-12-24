using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ThePinkMile.Enigmatic.Slices.Topics;

/// <summary>Educational Topics ("Learn") slice view: reading card left, topic rail right.
/// Related-link chips forward activation to the view-model, which hands them to the
/// shell's <see cref="TopicsViewModel.RelatedLinkActivation"/> hook once navigation is
/// wired (the shell slice registration is owned by the coordinator/Jordan).</summary>
public partial class TopicsView : UserControl
{
    public TopicsView()
    {
        InitializeComponent();
    }

    private void OnLinkChipClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Content.TopicLink link } && DataContext is TopicsViewModel vm)
        {
            vm.ActivateRelatedLink(link);
        }
    }
}