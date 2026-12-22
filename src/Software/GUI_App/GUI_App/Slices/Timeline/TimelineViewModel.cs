using CommunityToolkit.Mvvm.ComponentModel;

namespace GUI_App.Slices.Timeline;

/// <summary>One event on the cipher-machine timeline.</summary>
/// <param name="Year">Era year (negative = BCE, not used here).</param>
/// <param name="Title">Short event title.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
public sealed record TimelineEvent(int Year, string Title, string Description);

/// <summary>
/// Educational Timeline slice (wireframe 05): the history of cipher machines era by era,
/// with an event detail pane. Representative historical milestones are included; the
/// content-library research pass will expand these from <c>src\Data</c>.
/// </summary>
public sealed partial class TimelineViewModel : ObservableObject
{
    [ObservableProperty] private TimelineEvent? _selected;

    public IReadOnlyList<TimelineEvent> Events { get; } =
    [
        new(1918, "Hebern rotor machine", "Edward Hebern files US patents for a rotor-based cipher machine, planting the seed of electromechanical cryptography."),
        new(1919, "Damm's Enigma", "Arvid Damm founds Enigma AB and conceives the rotor cipher machine that bears his collaborator's name."),
        new(1923, "Commercial Enigma", "The Enigma machine is launched commercially in Germany, adapted for business and diplomatic use."),
        new(1925, "Military adoption", "German military services begin adopting modified Enigma machines; the Wehrmacht version follows in 1930."),
        new(1932, "Polish breakthrough", "The Polish Cipher Bureau — Marian Rejewski, Jerzy Różycki and Henryk Zygalski — reconstructs the Enigma's wiring using permutation theory."),
        new(1940, "Bletchley Park", "Alan Turing and Gordon Welchman develop the Bombe, electromechanically attacking Enigma traffic with cribs."),
        new(1942, "U-110 and U-559", "Royal Navy commandos seize Enigma materials and key documents from U-boats, easing Allied cryptanalysis."),
        new(1945, "War's end", "Allied ultra intelligence from Enigma and cipher machines proves decisive across every theatre."),
    ];

    public TimelineViewModel() => Selected = Events[0];
}