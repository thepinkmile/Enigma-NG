using CommunityToolkit.Mvvm.ComponentModel;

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
public sealed record MachineLocation(
    string Name,
    string Country,
    string Description,
    double Latitude,
    double Longitude,
    Alliance Alliance,
    int EventCount,
    string? Image = null);

/// <summary>
/// Educational Map slice (wireframe 06): where the machines were built, used and broken.
/// The centre pane is an equirectangular European-theatre map (28°N–67°N, 15°W–45°E) with
/// diamond pins projected from lat/long, colour-coded by alliance and highlighted when
/// selected. Place photos come from <c>src\Data\images</c> where available.
/// </summary>
public sealed partial class MapViewModel : ObservableObject
{
    /// <summary>European-theatre window shown by the map (wireframe 06 info bar).</summary>
    public const double MinLat = 28, MaxLat = 67, MinLon = -15, MaxLon = 45;

    [ObservableProperty] private MachineLocation? _selected;

    public IReadOnlyList<MachineLocation> Locations { get; } =
    [
        new("Bletchley Park", "United Kingdom",
            "Headquarters of Britain's Government Code and Cypher School; home of the Bombe and the Enigma-breaking effort.",
            52.0, -0.74, Alliance.Allied, 8, "bletchley-park-mansion.jpg"),
        new("Berlin", "Germany",
            "Centre of Enigma manufacture, distribution and military cipher administration.",
            52.52, 13.40, Alliance.Axis, 6),
        new("Warsaw", "Poland",
            "The Polish Cipher Bureau achieved the first reconstruction of the Enigma's wiring in the early 1930s.",
            52.23, 21.01, Alliance.Allied, 4),
        new("Paris", "France",
            "Host to the German military cipher school and, today, an Enigma museum collection.",
            48.86, 2.35, Alliance.Allied, 5),
        new("Moscow", "USSR",
            "Soviet-side cipher cooperation and Lend-Lease communications during the war.",
            55.75, 37.62, Alliance.Allied, 3),
        new("Rome", "Italy",
            "Regia Marineria cipher machines and Italian Enigma variants across the Mediterranean theatre.",
            41.90, 12.50, Alliance.Axis, 3),
        new("Cairo", "Egypt",
            "North African theatre cryptanalysis; signals intelligence from the desert war.",
            30.04, 31.24, Alliance.Allied, 2),
        new("Gleiwitz", "Germany",
            "Cipher-machine manufacture and the Abwehr's research establishment in Silesia.",
            50.29, 18.67, Alliance.Axis, 1),
        new("Lorient", "France",
            "Atlantic U-boat base whose Enigma traffic was a primary target of Allied cryptanalysis.",
            47.75, -3.37, Alliance.Axis, 4),
        new("London", "United Kingdom",
            "Broadway Buildings was GC&CS's home before the move to Bletchley Park; ultra was distributed from the capital.",
            51.51, -0.13, Alliance.Allied, 2),
        new("Cambridge", "United Kingdom",
            "Welchman, Alexander and Milner-Barry — university men recruited into Bletchley's huts — came via Cambridge.",
            52.20, 0.12, Alliance.Allied, 3),
        new("Bydgoszcz", "Poland",
            "Polish Cipher Bureau station where Rejewski, Różycki and Zygalski broke the Enigma in 1932.",
            53.12, 18.00, Alliance.Allied, 2),
        new("Cape Matapan", "Greece",
            "First naval battle decided by Enigma intelligence (March 1941), on decrypts of Italian naval signals.",
            34.90, 22.40, Alliance.Allied, 1),
        new("Dollis Hill", "United Kingdom",
            "Post Office Research Station where Tommy Flowers built Colossus — the first programmable electronic computer — to read the Lorenz 'Tunny' cipher.",
            51.555, -0.2375, Alliance.Allied, 1),
        new("Washington, D.C.", "United States",
            "US Army Signal Intelligence Service broke Japan's PURPLE diplomatic cipher machine here in 1940; 'Magic' decrypts shaped the road to Pearl Harbor.",
            38.89, -77.03, Alliance.Allied, 2),
    ];

    public MapViewModel() => Selected = Locations[0];

    /// <summary>World base-map canvas size (the embedded equirectangular image is exactly 2:1,
    /// covering −180..180 longitude and 90..−90 latitude, so world-pixel projection is exact).</summary>
    public const double WorldWidth = 2048, WorldHeight = 1024;

    /// <summary>Licence attribution for the world base map (shown in the info bar).</summary>
    public string MapAttribution { get; } = "Map: Gundan / CC BY-SA 4.0, via Wikimedia Commons";

    /// <summary>Equirectangular projection: longitude → world-pixel x (0 = 180°W).</summary>
    public double WorldX(double longitude) => (longitude + 180) / 360 * WorldWidth;

    /// <summary>Equirectangular projection: latitude → world-pixel y (0 = 90°N).</summary>
    public double WorldY(double latitude) => (90 - latitude) / 180 * WorldHeight;
}