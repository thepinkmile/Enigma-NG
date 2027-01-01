using System.Linq;
using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Controls;
using ThePinkMile.Enigmatic.Models;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Pins the Configurations-slice signal diagram: after the reflector the chain must return
/// through the same rotors (and any plugboard pass) in reverse before reaching the lampboard
/// — never a direct reflector → lampboard link. Mirrors the return pass the MachineSimulator
/// executes, per owner directive (2026-12-30).
/// </summary>
[Trait("Slice", "LiveModel")]
[Trait("Batch", "B4")]
public sealed class StageChainTests
{
    private static string Label(StageChain.ChainNode node) => node.Stage.Label ?? node.Stage.Kind.ToString();

    [AvaloniaFact]
    public void EnigmaI_ReturnsThroughRotorsAndPlugboard_BeforeLampboard()
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == "enigma-i-wehrmacht");
        var order = StageChain.BuildSignalOrder(definition.Stages);
        var labels = order.Select(Label).ToList();

        Assert.Equal("Keyboard", labels[0]);
        Assert.Equal("Lampboard", labels[^1]);

        // Everything between the reflector and the lampboard must be return traversals.
        var reflectorAt = labels.IndexOf("UKW-B");
        var between = order.Skip(reflectorAt + 1).Take(labels.Count - reflectorAt - 2).ToList();
        Assert.All(between, n => Assert.True(n.IsReturn));
        Assert.Equal(
            new[] { "↩ Rotor I (slow)", "↩ Rotor II (middle)", "↩ Rotor III (fast)", "↩ Plugboard" },
            between.Select(n => "↩ " + Label(n)).ToList());

        // Rotors return in exact reverse of the forward pass.
        var forwardRotors = order.Where(n => !n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor)
            .Select(Label).ToList();
        var returnRotors = order.Where(n => n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor)
            .Select(Label).ToList();
        Assert.Equal(3, forwardRotors.Count);
        // Enumerable.Reverse: List<T>.Reverse() is void and would shadow the LINQ extension.
        Assert.Equal(Enumerable.Reverse(forwardRotors).ToList(), returnRotors);
    }

    [AvaloniaFact]
    public void M4_ReturnIncludesGreekWheel_AndMatchesRotorCount()
    {
        var definition = ConfigurationCatalog.All.Single(d => d.Id == "enigma-m4-naval");
        var order = StageChain.BuildSignalOrder(definition.Stages);

        var forwardRotors = order.Where(n => !n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor).ToList();
        var returnRotors = order.Where(n => n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor).ToList();
        Assert.Equal(4, forwardRotors.Count); // VIII, VII, VI, Beta
        Assert.Equal(forwardRotors.Count, returnRotors.Count);
        Assert.Contains(returnRotors, n => Label(n) == "Greek wheel Beta (fixed)");
        Assert.Equal("Lampboard", Label(order[^1]));
    }

    [AvaloniaFact]
    public void CustomThirtyRotor_HasThirtyForwardAndThirtyReturnRotorChips()
    {
        var definition = ConfigurationCatalog.All
            .Single(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId && d.Name.EndsWith("Full Thirty"));
        var order = StageChain.BuildSignalOrder(definition.Stages);

        Assert.Equal(30, order.Count(n => !n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor));
        Assert.Equal(30, order.Count(n => n.IsReturn && n.Stage.Kind == MachineStageKind.Rotor));
        Assert.Equal("Lampboard", Label(order[^1]));
    }

    [AvaloniaFact]
    public void EveryCatalogConfig_NeverLinksReflectorStraightToLampboard()
    {
        foreach (var definition in ConfigurationCatalog.All)
        {
            var order = StageChain.BuildSignalOrder(definition.Stages);
            var reflectorAt = -1;
            for (var i = 0; i < order.Count; i++)
            {
                if (order[i].Stage.Kind == MachineStageKind.Reflector)
                {
                    reflectorAt = i;
                    break;
                }
            }

            if (reflectorAt < 0)
            {
                continue;
            }

            // The chip after the reflector must be a return traversal, never the lampboard.
            var after = order[reflectorAt + 1];
            Assert.True(after.IsReturn);
            Assert.NotEqual(MachineStageKind.Lampboard, after.Stage.Kind);
            Assert.Equal("Lampboard", Label(order[^1]));
        }
    }
}
