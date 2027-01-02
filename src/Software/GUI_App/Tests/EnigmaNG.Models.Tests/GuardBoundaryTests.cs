namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Boundary tests for the ArgumentOutOfRangeException / ArgumentException guards across the
/// Models layer. Every test sits exactly on (or immediately outside) a guard condition so a
/// weakened operator (`&lt;`→`&lt;=`, `||`→`&amp;&amp;`) or removed boundary check is caught —
/// these close the guard-condition mutant survivors identified in TASK_LOG/MUTATION_TESTING.md.
/// </summary>
public sealed class GuardBoundaryTests
{
    // ---- RotorStage.Position --------------------------------------------------

    [Theory]
    [InlineData(-1)]
    [InlineData(26)] // exactly _size — outside [0, Size)
    [InlineData(int.MaxValue)]
    public void Position_Rejects_Outside_Range(int bad)
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rotor.Position = bad);
    }

    [Theory]
    [InlineData(0)]     // lower boundary — valid
    [InlineData(25)]    // upper boundary (Size-1) — valid
    public void Position_Accepts_Both_Inclusive_Boundaries(int good)
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        rotor.Position = good;
        Assert.Equal(good, rotor.Position);
    }

    // ---- RotorStage.RingSetting ----------------------------------------------

    [Theory]
    [InlineData(-1)]
    [InlineData(26)]
    [InlineData(int.MaxValue)]
    public void RingSetting_Rejects_Outside_Range(int bad)
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rotor.RingSetting = bad);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void RingSetting_Accepts_Both_Inclusive_Boundaries(int good)
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        rotor.RingSetting = good;
        Assert.Equal(good, rotor.RingSetting);
    }

    // ---- RotorStage constructor (turnoverIndex + position/ring arguments) -----

    [Theory]
    [InlineData(-1)]
    [InlineData(27)] // > _size — outside the [0, Size] sentinel range
    public void Turnover_Rejects_Outside_Range(int bad)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RotorStage(Wiring.Identity(26), bad));
    }

    [Theory]
    [InlineData(0)]  // lower boundary — valid turnover
    [InlineData(26)] // _size is the documented "no notch" sentinel — valid
    public void Turnover_Accepts_Boundaries_And_Sentinel(int good)
    {
        var rotor = new RotorStage(Wiring.Identity(26), good);
        Assert.Equal(good, rotor.TurnoverIndex);
    }

    [Fact]
    public void Constructor_Position_And_Ring_Are_Validated()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RotorStage(Wiring.Identity(26), 0, position: -1));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RotorStage(Wiring.Identity(26), 0, ringSetting: 26));
    }

    // ---- RotorStage.Step -------------------------------------------------------

    [Fact]
    public void Step_Rejects_Negative_Magnitude()
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rotor.Step(-1, StepDirection.Forward));
    }

    // ---- RotorStage.Reset routes through the Position guard --------------------

    [Fact]
    public void Reset_Rejects_Out_Of_Range_Position()
    {
        var rotor = new RotorStage(Wiring.Identity(26), 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => rotor.Reset(26));
    }

    // ---- StepRule guards ---------------------------------------------------------

    [Fact]
    public void StepRule_Rejects_Negative_Uniform_Magnitude()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new StepRule([SteppingTrigger.Always], StepDirection.Forward, -1));
    }

    [Fact]
    public void StepRule_Accepts_Zero_Uniform_Magnitude()
    {
        var rule = new StepRule([SteppingTrigger.Always], StepDirection.Forward, 0);
        Assert.Equal(0, rule.Magnitude);
    }

    [Fact]
    public void StepRule_Rejects_Negative_Positional_Magnitude()
    {
        var steps = new[] { new PositionalStep(StepDirection.Forward, 0), new PositionalStep(StepDirection.Forward, -1) };
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new StepRule([SteppingTrigger.Always], positionalSteps: steps));
    }

    [Fact]
    public void StepRule_Rejects_Null_Trigger_List()
    {
        Assert.Throws<ArgumentNullException>(
            () => new StepRule(null!));
    }

    // ---- StepRule.StepDelta profile-range boundaries ------------------------------

    [Fact]
    public void StepDelta_Uses_Profile_Only_Inside_Its_Range()
    {
        var steps = new[]
        {
            new PositionalStep(StepDirection.Backward, 2),
            new PositionalStep(StepDirection.Forward, 5),
        };
        var rule = new StepRule([SteppingTrigger.Always], StepDirection.Forward, 1, steps);

        Assert.Equal(new PositionalStep(StepDirection.Backward, 2), rule.StepDelta(0)); // in range
        Assert.Equal(new PositionalStep(StepDirection.Forward, 5), rule.StepDelta(1));  // in range
        Assert.Equal(new PositionalStep(StepDirection.Forward, 1), rule.StepDelta(2));  // == Count → uniform
        Assert.Equal(new PositionalStep(StepDirection.Forward, 1), rule.StepDelta(-1)); // < 0 → uniform
        Assert.Equal(new PositionalStep(StepDirection.Forward, 1), rule.StepDelta(int.MaxValue));
    }

    [Fact]
    public void StepDelta_Empty_Profile_Always_Falls_Back_To_Uniform()
    {
        var rule = new StepRule([SteppingTrigger.Always], StepDirection.Backward, 3, []);
        Assert.Equal(new PositionalStep(StepDirection.Backward, 3), rule.StepDelta(0));
    }

    // ---- SteppingRuleSet guards ----------------------------------------------------

    [Fact]
    public void HistoricalClassic_Rejects_Zero_And_Negative_Rotor_Counts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SteppingRuleSet.HistoricalClassic(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => SteppingRuleSet.HistoricalClassic(-3));
    }

    [Fact]
    public void HistoricalClassic_Accepts_Single_Rotor()
    {
        var rules = SteppingRuleSet.HistoricalClassic(1);
        Assert.Equal(1, rules.RotorCount);
        Assert.Equal([SteppingTrigger.Always], rules.Rules[0].Triggers);
    }

    [Fact]
    public void RuleSet_Rejects_Empty_Rule_List()
    {
        Assert.Throws<ArgumentException>(() => new SteppingRuleSet([]));
    }

    [Fact]
    public void RuleSet_Rejects_Null_Rule_List()
    {
        Assert.Throws<ArgumentNullException>(() => new SteppingRuleSet(null!));
    }

    // ---- SteppingEngine.StepKey guards ----------------------------------------------

    [Fact]
    public void StepKey_Rejects_Null_Arguments()
    {
        var engine = new SteppingEngine();
        var rules = SteppingRuleSet.HistoricalClassic(1);
        var rotors = new[] { new RotorStage(Wiring.Identity(26), 0) };

        Assert.Throws<ArgumentNullException>(() => engine.StepKey(null!, rules));
        Assert.Throws<ArgumentNullException>(() => engine.StepKey(rotors, null!));
    }

    [Fact]
    public void StepKey_NextFaster_Trigger_At_Slot_Zero_Does_Not_Step()
    {
        // Slot 0 has no faster neighbour: the `slot > 0` guard must keep it from reading
        // rotors[-1] and from spuriously stepping.
        var rotor = new RotorStage(Wiring.Identity(26), 0, position: 5);
        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.NextFasterAtTurnover])]);
        new SteppingEngine().StepKey([rotor], rules);
        Assert.Equal(5, rotor.Position);
    }

    // ---- Wiring guards ------------------------------------------------------------------

    [Theory]
    [InlineData(-1)]
    [InlineData(26)]
    public void Wiring_Indexer_Rejects_Out_Of_Range(int bad)
    {
        var w = Wiring.Identity(26);
        Assert.Throws<ArgumentOutOfRangeException>(() => w[bad]);
    }

    [Fact]
    public void Wiring_Identity_Rejects_Empty_Domain()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Wiring.Identity(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Wiring.Identity(-1));
    }

    [Fact]
    public void Wiring_FromPairs_Rejects_Empty_Domain()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Wiring.FromPairs(0));
    }

    [Fact]
    public void Wiring_FromCharacterMap_Rejects_Null_Input()
    {
        Assert.Throws<ArgumentNullException>(() => Wiring.FromCharacterMap(null!, MachineAlphabet.Alpha26));
    }

    // ---- MachinePipeline guards -----------------------------------------------------------

    private static MachineStage Keyboard() => MachineStage.Keyboard();
    private static MachineStage Lampboard() => MachineStage.Lampboard();
    private static MachineStage Plug() => MachineStage.Plugboard(Wiring.FromPairs(26, (0, 1)));

    [Fact]
    public void Pipeline_Rejects_Fewer_Than_Three_Stages()
    {
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Keyboard()]));
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Keyboard(), Lampboard()]));
    }

    [Fact]
    public void Pipeline_Rejects_Non_Keyboard_First_Non_Lampboard_Last()
    {
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Plug(), Plug(), Lampboard()]));
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Keyboard(), Plug(), Plug()]));
    }

    [Fact]
    public void Pipeline_Rejects_Wrong_Endpoints_Even_When_Stage_Counts_Are_Legal()
    {
        // Sharpens the endpoint guards: these lists each contain exactly one Keyboard and
        // one Lampboard, so only the first/last-kind checks can catch them. Removing either
        // guard would let the pipeline build here.
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Plug(), Keyboard(), Lampboard()]));
        Assert.Throws<ArgumentException>(() => new MachinePipeline([Keyboard(), Lampboard(), Plug()]));
    }

    [Fact]
    public void Pipeline_Rejects_Multiple_Keyboard_Or_Lampboard_Stages()
    {
        Assert.Throws<ArgumentException>(
            () => new MachinePipeline([Keyboard(), Keyboard(), Plug(), Lampboard()]));
        Assert.Throws<ArgumentException>(
            () => new MachinePipeline([Keyboard(), Plug(), Lampboard(), Lampboard()]));
    }

    [Fact]
    public void Pipeline_Rejects_More_Than_One_Reflector()
    {
        var ukw = Wiring.FromCharacterMap("YRUHQSLDPXNGOKMIEBFZCWVJAT", MachineAlphabet.Alpha26);
        Assert.Throws<ArgumentException>(
            () => new MachinePipeline([Keyboard(), MachineStage.Reflector(ukw), MachineStage.Reflector(ukw), Lampboard()]));
    }

    [Fact]
    public void Pipeline_Rejects_Null_Stage_List()
    {
        Assert.Throws<ArgumentNullException>(() => new MachinePipeline(null!));
    }

    [Fact]
    public void RotorStage_Factory_Rejects_Null_Rotor()
    {
        Assert.Throws<ArgumentNullException>(() => MachineStage.RotorStage_(null!));
    }

    [Fact]
    public void Plugboard_Factory_Rejects_Null_Pairing()
    {
        Assert.Throws<ArgumentNullException>(() => MachineStage.Plugboard(null!));
    }

    [Fact]
    public void Reflector_Factory_Rejects_Null_Pairing()
    {
        Assert.Throws<ArgumentNullException>(() => MachineStage.Reflector(null!));
    }

    [Fact]
    public void Reflector_Rejects_Non_Involution_Wiring()
    {
        // A one-way wiring (i -> i+1 mod 26) is not an involution.
        var oneWay = new Wiring(Enumerable.Range(0, 26).Select(i => (i + 1) % 26).ToArray());
        Assert.False(oneWay.IsInvolution);
        Assert.Throws<ArgumentException>(() => MachineStage.Reflector(oneWay));
    }

    // ---- MachineSimulator guards --------------------------------------------------------------

    [Fact]
    public void Simulator_Rejects_Rotor_Count_Mismatch()
    {
        var pipeline = new MachinePipeline([Keyboard(), MachineStage.RotorStage_(new RotorStage(Wiring.Identity(26), 0)), Lampboard()]);
        Assert.Throws<ArgumentException>(
            () => new MachineSimulator(pipeline, SteppingRuleSet.HistoricalClassic(2), MachineAlphabet.Alpha26));
    }

    [Fact]
    public void Simulator_Rejects_Null_Construction_Arguments()
    {
        var pipeline = new MachinePipeline([Keyboard(), MachineStage.RotorStage_(new RotorStage(Wiring.Identity(26), 0)), Lampboard()]);
        var rules = SteppingRuleSet.HistoricalClassic(1);
        Assert.Throws<ArgumentNullException>(() => new MachineSimulator(null!, rules, MachineAlphabet.Alpha26));
        Assert.Throws<ArgumentNullException>(() => new MachineSimulator(pipeline, null!, MachineAlphabet.Alpha26));
        Assert.Throws<ArgumentNullException>(() => new MachineSimulator(pipeline, rules, null!));
    }

    [Fact]
    public void Simulator_ResetRotorPositions_Rejects_Wrong_Count()
    {
        var sim = new MachineSimulator(
            new MachinePipeline([Keyboard(), MachineStage.RotorStage_(new RotorStage(Wiring.Identity(26), 0)), Lampboard()]),
            SteppingRuleSet.HistoricalClassic(1),
            MachineAlphabet.Alpha26);
        Assert.Throws<ArgumentException>(() => sim.ResetRotorPositions(0, 0));
        Assert.Throws<ArgumentNullException>(() => sim.ResetRotorPositions(null!));
    }

    [Fact]
    public void Simulator_ExecuteText_Rejects_Null()
    {
        var sim = new MachineSimulator(
            new MachinePipeline([Keyboard(), MachineStage.RotorStage_(new RotorStage(Wiring.Identity(26), 0)), Lampboard()]),
            SteppingRuleSet.HistoricalClassic(1),
            MachineAlphabet.Alpha26);
        Assert.Throws<ArgumentNullException>(() => sim.ExecuteText(null!));
    }

    // ---- RotorStage null-wiring guard -----------------------------------------------------------

    [Fact]
    public void RotorStage_Rejects_Null_Wiring()
    {
        Assert.Throws<ArgumentNullException>(() => new RotorStage(null!, 0));
    }

    // ---- MachineAlphabet constructor guards ------------------------------------------------------

    [Theory]
    [InlineData("", "Name", "abc")]
    [InlineData("   ", "Name", "abc")]
    [InlineData(null, "Name", "abc")]
    public void Alphabet_Rejects_Blank_Id(string? id, string name, string chars)
    {
        Assert.ThrowsAny<ArgumentException>(() => new MachineAlphabet(id!, name, chars));
    }

    [Theory]
    [InlineData("id", "", "abc")]
    [InlineData("id", "   ", "abc")]
    [InlineData("id", null, "abc")]
    public void Alphabet_Rejects_Blank_Name(string id, string? name, string chars)
    {
        Assert.ThrowsAny<ArgumentException>(() => new MachineAlphabet(id, name!, chars));
    }

    [Theory]
    [InlineData("id", "Name", "")]
    [InlineData("id", "Name", null)]
    public void Alphabet_Rejects_Empty_Characters(string id, string name, string? chars)
    {
        Assert.ThrowsAny<ArgumentException>(() => new MachineAlphabet(id, name, chars!));
    }

    // ---- Wiring null-argument guards -------------------------------------------------------------

    [Fact]
    public void Wiring_Constructor_Rejects_Null_Map()
    {
        Assert.Throws<ArgumentNullException>(() => new Wiring(null!));
    }

    [Fact]
    public void Wiring_FromCharacterMap_Rejects_Null_Alphabet()
    {
        Assert.Throws<ArgumentNullException>(() => Wiring.FromCharacterMap("ABC", null!));
    }

    [Fact]
    public void Wiring_FromPairs_Rejects_Null_Pairs()
    {
        Assert.Throws<ArgumentNullException>(() => Wiring.FromPairs(26, null!));
    }

    [Fact]
    // Each case is caught by the pair-validation guards (ParamName "pairs"), NOT by the
    // downstream permutation check (ParamName "map") — pinning ParamName distinguishes them
    // and kills the `used[a] || used[b]` logical/statement and `used[...] = true` mutants.
    public void Wiring_FromPairs_Rejection_Comes_From_Pair_Validation()
    {
        (int A, int B)[][] cases =
        [
            [(0, 1), (1, 2)],  // position reused
            [(0, 0)],          // self-pair
            [(-1, 5)],         // a < 0
            [(5, 26)],         // b >= size
        ];

        foreach (var pairs in cases)
        {
            var captured = pairs.ToArray();
            var ex = Assert.Throws<ArgumentException>(() => Wiring.FromPairs(26, captured));
            Assert.Equal("pairs", ex.ParamName);
        }
    }

    // ---- Wiring.FromPairs pair-range boundaries (each of the four sub-conditions) ----------------

    [Theory]
    [InlineData(-1, 5)]   // a < 0
    [InlineData(5, -1)]   // b < 0
    [InlineData(26, 5)]   // a >= size
    [InlineData(5, 26)]   // b >= size
    [InlineData(int.MaxValue, 5)]
    public void Wiring_FromPairs_Rejects_Each_Out_Of_Range_Endpoint(int a, int b)
    {
        Assert.Throws<ArgumentException>(() => Wiring.FromPairs(26, (a, b)));
    }

    [Fact]
    public void Wiring_FromPairs_Accepts_Zero_Endpoints()
    {
        // 0 is a valid position on both sides of a pair: a `b <= 0`-style boundary slip
        // would wrongly reject these.
        var w = Wiring.FromPairs(26, (5, 0), (9, 1));
        Assert.Equal(0, w[5]);
        Assert.Equal(5, w[0]);
        Assert.Equal(1, w[9]);
    }

    // ---- VariantRegistry guards --------------------------------------------------------------------

    private sealed class StubVariant(string id) : IRotorVariant
    {
        public string Id { get; } = id;
        public string Name => "stub";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;
        public IReadOnlyList<RotorWiringInfo> Rotors => [];
        public IReadOnlyList<ReflectorWiringInfo> Reflectors => [];
        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    [Fact]
    public void Registry_Rejects_Null_And_Blank_Id_Variants()
    {
        var registry = new VariantRegistry();
        Assert.Throws<ArgumentNullException>(() => registry.Register(null!));
        Assert.Throws<ArgumentException>(() => registry.Register(new StubVariant("")));
        Assert.Throws<ArgumentException>(() => registry.Register(new StubVariant("   ")));
    }

    // ---- ConfigurationLoader null guards ------------------------------------------------------------

    [Fact]
    public void Loader_Rejects_Null_Arguments()
    {
        var registry = VariantRegistry.CreateWithBuiltIns();
        Assert.Throws<ArgumentNullException>(() => ConfigurationLoader.BuildPipeline(null!, registry));
        Assert.Throws<ArgumentNullException>(() => ConfigurationLoader.BuildPipeline(new MachineDefinition(), null!));
    }
}