using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Timeline;

/// <summary>
/// Educational Timeline slice view (wireframe 05). The year ruler and the three theatre tracks
/// are laid out year-proportionally on <see cref="Canvas"/> surfaces; markers are built in code
/// so each can be positioned precisely via <see cref="Canvas.SetLeft"/> and made clickable.
/// </summary>
public partial class TimelineView : UserControl
{
    private static readonly IBrush GermanBrush = Brush.Parse("#C62828");
    private static readonly IBrush AsiaBrush = Brush.Parse("#E65100");
    private static readonly IBrush AlliedBrush = Brush.Parse("#1565C0");
    private static readonly IBrush RulerLine = Brush.Parse("#44506080");

    public TimelineView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not TimelineViewModel vm)
        {
            return;
        }

        BuildRuler(vm);
        BuildTrack(vm, GermanTrack, vm.German, GermanBrush);
        BuildTrack(vm, AsiaTrack, vm.AsiaPacific, AsiaBrush);
        BuildTrack(vm, AlliedTrack, vm.Allied, AlliedBrush);
    }

    private void BuildRuler(TimelineViewModel vm)
    {
        RulerCanvas.Children.Clear();
        foreach (var tick in vm.Ticks)
        {
            var line = new Border
            {
                Width = 1,
                Height = 8,
                Background = RulerLine,
            };
            Canvas.SetLeft(line, tick.LeftOffset + 20);
            Canvas.SetTop(line, 16);
            RulerCanvas.Children.Add(line);

            var label = new TextBlock
            {
                Text = tick.Year.ToString(),
                FontSize = 9,
                Opacity = 0.6,
            };
            Canvas.SetLeft(label, tick.LeftOffset + 12);
            Canvas.SetTop(label, 1);
            RulerCanvas.Children.Add(label);
        }
    }

    private static void BuildTrack(TimelineViewModel vm, Canvas canvas, IReadOnlyList<TimelineEvent> events, IBrush color)
    {
        canvas.Children.Clear();

        // Baseline for the track.
        var baseline = new Border
        {
            Height = 2,
            Width = vm.TrackWidth - 40,
            Background = color,
            Opacity = 0.35,
        };
        Canvas.SetLeft(baseline, 20);
        Canvas.SetTop(baseline, 46);
        canvas.Children.Add(baseline);

        foreach (var evt in events)
        {
            var marker = BuildMarker(vm, evt, color);
            Canvas.SetLeft(marker, evt.LeftOffset + 8);
            Canvas.SetTop(marker, 22);
            canvas.Children.Add(marker);
        }
    }

    private static Button BuildMarker(TimelineViewModel vm, TimelineEvent evt, IBrush color)
    {
        var dot = new Ellipse
        {
            Width = 12,
            Height = 12,
            Fill = color,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
        };

        var year = new TextBlock
        {
            Text = evt.Year.ToString(),
            FontSize = 10,
            FontWeight = FontWeight.Bold,
            Foreground = color,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
        };

        var stem = new Border
        {
            Width = 2,
            Height = 14,
            Background = color,
            Opacity = 0.5,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
        };

        var stack = new StackPanel
        {
            Spacing = 2,
            Children = { year, stem, dot },
        };

        var marker = new Button
        {
            Content = stack,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(4),
        };
        ToolTip.SetTip(marker, evt.Title);
        marker.Click += (_, _) => vm.Selected = evt;
        return marker;
    }
}