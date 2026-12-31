using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace ThePinkMile.Enigmatic.Shell;

/// <summary>Application shell: collapsible nav rail, header, content host and status bar.
/// Screens are stand-alone vertical slices resolved via DataTemplates.
/// When the rail is collapsed, hovering or clicking a section header opens a flyout
/// listing that section's sub-items (same look as the expanded rail sub-nav). While
/// the rail is expanded the flyouts are detached, so the section headers keep their
/// original inline sub-nav toggle behaviour.</summary>
public partial class MainWindow : Window
{
    /// <summary>Grace period before a hover flyout closes, so the pointer can travel
    /// from the rail icon into the flyout without it disappearing.</summary>
    private static readonly TimeSpan FlyoutDismissDelay = TimeSpan.FromMilliseconds(600);

    private readonly ShellViewModel _shell;

    /// <summary>Section-header buttons that own a collapsed-rail flyout, mapped to the
    /// flyout so it can be re-attached whenever the rail collapses again.</summary>
    private readonly Dictionary<Button, FlyoutBase> _railFlyouts = new();

    private DispatcherTimer? _flyoutDismissTimer;

    /// <summary>True while the pointer rests inside an open flyout's content.</summary>
    private bool _flyoutContentHovered;

    /// <summary>Guards against pointer-event re-entry while flyouts are being hidden:
    /// hiding a popup can synthesise enter/exit events on the trigger buttons, which
    /// otherwise re-opens the flyout and produces the hover blink (owner feedback).</summary>
    private bool _isHidingFlyouts;

    /// <summary>Last known pointer position (view coordinates), used to decide whether
    /// the pointer still rests on an open flyout's trigger when the dismiss timer fires.</summary>
    private Point _lastPointerViewPosition;

    public MainWindow(ShellViewModel shell)
    {
        _shell = shell;
        InitializeComponent();
        DataContext = shell;

        CaptureRailFlyouts();
        _shell.PropertyChanged += OnShellPropertyChanged;
        ApplyRailFlyoutAvailability();

        // Splash → hardware detection → dashboard (or No-Hardware educational mode).
        _ = shell.InitializeAsync();
    }

    // ============ Collapsed-rail flyout plumbing ============

    private void CaptureRailFlyouts()
    {
        foreach (var button in this.GetLogicalDescendants().OfType<Button>())
        {
            if (button.Flyout is { } flyout)
            {
                _railFlyouts[button] = flyout;
            }
        }

        ConfigureFlyoutHoverPassThrough();
    }

    /// <summary>
    /// Owner feedback A5 (2026-12-31): while a rail flyout is open its light-dismiss
    /// overlay swallowed pointer moves over the rest of the rail, so hovering the
    /// *other* section header never raised PointerEntered and the flyout could only be
    /// switched with a click. Letting the other header sit in the flyout's input
    /// pass-through path restores hover-intent switching (OnRailPointerEntered →
    /// ShowRailFlyout); outside clicks likewise pass through to whatever is
    /// underneath instead of being eaten by the dismiss overlay.
    /// </summary>
    private void ConfigureFlyoutHoverPassThrough()
    {
        foreach (var (button, flyout) in _railFlyouts)
        {
            if (flyout is not Flyout railFlyout)
            {
                continue;
            }

            railFlyout.OverlayInputPassThroughElement =
                _railFlyouts.Keys.FirstOrDefault(other => !ReferenceEquals(other, button));
            railFlyout.OverlayDismissEventPassThrough = true;
        }
    }

    private void OnShellPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ShellViewModel.IsRailExpanded))
        {
            ApplyRailFlyoutAvailability();
        }
    }

    /// <summary>Flyouts exist only while the rail is collapsed; expanded-rail clicks
    /// must keep toggling the inline sub-nav instead of popping a flyout.</summary>
    private void ApplyRailFlyoutAvailability()
    {
        foreach (var (button, flyout) in _railFlyouts)
        {
            button.Flyout = _shell.IsRailExpanded ? null : flyout;
        }
    }

    /// <summary>Opens a section's flyout when the rail is collapsed (hover or click).</summary>
    private void OnRailPointerEntered(object? sender, PointerEventArgs e)
    {
        if (_isHidingFlyouts || _shell.IsRailExpanded || sender is not Button button)
        {
            return;
        }

        _lastPointerViewPosition = e.GetPosition(this);
        _flyoutDismissTimer?.Stop();
        ShowRailFlyout(button);
    }

    /// <summary>Schedules a short-delay close so the pointer can move into the flyout.</summary>
    private void OnRailPointerExited(object? sender, PointerEventArgs e)
    {
        if (_isHidingFlyouts || _shell.IsRailExpanded)
        {
            return;
        }

        _lastPointerViewPosition = e.GetPosition(this);
        ScheduleFlyoutDismiss();
    }

    /// <summary>Opens one section's flyout, closing any other open flyout first so only
    /// one sub-menu is ever visible (the collapsed-rail counterpart of the expanded-rail
    /// accordion; overlapping popups were a source of hover thrash).</summary>
    private void ShowRailFlyout(Button button)
    {
        _flyoutContentHovered = false;
        foreach (var (other, openFlyout) in _railFlyouts)
        {
            if (!ReferenceEquals(other, button) && openFlyout is PopupFlyoutBase { IsOpen: true } siblingFlyout)
            {
                siblingFlyout.Hide();
            }
        }

        if (button.Flyout is PopupFlyoutBase { IsOpen: false } popupFlyout)
        {
            popupFlyout.ShowAt(button);
        }
    }

    private void ScheduleFlyoutDismiss()
    {
        _flyoutDismissTimer ??= new DispatcherTimer { Interval = FlyoutDismissDelay };
        _flyoutDismissTimer.Tick -= OnFlyoutDismissTick;
        _flyoutDismissTimer.Tick += OnFlyoutDismissTick;
        _flyoutDismissTimer.Stop();
        _flyoutDismissTimer.Start();
    }

    /// <summary>Pointer entered the flyout itself: cancel the pending dismiss.</summary>
    private void OnRailFlyoutHover(object? sender, PointerEventArgs e)
    {
        _flyoutContentHovered = true;
        _flyoutDismissTimer?.Stop();
    }

    /// <summary>Pointer left the flyout content: resume the dismiss countdown.</summary>
    private void OnRailFlyoutPointerExited(object? sender, PointerEventArgs e)
    {
        _flyoutContentHovered = false;
        ScheduleFlyoutDismiss();
    }

    private void OnFlyoutDismissTick(object? sender, EventArgs e)
    {
        _flyoutDismissTimer?.Stop();

        // Hover-blink fix: the flyout's popup overlay steals pointer state from the
        // trigger button, so a PointerExited fires even while the pointer physically
        // rests on the button. Without this check the flyout closes, the overlay
        // disappears, the button re-registers the hover and re-opens the flyout —
        // the visible blink loop. Keep the flyout open while the pointer still rests
        // on its trigger or inside the flyout content.
        if (_flyoutContentHovered || IsPointerOverOpenFlyoutTrigger())
        {
            return;
        }

        CloseRailFlyouts();
    }

    private bool IsPointerOverOpenFlyoutTrigger()
    {
        foreach (var (button, flyout) in _railFlyouts)
        {
            if (flyout is not { IsOpen: true })
            {
                continue;
            }

            var origin = button.TranslatePoint(new Point(), this);
            if (origin is { } point && new Rect(point, button.Bounds.Size).Contains(_lastPointerViewPosition))
            {
                return true;
            }
        }

        return false;
    }

    private void CloseRailFlyouts()
    {
        _flyoutDismissTimer?.Stop();
        _isHidingFlyouts = true;
        try
        {
            foreach (var (button, flyout) in _railFlyouts)
            {
                if (flyout is PopupFlyoutBase { IsOpen: true } popupFlyout)
                {
                    popupFlyout.Hide();
                }
            }

            _flyoutContentHovered = false;
        }
        finally
        {
            _isHidingFlyouts = false;
        }
    }

    // ============ Rail navigation ============

    private void OnToggleRail(object? sender, RoutedEventArgs e) =>
        _shell.IsRailExpanded = !_shell.IsRailExpanded;

    private void OnToggleHardware(object? sender, RoutedEventArgs e)
    {
        // Collapsed rail: the flyout carries the sub-menu, so a click opens it instead
        // of toggling the (hidden) inline sub-nav.
        if (sender is Button button && !_shell.IsRailExpanded)
        {
            _flyoutDismissTimer?.Stop();
            ShowRailFlyout(button);
            return;
        }

        _shell.HardwareSectionOpen = !_shell.HardwareSectionOpen;
    }

    private void OnToggleEducational(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && !_shell.IsRailExpanded)
        {
            _flyoutDismissTimer?.Stop();
            ShowRailFlyout(button);
            return;
        }

        _shell.EducationalSectionOpen = !_shell.EducationalSectionOpen;
    }

    private void OnNavDashboard(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Dashboard);

    private void OnNavHistory(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.History); CloseRailFlyouts(); }

    private void OnNavConfiguration(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Configuration); CloseRailFlyouts(); }

    private void OnNavLiveModel(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.LiveModel); CloseRailFlyouts(); }

    private void OnNavCustom(object? sender, RoutedEventArgs e)
    {
        // Custom mode is the Configuration screen with the custom sub-mode selected (M4).
        _shell.Navigate(SliceId.Configuration);
        CloseRailFlyouts();
    }

    private void OnNavTimeline(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Timeline); CloseRailFlyouts(); }

    private void OnNavMap(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Map); CloseRailFlyouts(); }

    private void OnNavProfiles(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Profiles); CloseRailFlyouts(); }

    private void OnNavConfigurations(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Configurations); CloseRailFlyouts(); }

    private void OnNavTopics(object? sender, RoutedEventArgs e) { _shell.Navigate(SliceId.Topics); CloseRailFlyouts(); }

    /// <summary>Saved-configuration item in the expanded Hardware rail: opens Hardware
    /// Configuration with that configuration selected (wireframe 00-app-shell).</summary>
    private void OnNavSavedConfig(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: SavedConfigurationItem item })
        {
            _shell.OpenSavedConfiguration(item);
        }

        CloseRailFlyouts();
    }

    private void OnNavSettings(object? sender, RoutedEventArgs e) => _shell.Navigate(SliceId.Settings);
}