using System;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using ThePinkMile.Enigmatic.Models;
using ThePinkMile.Enigmatic.Visualization;

namespace ThePinkMile.Enigmatic.Slices.LiveModel;

/// <summary>
/// Live Model slice: an interactive Enigma simulator running on <c>ThePinkMile.Enigmatic.Models</c>
/// through the <see cref="LabMachine"/> visualization adapter, so the TinyFFR 3D scene and the
/// software model never diverge. Key presses drive the adapter's <see cref="MachineSimulator"/>
/// (stepping + signal path with trace), surfacing the lampboard output, the active signal trace
/// and plaintext/ciphertext logs. The last stroke is exposed as <see cref="LastStroke"/> for the
/// view to replay in the 3D scene.
/// In No-Hardware mode this is the pure software model; in Hardware mode the same screen will
/// later mirror the physical machine's state (rotor positions fed from the device).
/// </summary>
public sealed partial class LiveModelViewModel : ObservableObject
{
    private LabMachine _machine;

    /// <summary>Rotor window positions (signal order) the active machine started with. CLEAR
    /// restores these instead of assuming a fixed "AAA" start: the loaded configuration carries
    /// its own initial windows and the machine family's rotor count varies.</summary>
    private int[] _initialRotorPositions = [];

    [ObservableProperty] private string _plaintextLog = string.Empty;
    [ObservableProperty] private string _ciphertextLog = string.Empty;
    [ObservableProperty] private string _litLamp = string.Empty;
    [ObservableProperty] private string _activeTrace = string.Empty;
    [ObservableProperty] private string _rotorPositions = string.Empty;
    [ObservableProperty] private bool _signalTraceOn = true;
    [ObservableProperty] private bool _isExploded;
    [ObservableProperty] private string _configurationName = "Enigma I — Wehrmacht (default)";

    private double _traceSpeed = 1.0;

    /// <summary>Trace animation speed multiplier (0.25×–4×). The view scales both the 3D
    /// pulse cycle and the right-side path-box hop time by this; slower values stretch the
    /// single-pass trace so each hop can be followed.</summary>
    public double TraceSpeed
    {
        get => _traceSpeed;
        set => SetProperty(ref _traceSpeed, Math.Clamp(value, 0.25, 4.0));
    }

    /// <summary>On-screen keyboard letters (A–Z).</summary>
    public IReadOnlyList<char> Keys { get; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();

    /// <summary>The adapter-backed machine the 3D scene visualizes and the cipher runs on.</summary>
    public LabMachine Machine => _machine;

    /// <summary>Most recent stroke in scene form (rotor windows before/after + nine-hop trace),
    /// or null before the first press / after a clear.</summary>
    public KeyStroke? LastStroke { get; private set; }

    /// <summary>
    /// False when the loaded configuration could not be mapped onto the 3D scene's
    /// three-rotor / single-reflector / plugboard shape; the scene then falls back to the
    /// standard Enigma I machine and the view should say so.
    /// </summary>
    public bool VisualizationSupported { get; private set; } = true;

    public LiveModelViewModel()
    {
        _machine = new LabMachine();
        // Derive the window readout from the machine rather than hardcoding a start state.
        RotorPositions = _machine.Positions;
        CaptureInitialRotorPositions();
    }

    /// <summary>Handles one key press: step the machine, run the signal, update the display.</summary>
    public void PressKey(char key)
    {
        if (!char.IsLetter(key)) return;
        var upper = char.ToUpperInvariant(key);
        var stroke = _machine.Press(upper);
        LastStroke = stroke;
        PlaintextLog += upper;
        CiphertextLog += stroke.Output;
        LitLamp = stroke.Output.ToString();
        // Scene order (rotor I first) — the same convention as KeyStroke.Before/After and
        // the 3D scene's rotor labels (review round 2, finding #3).
        RotorPositions = _machine.Positions;
        ActiveTrace = SignalTraceOn ? FormatTrace(stroke) : string.Empty;
    }

    /// <summary>
    /// Enciphers the whole submitted text (A–Z letters only, case-insensitive) as one stroke per
    /// letter and returns those strokes in order so the view can replay them as single-pass
    /// signal traces. Returns an empty list when the text holds no letters.
    /// </summary>
    public IReadOnlyList<KeyStroke> Submit(string? text)
    {
        if (string.IsNullOrEmpty(text)) return Array.Empty<KeyStroke>();
        var strokes = new List<KeyStroke>();
        foreach (var c in text)
        {
            if (!char.IsLetter(c)) continue;
            PressKey(c);
            if (LastStroke is { } stroke) strokes.Add(stroke);
        }

        return strokes;
    }

    /// <summary>Clears the logs and resets the rotors to the loaded configuration's initial
    /// positions — not a fixed "AAA": configurations carry their own start windows and the
    /// machine family's rotor count varies.</summary>
    public void Clear()
    {
        PlaintextLog = string.Empty;
        CiphertextLog = string.Empty;
        LitLamp = string.Empty;
        ActiveTrace = string.Empty;
        LastStroke = null;
        _machine.Simulator.ResetRotorPositions(_initialRotorPositions);
        RotorPositions = _machine.Positions;
    }

    public void ToggleExploded() => IsExploded = !IsExploded;

    public void ToggleSignalTrace() => SignalTraceOn = !SignalTraceOn;

    /// <summary>
    /// Loads a pre-canned configuration (historical replica or custom Base64-64) as the active
    /// machine when it matches the 3D scene's shape — exactly three A–Z rotors, one reflector
    /// and at most one ten-pair plugboard — rebuilding the <see cref="LabMachine"/> from its
    /// <see cref="MachineDefinition"/> via the variant catalogue. Configurations outside that
    /// shape (e.g. M4 with Greek wheels) fall back to the standard Enigma I machine and set
    /// <see cref="VisualizationSupported"/> to false. Stepping uses the classic carry rules.
    /// </summary>
    public void LoadConfiguration(MachineDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        ConfigurationName = definition.Name;
        var machine = TryBuildMachine(definition);
        VisualizationSupported = machine is not null;
        _machine = machine ?? new LabMachine();
        // The freshly built machine sits at the configuration's initial windows; remember them
        // so CLEAR restores this start state instead of a hardcoded one.
        CaptureInitialRotorPositions();
        PlaintextLog = string.Empty;
        CiphertextLog = string.Empty;
        LitLamp = string.Empty;
        ActiveTrace = string.Empty;
        LastStroke = null;
        // Derive the window readout from the configured machine: a loaded configuration may
        // carry non-A initial windows (review round 2, finding #2). The hosted 3D scene is
        // only rebuilt on navigation (Loaded), so its rotor labels refresh on the next stroke.
        RotorPositions = _machine.Positions;
    }

    /// <summary>Records the machine's current rotor windows (signal order) as the start state
    /// <see cref="Clear"/> restores. Read from the live pipeline so it stays correct for any
    /// rotor count — never a hardcoded three-letter assumption.</summary>
    private void CaptureInitialRotorPositions() =>
        _initialRotorPositions = [.. _machine.Simulator.Pipeline.Rotors.Select(static r => r.Position)];

    /// <summary>
    /// Maps a definition onto the scene's machine when possible; null when the shape or the
    /// variant wiring data does not fit the three-rotor 3D visualization.
    /// </summary>
    private static LabMachine? TryBuildMachine(MachineDefinition definition)
    {
        var registry = VariantRegistry.CreateWithBuiltIns();
        var rotorStages = definition.Stages.Where(s => s.Kind == MachineStageKind.Rotor).ToList();
        var reflectorStages = definition.Stages.Where(s => s.Kind == MachineStageKind.Reflector).ToList();
        var plugboardStages = definition.Stages.Where(s => s.Kind == MachineStageKind.Plugboard).ToList();
        if (rotorStages.Count != 3 || reflectorStages.Count != 1 || plugboardStages.Count > 1) return null;

        // Scene order: definitions list stages fastest-first, the scene numbers rotor I (slow) first.
        var rotorSpecs = new RotorSpec[3];
        var positions = new char[3];
        var rings = new char[3];
        for (var j = 0; j < 3; j++)
        {
            var stage = rotorStages[j]; // signal order: j = 0 is the fastest rotor
            if (stage.RotorVariantId is not { } variantId || stage.RotorWiringId is not { } wiringId) return null;
            var variant = registry.Find(variantId);
            var wiring = variant?.Rotors.FirstOrDefault(r => r.Id == wiringId);
            if (wiring is null || wiring.Wiring.Size != 26) return null;
            var sceneIndex = 2 - j;
            rotorSpecs[sceneIndex] = new RotorSpec(wiring.Wiring, stage.TurnoverOverride ?? wiring.TurnoverIndex);
            if (stage.Position is < 0 or > 25 || stage.RingSetting is < 0 or > 25) return null;
            positions[sceneIndex] = (char)('A' + stage.Position);
            rings[sceneIndex] = (char)('A' + stage.RingSetting);
        }

        var reflectorStage = reflectorStages[0];
        if (reflectorStage.ReflectorVariantId is not { } reflectorVariantId ||
            reflectorStage.ReflectorWiringId is not { } reflectorWiringId) return null;
        var reflectorWiring = registry.Find(reflectorVariantId)?.Reflectors
            .FirstOrDefault(r => r.Id == reflectorWiringId)?.Wiring;
        if (reflectorWiring is null || reflectorWiring.Size != 26) return null;
        Reflector reflector;
        try
        {
            reflector = new Reflector(reflectorWiring);
        }
        catch (ArgumentException)
        {
            return null; // not an involution — the scene's reflector geometry cannot represent it
        }

        var machine = new LabMachine(rotorSpecs, reflector);
        var plugboard = string.Empty;
        if (plugboardStages.Count == 1 && plugboardStages[0].PlugboardPairs is { Count: > 0 } pairs)
        {
            if (pairs.Count > 10) return null;
            var used = new HashSet<int>();
            var letters = new List<string>(pairs.Count);
            foreach (var pair in pairs)
            {
                if (pair.Length != 2 || pair.Any(p => p is < 0 or > 25) || pair[0] == pair[1] ||
                    !used.Add(pair[0]) || !used.Add(pair[1])) return null;
                letters.Add($"{(char)('A' + pair[0])}{(char)('A' + pair[1])}");
            }

            plugboard = string.Join(" ", letters);
        }

        machine.Configure(new string(positions), new string(rings), plugboard);
        return machine;
    }

    private static char PositionToLetter(int position) => (char)('A' + (position % 26));

    /// <summary>Compact signal trace: stage abbreviations and letter transitions, forward then return.</summary>
    private static string FormatTrace(KeyStroke stroke)
    {
        if (stroke.Hops.Count == 0) return string.Empty;
        var sb = new StringBuilder();
        sb.Append(stroke.Input);
        foreach (var hop in stroke.Hops)
        {
            sb.Append(hop.Returning ? " ⇐ " : " → ");
            sb.Append(Abbrev(hop.Stage, hop.Rotor));
            sb.Append(' ').Append(PositionToLetter(hop.Input)).Append('→').Append(PositionToLetter(hop.Output));
        }

        return sb.ToString();
    }

    private static string Abbrev(SignalStage stage, int rotor) => stage switch
    {
        SignalStage.Plugboard => "PB",
        SignalStage.Reflector => "UKW",
        SignalStage.Rotor => $"R{3 - rotor}", // scene rotor 2 (fast) is the machine's R1
        _ => stage.ToString(),
    };
}
