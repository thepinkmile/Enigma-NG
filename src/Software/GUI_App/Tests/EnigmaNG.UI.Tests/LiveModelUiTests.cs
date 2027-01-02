using System.Linq;
using Avalonia.Headless.XUnit;
using ThePinkMile.Enigmatic.Models;
using ThePinkMile.Enigmatic.Slices.LiveModel;
using ThePinkMile.Enigmatic.Visualization;
using Xunit;

namespace ThePinkMile.Enigmatic.UI.Tests;

/// <summary>
/// Live Model slice tests: proves the <c>ThePinkMile.Enigmatic.Models</c> simulator is wired correctly to
/// the UI view-model (golden vector, clear/reset, view instantiation).
/// </summary>
[Trait("Slice", "LiveModel")]
[Trait("Batch", "B4")]
public class LiveModelUiTests
{
    [AvaloniaFact]
    public void LiveModel_Default_EnigmaI_Matches_Golden_Vector()
    {
        var vm = new LiveModelViewModel();
        foreach (var c in "AAAAA") vm.PressKey(c);

        Assert.Equal("AAAAA", vm.PlaintextLog);
        Assert.Equal("BDZGO", vm.CiphertextLog); // oracle-verified classic vector
        Assert.Equal("O", vm.LitLamp);
    }

    [AvaloniaFact]
    public void LiveModel_Clear_Resets_Logs_And_Rotor_Positions()
    {
        var vm = new LiveModelViewModel();
        vm.PressKey('H');
        vm.PressKey('E');
        vm.Clear();

        Assert.Equal(string.Empty, vm.PlaintextLog);
        Assert.Equal(string.Empty, vm.CiphertextLog);
        Assert.Equal("AAA", vm.RotorPositions);
    }

    [AvaloniaFact]
    public void LiveModel_Clear_Restores_Loaded_Configuration_Initial_Positions()
    {
        // Owner ruling: CLEAR must reset to the LOADED configuration's initial windows, not a
        // hardcoded "AAA" — the machine mimics every machine type, so start windows vary by
        // definition (and rotor count). A config that starts away from A catches the regression.
        var vm = new LiveModelViewModel();
        vm.LoadConfiguration(ConfigurationWithNonAInitialWindows());

        Assert.True(vm.VisualizationSupported, "the test configuration must map onto the scene");
        var initial = vm.RotorPositions;
        Assert.NotEqual("AAA", initial); // this configuration deliberately starts away from A

        // Drive the rotors off their initial windows…
        foreach (var c in "AAA") vm.PressKey(c);
        Assert.NotEqual(initial, vm.RotorPositions);

        // …then CLEAR must restore the loaded start state, not "AAA".
        vm.Clear();
        Assert.Equal(initial, vm.RotorPositions);
        Assert.Equal(string.Empty, vm.PlaintextLog);
        Assert.Equal(string.Empty, vm.CiphertextLog);
    }

    /// <summary>A scene-shaped definition (three rotors listed fastest-first + one reflector)
    /// whose initial rotor windows are deliberately away from A, so CLEAR-to-initial is
    /// observable and distinct from the old hardcoded "AAA" reset.</summary>
    private static MachineDefinition ConfigurationWithNonAInitialWindows() => new()
    {
        Id = "test-non-a-start",
        Name = "Test — non-A start windows",
        Stages =
        [
            new MachineStageDefinition { Kind = MachineStageKind.Rotor, RotorVariantId = "enigma-alpha26-historical", RotorWiringId = "III", RingSetting = 0, Position = 2 },
            new MachineStageDefinition { Kind = MachineStageKind.Rotor, RotorVariantId = "enigma-alpha26-historical", RotorWiringId = "II", RingSetting = 0, Position = 4 },
            new MachineStageDefinition { Kind = MachineStageKind.Rotor, RotorVariantId = "enigma-alpha26-historical", RotorWiringId = "I", RingSetting = 0, Position = 6 },
            new MachineStageDefinition { Kind = MachineStageKind.Reflector, ReflectorVariantId = "enigma-alpha26-historical", ReflectorWiringId = "UKW-B" },
        ],
    };

    [AvaloniaFact]
    public void LiveModel_NonLetter_Keys_Are_Ignored()
    {
        var vm = new LiveModelViewModel();
        vm.PressKey('1');
        vm.PressKey(' ');
        Assert.Equal(string.Empty, vm.PlaintextLog);
    }

    [AvaloniaFact]
    public void LiveModelView_Instantiates_With_DataContext()
    {
        var view = new LiveModelView { DataContext = new LiveModelViewModel() };
        Assert.NotNull(view.Content);
    }

    [Fact]
    public void SignalPathChain_Canonical_Order_Enters_Right_Most_Rotor_First()
    {
        // Owner-corrected canonical Enigma I chain: keyboard → plugboard → stator → rotor stack
        // entered from the right (III → II → I) → UKW-B, then back out through the same rotors.
        Assert.Equal(
            ["KEYBOARD", "PLUGBOARD", "STATOR", "ROTOR III", "ROTOR II", "ROTOR I", "UKW-B",
             "ROTOR I", "ROTOR II", "ROTOR III", "STATOR", "PLUGBOARD", "LAMPBOARD"],
            SignalPathChain.CanonicalNodes);
    }

    [Fact]
    public void SignalPathChain_Return_Runs_Through_All_Rotors_Stator_And_Plugboard()
    {
        var chain = SignalPathChain.CanonicalNodes;
        Assert.Equal("UKW-B", chain[6]); // the reflector is the turn-around point
        // IReadOnlyList<string> has no Range indexer — slice with Skip/Take (indices 7..^1).
        Assert.Equal(["ROTOR I", "ROTOR II", "ROTOR III", "STATOR", "PLUGBOARD"],
            chain.Skip(7).Take(chain.Count - 8).ToArray());
        Assert.Equal("LAMPBOARD", chain[^1]);
    }

    [Fact]
    public void SignalTraceTiming_Single_Pass_Reaches_Lamp_Then_Rests_Never_Replays()
    {
        const float cycle = 1.8f;
        var arrival = SignalTraceTiming.ArrivalSeconds(cycle);
        var previous = -1f;
        for (var t = 0f; t < arrival; t += cycle / 100f)
        {
            var fraction = SignalTraceTiming.PulseFraction(t, cycle);
            Assert.True(fraction >= previous, "The pulse must advance monotonically toward the lamp.");
            Assert.True(fraction < 1f);
            previous = fraction;
        }

        Assert.Equal(1f, SignalTraceTiming.PulseFraction(arrival, cycle));
        var holdEnd = arrival + SignalTraceTiming.HoldSeconds(cycle);
        Assert.True(SignalTraceTiming.TraceVisible(arrival - 0.01f, cycle));
        Assert.True(SignalTraceTiming.TraceVisible(holdEnd - 0.01f, cycle));
        Assert.False(SignalTraceTiming.TraceVisible(holdEnd + 0.01f, cycle),
            "The trace must rest (hide) after the lamp hold — not stay persistent.");
        // xUnit v3 has no Equal<T>(expected, actual, message) overload — assert with a message instead.
        Assert.True(SignalTraceTiming.PulseFraction(holdEnd + 5f, cycle) >= 1f - 1e-6f,
            "The single-pass pulse must never replay from the key.");
    }

    [Fact]
    public void LiveModel_Submit_Encodes_Text_And_Returns_One_Stroke_Per_Letter()
    {
        var vm = new LiveModelViewModel();
        var strokes = vm.Submit("h e3l!");

        Assert.Equal("HEL", vm.PlaintextLog);
        Assert.Equal(3, strokes.Count);
        Assert.Equal(['H', 'E', 'L'], strokes.Select(s => s.Input));

        // Parity with direct key presses (same machine state evolution).
        var direct = new LiveModelViewModel();
        foreach (var c in "HEL") direct.PressKey(c);
        Assert.Equal(direct.CiphertextLog, vm.CiphertextLog);
    }
}
