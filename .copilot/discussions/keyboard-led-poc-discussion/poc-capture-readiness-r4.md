# Keyboard and LED PoC - Capture Readiness, Round 4

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-30  
**Status:** Proposal data package; capture/layout not authorized  
**Scope:** Traceability, working interfaces, inter-module nets, options, probes, pin demand and handoff gates.

> PROPOSAL ONLY. Self-contained successor to `poc-capture-readiness-r3.md`, which stays unchanged.
> Read with `options-analysis-r3.md` and `clarifications-r4.md`. No FPGA or module pin numbers,
> component RefDes, schematic, PCB, BOM or production change is assigned by this document. Gaps
> marked [U] are not approvals to guess during capture.

Evidence: [O] owner Entries 1-17 (Entry 18 informational); [D] local design/library/non-MAX10
datasheet; [M] local MAX10 markdown `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`;
[C] stated-assumption calculation; [P] proposal; [U] unverified.
G1 = before concept approval; G2 = before capture; G3 = during layout; G4 = measured on PoC.
Requirement, option and probe IDs below are documentation identifiers, not RefDes.
"Module" means the MAX10 Encoder_Module of Entry 15. The PoC carries two identical modules: the
USM module at section U and the HID module at location H. Module pin numbers are not assigned here.

## What changed since r3

Location prefixes: R = this document, C = `options-analysis-r3.md`, K = `clarifications-r4.md`.

| Ref | Change applied in r4 | r4 section |
| :--- | :--- | :--- |
| E15 floorplan | Round 3 partition accepted (O top-left, I bottom-left, U right, P/J far-right). No change needed | R2, R7 |
| E15 timeout | Illumination timeout is USM MAX10 firmware. OPT-TIMEOUT becomes firmware-only; no timeout hardware | R3, R8 |
| E15 activity link | HID-to-USM activity link is required, not a reserve; named `ENC_ACTIVE_N` (E17 item 11) | R2.1, R2.3 |
| E15 wake | Wake button on the USM; a key press that sends no ENC_DATA, like Space/Enter. r3 already placed it on U; no hardware change needed | R2.2, R6 |
| E15 module | U and H become Encoder_Module sites, not bare MAX10 devices; bypass capacitors on the module; native configuration pins module-local | R2, R5, R6, R7 |
| E15 NC rule | Carrier connects only the module pins a PoC test needs; unused pins NC unless they must not float | R5.1 |
| E16 item 15 | Samtec QTS/QSS module connectors on the PoC; production documents keep DF40C until close-out | R6.1, R10 |
| E16 item 19 | Any oscillator sits on the carrier; default none (internal oscillator, item 32) | R5.1, R6.1 |
| E16 item 23 | Module is role-agnostic; the carrier chooses any ID pins. PoC default: no ID straps (K item 46) | R5.1 |
| E16 item 26 | HID module rotated 90 degrees clockwise: power/JTAG side faces P/J; clear Output side and Input side | R7 |
| E16 item 30 | Local MAX10 markdown adopted as [M] evidence; E144 pins only | All |
| E17 item 1 | Option (a): one input bank per illumination option. Space/Enter use the standard theme circuit with no per-option duplication. Output: single O1 lens set showing all themes from the owner 6-bit value shown on the binary LED bank | R3, R5, R7 |
| E17 item 2 | Option (b) plus a per-pin 1x3 2.54 mm bias header (pull-up / pull-down / none) | R3, R4, R7; K1.2 |
| E17 item 3 | Option (a): active-low applies only to user I/O allocated to PoC tests; all other control signals follow their role standard | R1, R2 |
| E17 item 4 | Store = copy of the per-board GRS entry bulk bank, not the Power Module UPS. Centre tantalum not found (K item 38) | R3, R6, R7; K1.3 |
| E17 item 5 | MIC1555 1-99% accepted for the PoC only; narrowing (about 15-70%) after test; large pads kept | R3, R6, R8 |
| E17 item 6 | Agreed: L1 = assembled face. r3 "assembly exception" withdrawn; user-face items listed (K items 41, 43) | R7; K1.4 |
| E17 item 7 | MAX II and old Encoder_Module specs ignored; production pin-preservation rule dropped | R1, R5 |
| E17 item 8 | Section B heading elaborated; item 8 (test stimuli) still open | K1.1, K item 8 |
| E17 items 9, 10 | Elaborated; defaults unchanged; firmware only | K items 9, 10 |
| E17 item 11 | `ENC_ACTIVE_N` H -> U, meaning per owner firmware; full inter-module net list added | R2.3 |
| E17 item 12 | PoC link break = 2-pin jumper at the HID/USM boundary probe; module links = 0 ohm parts | R2.3, R3 |
| E17 item 13 | Wake confirmed. No change needed | R2.2 |
| E17 items 16-18, 21, 22 | Module-side items, tracked in the module folder. Carrier gets no nCONFIG/nSTATUS/CONF_DONE; JTAGEN set by a module 0 ohm part | R2.2, R10 |
| E17 item 20 | One VCC = `3V3_ENIG` for all module banks | R2.1, R5.1 |
| E17 item 24 | Module exposes all pins; carrier still connects only the required ones | R5.1 |
| E17 item 25 | Two identical Encoder_Modules (USM, HID) | R5, R6, R7 |
| E17 item 27 | Several DECs possible at close-out; candidates listed, none created | R10 |
| E17 item 28 | Other family densities: no change needed for the PoC | R5.1 |
| E17 item 29 | Module tracked separately; cross-referenced by path only | R10 |
| E17 item 30 | Missing MAX10 document list given | K item 30 |
| E17 item 31 | Samtec KiCad symbols, footprints and 3D models verified present | R6.1 |
| E17 item 33 | Option-circuit parts mapped to existing BOM MPNs; switch measurement list issued | R6.1; K item 33 |
| Item 32 | Closed: internal oscillator 55/82/116 MHz [M] | R5.1 |
| E18 | TEMPEST readiness is informational (Quinn briefing); no PoC change | R10 |

## 1. Requirement traceability

The owner log, not obsolete earlier alternatives, controls. Home prefixes as above.

| Entry | Working requirement ID | Requirement / disposition | Home |
| :--- | :--- | :--- | :--- |
| 1 | POC-MECH | South key LED; reported geometry [U]; inspect local footprint without editing it; switch measurements K item 33 | C7; R6/7/11 |
| 1 | POC-PINPRESERVE | Superseded by Entry 17 item 7: MAX II and old Encoder_Module pin maps ignored; Entry 15 NC rule applies | R5 |
| 1 | POC-FIXTURE | Cypher JTAG, banana/USB, six binary LEDs, bulk store near banana input (now the GRS entry bank copy) | C7/10; R2/3/8 |
| 2 | POC-MEASURE | Worst-case light-path capability, dim-but-legible default/battery, intentional dimmer off allowed | C3/7/10/11; R3/4 |
| 3 | POC-OPTIONS | MAX10 10M04SC E144 (now on the Encoder_Module), numpad-sized option areas, local LED-rail option, GRS stackup; no HID TEMPEST requirement | C7/9; R5-8 |
| 3/4/5 | POC-SUPPLY | Entry 4 supersedes USB power wish; Entry 5 sets nominal 5 V and stable local `3V3_ENIG` | C9/10; R2/6 |
| 4 | POC-THEME | Four RGB triplets, pair selection and per-key mux; final-case Output selection; JTAG themes | C5/6; R2/5 |
| 5 | POC-BATTERY | Low-but-legible default, dim not off; timeout now USM firmware (Entry 15), non-cipher wake | C3/6/11; R3/8 |
| 4/5 | POC-RETURNS | Space/Enter to USM, Output case from final result, not keyboard Shift | C5/6; R2/5/10 |
| 5 | POC-TAPS | Two TAPs: USM module then HID module; latter represents Input -> Output logical roles | C3/9/10; R2/5/10 |
| 6 | POC-MUX | Explicit two pair muxes, separate LED drive, unused fourth bit unless qualified simpler approach | C5/7; R3/5/6 |
| 6/9 | POC-SEMANTICS | Earlier binary-character description narrowed by Entry 9: numerical values/FPGA internals excluded | C5; R8/10 |
| 7/8 | POC-ALPHABET | Official base64 symbols `+` and `/`; no shifted cipher character, independent of later global colour rule | C5/12; R10 |
| 8 | POC-CLOSEOUT | Symbol correction deferred to final PoC close-out with independent append-only DEC amendment | C12; R10 |
| 9 | POC-POLARITY | Active-low for PoC-test user I/O only (Entry 17 item 3); internal weak pull-ups plus per-pin bias header (item 2); role standard elsewhere | C5/7/9; R2/3/8 |
| 9 | POC-PARTITION | O top-left, I bottom-left, U right, P/J far-right, shared HID boundary placement; accepted by Entry 15 | C4; R2/4/7 |
| 9 | POC-LOCAL | HID-local selections, no selected-bus or driver-loop sharing | C4/5; R2/5 |
| 9 | POC-SHIFT | One logical Shift, one shared C1/C4 mux output | C5/7; R5 |
| 9 | POC-DIMMER | MIC1555 1-99% on the PoC (Entry 17 item 5), sensible default, large replaceable range passives; narrowing after test | C6; R3/6/8 |
| 9 | POC-SCOPE | Numerical ENC_DATA / encryption / FPGA internals excluded; right colour at right key/lens | C3/5/11; R8/9 |
| 9 | POC-TESTDOC | Every boundary trace/rail/GND probed; many options with execution/result documentation | C4/10/11; R2-4/9 |
| 9/10 | POC-OLD-EXCEPTION | Baseline-only shifted-invalid and Space/Enter rules superseded by Entry 12 | C2/5; not implemented |
| 10 | POC-AUTH | Proposal work only; capture/layout need separate authority | C1/12; R9 |
| 11 | POC-START | Dark-first versus lit-first comparison, now by per-pin bias header (Entry 17 item 2); driver polarity distinguished from pull timing | C5/7/8; R3/8 |
| 12 | POC-UNIFORM | Digits, symbols, Space/Enter same C1/C2 -> C3/C4 mapping as letters | C5 table; R5/10 |
| 12 | POC-WAKE | Plain unlit tactile wake, no colour mux, no cipher data | C6; R2/3/5/6 |
| 13 | POC-DEBOUNCE | Debounce component; USM MAX10 input; timeout in USM firmware | C6; R3/5/6/8 |
| 13 | POC-CONFIRM | Confirms Entry 12 reading; no shifted-invalid colour question remains | C3/5; R8 |
| 14 | POC-READY | Consolidated proposal and readiness package; separate confirmation/capture/layout authority | C1/12; R8/9/11 |
| 14 | POC-CHECKPOINT | Coordinator prepares checkpoints; not a write in this task | R9 |
| 15 | POC-TIMEOUT-FW | Illumination timeout in USM MAX10 firmware; dim-not-off default (Entry 5); duration and dim/off are firmware settings | R3/8; K item 14 |
| 15 | POC-ACTIVITY-LINK | Required HID -> USM activity link with boundary probe and active-low level | R2.1/2.3 |
| 15 | POC-WAKE-KEY | Wake press on the USM sends no ENC_DATA, like Space/Enter; hardware debounce unchanged | R2.2/6 |
| 15 | POC-MODULE | U and H implemented as MAX10 Encoder_Modules (FPGA plus passives, bypass capacitors on module) | R5/6/7 |
| 15 | POC-NC | Only required module pins connected on the carrier; unused pins NC unless they must not float | R5.1 |
| 16 | POC-SAMTEC | Samtec module connectors (item 15) | R6.1/7 |
| 16 | POC-CLOCKS | Oscillators, if any, on the carrier (item 19); default none | R5.1/6.1 |
| 16 | POC-GENERIC | Role-agnostic module; carrier chooses any ID pins (item 23) | R5.1; K item 46 |
| 16 | POC-ROTATE | HID module rotated 90 degrees: power side to board power input, clear I and O sides (item 26) | R7 |
| 16/17 | POC-MAX10DATA | Local MAX10 markdown accepted; E144 only; missing documents listed (items 30) | R6.1; K item 30 |
| 17 | POC-CAPACITY | Item 1 option (a): input bank per option; standard Space/Enter; single 6-bit Output lens set | R3/5/7 |
| 17 | POC-BIAS | Item 2 option (b) with per-pin pull-up / pull-down / none header | R3/4/7; K1.2 |
| 17 | POC-ACTIVE-SCOPE | Item 3 option (a): active-low limited to PoC-test user I/O | R2 |
| 17 | POC-STORE | Item 4: copy of the per-board GRS power-entry bulk bank | R3/6/7; K1.3 |
| 17 | POC-RANGE | Item 5: full 1-99% on the PoC; expected settle about 15-70% | R3/8 |
| 17 | POC-L1 | Item 6: L1 = assembled face, whatever the in-use orientation | R7; K1.4 |
| 17 | POC-NOMAXII | Item 7: ignore MAX II and old Encoder_Module specifications | R5 |
| 17 | POC-ENC-ACTIVE | Item 11: activity net `ENC_ACTIVE_N`, meaning per owner firmware | R2.3 |
| 17 | POC-LINKBREAK | Item 12: jumper on the PoC; 0 ohm part on the module | R2.3/3 |
| 17 | POC-WAKE-CONFIRM | Item 13: wake re-activates illumination after timeout, in USM firmware | R2.2 |
| 17 | POC-VCC | Item 20: single VCC, `3V3_ENIG`, for all module banks | R2.1/5.1 |
| 17 | POC-EXPOSE | Item 24: module exposes all pins | R5.1 |
| 17 | POC-TWOMODULES | Item 25: two identical modules on the PoC | R5/6/7 |
| 17 | POC-MULTIDEC | Item 27: possibly several DECs at close-out | R10 |
| 17 | POC-TRACK | Item 29: module tracked in its own folder | R10 |
| 17 | POC-PARTS | Item 33: reuse existing BOM parts; switch measured by owner; no keycap data | R6.1; K item 33 |

Entries 1-14 are retained only where not superseded. No winner/current/range choice is requested
before testing merely because an earlier analysis asked for one.

## 2. Signal and net index

### 2.1 Naming and exhaustive expansion rule

Sections: P Power, J JTAG, U USM (USM module site), I Input, O Output, H HID module site.
H is a component destination on the O/I boundary, not a sixth section. Application assertion and
PWM names end `_N`. Per Entry 17 item 3 the active-low rule covers only the user I/O allocated to
PoC tests. JTAG, USB, analog, power and role-standard control signals follow their own standard
implementation and intentionally do not end `_N` unless that standard does.

Every set row is a **definition of individual nets**, not one bus test point. Expand all Cartesian
members for capture. `TP-<boundary>-<net>` is a unique documented probe ID, not a component RefDes.
Additional physical entry/exit on a routed net adds suffix `-X1`, `-X2`, etc.; no crossing can be
left unlisted because it was an intermediate routing passage. Rails keep canonical `3V3_ENIG`;
branch suffixes below distinguish measurement locations and do not rename production rails.

| Working net / members | Source -> destination; direction | Active level; default/idle | Probe ID / expansion | Production equivalent / deviation |
| :--- | :--- | :--- | :--- | :--- |
| `THEME_C{1,2,3,4}_{R,G,B}_N` | U -> I (all 12) and independently U -> O (C2/C4 members only, 6) [P]; out | LOW PWM; HIGH off-command; weak pull-up during configuration 7/12/34 kohm [M] or bias header; ramp [U] | `TP-UI-Cn-x-N` (12), `TP-UO-C{2,4}-x-N` (6) [C] | [D] RED/GREEN/BLUE_DRIVE_n_N; [O] PoC omits four illumination lines; O set per K item 35 |
| `SPACE_N` | I switch (region R-A only) -> U; in; same raw node feeds I-local key mux | LOW press; released HIGH via U internal pull-up or bias header | `TP-IU-SPACE-N` | [O/P] USM return; standard theme circuit, no per-option duplication (Entry 17 item 1) |
| `ENTER_N` | I switch (region R-A only) -> U; in; same raw node feeds I-local key mux | LOW press; released HIGH via U internal pull-up or bias header | `TP-IU-ENTER-N` | [O/P] USM return; standard theme circuit, no per-option duplication (Entry 17 item 1) |
| `ENC_ACTIVE_N` | H module -> U module; out at H, in at U | LOW asserted, meaning per owner firmware (K item 9); idle HIGH via U internal pull-up or bias header | `TP-HU-ENC-ACTIVE-N`; jumper OPT-LINK-ACTIVE at that probe | [O] Entries 15/17 item 11; replaces r3 `ACTIVITY_N` reserve; production mapping K item 39 |
| `JTAG_TCK` | J buffered source -> U and H; clock | Protocol, not active-low; production idle pull-down | `TP-JU-TCK`, `TP-JH-TCK` | [D] Cypher TCK; extra PoC branch isolation |
| `JTAG_TMS` | J buffered source -> U and H; control protocol | Protocol; production idle pull-up exception | `TP-JU-TMS`, `TP-JH-TMS` | [D] Cypher TMS; do not invert |
| `JTAG_TDI_USM` | J -> U; out/in | Serial data; idle per bridge/test setting [U] | `TP-JU-TDI` | [P] new first TAP versus production USM pass-through |
| `JTAG_USM_TDO_HID_TDI` | U -> H; serial hop | Serial data; tri-state/unpowered handling per qualified device data [U] | `TP-UH-TDO-TDI` | [P] one merged HID TAP, not Input -> Output TAP hop |
| `JTAG_HID_TDO_RETURN` | H -> J; out/in | Serial data; no forced idle value assumed | `TP-HJ-TDO-RETURN` | [D] hub TDO return; extra PoC isolation |
| Native configuration set per module (nCONFIG, nSTATUS, CONF_DONE, CONFIG_SEL, JTAGEN) | Module-local; not routed to the carrier (Entry 17 item 18) | Native polarity and bias on the module; JTAGEN by module 0 ohm part | None on the carrier; module test pads per module folder | [P] removes r3 `USM/HID_CONFIG_ACCESS` sets and their `TP-JU/JH-CFG` probes |
| `5V_MAIN` to I/O | P -> I and P -> O; supply | +5 V nominal [O]; initially discharged/zero not guaranteed | `TP-PI-5V`, `TP-PO-5V` before/after branch shunt | [D] HID local 5V feed; independently metered [P] |
| `3V3_ENIG` to U/I/O/J/H | P -> each named destination; supply; the single VCC for all banks of each module (Entry 17 item 20) | +3.3 V nominal [O]; ramp/operating envelope C9 | `TP-PU-3V3`, `TP-PI-3V3`, `TP-PO-3V3`, `TP-PJ-3V3`, `TP-PH-3V3` | [D] shared rail; [P] separate feeds, no parallel sources |
| `LED_RAIL_LOCAL_I`, `LED_RAIL_LOCAL_O` (option) | Local regulator within I/O -> own driver bank | Analog supply, value [U] chosen from emitter/driver data | `TP-PI-LED-ENTRY`, `TP-PO-LED-ENTRY` plus local regulator probes | [P] optional deviation; no shared LED current loop |
| `GND` reference at every boundary above | Continuous common reference; bidirectional current | Reference, not active-low or switchable assertion | `TP-<each-boundary>-GND`; separate rail-associated GND pads | [D] GRS continuous return; no section ground cuts |
| `GND_CHASSIS` / mounting if used | Mechanical feature -> qualified local chassis tie | Reference/shield; bond scheme [U] | `TP-P-CHASSIS`, boundary probes wherever crossed | [D] GRS mounting rule; stand-alone fixture applicability G3 |

The 12 theme nets have two distinct USM-to-HID-side branch destinations: 12 to I and 6 (C2/C4)
to O, giving 18 boundary signal probes [C] before additional physical crossings (r3: 24). They
use twelve USM module output pins, not eighteen. Direct star fanout must meet voltage/loading/timing
margins [U]; buffered fanout may be needed, but cannot relocate theme selection to U.

### 2.2 JTAG/USB and internal instrumentation nets

These include internal nets so the capture handoff cannot miss USB power sense or device-local
support even where no functional section boundary is crossed.

| Working net / members | Source -> destination; direction | Active level; default/idle | Probe ID | Production equivalent / deviation |
| :--- | :--- | :--- | :--- | :--- |
| `USB_DP`, `USB_DM` | PC connector -> J FT232H; bidirectional | Differential protocol; no active-low assertion | `TP-J-USB-DP`, `TP-J-USB-DM`, adjacent GND | [D] FT232H DP/DM; low-stub/high-bandwidth probe access only |
| `USB_VBUS_SENSE` | PC VBUS -> J detection path only; in | Analog USB presence, not LOW-active; do not power board | `TP-J-VBUS-SENSE` | [D] self-powered Section 6.2.2 / DEC-102; circuit/EEPROM settings G2 |
| `USB_GND`, `USB_SHIELD` | Connector -> qualified GND/chassis scheme | Reference; shield treatment [U] | `TP-J-USB-GND`, `TP-J-USB-SHIELD` | [D] Cypher physical/ESD baseline; fixture grounding review; connector K item 45 |
| `BRIDGE_RESET_N` | J local reset network -> FT232H | LOW reset; HIGH released; production resistor exception | `TP-J-RESET-N` | [D] DEC-102/Cypher reset circuit |
| `BRIDGE_VREGIN`, `BRIDGE_VCCD`, `BRIDGE_VCCIO`, `BRIDGE_VPLL`, `BRIDGE_VPHY` | P 3V3 branch -> J native pins | Supply; 3.3 V nominal [D] | `TP-J-<native-supply>` | [D] DEC-102; VCCD INPUT in this mode |
| `BRIDGE_VCCA`, `BRIDGE_VCORE` | FT232H internal LDO -> local bypass | Internal 1.8 V [D], not 3V3 | `TP-J-VCCA`, `TP-J-VCORE` | [D] Cypher; never connect external 3V3 |
| `BRIDGE_OSCI`, `BRIDGE_OSCO`, `BRIDGE_REF`, `BRIDGE_TEST` | J crystal/bias/static network -> native pins | Oscillator/analog/static exceptions; no assertion semantics | `TP-J-OSCI`, `TP-J-OSCO`, `TP-J-REF`, `TP-J-TEST` | [D] native circuit; oscillator probe loading qualified |
| `BANANA_5V_RAW`, `BANANA_RETURN`, `5V_PROTECTED`, `BULK_STORE_NODE` | Banana -> protection/storage -> distribution | Supply/reference; storage may remain charged after input removal | `TP-P-RAW`, `TP-P-RETURN`, `TP-P-PROTECTED`, `TP-P-STORE` | [P] PoC fixture, not USB power; store = GRS entry bank copy (Entry 17 item 4) |
| `SHUNT_<branch>_HI/LO` | Kelvin taps of each selected branch -> instrument | Differential analog; no active-low assertion | `TP-P-<branch>-SH-HI/LO`; local I/O branch equivalent | [P] instrument addition; branch list R4 |
| `DIMMER_RAW_PWM`, `DIMMER_PWM_N`, `DIMMER_TIMING`, `RV1_WIPER` | U timer/passives -> U module | Raw/native and analog exceptions; LOW-time for normalized PWM | `TP-U-DIM-RAW`, `TP-U-DIM-N`, `TP-U-DIM-T`, `TP-U-RV1` | [O] PWM-as-data; not LED supply chopping; 1-99% (Entry 17 item 5) |
| `WAKE_RAW`, `WAKE_N` | U tactile -> debounce -> U module | LOW press, released HIGH by internal pull-up; analog transition raw | `TP-U-WAKE-RAW`, `TP-U-WAKE-N` | [O] unlit, debounce component; press sends no ENC_DATA (Entry 15); restores illumination after timeout (item 13) |
| `KEY_<site>_N`, `SHIFT_N` | Selected I switch bank -> I mux / H Input side | LOW press; released HIGH via selected powered FPGA input or bias header | `TP-I-KEY-<site>`, `TP-I-SHIFT-N` | [P] representative key fixtures; key count per region K item 34; no numerical table |
| `NORMAL_{R,G,B}_N`, `PRESSED_{R,G,B}_N`, `SHIFT_{R,G,B}_N` | I-local selection -> I drivers | LOW command; HIGH off-command; startup actual state qualified | `TP-I-<bus>-<channel>` per member | [O] Input-local only; NEVER cross into O |
| `OUT_CASE_N`, `LENS_<site>_N`, `OUT_{R,G,B}_N` | H Output side -> O-local selection/drivers (single O1 set) | LOW shifted-case / lens-select / PWM; idle HIGH | `TP-O-CASE-N`, `TP-O-LENS-<site>`, `TP-O-RGB-<channel>` | [O] final case and lens from the owner 6-bit value (Entry 17 item 1); no Input Shift connection |
| `ENC_DATA_DISPLAY_{0..5}_N` | H Output side -> O edge six-LED display [P] | LOW bit-assertion at display adapter; idle HIGH when off | `TP-O-DISPLAY-<0..5>` | [O] six-bit value from owner firmware; same value drives O1 (Entry 17 item 1); location K item 36 |
| `I_INHIBIT_N`, `O_INHIBIT_N` | Own HID-side control -> own drive stage | LOW inhibit; startup qualified by separate hardware path or bias header | `TP-I-INHIBIT-N`, `TP-O-INHIBIT-N` | [P] per-section startup safety; native-enable adaptation needed |
| `I_READY_N`, `O_READY_N` (reserve) | Own HID-side user pin -> own ready gate | LOW ready; HIGH not-ready via internal pull-up or bias header; exact availability [U] | `TP-I-READY-N`, `TP-O-READY-N` | [P] application-ready test interface, not automatic CONF_DONE |
| `LOCAL_DRIVER_PROTOCOL_<I/O/family>` (option) | Own HID pins -> own external driver/pixel | Native clock/data/ack exceptions; idle from qualified selected part [U] | `TP-<I/O>-DRV-<native-signal>` individually after device selection | [P] no cross-HID bus; exact members G2 |
| `MAX10_<U/H>_SUPPLY/CONFIG/CLOCK` native sets | On each module, not the carrier, except VCC/GND and any carrier oscillator | Supply/reference/native protocol exceptions; members per module pinout [U] | `TP-<U/H>-<native-name>` only where the module exposes it | [M] E144 data; module-local per Entries 15/17 |

Additional device-specific nets are bounded [U] sets, not invented pin assignments. G2 closure
requires expansion from exact controlling package/driver documents and all crossing probes.
No unlisted optional bus is implicitly approved. Native data protocols are a justified exception
to the owner's active-low naming, not a change of application meaning.

### 2.3 Inter-module nets (HID module to USM module)

This answers Entry 17 item 11. "Inter-module" means a net with one end on each Encoder_Module.

| Net | Direction | Count | Boundary probe | Break / bias |
| :--- | :--- | :--- | :--- | :--- |
| `ENC_ACTIVE_N` | H -> U | 1 | `TP-HU-ENC-ACTIVE-N` plus GND; `-Xn` for any extra crossing | 2-pin 2.54 mm jumper OPT-LINK-ACTIVE at the probe (Entry 17 item 12); U input must not float with it open |
| `THEME_C{1..4}_{R,G,B}_N` copies to the HID Input side | U -> H via I | 12 | `TP-UI-Cn-x-N` | Used only by the K2 integrated-select family; NC at H for other families |
| `JTAG_USM_TDO_HID_TDI` | U -> H | 1 | `TP-UH-TDO-TDI` | OPT-JTAG-U/H bypass contacts |

Total: 13 user-I/O inter-module nets plus 1 JTAG hop. Nets common to both modules but not between
them: `JTAG_TCK`/`JTAG_TMS` (star from J, `TP-JU-*`, `TP-JH-*`), `3V3_ENIG` and `GND` (from P).
The six O-side theme copies (`TP-UO-*`) feed O-local mux parts, not the HID module, so they are not
inter-module nets.

Per-module demand [C]: USM module 23 user I/O plus 4 JTAG pins plus VCC/GND; HID module 59 user
I/O plus 4 JTAG pins plus VCC/GND (worksheets R5). With OPT-LINK-ACTIVE open, the USM end of
`ENC_ACTIVE_N` is held HIGH by its firmware-enabled internal pull-up or its bias header, never left
floating. The HID end is an output; during HID configuration its weak pull-up (7/12/34 kohm [M])
reads as idle HIGH, so an unconfigured HID module does not signal activity.

**Dependency:** exact module connector pin numbers for every net above come from the module
pinout proposal in `.copilot/discussions/max10-encoder-module-discussion/` (cross-referenced by
path only). Until that proposal is accepted, this document assigns signal counts and directions,
not pins. A carrier pin may be any module user I/O except the dedicated clock-capable positions,
which are reserved for the timer PWM and the clock option.

## 3. Jumper and option matrix

Default means proposed initial test setup [P], not an owner-selected production winner.
All topology, rail, startup, shunt and protocol changes: **board off, USB disconnected, stored
energy discharged and measured safe**. Never move a jumper that shorts driven outputs.
RV1 is the intended live control; large passive changes require the same powered-down state.

| Option ID | Section | Function | Proposed initial setup | Alternatives | Test enabled / safe-to-change |
| :--- | :--- | :--- | :--- | :--- | :--- |
| OPT-IN-TECH | I | Select populated keyboard region / drive family | Region R-A, K1 plain RGB external mux reference | R-A K2 integrated select; R-B K3 scanned or K5 external driver; R-C K4 addressable; K6 optical coupon. One input bank per option (Entry 17 item 1) | Equal-brightness/current; cold change, unselected outputs isolated |
| OPT-IN-MUX | I | Source of NORMAL/PRESSED/Shift triplets | External reference muxes | HID-generated local triplets (K2), separately measured | Integration/pin demand; cold, break-before-connect |
| OPT-IN-KEYBANK | I | Physical switch bank to shared Input test bus | Reference region R-A (only region with Space/Enter sites) | One selected alternate region; never parallel distinct selectors | Same stimuli; cold change |
| OPT-IN-DRIVE | I | Plain-emitter limiting/driver path | Resistor-limited translated discrete path | Qualified constant-current path / scan path | Low-current colour consistency; cold change |
| OPT-OUT-DRIVE | O | Lens driver bank | O1 only: shared RGB C2/C4 source, individual one-hot lens sinks, 3 lenses [P] | O2/O3 dropped (Entry 17 item 1, K item 35); O4 interchangeable lens/diffuser fixtures on the same O1 set | Cheapest lens solution; cold |
| OPT-OUT-CASE | O | Case/lens stimulus source | HID Output-side decode of the owner 6-bit value | Isolated external LOW-active test stimulus | Output independence; cold, no parallel drivers |
| OPT-START-<I/O>-<family> | I/O | User-visible startup mode | DARK-compatible path | LIT-compatible path; optional passive-limited DIM start | Cold/reconfigure UX; cold selection, no FPGA hard rail tie |
| OPT-ENABLE-<I/O>-<family> | I/O | Driver enable/default override | Normal hardware-limited path | Disabled driver, controlled startup override | Dark/lit confirmation; cold, current limit never bypassed |
| OPT-POLARITY-<I/O>-plain | I/O | Startup branch direct/inverted | DARK startup, fixed LOW-active runtime | LIT startup branch plus qualified takeover; runtime unchanged | Pulled-HIGH response; cold change, separate outputs not tied |
| OPT-BIAS-<pin> | U/I/O | Per-pin startup bias at the module pin (Entry 17 item 2) | No shunt: module internal weak pull-up only | 1x3 2.54 mm header, signal centre: shunt 1-2 = 10 kohm pull-up to `3V3_ENIG`; shunt 2-3 = 1 kohm pull-down to GND (R4.3) | Ramp/startup comparison; cold; one shunt per header; all shunts removed for power ranking |
| OPT-READY-<I/O>-<family> | I/O | Optional driver enable gate / takeover source | Enable gate bypass; paired startup needs qualified takeover | Qualified user-pin or isolated bench marker | Startup handoff; cold; not guaranteed by CONF_DONE |
| OPT-DIM-RANGE | U | RV1 duty span | Full MIC1555 1-99% span (Entry 17 item 5) -> brightness 0-255 | Replace endpoint/charge/discharge passives to narrow the span (owner expects about 15-70%) after test | Range/perception; passive replacement cold |
| OPT-DIM-TUNE | U | Timer tuning passives | Nominal qualified timer network | Seven large pads: 2 endpoint resistors, 2 charge/discharge resistors, 2 steering diodes, 1 timing capacitor | Frequency/duty interaction; cold; no unspecified capacitor values |
| OPT-DIM-STIM | U | Dimmer source | Timer/RV1 | Isolated external 3V3-safe PWM input; endpoint test static levels where qualified | PWM-data interface tests; cold source selection |
| OPT-WAKE-DEB | U | Hardware debounce | Internal-pull-up-fed RC plus two Schmitt inversions | Same conditioner without added RC, qualified dedicated debouncer patch | Bounce/timing; cold passive/topology change |
| OPT-TIMEOUT | U | Illumination timeout | USM firmware; disabled in the baseline image (K item 14) | Enabled by an owner JTAG image; duration and dim/off are firmware settings | Dim/wake UX; firmware only, no hardware option (Entry 15) |
| OPT-LINK-ACTIVE | H/U | `ENC_ACTIVE_N` link break at `TP-HU-ENC-ACTIVE-N` | Shunt fitted (link closed) | Shunt removed; USM input held HIGH by its pull-up or bias header | Timeout with no activity; isolation with one module unpowered; cold. Module links use 0 ohm parts |
| OPT-REG | P | Local stable 3V3 source | Qualified LDO branch | Qualified buck path; mutually exclusive external bench substitution | Loss/ripple/ramp; cold, no paralleled sources |
| OPT-LEDRAIL-<I/O> | I/O | Own LED supply | Qualified existing 5V / 3V3 branch as emitter needs | Own local LED regulator, independently isolated | Efficiency/headroom; cold; never parallel rails |
| OPT-PROTECT | P | Banana input protection path | Qualified reverse-polarity/overcurrent path | Isolated passive-fuse/diode comparison; guarded bypass test path | Drop/inrush; cold; bench limit, no unsafe fault test |
| OPT-STORE | P | Bulk storage bank | Copy of the GRS power-entry bank: 5x 10 uF X7R per present rail, star/spoke at the entry (Entry 17 item 4) | None; the r3 "additional bank" alternative is withdrawn. Centre-part question K item 38 | Startup/inrush/discharge; cold, stored-energy check |
| OPT-SHUNT-<branch> | P/I/O | Measurement insertion | Kelvin-accessible shunt or calibrated link | Qualified alternate shunt range / ammeter insertion | Branch power; cold, no ground-plane cut |
| OPT-JTAG-U | J/U | USM TAP participation | Included | Physical data bypass plus TCK/TMS isolation (configuration pins are module-local) | HID-only programming; cold; disconnect U TDO before bypass |
| OPT-JTAG-H | J/H | HID TAP participation | Included | Physical data bypass plus TCK/TMS isolation (configuration pins are module-local) | USM-only programming; cold; disconnect H TDO before bypass |
| OPT-JTAG-SOURCE | J | Programming source | Self-powered FT232H | Isolated external JTAG header at qualified levels | Bridge comparison; cold, one source; header does not power board |
| OPT-JTAG-DAMP | J | Source/return damping | Production circuit values at matching locations | Accessible qualified replacement passives | Ringing/loading; cold; retain protocol bias baseline |
| OPT-DISPLAY | O | Six binary LED instrumentation | Display disabled for power ranking; enable for code observation | Calibrated illumination/display branch | Debug overhead; cold supply change; location K item 36 |

Bias/polarity/enable/ready rows are **four distinct startup experiment methods**, not four
mandatory redundant circuits per LED. Section C7.3 settles their population per family.
Option selection must isolate unused output/data paths as well as LED power; merely removing
an LED supply can back-power a device through data. OPT-BIAS-<pin> replaces the r3 driver-side
OPT-BIAS row; its coverage is K item 37 and its relation to the Entry 9 rule is K item 42.

## 4. Test-point and instrumentation index

### 4.1 Probe scheme and placement

| Probe family | Required locations and placement |
| :--- | :--- |
| `TP-UI`, `TP-UO`, `TP-IU`, `TP-UH`, `TP-HU`, `TP-JU`, `TP-JH`, `TP-HJ` | Every indexed interface member individually, on each actual section crossing |
| `TP-PU/PI/PO/PJ/PH` | Relevant incoming/outgoing supply, both shunt sides and nearby GND at each crossing |
| `TP-<boundary>-GND` | Every boundary, even where GND is a plane rather than a skinny "trace"; multiple return probe locations where needed |
| `TP-<boundary>-<net>-Xn` | Extra physical crossing of any routed signal/rail through an intervening section |
| `TP-U-*` | Raw/conditioned wake, timer output/timing/wiper, USM module supply/ramp/clock option |
| `TP-I-*` | Each key node, shared Shift, mux inputs/outputs, native gates, LED-current paths |
| `TP-O-*` | Own case/select/mux/native-gate/current nodes, each lens branch, display bits |
| `TP-J-*` | USB/bridge supplies/native supports, source/TDO return, buffers/damping, isolation contacts |
| `TP-P-*` | Banana raw/protected/store/discharge/regulator/load terminals and every branch Kelvin pair |

"Test access everywhere" means observable functional nodes and individual option boundaries,
not damaging probe stubs on every oscillator/differential node. Sam must choose accessible,
short-stub differential/clock probe lands with loading review; Casey must specify suitable probes.
Use labels readable from the bench, access without removing keycaps where practical, ground
adjacent to fast signals, protected shunt clips and no probe slips between supply and signal.
Maintain continuous GND; signal probes do not authorize ground splits. Probe access face: K item 43.

### 4.2 Current and energy accounting

| Metered branch | Purpose | Inclusion/exclusion |
| :--- | :--- | :--- |
| Raw banana/protected total | Whole-board input and protection loss | Storage charge/discharge separately identified |
| 3V3 regulator input/output | Conversion loss/ripple/ramp | Own regulator overhead included |
| USM module logic | Timer, theme generator, wake/timeout overhead | Excludes bridge and HID |
| Shared HID module logic | Common-device overhead | Report separately; never arbitrarily all assigned to I or O |
| Input selection/driver logic | External mux/adapter overhead | Unselected regions isolated; measurement path documented |
| Input LED, per selected option | Actual emitter/driver current | Compare at matched optical output and stimulus |
| Output selection/driver logic and own LED branch | Output cost independent of Input | Only one lens lit; single O1 bank |
| JTAG bridge | Programming/idle overhead | USB attached/detached state recorded |
| Six-bit display / optional debug | Debug overhead | Disabled for winner ranking unless explicitly included |
| Bias headers | Pull-down load when a driven-HIGH pin sees 1 kohm (3.3 mA each) [C] | All bias shunts removed for winner ranking |
| Storage node (GRS entry bank copy) | Inrush, droop, discharge energy | Capacitor voltage and effective capacitance recorded |

Shunt selection remains a parameter: choose from maximum **qualified** branch current and
instrument resolution; verify burden voltage and resistor power `P=I^2*R` [C].
Current `I=V_shunt/R_shunt` and energy `integral(V_branch*I_branch dt)` [C] require actual
calibration/measurement. Differential/Kelvin measurement avoids lifting common GND.
Storage energy `E=0.5*C*(V_start^2-V_end^2)` [C] excludes ESR/converter loss; usable energy
comes from the measured branch integral. Set safe discharge voltage from qualified selected
parts and instrument access, not an invented universal threshold.

### 4.3 Per-pin bias header (OPT-BIAS-<pin>)

Answer to Entry 17 item 2: yes, it is possible. Full reasoning is in K1.2.

| Header pin | Connection | Shunt position | Result |
| :--- | :--- | :--- | :--- |
| 1 | 10 kohm (`ERJ-2RKF1002X` [D]) to `3V3_ENIG` | 1-2 | Pull-up |
| 2 (centre) | Module pin signal net | none | No external bias; module weak pull-up during configuration only |
| 3 | 1 kohm (`ERJ-2RKF1001X` [D]) to GND | 2-3 | Pull-down |

- **Why 1x3, not 2x2:** one shunt on a 1x3 strip can only make one connection, so pull-up and
  pull-down cannot both be fitted. A 2x2 needs 4 pins and accepts two shunts or a misplaced one.
- **Why 1 kohm down:** the MAX10 weak pull-up is 7/12/34 kohm (minimum/typical/maximum) during
  configuration [M section 5.5]. A pull-down must hold the pin at or below VIL max 0.8 V [M]:
  Rpd max = 0.8 x 7k / (3.3 - 0.8) = 2.24 kohm (2.10 kohm at 3.465 V) [C]. 1 kohm gives 0.41 V
  (0.43 V worst case) [C]. 10 kohm up is well above VIH min 1.7 V with 10 uA leakage [M].
- **If both are fitted (2x2 case):** 10k up and 1k down form a divider at 0.30 V, 0.30 mA; with the
  7k internal pull-up in parallel, 0.645 V, 0.64 mA [C]. The pin reads LOW. Nothing is damaged, but
  the pull-up setting is silently overridden. The 1x3 layout prevents this case.
- **User mode:** a pin driven HIGH into the 1 kohm pull-down sources 3.3 mA (per-pin abs max 25 mA
  [M]); 38 pins together draw about 125 mA [C]. Remove shunts for power ranking.
- **Count and area:** default coverage 38 pins (K item 37). About 71 mm^2 per pin including the two
  resistors and label; a strip of 12 on a 5.08 mm column pitch is about 61 x 14 mm; 38 pins total
  about 2700 mm^2 (about 52 x 52 mm) [C].
- **Parts:** resistors exist in the Consolidated BOM. No 1x3 header, 1x2 header or shunt exists:
  candidate needed (K item 33).

## 5. Pin-budget worksheets

### 5.1 Budget rules

These are **board interface demand worksheets**, not module or FPGA pin assignments.

- **Device data [M]:** `10M04SCE144I7G` E144 has 101 signal pins (MD section 3.8): 97 without the
  four JTAG pins, 96 with JTAGEN (pin 15) reserved, 92 with CONFIG_SEL 126, nCONFIG 129, nSTATUS 136
  and CONF_DONE 138 also reserved, and 89 with DEV_CLRn 121, DEV_OE 122 and CRC_ERROR 134 reserved.
  Signal pins per die side: L 25, B 25, R 27, T 24. JTAG: JTAGEN 15, TMS 16, TCK 18, TDI 19, TDO 20
  (bank 1B). Clock inputs: CLK0/1 on pins 26-29 (left), CLK2/3 on pins 88-91 (right). A 144-pin
  package is not 144 user I/O. E144 pins only (Entry 16 item 30).
- **Module rule (Entries 15, 17 items 24, 25):** the PoC carries two identical modules. Each
  module exposes all pins; the carrier connects only the pins a PoC test needs. Unused pins are NC
  unless they must not float (for example the USM end of `ENC_ACTIVE_N` with its jumper open).
  The two module I2C-capable pins are NC on the PoC. No ID straps by default (K item 46).
- **Supply (Entry 17 item 20):** one VCC, `3V3_ENIG`, for all banks of each module; bypass
  capacitors are on the module (Entry 15). Native configuration pins stay on the module; JTAGEN
  is set by a module 0 ohm part (Entry 17 items 12, 18).
- **Clocks (Entry 16 item 19, item 32):** the internal oscillator (55/82/116 MHz, DS p.30 Table 32
  [M]) is the default. Any oscillator sits on the carrier; the "clock option" rows below are a
  carrier footprint, default not fitted [P]. The timer PWM and clock option use the clock-capable
  module positions at the top of the side connectors (module folder).
- **Production pins (Entry 17 item 7):** MAX II and old Encoder_Module allocations are ignored. The
  r3 rule "prefer production-unallocated pins" is withdrawn. Other family densities need no PoC
  change (item 28); their pin compatibility is not verified locally [U].
- **Pin numbers:** exact module connector pins come from the module pinout proposal in
  `.copilot/discussions/max10-encoder-module-discussion/` (path only). This worksheet gives counts,
  directions and module side only.

USM themes fan out using twelve source outputs: all twelve to I and the six C2/C4 members to O.
For the K2 integrated-selection comparison, H receives twelve physical inputs on its Input side.
The r3 twelve Output-side theme inputs at H are dropped with O2/O3 (K item 35): O1 takes C2/C4
directly from U into O-local muxes. No shared theme-selection input or internal selected-bus
shortcut crosses I/O. Within a HID section, mutually exclusive drive profiles may share a
**documented patch-selected pin group**; no two driven outputs or independently powered banks may
be tied together.

### 5.2 USM module

| Function | Direction | Planned user-pin demand [C/P] | Location / qualification |
| :--- | :--- | :--- | :--- |
| Theme C1-C4 RGB | Out | 12 | I/O-facing U side; all 12 to I, C2/C4 members also to O |
| Normalized timer PWM | In | 1 | U-local, 3V3-safe LOW-time waveform; clock-capable position |
| Raw wake pull-up/bias input | In | 1 | U-local; RC BEFORE buffer needs bias here |
| Conditioned wake | In | 1 | U-local; two inversions preserve active-low press |
| Space / Enter returns | In | 2 | U side facing I; region R-A sites only |
| `ENC_ACTIVE_N` from H | In | 1 | U side facing H; required (Entry 15); pull-up or bias header with link open |
| Qualified external clock option | In | 1 | U-local carrier footprint, default not fitted |
| Status/test/ready reserves | In/out | 2 | Provisional user pins, not presumed native status pins |
| Uncommitted bench-test reserves | In/out | 2 | Proposed margin, not verified spare capacity |
| **Provisional total user I/O** | | **23** | [C] 12+1+1+1+2+1+1+2+2 |
| Module JTAG TCK/TMS/TDI/TDO | Native JTAG | 4 module contacts, not user I/O | Module pinout |
| VCC `3V3_ENIG` / GND | Supply | Module contacts | Configuration pins module-local |

Dedicated debouncer choices may change user-pin demand. If the internal pull-up cannot bias the
raw wake input through configuration and user mode, use the documented OPT-BIAS-<pin> pull-up
position and requalify the RC; no undocumented external pull-up.

### 5.3 HID module

Representative region R-A: twelve sites [P], comprising eight ordinary cipher keys, Space, Enter
and two physical Shift keys. The two Shift switches form one logical active-low node, and
Space/Enter go to U, leaving nine H key inputs [C: 8+1]. In R-B and R-C the Space/Enter sites
are ordinary cipher keys (Entry 17 item 1: no per-option Space/Enter), giving eleven H key inputs
[C: 10+1]. The shared Input key bus is sized for eleven (K item 34).
Manual selection connects one region; unselected switch/mux/driver banks must be fully isolated
from live inputs, theme feeds and supplies as necessary to prevent floating-powered logic and
back-power. Actual bank-isolation hardware is G2, not merely a LED-power jumper.

| Function | H side / direction | Demand [C/P] | Profile / assumption |
| :--- | :--- | :--- | :--- |
| Final-case indicator to own Output mux | Output / out | 1 | Decoded from the owner 6-bit value |
| Three one-hot lens selects | Output / out | 3 | Single O1 set; one lens lit |
| Own driver inhibit / ready | Output / out | 2 | One Output bank |
| Six binary display controls | Output / out | 6 | Display at the O edge (K item 36); reserved even when display power is off |
| **Output-side user demand** | | **12** | [C] 1+3+2+6 |
| Input copies of twelve theme signals | Input / in | 12 | K2 integrated selection only |
| Ordinary cipher keys plus logical Shift | Input / in | 11 | 9 used in R-A, 11 in R-B/R-C |
| Input drive-profile pin group | Input / out | 15 | [P/C] 3 row + 4*3 colour-column scan lines; alternatively 9 pair/Shift outputs use subset, never simultaneous |
| Own driver inhibit / ready | Input / out | 2 | One enabled Input family at a time |
| Pixel data reserve | Input / out | 1 | Native protocol; no assumed HIGH startup colour |
| External-driver interface reserve | Input / in/out | 2 | Two-wire class assumption, native bias qualification [U] |
| `ENC_ACTIVE_N` to U | Input or support / out | 1 | Required (Entry 15); meaning per owner firmware |
| **Input-side user demand** | | **44** | [C] 12+11+15+2+1+2+1 |
| External clock option | Support / in | 1 | Carrier footprint, default not fitted |
| General status/test reserves | Support / in/out | 2 | Additional driver/status needs may consume these |
| **Provisional H user demand** | | **59** | [C] 12+44+1+2 (r3: 75) |
| Module JTAG contacts | Support | 4 module contacts | Module pinout |
| VCC `3V3_ENIG` / GND | Support | Module contacts | Configuration pins module-local |

Removed from the r3 Output side (18 pins): twelve theme copies, the integrated RGB triplet (3), the
O pixel reserve (1) and the O external-driver reserve (2). The display (6) moves from the Input
side to the Output side, and the Input key count rises from 9 to 11. If the display stays at the
I edge (K item 36 option (b)), the split becomes Output 6 / Input 50 with the same total.

Fit check [C]: 59 is within 89 conservative signal pins. 44 Input-side pins exceed any one die
side (maximum 27), so the module pinout must spread them across the module connector facing I
and the module bottom connector, which faces the left board edge after rotation (R7). The
fifteen-pin scan estimate assumes a proposed 3x4 RGB lighting matrix, not scanned keyboard
contacts. Each mode needs qualified current/blanking hardware. A different driver can require
extra latch/clock/fault/reset signals; the 59 count is not a bound on every unknown candidate.
A direct full 42-key RGB-output approach needs 126 colour outputs alone [C: 42*3], before key/
support signals, and is not the proposed test architecture.

If the Input-facing module connectors cannot carry 44 pins, first use the bottom connector, then
within-Input profile reuse or external logic/driver current stages with separate local
interfaces; then revise region/profile simultaneity. Do not move Input functions into
Output-facing pins silently. A board cannot be declared capture-ready while this worksheet is
unvalidated against the accepted module pinout.

## 6. Component and data readiness matrix

### 6.1 Status rules

Candidates listed below already exist in local BOMs/board documents/datasheets unless marked
"candidate needed". They are **not new selections or BOM rows**. MPNs are copied verbatim from
`design/Electronics/Consolidated_BOM.md` or the named board document. No supplier PN is changed or
questioned. Murata is excluded. Component rows describe functional classes/data readiness, not
procurement tables or assigned RefDes. A library's generic package label is not a proven pad map.

S/F/3D = symbol / footprint / model file status. "Present" means local file/property inspection,
not pad-map, ERC, model-path resolution or fit approval. "No linked model" means no model link
was found in the candidate footprint, not proof a model is unavailable elsewhere.
Missing design data cannot be repaired by web lookup in this task.

| Functional block / class | Local candidate / authority | Local datasheet status | S/F/3D status [D/U] | Action / gate |
| :--- | :--- | :--- | :--- | :--- |
| Two identical MAX10 Encoder_Modules | [O] `10M04SCE144I7G` on each module (Entry 15, item 25) | Local MD [M] present; missing documents K item 30 | No MAX10 symbol/footprint in the local library; owner sourcing (Entry 16 item 30) | Module design in the module folder; carrier needs only VCC/GND, JTAG, used user I/O and mating connectors; G2 |
| Module connectors (carrier side) | Existing Samtec QTS/QSS family: `QTS-025-01-L-D-RA-P`, `QSS-025-01-L-D-A-GP-K`, `QTS-025-01-L-D-A-GP-K-TR`, `QSS-025-01-L-D-RA-K` (Consolidated BOM) | Samtec drawings per module folder | Present: QTS/QSS -025 and -050 symbols (`src/Electronics/Library/SamacSys_Parts.kicad_sym`), footprints (`SamacSys_Parts.pretty/`), models (`3D_Models/`, `SamacSys_Parts.3dshapes/`). Pad maps not validated; no -075 part | Exact size/stack height per module pinout; G2 |
| MAX10 reference support | EPT `10M04SAE144` schematic, SA dev-system manuals | Local PDFs present; summarized in MD section 7 [M] | SA reference does not qualify the SC library or exposed pad | Module folder; carrier is not affected except JTAG/VCC; G2 |
| Quad 2:1 logic mux | Existing `74HC157PW-Q100,118`, consolidated BOM | `74HC_HCT157_Q100-datasheet.md` + PDF | S/F present; generic `SOP65P640X110-16N`; no linked 3D | Verify TSSOP pad geometry, supply, select ordering and LOW-forcing disable; G2 |
| Driver polarity / debounce conditioner | Existing `NL27WZ14DFT2G-Q`, local library/datasheet | `NL27WZ14-D.md` + PDF | S/F present; `SOT65P210X110-6N`; no linked 3D | Verify thresholds, two-inversion wake, native output/startup and partial-power operation; G2 |
| Dimmer timer | Existing `MIC1555YM5-TR`, BOM | `MIC1555-datasheet.md` + PDF; 1-99% with RA/RB and two diodes; tA = 0.7 RA C; avoid > 1 Mohm and > 10 uF | S/F present; `SOT95P280X145-5N`; no linked 3D | Full 1-99% network on large pads (Entry 17 item 5); 3V3-safe PWM; G2 |
| RV1 potentiometer | Existing `3310P-001-503L` (`design/Electronics/User_Settings_Module/Design_Spec.md` line 242) | `Bourns-3310-datasheet.md` + PDF | S/F present; model file linked/present | Match exact value/taper/adjustment mechanics to range network; THT, insert from L4 if user-facing; G2 |
| Wake tactile | Existing `B3F-1070`, BOM | `omron-en-b3f-switch-datasheet.md` + PDF | S/F present; footprint named `B3F1060`, linked `B3F-1070.stp` exists | Footprint-name mismatch requires dimensional/pin qualification, not MPN change; THT; G2 |
| Wake RC / passive tuning | Existing passive families (R6.3) | Resistor/MLCC/diode local MD/PDF; exact values not selected | Exact large pad/footprint choice [U] | Derive from thresholds/bias/time/rating; accessible pads; G2 |
| Dedicated debounce alternative | Device class only; no existing part, candidate needed | Controlling local candidate missing [U] | [U] all | Supply exact candidate document before populated capture; patch can remain unpopulated by approved scope |
| Keyboard switch | Cherry `MX2A-71NB` (`design/Electronics/Cypher-Input/Design_Spec.md` DR-CYPI-05 line 133) | `Cherry-MX2A SILENT RED-datasheet.md` + PDF: 19.05 mm grid, pre-travel 1.9 mm, total travel 3.7 mm, 45 cN, bounce < 1 ms; no dimensions | Complete switch/LED footprint [U], no matching model found | Owner measurements M1-M12 (K item 33); keycap data not needed (Entry 17 item 33); G2 |
| Per-key south emitter | No existing part, candidate needed: DR-CYPI-06 (line 134) is a "TBD RGB SMD LED (placeholder)" | Owner sample/drawing [U] | [U] all | Fit under the switch from M7/M8; mounting K item 41; Cypher-Input line 498 forbids sourcing without owner approval |
| Hot-swap socket | Existing `PG151101S11` (`design/Electronics/Cypher-Input/Cypher_Input_26_Char_Design.md` line 89; DR-CYPI-04) | `HanElectricity-CPG151101S11-16-datasheet.md` + PDF | S/F present; `PG151101S11.stp` linked/present; vendor SW variant also present | Socket on L1 (assembled face), switch inserted from L4; check holes against M3/M11; G2 |
| Lens / display RGB emitter | Existing `WP154A4SEJ3VBDZGW/CA` (5 mm THT, common anode), BOM | `WP154A4SEJ3VBDZGW-CA` MD/PDF present | Exact S/F/3D [U] | Lens fixture spacing; THT insert from L4; G2 |
| Other local RGB data | `Kingbright-APFA2507Y2G2C_C2` datasheet only, in no BOM | Local MD/PDF present | [U] | Reference data only; not a candidate unless owner selects it |
| Addressable pixel (K4) | SK6812MINI-E / Adafruit-4960 datasheet only, in no BOM; candidate needed | `Adafruit-4960_SK6812MINI-E_REV02_EN.md` + PDF | Exact pixel S/F/3D [U] | Supply exact actual pixel variant; check power/data/startup/mechanics; G2 |
| External PWM controller (K5) | PCA9685 datasheet only, in no BOM; candidate needed | `PCA9685-datasheet.md` + PDF | Exact selected package/library [U] | PWM outputs need separate current drive; protocol/bias exception qualification; G2 |
| True matrix/current-control driver | Part class only; no existing part, candidate needed | No controlling local candidate [U] | [U] all | Do not call PCA9685 a matrix constant-current driver |
| Plain source/sink stages | Existing `SQ2319ADS-T1_BE3`, `BSS138`, `BSS138LT1G`, BOM | `vishay-sq2319ads-datasheet.md`, `BSS138-onsemi-datasheet.md` + PDFs | SQ S/F/model linked/present; exact `BSS138` symbol not found, variant status [U] | Match package/voltage/current; 5V high-side requires gate translation qualification; G2 |
| Lens / diffuser fixtures | No existing part, candidate needed; owner sample | Exact optical/material/dimensions [U] | Exact selected mechanical model [U] | Owner actual lens/diffuser/mount dimensions; G2 |
| FT232H USB-JTAG bridge | Existing `FT232HL-REEL`, BOM / DEC-102 | `FT232H-datasheet.md` + PDF | S/F present; `QFP50P900X900X160-48N`; no linked 3D | Preserve self-powered supplies/bias/presence sense; validate native pad map; G2 |
| TCK/TMS buffer | Existing `SN74LVC2G125DCUR`, Cypher/library | `sn74lvc2g125-datasheet.md` + PDF | S/F present; `SOP50P310X90-8N`; no linked 3D | Preserve reference enable/damping; isolate sources/TAPs; G2 |
| Bridge crystal / bias | Existing `435F12012IET`, Cypher/BOM; existing passive classes | Local CTS crystal/passive MD/PDF | Exact assembly/model qualification [U] | Retain reference 12MHz/33pF/REF network; no speculative oscillator probing |
| USB connector / ESD / presence path | No existing data-capable device receptacle: `USB4135-GF-A` (Power Module) is a 6-position power-only USB-C part with no D+/D- (Power_Module `Design_Spec.md` lines 792-793); candidate needed. ESD `TPD1E10B06DYARQ1`, `TPD2E2U06DRLR`, `TPD4E05U06QDQARQ1` | Local ESD/FT232H MD/PDF | Selected S/F/3D [U] | Connector choice K item 45; self-powered detection/EEPROM and grounding; G2 |
| Banana jacks | No existing part, candidate needed | Exact bench-accessible candidate [U] | [U] | Owner stock or documents; ratings/access safety G2 |
| Bias header, link jumper, shunt | No existing 1x3 header, 1x2 header or shunt; candidate needed. Nearest existing 2.54 mm headers `PH1-05-UA`, `PH1-07-UA`, `RS1-05-G`, `RS1-07-G`, `BHR-20-VUA` | Candidate data [U] | [U] | Same family as one existing header preferred [P]; G2 |
| 3V3 LDO | Existing `TPS75733KTTRG3`, BOM | `tps757-datasheet.md` + PDF | S/F present; footprint named `TPS75933KTTR`; linked TPS757 model exists | Verify actual pad/thermal geometry despite generic name; stability/thermal/ramp G2 |
| 3V3 buck / local LED regulator | Regulator classes, EPT buck reference only; candidate needed | Exact selected locally supported candidate [U] | [U] selected parts | Qualified input/output/stability/EMI/layout data; G2 |
| Bulk entry bank | Existing GRS `CL31B106KBK6PJE` (GRS section 3, lines 160-164) | Local Samsung family MD/PDF | Exact selected library/model qualification [U] | Copy of the per-board entry bank: 5x 10 uF per present rail, star/spoke (Entry 17 item 4) |
| Additional storage bank | Withdrawn (Entry 17 item 4: copy of the entry bank, not the PM UPS) | - | - | None |
| Banana protection | Existing `LM74700QDBVRQ1`, `0ZRB0600FF1A`, `SMBJ18A-Q` as candidates only | Local MD/PDF present; suitability for chosen 5V load [U] | [U] selected assembly | Do not inherit system fuse thresholds without load/rating calculation; G2 |
| Current measurement | Existing `KRL6432T4-M-R010-F-T1` shunt; optional `INA219AIDR` observer | Local shunt and INA219 MD/PDF | INA S/F present; `SOIC127P600X175-8N`; no linked 3D | External instruments baseline; telemetry not prerequisite; derive shunt burden/rating |
| Six-bit debug display | Existing `150060VS75000` green LED with `ERJ-2RKF3300X` [P] | Local LED/passive MD | [U] selected geometry | Own metered/disconnectable debug rail, accessible O edge (K item 36) |
| Test points | Bare copper loop pattern as Cypher TP1-TP12 (no part) | - | Footprint pattern [U] | Through-hole loops reachable from both faces (K item 43) |

### 6.2 Evidence qualification checklist

Before a block becomes "ready": identify exact controlling local datasheet revision, pinout and
ratings; reconcile symbol pin types/numbers and footprint pads/orientation; verify model path
and fit or explicitly waive nonessential 3D; calculate current/thermal/voltage/PWM/headroom from
qualified inputs; document startup/power-down behavior; enumerate native nets/probes; check
assembly/procurement constraints without changing protected MPN or supplier PN.
Native-driver pull-up requirements may conflict with the internal-pull-up preference: record the
exception, use the documented bias header, or choose a compatible driver; never leave powered
protocol inputs floating.

### 6.3 Option-circuit part mapping (Entry 17 item 33)

Read-only search of `design/Electronics/Consolidated_BOM.md` (line numbers below) and every board
BOM/Design_Spec. MPNs as written there; none altered. "Candidate needed" means no existing part
fits; it is not a selection.

| PoC option-circuit function | Existing part (MPN as written) | Source | Status |
| :--- | :--- | :--- | :--- |
| Theme pair mux, per-key mux, O1 RGB mux | `74HC157PW-Q100,118` | Consolidated line 183 | Existing |
| Wake debounce / polarity inversion | `NL27WZ14DFT2G-Q` | line 101 | Existing |
| Dimmer timer | `MIC1555YM5-TR` | line 99 | Existing |
| Dimmer potentiometer RV1 | `3310P-001-503L` | User_Settings_Module `Design_Spec.md` line 242 | Existing |
| Dimmer steering diodes | `BAT54` | line 56 | Existing |
| Dimmer timing reference network | `ERJ-3EKF1002V`, `ERJ-3EKF7153V`, `C0805C105K5RACTU` | lines 72, 78, 44; Power_Module `Design_Spec.md` lines 468, 693, 699, 783 | Existing values; other PoC tuning values candidate needed |
| Wake tactile button | `B3F-1070` | line 135 | Existing (THT) |
| Lens RGB emitter | `WP154A4SEJ3VBDZGW/CA` | line 129 | Existing (5 mm THT, common anode) |
| High-side source stage | `SQ2319ADS-T1_BE3` | lines 130, 198, 209 | Existing |
| Low-side sink / level translation | `BSS138`; `BSS138LT1G` | lines 66, 199, 210; line 171 | Existing |
| Limiting, bias and pull resistors | `ERJ-2RKF1001X`, `ERJ-2RKF1002X`, `ERJ-3EKF1002V`, `ERJ-2RKF1003X`, `ERJ-3EKF7153V`, `ERJ-3EKF2743V`, `ERJ-3EKF1500V`, `ERJ-3EKF1000V`, `ERJ-2RKF1000X`, `SG73S1ERTTP4702D`, `ERJ-2RKF3300X`, `ERJ-2RKF75R0X` | lines 84, 80, 72, 86, 78, 82, 131, 132, 176, 133, 140, 141 | Existing values; LED limiting values set from emitter data [U] |
| Module-side links (JTAGEN etc.) | `ERJ-2GE0R00X` | line 242 | Existing |
| Bypass and bulk capacitors | `CL05B104KB5NNNC`, `CL05B103KB5NNNC`, `C0805C105K5RACTU`, `CL31B106KBK6PJE`, `CC1206KKX7R8BB106`, `C0402C330J5GAUTO` | lines 45, 50, 44, 109, 49, 159 | Existing |
| Debug display LED | `150060VS75000` | line 138 | Existing [P] |
| Schottky / OR-ing | `BAT54`; `LM74700QDBVRQ1` | lines 56, 96 | Existing |
| Ferrites | `HI1206P121R-10`; `BMC-Q2AY0600M (2-2176748-1)` | lines 170, 59 | Existing |
| 3V3 LDO | `TPS75733KTTRG3` | line 97 | Existing |
| JTAG bridge, buffer, crystal | `FT232HL-REEL`, `SN74LVC2G125DCUR`, `435F12012IET` | lines 188, 189, 190 | Existing |
| USB bench connector | None data-capable. Nearest: `USB4135-GF-A` (power-only, no D+/D-); `48406-0003` (Type-A host receptacle) | line 62 (Power Module); line 112 (Controller) | Candidate needed (K item 45) |
| ESD | `TPD1E10B06DYARQ1`, `TPD2E2U06DRLR`, `TPD4E05U06QDQARQ1` | lines 51, 52, 53 | Existing |
| Input protection | `0ZRB0600FF1A` polyfuse; `SMBJ18A-Q` TVS | lines 58, 54 | Existing candidates |
| Current shunt / monitor | `KRL6432T4-M-R010-F-T1`; `INA219AIDR` | lines 75, 100 | Existing |
| I2C GPIO expanders | `MCP23017T-E/SO`; `PCA9534APWR` | lines 136, 184; 102, 200 | Existing, but not PWM-capable; no K5 fit |
| Module connectors | `QTS-025-01-L-D-RA-P`, `QSS-025-01-L-D-A-GP-K`, `QTS-025-01-L-D-A-GP-K-TR`, `QSS-025-01-L-D-RA-K` | lines 161/196, 164-165, 248, 197 | Existing family; size per module folder |
| Hot-swap socket | `PG151101S11` | Cypher-Input `Cypher_Input_26_Char_Design.md` line 89 (not in Consolidated) | Existing |
| Key switch | `MX2A-71NB` | Cypher-Input `Design_Spec.md` line 133 | Existing; measurements K item 33 |
| DIP switch (bias alternative) | `219-6LPSTR` | line 154 | Existing; rejected for bias (K1.2) |
| 2.54 mm headers (nearest) | `PH1-05-UA`, `PH1-07-UA`, `RS1-05-G`, `RS1-07-G`, `BHR-20-VUA` | lines 128, 151, 118, 156, 139 | Existing, but no 1x3/1x2 or shunt |
| Test points | Bare copper loop pattern (Cypher TP1-TP12) | lines 162-163 | Pattern only |
| Per-key SMD RGB LED (K1-K3, K5) | None (DR-CYPI-06 placeholder) | Cypher-Input `Design_Spec.md` line 134 | Candidate needed |
| Addressable pixel (K4, O pixel) | None in any BOM (SK6812MINI-E datasheet only) | `design/Datasheets` | Candidate needed |
| PWM controller (K5) | None in any BOM (PCA9685 datasheet only) | `design/Datasheets` | Candidate needed |
| Matrix / constant-current driver | None | - | Candidate needed |
| 1x3 bias header, 1x2 link header, shunt | None | - | Candidate needed |
| Banana jacks | None | - | Candidate needed |
| Lens / diffuser | None | - | Candidate needed |
| Dedicated debouncer | None | - | Candidate needed |
| 3V3 buck alternative | None | - | Candidate needed |

## 7. Layout inputs

### 7.1 Stackup and reference constraints

| Input | Proposed application / local evidence |
| :--- | :--- |
| Standard stackup | [D/P] GRS Section 2.3.1, `JLC041621-3313`: L1 signal/components, L2 solid GND, L3 power, L4 signal/shield |
| Physical copper/thickness | [D] Production Section 1.1: 2oz outer/1oz inner; nominal 1.6mm; not "2oz every internal layer" |
| PoC choice | [P] Start with standard 4-layer concept; dense module-carrier/USB/driver routing may justify a qualified 6-layer alternative during layout |
| JTAG/USB reference | [D] Production Cypher uses its own 6-layer PCBWay assignment; copying the bridge circuit does not automatically copy that whole-board stackup |
| CI dimensions | [D] Local 4-layer outer 50 ohm 0.1425mm; 90 ohm diff 0.1468mm width / 0.2032mm spacing, subject to actual fab stackup validation |
| Canonical power rail | [D] GRS `3V3_ENIG` surface >=0.80mm and power pour; one VCC for every module bank (Entry 17 item 20); size other rails from qualified loads/actual copper |
| Ground | [D] Continuous reference plane, no skinny single return trace or isolation cut for measurement; local current-loop separation |
| Decoupling | [D] Five 10 uF entry bank per present rail in a star/spoke at the rail entry (GRS lines 160-164), per-IC bypass on the carrier; MAX10 bypass is on the module (Entry 15); no copied MAX II eight-cap count |
| Assembly | [D] GRS single-sided assembly on L1 (lines 67-72, 88, 95). L1 = the face components are assembled on (Entry 17 item 6, agreed); no PoC exception. Sockets on L1; switches, THT lens LEDs, wake button and RV1 inserted from the L4 user face; SMD six-bit display LEDs on L1 (K item 43); per-key LED mounting K item 41 |
| Mechanical routing | [D] GRS rounded corners, primary grid, clearance/teardrop/mounting rules; exact fixture/applicability G3 |

The existing GRS generic "system-wide 2oz" and named physical stackup's 1oz inner specification
must be reconciled for the actual fabricator, not silently treated as identical.
No new web fabrication validation is allowed here; owner supplies current fabricator limits if
needed. Large test pads on USB/clock nets require impedance/loading review, not blind application
of ordinary low-speed probe geometry. Six-layer fallback is not authorized layout.

### 7.2 Size and placement assumptions

| Parameter / arrangement | Value or method [C/P/U] |
| :--- | :--- |
| Representative region | [P] Three columns by four rows, twelve sites; keys may be 1-unit substitutes for interface tests |
| Regions | [O/P] One region per illumination option (Entry 17 item 1 option (a)); R-A, R-B, R-C as in R3; count per K item 34 |
| Grid pitch | [D] Cherry/local Input source 19.05mm |
| One active pitch envelope | [C] 3*19.05 x 4*19.05 = 57.15 x 76.20mm; not socket-only courtyard |
| Three side-by-side keyboard regions | [C] 171.45 x 76.20mm pitch area, before all margins/circuits |
| Three stacked regions | [C] 57.15 x 228.60mm pitch area, before margins/circuits |
| Whole-board width | [C] `W_I + W_H + W_USM + W_PJ + boundary/probe/edge margins`; unknown terms measured from qualified assemblies and the module outline |
| Whole-board height | [C] `H_I + H_O + module/probe lane + edge margins`; actual larger cap/stabilizer geometry may increase it |
| Module footprints | [U] Module outline and connector positions from the module folder; two identical footprints, H rotated (R7.3) |
| Bias header strips | [C] 1x3 headers in columns at 5.08 mm pitch, about 61 x 14 mm per strip of 12; default 38 pins about 2700 mm^2 (R4.3, K item 37) |
| Bulk space | [C] One five-capacitor 1206 star per present rail at the entry; the r3 "additional bulk" space is withdrawn |
| Lens region | [P] One O1 set of three lenses showing all themes from the owner 6-bit value (Entry 17 item 1; K item 35); fixture spacing from actual lens/diffuser drawing [U] |
| Alternatives | [P] Same-section replaceable coupons / revised region packing; preserve all technologies and the O/I/U/P/J boundaries |

Mechanical readiness needs actual cap/switch/LED/lens fit; neither socket courtyard nor pitch
proves the owner's recess/light path. Proposed outline remains a formula/envelope, not a made-up
manufacturing size. The owner accepted the floorplan (Entry 15); that is not a before-test LED
winner.

### 7.3 Placement and isolation rules

- Match the accepted C4 floorplan (Entry 15): O top-left, I bottom-left, U right, separate P/J
  zones far-right; H on the O/I boundary.
- **HID module orientation (Entry 16 item 26):** rotate H 90 degrees clockwise relative to the
  module drawing. Its top (power/JTAG) edge faces right toward U, P and J, so `3V3_ENIG`, GND
  and JTAG take the shortest path from the board power input. Its left connector then faces up
  (Output side, to O); its right connector faces down (Input side, to I); its bottom connector
  faces the left board edge and carries Input overflow (R5.3). Exact connector naming and pin
  numbers follow the module pinout (module folder, path only).
- **USM module orientation:** same rotation proposed so both footprints and power entries match
  (K item 40). Its I/O-facing side then points down/left toward I, O and H.
- Clock-capable module positions (timer PWM, clock option) are the positions nearest U/P/J after
  rotation; any oscillator footprint sits on the carrier next to them (Entry 16 item 19).
- Put the entry bank, protection, banana and load clips together at P; minimize charge/high-
  current loops; keep timing/wake and USB/JTAG away from noisy LED/regulator loops.
- Route independent USM theme branches to I (12) and O (C2/C4, 6). Selected RGB and drive gates
  stay local. Space/Enter (R-A) return to U; wake button, its debounce and RV1 stay U-local.
- Route `ENC_ACTIVE_N` H -> U as one short net with its boundary probe `TP-HU-ENC-ACTIVE-N` and
  the OPT-LINK-ACTIVE jumper at the H/U boundary (Entry 17 item 12).
- Keep GND continuous; independently meter/isolate supply branches, not logic references.
  Isolation selectors must prevent powered data entering unpowered parts.
- Separate local LED current paths, logic/control and probe access; local LED regulator needs
  its own rail-plane/shielding/decoupling review, no Output/Input current sharing.
- Place external muxes/current stages near relevant emitters, accessible large tuning passives
  (seven dimmer pads) near the timer, the six-bit display at an accessible O edge (K item 36),
  without obstructing keycaps.
- Place bias header strips beside the module connector they serve, on the face set by K item 43,
  outside keycap and lens fixture envelopes.
- Place JTAG isolation/bypass and USB termination/ESD to preserve short real paths; avoid long
  off-board alternate-source stubs. Probe land access must not compromise SI/return paths.
- Module pins not used by a PoC test are NC on the carrier unless they must not float (Entry 15).
  Never reuse per-HID selected palette signals or violate the side allocation.
- Before layout completion, expand all crossing/native-net sets and attach physical probe/
  jumper placement, net labels and powered-down safe-change instructions to the atlas.

## 8. Decision register

Only real concept/capture inputs appear as G1/G2 questions. Owner choices expressly deferred
until probing remain G4. Engineering facts are resolved from documents, not voted on.
IDs are planning decisions, not new DEC-NNN files. Open questions are written out in full in
`clarifications-r4.md` under the K item shown.

### 8.1 Closed by Entries 15-17

| ID / class | Answer applied | Residual question |
| :--- | :--- | :--- |
| DECISION-CAPACITY G1 | Entry 17 item 1 (a): one input bank (region) per illumination option; single O1 lens set showing all themes from the owner 6-bit value | K items 34, 35 |
| DECISION-START G1 | Entry 17 item 2 (b) plus per-pin 1x3 bias header (R4.3) | K items 37, 42 |
| DECISION-PROTOCOL G1/G2 | Entry 17 item 3 (a): active-low applies only to user I/O allocated to PoC tests; JTAG, USB, native protocol and other control signals follow their role standard | None |
| DECISION-STORAGE G1/G2 | Entry 17 item 4: copy of the per-board GRS entry bank, 5x 10 uF per present rail, star/spoke; not the PM UPS | K item 38 |
| DECISION-ENDPOINT G1/G2 | Entry 17 item 5: MIC1555 1-99% accepted for the PoC; numerical 0-255 maps over the measured span | None (narrowing is G4 RANGE) |
| DECISION-ASSEMBLY G1/G2 | Entry 17 item 6: L1 = assembled face, single-sided assembly; no PoC exception | K items 41, 43, 44 |
| DECISION-CONFIG G2 | Entry 17 items 3, 18: configuration pins stay on the module; JTAGEN by module 0 ohm part; carrier adds no configuration bias | Module folder |
| DECISION-WAKE | Entry 15, Entry 17 item 13: wake button on the USM with debounce to a USM module pin | None |
| DECISION-TIMEOUTHW | Entry 15: timeout is USM firmware; no timeout hardware | Firmware settings K item 14 |
| DECISION-LINK | Entry 17 items 11, 12: `ENC_ACTIVE_N` H -> U; PoC jumper at the boundary probe; module 0 ohm links | Signal form K items 9, 10, 39 |
| DECISION-MODULES | Entries 15, 16, 17 items 15, 19, 20, 25, 26: two identical modules, Samtec connectors, carrier oscillators, one VCC, H rotated | USM rotation K item 40 |

### 8.2 Open (G2/G3) and deferred (G4)

| ID / class | Question or data gate | Options / recommended default | Impact if unresolved |
| :--- | :--- | :--- | :--- |
| DECISION-DEVICE G2 | Local MD present; remaining MAX10 documents missing | Supply the documents listed in K item 30 (module folder owns the module support circuit) | Module support circuit and per-bank current limits unverified; carrier impact small |
| DECISION-PINS G2 | Does the module pinout carry USM 23 and HID 59 (O 12 / I 44 / support 3) with the H rotation? | Module pinout proposal (module folder, path only); bottom connector for Input overflow | Carrier connector nets cannot be captured |
| DECISION-EMITTER G2 | Exact per-key emitter, south optical/mechanical fit | Owner measurements K item 33; mounting K item 41 (BLOCKING) | Current limiting/footprint/aperture/drive polarity cannot be assigned |
| DECISION-DRIVERS G2 | Exact constant-current/matrix/pixel/PWM candidate data missing (R6.3 "candidate needed") | Existing documented PWM-plus-drive path; other patches unpopulated until supplied | Undefined channels/pins/default state/limits; do not fabricate MPN |
| DECISION-DEBOUNCE G2 | RC values and buffer behaviour under weak pull-up spread | Two-inversion RC conditioner with separate raw bias pin; bias header pull-up position available | Wake cannot guarantee a clean LOW-active signal |
| DECISION-DIMVALUES G2 | Timer/RV1 frequency and full 1-99% tuning values | Derive from the MIC1555 MD and the PM reference network; seven large pads | Full span and input compatibility not verified |
| DECISION-POWER G2 | Protection/regulator/rail/shunt qualified components and maximum safe loads | Metered LDO baseline, isolated buck/LED-rail alternatives; entry bank copy | Cannot size thermal, limits, discharge or current loops |
| DECISION-USB G2 | Exact bench connector and VBUS-loss/EEPROM/reset/bias replication | Preserve FT232H self-powered reference/DEC-102; connector K item 45 | Back-power/suspend/programming behaviour undefined |
| DECISION-ACCESS G2 | Bench terminals, bias header/jumper/shunt parts, probe face | Candidate needed (R6.3); probe face K item 43 | Access, ratings and instrument burden unknown |
| DECISION-STIMULI | How test signals enter the board | K item 8: owner JTAG images, keys, wake, spare pads; optional injection header | Before tests; levels/loads before capture |
| DECISION-ACTIVITY | `ENC_ACTIVE_N` form, keys counted, production meaning | K items 9, 10, 39; firmware only | No PCB impact |
| DECISION-TIMEOUTCFG | Timeout firmware defaults | K item 14; disabled in the baseline image | No PCB impact |
| DECISION-SPACEENTER G2 | Space/Enter site per region and key count | K item 34 | Key bus width and U returns |
| DECISION-LENSCOUNT G2 | O lens count, O2/O3 removal and U -> O theme nets | K item 35 | O circuit and probe count |
| DECISION-DISPLAYLOC G2 | Six-bit display at O edge or I edge | K item 36 | H side split (12/44 or 6/50) |
| DECISION-BIASCOVER G2 | Which pins get a bias header | K items 37, 42 | Header count/area |
| DECISION-STORECENTRE G2 | Centre part in the star bank | K item 38; default none | Entry bank footprint |
| DECISION-USMORIENT G3 | Rotate the USM module like H | K item 40; default yes | U placement |
| DECISION-LEDMOUNT G2 | Per-key LED mounting with L1 = assembled face | K item 41 (BLOCKING) | Key region footprint |
| DECISION-FACEACCESS G3 | Face for probes, jumpers, headers and controls | K item 43 | Placement and assembly |
| DECISION-IDPINS G2 | ID straps on the carrier | K item 46; default none | Two NC module pins or straps |
| DECISION-LAYOUT G3 | Stackup, module escape, full crossing list/CI/shielding | Start standard 4-layer; documented qualified alternative if necessary | Manufacturing/return/probe and current-loop sign-off incomplete |
| DECISION-BRIGHTNESS G4 | Low-but-legible default and final LED current | Measure optical/perceived brightness and whole-option power; nonzero battery baseline | Not a capture blocker |
| DECISION-RANGE G4 | Final dimmer range; owner expects about 15-70% | Full 1-99% fitted on the PoC (Entry 17 item 5); narrow by replacing large-pad passives after test | Not a capture blocker |
| DECISION-STARTUX G4 | Preferred dark/lit/dim/ready startup experience | Compare native family and labelled surrogate separately | Not a capture blocker |
| DECISION-TIMEOUT G4 | Timeout duration/dim level and whether useful | USM firmware (Entry 15); settings K item 14 | Not a capture blocker |
| DECISION-WINNER G4 | Final keyboard/lens technology | Select after recorded power/optical/UX tests | No premature component/production commitment |

No open question remains about Space/Enter shifted colours, digits/symbols, Shift shared logical
indication, wake illumination/pin ownership, theme-selection location, timeout location or the
numerical ENC_DATA table. Whether the **whole** package fits and how many tuning pads are needed
are engineering closure tasks: seven proposed passive positions (two endpoint resistors, two
charge/discharge resistors, two steering diodes, one timing capacitor) [P/C], subject to actual
timer topology. Do not ask the owner to supply a speculative PWM limit/current/threshold when
source-derived qualification or a PoC measurement is the right answer.

Independent bench-set per-section supply taps are not a new owner question: default is one
protected regulated source with independently metered/isolateable branches, plus **mutually
exclusive** external bench substitution for tests. Never parallel external/onboard sources.

## 9. Approval gates and handoff

| Stage | Required artifacts / responsible proposal owner | Authority |
| :--- | :--- | :--- |
| G1 concept | Concept answered by Entries 15-17. Remaining concept items: K items 34, 35, 36, 40 (defaults stated) and K item 41 (BLOCKING) | Izzy confirms concept; this is not capture/layout authorization |
| G2 capture preparation | Module pinout (module folder); switch measurements (K item 33); component/library qualification; option circuits/passive values/native-net expansions and safe current/energy limits | Morgan engineering data; owner supplies measurements, missing data and stock preferences |
| Capture authorization | Approved concept, G2 data, bounded option/circuit scope and handoff requirements | Separate explicit Izzy authorization for Sam |
| G3 layout | Exact footprint/face/floorplan/outline/stackup; module rotation; return/thermal/CI/rail-loop/probe review | Sam, with Morgan review; separate authorized layout scope |
| Procedure preparation | Complete per-section plans, bias header and jumper setting tables, safe setup/configuration/probe atlas/expected-measured sheets | Casey with Morgan electrical data and Sam physical mappings |
| Build/test | Qualified populated assembly, safe setup, owner stimuli (K item 8), documented options and measurement process | Explicit next-phase authority; no energizing unqualified circuits |
| G4 selection/production close-out | Recorded comparisons, uncertainty, owner decisions, candidate DECs (R10.2) and approved follow-up specs | Izzy selects; no automatic production changes |
| Checkpoint | Coordinator updates discussion README/log and sanitized repo-local checkpoint package after delivery | Coordinator; no extra file written by Morgan here |

Sam handoff package: approved concept + readiness requirements, exact controlling local sources,
qualified symbols/footprints/3D or justified waivers, the module footprint and carrier connector
net map from the module pinout, validated pin-side worksheet, expanded native/boundary nets
including R2.3, isolation/source-selection truth for every option, bias header strip and
OPT-LINK-ACTIVE placement, current/ramp/thermal/limiting calculations, proposed assembly/stackup/
floorplan with the H rotation, probe/jumper access and G3 checks. No RefDes or actual capture
files are included here.

Casey handoff package: requirement/test coverage matrix, per-section option ID list, expanded
probe/rail/shunt index, bias header setting per test, OPT-LINK-ACTIVE states, populated passive/
driver limits, power-off/discharge/change procedure, instrument capabilities/calibration
assumptions, owner stimulus interface and firmware image identification, and expected-versus-
measured worksheets. Include native startup versus surrogate distinctions and uncertainty.
Writing internal FPGA logic or a numerical character table is not part of either handoff.

## 10. Carry-forward impacts on production documents

### 10.1 Follow-up areas

These are future review items **not applied** by this package.

| Area | Possible approved follow-up after results |
| :--- | :--- |
| Encoder_Module | MAX10 module replaces the MAX II/bare-device approach; tracked separately in `.copilot/discussions/max10-encoder-module-discussion/` (path only). Production documents keep DF40C until close-out (Entry 16 item 15) |
| Cypher-Input | Independent RGB/key selection, shared Shift indicators, south mechanics, chosen drive/current and power budget; layer naming alignment (K item 44) |
| Cypher-Output | Own final-case selection, chosen one-hot lens drive/optics, single-lens-set approach from the 6-bit value; reconcile documented 40-versus-38 representative production count separately |
| USM | If adopted: twelve-theme-PWM implementation, dimmer interface, wake button and debounce, firmware timeout with `ENC_ACTIVE_N`; production definitive 16-signal maps not reassigned now |
| JTAG/Cypher | Two-TAP PoC does not automatically add a production USM TAP or combine production Input/Output TAPs; topology requires separate approval |
| Power/standards | Measured MAX10/LED/driver currents, regulator losses, bias header method, entry bank star wording (K item 38) and assembly-face wording |
| DEC-035/base64 | `+`/`/` follow-up already tracked in README; existing DEC files append-only, no amendment written here |
| Production connector maps | Preserve approved mappings; PoC 12-PWM/display/instrumentation/bias-header deviations documented, not silently propagated |
| Libraries/BOM | Qualified owner selections later; protected MPN/supplier numbers untouched; no new procurement row or RefDes now |
| TEMPEST (Entry 18) | Informational only: the owner asked what could make the Encoder_Module TEMPEST-ready for other projects; Quinn is preparing a briefing. No PoC change |

The PoC includes 12 source PWM lines rather than production's sixteen colour/illumination lines,
two identical modules rather than separate production HID devices, an actual USM TAP rather than
current USM pass-through, representative regions rather than a complete keyboard/lens assembly,
bias headers, and removable instrumentation/test rails/options. Each is a deliberate
experimental deviation, not a production correction.

### 10.2 Candidate DEC topics at close-out (Entry 17 item 27)

The owner expects possibly several DECs, one per decision. None is created here. For reference
only, the next free number is DEC-110; numbers are assigned at close-out, not now.

| Candidate | Topic | Source |
| :--- | :--- | :--- |
| CD-01 | MAX10 `10M04SCE144I7G` replaces MAX II on the Encoder_Module | Entries 15, 16; module folder |
| CD-02 | Samtec QTS/QSS module connectors replace DF40C | Entry 16 item 15 |
| CD-03 | Role-agnostic generic module pinout; carrier selects role and ID | Entry 16 item 23 |
| CD-04 | Keyboard LED technology winner | G4 WINNER |
| CD-05 | Lens drive approach: single lens set from the 6-bit value | Entry 17 item 1; G4 |
| CD-06 | Twelve theme PWM lines versus production sixteen | R10.1 |
| CD-07 | USM MAX10 module and two-TAP JTAG chain (USM then HID) | Entries 5, 15 |
| CD-08 | Illumination timeout in USM firmware with `ENC_ACTIVE_N` and USM wake button | Entry 15; Entry 17 items 11-13 |
| CD-09 | Space/Enter returns to the USM | Entries 4, 5 |
| CD-10 | Active-low scope and the bias header method | Entry 17 items 2, 3 |
| CD-11 | Final dimmer range after test | Entry 17 item 5; G4 RANGE |
| CD-12 | Layer naming: L1 = assembled face; Cypher-Input alignment | Entry 17 item 6; K item 44 |
| CD-13 | DEC-035 base64 `+`/`/` amendment (already tracked) | README |
| CD-14 | Entry bank star centre part, only if K item 38 changes the rule | K item 38 |

## 11. Consolidated data Izzy must supply or confirm before capture

Do not request post-test winners as prerequisites. This list separates owner-owned data from
engineering closure. If a document is unavailable locally, supplying it is a G2 action, not a
license for an unrequested web search.

| Required input | Owner action / recommended assumption | Closure |
| :--- | :--- | :--- |
| Concept interpretations | Closed by Entries 15-17; answer K items 34-46 (defaults stated) | G1 |
| Dimmer endpoint intent | Closed (Entry 17 item 5) | - |
| Exact MAX10 data | Local MD present; supply the missing documents in K item 30 to the module work | G2 (module folder) |
| Actual switch | Measurements M1-M12 for Cherry `MX2A-71NB` (K item 33); keycap data not needed | G2; highest-priority blocker with K item 41 |
| Plain/pixel emitter data | Per-key emitter: candidate needed; datasheet/sample pinout, mechanical/emitting face, current/PWM limits, startup behaviour | G2 |
| Lens/diffuser data | Single O1 set of three lenses; actual dimensions, material/mounting sample | G2 |
| Driver candidates | Local documents for the "candidate needed" rows (R6.3); if absent, approve unpopulated patch scope rather than guessing circuit/MPN | G2 |
| Power/storage candidates | Storage closed (entry bank copy). Protection/regulator/LED-rail data and stock preferences | G2 |
| Bench access/instruments | Banana/USB (K item 45)/JTAG cable preferences or stock, header/jumper/shunt stock, instruments/probe/shunt resolution | G2 |
| Native support exceptions | Closed (Entry 17 items 3, 18) | - |
| Test stimuli/interface | K item 8 | Before tests; electrical levels/loads before capture |
| Activity and timeout firmware | K items 9, 10, 14, 39; firmware only, no PCB impact | Before tests |
| Fabrication/assembly limits | Current fabricator stackup/maximum panel and assembly constraints if the chosen process differs from the local baseline | G3 |

Engineering, not owner judgment: validate library pin/pad/model mappings, derive timer/RC/current/
shunt/thermal values, close the 23/59 user-pin demand against the module pinout, qualify startup
behaviour/source isolation, expand all native/boundary sets and build the physical atlas. Those
tasks cannot be declared complete from family/reference data alone.

No hardware or production file is changed. Only `poc-capture-readiness-r4.md` and
`clarifications-r4.md` are created; the coordinator owns subsequent discussion/checkpoint
bookkeeping.
