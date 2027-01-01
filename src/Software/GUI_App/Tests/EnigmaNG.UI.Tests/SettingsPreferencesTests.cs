using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Layout;
using Avalonia.Media;
using ThePinkMile.Enigmatic.Slices.Settings;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Pins the Settings slice additions: the accessibility text-scale preference store
/// (default behaviour, change notification, JSON persistence seam, window-level applier)
/// and the CycloneDX-generated dependencies &amp; licenses table data.
/// </summary>
[Trait("Slice", "Chrome")]
[Trait("Batch", "B2")]
public sealed class SettingsPreferencesTests : IDisposable
{
    public SettingsPreferencesTests()
    {
        // Isolate each test from persisted/inherited preference state.
        UiSettingsStore.Current = UiTextScale.Default;
    }

    public void Dispose() => UiSettingsStore.Current = UiTextScale.Default;

    [AvaloniaFact]
    public void Default_Text_Scale_Keeps_Current_Behaviour()
    {
        Assert.Equal(UiTextScale.Default, UiSettingsStore.Current);
        Assert.Equal(1.0, UiSettingsStore.ScaleFactor);
        Assert.Contains(UiTextScale.Default, UiSettingsStore.Options);
        Assert.Equal(4, UiSettingsStore.Options.Count);
    }

    [AvaloniaFact]
    public void Changing_Text_Scale_Raises_Changed_And_Rescales()
    {
        var raised = 0;
        void Handler() => raised++;
        UiSettingsStore.Changed += Handler;
        try
        {
            UiSettingsStore.Current = UiTextScale.XLarge;
            Assert.Equal(1, raised);
            Assert.Equal(1.5, UiSettingsStore.ScaleFactor);

            UiSettingsStore.Current = UiTextScale.XLarge; // no-op: no second event
            Assert.Equal(1, raised);
        }
        finally
        {
            UiSettingsStore.Changed -= Handler;
        }
    }

    [AvaloniaFact]
    public void Text_Scale_Persists_Through_The_Json_Store_Seam()
    {
        var path = Path.Combine(Path.GetTempPath(), $"enigmatic-ui-settings-{Guid.NewGuid():N}.json");
        try
        {
            UiSettingsStore.Current = UiTextScale.Large;
            UiSettingsStore.SaveTo(path);
            Assert.True(File.Exists(path));

            // Simulate a fresh process: the store must round-trip through the file.
            UiSettingsStore.Current = UiTextScale.Default;
            UiSettingsStore.LoadFrom(path);
            Assert.Equal(UiTextScale.Large, UiSettingsStore.Current);

            // A corrupt/absent file must leave the current value untouched.
            UiSettingsStore.Current = UiTextScale.Default;
            UiSettingsStore.LoadFrom(Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.json"));
            Assert.Equal(UiTextScale.Default, UiSettingsStore.Current);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AvaloniaFact]
    public void Applier_Scales_Window_Content_And_Removes_Transform_At_Default()
    {
        var grid = new Grid();
        var window = new Window { Content = grid };
        TextScaleApplier.Attach(window);

        // Default: content is untouched — no wrapper, no transform.
        Assert.Same(grid, window.Content);

        UiSettingsStore.Current = UiTextScale.Large;
        var host = Assert.IsType<LayoutTransformControl>(window.Content);
        Assert.Same(grid, host.Child);
        var transform = Assert.IsType<ScaleTransform>(host.LayoutTransform);
        Assert.Equal(1.25, transform.ScaleX);
        Assert.Equal(1.25, transform.ScaleY);

        UiSettingsStore.Current = UiTextScale.Default;
        Assert.Same(grid, window.Content); // unwrapped again
    }

    [AvaloniaFact]
    public void Settings_View_Model_Exposes_Text_Scale_And_Dependencies()
    {
        var vm = new SettingsViewModel();

        Assert.Equal(UiTextScale.Default, vm.TextScale);
        Assert.Same(UiSettingsStore.Options, vm.TextScaleOptions);

        vm.TextScale = UiTextScale.Small;
        Assert.Equal(UiTextScale.Small, UiSettingsStore.Current);
        Assert.Equal(UiTextScale.Small, vm.TextScale);

        vm.ResetToDefaults();
        Assert.Equal(UiTextScale.Default, vm.TextScale);

        // CycloneDX snapshot: the shipped application dependencies, sorted, with licenses.
        Assert.NotEmpty(vm.Dependencies);
        Assert.Contains(vm.Dependencies, d => d.Name == "Avalonia" && d.License == "MIT");
        Assert.All(vm.Dependencies, d =>
        {
            Assert.NotEmpty(d.Name);
            Assert.NotEmpty(d.Version);
            Assert.NotEmpty(d.License);
            Assert.StartsWith("https://", d.LicenseUrl);
        });
        Assert.Equal(
            vm.Dependencies.Select(d => d.Name).OrderBy(n => n, StringComparer.OrdinalIgnoreCase),
            vm.Dependencies.Select(d => d.Name));
    }
}
