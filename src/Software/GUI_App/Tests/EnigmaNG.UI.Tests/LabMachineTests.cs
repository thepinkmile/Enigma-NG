using ThePinkMile.Enigmatic.Visualization;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Tests for the <see cref="LabMachine"/> adapter that lets the ported CodeBreakers TinyFFR
/// <c>MachineScene</c> drive the app's <c>EnigmaNG.Models</c> simulator: golden vector parity
/// with the classic Enigma I behaviour, scene-convention stroke shape and settings validation.
/// </summary>
[Trait("Slice", "LiveModel")]
[Trait("Batch", "B4")]
public class LabMachineTests
{
    [Fact]
    public void Default_EnigmaI_Matches_Golden_Vector()
    {
        var machine = new LabMachine();
        var output = new string("AAAAA".Select(machine.Press).Select(stroke => stroke.Output).ToArray());
        Assert.Equal("BDZGO", output);
    }

    [Fact]
    public void Press_Returns_Scene_Shaped_Stroke_With_Nine_Hops()
    {
        var machine = new LabMachine();
        var stroke = machine.Press('A');

        Assert.Equal('A', stroke.Input);
        Assert.Equal("AAA", stroke.Before);
        Assert.Equal(9, stroke.Hops.Count);
        Assert.Equal(SignalStage.Plugboard, stroke.Hops[0].Stage);
        Assert.Equal(SignalStage.Rotor, stroke.Hops[1].Stage);
        Assert.Equal(SignalStage.Rotor, stroke.Hops[4 - 1].Stage);
        Assert.Equal(SignalStage.Reflector, stroke.Hops[4].Stage);
        Assert.Equal(SignalStage.Rotor, stroke.Hops[5].Stage);
        Assert.Equal(SignalStage.Plugboard, stroke.Hops[8].Stage);
        Assert.True(stroke.Hops[8].Returning);

        // The fast rotor (scene index 2) steps one tooth per press; windows follow the step.
        Assert.Equal(1, LabMachine.Mod(stroke.After[2] - stroke.Before[2]));
        // Rotor hops carry scene rotor indices 2..0 forward and 0..2 back, with disc contacts.
        Assert.Equal([2, 1, 0], stroke.Hops.Skip(1).Take(3).Select(h => h.Rotor));
        Assert.Equal([0, 1, 2], stroke.Hops.Skip(5).Take(3).Select(h => h.Rotor));
        Assert.All(stroke.Hops.Where(h => h.Stage == SignalStage.Rotor),
            h => { Assert.InRange(h.LocalInput, 0, 25); Assert.InRange(h.LocalOutput, 0, 25); });
    }

    [Fact]
    public void Wirings_Expose_Rotors_I_II_III_In_Scene_Order()
    {
        Assert.Equal(3, LabMachine.Wirings.Count);
        Assert.All(LabMachine.Wirings, wiring => Assert.Equal(26, wiring.Length));
        Assert.StartsWith("EKMFLGDQ", LabMachine.Wirings[0]); // rotor I
        Assert.StartsWith("BDFHJLCPR", LabMachine.Wirings[2]); // rotor III (fast)
    }

    [Fact]
    public void Configure_Rejects_Invalid_Settings_Without_Changing_State()
    {
        var machine = new LabMachine();
        Assert.Throws<ArgumentException>(() => machine.Configure("A1A", "AAA", ""));
        Assert.Throws<ArgumentException>(() => machine.Configure("AAA", "AAA", "AB AB"));
        Assert.Throws<ArgumentException>(() => machine.Configure("AAA", "AAA",
            "AB CD EF GH IJ KL MN OP QR ST UV"));
        Assert.Equal("AAA", machine.Positions);

        machine.Configure("MCK", "BDF", "AB CD");
        Assert.Equal("MCK", machine.Positions);
        Assert.Equal("BDF", machine.Rings);
        Assert.Equal(2, machine.PlugboardPairs.Count);
    }

    [Fact]
    public void Same_Settings_Decrypt_The_Ciphertext()
    {
        var encoder = new LabMachine();
        encoder.Configure("AAA", "AAA", "AB CD");
        var cipher = new string("HELLOWORLD".Select(encoder.Press).Select(s => s.Output).ToArray());

        var decoder = new LabMachine();
        decoder.Configure("AAA", "AAA", "AB CD");
        var plain = new string(cipher.Select(decoder.Press).Select(s => s.Output).ToArray());
        Assert.Equal("HELLOWORLD", plain);
    }
}
