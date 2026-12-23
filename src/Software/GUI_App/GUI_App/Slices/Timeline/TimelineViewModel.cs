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
/// <param name="Image">Embedded period photograph (Assets/Images) or null.</param>
/// <param name="ImageCaption">Photo caption for the detail pane.</param>
/// <param name="ImageAttribution">Licence attribution line for the detail pane.</param>
public sealed record TimelineEvent(
    int Year,
    string Title,
    string Description,
    Theater Theater,
    string? Image = null,
    string? ImageCaption = null,
    string? ImageAttribution = null);

/// <summary>A year tick on the shared ruler.</summary>
public sealed record RulerTick(int Year, double LeftOffset);

/// <summary>
/// Educational Timeline slice (wireframe 05): three horizontal, left-to-right ruler-style
/// timelines (top = German, middle = Asian/Pacific, bottom = Allied) over a shared 1918–2025
/// year axis (the axis now carries the post-war Ultra/Turing-rehabilitation legacy events),
/// with theatre filters and an event detail pane. Milestones are curated from the
/// <c>src\Data</c> content library; the full runtime-integration plan is in
/// <c>TASK_LOG/CONTENT_INTEGRATION.md</c>.
/// </summary>
public sealed partial class TimelineViewModel : ObservableObject
{
    public const int StartYear = 1918;
    public const int EndYear = 2025;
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
        new(1918, "Scherbius patent", "Arthur Scherbius files the founding Enigma patent (DE416219) on 23 February 1918 — a rotor-based electromechanical cipher device; his company later markets the commercial Enigma A and B across Europe.", Theater.German,
            "arthur-scherbius.jpg", "Arthur Scherbius (pre-1930 portrait)", "PD (Wikimedia Commons)"),
        new(1923, "ChiMaAG founded", "Chiffriermaschinen AG is founded on 9 July 1923 to build and sell the Enigma to businesses, banks and governments; the Swedish Kreuger empire becomes its largest customer.", Theater.German),
        new(1925, "Military adoption", "German military services begin adopting modified Enigma machines with 28-contact rotors and thin reflectors; the 26-contact Wehrmacht standard follows in 1930.", Theater.German),
        new(1926, "Navy adopts Enigma", "The German Navy fields the three-rotor Enigma C (1926) with the thin reflector; the Kriegsmarine's later M4 four-rotor development grows out of this machine.", Theater.German),
        new(1930, "Enigma I in service", "The three-rotor Enigma I (Wehrmacht / Luftwaffe) becomes the standard German military cipher machine: rotors I–III, UKW-B reflector and plugboard, with daily key-sheet settings.", Theater.German,
            "enigma-i-Wehrmacht.jpg", "Enigma I three-rotor machine, c. 1940", "Alessandro Nassiri / Museo Nazionale Scienza e Tecnologia Leonardo da Vinci / CC BY-SA, via Wikimedia Commons"),
        new(1937, "Enigma K commercial sales", "The plugboard-less commercial Enigma K is sold to Austria, Spain, Italy, Sweden and Croatia; Dilly Knox and Mavis Lever break it in the Spanish Civil War on 24 April 1937.", Theater.German),
        new(1942, "Enigma M4 Kriegsmarine", "The four-rotor M4 with the thin 'Greek wheel' Beta enters U-boat service (blackout 1 February 1942); the ten-month Shark blackout prompts a massive Allied re-attack.", Theater.German,
            "enigma-m4-naval.jpg", "Enigma M4 four-rotor machine with thin Greek wheel", "Bundesarchiv / CC BY-SA, via Wikimedia Commons"),
        new(1944, "Procedure tightening", "German operators shrink the key space through procedural changes late in the war; the structural reflector weakness — no letter ever enciphers to itself — remains the crack the Allies exploit.", Theater.German,
            "enigma-plugboard-separate.jpg", "Enigma Steckerbrett (plugboard), National Cryptologic Museum", "CC0 (Wikimedia Commons)"),
    ];

    public IReadOnlyList<TimelineEvent> AsiaPacific { get; } =
    [
        new(1941, "Pacific War begins", "Japanese diplomatic and naval cipher systems (the 'Fuji' PURPLE machine, JNA-60 and the JN combined-fleet nets) see heavy wartime use across the Pacific theatre.", Theater.AsiaPacific),
        new(1942, "JNA-60 'Carmine'", "The Japanese naval attaché machine carries inter-base and embassy traffic; Allied cryptanalysts read parts of the net after the war's turning point.", Theater.AsiaPacific),
        new(1942, "Midway / JN-25", "Broken JN-25 fragments plus the 'AF' water-shortage ruse confirm the target is Midway; Nimitz ambushes the Mobile Force (4–7 June 1942) and sinks four Japanese carriers.", Theater.AsiaPacific),
        new(1943, "US Navy cryptanalysis", "Station Cast and the Fleet Radio Units read Japanese naval communications; the broken traffic shapes Pacific operations, including the April 1943 strike on Admiral Yamamoto.", Theater.AsiaPacific),
        new(1945, "Pacific closure", "Broken Japanese diplomatic and naval communications contribute to the final blockade campaigns and the terms that close the war in the Pacific.", Theater.AsiaPacific),
    ];

    public IReadOnlyList<TimelineEvent> Allied { get; } =
    [
        new(1918, "Hebern rotor patents", "Edward Hebern files US patents for a rotor cipher machine, seeding the electromechanical cryptography tradition that later produces SIGABA.", Theater.Allied),
        new(1932, "Polish breakthrough", "Rejewski, Różycki and Zygalski reconstruct the Enigma wiring using permutation theory (December 1932); the Polish cyclometer, bomba and Zygalski sheets read German Army traffic until 1938.", Theater.Allied,
            "marian-rejewski.jpg", "Marian Rejewski (1932)", "Marian Rejewski's daughter / CC BY-SA 4.0, via Wikimedia Commons"),
        new(1937, "Spanish Civil War break", "GC&CS breaks the table-only Enigma K on 24 April 1937 — Britain's first Enigma read, proving systematic attack beats table-only machines; kept secret until 2000.", Theater.Allied,
            "enigma-k-commercial.jpg", "Enigma K (commercial variant)", "Wikimedia Commons / CC0"),
        new(1937, "TypeX enters RAF service", "The British five-rotor TypeX enters RAF service in 1937 with paper-tape output and non-standard stepping; it is never broken by Axis cryptanalysts.", Theater.Allied),
        new(1939, "Pyry conference", "Poland hands the full Enigma secret — bomba copies and documentation — to Britain and France at Pyry, near Warsaw, on 25 July 1939, giving Bletchley its head start.", Theater.Allied),
        new(1939, "Bletchley Park established", "GC&CS moves to Bletchley Park in August 1939; wartime Enigma work starts that September, and within a year the estate's huts house Hut 4, Hut 6 and Hut 8.", Theater.Allied,
            "bletchley-park-mansion.jpg", "Bletchley Park mansion — wartime codebreaking centre", "DeFacto / CC BY-SA, via Wikimedia Commons"),
        new(1940, "Bletchley Park Bombe", "Turing's 'Victory' bombe runs from March 1940; Welchman's diagonal-board 'Agnus Dei' follows in August 1940, making rotor-key search practical at scale.", Theater.Allied,
            "bombe-reconstruction.jpg", "Turing–Welchman Bombe reconstruction (Bletchley Park Museum)", "Antoine Taveneaux / CC BY-SA 3.0, via Wikimedia Commons"),
        new(1940, "Luftwaffe 'Red' read", "Herivel's crumb-through insight (10–11 May 1940) lets Bletchley read Luftwaffe 'Red' traffic regularly from 22 May 1940, feeding intelligence through the Battle of Britain and beyond.", Theater.Allied),
        new(1940, "Japanese PURPLE broken", "Genevieve Grotjan's stepping insight cracks the Fuji diplomatic cipher (Sep 1940) — the first break of a modern diplomatic cipher by Western codebreakers; US 'Magic' reads Tokyo's highest levels through 1941.", Theater.Allied,
            "william-friedman.jpg", "William Friedman — official NSA portrait", "PD (US Gov / NSA)"),
        new(1941, "Banburismus", "Turing's sequential-statistical depth-finding on Hollerith cards eliminates rotor settings statistically and enables the continuous naval Enigma read from ~June 1941.", Theater.Allied),
        new(1941, "U-110 captured", "HMS Bulldog's boarding party seizes Enigma keys and the short-signals book from U-110 on 9 May 1941, enabling weeks of naval reads before the next blackout.", Theater.Allied),
        new(1941, "Cape Matapan decrypts", "Ultra decrypts forwarded ~26 March 1941 steer the RAF strike that sinks three Italian heavy cruisers (27–29 March 1941) and closes the Mediterranean to Axis surface movement for months.", Theater.Allied),
        new(1941, "Geese letter to Churchill", "Turing, Welchman, Alexander and Milner-Barry press Churchill for resources on 21 October 1941 — 'the geese that lay the golden eggs'; Hut 8 and the Bombe programme expand within weeks.", Theater.Allied,
            "winston-churchill.jpg", "Winston Churchill, Prime Minister", "Library of Congress Prints & Photographs Division (PD-US)"),
        new(1941, "Abwehr Enigma broken", "Knox breaks the Abwehr/G-Enigma (4-rotor, no plugboard) on 8 December 1941 — read for the rest of the war, supporting Double Cross and the Western-Front and North-African operations.", Theater.Allied,
            "enigma-g-abwehr.jpg", "Enigma G (Abwehr variant)", "Matt Crypto / CC BY-SA 3.0, via Wikimedia Commons"),
        new(1941, "SIGABA joint adoption", "The US Army (SIGABA / M-134) and Navy (ECM Mark II) jointly adopt the 15-rotor SIGABA — Friedman's M-134 concept with Rowlett's SIGGOO stepping — the most complex rotor machine of the war, never broken by any Axis power.", Theater.Allied),
        new(1942, "U-559 capture", "Fasson and Grazier seize the short Signalbuch and weather codes from U-559 on 30 October 1942; both die for it, and the capture ends the ten-month Shark blackout.", Theater.Allied,
            "colin-grazier-memorial.jpg", "Colin Grazier memorial plaque, Tamworth", "Chris Buet / Geograph Britain and Ireland / CC BY-SA 2.0"),
        new(1943, "Colossus reads Tunny", "Tommy Flowers' programmable electronic computer breaks the Lorenz cipher (Dec 1943) — the first operational electronic computer; Mark 2 with ten cabinets reads Tunny traffic through 1944–45.", Theater.Allied,
            "lorenz-sz42.jpg", "Lorenz SZ42 teleprinter cipher machine (Tunny)", "PD (Wikimedia Commons)"),
        new(1943, "Operation Mincemeat", "The body-borne deception works because Hitler's reaction is confirmed from Enigma decrypts (April–May 1943), protecting the real Sicily invasion force.", Theater.Allied),
        new(1943, "Kursk / Cairncross", "John Cairncross's Washington feed corroborates Doute's interrogations, confirming Ultra warned Stalin before July 1943 and shaping Allied planning for the battle.", Theater.Allied),
        new(1944, "D-Day / Fortitude", "Ultra decrypts confirm Operation Fortitude deception — the fake army groups hold German panzers away from Normandy on 6 June 1944.", Theater.Allied),
        new(1945, "VE-Day", "Allied ultra intelligence from cipher machines proves decisive across the European theatre, informing the final campaigns and the German surrender.", Theater.Allied),
        new(1946, "GC&CS becomes GCHQ", "GC&CS moves to RAF Eastcote (April 1946), is renamed GCHQ (June 1946) and signs the UKUSA Agreement — the Anglosphere signals alliance that persists today.", Theater.Allied,
            "ukusa-washington-1945.jpg", "UKUSA Agreement signing, Washington, November 1945", "PD (Crown Copyright expired 1995)"),
        new(1952, "Turing prosecution", "Turing is convicted of gross indecency on 31 March 1952; he dies two years later. The 2013 royal pardon and the 2017 Turing law follow.", Theater.Allied,
            "alan-turing.jpg", "Alan Turing (1951, Elliott & Fry studio)", "PD-UK (Elliott & Fry / Wikimedia Commons)"),
        new(1974, "Ultra declassified", "Wintersell's 'The Ultra Secret' ends the wartime silence: most Enigma/Ultra material is released under the 1974 declassification, while the Tunny/Colossus story stays sealed until the 2000s.", Theater.Allied),
        new(2009, "Government apology", "Prime Minister Gordon Brown issues a formal apology in the name of the British government for Turing's treatment (10 September 2009).", Theater.Allied),
        new(2013, "Royal pardon", "A royal pardon under the Royal Assent of 2013 clears Turing's conviction posthumously (December 2013).", Theater.Allied),
        new(2017, "Turing law", "The Policing and Crime Act's 'turing law' grants posthumous pardons to tens of thousands of men convicted under historic anti-indecency laws (31 January 2017).", Theater.Allied),
        new(2021, "Turing on the £50 note", "Alan Turing's portrait enters circulation on the Bank of England's £50 note (23 June 2021), honouring the mathematician who broke the Enigma.", Theater.Allied),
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