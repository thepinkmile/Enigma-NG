# Typex Cipher Machine — Deep Research Report

**Date:** 2027-01-01T19:00:00Z
**Requested by:** izzyo (owner)
**Task:** Deep research into the Typex cipher machine so the owner can fully define how the Enigma-NG component-block model replicates it. Closes the Typex modelling item (D1 non-absorbed) from the stand-up report.
**Repo scope:** READ-ONLY except this report. Canonical path per owner correction 2027-01-01: `src/Software/GUI_App/TASK_LOG/TYPEX_RESEARCH_2027-01-01.md`.
**Legality guardrail (owner directive):** ALL facts below come exclusively from openly published, public, or officially declassified sources, or permissively-licensed open-source projects. Facts that are classified or not publicly available are recorded as "CLASSIFIED / not publicly available" and no attempt was made to obtain them.

---

## (1) Executive summary + replication-feasibility verdict

**Verdict: REPLICATION-FEASIBLE — high fidelity achievable for machine mechanics and stepping; wiring fidelity is the only hard limit, and it is a *public-availability* limit, not a modelling limit.**

Typex is structurally the closest Commonwealth cousin of Enigma, and the Enigma-NG component taxonomy represents it almost natively:

- **One 5-rotor mini-stack** (exactly the taxonomy's 5-rotor shape): two **static stator rotors** (settable, never stepping — they carry the Enigma-plugboard's randomisation role on plugboard-less marks) + three **stepping rotors** (fast/medium/slow), between a **reversed-wired entry disc** and a **reflector**. All 26-character; 6-bit position pins (0–25) suffice.
- **Reflective, reciprocal signal path** (keyboard → plugboard → entry disc → stators → rotors → reflector → inverse path → printers): encipher = decipher with identical settings. Step happens **before** each character is enciphered.
- **Stepping** is an odometer with **multi-notch rims (4–9 notches; 5/7/9 common)** and the Enigma-style double-step anomaly — representable with the rotor STEPPING in/out pins plus a StepperController script, **provided** the taxonomy supports notch *sets* (gap G2) and a **ring-setting** register (gap G1).
- **Mark 22/23** add two plugboard elements: a **single-ended input plugboard** (arbitrary letter mapping — needs plugboard permutation extension G3) and a **rewirable reflector plugboard** (13 pairs).
- **No multi-trace behaviour**: doubled contacts exist purely as parallel reliability redundancy.
- **Wiring reality check:** the *official* Typex rotor wirings are **CLASSIFIED / not publicly available** (confirmed by GCHQ CyberChef 2019, Virtual Typex 2020, rd13/typex ≤2022). Genuine partial wirings exist in **declassified US Navy OP-20-G 1945 reports** (rotor sets SP-02390/SP-02391; CryptoCellar public hosting), a **deduced standard-reflector wiring authorised by Tony Comer** (ex-GCHQ historian), and the fully public **Enigma-emulation configuration** (Enigma wirings + straight-through blank stators + UKW-A/B/C) that Bletchley Park really operated. CyberChef ships an **Apache-2.0 randomised example rotor set** tested against a genuine machine. So Enigma-NG can offer: historically-faithful *mechanics* with clearly-labelled non-historical wirings, the fully-public Enigma-emulation profile, and (owner licence decision pending) genuine OP-20-G historical wirings.
- **Five taxonomy extensions** are recommended (multi-notch sets, ring setting, arbitrary plugboard permutation, dual stators, rotor orientation) — all small; none structural. Full mapping, gap list, and five canned profiles in sections (6)–(7).

**Caveats:** three high-value CryptoCellar PDFs and the Cheetham HistoCrypt 2025 paper were unreachable this run (Wayback flakiness / repo DNS failures); the Air Ministry manuals (UK NA AIR 20/1531) are scans without text layers and remain unread. The existing repo content file `src/Data/configurations/typex.md` contains several errors vs verified sources — flagged in §7.3, **not modified** (no implementation approval).

## (2) Machine structure

### 2.1 Rotor count, bank layout, contacts

**VERIFIED (multiple independent public sources agree):** Typex is a **5-rotor** reflective rotor machine with a **26-contact (A–Z)** alphabet throughout:

- 5 rotors in one bank (the "drum unit" / rotor cage / wiring maze), plus a fixed **entry disc** (input head) at the keyboard end and a **reflector** at the far end. Crypto Museum: *"It has an entry disc and a reflector with five cipher rotors in between, two of which are static."* (cryptomuseum.com/crypto/uk/typex/)
- Each rotor: 26 letters around its circumference, 26 contacts on each side; thumbwheel sets start position; saw-tooth ring on the right drives stepping (Crypto Museum).
- **Bank layout:** of the 5 rotors, the **two rightmost (nearest the entry disc/keyboard) are static "stators"** — settable but never stepping during encipherment; the **three left rotors step** (fast/medium/slow, fast nearest the entry disc). Sources: Crypto Museum (*"the rightmost two are static… The leftmost three rotors are controlled by a stepping mechanism"*); Chang/Low/Stamp, *Cryptanalysis of Typex*, Cryptologia 38(2):116–132 (2014), §2 (*"Three of the rotors stepped as the operator typed, while two rotors remained static—the static rotors were known as stators"*; Sr/Sℓ = right/left stator); Virtual Typex technical page (*"The left three move in the same way as Enigma's; the two on the right… don't move during encryption"*); OP-20-G report (below).
- **Conflicting description noted:** Jerry Proc's page (quoting Rusbridger/Nave) says *"Typex Mk II used five active rotors plus one static rotor… The two entrance rotors, IV and V, were stators"* — this does not match the 5-rotor-cage + entry disc + reflector layout documented by Crypto Museum, Virtual Typex, CyberChef and the OP-20-G report. **RATED CONFLICTED — treat as unreliable; the 5-rotor + 2-static-stators + entry disc + reflector model is the consensus.**

### 2.2 Entry/exit wheels

- **Entry disc (input head):** 26 contacts, fixed wiring. Notably, **Typex input wiring is reversed relative to the reflector head**: *"letters enter the rotors in clockwise order rather than Enigma's anticlockwise"* — confirmed in GCHQ CyberChef's Typex library notes and implemented in CyberChef by mirroring the alphabet in the input plugboard mapping (gchq/CyberChef `src/core/lib/Typex.mjs`, Plugboard class comment; Virtual Typex technical page §"The reflector and plugboards"). The entry disc is effectively a fixed reverse-order map, not identity.
- **Reflector head:** fixed wired 26-contact reflector on Mark I/II/III/VI; from ~November 1941 a **rewirable (pluggable) reflector** via a 32-pin Strowger socket; Mark 22/23 carry the reflector plugboard as a swapable unit (Crypto Museum; Virtual Typex; OP-20-G: *"the reflector head is wired through a Jones plug to a plugboard where reflector links can be arbitrarily set into the machine by plug cords"*).

### 2.3 Plugboards (Mark 22/23)

- **Input plugboard:** between keyboard and entry disc, 33-pin Jones socket; **single-ended** — any letter may connect to any other letter (not restricted to reciprocal pairs like Enigma's Steckerbrett); backwards-compatible with Enigma plugboard settings (Crypto Museum; Virtual Typex). CyberChef models it as an arbitrary 26-char mapping (`Plugboard extends Rotor`, not PairMapBase).
- **Reflector plugboard:** left of keyboard, 32-pin Strowger socket; rewires the reflector (13 pairs covering all 26 letters), analogous to Enigma UKW-D but swapable as a whole unit (Crypto Museum; Virtual Typex; Hagelin-Cryptos data sheet: *"Crossover/Plugboard Key"* holds reflector + stecker settings, changed at least every 5 days).
- Earlier Marks (I/II/III/VI) had **no plugboard at all** — the two static stators played the plugboard role (Virtual Typex instructions: *"Early versions of Typex had no separate plugboard… instead, the two extra static rotors had a similar effect"*).

### 2.4 Rotor construction — hollow rotors, inserts, rims, ring setting

**VERIFIED (Hagelin-Cryptos "Cryptographic Data Sheet Typex Mark 22", declassified, hosted Crypto Cellar; corroborated by Crypto Museum/Wikipedia/OP-20-G):**

- **Hollow rotors:** each rotor = housing + **rotatable alphabet tyre** carrying the turnover notches + a **removable wiring insert ("slug"/core)** with scrambled 26-point wiring (introduced Nov 1941/1942 per commsmuseum & Crypto Museum).
- **Alphabet/notch tyre:** *"For each machine setting the alphabet/notch tyre can be set at any of the 26 possible angular positions relative to the rotor housing"* — i.e. a **Ringstellung-equivalent ring setting** on every rotor (Hagelin-Cryptos data sheet §4; Virtual Typex: spring-loaded pin releases the tyre, *"the equivalent of the Enigma's Ringstellung"*; CyberChef exposes a per-rotor ring setting; Chang/Low/Stamp do not mention ring setting — **minor CONFLICT noted, majority + primary docs win**).
- **Notches:** commonly **5, 7 or 9** (Wikipedia, Crypto Museum, Virtual Typex: *"5, 7 and 9 were common"*); Chang/Low/Stamp: rims have **4 to 9** notches (*"steps between four and nine times per revolution"*). Concrete published examples: Mark 22 data sheet rim = **9 notches at A C E I N Q T V Y**; the 1945 OP-20-G machine (Type X Mark II S/N 2026) = **4 notches, stepping at window settings F, M, S, Z**. All rotors in one machine share the same rim type (Wikipedia).
- **Reversible inserts:** each insert fits **straight or reversed** (either face adjacent to the rotor contacts), doubling wiring possibilities; insert angular position within the housing is fixed (Hagelin-Cryptos §5; Wikipedia; commsmuseum; Chang/Low/Stamp §2.2; CyberChef `Rotor` recomputes the inverse map for reversed inserts).
- **Insert sets:** Mark 22 uses **five inserts chosen from a set of fourteen, lettered A–N** (Hagelin-Cryptos §5). OP-20-G memorandum (2 Apr 1945) lists station-held insert sets: **Y-103…Y-110, Y-269/270/331, SY-23**; rotor sets **SP-02384, SP-02390, SP-02390(H), SP-02391, SP-02391(H)** — "(H)" = hollow rotors with reversible inserts, wired same as the permanent set when installed normally; 7 wheels per set.
- **Test rotors:** straight-through ("wired straight through") test rotors used to bench-check machines during repair (Virtual Typex; Crypto Museum photos).
- **Doubled contacts:** *"each electrical contact was doubled to improve reliability"* (Wikipedia; Crypto Museum). Entry disc and reflector also have double rows of contacts, *"connected in parallel… only present to ensure a proper and more reliable contact"* (Crypto Museum, Stepping unit section).

### 2.5 Reflector

- One reflective element per machine (1 per 5-rotor mini-stack — maps cleanly onto Enigma-NG's "1 Reflector per 5-rotor mini-stack").
- Working principle identical to Enigma reflector (Chang/Low/Stamp §2.1: *"The Typex reflector worked the same way as the Enigma reflector"*); reciprocal/pairing — no fixed point.
- **Official standard reflector wiring: CLASSIFIED / not publicly available** (Virtual Typex technical page, Jan 2020 statement). However, a **deduced** standard-reflector wiring was published with authorisation from Tony Comer (former GCHQ historian): derived from a handwritten post-repair test message on a Mark III (all rotors straight-through ⇒ reflector deducible), using the known reversed input-head wiring (Virtual Typex technical page §"The reflector and plugboards"). The derived table is shown on that page; **provenance: deduction + historian authorisation, not an official wiring release.**
- Mark 22/23: reflector is field-rewirable via plugboard; Enigma UKW-A/B/C reflectors were modelled as plugboard presets in Virtual Typex.

### 2.6 Keyboard

- 26 keys A–Z + spacebar; **Z = FIGS (figures shift), V = LETTS (letters shift), X = space** (mechanically linked; FIGS/LETTS/space keys have no own switches). Letters V, X, Z themselves are typed via the figures case above **C, G, D** respectively (OP-20-G Technical Features §1; Crypto Museum; CyberChef KEYBOARD map: Q→1…D→Z, G→X, C→V etc.).
- Cipher alphabet is **A–Z only**; figures/punctuation are handled by case-shift + printer type-heads (two mirrored characters per type head), not through the maze (Crypto Museum; OP-20-G §1, §8).
- Below the keyboard: **26 SPDT switches** (3 rows), identical in purpose to Enigma keyboard switches; normally-open contact → battery → entry disc; **normally-closed contact → printer solenoids, which take the place of Enigma lamps** (Crypto Museum).
- **Key interlock:** an interlock bar locks the pressed key down until stepping + printing complete (OP-20-G §9; Virtual Typex actuator section; CyberChef/Chang note the actuator cycle).
- Decipher mode: cipher-decipher switch reassigns V/X/Z functions and substitutes case magnets/space resistor (OP-20-G §8).

### 2.7 Lampboard / output

- **Mark II/22/23: no lampboard** — output is two Creed printers (plain + cipher) on 9.6 mm (3/8") paper tape, 26 solenoids + 26 type-arms each, 300 chars/min; plain printer safety-interlocked with cipher printer (solenoids in series — plain only prints if a maze link completed) (Crypto Museum; OP-20-G §8).
- Early TypeX machines **did use an Enigma-style lampboard** (commsmuseum.co.uk "Story of TypeX", GCHQ-published: *"All the early models used an Enigma style lampboard… Later models provided paper tape output"*).
- A unique **Mark III converted to lampboard** operation exists (Communications & Electronics Museum, Kingston Ontario) — printer replaced with a lampboard (Virtual Typex history page, citing Jerry Proc).
- Cipher text is grouped in **fives** automatically (double feed-out cam; OP-20-G §9; CyberChef "Strict output").
- A character counter is incremented by the main rotor stepping lever (Crypto Museum).

### 2.8 Model variants (brief)

| Model | Notes | Source |
|---|---|---|
| Prototype (1934–35) | Creed teletype + Enigma basket, 120 lb, 230 V AC | Virtual Typex; Jerry Proc |
| Mark I | 29–30 built 1937; teletype-attached; "RAF Enigma with Type X attachments" | Crypto Museum; commsmuseum |
| **Mark II** | The workhorse: 2 printers, 300 cpm, ~8,200 built (Erskine est. 12,000 total); Powers-Samas production; BID/08/2 lineage | Crypto Museum; commsmuseum; Jerry Proc |
| Mark III | Hand-cranked portable, same rotors, 60 cpm, generator-powered, 1 printer | Crypto Museum; Virtual Typex |
| Mark IV | Creed Model 7 teleprinter-based, ~3,000 built | Chang/Low/Stamp §2; commsmuseum |
| Mark V, VII | Experimental/limited production (Erskine) | Jerry Proc; Virtual Typex |
| Mark VI | Smaller portable, different rotor size, 30 lb | Crypto Museum; Virtual Typex |
| Mark VIII | Mark II + morse perforator; Seiler CCM modification base | Crypto Museum; commsmuseum |
| **Mark 22 (BID/08/2)** | Mark II + input plugboard + rewirable reflector plugboard; Enigma-analogue capability at BP | Crypto Museum; Hagelin-Cryptos data sheet |
| Mark 23 (BID/08/3) | Mark 22 + CCM mounting posts/connector for CCM Mark III (BID/08/3A) adapter | Crypto Museum |
| Mark X / Mercury | Post-war online descendant | Wikipedia (see-also) |

Service life: UK to mid-1950s; RNZN to ~1973; Canadian embassies to 1968 (Crypto Museum; Wikipedia).

## (3) Stepping mechanism

### 3.1 Which rotors step

**VERIFIED:** Of the 5 rotors, **3 step** (fast, medium, slow — left-to-right order away from the entry disc) and the **2 rightmost stators never step** (they are set manually per message). Hagelin-Cryptos Mark 22 data sheet §3 stepping annotation: *"R1 and R5 stop each time before encipherment; R2 steps when R1 is notched and/or R2 is notched; R3 steps when R2 is notched and/or R3 is notched; R4 steps when R3 is notched."* (OCR of the original is imperfect on the exact rotor numbering; the OP-20-G report and CyberChef below are clearer.)

### 3.2 Stepping rules (odometer with multi-notch rims + double-step anomaly)

**VERIFIED (OP-20-G "Technical Features of R5W Enigma Machine", 5 Mar 1945, §6 — declassified, publicly hosted):**

- *"The fast wheel (center) steps every time a key is depressed, being driven by the stepping eccentric… every time the clutch is tripped."*
- *"The medium wheel steps every time one of the four turn-over notches of the fast wheel appears at the stepping tooth. This happens at fast wheel window settings F, M, S and Z."* (this machine's rim = 4 notches)
- *"the slow wheel steps whenever one of the four turn-over notches of the medium wheel appears at the stepping tooth level (medium wheel window settings F, M, S, Z)."*
- **Double-stepping anomaly present** (as Enigma): window readings near the double turn-over: `DYL → DYM → DZN → EAO` — i.e. when the medium rotor sits at a notch, the next fast-wheel step moves **both** medium and slow rotors.
- **"In every case, the wheels step before the character is enciphered."** — step-before-crypt ordering, confirmed independently by CyberChef (`EnigmaBase.crypt()` steps first, then transforms) and the actuator cam sequence (stepping eccentric before cam contact closes the printing circuit — OP-20-G §9).
- Rims are **not adjustable independently per coupling** (unlike Enigma's movable letters rings per side): *"the multi-notched rims of the Typex were the same for both the middle and left rotor"* (Chang/Low/Stamp §2) — but the whole alphabet/notch tyre rotates to any of 26 positions relative to the housing (ring setting), which shifts the effective notch positions.
- Notch counts in the wild: 4 (OP-20-G machine), 5/7/9 common (Wikipedia/Crypto Museum/Virtual Typex), 9 at A C E I N Q T V Y (Mark 22 data sheet), 7 in CyberChef example rotors (`<BFHNQUW`), 9 at A C E I N Q T V Y in Chang's experiments (`step[9]="ACEINQTVY"` in the thesis source). Chang's range "four to nine" brackets all observed values.

### 3.3 CyberChef reference implementation of stepping (open source, tested against real hardware)

`gchq/CyberChef:src/core/lib/Typex.mjs` (Apache-2.0, Crown Copyright 2019, authors s2224834 + National Museum of Computing Bombe Rebuild Project; operation header: *"Tested against a genuine Typex machine using a variety of inputs and settings to confirm correctness"*):

```js
step() {
    const r0 = this.rotors[2];   // fast rotor (machine array is reversed: [0]=rightmost static)
    const r1 = this.rotors[3];   // medium
    r0.step();                   // fast steps every keystroke
    // The second test here is the double-stepping anomaly
    if (r0.steps.has(r0.pos) || r1.steps.has(Utils.mod(r1.pos + 1, 26))) {
        r1.step();               // medium steps on fast-notch OR anomaly lookahead
        if (r1.steps.has(r1.pos)) {
            const r2 = this.rotors[4];
            r2.step();           // slow steps on medium-notch
        }
    }
}
```

Rotor positions are 0–25 (letter windows); `steps` is a Set of notch positions offset by the ring setting. This is the best public reference algorithm for a faithful Typex StepperController script.

### 3.4 Stepping drive (mechanical)

- **VERIFIED (Crypto Museum + OP-20-G + Virtual Typex):** an **actuator/cam unit** behind the rotor cage, driven by a motor (Mark II: induction motor + ECM-type clutch; Mark III: hand crank with generator), performs one full cam revolution per keypress: (1) key interlock cam locks the key down; (2) drum-drive eccentric lifts the pawl bar and **steps the rotors**; (3) master-switch cam closes the circuit → printers fire; (4) tape-feed cam feeds paper; (5) detent cam returns the shaft home. Stepping arms for the two static rotors are **disabled by a metal strip** (Crypto Museum). Red pressure rollers lock rotors in position between steps.
- A **feed-out key** holds the clutch out so tape can feed and wheels step without printing (OP-20-G §6).
- Character counter increments with the stepping lever (Crypto Museum).
- Hagelin-Cryptos §6 (procedural, not mechanical): at each crypto-section boundary (≤150 groups), **Rotor 1 is advanced one position by hand**; group "WH" (OCR: `%n "`) inserted to mark the advance.

## (4) Signal path

### 4.1 Keystroke → output (reflective, Enigma-style)

**VERIFIED (Chang/Low/Stamp §2, eq. (2); Crypto Museum; OP-20-G §8; CyberChef `crypt()`):**

Signal path: **key → (input plugboard, Mark 22) → entry disc → stator Sr → stator Sℓ → fast rotor Rr → medium Rm → slow Rℓ → reflector T → back through Rℓ⁻¹ → Rm⁻¹ → Rr⁻¹ → Sℓ⁻¹ → Sr⁻¹ → (input plugboard⁻¹) → printer solenoid / lamp**.

Encryption equation (Chang/Low/Stamp eq. 2, step-dependence elided):

```
y = Sr⁻¹ Sℓ⁻¹ Rr⁻¹ Rm⁻¹ Rℓ⁻¹ · T · Rℓ Rm Rr Sℓ Sr (x)
```

- **Reflective** → encipher and decipher are the same operation with the same settings (reciprocal). The CCM adapter's ENCIPHER/DECIPHER switch changes printer routing/mode, not the maze direction (Crypto Museum CCM section; Virtual Typex: *"The cipher/decipher lever doesn't change how the rotors mix the text, but it does change how the two printers work"*).
- **Stators are NOT self-reciprocal** (Chang/Low/Stamp: *"unlike the Enigma stecker, the stators were not self-reciprocal"*) — but since the signal passes through them in both directions (forward, then inverse), the overall circuit remains reciprocal. (Note: Chang's prose says stators "offer simplicity and some slight cryptanalytic advantage"; the involutory property comes from the reflector + symmetric path.)
- The Typex **input plugboard is single-ended** (arbitrary permutation, not pairs) — CyberChef models it as a Rotor-style arbitrary 26-char map; the reflector plugboard is 13 reciprocal pairs.
- **Step-before-crypt** per keystroke (see §3.2).
- Keyboard case logic (Z/V/X, figures) wraps the 26-letter maze (see §2.6; CyberChef `crypt()` keyboard emulation; OP-20-G §1/§8 tables for enciphering/deciphering action).
- Printer safety interlock: plain-printer solenoids wired **in series** with cipher-printer solenoids — plain text only prints if the maze completed a link (OP-20-G §8).
- Output: cipher groups of five on the cipher printer tape; plaintext on the check printer (or reversed in decipher mode — jproc: *"the left drum always printed the keyboard input while the right drum printed the results"*).

### 4.2 One-way vs reflective

Reflective — single pass out-and-back through the same rotor bank, exactly like Enigma. (Distinct from SIGABA's one-way cipher bank — the parallel SIGABA report's contrast holds: Typex ≈ Enigma topology, 5 rotors + reflector.)

### 4.3 Encipher/decipher duality

Same machine, same settings, same key schedule in both directions; the cipher/decipher switch only reassigns V/X/Z key functions and printer case-magnet routing (OP-20-G §8). Self-decrypt verified by CyberChef test suite (`tests/operations/tests/Typex.mjs`: Encrypt-then-Decrypt round-trips the test message).

## (5) Rotor wiring availability table (public vs classified)

**Bottom line:** the *official, comprehensive* Typex rotor wiring set remains **CLASSIFIED / not publicly available** — three independent public sources say so explicitly (CyberChef 2019: *"No Typex rotor wirings are publicly available"*; Virtual Typex Jan-2020: *"the official Typex rotor wiring is still classified"*; rd13/typex README: *"the actual rotor wirings of the Typex have never been disclosed or recovered"*). **HOWEVER**, partial genuine wirings DO exist in openly published, declassified US Navy OP-20-G documents (hosted publicly by Frode Weierud's CryptoCellar under CC BY-NC-SA 4.0), covering operational rotor sets SP-02390 / SP-02391 and the R5W wheel-5 obverse/reverse wiring specifications. Additionally, a **deduced** standard-reflector wiring was published with the authorisation of Tony Comer (former GCHQ historian). All simulators therefore use random, Enigma-derived, or deduced wirings.

### 5.1 Availability table

| # | Wiring set / element | Status | Provenance & public status | Rating |
|---|---|---|---|---|
| 1 | **Official Typex Mark II/22 rotor wirings (complete set)** | **CLASSIFIED / not publicly available** | Stated explicitly by GCHQ CyberChef (2019), Virtual Typex (Jan 2020), rd13/typex (≤2022). No declassified complete set found in NSA/CSS or UK NA public catalogues during this research. | VERIFIED (as a *negative* — three independent public statements) |
| 2 | **SP-02390 rotor set (7 wheels) wiring table** | **PUBLIC (partial, genuine)** | OP-20-G "Technical Features of R5W Enigma Machine" annex tables (5 Mar 1945), publicly hosted at cryptocellar.org/research/typex/ (CC BY-NC-SA 4.0, Frode Weierud); retrieved via Wayback Machine 2024-10-09 snapshot (live page now 404s). Tables present in PDF; my OCR extraction is partially garbled — consult the PDF directly before relying on individual cells. | VERIFIED existence; transcription PARTIAL |
| 3 | **SP-02391 / SP-02391(H) rotor set wiring table (columns A–G)** | **PUBLIC (partial, genuine)** | Same document; adjacent table "SP. 02391 (H) / SP. 02391 (Code)". Same OCR caveat. | VERIFIED existence; transcription PARTIAL |
| 4 | **R5W wheel No. 5 obverse/reverse wiring specs (Hubs A & B)** | **PUBLIC (genuine, one wheel)** | Same OP-20-G document: "OBVERSE WIRING SPECIFICATIONS FOR R5W ENIGMA (OBVERSE FACE OF WHEELS IS RIGHT FACE)" — both faces of wheel 5. Same OCR caveat. | VERIFIED existence; transcription PARTIAL |
| 5 | **Rotor/insert set inventory** (SP-02384, SP-02390(+H), SP-02391(+H); inserts Y-103…Y-110, Y-269/270/331, SY-23; 14 inserts A–N) | **PUBLIC** | OP-20-G memorandum 2 Apr 1945 (in same PDF) + Hagelin-Cryptos "Cryptographic Data Sheet Typex Mark 22 (BID/08/2)" §5: *"the five inserts are chosen from a set of fourteen inserts each differently wired and identified by the letters A–N."* | VERIFIED |
| 6 | **Standard reflector wiring (official)** | **CLASSIFIED / not publicly available** | Virtual Typex technical page. | VERIFIED (negative) |
| 7 | **Standard reflector wiring (DEDUCED)** | **PUBLIC (deduction, historian-authorised)** | Derived by the Virtual Typex author from a handwritten post-repair test message on a Mark III (all rotors straight-through ⇒ reflector deducible), using the published reversed input-head wiring; *"authorised as acceptable for release by Tony Comer, the former GCHQ historian."* Shown on typex.virtualcolossus.co.uk/technical. | VERIFIED publication; deduction quality UNVERIFIED independently |
| 8 | **Notch rim positions** | **PUBLIC (several concrete sets)** | Mark 22 data sheet: 9 notches at **A C E I N Q T V Y**; OP-20-G machine: 4 notches (window settings F, M, S, Z); CyberChef examples: 7 notches **B F H N Q U W**; Chang thesis: 9 at **A C E I N Q T V Y**. Rim choice is part of the day key. | VERIFIED |
| 9 | **Enigma-compatible wirings for Typex Enigma-emulation mode** | **PUBLIC** | BP-modified Typex Mark 22 used Enigma rotor wirings/inserts (public Enigma wirings) + UKW-A/B/C reflectors + Enigma plugboard pairs; Virtual Typex ships an Enigma-I-compatible set with two straight-through "blank" rotors for the static positions. | VERIFIED |
| 10 | **CyberChef example rotors/reflector (randomised)** | **PUBLIC, Apache-2.0** | `gchq/CyberChef:src/core/lib/Typex.mjs` — 8 example rotors (7-notch rims) + 1 example reflector; explicitly randomised, *not* historical. License-clean for reuse (Apache-2.0, Crown Copyright). | VERIFIED |
| 11 | **rd13/typex (Geoff Sullivan-style JS simulator) wirings** | **PUBLIC repo, Enigma wirings as stand-in** | README: wirings "are that of the Enigma" because Typex wirings "have never been disclosed or recovered". Repo has **no license file** — reuse needs owner/legal care. | VERIFIED |
| 12 | **Air Ministry maintenance manuals** (Marks IA/IB/II/III/VI, Mar 1944; Mk VI, Jan 1943) | **PUBLIC records, scanned only** | UK National Archives **AIR 20/1531** (cited as [21]/[22] in Chang/Low/Stamp); scanned PDFs publicly hosted by Crypto Museum (`Typex_Manual_IB_II_III_VI.pdf`, 74 pp; `Typex_Manual_VI.pdf`, 21 pp). **No text layer** — not machine-readable in this research; may contain further mechanical detail (wiring change procedures, test messages). Originals viewable at discovery.nationalarchives.gov.uk. | EXISTENCE VERIFIED; content UNREAD (scan) |
| 13 | **Kruh & Deavours, "The Typex Cryptograph", Cryptologia 7(2):145–167 (1983)** | **Paywalled (Taylor & Francis)** | The standard early academic description; excerpts quoted on jproc.ca. Not openly accessible here. | EXISTENCE VERIFIED; content UNVERIFIED directly |
| 14 | **Deavours & Kruh, *Machine Cryptography and Modern Cryptanalysis* (1985), pp. 144–150** | **Paywalled (Artech House)** | Cited by Chang/Low/Stamp as [13] for stator non-reciprocity, rotor reversibility, notch details. | EXISTENCE VERIFIED; content UNVERIFIED directly |
| 15 | **Cheetham, "Practical and Organisational Factors… Typex… at Bletchley Park", HistoCrypt 2025 (hdl:10062/109742)** | **Open access in principle; UNREACHABLE at research time** | DSpace (ut.ee / unipi.it) hosts timed out / DNS failures during this run. Retry later. | UNREACHABLE |
| 16 | **"Bill's Cryptography Page"** | **NOT FOUND** | DuckDuckGo searches (multiple query variants) returned no results; site appears defunct or renamed. Noted per task instruction to move on. | UNREACHABLE |
| 17 | **OP-20-G "Studies of R5W Enigma" / "Request for M8 and M9 Wheels" (Greenwood, 28 Feb 1945)** | **PUBLIC (partial download)** | Retrieved via Wayback but truncated at 1 MB (2 pp extracted): memo requesting blank M8/M9 wheels with rim markings (dual opposed rim alphabets, knob positions between Z/A, G/H, M/N and a 4th pair — consistent with reversible inserts and 4-notch rims). Full doc not recovered. | PARTIAL |
| 18 | **OP-20-G "Description of R5W Enigma Machine" (Smith, 5 Mar 1945) & US Report 83-669557 "Cryptographic Description Type X Machine"** | **Listed public; download FAILED** | Archived 200-captures exist (Wayback CDX) but repeated fetches 404/429 during this run. The "Description" doc is the *cryptographic* companion to the Technical Features doc (referenced repeatedly: *"See cryptographic section"*) — high value for wiring/stepping detail. **Recommended follow-up fetch.** | UNREACHABLE this run |

### 5.2 What "possible rotor wirings" can Enigma-NG actually ship?

Legally-clean, public wiring options, best first:

1. **Enigma-emulation profile (fully public, historically attested):** Enigma I–VIII rotor wirings + UKW-A/B/C + straight-through blank stators. This is a *real* Typex configuration mode (BP's Enigma-deciphering rooms), not a fictional wiring. (Crypto Museum; Virtual Typex.)
2. **CyberChef randomised example set (Apache-2.0):** 8 example rotors + 1 example reflector; usable under Apache-2.0 if Enigma-NG's licence is compatible (owner/legal decision). Label clearly "randomised examples — not historical".
3. **OP-20-G SP-02390/SP-02391 tables (genuine historical, partial):** published in declassified US Navy documents hosted CC BY-NC-SA. Underlying documents are released US records; the *hosting* licence is non-commercial + share-alike — owner should decide on attribution/licence handling before shipping. Transcription from the scanned PDF is required (my OCR pass is noisy).
4. **Deduced Comer-authorised reflector wiring:** publishable with attribution to Tony Comer/Virtual Typex; reflector only, not rotors.
5. **Everything else (official operational wirings, Mark II standard reflector):** CLASSIFIED / not publicly available — do not attempt to reconstruct beyond what public sources state (per owner guardrail).

## (6) Component-mapping table + gap list (vs Enigma-NG taxonomy)

### 6.1 Mapping

| Enigma-NG component | Typex subsystem | Fit | Notes / required configuration |
|---|---|---|---|
| **Keyboard** (26-Character subtype) | 26-key A–Z keyboard, 26 SPDT switches; Z=FIGS, V=LETTS, X=space (mechanically linked); V/X/Z retyped via figures case above C/G/D; interlock bar locks key until cycle completes | **GOOD** | Mode-shift logic (Z/V/X + figures case) is keyboard-level scripting; the cipher itself only ever sees A–Z. Figures/punctuation never enter the maze — they are printer type-head alternates. Keyboard interlock ≈ software sequencing constraint. |
| **Lampboard** (26-Character) | Mark II/22/23: **no lampboard** — 26 printer solenoids + 26 type-arms per printer (plain + cipher), 9.6 mm tape, 300 cpm, 5-letter grouping; plain printer solenoids in **series** with cipher solenoids (safety interlock). Early TypeX *did* use an Enigma-style lampboard; a unique Mk III lampboard conversion exists (C&E Museum, Kingston ON). | **GOOD (as display)** | Map cipher-printer solenoids → lampboard illumination for GUI fidelity; plain-printer output = second "lampboard"/tape pane. Early-mark profile can use a true lampboard. Series-interlock = fan-in-ish gating (one lamp lights only if maze completed) — trivially scriptable. |
| **Stator** (software-defined, static character map, optional) | Two **static stator rotors** (rightmost, adjacent to entry disc): settable A–Z, never step during encipherment; arbitrary non-reciprocal wiring; play the Enigma-plugboard role on plugboard-less marks | **GOOD** | Two stators per mini-stack (taxonomy says "optional per mini-stack" — confirm ≥2 allowed, else model as non-stepping Rotors). "Static character map possible, historical configs = pass-through" fits stators perfectly (their wirings are set, not pass-through). |
| **Rotor** — 26-Character subtype | 3 stepping rotors (fast/medium/slow, fast nearest entry disc); 26 contacts/face; thumbwheel start position; **hollow rotor**: housing + rotatable alphabet/notch tyre (ring setting 0–25) + reversible wiring insert (A–N set, 5 chosen); doubled contacts (parallel redundancy) | **GOOD** | Positions 0–25 fit 6-bit pins. Reversible inserts = orientation flag / paired wiring variants. Ring setting = **GAP G1** (see 6.2). Multi-notch rims (4–9 positions) = **GAP G2**. |
| **Rotor** — pass-through ("Blank") | Typex **test rotors** (wired straight through) and the **blank rotors** Virtual Typex uses to emulate Enigma I in a 5-rotor Typex | **EXACT** | Two blank rotors fill the static positions when emulating Enigma; also models maintenance test rotors. |
| **Reflector** (1 per 5-rotor mini-stack) | One reflector per machine; Enigma-equivalent reciprocal wiring; Mark 22/23 = **rewirable** via 32-pin Strowger reflector plugboard (13 pairs); official wiring CLASSIFIED, deduced wiring public (Comer-authorised) | **EXACT** | 1-per-5-stack matches Typex exactly. Rewirable reflector = Reflector configured as letter pairs (or a Plugboard routed into the reflector position via RoutingController). |
| **Plugboard** (passes: 1 or 2+) | TWO plugboard elements on Mark 22/23: (a) **input plugboard** — single-ended, arbitrary letter→letter mapping (not pair-restricted), 33-pin Jones socket, between keyboard and entry disc; (b) **reflector plugboard** — 13 reciprocal pairs. Earlier marks: none. | **PARTIAL — GAP G3** | Input plugboard is an arbitrary permutation (can include odd cycles / self-maps); if Enigma-NG Plugboard "passes" only express reciprocal pairs, it cannot represent the full space. CyberChef models it as a Rotor-style 26-char arbitrary map. Reflector plugboard maps to Reflector pair config or a second Plugboard. |
| **StepperController** (software-defined scripts) | Actuator/cam unit: one cam revolution per keypress — interlock → **step rotors** → close circuit → print → feed tape → detent home. Stepping rules: fast steps every keystroke; medium steps on fast-notch **or** double-step lookahead; slow steps on medium-notch; **wheels step BEFORE the character is enciphered**; static rotors' stepping arms physically disabled by a metal strip; feed-out key can step without printing; character counter increments per step. | **GOOD** | Classic StepperController case. Rotor STEPPING in/out pins chain fast→medium→slow; step-count pin useful for the simultaneous medium+slow double-step event; direction pin unused (always forward). Stators: no stepping wiring. |
| **RoutingController** (merge/distribute/map) | Entry disc **reversed wiring** (input head mirrored vs reflector head — letters enter in clockwise order); keyboard case-shift routing; cipher/decipher switch reassigning V/X/Z + printer case magnets; 5-group formatting | **GOOD** | Reversed entry disc = static permutation — model as fixed wiring in a RoutingController (or as a rotor with reversed wiring). Fan-out native (series chain); fan-in barely needed (only the printer series-interlock, trivial). |
| **Mini-stack** (≤6, 5 rotors each) | Exactly one 5-rotor stack + entry disc + reflector | **EXACT** | One mini-stack per Typex machine. |
| **Charset / degradation** | 26-letter cipher alphabet everywhere; figures handled outside maze | **EXACT** | All components 26-Character; no degradation cases triggered. 6-bit position pins (0–25 used, 0–63 max) fit with headroom. |

### 6.2 Gap list (suggested extensions — owner decisions, not made here)

| Gap | Description | Suggested extension (options) |
|---|---|---|
| **G1 — Ring setting (alphabet-tyre position)** | Every Typex rotor's notch+alphabet tyre rotates to any of 26 positions relative to the housing (Hagelin-Cryptos §4; Virtual Typex; CyberChef exposes it). Taxonomy mentions only the 6-bit *position* pin; ring setting shifts both wiring alignment and notch positions. | (a) Add a "ring offset" register to Rotor (0–25) applied to both DATA mapping and STEPPING notch positions; or (b) handle entirely in StepperController (notch offset) + RoutingController (wiring offset) scripts. (a) is cleaner. |
| **G2 — Multi-notch turnover rims** | Typex rims carry 4–9 turnover positions (not Enigma's 1–2). Rotor STEPPING-out must expose a *set* of notch positions, not a single turnover point. | Extend rotor stepping spec to a notch-position set (e.g. 0..25 bitmask or letter list). CyberChef's `steps` Set is the reference. |
| **G3 — Non-reciprocal plugboard permutations** | Mark 22 input plugboard allows arbitrary letter→letter maps (odd cycles, self-maps), not just reciprocal pairs. | If Plugboard "passes" are pair-only, add an "arbitrary permutation" mode (26-char map) — as CyberChef does (`Plugboard extends Rotor`). |
| **G4 — Two stators per mini-stack** | Typex needs TWO static stator rotors; taxonomy phrasing ("Stator… optional per mini-stack") suggests one. | Confirm multi-stator support, or model stators as non-stepping Rotor components (they are physically rotors anyway). |
| **G5 — Reversible rotor orientation** | Insert fits straight or reversed → 2 wirings per physical rotor; orientation is part of the day key. | Rotor config "orientation" flag (forward/reverse), or ship wiring pairs and let the profile pick. |
| **G6 — Rewirable reflector** | Mark 22 reflector is field-rewirable (13-pair plugboard); earlier marks fixed. | Reflector component should accept pair-list configuration (Enigma UKW selection precedent) — likely already supported; verify. |
| **G7 — Step-before-crypt ordering** | OP-20-G: *"In every case the wheels step before the character is enciphered."* StepperController must advance rotors before the RoutingController path runs (Enigma ordering convention — verify Enigma-NG already does this). | No new component; ordering guarantee in StepperController contract. |
| **G8 — Keyboard mode-shift scripting** | Z/V/X + FIGS/LETTS + figures-case retyping is keyboard-layer protocol, including direction-dependent behaviour (cipher vs decipher switch reassigns V/X/Z). | Keyboard script support (taxonomy allows software-defined scripts); or model as pre/post-processing in RoutingController. |
| **G9 — Procedural key schedule extras** | Mark 22 procedure: manual R1 advance at each 150-group crypto-section boundary; message bisection; variable spacing; disguised indicators (Hagelin-Cryptos §6–12). | Operating-procedure scripts / canned-profile metadata, not machine wiring. |
| **G10 — Multi-trace** | **No gap — Typex has NO multi-trace behaviour.** *"Each electrical contact was doubled to improve reliability"* (Wikipedia; Crypto Museum) and entry/reflector double contact rows are *"connected in parallel… only present to ensure a proper and more reliable contact"* (Crypto Museum, Stepping unit). Electrically single trace per letter. | None needed. Document the distinction so the doubled-contacts detail isn't mistaken for dual-trace encipherment. |

### 6.3 Overall mapping verdict

Typex maps onto the Enigma-NG taxonomy **cleanly at the structural level** (one 5-rotor mini-stack, one reflector, 26-character everywhere, 6-bit positions sufficient, series chain with native fan-out). The genuine extensions needed are **G1 (ring setting), G2 (multi-notch sets), G3 (arbitrary plugboard permutation)** and the confirmations **G4/G5/G6**. Everything else is configuration + scripting inside existing software-defined components.

## (7) Recommendations: Typex canned profiles + taxonomy extensions

### 7.1 Canned profiles (proposed)

| Profile | Configuration | Wiring source | Licence status |
|---|---|---|---|
| **P1 — Typex Mark II (1939–41)** | 1 mini-stack: 2 static stators + 3 stepping rotors; fixed reflector; NO plugboards; rim = 5/7/9 notches (pick one, uniform across rotors); ring settings 0–25 per rotor; orientations per rotor; step-before-crypt; Z/V/X keyboard script | No historical wirings exist publicly → use clearly-labelled randomised wirings (or CyberChef Apache-2.0 example set) | Random wiring = safe; CyberChef examples = Apache-2.0 (owner/legal check) |
| **P2 — Typex Mark 22 (BID/08/2)** | P1 + input plugboard (arbitrary permutation mode, G3) + rewirable reflector plugboard (13 pairs); cipher/decipher switch reassigns V/X/Z; 5-group output | Same as P1 for rotors; reflector plugboard user-set or deduced-Comer wiring (attribution) | Deduced reflector wiring: attribute Tony Comer / Virtual Typex |
| **P3 — Typex Enigma-emulation (BP mode)** | Enigma I–VIII wirings in 3 stepping positions; **2 blank (straight-through) rotors** in the static positions; UKW-A/B/C reflector; Enigma-style pair plugboard; keyboard script bypassed | Fully public (Enigma wirings) — historically attested use (BP Enigma-deciphering rooms; Virtual Typex ships this set) | Clean |
| **P4 — Typex Mark 22 with OP-20-G rotor sets** | P2 + SP-02390 / SP-02391 genuine wirings transcribed from the declassified OP-20-G PDFs; 9-notch rim A C E I N Q T V Y (Mark 22 data sheet) or 4-notch F/M/S/Z (S/N 2026 machine) | CryptoCellar-hosted OP-20-G documents (CC BY-NC-SA hosting; released US records) | **Owner decision required** on NC/SA handling; transcription from scan needed; label provenance |
| **P5 — Typex Mark III (portable)** | Same crypto core as P1/P2; hand-crank stepping (same rules, human-powered); single printer; optional lampboard-conversion skin (C&E Museum variant) | As P1 | Clean |

Post-war marks (22/23, CCM Mark III adapter, Mercury/Mark X): recommend **not** modelling CCM interop initially (the CCM basket is a separate 5-rotor SIGABA-family bank — cross-reference the SIGABA report); Mark 23 = Mark 22 + CCM mounting (no crypto change to the Typex core).

### 7.2 Taxonomy extensions (priority order)

1. **G2 multi-notch stepping sets** (blocker for faithful Typex stepping) — highest priority.
2. **G1 ring setting register on Rotor** (or documented script workaround).
3. **G3 arbitrary-permutation plugboard mode** (blocker for Mark 22 input plugboard fidelity).
4. **G5 rotor orientation flag** (cheap, high fidelity value — doubles configuration space).
5. **G4 confirm ≥2 Stator components per mini-stack** (or standardise on stator-as-Rotor).
6. **G6 verify Reflector accepts pair-list config** (likely already true).
7. **G7 codify step-before-crypt in StepperController contract** (probably already true for Enigma profiles — verify).

### 7.3 Discrepancies with existing repo content (FLAG ONLY — no edits made)

`src/Data/configurations/typex.md` (existing content file) conflicts with the verified sources in several places. Flagged for owner review, **not modified** (SENARY directive):

| Repo file claim | Verified position | Sources |
|---|---|---|
| *"TypeX had **no reflector**: its stepping was driven by a contact drum and its circuitry was **not self-reciprocal**"* | **Incorrect.** Typex HAS a reflector and IS self-reciprocal (reflective, Enigma-style path). | Chang/Low/Stamp eq.(2); Crypto Museum; Virtual Typex; CyberChef; OP-20-G |
| *"Each rotor carried **2 notches**"* | **Incorrect.** Multi-notch rims: 4–9 notches (5/7/9 common); concrete published rims: 9@ACEINQTVY, 7@BFHNQUW, 4@F/M/S/Z. | Wikipedia; Crypto Museum; Hagelin-Cryptos; OP-20-G; CyberChef |
| *"TypeX Mk III… most widely used"* | **Incorrect.** Mark II was by far the most widely used (~8,200 of ~12,000). | Crypto Museum; commsmuseum; Jerry Proc (Erskine) |
| *"Early marks had a plug-and-socket input board… Later marks (Mk III onwards) used a plug-type rotor"* | **Inverted/unclear.** Plugboards arrived ~Nov 1941 and on Mark 22 (BID/08/2); the *stators* (static rotors) played the plugboard role on early marks. | Crypto Museum; Virtual Typex; commsmuseum |
| *"never broken by Axis forces" / "not known to have been broken"* | **Overstated.** Germans briefly exploited captured machines at Dunkirk/Tobruk (keys/rotors left behind; access ended after the Nov-1941 plugboard mod and procedural tightening); no *sustained* break of Typex in service is documented. | commsmuseum (Tobruk/NFAK 621); Wikipedia; Chang/Low/Stamp ("no documented successful attack… during its time in service") |
| "5 active cipher rotors" (vs 3 stepping + 2 static) | **Imprecise.** 5 rotors total; only 3 step. | All primary sources |

### 7.4 Follow-up research recommended (not done in this run)

1. **Re-fetch the 3 unreachable CryptoCellar PDFs** (Wayback, spaced retries): "Description of R5W Enigma Machine" (Smith), "Cryptographic Description Type X Machine" (US Report 83-669557), full "Studies of R5W Enigma". The *cryptographic* docs likely contain the cleanest stepping/wiring narrative.
2. **Transcribe SP-02390/SP-02391 wiring tables** from the Technical Features PDF scan (human/OCR pass) if owner wants P4.
3. **OCR the AIR 20/1531 Air Ministry manuals** (74 + 21 pp scans) for maintenance-era detail (test messages, wiring-change procedures).
4. **Cheetham HistoCrypt 2025** paper when the repository is reachable (organisational factors; may cite PRO documents on rotor management).
5. **Check Kruh & Deavours 1983** via library access if available (standard 1983 description; paywalled).

## (8) Confidence ratings

| Claim area | Rating | Basis |
|---|---|---|
| 5 rotors; 2 static stators + 3 stepping; entry disc + reflector | **VERIFIED (HIGH)** | 5+ independent sources agree (Crypto Museum, Chang/Low/Stamp, Virtual Typex, CyberChef, OP-20-G) |
| 26-contact alphabet; doubled contacts = parallel redundancy (no multi-trace) | **VERIFIED (HIGH)** | Crypto Museum (explicit), Wikipedia |
| Reflective path; encipher=decipher; stators non-reciprocal but path involutory | **VERIFIED (HIGH)** | Chang/Low/Stamp eq.(2); CyberChef self-decrypt test; OP-20-G |
| Stepping: fast every keystroke; medium on fast-notch + double-step anomaly; slow on medium-notch; step-before-crypt | **VERIFIED (HIGH)** | OP-20-G §6 (explicit); CyberChef code (tested vs real machine); Chang/Low/Stamp pseudocode |
| Notch counts 4–9 (5/7/9 common); rim positions vary by machine/set | **VERIFIED** for existence of concrete sets; **UNVERIFIED** which rims were standard in which period | Multiple sources; ranges conflict slightly (Wikipedia 5/7/9 vs Chang 4–9) — treated as complementary |
| Ring setting (tyre position 0–25) | **VERIFIED (MEDIUM-HIGH)** | Hagelin-Cryptos data sheet + Virtual Typex + CyberChef; absent from Chang/Low/Stamp (likely omission) |
| Reversible inserts; 14-insert A–N set; 5 chosen per setting | **VERIFIED (HIGH)** | Hagelin-Cryptos §5; OP-20-G memo; Wikipedia; commsmuseum |
| Rotor sets SP-02384/02390/02391(+H); insert sets Y-103…110, Y-269/270/331, SY-23 | **VERIFIED** | OP-20-G memo 2 Apr 1945 (public host) |
| Official rotor wirings CLASSIFIED / not public | **VERIFIED (as negative)** | 3 independent explicit statements (2019–2022) |
| Partial genuine wirings in OP-20-G docs (SP-02390/02391 tables, wheel-5 specs) | **VERIFIED existence; PARTIAL transcription** | PDF tables present; OCR noisy — verify against scan |
| Deduced standard-reflector wiring (Comer-authorised) | **VERIFIED publication; UNVERIFIED correctness** | Virtual Typex page; single source for the deduction |
| Keyboard Z/V/X protocol; figures via type-heads; interlock | **VERIFIED (HIGH)** | OP-20-G §1/§8/§9; Crypto Museum; CyberChef KEYBOARD map |
| Two printers, tape output, 5-groups, series solenoid interlock; early lampboards; Mk III lampboard conversion | **VERIFIED** | Crypto Museum; OP-20-G; commsmuseum; Virtual Typex |
| Mark 22 dual plugboards (input arbitrary + reflector pairs); Mark 23 = Mark 22 + CCM | **VERIFIED (HIGH)** | Crypto Museum; Virtual Typex; Hagelin-Cryptos |
| CCM Mark III adapter (BID/08/3A); ENC/DEC switch on adapter | **VERIFIED** | Crypto Museum |
| Production numbers (~12,000 total; ~8,200 Mk II; ~3,000 Mk IV/VI per sources) | **VERIFIED (MEDIUM)** | Erskine via Jerry Proc/commsmuseum; counts vary between Mark IV and Mark VI attributions — **CONFLICTED** on which mark the ~3,000 belongs to |
| German exploitation of captured Typex (Dunkirk 1940, Tobruk 1942); ended after plugboard mod | **VERIFIED (MEDIUM-HIGH)** | commsmuseum (TICOM/CSDIC account); Wikipedia; Welchman investigation excerpt |
| Notch rim "same for middle and left coupling" | **VERIFIED** | Chang/Low/Stamp |
| Air Ministry manuals content (AIR 20/1531) | **UNREAD** | Scans without text layer |
| Kruh & Deavours 1983 / Deavours & Kruh 1985 detail | **UNVERIFIED directly** | Paywalled; cited via secondary quotes |
| Cheetham 2025; Bill's Cryptography Page | **UNREACHABLE** | Network/DNS failures; no search hits |

## Plain-text summary

Typex (1934–late 1950s, UK/Commonwealth) is an Enigma-derived, **reflective 5-rotor** teleprinter cipher machine. Structurally: a 26-key keyboard (Z=FIGS, V=LETTS, X=space protocol), an **input plugboard on Mark 22+** (single-ended, arbitrary letter mapping), a **reversed-wired entry disc**, **two static "stator" rotors** (set but never stepping — they play the Enigma-plugboard role on earlier marks), **three stepping rotors** (fast/medium/slow), and a **reflector** (fixed on early marks; field-rewirable via a 13-pair plugboard from ~Nov 1941 / Mark 22). Output is by 26-solenoid printers onto paper tape in 5-letter groups (early machines and a unique Mk III conversion used lampboards). Every rotor is a **hollow rotor**: housing + rotatable alphabet/notch tyre (**ring setting**, 26 positions) + **reversible wiring insert** chosen from a **14-insert A–N set** (5 per setting); rims carry **multiple turnover notches (4–9; 5/7/9 common)**; all electrical contacts are **doubled in parallel for reliability only — Typex has no multi-trace behaviour**.

Stepping: per keystroke the **fast rotor always steps**; the **medium steps when the fast rotor hits a notch** (plus Enigma-style double-step anomaly); the **slow steps when the medium hits a notch**; **rotors step BEFORE the character is enciphered**; stator stepping arms are physically disabled. The actuator/cam unit performs one cam revolution per keypress (interlock → step → print → feed → home). Signal path: keyboard → plugboard → entry disc → stators → rotors → reflector → back through inverses → printer solenoids; encipher and decipher are the same operation with the same settings (reciprocal).

**Wiring availability:** the official Typex rotor wirings are **CLASSIFIED / not publicly available** — stated explicitly by GCHQ CyberChef (2019), Virtual Typex (2020), and rd13/typex (≤2022). Genuine partial wirings ARE public in declassified US Navy **OP-20-G 1945 reports** (rotor sets SP-02390/SP-02391, wheel-5 wiring specs; hosted CryptoCellar CC BY-NC-SA, fetched via Wayback), plus a **deduced standard-reflector wiring authorised by Tony Comer** (ex-GCHQ historian). Fully public alternatives: Enigma wirings for the historically attested **Enigma-emulation mode** (blank stators + UKW-A/B/C), and CyberChef's Apache-2.0 randomised example set.

**Enigma-NG mapping:** structural fit is excellent — one 5-rotor mini-stack, one reflector, all 26-character components, 6-bit positions sufficient, native fan-out series chain. Stators → Stator (or non-stepping Rotor) components; actuator+stepping rules → StepperController; reversed entry disc + keyboard/cipher-decipher routing → RoutingController; printer solenoids → Lampboard. Real taxonomy gaps needing owner decisions: **multi-notch stepping sets (4–9 positions per rotor)**, **ring-setting register**, **arbitrary (non-pair) plugboard permutations**, **two stators per stack**, **rotor orientation flag**, and codifying **step-before-crypt**. Recommended canned profiles: Mark II (random/CyberChef wirings), Mark 22 (dual plugboards), Enigma-emulation mode (fully public wirings), optional OP-20-G historical-wiring profile (licence decision needed), Mark III portable.

**Flagged (not modified):** `src/Data/configurations/typex.md` contains errors vs verified sources — "no reflector / not self-reciprocal" (wrong: Typex has a reflector and is reciprocal), "2 notches per rotor" (wrong: 4–9), "Mk III most widely used" (wrong: Mark II), and an overstated "never broken" claim (Germans briefly exploited captured machines at Dunkirk/Tobruk).

**Sources:** all public/declassified/open-source (Crypto Museum; Wikipedia; Chang/Low/Stamp Cryptologia 2014 + SJSU thesis; OP-20-G 1945 reports via CryptoCellar/Wayback; GCHQ CyberChef Apache-2.0; Virtual Typex; commsmuseum.co.uk (GCHQ-published); Jerry Proc; rd13/typex; UK NA AIR 20/1531 (scan); declassified NATO/USN CCM docs). Unreachable: Cheetham HistoCrypt 2025, Bill's Cryptography Page, 3 CryptoCellar PDFs (Wayback flaky). No classified material was sought or used.