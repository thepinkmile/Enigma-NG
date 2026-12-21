# Keyboard and LED PoC - Capture Readiness, Round 9

**Author:** Morgan, Senior Electronics Engineer
**Date:** 2026-12-02
**Last Updated:** 2026-12-20
**Status:** Focused R9 discussion proposal ready for owner review; engineering and hardware qualification remain open.
**Scope:** Current nets, options, circuits, probes, pin budgets, sourcing requirements and bounded manual tests.

> PROPOSAL ONLY. The owner's instruction to apply Entries 30-36 authorizes this discussion revision,
> not capture/layout/manufacture. This replaces R8; all earlier files remain unchanged history.
> Read with [clarifications-r9.md](clarifications-r9.md) (CL9) and
> [module R5](../max10-encoder-module-discussion/module-pinout-proposal-r5.md).
> K1-K6 and C1-C4 retain the option-family and colour-model definitions in `options-analysis-r3.md`.

Evidence: [O] owner Entries 1-36; [D] local design/library/datasheet; [M] local MAX10 markdown
`../max-10-fpga-details/10M04SCE144I7G-datasheet.md`; [C] calculation with stated inputs;
[P] proposal; [G] engineering reasoning; [U] unavailable/unverified. G1 = concept review,
G2 = capture preparation, G3 = layout qualification, G4 = later measured PoC results.
R followed by a section number refers to this document, not a historical round.
Requirement/option/probe/source/test IDs are documentation identifiers, not production RefDes.
No tests or simulations have been executed for this revision.

The carrier has two identical role-agnostic modules, U (USM) and H (HID). Module R5 is the current
source for contact maps and carrier rules. Existing module geometry is unchanged.
Production rules are context, not a veto of owner-requested PoC comparisons. Firmware is the owner's:
no FPGA implementation, activity semantics, timeout policy or new signal generator is supplied here.

## Entries 23-36 applied

| Entry | Owner requirement | Concrete R9 location |
| :--- | :--- | :--- |
| 23 | Sourcing table; fit-for-purpose sizes; TDO fitted; record C23 conflict | R5.11, R7; README sourcing and close-out |
| 24 | Equal-value star, centre only KO-CAP; no separate damping leg; confirmed 22 ohm codes | R2.2, R3, R4.2, R5.6, R7, R8.2-8.3 |
| 25 | OA-1 measurements complete; retain optional peg holes; no LED lead holes | R5.4-5.5; CL9 closed-facts register |
| 26 | Confirmed 68 ohm codes; basic lab-supply stability only; multi-switch keys and debounce | R5.5.2, R5.6, R5.11-5.13; README confirmed table |
| 27 | -A everywhere; all QSS GP; only carrier J1 guided; parallel contacts; raw OR conditioned into one input; Casey manual plan | R2.4, R3, R4, R5.12-5.13, R6, R7.2, R8.3; module R5 |
| 28 | XVX Seaweed information does not define mounting-socket coordinates | R5.5.2; CL9 measured owner data |
| 29 | R5/R8 discussion revision authorized; preserve earlier rounds and user work | R5 module pairing retained; R8 content carried forward except where Entries 30-36 supersede it |
| 30 | Actual Space 117.9-118.0 x 18.32 mm, centred middle stem, about 100 mm outer spacing; current caps only, stabilizers future | R5.5.2; R8.2; CL9 |
| 31 | Wide rectangular Enter 42.0 x 18.2 mm, symmetric outer sockets 23.8 mm apart; common height 10.65 mm reference only; rough KLE received | R5.5.2; R8.2.2 |
| 32 | Letter key = 1 x 1; at least 1 mm physical inter-key edge gap, separate from KLE cells | R5.5.3; R8.2 |
| 33 | TWO active outer Enter switches, centre unused; normally-open contacts parallel to existing ENTER_N | R2.3; R5.5.2; R9.1 |
| 34 | Centred normal-key socket; raw 18.2/18.25 mm measurements retained in owner log | R5.5.2; nominal interpretation controlled by Entry 35 |
| 35 | Nominal 1U = 18.25 x 18.25 mm; scale dimensions/initial coordinates by 18.25, preserve multi-unit sizes and measured wide caps | R5.5.2-5.5.3; R8.2.2; no repeated depth/height requests |
| 36 | Left Shift 23.0 mm, right Shift 32.5 mm; ONE centred switch socket each; PH-1 answered | R5.5.2; R8.2.2; R9.1; CL9; measured widths in separate preview, original KLE unchanged |

The removed external damping arrangement has no circuit, sourcing, probe, procedure or layout requirement
in R9. TEMPEST T-1 through T-9 remains informational/deferred, not implemented.

## 1. Requirement traceability

The owner log controls. Earlier requirements remain only where Entries 23-36 do not supersede them.

| Entry | Working requirement ID | Requirement / disposition | Home |
| :--- | :--- | :--- | :--- |
| 1/25/28-36 | POC-MECH | OA-1 complete; optional 3/5-pin peg holes retained; Space/Enter/Shift data received, two outer Enter switches selected, one centred socket per Shift; PH-1 answered, physical fit unqualified | R5.4-5.5; R8.2; R12 |
| 1/24/26 | POC-FIXTURE | Micro-B JTAG bridge, banana input, two bar displays, five equal-value entry-star capacitors; no extra damping leg | R2, R5 |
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
| 9/27 | POC-SHIFT | All Shift key sites form one firmware modifier; physical contacts under each cap are parallel into that site's single input | R2.4, R5.5.2 |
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
| 16/19/21 | POC-ROTATE | Both modules rotated; J1 (power/JTAG) faces P/J on the right, J2 up, J3 down, J4 left (E19 Item 40, E21) | R8.3 |
| 17 | POC-CAPACITY | One input region per illumination option; Space/Enter only in R-A | R2.4 |
| 17/19/20 | POC-BIAS | 1x3 pull-select header (accepted, E19 #2) on every brought-out module user I/O net, both modules (E20 Item 37); 95 headers | R4.3 |
| 17 | POC-ACTIVE-SCOPE | Active-low limited to PoC-test user I/O; others follow their role standard | R2.1 |
| 17/24/26 | POC-STORE | Five 10 uF capacitors: four ceramics and ONLY centre KO-CAP polymer tantalum; ordinary startup/ripple/load-step checking | R5.6 |
| 17 | POC-RANGE | Full 1-99% on the PoC; expected settle about 15-70% | R3 |
| 17/19 | POC-L1 | L1 = assembled face; sockets on L1; switches, displays and THT parts by hand on L4 (E19 #6, Item 43) | R8.1 |
| 17 | POC-NOMAXII | MAX II and old Encoder_Module specs ignored | R6.1 |
| 17/19 | POC-ENC-ACTIVE | `ENC_ACTIVE_N` H -> U, active-low, firmware-defined, straight trace (E19 #8, #12, Item 12) | R2.6, R5.10 |
| 17 | POC-VCC | One VCC, `3V3_ENIG`, for all module banks | R2.2 |
| 17 | POC-TWOMODULES | Two identical modules | R6 |
| 17 | POC-MULTIDEC | Possibly several DECs at close-out | R11 |
| 19/23-36 | POC-RECOMMEND | Engineering derives computable details and qualifies fit; owner supplies remaining source/stock information; PH-1 answered | CL9; README sourcing |
| 19 | POC-FW-STIMULI | All stimuli from MAX10 firmware; no stimulus header; probes can read and replay | R4.1, R5.9 |
| 19/27 | POC-KEYMAP | One existing input per logical key; multiple contacts parallel upstream of raw/conditioned selection | R2.4, R5.12 |
| 19 | POC-LENS | 16 lens sites (12 minimum), HID-selected from a 6-bit jumper code, all four theme colours | R5.1, R5.2 |
| 19 | POC-DISPLAYS | THT bar display at the right edge of both HID areas, fitted on L4 | R5.3 |
| 19 | POC-LEDMOUNT | Several per-key LED mounting options tested; no blocking on a part | R5.4 |
| 19/20 | POC-USB | Bench USB link from the laptop (host) to the FT232H (device) through a Micro-B receptacle (E20) | R5.7 |
| 19 | POC-STANDOFFS | Carrier mirrors module contacts and carries the 5.00 mm corner standoffs (module R5 Section 16) | R8.3 |
| 19 | POC-NODEBUGLED | No debug LED; JTAG pulls on the module | R2.2 |
| 19 | POC-JTAG-SI | TMS not beside TDI; TDI/TDO guarded; no SI issues | R8.3 |
| 20/22 | POC-JTAG-TERM | TCK: 0 ohm branches and the module 68 ohm + 100 pF RC fitted on both modules (XJTAG; module R5 Section 13.2); TMS: 33 ohm source series per branch, always; TDO: 22 ohm series at each module's TDO pin (module R5 Section 13.1); never 33 ohm + RC on TCK, never 0 ohm on TMS (E20 M-6, E22) | R5.11 |
| 20 | POC-NOCONFIG | No configuration contacts (module Round 5): nothing to wire or strap (E20); module 10 kohm pull-ups agreed (E22 M3-4) | R2.2, R8.3 |
| 20/24 | POC-NOELECTROLYTIC | No wet electrolytic; owner chooses polymer tantalum only at the centre of the equal-value star | R5.6 |
| 21 | POC-FPGAUP | Module FPGA-up, QSS sockets on module L4; 5.00 mm mated stack; carrier parts under the module 4.4 mm or less (module R5 Section 16) | R8.3 |

Later owner decisions above control. Historical arrangements are not extra fitted options.

## 2. Signal and net index

### 2.1 Naming and expansion rule

Sections: P Power, J JTAG/USB, U USM site, I Input, O Output, H HID module site (on the O/I
boundary). Application assertion and PWM names end `_N`. Per Entry 17 item 3 the active-low rule
covers only user I/O allocated to PoC tests; JTAG, USB, I2C, analog, power, ID straps and
role-standard control signals follow their own standard and do not end `_N` unless that standard
does. Every set row defines individual nets: expand all members for capture. `TP-<boundary>-<net>`
is a probe ID, not a RefDes; an extra physical crossing adds `-X1`, `-X2`. Rails keep the
canonical `3V3_ENIG`; branch suffixes name measurement points, not new rails. Every module user I/O
net in R2 carries a pull-select header unless R4.3 lists it as an exclusion (E20 Item 37).

### 2.2 Power, JTAG and USB nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `BANANA_5V_RAW`, `BANANA_RETURN` | Banana jacks -> `5V_PROTECTED` node (direct) | 5 V nominal lab supply | `TP-P-RAW`, `TP-P-RETURN` | Connected-first startup and load-step observations (R5.6). No protection components fitted - chain REJECTED (R5.6.4) |
| `5V_PROTECTED`, `BULK_STORE_NODE` | `5V_PROTECTED` node -> five-capacitor entry-star hub -> distribution | Supply | `TP-P-PROTECTED`, `TP-P-STORE` | Direct jack-to-star node; `5V_PROTECTED`/`TP-P-PROTECTED` are legacy names kept to avoid churn - they carry NO protection circuit (REJECTED, R5.6.4). Four 10 uF ceramics plus centre 10 uF KO-CAP (R5.6) |
| `5V_MAIN` branches to I, O | P -> I, P -> O | +5 V | `TP-PI-5V`, `TP-PO-5V` either side of the branch shunt | Per-key LEDs and lens anodes |
| `3V3_ENIG` branches to U, I, O, J, H | P -> each | +3.3 V; the single VCC for all module banks (Entry 17 item 20) | `TP-PU-3V3`, `TP-PI-3V3`, `TP-PO-3V3`, `TP-PJ-3V3`, `TP-PH-3V3` | One regulator; no parallel sources |
| `LED_RAIL_LOCAL_I`, `LED_RAIL_LOCAL_O` (option) | Local regulator -> own driver bank | Value from emitter data at fit | `TP-PI-LED-ENTRY`, `TP-PO-LED-ENTRY` | OPT-LEDRAIL |
| `SHUNT_<branch>_HI/LO` | Kelvin taps -> instrument | Differential analog | `TP-P-<branch>-SH-HI/LO` | Branch list R4.2 |
| `GND` | Continuous plane | Reference | `TP-<boundary>-GND` at every boundary and beside every TP group | No ground cuts |
| `GND_CHASSIS` (if used) | Mounting / USB shield -> chassis tie | Reference | `TP-P-CHASSIS` | G3 |
| `JTAG_TCK`, `JTAG_TMS` | J buffer -> one position per branch (TCK 0 ohm, TMS 33 ohm) -> U and H (star) | Protocol; pulls on the module (E19 #21) | `TP-JU-TCK`, `TP-JH-TCK`, `TP-JU-TMS`, `TP-JH-TMS` | TCK: module RC fitted on both modules; TMS: source series per branch (R5.11) |
| `JTAG_TDI_USM` | J -> U | Serial data | `TP-JU-TDI` | First TAP; bridge TDI 33 ohm series as Cypher R42 |
| `JTAG_USM_TDO_HID_TDI` | U -> H | Serial data | `TP-UH-TDO-TDI` | GND-guarded hop (R8.3); 22 ohm series at the U module TDO pin (module R5 Section 13.1) |
| `JTAG_HID_TDO_RETURN` | H -> J | Serial data | `TP-HJ-TDO-RETURN` | Return to the bridge; 22 ohm series at the H module TDO pin (module R5 Section 13.1) |
| `JTAG_EXT_TCK`, `JTAG_EXT_TMS`, `JTAG_EXT_TDI`, `JTAG_EXT_TDO`, `JTAG_EXT_VCC_TRGT` | External 10-pin USB-Blaster entry header, in line at the break line of the on-board JTAG break-off tab (R5.7.1, frozen pin map) | JTAG entry point / source B after the tab is broken; default source A is the on-board FT232H with the tab intact (OPT-JTAG-SOURCE) | `TP-J-EXT-TCK`, `-TMS`, `-TDI`, `-TDO` + GND | Header GND pins (2, 10) connect directly to the GND pours by local vias, no dedicated trace; VCC(TRGT) from `3V3_ENIG` via a 0-ohm link position; pins 6/7/8 NC in JTAG mode |
| `USB_DP`, `USB_DM` | Micro-B receptacle -> FT232H | USB 2.0 differential | `TP-J-USB-DP`, `TP-J-USB-DM` + GND | Low-stub pads only (R5.7) |
| `USB_VBUS_SENSE` | Micro-B VBUS -> detection divider only | Presence sense; never powers the board | `TP-J-VBUS-SENSE` | Self-powered FT232H (DEC-102) |
| `USB_GND`, `USB_SHIELD` | Micro-B GND and shell -> GND / chassis scheme | Reference | `TP-J-USB-GND`, `TP-J-USB-SHIELD` | G3; Micro-B ID pin NC |
| `BRIDGE_RESET_N`, `BRIDGE_VREGIN`, `BRIDGE_VCCD`, `BRIDGE_VCCIO`, `BRIDGE_VPLL`, `BRIDGE_VPHY` | Local network / P 3V3 -> FT232H | Native | `TP-J-<name>` | Cypher reference circuit |
| `BRIDGE_VCCA`, `BRIDGE_VCORE` | FT232H internal 1.8 V -> bypass | Internal 1.8 V; never tie to 3V3 | `TP-J-VCCA`, `TP-J-VCORE` | Cypher reference |
| `BRIDGE_OSCI`, `BRIDGE_OSCO`, `BRIDGE_REF`, `BRIDGE_TEST` | Crystal/bias network -> FT232H | Native | `TP-J-REF`, `TP-J-TEST`; no probe pad on OSCI/OSCO | 12 MHz crystal, unloaded |

No configuration contacts (module Round 5): nCONFIG, nSTATUS and CONF_DONE are
pulled on the module (E20; 10 kohm pull-ups agreed in E22 M3-4, module R5 Section 14.2). The PoC
has no net, strap, test point or circuit for them; this
follows module R5 CR-10. CONFIG_SEL, JTAGEN and the JTAG pull resistors stay module-local (Entry
17 item 18; E19 #21, M-5). No debug LED on the module or the PoC (E19 #21, M-9).

### 2.3 USM-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `THEME_C{1,2,3,4}_{R,G,B}_N` (12) | U -> I (all 12) and U -> O (all 12) | LOW = colour on (PWM); weak pull-up 7/12/34 kohm during configuration [M]; bias header at the U end | `TP-UI-Cn-x-N` (12), `TP-UO-Cn-x-N` (12) | 12 USM outputs, star fan-out to two branches; 24 boundary probes |
| `SPACE_N`, `ENTER_N` | R-A parallel contact group for each cap -> its existing U pin; same node feeds R-A K1 per-key mux select | LOW = any contact closed; released HIGH only when all open | `TP-IU-SPACE-N`, `TP-IU-ENTER-N` | R-A only; Enter exactly two outer switches, centre unused (Entry 33; R5.5.2) |
| `WAKE_RAW` | Tactile `B3F-1070` -> RC -> U pin and conditioner | LOW = pressed; bias header | `TP-U-WAKE-RAW` | Plain, unlit; sends no ENC_DATA |
| `WAKE_N`, `WAKE_N_PIN` | Two Schmitt inversions -> OPT-WAKE-ISO -> U pin | LOW = pressed; pull-select header on `WAKE_N_PIN` | `TP-U-WAKE-N`, `TP-U-WAKE-PIN` | 0 ohm link for replay (R5.9) |
| `DIMMER_RAW_PWM`, `DIMMER_TIMING`, `RV1_WIPER` | MIC1555 network | Native / analog | `TP-U-DIM-RAW`, `TP-U-DIM-T`, `TP-U-RV1` | 1-99% (Entry 17 item 5) |
| `DIMMER_PWM_N`, `DIMMER_PWM_N_PIN` | Conditioner -> OPT-DIM-ISO -> U clock-capable pin (J2 CLK0/CLK1, R6.1) | LOW-time = brightness; pull-select header on `DIMMER_PWM_N_PIN` (defined level when the link is out) | `TP-U-DIM-N`, `TP-U-DIM-PIN` | Replaces OPT-DIM-STIM (R5.9) |
| `ENC_ACTIVE_N` | H pin -> U pin, straight trace | LOW = activity; firmware form (a) | `TP-HU-ENC-ACTIVE-N` + GND | 1x3 bias header beside the TP (R5.10) |
| `ID{0,1,2}_U`, `ID{0,1,2}_U_PIN` | 1x3 strap header -> 1 kohm -> module ID0-ID2 on J1 | Static 3V3 or GND, always strapped | `TP-U-ID-n`, `TP-U-ID-n-PIN` | R5.8 |
| `DEV_OE_U`, `DEV_CLRN_U` | 1x3 DEV strap (3V3 / centre / GND) -> 330 ohm -> module `DEV_OE` / `DEV_CLRn` contact on J1 | Dedicated at the PoC baseline (E19 M-13). Default: `DEV_OE` 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (module 10 kohm pull-up, running). Module pulls: `DEV_OE` 10 kohm down, `DEV_CLRn` 10 kohm up (module R5 Section 20, CR-8, CR-9) | `TP-U-DEVOE`, `TP-U-DEVCLRN` | R5.8 |
| `CLK_OPT_U` | Carrier oscillator footprint -> clock contact (J2 CLK0/CLK1, R6.1) | Default not fitted; pull-select header within 10 mm of the contact, no shunt when an oscillator is fitted | `TP-U-CLK` | Next to the clock contact (E19 M-12) |
| `DBG_U{0..7}` | U spare user I/O -> debug pads | Firmware-defined (trigger, replay, status); pull-select header each | `TP-U-DBG-n` + GND | E19 Item 8, M-3. DBG_U spare contacts must avoid module J1-45/J1-47 (reserved for the USM I2C pair below) |
| `USM_I2C_SCL`, `USM_I2C_SDA` | U spare user I/O on the module's SCL-/SDA-capable contacts (J1-45, FPGA pin 111; J1-47, FPGA pin 110) -> fixed 10 kohm pull-ups to `3V3_ENIG` -> 2x6 IDC box header near the USM site + boundary probes | I2C, 3.3 V; **the FPGA/PoC board is always the SLAVE; the owner's Raspberry Pi Test Controller is the MASTER** (owner clarification 2026-12-21) | `TP-U-USM-SCL`, `TP-U-USM-SDA` + GND | Owner direction 2026-12-20/21: I2C test pins come from USM spare user I/O; IDC ribbon to the Pi GPIO header with power + GND feed (pin plan and budget in the IDC provision below); excluded from bias headers (fixed pull-ups). Header GND pins connect **directly to the board GND pours by local vias - no dedicated trace**; the module's ground reaches the carrier through the J1 GND contacts as part of normal seating and carries no dedicated trace to this header (owner clarification 2026-12-21) |

**I2C role documentation (owner clarification, 2026-12-21):** on this PoC board and on the
encoder-module FPGA, the I2C role is **always SLAVE**; the **MASTER is the owner's Raspberry Pi
Test Controller Device** (his custom firmware plus Linux device drivers). The actual control
mechanism - what the Pi commands and how the EnigmaNG components respond - is part of a **future
owner discussion** and is not active design now; this PoC board exists to test the feasibility of
that idea (which the owner estimates is roughly 90% software). The provisions here therefore fix
only the physical pins, pull-ups, header and probes, and the slave-side role.

**I2C header provision - IDC ribbon to the Pi (owner direction, 2026-12-21):** the 1x4 header is
replaced by a **2x6 (12-pin) 2.54 mm shrouded IDC box header**, through-hole, polarising key, with
a 12-way 2.54 mm IDC ribbon to an IDC-to-female-header adapter on the Pi GPIO header (Pi side:
SDA = GPIO2, SCL = GPIO3, plus GND and the 5 V pins). Pin plan (pin 1 marked, signal/GND
interleaved for return-path quality):

| IDC pin | Signal | Note |
| :-- | :-- | :-- |
| 1 | `USM_I2C_SDA` | Module J1-47, FPGA pin 110 |
| 2 | GND | Direct to the GND pours, local via - no dedicated trace |
| 3 | `USM_I2C_SCL` | Module J1-45, FPGA pin 111 |
| 4 | GND | Direct to the GND pours |
| 5 | `PI_5V_FEED` | From the `5V_MAIN` Pi branch through a 0-ohm option position (see budget below) |
| 6 | GND | Direct to the GND pours |
| 7 | GND | Direct to the GND pours |
| 8 | `PI_5V_FEED` | Second feed pin, current sharing |
| 9 | GND | Direct to the GND pours |
| 10 | GND | Direct to the GND pours |
| 11 | NC | Spare |
| 12 | NC | Spare |

- **Ground commoning (the core benefit):** the ribbon GND pins common the PoC board and Pi
  grounds, removing ground-potential differences between separately powered domains - this holds
  whether or not the 5 V feed is populated.
- **Power-feed budget [C]:** the Pi draw is model-dependent (Zero-class ~0.15-0.35 A; Pi 4-class
  with peripherals ~0.7-1.2 A or more). The PoC board's own worst case is ~1.15 A on `5V_MAIN`
  (R5.6.4); with a Pi 4-class feed the combined input could reach ~2.3 A and brush the 2.0 A
  bench limit. Provision: the `PI_5V_FEED` 0-ohm positions are **DNP by default**; populate only
  after measuring the actual Pi draw at the bench, and give the Pi branch its own shunt-able
  measurement point. Feeding 5 V into the Pi GPIO 5 V pins is model-dependent (back-feed behaviour
  into the Pi's own regulator varies by model) - the owner confirms against his specific Pi;
  powering the Pi from its own USB-C while keeping the ribbon GNDs commoned is the always-safe
  alternative.
- The fixed 10 kohm carrier pull-ups on both I2C lines are unchanged; 3.3 V levels on both sides.

### 2.4 Input-side nets

Regions (3 x 4 = 12 sites each): R-A = K1 external-mux reference with K2 integrated select as
its alternative; R-B = K3 scanned matrix or K5 external driver; R-C = K4 addressable pixel (C7).

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `KEY_A_{01..08}_N`, `KEY_A_SHIFT{1,2}_N` | R-A switches -> H pins (10) | LOW = pressed; internal pull-up; pull-select header each | `TP-I-KEY-A-nn`, `TP-I-KEY-A-SHIFTn` | Raw node also drives the K1 per-key mux select |
| `KEY_B_{01..10}_N`, `KEY_B_SHIFT{1,2}_N` | Per-key RAW/CONDITIONED selector -> same H inputs (12) | LOW = pressed; existing pull header on selected input | `TP-I-KEY-B-nn`, `TP-I-KEY-B-SHIFTn` | R-B debounce set, R5.12; no Space/Enter |
| `KEY_C_{01..10}_N`, `KEY_C_SHIFT{1,2}_N` | R-C switches -> H pins (12) | As above | `TP-I-KEY-C-nn`, `TP-I-KEY-C-SHIFTn` | No Space/Enter in R-C |
| `SHIFT_SEL_N` | H -> R-A K1 pair-mux select and Shift-indicator mux select | LOW = shifted pair (C3/C4); bias header | `TP-I-SHIFT-SEL-N` | Firmware combines the Shift pins (one logical Shift) |
| `NORMAL_{R,G,B}_N`, `PRESSED_{R,G,B}_N`, `SHIFTIND_{R,G,B}_N` | R-A pair muxes -> per-key muxes / Shift indicators | LOW = on | `TP-I-<bus>-<x>` | Input-local only; never cross into O |
| `K1_LED_<site>_{R,G,B}` | Per-key mux -> limiting -> per-key LED | LED drive | `TP-I-LED-<site>-x` | OPT-IN-DRIVE |
| `THEME_C*_*_N` copies at H Input side (12) | U -> H via I | As 2.3 | Covered by `TP-UI-*` | K2 only; inter-module (R2.6) |
| `IN_DRV_{01..15}` | H -> Input drive group (3 rows + 4 x 3 colour columns) | Firmware; bias header each | `TP-I-DRV-nn` | K3 scan; K2 uses 9 of them; never both at once |
| `IN_PIX_DIN` | H -> R-C first pixel | Native protocol | `TP-I-PIX-DIN`, `TP-I-PIX-DOUT-nn` | K4 chain; bias header |
| `IN_SCL`, `IN_SDA` | H <-> K5 driver | I2C, 10 kohm pull-ups | `TP-I-SCL`, `TP-I-SDA` | Input bus only (POC-LOCAL) |
| `I_INHIBIT_N`, `I_READY_N` | H -> Input drive stage enable | LOW = inhibit / ready; bias header | `TP-I-INHIBIT-N`, `TP-I-READY-N` | Start-up experiments |
| `IN_DISP_{0..5}_N` | H -> Input bar display cathodes | LOW = segment lit = bit 1; pull-select header each | `TP-I-DISP-n` | Key code from firmware (R5.3) |
| `IN_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-I -> segment resistors | Supply | `TP-I-DISP-VA` | Remove the shunt for power ranking |
| `LEDM_<site>_*` | Per-key LED site pins (mount type by column) | Generic 4-pin | `TP-I-LEDM-<site>-n` on the first site of each column | R5.4 |

The existing key net names above are the selected FPGA-side nodes, not additional inputs.
For each of the 12 R-B keys (01..10, SHIFT1, SHIFT2), add internal `MXB_<key>_RAW_N`,
`MXB_<key>_RC` and `MXB_<key>_COND_N` nodes. Their probes are `TP-I-DB-<key>-RAW`,
`-RC` and `-COND`; the existing key probe observes SELECTED. These internal nodes do not
reach extra module contacts. Each key's parallel contact group is upstream at RAW (R5.12).

### 2.5 Output-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `OUT_CODE_{0..5}_N` | 6x3 code header centre pin -> 1 kohm -> H pin; also Output display cathode | LOW = bit 1 (GND shunt); HIGH = bit 0 (3V3 shunt or no shunt) | `TP-O-CODE-n` | R5.2 |
| `OUT_CODE_{0..5}_N_PIN` | 1 kohm -> H pin | As above | `TP-O-CODE-n-PIN` | Series resistor protects the pin |
| `OUT_SCL`, `OUT_SDA` | H <-> lens expander | I2C, 10 kohm pull-ups to `3V3_ENIG` | `TP-O-SCL`, `TP-O-SDA` | Output bus only |
| `LENS_SEL_{01..16}_N` | Expander GPIO -> level shifter source | LOW = lens on; 10 kohm pull-up to 3V3 (POR = inputs = dark) | `TP-O-SEL-nn` | R5.1 |
| `LENS_GATE_{01..16}` | Level shifter drain -> P-FET gate | 5 V domain; 10 kohm pull-up to `5V_MAIN` | none (internal) | Probe on SEL and anode instead |
| `LENS_A_{01..16}` | P-FET drain -> lens common anode | 5 V when on | `TP-O-A-nn` | One anode per lens |
| `OUT_PRESSED_N`, `OUT_SHIFT_N` | H -> theme mux selects | HIGH/HIGH = C1; PRESSED LOW = C2; SHIFT LOW = C3; both LOW = C4; pull-select header each | `TP-O-PRESSED-N`, `TP-O-SHIFT-N` | Theme chosen by firmware |
| `OUT_{R,G,B}_N` | Theme mux outputs -> inverters | LOW = colour on (PWM) | `TP-O-RGB-x` | 74HC157 enable tied LOW |
| `OUT_GATE_{R,G,B}` | Inverters -> low-side gates | HIGH = colour on | `TP-O-GATE-x` | 3 gates of 2 inverter parts |
| `OUT_K_{R,G,B}` | Shared cathode line -> limiting resistor -> low-side FET | LED current path | `TP-O-K-x`, `TP-O-KR-x` (resistor low end) | Current = V / R |
| `OUT_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-O -> segment resistors | Supply | `TP-O-DISP-VA` | Display cathodes are the `OUT_CODE` nodes |
| `ID{0,1,2}_H`, `DEV_OE_H`, `DEV_CLRN_H`, `CLK_OPT_H`, `DBG_H{0,1}` | As the USM rows in 2.3 | As 2.3 | `TP-H-*` | Support pins of the HID module; `DBG_H0`/`DBG_H1` are the 2 HID spares at the PoC baseline (R6.3) |

### 2.6 Inter-module nets (HID module to USM module)

| Net | Direction | Count | Boundary probe | Bias / break |
| :--- | :--- | :--- | :--- | :--- |
| `ENC_ACTIVE_N` | H -> U | 1 | `TP-HU-ENC-ACTIVE-N` + GND | Straight trace, no break (E19 Item 12); 1x3 bias header beside the TP |
| `THEME_C{1..4}_{R,G,B}_N` copies to the H Input side | U -> H via I | 12 | `TP-UI-Cn-x-N` | U-end bias headers; used by K2 only, inputs at H |
| `JTAG_USM_TDO_HID_TDI` | U -> H | 1 | `TP-UH-TDO-TDI` | OPT-JTAG-U/H bypass |

Total: 13 user-I/O inter-module nets plus 1 JTAG hop (same as r4). The 12 O-side theme copies feed
O-local muxes, not the HID module. **Dependency:** the HID per-connector fit is in module R5 Section 21 (R6.3). Exact contact numbers per net are assigned at capture from the module
R5 connector maps; this plan gives counts, directions and sides.

## 3. Jumper and option matrix

Default = initial test setup [P]. All topology, rail, start-up and strap changes: board off, USB
disconnected, stored energy discharged. Never fit a shunt that shorts two driven outputs. RV1 is
the only live control.

| Option ID | Section | Function | Initial setup | Alternatives | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| OPT-IN-TECH | I | Drive family per region | R-A K1, R-B K3, R-C K4 | R-A K2; R-B K5; K6 optical coupon | All regions live at once; each key has its own pin |
| OPT-IN-MUX | I | Source of R-A colour triplets | External pair muxes (K1) | HID-generated (K2) on `IN_DRV` | Patch-selected; never both driving |
| OPT-IN-DRIVE | I | Per-key LED drive | Resistor-limited discrete path | Constant-current path | Cold change |
| OPT-LEDMOUNT | I | Per-key LED mounting | Column 1 reverse mount; column 2 top mount if exact package clears measured recess; column 3 second reverse-mount comparison | Other THT mounting only after a real mechanical solution is demonstrated | No separate LED lead holes; R5.4 |
| OPT-MX-DB-<key> | I/R-B | RAW or CONDITIONED into one existing input | RAW, sense parked HIGH, extra raw pull disconnected | CONDITIONED, sense RAW, independent raw pull enabled | 12 keys; three coordinated selectors per key; R5.12 |
| OPT-LENS-FIT | O | Lens sites fitted | 16 sites, at least 12 fitted | Any subset; lens part chosen after test | R5.1 |
| OPT-CODE-n (6) | O | 6-bit Output code | One shunt per row; all rows 3V3 (code 0) | Any 6-bit code | Rows of a 6x3 header (R5.2); cold change; observe the global safe-change rule |
| OPT-DISPLAY-I, OPT-DISPLAY-O | I, O | Display anode supply | Fitted | Removed for power ranking | 1x2 jumper each |
| OPT-START-<I/O>-<family> | I/O | Start-up mode | Dark-compatible | Lit-compatible; passive dim start | By bias header shunt (R4.3) |
| OPT-BIAS-<net> (91) | U/H | Per-net pull select on every brought-out module user I/O net (E20 Item 37) | No shunt (module weak pull-up only, exactly Entry 9) | 1-2 = 10 kohm pull-up; 2-3 = 1 kohm pull-down | Set and exclusions in R4.3 |
| OPT-ID-<U/H>-n (6) | U/H | Module ID straps | Shunt fitted per the firmware test table | 3V3 or GND per pin | Always one shunt per header (R5.8) |
| OPT-DEV-<U/H>-<OE/CLRN> (4) | U/H | `DEV_OE`/`DEV_CLRn` strap, 330 ohm series | `DEV_OE` 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (running). Both dedicated at the PoC baseline (E19 M-13) | `DEV_OE` no shunt or 2-3: all I/O tri-stated (the production "CM5 not yet powered" state); `DEV_CLRn` 2-3: registers held clear (reset); with an image that leaves both as user I/O, no shunt on either | R5.8 |
| OPT-DIM-RANGE | U | RV1 span | Full 1-99% | Narrow by replacing large-pad passives (about 15-70%) | After test (G4) |
| OPT-DIM-TUNE | U | Timer passives | Nominal network | Seven large pads: 2 endpoint R, 2 charge/discharge R, 2 steering diodes, 1 timing C | Cold |
| OPT-DIM-ISO | U | Timer-to-USM link | 0 ohm fitted | Removed: probe replays a recorded PWM into `DIMMER_PWM_N_PIN` | Replaces OPT-DIM-STIM (R5.9) |
| OPT-WAKE-DEB | U | Wake debounce | RC plus two Schmitt inversions | No RC; dedicated debouncer patch | Cold |
| OPT-WAKE-ISO | U | Wake conditioner-to-USM link | 0 ohm fitted | Removed: probe replays a wake pulse | R5.9 |
| OPT-TIMEOUT | U | Illumination timeout | USM firmware | Any firmware image | No hardware (Entry 15, E19 Item 14) |
| OPT-REG | P | Local 3V3 source | LDO `TPS75733KTTRG3` | Buck; external bench 3V3 (mutually exclusive) | Never parallel sources |
| OPT-LEDRAIL-<I/O> | I/O | Own LED supply | Existing 5V / 3V3 branch | Local LED regulator | Never parallel rails |
| OPT-PROTECT | P | Banana input protection | **REJECTED (owner, 2026-12-21): no protection components on this board - do NOT add; not a missing or deferred item** | None - the option is closed | Protection = 2.0 A bench-supply limit + colour-coded leads + mandatory PST-01 polarity check + 3-board quantity; residual reverse-polarity risk accepted (R5.6.4) |
| OPT-STORE | P | Five-capacitor 5 V entry star | Four 10 uF ceramics plus centre 10 uF KO-CAP | Omission/comparison only with an engineered safe test fit; local regulator bypass retained | R5.6; no extra storage branch |
| OPT-SHUNT-<branch> | P/I/O | Current measurement | Kelvin shunt or calibrated link | Ammeter insertion | No ground cut |
| OPT-JTAG-U, OPT-JTAG-H | J | TAP participation | Both included | Bypass one TAP | Cold |
| OPT-JTAG-SOURCE | J | Programming source | **A: on-board FT232H via the Micro-B port, break-off tab intact (owner-preferred default)** | **B: external USB-Blaster into the in-line header (R5.7.1, frozen pin map) after breaking the tab off** | Physical exclusivity per board (R5.7.1 break-off-tab provision, chosen 2026-12-21); mux and 0-ohm-link schemes are documented rejected alternatives |
| OPT-JTAG-DAMP | J | TCK/TMS star termination | TCK: 0 ohm `ERJ-2GE0R00X` in the 2 TCK branch positions and the module TCK 68 ohm + 100 pF fitted on both modules (module R5 Section 13.2); TMS: 33 ohm `ERJ-2RKF33R0X` in the 2 TMS branch positions | TCK branches 33 ohm with the module RC removed on both modules; TMS unchanged. Never 33 ohm + RC on TCK; never 0 ohm on TMS | Cold; R5.11. TDO series is on the module (module R5 Section 13.1), not a carrier option |

The raw/conditioned selection is a cold change, as are all bias, code, ID, rail and topology shunts.
Only RV1 remains a live control. No external stimulus/generator header is added.

## 4. Test points and instrumentation

### 4.1 Probe scheme (Entry 9 POC-TESTDOC, E19 Item 8)

All stimuli come from firmware in the two MAX10 devices; there is no stimulus header. Test points
let a logic analyser or digital probe read any signal and, where the rules below allow, replay it.

- **Every carrier net that lands on a module contact gets a test point** (116 module user-I/O
  pins, 90 H and 26 U, on 103 distinct nets because `ENC_ACTIVE_N` and the 12 theme copies join
  both modules; counts include the 2026-12-20 USM I2C pair), plus the 10 debug pads (8 U, 2 H):
  126 pins on 113 distinct nets in total [C].
  Add every boundary crossing in R2 and a GND pad within each group of 8 signal pads.
- **Replay rule:** a probe may drive a net only when its normal source cannot fight it.
  - FPGA-driven nets: firmware sets the source pin to input; no hardware needed.
  - Switch nodes (keys, wake raw): the switch is open unless pressed; drive only with the key
    released.
  - Non-FPGA push-pull sources feeding a module input (dimmer conditioner, wake conditioner): a
    fitted 0 ohm link (OPT-DIM-ISO, OPT-WAKE-ISO) with a test point on each side; remove the link
    to replay.
  - R-B conditioned output: disconnect the output selector before any external drive; the RC node is read-only.
  - Mux, inverter and FET outputs feeding LEDs are read-only probes; replay upstream instead.
- **Debug pads:** 8 spare USM user I/O (`DBG_U0..7`) and the 2 HID spares (`DBG_H0`, `DBG_H1`) go to a
  labelled pad row with GND, for firmware scope triggers, status or replay inputs (E19 M-3, Item 8).
  `DEV_OE` and `DEV_CLRn` are dedicated at the PoC baseline (E19 M-13) and have DEV straps instead
  (R5.8, R6.3). Each debug pad also has a pull-select header (R4.3).
- **Pad type:** through-hole loops (Cypher TP1-TP12 pattern) reachable from both faces, labelled
  on the silkscreen of both faces (Item 43 (a)). USB D+/D- and crystal nets get small low-stub
  pads, not loops; no pad on OSCI/OSCO.
- Keep GND continuous; probe pads never justify a ground split.

| Probe family | Locations |
| :--- | :--- |
| `TP-UI`, `TP-UO`, `TP-IU`, `TP-UH`, `TP-HU`, `TP-JU`, `TP-JH`, `TP-HJ` | Every interface member on each section crossing |
| `TP-PU/PI/PO/PJ/PH` | Every supply crossing, both shunt sides, adjacent GND |
| `TP-U-*` | Wake, dimmer, ID, DEV straps, clock option, debug pads |
| `TP-I-*` | R-B raw/RC/conditioned nodes plus selected-key probes (no GPIO); every key node, `SHIFT_SEL_N`, mux buses, drive group, pixel chain, I2C, display |
| `TP-O-*` | Code nodes (both sides of each 1 kohm), I2C, every lens select and anode, theme selects, mux outputs, gates, cathode lines |
| `TP-H-*` | ID, DEV straps, clock option, debug pads |
| `TP-J-*` | Micro-B USB, bridge supplies, reset, JTAG source, branch positions and return |
| `TP-P-*` | Raw, return, protected, star hub, regulator input/output and every Kelvin pair |

### 4.2 Current and energy accounting

| Metered branch | Purpose | Inclusion / exclusion |
| :--- | :--- | :--- |
| Raw banana / protected total | Whole-board input and protection loss | Entry-star charging included; no separate damping branch |
| 3V3 regulator in/out | Conversion loss, ripple, ramp | Regulator overhead included |
| USM module | Timer, theme generator, wake, timeout | Excludes bridge and HID |
| HID module | Shared logic | Reported separately, not split between I and O |
| Input selection/driver logic and Input LEDs | Per region and family | Compare at matched optical output |
| Output expander, muxes, level shifters and lens current | Output cost | One lens lit |
| JTAG bridge | Programming / idle | USB attached / detached recorded |
| Displays (OPT-DISPLAY-I/O) | Debug overhead | Removed for winner ranking |
| Bias headers | Hypothetical 91 driven-HIGH pins into 1 kohm: about 0.30 A. Each DEV strap against its 10 kohm module pull draws about 0.32 mA; about 10 mA applies only if an output actively opposes its 330 ohm strap [C] | Record actual fitted pulls; do not treat absolute-maximum pin current as a normal drive budget |
| R-B hardware debounce | Up to 12 x 0.33 mA = 3.96 mA raw-bias current with all keys pressed, plus logic/bypass/timing consumption | Record mode and actual current; compare against RAW without silently excluding conditioner overhead |
| Entry star | Normal startup peak/settling, ripple, droop/recovery | Scope `TP-P-RAW`, `TP-P-STORE` and the TPS757 VIN pin; R5.6 |

Shunt burden and power `P = I^2 x R` [C]; energy `integral(V x I dt)`; storage
`E = 0.5 x C x (V_start^2 - V_end^2)` [C], excluding ESR loss. Kelvin measurement; never lift GND.

### 4.3 Pull-select headers (OPT-BIAS-<net>) and strap headers (E20 Items 37, 42)

**What it is:** a 1x3 2.54 mm header next to one module user-I/O net, with the signal on the centre
pin (owner accepted, E19 #2). One 2-pin shunt can only join the centre to one outer pin, so pull-up
and pull-down can never both be fitted.

| Header pin | Connection | Shunt | Result |
| :--- | :--- | :--- | :--- |
| 1 | 10 kohm `ERJ-2RKF1002X` (Consolidated line 80) to `3V3_ENIG` | 1-2 | Pull-up |
| 2 (centre) | The module user-I/O net | none (or parked on one pin) | Module weak pull-up only (exactly Entry 9) |
| 3 | 1 kohm `ERJ-2RKF1001X` (line 84) to GND | 2-3 | Pull-down |

**Values [M]/[C]:** MAX10 weak pull-up 7/12/34 kohm (min/typ/max) during configuration; VIL max
0.8 V; VIH min 1.7 V. A pull-down must beat the strongest (7 kohm) pull-up: Rpd max =
0.8 x 7k / (3.3 - 0.8) = 2.24 kohm. 1 kohm gives 0.41 V. A pin driven HIGH into 1 kohm sources
3.3 mA, inside the 25 mA per-pin absolute maximum [M].

**Item 42 fact:** Entry 9 set "active-low, internal weak pull-up, no other components". That rule is
exactly what the PoC tests: with no shunt fitted, every pin behaves as Entry 9 says; a shunt adds
the external pull-up or pull-down being compared. There is nothing further to decide.

**Scope (E20 Item 37):** every module user-I/O net the carrier brings out on either module,
functional nets and debug pads alike, gets one header. Module pins left NC get none (they are not
routed). A net shared by both modules (`ENC_ACTIVE_N`, the 12 theme nets) gets one header, not two.

| Module | Net(s) | Headers |
| :--- | :--- | :--- |
| USM | `THEME_C{1..4}_{R,G,B}_N` (shared with HID) | 12 |
| USM | `SPACE_N`, `ENTER_N` | 2 |
| USM | `WAKE_RAW`, `WAKE_N_PIN` | 2 |
| USM | `DIMMER_PWM_N_PIN` | 1 |
| U/H | `ENC_ACTIVE_N` (shared; R5.10) | 1 |
| USM | `CLK_OPT_U` | 1 |
| USM | `DBG_U0..7` | 8 |
| HID | Key inputs `KEY_{A,B,C}_*_N` (R-A 10, R-B 12, R-C 12) | 34 |
| HID | `SHIFT_SEL_N` | 1 |
| HID | `IN_DRV_{01..15}` | 15 |
| HID | `IN_PIX_DIN` | 1 |
| HID | `I_INHIBIT_N`, `I_READY_N` | 2 |
| HID | `IN_DISP_{0..5}_N` | 6 |
| HID | `OUT_PRESSED_N`, `OUT_SHIFT_N` | 2 |
| HID | `CLK_OPT_H` | 1 |
| HID | `DBG_H0`, `DBG_H1` | 2 |
| **Standard total** | USM 27, HID 64 | **91** |
| U/H | `DEV_OE_{U,H}`, `DEV_CLRN_{U,H}` (DEV variant, below) | 4 |
| **Baseline bias/DEV headers** | | **95** |

Exclusions (18 of the 113 brought-out nets, including the 2026-12-20 USM I2C pair), with the reason:

| Net(s) | Count | Reason |
| :--- | :--- | :--- |
| `ID{0,1,2}_U`, `ID{0,1,2}_H` | 6 | Already 1x3 strap headers (direct 3V3 or GND through 1 kohm); a second header would duplicate the same job |
| `OUT_CODE_{0..5}_N` | 6 | Already the 6x3 strap block (R5.2), same reason |
| `IN_SCL`, `IN_SDA`, `OUT_SCL`, `OUT_SDA`, `USM_I2C_SCL`, `USM_I2C_SDA` | 6 | Need their fixed 10 kohm pull-ups; a 1 kohm pull-down would hold the bus LOW |
| JTAG TCK/TMS/TDI/TDO | (not user I/O) | Pulls are on the module (CR-7, module Round 5); the carrier adds none |
| nCONFIG, nSTATUS, CONF_DONE | (not exposed) | No configuration contacts (module Round 5); not routed (R2.2) |

Check: 113 module-connected nets - 18 exclusions = 95 baseline bias/DEV headers [C] (the USM I2C
pair is brought out but excluded, so the header count is unchanged).
R-B adds 24 selector 1x3 headers and 12 raw-bias-enable 1x2 headers (R5.12), not extra GPIO.
Thus 95 + 36 = 131 for these two groups only; unchanged ID/code/other option headers are additional.

**DEV variant (4 headers):** the module fits a 10 kohm pull-down on `DEV_OE` and a 10 kohm
pull-up on `DEV_CLRn` (module R5 Section 20, CR-8, CR-9). A standard 10 kohm
pull-up against that 10 kohm pull-down would give 1.65 V, an invalid level. So these 4 headers use
the strap layout: outer pins direct to `3V3_ENIG` and GND, and 330 ohm `ERJ-2RKF3300X` (line 140)
between the centre and the module contact. GND strap against the 10 kohm pull-up: 3.3 x 330 /
10330 = 0.105 V. 3V3 strap against the 10 kohm pull-down: 3.3 x 10000 / 10330 = 3.19 V. If
firmware drives the pin against the strap: 3.3 / 330 = 10 mA, below the 25 mA absolute maximum
[C]/[M]. Default (both pins dedicated at the PoC baseline, E19 M-13): `DEV_OE` 1-2 (3V3, outputs
enabled), because with the function enabled the module pull-down alone would tri-state every I/O;
`DEV_CLRn` no shunt (module pull-up, running).

Counts and area [C]:

| Item | Value |
| :--- | :--- |
| Headers | 95 (91 standard + 4 DEV) |
| Resistors | 91 x 10 kohm + 91 x 1 kohm + 4 x 330 ohm = 186 (0402) |
| Area, standard spacing | About 71 mm^2 per header with its two 0402 parts = 95 x 71 = about 6745 mm^2 (about 82 x 82 mm) |
| Area, compact | About 52 mm^2 per header = about 4.9k mm^2 |
| Worst-case load | About 0.30 A on `3V3_ENIG` with every standard header pulled down and every pin driven HIGH (R4.2) |
| Default fit | No shunt (the "none" position) on the 91 standard headers and the 2 `DEV_CLRn` straps; the 2 `DEV_OE` straps at 1-2 (R5.8) |

**Placement:** headers are tall (about 8.5 mm with a shunt fitted [G]), far above the 4.4 mm
under-module part height limit (module R5 Section 16, CR-13), so none sits under
a module or under a connector body. Place them
outside the module outline, at least 3 mm clear of it, in rows along the routed module edges and
in the same order as the test-point rows. `CLK_OPT_U/H` and `DIMMER_PWM_N_PIN` headers go within
10 mm of their contact to keep stubs short; no shunt on `CLK_OPT` when an oscillator is fitted.

**Strap headers (same 1x3 layout, different job):** for nets that must always be set to a
definite level, the outer pins are tied directly to `3V3_ENIG` and GND, and a 1 kohm
`ERJ-2RKF1001X` sits between the centre pin and the module pin.

| Strap | Count | Layout | Why the 1 kohm |
| :--- | :--- | :--- | :--- |
| OPT-CODE-n (6-bit Output code) | 6 rows in one 6x3 block: column 1 `3V3_ENIG` bussed, column 2 signals, column 3 GND bussed | R5.2 | Limits pin current to 3.3 mA if firmware drives the pin against the strap |
| OPT-ID-<U/H>-n | 3 per module, 6 total | R5.8 | Same; LOW level 0.41 V with the 7 kohm pull-up [C] |

Shunt rule: the Entry 9 raw baseline also requires R-B RAW mode, sense parked HIGH and extra raw pulls open
(R5.12). The selected-input pull cannot bias an isolated raw node in CONDITIONED mode.
ID/code strap headers always carry one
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
| A1: 16 (or 12) direct HID select pins, no expander | 12-16 + 2 theme selects | HID total rises to 98-102 of 90 (88 - 2 I2C + 12 or 16 selects): over budget (R6.3) |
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
  part must not be powered until its polarity and pin map are verified against its actual datasheet.
- **Segment current:** anode through `ERJ-2RKF3300X` 330 ohm from the display supply jumper:
  (3.3 - 2.0) / 330 = 3.9 mA at an assumed 2.0 V Vf [C/G]; value set at fit.
- **Input display:** cathodes on 6 HID pins `IN_DISP_{0..5}_N`, LOW = lit = bit 1, showing the
  6-bit code firmware generates from a key press. During configuration the weak pull-up keeps it
  dark. Firmware sets a drive strength of at least 8 mA [G].
- **Output display:** cathodes wired to the code header centre nodes `OUT_CODE_{0..5}_N`. A GND
  shunt lights the segment through the shunt; 3V3 or no shunt leaves it dark. 0 HID pins, and it
  shows the jumper value even with the HID unconfigured. Alternative: HID-driven (+6 pins, 94 of
  90: over budget).
- `150060VS75000` (line 138) is no longer the display part.

### 5.4 Per-key LED Mounting (Entries 25, 28)

The same south-facing optical experiment remains; measurements close OA-1 but do not approve an LED envelope.
Use separate sites for incompatible mounting styles, not overlapping unsupported pads/holes.

| Column in each existing 3 x 4 region | Current mounting proposal | Capture constraint |
| :--- | :--- | :--- |
| 1 (4 sites) | Reverse-mount SMD on L1 through a PCB aperture | Exact LED land pattern, aperture, optical alignment and socket clearance from its own drawing |
| 2 (4 sites) | Top-mount SMD on user face L4 inside the recess, hand fitted | Select an actual package, allow clearance/tolerance and check full travel; 4.2 mm recess depth is not a permissible LED-height specification |
| 3 (4 sites) | Second reverse-mount comparison | Entry 25 confirms no separate LED lead holes, so r7's THT-through-switch assumption is not the current default |

This does not say all THT arrangements are impossible: a different body/lead route could be demonstrated later.
It is not a reason to drill unverified LED lead holes now. The old 1.6 x 1.7 x 0.6 mm drawing envelope is not
silently replaced by the entire measured opening. Plain RGB families need common-anode/R/G/B connections;
K4 needs VDD/DIN/GND/DOUT and a compatible pixel package. A single generic pad map cannot stand for both.
If no top-mount addressable part fits, that K4 column remains package-unqualified rather than forcing the
1.78 mm reverse-mount example into an assumed top-mount fit. SRC-02/SRC-03 track these selections.

### 5.5 Key Site and Completed Switch Measurements

Kailh `PG151101S11` sockets remain on L1, switches inserted by hand from L4.
Coordinates below are viewed from the switch face, +X east and +Y south.

| Feature | Retained geometry / measurement | Evidence and limitation |
| :--- | :--- | :--- |
| Centre post hole | NPTH 4.0 mm at (0, 0) | Standard `SW_Cherry_MX_1.00u_PCB`; owner printed-pattern fit reported good |
| Optional locating-peg holes | NPTH 1.7 mm at (-5.08, 0), (+5.08, 0) | Owner deliberately retains this 3/5-pin-compatible PCB pattern although samples have no pegs |
| Contact centres | (+2.54, -5.08), (-3.81, -2.54) mm | Standard MX pattern; retain hot-swap adaptation |
| Hot-swap contact clearances | NPTH 3.0 mm at the contact sites | Repo `SW_PG151101S11.kicad_mod`; not the standard solder-contact 1.5 mm holes and not the optional peg holes |
| Socket pads | 2.55 x 2.5 mm at socket (-6.725, -1.27), (+6.725, +1.27) | Socket origin at contact midpoint (-0.635, -3.81); verify mirrored L1 implementation |
| Ordinary nominal cap / spacing lower bound | 18.25 x 18.25 mm body; centred socket; at least 19.25 mm centres in both axes before tolerances | Entries 34-35; separate 1 mm edge gap, not final pitch or wide-cap stem spacing |
| LED opening | About 2.4 mm E-W x 2.0 mm N-S, centred E-W | Entry 25, approximate sample measurement |
| Centre post diameter | About 3.85 mm | Entry 25 |
| Near/far gaps south of post edge | About 2 / 4 mm | Window centre = 3.85/2 + (2+4)/2 = 4.925 mm south [C] |
| Direct LED-centre reading | About 4.95 mm south | Consistent with the approximate derived centre, not a tighter tolerance |
| Recess depth and motion | About 4.2 mm, unobstructed through full travel | Check actual LED and keycap stack, solder/PCB thickness and margins |
| Post projection / contacts | About 3.2 / 3.4 mm | Entry 25, approximate |
| Separate LED lead holes | None | Column-3 fallback applied in R5.4 |

#### 5.5.1 What Is Closed

OA-1 is complete. Do not request the individual-switch opening/body/contact measurements again.
The owner's samples are no-peg plate-mount switches, not evidence that the production
`MX2A-71NB` description should be changed. Preserve the owner-chosen optional peg holes.
Provide mechanical support appropriate to no-peg switches; hot-swap electrical contacts alone
are not proof of wide-key housing stability. Measurements above are not manufacturing tolerances.
The library source remains `src/Electronics/Library/SamacSys_Parts.pretty/SW_PG151101S11.kicad_mod`;
no owner KiCad directory is used or modified.

#### 5.5.2 Current Keycaps, Selected Enter Arrangement and Measured Shift Geometry

Space and Enter remain ONLY in R-A, each with its existing USM input and raw K1 illumination path.
Wire their normally-open contacts **in parallel** to that key's one active-low raw node and GND:
any closed contact means pressed; release occurs only after all contacts open.
There is no per-contact input reservation. Existing separately located Shift key sites retain their
allocated inputs and all represent the same firmware modifier; physical switches under each cap
likewise share that site's input. Firmware interpretation remains the owner's.

Use the **currently available keycaps** for this PoC and initial Enigma-NG. Stabilizer-based
variants are future expansion, not initial hardware, footprint or sourcing requirements (Entry 30).
Up to three active switches was an option, not a requirement to populate every socket.

Cap-relative coordinates below use the cap centre as (0, 0), +X right, +Y toward its front/south.
Measured sample geometry is not a manufacturing tolerance or evidence of completed assembly tests.

| Keycap | Body data | Socket geometry / current arrangement | Evidence / limit |
| :--- | :--- | :--- | :--- |
| Normal 1U | Nominal 18.25 x 18.25 mm | One socket centred both ways | Entries 34-35: 18.2 versus 18.25 mm attributed to tapered-side measurement inaccuracy, not intended rectangular geometry |
| Space | Measured width 117.9-118.0 mm; depth 18.32 mm | Middle centred; outer sockets about 100 mm apart, working positions about (-50, 0), (0, 0), (+50, 0) mm | Entry 30; approximate symmetric working geometry, not qualified tolerances or a compulsory three-switch fit |
| Wide rectangular Enter | Measured width 42.0 mm; depth 18.2 mm | Sockets (-11.9, 0), (0, 0), (+11.9, 0) mm; **two active outer MX switches**, centre unused | Entries 31/33; outer-to-outer 23.8 mm; selected arrangement, physical fit still unqualified |
| Left Shift | Measured width 23.0 mm; nominal depth 18.25 mm | ONE centred socket at (0, 0); one switch, existing single logical input | Entry 36; original source 1.25U / 22.8125 mm is only a rough estimate; physical fit unqualified |
| Right Shift | Measured width 32.5 mm; nominal depth 18.25 mm | ONE centred socket at (0, 0); one switch, existing single logical input | Entry 36; original source 2U / 36.5 mm is only a rough estimate; physical fit unqualified |

Common height is **10.65 mm**, reference only and irrelevant to this 2-D work (Entry 31).
Use 18.25 mm nominal depth for 1U-deep keys; retain the measured Space/Enter depths above as
specific sample data. Do not request Shift depth, per-key height or completed OA-1 measurements again.
Explicit multi-unit KLE depths remain multi-unit, not flattened to the common 1U depth.

**Enter selection versus qualification:** Entry 31 records the bounded MX1A reference-envelope
check: 15.6 mm overall width against 11.9 mm adjacent centres gives 3.7 mm nominal overlap.
That reference is not an exact on-hand MX2A tolerance. It rules out planning three full-size
switches at those collinear centres; Entry 33 selects the two outer switches, not a one-centre
alternative. Their reference housing gap is 23.8 - 15.6 = 8.2 mm and span is 39.4 mm.
Being inside the 42.0 mm external cap width does not establish underside/rib/socket clearance.
Both normally-open contacts join existing `ENTER_N`: either closing asserts it; both must open
to release. No centre switch, stabilizers, additional GPIO or firmware interface is added.

Engineering must dry-fit the actual Enter cap on two actual switches held square/level at
23.8 mm centres, confirm seating without forcing, and check full travel/return under centre,
end and corner presses. Check the unused middle socket, underside, LED and support clearances.
Combined spring force, binding and rocking remain test matters, not new owner design questions.
Apply equivalent support/travel checks to the candidate Space arrangement at its measured offsets;
no-peg switches require mechanical support independent of their electrical hot-swap contacts.

**PH-1 answered (Entry 36):** left/right Shift widths are 23.0/32.5 mm, each with one centred
switch socket. Use one centred switch and retain the existing single logical input per Shift;
no extra hardware, stabilizer or GPIO. Common nominal depth stays 18.25 mm, not a new measurement.
The original KLE 1.25U/2U values remain identifiable source estimates, not actual cap widths.
Qualify support, rocking, full travel/return and LED clearance physically; this engineering gate
is separate from the completed owner input. Do not request Shift width/socket/depth/height again.
The original KLE JSON/PNG and separate measured-width preview are distinguished in R8.2.2.

#### 5.5.3 Physical Inter-Key Clearance, Separate from Units

Entry 32 requires **at least 1 mm physical edge-to-edge between neighbouring keycaps**.
Entry 35 sets the body-size/initial-coordinate scale to 18.25 mm per KLE unit; that scale includes
no clearance. Adjacent aligned nominal 1U caps therefore require at least
18.25 + 1 = **19.25 mm centre spacing in both axes before tolerance allowance**.
This is a geometric lower bound, not a selected final pitch or qualified tolerance.

For aligned caps whose projections overlap on the other axis, check
`gap_x = abs(cx2 - cx1) - (width1 + width2)/2` (and the analogous depth/Y expression).
Use actual wide-cap envelopes where supplied, include socket-to-cap offsets, and require the
worst-case gap to remain >=1 mm after measurement, body-size, placement/alignment and motion
allowances. Check staggered/diagonal neighbours against their actual outlines too; nominal
centre-pitch arithmetic alone is insufficient. Engineering derives/checks these positions
without changing the owner's KLE source. Do not add the gap to within-cap stem spacings.

### 5.6 Equal-Value Entry Star and Proportionate Power Checks

#### 5.6.1 Current Circuit

At the protected **5 V entry hub**, use five nominal **10 uF** star positions:
four existing `CL31B106KBK6PJE` ceramics (X7R, 50 V, 1206; Consolidated BOM line 109)
and **one central 10 uF KEMET KO-CAP polymer tantalum**. Entry 40's
`T521B106M016ATE100` is the **owner-confirmed SRC-01 selection (2026-12-20; CL9 Section 3)**.
The Entry 39 `T520B106M016ATE100` candidate and codes remain in README history with its NRND finding;
this recommendation is not an already-approved part substitution.
Total nominal capacitance is 50 uF; effective ceramic capacitance depends on bias/temperature.
Only the centre is tantalum. No ceramic-only star plus external tantalum branch, no separate
series-damping resistor, and no additional generic per-rail star are required by this entry experiment.
The 3V3 regulator output network and the modules' local bypass remain separate necessities.

Keep the centre's polarity marked and access for intentional hand changes. Preserve short common-hub
connections, nearby GND and entry/store measurement access. No wet electrolytic is proposed.
The four existing ceramic MPNs are not changed by the size policy; new unchosen parts should be
the smallest that satisfy ratings, mounting and intentional manual access.

| Central KO-CAP sourcing property | Entry 40 T521 recommendation, pending confirmation |
| :--- | :--- |
| Technology / capacitance | Exact T521 KO-CAP conductive-polymer tantalum, 10 uF nominal +/-20%; PASS against fixed technology/value and proposed tolerance target |
| Voltage / derating | 16 V rating exceeds the proposed >=10 V floor. PDF p. 25 assigns category 5; p. 33 recommends 90% through 105 deg C (14.4 V), declining to 60% at 125 deg C (9.6 V). 5.5/16 = 34.375%, below both endpoints: PASS |
| ESR / ripple / leakage | PDF p. 25: 100 milliohm max at 25 deg C/100 kHz; 1.410 A RMS at 45 deg C/100 kHz; DCL 16 uA max at 25 deg C/5 minutes; DF 8% max at 25 deg C/120 Hz. P. 34's dedicated 125 deg C T521 multipliers are 1.00 through 85 deg C, 0.70 above 85 through 105, 0.25 above 105 through 125: 1.410/0.987/0.3525 A RMS at 100 kHz |
| Surge / reverse | PDF p. 36: 20.8 V surge through 105 deg C and 13.9 V category surge at 125 deg C, not normal or periodic operation. Transient reverse limits: 2.4/1.6/0.8/0.48/0.16 V at 25/55/85/105/125 deg C. No continuous reverse operation |
| Package / height | B case, PDF p. 9: 3.5 +/-0.2 x 2.8 +/-0.2 x 1.9 +/-0.1 mm, max component height 2.0 mm. P. 37 nominal reflow lands: two 1.80 x 2.23 mm pads, 1.12 mm gap, courtyard 5.22 x 3.50 mm. Preserve manual access; not forced 7343 |
| Polarity / assembly | Positive/anode bar, PDF p. 44. Matte-tin termination, standard 7-inch reel, p. 3. MSL 3, 168 h at <=30 deg C/60% RH; Pb-free peak 260 deg C with full profile and max three reflow passes, p. 39 |
| Lifecycle / source status | Exact T521 p. 25 row has black text `(0.0, 0.0, 0.0)`, not the blue NRND marking on T520. Datasheet selection checks PASS; owner confirmed the selection 2026-12-20 (CL9 Section 3); non-datasheet ripple/startup/thermal/effective-C/layout items deferred to the PoC bench (bench test plan); source codes received in Entry 40 |

Primary local evidence is the [T521 gap fill and comparison](KEM_T2076_T52X-530_Datasheet.md#entry-40-t521-qualification-and-comparison),
checked against [the supplied PDF](KEM_T2076_T52X-530_Datasheet.pdf), especially pp. 25 and 33.
**Selection confirmed by the owner 2026-12-20: `T521B106M016ATE100` is the SRC-01 centre
capacitor, in place of the T520 candidate.**
It retains the 10 uF/16 V value, 100 milliohm ESR and 16 uA leakage limits, improves the 45 deg C/
100 kHz ripple rating from 1.10 to 1.410 A RMS, and extends the operating range from
-55/+105 to -55/+125 deg C with category-5 derating. Both list 2,000-hour qualification endurance
and MSL 3; that endurance is not a useful-life guarantee.
The shared B-case body/land drawing confirms nominal footprint compatibility, not the downloaded CAD.
The Markdown preserves exact MPN decoding, curve/colour evidence, conditions and assembly limits.
Actual ripple spectrum/current division, dissipation/temperature, startup peak/settling and load-step
response remain engineering/bench work; no arbitrary ESR/current cutoff or result is invented.
The TPS757's 5.5 V recommended input ceiling remains binding despite the capacitor's higher rating.
Supplier confirmations are in README SRC-01; this is not a new production BOM entry.
Any optional star omission/comparison is a separately recorded safe test fit with the local regulator
bypass retained, not an instruction to run a regulator without required capacitance.

#### 5.6.2 Why Hot-Plug Was Discussed, and What Is Actually Required

The earlier engineering analysis assumed abrupt live connection into lead inductance and a low-ESR
capacitor bank. Lead energy can ring with that capacitance; that explains the mechanism, not a measured
problem on a board that does not yet exist. Historical Round 5 introduced the concern and Rounds 6/7 expanded a damping
experiment. The owner did not request a hot-swap feature. Historical ideal-step peak estimates are
not hardware evidence and do not qualify this corrected star.

- **Connected-first startup:** leads/modules installed with power off, then ramp/enable the lab supply.
  This is the intended scope. Supply output capacitance and startup waveform still matter.
- **Live lead connection:** connecting already-powered leads can abruptly transfer stored output energy,
  even with a current limit. It is not a required test campaign here.
- **Module insertion/removal:** distinct from supply startup; do it unpowered, with USB disconnected
  and stored charge discharged. No contact sequencing or powered-insertion feature is claimed.

There is no dedicated hot-plug campaign and no additional damping architecture in R9.
Short practical supply leads and a deliberate connected-first setup are proportional precautions,
not guarantees of zero transient. Output-enable and current limit alone are not voltage clamps.

#### 5.6.3 Minimum Lab Stability Work and a Separate LDO Constraint

Before normal tests, check polarity/fit and characterize the intended supply setting with a suitable
load. At the assembled board, observe the star hub **and actual TPS757 input pin** during ordinary
connected-first startup, steady operation and representative LED/logic load changes.
Record peak/minimum, settling, ripple, load, lead length, supply settings and scope bandwidth/grounding.
Also observe 3V3 at regulator and module contacts; module R5 CR-1 gives 3.135-3.465 V and its ramp requirement.
There is no fabricated result, arbitrary startup-pass claim or required live-plug endurance count.

TPS757 recommended VIN maximum is **5.5 V**, versus **6 V absolute maximum**
(`design/Datasheets/tps757-datasheet.md`, lines 563-599). Stay within recommended operation,
including measured startup peaks and uncertainty; 6 V is not a normal target.
If the intended setup exceeds that, first address supply setting/lead/setup and the actual measured
mechanism, rather than automatically adding another network.

**Output-network qualification (SRC-13/SRC-14, closed at discussion level 2026-12-20):**
the TPS757 application section (same source, lines 1917-1938) requires an output capacitor of at
least 47 uF with ESR at least 200 milliohm at the 47 uF reference; Figure 29 states most
capacitor/ESR combinations with C x ESR >= 9.4e-6 are stable provided C >= 47 uF, and Figures 19/20
show the boundary moving with load current. ESR here is the TOTAL series resistance including any
external series resistor and PWB trace resistance. The 5 V input KO-CAP does not satisfy this
3V3 output constraint and is not reused for it.

- **Capacitance accounting on `3V3_ENIG` (nominal):** module bulk 2 x 5 x 10 uF
  (`CL31B106KBK6PJE`, module R5 Section 10.3) = 100 uF; module pin bypass 2 x 22 x 100 nF =
  4.4 uF; the 2 x 10 uF VCCA reservoirs sit behind the module ferrite and are excluded from the
  regulator-node count (margin only). Carrier SRC-14 additions come on top.
- **Bias/temperature reality:** the local `CL31B106KBK6PJ` datasheet carries NO DC-bias curve [U],
  so effective C at 3.3 V is an assumption, not local data. Conservative planning assumption:
  X7R 50 V/1206 at 3.3 V retains >= 75% [G], giving >= ~75 uF effective from module bulk alone.
  Confirm by bias measurement at bring-up (bench test plan PST-06 method). No wet electrolytic.
- **The low-ESR finding:** each 1206 MLCC is a few milliohm at 100 kHz [G, general knowledge; the
  local datasheet specifies no ESR], so the parallel bank total is milliohm-scale - far below the
  Figure 29 boundary of 9.4e-6 / ~78e-6 = ~0.12 ohm. Read literally, an all-MLCC rail sits in the
  Figure 29 region of instability. A nominal "47 uF" ceramic alone is therefore NOT compliant.
- **Issued target (SRC-13), dedicated bulk branch at the TPS757 output pin:** one polymer-tantalum
  (KO-CAP-class) capacitor, >= 47 uF effective at 3.3 V (polymer shows negligible bias/temperature
  drift per the T52X benefits list), >= 6.3 V rating, plus a 0.22 ohm >= 0.1 W series resistor
  (target value; MPN/package are the owner's choice, 0805 class). Branch ESR then >= ~0.27 ohm
  (0.22 + <= ~50 milliohm polymer) and the branch product >= 1.27e-5, above 9.4e-6 with margin;
  the product improves further with the rail's total C. Values are targets, not new RefDes.
- **Isolation fallback (documented, decide at capture):** if bench load-step observation shows
  3V3 ringing or slow settling, insert a ferrite (target >= 3 A, DCR <= 30 milliohm, so <= ~36 mV
  drop at 1.2 A - inside the CR-1 3.135-3.465 V window with margin) between the regulator output
  node and the distributed MLCC islands, so the control loop sees only the controlled-ESR bulk.
  Check the ferrite pole and IR drop against the module ramp requirement before fitting.
- **Bench gate:** the stability regions are typical characteristics, not guarantees. A 3V3
  load-step ringing/settling observation at the regulator output pin is mandatory before trusting
  the rail (extends the bench test plan PST-04/PST-09 pattern). SRC-13/SRC-14 record the targets;
  exact MPNs and the isolation decision are capture-time choices, and no extra input damping leg
  is prescribed.
- **SRC-14 targets:** TPS757 local input bypass 1 x 1 uF X7R >= 10 V (inside the recommended
  0.22-1 uF window; reuse a qualified existing MLCC family where suitable); 100 nF X7R >= 10 V
  0402 per carrier IC power pin; FT232H bypass per the Cypher reference circuit. Module bypass
  parts are unchanged and not new sourcing.

The input-protection candidates are REJECTED for this design (R5.6.4, owner decision 2026-12-21):
do not add an ideal-diode stage, PTC or TVS to the PoC board, and do not treat SRC-15 as an open
or deferred item. Power_Module C23's timing/LDO role conflict is deferred production correction,
not a copied PoC solution.

#### 5.6.4 Entry 39 Banana-Socket Qualification and Hand-Fit Population

SRC-09 owner source input is answered by **CLIFF `FCR7350B` (black) / `FCR7350R` (red)**.
Use the [gap-filled CLIFF Markdown](S16NPC-datasheet_FCR7350.md#gap-filled-from-pdf) and
[PDF page 1](S16NPC-datasheet_FCR7350.pdf#page=1), issue 4, July 2025.
These are 4 mm shrouded, gold-plated sockets accepting shrouded or unshrouded plugs,
rated **24 A / 1 kV CAT III**. They have right-angle PCB through-hole mounting, not panel nuts
or solder tags. **Voltage/interface PASS; overall CONDITIONAL** pending the engineering checks below.
The component's voltage/category marking is not a PoC assembly safety-category claim.

- Drawing: four outer 1.20 mm holes on a 10.16 x 10.16 mm pattern, plus a centreline 2.20 mm
  hole for the 2.00 mm terminal, 3.80 mm forward of the rear outer-hole row.
  Body width 12.0 mm, nominal length 14.35 + 19.0 = 33.35 mm; body height 11.5 mm plus
  0.80 mm stand-off gives 12.30 mm nominal above PCB. Lead projection is 4.40 mm from
  the body bottom, **not** a maximum permitted PCB thickness.
- Contact resistance, maximum PCB/panel thickness, panel cut-out, mounting torque and
  dimensional/current-temperature tolerances are **not specified** in the supplied one-page source.
  The outer positions are labelled PCB stand-offs; confirm their electrical mapping rather than
  treating the drawing as a numbered pinout. Engineer closes pad/drill tolerances, annular rings,
  net assignment, solder access and board-thickness/protrusion compatibility.
- **Input-protection chain - CONSIDERED AND REJECTED (owner decision, 2026-12-21). Do NOT add
  any protection chain to this design; this is not a missing or deferred item.** An
  LM74700-class ideal-diode stage, a resettable PTC and an SMBJ-class TVS were evaluated and
  explicitly rejected for the PoC board. Rationale (owner): colour-coded red-positive /
  black-negative banana leads prevent miswiring at the point of connection; three test boards are
  expected due to MOQ so breaking one is acceptable; the current-limited lab supply is the
  protection; the extra component cost and board complexity buy zero benefit on a PoC test board.
  If a future production board ever wants protection, that is a fresh decision at production
  fold-in time - nothing is pre-defined here.
  - **Residual risk (accepted):** reverse polarity is unprotected. Mitigations: colour-coded
    leads, the mandatory PST-01 DMM polarity check across the jacks before first power-up, and
    the 3-board quantity absorbing any single mistake.
  - **Measurement purity:** with no chain, PST-02/03/08 see the lab supply directly at the star;
    no series protection impedance confounds the star measurements.

- **Bench-current limit (lab-supply setting, not a board feature): 2.0 A at the 5.0 V setting.**
  Derivation [C]: worst-case board load estimate = per-key LEDs 36 channels x ~7 mA ~ 0.25 A +
  lens LEDs 16 x ~20 mA ~ 0.32 A + 3V3 load via the LDO (2 modules ~0.3 A, FT232H bridge ~0.1 A,
  carrier logic ~0.1 A) ~ 0.5 A + displays/misc ~0.05 A, total ~1.15 A. The 2.0 A limit is ~1.7x
  that estimate (no nuisance trip at normal operation or star charging) and far below the 24 A
  socket rating. With no on-board protection, the supply limit is the sole overcurrent defence.
  First power-up starts at 0.5 A per the bench test plan PST-02, then raises to 2.0 A.

- Retain red positive / black return markings; verify actual lab-lead engagement, red/black
  spacing for shrouds and fingers, plug/body/lead keep-outs and local mechanical support against
  insertion forces. No fixed plug spacing or torque is invented.
- Owner will **hand-fit both sockets after board delivery**. Exclude both from fabricator assembly
  population; this is hand-fit, not omission from the completed PoC. README SRC-09 preserves all
  supplied codes: Mouser Not Available; both JLCPCB jack codes require pre-order.

### 5.7 Micro-B programmer port for the JTAG bridge (E19 Item 45; E20 Item 45, R5-2)

- **Decision (E20):** Micro-USB, that is a Micro-B receptacle, USB 2.0 device side, for the
  on-board FT232H JTAG bridge. The owner has the A-to-Micro-B cable. The FT232H stays self-powered
  (DEC-102). The r5 Type-C option and its configuration-channel parts are withdrawn.
- **Why not Type-A (stated once):** a Type-A receptacle on a device needs an A-to-A cable. The USB
  specification defines no A-to-A cable assembly, because a passive one ties two hosts' VBUS
  outputs together; the A-to-A leads on sale are either non-compliant passive leads or active
  bridge cables with a USB device chip inside [G]. A Micro-B device receptacle avoids this.
  `48406-0003` (line 112) stays the Controller's host-side Type-A part.
- **Production context:** the programmer is embedded on the system power domain and only D+/D-
  reach the CM5; "USB connection is entirely internal" (`design/Electronics/Cypher/Design_Spec.md`
  lines 647-650). No connector question exists there; Micro-B is a PoC-only choice.
- **Part (approved by the owner, E22 R6-2, OIL:847):** GCT `USB3076-30-A`, Micro-B receptacle with SMD contacts and
  through-hole shell tabs. Chosen because KiCad ships its stock footprint
  `USB_Micro-B_GCT_USB3076-30-A` in `%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Connector_USB.pretty\`
  (description line 6, "GCT Micro USB"); the through-hole shell tabs resist cable strain on a bench
  board; and GCT already supplies `USB4135-GF-A` (line 62). It is a new MPN, now approved for the
  PoC. Owner supplier PNs: DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB
  `C6007475` (R7.2). Recorded in this proposal only; the production BOM is untouched.
- **Pinout:** 1 VBUS -> `USB_VBUS_SENSE` divider only (never powers the board); 2 D- -> `USB_DM`;
  3 D+ -> `USB_DP`; 4 ID -> NC (device side); 5 GND -> `USB_GND`; shell -> `USB_SHIELD` (G3).
- **Placement:** J section at the far right, on L1 (solid GND reference, K1.6), at the board
  edge. Short 90 ohm D+/D- pair to the FT232H [G], `TP-J-USB-DP`/`-DM` as low-stub pads, ESD from
  the existing `TPD2E2U06DRLR` (line 52) or `TPD4E05U06QDQARQ1` (line 53) at the connector.

#### 5.7.1 External USB-Blaster JTAG entry point (frozen 2026-12-21)

- **Owner direction (gist):** the owner's JTAG header is the **JTAG entry point which feeds the
  USM encoder module as the first FPGA in the chain**. The owner does not intend the FT232H-bridge
  pinout for this header. This resolves the README SRC-08 wording "external JTAG connector follows
  verified bridge pinout", which is superseded by this direction. Owner ruling 2026-12-21: the
  **default path is the on-board JTAG circuitry (source A, FT232H)**; the external Blaster header
  (source B) is the **fallback** for the case the on-board circuitry does not work as expected.
- **Local source:** [USB-Blaster Download Cable User Guide](../max-10-fpga-details/g_usb_blstr_v2.5-876789.pdf),
  April 2009, Table 2-2 (JTAG mode column) and the 10-pin header figures; generated companion
  `g_usb_blstr_v2.5-876789.md` in the same folder. Standard 2.54 mm (0.1 in) pitch, 2x5, pin 1 =
  top-left per the owner's requirement; the guide recommends through-hole for repeated
  insertion/removal.
- **Frozen header pin map (JTAG mode, Table 2-2):**

| Pin | Signal | Board-side provision |
| :-- | :----- | :------------------- |
| 1 | TCK | In line at the break line, on the star-buffer input node; star to both modules via the existing R5.11 scheme |
| 2 | GND | **Direct to the board GND pours by local vias - no dedicated trace** (owner clarification 2026-12-21) |
| 3 | TDO (data from device) | From the TDO-return node at the break line; normal tap point is `JTAG_HID_TDO_RETURN` |
| 4 | VCC(TRGT) | To `3V3_ENIG` through a 0-ohm link position (see below) |
| 5 | TMS | In line at the break line, on the star-buffer input node |
| 6 | No connect (JTAG mode) | Not routed |
| 7 | No connect (JTAG mode) | Not routed |
| 8 | No connect (JTAG mode) | Not routed |
| 9 | TDI (data to device) | In line at the break line; feeds the USM TDI node (first TAP) |
| 10 | GND | **Direct to the board GND pours by local vias - no dedicated trace** |

- **Pin-1 orientation and silkscreen (required):** square pad on pin 1 (top-left), pin-1 marker on
  the silkscreen of both faces, header net names silkscreened beside the pins.
- **VCC(TRGT) is board-supplied, not optional:** the guide states the circuit board must supply
  VCC(TRGT) and ground for the cable's I/O drivers, and pull-ups on the target must share that
  supply. The 2009 Table 2-1 predates MAX 10; the closest entries are "as specified by VCCIO"
  (MAX II family row), and this chain's JTAG bank is bank 1B at VCCIO 3.3 V (module R5 Section
  13). The 3.3 V recommended window (3.0-3.6 V) covers `3V3_ENIG`. The 0-ohm link position lets
  the pin be isolated; with the board unpowered the pin reads 0 V and the cable's I/O stage is
  inert. Reconciled with the earlier draft: the assumed passive "VREF" pin is replaced by this
  board-supplied sense pin, and the assumed "two or more GND" is exactly pins 2 and 10.
- **TAP mapping:** TCK/TMS present to the same star nodes the on-board path drives (module TCK
  J1-3 / TMS J1-6 nets); TDI feeds the USM TDI node (J1-15 net, first TAP); TDO taps the
  `JTAG_HID_TDO_RETURN` node (USM TDO -> HID TDI hop -> HID TDO return), so the Blaster sees the
  chain USM-then-HID exactly as the FT232H path does. Module-side pulls and terminations (R5.11,
  module R5 Section 13) already serve both sources; the carrier adds none.
- **A/B source selection - break-off-tab evaluation (owner idea, 2026-12-21) and CHOSEN approach:**
  the owner proposes designing the on-board JTAG circuit (FT232H bridge + Micro-B connector +
  crystal + its passives) on a **break-off tab**. Default = use it via the USB connector to the
  PC; if the on-board circuit does not work as expected, break the tab off - the external
  Blaster header sits on the inside of the break line, in line with the traces, so the external
  header is used only after the local circuit is disconnected. The owner prefers the on-board
  circuit and wants both options.
  - **(a) Feasibility:** workable with the right breakaway detail [G].
    - Use a **routed-slot breakaway** (full routed slot plus break tabs), not mouse bites: bites
      leave 0.2-0.5 mm stub remnants and are mechanically weaker; a routed slot severs the copper
      cleanly. The break line must be placed so that every FT232H-side copper feature is severed
      and the Blaster header's pads/nodes stay on the main-board side.
    - Mechanical: the tab must survive USB plug/unplug cycles until the deliberate break. Keep the
      break slot out of the Micro-B connector's strain-relief zone and keep at least ~2 mm from
      the slot to any pad (standard router tolerance); the LQFP FT232HL is unbothered at that
      distance.
    - **Keep the star buffer (`SN74LVC2G125`) and the branch resistors on the MAIN board**, with
      the tab's signal ends (FT232H TCK/TMS/TDI outputs and its TDO input) mating the buffer-input
      pads at the break line; the Blaster header sits on those same buffer-input nodes, in line.
      After the break, the Blaster then drives through the existing buffer and star, preserving
      the qualified R5.11 edge-quality analysis. (Putting the buffer on the tab would leave the
      Blaster driving the 100-200 mm star branches with only the module-end RC termination -
      avoidable risk, not worth taking.) The buffer's OE, driven from the FT232H side, needs a
      defined-state pull on the main-board side for the broken-tab case - a capture-time detail.
    - Signal integrity after break: the in-line header at the break line presents minimal stub;
      at TCK <= 25 MHz (module R5 Section 13) a few mm of trace and a few pF are negligible, and
      the module-end 68 ohm + 100 pF RC terminations remain fitted on both modules.
  - **(b) Versus the quad 2:1 mux (earlier same-day evaluation, now rejected as the provision):**
    the mux was reversible and needed no break, but cost one IC + decoupling + a select jumper and
    left "one driver at a time" as a routing rule. The break-off tab adds **zero active parts**
    (the 10-pin header is already in the plan), makes the mutual exclusion **physical and
    irreversible** per board - the strongest possible guarantee the two sources never coexist -
    and matches the owner's preference order (on-board first, Blaster only as fallback). Its one
    real cost is that breaking is one-shot per board, which the 3-board quantity absorbs.
  - **(c) Three-board quantity:** natural A/B deployment - e.g. board 1 tab intact (source A),
    board 2 broken (source B), board 3 spare/experiment. Record each board's tab state on the
    bench result sheets so A/B comparisons are unambiguous.
  - **(d) Recommendation and provision: ADOPT the break-off tab** (sub-option: buffer and branch
    resistors stay on the main board) as the design requirement for `poc-board-design`: routed-
    slot breakaway outline feature, break-line pad mating for the four signal ends + the tab's
    TDO-end, Blaster header in line at the break line, defined-state pull on the buffer OE side.
    The mux and the 0-ohm-link schemes remain documented rejected alternatives.
- **OPT-JTAG-SOURCE coupling (final):** source A = tab intact, on-board FT232H via the Micro-B
  port (owner-preferred default); source B = tab broken, Blaster into the in-line header. The two
  states are physically exclusive per board; no jumper, link or mux is fitted. The frozen pin map
  above is unchanged.

### 5.8 ID straps and DEV straps (E19 Item 46, M-13; E20)

- **ID straps:** 3 per module ("module ID0-ID2 on J1"; module R5 Section 21), 6
  headers. Each is a strap header (R4.3): 3V3 / signal / GND with 1 kohm in series.
- **Series resistor, recommended:** if firmware drives an ID pin as an output against the strap,
  the current is 3.3 V / 1 kohm = 3.3 mA, inside the 25 mA absolute maximum [M]. LOW level:
  3.3 x 1k / (1k + 7k) = 0.41 V, below VIL 0.8 V [C]; still 0.64 V with an extra 10 kohm module
  pull-up in parallel [C]. Always fit a shunt.
- **`DEV_OE` / `DEV_CLRn` straps (E20; module R5 CR-8, CR-9):** module R5 brings both to J1
  (module R5 Section 21). The module fits a 10 kohm pull-down on `DEV_OE` and a
  10 kohm pull-up on `DEV_CLRn` (module R5 Section 20, CR-8 and CR-9). Each pin is
  plain user I/O unless the Quartus image enables the function: then `DEV_OE` LOW tri-states all
  I/O and HIGH lets outputs behave as programmed, and `DEV_CLRn` LOW clears every register
  [G; the local MD does not state which functions need enabling in Quartus, lines 409-410]. The owner keeps `DEV_CLRn` as
  reset and drives `DEV_OE` from "CM5 stably powered" in production (E19 M-13, owner log line
  730); the PoC has no CM5.
- **PoC circuit:** the PoC baseline dedicates both pins on both modules (E19 M-13). On the HID they
  take 2 of the 4 J1 spares in the module R5 fit, which leaves 2 HID spares (R6.3); the USM has
  ample spares (R6.2). The carrier gives each a DEV strap
  header (R4.3 DEV variant): outer pins direct to `3V3_ENIG` and GND, 330 ohm `ERJ-2RKF3300X` from
  the centre to the contact, test point on the contact side. A standard bias header cannot be
  used: its 10 kohm pull-up against the module's 10 kohm `DEV_OE` pull-down gives 1.65 V, an
  invalid level [C].
- **Numbers [C]:** GND strap against the 10 kohm pull-up: 0.105 V; 3V3 strap against the 10 kohm
  pull-down: 3.19 V; firmware driving against a strap: 10 mA, below the 25 mA absolute maximum
  [M].
- **Default: `DEV_OE` shunt 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (module pull-up,
  running).** With the function enabled and no shunt, the module's 10 kohm pull-down would hold
  `DEV_OE` LOW and tri-state every I/O. Removing the `DEV_OE` shunt (or fitting 2-3) reproduces the
  production "CM5 not yet powered" state, so the PoC can test it. `DEV_CLRn` 2-3 holds the
  registers clear (a manual reset). With both functions dedicated, each module has 90 user I/O
  instead of 92 [M line 507]; the PoC budget counts them as straps, not functional pins (R6).

### 5.9 Dimmer and wake replay isolation (E19 Item 8)

- The dimmer is user hardware (Entry 9 POC-DIMMER), not a test stimulus: MIC1555 `MIC1555YM5-TR`
  (line 99) with RV1 `3310P-001-503L`, full 1-99% span, seven large tuning pads.
- OPT-DIM-STIM (external PWM input) is removed: firmware supplies every test signal, and the
  RV1 sweep already covers 1-99%.
- OPT-DIM-ISO: an `ERJ-2GE0R00X` 0 ohm (line 242) on enlarged pads between `DIMMER_PWM_N` and the
  USM pin, with a test point on each side. Remove it to replay a recorded PWM from a digital probe
  with no contention. OPT-WAKE-ISO does the same for `WAKE_N`.

### 5.10 `ENC_ACTIVE_N` and Firmware Boundaries

`ENC_ACTIVE_N` is one straight trace H -> U, active-low, with its existing boundary probe/GND
and one of the baseline pull-select headers. No series link, generator or hardware key-activity logic.
The owner defines activity, wake/timeout, code mapping and ordinary/Shift key semantics in firmware.
Do not hard-wire a held-key or pulse-duration definition into this proposal.
No shunt leaves the configured/internal-pull experiment; 10 kohm up or 1 kohm down supports the
existing bias comparison. A forced-low bias deliberately changes observed state and is not normal inactivity.
Power-on weak pulls do not prove that user firmware or unequal rail ramps never produce an event.

### 5.11 JTAG TCK/TMS termination (E20 M-6; E22 M3-2, M3-3)

**Context:** the on-board bridge drives TCK and TMS through the `SN74LVC2G125DCUR` buffer (line
189; about 15 ohm output, Cypher `Design_Spec.md` line 656) as a star: one branch to the USM
module and one to the HID module (R2.2). TDI and TDO are point-to-point hops (bridge -> U -> H ->
bridge). The J -> H branch is likely 100-200 mm long [P], beyond the critical length of about
75 mm for a 1 ns edge [G], so it must be terminated.

**XJTAG guidance (owner's link, E20 Squad notes):** 68 ohm + 100 pF in series to GND as close as
possible to where TCK enters the last device; 10 kohm pull-ups on TDI and TMS; on TDO a 10 kohm
pull-up plus 22 ohm in series near the pin.

**What the RC does (fact for the owner):** it is AC termination. During an edge the 100 pF looks
like a short, so the line end sees about 68 ohm, close to the trace impedance, and absorbs the
arriving edge instead of reflecting it. Without it, a reflection can add a second threshold
crossing to a TCK edge, which the TAP clocks twice (double clocking). Between edges the capacitor
blocks DC, so it neither fights the module TCK pull-down nor loads the driver. It does not speed
the edge up and does not remove delay to later devices: delay is set by trace length (about
6.7 ps per mm on FR-4 [G]), and every device on the TCK line is clocked by the same edge.

**Module R5 Section 13:** 68 ohm `ERJ-2RKF68R0X` + 100 pF
`C0402C101K3RACAUTO` fitted at each module TCK endpoint, with 10 kohm TCK pull-down.
The 68 ohm supplier codes are confirmed (Entry 26); no sourcing fallback remains.
TMS/TDI retain 10 kohm pull-ups. The carrier adds no pulls. Two TCK pull-downs are 5 kohm
in parallel, about 0.66 mA at 3.3 V; the RC draws no steady-state current [C].
The following legacy transmission-line estimates are conditional calculations, not measured margins
or a guarantee of no double-clocking. Actual routed edges must be checked.

**Star topology:** in a star every branch end is an end device, so the XJTAG rule puts the RC on
both modules. Each module is the end of its own TCK branch, so 0 ohm branches with the RC fitted
on both modules are XJTAG-correct; that is the TCK default. Source series termination also suits
a star: a resistor per branch at the buffer makes buffer output plus series R close to the trace
impedance, the incident step doubles at the open end to a full level, and the returning
reflection is absorbed at the source [G]. That is the Cypher reference circuit (R43/R44, 33 ohm,
source about 48 ohm; `Design_Spec.md` lines 656-657), and it is why the TCK A/B alternative
exists. XJTAG puts only a pull-up on TMS, so TMS keeps source series because the PoC star is long.

| Fit | TCK branches (2) | TMS branches (2) | Module TCK RC | First step at the module pin [C] | Result |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Default** | 0 ohm `ERJ-2GE0R00X` (line 242), fitted | 33 ohm `ERJ-2RKF33R0X` (line 174), fitted | 68 ohm + 100 pF fitted on both modules (module R5 Section 13.2; owner M-4) | TCK about 2.4 V (2.06 V incident x 1.15 at the 68 ohm end), then rises to 3.3 V; TMS about 2.9-3.4 V, then settles | Calculated under assumed line model; qualify actual edges |
| Alternative (A/B capture) | 33 ohm `ERJ-2RKF33R0X`, fitted | 33 ohm, unchanged | Removed on both modules | TCK about 2.9-3.4 V (1.46 V incident, doubled at the open end), then settles | Calculated source-series alternative; qualify actual edges |
| Never (TCK) | 33 ohm | 33 ohm | Fitted | TCK only about 1.7-1.9 V, then creeps up with tau about 12 ns | At or just above VIH: double-clock risk |
| Never (TMS) | Any | 0 ohm | Not applicable (TMS has a pull-up only) | TMS first peak about 4.6-5.1 V; falling-edge undershoot about -1.3 to -1.8 V | Above the 4.12 V DC maximum [M line 570] and above 4.57 V, the top row of the overshoot table [M lines 579-590]; undershoot near the -2.0 V limit [M lines 575-576] |

- **TMS 0 ohm numbers [C]** (assumptions: buffer about 15 ohm, Z0 about 50 ohm, H branch
  100-200 mm, U branch short, open ends loaded only by the module pull-up and pin capacitance):
  with 0 ohm both branches load the buffer in parallel (25 ohm), so the incident step is
  3.3 x 25 / 40 = 2.06 V, the figure the earlier r6 table used. Equal branches double it at the
  open ends to exactly 4.12 V, the DC maximum, with no margin. The PoC branches are unequal: a U
  branch whose round trip is shorter than the edge acts as a lumped load, so the H branch sees up
  to 3.3 x 50 / 65 = 2.54 V and doubles it to about 5.1 V; if both branches act as lossless lines,
  the U reflection crosses the junction (transmission 0.37) and adds about 1.5 V at the H end, up
  to about 5.7 V. With 1-1.5 ns edges, line loss and pin capacitance the PoC estimate is a first
  peak of about 4.6-5.1 V; the falling edge mirrors it to about -1.3 to -1.8 V (-0.8 V with equal
  branches). The ringing settles in about 10-15 ns, inside half the 40 ns TCK period at 25 MHz
  (module R5 Section 13), so the problem is pin stress, not logic.
- Place the 4 branch positions (2 TCK, 2 TMS) within a few mm of the buffer outputs, one per
  branch: each buffer output fans straight into its two branch positions, so the shared stub ahead
  of them stays a few mm long. Probe at the module ends (`TP-JU-TCK`, `TP-JH-TCK`, `TP-JU-TMS`,
  `TP-JH-TMS`): with source series (TMS, and TCK in the alternative) mid-branch probes show a
  normal step-pause-step shape.
- Default parts: 2 x `ERJ-2GE0R00X` (TCK branches) and 3 x `ERJ-2RKF33R0X` (2 TMS branches and
  the bridge TDI). The alternative swaps the 2 TCK links for `ERJ-2RKF33R0X` (5 in total).
- TDI from the bridge keeps 33 ohm series as Cypher R42 (`Design_Spec.md` line 654). The TDO
  series resistors and the pulls are on the modules (below); the carrier adds nothing.
- OPT-JTAG-DAMP (R3) selects the TCK default or alternative; TMS stays 33 ohm in both. Both are
  cold changes.

**TDO series resistor (E22 M3-2, OIL:850, 853):** the owner asks whether the 22 ohm belongs at the
last device or near the TDI end. Source series damping belongs at the driving pin, here each
device's TDO, because it matches the driver to the line and absorbs the reflection that returns
to it [G]. On the PoC each module TDO drives exactly one point-to-point hop: U TDO -> H TDI
(`JTAG_USM_TDO_HID_TDI`) and H TDO -> the bridge (`JTAG_HID_TDO_RETURN`). Each hop is therefore
damped at its source by that module's own resistor at its TDO pin (module R5 Section 13 position,
22 ohm fitted per module R5 Section 13.1). The carrier adds nothing.

- **Confirmed module source resistor:** `ERJ-2RKF22R0X`, 22 ohm 1% 0402, fitted within 2 mm
  of the driving TDO pin. DigiKey `P22.0LCT-ND`, Mouser `667-ERJ-2RKF22R0X`, JLCPCB `C413049`.
- **Confirmed TCK resistor:** `ERJ-2RKF68R0X`, 68 ohm 1% 0402. DigiKey `P68.0LCT-ND`,
  Mouser `667-ERJ-2RKF68R0X`, JLCPCB `C413060`.
- Production R50's value/footprint discrepancy and ERJ thick-film wording are deferred close-out
  items, not open module-resistor sourcing or a reason to enlarge these fixed parts.

### 5.12 Optional Hardware Debounce on the Existing R-B Set

#### 5.12.1 Concrete Proposed Topology

Provide the option for **all 12 logical keys in R-B**, not an additional region.
One representative key can be validated first, but the proposal is for the set.
R-B avoids the R-A raw key nodes that also select the direct K1 illumination path.

For each key, its parallel contacts connect RAW to GND. In hardware mode RAW has its own enabled
10 kohm pull-up to 3V3. RAW -> first Schmitt inverter -> timing resistor -> RC node
(timing capacitor to GND) -> second Schmitt inverter -> CONDITIONED.
Two inversions preserve active-low polarity. The first stage isolates the timing capacitor from
the contact/FPGA raw path and gives defined charge and discharge drive.
The output selector sends **RAW OR CONDITIONED** to the existing `KEY_B_*_N` input.
Remove the old direct RAW-to-FPGA trace; it must not bypass that selector.

Proposed reuse: `NL27WZ14DFT2G-Q`, existing BOM line 101, one dual inverter per key.
Local `design/Datasheets/NL27WZ14-D.md` supports that exact SC-88 variant; pin 1 A1,
2 GND, 3 A2, 4 Y2, 5 VCC, 6 Y1. Connect the first output to timing R and the RC node to A2.
Supply both stages from 3V3_ENIG with local 100 nF bypass. This is a proposed new use of an
existing part, not a newly approved component/RefDes.

| Per-key selector | Pin 1 | Pin 2 (centre) | Pin 3 / function |
| :--- | :--- | :--- | :--- |
| Output, 1x3 | RAW | Existing FPGA key input and its pull header | CONDITIONED |
| Sense, 1x3 | 3V3 (park released) | First Schmitt input | RAW |
| Raw bias enable, 1x2 | 3V3 through 10 kohm | RAW | Shunt enables independent raw pull |

| Valid mode | Output shunt | Sense shunt | Raw-bias shunt | Effect |
| :--- | :--- | :--- | :--- | :--- |
| RAW (initial) | 1-2 | 1-2 | Open | Timing path and its input disconnected from RAW; original FPGA/pull-header experiment retained |
| CONDITIONED | 2-3 | 2-3 | Fitted | RAW independently biased; only second-stage output drives selected FPGA node |

Exactly one shunt per 1x3 header; never bridge both outer paths. Change all three while unpowered
and discharged. A no-shunt sense input or conditioned mode without raw bias is invalid.
There is no parallel bypass trace and no driven HIGH output connected directly to a grounded contact.
In RAW mode the parked HIGH first input drives its output LOW and lets the timing node discharge;
the disconnected conditioned output rests released after settling.

The existing FPGA-side pull header stays. In CONDITIONED mode its pull does **not** bias isolated RAW,
nor is the MAX10 weak pull a precision timing resistor. A deliberate selected-input pull-down loads the
conditioner; use it as a recorded bias experiment, not as the normal released state.
RAW mode requires an enabled internal or external pull in the owner's image for a defined release.
No firmware implementation is supplied.

#### 5.12.2 Parameters, Logic and Power-On Limits

Initial **tuning proposal**, not approved final values: timing R 100 kohm +/-1%, timing C 100 nF
with known effective tolerance at 3.3 V (nominal RC = 10 ms). Use hand-swappable footprints for these
two parts only; fixed logic/bias/bypass parts remain small. SRC-11 captures unchosen timing parts.
The 10 kohm raw bias can reuse `ERJ-2RKF1002X` 0402; pressed current is about 0.33 mA.

Why Schmitt rather than RC alone: an RC edge can linger between ordinary digital thresholds.
The Schmitt hysteresis gives distinct press/release crossings, but it does not guarantee rejection
of every bounce sequence or very short tap. Contact handover within a parallel group also matters.

For a settled ideal output, press delay = -RC ln(1 - VT+/VH); release delay = RC ln(VH/VT-).
The local NL27WZ14 table at **3.0 V** lists typical VT+ 1.9 V / VT- 1.0 V, maximum VT+ 2.2 V,
minimum VT- 0.6 V (source page 3). Thus 10 ms RC gives illustrative 10.0/11.0 ms nominal delays
and 13.2/16.1 ms using those extreme thresholds and ideal rails [C].
These are **not guaranteed 3.3 V delay bounds**: the exact 3.3 V thresholds are not tabulated,
capacitor tolerance/bias, leakage, non-rail output levels and prior bounce change timing.
Input leakage up to 1 uA can shift a 100 kohm timing node by 0.1 V [D/C, source page 4].
Engineer derives/tunes actual values against both edges; no owner-selected arbitrary latency is imposed.

Source page 4 gives, at 3.0 V, VOH >= 2.4 V / VOL <= 0.4 V at 16 mA, versus MAX10
VIH >= 1.7 V / VIL <= 0.8 V. The selected-input 1 kohm experiment loads HIGH by about 3.3 mA,
well below that test current; verify the complete rail/load range at capture. Inputs accept slow
transitions (page 3); this does not remove transient supply current while they cross thresholds.
The part supports partial-power-down IOFF (page 4), but that is not permission to insert powered
modules or drive an unpowered FPGA. No 5 V logic is used in this key path.

With an initially discharged timing capacitor, the second stage tends to release HIGH once
the rail is valid; a held key then charges toward a delayed asserted LOW. Rail ramps, stored
charge and configuration transitions are not a guaranteed event policy. Test released/held
startup; firmware decides whether a held-startup key creates an event.

**Resource count:** 12 existing inputs unchanged; 12 dual-Schmitt packages, 12 timing R/C pairs,
12 raw-bias resistors, 12 local bypass capacitors, 24 1x3 selectors and 12 1x2 enables proposed.
RAW/RC/CONDITIONED probes plus existing SELECTED probes/GND consume no GPIO. Keep selector
legends and access outside keycap/module envelopes; no final area claim before actual parts/layout.

### 5.13 Manual Comparison Plan (Entry 27, Casey; Not Executed)

#### 5.13.1 Modes and Prerequisites

| Mode | Hardware path | FPGA debounce | Interpretation |
| :--- | :--- | :--- | :--- |
| A | True RAW bypass | Off | Baseline: raw bounce/duplicate crossings are expected, not a failed debounce test |
| B | True RAW bypass | On | Owner's FPGA comparison |
| C | CONDITIONED | Off | Hardware comparison |
| D, optional | CONDITIONED | On | Double-filter delay/behaviour, not the default |

Prerequisites: mechanically supported switches, verified selector states, defined release bias,
safe power/USB isolation for changes, raw/conditioned/selected probes with local GND and matched
instrument loading. Check a representative R-B key first, then the requested set.
Record whether RAW uses weak or external pulls. For a matched external-pull comparison, use
10 kohm at RAW in both paths and disable the configurable user-mode weak pull as appropriate;
configuration-time weak pulls remain a separate condition. Do not silently attribute different
raw bias or probe capacitance to the debounce method.

Observe **accepted FPGA events** as well as voltages: internal JTAG/debug capture or already
available debug facilities if the owner provides them. Do not assume an event logger exists,
reserve an extra pin, or claim an LED proves there were no duplicate/missed events.
Without that visibility, report only electrical characterization, not event-count acceptance.

#### 5.13.2 Suggested Manual Runs

Counts are Casey's practical sampling suggestions, not claimed reliability or newly mandatory endurance requirements.

| ID | Exercise | Suggested repetitions / observations |
| :--- | :--- | :--- |
| DB-01 | Ordinary full-travel gentle and firm presses/releases | 50 cycles per compared setup; bounce, accepted press/release counts and final state |
| DB-02 | Slow threshold approach on press and release | 10 cycles; characterize chatter and both latencies |
| DB-03 | Rapid/feathered taps | 3 bursts of 20; very short/ambiguous taps are characterization, not automatic failures |
| DB-04 | Sustained holds | 3 holds of about 60 s; no unintended release/stuck state; auto-repeat interpreted by owner policy |
| DB-05 | Wide-cap centre, edges and rocking | 10 cycles per available cap/setup; include parallel-contact handover. While aggregate RAW stays LOW, no release/new press; if all contacts briefly open, capture that gap and characterize rejection |
| DB-06 | Ordinary connected-first startup | 5 released and 5 held starts, then release/repress; record rail/logic states and owner-defined events. Subsequent normal operation must recover without unexplained stuck state |
| DB-07 | Multi-key and Shift overlaps | 20 sequences: Shift-before-key, key-before-Shift, two Shifts overlapping; record physical-key and logical-modifier states, lost releases and unrelated-key events |
| DB-08 | Representative LED/logic load changes | 10 each with keys released and held; record normal rail stability, ripple/current-limit operation and false transitions; not live plugging |

Repeat A/B/C with the same physical set, supply and documented settings; D is optional.
Record site, cap/contact count, selector/bias states, component values, firmware build/settings,
supply/leads/workload and instrument thresholds/sample rate/loading. Capture raw and conditioned
press **and release** latency from both the first aggregate raw edge and final settled edge.
Use correlated timestamps for FPGA-event latency; otherwise do not assert that latency.
Log extras, misses, wrong keys, final/stuck states, bounce duration, representative clean captures
and every anomalous capture. Keep pulls/workload matched where possible and change one setting
at a time; repeat the ordinary reference and worst observed cases for alternatives, not every combination.
Manual actuation cannot reproduce identical bounce across modes. Optional later deterministic replay
would need safe isolation/open-drain drive, but is not an added PoC requirement or generator header.

For clearly settled cycles in B/C, the proposed target is no extra or missed accepted press/release
events and a correct final state. Zero observed errors is not a reliability guarantee.
Minimum accepted tap length, ambiguous feathering, held-startup events, auto-repeat and a final
latency budget remain characterization/owner firmware policy, not invented electrical acceptance limits.
No tests have run; no new generator header, replay fixture or owner firmware is implemented.
Do not exceed mechanical travel/force or inject signals into unpowered inputs; account for possible
USB/JTAG backfeeding when removing power.

## 6. Pin budgets

### 6.1 Rules

- **Device [M]:** `10M04SCE144I7G` E144: 92 user I/O with the configuration pins on the module;
  89 if `DEV_CLRn`, `DEV_OE` and `CRC_ERROR` are all dedicated (MD line 507). The owner makes
  `CRC_ERROR` user I/O and keeps `DEV_CLRn` (reset) and `DEV_OE` (outputs enabled once the CM5 is
  stably powered) dedicated (E19 M-13, owner log line 730). So the PoC baseline is **90 user I/O
  per module**.
- **Module R5 keeps 92 user I/O on the connectors**; module R5 Section 21 maps the
  HID demand to connectors (R6.3; module folder, path only).
- **E21 orientation:** the module mounts FPGA-up with its QSS sockets on module L4. In the carrier
  view (module page 1 turned 90 deg clockwise, pin-1 dot top-right) J1 faces right (power and
  JTAG), J2 up (Output-facing), J3 down (Input-facing) and J4 left (Input overflow). Both modules
  use this orientation (E19 Item 40).
- **E19 M-7 (c):** Input functions may use Output-facing contacts.
- Spare pins are margin, not demand. Every connected pin gets a test point (R4.1).
- Clock inputs (timer PWM, clock option) use the contacts nearest the FPGA clock pins (M-12). Module
  R5 Sections 15 and 21 recommend J2 CLK0/CLK1 (positions 20-21; four
  clock-capable contacts, CLK0n/p and CLK1n/p) on the Output-facing edge. On the USM, the dimmer
  PWM and the clock option both use this group [P]; on the HID, the clock option does.

### 6.2 USM module

| Function | Dir | Pins |
| :--- | :--- | :--- |
| Theme C1-C4 x RGB | Out | 12 |
| Space, Enter (R-A) | In | 2 |
| Wake raw + conditioned | In | 2 |
| Dimmer PWM (clock-capable, J2 CLK0/CLK1) | In | 1 |
| `ENC_ACTIVE_N` | In | 1 |
| ID0-ID2 | In | 3 |
| Clock option (J2 CLK0/CLK1) | In | 1 |
| USM I2C test pair `USM_I2C_SCL`/`USM_I2C_SDA` (module J1-45 pin 111, J1-47 pin 110; owner direction 2026-12-20; R2.3) | In/out | 2 |
| **Total** | | **24 of 90** (r4: 23) |
| Debug pads `DBG_U0..7` | In/out | 8 (from the spares; must avoid J1-45/J1-47) |
| DEV straps `DEV_OE_U`, `DEV_CLRN_U` | In | 2 (dedicated, E19 M-13; R5.8) |
| **Brought out** | | **34; the other 58 contacts NC (CR-5)** |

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
| Support | Clock option (J2 CLK0/CLK1) | 1 |
| **Total** | | **88 of 90 (2 spare; PoC baseline)** |
| Dedicated | `DEV_OE_H`, `DEV_CLRN_H` straps (E19 M-13; R5.8) | 2 |
| Spares | `DBG_H0` (the module ID3 contact, not strapped on the PoC), `DBG_H1` | 2 |
| **Brought out** | | **92; none NC** |

Fit [C], per module R5 Section 21, in the E21 carrier view:

| Module connector (carrier view) | User I/O | Input | Output | Support | Dedicated DEV | Spare (module R5) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| J3 (down, Input-facing) | 27 | 27 | 0 | 0 | 0 | 0 |
| J4 (left, Input overflow) | 25 | 25 | 0 | 0 | 0 | 0 |
| J2 (up, Output-facing) | 23 | 12 (M-7 (c)) | 10 | 1 (clock option, CLK0/CLK1, positions 20-21) | 0 | 0 |
| J1 (right, power and JTAG) | 17 | 10 | 0 | 3 (ID0-ID2) | 2 (DEV_OE J1-29; DEV_CLRn J1-34) | 2 |
| **Total** | **92** | **74** | **10** | **4** | **2** | **2** |

Check: 27 + 25 + 23 + 17 = 92 = 74 + 10 + 4 + 2 + 2. Functional use is 74 + 10 + 4 = 88.
J1 also carries the 2 dedicated `DEV_OE` and `DEV_CLRn` contacts (E19 M-13, R5.8), leaving
2 spares (`DBG_H0` on the ID3 contact, `DBG_H1`); both go to debug pads. Contact numbers
per net are assigned at capture from the module R5 connector maps.

Parallel contacts under a single key and R-B raw/conditioned selection add **zero GPIO**.
Do not reserve independent physical-contact inputs or consume the two HID debug spares for probes.
Different existing logical-key sites are not merged as an automatic budget workaround.
The existing wake raw-plus-conditioned two-input experiment is unchanged and separate from R-B.

## 7. Part References and Sourcing Status (Not a BOM)

### 7.1 Rules

Existing MPNs below remain verbatim references, not production changes or blanket approvals of
new uses. Owner-confirmed supplier codes are not revalidated or reopened. Murata is excluded.
Smallest fit-for-purpose new parts; larger only where intentionally hand-swapped.
The full cross-package sourcing requirements and confirmed-part table are in
[README](README.md#sourcing-requirements-not-a-bom). Candidate/generic footprints still require
actual parts and pad maps before capture; "after test" does not make an unchosen test component buildable.

### 7.2 Mapping

| PoC function | Part (MPN as written) | Source | Status |
| :--- | :--- | :--- | :--- |
| Theme muxes (Input K1 and Output 4:1) | `74HC157PW-Q100,118` | line 183 | Existing |
| Wake conditioner, Output cathode-gate inverters; proposed R-B debounce | `NL27WZ14DFT2G-Q` | line 101; local NL27WZ14-D.md | Existing exact part; R-B use proposed, parameters in R5.12 |
| Dimmer timer / RV1 | `MIC1555YM5-TR`; `3310P-001-503L` | line 99; USM `Design_Spec.md` line 242 | Existing |
| Dimmer steering diodes | `BAT54` | line 56 | Existing |
| Wake button | `B3F-1070` | line 135 | Existing (THT) |
| Lens LED | `WP154A4SEJ3VBDZGW/CA` | line 129 | Existing BOM test candidate; qualify its package/footprint before capture; final optical selection after tests |
| Lens high-side P-FET | `SQ2319ADS-T1_BE3` | lines 130, 198, 209 | Existing |
| Level shifters, low-side switches | `BSS138`; `BSS138LT1G` | lines 66, 199, 210; 171 | Existing |
| Lens select expander | `MCP23017T-E/SO` | lines 136, 184 | Existing |
| Bias pull-up / pull-down, strap series, I2C pull-ups | `ERJ-2RKF1002X`; `ERJ-2RKF1001X` | lines 80; 84 | Existing |
| DEV strap series | `ERJ-2RKF3300X` | line 140 | Existing |
| Lens and display limiting | `ERJ-2RKF3300X`; `ERJ-3EKF1500V` | lines 140; 131 | Existing starting values |
| Replay isolation links | `ERJ-2GE0R00X` | line 242 | Existing |
| Entry star outer four / centre | `CL31B106KBK6PJE` / `T521B106M016ATE100` | line 109 / owner Entries 24, 26, 39-40; selection confirmed 2026-12-20 | Four existing ceramics unchanged; centre SRC-01 owner-confirmed, all nominal 10 uF; T520 history/codes retained in README; bench deferrals in the bench test plan; R5.6.1 |
| Banana input sockets | `FCR7350B` / `FCR7350R` | Owner Entry 39; local CLIFF PDF/Markdown | Black/red SRC-09 candidates, hand-fit after delivery; conditional qualification R5.6.4 |
| 3V3 LDO | `TPS75733KTTRG3` | line 97 | Existing |
| Input protection | None - chain **REJECTED** (owner, 2026-12-21) | R5.6.4 | Do NOT add protection components to this design; not a missing or deferred item. Historical candidates (`LM74700QDBVRQ1`, `0ZRB0600FF1A`, `SMBJ18A-Q`) are not part of this board; a future production board would be a fresh decision |
| Current shunt / monitor | `KRL6432T4-M-R010-F-T1`; `INA219AIDR` | lines 75; 100 | Existing |
| JTAG bridge, buffer, crystal | `FT232HL-REEL`, `SN74LVC2G125DCUR`, `435F12012IET` | lines 188-190 | Existing |
| JTAG TMS branch series (2) and bridge TDI series; TCK branches in the A/B alternative (2) | `ERJ-2RKF33R0X` | line 174 | Existing (R5.11) |
| JTAG TCK branch links (2, default) | `ERJ-2GE0R00X` | line 242 | Existing (R5.11) |
| USB ESD | `TPD2E2U06DRLR`, `TPD4E05U06QDQARQ1` | lines 52, 53 | Existing |
| Micro-B device receptacle | `USB3076-30-A` (GCT; KiCad stock footprint `USB_Micro-B_GCT_USB3076-30-A`) | Owner E22 (OIL:847); not in the production BOM | **New MPN, approved (R6-2 closed).** Supplier PNs (owner): DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB `C6007475` |
| Module connectors | Carrier J1 `QTS-025-01-L-D-A-GP-K-TR`; J2/J3/J4 `QTS-025-01-L-D-A-K-TR`; module all `QSS-025-01-L-D-A-GP-K` | Existing GP/QSS lines 248/164; owner Entries 27/40; module R5 Section 17 | Two PoC sites: 2 GP QTS, 6 non-GP QTS, 8 GP QSS; SRC-05 source codes answered by Entry 40, mixed mating/four-connector tolerance checks still open; no automatic fallback |
| Hot-swap socket | `PG151101S11` | Cypher-Input `Cypher_Input_26_Char_Design.md` line 89 | Existing |
| Key switch | Production reference `MX2A-71NB`; actual owner no-peg samples | Cypher-Input Design_Spec line 133; Entry 25 | Do not substitute production MPN; sample fit closed, optional peg-hole pattern retained |
| Per-key LEDs (all mount types) | None (DR-CYPI-06 placeholder, Cypher-Input line 134) | - | Actual test devices/packages and footprints must be selected and qualified before capture; final production winner after tests |
| Addressable pixel (K4) | SK6812MINI-E datasheet only | `design/Datasheets` | Actual test device/package and footprint must be selected and qualified before capture; final production winner after tests |
| PWM controller (K5) | PCA9685 datasheet only | `design/Datasheets` | Actual test device/package and footprint must be selected and qualified before capture; final production winner after tests |
| Bar displays | None | - | Actual test device/package and footprint must be selected and qualified before capture; DIP-20 remains provisional until then; final production selection after tests |
| 1x3, 1x2, 6x3 headers and shunts | None (nearest 2.54 mm: `PH1-05-UA` line 128, `RS1-05-G` line 118) | - | Generic 2.54 mm; part chosen at capture |
| Banana jacks | None | - | Generic; owner stock |
| Test points | Bare copper loop pattern (Cypher TP1-TP12) | - | Pattern only |
| Six-bit display LED (historical) | `150060VS75000` | line 138 | Withdrawn from the PoC display |

Entry 40 reports owner-held symbol, footprint and 3D downloads for the proposed T521 and specified
non-GP QTS. Their location is unstated and they were not searched for or inspected. Before any later
authorized import, review the actual assets against datasheets and apply the NONARY synchronized
symbol/description, footprint and 3D-model completeness rules. No library/model import occurs here.

## 8. Layout inputs

### 8.1 Stackup and faces

| Input | Application [D/P] |
| :--- | :--- |
| Stackup | GRS 4-layer baseline: L1 signal/components, L2 solid GND, L3 power, L4 signal; 2oz outer, 1oz inner (`design/Production/JLCPCB_Manufacturing.md` lines 52-58) |
| L1 versus L4 (Item 44, closed) | Same copper and fabrication. Two real differences: L1 is referenced to the solid GND plane L2 and L4 to the L3 power pour (GRS lines 88-91), so USB D+/D- and JTAG run on L1; machine SMT assembly is on L1 only (GRS lines 69, 95) |
| Assembly | Machine SMD on L1 including sockets/reverse LEDs; hand-fitted L4 switches, lenses, displays, headers, wake/RV1/banana and selected top-mount LEDs. No assumed THT lead route through these switches |
| CI | 90 ohm USB pair per the fab stackup; low-stub probe pads only |
| `3V3_ENIG` | Surface trace at least 0.80 mm plus power pour; one VCC for all module banks |
| Ground | Continuous L2; no cuts for measurement |
| Decoupling | Entry bank at the hub (R5.6); per-IC bypass on the carrier; MAX10 bypass on the module |

### 8.2 Size and placement assumptions

| Parameter | Value [C/P] |
| :--- | :--- |
| Normal-key-only 3 x 4 comparison region | At the 19.25 mm centre-spacing lower bound: centre spans 38.50 x 57.75 mm; nominal cap envelope 56.75 x 76.00 mm, before tolerance/margins. Not the wide-key R-A envelope |
| Three such normal-key-only regions side by side | 3 x 56.75 + 2 x 1 = 172.25 mm nominal cap-envelope width, 76.00 mm depth; includes only the minimum two inter-region cap gaps, not fixture lanes/tolerances. Actual Space/Enter/Shift envelopes must be placed separately |
| Lens field | 16 sites in 4 x 4 at 19.05 mm = 76.2 x 76.2 mm (pitch may change to suit the lightboard) |
| Bias headers | 95 (91 pull-select + 4 DEV) x about 71 mm^2 = about 6745 mm^2 (about 82 x 82 mm); about 4.9k mm^2 compact (R4.3) |
| Strap headers | 6x3 code block about 8 x 16 mm; 6 ID 1x3 headers |
| Entry star / debounce set | Five 10 uF star positions with centre-package access; R-B adds 12 dual gates, timing/bias/bypass and 36 control headers. Exact areas await selected packages; no external damping-leg allocation |
| Displays | DIP-20 body about 25 x 10 mm each, at the right edge of I and O |
| Whole board | W = W_I + W_H + W_U + W_PJ + margins; H = H_I + H_O + module lane + margins (formula; outline from the module drawing) |

The 3 x 4 regions remain illumination-comparison capacity, not a copy of the full keyboard.
The key-region estimates above apply Entry 35's nominal body size plus the separate Entry 32 gap;
they are not an approved footprint array, whole-board size or final pitch. The lens field is a
separate optical experiment; its provisional 19.05 mm spacing is not a keycap conversion.

#### 8.2.1 Derived Layout Checks

Keep actual Space width 117.9-118.0 mm and Enter width 42.0 mm, their measured depths and their
socket offsets from R5.5.2. Unit estimates do not replace them. Place the selected Enter's two
switch centres at cap centre X +/-11.9 mm, Y unchanged; its middle socket stays unused.
Apply the >=1 mm neighbouring-cap clearance to the cap outlines, not to the switches inside one cap.
Engineering must add a tolerance allowance and reconcile the rough staggered rows/wide-key
envelopes before capture/layout; no new final mechanical or PCB coordinates are approved here.

#### 8.2.2 Received KLE Source and Initial 18.25 mm Conversion

Source: [enigma-ng-keyboard.json](enigma-ng-keyboard.json), with the unchanged owner
[PNG](enigma-ng-keyboard.png), Entries 31-35. It contains four rows, 42 non-decorative keys
and one decorative SHIFT indicator. That indicator adds no input or automatically approved hardware.
Normal letter keys are 1 x 1. Preserve all explicit widths/heights, row offsets and the original
JSON/PNG; editor switch presets are not component or footprint approval.

For this rough source only, `x_mm = x_U * 18.25`, `y_mm = y_U * 18.25`,
`width_mm = w_U * 18.25`, `depth_mm = h_U * 18.25`.
Coordinates below are nominal top-left positions in the source's view, +X right/+Y down,
**before clearance adjustment**. Digits reflect arithmetic, not measurement precision.

| Key | X (U) | Y (U) | Width (U) | Depth (U) | X (mm) | Y (mm) | Width estimate (mm) | Depth estimate (mm) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Space (`------`) | 0.85 | 3 | 6.25 | 1 | 15.5125 | 54.75 | 114.0625 | 18.25 |
| Enter | 7.1 | 3 | 2.5 | 1 | 129.575 | 54.75 | 45.625 | 18.25 |
| Left Shift | 0 | 2 | 1.25 | 1 | 0 | 36.5 | 22.8125 | 18.25 |
| Right Shift | 8.25 | 2 | 2 | 1 | 150.5625 | 36.5 | 36.5 | 18.25 |
| Keypad 0 | 11.75 | 3 | 2 | 1 | 214.4375 | 54.75 | 36.5 | 18.25 |
| Keypad + | 13.75 | 1 | 1 | 2 | 250.9375 | 18.25 | 18.25 | 36.5 |

Non-decorative source bounds are X = 0..14.75 U and Y = 0..4 U: nominal
269.1875 x 73.00 mm under this conversion, **not** PCB/enclosure bounds or a gap-qualified layout.
For a nominal cell, its centre is `(x_U + w_U/2, y_U + h_U/2) * 18.25`; socket positions
follow actual cap data instead of assuming every socket lies at that cell centre.
The measured Space is wider than its 114.0625 mm estimate, and Enter narrower than its
45.625 mm estimate. Preserve both source values and measured envelopes when deriving positions.
The Shift rows above likewise describe the **unchanged original source**: 22.8125/36.5 mm estimates,
not the actual left/right widths **23.0/32.5 mm** supplied in Entry 36. Each has one centred socket.
The separate [clearance preview](enigma-ng-keyboard-clearance-preview.json) uses the measured widths,
with nominal 18.25 mm depth and compensated relative offsets that retain its top-left positions.
It is a nominal visual aid, not a footprint or physical-fit qualification.
Touching 1U cells scaled this way have zero nominal body gap; conversion alone cannot meet
the 1 mm requirement. Adjust derived positions and check R5.5.3, rather than silently using
19.25 mm as the unit multiplier or claiming that one global multiplier qualifies all wide keys.

For example, if Space and Enter are centred on their initial KLE cell centres, their horizontal
separation is 152.3875 - 72.54375 = 79.84375 mm. Their measured widths require
(118.0 + 42.0)/2 + 1 = **81.0 mm minimum centre separation before tolerance allowance**,
using the upper Space width. Thus those unadjusted centres fail the clearance check; deriving
greater separation is engineering work, not an owner decision or an approved final placement.

### 8.3 Placement and isolation rules

- Floorplan (accepted, Entry 15): O top-left, I bottom-left, U right, P/J far right, H on the O/I
  boundary.
- **Both modules rotated (E19 Item 40) and FPGA-up (E21):** each module mounts FPGA-up with its
  QSS sockets on module L4. The carrier view is module page 1 turned 90 deg clockwise, pin-1 dot
  top-right, with no mirroring. J1 (power and JTAG) faces right toward P/J, so power enters from
  the right; J2 faces up (Output-facing, toward O); J3 faces down (Input-facing, toward I); J4
  faces left (Input overflow). U uses the same orientation. Module L1 test pads stay reachable with the module fitted (FPGA up; module R5 (Entry 21
  update)).
- **Footprint angles (module R5 Section 18, CR-13):** carrier QTS angles are specified in the unrotated module datum:
  J1/J4 at 0 deg, J2/J3 at 270 deg; rotate the entire mating block 90 deg clockwise for this carrier view. Never turn a footprint 180 deg: contact n would then meet
  module contact 51-n.
- Carrier footprints mate the module per module R5 Sections 18 and 21. Contacts
  the module defines as 3V3 or GND go straight to the planes (E19 #16-#17, M-3). No configuration
  contacts (module Round 5), so nothing for them on the carrier (R2.2). Corner standoffs on the
  carrier at the module corner holes, 5.00 mm to match the 5.00 mm mated stack (module R5 Section 16).
- **Under the module (Section 16, CR-13):** carrier parts inside the module outline 4.4 mm tall or
  less; no jumpered pin headers under the module and nothing under the connector bodies.
- **Connectors (Entry 27; module R5 Section 17):** retain -A on every half.
  Module J1/J2/J3/J4 are `QSS-025-01-L-D-A-GP-K`, retaining all four receiving-hole options.
  Carrier J1 only is `QTS-025-01-L-D-A-GP-K-TR` (two posts); J2/J3/J4 are
  `QTS-025-01-L-D-A-K-TR`. On this two-module PoC that is 2 guided QTS + 6 non-GP QTS,
  mating 8 GP QSS. J1 stays J1 when rotated: it is physically RIGHT here, not the upper edge.
- **Tolerance work:** -A locates each connector to its own PCB; -GP assists board-to-board mating.
  Use the common module CAD datum and accumulated connector/board/reflow/standoff tolerance budget.
  All four interfaces remain tolerance-critical. Mate parallel/unpowered; seat before tightening;
  never use screws to force engagement. Mixed GP-QSS/non-GP-QTS and the full four-way arrangement
  need Samtec confirmation; the old numerical one-guide rejection is not accepted evidence.

- Clock contacts: carrier oscillator footprint beside J2 CLK0/CLK1 (positions 20-21), the contacts
  nearest the FPGA clock pins (M-12; R6.1).
- **JTAG routing:** TCK and TMS from the buffer as a star, with each branch's position (TCK 0 ohm,
  TMS 33 ohm series) within a few mm of the buffer output, where the branches start, and the TCK RC
  on each module at its TCK pin (R5.11); TDO 22 ohm series on each module at its TDO pin (module R5
  Item M3-2), nothing on the carrier; TMS never routed beside TDI;
  the U -> H TDO/TDI hop and the TDO return run on L1 over solid GND with GND guard traces or
  stitched GND on both sides (E19 module-diagram note).
- `ENC_ACTIVE_N`: one short trace H -> U with its TP and bias header at the H/U boundary.
- Theme nets: star from U to I (12) and to O (12); I and O selections stay local.
- Lens field with its P-FETs and level shifters beside each lens; expander and muxes between the
  lens field and H; code header and Output display at the right edge of O; Input display at the
  right edge of I.
- Five-capacitor entry star, protection and banana jacks remain together at P with normal startup/
  ripple/load probes. Only the centre is KO-CAP; mark polarity and preserve intentional hand access.
  Keep timer/wake, R-B timing nodes and USB/JTAG away from LED/regulator current loops.

- Micro-B receptacle at the right board edge in J, on L1 (R5.7).
- **Pull-select headers (95):** in rows outside each module outline, at least 3 mm clear of it,
  never under a module: about 8.5 mm tall with a shunt fitted [G], far above the 4.4 mm
  under-module limit (module R5 Section 16). Rows follow the module edge that carries the net,
  in test-point order, outside keycap and lens envelopes. `CLK_OPT` and `DIMMER_PWM_N_PIN` headers
  within 10 mm of their contact.
- Per-key LED columns per R5.4, south of each switch, clear of the socket on L1.
- Keycap placement uses R5.5.2's measured offsets/selected two-outer-switch Enter and R5.5.3's
  separate >=1 mm worst-case inter-key gap. R8.2.2 is an initial conversion, not qualified placement.

## 9. Decision Register

### 9.1 Closed / Applied Owner Inputs

| Subject | Applied state |
| :--- | :--- |
| Star and scope | Five equal 10 uF positions, centre only KO-CAP; ordinary lab startup/ripple/load steps, no added damping network |
| SRC-01 / SRC-09 owner data | Entry 39 supplies exact capacitor and black/red socket candidates, local PDFs and all supplier codes; source questions answered, conditional qualification in R5.6.1/R5.6.4 |
| Entry 40 sourcing | T521 replacement/codes received and **selection confirmed by the owner 2026-12-20** (CL9 Section 3); SRC-05 exact QTS supplier codes answered. Downloaded CAD assets reported but uninspected; accepted inventory addition left unchanged |
| Protection and output network (2026-12-20) | TPS757 output-network targets and SRC-14 bypass targets issued (R5.6.3); input-protection path qualified with a 2.0 A numeric bench-current limit (R5.6.4); bench stability/ringing verification remains a gate |
| JTAG entry and I2C provisions (2026-12-20/21) | USB-Blaster 10-pin header is the JTAG entry point feeding the USM first; **pin map frozen 2026-12-21** from the local Blaster user guide (R5.7.1); **break-off-tab provision chosen 2026-12-21** (owner idea): source A = on-board FT232H with tab intact (default), source B = Blaster into the in-line header after the break; USM I2C test pair on module J1-45/J1-47 spares with a 2x6 IDC box header and ribbon to the Pi GPIO header, FPGA always SLAVE and the Raspberry Pi Test Controller MASTER, control mechanism deferred to a future owner discussion (R2.3, R4.3, R6.2); all new header GND pins connect directly to the GND pours |
| Protection population (2026-12-21) | **REJECTED: no protection components on this board - do NOT add; not a missing or deferred item** (colour-coded leads, 3-board MOQ quantity, lab-supply limit; R5.6.4) |
| Socket population | Owner hand-fits both large THT jacks after delivery; excluded from fabricator assembly; both JLCPCB jack codes require pre-order, Mouser Not Available |
| Resistor and USB sourcing | 22 ohm, 68 ohm and Micro-B exact supplier confirmations closed; README confirmed table |
| Connectors | -A everywhere, all module GP QSS; proposal one guided carrier J1, other three non-GP |
| Switch OA-1 | Complete approximate measurements; optional peg holes deliberately retained; column-3 reverse-mount fallback |
| Multi-switch keys | Parallel contacts to one node/input per key, Space/Enter R-A only; no extra contact inputs |
| Space / Enter | Entries 30-33 geometry recorded; rectangular Enter uses exactly two active outer switches at 23.8 mm centres, centre unused; physical qualification remains open |
| Shift / PH-1 | Entry 36 answered: left 23.0 mm, right 32.5 mm, ONE centred switch socket each; common nominal depth 18.25 mm; existing one input per Shift, fit qualification still open |
| Keycap scope | Current on-hand caps for PoC/initial Enigma-NG; stabilizer-based variants future only; common 10.65 mm height reference, not a 2-D blocker |
| KLE and clearance | Source received and preserved; 18.25 mm per unit for dimensions/initial coordinates; explicit multi-unit sizes retained; >=1 mm physical edge gap separately checked with tolerances |
| Debounce | Option on the existing R-B set; per-key RAW OR CONDITIONED into same input, three coordinated selectors |
| Preserved board | Two identical modules; HID 88/USM 22 functional I/O of 90; 95 baseline bias/DEV headers; active-low PoC test I/O |
| Firmware | Owner authors code mapping, Shift/activity, wake/timeout, debounce comparison and events; no convenience generator/LED |
| Scope | Discussion only; no production edits, capture or layout authorization; TEMPEST deferred |

### 9.2 Still Open, by Responsibility

| Category | Remaining work | Location |
| :--- | :--- | :--- |
| Owner source data | Current SRC-01/SRC-05/SRC-09 identity/data/code questions answered by Entries 39-40; no missing owner-held sourcing-code input | CL9; README source register |
| Owner selection confirmation | CLOSED 2026-12-20: owner confirmed `T521B106M016ATE100` for SRC-01; bench deferrals tracked in the bench test plan | CL9 Section 3; R5.6.1 |
| Engineering/vendor | Tolerance-aware cap placement and physical travel/support checks; exact package/pad maps, mixed connector mating/tolerances, bench verification of the issued output-network targets, debounce parameters, electrical/LED interfaces and current/thermal sizing | R5-R8; module R5 open questions |
| Post-test owner choices | Lighting winner, brightness/range, final debounce preference and optical mounting | G4; no fabricated result |
| Later production fold-in | Received KLE JSON/PNG plus actual cap data and qualified derived positions; not a missing file request | Entries 30-36; R8.2.2 |

## 10. Gates and Handoff

| Stage | Required evidence / authority |
| :--- | :--- |
| Current discussion review | Focused R9 applies Entries 30-36 plus Entries 39-40 source qualification; owner review pending. Earlier coordinator checks covered R5/R8, not new R9 hardware qualification |
| G2 capture preparation | Actual component selections/datasheets/qualified footprints; engineered cap placement/physical fit using received Space/Enter/Shift data; module vendor evidence; complete regulator/protection and logic-interface checks; no invented completion |
| Capture/layout authorization | Separate explicit owner instruction; this revision does not grant it |
| G3 layout | Contact orientation, assembly stack/tolerances, >=1 mm worst-case neighbouring-cap gap, rail/JTAG/USB routing, aperture/clearance, probe/selector access and DFM |
| Manual testing, G4 | Build and safe setup later; Entry 27 plan in R5.13 plus normal rail/lighting comparisons; record results, not promises |
| Production fold-in | Owner selects results and approves separate changes/DECs; use received KLE source, measured cap geometry and qualified derived layout |

The proposal is coherent for review despite outstanding sourcing and engineering qualification.
These remain real capture gates. Handoff includes the entire R-B set and selector truth table, not a
second region, new GPIO or a hot-plug qualification campaign.

## 11. Deferred Close-Out

No production changes or DECs are created. The README close-out register carries:

- Production R50 22-versus-220-ohm value/footprint correction and ERJ thick-film wording.
- Power_Module C23 timing-versus-LDO-stability-capacitor conflict; do not copy it as a qualified network.
- RFC 4648 + and / correction through a separate later DEC, without editing the sealed DEC.
- Tested LED/optical/driver, power/bias/JTAG/debounce and module decisions; production cap-policy wording
  only if a later production choice requires it.
- Actual switch variant and keycap/keyboard-tool geometry fold-in; no present production MPN change.
- TEMPEST T-1 through T-9 remains informational/deferred.

## 12. Inputs Still Needed

| Input | Needed when / disposition |
| :--- | :--- |
| Owner source information | Current source-code/data questions answered: SRC-01/SRC-09 in Entry 39, proposed T521 and SRC-05 codes in Entry 40 |
| Owner selection confirmation | CLOSED 2026-12-20: `T521B106M016ATE100` confirmed for SRC-01; T520 NRND history/codes retained |
| USB-Blaster pin map | CLOSED 2026-12-21: frozen from the local Blaster user guide (R5.7.1) |
| Protection population decision | CLOSED 2026-12-21: option (c), remove all; residual risk accepted with recorded mitigations (R5.6.4) |
| Engineering sourcing work | README SRC register: derive remaining targets and qualify proposed test parts before capture; later owner part approvals are not requests to perform engineering calculations |
| Manufacturer/local evidence | Module mating/package data and remaining selected-component evidence before approval/capture; Entry 39 capacitor/jack PDFs and gap-filled Markdown now local, with jack-data omissions explicitly identified |
| Physical/layout qualification | Actual Space/Enter/Shift support, seating/travel/return and tolerance-aware inter-key gaps; cap inputs and KLE source received, not missing owner data |

OA-1, PH-1 Shift measurements/centred sockets, optional peg holes, Space/Enter measurements,
the two-outer-switch Enter choice, common height,
KLE files, nominal 1U basis and confirmed resistor/USB codes are not open questions.
Entries 39-40 capacitor/jack identities, local datasheets and capacitor/QTS supplier codes are received.
T521 selection was confirmed by the owner 2026-12-20 and the USB-Blaster pin map was frozen
2026-12-21 from the local user guide (R5.7.1); normal bench verification, uninspected CAD review,
mixed connector fit and socket current/fit qualification remain engineering work. The input-
protection population was decided 2026-12-21: no protection on the PoC board (R5.6.4).
Only scoped discussion artifacts change; historical rounds and production files remain untouched.
