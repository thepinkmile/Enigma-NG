using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Controls;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>Which side a location belonged to (drives pin colour).</summary>
public enum Alliance
{
    Allied,
    Axis,
}

/// <summary>A location relevant to Enigma / cipher-machine history.</summary>
/// <param name="Name">Place name.</param>
/// <param name="Country">Country.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
/// <param name="Latitude">Latitude in degrees (positive north).</param>
/// <param name="Longitude">Longitude in degrees (positive east).</param>
/// <param name="Alliance">Side of the conflict (pin colour).</param>
/// <param name="EventCount">Number of associated events (shown under the pin).</param>
/// <param name="Image">Embedded place photo filename under Assets/Images, or null.</param>
/// <param name="Events">Timeline event titles associated with the place (detail pane).</param>
public sealed record MachineLocation(
    string Name,
    string Country,
    string Description,
    double Latitude,
    double Longitude,
    Alliance Alliance,
    int EventCount,
    string? Image = null,
    IReadOnlyList<string>? Events = null)
{
    /// <summary>True when the location carries related timeline event titles.</summary>
    public bool HasEvents => Events is { Count: > 0 };
}

/// <summary>
/// Educational Map slice (wireframe 06): where the machines were built, used and broken.
/// The centre pane is an equirectangular world map (vector Natural Earth coastlines, public
/// domain) with the European-theatre window (28°N–67°N, 15°W–45°E) fitted on open; pins are
/// projected from real lat/long through the same equirectangular projection as the coastline
/// layer (<see cref="WorldMapData"/>), colour-coded by alliance and highlighted when selected.
/// Place photos come from <c>src\Data\images</c> where available.
/// </summary>
public sealed partial class MapViewModel : ObservableObject
{
    /// <summary>European-theatre window shown by the map (wireframe 06 info bar).</summary>
    public const double MinLat = 28, MaxLat = 67, MinLon = -15, MaxLon = 45;

    [ObservableProperty] private MachineLocation? _selected;

    /// <summary>Active alliance filter chip: "All", "Allied" or "Axis" (wireframe 06 filters).</summary>
    [ObservableProperty] private string _allianceFilter = "All";

    /// <summary>Locations matching the active alliance filter — drives both the list and the pins.</summary>
    public IReadOnlyList<MachineLocation> VisibleLocations => AllianceFilter switch
    {
        "Allied" => [.. Locations.Where(l => l.Alliance == Alliance.Allied)],
        "Axis" => [.. Locations.Where(l => l.Alliance == Alliance.Axis)],
        _ => Locations,
    };

    partial void OnAllianceFilterChanged(string value)
    {
        OnPropertyChanged(nameof(VisibleLocations));

        // Keep the selection meaningful: fall back to the first visible location when the
        // current pin is filtered out.
        if (Selected is not null && !VisibleLocations.Contains(Selected))
        {
            Selected = VisibleLocations.FirstOrDefault();
        }
    }

    public IReadOnlyList<MachineLocation> Locations { get; } =
    [
        new("Bletchley Park", "United Kingdom",
            "Headquarters of Britain's Government Code and Cypher School (GC&CS) from 1939 to 1963; home of the Bombe and the Enigma-breaking effort. At its peak the estate housed some ten thousand staff, and Hut 6 (Army Enigma), Hut 8 (naval Enigma) and the Newman's/Special List sections grew out of its huts. Ultra decrypts were distributed from here to the armies, navies and air forces of the Allies.",
            51.99, -0.74, Alliance.Allied, 8, "bletchley-park-mansion.jpg",
            ["Bletchley Park established", "Bletchley Park Bombe", "Geese letter to Churchill"]),
        new("Berlin", "Germany",
            "Centre of Enigma manufacture, distribution and military cipher administration: Chiffriermaschinen AG built the machines and the RSHA/OKW cipher offices issued their key sheets. The city's traffic was a prime target of the bombing campaign and of SIS/MI6 sources later in the war.",
            52.52, 13.40, Alliance.Axis, 6, null, ["Scherbius patent", "ChiMaAG founded"]),
        new("Warsaw", "Poland",
            "The Polish Cipher Bureau (Biuro Szyfrów) achieved the first reconstruction of the Enigma's wiring in the early 1930s. Its mathematicians — Rejewski, Różycki and Zygalski — built the cyclometer and the Polish bomba that read German Army traffic until 1938.",
            52.23, 21.01, Alliance.Allied, 4, null, ["Polish breakthrough", "Pyry conference"]),
        new("Paris", "France",
            "Under occupation, Paris hosted the German military administration's cipher office and the Abwehr/SD stations that handled Enigma traffic for Western Europe. After the war, French services and museums preserved the machine heritage — today an Enigma collection stands in the city.",
            48.86, 2.35, Alliance.Allied, 5),
        new("Moscow", "USSR",
            "Soviet-side cipher cooperation and Lend-Lease communications during the war; Red Army cipher traffic and the Allied link were both studied by Western services. Soviet cryptographers also worked on Enigma-adjacent systems throughout the conflict.",
            55.75, 37.62, Alliance.Allied, 3),
        new("Rome", "Italy",
            "Regia Marineria cipher machines and Italian Enigma variants across the Mediterranean theatre. Italian naval and diplomatic Enigmas were broken repeatedly by Bletchley Park and by Italian-traffic specialists in Malta and Algiers.",
            41.90, 12.50, Alliance.Axis, 3),
        new("Cairo", "Egypt",
            "North African theatre cryptanalysis and signals intelligence from the desert war; Y-branch units in the Middle East read Italian and German air-force Enigma traffic that shaped Rommel's supply crisis.",
            30.04, 31.24, Alliance.Allied, 2),
        new("Gleiwitz", "Germany",
            "Cipher-machine manufacture and the Abwehr's research establishment in Silesia. The nearby radio station was the site of the staged 'Gleiwitz incident' of 1 September 1939 — a false-flag broadcast used to justify the invasion of Poland.",
            50.29, 18.67, Alliance.Axis, 1),
        new("Lorient", "France",
            "Atlantic U-boat base whose Enigma traffic was a primary target of Allied cryptanalysis. The Bay of Biscay boat flows read from Lorient and other Atlantic ports fed the U-boat crisis assessments of 1940–1943.",
            47.75, -3.37, Alliance.Axis, 4, null, ["Enigma T (Tirpitz)"]),
        new("London", "United Kingdom",
            "Broadway Buildings was GC&CS's home before the move to Bletchley Park; Ultra was distributed from the capital to the armies, navies and air forces of the Allies. The city remained the administrative heart of British signals intelligence throughout the war.",
            51.51, -0.13, Alliance.Allied, 2),
        new("Cambridge", "United Kingdom",
            "Welchman, Alexander and Milner-Barry — the university men recruited into Bletchley's huts — came via Cambridge; the city's mathematical talent fed Hut 6 and Hut 8 directly. Turing's own pre-war work on the Bombe shaped the machine's design.",
            52.20, 0.12, Alliance.Allied, 3),
        new("Bydgoszcz", "Poland",
            "Polish Cipher Bureau station where Rejewski, Różycki and Zygalski broke the Enigma in 1932. The station's work — and the French and British handover of the results at Pyry in 1939 — stands as the foundation of all later Enigmabreaking.",
            53.12, 18.00, Alliance.Allied, 2, null, ["Polish breakthrough"]),
        new("Cape Matapan", "Greece",
            "First naval battle decided by Enigma intelligence (March 1941): decrypts of Italian naval signals let the Mediterranean fleet ambush a superior Italian force. The victory closed the Mediterranean to Axis surface reinforcements for months.",
            34.90, 22.40, Alliance.Allied, 1, null, ["Cape Matapan decrypts"]),
        new("Dollis Hill", "United Kingdom",
            "Post Office Research Station where Tommy Flowers built Colossus — the first programmable electronic computer — to read the Lorenz 'Tunny' cipher. The machine ran William Tutte's statistical attack on Hitler's teleprinter traffic from December 1943.",
            51.555, -0.2375, Alliance.Allied, 1, null, ["Colossus reads Tunny"]),
        new("Washington, D.C.", "United States",
            "US Army Signal Intelligence Service broke Japan's PURPLE diplomatic cipher machine here in 1940; 'Magic' decrypts shaped the road to Pearl Harbor. Friedman, Rowlett and Genevieve Grotjan's stepping insight cracked the Fuji cipher that had stalled American cryptanalysis.",
            38.89, -77.03, Alliance.Allied, 2, null, ["Japanese PURPLE broken", "SIGABA joint adoption"]),
    ];

    public MapViewModel() => Selected = Locations[0];

    /// <summary>World base-map canvas size (the vector coastline layer is exactly 2:1,
    /// covering −180..180 longitude and 90..−90 latitude, so world-pixel projection is exact
    /// for both the coastlines and the pins).</summary>
    public const double WorldWidth = 2048, WorldHeight = 1024;

    /// <summary>Licence attribution for the world base map (shown in the info bar).</summary>
    public string MapAttribution { get; } = "Map data: Natural Earth 110m (public domain)";

    /// <summary>Equirectangular projection: longitude → world-pixel x (0 = 180°W).
    /// Shares its implementation with <see cref="WorldMapLayer"/> so pins and coastlines
    /// can never drift apart.</summary>
    public double WorldX(double longitude) => WorldMapData.ProjectX(longitude);

    /// <summary>Equirectangular projection: latitude → world-pixel y (0 = 90°N).</summary>
    public double WorldY(double latitude) => WorldMapData.ProjectY(latitude);
}