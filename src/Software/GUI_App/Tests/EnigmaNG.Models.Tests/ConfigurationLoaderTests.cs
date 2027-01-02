namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Behavioural tests for <see cref="ConfigurationLoader"/> paths that had no coverage
/// (TASK_LOG/MUTATION_TESTING.md survivor triage: Single()→SingleOrDefault(),
/// FirstOrDefault()→First(), null-coalescing, plugboard building, guard statements).
/// </summary>
public sealed class ConfigurationLoaderTests
{
    private static VariantRegistry Registry => VariantRegistry.CreateWithBuiltIns();

    private static MachineDefinition ThreeRotor(string rotorWiringId = "III", int? turnoverOverride = null) => new()
    {
        Id = "test-machine",
        Name = "Test",
        SourceVariantId = ConfigurationCatalog.HistoricalVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ConfigurationCatalog.HistoricalVariantId, RotorWiringId = rotorWiringId, TurnoverOverride = turnoverOverride },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ConfigurationCatalog.HistoricalVariantId, ReflectorWiringId = "UKW-B" },
            new() { Kind = MachineStageKind.Lampboard },
        ],
    };

    [Fact]
    public void TurnoverOverride_Wins_Over_The_Variant_Turnover()
    {
        // Rotor III's variant turnover is 21 (V); the override must be honoured exactly.
        var overridden = ConfigurationLoader.BuildPipeline(ThreeRotor("III", turnoverOverride: 5), Registry);
        Assert.Equal(5, overridden.Rotors[0].TurnoverIndex);

        var baseline = ConfigurationLoader.BuildPipeline(ThreeRotor("III"), Registry);
        Assert.Equal(21, baseline.Rotors[0].TurnoverIndex);
    }

    [Fact]
    public void Unknown_Rotor_Wiring_Id_Is_Rejected()
    {
        // Single() must throw (not silently yield null as SingleOrDefault would).
        Assert.Throws<InvalidOperationException>(() =>
            ConfigurationLoader.BuildPipeline(ThreeRotor("NO-SUCH-ROTOR"), Registry));
    }

    [Fact]
    public void Unknown_Reflector_Wiring_Id_Is_Rejected()
    {
        var def = ThreeRotor();
        def.Stages.Single(s => s.Kind == MachineStageKind.Reflector).ReflectorWiringId = "NO-SUCH-UKW";
        Assert.Throws<InvalidOperationException>(() => ConfigurationLoader.BuildPipeline(def, Registry));
    }

    [Fact]
    public void Rotor_Stage_Without_Variant_Id_Is_Rejected()
    {
        var def = ThreeRotor();
        def.Stages.Single(s => s.Kind == MachineStageKind.Rotor).RotorVariantId = null;
        var ex = Assert.Throws<InvalidOperationException>(() => ConfigurationLoader.BuildPipeline(def, Registry));
        // The message must name the stage kind ("rotor"), not just report the failure.
        Assert.Contains("A rotor stage is missing a variant id", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Reflector_Stage_Without_Variant_Id_Is_Rejected()
    {
        var def = ThreeRotor();
        def.Stages.Single(s => s.Kind == MachineStageKind.Reflector).ReflectorVariantId = null;
        var ex = Assert.Throws<InvalidOperationException>(() => ConfigurationLoader.BuildPipeline(def, Registry));
        Assert.Contains("A reflector stage is missing a variant id", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Unknown_Variant_Id_Is_Reported_With_Its_Id()
    {
        var def = ThreeRotor();
        def.Stages.Single(s => s.Kind == MachineStageKind.Rotor).RotorVariantId = "no-such-variant";
        var ex = Assert.Throws<InvalidOperationException>(() => ConfigurationLoader.BuildPipeline(def, Registry));
        Assert.Contains("no-such-variant", ex.Message, StringComparison.Ordinal);
        Assert.Contains("rotor", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Unresolvable_Machine_Variant_Reports_The_Configuration_Name()
    {
        // No SourceVariantId and no rotor stage: the loader must name the configuration.
        var def = new MachineDefinition
        {
            Id = "orphan",
            Name = "Orphan Configuration",
            Stages =
            [
                new() { Kind = MachineStageKind.Keyboard },
                new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ConfigurationCatalog.HistoricalVariantId, ReflectorWiringId = "UKW-B" },
                new() { Kind = MachineStageKind.Lampboard },
            ],
        };
        var ex = Assert.Throws<InvalidOperationException>(() => ConfigurationLoader.BuildPipeline(def, Registry));
        Assert.Contains("Orphan Configuration", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Machine_Variant_Falls_Back_To_The_First_Rotor_Stage_Variant()
    {
        // SourceVariantId absent: the first Rotor stage's variant must resolve the machine.
        var def = ThreeRotor();
        def.SourceVariantId = null;
        var pipeline = ConfigurationLoader.BuildPipeline(def, Registry);
        Assert.Equal(1, pipeline.RotorCount);
    }

    [Fact]
    public void Plugboard_Stage_Builds_The_Declared_Pairs()
    {
        var def = ThreeRotor();
        def.Stages.Insert(1, new()
        {
            Kind = MachineStageKind.Plugboard,
            PlugboardPairs = [[0, 1], [2, 3]],
            Label = "Plugboard",
        });

        var pipeline = ConfigurationLoader.BuildPipeline(def, Registry);
        var plugboard = pipeline.Stages.Single(s => s.Kind == MachineStageKind.Plugboard);
        Assert.NotNull(plugboard.Pairing);
        Assert.Equal(1, plugboard.Pairing![0]);
        Assert.Equal(0, plugboard.Pairing![1]);
        Assert.Equal(3, plugboard.Pairing![2]);
        Assert.Equal(2, plugboard.Pairing![3]);
        Assert.Equal(24, plugboard.Pairing![24]); // unpaired maps to itself

        // The stage must survive the build (statement-removal mutants drop it entirely).
        Assert.Equal("Plugboard", plugboard.Label);
    }

    [Fact]
    public void Plugboard_Stage_Without_Pairs_Is_Identity()
    {
        var def = ThreeRotor();
        def.Stages.Insert(1, new() { Kind = MachineStageKind.Plugboard, PlugboardPairs = [] });

        var pipeline = ConfigurationLoader.BuildPipeline(def, Registry);
        var plugboard = pipeline.Stages.Single(s => s.Kind == MachineStageKind.Plugboard);
        for (var i = 0; i < plugboard.Pairing!.Size; i++)
        {
            Assert.Equal(i, plugboard.Pairing![i]);
        }
    }

    [Fact]
    public void BuildSimulator_Rejects_Explicit_Stepping_Definitions()
    {
        var def = ThreeRotor();
        def.Stepping = new SteppingRuleSetDefinition
        {
            Rules = [new StepRuleDefinition { Triggers = [SteppingTrigger.Always] }],
        };
        Assert.Throws<NotSupportedException>(() => ConfigurationLoader.BuildSimulator(def, Registry));
    }
}