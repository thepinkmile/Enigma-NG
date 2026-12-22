using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Slices.History;

/// <summary>One row of the rotor/reflector specifications table.</summary>
/// <param name="Name">Rotor or reflector name (e.g. "Rotor I", "UKW-B").</param>
/// <param name="Wiring">Output mapping A→Z as characters.</param>
/// <param name="Turnover">Turnover letter, or empty for reflectors.</param>
public sealed record RotorSpecRow(string Name, string Wiring, string Turnover);

/// <summary>
/// History slice (wireframe 02): the historical dossier for the selected machine — title,
/// period photograph, description, references and a rotor/reflector specification table.
/// The specification table is generated from the <see cref="Alpha26HistoricalVariant"/> model
/// (real wirings + turnovers); the prose is representative pending the content-library
/// research pass, which will populate richer per-machine histories from <c>src\Data</c>.
/// </summary>
public sealed class HistoryViewModel
{
    private readonly Alpha26HistoricalVariant _variant = new();

    public string MachineName { get; } = "Enigma I — Wehrmacht / Luftwaffe (Three-Rotor Standard Machine)";

    public string Subtitle { get; } =
        "German Military Cipher Machine  ·  Adopted 1930  ·  Production approx. 40,000 units  ·  Three Rotors + Plugboard";

    public string ImageCaption { get; } =
        "Enigma I three-rotor machine — standard Wehrmacht / Luftwaffe issue, c. 1940";

    /// <summary>Embedded period photograph (Assets/Images); see src\Data\images\manifest.md.</summary>
    public string Image { get; } = "enigma-i-Wehrmacht.jpg";

    public string ImageAttribution { get; } =
        "Alessandro Nassiri / Museo Nazionale Scienza e Tecnologia Leonardo da Vinci / CC BY-SA, via Wikimedia Commons";

    /// <summary>Representative historical description (content-library research pass will expand per machine).</summary>
    public IReadOnlyList<string> Description { get; } =
    [
        "The Enigma I, also known as the Wehrmacht Enigma or Service Enigma, was the primary cipher " +
        "machine adopted by the German Army (Heer) and Air Force (Luftwaffe) in 1930. It evolved from " +
        "the commercial Enigma D variant, adding a plugboard (Steckerbrett) that dramatically multiplied " +
        "the number of possible key settings. The machine used three interchangeable rotors selected from " +
        "a set of five (I–V), a reflector (UKW-A or UKW-B), and up to ten plugboard pairs.",
        "Bletchley Park codebreakers, led by Alan Turing and Gordon Welchman, attacked Enigma traffic from " +
        "1940 onward using electromechanical Bombe machines. The fundamental weakness exploited was the " +
        "machine's inability to encrypt a letter as itself — a consequence of the reflector design — combined " +
        "with predictable operator procedures (stereotyped cribs). Despite procedural improvements throughout " +
        "the war, the basic Enigma I architecture was never fundamentally redesigned.",
    ];

    public IReadOnlyList<string> References { get; } =
    [
        "Cryptomuseum.com — Enigma I (Wehrmacht / Luftwaffe Service Machine)",
        "Wikipedia: Enigma machine — Wehrmacht variants and key settings",
        "Bletchley Park Trust: How Enigma Was Broken — Turing's Bombe & Crib-Based Attack",
    ];

    /// <summary>Rotor/reflector specification table generated from the historical variant model.</summary>
    public IReadOnlyList<RotorSpecRow> RotorSpecs { get; }

    public HistoryViewModel()
    {
        var rows = new List<RotorSpecRow>();
        foreach (var rotor in _variant.Rotors)
        {
            rows.Add(new RotorSpecRow($"Rotor {rotor.Name}", CharacterMap(rotor.Wiring), TurnoverLetter(rotor.TurnoverIndex)));
        }

        foreach (var reflector in _variant.Reflectors)
        {
            rows.Add(new RotorSpecRow(reflector.Name, CharacterMap(reflector.Wiring), string.Empty));
        }

        RotorSpecs = rows;
    }

    private static string CharacterMap(Wiring wiring) =>
        string.Concat(Enumerable.Range(0, wiring.Size).Select(i => (char)('A' + wiring[i])));

    private static string TurnoverLetter(int turnoverIndex) => ((char)('A' + turnoverIndex)).ToString();
}