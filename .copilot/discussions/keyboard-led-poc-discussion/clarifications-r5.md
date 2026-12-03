# Keyboard and LED PoC - Clarifications, Round 5

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-30  
**Status:** Answers to Entry 19, closures, and the remaining open items  
**Plan:** `poc-capture-readiness-r5.md` (prefix R). This file uses prefix K.

This round applies `owner-input-log.md` Entry 19 in full. Following your general feedback:

- Squad recommends and decides everything it can research, calculate or check. You only see
  items that need you.
- Production GRS, DR and DEC rules are quoted as context for a test board, not as limits.
- Parts you will source after testing are marked "part chosen after test"; no MPN or datasheet
  is requested for them.

| Section | Content |
| :--- | :--- |
| 1 | Factual answers to what you asked, and the decisions Squad took (K1.1 to K1.17) |
| 2 | Closure table |
| 3 | The only open items: R5-1, R5-2, R5-3. Each has a default that is used unless you object |

Evidence tags: [O] owner log; [D] local design or datasheet file; [M] local MAX10 markdown
(`.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`); [C] calculation; [P]
proposal; [G] general engineering knowledge, not from a local datasheet. Line numbers refer to
the named file; "Consolidated line n" is `design/Electronics/Consolidated_BOM.md`.

## 1. Answers

### K1.1 - Bulk capacitors and the tantalum you remember (#4, Item 38)

**What the repo has [D]:**

- No tantalum, polymer or aluminium electrolytic part exists in the Power_Module documents or the
  Consolidated BOM. Every bulk capacitor is an MLCC: `CL32B226KAJNNNE` 22 uF (Consolidated line
  42), `CGA9N1X7R1V476M230KC` 47 uF (line 43), `CL31B106KBK6PJE` 10 uF (line 109 and others).
- DEC-030 (`design/Design_Log/DEC-030_5v-main-backup-switchover-transient-fix-r14-r30-c35.md`)
  chose 2x `CL32B226KAJNNNE` (about 10 mohm ESR, lines 34-39) for a 3 A backup switchover. It
  rejected the hybrid polymer `HZA107M025X16T-F` (lines 40-41) and the MnO2 tantalum
  `T495X107K025ATA150` (lines 42-44): 150 mohm x 3 A = 450 mV, beyond its 312 mV budget, and "MnO2
  tantalum short-circuit failure mode is unsafe". That was a load-step problem, where ESR hurts.
  Hot-plug ringing is the opposite case, where some ESR helps.
- GRS `design/Standards/Global_Routing_Spec.md` lines 160-164: 5x 10 uF X7R 1206 per rail at the
  entry point in a "Symmetrical Star/Spoke pattern" (line 162). There is no centre part.
- Power_Module `Design_Spec.md` lines 160-162: the Power Module is exempt from that GRS check.
- DR-CTL-19 (Controller `Design_Spec.md` line 77): no electrolytic or tantalum on the Controller.

So the star is real (GRS), but no tantalum at its centre is defined anywhere in the repo.

**Why your memory has a real basis [G]:** an entry bank made only of MLCCs has very low ESR. With
the inductance of the bench leads it forms a lightly damped LC circuit, and plugging in a live
supply makes it ring.

| Quantity | Value | Basis |
| :--- | :--- | :--- |
| Lead inductance L | about 1 uH (1 m of bench lead pair) | [G] |
| Bank C | 5 x 10 uF = 50 uF (less with DC bias) | GRS lines 160-164 |
| Characteristic impedance Z0 = sqrt(L/C) | 0.14 ohm | [C] |
| Ring frequency f0 = 1 / (2 pi sqrt(LC)) | about 22.5 kHz | [C] |
| Damping with about 50 mohm of lead and contact resistance | zeta about 0.18; first peak about 1.56x (7.8 V on 5 V) | [C] |
| Worst case, very low resistance | up to 2x (10 V on 5 V) | [G] |

A capacitor whose ESR is close to Z0, with at least 4x the bank capacitance (about 200 uF), damps
this ringing [G]. That is the classic reason designers put one higher-ESR bulk part beside a bank
of MLCCs.

| Damping part | Typical ESR | Voltage derating | Failure mode and notes [G] |
| :--- | :--- | :--- | :--- |
| Aluminium electrolytic | 0.1-0.5 ohm | about 20% | Damps on its own; large; THT or SMD can |
| MnO2 tantalum | 0.1-1 ohm | about 50% | Can fail short and burn; surge-current risk on hot-plug; why DEC-030 rejected it |
| Polymer tantalum | 10-40 mohm | about 20% | Fails more benignly; ESR too low to damp alone, needs a series resistor |
| Aluminium polymer | 10-30 mohm | about 20% | As polymer tantalum |
| MLCC plus series resistor (RC snubber) | Set by the resistor | DC-bias loss | Predictable; no wear-out |

**A real PoC risk [D/C]:** the PoC 3V3 LDO `TPS75733KTTRG3` (Consolidated line 97) has an input
absolute maximum of 6 V (`design/Datasheets/tps757-datasheet.md` line 55). A 7.8-10 V hot-plug
peak exceeds it. `SMBJ18A-Q` (line 54) has an 18 V standoff, so it does not clamp at that level.

**Options:**

- **(a)** Star bank only, plus probe points. Matches GRS, but leaves the LDO exposed on hot-plug.
- **(b)** Star bank plus a damping-leg position at the hub: one radial THT footprint (2.5/5.0 mm
  lead pitch) and one EIA 7343 SMD footprint, each with a 1206 series-resistor position (0 ohm
  for electrolytic or MnO2; about 0.1-0.2 ohm for polymer or MLCC). Fit one. With a resistor and
  an MLCC fitted, this position is the RC snubber, so one footprint set covers every option.
- **(c)** Star bank plus a lower-voltage TVS (about 5-6 V standoff, candidate needed) instead of
  damping. Clamps the peak but does not stop the ringing.
- **(d)** Hot-plug test points only (`TP-P-RAW`, `TP-P-STORE`, adjacent GND), with any of the
  above.

**Recommendation and plan:** (b) with (d). This is in R5.6. Which part is fitted for first
power-up is R5-3.

### K1.2 - USB connector: why not Type-A (Item 45)

You thought the PoC needs a Type-A connector because your laptop has Type-A. The laptop's Type-A
socket is correct for the laptop, but the PoC needs the other end of the cable.

- **Roles:** the laptop is the USB host. Its Type-A receptacle is the host side. The FT232H on
  the PoC is a USB device, self-powered as in DEC-102 (Cypher reference).
- **Cables:** a standard cable has a Type-A plug at the host end and a Type-B, micro-B or Type-C
  plug at the device end [G]. So the PoC needs a device-side receptacle.
- **`48406-0003`** (Consolidated line 112, Controller J6) is a Molex stacked USB 3.0 Type-A
  receptacle that "mates with Type A plug" (`design/Datasheets/Molex-48406-0003-datasheet.md`
  lines 1, 16, 19, 137). It is a host-side part. Using it on the PoC would need an A-to-A cable,
  which the USB specification does not allow: it ties two VBUS supplies together [G].
- **`USB4135-GF-A`** (line 62) is the Power Module's USB-C receptacle, but it is power-only
  (Power_Module `Design_Spec.md` lines 792-793), so it has no D+/D- contacts.

**Options:**

- **(a)** USB-C receptacle with USB 2.0 D+/D-, and a 5.1 kohm Rd resistor from CC1 and from CC2 to
  GND. 5.1 kohm is the Type-C value that identifies a device/sink [G]. Works with a normal A-to-C
  cable from your laptop, and with C-to-C. No existing data-capable part; you pick it.
- **(b)** Micro-B or full-size Type-B receptacle. Works with an A-to-micro-B or A-to-B cable; no
  CC resistors.
- **(c)** A Type-A plug formed on the PCB edge (USB-stick style). The whole board would have to
  plug into the laptop, which is impractical for a board this size.
- **(d)** No on-board USB: program only through the external JTAG header with a separate
  programmer.

**Recommendation:** (a). It is R5-2 because it differs from what you expected.

### K1.3 - Key-switch footprint check (Item 33)

**KiCad library:** `%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Button_Switch_Keyboard.pretty\`
holds 29 footprints (9.0 identical). `SW_Cherry_MX_1.00u_PCB.kicad_mod` defines the MX pattern.
There is no Kailh or hot-swap socket footprint in the installed library.

**Repo library:** `src/Electronics/Library/SamacSys_Parts.pretty/SW_PG151101S11.kicad_mod` is the
`PG151101S11` hot-swap socket (Cypher-Input `Cypher_Input_26_Char_Design.md` line 89).

| Feature | From the switch centre (mm, +Y = south) | Source |
| :--- | :--- | :--- |
| Centre post hole | 4.0 NPTH at (0, 0) | KiCad file lines 236-242 |
| Plastic pegs | 1.7 NPTH at (-5.08, 0) and (+5.08, 0) | KiCad file lines 229-235, 243-249 |
| Contact 1 | (+2.54, -5.08) | KiCad file lines 250-257 (the file origin) |
| Contact 2 | (-3.81, -2.54) | KiCad file lines 258-265 |
| Socket barrel holes | 3.0 NPTH at both contact positions | `SW_PG151101S11.kicad_mod` lines 11-12 (socket mirrored onto L1) |
| Socket solder pads | 2.55 x 2.5 SMD, 6.725 mm either side of the contact midpoint | Same file lines 13-14 |
| LED holes or window | Not in the KiCad footprint | - |
| Grid, travel | 19.05 mm; pre-travel 1.9 mm, total 3.7 mm | Cherry MX2A datasheet MD lines 82-83, 103 |
| Pin count | `MX2A-71NB` = PCB mount, 5 pins (so pegs are present) | Same MD lines 133-134 |

**Already covered:** the whole key site (centre, pegs, contacts, socket holes and pads, grid) and
the peg count. **Not covered:** where light reaches the keycap (the LED window), whether the
housing has holes for LED leads, and how much height is free under the switch. Those decide the
per-key LED footprints (K1.13) and are R5-1. No MPN or datasheet is needed from you.

### K1.4 - Item 37 in context: which pins get a bias header

**What the header is:** a 1x3 2.54 mm header placed beside one module-pin net, which you accepted
(#2). Pin 1 is a 10 kohm `ERJ-2RKF1002X` (Consolidated line 80) to `3V3_ENIG`; pin 2 (centre) is
the net; pin 3 is a 1 kohm `ERJ-2RKF1001X` (line 84) to GND. A shunt on 1-2 pulls up, on 2-3 pulls
down, none leaves the pin as Entry 9 describes.

**Why it exists:** before and during configuration a MAX10 user pin is an input with a weak
pull-up of 7/12/34 kohm (min/typ/max) [M]. Firmware can also tri-state it later. Whatever level
the pin sits at during those times decides whether an LED path starts dark or lit (Entry 11) and
whether an input floats. The header lets you choose that level per pin without new firmware.

**Values [M]/[C]:** a pull-down must hold the pin below VIL max 0.8 V against the strongest 7 kohm
pull-up: Rpd max = 0.8 x 7k / (3.3 - 0.8) = 2.24 kohm; 1 kohm gives 0.41 V. A pin that firmware
drives HIGH into the 1 kohm sources 3.3 mA, inside the 25 mA absolute maximum [M].

**The Entry 19 set (33 headers, R4.3):**

| Module | Net(s) | Count | Why |
| :--- | :--- | :--- | :--- |
| USM | `THEME_C{1..4}_{R,G,B}_N` | 12 | They drive every LED colour path on both Input and Output |
| HID | `IN_DRV_01..15` | 15 | K2/K3 LED drive lines |
| HID | `SHIFT_SEL_N` | 1 | Picks the R-A colour pair at start-up |
| HID | `IN_PIX_DIN` | 1 | Idle level of the pixel data line sets the K4 start-up colour |
| HID | `I_INHIBIT_N`, `I_READY_N` | 2 | Input driver enable experiments |
| HID/USM | `ENC_ACTIVE_N` | 1 | Your named pull-up test case (K1.7) |
| USM | `WAKE_RAW` | 1 | Raw input that must not float |

Total about 2343 mm^2 (about 48 x 48 mm). Compared with r4 (38): the 6 Output-side headers are
gone, because the lens selects now come from an expander that holds every lens dark at power-on,
and the Output theme selects can change a colour but cannot light a lens. Not biased: keys (switch
to GND plus pull-up), code and ID inputs (their own strap headers, K1.14), I2C (standard pull-ups),
the dimmer input (always driven) and the Input display (debug only).

**Decision:** this set, closed unless you object.

### K1.5 - Item 42: closed

Entry 9 (`owner-input-log.md` line 353) set the PoC test pins as "active-low, internal weak
pull-up, no other components". You later asked for the per-pin bias header (#2). The two agree:
with no shunt fitted, the header adds nothing to the pin, so the pin behaves exactly as Entry 9
describes. A shunt is only fitted for a specific start-up experiment and removed afterwards.
There is nothing to decide.

### K1.6 - Item 44: L1 and L4

For this PoC, L1 and L4 are the same copper weight and fabrication: the stackup is symmetric, 2oz
outer layers on 0.092 mm prepreg (`design/Production/JLCPCB_Manufacturing.md` lines 52-58). There
are two real differences, and both are already in the plan:

- **Reference plane:** L1 sits over the solid GND plane L2; L4 sits over the L3 power pour (GRS
  lines 88-91). So USB D+/D- and the JTAG hop run on L1 (R8.1).
- **Assembly:** machine SMT assembly is on L1 only (GRS lines 69, 95). L4 parts are hand-fitted
  (switches, THT lenses, displays, headers).

Closed.

### K1.7 - `ENC_ACTIVE_N` and the pull-up test (#8, #12, Items 9, 12)

Applied: a straight trace from a HID user I/O to a USM user I/O, with no jumper and no 0 ohm. Test
point `TP-HU-ENC-ACTIVE-N` with adjacent GND. Active-low, firmware form (a): LOW while any key is
held. The USM firmware runs the timeout and wake by enabling or disabling the theme PWM.

**Bias header: recommended, and in the plan (R5.10).** You said pull-up testing is "possibly the
only thing the hardware will care about". One header costs about 71 mm^2 and gives three tests:

| Shunt | Effect | Test |
| :--- | :--- | :--- |
| None | USM firmware weak pull-up holds idle HIGH | Normal operation, Entry 9 |
| 1-2 (10 kohm up) | Idle HIGH even with both firmware pull-ups off or the HID unpowered | Idle is defined by hardware |
| 2-3 (1 kohm down) | Line reads "active" whenever the HID pin is tri-stated | Timeout must never fire; HID driving HIGH into it draws 3.3 mA, safe |

During HID configuration its weak pull-up keeps the line HIGH, so an unconfigured HID never
signals activity [M].

### K1.8 - OPT-DIM-STIM against "all stimuli from the MAX10s" (Item 8)

**Facts:** OPT-DIM-STIM in r4 was an isolated input for an external signal generator to replace
the MIC1555 dimmer PWM. Item 8 says all test signals come from the MAX10s, with no signal
generator header. The dimmer itself is user hardware (Entry 9), not a stimulus, and RV1 already
sweeps the full 1-99% (Entry 17 item 5).

**Decision: change.** OPT-DIM-STIM is removed. The timer and RV1 are the only dimmer source. The
test points on the raw timer output, timing node and RV1 wiper stay. A fitted 0 ohm link
(OPT-DIM-ISO, `ERJ-2GE0R00X`, Consolidated line 242, on enlarged pads) sits between the timer
conditioner and the USM pin, with a test point on each side. Removing it lets a digital probe
replay a recorded PWM into the USM pin without fighting the conditioner. The wake conditioner gets
the same link (OPT-WAKE-ISO). Signals that come from a MAX10 need no link: firmware turns the
source pin into an input (R4.1).

### K1.9 - Keys (Items 10, 34, 39)

- Every key has its own module user I/O. Activity, Shift handling and codes are firmware; there
  is no hard-wired activity logic. The r4 shared key bus and region selector are removed.
- R-A: 8 cipher keys and 2 Shift keys to the HID; Space and Enter to the USM (R-A only).
  R-B and R-C: 10 cipher keys and 2 Shift keys each, to the HID. HID key pins: 34.
- `SHIFT_SEL_N` is one HID output. Firmware combines the Shift keys (one logical Shift, Entry 9)
  and drives it to the R-A pair-mux select and the Shift-indicator mux.
- The K1 reference still uses each raw key node as its per-key pressed-colour select (Entry 6).
  That is the colour path, not activity logic; K2 does the same in firmware.

### K1.10 - Output lens field (Item 35)

Your requirement: 12 or more bare RGB lenses, the HID MAX10 picks which is lit from a 6-bit input
set on a 6x3 jumper header, and all four theme colours work on this one set.

**Topologies compared (HID pins for the Output function):**

| Topology | How a lens is chosen | Colour path | HID pins | Status |
| :--- | :--- | :--- | :--- | :--- |
| A1 direct | One HID pin per lens select | Shared theme-gated R/G/B cathodes | 6 code + 16 (or 12) selects + 2 theme selects = 24 (20) | HID total 98-102 of 92: over budget |
| A2 decoder | 4-bit address to a 4-to-16 decoder (74HC154 class [G]) | Shared cathodes | 6 + 5 + 2 = 13 | Works; no existing part or local datasheet |
| A3 expander (recommended) | I2C GPIO expander `MCP23017T-E/SO` (Consolidated lines 136, 184) | Shared cathodes | 6 + 2 + 2 = 10 | Existing part, local datasheet, dark at power-on |
| Per-lens RGB drive | Three lines per lens | Per lens | 36-48 | Far over budget |

**Recommended circuit (R5.1):** 16 lens sites in a 4x4 grid (fit at least 12). Each lens anode has
its own high-side P-FET `SQ2319ADS-T1_BE3` from 5 V, switched by a `BSS138` level shifter from the
expander output (LOW = lit). The expander powers up with every pin as an input (IODIR reset
1111 1111, `design/Datasheets/MCP23017-Datasheet.md` line 1147), so pull-ups keep every lens dark
until firmware writes it. The 12 theme nets come from the USM into three `74HC157PW-Q100,118`
selectors (line 183) that pick C1, C2, C3 or C4 per colour from two HID outputs. Each colour then
drives one shared cathode line through a limiting resistor and a low-side `BSS138`.

**Current [C]:** red with 330 ohm about 8.5 mA; green and blue with 150 ohm about 11 mA typical,
about 6 mA at maximum forward voltage. All are well inside the WP154 ratings (WP154 MD lines
63, 68, 71). Resistors are on large pads for tuning.

`WP154A4SEJ3VBDZGW/CA` (line 129) is the candidate lens; the part is chosen after test, and the
footprint is a generic 5 mm 4-lead RGB.

### K1.11 - Six-bit displays (Items 36, 43)

- One THT bar display at the right edge of the Input area and one at the right edge of the
  Output area, fitted on L4 after manufacture (Item 43 (a)).
- **Footprint assumption [G]:** a 10-segment bar graph in a DIP-20 body, 2.54 mm pitch, 7.62 mm
  row spacing, one anode and one cathode per segment. Segments 1-6 used, 7-10 not connected. A
  DIP-20 socket fits the same holes, so any 10-segment part can be tried. Part chosen after test.
- **Input display:** driven by 6 HID pins, showing the 6-bit code firmware generates from a key
  press.
- **Output display:** its cathodes are wired to the code-header centre pins, so a GND shunt
  lights the segment directly. It needs no HID pins and works even before the HID is configured.
- Each display has a 1x2 supply jumper so its current can be excluded from power ranking.
- `150060VS75000` (Consolidated line 138) is no longer the display part.

### K1.12 - USM rotation (Item 40)

Both modules are rotated so their power and JTAG edge faces the P/J section on the right; power
enters from the right. For the USM the final angle is whatever routes most easily at layout.

### K1.13 - Per-key LED mounting test (Item 41)

Each 3 x 4 key region has three columns of four keys. Each column uses one mounting method, so
every region tests all three side by side:

| Column | Method | Footprint |
| :--- | :--- | :--- |
| 1 | Reverse-mount SMD on L1, shining up through a PCB aperture into the switch's LED window | Aperture plus 4 pads on L1; reference size SK6812MINI-E class body 3.2 x 2.8 x 1.78 mm (`design/Datasheets/Adafruit-4960_SK6812MINI-E_REV02_EN.md` line 476) |
| 2 | Top-mount SMD on L4 under the switch, hand-soldered | 4 pads on L4; height limited by the free space under the switch (R5-1) |
| 3 | THT LED from L4 through the switch's LED opening | Holes centred on the LED window [G]; becomes a second reverse-mount column if the switch has no opening for leads (R5-1) |

Separate sites are used because one dual footprint would put an aperture, top pads and holes on
the same spot. All columns are wired to the same per-key channels, and parts are chosen after
test.

### K1.14 - ID straps and the series resistor (Item 46 (b))

Three ID pins per module ("module ID0-ID2 on J1"; contact numbers come from module Round 2), so 6
headers in total. Each is a 1x3 header: `3V3_ENIG` / signal / GND. Always fit one shunt.

**Series resistor: recommended, 1 kohm `ERJ-2RKF1001X`** between the centre pin and the module pin.

- If firmware ever drives an ID pin as an output against the strap, the current is 3.3 V /
  1 kohm = 3.3 mA, inside the 25 mA absolute maximum [M]. Without the resistor it is a short
  between a driven pin and a rail.
- A GND strap still reads LOW: 3.3 x 1k / (1k + 7k) = 0.41 V against the strongest weak pull-up,
  and 0.64 V even with an extra 10 kohm module pull-up, both below VIL 0.8 V [C].

The same rule is used for the 6-bit code header (R5.2).

### K1.15 - Module items with PoC impact (Part 3, #16-#17, #21)

| Item | PoC carrier result |
| :--- | :--- |
| #16-#17 | Carrier mirrors the module contact map and carries the corner standoffs |
| #21 | JTAG pull resistors are on the module; no debug LED on the module or the PoC |
| M-3 | Contacts the module makes 3V3 or GND go straight to the carrier planes |
| M-7 (c) | HID Input functions use Output-facing contacts where needed (R6.3) |
| M-11 | Guide-post holes on the carrier for the top and bottom connectors if the parts have posts |
| M-12 | Clock-capable inputs (dimmer PWM, clock option) use the contacts nearest the FPGA clock pins; carrier oscillator footprint beside them, not fitted |
| M-13 | If the module brings `DEV_CLRn` or `DEV_OE` to a contact, the carrier gives each a 3V3/GND strap (default 3V3) and a test point. No series resistor above 330 ohm: 1 kohm against a 2.7 kohm module pull-up reads 0.89 V, above VIL [C]. User I/O would then be 90 |
| Module diagrams | Carrier routes TMS away from TDI, and the TDI/TDO hop and return with GND guarding (R8.3) |

Contact numbers are not assigned here; they come from `.copilot/discussions/max10-encoder-module-discussion/`
(path only).

### K1.16 - Pin budget result

| Module | Used of 92 | Margin | Main users |
| :--- | :--- | :--- | :--- |
| HID | 88 | 4 spare (2 if `DEV_CLRn`/`DEV_OE` take user I/O) | Keys 34, theme inputs 12, drive group 15, display 6, code 6, others 15 |
| USM | 22 | 70 spare (8 go to debug pads) | Themes 12, Space/Enter 2, wake 2, dimmer 1, `ENC_ACTIVE_N` 1, ID 3, clock option 1 |

The HID fits because the lens selects come from the expander (A3). Fallbacks if a later change
needs pins, in order: drive group as a 4 x 3 scan (saves 2), one pin per region for the two Shift
keys (saves 3), drop the HID clock option (saves 1). Details in R6.

### K1.17 - BOM mapping result

No production BOM row or MPN is changed. Mapped to existing parts (R7.2): theme selectors,
inverters, dimmer timer and RV1, wake button, lens P-FET, level shifters, lens expander, bias and
strap resistors, limiting resistors, 0 ohm links, entry bank, LDO, protection, shunt and monitor,
JTAG bridge, USB ESD, socket and switch. Part chosen after test: lenses (candidate
`WP154A4SEJ3VBDZGW/CA`), per-key LEDs (all mounting types), pixel and PWM parts, bar displays,
damping-leg part. Chosen at capture: USB receptacle and its 5.1 kohm Rd (R5-2), 2.54 mm headers
and shunts, banana jacks.

## 2. Closure table

| Item | Closed by | Result |
| :--- | :--- | :--- |
| Item 8 | Entry 19 | No stimulus header; all test signals from MAX10 firmware; generous test points; replay links (K1.8) |
| Item 9 | Entry 19 (a) | `ENC_ACTIVE_N` held LOW while any key is held |
| Item 10 | Entry 19 (a) | Every key counts as activity; every key on its own user I/O |
| Item 12 | Entry 19 | Straight trace, no jumper, no 0 ohm (K1.7) |
| Item 14 | Entry 19 | Timeout settings are firmware |
| Item 21 | Entry 19 | Closed (JTAG pulls on the module, #21) |
| Item 30 | Entry 19 | MAX10 documents not needed |
| Item 33 | Entry 19 + K1.3 | Key site from KiCad MX and the repo socket; only the R5-1 measurements remain |
| Item 34 | Entry 19 | Space and Enter only in R-A |
| Item 35 | K1.10 | Lens field A3, 16 sites, all four theme colours |
| Item 36 | K1.11 | Two bar displays at the right edges |
| Item 37 | K1.4 | Set of 33 bias headers |
| Item 38 | K1.1 | Facts and options given; fit choice is R5-3 |
| Item 39 | Entry 19 | Activity is firmware; never hard-wired |
| Item 40 | Entry 19 | USM rotated, power from the right |
| Item 41 | K1.13 | Three mounting methods, one per column |
| Item 42 | K1.5 | No conflict; nothing to decide |
| Item 43 | Entry 19 (a) | THT display fitted on L4 after manufacture |
| Item 44 | K1.6 | L1 and L4 differ only in reference plane and assembly |
| Item 45 | K1.2 | Explained; connector type is R5-2 |
| Item 46 | Entry 19 (b) | 3 ID pins per module, each strapped 3V3 or GND with 1 kohm series (K1.14) |
| #2 | Entry 19 | 1x3 bias header accepted |
| #4 | K1.1 | Repo checked; no tantalum exists; damping options given |
| #6 | Entry 19 | Sockets on L1, switches fitted by hand |
| #8 | Entry 19 + K1.7 | `ENC_ACTIVE_N` active-low with a bias header for the pull-up test |
| #12 | Entry 19 | No link break |
| #16-#17 | Entry 19 | Carrier mirrors the contacts and carries the standoffs |
| #21 | Entry 19 | No debug LED; JTAG pulls on the module |
| OPT-DIM-STIM flag | K1.8 | Removed; replaced by the OPT-DIM-ISO replay link |
| TEMPEST T-1 to T-9 | Entry 19 | Deferred by you until the other items are finished |

Items closed "by recommendation" (33, 35, 36, 37, 41) stay closed unless you object.

## 3. Open items

Only three items need you. Each default is applied in `poc-capture-readiness-r5.md` and stays
unless you say otherwise.

### R5-1 - Key-switch measurements (you, tomorrow)

**What it is:** five measurements on the `MX2A-71NB` switches you have. They fix the per-key LED
footprints at every key site: 36 sites in the three Input regions (R-A, R-B, R-C, bottom-left of
the board), south of each switch.

**What is already known (K1.3):** the whole mounting pattern (centre post, two pegs, two contacts,
socket holes and pads, 19.05 mm grid) and the pin count. Nothing else is needed for the key site
itself.

**Why it matters:** light has to pass from the LED into the keycap through the switch's LED window.
Column 1 needs an aperture under that window, column 2 needs an LED short enough to fit under the
switch, and column 3 needs a way for LED leads through the housing (K1.13). Without the numbers
below the plan uses the common MX position, which may be a little off for this switch.

**How to measure:** hold the switch with its pins pointing at you and the LED window at the bottom
(south). Use calipers. "Centre" is the centre of the large round post; its edge is 2.0 mm from the
centre (4.0 mm post), so add 2.0 mm to any distance measured from the post edge.

| ID | Measure | How | Default until measured |
| :--- | :--- | :--- | :--- |
| M1 | LED window position and size on the underside: distance from the post edge to the near and far edges of the window (south), and its width (east-west) | Calipers from the post edge; centre = 2.0 + (near + far) / 2 | Centre at 5.08 mm south; size from the MX convention [G] |
| M2 | Holes or slots for LED leads in the bottom housing: present or not; if present, how many, their size and their centre-to-centre spacing | Look through the underside; caliper the spacing | Two holes 2.54 mm apart, centred on the window [G] |
| M3 | Free height under the window: depth of the recess from the flat bottom face of the housing up to the window | Caliper depth rod from the bottom face | 1.0 mm, an assumption (the top-mount LED body must be lower) |
| M4 | Length of the metal contact pins below the bottom face | Caliper from the bottom face to the pin tip | 3.3 mm [G]; needs about 1.6 mm board plus socket engagement |
| M5 | Fit check: print the KiCad footprint at 100% scale on paper and push a switch through it | Pins and pegs should pass through the printed holes | Pass |

A phone photo of the underside next to a ruler helps if any measurement is unclear.

**Options:**

- **(a)** Send M1-M5. The footprints are set from them before capture.
- **(b)** No measurements. Capture uses the defaults above, and column 3 is drawn as a second
  reverse-mount column (no risk of a lead-hole mismatch).

**Default:** (a), with (b) applied automatically if the numbers have not arrived when capture
starts.

### R5-2 - USB connector for the JTAG bridge

**What it is:** the connector your laptop's USB cable plugs into. It carries `USB_DP` and `USB_DM`
to the FT232H JTAG bridge, plus `USB_VBUS_SENSE` (presence only; it never powers the board). It
sits in the J section at the far right of the board, on L1 (solid GND reference, K1.6), with
`TP-J-USB-DP`/`-DM` and the existing USB ESD part. Background is in K1.2.

**Why it matters:** the connector must be device-side. A Type-A receptacle would need an A-to-A
cable, which is not allowed by the USB specification.

**Options:**

- **(a)** USB-C receptacle, USB 2.0, with 5.1 kohm Rd from CC1 and CC2 to GND, and test points
  `TP-J-CC1`/`TP-J-CC2`. Works with a standard A-to-C cable from your laptop.
- **(b)** Micro-B or full-size Type-B. Works with an A-to-micro-B or A-to-B cable; no CC parts.
- **(c)** PCB-edge Type-A plug. Not practical: the whole board plugs into the laptop.
- **(d)** No on-board USB; external JTAG header only, with a separate programmer.

**Default:** (a). You choose the exact part at capture; footprint and CC resistors follow it.

### R5-3 - Entry damping leg: what is fitted at first power-up

**What it is:** the extra capacitor position at the hub of the 5 V entry bank (`BULK_STORE_NODE`
to `STORE_DAMP_A` or `STORE_DAMP_B`), next to the banana input in the P section on the right. The
footprints are fixed (K1.1 option (b)): one radial THT position and one EIA 7343 position, each
with a 1206 series-resistor position.

**Why it matters:** without damping, a hot-plug from the bench supply can ring to about 7.8-10 V,
above the 6 V absolute maximum of the PoC LDO (K1.1). The fitted part decides whether first
power-up is protected, and the test compares the alternatives.

**Options:**

- **(a)** Aluminium electrolytic, about 220 uF, at least 16 V, radial position, 0 ohm series. Damps
  on its own; cheap; easy to remove.
- **(b)** Polymer tantalum or aluminium polymer in the 7343 position with about 0.1-0.2 ohm in
  series. Smaller; the resistor provides the damping.
- **(c)** MnO2 tantalum in the 7343 position, 0 ohm series, rated at least 10 V (50% derating).
  Damps on its own, but has the short-circuit failure mode noted in DEC-030.
- **(d)** Nothing fitted for first power-up.

**Default:** (a), part chosen after test. For the comparison capture without damping, set the
bench supply to about 2.5 V first: the overshoot ratio does not depend on the step size, and even
2x stays at 5 V, inside the LDO limit [G]. Scope `TP-P-RAW` and `TP-P-STORE` at each hot-plug.
