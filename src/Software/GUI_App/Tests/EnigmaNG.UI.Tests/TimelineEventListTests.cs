using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using ThePinkMile.Enigmatic.Slices.Timeline;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// UX audit N-3: the Timeline's canvas markers were click-only, so keyboard-only and
/// switch-access visitors could not select or read any event. The fix adds a compact
/// event ListBox rail (the Map slice's LOCATIONS pattern) bound two-way to
/// <see cref="TimelineViewModel.Selected"/>, plus automation names on the markers.
/// These tests cover the list's filter/sort contract and the list↔canvas selection sync.
/// </summary>
[Trait("Slice", "Timeline")]
[Trait("Batch", "B6")]
public sealed class TimelineEventListTests
{
    private static (TimelineView View, TimelineViewModel Vm, Window Window) ShowView()
    {
        var vm = new TimelineViewModel();
        var view = new TimelineView { DataContext = vm };
        var window = new Window { Content = view, Width = 1280, Height = 720 };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return (view, vm, window);
    }

    [AvaloniaFact]
    public void VisibleEventList_Is_Year_Ordered_And_Follows_Theatre_Filters()
    {
        var vm = new TimelineViewModel();

        var all = vm.VisibleEventList;
        Assert.Equal(vm.German.Count + vm.AsiaPacific.Count + vm.Allied.Count, all.Count);
        Assert.True(all.Zip(all.Skip(1), (a, b) => a.Year <= b.Year).All(ok => ok),
            "the list must be year-ordered for predictable arrow-key browsing");

        vm.ShowGerman = false;
        Assert.DoesNotContain(vm.German[0], vm.VisibleEventList);
        Assert.Equal(vm.AsiaPacific.Count + vm.Allied.Count, vm.VisibleEventList.Count);

        vm.ShowAsiaPacific = false;
        vm.ShowAllied = false;
        Assert.Empty(vm.VisibleEventList);

        vm.ShowAllTheatres();
        Assert.Equal(all.Count, vm.VisibleEventList.Count);
    }

    [AvaloniaFact]
    public void Filtering_Out_The_Selected_Events_Track_Falls_Back_To_First_Visible()
    {
        var vm = new TimelineViewModel();

        // Map-slice pattern: the selection stays meaningful when its track is filtered out.
        vm.Selected = vm.German[0];
        vm.ShowGerman = false;
        Assert.NotNull(vm.Selected);
        Assert.Contains(vm.Selected, vm.VisibleEventList);

        // With no tracks left there is nothing to fall back to — the selection clears.
        vm.ShowAsiaPacific = false;
        vm.ShowAllied = false;
        Assert.Null(vm.Selected);
        Assert.False(vm.HasSelection);
    }

    [AvaloniaFact]
    public void Event_List_Binds_The_Visible_Events_And_Selection_Syncs_Both_Ways()
    {
        var (view, vm, window) = ShowView();
        try
        {
            var list = view.GetLogicalDescendants()
                .OfType<ListBox>()
                .Single(l => l.Name == "EventList");
            Assert.Equal(vm.VisibleEventList, list.ItemsSource); // bound to the filtered event set
            Assert.Null(list.SelectedItem); // timeline starts with nothing selected

            // Canvas → list: selecting a marker highlights it in the list.
            var evt = vm.Allied[0];
            vm.Selected = evt;
            Dispatcher.UIThread.RunJobs();
            Assert.Same(evt, list.SelectedItem);

            // List → canvas: keyboard/list selection drives vm.Selected (detail pane + marker).
            var other = vm.German.Last();
            list.SelectedItem = other;
            Dispatcher.UIThread.RunJobs();
            Assert.Same(other, vm.Selected);
            Assert.True(vm.HasSelection);

            // Deselecting from either side clears the other.
            vm.Selected = null;
            Dispatcher.UIThread.RunJobs();
            Assert.Null(list.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Event_List_Is_Focusable_And_Markers_Carry_Automation_Names()
    {
        var (view, vm, window) = ShowView();
        try
        {
            var list = view.GetLogicalDescendants()
                .OfType<ListBox>()
                .Single(l => l.Name == "EventList");

            // The list itself is keyboard focusable (a Canvas of shapes never was).
            Assert.True(list.Focusable);

            // Every canvas marker now names itself for screen readers (audit N-3 note).
            var markers = view.GetLogicalDescendants()
                .OfType<Button>()
                .Where(b => b.Content is StackPanel)
                .ToList();
            Assert.NotEmpty(markers);
            Assert.All(markers, m =>
                Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(m))));
        }
        finally
        {
            window.Close();
        }
    }
}
