using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Visualization;

/// <summary>Stage of the signal path, as the 3D scene draws it (ported from the
/// CodeBreakers reference implementation so <see cref="MachineScene"/> is unchanged).</summary>
public enum SignalStage
{
    Unknown,
    Plugboard,
    Rotor,
    Reflector,
    Stator,
}

/// <summary>One hop of a <see cref="KeyStroke"/> in scene terms. <paramref name="Rotor"/> is the
/// scene rotor index (0 = leftmost/slow rotor I … 2 = rightmost/fast rotor III) and the
/// <c>Local*</c> values are disc contact positions (electrical position + position − ring).</summary>
public sealed record SignalHop(SignalStage Stage, int Input, int Output, int Rotor = -1,
    int LocalInput = -1, int LocalOutput = -1, bool Returning = false);

/// <summary>Result of one key press, shaped for <see cref="MachineScene.Play"/>:
/// rotor positions before/after the press (scene order) and the full nine-hop signal path.</summary>
public sealed record KeyStroke(char Input, char Output, string Before, string After,
    IReadOnlyList<SignalHop> Hops);

/// <summary>
/// Fixed reflector wiring for the 3D scene's reflector housing. The scene models the
/// historical UKW-B geometry; <see cref="EnigmaI.UKW_B"/> supplies the app model's UKW-B wiring.
/// </summary>
public sealed class Reflector
{
    private readonly Wiring _wiring;

    public Reflector(Wiring wiring)
    {
        ArgumentNullException.ThrowIfNull(wiring);
        if (!wiring.IsInvolution) throw new ArgumentException("Reflector wiring must be an involution.", nameof(wiring));
        _wiring = wiring;
    }

    /// <summary>Domain size of the reflector mapping.</summary>
    public int Size => _wiring.Size;

    public int Reflect(int position) => _wiring[position];

    /// <summary>Historical Enigma I reflectors, by name.</summary>
    public static class EnigmaI
    {
        /// <summary>UKW-B ("YRUHQSLDPXNGOKMIEBFZCWVJAT"), the scene's default reflector.</summary>
        public static Reflector UKW_B() => new(DefaultVariant.Reflectors.Single(r => r.Id == "UKW-B").Wiring);
    }

    internal static readonly Alpha26HistoricalVariant DefaultVariant = new();
}

/// <summary>One rotor of the visualized machine, in scene order (0 = rotor I … 2 = rotor III).</summary>
/// <param name="Wiring">The rotor permutation over A–Z.</param>
/// <param name="TurnoverIndex">Turnover position that drives the stepping rules.</param>
public readonly record struct RotorSpec(Wiring Wiring, int TurnoverIndex);

/// <summary>
/// Adapter that lets the ported CodeBreakers <see cref="MachineScene"/> drive the app's own
/// <see cref="MachineSimulator"/>: it owns an Enigma-shaped pipeline (keyboard → plugboard →
/// three rotors → reflector → lampboard) built from <c>EnigmaNG.Models</c> wirings and reports
/// rotor state and key strokes in the scene's conventions.
/// <para>
/// Index conventions: the scene numbers rotors 0–2 left-to-right with 2 as the fast (right)
/// rotor III; the app numbers rotor slots fastest-first, so scene rotor <c>r</c> is app slot
/// <c>2 − r</c>. Rotor positions/rings/wirings and <see cref="KeyStroke.Before"/>/<c>After</c>
/// strings are scene-order (index 0 = rotor I).
/// </para>
/// </summary>
public sealed class LabMachine
{
    /// <summary>Default rotor wirings I/II/III (historical Enigma), scene order.</summary>
    public static IReadOnlyList<string> Wirings { get; } = Array.AsReadOnly(
        new[] { "III", "II", "I" }
            .Select(id => Reflector.DefaultVariant.Rotors.Single(r => r.Id == id))
            .Select(rotor => new string(Enumerable.Range(0, 26)
                .Select(p => (char)('A' + rotor.Wiring[p])).ToArray()))
            .Reverse()
            .ToArray());

    private readonly IReadOnlyList<RotorSpec> _rotorSpecs; // scene order: 0 = I … 2 = III
    private readonly Reflector _reflector;
    private MachineSimulator _simulator;
    private IReadOnlyList<(int First, int Second)> _plugboardPairs;

    public LabMachine() : this(DefaultRotorSpecs(), Reflector.EnigmaI.UKW_B())
    {
    }

    public LabMachine(IReadOnlyList<RotorSpec> rotorSpecs, Reflector reflector)
    {
        ArgumentNullException.ThrowIfNull(rotorSpecs);
        if (rotorSpecs.Count != 3) throw new ArgumentException("The scene visualizes exactly three rotors.", nameof(rotorSpecs));
        ArgumentNullException.ThrowIfNull(reflector);
        if (rotorSpecs.Any(s => s.Wiring.Size != 26) || reflector.Size != 26)
            throw new ArgumentException("The scene requires 26-position rotors and reflector.", nameof(rotorSpecs));
        _rotorSpecs = rotorSpecs.ToArray();
        _reflector = reflector;
        _simulator = BuildSimulator("AAA", "AAA", []);
        _plugboardPairs = [];
    }

    /// <summary>The underlying app-model simulator (stepping + signal path with trace).</summary>
    public MachineSimulator Simulator => _simulator;

    /// <summary>Rotor window letters, scene order (index 0 = rotor I … 2 = rotor III).</summary>
    public string Positions => SceneOrder(_simulator.Pipeline.Rotors.Select(static r => r.Position));

    /// <summary>Ring setting letters, scene order.</summary>
    public string Rings => SceneOrder(_simulator.Pipeline.Rotors.Select(static r => r.RingSetting));

    /// <summary>Configured plugboard pairs as position indices.</summary>
    public IReadOnlyList<(int First, int Second)> PlugboardPairs => _plugboardPairs;

    /// <summary>
    /// Rebuilds the machine with the given rotor windows, ring settings and plugboard
    /// (space-separated pairs like "AB CD"). Positions and rings must each be exactly three
    /// A–Z letters; the plugboard holds at most ten pairs of distinct letters.
    /// </summary>
    public void Configure(string positions, string rings, string plugboard)
    {
        positions = ParseLetters(positions, nameof(positions));
        rings = ParseLetters(rings, nameof(rings));
        ArgumentNullException.ThrowIfNull(plugboard);
        var pairs = plugboard.ToUpperInvariant().Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (pairs.Length > 10) throw new ArgumentException("Use at most ten plugboard pairs.");
        var used = new HashSet<char>();
        var connections = new List<(int, int)>();
        foreach (var pair in pairs)
        {
            if (pair.Length != 2 || pair.Any(static c => c is < 'A' or > 'Z') ||
                pair[0] == pair[1] || !used.Add(pair[0]) || !used.Add(pair[1]))
                throw new ArgumentException("Plugboard pairs must be distinct A-Z letters, e.g. AB CD.");
            connections.Add((pair[0] - 'A', pair[1] - 'A'));
        }

        _simulator = BuildSimulator(positions, rings, connections);
        _plugboardPairs = Array.AsReadOnly(connections.ToArray());
    }

    /// <summary>Steps the machine and returns the press in scene form (nine-hop trace,
    /// scene-order rotor windows before/after the step).</summary>
    public KeyStroke Press(char letter)
    {
        letter = char.ToUpperInvariant(letter);
        if (letter is < 'A' or > 'Z') throw new ArgumentOutOfRangeException(nameof(letter), "Use A-Z only.");

        var before = _simulator.Pipeline.Rotors.Select(static r => r.Position).ToArray(); // app slot order
        var stroke = _simulator.ExecuteKey(letter);
        if (stroke.Trace.Count != 9)
            throw new InvalidOperationException("The 3D scene requires the classic nine-hop Enigma path.");

        var hops = new List<SignalHop>(9);
        foreach (var (hop, index) in stroke.Trace.Select((h, i) => (h, i)))
        {
            switch (hop.Stage)
            {
                case MachineStageKind.Plugboard:
                    hops.Add(new SignalHop(SignalStage.Plugboard, hop.From, hop.To,
                        Returning: hop.IsReturn));
                    break;
                case MachineStageKind.Reflector:
                    hops.Add(new SignalHop(SignalStage.Reflector, hop.From, hop.To));
                    break;
                case MachineStageKind.Rotor:
                {
                    // App slot order is fastest-first; the scene numbers rotors left-to-right.
                    var slot = hop.RotorSlot ?? throw new InvalidOperationException("Rotor hop without a slot.");
                    var rotor = _simulator.Pipeline.Rotors[slot];
                    var offset = rotor.Position - rotor.RingSetting;
                    hops.Add(new SignalHop(SignalStage.Rotor, hop.From, hop.To, 2 - slot,
                        Mod(hop.From + offset), Mod(hop.To + offset), hop.IsReturn));
                    break;
                }
                default:
                    throw new InvalidOperationException($"Unexpected stage {hop.Stage} in the signal trace.");
            }
        }

        return new KeyStroke(letter, stroke.Output,
            SceneOrder(before), SceneOrder(stroke.PositionsAfter), hops.AsReadOnly());
    }

    public static int Mod(int value) => ((value % 26) + 26) % 26;

    /// <summary>Historical Enigma I rotor specs in scene order (I, II, III).</summary>
    public static IReadOnlyList<RotorSpec> DefaultRotorSpecs()
    {
        var variant = Reflector.DefaultVariant;
        return
        [
            new(variant.Rotors.Single(r => r.Id == "I").Wiring, 16),
            new(variant.Rotors.Single(r => r.Id == "II").Wiring, 4),
            new(variant.Rotors.Single(r => r.Id == "III").Wiring, 21),
        ];
    }

    private MachineSimulator BuildSimulator(string positions, string rings, IReadOnlyList<(int First, int Second)> pairs)
    {
        var plugboard = Wiring.FromPairs(26, [.. pairs]);
        // App pipeline is fastest-first: scene rotor 2 (III) is slot 0, scene rotor 0 (I) is slot 2.
        var pipeline = new MachinePipeline(
        [
            MachineStage.Keyboard(),
            MachineStage.Plugboard(plugboard),
            MachineStage.RotorStage_(ToRotor(_rotorSpecs[2], positions, rings, 2)),
            MachineStage.RotorStage_(ToRotor(_rotorSpecs[1], positions, rings, 1)),
            MachineStage.RotorStage_(ToRotor(_rotorSpecs[0], positions, rings, 0)),
            MachineStage.Reflector(BuildReflectorWiring()),
            MachineStage.Lampboard(),
        ]);
        return new MachineSimulator(pipeline, SteppingRuleSet.HistoricalClassic(3), MachineAlphabet.Alpha26);
    }

    // Reconstruct the involution from the Reflector shim so the simulator and the scene
    // always agree on the reflector mapping.
    private Wiring BuildReflectorWiring()
    {
        var map = new int[26];
        for (var i = 0; i < 26; i++) map[i] = _reflector.Reflect(i);
        return new Wiring(map);
    }

    // positions/rings are scene-order strings (index 0 = rotor I … 2 = rotor III).
    private static RotorStage ToRotor(RotorSpec spec, string positions, string rings, int sceneIndex) =>
        new(spec.Wiring, spec.TurnoverIndex, positions[sceneIndex] - 'A', rings[sceneIndex] - 'A');

    private string SceneOrder(IEnumerable<int> slotOrderValues)
    {
        var values = slotOrderValues.ToArray();
        // App slot order is fastest-first; scene order is rotor I (slow) first.
        return new string([.. values.Reverse().Select(static v => (char)('A' + Mod(v)))]);
    }

    private static string ParseLetters(string value, string name)
    {
        ArgumentNullException.ThrowIfNull(value, name);
        value = value.ToUpperInvariant();
        if (value.Length != 3 || value.Any(static c => c is < 'A' or > 'Z'))
            throw new ArgumentException("Positions and rings must each contain exactly three A-Z letters.", name);
        return value;
    }
}