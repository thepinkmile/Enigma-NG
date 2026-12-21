# PoC Parts Sourcing Worksheet (Not a BOM)

| Field | Value |
| :--- | :--- |
| Status | Active - owner sourcing pass |
| Project | Keyboard LED PoC - keyboard-led-poc-discussion |
| Author | Morgan (Senior Electronics Engineer, Enigma-NG Squad) |
| Version | 1.1 |
| Last Updated | 2026-12-21 |

Purpose: one worksheet for the owner's sourcing pass over the engineering targets issued 2026-12-20
(README sourcing register rows SRC-02/03/04/06/08/10/11/12, plus the JTAG break-off-tab provision
from R9 Section 5.7.1). The owner reviews each suggested part, chooses the MPN, sources supplier details
and KiCAD library parts, and records the approval in the BLANK columns. This is a procurement
worksheet, not a BOM: no RefDes are assigned here, and nothing in it is an approved part until the
owner fills the approval columns. Full rationale lives in the
[sourcing register](README.md#sourcing-requirements-not-a-bom) and
[R9](poc-capture-readiness-r9.md); targets are summarized, not re-derived.

Component-lookup rule: no web searches were performed; "local" means files under this repository.
Library status reflects what is known in the repo discussions; the owner confirms at import time
(NONARY synchronized-library gate applies to any import).

## Worksheet

| SRC / row | Part class and use | Computed engineering target (values / geometry / rationale) | Recorded supplier codes (if any) | Library status | Datasheet status | Chosen MPN (owner) | Supplier PNs (owner) | Approved (owner) |
| :-- | :-- | :-- | :-- | :-- | :-- | :-- | :-- | :-- |
| SRC-02 | Plain per-key RGB LEDs (K1/K2/K3 mounting comparisons; 12 keys x 3 channels) | Common-anode R/G/B, south optical path; reverse-mount body <= 2.0 x 1.6 x 1.1 mm class to fit the ~2.4 x 2.0 mm keycap opening and 4.2 mm recess with travel allowance; channel current 4-7 mA via series R = (Vrail - Vf)/I from the chosen emitter (existing 330 ohm class works on a 5 V rail for Vf <= ~3.0 V channels); top-mount column 2 only if the actual package fits; no guessed maximum body envelope | None recorded | Not in library | None for an unchosen part; obtain with the chosen emitter | | | |
| SRC-03 | K4 addressable pixel (R-C region chain) | SK6812MINI-E family - owner confirmed the library import satisfies this row (2026-12-20). Local datasheet: VDD 5.2 V max; VIH = 0.7 x VDD = 3.5 V at 5.0 V, VIL = 0.3 x VDD; **3.3 V FPGA DIN is below VIH - a 5 V-domain drive or level shift is a capture requirement**; VDD 5 V rail with per-pixel decoupling; FPWM ~1.2 kHz refresh noted | None recorded (family row; exact variant codes are the owner's) | Library import confirmed by owner 2026-12-20; NONARY import gate still applies at physical import | Local: `Adafruit-4960_SK6812MINI-E_REV02_EN.md`/`.pdf` and `SK6812MINI-E_C5149201.pdf` in `design/Datasheets/` | | | |
| SRC-04 | K5 PWM controller (alternate on existing R-B) | PCA9685 family; 16 PWM channels; open-drain I2C compatible with the 3.3 V `IN_SCL`/`IN_SDA` pair and its fixed 10 kohm pull-ups; TSSOP-28 or QFN-48 hand-accessible; outputs drive external driver FETs/gates, not LEDs directly; address pins clear of the existing MCP23017/INA219 range (0x40-0x4F used); OE#/startup state must leave outputs off | None recorded | Not in library | Local: `PCA9685-datasheet.md`/`.pdf` in `design/Datasheets/` | | | |
| SRC-06 | Two bar displays (input/output 6-bit code displays) | Ten independent segments, six used; **common-anode** to match the carrier cathode-sink scheme (`IN_DISP_N`/`OUT_CODE` LOW = lit); nominal DIP-20, 2.54 mm / 7.62 mm rows provisional pending the actual drawing; Vf <= 2.2 V at 4 mA so the existing 330 ohm class on 3V3_ENIG gives 3.3-3.9 mA per segment; segment resistor dissipation ~5 mW (0402 class fine) | None recorded | Not in library | **Missing** - no bar-display datasheet in `design/Datasheets/`; obtain with the chosen part | | | |
| SRC-08a | Generic 2.54 mm headers and shunts (all bias/selector/strap/code positions) | 1x3: 95 baseline bias/DEV + 24 R-B selectors; 1x2: 12 raw-bias enables + 2 displays; one 6x3 code block; 2-pin shunts for all of the above; separate low-current selectors from any power-branch jumpers; rating per branch with margin | None recorded (generic hardware) | Not in library; nearest local references `PH1-05-UA` / `RS1-05-G` datasheets exist but are different families | Local: `ph1-xx-ua-data-sheet.md`, `rs1-xx-g-datasheet.md` (reference only); generic header datasheet with the chosen part | | | |
| SRC-08b | 10-pin USB-Blaster JTAG entry header + break-off-tab outline feature | Frozen pin map (R9 Section 5.7.1): 2.54 mm 2x5 through-hole (guide recommends THT for repeated insertion), pin 1 top-left: 1 TCK, 2 GND, 3 TDO, 4 VCC(TRGT) via 0-ohm link to 3V3_ENIG, 5 TMS, 6/7/8 NC, 9 TDI, 10 GND; header GND pins connect directly to the GND pours (no dedicated trace); pin-1 square pad + both-face silkscreen. **CHOSEN approach (owner idea, 2026-12-21): routed-slot break-off tab** carrying the on-board JTAG circuit (FT232H + Micro-B + crystal + passives); the star buffer and branch resistors stay on the main board; the Blaster header sits in line at the break line. Source A = tab intact (default), source B = tab broken. No mux, no select jumper - the mux and 0-ohm-link schemes are rejected alternatives | None recorded | Not in library | Blaster guide local: `../max-10-fpga-details/g_usb_blstr_v2.5-876789.md`/`.pdf`; breakaway is a PCB-outline/fab feature, no part | | | |
| SRC-08c | USM I2C IDC connector + ribbon (near the USM site) | **2x6 (12-pin) 2.54 mm shrouded IDC box header**, through-hole, polarising key; 12-way 2.54 mm IDC ribbon to an IDC-to-female-header adapter on the Pi GPIO header (Pi: SDA = GPIO2, SCL = GPIO3). Pin plan (R9 Section 2.3): 1 SDA, 2 GND, 3 SCL, 4 GND, 5 + `PI_5V_FEED`, 6-7 GND, 8 `PI_5V_FEED` (2nd), 9-10 GND, 11-12 NC. Ribbon GNDs common board and Pi grounds; the `PI_5V_FEED` 0-ohm positions are DNP by default until the Pi's actual draw is measured (Pi 4-class feed can brush the 2.0 A bench limit against the ~1.15 A PoC worst case); fixed 10 kohm pull-ups unchanged; FPGA always SLAVE, Pi is MASTER | None recorded | Not in library | Generic IDC header with the SRC-08a choice; ribbon/adapter generic | | | |
| SRC-10 | Module mounting hardware (standoffs, four per module, eight total) | M3 fixing set; >= 3 mm thread engagement; 3.2 mm clearance holes; 5.00 mm nominal standoff height per the current plan, re-checked against the actual assembled stack (module under-module part limit 4.4 mm, module R5 Section 16); insulation/conductivity chosen to the actual stack | None recorded | Not in library | Local candidates: `9774035151R-standoff-datasheet.md`, `9774040151R-standoff-datasheet.md` (+ PDFs) in `design/Datasheets/` | | | |
| SRC-11a | R-B debounce timing resistors (12x) | 100 kohm +/-1%; >= 0.063 W class (0603 standard 0.1 W is ample - pressed-node current is only ~33 uW at 3.3 V); hand-swappable 0603/0805, smallest practical manual size; RC = 10 ms nominal with the 100 nF pair gives illustrative 10.0/11.0 ms press/release delays (R9 Section 5.12.2) | None for 100 kohm (the confirmed 10 kohm `ERJ-2RKF1002X` is a different value - do not substitute) | ERJ family references only; 100 kohm part not recorded | Local: `Panasonic-ERJ-datasheet.md`/`.pdf` (family) | | | |
| SRC-11b | R-B debounce timing capacitors (12x) | 100 nF, X7R/X8R, >= 16 V, +/-10% nominal; effective C at 3.3 V must be verified (bias curve or measurement) because timing depends on it; 0603 hand-swappable | Module bypass uses `CL05B104KB5NNNC` (module BOM:45) - same value class, but no supplier code recorded for this timing use | Not confirmed in library for this use | Local: `Samsung-1276_CL21B1-datasheet.md` is a different value; obtain datasheet with the chosen part | | | |
| SRC-12 | Timer/wake tuning passives (MIC1555 dimmer + wake RC) | Timing C target 1-10 nF X7R 0603; endpoint R target 1 kohm (limits CVCC peak current); charge/discharge path = existing 50 kohm RV1 + fixed limit R, total ~1 kohm-100 kohm; with the existing BAT54 steering diodes f ~ 1/(0.693 x C x (Rcharge + Rdischarge)), roughly 1.4 kHz-144 kHz across the RV1 span - trim on the bench via the seven existing tuning pads. Wake RC: same 100 kohm/100 nF (10 ms) as the R-B set | MIC1555YM5-TR and RV1 `3310P-001-503L` are existing parts (register rows); no codes recorded for the new R/C values | Not in library for the new values | Local: `MIC1555-datasheet.md`, `Bourns-3310-datasheet.md`, `bat54-diotec-datasheet.md`; capacitor/resistor datasheets with the chosen parts | | | |

## Notes for the owner

1. The three BLANK columns are yours: chosen MPN, supplier PNs (DigiKey/Mouser/JLCPCB/alt), and an
   approval mark. Nothing above is orderable until those are filled.
2. SRC-15 (input protection) is deliberately not in this worksheet: the chain was **REJECTED**
   (owner, 2026-12-21) - no protection components go on this board; do NOT add them, and this is
   not a missing or deferred item (R9 Section 5.6.4).
3. SRC-13/14 output-network targets (polymer bulk >= 47 uF + 0.22 ohm series R, 1 uF input bypass,
   100 nF per-IC) are recorded in the README register and R9 Section 5.6.3; add rows here if you
   want them tracked in this worksheet too.
4. Library imports follow the NONARY gate (symbol + footprint + 3D in sync); the SRC-03 import you
   confirmed still needs that review at physical import time.
