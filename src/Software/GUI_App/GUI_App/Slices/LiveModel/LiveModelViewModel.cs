using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Models;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Live Model slice: an interactive Enigma simulator running on <c>ThePinkMile.Enigmatic.Models</c>.
/// Key presses drive the <see cref="MachineSimulator"/> (stepping + signal path with trace),
/// surfacing the lampboard output, the active signal trace and plaintext/ciphertext logs.
/// In No-Hardware mode this is the pure software model (the owner's exploded-view /
/// signal-path visualisation target); in Hardware mode the same screen will later mirror
/// the physical machine's state (rotor positions fed from the device).
/// </summary>
public sealed partial class LiveModelViewModel : ObservableObject
{
    private MachineSimulator _simulator;

    [ObservableProperty] private string _plaintextLog = string.Empty;
    [ObservableProperty] private string _ciphertextLog = string.Empty;
    [ObservableProperty] private string _litLamp = string.Empty;
    [ObservableProperty] private string _activeTrace = string.Empty;
    [ObservableProperty] private string _rotorPositions = "AAA";
    [ObservableProperty] private bool _signalTraceOn = true;
    [ObservableProperty] private bool _isExploded;
    [ObservableProperty] private string _configurationName = "Enigma I — Wehrmacht (default)";

    /// <summary>On-screen keyboard letters (A–Z).</summary>
    public IReadOnlyList<char> Keys { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

    public LiveModelViewModel() => _simulator = BuildDefaultEnigmaI();

    /// <summary>Handles one key press: step the machine, run the signal, update the display.</summary>
    public void PressKey(char key)
    {
        if (!char.IsLetter(key)) return;
        var upper = char.ToUpperInvariant(key);
        var stroke = _simulator.ExecuteKey(upper);
        PlaintextLog += upper;
        CiphertextLog += stroke.Output;
        LitLamp = stroke.Output.ToString();
        RotorPositions = new string(stroke.PositionsAfter.Select(PositionToLetter).ToArray());
        ActiveTrace = SignalTraceOn ? FormatTrace(stroke.Trace) : string.Empty;
    }

    /// <summary>Clears the logs and resets the rotors to AAA.</summary>
    public void Clear()
    {
        PlaintextLog = string.Empty;
        CiphertextLog = string.Empty;
        LitLamp = string.Empty;
        ActiveTrace = string.Empty;
        _simulator.ResetRotorPositions(0, 0, 0);
        RotorPositions = "AAA";
    }

    public void ToggleExploded() => IsExploded = !IsExploded;

    public void ToggleSignalTrace() => SignalTraceOn = !SignalTraceOn;

    /// <summary>
    /// Loads a pre-canned configuration (historical replica or custom Base64-64) as the active
    /// machine, rebuilding the simulator from its <see cref="MachineDefinition"/> via the
    /// <see cref="ConfigurationLoader"/> and resetting the logs.
    /// </summary>
    public void LoadConfiguration(MachineDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        _simulator = ConfigurationLoader.BuildSimulator(definition, VariantRegistry.CreateWithBuiltIns());
        ConfigurationName = definition.Name;
        PlaintextLog = string.Empty;
        CiphertextLog = string.Empty;
        LitLamp = string.Empty;
        ActiveTrace = string.Empty;

        var rotorCount = definition.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
        RotorPositions = new string('A', Math.Max(1, rotorCount));
    }

    private static char PositionToLetter(int position) => (char)('A' + (position % 26));

    /// <summary>
    /// Default Enigma I: rotors III/II/I (fast→slow signal order), UKW-B reflector, no
    /// plugboard (identity wiring), positions AAA, classic carry stepping.
    /// </summary>
    private static MachineSimulator BuildDefaultEnigmaI()
    {
        var variant = new Alpha26HistoricalVariant();
        var rotorIII = variant.Rotors.Single(r => r.Id == "III");
        var rotorII = variant.Rotors.Single(r => r.Id == "II");
        var rotorI = variant.Rotors.Single(r => r.Id == "I");
        var ukwB = variant.Reflectors.Single(r => r.Id == "UKW-B");

        var fast = MachineStage.RotorStage_(new RotorStage(rotorIII.Wiring, rotorIII.TurnoverIndex, 0), "III");
        var middle = MachineStage.RotorStage_(new RotorStage(rotorII.Wiring, rotorII.TurnoverIndex, 0), "II");
        var slow = MachineStage.RotorStage_(new RotorStage(rotorI.Wiring, rotorI.TurnoverIndex, 0), "I");

        var pipeline = new MachinePipeline(
        [
            MachineStage.Keyboard(),
            MachineStage.Plugboard(Wiring.Identity(26)),
            fast,
            middle,
            slow,
            MachineStage.Reflector(ukwB.Wiring),
            MachineStage.Lampboard(),
        ]);

        return new MachineSimulator(pipeline, variant.DefaultStepping(3), MachineAlphabet.Alpha26);
    }

    /// <summary>Compact signal trace: stage abbreviations and letter transitions, forward then return.</summary>
    private static string FormatTrace(IReadOnlyList<SignalHop> trace)
    {
        if (trace.Count == 0) return string.Empty;
        var sb = new StringBuilder();
        sb.Append(PositionToLetter(trace[0].From));
        foreach (var hop in trace)
        {
            sb.Append(hop.IsReturn ? " ⇐ " : " → ");
            sb.Append(Abbrev(hop.Stage, hop.RotorSlot));
            sb.Append(' ').Append(PositionToLetter(hop.From)).Append('→').Append(PositionToLetter(hop.To));
        }

        return sb.ToString();
    }

    private static string Abbrev(MachineStageKind kind, int? rotorSlot) => kind switch
    {
        MachineStageKind.Plugboard => "PB",
        MachineStageKind.Reflector => "UKW",
        MachineStageKind.Rotor => $"R{rotorSlot.GetValueOrDefault() + 1}",
        _ => kind.ToString(),
    };
}