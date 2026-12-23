using CommunityToolkit.Mvvm.ComponentModel;

namespace ThePinkMile.Enigmatic.Slices.Timeline;

/// <summary>Theatre a timeline event belongs to (drives track + colour).</summary>
public enum Theater
{
    German,
    AsiaPacific,
    Allied,
}

/// <summary>One event on the timeline.</summary>
/// <param name="Year">Era year (1918–1952).</param>
/// <param name="Title">Short event title.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
/// <param name="Theater">Track / colour grouping.</param>
public sealed record TimelineEvent(int Year, string Title, string Description, Theater Theater);

/// <summary>A year tick on the shared ruler.</summary>
public sealed record RulerTick(int Year, double LeftOffset);

/// <summary>
/// Educational Timeline slice (wireframe 05): three horizontal, left-to-right ruler-style
/// timelines (top = German, middle = Asian/Pacific, bottom = Allied) over a shared 1918–1952
/// year axis, with theatre filters and an event detail pane. Milestones are curated from the
/// <c>src\Data</c> content library; the full runtime-integration plan is in
/// <c>TASK_LOG/CONTENT_INTEGRATION.md</c>.
/// </summary>
public sealed partial class TimelineViewModel : ObservableObject
{
    public const int StartYear = 1918;
    public const int EndYear = 1952;
    public const double MinPixelsPerYear = 12;
    public const double MaxPixelsPerYear = 120;

    /// <summary>Horizontal scale of the year axis; wheel/buttons zoom this. The setter
    /// clamps to [MinPixelsPerYear, MaxPixelsPerYear] and raises the dependents.</summary>
    private double _pixelsPerYear = 30;

    public double PixelsPerYear
    {
        get => _pixelsPerYear;
        set
        {
            var clamped = Math.Clamp(value, MinPixelsPerYear, MaxPixelsPerYear);
            if (Math.Abs(_pixelsPerYear - clamped) < 1e-9)
            {
                return;
            }

            _pixelsPerYear = clamped;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TrackWidth));
            OnPropertyChanged(nameof(Ticks));
        }
    }

    /// <summary>Track width so the ruler scrolls horizontally; grows with zoom.</summary>
    public double TrackWidth => (EndYear - StartYear) * PixelsPerYear + 60;

    /// <summary>Bindable "Full range: 1918—1952" caption (const years are not bindable).</summary>
    public string RangeLabel => $"Full range: {StartYear}—{EndYear}";

    /// <summary>Shared year ruler ticks; every 2 years, or every year when zoomed in.</summary>
    public IReadOnlyList<RulerTick> Ticks => BuildTicks(PixelsPerYear, PixelsPerYear >= 60 ? 1 : 2);

    [ObservableProperty] private TimelineEvent? _selected;
    [ObservableProperty] private bool _showGerman = true;
    [ObservableProperty] private bool _showAsiaPacific = true;
    [ObservableProperty] private bool _showAllied = true;

    public IReadOnlyList<TimelineEvent> German { get; } =
    [
        new(1918, "Scherbius patent", "Arthur Scherbius files the founding Enigma patent (DE416219) on 23 February 1918.", Theater.German),
        new(1923, "ChiMaAG founded", "Chiffriermaschinen AG is founded on 9 July 1923 to build and sell the Enigma.", Theater.German),
        new(1925, "Military adoption", "German military services begin adopting modified Enigma machines; the Wehrmacht standard follows in 1930.", Theater.German),
        new(1926, "Navy adopts Enigma", "The German Navy fields the three-rotor Enigma C (1926); the Kriegsmarine later drives the M4 four-rotor development.", Theater.German),
        new(1930, "Enigma I in service", "The three-rotor Enigma I (Wehrmacht / Luftwaffe) becomes the standard German military cipher machine.", Theater.German),
        new(1937, "TypeX enters RAF service", "The German Air Ministry receives TypeX Mark I batches (prototype April 1935; ~12,000 machines by 1945) — never broken by Bletchley.", Theater.German),
        new(1942, "Enigma M4 Kriegsmarine", "The four-rotor M4 with a thin 'Greek wheel' enters U-boat service (blackout 1 February 1942), prompting Allied re-attack.", Theater.German),
        new(1944, "Procedure tightening", "German operators shrink the key space through procedural changes; the structural reflector weakness remains.", Theater.German),
    ];

    public IReadOnlyList<TimelineEvent> AsiaPacific { get; } =
    [
        new(1941, "Pacific War begins", "Japanese diplomatic and naval cipher systems see heavy wartime use across the Pacific theatre.", Theater.AsiaPacific),
        new(1942, "JNA-60 'Carmine'", "The Japanese naval machine used for inter-base traffic; later broken by US Navy cryptanalysts.", Theater.AsiaPacific),
        new(1942, "Midway / JN-25", "The 'AF' water-shortage ruse plus broken JN-25 fragments confirm the target; Nimitz ambushes the Mobile Force (4–7 June 1942).", Theater.AsiaPacific),
        new(1943, "US Navy cryptanalysis", "Station Cast and Fleet Radio units read Japanese naval communications, shaping Pacific operations.", Theater.AsiaPacific),
        new(1945, "Pacific closure", "Broken Japanese communications contribute to the final stages of the war in the Pacific.", Theater.AsiaPacific),
    ];

    public IReadOnlyList<TimelineEvent> Allied { get; } =
    [
        new(1918, "Hebern rotor patents", "Edward Hebern files US patents for a rotor cipher machine, seeding electromechanical cryptography.", Theater.Allied),
        new(1932, "Polish breakthrough", "Rejewski, Różycki and Zygalski reconstruct the Enigma wiring using permutation theory (December 1932).", Theater.Allied),
        new(1937, "Spanish Civil War break", "GC&CS breaks the table-only Enigma K on 24 April 1937 — Britain's first Enigma read, kept secret until 2000.", Theater.Allied),
        new(1939, "Pyry conference", "Poland hands the full Enigma secret to Britain and France at Pyry, near Warsaw, on 25 July 1939.", Theater.Allied),
        new(1939, "Bletchley Park established", "GC&CS's Government Code and Cypher School moves to Bletchley Park in August 1939; wartime Enigma work starts that September.", Theater.Allied),
        new(1940, "Bletchley Park Bombe", "Turing's 'Victory' bombe runs from March 1940; Welchman's diagonal-board 'Agnus Dei' follows in August 1940.", Theater.Allied),
        new(1940, "Luftwaffe 'Red' read", "Herivel's crumb-through insight (10–11 May 1940) lets Bletchley read Luftwaffe 'Red' traffic regularly from 22 May 1940.", Theater.Allied),
        new(1940, "Japanese PURPLE broken", "Genevieve Grotjan's stepping insight cracks the Fuji diplomatic cipher (Sep 1940); US 'Magic' reads Tokyo's highest levels through 1941.", Theater.Allied),
        new(1941, "Banburismus", "Turing's sequential-statistical depth-finding on Hollerith cards enables the continuous naval Enigma read from ~June 1941.", Theater.Allied),
        new(1941, "U-110 captured", "HMS Bulldog's boarding party seizes Enigma keys and short-signals from U-110 on 9 May 1941.", Theater.Allied),
        new(1941, "Cape Matapan decrypts", "Ultra decrypts forwarded ~26 March 1941 steer the RAF strike that sinks three Italian heavy cruisers (27–29 March 1941).", Theater.Allied),
        new(1941, "Geese letter to Churchill", "Turing, Welchman, Alexander and Milner-Barry press Churchill for resources on 21 October 1941 — 'the geese that lay the golden eggs'.", Theater.Allied),
        new(1941, "Abwehr Enigma broken", "Knox breaks the Abwehr/G-Enigma (4-rotor, no plugboard) on 8 December 1941 — read for the rest of the war.", Theater.Allied),
        new(1942, "U-559 capture", "Fasson and Grazier seize the short Signalbuch and weather codes from U-559 on 30 October 1942; both later die for it.", Theater.Allied),
        new(1943, "Colossus reads Tunny", "Tommy Flowers' programmable electronic computer breaks the Lorenz cipher (Dec 1943) — the first operational electronic computer.", Theater.Allied),
        new(1943, "Operation Mincemeat", "The body-borne deception works because Hitler's reaction is confirmed from Enigma decrypts (April–May 1943).", Theater.Allied),
        new(1943, "Kursk / Cairncross", "John Cairncross's Washington feed corroborates Doute's interrogations, confirming Ultra warned Stalin before July 1943.", Theater.Allied),
        new(1944, "D-Day / Fortitude", "Ultra decrypts confirm Operation Fortitude deception, aiding Normandy on 6 June 1944.", Theater.Allied),
        new(1945, "VE-Day", "Allied ultra intelligence from cipher machines proves decisive across the European theatre.", Theater.Allied),
        new(1946, "GC&CS becomes GCHQ", "GC&CS moves to RAF Eastcote (April 1946), is renamed GCHQ (June 1946) and signs the UKUSA Agreement.", Theater.Allied),
        new(1952, "Turing prosecution", "Turing is convicted of gross indecency on 31 March 1952; he dies two years later — pardoned only in 2013.", Theater.Allied),
    ];

    public TimelineViewModel()
    {
        Selected = German[0];
    }

    public IEnumerable<TimelineEvent> VisibleEvents(Theater theater) => theater switch
    {
        Theater.German when ShowGerman => German,
        Theater.AsiaPacific when ShowAsiaPacific => AsiaPacific,
        Theater.Allied when ShowAllied => Allied,
        _ => Array.Empty<TimelineEvent>(),
    };

    private static IReadOnlyList<RulerTick> BuildTicks(double pixelsPerYear, int interval)
    {
        var ticks = new List<RulerTick>();
        for (var year = StartYear; year <= EndYear; year += interval)
        {
            ticks.Add(new RulerTick(year, (year - StartYear) * pixelsPerYear));
        }

        return ticks;
    }
}