using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Slices.Timeline;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>Pins the timeline zoom model: track width, ruler density and marker
/// placement all derive from the observable PixelsPerYear scale.</summary>
[Trait("Slice", "Timeline")]
[Trait("Batch", "B6")]
public sealed class TimelineZoomTests
{
    [AvaloniaFact]
    public void TrackWidth_Grows_With_Zoom()
    {
        var vm = new TimelineViewModel();
        var baseWidth = vm.TrackWidth;

        vm.PixelsPerYear = 60;

        Assert.Equal((TimelineViewModel.EndYear - TimelineViewModel.StartYear) * 60 + 60, vm.TrackWidth);
        Assert.True(vm.TrackWidth > baseWidth);
    }

    [AvaloniaFact]
    public void Ruler_Densifies_When_Zoomed_In()
    {
        var vm = new TimelineViewModel();
        Assert.Equal((TimelineViewModel.EndYear - TimelineViewModel.StartYear) / 2 + 1, vm.Ticks.Count);

        vm.PixelsPerYear = 60; // >= 60 → every year

        var yearTicks = TimelineViewModel.EndYear - TimelineViewModel.StartYear + 1;
        Assert.Equal(yearTicks, vm.Ticks.Count);
        Assert.Equal(0, vm.Ticks[0].LeftOffset);
        Assert.Equal((yearTicks - 1) * 60, vm.Ticks[^1].LeftOffset);
    }

    [AvaloniaFact]
    public void Zoom_Is_Clamped()
    {
        var vm = new TimelineViewModel();
        vm.PixelsPerYear = 1000;
        Assert.Equal(TimelineViewModel.MaxPixelsPerYear, vm.PixelsPerYear);

        vm.PixelsPerYear = 1;
        Assert.Equal(TimelineViewModel.MinPixelsPerYear, vm.PixelsPerYear);
    }
}
