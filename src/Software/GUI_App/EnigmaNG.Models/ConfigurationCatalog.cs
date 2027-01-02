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
    public const string SigabaVariantId = "sigaba-ecm-mark-2";

    /// <summary>Numeric-10 variant id (owns the SIGABA stationary 10-contact index wheels).</summary>
    public const string Numeric10VariantId = "enigma-numeric10";
    public const string M4VariantId = "enigma-m4-naval";
    public const string M3VariantId = "enigma-m3-naval";
    public const string KdVariantId = "enigma-kd";
    public const string SwissKVariantId = "enigma-k-swiss";
    public const string TirpitzVariantId = "enigma-t-tirpitz";
    public const string ZaehlwerkVariantId = "enigma-zaehlwerk-a28";
    public const string RailwayVariantId = "enigma-k-railway";

    /// <summary>All pre-canned configurations (historical first, then the custom set).</summary>
    public static IReadOnlyList<MachineDefinition> All { get; } = BuildAll();

    private static IReadOnlyList<MachineDefinition> BuildAll()
    {
        var configs = new List<MachineDefinition>
        {
            EnigmaIWehrmacht(),
            EnigmaM4Naval(),
            EnigmaM3Naval(),
            EnigmaGAbwehr(),
            EnigmaDCommercial(),
            EnigmaKCommercial(),
            EnigmaKd(),
            EnigmaSwissK(),
            EnigmaTirpitz(),
            EnigmaZaehlwerkA28(),
            EnigmaKRailway(),
            SigabaEcmMark2(),
        };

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

    private static MachineDefinition EnigmaM4Naval() => new()
    {
        Id = "enigma-m4-naval",
        Name = "Enigma M4 — Kriegsmarine (Shark)",
        Description = "Four-rotor U-boat Enigma: naval rotors VIII/VII/VI with the fixed Greek wheel Beta and a thin UKW-C reflector. The Greek wheel historically never steps — modelled by the slow rotor's turnover never firing.",
        SourceVariantId = M4VariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Plugboard, Label = "Plugboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M4VariantId, RotorWiringId = "VIII", Position = 0, Label = "Rotor VIII (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M4VariantId, RotorWiringId = "VII", Position = 0, Label = "Rotor VII (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M4VariantId, RotorWiringId = "VI", Position = 0, Label = "Rotor VI (slow)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M4VariantId, RotorWiringId = "Beta", Position = 0, Label = "Greek wheel Beta (fixed)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = M4VariantId, ReflectorWiringId = "UKW-C-thin", Label = "UKW-c (thin)" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaGAbwehr() => new()
    {
        Id = "enigma-g-abwehr",
        Name = "Enigma G — Abwehr (Ch. 15)",
        Description = "Three-rotor military-intelligence machine (the '11-15-17 machine'): rotors I/II/III, the driven UKW (approximated as fixed) and no plugboard.",
        SourceVariantId = HistoricalVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = HistoricalVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ZaehlwerkVariantId, ReflectorWiringId = "UKW-Driven", Label = "Driven UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaZaehlwerkA28() => new()
    {
        Id = "enigma-zaehlwerk-a28",
        Name = "Enigma Zählwerk A28",
        Description = "Cogwheel-driven counting Enigma with the driven UKW (shared with the Abwehr G). Gear stepping is approximated classically; the counter sits outside the signal path.",
        SourceVariantId = ZaehlwerkVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ZaehlwerkVariantId, ReflectorWiringId = "UKW-Driven", Label = "Driven UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaKRailway() => new()
    {
        Id = "enigma-k-railway",
        Name = "Enigma K Railway ('Rocket')",
        Description = "Reichsbahn Enigma with uniquely rewired rotors and reflector (broken by Tiltman, 25 July 1940); no plugboard; exact single-notch stepping.",
        SourceVariantId = RailwayVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = RailwayVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = RailwayVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = RailwayVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = RailwayVariantId, ReflectorWiringId = "UKW-Railway", Label = "Rewired UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaM3Naval() => new()
    {
        Id = "enigma-m3-naval",
        Name = "Enigma M3 — Kriegsmarine surface fleet",
        Description = "Three-rotor naval Enigma for surface ships and shore stations. The preset shows the naval rotors VIII/VII/VI with UKW-B; daily settings could use any three of rotors I–VIII (a naval rotor was mandatory each day).",
        SourceVariantId = M3VariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Plugboard, Label = "Plugboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M3VariantId, RotorWiringId = "VIII", Position = 0, Label = "Rotor VIII (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M3VariantId, RotorWiringId = "VII", Position = 0, Label = "Rotor VII (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = M3VariantId, RotorWiringId = "VI", Position = 0, Label = "Rotor VI (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = M3VariantId, ReflectorWiringId = "UKW-B", Label = "UKW-B" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaDCommercial() => new()
    {
        Id = "enigma-d-commercial",
        Name = "Enigma D — Commercial export",
        Description = "First Enigma with QWERTZ key order and a fully settable UKW reflector — the direct ancestor of every later military Enigma. Commercial rotors I–III with the driven UKW wiring (shared with the Zählwerk A28 / Abwehr G); no plugboard.",
        SourceVariantId = ZaehlwerkVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ZaehlwerkVariantId, ReflectorWiringId = "UKW-Driven", Label = "Driven UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaKCommercial() => new()
    {
        Id = "enigma-k-commercial",
        Name = "Enigma K — Commercial / diplomatic",
        Description = "Plugboard-less commercial Enigma sold to Austria, Spain, Italy, Sweden and Croatia; broken by Dilly Knox and Mavis Lever in the Spanish Civil War. Standard commercial rotors I–III with the commercial UKW wiring; no plugboard.",
        SourceVariantId = ZaehlwerkVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = ZaehlwerkVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = ZaehlwerkVariantId, ReflectorWiringId = "UKW-Driven", Label = "Commercial UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaKd() => new()
    {
        Id = "enigma-kd",
        Name = "Enigma KD — Mil Amt intelligence link",
        Description = "Enigma K variant with field-rewirable UKW-D and nine-notch rotors, used on the Berlin–Madrid–Lisbon intelligence link. No plugboard; the multi-notch stepping schedule is approximated by the first documented turnover.",
        SourceVariantId = KdVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = KdVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = KdVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = KdVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = KdVariantId, ReflectorWiringId = "UKW-KD", Label = "Rewirable UKW-D" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaSwissK() => new()
    {
        Id = "enigma-k-swiss",
        Name = "Swiss-K — Swiss Air Force wiring",
        Description = "Swiss-modified Enigma K with rewired rotors, used by the Swiss Army, Air Force and Foreign Ministry; broken by Bletchley Park and France. This pipeline carries the only known service wiring (Air Force); the Swiss stationary-rightmost-rotor stepping anomaly is noted, not modelled. No plugboard.",
        SourceVariantId = SwissKVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SwissKVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SwissKVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II (middle)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SwissKVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = SwissKVariantId, ReflectorWiringId = "UKW-Commercial", Label = "Commercial UKW" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    private static MachineDefinition EnigmaTirpitz() => new()
    {
        Id = "enigma-t-tirpitz",
        Name = "Enigma T (Tirpitz) — German–Japanese liaison",
        Description = "Eight-rotor Enigma with a unique non-standard ETW — the only Enigma used by two Axis powers. No plugboard; the unique ETW has no pipeline stage, and the five-notch schedules collapse to the first documented turnover.",
        SourceVariantId = TirpitzVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "I", Position = 0, Label = "Rotor I (fast)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "II", Position = 0, Label = "Rotor II" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "III", Position = 0, Label = "Rotor III" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "IV", Position = 0, Label = "Rotor IV" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "V", Position = 0, Label = "Rotor V" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "VI", Position = 0, Label = "Rotor VI" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "VII", Position = 0, Label = "Rotor VII" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = TirpitzVariantId, RotorWiringId = "VIII", Position = 0, Label = "Rotor VIII (slow)" },
            new() { Kind = MachineStageKind.Reflector, ReflectorVariantId = TirpitzVariantId, ReflectorWiringId = "UKW-T", Label = "UKW-T" },
            new() { Kind = MachineStageKind.Lampboard, Label = "Lampboard" },
        ],
    };

    /// <summary>
    /// SIGABA (ECM Mark II, CSP-889) - recreated 2027-01-01 from verified research (US
    /// Patent 6,175,625 + CSP 1100(C) Navy Operating Instructions, 1944; corroborated by the
    /// Pekelney/Lasry/SigabaMK2 open-source implementations). Encodes the historical
    /// topology: control bank 5x26 fed by 4 constant live wires (F, G, H, I), stationary
    /// index bank 5x10, cipher bank 5x26 stepped by 5 magnets (any 1-4 of 5 per keystroke),
    /// no reflector, no plugboard, tape output. Model limitations (documented, not silently
    /// encoded): the wiring stages are structural placeholders (historical maze wirings are
    /// unpublished); historically the message crossed the cipher bank only, while this linear
    /// definition lays out the control - index - cipher chain in signal order for the
    /// workbench; and the magnet/cascade stepping needs the StepperController/
    /// RoutingController extensions from the blueprint Section 6 taxonomy - see
    /// <see cref="SigabaEcmMark2Variant.DefaultStepping"/>.
    /// </summary>
    private static MachineDefinition SigabaEcmMark2() => new()
    {
        Id = "sigaba",
        Name = "SIGABA (ECM Mark II / CSP-889)",
        Description =
            "US strategic cipher machine, verified 2027-01-01 against US Patent 6,175,625 and the CSP 1100(C) " +
            "Navy Operating Instructions (1944). 15 rotors in three banks of five: the control bank (5x26) is fed " +
            "by 4 constant live wires (CSP-889: F, G, H, I) and steps by a cam cascade (wheel 3 every keystroke, " +
            "wheel 4 via the wheel-3 cam contact, wheel 2 via both; wheels 1 and 5 static per message); its 26 " +
            "output paths are hardwired into 9 leads feeding 9 of the 10 stationary index-wheel paths (5x10, set " +
            "manually, never stepped); the index outputs are paired {0,9},{1,2},{3,4},{5,6},{7,8} into 5 stepping " +
            "magnet leads that advance any 1-4 of the 5 cipher rotors (5x26) exactly one step per keystroke. " +
            "No reflector, no plugboard, no lampboard - output is paper tape. Rotor stages here are structural " +
            "placeholders: the historical maze wirings were never published. Historically the message crossed the " +
            "cipher bank only; this linear pipeline shows the control - index - cipher chain in signal order, and " +
            "faithful magnet/cascade stepping awaits the software-defined StepperController/RoutingController " +
            "components (blueprint Section 6).",
        SourceVariantId = SigabaVariantId,
        Stages =
        [
            new() { Kind = MachineStageKind.Keyboard, Label = "Keyboard" },

            // Control bank ("stepping maze") - 4 live-wire inputs, cam-cascade stepped.
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "control-c1", Position = 0, Label = "Control C1 (static per message)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "control-c2", Position = 0, Label = "Control C2 (slowest, cam-driven)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "control-c3", Position = 0, Label = "Control C3 (centre, every keystroke)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "control-c4", Position = 0, Label = "Control C4 (medium, cam-driven)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "control-c5", Position = 0, Label = "Control C5 (static per message)" },

            // Index bank - stationary 10-contact wheels (numeric-10 domain), manual set.
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = Numeric10VariantId, RotorWiringId = "identity", Position = 0, Label = "Index I1 (static, manual)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = Numeric10VariantId, RotorWiringId = "identity", Position = 0, Label = "Index I2 (static, manual)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = Numeric10VariantId, RotorWiringId = "identity", Position = 0, Label = "Index I3 (static, manual)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = Numeric10VariantId, RotorWiringId = "identity", Position = 0, Label = "Index I4 (static, manual)" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = Numeric10VariantId, RotorWiringId = "identity", Position = 0, Label = "Index I5 (static, manual)" },

            // Cipher bank ("alphabet maze") - the only bank in the message path.
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "cipher-k1", Position = 0, Label = "Cipher K1" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "cipher-k2", Position = 0, Label = "Cipher K2" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "cipher-k3", Position = 0, Label = "Cipher K3" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "cipher-k4", Position = 0, Label = "Cipher K4" },
            new() { Kind = MachineStageKind.Rotor, RotorVariantId = SigabaVariantId, RotorWiringId = "cipher-k5", Position = 0, Label = "Cipher K5" },

            // SIGABA has no lampboard - output is printed paper tape. The pipeline schema
            // requires a Lampboard endpoint; it stands in for the printer here (model
            // extension proposed: a Printer/TapeOutput stage kind).
            new() { Kind = MachineStageKind.Lampboard, Label = "Printer (paper tape - no lampboard)" },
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