# Keyboard and LED PoC - Clarifications, Round 6

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-12-01  
**Status:** The complete list of remaining open items after Entries 20 and 21  
**Plan:** `poc-capture-readiness-r6.md` (prefix R). This file uses the stable labels R6-n and OA-n.

Every Entry 20 and Entry 21 answer is applied in `poc-capture-readiness-r6.md`; its "Entry 20 and
Entry 21 applied" table lists each change and the section it went to. Two items remain open, and
one owner action is pending. Each open item has a default. R6-1's default is used unless you
object; R6-2 needs your explicit approval before the part is bought (see R6-2).

| Section | Content |
| :--- | :--- |
| 1 | Open items: R6-1 (capacitor-technology rule), R6-2 (new Micro-B MPN approval) |
| 2 | Owner action OA-1 (switch caliper check): not a question |
| 3 | For information: Squad-side work before capture; nothing needed from you |

Evidence tags: [O] owner log; [D] local design or datasheet file; [C] calculation; [P] proposal;
[G] general engineering knowledge, not from a local datasheet. "Consolidated line n" is
`design/Electronics/Consolidated_BOM.md`.

## 1. Open items

### R6-1 - Capacitor-technology rule: tantalum as well as electrolytic

**What it is:** in Entry 20 you said the only outright ban for capacitors is electrolytic [O]. The
repo goes further and also excludes tantalum:

| Source | What it says |
| :--- | :--- |
| `design/Standards/Certification_Evidence.md` line 368 | Electrolytic capacitors: "Not used in this design (all ceramic and film)" |
| Controller DR-CTL-19, `design/Electronics/Controller/Design_Spec.md` line 77 | No electrolytics or tantalum; ceramic X7R only, per the certification standard |
| DEC-030 (`design/Design_Log/DEC-030_5v-main-backup-switchover-transient-fix-r14-r30-c35.md`) lines 42-44 | MnO2 tantalum `T495X107K025ATA150` rejected: 150 mohm x 3 A = 450 mV, beyond the 312 mV budget, and its short-circuit failure mode is unsafe |
| `design/Datasheets/tps757-datasheet.md` line 1930 | Names solid tantalum as an electrolytic type ("solid tantalum electrolytic") |

Polymer tantalum is also a solid electrolytic: a tantalum anode, a tantalum-oxide dielectric and a
conductive-polymer cathode [G]. So, read literally, your own rule ("no electrolytic") also excludes
every tantalum type, polymer included. Your rule and the repo rule therefore agree in practice.
They differ only in how they are written.

**Where it applies on the PoC:** only at damping position B in the P section (far right, beside
the entry-bank star and the banana jacks): an EIA 7343 footprint with its own 1206 series-R
position, net `STORE_DAMP_B`, probe `TP-P-DAMP-B`, about 70 mm^2 (R5.6). Nothing else on the PoC
uses or needs tantalum.

**Why it matters:**

- It decides whether position B is ever fitted for an A/B hot-plug comparison.
- The ringing itself is already solved without tantalum. The fitted position A (8 x 47 uF X7R 2220
  `CGA9N1X7R1V476M230KC`, Consolidated line 43, behind a 0.12 ohm Rd) keeps the simulated
  hot-plug peak at 5.0-5.9 V, against 7.9-9.3 V with no leg, under the LDO's 6 V absolute maximum
  [C; R5.6].
- It also matters beyond the PoC. The TPS757 LDO datasheet asks for at least 47 uF with an ESR of
  at least 200 mohm on the output (`tps757-datasheet.md` lines 1926-1929), and suggests tantalum
  for it (line 1930). The ceramic-plus-series-R method meets that rule without tantalum: 47 uF with
  0.22 ohm gives C x ESR = 1.03e-5 against the 9.4e-6 minimum [C]. This is recorded as a follow-up
  in R11.1.

**Options:**

- **(a) Keep the repo rule as written: ceramic only (film is also permitted by Certification_Evidence
  line 368).** Position B stays DNF. The A/B capture compares the ceramic leg with no leg (Rd
  removed, bench set to 2.5 V, R5.6). Nothing new is bought, and no rule changes.
- **(b) A PoC-only exception: polymer tantalum in position B for one A/B capture.** The part is
  chosen after test and removed afterwards; the production rule is unchanged. Fact: a polymer
  tantalum's own ESR (tens of mohm [G]) is below the 0.12 ohm optimum, so position B still needs
  its series R. Its only gain over position A is more capacitance per area, not better damping.
- **(c) Reword the project rule at close-out (candidate CD-18).** Make Certification_Evidence and
  DR-CTL-19 say the same thing: either "no electrolytic of any kind, including all tantalum" (today's
  practice) or a deliberate relaxation for solid polymer parts with derating, which needs a
  certification review. This would go in a new DEC (next free number DEC-110); existing DEC files
  are never edited.

**Default:** (a). It already solves the measured problem, matches every repo rule and your own rule
read literally, and needs no new part. Option (c) is worth doing only if a later board really needs
a tantalum part.

### R6-2 - Approval of the new MPN `USB3076-30-A` (Micro-B receptacle)

**What it is:** Entry 20 chose Micro-USB for the PoC programmer port [O]. This is a Micro-B
receptacle on the USB 2.0 device side for the on-board FT232H JTAG bridge (R5.7). It sits in the
J section at the right board edge, on L1. Its nets are:

- pin 1 VBUS: to the `USB_VBUS_SENSE` divider only (it never powers the board);
- pin 2 D-: `USB_DM`;
- pin 3 D+: `USB_DP`;
- pin 4 ID: no connection;
- pin 5 GND: `USB_GND`;
- shell: `USB_SHIELD`.

The Consolidated BOM has no Micro-B part. Its only GCT USB part is the Type-C `USB4135-GF-A`
(Consolidated line 62).

**Why it matters:** it is a new MPN, so it can enter a BOM or be ordered only with your explicit
approval (Primary directive). The footprint can be placed at capture without waiting.

**Candidate:** GCT `USB3076-30-A`. KiCad ships its stock footprint
`USB_Micro-B_GCT_USB3076-30-A` in
`%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Connector_USB.pretty\`, so no custom library
work is needed. Its through-hole shell tabs take the cable strain on a bench board, and GCT is
already a BOM supplier.

**Options:**

- **(a)** Approve `USB3076-30-A`.
- **(b)** Use another part that also has a stock footprint in the same KiCad library, for example:
  - Amphenol `10118194-0001LF` (`USB_Micro-B_Amphenol_10118194-0001LF_Horizontal`);
  - Wurth `629105150521` (`USB_Micro-B_Wuerth_629105150521`);
  - Molex `105017-0001` (`USB_Micro-B_Molex-105017-0001`).

  Each is also a new MPN.
- **(c)** Name any other Micro-B part. Sam then builds and qualifies its footprint.

**Default:** (a). A one-word "approved" closes R6-2. Until then the stock footprint is placed, but
no BOM row is written and nothing is ordered.

## 2. Owner action (not a question)

### OA-1 - MX2A caliper check

You plan to measure the `MX2A-71NB` switch on your desk [O]. Capture does not wait for it. The
default is standard MX with the RGB-variant (LED cut-out) dimensions and the Kailh hot-swap socket,
as you stated in Entry 20.

**What the numbers fix:** the per-key LED footprints south of each switch in the three Input regions
(R-A, R-B, R-C), for all three mounting columns (R5.4):

- column 1 needs an aperture under the LED window;
- column 2 needs an LED low enough to fit under the switch;
- column 3 needs a lead opening through the housing.

**How to measure:** hold the switch with its pins toward you and the LED window at the bottom
(south). Use calipers. "Centre" means the centre of the large round post. The post edge is 2.0 mm
from the centre (4.0 mm post), so add 2.0 mm to any distance measured from the post edge.

| ID | Measure | How | Default until measured |
| :--- | :--- | :--- | :--- |
| M1 | LED cut-out on the underside: distance from the post edge to its near and far edges (south), and its width (east-west) | Calipers from the post edge; centre = 2.0 + (near + far) / 2 | MX RGB-variant cut-out centred 5.08 mm south [G] |
| M2 | Lead holes or slots in the bottom housing: present or not; if present, how many, their size and centre-to-centre spacing | Look through the underside; caliper the spacing | Two holes at (-1.27, +5.08) and (+1.27, +5.08) mm [G] |
| M3 | Free height under the cut-out: recess depth from the flat bottom face up to the cut-out | Caliper depth rod from the bottom face | 1.0 mm, an assumption (the top-mount LED body must be lower) |
| M4 | Length of the metal contact pins below the bottom face | Caliper from the bottom face to the pin tip | 3.3 mm [G] |
| M5 | Fit check: print the KiCad footprint at 100% scale on paper and push a switch through it | Pins and pegs pass through the printed holes | Pass |

A phone photo of the underside next to a ruler helps if a number is unclear.

**Effect of the results:** M1-M4 set the footprints before capture. If M2 shows no lead opening,
column 3 becomes a second reverse-mount column (R5.4). If the numbers have not arrived when
capture starts, the defaults above are used.

## 3. For information (nothing needed from you)

These gate capture but are Squad work:

- Module R2 (Entry 21 update) is accepted (FPGA-up; J1 right, J2 up, J3 down, J4 left). r6 now
  uses its per-connector HID fit, the clock option on J2 CLK0/CLK1, the 5.00 mm stack with the
  4.4 mm under-module limit and the footprint angles (Sections 16, 18, 21; r6 R6.3, R8.3). With
  `DEV_OE` and `DEV_CLRn` dedicated as you chose (E19 M-13), the HID keeps 2 spare pins, and the
  `DEV_OE` strap defaults to 3V3 so the outputs are enabled (r6 R5.8).
- Module Round 3 brief: TCK RC fitted by default (owner M-4); final values from module Round 3.
  r6 uses it as the TCK default with 0 ohm TCK branches (your XJTAG method) and keeps 33 ohm source
  series on TMS, because 0 ohm on the long open TMS branch would overshoot the MAX10 input limit
  (r6 R5.11). Round 3 also removes the configuration contacts from J1: no configuration contacts
  on the PoC.
- Done: Sam's gap-fill of the local MAX10 markdown is accepted (M-17); no PoC circuit change.
- A design-file inconsistency was found and recorded in R11.1; it was not changed:
  `design/Electronics/Power_Module/Design_Spec.md` line 72 calls C23 the TPS75733 LDO
  minimum-stability capacitor, while lines 327, 468 and 783 give C23 as the 1 uF MIC1555 timing
  capacitor. The LDO output network is checked before the PoC copies it.
