using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ThePinkMile.Enigmatic.Slices.Settings;

/// <summary>
/// User-selectable UI text scale (Settings → Display → Text size). Accessibility control:
/// enlarges all on-screen text for readability. <see cref="Default"/> keeps the current
/// behaviour exactly (scale factor 1.0, no layout transform applied).
/// </summary>
public enum UiTextScale
{
    Small,
    Default,
    Large,
    XLarge,
}

/// <summary>
/// App-wide text-scale preference store. Follows the existing settings pattern
/// (<see cref="Hardware.HardwareConnectionSettings.Instance"/>, <c>MotionPreference</c>):
/// a process-wide static edited live from <see cref="SettingsViewModel"/>. Unlike those, the
/// text scale is additionally persisted to a small JSON file under the per-user application
/// data folder so the choice survives restarts; <see cref="SaveTo"/>/<see cref="LoadFrom"/>
/// accept an explicit path so the persistence seam is unit-testable.
/// </summary>
public static class UiSettingsStore
{
    private static UiTextScale _current = UiTextScale.Default;

    /// <summary>Current text scale; setting it applies the scale, raises <see cref="Changed"/>
    /// and persists the choice.</summary>
    public static UiTextScale Current
    {
        get => _current;
        set
        {
            if (_current == value)
            {
                return;
            }
            _current = value;
            Changed?.Invoke();
            try
            {
                SaveTo(DefaultPath);
            }
            catch (IOException)
            {
                // A read-only or missing profile folder must never break the app; the choice
                // still applies for this session.
            }
        }
    }

    /// <summary>Raised after <see cref="Current"/> changes (UI applier + view-model refresh).</summary>
    public static event Action? Changed;

    /// <summary>Rendered scale factor for the current choice.</summary>
    public static double ScaleFactor => _current switch
    {
        UiTextScale.Small => 0.9,
        UiTextScale.Large => 1.25,
        UiTextScale.XLarge => 1.5,
        _ => 1.0,
    };

    /// <summary>All selectable values, in menu order.</summary>
    public static IReadOnlyList<UiTextScale> Options { get; } =
    [
        UiTextScale.Small,
        UiTextScale.Default,
        UiTextScale.Large,
        UiTextScale.XLarge,
    ];

    /// <summary>Default persistence location: %LOCALAPPDATA%\Enigmatic\ui-settings.json
    /// (%APPDATA% on platforms without a LocalApplicationData folder).</summary>
    public static string DefaultPath
    {
        get
        {
            var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(root))
            {
                root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            }
            return Path.Combine(root, "Enigmatic", "ui-settings.json");
        }
    }

    /// <summary>Loads the persisted choice (no-op when the file is absent or unreadable).</summary>
    public static void Load() => LoadFrom(DefaultPath);

    /// <summary>Persists the current choice, creating the folder if needed.</summary>
    public static void Save() => SaveTo(DefaultPath);

    /// <summary>Persistence seam: reads <c>uiTextScale</c> from an explicit file path.
    /// Missing/corrupt files leave the current value untouched.</summary>
    public static void LoadFrom(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return;
            }
            using var stream = File.OpenRead(path);
            var doc = JsonSerializer.Deserialize<UiSettingsFile>(stream);
            if (doc?.UiTextScale is { } scale && Enum.IsDefined(scale))
            {
                _current = scale;
            }
        }
        catch (IOException)
        {
            // Corrupt/unreadable store: fall back to the in-memory default.
        }
        catch (JsonException)
        {
        }
    }

    /// <summary>Persistence seam: writes the current choice to an explicit file path.</summary>
    public static void SaveTo(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
        File.WriteAllText(path, JsonSerializer.Serialize(
            new UiSettingsFile { UiTextScale = _current },
            new JsonSerializerOptions { WriteIndented = true }));
    }

    private sealed class UiSettingsFile
    {
        [JsonPropertyName("uiTextScale")]
        public UiTextScale UiTextScale { get; init; }
    }
}

/// <summary>
/// Applies <see cref="UiSettingsStore"/> app-wide with the smallest possible blast radius:
/// a single <see cref="LayoutTransform"/> on the main window's root content scales the whole
/// visual tree (text included) without touching any slice's XAML — the views set explicit
/// local FontSize values everywhere, so resource keys or FontSize inheritance could not
/// reach them. At <see cref="UiTextScale.Default"/> the transform is removed entirely, so
/// the default rendering path is bit-identical to today.
/// </summary>
public static class TextScaleApplier
{
    private static ScaleTransform? _transform;
    private static Window? _window;
    private static LayoutTransformControl? _host;
    private static object? _originalContent;

    /// <summary>Attaches the scaling transform to the window's current content and keeps it
    /// in sync with <see cref="UiSettingsStore"/>. Called once from the composition root.</summary>
    public static void Attach(Window window)
    {
        _window = window;
        Apply();
        UiSettingsStore.Changed += Apply;
    }

    private static void Apply()
    {
        if (_window?.Content is not Control content)
        {
            return;
        }

        if (content is not Control control)
        {
            return;
        }

        var factor = UiSettingsStore.ScaleFactor;
        if (Math.Abs(factor - 1.0) < 0.001)
        {
            // Default: unwrap back to the original content — no transform anywhere, so the
            // default rendering path is exactly today's behaviour.
            if (_host is not null && _originalContent is not null)
            {
                _window.Content = _originalContent;
                _host.Child = null;
                _host = null;
                _originalContent = null;
            }
            _transform = null;
            return;
        }

        if (_host is null)
        {
            _originalContent = _window.Content;
            _host = new LayoutTransformControl();
            _window.Content = _host;
        }
        _host.Child = control;

        _transform ??= new ScaleTransform();
        _transform.ScaleX = factor;
        _transform.ScaleY = factor;
        _host.LayoutTransform = _transform;
    }
}