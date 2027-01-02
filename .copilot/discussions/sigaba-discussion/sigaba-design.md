# Historical Specification: SIGABA Electromechanical Stepping Design (VERIFIED)

> **PROVENANCE - verified 2027-01-01.** This document was recreated against primary sources:
> **US Patent 6,175,625** (Safford & Seiler, "Enciphering Machine", filed 15 Dec 1944, issued
> 16 Jan 2001), the declassified **CSP 1100(C) Navy Operating Instructions for the Electric Code
> Machine Mark II (16 May 1944)**, and three-way convergence of the open-source implementations
> (Pekelney `ECMApp.java` 1996, Lasry/Bouchaudy `sigabajf` 2024, `SigabaMK2`).
> The prior revision of this file described a four-shift-line (F1-F4) + K3-parity stepping scheme
> with "4 of 26" control outputs. **That scheme appears in no historical source** and was a
> reconstruction artefact; it has been replaced by the verified scheme below. See section 8 for
> the audit record of the removed material.

This document describes how the original United States SIGABA cipher machine (ECM Mark II)
actuates its cipher rotors: an electrically independent control network, not odometer stepping.

---

## 1. System Topology and Banking Layout

SIGABA/ECM Mark II has **15 rotors in three banks of five** (VERIFIED - patent, CSP 1100(C),
Crypto Museum):

| Bank | Historical name | Count | Contacts | Steps during a message? | Role |
| --- | --- | --- | --- | --- | --- |
| Control ("stepping maze") | Control wheels 70 | 5 | 26 each face | Yes - cam cascade, see section 4 | Scrambles a 4-wire live control input into a pseudo-random stepping pattern |
| Index | Index wheels 73 | 5 | **10** each | **No** - set manually, "remain without change" | Re-routes the control outputs into 5 magnet leads |
| Cipher ("alphabet maze") | Code wheels 61 | 5 | 26 each face | Yes - 1 to 4 of 5 per keystroke | The only bank in the message path; performs the encipherment |

Key structural facts:

- The **message path passes through the cipher bank only**, one character per keystroke. The
  control and index wheels never encipher the message (CSP 1100(C) section 203(c): "The 26
  circuits from the Keyboard are connected through the Alphabet Maze to the Printer, but only
  one of the circuits is energized at a time").
- There is **no reflector** and **no lampboard**. Output is printed on paper tape; encipher and
  decipher are selected by a **26-pole mode switch** (positions include Off, Plain, Reset,
  Encipher, Decipher) that reverses which end of the maze the keyboard and printer connect to.

## 2. Stepping Selection Chain (the control circuit)

Per keystroke, the stepping selection is computed by a chain that is electrically independent of
the message (VERIFIED - patent + CSP 1100(C) section 203(d)/(e)):

1. **Four constant live wires** ("conductor 120" to "four contacts 128") inject current into
   four of the 26 input paths of the control bank. On the CSP-889 these fixed injection signals
   are historically labelled **F, G, H, I** (SigabaMK2 README; Lasry/Bouchaudy
   `INJECTION = {CSP_889: [5,6,7,8]}`). CSP 1100(C) section 203(d)(1): "Of the twenty-six
   circuits established **only four are energized**."
2. The four live paths traverse the five 26-contact control wheels and exit on the bank's
   **26 output paths**.
3. Those 26 paths are **hardwired into 9 leads** (the 26-to-9 grouping). The historical table is
   preserved identically in two independent implementations: Pekelney `CONTROL_INDEX_889 =
   {9,1,2,3,3,4,4,4,5,5,5,6,6,6,6,7,7,7,7,7,8,8,8,8,8,8}` and Lasry/Bouchaudy `CTRL_INDX`
   (same values).
4. The 9 leads feed **9 of the 10 input paths of the index bank**. CSP 1100(C) section 203(e):
   "Ten circuits are established, but only four (and often only three, two or one) are
   energized."
5. The index bank's **10 output paths are grouped in pairs into 5 output leads (130)**:
   pairs **{0,9}, {1,2}, {3,4}, {5,6}, {7,8}** (patent: "the ten paths through index wheels 73
   are connected, in groups of two, to five output leads"; ECMApp `INDEX_MAG = {1,5,5,4,4,3,3,2,2,1}`;
   SigabaMK2 / Lasry `idx_to_avc = {0,4,4,3,3,2,2,1,1,0}`).
6. Each of the 5 leads drives **one stepping magnet (99)** of the cipher wheels. Because exactly
   4 leads can be energized and the pairing guarantees at least one, **any 1 to 4 of the 5 cipher
   rotors advance exactly one step per keystroke** - never 0, never all 5 (patent: "one, two,
   three, or four of the code wheels 61 move one step after each time a letter is printed").
   CSP 1100(C) section 203(e) records that the index maze "selects five out of eleven possible
   stepping ratios and assigns them to the Code Wheels in any one of **120** possible different
   ways" (120 = 5!).

## 3. Multi-Trace Activity (how many traces are live at once)

VERIFIED 2027-01-01 (CSP 1100(C) + patent + three convergent simulators):

| Bank / output | Simultaneously active traces | Source |
| --- | --- | --- |
| Cipher (message) bank | Exactly 1 per keystroke | CSP 1100(C) section 203(c) |
| Control bank inputs | 4 (CSP-889: F, G, H, I); 6 (CSP-2900) | CSP 1100(C) section 203(d)(1); patent conductor 120 |
| Index bank | Up to 4 (often fewer) | CSP 1100(C) section 203(e) |
| Stepping magnet leads | 1 to 4 of 5 | Patent; SigabaMK2 README |

The 4 control-bank injections are **fixed signals, not message-derived**. Predecessor machines
(M-134 tape reader; SIGGOO/M-229 with five inputs live "as if someone had pressed five keys at
the same time") did carry multi-character traces, but the ECM Mark II message path is strictly
serial.

Muxing note (Enigma-NG replication): rotor mazes are stateless position-dependent permutations,
so evaluating one permutation per active trace in software produces results identical to 4
parallel physical traces - mux-based replication is mathematically exact. Rotor positions must
be latched at keystroke start (the historical machine does this mechanically: the clutch-trip
magnet 110 locks out a second keypress until shaft 51 completes its revolution).

## 4. Control-Bank Cam Cascade (the "middle three" wheels)

The control bank steps itself in a fixed mechanical cascade - this is the ONLY place in SIGABA
where a fixed "rotor 2 slow / rotor 4 medium / rotor 3 fast" pattern exists (VERIFIED - patent
boss 122 cascade text; CSP 1100(C) section 203(d)(2); Lasry `avance_ctrl`):

- The **centre control wheel (wheel 3)** steps once per keystroke.
- A cam boss on wheel 3 closes a contact once per revolution that fires the stepping magnet of
  **control wheel 4**.
- When centre (3) and wheel 4 are both at their "O" contact, the cam fires the stepping magnet
  of **control wheel 2**.
- **Control wheels 1 and 5 never step automatically** during a message ("The first and fifth
  control wheels are not changed during the writing of one text").

This is odometer-style "meterwise" operation: wheel 3 fastest, wheel 4 medium, wheel 2 slowest.
It must NOT be confused with the cipher-bank magnet stepping of section 2 - they are two
different mechanisms on two different banks.

## 5. Electromechanical Step Execution

Each cipher-rotor step is a discrete electromechanical sequence (VERIFIED - patent):

1. **Magnet pulse:** an energized stepping magnet 99 pulls its armature against a return spring.
2. **Latch trip:** the armature rotates latch 88 out of its resting position.
3. **Pawl release:** with the latch released, drive pawl 85 drops into the drive path.
4. **Bar sweep:** a motor-driven cam groove 79 + follower 80 + rocking bail 82 sweeps the five
   stepping drive bars 84; a released bar catches its pawl.
5. **One-step advance:** the pawl turns the code-wheel gear exactly **one step**; CSP 1100(C)
   section 204: the magnet pulse is momentary and the pawl mechanically re-latches.

A magnet that received no current leaves its latched pawl clear of the moving bar, and that
cipher rotor stays stationary. In Reset mode, a reset cam (117) and contact strips (150) step
all wheels until each reaches its zero position.

## 6. CSP-2900 Variant Notes

The only real production variant differing from CSP-889 (VERIFIED - ECMApp constants; Lasry
`AVC_DIRECT`):

- **6 injection lines** instead of 4 (Lasry `INJECTION = {CSP_2900: [3..8]}`).
- A different control-to-index table (Pekelney `CONTROL_INDEX_2900`; three control outputs
  unconnected).
- **Alternating step direction** per cipher rotor (Lasry `AVC_DIRECT = {CSP_889: [1,1,1,1,1],
  CSP_2900: [1,-1,1,-1,1]}`).
- It keeps the same **5 stepping magnets** and the same 10-to-5 paired output structure.

## 7. Enigma-NG Modelling Recommendations (Section-6 taxonomy)

Per the blueprint taxonomy (`NOTES.md` section 6: StepperController / RoutingController are
software-defined components):

1. **Cipher-bank StepperController profile:** 5 independent step magnets; select **1 to 4 of 5**
   rotors per keystroke, dynamically - never a fixed subset, never zero, never all five.
2. **Control-bank cascade profile (separate):** wheel 3 every keystroke; wheel 4 when wheel 3 is
   at its cam contact; wheel 2 when wheels 3 and 4 are both at contact; wheels 1 and 5 static
   per message.
3. **RoutingController profile is static wiring**, not dynamic logic: the 26-to-9 grouping, the
   9-of-10 index feed, and the 10-to-5 paired output grouping are precomputed fixed permutations
   (tables above).
4. **Control input:** 4 constant live wires (F, G, H, I on CSP-889) - NOT the message. Owner
   decision 2027-01-01: replicate the historical 4-live-wire implementation initially; users may
   later re-map inputs (fan-out native; fan-in requires a RoutingController merge).
5. **Index bank:** static 5x10, manually set, never stepped by default.
6. **Output:** no lampboard - tape output (the owner's replica substitutes a lampboard by-product
   plus the app cipher textbox for paper tape).
7. **Mode switch:** represent Off/Plain/Reset/Encipher/Decipher; encipher/decipher duality comes
   from reversing the maze connections, not from a reflector.

## 8. Superseded Material (audit record - do not use)

The prior revision of this document (and the companion `sigaba-stepping.md` CPLD draft) described:

- Control outputs exiting on "4 of 26 terminals" - **wrong**: the patent describes a 26-to-9 lead
  grouping feeding 9 of 10 index paths.
- Ten index outputs grouped into four "Shift Signal Lines" F1={9,1}, F2={8,2,3}, F3={7,4},
  F4={6,5,0} driving four magnets - **wrong**: there are **five** output leads paired
  {0,9},{1,2},{3,4},{5,6},{7,8}, one per cipher rotor.
- A K3 parity magnet `((F1&F2)|(F3&F4)|(F1&F4))` - **wrong**: every cipher rotor has its own
  magnet; no parity logic exists in any source.

None of these elements appears in the patent, CSP 1100(C), Crypto Museum, Wikipedia, or any of
the three open-source implementations; they look like a plausible remix of real facts (4
energized control paths, a 3-of-5 cascade that is real but on the *control* bank, "1-4 of 5"
magnets). The companion `rotor-positions.md` states its tables were "generated by a flawed
gemini instance", consistent with this file being a reconstruction artefact rather than a
description of any real machine. **Do not drive CPLD/stepping logic from the old scheme**; the
patent + CSP 1100(C) scheme above is authoritative (confidence: HIGH on the positive scheme;
MEDIUM-HIGH on the claim that no variant ever used a 4-line + parity scheme, bounded by the NSA
Mucklow publication and the Cryptologia theses being unread from the research environment).

## Sources

1. US Patent 6,175,625 - Safford, Laurance F. & Seiler, Donald W., "Enciphering Machine", filed
   15 Dec 1944, issued 16 Jan 2001. <https://patents.google.com/patent/US6175625B1/en>
   (primary; bank structure, conductor 120 / contacts 128, 26-to-9 grouping, five output leads
   130, stepping magnets 99, boss-122 cascade, clutch-trip magnet 110, reset cam 117).
2. CSP 1100(C) - Navy Operating Instructions, Electric Code Machine Mark II, 16 May 1944
   (declassified; mirrored in JoeDunnStable/sigaba `doc/`). Sections 203(c)-(e), 204.
3. Crypto Museum - "Electric cipher machine (ECM) Mark II / SIGABA".
   <https://www.cryptomuseum.com/crypto/usa/sigaba/index.htm> (bank structure, tape output).
4. Wikipedia - "SIGABA" (secondary pointer, cross-checked against the patent).
   <https://en.wikipedia.org/wiki/SIGABA>
5. Pekelney, R., `ECMApp.java`, 1996 (`CONTROL_INDEX_889`, `INDEX_MAG`, CSP-889/2900 constants).
6. Lasry, G. & Bouchaudy, `sigabajf`, 2024 (`CTRL_INDX`, `IDX_TO_AVC`, `INJECTION`,
   `AVC_DIRECT`, `avance_ctrl`).
7. `hckme4/SigabaMK2` C implementation (`idx_to_avc`, F/G/H/I fixed inputs, README stepping
   description).

Corroborating literature cited but NOT directly readable from the research environment (do not
treat as verified): Mucklow, "The SIGABA/ECM II Cipher Machine: A Beautiful Idea" (NSA CCH
2015); Savard & Pekelney, Cryptologia 23(3) 1999; Lee, "Cryptanalysis of the SIGABA" (UCSB
2003); Lasry, "A Practical Meet-in-the-Middle Attack on SIGABA", Cryptologia 47(1) 2023.
