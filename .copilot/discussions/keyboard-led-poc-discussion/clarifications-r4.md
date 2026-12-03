# Keyboard and LED PoC - Round 4 Owner Clarifications

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-30  
**Status:** Elaborations and open questions for the owner  
**Reflects:** Owner Entries 1 to 18 in `owner-input-log.md` (Entry 18 informational)  
**Companion to:** `poc-capture-readiness-r4.md` (the current plan). `clarifications-r3.md` stays
unchanged; this file carries every item that is still open, in full.

> PROPOSAL ONLY. Nothing in this file is a decision. It assigns no RefDes, BOM row, MPN, FPGA or
> module pin number or DEC, and it changes no production design file. MPNs are quoted as written
> in the repository BOMs. If a value is not in a local document, it is asked here, not guessed.

**How to reply:** answer by item label, for example "Item 37 = (a), Item 41 = (b), accept the
rest". Item numbers keep their `clarifications-r3.md` number; new items start at 34. Each item
has its own heading, so numbers cannot be renumbered by Markdown.

- **BLOCKING:** schematic capture or layout of the affected part cannot start until answered.
- **NON-BLOCKING:** a default is stated. Morgan uses it if you do not answer.
- **Firmware only:** no PCB impact; the answer is needed before testing, not before capture.

Location prefixes: R = `poc-capture-readiness-r4.md`, K = this file.

## 1. Elaborations you asked for

### 1.1 What "Timeout and activity link" means (Entry 17, your #8 reply)

That r3 heading grouped the questions about turning the keyboard backlight down when nobody is
typing.

- **Timeout:** the USM MAX10 makes the theme colours, so it controls the backlight. If no key is
  pressed for a set time, the USM firmware dims (or turns off) the keyboard backlight to save
  power. The next key press, or the wake button, brings it back (Entries 5, 13, 15).
- **The problem:** most keys are wired to the HID MAX10, not the USM. Without help, the USM cannot
  see that an ordinary key was pressed, so it would time out while you are typing.
- **Activity link:** one wire from the HID MAX10 to the USM MAX10 that tells the USM "a key was
  pressed". You named it `ENC_ACTIVE_N` (Entry 17 item 11). Space, Enter and the wake button
  already go straight to the USM, so the USM sees those itself.

The questions that remain under this heading are Items 9, 10, 14 and 39. All of them are firmware
only. Item 12 (the link break) is answered.

### 1.2 Item 2 - Is a per-pin pull-up / pull-down / none jumper possible?

**Yes.** Recommended form: a **1x3 2.54 mm header with the signal in the centre**, one per biased
pin, and one shunt.

| Header pin | Connection | Shunt on | Result |
| :--- | :--- | :--- | :--- |
| 1 | 10 kohm (`ERJ-2RKF1002X`) to `3V3_ENIG` | 1-2 | Pull-up |
| 2 (centre) | The module pin's signal net | none, or parked on one pin | No external bias: weak pull-up during configuration; in user mode, whatever the firmware sets (Entry 9) |
| 3 | 1 kohm (`ERJ-2RKF1001X`) to GND | 2-3 | Pull-down |

- **Your 2x2 also works:** one pin pair is signal to pull-up resistor, the other is signal to
  pull-down resistor, and a shunt on one pair selects that bias. It is a valid choice if you have
  2x2 headers in stock.
- **Why 1x3 is recommended over the 2x2:** the 2x2 has two shunt positions, so both pull-up and
  pull-down can be fitted at once. On a 1x3 one shunt can only make one connection, so that
  mistake is impossible. It also uses 3 pins instead of 4 and a narrower footprint.
- **Why these values:** the MAX10 weak pull-up during configuration is 7, 12 or 34 kohm
  (minimum, typical, maximum; local MAX10 markdown section 5.5, DS p.15 Table 17). A pull-down
  must beat the strongest (7 kohm) and hold the pin below VIL max 0.8 V (section 5.6, Table 20):
  maximum pull-down = 0.8 x 7k / (3.3 - 0.8) = 2.24 kohm, or 2.10 kohm at 3.465 V. 1 kohm gives
  0.41 V (0.43 V worst case), a clear LOW. The 10 kohm pull-up keeps the pin above VIH min 1.7 V
  even with the 10 uA maximum leakage (0.1 V drop). Both resistors already exist in the
  Consolidated BOM (lines 84 and 80).
- **If both positions are fitted (possible on a 2x2):** 10 kohm up and 1 kohm down form a divider
  at 0.30 V, 0.30 mA. With the 7 kohm internal pull-up as well: 0.645 V, 0.64 mA. The pin reads
  LOW, nothing is damaged, but the pull-up setting is silently lost. A 1x3 prevents this.
- **In user mode:** a MAX10 output driving HIGH into the 1 kohm pull-down sources 3.3 mA (per-pin
  absolute maximum 25 mA, Table 4). With all 38 default headers set to pull-down and every pin HIGH,
  about 125 mA. Remove all shunts for power ranking.
- **How many:** one header per biased pin. Default 38 (Item 37): 12 USM theme outputs, 18 HID
  Input-side drive/control outputs, 6 HID Output-side outputs, the raw wake input and the USM end of
  `ENC_ACTIVE_N`.
- **Area cost:** about 71 mm^2 per pin, including the two 0402 resistors and a label. A strip of 12
  at 5.08 mm column pitch is about 61 x 14 mm. 38 pins total about 2700 mm^2 (about 52 x 52 mm),
  roughly 62% of one 57.15 x 76.20 mm key region. All 82 used pins would need about 5800 mm^2.
- **Parts:** no 1x3 header, 1x2 header or shunt exists in any repo BOM (candidate needed, Item 33).
  The DIP switch `219-6LPSTR` (line 154) was considered and rejected: one switch per position
  still allows up and down together, and it is harder to probe.
- **Rejected alternative:** a shared bias bus per group. It cannot set pins independently.
- **Rule change:** this adds external parts that Entry 9 ("internal weak pull-up, no other
  components") excluded. Item 42 asks you to confirm the exception.

### 1.3 Item 4 - Where is the "star" bulk-capacitor pattern defined?

**Found:** `design/Standards/Global_Routing_Spec.md`, section 3, lines 160-164 (Bulk Entry Bank
Rule): "5x 10uF X7R 50V (1206) bulk decoupling capacitors per board, per power rail ... placed at
the rail entry point in a Symmetrical Star/Spoke pattern". Standard part `CL31B106KBK6PJE`.
Voltage derating is at line 164.

**Not found:** a tantalum, or any centre part. No rule or board document places a capacitor at the
centre of the star. The centre of the star is the rail entry copper (the hub, or the entry via).
The repository rules exclude tantalum:

- `design/Electronics/Controller/Design_Spec.md` line 77 (DR-CTL-19): "No electrolytics or
  tantalum - ceramic X7R only per project certification standard".
- `design/Design_Log/DEC-030_5v-main-backup-switchover-transient-fix-r14-r30-c35.md` lines 42-43:
  a MnO2 tantalum was evaluated and rejected (ESR, and an unsafe short-circuit failure mode).

Boards that apply the star bank: `design/Electronics/Controller/Design_Spec.md` line 326,
`design/Electronics/Stack-Input/Design_Spec.md` line 51 (DR-EXT-11) and lines 267-268,
`design/Electronics/Stack-Output/Design_Spec.md` line 54 (DR-EXT-13) and line 191. The other GRS
"Star-Burst" (line 200) is a mounting-hole copper relief, not a capacitor pattern.

r4 therefore copies the GRS bank as written: five 10 uF 1206 capacitors per present rail in a
symmetrical star around the entry point, no centre part. Item 38 asks you to confirm.

### 1.4 Item 6 - Is the assembly face a non-issue?

**Agreed on the naming.** `design/Standards/Global_Routing_Spec.md` section 2.2 (lines 67-72) and
section 2.3.1 (lines 88 and 95) define L1 as the component layer with single-sided assembly on L1.
Calling the face the parts are assembled on "L1", whatever way up the board is used, satisfies
that rule. r4 withdraws the r3 "PoC assembly exception".

**What the naming does not remove** (not a counter-argument, but it still needs a plan): the key
switches sit on the other face, the user face (L4). The hot-swap sockets `PG151101S11` are on L1
and the switches `MX2A-71NB` plug in from L4. Anything that must be seen or touched from the user
face needs a decision:

- per-key south LEDs, which must shine into the switch's LED window (Item 41, BLOCKING);
- the lens LEDs: `WP154A4SEJ3VBDZGW/CA` is a 5 mm through-hole part, so it can be inserted from
  L4 and soldered on L1;
- the wake button `B3F-1070` and RV1 `3310P-001-503L`, both through-hole, same method;
- the six-bit display LEDs: the existing `150060VS75000` is an 0603 SMD part, so on L1 it faces
  away from the user (Item 43);
- probe points, jumpers and bias headers (Item 43).

One repository document uses the opposite naming: `design/Electronics/Cypher-Input/Board_Layout.md`
lines 18-30 and DR-CYPI-04 (`design/Electronics/Cypher-Input/Design_Spec.md` line 132) put the
sockets on the "rear face (L4)". Item 44 records this for close-out.

### 1.5 Item 31 - Samtec KiCad files (result)

You were right. They exist in `src/Electronics/Library/`:

- symbols in `SamacSys_Parts.kicad_sym`: QTS and QSS, -025 and -050 positions, vertical (`-A`,
  `-A-GP`) and right-angle (`-RA`, `-RA-WT`) variants;
- footprints in `SamacSys_Parts.pretty/`: `SAMTEC_QTS-025-*`, `SAMTEC_QTS-050-*`,
  `SAMTEC_QSS-025-*` and `SAMTEC_QSS-050-*`;
- 3D models in `3D_Models/` and `SamacSys_Parts.3dshapes/` for the same set.

Not yet done: pad-map validation against the Samtec drawings (G2 work, no owner action). No -075
size exists; it is needed only if the module pinout asks for it. No download is needed.

### 1.6 Item 33 - Option-circuit parts found in the existing BOMs (result)

All board BOMs and `design/Electronics/Consolidated_BOM.md` were searched read-only. The full map,
with line numbers, is R6.3. Summary:

- **Existing parts cover:** the theme and lens muxes (`74HC157PW-Q100,118`), wake debounce
  (`NL27WZ14DFT2G-Q`), dimmer timer (`MIC1555YM5-TR`), RV1 (`3310P-001-503L`), wake button
  (`B3F-1070`), lens RGB LED (`WP154A4SEJ3VBDZGW/CA`), source/sink transistors
  (`SQ2319ADS-T1_BE3`, `BSS138`, `BSS138LT1G`), all resistor and capacitor values used so far, the
  debug LED (`150060VS75000`), JTAG bridge (`FT232HL-REEL`, `SN74LVC2G125DCUR`, `435F12012IET`),
  LDO (`TPS75733KTTRG3`), protection, current shunt and monitor, Samtec connectors, hot-swap
  socket (`PG151101S11`) and key switch (`MX2A-71NB`).
- **No existing part, candidate needed:** per-key SMD RGB LED (Cypher-Input DR-CYPI-06 is still a
  placeholder), addressable pixel (datasheet only), PWM controller (datasheet only), matrix or
  constant-current driver, 1x3 bias header, 1x2 link header, shunt, banana jacks, lens/diffuser,
  dedicated debouncer, 3V3 buck alternative, any new timing-passive values and a data-capable USB
  device receptacle (Item 45).
- **Keycap data:** not needed (Entry 17 item 33).

The switch measurements you offered are listed in Item 33.

## 2. Open items: test signals, activity link and timeout

### Item 8 - Test stimuli - NON-BLOCKING (default stated)

**Background (plain English):** to test the PoC, something has to make the keys light up, change
theme, press Shift, time out and wake. Item 8 asks where those test signals come from. There are
four possible sources:

- **Your JTAG firmware images.** You load an image into each MAX10 over the USB-JTAG bridge. The
  image itself can generate a test pattern, for example cycle the themes or fake a key press,
  with no extra hardware.
- **The physical keys and the wake button.** Pressing real switches on the board, exactly as a
  user would.
- **Spare pads.** The plan already reserves 2 uncommitted bench-test pins on the USM module and 2
  status/test pins on the HID module (R5.2, R5.3), each brought out to a probe pad. A firmware
  image can use them as extra inputs or outputs, for example a trigger output for the scope.
- **A dedicated injection header.** A small header where a bench signal generator is connected to
  push a signal into the board, for example a PWM waveform in place of the on-board dimmer timer.
  The plan already has one such input: OPT-DIM-STIM, an isolated 3.3 V-safe PWM input for the
  dimmer (R3).

**Question:** is (a) enough, or do you want (b)?

- **(a)** JTAG firmware images, the physical keys and wake button, the spare pads and the existing
  OPT-DIM-STIM input. No other stimulus hardware.
- **(b)** As (a), plus a dedicated stimulus header carrying a protected signal-generator input to
  selected HID and USM pins (one 2.54 mm header, series resistor and clamp per input; the number
  of inputs is yours to choose).

**Recommendation:** (a), which is also the default. Firmware images can reproduce any key or theme
sequence. OPT-DIM-STIM already covers the one analog-style signal (dimmer PWM) where a signal
generator adds value. (b) adds parts, area and a back-power risk if the generator stays connected
while the board is unpowered.

**Impact:** before capture only if you choose (b) (header location and pin use). Otherwise before
testing. Ref: R8.2 DECISION-STIMULI; `clarifications-r3.md` item 8.

### Item 9 - Form of the `ENC_ACTIVE_N` signal - NON-BLOCKING (firmware only)

**Background:** see 1.1. `ENC_ACTIVE_N` is one wire, HID MAX10 output to USM MAX10 input, LOW
active. Item 9 asks what the HID firmware does on that wire when a key is pressed.

- **(a) Level:** the wire stays LOW for as long as any debounced key is held, and returns HIGH
  when all keys are released.
- **(b) Pulse:** the wire goes LOW for a fixed short time (for example 1 ms) on each new press,
  then returns HIGH even if the key is still held.
- **(c) Toggle:** the wire changes state (HIGH to LOW, or LOW to HIGH) on each new press.

**Why it is firmware only:** in every option it is the same single wire, between the same two
pins, with the same jumper and probe. Only the HID firmware that drives it and the USM firmware
that reads it change. You can change your mind at any time by loading new images, so the PCB is
not affected.

**Recommendation:** (a), which is also the default. A level is easy to see on a probe or a scope,
and the USM cannot miss it even if it samples slowly. A pulse can be missed if the USM is busy, and
a toggle can get out of step after a reset.

### Item 10 - Which keys count as activity - NON-BLOCKING (firmware only)

**Background:** the timeout restarts whenever the USM sees "activity". Space, Enter and the wake
button are wired to the USM, so the USM sees them directly. Every other key is wired to the HID,
and the USM sees it only through `ENC_ACTIVE_N`. The question is whether a key that produces no
character, such as Shift pressed on its own, should keep the light on.

- **(a)** Every key counts. The HID drives `ENC_ACTIVE_N` for every debounced HID key, Shift
  included. The USM also counts Space, Enter and wake locally.
- **(b)** Only keys that produce ENC_DATA count. The HID drives `ENC_ACTIVE_N` only for a
  character key, as the production `KBD_ENC` does (Item 39); Shift alone does not keep the light
  on.

**Recommendation:** (a), which is also the default. If you hold Shift and look for a key, the
backlight should not go dark. Firmware only: same wire, same pins. Item 39 records that (a) is
different from the production meaning of `ENC_ACTIVE_N`.

### Item 12 - Which link is broken - ANSWERED (please confirm)

**Background:** "the link" is the `ENC_ACTIVE_N` wire between the HID module and the USM module
(1.1). Item 12 asked whether that wire should have a removable break, so that it can be opened for
two tests:

- **No-activity timeout test:** with the wire open, the USM sees no HID activity, so you can check
  that the timeout fires while keys are still being pressed on the HID side.
- **Isolation:** with one module unpowered, an open link stops the powered module from driving
  current into the unpowered one (back-powering).

**Your answer (Entry 17):** a jumper on the PoC board, a 0 ohm part on the Encoder_Module.

**Applied in r4:** a 2-pin 2.54 mm jumper, OPT-LINK-ACTIVE, at the boundary probe
`TP-HU-ENC-ACTIVE-N` (R2.3, R3). With the shunt removed, the USM input is held HIGH (inactive) by
its pull-up or bias header, so it never floats. Any link on the module itself uses a 0 ohm part;
the existing 0402 part is `ERJ-2GE0R00X` (Consolidated BOM line 242). **Please confirm** this is
what you meant; no other option is open.

### Item 14 - Timeout firmware settings - NON-BLOCKING (firmware only, not yet answered)

**Background:** the timeout is in USM firmware (Entry 15). It needs settings: how long with no
activity before it acts, whether it dims or turns the backlight off, the dim level, and whether it
is enabled at all in the first (baseline) firmware image.

- **(a)** Disabled in the baseline image, so first power-on tests are not disturbed. Your test
  images enable it and set the duration and the dim-or-off mode. Dim, not off, is the default mode
  (Entry 5).
- **(b)** Enabled in the baseline image with a fixed duration and dim level that you choose now.

**Recommendation:** (a), which is also the default. Settings change by loading a JTAG image, so no
timeout DIP switch or jumper is needed. No PCB impact.

### Item 39 - PoC meaning of `ENC_ACTIVE_N` versus production - NON-BLOCKING (new, default stated)

**Background:** you chose `ENC_ACTIVE_N` as the activity net, with its meaning set in firmware
(Entry 17 item 11). The production documents already use that name with a narrower meaning: the
production `KBD_ENC` "asserts `ENC_ACTIVE_N` LOW when a debounced key event is active"
(`design/Electronics/Encoder_Module/Design_Spec.md` lines 60-62 and `Board_Layout.md` line 184),
and an earlier Squad reply noted that Shift, Space and Enter never raise it
(`squad-replies-q4-q8.md` lines 146-147, cited by `clarifications-r3.md` item 10). The name also
appears in Cypher, Cypher-Input, Cypher-Output and several DECs (for example DEC-042).
If Item 10 stays at (a), the PoC signal is wider than the production one.

- **(a)** Use the name `ENC_ACTIVE_N` on the PoC, with the meaning your firmware gives it (Item 10
  default). Record the difference, and review the production meaning at close-out (R10.1).
- **(b)** Keep the production meaning on the PoC too, and change Item 10 to (b).

**Recommendation:** (a). It follows your Entry 17 answer, has no PCB impact and changes no
production document now. This is a conflict between an owner answer and repo data, so it is
recorded here rather than resolved silently.

## 3. Open items: PoC board

### Item 33 - Option-circuit parts and key-switch measurements - BLOCKING (key-region footprint)

**Part 1, BOM mapping (result):** see 1.6 and R6.3. Most functions map to existing parts. For each
"candidate needed" row, choose:

- **(a)** you supply an MPN with a local datasheet (PDF, or markdown in `design/Datasheets/`);
- **(b)** the patch stays unpopulated on the first build, with only a generic footprint area
  reserved.

**Recommendation:** (a) now for the per-key RGB LED (it decides the key footprint with Item 41),
the 1x3 bias header, the 1x2 link header, the shunts and the USB receptacle (Item 45). (b) for the
matrix/constant-current driver, PWM controller, addressable pixel, banana jacks, buck alternative
and dedicated debouncer until you choose them.

**Part 2, the switch in the repo:** the key switch is Cherry `MX2A-71NB`
(`design/Electronics/Cypher-Input/Design_Spec.md` line 133, DR-CYPI-05, and line 319; BOM lines in
`Cypher_Input_26_Char_Design.md` line 95, `Cypher_Input_10_Numeric_Design.md` line 101 and
`Cypher_Input_64_Char_Design.md` line 123). What the repo already holds:

- `design/Datasheets/Cherry-MX2A SILENT RED-datasheet.md`: 19.05 mm grid, pre-travel 1.9 mm, total
  travel 3.7 mm, 45 cN, bounce under 1 ms. **No mechanical dimensions.**
- No Cherry MX switch footprint exists in `src/Electronics/Library/`.
- The hot-swap socket footprint does exist:
  `src/Electronics/Library/SamacSys_Parts.pretty/PG151101S11.kicad_mod` (plus an `SW_` variant),
  with 3D models in `3D_Models/` and `SamacSys_Parts.3dshapes/`. It has two 3.0 mm non-plated
  contact holes at (+3.175, +1.27) and (-3.175, -1.27) mm, 6.35 mm apart in X and 2.54 mm in Y,
  and two SMD pads at (+/-6.725, +/-1.27) mm. It has **no** centre-post hole, no peg holes and no
  LED opening, so it cannot tell us where the switch centre or the LED window sits. That is what
  your measurements give.
- Entry 1 figures, from a web search and still unverified: housing 15.63 x 15.63 mm; height
  18.5 mm total, 15.2 mm above the board; LED centre 5.08 mm from the centre post; recess for
  packages up to about 1.6 x 1.7 x 0.6 mm.

**Part 3, what to measure.** Calipers to 0.05 mm, each value measured twice. Use this convention:

- Look at the switch from the **top** (keycap side) with the LED window towards you. That edge is
  **south**.
- **Origin** = the centre of the large round centre post on the bottom of the switch.
- **X** positive to the right, **Y** positive towards the LED window (south).
- When you turn the switch over, left and right swap. Say which view you used for each value.

Please return the values in a table using these IDs:

| ID | Measure | Return as |
| :--- | :--- | :--- |
| M1 | Housing outline: width (X) x depth (Y) of the bottom housing at its base, and at the plate-clip level | mm x mm, two pairs |
| M2 | Heights from the bottom housing face (where it sits on the board): (a) to the stem top; (b) to the tip of the centre post; (c) to the tips of the metal contact pins; (d) total, pin tip to stem top | mm, four values |
| M3 | The two metal contact pins: X and Y of each pin centre from the centre post. Say which pin is nearer the LED window | mm, X/Y per pin |
| M4 | Contact pin section: diameter if round, or width x thickness if flat | mm |
| M5 | Centre post: diameter at the base and at the tip | mm, two values |
| M6 | Plastic locating pegs: how many (0 = 3-pin plate-mount, 2 = 5-pin PCB-mount); X, Y, diameter and length of each | count, then mm |
| M7 | LED window or slot: X and Y of its centre; width (X) and length (Y); clear window or open slot; recess under it in the bottom housing, width x length x depth | mm, plus "window" or "slot" |
| M8 | LED lead holes in the bottom housing (for a through-hole LED): present or not; if present, X/Y of each and diameter | yes/no, then mm |
| M9 | Plate clips: the gap between the clip catch and the top-housing ledge (the plate thickness the switch expects); do you have a plate | mm; yes/no |
| M10 | Optional: pre-travel and total travel, only if your parts are not `MX2A-71NB` | mm |
| M11 | Optional, if you have a `PG151101S11` socket: fit a switch and measure X/Y from the centre post to each socket contact hole | mm |
| M12 | References: photos of top, bottom and side next to a ruler; the bag or box label (part number, manufacturer, date code) and the seller | photos and text |

**Why each matters:** M3, M5 and M6 place the footprint holes. M7 and M8 decide where the per-key
LED goes and its maximum size (Item 41). M2 checks that the pins reach the socket through the
1.6 mm board. M1 and M9 set clearances and whether a plate is needed. M12 confirms the part number.
Keycap data is not needed (Entry 17).

**Sub-question, plate or no plate:**

- **(a)** No plate. Suitable if M6 shows a 5-pin PCB-mount switch, whose pegs hold it square.
- **(b)** A plate fixture of the thickness from M9, needed for a 3-pin switch to stay square.

**Recommendation:** (a), unless M6 shows a 3-pin switch.

### Item 34 - Space/Enter sites and key count per region - NON-BLOCKING (new, default stated)

**Background:** Entry 17 item 1 says Space and Enter are not duplicated per illumination option;
they use the same standard theme circuit as normal keys. Space and Enter return to the USM
(Entries 4, 5).

- **(a)** Space and Enter sites only in the reference region R-A, wired to the USM. In R-B and R-C
  those two sites are ordinary cipher keys. The shared HID key bus is 11 inputs (10 keys plus one
  logical Shift); R-A uses 9 of them (R5.3).
- **(b)** Space and Enter sites in every region, each pair returned to the USM through the region
  selector. Same USM pin count, more selector channels.
- **(c)** No Space/Enter sites at all; their colour is the same circuit as any key.

**Recommendation:** (a). The USM returns are tested once, and the other regions test more cipher
keys.

### Item 35 - Output lens set and theme nets to the Output side - NON-BLOCKING (new, default stated)

**Background:** Entry 17 item 1 asks for a single example set of lenses showing all the themes
from your 6-bit value, unless Squad can argue otherwise. Morgan does not argue otherwise. r3 had a
three-lens bank per Output option: O1 (shared RGB mux, one-hot lens sinks), O2 (constant current)
and O3 (addressable pixel). r4 keeps O1 only, with O4 interchangeable lens/diffuser fixtures on the
same three lenses. The Output uses colours C2 and C4 (Entries 4, 9), so 6 theme nets go from the
USM to the Output side.

- **(a)** One set of three lenses, O1 drive, 6 theme nets (C2, C4) to the Output side.
- **(b)** As (a), but all 12 theme nets (C1 to C4) to the Output side, if "shows all the themes"
  means the lenses should also show C1 and C3. Adds 6 nets, 6 probes and mux inputs.

**Recommendation:** (a). It matches the production Output colour rule.

### Item 36 - Location of the six-bit display - NON-BLOCKING (new, default stated)

**Background:** your 6-bit value drives the lenses and is shown on six binary LEDs (Entry 17 item
1). r3 drove those LEDs from the HID Input side.

- **(a)** At the Output (O) edge, next to the lenses. HID side split: Output 12 / Input 44.
- **(b)** At the Input (I) edge, as in r3. Split: Output 6 / Input 50.

**Recommendation:** (a). The display sits next to the lenses it describes, and fewer Input-side
pins means less overflow onto the module's bottom connector. Total pins are the same.

### Item 37 - Which pins get a bias header - NON-BLOCKING (new, default stated)

**Background:** see 1.2. Each header costs about 71 mm^2.

- **(a)** 38 pins: the outputs whose start-up state the experiments examine (12 USM theme outputs,
  18 HID Input-side drive and control outputs, 6 HID Output-side lens and control outputs), plus
  two inputs that must not float (the raw wake input and the USM end of `ENC_ACTIVE_N`). About
  2700 mm^2.
- **(b)** All 82 used user pins. About 5800 mm^2, about 1.3 times one key region.
- **(c)** The 36 outputs only. About 2550 mm^2; wake and `ENC_ACTIVE_N` then rely on the internal
  pull-up.

**Recommendation:** (a). Key inputs and the display do not need one: a released key is held HIGH by
the internal pull-up and pressed to GND by the switch, as Entry 9 intended.

### Item 38 - Centre part in the star bulk bank - NON-BLOCKING (new, default stated)

**Background:** see 1.3. The GRS star bank has no centre part, and repo rules exclude tantalum.

- **(a)** No centre part. Copy the GRS bank as written: five 10 uF X7R 1206 per present rail.
- **(b)** Add a centre tantalum. This conflicts with DR-CTL-19 and the DEC-030 rejection, and would
  need a GRS change and a new DEC.
- **(c)** An unpopulated centre footprint on the PoC only, for a ceramic part if a test needs it.

**Recommendation:** (a). If you remember a specific document that shows a centre part, please name
it and it will be re-checked.

### Item 40 - USM module orientation - NON-BLOCKING (new, default stated)

**Background:** the HID module is rotated 90 degrees clockwise so its power/JTAG side faces the
board power input (Entry 16 item 26).

- **(a)** Rotate the USM module the same way, so both modules have the same orientation and both
  power/JTAG sides face P/J (R7.3).
- **(b)** Leave the USM module unrotated.

**Recommendation:** (a). Identical modules in identical orientation keep the power and JTAG
routing the same for both. Layout only; no pin count change.

### Item 41 - Per-key LED mounting now that L1 is the assembled face - BLOCKING

**Background:** the switches are on the user face (L4) and their sockets are on L1 (1.4). Each key
LED must sit south of the switch centre and shine into the switch's LED window (Entry 1). Machine
assembly is single-sided on L1 (GRS).

- **(a)** A reverse-mount SMD RGB LED on L1, shining up through a hole in the board under the
  switch's LED window. All SMD parts stay on L1 for machine assembly. Needs a reverse-mount
  candidate (candidate needed) and the window position and size from M7.
- **(b)** A normal top-emitting SMD LED on the user face (L4), inside the switch recess,
  hand-soldered after assembly, as production Cypher-Input does
  (`design/Electronics/Cypher-Input/Board_Layout.md` lines 18-22). Needs a package that fits the
  recess (M7).
- **(c)** A through-hole LED from the user face. Too large for the recess; not recommended.

**Recommendation:** (a), with (b) as the fallback if no suitable reverse-mount RGB LED is found.
(a) keeps all SMD assembly on one face, and the addressable pixel family (K4) uses the
reverse-mount SK6812MINI-E class anyway, so every family shares one aperture pattern.

**Why BLOCKING:** the key-region footprint (hole or top-face pads) cannot be drawn without it.

### Item 42 - Bias headers versus the Entry 9 internal pull-up rule - NON-BLOCKING (new, default stated)

**Background:** Entry 9 (`owner-input-log.md` line 353): "All signals should be active-low. The
FPGA is easier to configure with an internal weak pull-up, so no other components are needed on
the board for this." The bias headers you asked for in Entry 17 item 2 add external parts.

- **(a)** The headers are an explicit PoC test exception. With no shunt fitted, every pin behaves
  exactly as Entry 9 describes. Production is unaffected.
- **(b)** Keep Entry 9 strictly and drop the headers (Item 2 option (b) without bias).

**Recommendation:** (a). It is your later answer, and the "no shunt" position preserves Entry 9.

### Item 43 - Face for probes, jumpers, headers and controls - NON-BLOCKING (new, default stated)

**Background:** with all machine-assembled parts on L1 and the keys on L4, the bench parts need a
face. The six-bit display LED `150060VS75000` is an 0603 SMD part, so on L1 it faces away from the
user.

- **(a)** Mixed through-hole: test loops, 1x3 and 1x2 headers, the wake button, RV1 and the lens
  LEDs are through-hole, inserted from the user face and soldered on L1. Test loops can be reached
  from both faces. The display stays SMD on L1.
- **(b)** Everything on L1. The board sits on standoffs and is turned over to probe or set jumpers.
- **(c)** As (a), but the bias headers in an edge strip on L1, reachable from the board edge.

**Recommendation:** (a). If you want to read the display from the user face next to the lenses, a
through-hole or reverse-mount display LED is needed (candidate needed); say so in your reply.

### Item 44 - Cypher-Input layer naming - NON-BLOCKING (close-out note)

**Background:** you agreed that L1 is the assembled face (1.4). Production Cypher-Input uses the
opposite naming: the sockets and all machine-assembled parts are on the "rear face (L4)" and the
LEDs and switches are on the "top face (L1)" (`design/Electronics/Cypher-Input/Board_Layout.md`
lines 18-30; DR-CYPI-04 at `Design_Spec.md` line 132).

- **(a)** Record it now, and align the Cypher-Input naming at close-out (candidate DEC CD-12).
- **(b)** Leave Cypher-Input as it is.

**Recommendation:** (a). No PoC impact.

### Item 45 - USB connector for the JTAG bridge - NON-BLOCKING (new, default stated)

**Background:** the on-board FT232H bridge needs a USB 2.0 device receptacle with D+ and D-. No
existing repo part fits:

- `USB4135-GF-A` (Consolidated BOM line 62, Power Module J5) is a 6-position power-only USB-C
  receptacle: VBUS, GND, CC1 and CC2, with no D+/D- (`design/Electronics/Power_Module/Design_Spec.md`
  lines 792-793).
- `48406-0003` (line 112, Controller) is a Type-A host receptacle, the wrong gender for a device.
- Cypher has no USB receptacle: its USB D+/D- arrive from the Controller on J2
  `QTS-025-01-L-D-RA-P` (`design/Electronics/Cypher/Design_Spec.md` line 76).

Options:

- **(a)** A USB-C receptacle with USB 2.0 data pins (candidate needed). A USB-C device also needs
  CC termination resistors; their value is not in local data and comes with the candidate's data.
- **(b)** A micro-B or full-size B receptacle (candidate needed). No CC resistors.
- **(c)** No on-board USB. Use only the isolated external JTAG header (OPT-JTAG-SOURCE, R3) with
  your own programmer.

**Recommendation:** (a), using a part you have or prefer. It keeps the FT232H reference circuit
(DEC-102). (c) is the fallback if you would rather not add a new connector.

### Item 46 - ID straps on the PoC carrier - NON-BLOCKING (new, default stated)

**Background:** the module is role-agnostic, and the carrier chooses any ID pins (Entry 16 item 23).

- **(a)** No ID straps on the PoC. The two I2C-capable pins and any address pins are NC.
- **(b)** Add strap positions (pull-up or pull-down per pin) for a few ID pins.

**Recommendation:** (a). The two modules are told apart by their position in the JTAG chain (USM
first, then HID), and the bias header pattern can be added later if a test needs straps.

## 4. Module-side items (decided in the module folder)

These items belong to the Encoder_Module design, which is tracked separately in
`.copilot/discussions/max10-encoder-module-discussion/` (path only; Entry 17 item 29). They are
listed here so the open list is complete. The PoC carrier needs one thing from that folder: the
module pinout proposal, with the outline, connector positions and pin numbers for the USM 23 and
HID 59 user signals plus the JTAG and power contacts (R2.3, R5).

### Item 16 - GND bar and pin pattern - ANSWERED (Entry 17), module folder

Your answer: all connectors are the same family with a central GND bar; at most two I/O sit next
to each other between GND pins (G, IO, IO, G or G, IO, G). It makes sense as a rule. The
module folder checks your "pin 25 as the GND bar" reading against the Samtec drawings and the
existing repo maps (for example `design/Electronics/Stack-Output/Board_Layout.md` line 46,
"center GND bar at column 13 (pins 25/26)"). No action from you now.

### Item 17 - Connector count and visual layout - ANSWERED (Entry 17), module folder

Your answer: the top connector carries 3V3 and GND, JTAG, the I2C-capable pins and about 3
address I/O; other positions are free to use; Squad prepares a visual layout for review. That
visual comes from the module folder. No action from you now.

### Item 18 - Top connector contents - ANSWERED (Entry 17), module folder

Your answer: nCONFIG, nSTATUS, CONF_DONE and JTAGEN are not exposed; JTAGEN is set on the module
by a 0 ohm part. For reference, these are the MAX10 configuration control and status pins (in
general terms: nCONFIG restarts configuration, nSTATUS and CONF_DONE report its progress, and
JTAGEN chooses whether the JTAG pins act as JTAG). Their exact behaviour is in the Configuration
User Guide, which is not local (Item 30). r4 gives the carrier no connection to them (R5.1).

### Item 21 - Which pull resistors, and which status LED - OPEN (elaboration; module folder decides)

You asked "Pull resistors for what? And what status LED?". You did not specify them; r3 proposed
them.

- **The pull resistors** hold the MAX10's JTAG pins (TCK, TMS, TDI, TDO) and configuration pins
  (nCONFIG, nSTATUS, CONF_DONE, DEV_CLRn) at a known level, so they never float while nothing
  drives them. Without them, a floating JTAG or configuration pin can stop the device
  configuring, or make it reconfigure at random.
  - The local third-party 10M04SA reference board (not authoritative for the SC device) uses 10
    kohm pull-ups on all four JTAG pins and 2.7 kohm pull-ups on DEV_CLRn, nSTATUS, nCONFIG and
    CONF_DONE (local MAX10 markdown section 7, lines 772 and 781).
  - The repo JTAG convention elsewhere is TCK 10 kohm pull-down and TMS 10 kohm pull-up
    (`design/Electronics/Stack-Output/Design_Spec.md` line 60, DR-SOUT-05). The old MAX II
    module used TMS and TDI 10 kohm pull-ups, a TCK 10 kohm pull-down and a reset pull-up
    (`design/Electronics/Encoder_Module/Design_Spec.md` lines 228-232).
  - The values the 10M04SC itself requires are not in local sources; they come from the Pin
    Connection Guidelines (Item 30).
  - r3 also proposed a TDO series resistor near the device, as on the old module (R6, 75 ohm,
    lines 233-235).
- **The status LED** was the old production Encoder_Module D1 with R1, an active-low debug LED on
  one user pin (`design/Electronics/Encoder_Module/Design_Spec.md` line 200; BOM lines 267 and
  271). Entry 17 item 7
  makes the old specs irrelevant, so it is optional. The reference board instead lights an LED
  from CONF_DONE, showing "configured". Existing parts exist if wanted: `150060VS75000` with
  `ERJ-2RKF3300X`.

Options (the module folder makes the final proposal):

- **(a)** JTAG and configuration pull resistors on the module as the SC documents require, and no
  status LED.
- **(b)** As (a), plus one status LED (on a user pin, or from CONF_DONE).

**Recommendation:** the pull resistors are needed in either case. The LED is your choice; Morgan's
default is (a) for the PoC, because the carrier already has probes and the six-bit display.

### Item 22 - Module mechanics and TEMPEST - ANSWERED (Entry 17), module folder

Your answer: mostly option (a). Your TEMPEST question is informational (Entry 18); Quinn is
preparing a briefing on what would make the module TEMPEST-ready. No PoC change and no action from
you now.

### Item 30 - MAX10 documents still missing - OPEN (owner action, module folder)

You are happy with the markdown datasheet and asked what is missing (Entry 17). From its section 8
(lines 795-821), in priority order:

| Priority | Document (Intel, not local) | What it gives |
| :--- | :--- | :--- |
| 1 | MAX 10 FPGA Device Family Pin Connection Guidelines | How to connect every pin type: JTAG pulls, JTAGEN, nCONFIG, nSTATUS, CONF_DONE, CONFIG_SEL, DEV_CLRn, DEV_OE, CRC_ERROR, unused and VREF pins, VCCA filter, exposed pad, decoupling |
| 2 | Package outline and land pattern for E144 | Outline, pin-1 marker, counting direction, land pattern, exposed pad size (for the KiCad symbol and footprint) |
| 3 | MAX 10 FPGA Configuration User Guide | JTAGEN behaviour, JTAG pin sharing, nCONFIG pulse width, CONFIG_SEL and dual image, configuration pin reuse in user mode, POR delay |
| 4 | MAX 10 Power Management User Guide | Power-up sequencing between VCC_ONE, VCCA and VCCIO; POR levels |
| 5 | MAX 10 General Purpose I/O User Guide | Per-bank I/O standards, per-bank or per-package current limits, drive strength |
| 6 | MAX 10 FPGA Device Overview | Ordering-code decode (S, C, G), logic, memory, UFM, PLL count |
| 7 | Early Power Estimator (EPE) spreadsheet | Supply currents for regulator sizing |
| 8 | Intel PDN guidance for MAX 10 | Decoupling and VCCA filter values |
| 9 | MAX 10 Clocking and PLL User Guide | Clock pin to PLL mapping, PLL location |
| 10 | Package thermal data | Thermal resistance |
| 11 | Package and reliability data | ESD rating, moisture sensitivity level, reflow profile |
| - | Quartus timing analysis (not a document) | I/O timing at -I7; done in Quartus later |
| - | Your download source | What "OBL" means in the folder name `10m04sc_with_OBL` |

Items 1 to 3 matter most: they set the module support circuit, footprint and configuration
straps. A text-layer PDF or a markdown version can go in
`.copilot/discussions/max-10-fpga-details/`.

### Item 31 - Samtec KiCad files - CLOSED

The files exist; see 1.5. No download needed.

## 5. Answered and closed

Items closed by Entries 16 and 17 (and item 32, closed in effect):

| Item | Title | Closed by | Applied in |
| :--- | :--- | :--- | :--- |
| Item 1 | Experiment capacity | Entry 17: option (a), single lens set, standard Space/Enter | R3, R5, R7; follow-ups Items 34, 35, 36 |
| Item 2 | Startup experiments | Entry 17: option (b) plus bias header (feasible, 1.2) | R3, R4.3; follow-ups Items 37, 42 |
| Item 3 | Protocol and native-support exceptions | Entry 17: option (a), active-low only for PoC-test user I/O | R1, R2 |
| Item 4 | Storage scope | Entry 17: copy of the GRS entry bank (location, 1.3) | R3, R6, R7; follow-up Item 38 |
| Item 5 | Dimmer endpoints | Entry 17: MIC1555 1-99% on the PoC; expected 15-70% later; large pads kept | R3, R8 |
| Item 6 | Assembly face | Entry 17: L1 = assembled face (agreed, 1.4) | R7; follow-ups Items 41, 43, 44 |
| Item 7 | Production-pin preference | Entry 17: ignore MAX II and old Encoder_Module specs | R1, R5 |
| Item 11 | Dedicated net or `ENC_ACTIVE_N` | Entry 17: `ENC_ACTIVE_N`, meaning per firmware | R2.3; follow-up Item 39 |
| Item 12 | Activity link break | Entry 17: jumper on the PoC, 0 ohm on the module (please confirm) | R2.3, R3 |
| Item 13 | Wake path ownership | Entry 17: agreed, USM-local | R2.2 |
| Item 15 | Connector family | Entry 16: Samtec QTS/QSS on the PoC | R6.1, R10 |
| Item 16 | GND bar and separation | Entry 17 (module folder) | Section 4 |
| Item 17 | Connector count | Entry 17 (module folder) | Section 4 |
| Item 18 | Top connector contents | Entry 17 (module folder) | R5.1; section 4 |
| Item 19 | Clock source | Entry 16: oscillators on the carrier | R5.1, R6.1 |
| Item 20 | Supply | Entry 17: one VCC, `3V3_ENIG` | R2.1, R5.1 |
| Item 22 | Module mechanics | Entry 17: mostly (a) (module folder); TEMPEST informational (Entry 18) | Section 4 |
| Item 23 | Six-role universality | Entry 16: role-agnostic module; carrier chooses ID pins | R5.1; follow-up Item 46 |
| Item 24 | Module I/O exposure | Entry 17: expose all pins | R5.1 |
| Item 25 | How the PoC hosts the modules | Entry 17: two identical modules | R5, R6, R7 |
| Item 26 | HID module orientation | Entry 16: rotate 90 degrees | R7.3; follow-up Item 40 |
| Item 27 | Production documents and DEC timing | Entry 17: correct; possibly several DECs | R10.2 |
| Item 28 | Production versus PoC device | Entry 17: non-issue | R5.1 |
| Item 29 | Where the module work is tracked | Entry 17: separate folder | R10.1; section 4 |
| Item 31 | Samtec data | Files present (1.5) | R6.1 |
| Item 32 | Clock source data | Closed in effect by item 19; internal oscillator 55/82/116 MHz | R5.1 |

Entry 18 (TEMPEST) is informational and closes nothing.

## 6. Recommended answer set

If you accept every recommendation, reply "accept the r4 recommendations" and add only the values
that need you (Item 33 measurements, Item 33 candidate parts, Item 45 connector).

| Item | Title | Status | Recommendation |
| :--- | :--- | :--- | :--- |
| Item 8 | Test stimuli | NON-BLOCKING | (a) JTAG images, keys, wake, spare pads, OPT-DIM-STIM |
| Item 9 | Form of `ENC_ACTIVE_N` | Firmware only | (a) level, LOW while a key is held |
| Item 10 | Which keys count as activity | Firmware only | (a) every key, Shift included |
| Item 12 | Which link is broken | Answered, confirm | Jumper OPT-LINK-ACTIVE on the PoC; 0 ohm on the module |
| Item 14 | Timeout firmware settings | Firmware only | (a) disabled in the baseline image; dim, not off |
| Item 21 | Pull resistors and status LED | Module folder | Pulls needed; (a) no status LED |
| Item 30 | MAX10 documents still missing | Owner action | Supply priorities 1 to 3 first |
| Item 33 | Option-circuit parts and switch measurements | BLOCKING | Return M1-M12; supply candidates per Part 1; no plate |
| Item 34 | Space/Enter sites and key count | NON-BLOCKING | (a) R-A only; 11-input key bus |
| Item 35 | Output lens set and theme nets | NON-BLOCKING | (a) one set, O1, C2/C4 only |
| Item 36 | Six-bit display location | NON-BLOCKING | (a) O edge |
| Item 37 | Bias header coverage | NON-BLOCKING | (a) 38 pins |
| Item 38 | Star bank centre part | NON-BLOCKING | (a) none |
| Item 39 | PoC versus production `ENC_ACTIVE_N` | NON-BLOCKING | (a) PoC meaning per firmware; review at close-out |
| Item 40 | USM module orientation | NON-BLOCKING | (a) rotate like the HID module |
| Item 41 | Per-key LED mounting | BLOCKING | (a) reverse-mount on L1 through a hole; (b) fallback |
| Item 42 | Bias headers versus Entry 9 | NON-BLOCKING | (a) PoC test exception |
| Item 43 | Probe, jumper and control face | NON-BLOCKING | (a) through-hole from the user face; display SMD on L1 |
| Item 44 | Cypher-Input layer naming | Close-out note | (a) record now, align at close-out |
| Item 45 | USB connector for the JTAG bridge | NON-BLOCKING | (a) USB-C with USB 2.0 data (candidate needed) |
| Item 46 | ID straps on the carrier | NON-BLOCKING | (a) none |

Capture can start on everything except the key regions once Items 33 and 41 are answered and the
module pinout is available.

## 7. Local sources checked (read-only)

- `.copilot/discussions/keyboard-led-poc-discussion/`: `README.md`, `owner-input-log.md` (Entries
  1 to 18), `poc-capture-readiness-r3.md`, `options-analysis-r3.md`, `clarifications-r3.md`,
  `squad-replies-q4-q8.md`.
- `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md` (sections 3, 5, 7, 8).
- `design/Standards/Global_Routing_Spec.md` (sections 2.2, 2.3.1, 3).
- `design/Electronics/Consolidated_BOM.md` and the board BOMs and `Design_Spec.md` files of
  Controller, Power_Module, User_Settings_Module, Cypher, Cypher-Input (all three variant
  designs), Cypher-Output, Encoder_Module, Stack-Input and Stack-Output.
- `design/Electronics/Cypher-Input/Board_Layout.md`, `design/Electronics/Encoder_Module/Board_Layout.md`.
- `design/Design_Log/DEC-030_5v-main-backup-switchover-transient-fix-r14-r30-c35.md`.
- `design/Datasheets/` markdown for the Cherry MX2A, the hot-swap socket, `150060VS75000`,
  SK6812MINI-E and PCA9685.
- `src/Electronics/Library/`: `SamacSys_Parts.kicad_sym`, `SamacSys_Parts.pretty/`, `3D_Models/`,
  `SamacSys_Parts.3dshapes/`.

No production design file, BOM, DEC or library file was changed. This file and
`poc-capture-readiness-r4.md` are the only files created; the coordinator owns the discussion
README, the owner input log and checkpoints.
