using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

namespace ThePinkMile.Enigmatic.Models;

/// <summary>A rotor wiring offered by a variant: identity, display name, permutation and turnover.</summary>
/// <param name="Id">Stable wiring id within the variant (used by machine definitions).</param>
/// <param name="Name">Display name (e.g. "I", "II").</param>
/// <param name="Wiring">The rotor permutation over the variant alphabet.</param>
/// <param name="TurnoverIndex">Domain position at which the rotor's turnover triggers stepping rules.</param>
public sealed record RotorWiringInfo(string Id, string Name, Wiring Wiring, int TurnoverIndex);

/// <summary>A reflector wiring offered by a variant.</summary>
/// <param name="Id">Stable wiring id within the variant.</param>
/// <param name="Name">Display name (e.g. "UKW-B").</param>
/// <param name="Wiring">The involution permutation over the variant alphabet.</param>
public sealed record ReflectorWiringInfo(string Id, string Name, Wiring Wiring);

/// <summary>
/// The machine-component variant plugin contract. A variant owns EVERYTHING about one
/// machine family: its alphabet, its rotor wiring catalogue, its reflectors, its default
/// stepping rules and (in later milestones) its keyboard/lampboard/plugboard presentation
/// for that alphabet. Wiring data lives HERE — never in the REST API.
/// Implementations are discovered from the application's plugin directory or registered
/// built-in; new machine families (Sigaba, TypeX, future variants) are added as plugins
/// without touching core code.
/// </summary>
public interface IRotorVariant
{
    /// <summary>Stable variant id (e.g. "enigma-alpha26-historical").</summary>
    string Id { get; }

    /// <summary>Display name.</summary>
    string Name { get; }

    /// <summary>The value domain this variant operates over.</summary>
    MachineAlphabet Alphabet { get; }

    /// <summary>The variant's rotor wiring catalogue.</summary>
    IReadOnlyList<RotorWiringInfo> Rotors { get; }

    /// <summary>The variant's reflector catalogue (may be empty).</summary>
    IReadOnlyList<ReflectorWiringInfo> Reflectors { get; }

    /// <summary>Default stepping rules for a machine built from this variant with the given rotor count.</summary>
    SteppingRuleSet DefaultStepping(int rotorCount);
}

/// <summary>
/// Registry of machine-component variants: built-ins plus plug-in discovered variants.
/// Discovery loads every *.dll from a plugin directory (and its subdirectories), scans for
/// non-abstract <see cref="IRotorVariant"/> implementations and registers them; built-ins
/// win on id collision.
/// </summary>
public sealed class VariantRegistry
{
    private readonly Dictionary<string, IRotorVariant> _variants = new(StringComparer.Ordinal);

    /// <summary>All registered variants.</summary>
    public IReadOnlyCollection<IRotorVariant> All => _variants.Values;

    /// <summary>Registers a variant (built-in or plugin). First registration wins on id collision.</summary>
    public void Register(IRotorVariant variant)
    {
        ArgumentNullException.ThrowIfNull(variant);
        if (string.IsNullOrWhiteSpace(variant.Id)) throw new ArgumentException("Variant id must not be empty.", nameof(variant));
        _variants.TryAdd(variant.Id, variant);
    }

    /// <summary>Looks up a variant by id.</summary>
    public IRotorVariant? Find(string id) => _variants.GetValueOrDefault(id);

    /// <summary>
    /// Discovers plugin variants from a directory: loads each *.dll (recursively), skipping
    /// assemblies that fail to load, and registers any IRotorVariant implementations found.
    /// </summary>
    public int DiscoverFrom(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        if (!Directory.Exists(directory)) return 0;

        var added = 0;
        foreach (var dll in Directory.EnumerateFiles(directory, "*.dll", SearchOption.AllDirectories))
        {
            try
            {
                var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(dll);
                foreach (var type in assembly.GetTypes())
                {
                    if (type.IsAbstract || type.IsInterface || !typeof(IRotorVariant).IsAssignableFrom(type)) continue;
                    if (Activator.CreateInstance(type) is not IRotorVariant variant) continue;
                    var before = _variants.Count;
                    Register(variant);
                    if (_variants.Count > before) added++;
                }
            }
            catch (Exception e) when (e is BadImageFormatException or FileLoadException or InvalidOperationException)
            {
                // Not a loadable managed assembly for this runtime — skip silently (plugin dirs
                // can contain native or foreign-arch binaries).
            }
        }

        return added;
    }

    /// <summary>Creates a registry pre-loaded with the shipped built-in variants.</summary>
    public static VariantRegistry CreateWithBuiltIns()
    {
        var registry = new VariantRegistry();
        registry.Register(new Alpha26HistoricalVariant());
        registry.Register(new Numeric10Variant());
        registry.Register(new Base6464Variant());
        registry.Register(new HistoricalMachines.Alpha26M4NavalVariant());
        registry.Register(new HistoricalMachines.Alpha26M3NavalVariant());
        registry.Register(new HistoricalMachines.Alpha26KdVariant());
        registry.Register(new HistoricalMachines.Alpha26SwissKVariant());
        registry.Register(new HistoricalMachines.Alpha26TirpitzVariant());
        registry.Register(new HistoricalMachines.Alpha26ZaehlwerkVariant());
        registry.Register(new HistoricalMachines.Alpha26RailwayVariant());
        registry.Register(new SigabaEcmMark2Variant());
        return registry;
    }
}

/// <summary>
/// Classic 26-letter Enigma variant: historical rotor wirings I-V and reflectors UKW-A/B/C
/// sourced from the repository's own data (src/Data/configurations/enigma-i-Wehrmacht.md),
/// cross-checked against the CodeBreakers reference implementation. The M4 naval rotors,
/// Zählwerk A28 and K Railway wirings live in <see cref="HistoricalMachines"/>.
/// </summary>
public sealed class Alpha26HistoricalVariant : IRotorVariant
{
    public string Id => "enigma-alpha26-historical";
    public string Name => "Enigma (Latin 26, historical)";
    public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

    public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
    [
        new("I", "I", Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26), 16 /* Q */),
        new("II", "II", Wiring.FromCharacterMap("AJDKSIRUXBLHWTMCQGZNPYFVOE", MachineAlphabet.Alpha26), 4 /* E */),
        new("III", "III", Wiring.FromCharacterMap("BDFHJLCPRTXVZNYEIWGAKMUSQO", MachineAlphabet.Alpha26), 21 /* V */),
        new("IV", "IV", Wiring.FromCharacterMap("ESOVPZJAYQUIRHXLNFTGKDCMWB", MachineAlphabet.Alpha26), 9 /* J */),
        new("V", "V", Wiring.FromCharacterMap("VZBRGITYUPSDNHLXAWMJQOFECK", MachineAlphabet.Alpha26), 25 /* Z */)
    ];

    public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
    [
        new("UKW-A", "UKW-A", Wiring.FromCharacterMap("EJMZALYXVBWFCRQUONTSPIKHGD", MachineAlphabet.Alpha26)),
        new("UKW-B", "UKW-B", Wiring.FromCharacterMap("YRUHQSLDPXNGOKMIEBFZCWVJAT", MachineAlphabet.Alpha26)),
        new("UKW-C", "UKW-C", Wiring.FromCharacterMap("FVPJIAOYEDRZXWGCTKUQSBNMHL", MachineAlphabet.Alpha26))
    ];

    public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
}

/// <summary>
/// SIGABA (ECM Mark II / CSP-889) variant - structure-only catalogue. The historical maze
/// wiring patterns were never publicly released; only the rotor structure is public (US
/// Patent 6,175,625, Safford &amp; Seiler, filed 1944; verified 2027-01-01 against the
/// patent and the CSP 1100(C) Navy Operating Instructions). The identity placeholder
/// wirings below make the pre-canned SIGABA definition structurally runnable; they are
/// NOT historical wirings and must never be presented as such.
/// Encoded structure: 15 rotors in three banks of five (this variant owns the 5x26
/// control and 5x26 cipher rotors; the 5x10 stationary index wheels are owned by
/// <see cref="Numeric10Variant"/>), no reflector, paper-tape output (no lampboard).
/// Stepping (5 stepping magnets selecting any 1-4 of 5 cipher rotors per keystroke,
/// plus the control-bank cam cascade on wheels 3/4/2) is not expressible in the current
/// SteppingRuleSet schema - see <see cref="DefaultStepping"/>.
/// </summary>
public sealed class SigabaEcmMark2Variant : IRotorVariant
{
    public string Id => "sigaba-ecm-mark-2";
    public string Name => "SIGABA (ECM Mark II)";
    public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

    public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
    [
        // Control bank ("stepping maze"): 5x26, fed by 4 constant live wires
        // (CSP-889 injections F, G, H, I). Steps via the cam cascade: wheel 3 every
        // keystroke, wheel 4 via the wheel-3 cam contact, wheel 2 via both; wheels 1
        // and 5 static per message (patent boss-122 cascade; CSP 1100(C) 203(d)(2)).
        new("control-c1", "Control C1 (static per message)", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("control-c2", "Control C2 (slowest, cam-driven)", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("control-c3", "Control C3 (centre, every keystroke)", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("control-c4", "Control C4 (medium, cam-driven)", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("control-c5", "Control C5 (static per message)", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),

        // Cipher bank ("alphabet maze"): 5x26, the only bank in the message path.
        // Stepped by 5 independent stepping magnets driven by the 5 paired index
        // outputs; any 1-4 of the 5 rotors advance exactly one step per keystroke.
        new("cipher-k1", "Cipher K1", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("cipher-k2", "Cipher K2", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("cipher-k3", "Cipher K3", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("cipher-k4", "Cipher K4", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0),
        new("cipher-k5", "Cipher K5", Wiring.Identity(MachineAlphabet.Alpha26.Size), 0)
    ];

    /// <summary>SIGABA has no reflector - the message passes one way through the cipher bank.</summary>
    public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } = [];

    /// <summary>
    /// SIGABA stepping is deliberately not modelled by the classic rule engine: the real
    /// machine selects any 1-4 of 5 cipher rotors per keystroke via 5 magnets driven by the
    /// control/index chain, with a separate control-bank cam cascade. That requires the
    /// software-defined StepperController/RoutingController components (blueprint Section 6
    /// taxonomy), which the current schema cannot express yet.
    /// </summary>
    /// <exception cref="NotSupportedException">Always - see remarks.</exception>
    public SteppingRuleSet DefaultStepping(int rotorCount) =>
        throw new NotSupportedException(
            "SIGABA stepping (5 stepping magnets selecting any 1-4 of 5 cipher rotors per keystroke, plus the " +
            "control-bank cam cascade) is not expressible in the current SteppingRuleSet schema; a " +
            "StepperController/RoutingController profile is required (see ConfigurationCatalog SIGABA definition notes).");
}

/// <summary>
/// 10-numeric variant. The catalogue ships the identity wiring plus a placeholder set;
/// historical numeric machines (if any are specified by the owner) extend this plugin.
/// Also owns the stationary 10-contact index wheels of the SIGABA pre-canned definition.
/// </summary>
public sealed class Numeric10Variant : IRotorVariant
{
    public string Id => "enigma-numeric10";
    public string Name => "Enigmatic (Numeric 10)";
    public MachineAlphabet Alphabet => MachineAlphabet.Numeric10;

    public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
    [
        new("identity", "Identity", Wiring.Identity(MachineAlphabet.Numeric10.Size), 0)
    ];

    public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
    [
        new("identity", "Identity", Wiring.Identity(MachineAlphabet.Numeric10.Size))
    ];

    public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
}

/// <summary>
/// 64-character base64 variant for the owner's custom machine. The rotor catalogue is the
/// curated, top-scored slice of the owner's rotor-configuration database (33.7M 64-char
/// permutations), embedded as <c>Data\base64-rotor-slice.json</c> — variant-owned data, never
/// carried over the REST API. Reflectors are constructed 64-position involutions (no fixed
/// points). Falls back to an identity rotor if the embedded slice cannot be read.
/// </summary>
public sealed class Base6464Variant : IRotorVariant
{
    private static readonly Lazy<(IReadOnlyList<RotorWiringInfo> Rotors, IReadOnlyList<ReflectorWiringInfo> Reflectors)>
        Catalog = new(LoadCatalog);

    public string Id => "enigma-ng-base64-64";
    public string Name => "Enigmatic (Base64 64, custom)";
    public MachineAlphabet Alphabet => MachineAlphabet.Base64_64;

    public IReadOnlyList<RotorWiringInfo> Rotors => Catalog.Value.Rotors;
    public IReadOnlyList<ReflectorWiringInfo> Reflectors => Catalog.Value.Reflectors;

    public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);

    private static (IReadOnlyList<RotorWiringInfo> Rotors, IReadOnlyList<ReflectorWiringInfo> Reflectors) LoadCatalog()
    {
        var size = MachineAlphabet.Base64_64.Size;
        var rotors = new List<RotorWiringInfo>();

        try
        {
            var assembly = typeof(Base6464Variant).Assembly;
            var resourceName = assembly.GetManifestResourceNames()
                .FirstOrDefault(n => n.EndsWith("base64-rotor-slice.json", StringComparison.OrdinalIgnoreCase));

            if (resourceName is not null)
            {
                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream is not null)
                {
                    using var doc = JsonDocument.Parse(stream);
                    var index = 0;
                    foreach (var rotor in doc.RootElement.GetProperty("rotors").EnumerateArray())
                    {
                        var map = rotor.GetProperty("map").EnumerateArray().Select(e => e.GetInt32()).ToArray();
                        if (map.Length != size)
                        {
                            continue;
                        }

                        Wiring wiring;
                        try
                        {
                            wiring = new Wiring(map);
                        }
                        catch (ArgumentException)
                        {
                            // Not a valid permutation over the 64-position domain — skip.
                            continue;
                        }

                        rotors.Add(new RotorWiringInfo($"b64-{index:D3}", $"Rotor {index}", wiring, 0));
                        index++;
                    }
                }
            }
        }
        catch
        {
            rotors.Clear();
        }

        if (rotors.Count == 0)
        {
            rotors.Add(new RotorWiringInfo("identity", "Identity", Wiring.Identity(size), 0));
        }

        var reflectors = new List<ReflectorWiringInfo>
        {
            new("ukw-64-a", "UKW-64-A", BuildReflector((i, n) => (i + n / 2) % n)),
            new("ukw-64-b", "UKW-64-B", BuildReflector((i, n) => n - 1 - i)),
            new("ukw-64-c", "UKW-64-C", BuildReflector((i, n) => i % 2 == 0 ? i + 1 : i - 1)),
        };

        return (rotors, reflectors);
    }

    /// <summary>Builds a fixed-point-free involution by pairing each position with its partner.</summary>
    private static Wiring BuildReflector(Func<int, int, int> partner)
    {
        var size = MachineAlphabet.Base64_64.Size;
        var pairs = new List<(int A, int B)>();
        for (var i = 0; i < size; i++)
        {
            var p = partner(i, size);
            if (p > i)
            {
                pairs.Add((i, p));
            }
        }

        return Wiring.FromPairs(size, pairs.ToArray());
    }
}