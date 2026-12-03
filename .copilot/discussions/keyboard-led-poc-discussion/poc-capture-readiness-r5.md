# Keyboard and LED PoC - Capture Readiness, Round 5

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-30  
**Status:** Proposal data package; capture/layout not authorized  
**Scope:** Full current plan: nets, options, circuits, probes, pin budgets, parts, layout inputs and gates.

> PROPOSAL ONLY. Self-contained successor to `poc-capture-readiness-r4.md`, which stays unchanged as
> the record. Where r4 and r5 differ, r5 applies. Read with `options-analysis-r3.md` (families
> K1-K6, regions R-A/R-B/R-C, colour model C1-C4) and `clarifications-r5.md`. No FPGA or module
> pin number, production RefDes, schematic, PCB, BOM or production change is assigned here.

Evidence: [O] owner Entries 1-19; [D] local design/library/non-MAX10 datasheet; [M] local MAX10
markdown `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`; [C] calculation
with stated inputs; [P] proposal; [G] general knowledge, not from a local datasheet; [U]
unverified. G1 = concept; G2 = before capture; G3 = during layout; G4 = measured on the PoC.
Requirement, option and probe IDs are documentation identifiers, not RefDes. "Module" means the
MAX10 Encoder_Module (Entry 15). The PoC carries two identical modules: the USM module (site U)
and the HID module (site H). Module contact numbers are not assigned here.

**Working stance (Entry 19 general feedback):** this is a PoC test board. GRS, DR and DEC rules are
quoted as context, not as constraints; where a test needs something different, r5 says so and
recommends it. Squad decides everything it can research or calculate. Only three items need the
owner (`clarifications-r5.md` section 3: R5-1 to R5-3), each with a default that is used unless
the owner objects. "Part chosen after test" marks parts the owner sources once the tests show what
will be built; their footprints are kept generic and flexible.

## What changed since r4

Location prefixes: R = this document, K = `clarifications-r5.md`, C = `options-analysis-r3.md`.
"E19" = `owner-input-log.md` Entry 19; "#n" = its Part 1, "Item n" = its Part 2, "M-n" = Part 3.

| Ref | Change applied in r5 | r5 section |
| :--- | :--- | :--- |
| E19 general | Recommendations, not questions; production rules are context; only genuinely open items listed (K3: R5-1 to R5-3) | All; K3 |
| E19 #8, Item 9 | `ENC_ACTIVE_N` is active-low; firmware form (a), a level held LOW while any key is held. HID firmware generates it, USM firmware consumes it and runs timeout and wake by enabling/disabling the theme PWM | R2.6, R5.10 |
| E19 #12, Item 12 | OPT-LINK-ACTIVE removed: straight trace from a HID user I/O to a USM user I/O, no jumper, no 0 ohm. Test point kept; one 1x3 bias header on the net (the owner's pull-up test case) | R2.6, R3, R4.3 |
| E19 Item 8 | No signal-generator or stimulus header. All stimuli come from MAX10 firmware. Generous test points: every carrier net that lands on a module contact gets one, plus a replay rule for non-FPGA sources | R4.1 |
| E19 Item 8 flag | OPT-DIM-STIM (external PWM input) removed. Replaced by OPT-DIM-ISO, a fitted 0 ohm link between the timer conditioner and the USM pin, so a probe can replay a recorded PWM. Same for wake (OPT-WAKE-ISO) | R3, R5.9 |
| E19 Items 10, 39 | Every key on its own module user I/O (HID; Space/Enter on the USM). Activity, Shift logic and codes are firmware. OPT-IN-KEYBANK and the shared key bus removed | R2.4, R6.3 |
| E19 Item 34 | Space and Enter sites only in R-A, wired to the USM | R2.3, R2.4 |
| E19 Item 35 | Output redesigned: 16 lens sites (at least 12 fitted), lens chosen by HID firmware through an I2C GPIO expander, shared theme-gated R/G/B cathode lines, all 12 theme nets to O, 6x3 code header | R5.1, R5.2 |
| E19 Items 36, 43 | Two THT bar displays fitted on L4 after manufacture, at the right edge of each HID area: Input display driven by the HID (key code); Output display wired to the code header (jumper value). `150060VS75000` is no longer the display part | R5.3 |
| E19 Item 40 | USM module rotated like the HID module; power from the right; final angle whatever routes most easily | R8.3 |
| E19 Item 41 | Per-key LED mounting is a test: each region's three columns use reverse-mount (L1 through an aperture), top-mount on L4, and THT. Generic footprints; part chosen after test | R5.4 |
| E19 Item 46, module note | Three ID pins per module ("module ID0-ID2 on J1"), each set to 3V3 or GND by a 1x3 header with a 1 kohm series resistor | R5.8 |
| E19 Items 37, 42 | Bias-header set rewritten with its context (33 headers, R4.3); Item 42 closed | R4.3; K1.4, K1.5 |
| E19 #4, Item 38 | Repo checked: no tantalum, polymer or electrolytic bulk part exists. Entry bank kept, plus a damping-leg position at the hub and hot-plug probes. Default fit is owner item R5-3 | R5.6; K1.1 |
| E19 Item 45 | Host/device roles explained; recommended USB-C device receptacle with 5.1 kohm Rd on CC1/CC2. Owner item R5-2 because it differs from the owner's Type-A assumption | R5.7; K1.2 |
| E19 Item 33 | KiCad MX and repo socket footprints checked; key site defined; five measurements remain (R5-1) | R5.5; K1.3 |
| E19 Item 44 | Closed: L1 and L4 differ only in reference plane and assembly method | R8.1; K1.6 |
| E19 #2 | 1x3 bias header accepted. No change needed | R4.3 |
| E19 #6 | Kailh-style sockets on L1, switches fitted by hand. No change needed | R5.5 |
| E19 #16-#17 | Carrier mirrors the module contact map and carries the corner standoffs | R8.3 |
| E19 #21 | JTAG pull resistors are on the module; no debug LED on the module or the PoC | R2.2 |
| E19 Items 14, 21, 30 | Closed: timeout settings are firmware; MAX10 documents not needed | R9.1 |
| E19 M-3, M-7, M-12, M-13 | Spare user I/O to debug pads; Input functions may use Output-facing contacts; clock contacts nearest the FPGA clock pins; `DEV_CLRn`/`DEV_OE` strap if the module exposes them | R5.8, R6 |
| E19 module diagrams | Carrier JTAG routing: TMS not beside TDI; TDI/TDO hop GND-guarded | R8.3 |
| Pin budget | HID 88 of 92 user I/O (4 spare); USM 22 of 92 | R6 |
| BOM mapping | Updated; PoC-only parts marked "part chosen after test" | R7 |
| E19 T-1 to T-9 | TEMPEST deferred by the owner. No PoC change | R11 |

## 1. Requirement traceability

The owner log controls. Entries 1-17 are kept only where Entry 19 did not change them.

| Entry | Working requirement ID | Requirement / disposition | Home |
| :--- | :--- | :--- | :--- |
| 1 | POC-MECH | South key LED; key site = KiCad MX holes + repo `PG151101S11` socket; five switch measurements (R5-1) | R5.5; K3 |
| 1 | POC-FIXTURE | Cypher JTAG bridge, banana input, two 6-bit bar displays (E19), entry bank copy plus damping leg (R5-3) | R2, R5 |
| 2 | POC-MEASURE | Worst-case light-path capability; dim-but-legible default; intentional dimmer off allowed | R3, R4 |
| 3 | POC-OPTIONS | MAX10 `10M04SCE144I7G` on the Encoder_Module, numpad-sized regions, local LED-rail option, GRS stackup as baseline | R5-R8 |
| 3/4/5 | POC-SUPPLY | Bench banana 5 V nominal; stable local `3V3_ENIG`; USB does not power the board | R2.2 |
| 4 | POC-THEME | Four RGB triplets C1-C4; per-key pair selection; Output now shows all four (E19 Item 35) | R2.3, R5.1 |
| 4/5 | POC-RETURNS | Space/Enter to the USM (R-A only, E19 Item 34); Output case chosen by HID firmware (`OUT_SHIFT_N`) | R2.3, R2.5 |
| 5 | POC-TAPS | Two TAPs: USM module, then HID module | R2.2 |
| 6 | POC-MUX | K1 reference: explicit pair muxes and separate LED drive | R2.4 |
| 7/8 | POC-ALPHABET | Base64 symbols `+` and `/`; correction deferred to close-out | R11 |
| 9 | POC-POLARITY | Active-low for PoC-test user I/O only (Entry 17 item 3); internal weak pull-up plus per-pin bias header | R2, R4.3 |
| 9 | POC-PARTITION | O top-left, I bottom-left, U right, P/J far right, H on the O/I boundary (accepted, Entry 15) | R8 |
| 9 | POC-LOCAL | No selected-bus or driver-loop sharing between I and O; separate I2C buses | R2.4, R2.5 |
| 9 | POC-SHIFT | One logical Shift: firmware combines the two Shift pins and drives `SHIFT_SEL_N` | R2.4 |
| 9 | POC-DIMMER | MIC1555 1-99% on the PoC (Entry 17 item 5); large tuning pads; narrowing after test | R3, R5.9 |
| 9 | POC-SCOPE | Numerical ENC_DATA, encryption and FPGA internals excluded | R9 |
| 9 | POC-TESTDOC | Every boundary trace, rail and GND probed; generous test points (E19 Item 8) | R4 |
| 11 | POC-START | Dark-first versus lit-first by the per-pin bias header | R3, R4.3 |
| 12 | POC-UNIFORM | Digits, symbols, Space/Enter use the same C1/C2 -> C3/C4 mapping | R2.4 |
| 12/15 | POC-WAKE | Plain unlit tactile wake on the USM, hardware debounce, sends no ENC_DATA | R2.3 |
| 15 | POC-TIMEOUT-FW | Timeout and wake behaviour are USM firmware (enable/disable theme PWM, E19 #8) | R5.10 |
| 15 | POC-MODULE | U and H are Encoder_Modules; bypass capacitors and configuration pins on the module | R6 |
| 15 | POC-NC | Only required module contacts connected; spare user I/O go to debug pads (E19 M-3, Item 8) | R4.1, R6 |
| 16 | POC-SAMTEC | Samtec QTS/QSS module connectors | R7 |
| 16 | POC-CLOCKS | Any oscillator on the carrier, next to the clock contacts (E19 M-12); default none | R6, R8.3 |
| 16/19 | POC-ID | Three ID pins per module on J1, each strapped 3V3 or GND (E19 Item 46 (b)) | R5.8 |
| 16/19 | POC-ROTATE | Both modules rotated; power/JTAG side faces P/J on the right (E19 Item 40) | R8.3 |
| 17 | POC-CAPACITY | One input region per illumination option; Space/Enter only in R-A | R2.4 |
| 17/19 | POC-BIAS | 1x3 bias header (accepted, E19 #2); set of 33 (R4.3) | R4.3 |
| 17 | POC-ACTIVE-SCOPE | Active-low limited to PoC-test user I/O; others follow their role standard | R2.1 |
| 17/19 | POC-STORE | Copy of the per-board entry bank plus damping-leg position (R5-3) | R5.6 |
| 17 | POC-RANGE | Full 1-99% on the PoC; expected settle about 15-70% | R3 |
| 17/19 | POC-L1 | L1 = assembled face; sockets on L1; switches, displays and THT parts by hand on L4 (E19 #6, Item 43) | R8.1 |
| 17 | POC-NOMAXII | MAX II and old Encoder_Module specs ignored | R6.1 |
| 17/19 | POC-ENC-ACTIVE | `ENC_ACTIVE_N` H -> U, active-low, firmware-defined, straight trace (E19 #8, #12, Item 12) | R2.6, R5.10 |
| 17 | POC-VCC | One VCC, `3V3_ENIG`, for all module banks | R2.2 |
| 17 | POC-TWOMODULES | Two identical modules | R6 |
| 17 | POC-MULTIDEC | Possibly several DECs at close-out | R11.2 |
| 19 | POC-RECOMMEND | Squad recommends and decides what it can; owner sees only genuinely open items | K3 |
| 19 | POC-FW-STIMULI | All stimuli from MAX10 firmware; no stimulus header; probes can read and replay | R4.1, R5.9 |
| 19 | POC-KEYMAP | Every key output maps to a module user I/O; no hard-wired activity logic | R2.4 |
| 19 | POC-LENS | 16 lens sites (12 minimum), HID-selected from a 6-bit jumper code, all four theme colours | R5.1, R5.2 |
| 19 | POC-DISPLAYS | THT bar display at the right edge of both HID areas, fitted on L4 | R5.3 |
| 19 | POC-LEDMOUNT | Several per-key LED mounting options tested; no blocking on a part | R5.4 |
| 19 | POC-USB | Bench USB link from the laptop (host) to the FT232H (device) | R5.7 |
| 19 | POC-STANDOFFS | Carrier mirrors module contacts and carries the corner standoffs | R8.3 |
| 19 | POC-NODEBUGLED | No debug LED; JTAG pulls on the module | R2.2 |
| 19 | POC-JTAG-SI | TMS not beside TDI; TDI/TDO guarded; no SI issues | R8.3 |

Superseded and not implemented: POC-PINPRESERVE (Entry 17 item 7), POC-LINKBREAK (E19 Item 12),
the r4 shared key bus and region selector (E19 Item 10), the r4 three-lens O1 set with C2/C4 only
(E19 Item 35), the r4 "no ID straps" default (E19 Item 46).

## 2. Signal and net index

### 2.1 Naming and expansion rule

Sections: P Power, J JTAG/USB, U USM site, I Input, O Output, H HID module site (on the O/I
boundary). Application assertion and PWM names end `_N`. Per Entry 17 item 3 the active-low rule
covers only user I/O allocated to PoC tests; JTAG, USB, I2C, analog, power, ID straps and
role-standard control signals follow their own standard and do not end `_N` unless that standard
does. Every set row defines individual nets: expand all members for capture. `TP-<boundary>-<net>`
is a probe ID, not a RefDes; an extra physical crossing adds `-X1`, `-X2`. Rails keep the
canonical `3V3_ENIG`; branch suffixes name measurement points, not new rails.

### 2.2 Power, JTAG and USB nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `BANANA_5V_RAW`, `BANANA_RETURN` | Banana jacks -> protection | 5 V nominal bench supply [O] | `TP-P-RAW`, `TP-P-RETURN` | Hot-plug scope point (R5.6) |
| `5V_PROTECTED`, `BULK_STORE_NODE` | Protection -> entry bank hub -> distribution | Supply | `TP-P-PROTECTED`, `TP-P-STORE` | Entry bank and damping leg at the hub (R5.6) |
| `STORE_DAMP_A`, `STORE_DAMP_B` | Hub -> series-R position -> damping capacitor (two alternative positions) | Analog | `TP-P-DAMP-A`, `TP-P-DAMP-B` | OPT-STORE-DAMP; R5-3 |
| `5V_MAIN` branches to I, O | P -> I, P -> O | +5 V | `TP-PI-5V`, `TP-PO-5V` either side of the branch shunt | Per-key LEDs and lens anodes |
| `3V3_ENIG` branches to U, I, O, J, H | P -> each | +3.3 V; the single VCC for all module banks (Entry 17 item 20) | `TP-PU-3V3`, `TP-PI-3V3`, `TP-PO-3V3`, `TP-PJ-3V3`, `TP-PH-3V3` | One regulator; no parallel sources |
| `LED_RAIL_LOCAL_I`, `LED_RAIL_LOCAL_O` (option) | Local regulator -> own driver bank | Value from emitter data at fit | `TP-PI-LED-ENTRY`, `TP-PO-LED-ENTRY` | OPT-LEDRAIL |
| `SHUNT_<branch>_HI/LO` | Kelvin taps -> instrument | Differential analog | `TP-P-<branch>-SH-HI/LO` | Branch list R4.2 |
| `GND` | Continuous plane | Reference | `TP-<boundary>-GND` at every boundary and beside every TP group | No ground cuts |
| `GND_CHASSIS` (if used) | Mounting / USB shield -> chassis tie | Reference | `TP-P-CHASSIS` | G3 |
| `JTAG_TCK`, `JTAG_TMS` | J buffer -> U and H (star) | Protocol; pulls on the module (E19 #21) | `TP-JU-TCK`, `TP-JH-TCK`, `TP-JU-TMS`, `TP-JH-TMS` | Cypher source circuit (DEC-102) |
| `JTAG_TDI_USM` | J -> U | Serial data | `TP-JU-TDI` | First TAP |
| `JTAG_USM_TDO_HID_TDI` | U -> H | Serial data | `TP-UH-TDO-TDI` | GND-guarded hop (R8.3) |
| `JTAG_HID_TDO_RETURN` | H -> J | Serial data | `TP-HJ-TDO-RETURN` | Return to the bridge |
| `USB_DP`, `USB_DM` | Receptacle -> FT232H | USB 2.0 differential | `TP-J-USB-DP`, `TP-J-USB-DM` + GND | Low-stub pads only |
| `USB_CC1`, `USB_CC2` | Receptacle -> 5.1 kohm Rd to GND each | Type-C sink termination [G] | `TP-J-CC1`, `TP-J-CC2` | Only if R5-2 stays USB-C |
| `USB_VBUS_SENSE` | VBUS -> detection divider only | Presence sense; never powers the board | `TP-J-VBUS-SENSE` | Self-powered FT232H (DEC-102) |
| `USB_GND`, `USB_SHIELD` | Receptacle -> GND / chassis scheme | Reference | `TP-J-USB-GND`, `TP-J-USB-SHIELD` | G3 |
| `BRIDGE_RESET_N`, `BRIDGE_VREGIN`, `BRIDGE_VCCD`, `BRIDGE_VCCIO`, `BRIDGE_VPLL`, `BRIDGE_VPHY` | Local network / P 3V3 -> FT232H | Native | `TP-J-<name>` | Cypher reference circuit |
| `BRIDGE_VCCA`, `BRIDGE_VCORE` | FT232H internal 1.8 V -> bypass | Internal 1.8 V; never tie to 3V3 | `TP-J-VCCA`, `TP-J-VCORE` | Cypher reference |
| `BRIDGE_OSCI`, `BRIDGE_OSCO`, `BRIDGE_REF`, `BRIDGE_TEST` | Crystal/bias network -> FT232H | Native | `TP-J-REF`, `TP-J-TEST`; no probe pad on OSCI/OSCO | 12 MHz crystal, unloaded |

Module-local and not on the carrier: nCONFIG, nSTATUS, CONF_DONE, CONFIG_SEL, JTAGEN, JTAG pull
resistors (Entry 17 item 18; E19 #21, M-5). No debug LED on the module or the PoC (E19 #21, M-9).

### 2.3 USM-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `THEME_C{1,2,3,4}_{R,G,B}_N` (12) | U -> I (all 12) and U -> O (all 12) | LOW = colour on (PWM); weak pull-up 7/12/34 kohm during configuration [M]; bias header at the U end | `TP-UI-Cn-x-N` (12), `TP-UO-Cn-x-N` (12) | 12 USM outputs, star fan-out to two branches; 24 boundary probes |
| `SPACE_N`, `ENTER_N` | R-A switch -> U pin; same node feeds the R-A K1 per-key mux select | LOW = pressed; released HIGH by internal pull-up | `TP-IU-SPACE-N`, `TP-IU-ENTER-N` | R-A only (E19 Item 34) |
| `WAKE_RAW` | Tactile `B3F-1070` -> RC -> U pin and conditioner | LOW = pressed; bias header | `TP-U-WAKE-RAW` | Plain, unlit; sends no ENC_DATA |
| `WAKE_N`, `WAKE_N_PIN` | Two Schmitt inversions -> OPT-WAKE-ISO -> U pin | LOW = pressed | `TP-U-WAKE-N`, `TP-U-WAKE-PIN` | 0 ohm link for replay (R5.9) |
| `DIMMER_RAW_PWM`, `DIMMER_TIMING`, `RV1_WIPER` | MIC1555 network | Native / analog | `TP-U-DIM-RAW`, `TP-U-DIM-T`, `TP-U-RV1` | 1-99% (Entry 17 item 5) |
| `DIMMER_PWM_N`, `DIMMER_PWM_N_PIN` | Conditioner -> OPT-DIM-ISO -> U clock-capable pin | LOW-time = brightness | `TP-U-DIM-N`, `TP-U-DIM-PIN` | Replaces OPT-DIM-STIM (R5.9) |
| `ENC_ACTIVE_N` | H pin -> U pin, straight trace | LOW = activity; firmware form (a) | `TP-HU-ENC-ACTIVE-N` + GND | 1x3 bias header beside the TP (R5.10) |
| `ID{0,1,2}_U`, `ID{0,1,2}_U_PIN` | 1x3 strap header -> 1 kohm -> module ID0-ID2 on J1 | Static 3V3 or GND, always strapped | `TP-U-ID-n`, `TP-U-ID-n-PIN` | R5.8 |
| `DEV_CLRN_U`, `DEV_OE_U` (conditional) | Strap -> module contact, only if the module exposes them | HIGH = run / outputs enabled [G] | `TP-U-DEVCLRN`, `TP-U-DEVOE` | R5.8 |
| `CLK_OPT_U` | Carrier oscillator footprint -> clock contact | Default not fitted | `TP-U-CLK` | Next to the clock contact (E19 M-12) |
| `DBG_U{0..7}` | U spare user I/O -> debug pads | Firmware-defined (trigger, replay, status) | `TP-U-DBG-n` + GND | E19 Item 8, M-3 |

### 2.4 Input-side nets

Regions (3 x 4 = 12 sites each): R-A = K1 external-mux reference with K2 integrated select as
its alternative; R-B = K3 scanned matrix or K5 external driver; R-C = K4 addressable pixel (C7).

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `KEY_A_{01..08}_N`, `KEY_A_SHIFT{1,2}_N` | R-A switches -> H pins (10) | LOW = pressed; internal pull-up | `TP-I-KEY-A-nn`, `TP-I-KEY-A-SHIFTn` | Raw node also drives the K1 per-key mux select |
| `KEY_B_{01..10}_N`, `KEY_B_SHIFT{1,2}_N` | R-B switches -> H pins (12) | As above | `TP-I-KEY-B-nn`, `TP-I-KEY-B-SHIFTn` | No Space/Enter in R-B |
| `KEY_C_{01..10}_N`, `KEY_C_SHIFT{1,2}_N` | R-C switches -> H pins (12) | As above | `TP-I-KEY-C-nn`, `TP-I-KEY-C-SHIFTn` | No Space/Enter in R-C |
| `SHIFT_SEL_N` | H -> R-A K1 pair-mux select and Shift-indicator mux select | LOW = shifted pair (C3/C4); bias header | `TP-I-SHIFT-SEL-N` | Firmware combines the Shift pins (one logical Shift) |
| `NORMAL_{R,G,B}_N`, `PRESSED_{R,G,B}_N`, `SHIFTIND_{R,G,B}_N` | R-A pair muxes -> per-key muxes / Shift indicators | LOW = on | `TP-I-<bus>-<x>` | Input-local only; never cross into O |
| `K1_LED_<site>_{R,G,B}` | Per-key mux -> limiting -> per-key LED | LED drive | `TP-I-LED-<site>-x` | OPT-IN-DRIVE |
| `THEME_C*_*_N` copies at H Input side (12) | U -> H via I | As 2.3 | Covered by `TP-UI-*` | K2 only; inter-module (R2.6) |
| `IN_DRV_{01..15}` | H -> Input drive group (3 rows + 4 x 3 colour columns) | Firmware; bias header each | `TP-I-DRV-nn` | K3 scan; K2 uses 9 of them; never both at once |
| `IN_PIX_DIN` | H -> R-C first pixel | Native protocol | `TP-I-PIX-DIN`, `TP-I-PIX-DOUT-nn` | K4 chain; bias header |
| `IN_SCL`, `IN_SDA` | H <-> K5 driver | I2C, 10 kohm pull-ups | `TP-I-SCL`, `TP-I-SDA` | Input bus only (POC-LOCAL) |
| `I_INHIBIT_N`, `I_READY_N` | H -> Input drive stage enable | LOW = inhibit / ready; bias header | `TP-I-INHIBIT-N`, `TP-I-READY-N` | Start-up experiments |
| `IN_DISP_{0..5}_N` | H -> Input bar display cathodes | LOW = segment lit = bit 1 | `TP-I-DISP-n` | Key code from firmware (R5.3) |
| `IN_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-I -> segment resistors | Supply | `TP-I-DISP-VA` | Remove the shunt for power ranking |
| `LEDM_<site>_*` | Per-key LED site pins (mount type by column) | Generic 4-pin | `TP-I-LEDM-<site>-n` on the first site of each column | R5.4 |

### 2.5 Output-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `OUT_CODE_{0..5}_N` | 6x3 code header centre pin -> 1 kohm -> H pin; also Output display cathode | LOW = bit 1 (GND shunt); HIGH = bit 0 (3V3 shunt or no shunt) | `TP-O-CODE-n` | R5.2 |
| `OUT_CODE_{0..5}_N_PIN` | 1 kohm -> H pin | As above | `TP-O-CODE-n-PIN` | Series resistor protects the pin |
| `OUT_SCL`, `OUT_SDA` | H <-> lens expander | I2C, 10 kohm pull-ups to `3V3_ENIG` | `TP-O-SCL`, `TP-O-SDA` | Output bus only |
| `LENS_SEL_{01..16}_N` | Expander GPIO -> level shifter source | LOW = lens on; 10 kohm pull-up to 3V3 (POR = inputs = dark) | `TP-O-SEL-nn` | R5.1 |
| `LENS_GATE_{01..16}` | Level shifter drain -> P-FET gate | 5 V domain; 10 kohm pull-up to `5V_MAIN` | none (internal) | Probe on SEL and anode instead |
| `LENS_A_{01..16}` | P-FET drain -> lens common anode | 5 V when on | `TP-O-A-nn` | One anode per lens |
| `OUT_PRESSED_N`, `OUT_SHIFT_N` | H -> theme mux selects | HIGH/HIGH = C1; PRESSED LOW = C2; SHIFT LOW = C3; both LOW = C4 | `TP-O-PRESSED-N`, `TP-O-SHIFT-N` | Theme chosen by firmware |
| `OUT_{R,G,B}_N` | Theme mux outputs -> inverters | LOW = colour on (PWM) | `TP-O-RGB-x` | 74HC157 enable tied LOW |
| `OUT_GATE_{R,G,B}` | Inverters -> low-side gates | HIGH = colour on | `TP-O-GATE-x` | 3 gates of 2 inverter parts |
| `OUT_K_{R,G,B}` | Shared cathode line -> limiting resistor -> low-side FET | LED current path | `TP-O-K-x`, `TP-O-KR-x` (resistor low end) | Current = V / R |
| `OUT_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-O -> segment resistors | Supply | `TP-O-DISP-VA` | Display cathodes are the `OUT_CODE` nodes |
| `ID{0,1,2}_H`, `DEV_CLRN_H`, `DEV_OE_H`, `CLK_OPT_H`, `DBG_H{n}` | As the USM rows in 2.3 | As 2.3 | `TP-H-*` | Support pins of the HID module |

### 2.6 Inter-module nets (HID module to USM module)

| Net | Direction | Count | Boundary probe | Bias / break |
| :--- | :--- | :--- | :--- | :--- |
| `ENC_ACTIVE_N` | H -> U | 1 | `TP-HU-ENC-ACTIVE-N` + GND | Straight trace, no break (E19 Item 12); 1x3 bias header beside the TP |
| `THEME_C{1..4}_{R,G,B}_N` copies to the H Input side | U -> H via I | 12 | `TP-UI-Cn-x-N` | U-end bias headers; used by K2 only, inputs at H |
| `JTAG_USM_TDO_HID_TDI` | U -> H | 1 | `TP-UH-TDO-TDI` | OPT-JTAG-U/H bypass |

Total: 13 user-I/O inter-module nets plus 1 JTAG hop (same as r4). The 12 O-side theme copies feed
O-local muxes, not the HID module. **Dependency:** exact module contact numbers come from the module
pinout in `.copilot/discussions/max10-encoder-module-discussion/` (Round 2, path only). This plan
gives counts, directions and sides, not contacts.

## 3. Jumper and option matrix

Default = initial test setup [P]. All topology, rail, start-up and strap changes: board off, USB
disconnected, stored energy discharged. Never fit a shunt that shorts two driven outputs. RV1 is
the only live control.

| Option ID | Section | Function | Initial setup | Alternatives | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| OPT-IN-TECH | I | Drive family per region | R-A K1, R-B K3, R-C K4 | R-A K2; R-B K5; K6 optical coupon | All regions live at once; each key has its own pin |
| OPT-IN-MUX | I | Source of R-A colour triplets | External pair muxes (K1) | HID-generated (K2) on `IN_DRV` | Patch-selected; never both driving |
| OPT-IN-DRIVE | I | Per-key LED drive | Resistor-limited discrete path | Constant-current path | Cold change |
| OPT-LEDMOUNT | I | Per-key LED mounting | Column 1 reverse-mount, column 2 top-mount L4, column 3 THT | Column 3 becomes a second reverse-mount column if the switch has no LED holes (R5-1) | Fixed by footprint; parts chosen after test (R5.4) |
| OPT-LENS-FIT | O | Lens sites fitted | 16 sites, at least 12 fitted | Any subset; lens part chosen after test | R5.1 |
| OPT-CODE-n (6) | O | 6-bit Output code | One shunt per row; all rows 3V3 (code 0) | Any 6-bit code | Rows of a 6x3 header (R5.2); live change allowed (no driven output involved) |
| OPT-DISPLAY-I, OPT-DISPLAY-O | I, O | Display anode supply | Fitted | Removed for power ranking | 1x2 jumper each |
| OPT-START-<I/O>-<family> | I/O | Start-up mode | Dark-compatible | Lit-compatible; passive dim start | By bias header shunt (R4.3) |
| OPT-BIAS-<pin> (33) | U/H | Per-pin start-up bias | No shunt (module weak pull-up only) | 1-2 = 10 kohm pull-up; 2-3 = 1 kohm pull-down | Set listed in R4.3 |
| OPT-ID-<U/H>-n (6) | U/H | Module ID straps | Shunt fitted per the firmware test table | 3V3 or GND per pin | Always one shunt per header (R5.8) |
| OPT-DEV-<U/H> (conditional) | U/H | `DEV_CLRn`/`DEV_OE` strap | 3V3 (run, outputs enabled) | GND to hold reset / tri-state | Only if the module exposes them (R5.8) |
| OPT-DIM-RANGE | U | RV1 span | Full 1-99% | Narrow by replacing large-pad passives (about 15-70%) | After test (G4) |
| OPT-DIM-TUNE | U | Timer passives | Nominal network | Seven large pads: 2 endpoint R, 2 charge/discharge R, 2 steering diodes, 1 timing C | Cold |
| OPT-DIM-ISO | U | Timer-to-USM link | 0 ohm fitted | Removed: probe replays a recorded PWM into `DIMMER_PWM_N_PIN` | Replaces OPT-DIM-STIM (R5.9) |
| OPT-WAKE-DEB | U | Wake debounce | RC plus two Schmitt inversions | No RC; dedicated debouncer patch | Cold |
| OPT-WAKE-ISO | U | Wake conditioner-to-USM link | 0 ohm fitted | Removed: probe replays a wake pulse | R5.9 |
| OPT-TIMEOUT | U | Illumination timeout | USM firmware | Any firmware image | No hardware (Entry 15, E19 Item 14) |
| OPT-REG | P | Local 3V3 source | LDO `TPS75733KTTRG3` | Buck; external bench 3V3 (mutually exclusive) | Never parallel sources |
| OPT-LEDRAIL-<I/O> | I/O | Own LED supply | Existing 5V / 3V3 branch | Local LED regulator | Never parallel rails |
| OPT-PROTECT | P | Banana input protection | Reverse-polarity and overcurrent path | Fuse/diode comparison | Bench current limit |
| OPT-STORE | P | Entry bank | 5x 10 uF X7R 1206 star per present rail (copy of GRS lines 160-164) | - | Entry 17 item 4 |
| OPT-STORE-DAMP | P | Hot-plug damping leg at the hub | Per R5-3 default: aluminium electrolytic about 220 uF in the radial position, 0 ohm series | 7343 tantalum/polymer position with 0.1-0.2 ohm series R; RC snubber; empty | R5.6 |
| OPT-SHUNT-<branch> | P/I/O | Current measurement | Kelvin shunt or calibrated link | Ammeter insertion | No ground cut |
| OPT-JTAG-U, OPT-JTAG-H | J | TAP participation | Both included | Bypass one TAP | Cold |
| OPT-JTAG-SOURCE | J | Programming source | On-board FT232H via USB | External JTAG header | One source at a time |
| OPT-JTAG-DAMP | J | Source/return damping | Cypher reference values | Replaceable passives | Cold |

Removed since r4: OPT-IN-KEYBANK (every key has its own pin), OPT-OUT-CASE (no external stimulus;
case is firmware via `OUT_SHIFT_N`), OPT-LINK-ACTIVE (E19 Item 12), OPT-DIM-STIM (E19 Item 8),
OPT-OUT-DRIVE O1 three-lens set (replaced by R5.1), OPT-DISPLAY (split into I and O),
OPT-ENABLE/OPT-POLARITY/OPT-READY rows (folded into OPT-START and the bias headers).

## 4. Test points and instrumentation

### 4.1 Probe scheme (Entry 9 POC-TESTDOC, E19 Item 8)

All stimuli come from firmware in the two MAX10 devices; there is no stimulus header. Test points
let a logic analyser or digital probe read any signal and, where the rules below allow, replay it.

- **Every carrier net that lands on a module contact gets a test point** (110 module user-I/O
  pins, 88 H and 22 U, on 97 distinct nets because `ENC_ACTIVE_N` and the 12 theme copies join
  both modules), plus every boundary crossing in R2 and a GND pad within each group of 8 signal
  pads.
- **Replay rule:** a probe may drive a net only when its normal source cannot fight it.
  - FPGA-driven nets: firmware sets the source pin to input; no hardware needed.
  - Switch nodes (keys, wake raw): the switch is open unless pressed; drive only with the key
    released.
  - Non-FPGA push-pull sources feeding a module input (dimmer conditioner, wake conditioner): a
    fitted 0 ohm link (OPT-DIM-ISO, OPT-WAKE-ISO) with a test point on each side; remove the link
    to replay.
  - Mux, inverter and FET outputs feeding LEDs are read-only probes; replay upstream instead.
- **Debug pads:** 8 spare USM user I/O (`DBG_U0..7`) and the HID spares (4 at present) go to a
  labelled pad row with GND, for firmware scope triggers, status or replay inputs (E19 M-3, Item 8).
- **Pad type:** through-hole loops (Cypher TP1-TP12 pattern) reachable from both faces, labelled
  on the silkscreen of both faces (Item 43 (a)). USB D+/D-, CC and crystal nets get small
  low-stub pads, not loops; no pad on OSCI/OSCO.
- Keep GND continuous; probe pads never justify a ground split.

| Probe family | Locations |
| :--- | :--- |
| `TP-UI`, `TP-UO`, `TP-IU`, `TP-UH`, `TP-HU`, `TP-JU`, `TP-JH`, `TP-HJ` | Every interface member on each section crossing |
| `TP-PU/PI/PO/PJ/PH` | Every supply crossing, both shunt sides, adjacent GND |
| `TP-U-*` | Wake, dimmer, ID, DEV straps, clock option, debug pads |
| `TP-I-*` | Every key node, `SHIFT_SEL_N`, mux buses, drive group, pixel chain, I2C, display |
| `TP-O-*` | Code nodes (both sides of each 1 kohm), I2C, every lens select and anode, theme selects, mux outputs, gates, cathode lines |
| `TP-H-*` | ID, DEV straps, clock option, debug pads |
| `TP-J-*` | USB, CC, bridge supplies, reset, JTAG source and return |
| `TP-P-*` | Raw, return, protected, store, damping leg, regulator, every Kelvin pair |

### 4.2 Current and energy accounting

| Metered branch | Purpose | Inclusion / exclusion |
| :--- | :--- | :--- |
| Raw banana / protected total | Whole-board input and protection loss | Storage charge and damping leg identified separately |
| 3V3 regulator in/out | Conversion loss, ripple, ramp | Regulator overhead included |
| USM module | Timer, theme generator, wake, timeout | Excludes bridge and HID |
| HID module | Shared logic | Reported separately, not split between I and O |
| Input selection/driver logic and Input LEDs | Per region and family | Compare at matched optical output |
| Output expander, muxes, level shifters and lens current | Output cost | One lens lit |
| JTAG bridge | Programming / idle | USB attached / detached recorded |
| Displays (OPT-DISPLAY-I/O) | Debug overhead | Removed for winner ranking |
| Bias headers | 3.3 mA per driven-HIGH pin into a 1 kohm pull-down [C] | All bias shunts removed for winner ranking |
| Store / damping leg | Inrush, hot-plug overshoot, droop, discharge | Scope `TP-P-RAW` and `TP-P-STORE` at hot-plug |

Shunt burden and power `P = I^2 x R` [C]; energy `integral(V x I dt)`; storage
`E = 0.5 x C x (V_start^2 - V_end^2)` [C], excluding ESR loss. Kelvin measurement; never lift GND.

### 4.3 Bias header (OPT-BIAS-<pin>) and strap headers

**What it is:** a 1x3 2.54 mm header next to one module-pin net, with the signal on the centre pin
(owner accepted, E19 #2). One 2-pin shunt can only join the centre to one outer pin.

| Header pin | Connection | Shunt | Result |
| :--- | :--- | :--- | :--- |
| 1 | 10 kohm `ERJ-2RKF1002X` (Consolidated line 80) to `3V3_ENIG` | 1-2 | Pull-up |
| 2 (centre) | The module-pin net | none | Module weak pull-up only (exactly Entry 9) |
| 3 | 1 kohm `ERJ-2RKF1001X` (line 84) to GND | 2-3 | Pull-down |

**Values [M]/[C]:** MAX10 weak pull-up 7/12/34 kohm (min/typ/max) during configuration; VIL max
0.8 V; VIH min 1.7 V. A pull-down must beat the strongest (7 kohm) pull-up: Rpd max =
0.8 x 7k / (3.3 - 0.8) = 2.24 kohm. 1 kohm gives 0.41 V. A pin driven HIGH into 1 kohm sources
3.3 mA, inside the 25 mA per-pin absolute maximum [M].

**Why these pins:** the headers set the level a pin sits at before and during configuration and
when firmware tri-states it. That decides whether an LED path starts dark or lit (Entry 11) and
whether an input floats. The set below covers outputs that switch LED current and inputs whose
idle level matters.

| Module | Net(s) | Count | Reason |
| :--- | :--- | :--- | :--- |
| USM | `THEME_C{1..4}_{R,G,B}_N` | 12 | Drive every LED colour path on I and O; dark/lit start-up comparison |
| HID | `SHIFT_SEL_N` | 1 | Chooses the R-A colour pair at start-up |
| HID | `IN_DRV_{01..15}` | 15 | K2/K3 LED drive lines |
| HID | `IN_PIX_DIN` | 1 | Pixel data line idle level (K4 start-up colour) |
| HID | `I_INHIBIT_N`, `I_READY_N` | 2 | Input driver enable experiments |
| H/U | `ENC_ACTIVE_N` | 1 | Owner's named pull-up test case (E19 #8); R5.10 |
| USM | `WAKE_RAW` | 1 | Raw input that must not float before the RC |
| **Total** | | **33** | About 33 x 71 mm^2 = 2343 mm^2 (about 48 x 48 mm) [C] |

Not given a bias header, and why: key inputs (switch to GND plus internal pull-up, Entry 9); code
and ID inputs (they have their own strap headers below); I2C (standard pull-ups); `OUT_PRESSED_N`
and `OUT_SHIFT_N` (they choose a colour but cannot light a lens; the lens selects default dark);
lens selects (expander pull-ups, POR dark); `DIMMER_PWM_N_PIN` (always driven by the conditioner);
Input display (debug only).

**Strap headers (same 1x3 layout, different job):** for nets that must always be set to a
definite level, the outer pins are tied directly to `3V3_ENIG` and GND, and a 1 kohm
`ERJ-2RKF1001X` sits between the centre pin and the module pin.

| Strap | Count | Layout | Why the 1 kohm |
| :--- | :--- | :--- | :--- |
| OPT-CODE-n (6-bit Output code) | 6 rows in one 6x3 block: column 1 `3V3_ENIG` bussed, column 2 signals, column 3 GND bussed | R5.2 | Limits pin current to 3.3 mA if firmware drives the pin against the strap |
| OPT-ID-<U/H>-n | 3 per module, 6 total | R5.8 | Same; LOW level 0.41 V with the 7 kohm pull-up [C] |

Shunt rule: removing all bias shunts restores Entry 9 exactly; strap headers always carry one
shunt per row. A misplaced vertical shunt in the 6x3 block joins two like columns (harmless).

## 5. Circuit definitions

### 5.1 Output lens drive (E19 Item 35)

**Requirement [O]:** 12 or more bare RGB "lenses"; the HID MAX10 decides which one is lit from a
6-bit input; all four theme colours C1-C4 usable on this one set.

**Recommended topology (A3) [P]:** per-lens high-side switching with shared, theme-gated R/G/B
cathode lines, the lens chosen through an I2C GPIO expander.

- **Lens sites:** 16, at least 12 fitted (OPT-LENS-FIT). Candidate `WP154A4SEJ3VBDZGW/CA`, 5 mm
  THT common-anode RGB (Consolidated line 129); part chosen after test. Generic 4-lead 5 mm RGB
  footprint, 2.54 mm lead pitch, inserted from L4 [D: THT, not reflow; 3 mm lead clearance,
  `design/Datasheets/WP154A4SEJ3VBDZGW-CA-datasheet.md` lines 50, 87].
- **High side:** one `SQ2319ADS-T1_BE3` P-FET per lens (lines 130, 198, 209), source at
  `5V_MAIN`, drain to the lens anode. RDS(on) 0.145 ohm at VGS -4.5 V; VGS(th) -1.5 to -2.5 V
  [D: `vishay-sq2319ads-datasheet.md` lines 60, 128]. Gate 10 kohm pull-up to `5V_MAIN`.
- **Level shift:** one `BSS138` per lens (lines 66, 199, 210), source-driven: gate to
  `3V3_ENIG`, source to `LENS_SEL_nn_N` (10 kohm pull-up to 3V3), drain to the P-FET gate.
  Select LOW: BSS138 on (VGS 3.3 V > VGS(th) max 1.5 V [D: `BSS138-onsemi-datasheet.md` line
  357]), P-FET gate pulled to 0 V, lens anode on. Select HIGH or high-Z: both off, lens dark.
- **Lens select source:** one `MCP23017T-E/SO` (lines 136, 184), 16 GPIO, on its own Output I2C
  bus (`OUT_SCL`/`OUT_SDA`, 2 HID pins). 3V3 supply, address pins strapped, RESET pulled up, INT
  pins unused [D: `MCP23017-Datasheet.md` lines 24-25, 38, 100]. At power-on every GPIO is an
  input (IODIR reset value 1111 1111, line 1147), so the 10 kohm pull-ups hold every lens dark
  until firmware writes the expander. The production USM BOM pairs 12 WP154 lenses with 12
  SQ2319ADS and also carries MCP23017 (lines 129-130, 136); the USM Design_Spec does not describe
  its topology, so this PoC circuit is a proposal [P], not a copy.
- **Theme selection (global, one lens lit):** all 12 theme nets come from the USM (`TP-UO-*`).
  Three `74HC157PW-Q100,118` (line 183) form a 4:1 selector per colour: level 1 picks C1/C2 and
  C3/C4 by `OUT_PRESSED_N`; level 2 picks the pair by `OUT_SHIFT_N` (9 of 12 channels used).
  Both HIGH (default, weak pull-up) = C1; PRESSED LOW = C2; SHIFT LOW = C3; both LOW = C4.
  The 74HC157 enable is tied LOW: a disabled 74HC157 forces its output LOW, which here means "on",
  so it is never used for blanking [D: `74HC_HCT157_Q100-datasheet.md`]. Blanking is by the lens
  selects.
- **Cathode lines:** each colour's mux output `OUT_x_N` (LOW = on) is inverted by
  `NL27WZ14DFT2G-Q` (line 101; 2 parts, 1 spare gate) to drive a low-side `BSS138` gate. Each
  shared cathode line has one limiting resistor on large pads.
- **Current [C]:** 5 V supply, Vf at 20 mA typ/max R 2.2/2.8 V, G 3.3/4.1 V, B 3.3/4.0 V [D: WP154
  line 68]. Starting values from existing parts: red `ERJ-2RKF3300X` 330 ohm (line 140):
  (5 - 2.2) / 330 = 8.5 mA, 24 mW; green and blue `ERJ-3EKF1500V` 150 ohm (line 131):
  (5 - 3.3) / 150 = 11.3 mA typ, about 6 mA at Vf max, 19 mW. All below the 30/25 mA
  continuous ratings (lines 63, 71). Values are tuned at fit.
- **Several lenses lit:** they share the colour's resistor, so the current divides. Safe, dimmer.
- **Sneak paths:** none. An unlit lens has a floating anode; its diodes see no reverse voltage
  above the colour-line differences (below VR 5 V, line 65).

**Pins:** HID 4 (2 I2C + 2 theme selects) plus the 6 code inputs (R5.2).

| Alternative | Pins | Why not the default |
| :--- | :--- | :--- |
| A1: 16 (or 12) direct HID select pins, no expander | 12-16 + 2 theme selects | HID total rises to 98-102 of 92 (88 - 2 I2C + 12 or 16 selects): over budget (R6.3) |
| A2: 4-to-16 active-low decoder (74HC154 class [G]) | 4 + 1 enable + 2 | Hardware one-hot, but no existing part or local datasheet; part chosen after test |
| A3: I2C expander (recommended) | 2 + 2 | Existing part, local datasheet, dark at power-on, any lens pattern from firmware |

### 5.2 Output code header (E19 Item 35)

- 6x3 2.54 mm block (OPT-CODE-0 to -5): column 1 `3V3_ENIG` bussed, column 2 `OUT_CODE_n_N`,
  column 3 GND bussed; one shunt per row.
- Shunt 2-3 (GND) = bit 1; shunt 1-2 (3V3) = bit 0; no shunt = bit 0 (HID weak pull-up).
- 1 kohm `ERJ-2RKF1001X` between each centre pin and its HID pin (`OUT_CODE_n_N_PIN`).
- Firmware reads the 6 inputs (weak pull-ups enabled), maps the 64 codes to lens and theme, and
  drives the expander and `OUT_PRESSED_N`/`OUT_SHIFT_N`. The mapping is firmware.
- Placed at the right edge of the Output area, beside the Output display, reachable from L4.

### 5.3 Six-bit bar displays (E19 Items 36, 43)

- **Two THT bar displays**, one at the right edge of the Input area and one at the right edge of
  the Output area, inserted from L4 and soldered after manufacture (Item 43 (a)).
- **Generic footprint assumption [G]:** 10-segment bar graph in a DIP-20 body, 2.54 mm pitch,
  7.62 mm row spacing, separate anode and cathode per segment. Segments 1-6 used, 7-10 NC. A
  turned-pin DIP-20 socket uses the same holes. Check the pin map of the part bought; a reversed
  part only sees 3.3 V reverse, inside a typical LED VR of 5 V [G], so turn it round.
- **Segment current:** anode through `ERJ-2RKF3300X` 330 ohm from the display supply jumper:
  (3.3 - 2.0) / 330 = 3.9 mA at an assumed 2.0 V Vf [C/G]; value set at fit.
- **Input display:** cathodes on 6 HID pins `IN_DISP_{0..5}_N`, LOW = lit = bit 1, showing the
  6-bit code firmware generates from a key press. During configuration the weak pull-up keeps it
  dark. Firmware sets a drive strength of at least 8 mA [G].
- **Output display:** cathodes wired to the code header centre nodes `OUT_CODE_{0..5}_N`. A GND
  shunt lights the segment through the shunt; 3V3 or no shunt leaves it dark. 0 HID pins, and it
  shows the jumper value even with the HID unconfigured. Alternative: HID-driven (+6 pins, 94 of
  92: over budget).
- `150060VS75000` (line 138) is no longer the display part.

### 5.4 Per-key LED mounting test (E19 Item 41)

The owner will test several mountings before choosing; parts are chosen after test. Separate key
sites are used, because a dual footprint at one site would overlap: an aperture, top-face pads and
THT holes all need the same spot under the switch's LED window.

| Column of each 3 x 4 region | Mounting | Footprint |
| :--- | :--- | :--- |
| 1 (4 keys) | Reverse-mount SMD on L1, shining through an aperture into the LED window | Aperture plus 4 pads on L1. Reference package SK6812MINI-E class, 3.2 x 2.8 x 1.78 mm [D: `Adafruit-4960_SK6812MINI-E_REV02_EN.md` line 476]; aperture size from its PDF drawing at capture |
| 2 (4 keys) | Top-mount SMD on the L4 user face inside the switch recess, hand-soldered | 4 pads on L4; maximum LED height = recess depth (R5-1) |
| 3 (4 keys) | THT LED through the switch's LED window, from L4 | MX LED-hole convention (-1.27, +5.08) and (+1.27, +5.08) from the switch centre [G] suits a 2-lead LED; for a 4-lead RGB part the footprint is a 4-hole row centred on the window, pitch to suit the part chosen after test. If the switch has no LED opening for leads (R5-1), column 3 becomes a second reverse-mount column |

- Every site of a region is wired to that region's per-key channels, whatever its mount type.
- Generic 4-pin symbol: common anode + R, G, B for plain families; VDD, DIN, GND, DOUT for K4.
- All columns sit at the south position (Entry 1), clear of the socket on L1 (R5.5).

### 5.5 Key site (E19 #6, Item 33)

Kailh-style MX hot-swap sockets on L1 (machine-assembled); switches pushed in by hand from L4.

| Feature | Position from switch centre (mm) | Source |
| :--- | :--- | :--- |
| Centre post hole | NPTH 4.0 at (0, 0) | KiCad `SW_Cherry_MX_1.00u_PCB` lines 236-242 |
| Locating pegs | NPTH 1.7 at (-5.08, 0) and (+5.08, 0) | Same file lines 229-249 |
| Switch contact 1 | (+2.54, -5.08) | Same file lines 250-257 (footprint origin) |
| Switch contact 2 | (-3.81, -2.54) | Same file lines 258-265 |
| Socket holes | NPTH 3.0 at both contact positions | Repo `SW_PG151101S11.kicad_mod` lines 11-12, socket mirrored onto L1 |
| Socket pads | SMD 2.55 x 2.5 at socket (-6.725, -1.27) and (+6.725, +1.27); socket origin at the contact midpoint (-0.635, -3.81) | Same file lines 13-14 |
| Grid | 19.05 x 19.05 | Cherry MX2A datasheet; KiCad keycap outline |
| LED window | Assumed (0, +5.08) until measured | [G]; R5-1 |

Axes follow KiCad: +X right, +Y down (south), viewed from the switch side. The KiCad file origin is
contact 1; the centre post is at file (-2.54, +5.08), and the table subtracts it. KiCad path:
`%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Button_Switch_Keyboard.pretty\` (9.0
identical). No Kailh or hot-swap footprint exists in the installed KiCad library; the repo footprint
`src/Electronics/Library/SamacSys_Parts.pretty/SW_PG151101S11.kicad_mod` (`PG151101S11`) covers it.
Switch `MX2A-71NB` (Cypher-Input `Design_Spec.md` line 133) is the PCB-mount, 5-pin version
(centre post, two contacts, two plastic pegs), so the peg holes are needed
[D: `design/Datasheets/Cherry-MX2A SILENT RED-datasheet.md` lines 133-134]. 45 cN, bounce < 1 ms,
rated 10 uA to 10 mA, so the MAX10 weak pull-up current suits it [D/M].

### 5.6 Entry bank and damping leg (E19 #4, Item 38)

Facts are in `clarifications-r5.md` K1.1. Plan:

- **Entry bank:** 5x 10 uF X7R 50 V 1206 `CL31B106KBK6PJE` in a star/spoke at the 5 V entry hub
  (copy of GRS `design/Standards/Global_Routing_Spec.md` lines 160-164; Entry 17 item 4).
- **Damping-leg position at the hub (OPT-STORE-DAMP):** two alternative positions, fit one:
  - Radial THT, 2.5/5.0 mm lead pitch, hand-fitted, with a 1206 series-resistor position.
  - SMD EIA 7343 (D case), with its own 1206 series-resistor position.
- **Default fit (R5-3):** aluminium electrolytic about 220 uF, at least 16 V, 0 ohm in series [G];
  part chosen after test. For polymer or MLCC, fit about 0.1-0.2 ohm in series.
- **Why:** an all-MLCC bank plus about 1 uH of bench lead forms a lightly damped LC: Z0 = 0.14 ohm,
  f0 about 22.5 kHz for 50 uF [C]. Hot-plug overshoot can reach about 1.5-2x, so 7.5-10 V on a
  5 V input [G]. The PoC LDO `TPS75733KTTRG3` input is rated -0.3 V to 6 V absolute maximum
  [D: `tps757-datasheet.md` line 55], and `SMBJ18A-Q` (18 V standoff, line 54) would not clamp
  that. A damping leg with ESR near Z0 and C of at least 4x the bank removes the ringing [G].
- **Probes:** `TP-P-RAW`, `TP-P-STORE`, `TP-P-DAMP-A/B`, each with adjacent GND, for a hot-plug
  scope capture with and without the damping part.

### 5.7 USB connector for the JTAG bridge (E19 Item 45)

- The laptop is the USB host; the FT232H is a USB device, self-powered (DEC-102). The PoC needs a
  device-side receptacle. `48406-0003` (line 112) is a host-side Type-A receptacle (R5-2, K1.2).
- **Recommended (R5-2 default):** USB-C receptacle with USB 2.0 D+/D-, CC1 and CC2 each to GND
  through 5.1 kohm Rd [G]; works with a standard A-to-C cable. No existing data-capable part
  (`USB4135-GF-A` is power-only, Power_Module `Design_Spec.md` lines 792-793); part chosen at
  capture by the owner. ESD from the existing `TPD2E2U06DRLR`/`TPD4E05U06QDQARQ1` family.
- VBUS feeds only the presence-sense divider; it never powers the board.

### 5.8 ID straps and conditional DEV straps (E19 Item 46, M-13)

- **ID straps:** 3 per module ("module ID0-ID2 on J1"; contact numbers from module Round 2),
  6 headers. Each is a strap header (R4.3): 3V3 / signal / GND with 1 kohm in series.
- **Series resistor, recommended:** if firmware drives an ID pin as an output against the strap,
  the current is 3.3 V / 1 kohm = 3.3 mA, inside the 25 mA absolute maximum [M]. LOW level:
  3.3 x 1k / (1k + 7k) = 0.41 V, below VIL 0.8 V [C]; still 0.64 V with an extra 10 kohm module
  pull-up in parallel [C]. Always fit a shunt.
- **`DEV_CLRn` / `DEV_OE` (conditional):** the owner keeps `DEV_CLRn` as reset and uses `DEV_OE`
  from "CM5 stably powered" (M-13). The PoC has no CM5. If module Round 2 brings either to a
  contact, the carrier gives each a strap header with a test point, default 3V3: `DEV_CLRn` HIGH =
  registers run; `DEV_OE` HIGH = outputs as programmed; LOW clears registers / tri-states all
  I/O [G; the local MD notes the enable method is missing, line 752]. Use a direct strap or at
  most 330 ohm: a 1 kohm series resistor against a 2.7 kohm module pull-up gives 0.89 V, above
  VIL [C]. If both are dedicated, each module has 90 user I/O instead of 92 [M line 458].

### 5.9 Dimmer and wake replay isolation (E19 Item 8)

- The dimmer is user hardware (Entry 9 POC-DIMMER), not a test stimulus: MIC1555 `MIC1555YM5-TR`
  (line 99) with RV1 `3310P-001-503L`, full 1-99% span, seven large tuning pads.
- OPT-DIM-STIM (external PWM input) is removed: firmware supplies every test signal, and the
  RV1 sweep already covers 1-99%.
- OPT-DIM-ISO: an `ERJ-2GE0R00X` 0 ohm (line 242) on enlarged pads between `DIMMER_PWM_N` and the
  USM pin, with a test point on each side. Remove it to replay a recorded PWM from a digital probe
  with no contention. OPT-WAKE-ISO does the same for `WAKE_N`.

### 5.10 `ENC_ACTIVE_N` (E19 #8, #12, Items 9, 12)

- Straight trace from a HID user I/O to a USM user I/O. No jumper, no 0 ohm.
- Active-low. Firmware form (a): LOW while any key is held (HID firmware generates; USM firmware
  consumes, runs the timeout and wakes by enabling/disabling the theme PWM).
- `TP-HU-ENC-ACTIVE-N` with adjacent GND.
- **One 1x3 bias header, recommended:** the owner named pull-up testing as possibly the only thing
  the hardware cares about. Costs about 71 mm^2. No shunt: USM firmware pull-up holds idle HIGH.
  1-2: idle defined by 10 kohm even if both firmware pull-ups are off or the HID is unpowered.
  2-3: forces "active" whenever the HID pin is tri-stated, to test the no-timeout path. HID
  driving HIGH into the 1 kohm draws 3.3 mA (safe). During HID configuration its weak pull-up
  reads idle HIGH, so an unconfigured HID never signals activity.

## 6. Pin budgets

### 6.1 Rules

- **Device [M]:** `10M04SCE144I7G` E144: 92 user I/O with the configuration pins on the module;
  89 if `DEV_CLRn`, `DEV_OE` and `CRC_ERROR` are all dedicated (MD line 458). The owner makes
  `CRC_ERROR` user I/O (M-13), so 90 is the floor if `DEV_CLRn` and `DEV_OE` are dedicated.
- **Module Round 2 keeps 92 user I/O on the connectors** (module folder, path only).
- **E19 M-7 (c):** Input functions may use Output-facing contacts.
- Spare pins are margin, not demand. Every connected pin gets a test point (R4.1).
- Clock inputs (timer PWM, clock option) use the contacts nearest the FPGA clock pins (M-12).

### 6.2 USM module

| Function | Dir | Pins |
| :--- | :--- | :--- |
| Theme C1-C4 x RGB | Out | 12 |
| Space, Enter (R-A) | In | 2 |
| Wake raw + conditioned | In | 2 |
| Dimmer PWM (clock-capable) | In | 1 |
| `ENC_ACTIVE_N` | In | 1 |
| ID0-ID2 | In | 3 |
| Clock option | In | 1 |
| **Total** | | **22 of 92** (r4: 23) |
| Debug pads `DBG_U0..7` | In/out | 8 (from the spares) |

### 6.3 HID module

| Group | Function | Pins |
| :--- | :--- | :--- |
| Input | Keys: R-A 8 + 2 Shift, R-B 10 + 2 Shift, R-C 10 + 2 Shift | 34 |
| Input | `SHIFT_SEL_N` | 1 |
| Input | K2 theme inputs | 12 |
| Input | Drive group `IN_DRV_01..15` (3 x 4 scan; K2 uses 9) | 15 |
| Input | Pixel data | 1 |
| Input | K5 I2C | 2 |
| Input | `I_INHIBIT_N`, `I_READY_N` | 2 |
| Input | `ENC_ACTIVE_N` | 1 |
| Input | Input display | 6 |
| **Input subtotal** | | **74** |
| Output | Code inputs | 6 |
| Output | Lens expander I2C | 2 |
| Output | `OUT_PRESSED_N`, `OUT_SHIFT_N` | 2 |
| **Output subtotal** | | **10** |
| Support | ID0-ID2 | 3 |
| Support | Clock option | 1 |
| **Total** | | **88 of 92 (4 spare; 2 spare if 90)** |

Fit [C]: 88 fits. Input 74 exceeds the Input-facing connector, so it also uses the bottom connector
and Output-facing contacts (M-7 (c)); the Output side needs only 10. The spares go to debug pads.

**If over budget later, in this order:** drive group as a 4 x 3 scan, 13 pins (saves 2); pair each
region's two Shift contacts on one pin (saves 3; Entry 9 "one logical Shift"); drop the HID clock
option (saves 1). Rejected: a key matrix (needs diodes and departs from one key per pin, E19 Item
10); direct lens selects (A1, 98-102 pins); HID-driven Output display (94 pins).

## 7. Parts and BOM mapping

### 7.1 Rules

MPNs are copied verbatim from `design/Electronics/Consolidated_BOM.md` (line numbers) or the named
board document; none is altered and no BOM row is added. Murata is excluded. "Part chosen after
test" = the owner sources it once tests show what will be built; footprints stay generic. A
library's generic package label is not a proven pad map (G2 check).

### 7.2 Mapping

| PoC function | Part (MPN as written) | Source | Status |
| :--- | :--- | :--- | :--- |
| Theme muxes (Input K1 and Output 4:1) | `74HC157PW-Q100,118` | line 183 | Existing |
| Wake conditioner, Output cathode-gate inverters | `NL27WZ14DFT2G-Q` | line 101 | Existing |
| Dimmer timer / RV1 | `MIC1555YM5-TR`; `3310P-001-503L` | line 99; USM `Design_Spec.md` line 242 | Existing |
| Dimmer steering diodes | `BAT54` | line 56 | Existing |
| Wake button | `B3F-1070` | line 135 | Existing (THT) |
| Lens LED | `WP154A4SEJ3VBDZGW/CA` | line 129 | Candidate; part chosen after test |
| Lens high-side P-FET | `SQ2319ADS-T1_BE3` | lines 130, 198, 209 | Existing |
| Level shifters, low-side switches | `BSS138`; `BSS138LT1G` | lines 66, 199, 210; 171 | Existing |
| Lens select expander | `MCP23017T-E/SO` | lines 136, 184 | Existing |
| Bias pull-up / pull-down, strap series, I2C pull-ups | `ERJ-2RKF1002X`; `ERJ-2RKF1001X` | lines 80; 84 | Existing |
| Lens and display limiting | `ERJ-2RKF3300X`; `ERJ-3EKF1500V` | lines 140; 131 | Existing starting values |
| Replay isolation links | `ERJ-2GE0R00X` | line 242 | Existing |
| Entry bank | `CL31B106KBK6PJE` | line 109; GRS lines 160-164 | Existing |
| Damping leg capacitor and series R | None in the repo (all bulk parts are MLCC) | K1.1 | Part chosen after test (R5-3) |
| 3V3 LDO | `TPS75733KTTRG3` | line 97 | Existing |
| Input protection | `LM74700QDBVRQ1`; `0ZRB0600FF1A`; `SMBJ18A-Q` | lines 96; 58; 54 | Existing candidates |
| Current shunt / monitor | `KRL6432T4-M-R010-F-T1`; `INA219AIDR` | lines 75; 100 | Existing |
| JTAG bridge, buffer, crystal | `FT232HL-REEL`, `SN74LVC2G125DCUR`, `435F12012IET` | lines 188-190 | Existing |
| USB ESD | `TPD2E2U06DRLR`, `TPD4E05U06QDQARQ1` | lines 52, 53 | Existing |
| USB device receptacle | None data-capable (`USB4135-GF-A` power-only; `48406-0003` host Type-A) | lines 62, 112 | Owner chooses (R5-2) |
| USB-C Rd | 5.1 kohm [G]; no existing part | - | Chosen with the receptacle |
| Module connectors | Samtec QTS/QSS -025 family | Consolidated BOM; module folder | Existing family |
| Hot-swap socket | `PG151101S11` | Cypher-Input `Cypher_Input_26_Char_Design.md` line 89 | Existing |
| Key switch | `MX2A-71NB` | Cypher-Input `Design_Spec.md` line 133 | Existing; R5-1 measurements |
| Per-key LEDs (all mount types) | None (DR-CYPI-06 placeholder, Cypher-Input line 134) | - | Part chosen after test; generic footprints |
| Addressable pixel (K4) | SK6812MINI-E datasheet only | `design/Datasheets` | Part chosen after test |
| PWM controller (K5) | PCA9685 datasheet only | `design/Datasheets` | Part chosen after test |
| Bar displays | None | - | Part chosen after test; DIP-20 footprint |
| 1x3, 1x2, 6x3 headers and shunts | None (nearest 2.54 mm: `PH1-05-UA` line 128, `RS1-05-G` line 118) | - | Generic 2.54 mm; part chosen at capture |
| Banana jacks | None | - | Generic; owner stock |
| Test points | Bare copper loop pattern (Cypher TP1-TP12) | - | Pattern only |
| Six-bit display LED (r4) | `150060VS75000` | line 138 | Withdrawn from the PoC display |

## 8. Layout inputs

### 8.1 Stackup and faces

| Input | Application [D/P] |
| :--- | :--- |
| Stackup | GRS 4-layer baseline: L1 signal/components, L2 solid GND, L3 power, L4 signal; 2oz outer, 1oz inner (`design/Production/JLCPCB_Manufacturing.md` lines 52-58) |
| L1 versus L4 (Item 44, closed) | Same copper and fabrication. Two real differences: L1 is referenced to the solid GND plane L2 and L4 to the L3 power pour (GRS lines 88-91), so USB D+/D- and JTAG run on L1; machine SMT assembly is on L1 only (GRS lines 69, 95) |
| Assembly | Machine: all SMD on L1, including sockets and reverse-mount LEDs. By hand from L4: switches, THT lenses, bar displays, headers, wake button, RV1, banana jacks, THT per-key LEDs, top-mount per-key LEDs (column 2) |
| CI | 90 ohm USB pair per the fab stackup; low-stub probe pads only |
| `3V3_ENIG` | Surface trace at least 0.80 mm plus power pour; one VCC for all module banks |
| Ground | Continuous L2; no cuts for measurement |
| Decoupling | Entry bank at the hub (R5.6); per-IC bypass on the carrier; MAX10 bypass on the module |

### 8.2 Size and placement assumptions

| Parameter | Value [C/P] |
| :--- | :--- |
| Key region | 3 x 4 at 19.05 mm = 57.15 x 76.20 mm each |
| Three Input regions side by side | 171.45 x 76.20 mm before margins |
| Lens field | 16 sites in 4 x 4 at 19.05 mm = 76.2 x 76.2 mm (pitch may change to suit the lightboard) |
| Bias headers | 33 x about 71 mm^2 = about 2343 mm^2 |
| Strap headers | 6x3 code block about 8 x 16 mm; 6 ID 1x3 headers |
| Displays | DIP-20 body about 25 x 10 mm each, at the right edge of I and O |
| Whole board | W = W_I + W_H + W_U + W_PJ + margins; H = H_I + H_O + module lane + margins (formula; outline from the module drawing) |

### 8.3 Placement and isolation rules

- Floorplan (accepted, Entry 15): O top-left, I bottom-left, U right, P/J far right, H on the O/I
  boundary.
- **Both modules rotated (E19 Item 40):** power/JTAG edge faces right toward P/J, so power enters
  from the right. For H: Output-facing connector up (O), Input-facing connector down (I), bottom
  connector to the left edge carrying Input overflow. U: same rotation, or whatever routes most
  easily at layout.
- Carrier mirrors the module contact map; contacts the module defines as 3V3 or GND go straight to
  the planes (E19 #16-#17, M-3). Corner standoffs on the carrier at the module corner holes; height
  = mated connector stack height from module Round 2.
- Guide-post holes for the top and bottom carrier connectors if the chosen Samtec parts have posts
  (M-11, module folder).
- Clock contacts: carrier oscillator footprint beside the contact nearest the FPGA clock pin (M-12).
- **JTAG routing:** TCK and TMS from the buffer as a star; TMS never routed beside TDI; the
  U -> H TDO/TDI hop and the TDO return run on L1 over solid GND with GND guard traces or stitched
  GND on both sides (E19 module-diagram note).
- `ENC_ACTIVE_N`: one short trace H -> U with its TP and bias header at the H/U boundary.
- Theme nets: star from U to I (12) and to O (12); I and O selections stay local.
- Lens field with its P-FETs and level shifters beside each lens; expander and muxes between the
  lens field and H; code header and Output display at the right edge of O; Input display at the
  right edge of I.
- Entry bank, damping leg, protection and banana jacks together at P with the hot-plug TPs; keep
  timing/wake and USB/JTAG away from LED and regulator loops.
- Bias header strips beside the module connector they serve, outside keycap and lens envelopes.
- Per-key LED columns per R5.4, south of each switch, clear of the socket on L1.

## 9. Decision register

### 9.1 Closed

| ID | Answer applied | Source |
| :--- | :--- | :--- |
| DECISION-CAPACITY | One region per option; Space/Enter only in R-A | Entry 17 item 1; E19 Item 34 |
| DECISION-START | 1x3 bias header, set of 33 | Entry 17 item 2; E19 #2, Item 37 |
| DECISION-PROTOCOL | Active-low only on PoC-test user I/O | Entry 17 item 3 |
| DECISION-ENDPOINT | MIC1555 1-99% | Entry 17 item 5 |
| DECISION-ASSEMBLY | L1 = assembled face; sockets on L1; hand-fitted parts on L4 | Entry 17 item 6; E19 #6, Items 43, 44 |
| DECISION-CONFIG | Configuration pins and JTAG pulls on the module; no debug LED | Entry 17 item 18; E19 #21 |
| DECISION-WAKE / TIMEOUTHW / TIMEOUTCFG | Wake on the USM; timeout and its settings are USM firmware | Entry 15; E19 Item 14 |
| DECISION-LINK / ACTIVITY | `ENC_ACTIVE_N` straight trace, form (a), every key counts (firmware) | E19 #8, #12, Items 9, 10, 12, 39 |
| DECISION-STIMULI | Firmware only; generous test points; replay links | E19 Item 8 |
| DECISION-KEYS | Every key on its own user I/O | E19 Item 10 |
| DECISION-OUTPUT | 16-site lens field, expander select, 4-colour theme mux, 6x3 code header | E19 Item 35; R5.1 |
| DECISION-DISPLAYS | Two THT bar displays on L4 at the right edges | E19 Items 36, 43 |
| DECISION-USMORIENT | Rotated; power from the right | E19 Item 40 |
| DECISION-LEDMOUNT | Mount type by column | E19 Item 41; R5.4 |
| DECISION-IDPINS | 3 ID straps per module with 1 kohm series | E19 Item 46 |
| DECISION-DEVICE | MAX10 documents not needed | E19 Item 30 |
| DECISION-MODULES | Two identical modules, Samtec, carrier oscillators, one VCC, rotated, standoffs on carrier | Entries 15-17; E19 #16-#17 |

### 9.2 Open and deferred

| ID | Question | Default | Gate |
| :--- | :--- | :--- | :--- |
| R5-1 | Switch measurements | KiCad MX + socket geometry; LED window at (0, +5.08) | G2 (owner, tomorrow) |
| R5-2 | USB connector type | USB-C with 5.1 kohm Rd | G2 |
| R5-3 | Damping-leg fit | Electrolytic about 220 uF fitted | G2 |
| DECISION-PINS | Module contact map carries USM 22 / HID 88 | Module Round 2 (path only) | G2, not an owner question |
| DECISION-VALUES | Timer, RC, limiting and shunt values | Derived at capture from local data | G2 engineering |
| DECISION-LAYOUT | Stackup, module escape, CI, shielding | 4-layer baseline | G3 engineering |
| DECISION-BRIGHTNESS / RANGE / STARTUX / TIMEOUT / WINNER | Post-test choices | Measured on the PoC | G4 |

## 10. Approval gates and handoff

| Stage | Required artifacts | Authority |
| :--- | :--- | :--- |
| G1 concept | Closed by Entries 15-19; R5-2 and R5-3 run on their defaults unless the owner objects | Izzy |
| G2 capture preparation | Module Round 2 contact map; R5-1 measurements; library qualification; circuit values | Morgan; owner supplies measurements only |
| Capture authorization | Approved concept and G2 data | Separate explicit Izzy authorization for Sam |
| G3 layout | Footprints, faces, outline, rotation, JTAG/USB routing, probe atlas | Sam with Morgan review |
| Procedure preparation | Option, bias and strap tables per test; replay procedure; safe-change rules | Casey with Morgan and Sam data |
| G4 close-out | Recorded comparisons; owner decisions; candidate DECs (R11.2) | Izzy selects |

Sam handoff adds to r4: the lens drive (R5.1), code header (R5.2), displays (R5.3), mount-by-column
key sites (R5.4, R5.5), damping leg (R5.6), USB (R5.7), straps (R5.8), replay links (R5.9) and the
JTAG routing rule (R8.3). Casey handoff adds: code and ID strap tables, replay procedure, hot-plug
capture, display power ranking.

## 11. Carry-forward and candidate DECs

### 11.1 Follow-up areas (not applied)

| Area | Possible follow-up after results |
| :--- | :--- |
| Encoder_Module | MAX10 module, 3 ID pins on J1, `DEV_CLRn`/`DEV_OE` use (module folder, path only) |
| Cypher-Input | Per-key LED mounting result, drive/current, layer naming alignment (owner: confirm later) |
| Cypher-Output | Lens drive from the PoC result (expander plus shared cathode lines), lens count |
| USM | Twelve-theme PWM, dimmer, wake, firmware timeout with `ENC_ACTIVE_N` |
| Power/standards | Entry damping leg if the hot-plug test shows ringing; bias-header method |
| `ENC_ACTIVE_N` meaning | PoC firmware form versus the production `KBD_ENC` text (Encoder_Module `Design_Spec.md` lines 60-62), reviewed at close-out; owner: decided in logic |
| DEC-035 / base64 | `+` and `/` follow-up already tracked; DEC files append-only |
| TEMPEST (Entry 18) | Deferred by the owner until the other items are finished (E19) |

### 11.2 Candidate DEC topics at close-out (Entry 17 item 27)

None created; the next free number is DEC-110, for reference only.

| Candidate | Topic | Source |
| :--- | :--- | :--- |
| CD-01 | MAX10 `10M04SCE144I7G` replaces MAX II on the Encoder_Module | Entries 15, 16 |
| CD-02 | Samtec QTS/QSS module connectors replace DF40C | Entry 16 item 15 |
| CD-03 | Role-agnostic module with 3 ID pins on J1 | Entry 16 item 23; E19 Item 46 |
| CD-04 | Keyboard LED technology winner | G4 |
| CD-05 | Lens drive: expander-selected high side with shared theme-gated cathode lines | E19 Item 35; G4 |
| CD-06 | Twelve theme PWM lines versus production sixteen | R11.1 |
| CD-07 | USM MAX10 module and two-TAP JTAG chain | Entries 5, 15 |
| CD-08 | Timeout in USM firmware with `ENC_ACTIVE_N` (firmware-defined, straight trace) and USM wake | Entry 15; E19 #8, #12 |
| CD-09 | Space/Enter returns to the USM | Entries 4, 5 |
| CD-10 | Active-low scope and the bias-header method | Entry 17 items 2, 3 |
| CD-11 | Final dimmer range | G4 RANGE |
| CD-12 | Layer naming alignment | E19 Item 44 (later) |
| CD-13 | DEC-035 base64 `+`/`/` amendment (already tracked) | README |
| CD-14 | Entry-bank damping leg, only if the hot-plug test justifies it | R5-3 |
| CD-15 | Per-key LED mounting method | E19 Item 41; G4 |

## 12. Data Izzy must supply before capture

| Input | Action | Gate |
| :--- | :--- | :--- |
| Switch measurements | R5-1 (five short measurements, tomorrow) | G2 |
| USB connector | R5-2: only if you object to USB-C; you pick the part | G2 |
| Damping leg | R5-3: only if you object to the default | G2 |

Everything else is engineering: library pad maps, timer/RC/current/shunt values, module contact
map closure against R6, start-up qualification and the probe atlas. Post-test choices (winner,
brightness, range, mounting, lens and LED parts) are not prerequisites.

No hardware or production file is changed. Only `poc-capture-readiness-r5.md` and
`clarifications-r5.md` are created.
