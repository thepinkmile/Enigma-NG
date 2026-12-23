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

/// <summary>A catalog entry for the "Based on configuration" selector; a null
/// <see cref="Definition"/> means manual (field-built) configuration.</summary>
/// <param name="Name">Display name.</param>
/// <param name="Definition">The catalogued pipeline, or null for manual mode.</param>
public sealed record CatalogOption(string Name, MachineDefinition? Definition)
{
    public override string ToString() => Name;
}

/// <summary>
/// Configuration slice (wireframe 03): Historical mode keeps rotor types fixed and exposes
/// ring/start-position only; Custom mode lets the owner pick rotor/reflector wirings from the
/// variant plugins and manage saved components. The "Based on configuration" selector adopts any
/// catalogued pipeline (historical replicas + the owner's custom Base64-64 set): the full
/// pipeline is then applied as-is with ring/position/plugboard edits layered on top. Rotor type
/// selection locks while a catalog base is active. "Apply to Machine" PUTs the resulting
/// <see cref="MachineDefinition"/> to the hardware REST API. Rotor wiring data lives in the
/// variant plugins, never in this document or the API (owner directive).
/// </summary>
public sealed partial class ConfigurationViewModel : ObservableObject
{
    private readonly IHardwareClient _hardware;
    private readonly Alpha26HistoricalVariant _variant = new();
    private readonly List<string> _rotorOptions = [];
    private readonly List<string> _reflectorOptions = [];
    private MachineDefinition? _baseDefinition;

    private static readonly JsonSerializerOptions SerializeOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [ObservableProperty] private bool _isCustomMode;
    [ObservableProperty] private string _configName = "Enigma I — Wehrmacht";
    [ObservableProperty] private string _selectedReflector = "UKW-B";
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private CatalogOption? _selectedCatalogOption;

    /// <summary>True when a catalogued pipeline is the base for Apply.</summary>
    public bool HasCatalogBase => _baseDefinition is not null;

    /// <summary>Selectable rotor wirings (historical I–V; extended on demand when a
    /// catalogued machine uses naval/Greek wirings).</summary>
    public IReadOnlyList<string> RotorTypeOptions => _rotorOptions;

    /// <summary>Selectable reflectors (historical UKW-A/B/C; extended on demand).</summary>
    public IReadOnlyList<string> ReflectorOptions => _reflectorOptions;

    /// <summary>The full catalog (historical replicas + custom Base64-64), manual first.</summary>
    public IReadOnlyList<CatalogOption> CatalogOptions { get; } =
    [
        new("— Manual (field-built) —", null),
        ..ConfigurationCatalog.All.Select(d => new CatalogOption(d.Name, d)),
    ];

    // Rotor slots in signal order (fast → slow), matching the historical III/II/I default.
    public RotorSlotViewModel FastRotor { get; } = new("III");
    public RotorSlotViewModel MiddleRotor { get; } = new("II");
    public RotorSlotViewModel SlowRotor { get; } = new("I");

    /// <summary>Plugboard cable pairs as "A-B" labels; edited through the interactive
    /// Steckerbrett socket grid (<see cref="ToggleSocket"/>).</summary>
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
        _rotorOptions.AddRange(_variant.Rotors.Select(r => r.Id));
        _reflectorOptions.AddRange(_variant.Reflectors.Select(r => r.Id));
        PlugboardPairs.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(IsPlugboardEmpty));
            RebuildPlugboardSockets();
            OnPropertyChanged(nameof(KeySpaceText));
        };
        RebuildPlugboardSockets();
        _selectedCatalogOption = CatalogOptions[0];
    }

    /// <summary>True when no plugboard cables are fitted (identity plugboard).</summary>
    public bool IsPlugboardEmpty => PlugboardPairs.Count == 0;

    /// <summary>One Steckerbrett socket for the visual grid (wireframe 03).</summary>
    /// <param name="Letter">Socket letter A–Z.</param>
    /// <param name="Paired">True when a cable is fitted to this socket.</param>
    /// <param name="Partner">The paired letter, when cabled.</param>
    /// <param name="Pending">True when this socket is the first end of a cable being fitted.</param>
    /// <param name="Ring">Socket ring brush (hex): amber while pending, burnt orange when cabled, teal when free.</param>
    public sealed record PlugboardSocket(
        string Letter, bool Paired, string? Partner, bool Pending = false, string Ring = "#005D4F");

    /// <summary>The 26 plugboard sockets with current cable state (visual grid data).</summary>
    public IReadOnlyList<PlugboardSocket> PlugboardSockets { get; private set; } = [];

    /// <summary>First end of a cable being fitted via the socket grid (null when none).</summary>
    [ObservableProperty] private string? _pendingSocket;

    partial void OnPendingSocketChanged(string? value) => RebuildPlugboardSockets();

    /// <summary>
    /// Socket-grid editing: click a free socket to start a cable, click another free socket
    /// to fit it, or click a cabled socket to remove its cable.
    /// </summary>
    public void ToggleSocket(string letter)
    {
        if (string.IsNullOrEmpty(letter) || letter.Length != 1)
        {
            return;
        }

        var ch = char.ToUpperInvariant(letter[0]);
        if (ch is < 'A' or > 'Z')
        {
            return;
        }

        // A cabled socket removes its cable (and any pending end).
        var fitted = PlugboardPairs.FirstOrDefault(p =>
            p.Length == 3 && (char.ToUpperInvariant(p[0]) == ch || char.ToUpperInvariant(p[2]) == ch));
        if (fitted is not null)
        {
            PlugboardPairs.Remove(fitted);
            PendingSocket = null;
            return;
        }

        if (PendingSocket is null)
        {
            PendingSocket = ch.ToString();
            return;
        }

        if (PendingSocket[0] == ch)
        {
            PendingSocket = null; // re-clicking the pending socket cancels
            return;
        }

        PlugboardPairs.Add($"{PendingSocket}-{ch}");
        PendingSocket = null;
    }

    private void RebuildPlugboardSockets()
    {
        var paired = new Dictionary<char, char>();
        foreach (var label in PlugboardPairs)
        {
            if (label.Length == 3 && label[1] == '-')
            {
                var a = char.ToUpperInvariant(label[0]);
                var b = char.ToUpperInvariant(label[2]);
                if (a is >= 'A' and <= 'Z' && b is >= 'A' and <= 'Z' && a != b)
                {
                    paired[a] = b;
                    paired[b] = a;
                }
            }
        }

        PlugboardSockets =
        [
            .. Enumerable.Range(0, 26).Select(i =>
            {
                var letter = (char)('A' + i);
                var label = letter.ToString();
                var pending = PendingSocket == label;
                return new PlugboardSocket(label, paired.ContainsKey(letter),
                    paired.TryGetValue(letter, out var partner) ? partner.ToString() : null,
                    pending,
                    pending ? "#FFB300" : paired.ContainsKey(letter) ? "#E65100" : "#005D4F");
            }),
        ];
    }

    /// <summary>Wireframe-03 key-space estimate for the current selection: rotor order,
    /// ring settings, start positions, reflector choice and plugboard cable combinations.</summary>
    public string KeySpaceText
    {
        get
        {
            var n = _rotorOptions.Count;
            if (n < 3)
            {
                return "—";
            }

            var total = (double)n * (n - 1) * (n - 2)      // ordered rotor choices
                        * Math.Pow(26, 3)                  // ring settings
                        * Math.Pow(26, 3)                  // start positions
                        * Math.Max(1, _reflectorOptions.Count);
            total *= PlugboardWays(Math.Min(PlugboardPairs.Count, 13));
            return $"≈ {FormatScientific(total)}";
        }
    }

    /// <summary>Number of ways to fit k plugboard cables across 26 sockets.</summary>
    private static double PlugboardWays(int k)
    {
        var ways = 1.0;
        for (var i = 0; i < k; i++)
        {
            var m = 26 - 2 * i;
            ways *= (m * (m - 1) / 2.0) / (i + 1);
        }

        return ways;
    }

    private static string FormatScientific(double value)
    {
        if (value <= 0)
        {
            return "0";
        }

        var exponent = (int)Math.Floor(Math.Log10(value));
        if (exponent < 6)
        {
            return value.ToString("N0");
        }

        var mantissa = value / Math.Pow(10, exponent);
        return $"{mantissa:0.0} × 10^{exponent}";
    }

    /// <summary>Rotor type selection is only editable in Custom mode AND without a catalog
    /// base (a catalogued pipeline owns its rotor wirings).</summary>
    public bool IsRotorTypeEditable => IsCustomMode && !HasCatalogBase;

    partial void OnIsCustomModeChanged(bool value)
    {
        OnPropertyChanged(nameof(IsRotorTypeEditable));
        ConfigName = value ? "Custom Configuration" : "Enigma I — Wehrmacht";
    }

    partial void OnSelectedCatalogOptionChanged(CatalogOption? value)
    {
        if (value?.Definition is null)
        {
            _baseDefinition = null;
            RaiseCatalogBaseChanged();
            return;
        }

        if (_baseDefinition?.Id == value.Definition.Id)
        {
            return; // already adopted (e.g. set by LoadDefinition) — avoids recursion
        }

        LoadDefinition(value.Definition);
    }

    private void RaiseCatalogBaseChanged()
    {
        OnPropertyChanged(nameof(HasCatalogBase));
        OnPropertyChanged(nameof(IsRotorTypeEditable));
    }

    /// <summary>
    /// Adopts a catalogued definition as the base for Apply and prefills the editor from its
    /// pipeline. Also the entry point for the educational Configurations slice's
    /// "Set as Current Configuration" handoff (owner-specified flow).
    /// </summary>
    public void LoadDefinition(MachineDefinition definition)
    {
        _baseDefinition = definition;
        RaiseCatalogBaseChanged();
        ConfigName = definition.Name;

        var rotors = definition.Stages.Where(s => s.Kind == MachineStageKind.Rotor).ToList();
        var slots = new[] { FastRotor, MiddleRotor, SlowRotor };
        for (var i = 0; i < slots.Length && i < rotors.Count; i++)
        {
            if (rotors[i].RotorWiringId is string wiringId)
            {
                EnsureRotorOption(wiringId);
                slots[i].WiringId = wiringId;
            }

            slots[i].RingSetting = rotors[i].RingSetting;
            slots[i].Position = rotors[i].Position;
        }

        if (definition.Stages.FirstOrDefault(s => s.Kind == MachineStageKind.Reflector)
                is { ReflectorWiringId: string reflector })
        {
            if (!_reflectorOptions.Contains(reflector))
            {
                _reflectorOptions.Add(reflector);
                OnPropertyChanged(nameof(ReflectorOptions));
            }

            SelectedReflector = reflector;
        }

        PlugboardPairs.Clear();
        if (definition.Stages.FirstOrDefault(s => s.Kind == MachineStageKind.Plugboard)
                is { PlugboardPairs: not null } plugboard)
        {
            foreach (var pair in plugboard.PlugboardPairs)
            {
                if (pair.Length == 2 && pair[0] < 26 && pair[1] < 26)
                {
                    PlugboardPairs.Add($"{(char)('A' + pair[0])}-{(char)('A' + pair[1])}");
                }
            }
        }

        SelectedCatalogOption = CatalogOptions.FirstOrDefault(o => o.Definition?.Id == definition.Id);
    }

    private void EnsureRotorOption(string wiringId)
    {
        if (!_rotorOptions.Contains(wiringId))
        {
            _rotorOptions.Add(wiringId);
            OnPropertyChanged(nameof(RotorTypeOptions));
            OnPropertyChanged(nameof(KeySpaceText));
        }
    }

    partial void OnSelectedReflectorChanged(string value) => OnPropertyChanged(nameof(KeySpaceText));

    /// <summary>Builds (manual mode) or layers editor edits onto (catalog mode) the machine
    /// definition and applies it via the hardware REST API.</summary>
    public async Task ApplyToMachineAsync()
    {
        var definition = _baseDefinition is null ? BuildDefinition() : ApplyEditsToBase(_baseDefinition);
        var json = JsonSerializer.Serialize(definition, SerializeOptions);
        try
        {
            var accepted = await _hardware.SetConfigurationAsync(json);
            StatusMessage = accepted
                ? (_baseDefinition is null
                    ? $"Applied '{definition.Name}' — stand-in device accepted the configuration."
                    : $"Applied '{definition.Name}' — full catalog pipeline sent to the device.")
                : "Device rejected the configuration.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not reach the device: {ex.Message}";
        }
    }

    /// <summary>Clones the catalogued base pipeline, layering the editor's ring/position
    /// (first three rotor slots) and plugboard edits on top. Rotor wirings stay catalog-owned.</summary>
    private MachineDefinition ApplyEditsToBase(MachineDefinition basis)
    {
        var rotorSlot = 0;
        var plugboardDone = false;

        var stages = basis.Stages.Select(stage =>
        {
            var clone = CloneStage(stage);
            if (clone.Kind == MachineStageKind.Rotor && rotorSlot < 3)
            {
                var slot = rotorSlot == 0 ? FastRotor : rotorSlot == 1 ? MiddleRotor : SlowRotor;
                clone.RingSetting = slot.RingSetting;
                clone.Position = slot.Position;
                rotorSlot++;
            }
            else if (clone.Kind == MachineStageKind.Plugboard && !plugboardDone)
            {
                clone.PlugboardPairs = ParsePlugboardPairs();
                plugboardDone = true;
            }

            return clone;
        }).ToList();

        return new MachineDefinition
        {
            Id = basis.Id,
            Name = ConfigName,
            Description = basis.Description,
            SourceVariantId = basis.SourceVariantId,
            Stages = stages,
        };
    }

    private static MachineStageDefinition CloneStage(MachineStageDefinition stage) => new()
    {
        Kind = stage.Kind,
        RotorVariantId = stage.RotorVariantId,
        RotorWiringId = stage.RotorWiringId,
        RingSetting = stage.RingSetting,
        Position = stage.Position,
        ReflectorVariantId = stage.ReflectorVariantId,
        ReflectorWiringId = stage.ReflectorWiringId,
        PlugboardPairs = stage.PlugboardPairs is null ? null : [.. stage.PlugboardPairs],
        Label = stage.Label,
    };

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