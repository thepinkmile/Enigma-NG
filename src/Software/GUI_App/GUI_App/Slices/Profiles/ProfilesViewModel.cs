using CommunityToolkit.Mvvm.ComponentModel;

namespace GUI_App.Slices.Profiles;

/// <summary>A person associated with Enigma / cipher-machine history.</summary>
/// <param name="Name">Full name.</param>
/// <param name="Role">Nationality / role label.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
public sealed record CipherProfile(string Name, string Role, string Description);

/// <summary>
/// Educational Profiles slice (wireframe 07): the people and operators behind the machines,
/// with a profile detail pane. Representative figures are included; the content-library
/// research pass will expand these from <c>src\Data</c> (which already holds portrait images).
/// </summary>
public sealed partial class ProfilesViewModel : ObservableObject
{
    [ObservableProperty] private CipherProfile? _selected;

    public IReadOnlyList<CipherProfile> Profiles { get; } =
    [
        new("Marian Rejewski", "Poland — Mathematician", "First to reconstruct the Enigma's rotor wiring using permutation theory, alongside Różycki and Zygalski."),
        new("Alan Turing", "United Kingdom — Mathematician", "Designed the Bombe at Bletchley Park and shaped the cryptanalytic effort and the theory of computation."),
        new("Gordon Welchman", "United Kingdom — Mathematician", "Added the diagonal board to the Bombe, dramatically accelerating Enigma attack."),
        new("Arvid Damm", "Sweden — Engineer", "Swedish engineer whose Enigma AB laid the groundwork for the commercial rotor machine."),
        new("Willi Korn", "Germany — Engineer", "Deutsche Werk's engineer who drove the commercial and military development of Enigma."),
        new("Frank Rowlett", "United States — Cryptanalyst", "Key figure in US signals intelligence and the heavier SIGABA rotor machine."),
    ];

    public ProfilesViewModel() => Selected = Profiles[0];
}