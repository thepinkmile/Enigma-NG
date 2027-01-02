namespace ThePinkMile.Enigmatic.Models.Tests;

public class SteppingEngineTests
{
    /// <summary>Builds the classic 3-rotor slot arrangement: [fast=III, middle=II, slow=I].</summary>
    private static (SteppingEngine engine, SteppingRuleSet rules, RotorStage[] rotors) Classic3(
        int fastPos = 0, int midPos = 0, int slowPos = 0, int fastTurn = 21, int midTurn = 4)
    {
        var rotors = new[]
        {
            new RotorStage(Wiring.Identity(26), fastTurn, fastPos),
            new RotorStage(Wiring.Identity(26), midTurn, midPos),
            // Slow rotor turnover 16 (rotor I's Q) — 0 would make it sit ON its own
            // turnover at the trace start and self-step spuriously.
            new RotorStage(Wiring.Identity(26), 16, slowPos)
        };
        return (new SteppingEngine(), SteppingRuleSet.HistoricalClassic(3), rotors);
    }

    [Fact]
    public void Fast_Rotor_Steps_On_Every_Press()
    {
        var (engine, rules, rotors) = Classic3();
        engine.StepKey(rotors, rules);
        Assert.Equal(1, rotors[0].Position);
        engine.StepKey(rotors, rules);
        Assert.Equal(2, rotors[0].Position);
    }

    [Fact]
    public void Middle_Steps_When_Fast_Is_At_Turnover()
    {
        var (engine, rules, rotors) = Classic3(fastPos: 20, fastTurn: 21);
        engine.StepKey(rotors, rules); // fast 20->21 (lands ON turnover), middle untouched
        Assert.Equal(21, rotors[0].Position);
        Assert.Equal(0, rotors[1].Position);

        engine.StepKey(rotors, rules); // fast was at turnover pre-step -> middle steps too
        Assert.Equal(22, rotors[0].Position);
        Assert.Equal(1, rotors[1].Position);
    }

    [Fact]
    public void Middle_Rotor_Anomaly_Matches_Oracle_Trace()
    {
        // Oracle-verified trace (CodeBreakers reference, CreateModelI("I II III","ADU","AAA","UKW-B")):
        // left-to-right positions ADU -> ADV -> AEW -> BFX -> BFY -> BFZ.
        // This engine's slot order is fastest-first [III, II, I], so the equivalent
        // positions-after arrays are UDA -> VDA -> WEA -> XFB -> YFB -> ZFB.
        var (engine, rules, rotors) = Classic3(fastPos: 20, midPos: 3, slowPos: 0, fastTurn: 21, midTurn: 4);
        var expected = new[]
        {
            new[] { 21, 3, 0 },  // VDA
            new[] { 22, 4, 0 },  // WEA
            new[] { 23, 5, 1 },  // XFB  (anomaly: middle self-step + slow carry together)
            new[] { 24, 5, 1 },  // YFB
            new[] { 25, 5, 1 },  // ZFB
            new[] { 0, 5, 1 }    // AFB  (fast wraps)
        };
        foreach (var press in expected)
        {
            engine.StepKey(rotors, rules);
            Assert.Equal(press, rotors.Select(r => r.Position).ToArray());
        }
    }

    [Fact]
    public void Custom_Rule_Can_Step_Backward_With_Magnitude()
    {
        var rotors = new[] { new RotorStage(Wiring.Identity(26), 0, 5) };
        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.Always], StepDirection.Backward, 3)]);
        new SteppingEngine().StepKey(rotors, rules);
        Assert.Equal(2, rotors[0].Position);
    }

    [Fact]
    public void PerPosition_Step_Profile_Overrides_Uniform_Direction_And_Magnitude()
    {
        // Owner's EEPROM model (A-007): step direction/magnitude can vary per position.
        var steps = new PositionalStep[26];
        for (var i = 0; i < 26; i++) steps[i] = new PositionalStep(StepDirection.Forward, 1);
        steps[10] = new PositionalStep(StepDirection.Backward, 2);

        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.Always], positionalSteps: steps)]);

        // At a default position: forward by 1.
        var rotorA = new RotorStage(Wiring.Identity(26), 0, 5);
        new SteppingEngine().StepKey([rotorA], rules);
        Assert.Equal(6, rotorA.Position);

        // At position 10: backward by 2 (the per-position entry wins over the uniform default).
        var rotorB = new RotorStage(Wiring.Identity(26), 0, 10);
        new SteppingEngine().StepKey([rotorB], rules);
        Assert.Equal(8, rotorB.Position);
    }

    [Fact]
    public void PerPosition_Step_Falls_Back_To_Uniform_Outside_Profile_Range()
    {
        // A 4-entry profile on a 26-position rotor: positions >= 4 use the uniform default.
        var steps = new PositionalStep[4];
        for (var i = 0; i < 4; i++) steps[i] = new PositionalStep(StepDirection.Backward, 1);
        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.Always], StepDirection.Forward, 3, steps)]);

        var rotor = new RotorStage(Wiring.Identity(26), 0, 10); // position 10 is outside the profile
        new SteppingEngine().StepKey([rotor], rules);
        Assert.Equal(13, rotor.Position); // uniform forward 3
    }

    [Fact]
    public void Zero_Magnitude_Positional_Step_Is_Allowed_And_Is_A_No_Op()
    {
        // The guard rejects only NEGATIVE magnitudes; a per-position 0 is legal.
        var steps = new PositionalStep[2];
        steps[0] = new PositionalStep(StepDirection.Forward, 1);
        steps[1] = new PositionalStep(StepDirection.Forward, 0);
        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.Always], positionalSteps: steps)]);

        var rotor = new RotorStage(Wiring.Identity(26), 0, 1); // profile position 1 → magnitude 0
        new SteppingEngine().StepKey([rotor], rules);
        Assert.Equal(1, rotor.Position);
    }

    [Fact]
    public void Zero_Magnitude_Is_A_No_Op_Move()
    {
        var rotors = new[] { new RotorStage(Wiring.Identity(26), 0, 5) };
        var rules = new SteppingRuleSet([new StepRule([SteppingTrigger.Always], StepDirection.Forward, 0)]);
        new SteppingEngine().StepKey(rotors, rules);
        Assert.Equal(5, rotors[0].Position);
    }

    [Fact]
    public void Rule_Set_Count_Must_Match_Rotor_Count()
    {
        var rotors = new[] { new RotorStage(Wiring.Identity(26), 0) };
        var rules = SteppingRuleSet.HistoricalClassic(3);
        Assert.Throws<ArgumentException>(() => new SteppingEngine().StepKey(rotors, rules));
    }

    [Fact]
    public void Empty_Trigger_List_Is_Rejected()
    {
        Assert.Throws<ArgumentException>(() => new StepRule([]));
    }
}