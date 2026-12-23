using ThePinkMile.Enigmatic.Models;
using Xunit;

namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Pins the library-sourced historical machine variants (M4 naval, Zählwerk A28,
/// K Railway) and their catalog definitions: registration, pipeline shape and
/// reflector reciprocity through the real simulator.
/// </summary>
public sealed class HistoricalMachinesTests
{
    private static VariantRegistry Registry { get; } = VariantRegistry.CreateWithBuiltIns();

    [Theory]
    [InlineData("enigma-m4-naval")]
    [InlineData("enigma-m3-naval")]
    [InlineData("enigma-kd")]
    [InlineData("enigma-k-swiss")]
    [InlineData("enigma-t-tirpitz")]
    [InlineData("enigma-zaehlwerk-a28")]
    [InlineData("enigma-k-railway")]
    public void New_Variants_Are_Registered(string variantId)
    {
        Assert.NotNull(Registry.Find(variantId));
    }

    [Theory]
    [InlineData("enigma-m4-naval", 4)]
    [InlineData("enigma-m3-naval", 3)]
    [InlineData("enigma-g-abwehr", 3)]
    [InlineData("enigma-d-commercial", 3)]
    [InlineData("enigma-k-commercial", 3)]
    [InlineData("enigma-kd", 3)]
    [InlineData("enigma-k-swiss", 3)]
    [InlineData("enigma-t-tirpitz", 8)]
    [InlineData("enigma-zaehlwerk-a28", 3)]
    [InlineData("enigma-k-railway", 3)]
    public void Catalog_Definitions_Build_Reciprocal_Simulators(string definitionId, int expectedRotorStages)
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == definitionId);
        Assert.Equal(expectedRotorStages, definition.Stages.Count(s => s.Kind == MachineStageKind.Rotor));

        var simulator = ConfigurationLoader.BuildSimulator(definition, Registry);
        var cipher = simulator.ExecuteText("AAAAA");
        Assert.Equal(5, cipher.Length);

        // Reflector machines are self-reciprocal: re-enciphering the cipher restores plain.
        // A FRESH simulator is required — the first one's rotors have advanced past position 0.
        var fresh = ConfigurationLoader.BuildSimulator(definition, Registry);
        Assert.Equal("AAAAA", fresh.ExecuteText(cipher));
    }

    [Fact]
    public void Abwehr_G_Has_No_Plugboard_Stage()
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == "enigma-g-abwehr");
        Assert.DoesNotContain(definition.Stages, s => s.Kind == MachineStageKind.Plugboard);
    }

    [Theory]
    [InlineData("enigma-d-commercial")]
    [InlineData("enigma-k-commercial")]
    public void Commercial_D_and_K_Have_No_Plugboard_Stage(string definitionId)
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == definitionId);
        Assert.DoesNotContain(definition.Stages, s => s.Kind == MachineStageKind.Plugboard);
    }

    [Fact]
    public void M3_Variant_Offers_All_Eight_Rotors_And_Navy_Reflector()
    {
        var variant = Registry.Find("enigma-m3-naval")!;
        Assert.Equal(8, variant.Rotors.Count);
        Assert.Contains(variant.Rotors, r => r.Id == "VIII");
        Assert.Contains(variant.Reflectors, r => r.Id == "UKW-B");

        var definition = ConfigurationCatalog.All.Single(d => d.Id == "enigma-m3-naval");
        var reflector = definition.Stages.Single(s => s.Kind == MachineStageKind.Reflector);
        Assert.Equal("UKW-B", reflector.ReflectorWiringId);
    }

    [Fact]
    public void M4_Definition_Uses_Thin_Naval_Reflector_And_Greek_Wheel()
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == "enigma-m4-naval");
        var reflector = definition.Stages.Single(s => s.Kind == MachineStageKind.Reflector);
        Assert.Equal("UKW-C-thin", reflector.ReflectorWiringId);
        Assert.Contains(definition.Stages, s => s.Kind == MachineStageKind.Rotor && s.RotorWiringId == "Beta");
    }
}