using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.Slices.Map;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Owner ruling 2027-01-01 (location research fix wave): map pins must come from
/// the canonical location registry (src\Data\locations.json — the same file the
/// ContentApi seed loader upserts MachineLocation rows from), not from hardcoded
/// constants. These tests pin the convergence: every curated pin's coordinates
/// equal its registry entry, the Midway −177.38-style hardcodes are gone, and the
/// registry carries verification status (Verified/Approximate/Unverified) for the
/// future UI chip.
/// </summary>
[Trait("Slice", "Map")]
[Trait("Batch", "B5")]
public class MapRegistryConvergenceTests
{
    /// <summary>Curated pin display name → registry slug (the Map slice's display curation).</summary>
    private static readonly (string PinName, string Slug)[] CuratedPins =
    [
        ("Bletchley Park", "bletchley-park"),
        ("Berlin", "berlin"),
        ("Warsaw", "warsaw"),
        ("Paris", "paris"),
        ("Moscow", "moscow"),
        ("Rome", "rome"),
        ("Cairo", "cairo"),
        ("Gleiwitz", "gliwice"),
        ("Lorient", "lorient"),
        ("London", "london"),
        ("Cambridge", "cambridge"),
        ("Bydgoszcz", "bydgoszcz"),
        ("Cape Matapan", "cape-matapan"),
        ("Dollis Hill", "dollis-hill"),
        ("Washington, D.C.", "washington-dc"),
        ("Tokyo", "tokyo"),
        ("Midway Atoll", "midway-atoll"),
        ("Bern", "bern"),
        ("Madrid", "madrid"),
    ];

    [AvaloniaFact]
    public void Every_Curated_Pin_Takes_Its_Coordinates_From_The_Registry()
    {
        var vm = new MapViewModel();
        foreach (var (pinName, slug) in CuratedPins)
        {
            var pin = vm.Locations.First(l => l.Name == pinName);
            var registry = GeoRegistry.Get(slug);
            Assert.Equal(registry.Latitude, pin.Latitude);
            Assert.Equal(registry.Longitude, pin.Longitude);
        }
    }

    [AvaloniaFact]
    public void Midway_Pin_Is_The_Registry_Value_Not_The_Hardcoded_Constant()
    {
        // Regression: the app once carried a hardcoded −177.38 while the corpus said
        // −178.5 (itself ~100 km off). Both sources of truth are gone; the pin rides
        // the registry value.
        var vm = new MapViewModel();
        var midway = vm.Locations.First(l => l.Name == "Midway Atoll");
        Assert.Equal(-177.3679, midway.Longitude, 4);
        Assert.NotEqual(-177.38, midway.Longitude, 4);
        Assert.Equal(28.2337, midway.Latitude, 4);
    }

    [AvaloniaFact]
    public void Cape_Matapan_Pin_Is_The_Verified_Registry_Point()
    {
        // The curated pin previously carried 34.90/22.40 (~165 km south of the real
        // cape); convergence onto the registry fixes it.
        var vm = new MapViewModel();
        var matapan = vm.Locations.First(l => l.Name == "Cape Matapan");
        Assert.Equal(36.3855, matapan.Latitude, 4);
        Assert.Equal(22.4831, matapan.Longitude, 4);
    }

    [AvaloniaFact]
    public void Registry_Covers_Core_Places_With_Verification_Status()
    {
        Assert.True(GeoRegistry.Count >= 95, $"registry has {GeoRegistry.Count} entries; expected the full research-wave set");

        var bletchley = GeoRegistry.Get("bletchley-park");
        Assert.Equal("Bletchley Park, Buckinghamshire", bletchley.Name);
        Assert.Equal(51.9975, bletchley.Latitude, 4);
        Assert.Equal("Verified", bletchley.Verification);

        // Unverifiable sites are MARKED, not guessed (owner ruling: UI chip later).
        Assert.Equal("Unverified", GeoRegistry.Get("sponheim-abbey").Verification);
        Assert.Equal("Unverified", GeoRegistry.Get("oleksandrivka").Verification);
        Assert.Equal("Unverified", GeoRegistry.Get("naval-communications-annex").Verification);
        Assert.Equal("Approximate", GeoRegistry.Get("gaul").Verification);
        Assert.Equal("Approximate", GeoRegistry.Get("southern-baltic").Verification);
        Assert.Equal("Approximate", GeoRegistry.Get("arlington-hall").Verification);
    }

    [AvaloniaFact]
    public void Unknown_Slug_Throws_Instead_Of_Falling_Back_To_A_Constant()
    {
        Assert.Throws<InvalidOperationException>(() => GeoRegistry.Get("no-such-place"));
    }
}