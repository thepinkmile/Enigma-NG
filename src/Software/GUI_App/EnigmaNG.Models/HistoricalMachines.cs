namespace ThePinkMile.Enigmatic.Models;

/// <summary>
/// Historical machine variants with wiring extracted from the <c>src/Data</c> content
/// library (<c>configurations/*.md</c>) — the library is the wiring source of truth; the
/// variants merely own it. Stepping approximations (where the content library documents
/// behaviour the classic carry model cannot express) are noted per variant.
/// </summary>
public static class HistoricalMachines
{
    // ---- Enigma M4 (Kriegsmarine "Shark") ------------------------------------
    // Naval rotors VI–VIII + the fixed Greek wheels Beta/Gamma + thin reflectors,
    // from configurations/enigma-m4-naval.md. The historical M4 keeps the Greek wheel
    // stationary: modelled by giving the rotor ahead of it (VI) a never-firing turnover,
    // so the classic carry chain steps the three fast rotors and leaves Beta fixed.

    /// <summary>Enigma M4 naval variant: rotors VI–VIII + Beta/Gamma, thin UKW-b/UKW-c.</summary>
    public sealed class Alpha26M4NavalVariant : IRotorVariant
    {
        public string Id => "enigma-m4-naval";
        public string Name => "Enigma M4 (Latin 26, naval)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        /// <summary>Turnover index that never fires (positions are 0–25): used for the
        /// fixed Greek wheel and for the rotor whose turnover must not step it.</summary>
        public const int NoTurnover = 26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            // Naval-exclusive rotors (double notch H+U, turnover Z+M) — Z chosen as the
            // single turnover the classic model can express; VI never fires (fixes Beta).
            new("VI", "VI", Wiring.FromCharacterMap("JPGVOUMFYQBENHZRDKASXLICTW", MachineAlphabet.Alpha26), NoTurnover),
            new("VII", "VII", Wiring.FromCharacterMap("NZJHGRCXMYSWBOUFAIVLPEKQDT", MachineAlphabet.Alpha26), 25 /* Z */),
            new("VIII", "VIII", Wiring.FromCharacterMap("FKQHTLXOCBJSPDZRAMEWNIUYGV", MachineAlphabet.Alpha26), 25 /* Z */),
            // Greek wheels (Zusatzwalzen): fixed, no notch.
            new("Beta", "Beta (thin, fixed)", Wiring.FromCharacterMap("LEYJVCNIXWPBQMDRTAKZGFUHOS", MachineAlphabet.Alpha26), NoTurnover),
            new("Gamma", "Gamma (thin, fixed)", Wiring.FromCharacterMap("FSOKANUERHMBTIYCWLQPZXVGJD", MachineAlphabet.Alpha26), NoTurnover),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-B-thin", "UKW-b (thin)", Wiring.FromCharacterMap("ENKQAUYWJICOPBLMDXZVFTHRGS", MachineAlphabet.Alpha26)),
            new("UKW-C-thin", "UKW-c (thin)", Wiring.FromCharacterMap("RDOBJNTKVEHMLFCWZAXGYIPSUQ", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Enigma M3 (Kriegsmarine three-rotor) ---------------------------------
    // From configurations/enigma-m3-naval.md: shares rotors I–V with the Army Enigma I
    // and adds the naval-exclusive rotors VI–VIII (double notch H+U); reflector UKW-B
    // (standard) or UKW-C. The double notch cannot be expressed by the classic carry
    // model — Z is chosen as the single expressible turnover, matching the M4 note.

    /// <summary>M3 naval variant: rotors I–VIII + UKW-B/UKW-C.</summary>
    public sealed class Alpha26M3NavalVariant : IRotorVariant
    {
        public string Id => "enigma-m3-naval";
        public string Name => "Enigma M3 (Latin 26, naval)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            // Army-shared rotors (identical wirings to Alpha26HistoricalVariant).
            new("I", "I", Wiring.FromCharacterMap("EKMFLGDQVZNTOWYHXUSPAIBRCJ", MachineAlphabet.Alpha26), 16 /* Q */),
            new("II", "II", Wiring.FromCharacterMap("AJDKSIRUXBLHWTMCQGZNPYFVOE", MachineAlphabet.Alpha26), 4 /* E */),
            new("III", "III", Wiring.FromCharacterMap("BDFHJLCPRTXVZNYEIWGAKMUSQO", MachineAlphabet.Alpha26), 21 /* V */),
            new("IV", "IV", Wiring.FromCharacterMap("ESOVPZJAYQUIRHXLNFTGKDCMWB", MachineAlphabet.Alpha26), 9 /* J */),
            new("V", "V", Wiring.FromCharacterMap("VZBRGITYUPSDNHLXAWMJQOFECK", MachineAlphabet.Alpha26), 25 /* Z */),
            // Naval-exclusive rotors (double notch H+U; Z as the single expressible turnover).
            new("VI", "VI", Wiring.FromCharacterMap("JPGVOUMFYQBENHZRDKASXLICTW", MachineAlphabet.Alpha26), 25 /* Z */),
            new("VII", "VII", Wiring.FromCharacterMap("NZJHGRCXMYSWBOUFAIVLPEKQDT", MachineAlphabet.Alpha26), 25 /* Z */),
            new("VIII", "VIII", Wiring.FromCharacterMap("FKQHTLXOCBJSPDZRAMEWNIUYGV", MachineAlphabet.Alpha26), 25 /* Z */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-B", "UKW-B", Wiring.FromCharacterMap("YRUHQSLDPXNGOKMIEBFZCWVJAT", MachineAlphabet.Alpha26)),
            new("UKW-C", "UKW-C", Wiring.FromCharacterMap("FVPJIAOYEDRZXWGCTKUQSBNMHL", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Enigma KD (Mil Amt intelligence link) --------------------------------
    // From configurations/enigma-kd.md (FRA machine): nine-notch rotors and a rewirable
    // UKW-D. The classic carry model expresses one turnover per rotor — the first
    // documented turnover (S) is used; the multi-notch schedule is noted, not modelled.

    /// <summary>KD variant: nine-notch rotors I–III + rewirable UKW-D (as found).</summary>
    public sealed class Alpha26KdVariant : IRotorVariant
    {
        public string Id => "enigma-kd";
        public string Name => "Enigma KD (Latin 26)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            new("I", "I", Wiring.FromCharacterMap("VEZIOJCXKYDUNTWAPLQGBHSFMR", MachineAlphabet.Alpha26), 18 /* S, first of nine */),
            new("II", "II", Wiring.FromCharacterMap("HGRBSJZETDLVPMQYCXAOKINFUW", MachineAlphabet.Alpha26), 18 /* S */),
            new("III", "III", Wiring.FromCharacterMap("NWLHXGRBYOJSAZDVTPKFQMEUIC", MachineAlphabet.Alpha26), 18 /* S */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-KD", "Rewirable UKW-D (as found on the FRA machine)",
                Wiring.FromCharacterMap("KOTVPNLMJIAGHFBEWYXCZDQSRU", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Swiss-K (Swiss Air Force service wiring) ------------------------------
    // From configurations/enigma-k-swiss.md: rewired rotors I–III with single notches
    // (exact in the classic model) and the unchanged commercial UKW. The Swiss
    // stationary-rightmost-rotor stepping anomaly is noted, not modelled.

    /// <summary>Swiss-K variant: Air Force rotors I–III + commercial UKW.</summary>
    public sealed class Alpha26SwissKVariant : IRotorVariant
    {
        public string Id => "enigma-k-swiss";
        public string Name => "Swiss-K (Latin 26, Air Force wiring)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            new("I", "I", Wiring.FromCharacterMap("PEZUOHXSCVFMTBGLRINQJWAYDK", MachineAlphabet.Alpha26), 24 /* Y */),
            new("II", "II", Wiring.FromCharacterMap("ZOUESYDKFWPCIQXHMVBLGNJRAT", MachineAlphabet.Alpha26), 4 /* E */),
            new("III", "III", Wiring.FromCharacterMap("EHRVXGAOBQUSIMZFLYNWKTPDJC", MachineAlphabet.Alpha26), 13 /* N */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-Commercial", "Commercial UKW (unchanged)",
                Wiring.FromCharacterMap("IMETCGFRAYSQBZXWLHKDVUPOJN", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Enigma T (Tirpitz, German–Japanese liaison) ---------------------------
    // From configurations/enigma-t-tirpitz.md: eight rotors, a unique non-standard ETW
    // (the only one in the Enigma family — not modelable: the pipeline has no ETW stage)
    // and a unique UKW. Five-notch schedules collapse to the first documented turnover.

    /// <summary>Tirpitz variant: rotors I–VIII + UKW-T.</summary>
    public sealed class Alpha26TirpitzVariant : IRotorVariant
    {
        public string Id => "enigma-t-tirpitz";
        public string Name => "Enigma T (Latin 26, Tirpitz)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            new("I", "I", Wiring.FromCharacterMap("KPTYUELOCVGRFQDANJMBSWHZXI", MachineAlphabet.Alpha26), 22 /* W, first of five */),
            new("II", "II", Wiring.FromCharacterMap("UPHZLWEQMTDJXCAKSOIGVBYFNR", MachineAlphabet.Alpha26), 22 /* W */),
            new("III", "III", Wiring.FromCharacterMap("QUDLYRFEKONVZAXWHMGPJBSICT", MachineAlphabet.Alpha26), 22 /* W */),
            new("IV", "IV", Wiring.FromCharacterMap("CIWTBKXNRESPFLYDAGVHQUOJZM", MachineAlphabet.Alpha26), 22 /* W */),
            new("V", "V", Wiring.FromCharacterMap("UAXGISNJBVERDYLFZWTPCKOHMQ", MachineAlphabet.Alpha26), 24 /* Y */),
            new("VI", "VI", Wiring.FromCharacterMap("XFUZGALVHCNYSEWQTDMRBKPIOJ", MachineAlphabet.Alpha26), 23 /* X */),
            new("VII", "VII", Wiring.FromCharacterMap("BJVFTXPLNAYOZIKWGDQERUCHSM", MachineAlphabet.Alpha26), 24 /* Y */),
            new("VIII", "VIII", Wiring.FromCharacterMap("YMTPNZHWKODAJXELUQVGCBISFR", MachineAlphabet.Alpha26), 23 /* X */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-T", "UKW-T (Tirpitz)", Wiring.FromCharacterMap("GEKPBTAUMOCNILJDXZYFHWVQSR", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Enigma Zählwerk A28 / Abwehr G driven UKW ----------------------------
    // From configurations/enigma-zählwerk-a28.md and enigma-g-abwehr.md (both quote the
    // same driven-UKW wiring). Gear (cogwheel) stepping with multi-position turnover is
    // approximated by the first documented turnover per rotor.

    /// <summary>Zählwerk A28 variant: cogwheel rotors I–III + the shared driven UKW.</summary>
    public sealed class Alpha26ZaehlwerkVariant : IRotorVariant
    {
        public string Id => "enigma-zaehlwerk-a28";
        public string Name => "Enigma Zählwerk A28 (Latin 26)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            new("I", "I", Wiring.FromCharacterMap("LPGSZMHAEOQKVXRFYBUTNICJDW", MachineAlphabet.Alpha26), 18 /* S */),
            new("II", "II", Wiring.FromCharacterMap("SLVGBTFXJQOHEWIRZYAMKPCNDU", MachineAlphabet.Alpha26), 18 /* S */),
            new("III", "III", Wiring.FromCharacterMap("CJGDPSHKTURAWZXFMYNQOBVLIE", MachineAlphabet.Alpha26), 20 /* U */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            // Driven UKW — settable and (historically) moving during encipherment; the
            // classic model treats it as a fixed involution. Shared with the Abwehr G.
            new("UKW-Driven", "Driven UKW (A28 / Abwehr G)", Wiring.FromCharacterMap("IMETCGFRAYSQBZXWLHKDVUPOJN", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }

    // ---- Enigma K Railway ("Rocket") ------------------------------------------
    // From configurations/enigma-k-railway.md: uniquely rewired rotors (single notches —
    // exact in the classic model) and a uniquely rewired UKW.

    /// <summary>K railway variant: rewired rotors I–III + rewired UKW.</summary>
    public sealed class Alpha26RailwayVariant : IRotorVariant
    {
        public string Id => "enigma-k-railway";
        public string Name => "Enigma K Railway (Latin 26)";
        public MachineAlphabet Alphabet => MachineAlphabet.Alpha26;

        public IReadOnlyList<RotorWiringInfo> Rotors { get; } =
        [
            new("I", "I", Wiring.FromCharacterMap("EVLPKUDJHTGSZFRABWYICOXNMQ", MachineAlphabet.Alpha26), 24 /* Y */),
            new("II", "II", Wiring.FromCharacterMap("HXMQKGJTSCZFLBERNAWYIDOVPU", MachineAlphabet.Alpha26), 4 /* E */),
            new("III", "III", Wiring.FromCharacterMap("JHDBSKYPZNMVXURECLIGQOAWTF", MachineAlphabet.Alpha26), 13 /* N */),
        ];

        public IReadOnlyList<ReflectorWiringInfo> Reflectors { get; } =
        [
            new("UKW-Railway", "Rewired UKW (Railway)", Wiring.FromCharacterMap("DNSAJQIPGEXRWBVHFLCZYOMKUT", MachineAlphabet.Alpha26)),
        ];

        public SteppingRuleSet DefaultStepping(int rotorCount) => SteppingRuleSet.HistoricalClassic(rotorCount);
    }
}