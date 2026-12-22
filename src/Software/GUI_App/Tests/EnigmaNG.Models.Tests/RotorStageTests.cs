namespace ThePinkMile.Enigmatic.Models.Tests;

public class RotorStageTests
{
    private static RotorStage RotorI(int position = 0, int ring = 0) =>
        new(Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26), 16, position, ring);

    [Fact]
    public void Forward_At_Zero_Ring_Pos_Maps_A_To_E()
    {
        // Rotor I at rest: A (0) -> E (4). Golden value consistent with the CodeBreakers reference.
        Assert.Equal(4, RotorI().Forward(0));
    }

    [Fact]
    public void Backward_Undoes_Forward()
    {
        var rotor = RotorI(position: 5, ring: 2);
        for (var i = 0; i < 26; i++)
        {
            var fwd = rotor.Forward(i);
            Assert.Equal(i, rotor.Backward(fwd));
        }
    }

    [Fact]
    public void Position_And_Ring_Shift_The_Wiring()
    {
        // With position == ring the shift is zero: identical to the at-rest rotor.
        Assert.Equal(RotorI().Forward(0), RotorI(position: 7, ring: 7).Forward(0));
        // Ring 1 with position 0: shift = -1, so input 0 reads wiring[25] = J(9),
        // then un-shifts by +1 -> 10 (K). Hand-computed against the rotor I map.
        var shifted = RotorI(position: 0, ring: 1);
        Assert.Equal(10, shifted.Forward(0));
    }

    [Fact]
    public void Step_Wraps_In_Both_Directions()
    {
        var rotor = RotorI(position: 25);
        rotor.Step(1, StepDirection.Forward);
        Assert.Equal(0, rotor.Position);
        rotor.Step(3, StepDirection.Backward);
        Assert.Equal(23, rotor.Position);
        rotor.Step(0, StepDirection.Forward); // magnitude 0 is a no-op move
        Assert.Equal(23, rotor.Position);
    }

    [Fact]
    public void IsAtTurnover_Reflects_Position()
    {
        var rotor = RotorI(position: 16);
        Assert.True(rotor.IsAtTurnover);
        rotor.Step(1, StepDirection.Forward);
        Assert.False(rotor.IsAtTurnover);
    }

    [Fact]
    public void Generic_Domain_Size_Is_Not_Hardcoded()
    {
        // The 64-char variant domain works with the same rotor code.
        var rotor = new RotorStage(Wiring.Identity(64), 0);
        Assert.Equal(64, rotor.Size);
        rotor.Step(63, StepDirection.Forward);
        Assert.Equal(63, rotor.Position);
    }
}