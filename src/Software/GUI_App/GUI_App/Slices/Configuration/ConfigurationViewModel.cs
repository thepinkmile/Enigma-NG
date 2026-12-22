using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.HardwareContracts;
using ThePinkMile.Enigmatic.Models;
using ThePinkMile.Enigmatic.Slices.Hardware;

namespace ThePinkMile.Enigmatic.Slices.Configuration;

/// <summary>One rotor slot's editable configuration (type wiring id, ring, start position).</summary>
public sealed partial class RotorSlotViewModel : ObservableObject
{
    [ObservableProperty] private string _wiringId;
    [ObservableProperty] private int _ringSetting;
    [ObservableProperty] private int _position;

    public RotorSlotViewModel(string wiringId) => _wiringId = wiringId;
}

/// <summary>A component available in the Saved Components drawer (Custom mode).</summary>
/// <param name="Name">Display name.</param>
/// <param name="Category">Rotor / Reflector / Plugboard.</param>
/// <param name="IsHistorical">True for historical wirings, false for owner custom components.</param>
public sealed record SavedComponent(string Name, string Category, bool IsHistorical);

/// <summary>
/// Configuration slice (wireframe 03): Historical mode keeps rotor types fixed and exposes
/// ring/start-position only; Custom mode lets the owner pick rotor/reflector wirings from the
/// variant plugins and manage saved components. "Apply to Machine" builds a
/// <see cref="MachineDefinition"/> and PUTs it to the hardware REST API — the stand-in accepts
/// it, which is the device-configuration boundary the task asks to stub. Rotor wiring data
/// lives in the variant plugins, never in this document or the API (owner directive).
/// </summary>
public sealed partial class ConfigurationViewModel : ObservableObject
{
    private readonly IHardwareClient _hardware;
    private readonly Alpha26HistoricalVariant _variant = new();

    private static readonly JsonSerializerOptions SerializeOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [ObservableProperty] private bool _isCustomMode;
    [ObservableProperty] private string _configName = "Enigma I — Wehrmacht";
    [ObservableProperty] private string _selectedReflector = "UKW-B";
    [ObservableProperty] private string _statusMessage = string.Empty;

    /// <summary>Selectable rotor wirings from the historical variant (I–V).</summary>
    public IReadOnlyList<string> RotorTypeOptions { get; }

    /// <summary>Selectable reflectors (UKW-A/B/C).</summary>
    public IReadOnlyList<string> ReflectorOptions { get; }

    // Rotor slots in signal order (fast → slow), matching the historical III/II/I default.
    public RotorSlotViewModel FastRotor { get; } = new("III");
    public RotorSlotViewModel MiddleRotor { get; } = new("II");
    public RotorSlotViewModel SlowRotor { get; } = new("I");

    /// <summary>Plugboard cable pairs as "A-B" labels (stand-in editor; full Steckerbrett later).</summary>
    public ObservableCollection<string> PlugboardPairs { get; } = [];

    /// <summary>Saved components drawer contents (Custom mode).</summary>
    public ObservableCollection<SavedComponent> SavedComponents { get; } =
    [
        new("Custom-Alpha", "Rotor", false),
        new("Custom-Beta", "Rotor", false),
        new("Custom-Gamma", "Rotor", false),
        new("Hist: Rotor IV", "Rotor", true),
        new("Hist: Rotor V", "Rotor", true),
        new("Hist: UKW-C", "Reflector", true),
    ];

    public ConfigurationViewModel(IHardwareClient hardware)
    {
        _hardware = hardware;
        RotorTypeOptions = _variant.Rotors.Select(r => r.Id).ToList();
        ReflectorOptions = _variant.Reflectors.Select(r => r.Id).ToList();
        PlugboardPairs.CollectionChanged += (_, _) => OnPropertyChanged(nameof(IsPlugboardEmpty));
    }

    /// <summary>True when no plugboard cables are fitted (identity plugboard).</summary>
    public bool IsPlugboardEmpty => PlugboardPairs.Count == 0;

    /// <summary>Rotor type selection is only editable in Custom mode (Historical = fixed 🔒).</summary>
    public bool IsRotorTypeEditable => IsCustomMode;

    partial void OnIsCustomModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsRotorTypeEditable));
        ConfigName = value ? "Custom Configuration" : "Enigma I — Wehrmacht";
    }

    /// <summary>Builds the machine definition and applies it via the hardware REST API.</summary>
    public async Task ApplyToMachineAsync()
    {
        var definition = BuildDefinition();
        var json = JsonSerializer.Serialize(definition, SerializeOptions);
        try
        {
            var accepted = await _hardware.SetConfigurationAsync(json);
            StatusMessage = accepted
                ? $"Applied '{definition.Name}' — stand-in device accepted the configuration."
                : "Device rejected the configuration.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not reach the device: {ex.Message}";
        }
    }

    /// <summary>Save Config (stand-in: persists the definition through the API as the active configuration).</summary>
    public async Task SaveConfigAsync()
    {
        await ApplyToMachineAsync();
    }

    private MachineDefinition BuildDefinition()
    {
        const string variantId = "enigma-alpha26-historical";
        var stages = new List<MachineStageDefinition>
        {
            new() { Kind = MachineStageKind.Keyboard },
            new()
            {
                Kind = MachineStageKind.Plugboard,
                PlugboardPairs = ParsePlugboardPairs(),
            },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = variantId, RotorWiringId = FastRotor.WiringId, RingSetting = FastRotor.RingSetting, Position = FastRotor.Position },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = variantId, RotorWiringId = MiddleRotor.WiringId, RingSetting = MiddleRotor.RingSetting, Position = MiddleRotor.Position },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = variantId, RotorWiringId = SlowRotor.WiringId, RingSetting = SlowRotor.RingSetting, Position = SlowRotor.Position },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = variantId, ReflectorWiringId = SelectedReflector },
            new() { Kind = MachineStageKind.Lampboard },
        };

        return new MachineDefinition
        {
            Id = Guid.NewGuid().ToString("N")[..12],
            Name = ConfigName,
            Description = IsCustomMode ? "Owner custom configuration." : "Historical replica configuration.",
            SourceVariantId = variantId,
            Stages = stages,
        };
    }

    private List<int[]> ParsePlugboardPairs()
    {
        var pairs = new List<int[]>();
        foreach (var label in PlugboardPairs)
        {
            var parts = label.Split('-', StringSplitOptions.TrimEntries);
            if (parts.Length == 2 &&
                char.IsLetter(parts[0][0]) && char.IsLetter(parts[1][0]) &&
                parts[0].Length == 1 && parts[1].Length == 1)
            {
                pairs.Add([char.ToUpperInvariant(parts[0][0]) - 'A', char.ToUpperInvariant(parts[1][0]) - 'A']);
            }
        }

        return pairs;
    }
}