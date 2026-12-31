# Crypto-History Topics — Research Traceability

Research verdicts and citation lists for the five crypto-history Educational
topics added to `src\Data\topics\`. This file exists so future content passes
can trace each article's provenance back to the research packet without
re-deriving it.

| Topic file | Verdict | Key corrections applied from research |
| ---------- | ------- | ------------------------------------- |
| `caesar-cipher.md` | Sound with caveats | Suetonius (*Life of Caesar* 56) describes shifting the last four letters to the front — the "shift of three" is a popular simplification, phrased carefully in the article. Augustus used a right shift of one without wraparound (Z→AA). Aulus Gellius references Probus's lost treatise on Caesar's epistles. **Dropped:** the Spartacus correspondence claim (unverifiable). |
| `al-kindi-birth-of-cryptanalysis.md` | Strongest packet | Al-Kindī (c. 801–873) treated as "9th century" — exact dating debated, no precise year claimed. Treatise *Risāla fī Istikhrāj al-Kutub al-Muʾammaha* = first known statistical inference in cryptanalysis. Al-Khalīl (717–786) as combinatorics precursor; Simonetta 1474 → Renaissance → Bletchley ripple. |
| `the-race-to-the-rotor-machine.md` | Framing reworked | **Dropped:** "Durnfors lists", the "Polish karta", and "Kuznetsov" (all unverifiable). Kept: Koch patent filed 7 Oct 1919 (Netherlands); Damm filed 10 Oct 1919, three days later; Damm (1869–1928), AB Cryptograph (1915, Crypto AG predecessor), B-13 feeding Hagelin's B-21, Swedish General Staff order 1928; de Leeuw, *Cryptologia* 27(1), 2003. Hebern cross-referenced to the existing topic instead of retold. |
| `people-around-the-machine.md` | Fix names | **Dropped:** "Kryński" (no such person — documented mentor is Prof. Zdzisław **Krygowski**) and "Reewes" (no documented match). Kept: Scherbius (1878–1929) patent + branding, Reichswehr 1923, encrypted comms from 1930, Wehrmacht March 1935; Rejewski (1905–1980) + Różycki + Zygalski sight-unseen reconstruction by late 1932, card catalog + bomba; Krygowski's secret course from 15 Jan 1932 on Givierge's 1925 *Cours de cryptographie*; Pyry 25 July 1939; one line on Turing; Tutte (1917–2002) Lorenz → Colossus. |
| `the-long-arc.md` | Sound | Miller 1882; Vernam re-invented 1917 (AT&T), US Patent 1,310,719 (22 July 1919) XOR teleprinter cipher; Mauborgne completely-random key tape; Shannon perfect-secrecy proof 1941 (classified); Diffie–Hellman 1976 + Merkle's puzzles 1978; GCHQ prior art Ellis/Cocks/Williamson 1969 revealed 1997; RSA 1977, Cocks 1973 secret equivalent; Soviet Fialka M-125 (10 rotors, secret until c. 2005); Hagelin lineage; Enigma lesson = repeated settings/depths defeated the system, not the machine. |

## Citation lists (as shipped in each article's References section)

- **caesar-cipher.md**: en.wikipedia.org/wiki/Caesar_cipher; /wiki/Atbash; /wiki/Frequency_analysis
- **al-kindi-birth-of-cryptanalysis.md**: en.wikipedia.org/wiki/Al-Kindi; /wiki/Frequency_analysis; /wiki/Caesar_cipher
- **the-race-to-the-rotor-machine.md**: en.wikipedia.org/wiki/Hugo_Koch; /wiki/Arvid_Gerhard_Damm; doi.org/10.1080/0161-110391891775 (de Leeuw, *Cryptologia* 27(1), 2003); /wiki/Rotor_machine
- **people-around-the-machine.md**: en.wikipedia.org/wiki/Arthur_Scherbius; /wiki/Marian_Rejewski; /wiki/William_Tutte; /wiki/Colossus_(computer)
- **the-long-arc.md**: en.wikipedia.org/wiki/One-time_pad; /wiki/Diffie%E2%80%93Hellman_key_exchange; /wiki/RSA_(cryptosystem); /wiki/Fialka; /wiki/Siemens_and_Halske_T52; US Patent 1,310,719

## Pipeline note

Each article carries both a `## References` section (numbered citations — the
owner's citation policy) and a `## Sources` section (licence annotations, the
house format the app renders). `generate_topics.py` special-cases `## Sources`
into the JSON `sources` list; `## References` passes through as an ordinary
section, so numbered citations were written as `- [1]` bullet items (plain
`1.` ordered items violate the repo's markdownlint MD029 rule and merge into
one paragraph). The content pipeline refactor queued for the Topics slice will
surface References as a dedicated section in-app.
