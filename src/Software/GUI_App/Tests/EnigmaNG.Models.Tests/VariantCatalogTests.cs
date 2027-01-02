namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Covers the M6 variant-owned rotor data: the curated Base64-64 slice loaded into
/// <see cref="Base6464Variant"/> and the pre-canned <see cref="ConfigurationCatalog"/>.
/// </summary>
public class VariantCatalogTests
{
    [Fact]
    public void Base6464Variant_Loads_Curated_Slice()
    {
        var variant = new Base6464Variant();

        // The embedded slice (128 top-scored rotors + 1 curated selection) must load — not
        // fall back to the single identity rotor.
        Assert.True(variant.Rotors.Count >= 128, $"Expected the curated slice, got {variant.Rotors.Count} rotors.");
        Assert.All(variant.Rotors, r => Assert.Equal(64, r.Wiring.Size));
        Assert.Contains(variant.Rotors, r => r.Id == "b64-000");
    }

    [Fact]
    public void Base6464Variant_Reflectors_Are_FixedPointFree_Involutions()
    {
        var variant = new Base6464Variant();

        Assert.NotEmpty(variant.Reflectors);
        foreach (var reflector in variant.Reflectors)
        {
            Assert.True(reflector.Wiring.IsInvolution, $"{reflector.Id} must be an involution.");
            for (var i = 0; i < MachineAlphabet.Base64_64.Size; i++)
            {
                Assert.NotEqual(i, reflector.Wiring[i]); // no fixed points (the Enigma weakness)
            }
        }
    }

    [Fact]
    public void ConfigurationCatalog_Builds_Historical_And_Custom_Definitions()
    {
        var all = ConfigurationCatalog.All;

        // 11 historical Enigma machines (Enigma I, M4, M3, Abwehr G, D, K, KD, Swiss-K,
        // Tirpitz, Zählwerk A28, K Railway) + SIGABA (ECM Mark II) + 10 custom Base64-64
        // configurations.
        Assert.Equal(22, all.Count);

        var enigmaI = all.Single(d => d.Id == "enigma-i-wehrmacht");
        Assert.Equal(3, enigmaI.Stages.Count(s => s.Kind == MachineStageKind.Rotor));

        var customs = all.Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId).ToList();
        Assert.Equal(10, customs.Count);
        Assert.Contains(customs, c => c.Stages.Count(s => s.Kind == MachineStageKind.Rotor) == 30);
        Assert.Contains(customs, c => c.Stages.Count(s => s.Kind == MachineStageKind.Plugboard) == 2);
    }

    [Fact]
    public void EnigmaI_Definition_Loads_To_The_Golden_Vector()
    {
        var def = ConfigurationCatalog.All.Single(d => d.Id == "enigma-i-wehrmacht");
        var sim = ConfigurationLoader.BuildSimulator(def, VariantRegistry.CreateWithBuiltIns());

        // Same rotors / turnovers / UKW-B / identity plugboard as the oracle-verified replica.
        Assert.Equal("BDZGO", sim.ExecuteText("AAAAA"));
    }

    [Fact]
    public void Every_Catalog_Configuration_Builds_A_Pipeline_With_The_Declared_Rotor_Count()
    {
        var registry = VariantRegistry.CreateWithBuiltIns();
        foreach (var def in ConfigurationCatalog.All)
        {
            var expected = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            var pipeline = ConfigurationLoader.BuildPipeline(def, registry);
            Assert.Equal(expected, pipeline.RotorCount);
        }
    }

    [Fact]
    public void Custom_Configurations_Encode_Deterministically()
    {
        var registry = VariantRegistry.CreateWithBuiltIns();
        foreach (var def in ConfigurationCatalog.All.Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId))
        {
            var a = ConfigurationLoader.BuildSimulator(def, registry);
            var b = ConfigurationLoader.BuildSimulator(def, registry);
            Assert.Equal(a.ExecuteText("AAAAAAAA"), b.ExecuteText("AAAAAAAA"));
        }
    }

    [Fact]
    public void Custom_Configuration_Wiring_References_Resolve_In_Variant()
    {
        var variant = new Base6464Variant();
        var wiringIds = variant.Rotors.Select(r => r.Id).ToHashSet();
        var reflectorIds = variant.Reflectors.Select(r => r.Id).ToHashSet();

        foreach (var def in ConfigurationCatalog.All.Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId))
        {
            foreach (var stage in def.Stages.Where(s => s.Kind == MachineStageKind.Rotor))
            {
                Assert.Contains(stage.RotorWiringId!, wiringIds);
            }

            var reflector = def.Stages.Single(s => s.Kind == MachineStageKind.Reflector);
            Assert.Contains(reflector.ReflectorWiringId!, reflectorIds);
        }
    }
}