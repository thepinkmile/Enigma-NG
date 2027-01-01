# SIGABA Configuration Verification Report

**Date:** 2027-01-01T12:00:00Z
**Requested by:** izzyo (owner)
**Task:** Verify the owner's stated understanding of the SIGABA (ECM Mark II / CSM Mark II) configuration against historical sources, including a three-point addendum.
**Repo scope:** READ-ONLY. This report is the only file written.

---

## (1) Executive verdict

**Overall: REASONABLE ABSTRACTION with one significant divergence and one important conflation.**

The owner's three-bank model — *5×26-character rotors → Routing-Controller → 5×10 numeric rotors → Stepping-Controller → a third set of 26-character rotors* — maps cleanly onto the historical SIGABA control/stepping chain **provided** the first 5×26 bank is understood as the **control rotors** (which scramble a 4-wire live control input, *not* the message), the 5×10 bank as the **index rotors**, and the third 26-character bank as the **cipher rotors**. Under that reading the topology, rotor counts, and contact counts are all historically accurate.

The owner's addendum specifics split as follows:

- **(a) "Last 5 rotors are the only ones used to do the encryption" — FAITHFUL.** Only the cipher/code-wheel bank sits in the message path; the control and index wheels never encipher the message signal.
- **(b) "One direction through the rotors, left to right (different from other historical variants)" — FAITHFUL.** SIGABA has **no reflector**; the signal passes one way through the cipher bank from keyboard end to printer end. Encipher/decipher duality is achieved by a 26-pole mode switch that reverses which maze end the keyboard and printer connect to — not by reflection.
- **(c) "Stepping only rotates the 3 middle rotors of that last set, rotor 2 slow, rotor 4 medium, rotor 3 fast" — DIVERGENT (conflation).** This is the single point where the owner's model materially departs from history. The "3 middle rotors, 2-slow/4-medium/3-fast" pattern **exactly matches the historical CONTROL-wheel cam cascade** (wheels 3, 4 and 2 step "meterwise"; wheels 1 and 5 stand still during a message). But the owner attributes it to the **cipher/encrypting bank**. Historically the cipher bank is stepped by **five independent stepping magnets**, and **any 1–4 of the 5 cipher rotors** advance per keystroke — never zero, never all five. The fixed middle-three ordering belongs to the control bank, not the cipher bank.

Two further corrections: SIGABA has **no lampboard** (output is printed paper tape), and the **Routing-Controller is a novel abstraction** of what were actually *passive fixed wiring groupings* (26 paths → 9 leads → 9-of-10 index paths → 10 paths grouped in pairs → 5 magnet leads), not a dynamic controller.

**Bottom line:** the owner's mental model is structurally sound and count-accurate, and the addendum (a) and (b) are correct. The main thing to fix is (c): do **not** hard-code "middle-three-only, fixed-speed" stepping into the cipher-bank StepperController profile. That behaviour belongs to a control-wheel cascade profile. The cipher bank should step 1–4 of 5 rotors per keystroke, dynamically selected.

---

## (2) Point-by-point findings

### Q1 — Rotor bank structure (counts, positions, grouping)

**Historical fact (VERIFIED, primary source):** SIGABA/ECM Mark II has **15 rotors in three banks of five**:

| Bank | Count | Contacts | Steps during operation? | Role |
|---|---|---|---|---|
| Cipher / code wheels (Army "alphabet maze") | 5 | 26 each face | **Yes** (1–4 per keystroke) | Encipher/decipher the message |
| Control wheels ("stepping maze") | 5 | 26 each face | **Yes** (cascade: wheels 3, 4, 2 "meterwise"; wheels 1, 5 static per message) | Generate the stepping pattern from 4 live wires |
| Index wheels | 5 | **10** each | **No** — manually set, "remain without change" | Re-route control outputs into 5 magnet leads |

Source: US Patent 6,175,625 (Safford & Seiler, filed 15 Dec 1944, published 16 Jan 2001), col. "Detailed Description": *"the code wheels 61 are assembled in a set (five in FIG. 4)… The five control wheels 70 are identical with the code wheels 61 in structure… index wheels 73… each of which has ten random or mixed connections… no mechanical means to step index wheels 73 is provided, they being set manually and remaining unchanged through the complete message."* Corroborated by Crypto Museum (*"three banks of 5 rotors each… main cipher rotors 26 contacts… control wheels 26 contacts… index wheels 10 contacts… do not move"*) and Wikipedia (*"three banks of five rotors each; the action of two of the banks controlled the stepping of the third"*).

**vs owner's model:** Counts match exactly (5+5+5; two 26-contact banks, one 10-contact bank). The owner's ordering (26 → 10 → 26) matches the historical **control → index → cipher** chain *if* the first bank is the control bank. **Caveat:** the owner's phrase "scramble the input" is ambiguous — historically the control bank scrambles the **4-wire live control input**, not the message. If the owner intends the first bank to be in the *message* path, that diverges (see Q3/Q4).

**Confidence: HIGH** (primary patent + two independent secondary sources agree).

### Q2 — Stepping mechanism

**Historical fact (VERIFIED, primary source):** Stepping is **electromechanical, not odometer-by-default**:

- A motor drives shaft 51; a cam-groove 79 + follower 80 + rocking bail 82 carry five stepping drive bars 84, each with a pawl 85, latch 88 and electromagnet. When a magnet trips its latch, the moving bar catches the pawl and advances the wheel **exactly one step**.
- Per keystroke: *"one, two, three, or four of the code wheels 61 move one step after each time a letter is printed, the number… and the selection of the individual wheels… being determined by the control circuits and particular positionings of the control wheels and index wheels."* So **1–4 of the 5 cipher rotors** step; never 0 (the pairing guarantees ≥1), never all 5 (only 4 control paths carry current).
- The stepping *selection* chain: **4 live wires** (conductor 120 → four contacts 128) enter the control wheels → the 26 paths are grouped into **9 leads** → those feed **9 of the 10** index-wheel paths → the 10 index paths are **grouped in pairs into 5 output leads (130)** → each lead drives one **stepping magnet 99** of the cipher wheels.
- **Control-wheel cascade (the "middle three"):** *"the boss 122 on the third control wheel, once each revolution… connects wire 119 to the stepping magnet 93 of the fourth control wheel… the boss 122 on the fourth control wheel… connect[s] the stepping magnet 93 of the second control wheel… thus effecting meterwise operation of the third, fourth, and second control wheels. The first and fifth control wheels are not changed during the writing of one text."* This is an odometer cascade: **wheel 3 fastest (leads), wheel 4 medium, wheel 2 slowest** — exactly the owner's "rotor 2 slow, rotor 4 medium, rotor 3 fast."

**vs owner's model:** The owner's "numeric rotors → Stepping-Controller → steps the third bank" is a faithful abstraction of the **index → 5 magnet leads → cipher wheels** link. But the owner's addendum (c) attaches the **control-wheel cascade** (middle three, fixed speeds) to the **cipher bank**. Historically those are two different mechanisms:
- **Cipher bank:** 5 magnets, dynamic 1–4-of-5 selection per keystroke.
- **Control bank:** fixed mechanical cam cascade on wheels 3/4/2.

The owner has **conflated** the two. This is the key divergence.

**Confidence: HIGH** for the patent mechanics; **HIGH** for the conflation diagnosis (the 2-slow/4-medium/3-fast ordering is a precise match to the control cascade, which is unlikely to be coincidence).

### Q3 — Signal path and the Routing-Controller

**Historical fact (VERIFIED):** The **message path** is: keystroke → **cipher bank only** (one way, no reflector) → printer magnet → paper tape. The message does **not** pass through the control or index wheels. There is **no lampboard** — output is printed on a paper strip (Crypto Museum: *"prints its output on a narrow strip of paper"*; Wikipedia describes output tape). Encipher/decipher is selected by a **26-pole mode switch** with five positions (Off, Plain, Reset, Encipher, Decipher) that reverses the maze connections.

The **control path** is electrically **independent of the message**: it is powered by 4 constant live wires, and the keystroke only *times* the stepping pulse (via the clutch-trip magnet 110 / universal bar 112 / printing-timing cam). The "routing" between control and index wheels is **passive fixed wiring** (the 26→9 grouping and the 10→5 pairing), not an active controller.

**vs owner's "Routing-Controller":** There is **no historical subsystem** that dynamically converts cipher output into index input. The closest real analogues are:
1. The **fixed 26→9 lead grouping** and **9-of-10 index feed** (passive wiring).
2. The **10→5 paired output grouping** (passive wiring).
3. The **26-pole mode switch** (the only genuinely "routing" element, and it selects encipher/decipher/plain/reset, not control→index conversion).

So the owner's Routing-Controller is a **novel abstraction** — reasonable as an Enigma-NG modelling convenience to represent the passive grouping wiring, but it is not a faithful stand-in for a real SIGABA subsystem, and it should be modelled as **static wiring**, not dynamic logic. If the owner's model feeds the *message* through the Routing-Controller into the numeric bank, that diverges from history (the historical control chain is live-wire-powered and message-independent).

**Confidence: HIGH** (patent + Crypto Museum + Wikipedia all agree on tape output, no reflector, and the passive grouping wiring).

### Q4 — Known divergences

See the table in section (3). Summary of ratings:

- **Faithful abstraction:** bank counts/contacts; one-way no-reflector path; "last 5 only encrypt"; index→magnet→cipher stepping link.
- **Reasonable simplification:** Routing-Controller as static wiring abstraction; treating index rotors as "active numeric rotors" (they are passive and stationary).
- **Divergence:** (c) middle-three-only fixed-speed stepping attributed to the cipher bank; the message-path-into-control-chain implication if "scramble the input" means the message.

### Q5 — Rotor wiring: known vs classified

**Publicly known (VERIFIED):** rotor *structure* is public — 26-contact (cipher/control) and 10-contact (index) wheels, "interconnected at random," all wiring patterns different, wheels interchangeable and reversible. The patent states the wiring is random and that "the arrangement of the connections is preferably not the same in any two wheels."

**Classified / not public:** the **actual wiring patterns** (which contact maps to which) are **not published**. No public wiring tables were found in the patent, Crypto Museum, or Wikipedia. Modern cryptanalysis is feasible (George Lasry, *"A Practical Meet-in-the-Middle Attack on SIGABA," Cryptologia 47(1), 2023*; and the UCSB/SJSU theses listed by Crypto Museum), but that does not imply the wirings are public.

**vs owner's note:** The owner's statement that wiring details "are mostly protected secrets still" is **consistent** with public sources — structure is known, specific patterns are not published. **No effort was spent seeking actual wirings**, per instruction.

**Confidence: HIGH** that wirings are not public (absence across all consulted sources + patent's deliberate "random" framing).

---

## (3) Divergence table

| # | Owner's claim | Historical reality | Source | Rating |
|---|---|---|---|---|
| 1 | Three banks: 5×26, 5×10, 5×26 | 15 rotors, 3 banks of 5: cipher 26, control 26, index 10 | Patent; Crypto Museum; Wikipedia | **Faithful** (counts) |
| 2 | First 5×26 "scrambles the input" | Control bank scrambles the **4-wire live control input**, not the message; message never enters control bank | Patent (conductor 120 → 4 contacts 128) | **Ambiguous / conditional** — faithful if "input" = control input; divergence if = message |
| 3 | Routing-Controller converts cipher output → index input | No dynamic controller; passive fixed wiring (26→9 leads, 9-of-10 index feed, 10→5 pairs); control chain is live-wire-powered and message-independent | Patent | **Novel abstraction** (reasonable as static wiring; divergent if message-fed) |
| 4 | Numeric (index) rotors are active signal converters | Index wheels are **stationary**, manually set, passive wiring; "remain without change" | Patent | **Reasonable simplification** (passive, not active) |
| 5 | Stepping-Controller outputs → third bank rotors | 5 paired output leads → 5 stepping magnets → 5 cipher rotors | Patent | **Faithful** |
| 6 | Addendum (a): last 5 rotors only encrypt | Only cipher bank in message path; control/index never encipher message | Patent; Crypto Museum | **Faithful** |
| 7 | Addendum (b): one-way left→right, no reflector | No reflector; one-way through cipher bank; mode switch reverses for decipher | Patent; Wikipedia | **Faithful** |
| 8 | Addendum (c): stepping only rotates 3 middle rotors of cipher bank (2 slow, 4 medium, 3 fast) | Cipher bank: **any 1–4 of 5** step per keystroke via 5 magnets. The middle-three fixed cascade (3 fast/4 medium/2 slow, wheels 1&5 static) belongs to the **control** wheels | Patent (boss 122 cascade; "one, two, three, or four of the code wheels") | **Divergent (conflation)** |
| 9 | (Implicit) lampboard output | **No lampboard**; printed paper tape | Crypto Museum; Wikipedia | **Divergence** if assumed |
| 10 | (Implicit) 5×10 bank steps | Index wheels never step | Patent | **Divergence** if assumed |

**Note on a repo document discrepancy (caution):** The repo's `.copilot/discussions/sigaba-discussion/sigaba-design.md` describes **four** shift lines (F1–F4) stepping K1/K2/K4/K5 plus a **K3 parity** rule `((F1&F2)|(F3&F4)|(F1&F4))`, and says control outputs exit on "4 of 26 terminals." The **patent** instead describes **5** output leads (130), **5** stepping magnets (one per cipher wheel), and a **26→9** lead grouping. The repo doc's 4-line + K3-parity scheme and "4 of 26" figure do **not** match the patent and appear to be an embellishment/reconstruction. If that doc is feeding the replica design, it should be reconciled against the patent. (Flagged for owner awareness; no repo files were modified.)

---

## (4) Recommendations for Enigma-NG StepperController / RoutingController canned profiles

*(Recommendations only — no code, no file changes.)*

**StepperController — SIGABA profile:**
1. **Do not** hard-code "middle-three-only, fixed-speed" stepping for the cipher bank. That profile would misrepresent the historical machine.
2. Model the **cipher bank** as **5 independent step magnets** with per-keystroke selection of **1–4 of 5** rotors (never 0, never all 5). The selection should be driven by the control/index chain, not a fixed order.
3. If a **fixed-order cascade** profile is wanted for fidelity, provide it as a **separate control-wheel profile**: wheels **3 (fast) → 4 (medium) → 2 (slow)**, with wheels **1 and 5 static** per message. This is the historically accurate home of the "2 slow / 4 medium / 3 fast" behaviour.
4. Optionally add a **zeroize/reset** profile: in reset mode all wheels step until each reaches its zero position (patent: cam 117 + contact strips 150).

**RoutingController — SIGABA profile:**
5. Model as **static wiring permutation**, not dynamic logic: a 26→9 grouping, a 9-of-10 index feed, and a 10→5 paired output grouping. If the Enigma-NG Routing-Controller component only supports dynamic routing, document the SIGABA profile as a **fixed permutation** instance.
6. **Input source:** the control chain should be fed by **4 constant live wires**, *not* by the message/cipher output. If the owner's physical replica wires the message through the first bank into the routing stage, that is a **design choice divergent from history** — flag for owner decision rather than silently encoding it.

**General:**
7. Add a **"no lampboard / tape output"** note to the SIGABA configuration content if the app currently implies lamp output for SIGABA.
8. Consider adding a **mode-switch (E/D/P/O/R)** representation, since encipher/decipher duality comes from reversing maze connections, not from a reflector.
9. Reconcile `.copilot/discussions/sigaba-discussion/sigaba-design.md` (4-line + K3-parity scheme) against the patent's 5-magnet scheme before it is used to generate CPLD/stepping logic.

---

## (5) Confidence ratings per finding

| Finding | Confidence | Basis |
|---|---|---|
| Bank structure 5+5+5, contacts 26/26/10 | **High** | Patent (primary) + Crypto Museum + Wikipedia agree |
| Index wheels stationary, manually set | **High** | Patent explicit text |
| Cipher stepping: 1–4 of 5 per keystroke | **High** | Patent explicit text |
| 4 live wires into control bank | **High** | Patent (conductor 120 / contacts 128) + Wikipedia |
| 26→9 grouping, 9-of-10 index feed, 10→5 pairing | **High** | Patent explicit text |
| Control-wheel cascade (3/4/2 meterwise; 1/5 static) | **High** | Patent explicit text |
| No reflector, one-way path, mode-switch reversal | **High** | Patent + Wikipedia |
| Tape output, no lampboard | **High** | Crypto Museum + Wikipedia |
| Wiring patterns not public | **High** | Absence across all sources; patent "random" framing |
| Owner's "2 slow/4 medium/3 fast" = control cascade | **High** | Exact numeric match to patent cascade |
| Owner's intent (which bank = which) | **Medium** | Inferred from addendum; original wording ambiguous |
| NSA "A Beautiful Idea" (Mucklow 2015) content | **Unverified** | Cited by Crypto Museum; nsasecret.org / nsa.gov not reachable from this environment |
| Savard & Pekelney, *Cryptologia* 23(3) 1999 | **Unverified** | Cited by Crypto Museum; not directly read |
| Lee, *Cryptanalysis of the SIGABA* (UCSB, 2003) | **Unverified** | Cited by Crypto Museum; not directly read |
| Lasry, *Cryptologia* 47(1) 2023 | **Unverified** | Cited by Crypto Museum; not directly read |

---

## Sources

**Primary (directly consulted):**
- **US Patent 6,175,625** — Laurance F. Safford & Donald W. Seiler, "Enciphering Machine," filed 15 Dec 1944, published 16 Jan 2001. https://patents.google.com/patent/US6175625B1/en — *the* authoritative mechanical/electrical description of the ECM Mark II; all stepping, bank-structure, and circuit findings above are drawn from its Detailed Description.

**Secondary (directly consulted):**
- **Crypto Museum — "Electric cipher machine (ECM) Mark II / SIGABA."** https://www.cryptomuseum.com/crypto/usa/sigaba/index.htm — bank structure, tape output, CCM variants, reference list (NSA, Cryptologia, theses).
- **Wikipedia — "SIGABA."** https://en.wikipedia.org/wiki/SIGABA — used as a pointer/corroboration; bank description, M-134/SIGGOO history, mode switch. (Treated as secondary; cross-checked against the patent.)

**Pointed-to but NOT directly readable from this environment (UNVERIFIED):**
- Timothy J. Mucklow, *The SIGABA/ECM II Cipher Machine: A Beautiful Idea*, NSA Center for Cryptologic History, 2015 (nsasecret.org / nsa.gov returned stub/blocked responses).
- JJG Savard & RS Pekelney, *The ECM Mark II: Design, History and Cryptology*, Cryptologia 23(3), 1999, pp. 211–228.
- Michael Lee, *Cryptanalysis of the SIGABA*, MSc thesis, UCSB, 2003.
- George Lasry, *A Practical Meet-in-the-Middle Attack on SIGABA*, Cryptologia 47(1), 2023.

---

## Plain-text verdict summary

The owner's SIGABA configuration is a reasonable abstraction and is largely correct. The three-bank structure (5×26 control, 5×10 index, 5×26 cipher), the one-way no-reflector message path, and "only the last 5 rotors encrypt" are all historically accurate and verified against the 1944 Safford/Seiler patent plus Crypto Museum and Wikipedia. The Routing-Controller is a novel abstraction of what were actually passive fixed wiring groupings, and should be modelled as static wiring fed by 4 live control wires — not by the message. The one material error is addendum (c): the "only the 3 middle rotors step, rotor 2 slow / rotor 4 medium / rotor 3 fast" behaviour is the historical CONTROL-wheel cam cascade, not the cipher-bank stepping. The cipher bank is stepped by 5 independent magnets and advances any 1–4 of its 5 rotors per keystroke. Recommend: do not hard-code middle-three-only fixed-speed stepping into the cipher-bank StepperController profile; provide the fixed cascade as a separate control-wheel profile instead. Also note SIGABA has no lampboard (tape output), and the rotor wiring patterns remain unpublished (structure only is public), consistent with the owner's "protected secrets" note. No repo files were modified; this report is the only output.

---

# ADDENDUM (2027-01-01, ~15:00Z) — Owner follow-up: Items 1 & 2

Two new investigation items appended. Prior sections remain intact and unchanged.

---

## (6) Item 1 — Multi-trace replication feasibility

### 6(a) How many traces/pins were actually active simultaneously, and through which bank?

The owner's recollection that "some rotors/wheels had MULTIPLE PINS ACTIVE AT THE SAME TIME" is **correct — but only for the control and index banks, and those traces carry fixed injection signals, not message characters.** Per-bank trace counts, from the declassified 1944 Navy operating instructions (CSP 1100(C), 16 May 1944) and the 1944 patent:

| Bank | Simultaneous active traces | Source text |
|---|---|---|
| Cipher / Alphabet Maze | **Exactly 1** per keystroke | CSP 1100(C) §203(c): "The 26 circuits from the Keyboard are connected through the Alphabet Maze to the Printer, **but only one of the circuits is energized at a time**." |
| Control / Stepping Maze | **4** (CSP-889); **6** (CSP-2900) | CSP 1100(C) §203(d)(1): "Of the twenty-six circuits established **only four are energized**." Patent: "the wire 120 is connected to four contacts 128 at the right hand end of the control wheels 70, so that four paths through the control wheels 70 are supplied with current." |
| Index Maze | **Up to 4** (often fewer) | CSP 1100(C) §203(e): "Ten circuits are established, but **only four (and often only three, two or one) are energized**." |
| Stepping magnets (cipher-bank step outputs) | **1–4 of 5** per keystroke | Patent: "one, two, three, or four of the code wheels 61 move one step after each time a letter is printed" and "there can be no more than four of the conductors 130 that are supplied with current… there will always be at least one." SigabaMK2 README: "between 1 and 4 cipher rotors will step forward." |

The 4 control-bank injection lines are **fixed signals, historically labelled F, G, H, I** (SigabaMK2 README; Lasry/Bouchaudy simulator `INJECTION = {CSP_889: [5,6,7,8]}` i.e. letters F,G,H,I; CSP-2900 uses 6 lines `[3..8]`). They are not derived from the typed character.

**Predecessor machines did carry multi-character traces:** the M-134 paper-tape reader's hole pattern at the tape's current location could step multiple rotors, and the SIGGOO/M-229 add-on had "five of the inputs… live, as if someone had pressed five keys at the same time" (Wikipedia, *SIGABA*, secondary). But on the ECM Mark II itself, the **message path is strictly serial — one character per keystroke**.

**Correction to the owner's framing:** "scrambled multiple characters simultaneously through the banks" is true only in the sense that the *control bank* processes 4 (or 6) simultaneous fixed injection signals through the same 5 rotors. It never scrambled multiple *message characters* at once. VERIFIED (operating instructions + patent + 3 independent simulators agree). **Confidence: HIGH.**

### 6(b) Is mux-based replication feasible in Enigma-NG? (owner belief: viable, no visual-accuracy loss)

**Verdict: the owner's belief is VERIFIED — feasible and mathematically exact — with three caveats.**

Why muxing is exact, not approximate:

1. **Rotor mazes are stateless, position-dependent permutations.** Given a rotor position, the wiring is a fixed permutation of the 26 contacts. Parallel traces through the same rotor do not interact electrically — each trace is an independent path through the same fixed maze. Therefore evaluating the same permutation function once per active trace (time-division multiplexing in the RoutingController) produces results **identical** to 4 parallel physical traces. There is no crosstalk term to lose.
2. **6-bit encoding is sufficient.** Each trace is a position 0–25 (5 bits); a 6-bit channel carries one trace comfortably. A 4-trace control evaluation is either 4 sequential passes over a 6-bit bus or a 24-bit internal word — both trivial for the CPLD/FPGA or firmware. No encoder-module hardware change is needed; the mux layer lives in RoutingController/StepperController code, exactly as the owner proposes.
3. **The grouping networks are fixed LUTs.** Control→index: 26 paths grouped into 9 index inputs — the actual historical table is preserved in two independent open-source implementations that agree digit-for-digit: Pekelney's ECMApp.java (1996) `CONTROL_INDEX_889 = {9,1,2,3,3,4,4,4,5,5,5,6,6,6,6,7,7,7,7,7,8,8,8,8,8,8}` and Lasry/Bouchaudy `CTRL_INDX[CSP_889]` (identical values). Index→magnets: 10 outputs grouped **in pairs** into 5 magnets — `INDEX_MAG = {1,5,5,4,4,3,3,2,2,1}` (ECMApp) and `IDX_TO_AVC = {0,4,4,3,3,2,2,1,1,0}` (Lasry; SigabaMK2 uses the same array) — i.e. pairs {0,9},{1,2},{3,4},{5,6},{7,8}, matching the patent's "the ten paths through index wheels 73 are connected, in groups of two, to five output leads." These are precomputed tables, not dynamic routing.
4. **Visual accuracy is unaffected.** The multi-trace activity is entirely internal to the control/index banks. The only observable states are rotor positions and which cipher rotors stepped (1–4 of 5 per keystroke) — both preserved exactly by a muxed implementation. The owner's belief holds.

Caveats / challenges to the owner's plan:

- **C1 — Two distinct stepping behaviours must both be modelled.** (i) Cipher-bank stepping: 1–4 of 5 stepping magnets per keystroke via the index→magnet pairs. (ii) Control-bank cascade: the *center* control wheel steps once per keystroke; when it reaches "O" its cam-lobe closes a contact and wheel #4 steps; when center and #4 are both at "O", wheel #2 steps; the two end wheels never step automatically (CSP 1100(C) §203(d)(2); patent's "meterwise operation of the third, fourth, and second control wheels"; Lasry `avance_ctrl` implements exactly this). If the replica's control-bank rotors are physical rotors with STEPPING pins, the cascade drives those pins; it must not be confused with the cipher-bank magnet outputs.
- **C2 — CSP-2900 variant differs.** 6 injection lines and **alternating step direction** per cipher rotor (Lasry `AVC_DIRECT = {CSP_889: [1,1,1,1,1], CSP_2900: [1,-1,1,-1,1]}`; ECMApp models CSP889/CSP2900 constants). If the replica targets CSP-2900, the StepperController direction outputs matter; for CSP-889 all five step the same direction.
- **C3 — Position latching.** Rotor positions must be latched at keystroke start so all 4 (or 6) muxed passes and the subsequent stepping see one consistent state. The historical machine does this mechanically (one shaft revolution per keystroke; clutch lockout prevents a second keypress mid-revolution — patent: clutch-trip magnet 110 "serves as a locking magnet to prevent a subsequent release of the clutch by operation of another key before a revolution of shaft 51 has been completed"). A muxed implementation must replicate that ordering or results will diverge.
- Also consistent with the Enigma-NG constraint that StepperController outputs feed ONLY rotor stepping connectors: the historical 5 stepping magnets connect only to cipher-rotor ratchets — the abstraction is faithful.

**Confidence: HIGH** on (a) (primary operating instructions + patent + 3 convergent simulators); **HIGH** on (b) feasibility/exactness (the permutation-is-stateless argument is decisive, and every consulted simulator implements exactly this structure).

---

## (7) Item 2 — sigaba-design.md reconciliation (F1–F4 + K3-parity vs 5-magnet scheme)

### 7.1 Sources examined for this item

| Source | Status | What it says about stepping outputs |
|---|---|---|
| US Patent 6,175,625 (Safford & Seiler, filed 15 Dec 1944) | **READ — VERIFIED primary** | 26 control paths → 9 leads → 9 of 10 index paths; 10 index paths "connected, in groups of two, to five output leads" (130); each lead → "a respective stepping magnet 99 of the code wheels 61"; 1–4 energized, ≥1 guaranteed. Control wheels: "meterwise operation of the third, fourth, and second control wheels"; first and fifth static per message. |
| **CSP 1100(C) Navy Operating Instructions, 16 May 1944** (declassified; HNSA.org, mirrored in JoeDunnStable/sigaba `doc/`) | **READ — VERIFIED primary (wartime operational document for the machine actually in service)** | §203(c) alphabet maze: one circuit energized at a time. §203(d) stepping maze: four of twenty-six energized; cam-lobe cascade center→#4→#2, ends never stepped. §203(e) index maze: ten circuits, "only four (and often only three, two or one) are energized"; "selects five out of eleven possible stepping ratios and assigns them to the Code Wheels in any one of **120** possible different ways" (120 = 5! — five magnets). §204: each stepping magnet unlatches one pawl; momentary pulse; mechanical re-latch. |
| **ECMApp.java — Richard Pekelney, 1996** (in JoeDunnStable/sigaba `doc/ECMApp/`) | **READ — VERIFIED** | `CONTROL_INDEX_889` / `CONTROL_INDEX_2900` tables; `INDEX_MAG = {1,5,5,4,4,3,3,2,2,1}` (paired groups → 5 magnets); separate CipherRotor/ControlRotor/IndexRotor banks; CSP-889 and CSP-2900 constants. |
| **GeorgeLasry/sigabajf** (Bouchaudy 2024; Lasry's repo, with rotor wiring sets sourced from Sullivan/HCM, Pekelney, NSA) | **READ — VERIFIED** | `CTRL_INDX` identical to ECMApp; `IDX_TO_AVC` same pairing; `INJECTION` 4 vs 6 lines; `AVC_DIRECT` alternating for CSP-2900; `avance_ctrl` = center/#4/#2 cascade matching §203(d)(2). |
| **hckme4/SigabaMK2** (C implementation) | **READ — VERIFIED** | Same `idx_to_avc = {0,4,4,3,3,2,2,1,1,0}`; README: 4 fixed inputs F,G,H,I → control bank → 9-of-10 index inputs → "between 1 and 4 cipher rotors will step forward"; control bank "steps predictably (like an odometer)". |
| MoeyJac/py-csp889 | Existence noted | Python CSP-889 implementation "based on the specifications provided at maritime.org/tech/ecmapp.php" (the Pekelney ECM app lineage). maritime.org itself Cloudflare-blocked from this environment. |
| Mucklow, *The SIGABA/ECM II Cipher Machine: A Beautiful Idea*, NSA CCH 2015 | **UNREACHABLE** — nsa.gov returns 403; Wayback rate-limited/404 | Cannot verify content. |
| Savard & Pekelney, *Cryptologia* 23(3) 1999; Lee (UCSB 2003), Kwong & Chan (SJSU 2007/08) theses | **UNREAD** — paywalled / PDFs present in JoeDunnStable/sigaba `doc/` but not extracted | Consistent with everything above per Crypto Museum's summaries; not directly verified. |
| Other GitHub surveys | Kevin-Mortimer-19/Cipher-Capsule (Unity 3D visualisation), keltia/cipher-machines, Solopass/wwii-crypto-lab, mahmoodTavafoghi GPU solver, MachinaIO/SigabaNeo | No additional stepping-scheme evidence found; none describes a 4-line+parity scheme. |

### 7.2 Was there a version matching F1–F4 + K3-parity?

**No. The owner's hypothesis ("the patent is for one thing but an actual used version is the other") is NOT supported by any evidence found.**

1. **The patent describes the actual machine, not an aspiration.** It was filed 15 Dec 1944 — during service — by the Navy inventors (Safford, Seiler), as an improvement of the Larsen et al. application (Ser. 02/317,454). The contemporaneous **wartime operating instructions CSP 1100(C) (16 May 1944)** — the document sailors actually used — match the patent on every mechanism detail: 4 energized control circuits, 9-lead grouping to 9 of 10 index paths, 5 stepping magnets, 1–4 energized, cam-lobe cascade on control wheels 3/4/2 with ends static. Two independent 1944 documents describing the same fielded machine agreeing is about as strong as historical evidence gets.
2. **Every implementation converges on 5 magnets / paired grouping.** Pekelney's own 1996 ECMApp (written by the author of the Cryptologia paper and operating-instructions transcription), Lasry/Bouchaudy's 2024 simulator (whose rotor wiring sets are sourced from NSA/Pekelney/Sullivan archives), and SigabaMK2's C implementation all use the same 10→5 paired mapping and the same 26→9 control→index table. No implementation, of any vintage, uses 4 shift lines.
3. **The only real variant is CSP-2900**, and it does not match F1–F4 either: it changes the injection count (6 lines), the control→index table (P,Q,R unconnected; extra index inputs 0/10), and adds alternating step direction — but keeps **5 stepping magnets** and the same pairing structure (ECMApp `CONTROL_INDEX_2900`, `INDEX_MAG` unchanged; Lasry `AVC_DIRECT`).
4. **The F1–F4 + K3-parity scheme matches no known variant.** Its elements look like a plausible-looking remix of real facts: 4 energized control paths (real), a 3-of-5 stepping cascade (real, but on the *control* bank), "1–4 of 5" magnets (real). But the specific grouping (F1={9,1}, F2={8,2,3}, F3={7,4}, F4={6,5,0} — 2/3/2/3 sizes), the assignment F1→K1, F2→K2, F3→K4, F4→K5, and the K3 parity boolean `((F1&F2)|(F3&F4)|(F1&F4))` appear in **no source consulted**. The patent is explicit that there are five output leads each feeding "a respective stepping magnet," and the operating instructions say the index maze assigns five stepping ratios to the code wheels in 120 (=5!) ways. The companion file `.copilot/discussions/sigaba-discussion/rotor-positions.md` itself states its tables were "generated by a flawed gemini instance" — consistent with sigaba-design.md being a reconstruction artefact rather than a description of any real machine.

### 7.3 Which scheme should drive the replica's CPLD/stepping logic?

**The patent + CSP 1100(C) scheme (5 stepping magnets), with the operating-instructions control cascade.** Specifically:

1. **Cipher-bank stepping:** 4 fixed injections (F,G,H,I) → control bank (5×26) → 26→9 grouping (use the preserved `CONTROL_INDEX_889` table) → 9 of 10 index inputs → index bank (5×10, stationary) → 10 outputs paired {0,9},{1,2},{3,4},{5,6},{7,8} → 5 stepping magnets → 1–4 of 5 cipher rotors step (≥1 always).
2. **Control-bank stepping (separate):** center control wheel steps every keystroke; cam-lobe contacts step #4 when center is at O, and #2 when center+#4 are at O; end wheels static per message.
3. **Do not implement** the F1–F4 4-line grouping or the K3 parity magnet. If the owner wishes to keep sigaba-design.md for reference, its stepping section should be treated as non-historical. (Per SENARY directive, no repo file was modified; flagging for owner decision.)
4. If the replica ever targets CSP-2900: 6 injections, the 2900 control→index table, and per-rotor direction outputs.

**Confidence: HIGH** that the 5-magnet scheme is correct for the fielded ECM Mark II (two 1944 primary documents + three convergent implementations). **MEDIUM-HIGH** on the negative claim that *no* variant ever used 4 lines + parity — bounded by the NSA Mucklow publication and the Cryptologia theses being unreadable from this environment; however, five independent sources converging on 5 magnets makes any hidden 4-line variant very unlikely.

---

## Plain-text verdict summary (addendum)

Item 1: The owner is right that multiple pins were active simultaneously — but only in the control bank (4 fixed injection lines F–I on CSP-889; 6 on CSP-2900) and index bank (up to 4 of 10). The message path is strictly one character per keystroke through the cipher bank. Muxing/de-muxing in code is feasible and mathematically exact (rotor mazes are stateless position-dependent permutations; parallel traces don't interact), needs no encoder hardware changes, and does not affect visual accuracy — the owner's belief is verified. Caveats: model the control-bank cam cascade separately from the cipher-bank magnet stepping, support CSP-2900's 6 injections and alternating directions if that variant matters, and latch rotor positions per keystroke. Item 2: No evidence of any historical version matching the F1–F4 + K3-parity scheme in sigaba-design.md. The 1944 patent and the contemporaneous 1944 Navy operating instructions (CSP 1100(C)) — plus Pekelney's 1996 ECMApp, Lasry's 2024 simulator, and SigabaMK2 — all converge on 5 stepping magnets with 10 index outputs grouped in pairs, 1–4 energized per keystroke, and a 26→9 control-to-index grouping. The only real variant (CSP-2900) changes injection count and direction, not the magnet scheme. The owner's "patent vs actual version" hypothesis is not supported; the F1–F4+parity document appears to be a reconstruction artefact. The patent/operating-instructions scheme should drive the replica's CPLD logic. NSA Mucklow publication and the Cryptologia theses were unreachable/unread from this environment; confidence on the negative claim is medium-high. No repo files were modified; this report remains the only output.