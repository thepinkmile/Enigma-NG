namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Enigma I replica tests. Golden vectors were verified against the CodeBreakers
/// reference implementation (oracle run 2026-12-22, see TASK_LOG) before being embedded.
/// </summary>
public class SimulatorTests
{
    private static readonly Wiring RotorI = Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26);
    private static readonly Wiring RotorII = Wiring.FromCharacterMap("AJDKSIRUXBLHWTMCQGZNPYFVOE", MachineAlphabet.Alpha26);
    private static readonly Wiring RotorIII = Wiring.FromCharacterMap("BDFHJLCPRTXVZNYEIWGAKMUSQO", MachineAlphabet.Alpha26);
    private static readonly Wiring Ukwb = Wiring.FromCharacterMap("YRUHQSLDPXNGOKMIEBFZCWVJAT", MachineAlphabet.Alpha26);

    /// <summary>
    /// Builds a classic Enigma pipeline. Signal order from the keyboard:
    /// [Keyboard, Plugboard, fast rotor, ..., slow rotor, Reflector, Lampboard].
    /// positions/rings are given left-to-right (slow-to-fast) like the historical notation.
    /// </summary>
    private static MachineSimulator EnigmaI(Wiring fast, Wiring middle, Wiring slow,
        int fastPos, int midPos, int slowPos, int fastRing, int midRing, int slowRing,
        Wiring? reflector = null, (int, int)[]? plugPairs = null, bool plugboardAfterReflector = false,
        int fastTurn = 21, int midTurn = 4, int slowTurn = 16, Wiring? plugboardWiring = null)
    {
        var rotors = new[]
        {
            MachineStage.RotorStage_(new RotorStage(fast, fastTurn, fastPos, fastRing), "fast"),
            MachineStage.RotorStage_(new RotorStage(middle, midTurn, midPos, midRing), "middle"),
            MachineStage.RotorStage_(new RotorStage(slow, slowTurn, slowPos, slowRing), "slow")
        };

        var plugboard = MachineStage.Plugboard(plugboardWiring ?? Wiring.FromPairs(26, plugPairs ?? []));
        var reflect = MachineStage.Reflector(reflector ?? Ukwb);

        List<MachineStage> middleStages = plugboardAfterReflector
            ? [rotors[0], rotors[1], rotors[2], reflect, plugboard]
            : [plugboard, rotors[0], rotors[1], rotors[2], reflect];

        var pipeline = new MachinePipeline(
            [MachineStage.Keyboard(), .. middleStages, MachineStage.Lampboard()]);

        return new MachineSimulator(pipeline, SteppingRuleSet.HistoricalClassic(3), MachineAlphabet.Alpha26);
    }

    private static MachineSimulator DefaultEnigmaI() =>
        EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0);

    [Theory]
    [InlineData("AAAAA", "BDZGO")]          // classic vector (oracle-verified)
    [InlineData("HELLO", "ILBDA")]          // oracle-verified
    public void Golden_Vectors_Match_The_Reference_Oracle(string input, string expected)
    {
        Assert.Equal(expected, DefaultEnigmaI().ExecuteText(input));
    }

    [Fact]
    public void Plugboard_Round_Trips_And_Stays_Symmetric()
    {
        // NOTE (A-006 resolved): the owner's physical plugboard is a ONE-WAY traversal;
        // historical machines are mimicked by configuring two passes with opposing (inverse)
        // wirings. The model accepts ANY permutation at plugboard construction. This test uses
        // a symmetric involution (Wiring.FromPairs) — the historical convenience — because
        // encode -> reset -> decode reciprocity holds for involutions. One-way plugboards are
        // accepted and deterministic but not self-reciprocal (see OneWay_Plugboard_* tests).
        // Plugboard golden vectors from the CodeBreakers oracle are deliberately NOT reused.
        var sim = EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0, plugPairs: [(0, 1), (2, 3)]);
        const string plain = "HELLOWORLD"; // no spaces: the alphabet has no space character
        var cipher = sim.ExecuteText(plain);
        sim.ResetRotorPositions(0, 0, 0);
        Assert.Equal(plain, sim.ExecuteText(cipher));

        // Different plugboard, same property.
        var sim2 = EnigmaI(RotorIII, RotorII, RotorI, 3, 1, 2, 0, 0, 0, plugPairs: [(4, 5), (6, 7), (8, 9)]);
        var cipher2 = sim2.ExecuteText(plain);
        sim2.ResetRotorPositions(3, 1, 2);
        Assert.Equal(plain, sim2.ExecuteText(cipher2));
    }

    [Fact]
    public void OneWay_Plugboard_Is_Accepted_And_TwoInverse_Passes_Are_Reciprocal()
    {
        // A-006 (resolved): the owner's plugboard is a one-way traversal, so ANY permutation
        // is valid at construction. Build a genuinely asymmetric wiring and its inverse — the
        // two-pass pattern used to mimic historical machines.
        const int size = 26;
        var oneWay = new Wiring(Enumerable.Range(0, size).Select(i => (i * 7 + 3) % size).ToArray());
        Assert.False(oneWay.IsInvolution, "sanity: this wiring should be one-way.");
        var inverse = oneWay.Inverse();

        // Construction must not throw for a one-way wiring.
        var stage = MachineStage.Plugboard(oneWay);
        Assert.NotNull(stage.Pairing);

        // Two inverse passes compose to the identity at the plugboard: P then P^-1 = identity.
        for (var i = 0; i < size; i++)
        {
            Assert.Equal(i, inverse[oneWay[i]]);
        }

        // End-to-end: a machine with a one-way plugboard encodes deterministically
        // (same plaintext + same rotor start -> same ciphertext), even though it is not
        // self-reciprocal like an involution plugboard.
        var sim = EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0, plugboardWiring: oneWay);
        var cipher = sim.ExecuteText("HELLO");
        Assert.Equal(5, cipher.Length);
        sim.ResetRotorPositions(0, 0, 0);
        Assert.Equal(cipher, sim.ExecuteText("HELLO"));
    }

    [Fact]
    public void Different_Rotor_Order_Changes_Output_As_Expected()
    {
        // Oracle: I II IV / AAA / AAA / UKW-B (no plugboard — vector valid, see A-006):
        // "HELLO" -> "BFHSZ". Left-to-right I II IV means slow=I, middle=II, fast=IV.
        var rotorIV = Wiring.FromCharacterMap("ESOVPZJAYQUIRHXLNFTGKDCMWB", MachineAlphabet.Alpha26);
        var sim = EnigmaI(rotorIV, RotorII, RotorI, 0, 0, 0, 0, 0, 0, fastTurn: 9 /* J */);
        Assert.Equal("BFHSZ", sim.ExecuteText("HELLO"));
    }

    [Fact]
    public void Ring_And_Position_Settings_Match_The_Oracle()
    {
        // Oracle: I II III / positions BDZ / rings BDF / UKW-B: "SECRETMESSAGE" -> "KLLLGFDLPNOZK".
        var sim = EnigmaI(RotorIII, RotorII, RotorI,
            fastPos: 25, midPos: 3, slowPos: 1,   // BDZ left-to-right = I:B, II:D, III:Z
            fastRing: 5, midRing: 3, slowRing: 1); // BDF left-to-right
        Assert.Equal("KLLLGFDLPNOZK", sim.ExecuteText("SECRETMESSAGE"));
    }

    [Fact]
    public void Encode_Then_Decode_Round_Trips_With_Position_Reset()
    {
        var sim = EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0, plugPairs: [(0, 1), (2, 3)]);
        const string plain = "THEQUICKBROWNFOX";
        var cipher = sim.ExecuteText(plain);
        sim.ResetRotorPositions(0, 0, 0); // mechanical reality: positions must be reset to decode
        Assert.Equal(plain, sim.ExecuteText(cipher));
    }

    [Fact]
    public void Middle_Rotor_Anomaly_Shows_In_Live_Positions()
    {
        // Oracle-verified trace (see SteppingEngineTests): from UDA, five presses give
        // VDA -> WEA -> XFB (anomaly) -> YFB -> ZFB. Positions are fastest-first [III, II, I].
        var sim = DefaultEnigmaI();
        sim.ResetRotorPositions(20, 3, 0);
        var expected = new[]
        {
            new[] { 21, 3, 0 },
            new[] { 22, 4, 0 },
            new[] { 23, 5, 1 },
            new[] { 24, 5, 1 },
            new[] { 25, 5, 1 }
        };
        foreach (var press in expected)
        {
            var stroke = sim.ExecuteKey('A');
            Assert.Equal(press, stroke.PositionsAfter);
        }
    }

    [Fact]
    public void Trace_Records_Forward_And_Return_Hops()
    {
        var sim = DefaultEnigmaI();
        var stroke = sim.ExecuteKey('A');
        // Forward: plugboard + 3 rotors + reflector = 5 hops; return: 3 rotors + plugboard = 4.
        Assert.Equal(9, stroke.Trace.Count);
        Assert.Equal(5, stroke.Trace.Count(h => !h.IsReturn));
        Assert.Equal(4, stroke.Trace.Count(h => h.IsReturn));
        Assert.Contains(stroke.Trace, h => h.Stage == MachineStageKind.Reflector && !h.IsReturn);
        Assert.DoesNotContain(stroke.Trace, h => h.Stage == MachineStageKind.Reflector && h.IsReturn);
        Assert.Equal(3, stroke.Trace.Count(h => h.Stage == MachineStageKind.Rotor && !h.IsReturn));
    }

    [Fact]
    public void Plugboard_After_Reflector_Is_Traversed_On_The_Return_Path()
    {
        // Owner feature: plugboard placed after the reflector.
        var sim = EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0,
            plugPairs: [(0, 1)], plugboardAfterReflector: true);
        var stroke = sim.ExecuteKey('A');
        var plugHops = stroke.Trace.Where(h => h.Stage == MachineStageKind.Plugboard).ToList();
        Assert.Equal(2, plugHops.Count);
        Assert.Contains(plugHops, h => !h.IsReturn);
        Assert.Contains(plugHops, h => h.IsReturn);

        // Round-trip on a FRESH machine (the stroke above already advanced the rotors):
        // reset first so encode and decode start from identical positions.
        var sim2 = EnigmaI(RotorIII, RotorII, RotorI, 0, 0, 0, 0, 0, 0,
            plugPairs: [(0, 1)], plugboardAfterReflector: true);
        var cipher = sim2.ExecuteText("TEST");
        sim2.ResetRotorPositions(0, 0, 0);
        Assert.Equal("TEST", sim2.ExecuteText(cipher));
    }

    [Fact]
    public void Unknown_Character_Is_Rejected()
    {
        var sim = DefaultEnigmaI();
        Assert.Throws<ArgumentException>(() => sim.ExecuteKey('1'));
    }
}