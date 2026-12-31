using Avalonia;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Slices.Configurations;

/// <summary>
/// A historical machine shown in the educational Configurations slice. <see cref="Definition"/>
/// is the full loadable pipeline from <see cref="ConfigurationCatalog"/>; machines whose wiring
/// is not in the content library (different families) stay descriptive with <c>null</c>.
/// </summary>
/// <param name="Name">Machine name.</param>
/// <param name="Era">Operator / era label.</param>
/// <param name="Description">Library-sourced detail.</param>
/// <param name="RotorCount">Rotor stages (0 when unknown/descriptive-only).</param>
/// <param name="VariantName">Machine-component family label.</param>
/// <param name="Definition">The full pipeline, or null for descriptive-only entries.</param>
/// <param name="Photo">Optional period photograph (embedded asset filename) for the detail pane.</param>
public sealed record MachineConfiguration(
    string Name,
    string Era,
    string Description,
    int RotorCount,
    string VariantName,
    MachineDefinition? Definition,
    string? Photo = null);

/// <summary>
/// Educational Configurations slice (wireframe 08): the historical machines only, per owner
/// directive. Machines with library-sourced wiring (Enigma I, M4, Abwehr G, Zählwerk A28,
/// K Railway) show their full stage pipeline and offer "Set as Current Configuration", which
/// hands the definition to the hardware Configuration slice ready to apply. The remaining
/// library-documented machines (A/B, C, D, K, Swiss-K, KD, M3, T, Z, printing series, CCM)
/// and the different-family machines (TypeX / SIGABA / NEMA) stay honestly labelled
/// descriptive until their wirings are modelled. The owner's custom Base64-64
/// configurations live on the hardware Configuration page's catalog selector.
/// </summary>
public sealed partial class ConfigurationsViewModel : ObservableObject
{
    /// <summary>One row of the wireframe-08 rotor/reflector specification table.</summary>
    /// <param name="Component">Stage label (e.g. "Rotor I (slow)").</param>
    /// <param name="Wiring">Wiring id (e.g. "EVLPKUDJ..." short id like "I").</param>
    /// <param name="Turnover">Turnover letter, or "—" for fixed/no-notch stages.</param>
    /// <param name="Notes">Human-readable caveat (fixed rotor, override, plugboard cable count).</param>
    public sealed record RotorSpecRow(string Component, string Wiring, string Turnover, string Notes);

    private static readonly VariantRegistry s_registry = VariantRegistry.CreateWithBuiltIns();

    [NotifyPropertyChangedFor(nameof(SelectedStages), nameof(HasStages), nameof(CanSetCurrent), nameof(SelectedRotorSpecs), nameof(HasPhoto), nameof(PhotoTrackHeight))]
    [ObservableProperty] private MachineConfiguration? _selected;

    public IReadOnlyList<MachineConfiguration> Configurations { get; }

    /// <summary>Deep-link index (N-5, UX audit 2026-12-30): configuration-catalog id →
    /// configuration, so the shell can select the machine a Topics chip promises instead
    /// of leaving the list rail on its default first entry.</summary>
    private readonly Dictionary<string, MachineConfiguration> _configurationsById;

    /// <summary>Stage pipeline of the selected configuration (empty for descriptive-only entries).</summary>
    public IReadOnlyList<MachineStageDefinition> SelectedStages => Selected?.Definition?.Stages ?? [];

    /// <summary>True when the selected configuration has a loadable component pipeline.</summary>
    public bool HasStages => Selected?.Definition is { Stages.Count: > 0 };

    /// <summary>True when the selected configuration can be set as the current machine configuration.</summary>
    public bool CanSetCurrent => Selected?.Definition is not null;

    /// <summary>True when the selected configuration has a period photograph to show.</summary>
    public bool HasPhoto => !string.IsNullOrEmpty(Selected?.Photo);

    private const double DefaultPhotoHeight = 220;
    private const double MinPhotoHeight = 120;
    private const double MaxPhotoHeight = 900;

    private double _photoHeight = DefaultPhotoHeight;

    /// <summary>
    /// Period-photograph track height: no artificial cap — the user drags the handle to give
    /// the photo as much of the pane as they want (clamped to a usable range). Configurations
    /// without a photograph collapse the track to zero so the pane renders no empty frame
    /// (mirrors ProfilesViewModel.PhotoTrackWidth).
    /// </summary>
    public GridLength PhotoTrackHeight
    {
        get => HasPhoto ? new(_photoHeight, GridUnitType.Pixel) : default;
        set
        {
            var next = Math.Clamp(value.IsAbsolute ? value.Value : DefaultPhotoHeight,
                MinPhotoHeight, MaxPhotoHeight);
            if (Math.Abs(next - _photoHeight) < 0.5)
            {
                return;
            }

            _photoHeight = next;
            OnPropertyChanged(nameof(PhotoTrackHeight));
        }
    }

    /// <summary>Wireframe-08 rotor/reflector specification table: wiring ids plus turnover
    /// letters resolved from the owning variants (fixed rotors and plugboards annotated).</summary>
    public IReadOnlyList<RotorSpecRow> SelectedRotorSpecs
    {
        get
        {
            if (Selected?.Definition is not { } definition)
            {
                return [];
            }

            var rows = new List<RotorSpecRow>();
            foreach (var stage in definition.Stages)
            {
                switch (stage.Kind)
                {
                    case MachineStageKind.Rotor:
                    {
                        var variant = stage.RotorVariantId is null ? null : s_registry.Find(stage.RotorVariantId);
                        var wiring = variant?.Rotors.FirstOrDefault(r => r.Id == stage.RotorWiringId);
                        var turnover = "—";
                        var notes = "Fixed — no turnover notch";
                        if (wiring is not null)
                        {
                            var turnoverIndex = stage.TurnoverOverride ?? wiring.TurnoverIndex;
                            if (turnoverIndex < wiring.Wiring.Size)
                            {
                                turnover = ((char)('A' + turnoverIndex)).ToString();
                                notes = stage.TurnoverOverride is not null
                                    ? "Turnover overridden by this configuration"
                                    : "Steps the next rotor at its notch";
                            }
                        }

                        rows.Add(new RotorSpecRow(
                            stage.Label ?? "Rotor",
                            stage.RotorWiringId ?? "?",
                            turnover,
                            notes));
                        break;
                    }

                    case MachineStageKind.Reflector:
                        rows.Add(new RotorSpecRow(
                            stage.Label ?? "Reflector",
                            stage.ReflectorWiringId ?? "?",
                            "—",
                            "Fixed involution — never steps"));
                        break;

                    case MachineStageKind.Plugboard:
                        rows.Add(new RotorSpecRow(
                            stage.Label ?? "Plugboard",
                            stage.PlugboardPairs is { Count: > 0 }
                                ? $"{stage.PlugboardPairs.Count} cables"
                                : "No cables",
                            "—",
                            "Swaps letter pairs before the rotors"));
                        break;
                }
            }

            return rows;
        }
    }

    /// <summary>Set by the shell: hands the selected definition to the hardware Configuration
    /// slice and navigates there (owner-specified handoff flow).</summary>
    public Action<MachineConfiguration>? SetCurrentAction { get; set; }

    /// <summary>Requests setting the selected configuration as current, if it has a pipeline.</summary>
    public void SetCurrentSelected()
    {
        if (Selected is { Definition: not null } config)
        {
            SetCurrentAction?.Invoke(config);
        }
    }

    public ConfigurationsViewModel()
    {
        var built = Build(out var byId);
        Configurations = built;
        _configurationsById = byId;
        Selected = Configurations[0];
    }

    /// <summary>
    /// Deep-link selection (N-5, UX audit 2026-12-30): selects the configuration whose
    /// catalog id matches (case-insensitive) — the target a Topics "Machine:" chip
    /// carries. Returns false for ids outside the catalog (the shell only fires resolved
    /// chips, so this is a guard, not a path).
    /// </summary>
    public bool SelectById(string id)
    {
        if (string.IsNullOrEmpty(id) || !_configurationsById.TryGetValue(id, out var target))
        {
            return false;
        }

        Selected = target;
        return true;
    }

    private static IReadOnlyList<MachineConfiguration> Build(out Dictionary<string, MachineConfiguration> byId)
    {
        byId = new Dictionary<string, MachineConfiguration>(StringComparer.OrdinalIgnoreCase);
        var list = new List<MachineConfiguration>();

        // Historical machines with full library-sourced pipelines (ConfigurationCatalog).
        // Photo = period photograph from the content library (src\Data\images, licence-tracked).
        var historical = new (string Id, string Era, string? Photo)[]
        {
            ("enigma-i-wehrmacht", "German Military, 1928–1945", "enigma-i-Wehrmacht.jpg"),
            ("enigma-m4-naval", "Kriegsmarine (Shark), 1942–1945", "enigma-m4-naval.jpg"),
            ("enigma-m3-naval", "Kriegsmarine surface fleet, 1930s–1942", null),
            ("enigma-g-abwehr", "Abwehr intelligence, c. 1939–1945", "enigma-g-abwehr.jpg"),
            ("enigma-d-commercial", "Commercial export, 1927–1930s", "enigma-d-commercial.jpg"),
            ("enigma-k-commercial", "Commercial / diplomatic, 1930s", "enigma-k-commercial.jpg"),
            ("enigma-k-swiss", "Swiss forces, WWII", "enigma-k-swiss.jpg"),
            ("enigma-kd", "Mil Amt intelligence link, WWII", null),
            ("enigma-t-tirpitz", "German–Japanese liaison, WWII", "enigma-t-tirpitz.jpg"),
            ("enigma-zaehlwerk-a28", "Commercial / Abwehr, 1930s", null),
            ("enigma-k-railway", "Reichsbahn ('Rocket'), 1942–1945", null),
        };

        foreach (var (id, era, photo) in historical)
        {
            var def = ConfigurationCatalog.All.Single(d => d.Id == id);
            var rotorCount = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            var machine = new MachineConfiguration(
                def.Name, era, def.Description, rotorCount, "Enigma (Latin 26)", def, photo);
            list.Add(machine);
            byId[id] = machine;
        }

        // Further historical machines documented in the content library; their wirings are
        // not yet modelled as variants, so they stay descriptive (honest labelling).
        list.Add(new("Enigma A & B", "Commercial, 1923–1928",
            "First commercially marketed Enigmas — A with glow-lamp output, B the three-rotor commercial model (including the Swedish A-133). Wiring pending.",
            3, "Enigma (Latin 26)", null));
        list.Add(new("Funkschlüssel C (Naval)", "Kriegsmarine, 1926",
            "First military Enigma: 28-contact rotors and a five-rotor selector ring, issued to the German Navy in 1926. Wiring pending.",
            5, "Enigma (Latin 26)", null));
        list.Add(new("Enigma Z (Zahlenmaschine)", "Numbers traffic, WWII",
            "Numbers-only Enigma with ten-contact rotors (digits 0–9) for weather reports and pre-coded text. The library documents the Z103 wirings, but its driven UKW is not an involution — the model's reflector contract requires one — so the pipeline stays pending.",
            0, "Enigma Z (future plugin)", null));
        list.Add(new("Printing Enigmas", "Commercial / diplomatic, 1930s",
            "Handelsmaschine, PE26 and H29: Enigmas with typewriter-style printed output for continuous-text traffic instead of glow-lamps. Wiring pending.",
            3, "Enigma (Latin 26)", null));
        list.Add(new("Combined Cipher Machine", "Allied interoperability, WWII",
            "The CCM paired British TypeX with American SIGABA so Allied commands could interoperate without exposing either national machine. Wiring pending.",
            0, "Allied systems", null));

        // Descriptive historical machines — wiring not in the content library (different
        // machine families); honest labelling until their pipelines are modelled.
        list.Add(new("TypeX", "RAF / Commonwealth, 1937–1950s",
            "British 5-rotor Enigma-derived machine; typewriter keyboard with paper-tape output; never broken by Axis forces. Wiring not in the content library — pipeline pending.",
            5, "TypeX (future plugin)", null, "typex-machine.jpg"));
        list.Add(new("SIGABA", "US Army / Navy, WWII",
            "American 15-rotor rotor machine (M-134 / CSPM800 family); never broken during the war. Different machine family — pipeline pending.",
            15, "SIGABA (future plugin)", null, "sigaba-machine.jpg"));
        list.Add(new("NEMA", "Swiss Army, 1947–1992",
            "Swiss 10-rotor 'Neue Maschine' (TD-4), Enigma-K Swiss successor; dedicated stepping rotors; never broken. Cipher wirings declassified 1992; integral reflector wiring unpublished — pipeline pending.",
            10, "NEMA (future plugin)", null));

        return list;
    }
}