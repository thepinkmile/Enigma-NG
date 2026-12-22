using CommunityToolkit.Mvvm.ComponentModel;

namespace GUI_App.Slices.Map;

/// <summary>A location relevant to Enigma / cipher-machine history.</summary>
/// <param name="Name">Place name.</param>
/// <param name="Country">Country.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
public sealed record MachineLocation(string Name, string Country, string Description);

/// <summary>
/// Educational Map slice (wireframe 06): where the machines were built, used and broken,
/// with a location detail pane. The map surface itself is a placeholder for M4; the
/// content-library research pass will supply richer per-location histories from <c>src\Data</c>.
/// </summary>
public sealed partial class MapViewModel : ObservableObject
{
    [ObservableProperty] private MachineLocation? _selected;

    public IReadOnlyList<MachineLocation> Locations { get; } =
    [
        new("Bletchley Park", "United Kingdom", "Headquarters of Britain's Government Code and Cypher School; home of the Bombe and the Enigma-breaking effort."),
        new("Berlin", "Germany", "Centre of Enigma manufacture, distribution and military cipher administration."),
        new("Poznań / Warsaw", "Poland", "The Polish Cipher Bureau achieved the first reconstruction of the Enigma's wiring in the early 1930s."),
        new("Paris", "France", "Host to the German military cipher school and, today, an Enigma museum collection."),
        new("Washington, D.C.", "United States", "US signals intelligence and the development of the heavier SIGABA rotor machine."),
        new("Lorient / La Pallice", "France", "Atlantic U-boat bases whose traffic was a primary target of Allied Enigma cryptanalysis."),
    ];

    public MapViewModel() => Selected = Locations[0];
}