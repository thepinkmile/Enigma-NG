namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Golden-data integrity tests for <see cref="ConfigurationCatalog"/> (TASK_LOG/MUTATION_TESTING.md
/// survivor triage: catalog/description string data was the top untested class). Every canned
/// configuration's Id, Name, Description, source variant and full stage list (kinds, wiring ids,
/// labels) is pinned, as are the ten custom Base64-64 specs (rotor count, reflector, dual flag,
/// generated id, labels). A mutation of any catalog string or spec value fails here.
/// </summary>
public sealed class CatalogDataIntegrityTests
{
    private const string Hist = "enigma-alpha26-historical";

    /// <summary>Encodes a stage list to a comparable signature string.</summary>
    private static string Signature(IReadOnlyList<MachineStageDefinition> stages) =>
        string.Join(";", stages.Select(s => s.Kind switch
        {
            MachineStageKind.Keyboard => $"K|{s.Label}",
            MachineStageKind.Lampboard => $"L|{s.Label}",
            MachineStageKind.Plugboard => $"P|{s.Label}",
            MachineStageKind.Rotor => $"R|{s.RotorVariantId}/{s.RotorWiringId}|{s.Label}",
            MachineStageKind.Reflector => $"F|{s.ReflectorVariantId}/{s.ReflectorWiringId}|{s.Label}",
            _ => "?",
        }));

    public static TheoryData<string, string, string, string, string> HistoricalDefinitions => new()
    {
        {
            "enigma-i-wehrmacht",
            "Enigma I — Wehrmacht / Luftwaffe",
            "The standard three-rotor military machine: rotors III/II/I, a UKW-B reflector and plugboard.",
            Hist,
            "K|Keyboard;P|Plugboard;R|enigma-alpha26-historical/III|Rotor III (fast);" +
            "R|enigma-alpha26-historical/II|Rotor II (middle);R|enigma-alpha26-historical/I|Rotor I (slow);" +
            "F|enigma-alpha26-historical/UKW-B|UKW-B;L|Lampboard"
        },
        {
            "enigma-m4-naval",
            "Enigma M4 — Kriegsmarine (Shark)",
            "Four-rotor U-boat Enigma: naval rotors VIII/VII/VI with the fixed Greek wheel Beta and a thin UKW-C reflector. The Greek wheel historically never steps — modelled by the slow rotor's turnover never firing.",
            "enigma-m4-naval",
            "K|Keyboard;P|Plugboard;R|enigma-m4-naval/VIII|Rotor VIII (fast);R|enigma-m4-naval/VII|Rotor VII (middle);" +
            "R|enigma-m4-naval/VI|Rotor VI (slow);R|enigma-m4-naval/Beta|Greek wheel Beta (fixed);" +
            "F|enigma-m4-naval/UKW-C-thin|UKW-c (thin);L|Lampboard"
        },
        {
            "enigma-m3-naval",
            "Enigma M3 — Kriegsmarine surface fleet",
            "Three-rotor naval Enigma for surface ships and shore stations. The preset shows the naval rotors VIII/VII/VI with UKW-B; daily settings could use any three of rotors I–VIII (a naval rotor was mandatory each day).",
            "enigma-m3-naval",
            "K|Keyboard;P|Plugboard;R|enigma-m3-naval/VIII|Rotor VIII (fast);R|enigma-m3-naval/VII|Rotor VII (middle);" +
            "R|enigma-m3-naval/VI|Rotor VI (slow);F|enigma-m3-naval/UKW-B|UKW-B;L|Lampboard"
        },
        {
            "enigma-g-abwehr",
            "Enigma G — Abwehr (Ch. 15)",
            "Three-rotor military-intelligence machine (the '11-15-17 machine'): rotors I/II/III, the driven UKW (approximated as fixed) and no plugboard.",
            Hist,
            "K|Keyboard;R|enigma-alpha26-historical/I|Rotor I (fast);R|enigma-alpha26-historical/II|Rotor II (middle);" +
            "R|enigma-alpha26-historical/III|Rotor III (slow);F|enigma-zaehlwerk-a28/UKW-Driven|Driven UKW;L|Lampboard"
        },
        {
            "enigma-d-commercial",
            "Enigma D — Commercial export",
            "First Enigma with QWERTZ key order and a fully settable UKW reflector — the direct ancestor of every later military Enigma. Commercial rotors I–III with the driven UKW wiring (shared with the Zählwerk A28 / Abwehr G); no plugboard.",
            "enigma-zaehlwerk-a28",
            "K|Keyboard;R|enigma-zaehlwerk-a28/I|Rotor I (fast);R|enigma-zaehlwerk-a28/II|Rotor II (middle);" +
            "R|enigma-zaehlwerk-a28/III|Rotor III (slow);F|enigma-zaehlwerk-a28/UKW-Driven|Driven UKW;L|Lampboard"
        },
        {
            "enigma-k-commercial",
            "Enigma K — Commercial / diplomatic",
            "Plugboard-less commercial Enigma sold to Austria, Spain, Italy, Sweden and Croatia; broken by Dilly Knox and Mavis Lever in the Spanish Civil War. Standard commercial rotors I–III with the commercial UKW wiring; no plugboard.",
            "enigma-zaehlwerk-a28",
            "K|Keyboard;R|enigma-zaehlwerk-a28/I|Rotor I (fast);R|enigma-zaehlwerk-a28/II|Rotor II (middle);" +
            "R|enigma-zaehlwerk-a28/III|Rotor III (slow);F|enigma-zaehlwerk-a28/UKW-Driven|Commercial UKW;L|Lampboard"
        },
        {
            "enigma-kd",
            "Enigma KD — Mil Amt intelligence link",
            "Enigma K variant with field-rewirable UKW-D and nine-notch rotors, used on the Berlin–Madrid–Lisbon intelligence link. No plugboard; the multi-notch stepping schedule is approximated by the first documented turnover.",
            "enigma-kd",
            "K|Keyboard;R|enigma-kd/I|Rotor I (fast);R|enigma-kd/II|Rotor II (middle);R|enigma-kd/III|Rotor III (slow);" +
            "F|enigma-kd/UKW-KD|Rewirable UKW-D;L|Lampboard"
        },
        {
            "enigma-k-swiss",
            "Swiss-K — Swiss Air Force wiring",
            "Swiss-modified Enigma K with rewired rotors, used by the Swiss Army, Air Force and Foreign Ministry; broken by Bletchley Park and France. This pipeline carries the only known service wiring (Air Force); the Swiss stationary-rightmost-rotor stepping anomaly is noted, not modelled. No plugboard.",
            "enigma-k-swiss",
            "K|Keyboard;R|enigma-k-swiss/I|Rotor I (fast);R|enigma-k-swiss/II|Rotor II (middle);R|enigma-k-swiss/III|Rotor III (slow);" +
            "F|enigma-k-swiss/UKW-Commercial|Commercial UKW;L|Lampboard"
        },
        {
            "enigma-t-tirpitz",
            "Enigma T (Tirpitz) — German–Japanese liaison",
            "Eight-rotor Enigma with a unique non-standard ETW — the only Enigma used by two Axis powers. No plugboard; the unique ETW has no pipeline stage, and the five-notch schedules collapse to the first documented turnover.",
            "enigma-t-tirpitz",
            "K|Keyboard;R|enigma-t-tirpitz/I|Rotor I (fast);R|enigma-t-tirpitz/II|Rotor II;R|enigma-t-tirpitz/III|Rotor III;" +
            "R|enigma-t-tirpitz/IV|Rotor IV;R|enigma-t-tirpitz/V|Rotor V;R|enigma-t-tirpitz/VI|Rotor VI;" +
            "R|enigma-t-tirpitz/VII|Rotor VII;R|enigma-t-tirpitz/VIII|Rotor VIII (slow);" +
            "F|enigma-t-tirpitz/UKW-T|UKW-T;L|Lampboard"
        },
        {
            "enigma-zaehlwerk-a28",
            "Enigma Zählwerk A28",
            "Cogwheel-driven counting Enigma with the driven UKW (shared with the Abwehr G). Gear stepping is approximated classically; the counter sits outside the signal path.",
            "enigma-zaehlwerk-a28",
            "K|Keyboard;R|enigma-zaehlwerk-a28/I|Rotor I (fast);R|enigma-zaehlwerk-a28/II|Rotor II (middle);" +
            "R|enigma-zaehlwerk-a28/III|Rotor III (slow);F|enigma-zaehlwerk-a28/UKW-Driven|Driven UKW;L|Lampboard"
        },
        {
            "enigma-k-railway",
            "Enigma K Railway ('Rocket')",
            "Reichsbahn Enigma with uniquely rewired rotors and reflector (broken by Tiltman, 25 July 1940); no plugboard; exact single-notch stepping.",
            "enigma-k-railway",
            "K|Keyboard;R|enigma-k-railway/I|Rotor I (fast);R|enigma-k-railway/II|Rotor II (middle);" +
            "R|enigma-k-railway/III|Rotor III (slow);F|enigma-k-railway/UKW-Railway|Rewired UKW;L|Lampboard"
        },
    };

    [Theory]
    [MemberData(nameof(HistoricalDefinitions))]
    public void Historical_Definition_Pins_Id_Name_Description_Variant_And_Stages(
        string id, string name, string description, string sourceVariantId, string stageSignature)
    {
        var def = ConfigurationCatalog.All.Single(d => d.Id == id);
        Assert.Equal(name, def.Name);
        Assert.Equal(description, def.Description);
        Assert.Equal(sourceVariantId, def.SourceVariantId);
        Assert.Equal(stageSignature, Signature(def.Stages));
    }

    /// <summary>The ten custom Base64-64 specs: (rotorCount, reflectorId, dual, name, description).</summary>
    private static readonly (int Rotors, string Reflector, bool Dual, string Name, string Desc)[] CustomSpecs =
    [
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
    ];

    [Fact]
    public void Custom_Specs_Pin_Name_Description_Rotor_Count_Reflector_Dual_Flag_And_Exact_Id()
    {
        var custom = ConfigurationCatalog.All
            .Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId)
            .ToList();
        Assert.Equal(CustomSpecs.Length, custom.Count);

        for (var specIndex = 0; specIndex < custom.Count; specIndex++)
        {
            var def = custom[specIndex];
            var (rotorCount, reflectorId, dual, name, description) = CustomSpecs[specIndex];

            Assert.Equal(name, def.Name);
            Assert.Equal(description, def.Description);
            Assert.Equal(rotorCount, def.Stages.Count(s => s.Kind == MachineStageKind.Rotor));
            Assert.Equal(dual ? 2 : 1, def.Stages.Count(s => s.Kind == MachineStageKind.Plugboard));
            Assert.Equal(reflectorId, def.Stages.Single(s => s.Kind == MachineStageKind.Reflector).ReflectorWiringId);

            // Exact generated id, including the conditional "-dual" segment and spec index.
            Assert.Equal($"base64-64-{rotorCount}-{reflectorId}{(dual ? "-dual" : "")}-{specIndex}", def.Id);
        }
    }

    [Fact]
    public void Custom_Stages_Carry_The_Expected_Labels_And_Ordering()
    {
        foreach (var def in ConfigurationCatalog.All.Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId))
        {
            var kinds = def.Stages.Select(s => s.Kind).ToList();

            // Keyboard, plugboard pass(es), rotors..., reflector, lampboard.
            Assert.Equal(MachineStageKind.Keyboard, kinds[0]);
            Assert.Equal(MachineStageKind.Lampboard, kinds[^1]);
            Assert.Equal("Keyboard", def.Stages[0].Label);
            Assert.Equal("Lampboard", def.Stages[^1].Label);
            Assert.Equal("Reflector", def.Stages[^2].Label);

            var plugLabels = def.Stages.Where(s => s.Kind == MachineStageKind.Plugboard).Select(s => s.Label).ToList();
            Assert.Equal("Plugboard pass 1", plugLabels[0]);
            if (plugLabels.Count == 2) Assert.Equal("Plugboard pass 2", plugLabels[1]);

            var rotorCount = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            var rotorLabels = def.Stages.Where(s => s.Kind == MachineStageKind.Rotor).Select(s => s.Label).ToList();
            Assert.Equal(Enumerable.Range(1, rotorCount).Select(i => $"Rotor {i}"), rotorLabels);
            Assert.All(def.Stages.Where(s => s.Kind == MachineStageKind.Rotor),
                s => Assert.Equal(ConfigurationCatalog.CustomVariantId, s.RotorVariantId));
        }
    }

    [Fact]
    public void Custom_Configurations_Draw_Contiguous_Offset_Windows_Of_The_Rotor_Catalogue()
    {
        // The catalogue documents per-configuration rotor-window offsets so each custom
        // config draws a different slice. Pin the window contract: config i uses
        // rotorIds[(i * 13) % max(1, count - rotorCount)] .. + rotorCount - 1.
        var variant = new Base6464Variant();
        var rotorIds = variant.Rotors.Select(r => r.Id).ToList();

        var customs = ConfigurationCatalog.All
            .Where(d => d.SourceVariantId == ConfigurationCatalog.CustomVariantId)
            .ToList();

        for (var specIndex = 0; specIndex < customs.Count; specIndex++)
        {
            var def = customs[specIndex];
            var rotorCount = def.Stages.Count(s => s.Kind == MachineStageKind.Rotor);
            var span = Math.Max(1, rotorIds.Count - rotorCount);
            var offset = (specIndex * 13) % span;
            var expected = rotorIds.Skip(offset).Take(rotorCount).ToArray();
            var actual = def.Stages.Where(s => s.Kind == MachineStageKind.Rotor).Select(s => s.RotorWiringId).ToArray();
            Assert.Equal(expected, actual);
        }
    }

    [Fact]
    public void Catalog_Order_Is_Historical_First_Then_Custom()
    {
        var all = ConfigurationCatalog.All;
        Assert.Equal(22, all.Count);
        Assert.Equal(11, all.Take(11).Count(d => d.SourceVariantId != ConfigurationCatalog.CustomVariantId));
        // SIGABA (verified recreation, 2027-01-01) sits between the historical block and the custom block.
        Assert.Equal("sigaba", all[11].Id);
        Assert.Equal(ConfigurationCatalog.SigabaVariantId, all[11].SourceVariantId);
        Assert.All(all.Skip(12), d => Assert.Equal(ConfigurationCatalog.CustomVariantId, d.SourceVariantId));
        Assert.Equal("enigma-i-wehrmacht", all[0].Id);
    }

    [Fact]
    public void Variant_Id_Constants_Match_The_Catalog_Ids()
    {
        Assert.Equal("enigma-alpha26-historical", ConfigurationCatalog.HistoricalVariantId);
        Assert.Equal("enigma-ng-base64-64", ConfigurationCatalog.CustomVariantId);
        Assert.Equal("enigma-m4-naval", ConfigurationCatalog.M4VariantId);
        Assert.Equal("enigma-m3-naval", ConfigurationCatalog.M3VariantId);
        Assert.Equal("enigma-kd", ConfigurationCatalog.KdVariantId);
        Assert.Equal("enigma-k-swiss", ConfigurationCatalog.SwissKVariantId);
        Assert.Equal("enigma-t-tirpitz", ConfigurationCatalog.TirpitzVariantId);
        Assert.Equal("enigma-zaehlwerk-a28", ConfigurationCatalog.ZaehlwerkVariantId);
        Assert.Equal("enigma-k-railway", ConfigurationCatalog.RailwayVariantId);

        var ids = ConfigurationCatalog.All.Select(d => d.Id).ToList();
        Assert.Equal(ids.Count, ids.Distinct().Count()); // unique ids
    }

    [Fact]
    public void MachineDefinition_Defaults_Are_Empty_Strings()
    {
        var def = new MachineDefinition();
        Assert.Equal("", def.Id);
        Assert.Equal("", def.Name);
        Assert.Equal("", def.Description);
        Assert.Null(def.SourceVariantId);
        Assert.Null(def.Stepping);
    }
}