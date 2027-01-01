using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Slices.Profiles;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Pins the runtime content integration for the Profiles slice: the embedded
/// profiles.json (generated from src\Data by Content/generate_profiles.py) must
/// load, carry full biographies, and honour the manifest's licence exclusions.
/// </summary>
[Trait("Slice", "Profiles")]
[Trait("Batch", "B7")]
public sealed class ProfilesLibraryTests
{
    [AvaloniaFact]
    public void Profiles_Load_From_Content_Library_With_Full_Biographies()
    {
        var vm = new ProfilesViewModel();

        // 36: the library grew with the Oliver Strachey profile (content-library commit).
        Assert.Equal(36, vm.Profiles.Count);
        Assert.All(vm.Profiles, p =>
        {
            Assert.NotEmpty(p.Name);
            Assert.NotEmpty(p.Bio);
            Assert.All(p.Bio, b => Assert.NotEmpty(b.Text));
        });
    }

    [AvaloniaFact]
    public void Known_Figures_Carry_Portraits_And_Disputed_Assets_Are_Excluded()
    {
        var vm = new ProfilesViewModel();

        var turing = vm.Profiles.Single(p => p.Name.Contains("Turing"));
        Assert.Equal("alan-turing.jpg", turing.Image);
        Assert.Contains(vm.Profiles, p => p.Name.Contains("Rejewski"));

        // gustave-bertrand.jpg is barred by the image manifest (disputed copyright).
        Assert.DoesNotContain(vm.Profiles, p => p.Image == "gustave-bertrand.jpg");
    }
}
