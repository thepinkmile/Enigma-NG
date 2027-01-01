using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Content;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Slices.History;

/// <summary>One row of the rotor/reflector specifications table.</summary>
/// <param name="Name">Rotor or reflector name (e.g. "Rotor I", "UKW-B").</param>
/// <param name="Wiring">Output mapping A→Z as characters.</param>
/// <param name="Turnover">Turnover letter, "—" for fixed/no-notch stages, empty for reflectors.</param>
public sealed record RotorSpecRow(string Name, string Wiring, string Turnover);

/// <summary>
/// One machine dossier: the wireframe-02 content (title, period photograph, description,
/// references) plus the catalog definition whose stages generate the specification table.
/// </summary>
/// <param name="Name">Dossier title.</param>
/// <param name="Subtitle">Era / adoption line.</param>
/// <param name="Image">Embedded period photograph (Assets/Images), or null when the library has none.</param>
/// <param name="ImageCaption">Photo caption.</param>
/// <param name="ImageAttribution">Photo licence attribution.</param>
/// <param name="Description">Library-sourced prose paragraphs.</param>
/// <param name="DefinitionId">ConfigurationCatalog definition providing the machine's stages.</param>
public sealed record MachineDossier(
    string Name,
    string Subtitle,
    string? Image,
    string ImageCaption,
    string ImageAttribution,
    IReadOnlyList<string> Description,
    string DefinitionId)
{
    /// <summary>Content-API-sourced citations for this dossier, set when the
    /// IContentClient refresh lands; null keeps the embedded references.json copy.</summary>
    public IReadOnlyList<HistoryReference>? ReferenceOverride { get; init; }

    /// <summary>Further-reading citations (owner citation policy — audit N-4/W-1:
    /// visitor-facing public sources, never repo-internal paths): the Content REST
    /// API rows when the client provided any for this definition id, otherwise the
    /// embedded src\Data\history\references.json copy.</summary>
    public IReadOnlyList<HistoryReference> References => ReferenceOverride ?? HistoryReferenceLibrary.For(DefinitionId);

    /// <summary>Combo/list display text.</summary>
    public override string ToString() => Name;
}

/// <summary>
/// History slice (wireframe 02): the historical dossier for the selected machine — title,
/// period photograph, description, references and a rotor/reflector specification table
/// generated from the machine's catalog definition (real wirings + turnovers resolved
/// through the variant registry). The machine list covers every modelled machine:
/// Enigma D, Enigma K, Enigma I, M4 naval, M3 naval, Abwehr G, KD, Swiss-K, Tirpitz,
/// Zählwerk A28 and Railway K.
/// </summary>
public sealed partial class HistoryViewModel : ObservableObject
{
    private static readonly VariantRegistry s_registry = VariantRegistry.CreateWithBuiltIns();

    private readonly IContentClient? _content;

    /// <summary>Which link of the fallback chain last served the dossier citations.</summary>
    public ContentSource ContentSource { get; private set; } = ContentSource.Embedded;

    /// <summary>Machine list — rebuilt with API-sourced citation overrides when the
    /// IContentClient refresh lands (ADR_CONTENT_API.md §7).</summary>
    [ObservableProperty]
    private IReadOnlyList<MachineDossier> _machines =
    [
        new(
            "Enigma D — Commercial Export (First Settable-UKW Enigma)",
            "Commercial Export Cipher Machine  ·  1927–1930s  ·  Three Rotors, Settable UKW, No Plugboard",
            "enigma-d-commercial.jpg",
            "Commercial Enigma D — National Cryptologic Museum",
            "National Cryptologic Museum / CC0, via Wikimedia Commons",
            [
                "The Enigma D (1927) was the first Enigma with QWERTZ key order and a fully settable UKW reflector " +
                "with 26 positions — the direct mechanical ancestor of every later military and commercial Enigma. " +
                "It was widely exported and became the template the German services adapted for the military Enigma I.",
                "Its commercial rotors and driven UKW wiring survive in the content library and are modelled here as " +
                "a full loadable pipeline (shared with the Zählwerk A28 / Abwehr G wiring family); like all commercial " +
                "machines of the type it carried no plugboard.",
            ],
            "enigma-d-commercial"),

        new(
            "Enigma K — Commercial / Diplomatic (Plugboard-less)",
            "Commercial / Diplomatic Cipher Machine  ·  1930s  ·  Three Rotors, No Plugboard",
            "enigma-k-commercial.jpg",
            "Enigma K (commercial variant)",
            "Wikimedia Commons / CC0",
            [
                "The Enigma K was the plugboard-less commercial Enigma sold to Austria, Spain, Italy, Sweden and " +
                "Croatia; its wiring family (standard commercial rotors I–III with the commercial UKW) underpinned " +
                "several national machines, and the Railway K, KD and T were all derived from it.",
                "Dilly Knox and Mavis Lever broke the table-only Enigma K in the Spanish Civil War (24 April 1937) — " +
                "the first Enigma read by Bletchley Park, kept secret until 2000. Its wirings are preserved in the " +
                "content library and modelled here as a loadable pipeline.",
            ],
            "enigma-k-commercial"),

        new(
            "Enigma I — Wehrmacht / Luftwaffe (Three-Rotor Standard Machine)",
            "German Military Cipher Machine  ·  Adopted 1930  ·  Production approx. 40,000 units  ·  Three Rotors + Plugboard",
            "enigma-i-Wehrmacht.jpg",
            "Enigma I three-rotor machine — standard Wehrmacht / Luftwaffe issue, c. 1940",
            "Alessandro Nassiri / Museo Nazionale Scienza e Tecnologia Leonardo da Vinci / CC BY-SA, via Wikimedia Commons",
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
            ],
            "enigma-i-wehrmacht"),

        new(
            "Enigma M4 — Kriegsmarine 'Shark' (Four-Rotor U-boat Machine)",
            "Kriegsmarine U-boat Cipher Machine  ·  In service 1 February 1942  ·  Four Rotors (3 + Greek wheel)",
            "enigma-m4-naval.jpg",
            "Enigma M4 four-rotor machine with thin Greek wheel — Kriegsmarine U-boat issue, c. 1942",
            "Bundesarchiv / CC BY-SA, via Wikimedia Commons",
            [
                "On 1 February 1942 the Kriegsmarine switched Atlantic U-boat communications to the four-rotor M4 " +
                "(Bletchley codename 'Shark'). The thin extra rotor (Beta or Gamma) paired with a thin reflector " +
                "multiplied the Bombe's search space by 676 and produced a ten-month intelligence blackout — the " +
                "'Second Happy Time' for U-boats off the American coast.",
                "The blackout ended in December 1942 when material captured from U-559 (Fasson and Grazier, both " +
                "killed) provided the short-signal cribs that, with the new four-rotor Bombes, broke Shark. Naval " +
                "Enigma was read continuously for the rest of the war.",
            ],
            "enigma-m4-naval"),

        new(
            "Enigma M3 — Kriegsmarine Surface Fleet (Naval Three-Rotor)",
            "Kriegsmarine Cipher Machine  ·  1930s–1942  ·  Three Rotors from I–VIII + Plugboard",
            null,
            string.Empty,
            string.Empty,
            [
                "The M3 was the standard Kriegsmarine three-rotor Enigma for surface ships and shore stations. It " +
                "shared rotors I–V with the Army Enigma I and added the naval-exclusive rotors VI, VII and VIII " +
                "(double notch H+U); naval procedure required at least one naval rotor in the machine each day.",
                "Hut 8 read M3 traffic through Banburismus and the Bombes; captures from U-110 (May 1941) and later " +
                "U-559 (October 1942) fed the naval reads. The U-boat arm moved to the four-rotor M4 in February 1942. " +
                "Its wirings are preserved in the content library and modelled here as a loadable pipeline.",
            ],
            "enigma-m3-naval"),

        new(
            "Enigma G — Abwehr Intelligence Machine",
            "Abwehr / Diplomatic Cipher Machine  ·  c. 1939–1945  ·  Four Rotors, No Plugboard",
            "enigma-g-abwehr.jpg",
            "Enigma G (Abwehr) four-rotor machine without plugboard — German military intelligence issue",
            "Deutsches Museum / CC BY-SA, via Wikimedia Commons",
            [
                "The Abwehr Enigma ('G') served German military intelligence and some diplomatic links. It used " +
                "four rotors but no plugboard, and its rotors stepped in a fixed order without the fast/slow " +
                "anomaly of the military machines.",
                "Dilly Knox broke the G-machine on 8 December 1941 — the read that underpinned the Double Cross " +
                "system and operations from El Alamein to Normandy. Because German agents kept using it after " +
                "Dönitz banned Enigma for U-boats, the break stayed valuable to the Allies until VE-Day.",
            ],
            "enigma-g-abwehr"),

        new(
            "Enigma KD — Mil Amt Intelligence Link",
            "Mil Amt Intelligence Cipher Machine  ·  WWII  ·  Three Rotors, Rewirable UKW-D, No Plugboard",
            null,
            string.Empty,
            string.Empty,
            [
                "The Enigma KD served the Mil Amt intelligence link (Berlin–Madrid–Lisbon): an Enigma K variant " +
                "with field-rewirable UKW-D and nine-notch rotors, changed on a weekly-ish schedule.",
                "A single machine — ex-Swedish FRA — survived to the present and carries the wiring preserved in " +
                "the content library; it is modelled here as a loadable pipeline, with the nine-notch stepping " +
                "schedule approximated by the first documented turnover.",
            ],
            "enigma-kd"),

        new(
            "Swiss-K — Swiss Air Force Wiring",
            "Swiss Forces Cipher Machine  ·  WWII  ·  Three Rotors, No Plugboard",
            "enigma-k-swiss.jpg",
            "Swiss Army Enigma K variant (black photograph)",
            "Rama / CC BY-SA 2.0 FR, via Wikimedia Commons",
            [
                "The Swiss-K was a Swiss-modified Enigma K with rewired rotors, used by the Swiss Army, Air Force " +
                "and Foreign Ministry; Swiss diplomatic traffic was broken by Bletchley's Tiltman in September 1939 " +
                "and Army traffic by French intelligence — the Swiss discovered the breach in 1941 and commissioned " +
                "the NEMA replacement.",
                "The Air Force wiring (the only known service wiring) is preserved in the content library and " +
                "modelled here; the Swiss stationary-rightmost-rotor stepping anomaly is noted, not modelled.",
            ],
            "enigma-k-swiss"),

        new(
            "Enigma T (Tirpitz) — German–Japanese Liaison",
            "Axis Liaison Cipher Machine  ·  WWII  ·  Eight Rotors, Unique ETW, No Plugboard",
            "enigma-t-tirpitz.jpg",
            "Enigma T (Tirpitz) — National Cryptologic Museum",
            "National Cryptologic Museum / CC0, via Wikimedia Commons",
            [
                "The Enigma T ('Tirpitz') was the only Enigma used by two Axis powers: eight rotors and a unique " +
                "non-standard ETW — the only one in the Enigma family — for German–Japanese liaison traffic, " +
                "ordered by Japan from Berlin and delivered to Japanese agents and U-boat supply stations.",
                "Roughly 300–400 units were delivered; about 70 were captured near Lorient in August 1944. The " +
                "library-documented rotors and UKW are modelled here as a loadable pipeline; the unique ETW has no " +
                "pipeline stage and the five-notch schedules collapse to the first documented turnover.",
            ],
            "enigma-t-tirpitz"),

        new(
            "Zählwerk A28 — Commercial Counting Machine",
            "Commercial / Abwehr Cipher Machine  ·  1930s  ·  Three Rotors + Counting Wheel",
            null,
            string.Empty,
            string.Empty,
            [
                "The Zählwerk A28 added a mechanical counting mechanism (the 'Zählwerk') that recorded how many " +
                "letters each rotor had advanced — an early step towards the stepped-odometer idea that later " +
                "machines (and the Enigma-NG stator) generalise. Commercial and some Abwehr links used it in the " +
                "1930s.",
                "Its wirings survive in the content library and are modelled here as a full pipeline: the A28's " +
                "rotor set differs from the military I–V, and its reflector is shared with the Abwehr G machine.",
            ],
            "enigma-zaehlwerk-a28"),

        new(
            "Enigma K Railway ('Rocket') — Reichsbahn Cipher Machine",
            "Reichsbahn Cipher Machine  ·  Adopted 1942  ·  Three Rotors, No Plugboard",
            null,
            string.Empty,
            string.Empty,
            [
                "The Railway K ('Rocket') served the Deutsche Reichsbahn from 1942: a compact three-rotor Enigma " +
                "without plugboard for German rail administration traffic.",
                "Railway Enigma traffic was intercepted and read during the war; its wirings are preserved in the " +
                "content library and modelled here as a loadable pipeline.",
            ],
            "enigma-k-railway"),
    ];

    [NotifyPropertyChangedFor(nameof(MachineName), nameof(Subtitle), nameof(Image), nameof(ImageCaption),
        nameof(ImageAttribution), nameof(Description), nameof(References), nameof(RotorSpecs), nameof(HasImage))]
    [ObservableProperty] private MachineDossier? _selected;

    /// <summary>Embedded-seed construction (tests, harness, offline floor).</summary>
    public HistoryViewModel()
    {
        Selected = Machines[0];
    }

    /// <summary>Content-API construction (DI): renders the embedded dossiers immediately,
    /// then refreshes machine-dossier citations from the Content REST API in the
    /// background. The refresh never throws (RestContentClient owns the chain).</summary>
    public HistoryViewModel(IContentClient? content)
        : this()
    {
        _content = content;
        if (_content is not null)
        {
            _ = RefreshSafelyAsync();
        }
    }

    /// <summary>Pulls the dossier citations through the injected client and rebuilds the
    /// machine list with them, preserving the selected machine. No-op without a client.
    /// When the Content API is unavailable there is no fallback content (owner decision
    /// 2026-12-31): the source is marked Unavailable and the shell's degraded state
    /// takes over; the embedded dossier copy is left untouched.</summary>
    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (_content is null)
        {
            return;
        }

        var citations = await _content.GetConfigurationCitationsAsync(cancellationToken);
        if (citations.Source != ContentSource.LiveApi)
        {
            ContentSource = ContentSource.Unavailable;
            return;
        }

        ContentSource = ContentSource.LiveApi;

        var byDefinition = new Dictionary<string, List<HistoryReference>>(StringComparer.OrdinalIgnoreCase);
        foreach (var citation in citations.Items)
        {
            if (!byDefinition.TryGetValue(citation.DefinitionId, out var list))
            {
                byDefinition[citation.DefinitionId] = list = [];
            }

            list.Add(new HistoryReference
            {
                Citation = citation.Citation,
                Url = citation.Url,
                License = citation.License,
                Note = citation.Note,
            });
        }

        var keepId = Selected?.DefinitionId;
        Machines =
        [
            .. Machines.Select(m => m with
            {
                ReferenceOverride = byDefinition.TryGetValue(m.DefinitionId, out var references) ? references : null,
            }),
        ];
        Selected = string.IsNullOrEmpty(keepId)
            ? Machines[0]
            : Machines.FirstOrDefault(m => string.Equals(m.DefinitionId, keepId, StringComparison.OrdinalIgnoreCase))
              ?? Machines[0];
    }

    private async Task RefreshSafelyAsync()
    {
        try
        {
            await RefreshAsync();
        }
        catch (Exception)
        {
            // Citations stay on the embedded copy; never crash the slice over content.
        }
    }

    public bool HasImage => !string.IsNullOrEmpty(Selected?.Image);

    public string MachineName => Selected?.Name ?? string.Empty;
    public string Subtitle => Selected?.Subtitle ?? string.Empty;
    public string? Image => Selected?.Image;
    public string ImageCaption => Selected?.ImageCaption ?? string.Empty;
    public string ImageAttribution => Selected?.ImageAttribution ?? string.Empty;
    public IReadOnlyList<string> Description => Selected?.Description ?? [];
    public IReadOnlyList<HistoryReference> References => Selected?.References ?? [];

    /// <summary>Rotor/reflector specification table generated from the selected machine's
    /// catalog definition (wirings resolved through the variant registry).</summary>
    public IReadOnlyList<RotorSpecRow> RotorSpecs
    {
        get
        {
            if (ConfigurationCatalog.All.FirstOrDefault(d => d.Id == Selected?.DefinitionId) is not { } def)
            {
                return [];
            }

            var rows = new List<RotorSpecRow>();
            foreach (var stage in def.Stages)
            {
                switch (stage.Kind)
                {
                    case MachineStageKind.Rotor:
                    {
                        var variant = stage.RotorVariantId is null ? null : s_registry.Find(stage.RotorVariantId);
                        var wiring = variant?.Rotors.FirstOrDefault(r => r.Id == stage.RotorWiringId);
                        if (wiring is null)
                        {
                            continue;
                        }

                        var turnover = wiring.TurnoverIndex < wiring.Wiring.Size
                            ? ((char)('A' + wiring.TurnoverIndex)).ToString()
                            : "—";
                        rows.Add(new RotorSpecRow(
                            string.IsNullOrWhiteSpace(stage.Label) ? $"Rotor {wiring.Name}" : stage.Label,
                            CharacterMap(wiring.Wiring),
                            turnover));
                        break;
                    }

                    case MachineStageKind.Reflector:
                    {
                        var variant = stage.ReflectorVariantId is null ? null : s_registry.Find(stage.ReflectorVariantId);
                        var wiring = variant?.Reflectors.FirstOrDefault(r => r.Id == stage.ReflectorWiringId);
                        if (wiring is null)
                        {
                            continue;
                        }

                        rows.Add(new RotorSpecRow(
                            string.IsNullOrWhiteSpace(stage.Label) ? wiring.Name : stage.Label,
                            CharacterMap(wiring.Wiring),
                            string.Empty));
                        break;
                    }
                }
            }

            return rows;
        }
    }

    private static string CharacterMap(Wiring wiring) =>
        string.Concat(Enumerable.Range(0, wiring.Size).Select(i => (char)('A' + wiring[i])));
}