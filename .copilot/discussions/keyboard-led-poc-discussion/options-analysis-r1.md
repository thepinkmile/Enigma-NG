# Options Analysis and PoC Concept - Round 1

**Author:** Morgan (Senior Electronics Engineer), Squad
**Date:** 2026-11-24
**Todo:** `cypher-input-led-independent-rgb-pwm-review`
**Status:** Proposal only - no schematic capture or layout. No design files changed.

Sourcing: figures marked **[V]** are derived from local `design/Datasheets/`; **[T]** are
typical/unverified and need a local datasheet. No web search was used.

---

## 1. Headline

- **Cypher-Input recommendation:**
  1. **C** - I2C scanned-matrix LED driver IC with plain RGB LEDs on a ~4.0 V LED rail.
  2. **D** - MAX10-driven scanned matrix (fallback).
  3. **B** - SK6812MINI-E / SK6805MINI-E addressable pixels: simplest build and assembly, but
     ~1 mA per pixel even when dark, and VDD 3.7-5.5 V.
  4. **A** - existing analog shared-rail drive: ruled out for Cypher-Input. Different colours on
     different keys needs ~2 analog-switch ICs per key.
- **Cypher-Output recommendation:** A (existing analog design) plus a colour-style mux keyed on
  uppercase is the lowest-power choice. B is the worst there: ~40 mA standby to light one lens.
- **Scanning does not save energy.** For the same perceived brightness the average LED current is
  about the same; scanning only changes the peak. This corrects the "row/column scanning cuts
  power" note in `merge-missing-components.md`. The real levers are:
  - a lower brightness target and the light path (keycap and housing);
  - LED-rail voltage (headroom loss above the LED forward voltage);
  - zero current when dark;
  - behaviour: dim baseline, idle timeout, a battery mode with the baseline off.
- **Never put LED current on `3V3_ENIG`.** It comes from 5V_MAIN through the TPS75733 LDO, so it
  costs the same 5 V input power and uses up regulator headroom.

## 2. Assumptions (all to be validated by the PoC)

**Brightness target:**
- ~2 mA average per colour channel per lit key, all three channels on (white-ish worst case),
  i.e. 6 mA average per lit key.
- A pressed key runs at 3x baseline (18 mA).
- Basis, SK6812MINI-E at 12 mA [V]: R 400-700, G 1000-1500, B 200-400 mcd, i.e. ~33-125 mcd/mA.
  2 mA per channel gives ~70-250 mcd per channel before light-path losses.
- Assumes ~50 % loss through the PCB cutout, switch housing and keycap. That loss depends
  entirely on the keycap choice (open question 1).

**Comparison point:** today's spec of 10 mA DC per channel, giving the 1.26 A ceiling.

**Efficiency (rail power = V_rail x I):**

| Drive | Red (Vf ~2.2 V) | Green/Blue (Vf ~3.3 V) |
| :--- | :--- | :--- |
| From 5 V (resistor or constant-current sink) | ~44 % into the LED | ~66 % into the LED |
| From ~4.0 V | ~55 % | ~82 % |

- Vf from the WP154A4SEJ3VBDZGW datasheet at 20 mA [V]: typ R 2.2 V, B/G 3.3 V; max B/G 4.0-4.1 V.
- A resistor and a constant-current sink cost the same at the same rail voltage. **The rail
  voltage is the lever, not the drive type.** ~4.0 V saves ~20 % against 5 V.

**Battery:** LED power at the battery = the 5 V-rail figure / LMQ61460 buck efficiency (assumed
~90 %, unverified).

## 3. Options comparison

Currents at 5 V, design point (6 mA per lit key), for the 26 / 42 / 12-key boards.

| | A: Analog shared rails (existing) | B: SK6812MINI-E addressable [V] | C: I2C matrix driver (IS31FL37xx-class) [T] | D: MAX10 scanned matrix + CC sinks [T] | E: White baseline + RGB highlight [T] |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Per key, lit | 6 mA / 30 mW | 7 mA (1 static + 6) / 35 mW | ~6.1 mA / ~30 mW (~24 mW at 4.0 V) | ~6 mA + sink overhead (~24 mW at 4.0 V) | ~2.5 mA baseline |
| Idle-lit, 26 / 42 / 12 keys | 156 / 252 / 72 mA | 182 / 294 / 84 mA | ~161 / ~257 / ~77 mA | ~160-165 / ~257-262 / ~77-82 mA | ~65 / ~105 / ~30 mA |
| All dark | ~0 (FET leakage) | 26 / 42 / 12 mA if powered [V]; ~0.1 mA gated (AP2331 85 uA Iq [V]) | uA (shutdown) [T] | ~0 (sinks gated) | ~0 |
| Typing (baseline + 1 pressed key) | +12 mA | +12 mA | +12 mA | +12 mA | +18 mA (RGB) |
| Uncapped max | 0.78 / 1.26 / 0.36 A at 10 mA per channel | 0.96 / **1.55** / 0.44 A [V] (SK6805MINI-E: 0.42 / 0.67 / 0.19 A) | set by a global current register [T] | set by the sink current setting | - |
| Cypher-Output, 40 lenses: lit / dark | 6 mA / 0 | **46 mA** / 0.1 mA gated | ~11 mA / uA | ~6 mA + overhead / 0 | n/a |
| LED rail | 5V_MAIN (resistor values TBD) | 3.7-5.5 V [V]; parameters specified only at 4.5-5.5 V; needs a level shifter at 5 V | 2.7-5.5 V [T]; best at ~4.0 V | ~4.0 V | 5 V |
| FPGA pins (42-key) | 0 (pure A) | 1 data + 1 gate enable | 2 (I2C) + shutdown + interrupt, or 0 if CM5 drives it | 6 rows + 21 columns = 27 | ~N one-hot |
| FPGA logic (estimate) | n/a | ~150-200 LE protocol + ~1 kbit frame buffer | ~400-600 LE I2C master | ~300-1300 LE PWM + scan | small |
| Required behaviour | **No, per key.** Yes on Output (style mux on uppercase). A+ variant: yes, with 2x 74LVC2G3157 per key [V] | Yes | Yes | Yes | Partial: baseline colour is fixed, not themeable |
| Future flexibility | Palette only, unless the style lines carry PWM | High: 24-bit per pixel, 1.2 kHz PWM [V] | High: 8-bit PWM + per-LED scaling [T] | Highest: anything gateware can do | Low |
| Assembly | Top-face hand-solder (current), plus 3 resistors per LED | Rear-face reverse-mount SMT, 1 cap per pixel; best for assembly | Rear-face reverse-mount plain RGB (part TBD), no per-LED resistors | As C, plus row FETs and sink ICs | 2 LEDs per key; poor mechanical fit |
| Key risks | Per-key behaviour impossible without A+; resistor loss | 1 mA per pixel static; VDD 3.7 V min; DIN back-powering when gated; parameters unspecified below 4.5 V; ESD 200 V (MM) [V] | No local datasheet; single source; QFN; ghosting; reverse-mount plain RGB availability | Gateware effort; scan EMI; a stalled scan leaves full peak current on one row | Loses theming |

**Operating levers that apply to every option:**
- Dim baseline (Colour1 at 10-30 % of pressed brightness).
- Idle timeout or fade.
- A battery mode with Colour1 off (only the pressed key lit). This takes A, C and D to ~6-18 mA,
  but **B stays at 42 mA or more** unless the chain is split into segments.

## 4. Ranking rationale

**Cypher-Input:**
- **1 - C.** Lowest power in every state (uA when dark, no per-LED standby current). Full per-LED
  PWM, the least FPGA logic, and a lower LED rail is possible. Conditional on the IC datasheet and
  on finding a reverse-mount plain RGB LED.
- **2 - D.** Power equal to C, maximum flexibility, and it fits the MAX10 strategy. Costs more
  discrete parts, more gateware and more EMI. Fallback if C has sourcing problems.
- **3 - B.** Simplest hardware, proven reverse-mount part, local datasheet. But the 42 mA (0.21 W)
  standby current dominates in dim or battery modes. Uncapped it reaches 1.55 A, above today's
  1.26 A ceiling, so gateware must cap it. SK6805MINI-E caps it in hardware at the same
  efficiency per mA.
- **4 - A.** Only practical as A+, which needs ~84 analog-switch ICs and 126 resistors on the
  42-key board.
- **E:** adopt its behaviours (dim baseline, idle timeout, battery mode) on whichever option wins.
  Not recommended as a hybrid LED fit.

**Cypher-Output:** A with a style mux is lowest power and already designed. Use C instead only if
the same LED part on both boards is wanted.

## 5. Key-switch configuration

**Keep the MX form factor:**
- Cherry MX2A-71NB [V]: 19.05 mm pitch, PCB-mount 5-pin. The datasheet's ordering table appears to
  mark the 71NB as RGB-capable with no LED fitted. The text extraction is ambiguous, so this needs
  confirming on the PDF.
- In Kailh/HanElectricity CPG151101S11 MX hot-swap sockets [V: 10 mA / 12 V contacts].
- This keeps rear-face SMT and the MX keycap ecosystem.

**Kailh Choc:** not recommended. Low-profile, needs different sockets and keycaps, and there is no
local datasheet.

**LED position:** north-facing switch LED window, with a reverse-mount LED under a PCB cutout. This
works for B, and for C/D if a plain reverse-mount RGB part exists.
- Clearance between the LED window, the socket and the plastic PCB pins is unverified: there is no
  Cherry MX mechanical drawing locally.
- Choose north or south orientation after the keycap choice (keycap interference).

**Light-path options, best first:**
1. Reverse-mount LED through a cutout.
2. Top-mount LED in the switch window (hand-solder, as today).
3. Discrete light pipe (extra part).
4. Underglow.

**Interaction with the LED choice:** the keycap and light path set the required current more than
any drive topology does.

## 6. PoC board concept

```text
 BENCH 5V IN --[INA219 + shunt]--+--> 5V_MAIN_POC --[TPS75733 LDO]--> 3V3_POC (MAX10, logic)
 VLED_EXT (bench, 3.0-5.0V) -----+--> per-section VLED_x select jumper (5V_MAIN_POC | VLED_EXT)

  +----------------------- MAX10 (single-supply, E144) -----------------------+
  | JTAG: 10-pin USB-Blaster hdr | optional FT232H replica (DEC-102 config)   |
  | config pull-ups, CONFIG_SEL, JTAGEN, osc + internal-osc fallback          |
  | USM emulator: I2C slave @0x39, drives 16 style lines (PWM or static)      |
  | PWM-capture of 16 style lines | key inputs | ENC_DATA[5:0]+ACTIVE_N emu   |
  +--+------------+------------+-------------+--------------+----------------+
     |            |            |             |              |
  [Sec A/A+]   [Sec B]      [Sec C]       [Sec D]        [Sec O]
  6 keys       8 keys +     8 keys +      8 keys         8 lenses, analog one-hot
  shared R/G/B SK6812MINI-E 8 lenses on   2x4 scanned    2N7002K + 74HCT157
  SQ2319ADS +  reverse-mt,  IS31-class    SQ2319ADS rows style mux (uppercase)
  BSS138;      74HCT157     driver; DNP   + CC sinks TBD
  A+ = 74LVC2G3157 per key  dummy-LED
              lvl-shift,    expansion
              AP2331/TPS2065C gate,
              B-ext 34-pixel DNP strip (to emulate a 42-pixel chain)
  each: VLED jumper + Kelvin shunt + INA219 + 0R isolation + scope TPs
  Shared: 1-2 Shift keys, DIP mode select (CTS 219), USM connector (QTS-025 HID side)
```

**Measurement and debug (per section):**
- LED rail and logic rail separated, each with:
  - a 2-pin jumper (remove it to insert a uA/A meter);
  - a Kelvin shunt footprint (Susumu KRL / Panasonic ERJ [V]; 0.1-1 Ohm);
  - an INA219 [V].
- The INA219s (0x40-0x4F) go on their own I2C bus, because PCA9685 can only use 0x40-0x7F.
- Power-gate enable on a jumper override, so wake latency can be tested.
- Scope test points on:
  - the data line before and after the level shifter;
  - pixel 1 DOUT and the last pixel's DOUT;
  - SDA/SCL;
  - matrix rows and columns;
  - the style lines.
- Ground loops next to each test point.

**SK6812 specifics:**
- Timing [V]: 800 kHz; T0H 0.2-0.4 us; T1H 0.58-1.0 us; reset > 80 us.
- The local 74LVC buffers are **not valid 3.3 V-to-5 V shifters**: at VCC 4.5-5.5 V their VIH is
  0.7 x VCC [V]. Use 74HCT157 (TTL-level inputs [V]).
- Also test a lowered VDD (3.7-4.2 V) driven directly at 3.3 V, and the "sacrificial first pixel"
  trick.
- Hold DIN low whenever the chain is gated off, to avoid back-powering through the input clamp.
- Fit one 100 nF capacitor per pixel (the datasheet asks for capacitance between pixels).

**How the 4 colour styles are sourced (DIP-selected):**
- **M1:** the MAX10 emulates the USM - I2C slave at 0x39, 16 style lines out.
- **M2:** a real USM through a QTS-025-01-L-D-RA-P (the same HID-side connector as Cypher-Input
  J3) with the approved pin map. The MAX10 then measures the PWM duty of each style line, or reads
  the USM colour store U1.
- **M3:** a PCA9685 [V] as a candidate for U1. It has 16 channels, which is exactly 4 styles x
  (R, G, B, illumination). **It cannot sit at 0x39:** its address is 1-A5..A0 (0x40-0x7F), and its
  All-Call address 0x70 is on by default. Draw [V]: 6 mA running, 2.2 uA standby.
- **Who uses what:** Option A uses the style lines directly. B, C and D use the colour values.

**Key state:**
- Tap ENC_DATA[5:0] + ENC_ACTIVE_N + the Shift lines: 9 pins instead of 42.
- Cypher-Output's uppercase decode comes straight from the 6-bit code, so the LBD_DEC CPLD does
  not need to output an extra uppercase signal.

**MAX10 support circuitry [T - no local datasheet]:**
- Single-supply SC/SA variant at 3.3 V, with a filtered VCCA.
- 10 k pull-ups on nCONFIG, nSTATUS and CONF_DONE.
- JTAG pull resistors per Intel's guidelines.
- The exposed pad must be soldered.
- Separate shunts on VCC_ONE and VCCIO. Single-supply parts have a higher static current, so
  measure it.
- An SA variant with an ADC could read a local RV1 emulator pot (Bourns 3310 [V]).

**Behaviours the PoC demonstrates for each option:**
- idle at Colour1;
- the pressed key at Colour2;
- Shift held: baseline switches to Colour3;
- an optional Colour4 for shifted + pressed;
- Output: Colour3 if uppercase, otherwise Colour2, and dark when no key is active;
- plus dim baseline, idle timeout and battery mode.

## 7. Candidate parts (proposals only)

**Local datasheet [V]:**
- LEDs: SK6812MINI-E (the SK6805MINI-E 5 mA data is in the same datasheet, but there is no
  ordering information or MPN for it).
- Drivers and logic: PCA9685, 74HCT157-Q100, 74LVC2G3157-Q100, SQ2319ADS, BSS138, SN74LVC2G125
  (JTAG buffering only).
- Power and measurement: INA219, AP2331, TPS2065C (1.5 A), TPS75733, Susumu KRL / Panasonic ERJ
  shunts.
- Controls: Bourns 3310, CTS 219 DIP, Omron B3F.
- Mechanical: Cherry MX2A, CPG151101S11 socket, Samtec QTS/QSS-025.
- Connectors and interface: FT232H, USB4135, SM04B-SRSS-TB (I2C header), ABM8.

**Datasheet needed [T]:**
- Intel MAX10 (10M02SC / 10M04 / 10M08 E144) and its pin-connection guidelines.
- IS31FL3737 / 3741 / 3743A-class driver.
- Constant-current sink ICs (e.g. TLC5916-class).
- Reverse-mount plain RGB LED.
- 74AHCT1G125.
- Other low-standby-current addressable pixels (e.g. WS2812B-2020, SK6805-EC15, APA102-2020).
- MAX10 oscillator.
- Optional adjustable regulator for the LED rail.
- Cherry MX mechanical drawing.
- Screw terminal or banana input.

## 8. Open questions for the product owner

1. Keycap and light path: shine-through legends, or opaque Enigma-style caps with a halo? This
   sets the brightness target.
2. Brightness acceptance criteria, and are battery-mode behaviours (baseline off or dim, idle
   timeout) allowed?
3. Where does the production LED controller live: a new MAX10 on each HID board, the ENC CPLD
   (would need new J4-J6 pins), or the CM5 (only viable for C)?
4. Are the RED/GREEN/BLUE/ILLUMINATION_DRIVE_n_N lines static on/off or PWM? How does RV1 combine
   with them? Which device is U1 (PCA9685 rules out 0x39)?
5. What does Colour4 mean - shifted + pressed?
6. Cypher-Output: keep the lowest-power analog design, or use the same part as Cypher-Input for
   commonality?
7. Should HID controllers get colours by reading the USM over I2C (multi-master), by being written
   to by the CM5 as I2C slaves, or by measuring the style-line PWM?
8. Key state from ENC_DATA/ENC_ACTIVE + Shift, or tap every switch?
9. PoC size: keys per section, which options are mandatory, and is the FT232H replica wanted?
10. Power input (bench or USB-C), and is a uA-capable meter available?
11. Is a ~4.0 V LED rail acceptable in production?
12. MAX10 variant and grade for the PoC. Please supply the [T] datasheets.
13. PCB thickness and cutout sizes for the light-pipe trials.
14. Does TEMPEST apply? Scanned matrices (C/D) and the addressable data stream (B) can leak which
    key is lit through emissions at the scan rate or in the serial data.

## 9. Follow-on impacts (nothing changed)

- **`Power_Budgets.md`:**
  - The 5V_MAIN LED rows would fall from 1.26 A to ~0.25-0.3 A at the design point.
  - A MAX10 on each HID board would add to the `3V3_ENIG` load (current margin 0.78 A).
  - The entry-capacitor bank in DR-CYPI-14a may be reducible.
- **I2C buses:**
  - If the CM5 drives the LEDs on every key press, that traffic justifies a dedicated I2C6 bus.
    With PWM capture or a local controller, folding onto I2C1/I2C2 is feasible.
  - The Cypher INA219 at 0x40 on I2C1 sits inside PCA9685's address range.
  - The 0x39 colour-store address only holds if U1 is not a PCA9685.
- **LED mounting face:** B, C and D with reverse-mount LEDs move the LEDs to the rear face.
  `Design_Spec.md` §2 and `Board_Layout.md` on both HID boards would need updating later.
- **JTAG:** a MAX10 on each HID board adds devices to the HID JTAG hop through the USM, which
  affects Cypher's JTAG software.
- **CPLD grade:** `Certification_Evidence.md` lists 10M02SCE144**C8G**, a commercial-grade part.
  That conflicts with its own -40 to +85 °C requirement. Feed this into `cpld-production-replacement`.
- **Correction needed:** the "row/column scanning cuts power" note in `merge-missing-components.md`
  is wrong, for the reason in section 1.
- **ESD (observation only, not reopening):** the keyswitch lines are next to where users touch. The
  PoC could carry DNP TPD4E05U06 [V] footprints to evaluate protection.
