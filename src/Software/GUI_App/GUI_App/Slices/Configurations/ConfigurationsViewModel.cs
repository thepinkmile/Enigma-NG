using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Slices.Configurations;

/// <summary>
/// A pre-canned machine configuration available to explore. <see cref="Definition"/> is the
/// underlying <see cref="MachineDefinition"/> pipeline for loadable configurations (historical
/// replica + custom Base64-64); descriptive-only historical entries leave it null.
/// </summary>
/// <param name="Name">Machine / configuration name.</param>
/// <param name="Era">Era / operator label.</param>
/// <param name="Description">Representative detail.</param>
/// <param name="RotorCount">Number of rotor stages (0 for descriptive-only entries).</param>
/// <param name="VariantName">Owning machine-component variant.</param>
/// <param name="Definition">The loadable pipeline, or null for descriptive-only entries.</param>
public sealed record MachineConfiguration(
    string Name,
    string Era,
    string Description,
    int RotorCount,
    string VariantName,
    MachineDefinition? Definition);

/// <summary>
/// Educational Configurations slice (wireframe 08): pre-canned configurations of the known
/// historical models plus the owner's custom Base64-64 configurations (3–30 rotors), sourced
/// from <see cref="ConfigurationCatalog"/>. Wiring data is variant-owned; the slice references
/// configurations by id and shows the stage pipeline for the selected machine.
/// </summary>
public sealed partial class ConfigurationsViewModel : ObservableObject
{
    [NotifyPropertyChangedFor(nameof(SelectedStages), nameof(HasStages), nameof(CanLoad))]
    [ObservableProperty] private MachineConfiguration? _selected;

    public IReadOnlyList<MachineConfiguration> Configurations { get; } = Build();

    /// <summary>Stage pipeline of the selected configuration (empty for descriptive-only entries).</summary>
    public IReadOnlyList<MachineStageDefinition> SelectedStages => Selected?.Definition?.Stages ?? [];

    /// <summary>True when the selected configuration has a loadable component pipeline.</summary>
    public bool HasStages => Selected?.Definition is { Stages.Count: > 0 };

    /// <summary>True when the selected configuration can be loaded into the Live Model.</summary>
    public bool CanLoad => Selected?.Definition is not null;

    /// <summary>Set by the shell to wire "Load into Live Model" (loads the config and navigates).</summary>
    public Action<MachineConfiguration>? LoadAction { get; set; }

    /// <summary>Requests loading the selected configuration, if it has a loadable pipeline.</summary>
    public void LoadSelected()
    {
        if (Selected is { Definition: not null } config)
        {
            LoadAction?.Invoke(config);
        }
    }

    public ConfigurationsViewModel() => Selected = Configurations[0];

    private static IReadOnlyList<MachineConfiguration> Build()
    {
        var list = new List<MachineConfiguration>();

        // Loadable definitions: the historical Enigma I replica + the 10 custom Base64-64 configs.
        foreach (var def in ConfigurationCatalog.All)
        {
            var isHistorical = def.SourceVariantId == ConfigurationCatalog.HistoricalVariantId;
            var rotorCount = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            list.Add(new MachineConfiguration(
                def.Name,
                isHistorical ? "German Military, 1930" : "Enigmatic Custom",
                def.Description,
                rotorCount,
                isHistorical ? "Enigma (Latin 26)" : "Enigmatic (Base64 64)",
                def));
        }

        // Further historical machines — descriptive until their pipelines land.
        list.Add(new("Enigma M4 — Kriegsmarine", "German Navy, 1942",
            "Four rotors with a thin 'Greek wheel' (IV/VII/VIII) and a doubled reflector (UKW-C thin B).",
            4, "Enigma (Latin 26)", null));
        list.Add(new("Enigma G — Abwehr", "German Intelligence, 1940s",
            "Short-rotor variant used by German military intelligence.", 4, "Enigma (Latin 26)", null));
        list.Add(new("Enigma K — Railway", "German Railways, 1940s",
            "Commercial-based machine for the railways, with a fixed reflector and thin rotors.",
            4, "Enigma (Latin 26)", null));
        list.Add(new("TypeX", "RAF / Commonwealth, 1937–1950s",
            "British 5-rotor Enigma-derived machine; typewriter keyboard with paper-tape output; never broken by Axis forces.",
            5, "Enigma (Latin 26)", null));
        list.Add(new("SIGABA", "US Army / Navy, WWII",
            "American 15-rotor rotor machine (M-134 / CSPM800 family); never broken during the war.",
            15, "SIGABA (future plugin)", null));
        list.Add(new("NEMA", "Swiss Army, 1947–1992",
            "Swiss 10-rotor 'Neue Maschine' (TD-4), Enigma-K Swiss successor; dedicated stepping rotors; never broken.",
            10, "Enigma (Latin 26)", null));
        list.Add(new("Enigma Zählwerk A28", "Commercial, 1930s",
            "Counter-equipped commercial Enigma for business traffic.",
            5, "Enigma (Latin 26)", null));

        return list;
    }
}