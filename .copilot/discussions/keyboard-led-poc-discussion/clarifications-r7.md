# Keyboard and LED PoC - Clarifications, Round 7

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-12-01  
**Status:** The complete list of remaining open items after Entry 22, and the outstanding list before TEMPEST  
**Plan:** `poc-capture-readiness-r7.md` (prefix R). This file uses the stable labels R7-n and OA-n.

Every Entry 22 answer is applied in `poc-capture-readiness-r7.md`; its "Entry 22 applied" table
lists each change and the section it went to. R6-1 is answered (polymer tantalum; facts in R5.6)
and R6-2 is closed (approved). One item remains open (R7-1), with a default that is used until
you answer. The owner action OA-1 is now provisional against your Cherry drawing. Section 3
answers your question "are there any other outstanding items before moving onto the TEMPEST
discussion?".

| Section | Content |
| :--- | :--- |
| 1 | Open item: R7-1 (the specific KEMET KO-CAP part for damping position B); closed: R6-1, R6-2 |
| 2 | Owner action OA-1 (switch caliper check), now provisional against your Cherry drawing: not a question |
| 3 | Outstanding items before TEMPEST: the complete list, each classified |

Evidence tags: [O] owner log (OIL:line = `owner-input-log.md` line); [D] local design or datasheet
file; [C] calculation; [P] proposal; [G] general engineering knowledge, not from a local datasheet.
"Consolidated line n" is `design/Electronics/Consolidated_BOM.md`.

## 1. Open items

### R7-1 - The specific KEMET KO-CAP part for damping position B

**Context:** in Entry 22 you said you meant a tantalum polymer, specifically KEMET KO-CAP (T520 /
T530) [O: OIL:846]. It goes only at damping position B in the P section (far right, beside the
entry-bank star and the banana jacks): an EIA 7343 footprint with its own 1206 series-R position,
net `STORE_DAMP_B`, probe `TP-P-DAMP-B` (R5.6). Position A (8 x 47 uF X7R 2220
`CGA9N1X7R1V476M230KC`, Consolidated line 43, behind a 0.12 ohm resistor) stays fitted and alone
keeps the simulated hot-plug peak at 5.00-5.86 V, against 7.85-9.28 V with no leg [C; R5.6].

**Facts (full text in R5.6).** No KEMET datasheet is held locally and no web search is used, so
the polymer facts below are general knowledge [G] unless tagged otherwise.

- **Construction [G]:** a porous sintered tantalum anode, a Ta2O5 dielectric grown on it, and a
  conductive-polymer cathode in place of the MnO2 of a standard solid tantalum. T520 is KEMET's
  standard polymer series; T530 is the multi-anode, ultra-low-ESR series.
- **Classification, honestly:** by name and by standard it is still a solid-electrolyte, that is
  electrolytic, capacitor; the polymer is the "solid electrolyte" [G]. The local TPS757 datasheet
  also names "solid tantalum electrolytic" as a type [D: `tps757-datasheet.md` line 1930]. But it
  has no liquid electrolyte, so it has none of the dry-out, venting or leakage failure modes that
  usually sit behind an environmental ban on electrolytics [G], which is the reason you gave
  (OIL:779, 782). By label it is an electrolytic; by the hazard behind your rule it is not.
- **Repo objections (context only; the PoC is not bound by them):**
  - DEC-030 lines 42-44 rejected an MnO2 tantalum (`T495X107K025ATA150`) for 450 mV of ESR drop
    against a 312 mV budget and for the MnO2 short-circuit failure mode. Mostly not applicable:
    polymer ESR is far lower, and the polymer cathode supplies no oxygen, so the MnO2 ignition
    mode does not occur [G].
  - DR-CTL-19 (`design/Electronics/Controller/Design_Spec.md` line 77) says "no electrolytics or
    tantalum", which by wording covers polymer too, but its scope is Controller C20 only.
  - `design/Standards/Certification_Evidence.md` line 368 states that electrolytics are not used.
    It is a statement of fact, not a ban; a production use would make it untrue (CD-18).
- **Cautions [G]:** polarised (position B sits after the reverse-polarity path; polarity marked on
  the silkscreen); voltage derating about 10% at 10 V rated or below; moisture sensitive (MSL;
  bake before reflow if required); leakage of tens of uA, negligible here; check the surge rating
  (the series R limits the hot-plug surge).
- **ESR cannot replace the series resistor [C]:** with the capacitor ESR as the only resistance,
  B alone peaks at 6.64-7.93 V (10 mohm), 5.58-6.86 V (45 mohm) and 5.27-6.40 V (70 mohm), all
  worse than the 0.12 ohm optimum. Keep the 1206 series R and set it to 0.12 ohm minus the part's
  ESR. Never fit B with a 0 ohm link while A is fitted: A + B with 10 mohm in leg B gives
  5.73-6.77 V, worse than A alone.
- **T520 versus T530:** prefer T520. A damper must absorb energy in a resistance near the
  0.14 ohm characteristic impedance of the bank and bench lead. T520 ESR (typically about
  25-70 mohm at this size [G]) supplies part of that resistance; T530 ESR (typically 5-10 mohm
  [G]) is wasted here and makes a mis-fitted 0 ohm link worse.

**Target spec** (Squad checks the named part against it):

| Parameter | Target |
| :--- | :--- |
| Family | KEMET KO-CAP polymer tantalum, T520 preferred (T530 acceptable with a larger series R) |
| Case | EIA 7343 (7343-31 or 7343-43; height is not critical in the P section) |
| Capacitance | 330 uF (like-for-like with position A, 338 uF nominal); below 330 uF a B-only capture needs short bench leads |
| Rated voltage | 10 V minimum on the 5 V hub (capacitor peak 5.0-6.2 V [C]); 16 V preferred if offered at about 330 uF |
| ESR at 100 kHz | 0.12 ohm or less; preferred window about 25-100 mohm |
| Series R | 1206, 0.12 ohm minus the part's ESR, nearest available value; part chosen after test |

**Recommended default:** position B is FITTED with your named part once you name it (your M-4
rule: fit by default, remove later; A and B are parallel options, not mutually exclusive), and DNF
until then. Capture preparation does not wait for it. The A/B captures are A + B, A only, B only
and no leg (R5.6). Production use stays a later DEC (CD-18).

**What I need from you:** only the specific part, as a KEMET datasheet or supplier PNs (as you gave
for R6-2). It is a new MPN, so naming it is your approval; Squad then checks its ESR, voltage and
MSL against the target spec and sets the series R.

### Closed since Round 6

- **R6-1 (capacitor technology):** answered in E22 (OIL:846): polymer tantalum, KEMET KO-CAP. The
  facts and the default are applied in R5.6; the only remainder is R7-1 above.
- **R6-2 (Micro-B part):** CLOSED, APPROVED (OIL:847): GCT `USB3076-30-A`. Your supplier PNs
  DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A` and JLCPCB `C6007475` are recorded
  in r7 R5.7 and R7.2 (PoC proposal only; the production BOM is not touched).

## 2. Owner action (not a question)

### OA-1 - Switch caliper check, now provisional against your Cherry drawing

Your `cherry-mx-exact-dimensions-with-smd.webp` (Cherry "MX1A-xxNA / MX1A-xxNB", Sheet 2 of 2,
Rev. 00) is transcribed in full in R5.5.1 (items D1-D17).

**Is it useful as an initial document?** Yes. It gives the hole pattern with tolerances, the
SMD-LED position and envelope, and the switch-face keep-out, which is enough to draw the key site
now. Its limits: it is an MX1A sheet, not MX2A, and it is the SMD-LED version, so it does not show
the LED cut-out edges in the housing or any THT lead openings.

The values that drive the key site (drawing axes are +Y up; r7 flips Y to KiCad axes, +Y south):

| Feature | Drawing value (mm) | KiCad position (mm) |
| :--- | :--- | :--- |
| Centre hole | Dia 4 +0.1/0 | (0, 0) |
| Contact holes | Dia 1.5 +/-0.05 (replaced by the Kailh socket holes on the PoC) | (+2.54, -5.08) and (-3.81, -2.54): the same as r6 |
| Pegs (NB types only) | Dia 1.7 +0/-0.05 | (-5.08, 0) and (+5.08, 0) |
| SMD-LED centre | X 0 +/-0.1, Y 5.05 +/-0.1 below the centre | (0, +5.05); r6 used +5.08 [G], inside the tolerance |
| SMD-LED envelope | 1.6 max (X) x 1.7 max (Y), 0.6 max tall | Column 2 top-mount limit (replaces the r6 1.0 mm assumption) |
| Pin length | 3.3 +/-0.4 below the switch bottom face (2.9-3.7) | - |
| Keep-out | Square 14, "in this area no further components" | Switch face (L4) only; the socket is on L1 |
| General tolerance | +/-0.05 | - |

Two side-view values are not named on the sheet: "11" (probably the flat top of the upper housing)
and "2.9" (probably the centre-post tip below the PCB top) [G]. Neither changes the key site.

How the drawing maps to the r6 measurements M1-M5:

| ID | Measure | Drawing gives (provisional) | Calipers still needed | Default until measured |
| :--- | :--- | :--- | :--- | :--- |
| M1 | LED cut-out on the underside: near and far edges (south) and width (east-west) | Position: SMD-LED centre at (0, +5.05 +/-0.1) and its 1.6 x 1.7 envelope | Yes: the cut-out edges and width in the housing | Cut-out centred on (0, +5.05) |
| M2 | Lead holes or slots in the bottom housing | Not shown (SMD-LED drawing) | Yes: present or not, count, size, spacing | Two holes at (-1.27, +5.08) and (+1.27, +5.08) [G] |
| M3 | Free height under the cut-out | Top-mount LED 0.6 mm max | Optional: the recess depth, only if a column 2 LED taller than 0.6 mm is wanted | 0.6 mm max LED |
| M4 | Contact pin length below the bottom face | 3.3 +/-0.4 | Optional: one reading confirms it, and the unnamed 2.9 | 3.3 mm |
| M5 | Paper fit: print the footprint at 100% and push a switch through | Cannot come from a drawing | Yes; it also confirms the MX1A pattern holds for your `MX2A-71NB` | Pass |

**Still needed tomorrow:** M1 edges and width, M2 and M5. Optional: M3 recess depth and M4.

**How to measure:** hold the switch with its pins toward you and the LED window at the bottom
(south). Use calipers. "Centre" means the centre of the large round post. The post edge is 2.0 mm
from the centre (4.0 mm post; drawing hole dia 4 +0.1/0), so add 2.0 mm to any distance measured
from the post edge; the cut-out centre is 2.0 + (near + far) / 2. A phone photo of the underside
next to a ruler helps if a number is unclear.

**Effect of the results:** M1 and M2 set the column 1 aperture and the column 3 lead holes before
capture. If M2 shows no lead opening, column 3 becomes a second reverse-mount column (R5.4). Only a
measured difference changes the footprint; if the numbers have not arrived when capture starts,
the provisional drawing geometry is used (R5.5, R5.5.1).

## 3. Outstanding items before TEMPEST

**Answer:** yes, there are a few, but only one PoC item needs you now, and it does not block
anything: R7-1 runs on its default (position B DNF until you name the part). The module discussion
has its own two part-number items (module `open-questions-r4.md` O4-1 and O4-2), both with
defaults. OA-1 is your planned caliper check. Everything else is Squad work or a close-out or
after-test choice. You can move on to the TEMPEST discussion now.

| Item | What it is | Classification | Recommended default or next step |
| :--- | :--- | :--- | :--- |
| R7-1 | The specific KO-CAP part for damping position B (Section 1) | Needs owner now | Position B DNF until named, then fitted; T520, 7343, 330 uF, 10 V minimum |
| OA-1 | Caliper check: M1 edges, M2, M5; optional M3, M4 (Section 2) | Owner action (tomorrow) | Provisional geometry from your Cherry drawing |
| Capture authorization | Separate explicit authorization for Sam to start schematic capture, once G2 is complete (R10) | Owner action (at the end of G2) | Squad tells you when G2 is complete; nothing to do now |
| Module R4 Items M3-1 to M3-3 | J2/J3 non-GP connector `QTS-025-01-L-D-A-K-TR`, TDO 22 ohm `ERJ-2RKF22R0X` (your `ERA-2AKD220X` as the fallback), TCK `ERJ-2RKF68R0X` | No PoC owner action (decided in module Round 4) | r7 follows module R4 (R5.11, R7.1, R7.2, R8.3) |
| Module O4-1 | Supplier PNs for those three candidate MPNs (module `open-questions-r4.md` Item O4-1); none is in any repo BOM | Needs owner (asked in the module discussion, not here) | Module default (a): confirm all three; a per-part fallback applies to any part you cannot source (no module layout change; the QTS fallback changes only the carrier J2/J3 footprints) |
| Module VCCA ferrite | Fitted, with a parallel 0 ohm bypass position (not fitted) and rework clearance (OIL:854) | No owner action (module Round 4) | No carrier change |
| BOM:178 (CYP R50), module O4-2 | Consolidated line 178: `ERJ-3EKF2200V` described as 22 ohm 0603, but its value code reads 220 ohm (module `open-questions-r4.md` Item O4-2; OIL:853) | Owner action, at the next lock-in (production BOM; not a PoC item) | Module default (a): like-for-like 0603 correction at the next lock-in. `ERA-2AKD220X` is a valid 22 ohm part but 0402, so it is not a drop-in on the 0603 footprint (R5.11) |
| G2 Squad work | Library qualification (pad maps; footprints for KO-CAP polarity, Micro-B, J2/J3 non-GP); circuit values (timer, RC, limiting, shunt); module contact map closure against module R3 Section 21; start-up qualification | No owner action (Squad work) | Morgan and Sam before capture |
| PM C23 / LDO output capacitor | `design/Electronics/Power_Module/Design_Spec.md` line 72 calls C23 the TPS75733 minimum-stability capacitor; lines 327, 468 and 783 give it as the 1 uF MIC1555 timing capacitor (R11.1) | No owner action (Squad work) | Squad checks PM U7's output network before the PoC copies it; production change only via a later proposal |
| Samtec GP/non-GP mating | Confirm GP socket to non-GP terminal mating with Samtec at order (R8.3) | No owner action (Squad work) | Before the connector order |
| Probe atlas and procedures | Probe atlas (G3, Sam); option, bias and strap tables, replay and hot-plug procedures (Casey) | No owner action (Squad work) | After capture authorization |
| Parts chosen after test | Rd 0.12 ohm 2512, the position B series R, LED families, lens parts | Owner action, after test (sourcing) | Footprints stay generic; values come from the tests |
| G4 post-test choices | Winner, brightness, dimmer range, start-up behaviour, timeout, mounting method | Owner action, after test | Measured on the PoC |
| CD-01 to CD-18 | Candidate DEC topics (R11.2), including CD-18 (production use of polymer tantalum) and CD-17 (JTAG termination method) | No owner action now (G4 close-out; you select then) | None created; next free number DEC-110 |
| CD-12 layer naming | Layer naming alignment (E19 Item 44: "later") | Owner action, later (close-out) | Unchanged until close-out |
| `ENC_ACTIVE_N` meaning | Defined by your firmware; compared with the production `KBD_ENC` text at close-out (R11.1) | Owner action, later (firmware) | No PoC hardware dependency (straight trace) |
| DEC-035 base64 `+` and `/` | Correction already tracked (CD-13) | No owner action now | Close-out; DEC files stay append-only |
| Module orientation (E21) | FPGA-up, J1 right, J2 up, J3 down, J4 left: a Squad default you may reverse | No owner action unless you want to reverse it | Kept |
| TEMPEST T-1 to T-9 | Entry 18 items | Deferred by you (E19) | Next discussion |

Also for information:

- Module Round 3 is accepted. Module Round 4 (`module-pinout-proposal-r4.md`, applying Entry 22
  items M3-1 to M3-4 and the ferrite answer) is in the module folder with its open items O4-1 and
  O4-2. r7 cites it by item only (R5.11, R7.1, R7.2, R8.3, R11.1).
- Done: Sam's gap-fill of the local MAX10 markdown is accepted (M-17); no PoC circuit change.
- A design-file inconsistency was found and recorded in R11.1; it was not changed:
  `design/Electronics/Power_Module/Design_Spec.md` line 72 calls C23 the TPS75733 LDO
  minimum-stability capacitor, while lines 327, 468 and 783 give C23 as the 1 uF MIC1555 timing
  capacitor. The LDO output network is checked before the PoC copies it.
