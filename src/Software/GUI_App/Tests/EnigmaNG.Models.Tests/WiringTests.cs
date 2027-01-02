namespace ThePinkMile.Enigmatic.Models.Tests;

public class WiringTests
{
    [Fact]
    public void Identity_Maps_Every_Position_To_Itself()
    {
        var w = Wiring.Identity(26);
        for (var i = 0; i < 26; i++) Assert.Equal(i, w[i]);
        Assert.True(w.IsInvolution);
    }

    [Fact]
    public void Constructor_Rejects_Non_Permutations()
    {
        Assert.Throws<ArgumentException>(() => new Wiring([0, 0, 1])); // duplicate output
        Assert.Throws<ArgumentException>(() => new Wiring([0, 3, 1])); // 3 out of range for size 3
        Assert.Throws<ArgumentException>(() => new Wiring([]));        // empty
    }

    [Fact]
    public void FromCharacterMap_Builds_Rotor_I_Wiring()
    {
        // Rotor I over A-Z: position 0 (A) maps to E (4).
        var w = Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26);
        Assert.Equal(4, w[0]);
        Assert.Equal(26, w.Size);
    }

    [Fact]
    public void FromCharacterMap_Rejects_Unknown_Characters_And_Wrong_Length()
    {
        Assert.Throws<ArgumentException>(() => Wiring.FromCharacterMap("EKM1GDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26));
        Assert.Throws<ArgumentException>(() => Wiring.FromCharacterMap("ABC", MachineAlphabet.Alpha26));
    }

    [Fact]
    public void Wiring_FromCharacterMap_Rejects_Unknown_Characters()
    {
        // The unknown-character guard must fire BEFORE the generic range check: pinning the
        // message distinguishes the two ArgumentException sources (a dropped guard would let
        // the value fall through to the Wiring constructor's range validation instead).
        var ex = Assert.Throws<ArgumentException>(
            () => Wiring.FromCharacterMap("EKM1LGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26));
        Assert.Contains("not in alphabet", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Inverse_Undoes_The_Mapping()
    {
        var w = Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26);
        var inv = w.Inverse();
        for (var i = 0; i < w.Size; i++) Assert.Equal(i, inv[w[i]]);
    }

    [Fact]
    public void FromPairs_Builds_Involution_And_Rejects_Bad_Pairs()
    {
        var w = Wiring.FromPairs(26, (0, 1), (2, 3));
        Assert.True(w.IsInvolution);
        Assert.Equal(1, w[0]);
        Assert.Equal(0, w[1]);
        Assert.Equal(24, w[24]); // unpaired maps to itself

        Assert.Throws<ArgumentException>(() => Wiring.FromPairs(26, (0, 0)));          // self-pair
        Assert.Throws<ArgumentException>(() => Wiring.FromPairs(26, (0, 1), (1, 2)));  // reuse
        Assert.Throws<ArgumentException>(() => Wiring.FromPairs(26, (0, 26)));          // out of range
    }
}