using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThePinkMile.Enigmatic.Slices.Profiles;
using AvaloniaContentPresenter = Avalonia.Controls.Presenters.ContentPresenter;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner feedback C2 + C3 (2026-12-31, Profiles slice):
/// C2 — the search box must filter on profile NAMES only (matching role/biography text
/// made the filter feel arbitrary: "only finds relevant content after 3 characters");
/// C3 — the selected profile must be highlighted in the right-hand selection list.
/// </summary>
[Trait("Slice", "Profiles")]
[Trait("Batch", "B7")]
public sealed class ProfilesSearchHighlightTests
{
    [AvaloniaFact]
    public void Search_Filters_On_Name_From_The_First_Character()
    {
        var vm = new ProfilesViewModel();

        // Single character must already filter (no minimum-length quirk).
        vm.SearchText = "a";
        var single = vm.FilteredProfiles;
        Assert.NotEmpty(single);
        Assert.All(single, p =>
            Assert.Contains("a", p.Name, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(
            vm.Profiles.Count(p => p.Name.Contains("a", StringComparison.OrdinalIgnoreCase)),
            single.Count);
    }

    [AvaloniaFact]
    public void Search_Does_Not_Match_Role_Or_Biography_Text()
    {
        var vm = new ProfilesViewModel();

        // A distinctive role token that appears in no profile name must return nothing.
        var roleOnly = vm.Profiles
            .SelectMany(p => p.Role.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .FirstOrDefault(token => token.Length > 4 &&
                !vm.Profiles.Any(p => p.Name.Contains(token, StringComparison.OrdinalIgnoreCase)));
        if (roleOnly is not null)
        {
            vm.SearchText = roleOnly;
            Assert.Empty(vm.FilteredProfiles);
        }

        // A distinctive biography word that appears in no name must return nothing.
        var bioOnly = vm.Profiles
            .SelectMany(p => p.Bio.Select(b => b.Text))
            .SelectMany(text => text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Select(token => new string(token.Where(char.IsLetter).ToArray()))
            .FirstOrDefault(token => token.Length > 8 &&
                !vm.Profiles.Any(p => p.Name.Contains(token, StringComparison.OrdinalIgnoreCase)));
        if (bioOnly is not null)
        {
            vm.SearchText = bioOnly;
            Assert.Empty(vm.FilteredProfiles);
        }
    }

    [AvaloniaFact]
    public void Selected_Profile_Is_Highlighted_In_The_List_Rail()
    {
        var app = Application.Current!;
        var highlight = (Brush)app.FindResource("ChipCheckedBg")!;
        var expected = Assert.IsAssignableFrom<ISolidColorBrush>(highlight);

        var vm = new ProfilesViewModel();
        var target = vm.Profiles[2];
        vm.Selected = target;

        var view = new ProfilesView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 800 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            view.Measure(new Size(1280, 800));
            view.Arrange(new Rect(0, 0, 1280, 800));
            Dispatcher.UIThread.RunJobs();

            var list = view.GetVisualDescendants().OfType<ListBox>().Single();
            var selected = (ListBoxItem)list.ContainerFromItem(target)!;
            Assert.NotNull(selected);

            var other = vm.Profiles[0];
            var unselected = (ListBoxItem)list.ContainerFromItem(other)!;

            // The highlight must be painted: either the item container itself or its
            // ContentPresenter part carries the checked-chip fill.
            var selectedPainted =
                Matches(selected.Background, expected) ||
                selected.GetVisualDescendants().OfType<AvaloniaContentPresenter>()
                    .Any(cp => Matches(cp.Background, expected));
            Assert.True(selectedPainted,
                $"selected profile must show the highlight fill (item bg {selected.Background})");

            var otherPainted =
                Matches(unselected.Background, expected) ||
                unselected.GetVisualDescendants().OfType<AvaloniaContentPresenter>()
                    .Any(cp => Matches(cp.Background, expected));
            Assert.False(otherPainted, "unselected profiles must not carry the highlight fill");
        }
        finally
        {
            window.Close();
        }
    }

    private static bool Matches(IBrush? brush, ISolidColorBrush expected) =>
        brush is ISolidColorBrush solid && solid.Color == expected.Color;
}
