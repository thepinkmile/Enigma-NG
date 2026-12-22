namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// Pre-canned machine configurations (M6): a historical replica plus the owner's custom
/// Base64-64 configurations spanning 3–30 rotors. Configurations reference variant-owned
/// wiring by id only — the wiring data itself lives in the variants, never here or in the
/// REST API. Rotor windows are offset per configuration so each draws a different slice of
/// the curated rotor catalogue.
/// </summary>
public static class ConfigurationCatalog
{
    public const string HistoricalVariantId = "enigma-alpha26-historical";
    public const string CustomVariantId = "enigma-ng-base64-64";

    /// <summary>All pre-canned configurations (historical first, then the custom set).</summary>
    public static IReadOnlyList<MachineDefinition> All { get; } = BuildAll();

    private static IReadOnlyList<MachineDefinition> BuildAll()
    {
        var configs = new List<MachineDefinition> { EnigmaIWehrmacht() };

        var rotorIds = new Base6464Variant().Rotors.Select(r => r.Id).ToArray();

        var specs = new (int Rotors, string Reflector, bool Dual, string Name, string Desc)[]
        {
            (3,  "ukw-64-b", false, "Base64-64 — Triple Rotor",
                "Three 64-position rotors with a UKW-64-B reflector; the entry-level custom machine."),
            (5,  "ukw-64-b", false, "Base64-64 — Five Rotor",
                "Five 64-position rotors; a balanced custom stepping stack."),
            (10, "ukw-64-a", false, "Base64-64 — Ten Rotor",
                "Ten rotors over the 64-position domain with a UKW-64-A reflector."),
            (15, "ukw-64-b", false, "Base64-64 — Quarter Stack",
                "Fifteen rotors; a deep stack approaching Sigaba-style coupled machines."),
            (20, "ukw-64-c", false, "Base64-64 — Twenty Rotor",
                "Twenty rotors with a UKW-64-C reflector."),
            (25, "ukw-64-b", false, "Base64-64 — Twenty-Five Rotor",
                "Twenty-five rotors; a very deep custom stack."),
            (30, "ukw-64-b", false, "Base64-64 — Full Thirty",
                "The full thirty-rotor configuration spanning the complete 64-position domain."),
            (30, "ukw-64-c", false, "Base64-64 — Thirty, UKW-C",
                "Thirty rotors with the alternative UKW-64-C reflector."),
            (20, "ukw-64-a", true,  "Base64-64 — Dual Plugboard",
                "Twenty rotors with two plugboard passes, replicating the owner's dual-traversal plugboard."),
            (15, "ukw-64-b", false, "Base64-64 — Offset Fifteen",
                "Fifteen rotors drawn from an offset window of the catalogue for variety."),
        };

        for (var i = 0; i < specs.Length; i++)
        {
            var (rotors, reflector, dual, name, desc) = specs[i];
            configs.Add(Custom64(i, rotors, reflector, dual, name, desc, rotorIds));
        }

        return configs;
    }

    private static MachineDefinition EnigmaIWehrmacht() => new()
    {
        Id = "enigma-i-wehrmacht",
        Name = "Enigma I — Wehrmacht / Luftwaffe",
        Description = "The standard three-rotor military machine: rotors III/II/I, a UKW-B reflector and plugboard.",
        SourceVariantId = HistoricalVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Plugboard, Label = "Plugboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = HistoricalVariantId, ReflectorWiringId = "UKW-B", Label = "UKW-B" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition Custom64(
        int specIndex, int rotorCount, string reflectorId, bool dualPlugboard,
        string name, string description, IReadOnlyList<string> rotorIds)
    {
        // Offset each configuration's rotor window so configs draw different wirings.
        var span = Math.Max(1, rotorIds.Count - rotorCount);
        var offset = (specIndex * 13) % span;

        var stages = new List<MachineStageDefinition>
        {
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Plugboard, Label = "Plugboard pass 1" },
        };

        if (dualPlugboard)
        {
            stages.Add(new() { Kind = MachineStageKind.Plugboard, Label = "Plugboard pass 2" });
        }

        for (var r = 0; r < rotorCount; r++)
        {
            stages.Add(new()
            {
                Kind = MachineStageKind.Rotor,
                RotorVariantId = CustomVariantId,
                RotorWiringId = rotorIds[offset + r],
                Position = 0,
                Label = $"Rotor {r + 1}",
            });
        }

        stages.Add(new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = CustomVariantId, ReflectorWiringId = reflectorId, Label = "Reflector" });
        stages.Add(new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" });

        return new MachineDefinition
        {
            Id = $"base64-64-{rotorCount}-{reflectorId}{(dualPlugboard ? "-dual" : "")}-{specIndex}",
            Name = name,
            Description = description,
            SourceVariantId = CustomVariantId,
            Stages = stages,
        };
    }
}