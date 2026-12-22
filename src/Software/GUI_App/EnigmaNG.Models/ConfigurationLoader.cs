namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// Builds executable machines (pipeline + simulator) from serialised
/// <see cref="MachineDefinition"/> documents, resolving variant-owned wiring through a
/// <see cref="VariantRegistry"/>. This is what makes the pre-canned configurations
/// (historical replicas and the custom Base64-64 set) actually runnable in the Live Model —
/// the definitions reference wiring by id; the loader resolves it here, never over the wire.
/// </summary>
public static class ConfigurationLoader
{
    /// <summary>Builds the signal pipeline for a definition.</summary>
    public static MachinePipeline BuildPipeline(MachineDefinition definition, VariantRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(registry);

        var machineVariant = ResolveMachineVariant(definition, registry);
        var stages = new List<MachineStage>(definition.Stages.Count);

        foreach (var stage in definition.Stages)
        {
            switch (stage.Kind)
            {
                case MachineStageKind.Keyboard:
                    stages.Add(MachineStage.Keyboard(stage.Label));
                    break;

                case MachineStageKind.Lampboard:
                    stages.Add(MachineStage.Lampboard(stage.Label));
                    break;

                case MachineStageKind.Plugboard:
                    stages.Add(MachineStage.Plugboard(BuildPlugboard(stage, machineVariant.Alphabet.Size), stage.Label));
                    break;

                case MachineStageKind.Rotor:
                {
                    var variant = FindVariant(registry, stage.RotorVariantId, "rotor");
                    var info = variant.Rotors.Single(r => string.Equals(r.Id, stage.RotorWiringId, StringComparison.Ordinal));
                    var rotor = new RotorStage(info.Wiring, stage.TurnoverOverride ?? info.TurnoverIndex, stage.Position, stage.RingSetting);
                    stages.Add(MachineStage.RotorStage_(rotor, stage.Label));
                    break;
                }

                case MachineStageKind.Reflector:
                {
                    var variant = FindVariant(registry, stage.ReflectorVariantId, "reflector");
                    var info = variant.Reflectors.Single(r => string.Equals(r.Id, stage.ReflectorWiringId, StringComparison.Ordinal));
                    stages.Add(MachineStage.Reflector(info.Wiring, stage.Label));
                    break;
                }
            }
        }

        return new MachinePipeline(stages);
    }

    /// <summary>Builds a running simulator for a definition, using the variant's default stepping
    /// unless the definition carries explicit rules.</summary>
    public static MachineSimulator BuildSimulator(MachineDefinition definition, VariantRegistry registry)
    {
        var pipeline = BuildPipeline(definition, registry);
        var variant = ResolveMachineVariant(definition, registry);

        if (definition.Stepping is not null)
        {
            throw new NotSupportedException(
                "Explicit stepping definitions are not yet supported for loading; rely on the variant default.");
        }

        return new MachineSimulator(pipeline, variant.DefaultStepping(pipeline.RotorCount), variant.Alphabet);
    }

    private static IRotorVariant ResolveMachineVariant(MachineDefinition definition, VariantRegistry registry)
    {
        if (definition.SourceVariantId is { } sourceId && registry.Find(sourceId) is { } source)
        {
            return source;
        }

        var firstRotor = definition.Stages.FirstOrDefault(s => s.Kind == MachineStageKind.Rotor);
        if (firstRotor?.RotorVariantId is { } rotorVariantId && registry.Find(rotorVariantId) is { } fallback)
        {
            return fallback;
        }

        throw new InvalidOperationException($"Cannot resolve a machine variant for configuration '{definition.Name}'.");
    }

    private static IRotorVariant FindVariant(VariantRegistry registry, string? variantId, string kind)
    {
        if (string.IsNullOrWhiteSpace(variantId))
        {
            throw new InvalidOperationException($"A {kind} stage is missing a variant id.");
        }

        return registry.Find(variantId)
               ?? throw new InvalidOperationException($"Unknown {kind} variant '{variantId}'.");
    }

    private static Wiring BuildPlugboard(MachineStageDefinition stage, int size)
    {
        var pairs = stage.PlugboardPairs;
        if (pairs is null || pairs.Count == 0)
        {
            return Wiring.Identity(size);
        }

        var tuplePairs = pairs.Select(p => (A: p[0], B: p[1])).ToArray();
        return Wiring.FromPairs(size, tuplePairs);
    }
}