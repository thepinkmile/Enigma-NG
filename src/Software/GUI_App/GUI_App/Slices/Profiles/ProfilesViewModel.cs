using CommunityToolkit.Mvvm.ComponentModel;

namespace ThePinkMile.Enigmatic.Slices.Profiles;

/// <summary>A person associated with Enigma / cipher-machine history.</summary>
/// <param name="Name">Full name.</param>
/// <param name="Role">Nationality / role label.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
/// <param name="Image">Embedded portrait filename under Assets/Images, or null for a placeholder.</param>
/// <param name="Attribution">Licence attribution shown under the portrait (null when none required).</param>
public sealed record CipherProfile(
    string Name,
    string Role,
    string Description,
    string? Image = null,
    string? Attribution = null);

/// <summary>
/// Educational Profiles slice (wireframe 07): the people and operators behind the machines,
/// with a profile detail pane. Portraits are the PD / CC / CC0 assets in <c>src\Data\images</c>
/// (see manifest.md); biographies are drawn from the <c>src\Data</c> content library. This list
/// covers every individual with a licence-clear portrait — the full runtime-integration plan for
/// loading all 30 library profiles is in <c>TASK_LOG/CONTENT_INTEGRATION.md</c>.
/// </summary>
public sealed partial class ProfilesViewModel : ObservableObject
{
    [ObservableProperty] private CipherProfile? _selected;

    public IReadOnlyList<CipherProfile> Profiles { get; } =
    [
        new("Julius Caesar", "Rome — General & Statesman",
            "Roman leader whose shifted-letter cipher (c. 50 BC) was the first systematic military encryption.",
            "julius-caesar.jpg", "Marble bust photo: Ricardo André Frantz / CC BY"),
        new("Leon Battista Alberti", "Renaissance Italy — Polymath",
            "Invented the polyalphabetic cipher disc (c. 1467) — the first cipher device and a leap beyond paper ciphers.",
            "leon-battista-alberti.jpg"),
        new("Johannes Trithemius", "Germany — Abbot & Scholar",
            "Introduced the tabula recta in Polygraphia (1508), the key-array foundation of the Vigenère cipher.",
            "trithemius.jpg"),
        new("Arthur Scherbius", "Germany — Engineer",
            "Patented the Enigma cipher machine in 1918; his Chiffriermaschinen AG brought the rotor machine to market.",
            "arthur-scherbius.jpg"),
        new("Marian Rejewski", "Poland — Mathematician",
            "First to reconstruct the Enigma's rotor wiring using permutation theory, alongside Różycki and Zygalski.",
            "marian-rejewski.jpg", "Marian Rejewski's daughter / CC BY-SA 4.0, via Wikimedia Commons"),
        new("Jerzy Różycki", "Poland — Mathematician",
            "Polish Cipher Bureau cryptanalyst who, with Rejewski, broke the military Enigma's wiring in 1932.",
            "jerzy-rozycki.jpg"),
        new("Henryk Zygalski", "Poland — Mathematician",
            "Designed the perforated 'Zygalski sheets' that helped the Poles read Enigma messages before 1939.",
            "henryk-zygalski.jpg"),
        new("Alan Turing", "United Kingdom — Mathematician",
            "Designed the Bombe at Bletchley Park and shaped the cryptanalytic effort and the theory of computation.",
            "alan-turing.jpg"),
        new("Hugh Alexander", "United Kingdom — Cryptanalyst",
            "Chess champion turned Bletchley Park head of research; later Chief of Staff at GCHQ.",
            "hugh-alexander.jpg", "CC0, via Wikimedia Commons"),
        new("William Friedman", "United States — Cryptanalyst",
            "Co-founder of US signals intelligence; led American cryptanalysis and the SIGABA programme.",
            "william-friedman.jpg", "PD-USGov-NSA"),
        new("Winston Churchill", "United Kingdom — Prime Minister",
            "Championed ultra intelligence and its secrecy during the Second World War.",
            "winston-churchill.jpg", "Library of Congress Prints & Photographs Division"),
        new("Colin Grazier", "United Kingdom — Royal Navy",
            "With Francis Fasson, drowned boarding U-559 in October 1942 recovering Enigma material; posthumous George Cross.",
            "colin-grazier-memorial.jpg", "Memorial relief: Chris Buet / Geograph Britain and Ireland / CC BY-SA 2.0"),
        new("Charles Babbage", "United Kingdom — Polymath",
            "Victorian computing pioneer whose design lineage runs through to the rotor machines.",
            "charles-babbage.jpg"),
        new("Charles Wheatstone", "United Kingdom — Scientist",
            "Telegraph and bridgecipher pioneer; a figure in the lineage of British codebreaking.",
            "charles-wheatstone.jpg"),
        new("Blaise de Vigenère", "France — Diplomat",
            "Renaissance diplomat described as the author of the polyalphabetic 'cipher of the kings'.",
            "blaise-de-vigenere.jpg"),
        new("Al-Kindi", "Abbasid court — Polymath",
            "9th-century polymath whose manuscript laid out the first known framework for cryptanalysis.",
            "al-kindi-manuscript.png"),
    ];

    public ProfilesViewModel() => Selected = Profiles[0];
}