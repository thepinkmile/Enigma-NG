using CommunityToolkit.Mvvm.ComponentModel;

namespace GUI_App.Slices.Configurations;

/// <summary>A pre-canned machine configuration available to explore.</summary>
/// <param name="Name">Machine / configuration name.</param>
/// <param name="Era">Era / operator label.</param>
/// <param name="Description">Representative detail (content-library research pass will expand).</param>
public sealed record MachineConfiguration(string Name, string Era, string Description);

/// <summary>
/// Educational Configurations slice (wireframe 08): pre-canned configurations of the known
/// historical models, with a configuration detail pane. These mirror the owner's M6 plan
/// (historical replicas + custom 64-char configurations); the content-library research pass
/// will expand each from <c>src\Data\configurations</c>.
/// </summary>
public sealed partial class ConfigurationsViewModel : ObservableObject
{
    [ObservableProperty] private MachineConfiguration? _selected;

    public IReadOnlyList<MachineConfiguration> Configurations { get; } =
    [
        new("Enigma I — Wehrmacht", "German Army / Luftwaffe, 1930", "Three rotors (I–V), UKW-A/B reflector, plugboard. The standard military machine."),
        new("Enigma M4 — Kriegsmarine", "German Navy, 1942", "Four rotors with a thin 'Greek wheel' (IV/VII/VIII) and a doubled reflector (UKW-C thin B)."),
        new("Enigma G — Abwehr", "German Intelligence, 1940s", "Short-rotor variant used by German military intelligence."),
        new("Enigma K — Railway", "German Railways, 1940s", "Commercial-based machine for the railways, with a fixed reflector and thin rotors."),
        new("TypeX", "RAF / POWs, 1940s", "British-designed 'Shark' blackhousing captured from U-559's Enigma M4."),
        new("SIGABA", "US Army / Navy, WWII", "The heavier American CSPM800 / CM96 rotor machine — never broken."),
        new("NEMA", "Spanish Navy, 1940s", "The Spanish Navy Enigma variant, broken by Bletchley Park's 'Ailbe' effort."),
        new("Enigma Zählwerk A28", "Commercial, 1930s", "Counter-equipped commercial Enigma for business traffic."),
    ];

    public ConfigurationsViewModel() => Selected = Configurations[0];
}