namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Covers the pre-canned SIGABA (ECM Mark II / CSP-889) definition, recreated 2027-01-01
/// against verified research (US Patent 6,175,625 + CSP 1100(C) Navy Operating Instructions):
/// three banks of five rotors (5x26 control + 5x10 stationary index + 5x26 cipher), no
/// reflector, no plugboard, tape-output endpoint, and stepping deliberately not encoded in
/// the classic rule schema (magnet/cascade stepping requires the StepperController/
/// RoutingController extensions).
/// </summary>
public class SigabaDefinitionTests
{
    private static MachineDefinition Sigaba =>
        ConfigurationCatalog.All.Single(d => d.Id == "sigaba");

    [Fact]
    public void Sigaba_Definition_Encodes_The_Verified_Three_Bank_Structure()
    {
        var def = Sigaba;

        var stages = def.Stages;
        Assert.Equal(MachineStageKind.Keyboard, stages[0].Kind);
        Assert.Equal(MachineStageKind.Lampboard, stages[^1].Kind);
        Assert.Contains("tape", stages[^1].Label, StringComparison.OrdinalIgnoreCase);

        var rotors = stages.Where(s => s.Kind == MachineStageKind.Rotor).ToList();
        Assert.Equal(15, rotors.Count);

        // Control bank: 5x26 from the SIGABA variant, in C1..C5 order.
        var control = rotors.Where(s => s.RotorVariantId == ConfigurationCatalog.SigabaVariantId && s.RotorWiringId!.StartsWith("control-", StringComparison.Ordinal)).ToList();
        Assert.Equal(5, control.Count);
        Assert.Equal(["control-c1", "control-c2", "control-c3", "control-c4", "control-c5"], control.Select(s => s.RotorWiringId));

        // Index bank: 5 stationary 10-contact wheels from the numeric-10 variant.
        var index = rotors.Where(s => s.RotorVariantId == ConfigurationCatalog.Numeric10VariantId).ToList();
        Assert.Equal(5, index.Count);

        // Cipher bank: 5x26 from the SIGABA variant, in K1..K5 order.
        var cipher = rotors.Where(s => s.RotorVariantId == ConfigurationCatalog.SigabaVariantId && s.RotorWiringId!.StartsWith("cipher-", StringComparison.Ordinal)).ToList();
        Assert.Equal(5, cipher.Count);
        Assert.Equal(["cipher-k1", "cipher-k2", "cipher-k3", "cipher-k4", "cipher-k5"], cipher.Select(s => s.RotorWiringId));
    }

    [Fact]
    public void Sigaba_Definition_Has_No_Reflector_And_No_Plugboard()
    {
        // SIGABA has no reflector (one-way path through the cipher bank; encipher/decipher
        // duality comes from the 26-pole mode switch) and no plugboard.
        Assert.DoesNotContain(Sigaba.Stages, s => s.Kind == MachineStageKind.Reflector);
        Assert.DoesNotContain(Sigaba.Stages, s => s.Kind == MachineStageKind.Plugboard);
    }

    [Fact]
    public void Sigaba_Definition_Builds_A_Pipeline()
    {
        var registry = VariantRegistry.CreateWithBuiltIns();
        var pipeline = ConfigurationLoader.BuildPipeline(Sigaba, registry);

        Assert.Equal(15, pipeline.RotorCount);
        // Index wheels are 10-contact; cipher/control wheels are 26-contact.
        Assert.All(pipeline.Rotors.Take(5), r => Assert.Equal(26, r.Size));
        Assert.All(pipeline.Rotors.Skip(5).Take(5), r => Assert.Equal(10, r.Size));
        Assert.All(pipeline.Rotors.Skip(10), r => Assert.Equal(26, r.Size));
    }

    [Fact]
    public void Sigaba_Index_Wiring_References_Resolve_In_The_Numeric10_Variant()
    {
        var variant = new Numeric10Variant();
        var wiringIds = variant.Rotors.Select(r => r.Id).ToHashSet();

        foreach (var stage in Sigaba.Stages.Where(s => s.RotorVariantId == ConfigurationCatalog.Numeric10VariantId))
        {
            Assert.Contains(stage.RotorWiringId!, wiringIds);
        }
    }

    [Fact]
    public void Sigaba_Cipher_Control_Wiring_References_Resolve_In_The_Sigaba_Variant()
    {
        var variant = new SigabaEcmMark2Variant();
        var wiringIds = variant.Rotors.Select(r => r.Id).ToHashSet();

        foreach (var stage in Sigaba.Stages.Where(s => s.RotorVariantId == ConfigurationCatalog.SigabaVariantId))
        {
            Assert.Contains(stage.RotorWiringId!, wiringIds);
        }
    }

    [Fact]
    public void Sigaba_Default_Stepping_Is_Not_Expressible_And_Says_So()
    {
        // The historical stepping (5 magnets, any 1-4 of 5 cipher rotors per keystroke,
        // plus the control-bank cam cascade) must NOT silently fall back to classic
        // Enigma rules - it requires the StepperController/RoutingController extensions.
        var variant = new SigabaEcmMark2Variant();
        var ex = Assert.Throws<NotSupportedException>(() => variant.DefaultStepping(15));
        Assert.Contains("StepperController", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Sigaba_Variant_Has_No_Reflectors_And_Only_Alpha26_Rotors()
    {
        var variant = new SigabaEcmMark2Variant();

        Assert.Empty(variant.Reflectors);
        Assert.Equal(10, variant.Rotors.Count);
        Assert.All(variant.Rotors, r => Assert.Equal(MachineAlphabet.Alpha26.Size, r.Wiring.Size));
    }
}