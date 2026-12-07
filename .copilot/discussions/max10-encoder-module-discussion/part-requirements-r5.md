# MAX10 Encoder_Module - Part Requirements R5 (Sourcing requirements, not a BOM)

**Status:** Discussion record for the owner's part search (Entry 51). No MPN is selected and no BOM row, RefDes,
capture, library or design-file change is authorized. No fold-in happens before the PoC is designed, built and tested.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-07
**Basis:** OIL Entry 51; R5 Sections 2.1-2.3, 3, 3.1 and 4; DSM Sections 5.5-5.7.

These are the only two module parts still unselected: the 10 MHz oscillator and the two-lead bicolour status LED.
Each section gives the function, the electrical requirements with their source, what to reject, the package,
the supporting parts already proposed, assembly/sourcing preference, KiCad 10 built-in library matches and
search terms. Every value cites R5, DSM or OIL by line, or is labelled general knowledge or recommendation.
Section 3 explains and closes the I/O bank current item. Section 4 defines the source aliases.

## 1. 10 MHz oscillator

### 1.1 Function and topology

- One 10 MHz clock oscillator on the module, default on (R5:109; OIL:1822), with its bypass inside the
  module-top can and the source-series damping resistor at the oscillator (R5:203-204).
- Output -> damping resistor -> User IO pad 26 (CLK0n) and exposed pin J2-39 on one shared net,
  option (a) (R5:117,126).
- Output enable (OE) is pulled up on the module and brought out as CLK_EN at J2-36:
  carrier ties it to GND = clock off, leaves it open = clock on (R5:84-85).
- Reset and PLL: the carrier holds reset, waits for oscillator startup with PLL areset asserted, releases areset,
  waits for lock, then releases consumers (R5:143-145). DEV_CLRn is the internal reset and resets everything;
  the HDL drives PLL areset from it (OIL Entry 51).

### 1.2 Electrical requirements

| Requirement | Value | Source |
| :--- | :--- | :--- |
| Type | Packaged clock oscillator (XO): one 4-pad part containing a resonator (quartz crystal or MEMS), oscillator amplifier and single-ended 3.3 V CMOS/LVCMOS square-wave output driver; pins VDD, GND, OUT and OE. Not a bare crystal: MAX10 clock pins are plain LVCMOS inputs with no crystal amplifier | R5:136; DSM:97,700,736,745; XO construction and no crystal amplifier: general knowledge |
| Frequency | 10.000 MHz | R5:136 |
| Supply | 3.3 V nominal, operating across 3.135-3.465 V | R5:136; DSM:600 |
| Frequency stability | +/-50 ppm total or better: initial tolerance, temperature, supply, load and aging | R5:137 |
| Duty cycle at the FPGA | 40-60% | R5:136; DSM:717 |
| Duty cycle in the oscillator datasheet | 45-55% leaves margin for routing and load | Recommendation (general knowledge, not from a local datasheet) |
| Output levels | Must meet MAX10 3.3 V LVCMOS input VIH min 1.7 V and VIL max 0.8 V | DSM:700 |
| Input limit at the FPGA | 3.6 V max (recommended DC input voltage) | DSM:608,700 |
| Input jitter accepted by the FPGA | +/-750 ps cycle-to-cycle (PFD input below 100 MHz) | DSM:719 |
| Jitter for low PLL output jitter | Clean source, less than 200 ps; the datasheet must state its jitter metric | DSM:734-735; R5:140 |
| Typical oscillator jitter | Any standard XO is in the ps range, well inside these limits | General knowledge, not from a local datasheet |
| Load | FPGA clock pin 6 pF max, plus module routing, plus the carrier's load on J2-39 | DSM:686; R5:136 |
| Rated load | Choose a part specified into a 15 pF CMOS load | Recommendation (general knowledge, not from a local datasheet) |
| Pin 1 function | Active-high output enable (tri-state): high or open = running; low = output high-impedance | R5:138 |
| Disabled output | Must be Hi-Z: the shared net (option a) cannot accept an output driven low when disabled | R5:121,138 |
| Standby (core-stop) variant | Acceptable, and preferred only if the datasheet states output Hi-Z in standby and it costs about the same | R5:139 |
| OE bias | Module 10 kohm 1% pull-up to 3V3_ENIG; internal pull-up in the part is fine | R5:84-89 |
| OE leakage / internal pull-down | Must still let the pull-up reach the part's OE VIH: at 10 uA leakage the pull-up gives at least 3.034 V | R5:89-91 |
| OE current when low | 0.33 mA nominal, 0.35 mA max through the pull-up | R5:92-93 |
| Timing data in the datasheet | Startup time, disable and enable times, and a jitter metric must all be published | R5:140 |
| Timing limits | R5 sets no numeric limit; shorter startup is better. PLL lock (1 ms max) is separate from oscillator startup | R5:140,144-145; DSM:723-724 |
| Power-off behaviour | Carrier rule, not a part-selection criterion: do not drive CLK_EN high or drive J2-39 while the module is unpowered. The carrier only grounds CLK_EN or leaves it open | R5:84-85,98,122 |
| Operating temperature | -40 to +85 C, to match the industrial-grade FPGA (TJ -40 to 100 C) | Recommendation; DSM:611 |

### 1.3 Reject

- Bare crystals, clipped-sine (TCXO-style) outputs, and LVDS, LVPECL or HCSL differential outputs.
- Parts whose output is driven low when disabled.
- Parts with pin 1 NC (no disable function).
- Parts with no published OE thresholds.
- Standby parts whose datasheet does not state output Hi-Z in standby.

**How to tell an oscillator from a bare crystal** (general knowledge):

- Oscillator: supply voltage and supply current (mA), output levels (VOH/VOL or CMOS), rise/fall time,
  duty cycle and an OE/tri-state pin function.
- Bare crystal: no VDD pin; ESR, load capacitance (CL), drive level, shunt capacitance (C0) and motional parameters.
- Both can use a 4-pad 3.2 x 2.5 mm outline; package size alone does not identify the type.

`ECS-100-12-33B2Q-JES-TR3` is a bare passive crystal and is rejected for this position. Its pads are
1 In/Out, 2 GND, 3 Out/In, 4 GND: no VDD or OE (ECS:96-102,124-128;
ECS = [local ECS datasheet](ECS-100-12-33B2Q-JES-TR3_Datasheet.md)).
The owner candidate `SIT1602AI-22-33E-10.000000D` replaces it here (Section 1.9).

### 1.4 Package

- 4-pad SMD. 3.2 x 2.5 mm preferred; 2.5 x 2.0 mm acceptable (R5:141; size preference is a recommendation).
- Common padout: 1 = OE, 2 = GND, 3 = OUT, 4 = VDD (general knowledge, not from a local datasheet; confirm per datasheet).
- Height must be below the FPGA package so the oscillator does not set the can height. The owner-downloaded MAX10
  footprint is named `QFP50P2200X2200X165-145N`; in IPC-7351 naming, "165" means 1.65 mm maximum height
  (naming convention is general knowledge). Publish the assembled height (R5:141).

### 1.5 Supporting module parts already proposed

| Part | Value | Source |
| :--- | :--- | :--- |
| OE pull-up | 10 kohm, 1%, to 3V3_ENIG | R5:84 |
| Source-series damping resistor at the oscillator | 22-47 ohm starting range; final value after extraction/IBIS | R5:204,209-211 |
| Local bypass | Per the chosen part's datasheet | R5:141 |
| Optional OE filter, not baseline | 330 ohm series + 1 nF to GND, only if noise or exposure justifies it | R5:94-95 |

### 1.6 Assembly and sourcing

- Reflow-compatible, tape-and-reel, assemblable by PCBWay or JLCPCB (OIL Entry 51).
- Prefer parts stocked by LCSC/JLCPCB as well as DigiKey and Mouser (owner suppliers, OIL:847).

### 1.7 KiCad 10 built-in library matches

Symbols are in the `Oscillator` symbol library; footprints are in `Oscillator.pretty`. These are library matches only,
not selected parts. Check the padout and the pin-1 function against the chosen datasheet.

| Size | Symbol | Footprint | Pin 1 in the KiCad symbol |
| :--- | :--- | :--- | :--- |
| 3.2 x 2.5 mm | `ASE-xxxMHz` | `Oscillator_SMD_Abracon_ASE-4Pin_3.2x2.5mm` | EN |
| 3.2 x 2.5 mm | `XO32` | `Oscillator_SMD_EuroQuartz_XO32-4Pin_3.2x2.5mm` | EN |
| 3.2 x 2.5 mm | `SG-8002CE` | `Oscillator_SMD_SeikoEpson_SG8002CE-4Pin_3.2x2.5mm` | OE |
| 3.2 x 2.5 mm | `SiT8008xx-2x-xxE` (output enable); `SiT8008xx-2x-xxS` is the standby variant | `Oscillator_SMD_SiT_PQFN-4Pin_3.2x2.5mm` | OE (standby for `-xxS`) |
| 2.5 x 2.0 mm | `ASDMB-xxxMHz` | `Oscillator_SMD_Abracon_ASDMB-4Pin_2.5x2.0mm` | Standby |
| 2.5 x 2.0 mm | `ECS-2520MV-xxx-xx` | `Oscillator_SMD_ECS_2520MV-xxx-xx-4Pin_2.5x2.0mm` | Tri-State |
| 2.5 x 2.0 mm | `KC2520Z` | `Oscillator_SMD_Kyocera_KC2520Z-4Pin_2.5x2.0mm` | INH |
| 2.5 x 2.0 mm | `SG-210SED`, `SG-210SDD`, `SG-210SCD`; `SG-210STF` is the standby variant | `Oscillator_SMD_SeikoEpson_SG210-4Pin_2.5x2.0mm` | OE (`~{ST}` for `SG-210STF`) |
| 2.5 x 2.0 mm | `TG2520SMN-xx.xxxxxxMhz-xxxxNM` | `Oscillator_SMD_SeikoEpson_TG2520SMN-xxx-xxxxxx-4Pin_2.5x2.0mm` | NC |
| 2.5 x 2.0 mm | `SiT8008xx-1x-xxE` (output enable); `SiT8008xx-1x-xxS` is the standby variant | `Oscillator_SMD_SiT_PQFN-4Pin_2.5x2.0mm` | OE (standby for `-xxS`) |

- `TG2520SMN-xx.xxxxxxMhz-xxxxNM` is described in the KiCad library as a TCXO with pin 1 NC. It fails the OE
  requirement; use its footprint only as a land-pattern reference for a part that does have OE.
- `SiT8008xx-xx-xxN` symbols have pin 1 NC and are rejected for the same reason.
- Standby, EN and INH pin-1 parts are acceptable only if the chosen datasheet states output Hi-Z when disabled (R5:138-139).

### 1.8 Search terms

- "10 MHz oscillator 3.3V CMOS output enable tri-state 3.2x2.5mm"
- "10MHz XO 3225 OE"
- "10 MHz clock oscillator 2520 3.3V tri-state"
- Distributor filters: frequency 10 MHz; output CMOS/HCMOS/LVCMOS; supply 3.3 V; function "Enable/Disable" or
  "Tri-State"; stability +/-50 ppm or better; -40 to 85 C; size 3.2 x 2.5 mm or 2.5 x 2.0 mm.
- Distributor categories (general knowledge): DigiKey **Oscillators**, Type **XO (Standard)**, Function **Enable/Disable**;
  Mouser **Standard Clock Oscillators**; LCSC/JLCPCB **Crystal Oscillators** (an oscillator category despite the name,
  [checked on JLCPCB](https://jlcpcb.com/parts/2nd/Crystals_Oscillators_Resonators/Crystal_Oscillators_2942)).
  Avoid any **Crystals** category.

### 1.9 Owner candidate reviewed: SIT1602AI-22-33E-10.000000D

SIT = [local SiT1602 datasheet](SIT1602A_Datasheet.md). **Result: PASS against Section 1.2** as a sourcing candidate,
not a BOM selection.

| Item | Verified value | Source |
| :--- | :--- | :--- |
| Ordering guide | SiT1602, revision A; I = industrial -40 to 85 C; "-" = default drive strength; first "2" = +/-25 ppm; second "2" = 3.2 x 2.5 mm; "33" = 3.3 V +/-10%; "E" = output enable; 10.000000 MHz (10 MHz is listed); "D" = 8 mm tape and reel, 3k | SIT:776,786,791-813,822-826 |
| Stability | +/-25 ppm inclusive of initial tolerance, first-year aging, temperature, supply and load | SIT:172-174 |
| Supply | 2.97-3.63 V covers the required 3.135-3.465 V | SIT:184; R5:136 |
| Output | LVCMOS; duty 45-55%; VOH >= 90% Vdd, VOL <= 10% Vdd, meeting FPGA VIH 1.7 V / VIL 0.8 V; specified at 15 pF load | SIT:161,196,200-205,236; DSM:700 |
| OE | VIH 70% / VIL 30% Vdd; internal pull-up 87 kohm typ, 100 kohm max as printed, so the module 10 kohm pull-up is fine. OE low = high impedance; only output driver is disabled | SIT:207-209,243-244; R5:84-85 |
| Timing and jitter | Startup 5 ms max; T_oe = 100 ns + 3 cycles, about 400 ns at 10 MHz (calculated); RMS period jitter 3 ps max at 75 MHz | SIT:226-227,231 |
| Construction, package and bypass | MEMS resonator (allowed); 3.2 x 2.5 x 0.75 mm; 0.1 uF VDD-GND bypass required | SIT:662,667,916-924 |

The I_OD row says "output is Weakly Pulled Down" with OE = GND; the pin table says high impedance.
Either is acceptable for the shared net because neither actively drives it low (SIT:189,243-244).

KiCad 10 stock pin-compatible match, not a SiT1602-named symbol: `Oscillator:SiT8008xx-2x-xxE`
with footprint `Oscillator:Oscillator_SMD_SiT_PQFN-4Pin_3.2x2.5mm` (installed stock library checked).
Pins 1 OE, 2 GND, 3 OUT, 4 Vdd match SIT:239-251; check pads against the datasheet land pattern at capture.
Supplier details (Owner, 2026-12-07):

- DigiKey: 1473-SIT1602AI-22-33E-10.000000-ND
- Mouser: listed, but no Mouser supplier number (order by MPN)
- JLCPCB: C1180334

## 2. Two-lead bicolour status LED

### 2.1 Function and topology

- Module top side, preferably outside the module-top can; always fitted, removable (R5:152-155).
- User IO pad 130 / J1-30 main net -> tee -> 2.2 kohm 1% near the tee -> two-lead anti-parallel LED ->
  LED_RTN at J1-29, not tied to either rail on the module (R5:152-153,212).
- Colour A conducts from the User IO toward the return; colour B conducts the reverse way (R5:173).
- Firmware: fixed 1 Hz, 50% heartbeat; the full truth table is R5 Section 3.1 (R5:173-184,195).

### 2.2 Electrical requirements

| Requirement | Value | Source |
| :--- | :--- | :--- |
| Type | Two-terminal bicolour: two dies in inverse-parallel, one colour per current direction | R5:152-153,173 |
| Visibility | Both colours clearly visible at 0.2-1 mA | R5:163 |
| Forward voltage | About 1.6-2.3 V across the specified current and temperature | R5:163 |
| Current, nominal | 0.59 mA (2.2 kohm, Vf 2.0 V) | R5:164 |
| Current, maximum | 0.86 mA | R5:165 |
| Current, minimum | About 0.29 mA with a rail return; about 0.20 mA allowing 0.2 V drop at each GPIO | R5:165-166 |
| Shorted-LED branch | About 1.6 mA; worst normal resistor power about 1.6 mW | R5:167 |
| Current rating | Any normal rating is fine; prefer high-efficiency/low-current types characterised near 1-2 mA | Recommendation (general knowledge, not from a local datasheet) |
| Reverse voltage | Not critical: the dies clamp each other near the conducting Vf; still check the rating | R5:186 |
| Colour chemistry | Red, orange, yellow or yellow-green (AlInGaP/GaP; "green" about 565-575 nm). Typical pairs: red + yellow-green, red + orange, red + yellow | General knowledge, not from a local datasheet |

### 2.3 Reject

- 3-pin common-anode or common-cathode parts, and 4-pin parts.
- Blue, white, and InGaN true/pure green: Vf about 2.7-3.3 V gives little or no current from 3.3 V through
  2.2 kohm (general knowledge, not from a local datasheet; R5:164 also excludes assuming high-Vf blue/white).
- Reverse-mount parts.
- Datasheets that do not show which colour lights for which polarity, or how the body is marked.

### 2.4 Package

- Top-view SMD 0603 (1608), 0805 (2012) or 1206 (3216).
- The datasheet must show the colour-to-polarity map and the body marking.

### 2.5 Supporting module parts already proposed

| Part | Value | Source |
| :--- | :--- | :--- |
| Series resistor | 2.2 kohm, 1%, immediately at the tee | R5:153,212 |
| Bleed resistor | None by default | R5:191-193 |

### 2.6 Assembly and sourcing

- Reflow-compatible, tape-and-reel, assemblable by PCBWay or JLCPCB (OIL Entry 51).
- Prefer parts stocked by LCSC/JLCPCB as well as DigiKey and Mouser (owner suppliers, OIL:847).

### 2.7 KiCad 10 built-in library matches

| Item | KiCad 10 name | Note |
| :--- | :--- | :--- |
| Symbol | `Device:LED_Dual_Bidirectional` | Pin 1 = KA, pin 2 = AK in the KiCad symbol |
| Footprint, 0603 | `LED_SMD:LED_0603_1608Metric`; `LED_SMD:LED_0603_1608Metric_Pad1.05x0.95mm_HandSolder` | |
| Footprint, 0805 | `LED_SMD:LED_0805_2012Metric`; `LED_SMD:LED_0805_2012Metric_Pad1.15x1.40mm_HandSolder` | |
| Footprint, 1206 | `LED_SMD:LED_1206_3216Metric`; `LED_SMD:LED_1206_3216Metric_Pad1.42x1.75mm_HandSolder` | Do not use the `_ReverseMount` variant |

Symbol pin numbers must match the footprint pad numbers and the maker's polarity marking.
These are library matches only, not selected parts.

### 2.8 Search terms

- "bicolor LED 2 pin SMD red yellow-green"
- "bi-colour reverse polarity LED 0805"
- "dual colour LED anti-parallel 1206"
- Distributor filters: LED type "bi-colour" or "multi-colour"; configuration "2 lead" or "bi-polar"; colours
  red/orange/yellow/yellow-green; package 0603, 0805 or 1206; mounting "surface mount, top view".

## 3. I/O bank current (closed)

**What it means:** FPGA pins are grouped into I/O banks that share supply pins. Some FPGA families limit the total current
of all outputs in a bank, or between neighbouring supply pins, as well as the current of each pin
(general knowledge, not from a local datasheet).

**MAX10 facts:**

- Per-pin DC output current absolute maximum is +/-25 mA; per-bank or per-package limits are not in local sources (DSM:706).
- 3.3 V LVCMOS output levels are guaranteed at 2 mA: VOL 0.2 V max, VOH VCCIO - 0.2 V min (DSM:700).
  The drive-strength setting must meet those IOL/IOH values (DSM:694-695); this is a capture-time setting.

**Result:** the LED branch draws at most 0.86 mA (R5:165), below 2 mA. The guaranteed output levels hold and the bank
total is not a constraint. +/-25 mA is not a design target. Nothing for the owner to fill in.

## 4. Source key

| Alias | Repo-relative file |
| :--- | :--- |
| OIL | `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` |
| R5 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r5.md` |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |

Open items and the answer sheet are in [open-questions-r5.md](open-questions-r5.md) (O5-2 and O5-3).
