using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.Controls;

namespace ThePinkMile.Enigmatic.Slices.Map;

/// <summary>Which side a location belonged to. Retained as data provenance; the map UI is
/// theatre-driven (wireframe 06), but the alliance still records the historical polarity.</summary>
public enum Alliance
{
    Allied,
    Axis,
    /// <summary>Wartime neutrals (e.g. Switzerland, Spain's civil-war neutrality framing).</summary>
    Neutral,
}

/// <summary>
/// The map's location category (wireframe 06 legend: German Occupation, Allied Operations,
/// Asia / Pacific, Other / Neutral). Drives the filter chips, pin colours and legend.
/// </summary>
public enum Theatre
{
    /// <summary>German / Axis-power heartland and occupied territories.</summary>
    German,

    /// <summary>Asian / Pacific theatre (Japan, US Navy actions).</summary>
    AsiaPacific,

    /// <summary>Allied operations and intelligence centres.</summary>
    Allied,

    /// <summary>Other / neutral contexts.</summary>
    Other,
}

/// <summary>A location relevant to Enigma / cipher-machine history.</summary>
/// <param name="Name">Place name.</param>
/// <param name="Country">Country.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
/// <param name="Latitude">Latitude in degrees (positive north).</param>
/// <param name="Longitude">Longitude in degrees (positive east).</param>
/// <param name="Alliance">Side of the conflict (data provenance).</param>
/// <param name="Theatre">Map category (wireframe 06 filter chip + pin colour).</param>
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
    Theatre Theatre,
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
/// layer (<see cref="WorldMapData"/>), colour-coded by theatre (wireframe 06) and highlighted
/// when selected.
/// Place photos come from <c>src\Data\images</c> where available.
/// </summary>
public sealed partial class MapViewModel : ObservableObject
{
    /// <summary>European-theatre window shown by the map (wireframe 06 info bar).</summary>
    public const double MinLat = 28, MaxLat = 67, MinLon = -15, MaxLon = 45;

    [ObservableProperty] private MachineLocation? _selected;

    /// <summary>Active theatre filter chip: "All", "German", "Asian / Pacific", "Allied" or
    /// "Other" (wireframe 06 filters — "Selected" is the selection state, not a chip).</summary>
    [ObservableProperty] private string _theatreFilter = "All";

    /// <summary>Globe view mode (owner stretch goal): orthographic sphere rendering of the
    /// same geography with drag-to-rotate + wheel-zoom. The default stays the
    /// equirectangular flat map — pin accuracy is required in BOTH modes and both project
    /// from the same lat/lon source data. Far-side pins are hidden (back-face culling).</summary>
    [ObservableProperty] private bool _globeMode;

    /// <summary>Sub-camera latitude of the globe (degrees, positive north); drag-rotates
    /// and pin-clicks recentre it. Initial value frames the European theatre window,
    /// matching the flat map's opening view.</summary>
    [ObservableProperty] private double _globeCentreLatitude = (MinLat + MaxLat) / 2;

    /// <summary>Sub-camera longitude of the globe (degrees, positive east).</summary>
    [ObservableProperty] private double _globeCentreLongitude = (MinLon + MaxLon) / 2;

    /// <summary>Globe disc zoom multiplier (wheel); clamped by <see cref="MinGlobeZoom"/> /
    /// <see cref="MaxGlobeZoom"/> — "zoom in on a bit", the globe stays a globe.</summary>
    [ObservableProperty] private double _globeZoom = 1;

    /// <summary>Globe zoom limits: slightly smaller than fitted, up to 7× (owner A7 —
    /// the globe must zoom in DEEP before handing off to the flat map: at 3× the
    /// equivalent flat scale was still shallower than the initial fitted theatre view,
    /// so the transition felt like zooming out). The view additionally hands off as soon
    /// as the equivalent flat scale passes the depth factor times the fitted scale.</summary>
    public const double MinGlobeZoom = 0.7, MaxGlobeZoom = 7.0;

    /// <summary>Interaction hint under the map pane; reflects the active view mode and the
    /// zoom hand-off thresholds between the two views (owner zoom-transition requirement).</summary>
    public string ProjectionHint => GlobeMode
        ? "Drag to rotate  ·  Scroll to pan  ·  Ctrl+scroll to zoom  —  Globe (far-side pins hidden)  ·  Zoom in past the limit for the flat map"
        : "Drag or scroll to pan  ·  Ctrl+scroll to zoom  —  European Theater  ·  Zoom out past the limit for the globe";

    partial void OnGlobeModeChanged(bool value)
    {
        OnPropertyChanged(nameof(ProjectionHint));
        if (value && Selected is { } selected)
        {
            // Opening the globe centres it on the current selection.
            GlobeCentreLatitude = selected.Latitude;
            GlobeCentreLongitude = selected.Longitude;
        }
    }

    partial void OnGlobeZoomChanged(double value) =>
        GlobeZoom = Math.Clamp(value, MinGlobeZoom, MaxGlobeZoom);

    /// <summary>Recentres the globe camera on a location (pin click in globe mode, or the
    /// theatre filter falling back to a new selection). No-op outside globe mode.</summary>
    public void CentreGlobeOn(MachineLocation location)
    {
        if (GlobeMode)
        {
            GlobeCentreLatitude = location.Latitude;
            GlobeCentreLongitude = location.Longitude;
        }
    }

    /// <summary>Locations matching the active theatre filter — drives both the list and the pins.</summary>
    public IReadOnlyList<MachineLocation> VisibleLocations => TheatreFilter switch
    {
        "German" => [.. Locations.Where(l => l.Theatre == Theatre.German)],
        "Asian / Pacific" => [.. Locations.Where(l => l.Theatre == Theatre.AsiaPacific)],
        "Allied" => [.. Locations.Where(l => l.Theatre == Theatre.Allied)],
        "Other" => [.. Locations.Where(l => l.Theatre == Theatre.Other)],
        _ => Locations,
    };

    /// <summary>Number of pins currently shown (footer count, wireframe 06 "N locations").</summary>
    public int VisibleLocationCount => VisibleLocations.Count;

    partial void OnTheatreFilterChanged(string value)
    {
        OnPropertyChanged(nameof(VisibleLocations));
        OnPropertyChanged(nameof(VisibleLocationCount));

        // Keep the selection meaningful: fall back to the first visible location when the
        // current pin is filtered out.
        if (Selected is not null && !VisibleLocations.Contains(Selected))
        {
            Selected = VisibleLocations.FirstOrDefault();
        }
    }

    public IReadOnlyList<MachineLocation> Locations { get; } = BuildLocations();

    /// <summary>
    /// Curated display records (descriptions, related events, theatre tags) for the
    /// Map slice. Every pin's coordinates come from the canonical location registry
    /// (src\Data\locations.json, embedded and read via <see cref="GeoRegistry"/>) —
    /// the same file the ContentApi seed loader upserts MachineLocation rows from —
    /// so app pins and seeded locations can never drift apart (owner ruling
    /// 2027-01-01; the Midway −177.38-vs-content −178.5 divergence is the
    /// regression this design prevents). Hardcoded coordinate constants are banned:
    /// <see cref="GeoRegistry.Get"/> throws for unknown slugs instead of falling
    /// back to a stale constant.
    /// </summary>
    private static IReadOnlyList<MachineLocation> BuildLocations()
    {
        MachineLocation Curated(
            string slug, string name, string country, string description,
            Alliance alliance, Theatre theatre, int eventCount,
            string? image = null, IReadOnlyList<string>? events = null)
        {
            var geo = GeoRegistry.Get(slug);
            return new MachineLocation(
                name, country, description, geo.Latitude, geo.Longitude,
                alliance, theatre, eventCount, image, events);
        }

        return
        [
            Curated("bletchley-park", "Bletchley Park", "United Kingdom",
                "Headquarters of Britain's Government Code and Cypher School (GC&CS) from 1939 to 1963; home of the Bombe and the Enigma-breaking effort. At its peak the estate housed some ten thousand staff, and Hut 6 (Army Enigma), Hut 8 (naval Enigma) and the Newman's/Special List sections grew out of its huts. Ultra decrypts were distributed from here to the armies, navies and air forces of the Allies.",
                Alliance.Allied, Theatre.Allied, 8, "bletchley-park-mansion.jpg",
                ["Bletchley Park established", "Bletchley Park Bombe", "Geese letter to Churchill"]),
            Curated("berlin", "Berlin", "Germany",
                "Centre of Enigma manufacture, distribution and military cipher administration: Chiffriermaschinen AG built the machines and the RSHA/OKW cipher offices issued their key sheets. The city's traffic was a prime target of the bombing campaign and of SIS/MI6 sources later in the war.",
                Alliance.Axis, Theatre.German, 6, null, ["Scherbius patent", "ChiMaAG founded"]),
            Curated("warsaw", "Warsaw", "Poland",
                "The Polish Cipher Bureau (Biuro Szyfrów) achieved the first reconstruction of the Enigma's wiring in the early 1930s. Its mathematicians — Rejewski, Różycki and Zygalski — built the cyclometer and the Polish bomba that read German Army traffic until 1938.",
                Alliance.Allied, Theatre.Allied, 4, null, ["Polish breakthrough", "Pyry conference"]),
            Curated("paris", "Paris", "France",
                "Under occupation, Paris hosted the German military administration's cipher office and the Abwehr/SD stations that handled Enigma traffic for Western Europe. After the war, French services and museums preserved the machine heritage — today an Enigma collection stands in the city.",
                Alliance.Allied, Theatre.Allied, 5),
            Curated("moscow", "Moscow", "USSR",
                "Soviet-side cipher cooperation and Lend-Lease communications during the war; Red Army cipher traffic and the Allied link were both studied by Western services. Soviet cryptographers also worked on Enigma-adjacent systems throughout the conflict.",
                Alliance.Allied, Theatre.Allied, 3),
            // Italy was an Axis partner rather than an occupied territory; the wireframe's four
            // theatre categories fold the Axis heartland sphere into "German".
            Curated("rome", "Rome", "Italy",
                "Regia Marineria cipher machines and Italian Enigma variants across the Mediterranean theatre. Italian naval and diplomatic Enigmas were broken repeatedly by Bletchley Park and by Italian-traffic specialists in Malta and Algiers.",
                Alliance.Axis, Theatre.German, 3),
            Curated("cairo", "Cairo", "Egypt",
                "North African theatre cryptanalysis and signals intelligence from the desert war; Y-branch units in the Middle East read Italian and German air-force Enigma traffic that shaped Rommel's supply crisis.",
                Alliance.Allied, Theatre.Allied, 2),
            Curated("gliwice", "Gleiwitz", "Germany",
                "Cipher-machine manufacture and the Abwehr's research establishment in Silesia. The nearby radio station was the site of the staged 'Gleiwitz incident' of 1 September 1939 — a false-flag broadcast used to justify the invasion of Poland.",
                Alliance.Axis, Theatre.German, 1),
            Curated("lorient", "Lorient", "France",
                "Atlantic U-boat base whose Enigma traffic was a primary target of Allied cryptanalysis. The Bay of Biscay boat flows read from Lorient and other Atlantic ports fed the U-boat crisis assessments of 1940–1943.",
                Alliance.Axis, Theatre.German, 4, null, ["Enigma T (Tirpitz)"]),
            Curated("london", "London", "United Kingdom",
                "Broadway Buildings was GC&CS's home before the move to Bletchley Park; Ultra was distributed from the capital to the armies, navies and air forces of the Allies. The city remained the administrative heart of British signals intelligence throughout the war.",
                Alliance.Allied, Theatre.Allied, 2),
            Curated("cambridge", "Cambridge", "United Kingdom",
                "Welchman, Alexander and Milner-Barry — the university men recruited into Bletchley's huts — came via Cambridge; the city's mathematical talent fed Hut 6 and Hut 8 directly. Turing's own pre-war work on the Bombe shaped the machine's design.",
                Alliance.Allied, Theatre.Allied, 3),
            Curated("bydgoszcz", "Bydgoszcz", "Poland",
                "Polish Cipher Bureau station where Rejewski, Różycki and Zygalski broke the Enigma in 1932. The station's work — and the French and British handover of the results at Pyry in 1939 — stands as the foundation of all later Enigma-breaking.",
                Alliance.Allied, Theatre.Allied, 2, null, ["Polish breakthrough"]),
            Curated("cape-matapan", "Cape Matapan", "Greece",
                "First naval battle decided by Enigma intelligence (March 1941): decrypts of Italian naval signals let the Mediterranean fleet ambush a superior Italian force. The victory closed the Mediterranean to Axis surface reinforcements for months.",
                Alliance.Allied, Theatre.Allied, 1, null, ["Cape Matapan decrypts"]),
            Curated("dollis-hill", "Dollis Hill", "United Kingdom",
                "Post Office Research Station where Tommy Flowers built Colossus — the first programmable electronic computer — to read the Lorenz 'Tunny' cipher. The machine ran William Tutte's statistical attack on Hitler's teleprinter traffic from December 1943.",
                Alliance.Allied, Theatre.Allied, 1, null, ["Colossus reads Tunny"]),
            Curated("washington-dc", "Washington, D.C.", "United States",
                "US Army Signal Intelligence Service broke Japan's PURPLE diplomatic cipher machine here in 1940; 'Magic' decrypts shaped the road to Pearl Harbor. Friedman, Rowlett and Genevieve Grotjan's stepping insight cracked the Fuji cipher that had stalled American cryptanalysis.",
                Alliance.Allied, Theatre.Allied, 2, null, ["Japanese PURPLE broken", "SIGABA joint adoption"]),
            Curated("tokyo", "Tokyo", "Japan",
                "Seat of the Japanese diplomatic and naval cipher systems — the 'Fuji' PURPLE machine and the JNA-60 attaché cipher — read by US 'Magic' cryptanalysts from 1940 until the war's end. The Pacific-theatre cipher story runs parallel to (and independently of) the European Enigma effort.",
                Alliance.Axis, Theatre.AsiaPacific, 2, null, ["Pacific War begins"]),
            Curated("midway-atoll", "Midway Atoll", "United States (territory)",
                "The broken JN-25 fleet cipher plus the 'AF' water-shortage ruse confirmed Midway as the Japanese objective; Ultra intelligence let Nimitz ambush the Mobile Force in June 1942 — the Pacific's turning point, decided by cryptanalysis as much as by carriers.",
                Alliance.Allied, Theatre.AsiaPacific, 1, null, ["Midway / JN-25"]),
            Curated("bern", "Bern", "Switzerland",
                "Neutral wartime hub where the Swiss signal intelligence service studied Enigma K and later NEMA traffic from all sides. Bern's archives and the Swiss cipher-machine industry kept the machine's commercial lineage alive through and after the war.",
                Alliance.Neutral, Theatre.Other, 1),
            Curated("madrid", "Madrid", "Spain",
                "During the Spanish Civil War, Dilly Knox broke the table-only Enigma K used by Franco's forces on 24 April 1937 — Britain's first Enigma read, kept secret until 2000. Spain's neutrality made it a listening post for both Allied and Axis cipher work.",
                Alliance.Axis, Theatre.Other, 1, null, ["Spanish Civil War break"]),
        ];
    }

    public MapViewModel() => Selected = Locations[0];

    /// <summary>World base-map canvas size (the vector coastline layer is exactly 2:1,
    /// covering −180..180 longitude and 90..−90 latitude, so world-pixel projection is exact
    /// for both the coastlines and the pins).</summary>
    public const double WorldWidth = 2048, WorldHeight = 1024;

    /// <summary>Flat-map camera units: world pixels per degree of arc (both axes — the
    /// equirectangular canvas is exactly 2:1 over 360°×180°). Used by the globe ↔ flat-map
    /// zoom-transition maths to carry scale across the hand-off without a visual jump.</summary>
    public const double WorldPxPerDegree = WorldWidth / 360.0;

    /// <summary>Licence attribution for the world base map (shown in the info bar).</summary>
    public string MapAttribution { get; } = "Map data: Natural Earth 110m (public domain)";

    /// <summary>Equirectangular projection: longitude → world-pixel x (0 = 180°W).
    /// Shares its implementation with <see cref="WorldMapLayer"/> so pins and coastlines
    /// can never drift apart.</summary>
    public double WorldX(double longitude) => WorldMapData.ProjectX(longitude);

    /// <summary>Equirectangular projection: latitude → world-pixel y (0 = 90°N).</summary>
    public double WorldY(double latitude) => WorldMapData.ProjectY(latitude);
}