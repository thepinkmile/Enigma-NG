using CodeBreakers.Enigma;

namespace CodeBreakers.Visualization;

/// <summary>Validates lab settings and delegates every cipher operation to the existing shared engine.</summary>
public sealed class LabMachine
{
    public EnigmaMachine Engine { get; private set; } = EnigmaMachine.CreateModelI();
    public static IReadOnlyList<string> Wirings { get; } = Array.AsReadOnly(
        EnigmaMachine.CreateModelI().Rotors
            .Select(static r => new string([.. r.Wiring.Select(static p => (char)('A' + p))])).ToArray());
    public string Positions => Engine.GetRotorPositions();
    public string Rings => new([.. Engine.Rotors.Select(static r => (char)('A' + r.RingSetting))]);
    public IReadOnlyList<(int First, int Second)> PlugboardPairs { get; private set; } = [];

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
            // The existing Plugboard API stores directional connections, so supply both directions.
            connections.Add((pair[0] - 'A', pair[1] - 'A'));
            connections.Add((pair[1] - 'A', pair[0] - 'A'));
        }
        Engine = EnigmaMachine.CreateModelI(
            rotorPositions: positions, ringSettings: rings, plugboardPairs: [.. connections]);
        PlugboardPairs = Array.AsReadOnly(connections.Where(static (_, index) => index % 2 == 0).ToArray());
    }

    public KeyStroke Press(char letter)
    {
        letter = char.ToUpperInvariant(letter);
        if (letter is < 'A' or > 'Z') throw new ArgumentOutOfRangeException(nameof(letter), "Use A-Z only.");
        return Engine.EncodeCharWithTrace(letter);
    }

    private static string ParseLetters(string value, string name)
    {
        ArgumentNullException.ThrowIfNull(value, name);
        value = value.ToUpperInvariant();
        if (value.Length != 3 || value.Any(static c => c is < 'A' or > 'Z'))
            throw new ArgumentException("Positions and rings must each contain exactly three A-Z letters.", name);
        return value;
    }

    public static int Mod(int value) => (value % 26 + 26) % 26;
}
