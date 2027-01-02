namespace ThePinkMile.Enigmatic.Models.Tests;

/// <summary>
/// Golden-data integrity tests for the built-in variant catalogues and alphabets
/// (TASK_LOG/MUTATION_TESTING.md survivor triage: variant Name / rotor Id+Name /
/// reflector Id+Name strings and alphabet Id/Name/Characters were untested string data).
/// Every shipped variant's identity, rotor catalogue (id, display name, turnover, exact
/// wiring character map) and reflector catalogue is pinned here.
/// </summary>
public sealed class VariantDataIntegrityTests
{
    private static VariantRegistry Registry => VariantRegistry.CreateWithBuiltIns();

    /// <summary>(variantId, variantName, alphabetId, rotorSignature, reflectorSignature).
    /// Rotor signature: "id|name|turnover|map;" per rotor. Reflector: "id|name|map;" per reflector.</summary>
    public static TheoryData<string, string, string, string, string> VariantCatalogues => new()
    {
        {
            "enigma-alpha26-historical", "Enigma (Latin 26, historical)", "alpha-26",
            "I|I|16|EKMFLGDQVZNTOWYHXUSPAIBRCJ;" +
            "II|II|4|AJDKSIRUXBLHWTMCQGZNPYFVOE;" +
            "III|III|21|BDFHJLCPRTXVZNYEIWGAKMUSQO;" +
            "IV|IV|9|ESOVPZJAYQUIRHXLNFTGKDCMWB;" +
            "V|V|25|VZBRGITYUPSDNHLXAWMJQOFECK;",
            "UKW-A|UKW-A|EJMZALYXVBWFCRQUONTSPIKHGD;" +
            "UKW-B|UKW-B|YRUHQSLDPXNGOKMIEBFZCWVJAT;" +
            "UKW-C|UKW-C|FVPJIAOYEDRZXWGCTKUQSBNMHL;"
        },
        {
            "enigma-numeric10", "Enigmatic (Numeric 10)", "numeric-10",
            "identity|Identity|0|0123456789;",
            "identity|Identity|0123456789;"
        },
        {
            "enigma-m4-naval", "Enigma M4 (Latin 26, naval)", "alpha-26",
            "VI|VI|26|JPGVOUMFYQBENHZRDKASXLICTW;" +
            "VII|VII|25|NZJHGRCXMYSWBOUFAIVLPEKQDT;" +
            "VIII|VIII|25|FKQHTLXOCBJSPDZRAMEWNIUYGV;" +
            "Beta|Beta (thin, fixed)|26|LEYJVCNIXWPBQMDRTAKZGFUHOS;" +
            "Gamma|Gamma (thin, fixed)|26|FSOKANUERHMBTIYCWLQPZXVGJD;",
            "UKW-B-thin|UKW-b (thin)|ENKQAUYWJICOPBLMDXZVFTHRGS;" +
            "UKW-C-thin|UKW-c (thin)|RDOBJNTKVEHMLFCWZAXGYIPSUQ;"
        },
        {
            "enigma-m3-naval", "Enigma M3 (Latin 26, naval)", "alpha-26",
            "I|I|16|EKMFLGDQVZNTOWYHXUSPAIBRCJ;" +
            "II|II|4|AJDKSIRUXBLHWTMCQGZNPYFVOE;" +
            "III|III|21|BDFHJLCPRTXVZNYEIWGAKMUSQO;" +
            "IV|IV|9|ESOVPZJAYQUIRHXLNFTGKDCMWB;" +
            "V|V|25|VZBRGITYUPSDNHLXAWMJQOFECK;" +
            "VI|VI|25|JPGVOUMFYQBENHZRDKASXLICTW;" +
            "VII|VII|25|NZJHGRCXMYSWBOUFAIVLPEKQDT;" +
            "VIII|VIII|25|FKQHTLXOCBJSPDZRAMEWNIUYGV;",
            "UKW-B|UKW-B|YRUHQSLDPXNGOKMIEBFZCWVJAT;" +
            "UKW-C|UKW-C|FVPJIAOYEDRZXWGCTKUQSBNMHL;"
        },
        {
            "enigma-kd", "Enigma KD (Latin 26)", "alpha-26",
            "I|I|18|VEZIOJCXKYDUNTWAPLQGBHSFMR;" +
            "II|II|18|HGRBSJZETDLVPMQYCXAOKINFUW;" +
            "III|III|18|NWLHXGRBYOJSAZDVTPKFQMEUIC;",
            "UKW-KD|Rewirable UKW-D (as found on the FRA machine)|KOTVPNLMJIAGHFBEWYXCZDQSRU;"
        },
        {
            "enigma-k-swiss", "Swiss-K (Latin 26, Air Force wiring)", "alpha-26",
            "I|I|24|PEZUOHXSCVFMTBGLRINQJWAYDK;" +
            "II|II|4|ZOUESYDKFWPCIQXHMVBLGNJRAT;" +
            "III|III|13|EHRVXGAOBQUSIMZFLYNWKTPDJC;",
            "UKW-Commercial|Commercial UKW (unchanged)|IMETCGFRAYSQBZXWLHKDVUPOJN;"
        },
        {
            "enigma-t-tirpitz", "Enigma T (Latin 26, Tirpitz)", "alpha-26",
            "I|I|22|KPTYUELOCVGRFQDANJMBSWHZXI;" +
            "II|II|22|UPHZLWEQMTDJXCAKSOIGVBYFNR;" +
            "III|III|22|QUDLYRFEKONVZAXWHMGPJBSICT;" +
            "IV|IV|22|CIWTBKXNRESPFLYDAGVHQUOJZM;" +
            "V|V|24|UAXGISNJBVERDYLFZWTPCKOHMQ;" +
            "VI|VI|23|XFUZGALVHCNYSEWQTDMRBKPIOJ;" +
            "VII|VII|24|BJVFTXPLNAYOZIKWGDQERUCHSM;" +
            "VIII|VIII|23|YMTPNZHWKODAJXELUQVGCBISFR;",
            "UKW-T|UKW-T (Tirpitz)|GEKPBTAUMOCNILJDXZYFHWVQSR;"
        },
        {
            "enigma-zaehlwerk-a28", "Enigma Zählwerk A28 (Latin 26)", "alpha-26",
            "I|I|18|LPGSZMHAEOQKVXRFYBUTNICJDW;" +
            "II|II|18|SLVGBTFXJQOHEWIRZYAMKPCNDU;" +
            "III|III|20|CJGDPSHKTURAWZXFMYNQOBVLIE;",
            "UKW-Driven|Driven UKW (A28 / Abwehr G)|IMETCGFRAYSQBZXWLHKDVUPOJN;"
        },
        {
            "enigma-k-railway", "Enigma K Railway (Latin 26)", "alpha-26",
            "I|I|24|EVLPKUDJHTGSZFRABWYICOXNMQ;" +
            "II|II|4|HXMQKGJTSCZFLBERNAWYIDOVPU;" +
            "III|III|13|JHDBSKYPZNMVXURECLIGQOAWTF;",
            "UKW-Railway|Rewired UKW (Railway)|DNSAJQIPGEXRWBVHFLCZYOMKUT;"
        },
        {
            // SIGABA (ECM Mark II) — added 2027-01-01 from the verified research wave
            // (US Patent 6,175,625 + CSP 1100(C)). Rotor wirings are structural IDENTITY
            // placeholders (historical maze wirings unpublished); control bank C1–C5 then
            // cipher bank K1–K5; no reflectors (one-way message path).
            "sigaba-ecm-mark-2", "SIGABA (ECM Mark II)", "alpha-26",
            "control-c1|Control C1 (static per message)|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "control-c2|Control C2 (slowest, cam-driven)|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "control-c3|Control C3 (centre, every keystroke)|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "control-c4|Control C4 (medium, cam-driven)|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "control-c5|Control C5 (static per message)|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "cipher-k1|Cipher K1|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "cipher-k2|Cipher K2|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "cipher-k3|Cipher K3|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "cipher-k4|Cipher K4|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;" +
            "cipher-k5|Cipher K5|0|ABCDEFGHIJKLMNOPQRSTUVWXYZ;",
            "" // SIGABA has no reflector.
        },
    };

    [Theory]
    [MemberData(nameof(VariantCatalogues))]
    public void Variant_Pins_Id_Name_Alphabet_Rotor_Catalogue_And_Reflector_Catalogue(
        string variantId, string variantName, string alphabetId, string rotorSignature, string reflectorSignature)
    {
        var variant = Registry.Find(variantId);
        Assert.NotNull(variant);
        Assert.Equal(variantName, variant.Name);
        Assert.Equal(alphabetId, variant.Alphabet.Id);

        var rotorSig = string.Join(";", variant.Rotors.Select(r =>
        {
            var map = new string(Enumerable.Range(0, r.Wiring.Size).Select(i => variant.Alphabet.At(r.Wiring[i])).ToArray());
            return $"{r.Id}|{r.Name}|{r.TurnoverIndex}|{map}";
        }));
        Assert.Equal(rotorSignature.TrimEnd(';'), rotorSig);

        var reflectorSig = string.Join(";", variant.Reflectors.Select(r =>
        {
            var map = new string(Enumerable.Range(0, r.Wiring.Size).Select(i => variant.Alphabet.At(r.Wiring[i])).ToArray());
            return $"{r.Id}|{r.Name}|{map}";
        }));
        Assert.Equal(reflectorSignature.TrimEnd(';'), reflectorSig);
    }

    [Fact]
    public void Registry_Contains_All_Eleven_BuiltIn_Variants_And_No_More()
    {
        var registry = Registry;
        Assert.Equal(11, registry.All.Count);
        foreach (var id in new[]
        {
            "enigma-alpha26-historical", "enigma-numeric10", "enigma-ng-base64-64",
            "enigma-m4-naval", "enigma-m3-naval", "enigma-kd", "enigma-k-swiss",
            "enigma-t-tirpitz", "enigma-zaehlwerk-a28", "enigma-k-railway",
            "sigaba-ecm-mark-2",
        })
        {
            Assert.NotNull(registry.Find(id));
        }
    }

    [Fact]
    public void Base6464Variant_Pins_Identity_And_Reflector_Data()
    {
        var variant = new Base6464Variant();
        Assert.Equal("enigma-ng-base64-64", variant.Id);
        Assert.Equal("Enigmatic (Base64 64, custom)", variant.Name);
        Assert.Equal("base64-64", variant.Alphabet.Id);

        // Catalogue rotor identity convention: b64-NNN ids, "Rotor N" names, no notch.
        foreach (var (rotor, index) in variant.Rotors.Select((r, i) => (r, i)))
        {
            Assert.Equal($"b64-{index:D3}", rotor.Id);
            Assert.Equal($"Rotor {index}", rotor.Name);
            Assert.Equal(0, rotor.TurnoverIndex);
        }

        // The three reflectors: exact ids, display names and pairings.
        var reflectors = variant.Reflectors.ToList();
        Assert.Equal(3, reflectors.Count);
        Assert.Equal(new[] { "ukw-64-a", "ukw-64-b", "ukw-64-c" }, reflectors.Select(r => r.Id));
        Assert.Equal(new[] { "UKW-64-A", "UKW-64-B", "UKW-64-C" }, reflectors.Select(r => r.Name));

        var size = MachineAlphabet.Base64_64.Size;
        for (var i = 0; i < size; i++)
        {
            Assert.Equal((i + size / 2) % size, reflectors[0].Wiring[i]); // ukw-64-a: half-turn
            Assert.Equal(size - 1 - i, reflectors[1].Wiring[i]);          // ukw-64-b: reversed
            Assert.Equal(i % 2 == 0 ? i + 1 : i - 1, reflectors[2].Wiring[i]); // ukw-64-c: adjacent swap
        }
    }

    [Theory]
    [InlineData("numeric-10", "Numeric 10", "0123456789")]
    [InlineData("alpha-26", "Latin 26", "ABCDEFGHIJKLMNOPQRSTUVWXYZ")]
    [InlineData("base64-64", "Base64 64", "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/")]
    public void BuiltIn_Alphabets_Pin_Id_Name_And_Characters(string id, string name, string characters)
    {
        var alphabet = id switch
        {
            "numeric-10" => MachineAlphabet.Numeric10,
            "alpha-26" => MachineAlphabet.Alpha26,
            _ => MachineAlphabet.Base64_64,
        };
        Assert.Equal(id, alphabet.Id);
        Assert.Equal(name, alphabet.Name);
        Assert.Equal(characters, alphabet.Characters);
        Assert.Equal(characters.Length, alphabet.Size);
    }
}