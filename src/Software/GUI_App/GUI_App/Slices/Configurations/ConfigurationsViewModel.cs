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
public sealed record MachineConfiguration(
    string Name,
    string Era,
    string Description,
    int RotorCount,
    string VariantName,
    MachineDefinition? Definition);

/// <summary>
/// Educational Configurations slice (wireframe 08): the historical machines only, per owner
/// directive. Machines with library-sourced wiring (Enigma I, M4, Abwehr G, Zählwerk A28,
/// K Railway) show their full stage pipeline and offer "Set as Current Configuration", which
/// hands the definition to the hardware Configuration slice ready to apply. TypeX / SIGABA /
/// NEMA remain descriptive until their wiring is modelled. The owner's custom Base64-64
/// configurations live on the hardware Configuration page's catalog selector.
/// </summary>
public sealed partial class ConfigurationsViewModel : ObservableObject
{
    [NotifyPropertyChangedFor(nameof(SelectedStages), nameof(HasStages), nameof(CanSetCurrent))]
    [ObservableProperty] private MachineConfiguration? _selected;

    public IReadOnlyList<MachineConfiguration> Configurations { get; } = Build();

    /// <summary>Stage pipeline of the selected configuration (empty for descriptive-only entries).</summary>
    public IReadOnlyList<MachineStageDefinition> SelectedStages => Selected?.Definition?.Stages ?? [];

    /// <summary>True when the selected configuration has a loadable component pipeline.</summary>
    public bool HasStages => Selected?.Definition is { Stages.Count: > 0 };

    /// <summary>True when the selected configuration can be set as the current machine configuration.</summary>
    public bool CanSetCurrent => Selected?.Definition is not null;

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

    public ConfigurationsViewModel() => Selected = Configurations[0];

    private static IReadOnlyList<MachineConfiguration> Build()
    {
        var list = new List<MachineConfiguration>();

        // Historical machines with full library-sourced pipelines (ConfigurationCatalog).
        var historical = new (string Id, string Era)[]
        {
            ("enigma-i-wehrmacht", "German Military, 1928–1945"),
            ("enigma-m4-naval", "Kriegsmarine (Shark), 1942–1945"),
            ("enigma-g-abwehr", "Abwehr intelligence, c. 1939–1945"),
            ("enigma-zaehlwerk-a28", "Commercial / Abwehr, 1930s"),
            ("enigma-k-railway", "Reichsbahn ('Rocket'), 1942–1945"),
        };

        foreach (var (id, era) in historical)
        {
            var def = ConfigurationCatalog.All.Single(d => d.Id == id);
            var rotorCount = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            list.Add(new MachineConfiguration(
                def.Name, era, def.Description, rotorCount, "Enigma (Latin 26)", def));
        }

        // Descriptive historical machines — wiring not in the content library (different
        // machine families); honest labelling until their pipelines are modelled.
        list.Add(new("TypeX", "RAF / Commonwealth, 1937–1950s",
            "British 5-rotor Enigma-derived machine; typewriter keyboard with paper-tape output; never broken by Axis forces. Wiring not in the content library — pipeline pending.",
            5, "TypeX (future plugin)", null));
        list.Add(new("SIGABA", "US Army / Navy, WWII",
            "American 15-rotor rotor machine (M-134 / CSPM800 family); never broken during the war. Different machine family — pipeline pending.",
            15, "SIGABA (future plugin)", null));
        list.Add(new("NEMA", "Swiss Army, 1947–1992",
            "Swiss 10-rotor 'Neue Maschine' (TD-4), Enigma-K Swiss successor; dedicated stepping rotors; never broken. Cipher wirings declassified 1992; integral reflector wiring unpublished — pipeline pending.",
            10, "NEMA (future plugin)", null));

        return list;
    }
}