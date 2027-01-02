namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Pins the <see cref="SignalHop.RotorSlot"/> payload of the simulator trace
/// (TASK_LOG/MUTATION_TESTING.md: the RotorSlot conditional/equality mutants in
/// MachineSimulator survived because no test asserted the slot payload).
/// </summary>
public sealed class SignalTraceTests
{
    private static MachineSimulator EnigmaI()
    {
        var stages = new List<MachineStage>
        {
            MachineStage.Keyboard(),
            MachineStage.Plugboard(Wiring.FromPairs(26, (0, 1))),
            MachineStage.RotorStage_(new RotorStage(
                Wiring.FromCharacterMap("BDFHJLCPRTXVZNYEIWGAKMUSQO", MachineAlphabet.Alpha26), 21), "fast"),
            MachineStage.RotorStage_(new RotorStage(
                Wiring.FromCharacterMap("AJDKSIRUXBLHWTMCQGZNPYFVOE", MachineAlphabet.Alpha26), 4), "middle"),
            MachineStage.RotorStage_(new RotorStage(
                Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26), 16), "slow"),
            MachineStage.Reflector(Wiring.FromCharacterMap("YRUHQSLDPXNGOKMIEBFZCWVJAT", MachineAlphabet.Alpha26)),
            MachineStage.Lampboard(),
        };
        return new MachineSimulator(
            new MachinePipeline(stages),
            SteppingRuleSet.HistoricalClassic(3),
            MachineAlphabet.Alpha26);
    }

    [Fact]
    public void Rotor_Hops_Carry_Their_Slot_Index_In_Signal_Order()
    {
        var stroke = EnigmaI().ExecuteKey('A');

        var forwardRotorSlots = stroke.Trace.Where(h => !h.IsReturn && h.Stage == MachineStageKind.Rotor)
            .Select(h => h.RotorSlot).ToList();
        var returnRotorSlots = stroke.Trace.Where(h => h.IsReturn && h.Stage == MachineStageKind.Rotor)
            .Select(h => h.RotorSlot).ToList();

        // Signal order: fast=0, middle=1, slow=2 on the way in; reversed on the way back.
        Assert.Equal([0, 1, 2], forwardRotorSlots);
        Assert.Equal([2, 1, 0], returnRotorSlots);
    }

    [Fact]
    public void Non_Rotor_Hops_Have_No_Slot()
    {
        var stroke = EnigmaI().ExecuteKey('A');

        Assert.All(stroke.Trace.Where(h => h.Stage != MachineStageKind.Rotor),
            h => Assert.Null(h.RotorSlot));
        Assert.Contains(stroke.Trace, h => h.Stage == MachineStageKind.Plugboard && h.RotorSlot is null);
        Assert.Contains(stroke.Trace, h => h.Stage == MachineStageKind.Reflector && h.RotorSlot is null);
    }

    [Fact]
    public void Every_Rotor_Hop_References_A_Distinct_Slot()
    {
        var stroke = EnigmaI().ExecuteKey('A');
        var slots = stroke.Trace.Where(h => h.Stage == MachineStageKind.Rotor)
            .Select(h => h.RotorSlot!.Value).ToList();
        Assert.Equal(6, slots.Count); // 3 forward + 3 return
        Assert.Equal(3, slots.Distinct().Count());
    }
}