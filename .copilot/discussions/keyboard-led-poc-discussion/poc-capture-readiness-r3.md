# Keyboard and LED PoC - Capture Readiness, Round 3

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-27  
**Status:** Proposal data package; capture/layout not authorized  
**Scope:** Traceability, working interfaces, options, probes, pin demand and handoff gates.

> PROPOSAL ONLY. Read with `options-analysis-r3.md`. No FPGA pin numbers, component RefDes,
> schematic, PCB, BOM or production change is assigned by this document. Only these two Round 3
> files are created. Gaps marked [U] are not approvals to guess during capture.

Evidence: [O] owner Entries 1-14; [D] local design/library/non-MAX10 datasheet; [M] local Intel
MAX10 family PDF; [C] stated-assumption calculation; [P] proposal; [U] unverified.
G1 = before concept approval; G2 = before capture; G3 = during layout; G4 = measured on PoC.
Requirement, option and probe IDs below are documentation identifiers, not RefDes.

## 1. Requirement traceability

The owner log, not obsolete Round 2 alternatives, controls. Locations prefixed C refer to
`options-analysis-r3.md`; R refers to this readiness document.

| Entry | Working requirement ID | Requirement / disposition | Home |
| :--- | :--- | :--- | :--- |
| 1 | POC-MECH | South key LED; reported geometry [U]; inspect local footprint without editing it | C7; R6/7/11 |
| 1 | POC-PINPRESERVE | Prefer production-unallocated pins; justify unavoidable PoC deviations without declaring existing pins free | C9.2; R5/9/10 |
| 1 | POC-FIXTURE | Cypher JTAG, banana/USB, six binary LEDs, bulk store near banana input | C7/10; R2/3/8 |
| 2 | POC-MEASURE | Worst-case light-path capability, dim-but-legible default/battery, intentional dimmer off allowed | C3/7/10/11; R3/4 |
| 3 | POC-OPTIONS | Likely SC MAX10 candidate; numpad-sized option areas, local LED-rail option, GRS stackup; no HID TEMPEST requirement | C7/9; R5-8 |
| 3/4/5 | POC-SUPPLY | Entry 4 supersedes USB power wish; Entry 5 sets nominal 5 V and stable local `3V3_ENIG` | C9/10; R2/6 |
| 4 | POC-THEME | Four RGB triplets, pair selection and per-key mux; final-case Output selection; JTAG themes | C5/6; R2/5 |
| 5 | POC-BATTERY | Low-but-legible default, dim not off; optional timeout, non-cipher wake | C3/6/11; R3/8 |
| 4/5 | POC-RETURNS | Space/Enter to USM, Output case from final result, not keyboard Shift | C5/6; R2/5/10 |
| 5 | POC-TAPS | Two TAPs: USM then merged HID; latter represents Input -> Output logical roles | C3/9/10; R2/5/10 |
| 6 | POC-MUX | Explicit two pair muxes, separate LED drive, unused fourth bit unless qualified simpler approach | C5/7; R3/5/6 |
| 6/9 | POC-SEMANTICS | Earlier binary-character description narrowed by Entry 9: numerical values/FPGA internals excluded | C5; R8/10 |
| 7/8 | POC-ALPHABET | Official base64 symbols `+` and `/`; no shifted cipher character, independent of later global colour rule | C5/12; R10 |
| 8 | POC-CLOSEOUT | Symbol correction deferred to final PoC close-out with independent append-only DEC amendment | C12; R10 |
| 9 | POC-POLARITY | Active-low application nets; internal FPGA weak pull-ups only; protocol exceptions explicit | C5/7/9; R2/8 |
| 9 | POC-PARTITION | O top-left, I bottom-left, U right, P/J far-right, shared HID boundary placement | C4; R2/4/7 |
| 9 | POC-LOCAL | HID-local selections, no selected-bus or driver-loop sharing | C4/5; R2/5 |
| 9 | POC-SHIFT | One logical Shift, one shared C1/C4 mux output | C5/7; R5 |
| 9 | POC-DIMMER | Full 0-255, sensible default, large replaceable range passives; 15%-70% not selected | C6; R3/6/8 |
| 9 | POC-SCOPE | Numerical ENC_DATA / encryption / FPGA internals excluded; right colour at right key/lens | C3/5/11; R8/9 |
| 9 | POC-TESTDOC | Every boundary trace/rail/GND probed; many options with execution/result documentation | C4/10/11; R2-4/9 |
| 9/10 | POC-OLD-EXCEPTION | Baseline-only shifted-invalid and Space/Enter rules superseded by Entry 12 | C2/5; not implemented |
| 10 | POC-AUTH | Hold Round 3 until feedback complete; Entry 14 releases proposal work only | C1/12; R9 |
| 11 | POC-START | Jumper comparison: dark-first versus lit-first, driver polarity distinguished from pull-up timing | C5/7/8; R3/8 |
| 12 | POC-UNIFORM | Digits, symbols, Space/Enter same C1/C2 -> C3/C4 mapping as letters | C5 table; R5/10 |
| 12 | POC-WAKE | Plain unlit tactile wake, no colour mux, no cipher data | C6; R2/3/5/6 |
| 13 | POC-DEBOUNCE | Debounce component; USM MAX10 input; timeout belongs in USM, optional | C6; R3/5/6/8 |
| 13 | POC-CONFIRM | Confirms Entry 12 reading; no shifted-invalid colour question remains | C3/5; R8 |
| 14 | POC-READY | Consolidated proposal and readiness package; separate confirmation/capture/layout authority | C1/12; R8/9/11 |
| 14 | POC-CHECKPOINT | Coordinator prepares checkpoint after Morgan's delivery; not a write in this task | R9 |

Entries 1-8 are retained only where not superseded. No winner/current/range choice is requested
before testing merely because an earlier analysis asked for one.

## 2. Signal and net index

### 2.1 Naming and exhaustive expansion rule

Sections: P Power, J JTAG, U USM, I Input, O Output, H shared HID MAX10 support location.
H is a component destination on O/I, not a sixth section. Application assertion and PWM names
end `_N`. JTAG/USB/analog/power names intentionally do not: those are explicit polarity exceptions.

Every set row is a **definition of individual nets**, not one bus test point. Expand all Cartesian
members for capture. `TP-<boundary>-<net>` is a unique documented probe ID, not a component RefDes.
Additional physical entry/exit on a routed net adds suffix `-X1`, `-X2`, etc.; no crossing can be
left unlisted because it was an intermediate routing passage. Rails keep canonical `3V3_ENIG`;
branch suffixes below distinguish measurement locations and do not rename production rails.

| Working net / members | Source -> destination; direction | Active level; default/idle | Probe ID / expansion | Production equivalent / deviation |
| :--- | :--- | :--- | :--- | :--- |
| `THEME_C{1,2,3,4}_{R,G,B}_N` | U -> I and independently U -> O; out | LOW PWM; HIGH off-command; config pull-high [M], ramp [U] | `TP-UI-Cn-x-N`, `TP-UO-Cn-x-N`: 12 per boundary [C] | [D] RED/GREEN/BLUE_DRIVE_n_N; [O] PoC omits four illumination lines |
| `SPACE_N` | I switch -> U; in; same raw node feeds I-local key mux | LOW press; released HIGH via U internal pull-up | `TP-IU-SPACE-N` | [O/P] USM return; deviation from current Input expander, pin unassigned |
| `ENTER_N` | I switch -> U; in; same raw node feeds I-local key mux | LOW press; released HIGH via U internal pull-up | `TP-IU-ENTER-N` | [O/P] USM return; deviation from current Input expander, pin unassigned |
| `ACTIVITY_N` (reserve) | I/H bottom-facing pin -> U; out/in | LOW event; idle HIGH; disabled/unpopulated default | `TP-IU-ACTIVITY-N` | [P] optional timeout test deviation; no new production interface |
| `JTAG_TCK` | J buffered source -> U and H; clock | Protocol, not active-low; production idle pull-down | `TP-JU-TCK`, `TP-JH-TCK` | [D] Cypher TCK; extra PoC branch isolation |
| `JTAG_TMS` | J buffered source -> U and H; control protocol | Protocol; production idle pull-up exception | `TP-JU-TMS`, `TP-JH-TMS` | [D] Cypher TMS; do not invert |
| `JTAG_TDI_USM` | J -> U; out/in | Serial data; idle per bridge/test setting [U] | `TP-JU-TDI` | [P] new first TAP versus production USM pass-through |
| `JTAG_USM_TDO_HID_TDI` | U -> H; serial hop | Serial data; tri-state/unpowered handling per qualified device data [U] | `TP-UH-TDO-TDI` | [P] one merged HID TAP, not Input -> Output TAP hop |
| `JTAG_HID_TDO_RETURN` | H -> J; out/in | Serial data; no forced idle value assumed | `TP-HJ-TDO-RETURN` | [D] hub TDO return; extra PoC isolation |
| `USM_CONFIG_ACCESS` set | J -> U, U -> J where required | Native nCONFIG/nSTATUS/CONF_DONE/JTAGEN etc. [U]; preserve native polarity | `TP-JU-CFG-<native-name>` for each approved member | [U] exact SC pins, required membership/bias; G2 |
| `HID_CONFIG_ACCESS` set | J -> H, H -> J where required | As above; no assumption CONF_DONE means application-ready | `TP-JH-CFG-<native-name>` | [U] G2, not permission to route speculative pins |
| `5V_MAIN` to I/O | P -> I and P -> O; supply | +5 V nominal [O]; initially discharged/zero not guaranteed | `TP-PI-5V`, `TP-PO-5V` before/after branch shunt | [D] HID local 5V feed; independently metered [P] |
| `3V3_ENIG` to U/I/O/J/H | P -> each named destination; supply | +3.3 V nominal [O]; ramp/operating envelope C9 | `TP-PU-3V3`, `TP-PI-3V3`, `TP-PO-3V3`, `TP-PJ-3V3`, `TP-PH-3V3` | [D] shared rail; [P] separate feeds, no parallel sources |
| `LED_RAIL_LOCAL_I`, `LED_RAIL_LOCAL_O` (option) | Local regulator within I/O -> own driver bank | Analog supply, value [U] chosen from emitter/driver data | `TP-PI-LED-ENTRY`, `TP-PO-LED-ENTRY` plus local regulator probes | [P] optional deviation; no shared LED current loop |
| `GND` reference at every boundary above | Continuous common reference; bidirectional current | Reference, not active-low or switchable assertion | `TP-<each-boundary>-GND`; separate rail-associated GND pads | [D] GRS continuous return; no section ground cuts |
| `GND_CHASSIS` / mounting if used | Mechanical feature -> qualified local chassis tie | Reference/shield; bond scheme [U] | `TP-P-CHASSIS`, boundary probes wherever crossed | [D] GRS mounting rule; stand-alone fixture applicability G3 |

The 12 theme nets have two distinct USM-to-HID branch destinations: 24 boundary signal probes
[C] before additional physical crossings. They use twelve USM output pins, not twenty-four.
Direct star fanout must meet voltage/loading/timing margins [U]; buffered fanout may be needed,
but cannot relocate theme selection to U.

### 2.2 JTAG/USB and internal instrumentation nets

These include internal nets so the capture handoff cannot miss USB power sense or device-local
support even where no functional section boundary is crossed.

| Working net / members | Source -> destination; direction | Active level; default/idle | Probe ID | Production equivalent / deviation |
| :--- | :--- | :--- | :--- | :--- |
| `USB_DP`, `USB_DM` | PC connector -> J FT232H; bidirectional | Differential protocol; no active-low assertion | `TP-J-USB-DP`, `TP-J-USB-DM`, adjacent GND | [D] FT232H DP/DM; low-stub/high-bandwidth probe access only |
| `USB_VBUS_SENSE` | PC VBUS -> J detection path only; in | Analog USB presence, not LOW-active; do not power board | `TP-J-VBUS-SENSE` | [D] self-powered Section 6.2.2 / DEC-102; circuit/EEPROM settings G2 |
| `USB_GND`, `USB_SHIELD` | Connector -> qualified GND/chassis scheme | Reference; shield treatment [U] | `TP-J-USB-GND`, `TP-J-USB-SHIELD` | [D] Cypher physical/ESD baseline; fixture grounding review |
| `BRIDGE_RESET_N` | J local reset network -> FT232H | LOW reset; HIGH released; production resistor exception | `TP-J-RESET-N` | [D] DEC-102/Cypher reset circuit |
| `BRIDGE_VREGIN`, `BRIDGE_VCCD`, `BRIDGE_VCCIO`, `BRIDGE_VPLL`, `BRIDGE_VPHY` | P 3V3 branch -> J native pins | Supply; 3.3 V nominal [D] | `TP-J-<native-supply>` | [D] DEC-102; VCCD INPUT in this mode |
| `BRIDGE_VCCA`, `BRIDGE_VCORE` | FT232H internal LDO -> local bypass | Internal 1.8 V [D], not 3V3 | `TP-J-VCCA`, `TP-J-VCORE` | [D] Cypher; never connect external 3V3 |
| `BRIDGE_OSCI`, `BRIDGE_OSCO`, `BRIDGE_REF`, `BRIDGE_TEST` | J crystal/bias/static network -> native pins | Oscillator/analog/static exceptions; no assertion semantics | `TP-J-OSCI`, `TP-J-OSCO`, `TP-J-REF`, `TP-J-TEST` | [D] native circuit; oscillator probe loading qualified |
| `BANANA_5V_RAW`, `BANANA_RETURN`, `5V_PROTECTED`, `BULK_STORE_NODE` | Banana -> protection/storage -> distribution | Supply/reference; storage may remain charged after input removal | `TP-P-RAW`, `TP-P-RETURN`, `TP-P-PROTECTED`, `TP-P-STORE` | [P] PoC fixture, not USB power |
| `SHUNT_<branch>_HI/LO` | Kelvin taps of each selected branch -> instrument | Differential analog; no active-low assertion | `TP-P-<branch>-SH-HI/LO`; local I/O branch equivalent | [P] instrument addition; branch list R4 |
| `DIMMER_RAW_PWM`, `DIMMER_PWM_N`, `DIMMER_TIMING`, `RV1_WIPER` | U timer/passives -> U MAX10 | Raw/native and analog exceptions; LOW-time for normalized PWM | `TP-U-DIM-RAW`, `TP-U-DIM-N`, `TP-U-DIM-T`, `TP-U-RV1` | [O] PWM-as-data; not LED supply chopping |
| `WAKE_RAW`, `WAKE_N` | U tactile -> debounce -> U MAX10 | LOW press, released HIGH by internal pull-up; analog transition raw | `TP-U-WAKE-RAW`, `TP-U-WAKE-N` | [O] unlit, debounce component; no cipher output |
| `KEY_<site>_N`, `SHIFT_N` | Selected I switch bank -> I mux / H bottom side | LOW press; released HIGH via selected powered FPGA input | `TP-I-KEY-<site>`, `TP-I-SHIFT-N` | [P] representative key fixtures; no numerical table |
| `NORMAL_{R,G,B}_N`, `PRESSED_{R,G,B}_N`, `SHIFT_{R,G,B}_N` | I-local selection -> I drivers | LOW command; HIGH off-command; startup actual state qualified | `TP-I-<bus>-<channel>` per member | [O] Input-local only; NEVER cross into O |
| `OUT_CASE_N`, `LENS_<site>_N`, `OUT_{R,G,B}_N` | H top side -> O-local selection/drivers | LOW shifted-case / lens-select / PWM; idle HIGH | `TP-O-CASE-N`, `TP-O-LENS-<site>`, `TP-O-RGB-<channel>` | [O] final case, one lens; no Input Shift connection |
| `ENC_DATA_DISPLAY_{0..5}_N` | H bottom side -> I edge six-LED display | LOW bit-assertion at display adapter; idle HIGH when off | `TP-I-DISPLAY-<0..5>` | [O] six-bit observation only; PoC complemented working interface |
| `I_INHIBIT_N`, `O_INHIBIT_N` | Own HID-side control -> own drive stage | LOW inhibit; startup qualified by separate hardware path | `TP-I-INHIBIT-N`, `TP-O-INHIBIT-N` | [P] per-section startup safety; native-enable adaptation needed |
| `I_READY_N`, `O_READY_N` (reserve) | Own HID-side user pin -> own ready gate | LOW ready; HIGH not-ready via internal pull-up; exact availability [U] | `TP-I-READY-N`, `TP-O-READY-N` | [P] application-ready test interface, not automatic CONF_DONE |
| `LOCAL_DRIVER_PROTOCOL_<I/O/family>` (option) | Own HID pins -> own external driver/pixel | Native clock/data/ack exceptions; idle from qualified selected part [U] | `TP-<I/O>-DRV-<native-signal>` individually after device selection | [P] no cross-HID bus; exact members G2 |
| `MAX10_<U/H>_SUPPLY/CONFIG/CLOCK` native sets | Own local support blocks -> own MAX10 | Supply/reference/native protocol exceptions; exact pins/members [U] | `TP-<U/H>-<native-name>` per qualified member | [M] family envelope; exact SC/E144 support G2 |

Additional device-specific nets are bounded [U] sets, not invented pin assignments. G2 closure
requires expansion from exact controlling package/driver documents and all crossing probes.
No unlisted optional bus is implicitly approved. Native data protocols are a justified exception
to the owner's active-low naming, not a change of application meaning.

## 3. Jumper and option matrix

Default means proposed initial test setup [P], not an owner-selected production winner.
All topology, rail, startup, shunt and protocol changes: **board off, USB disconnected, stored
energy discharged and measured safe**. Never move a jumper that shorts driven outputs.
RV1 is the intended live control; large passive changes require the same powered-down state.

| Option ID | Section | Function | Proposed initial setup | Alternatives | Test enabled / safe-to-change |
| :--- | :--- | :--- | :--- | :--- | :--- |
| OPT-IN-TECH | I | Select populated keyboard region / drive family | Plain RGB external mux reference | Integrated select, scanned, addressable, external driver | Equal-brightness/current; cold change, unselected outputs isolated |
| OPT-IN-MUX | I | Source of NORMAL/PRESSED/Shift triplets | External reference muxes | HID-generated local triplets, separately measured | Integration/pin demand; cold, break-before-connect |
| OPT-IN-KEYBANK | I | Physical switch bank to shared Input test bus | Reference region | One selected alternate region; never parallel distinct selectors | Same stimuli; cold change |
| OPT-IN-DRIVE | I | Plain-emitter limiting/driver path | Resistor-limited translated discrete path | Qualified constant-current path / scan path | Low-current colour consistency; cold change |
| OPT-OUT-DRIVE | O | Lens driver bank | Shared RGB source, individual one-hot lens sinks | Qualified constant-current or pixel bank | Cheapest lens solution; cold, one enabled bank |
| OPT-OUT-CASE | O | Case/lens stimulus source | H top-facing interface | Isolated external LOW-active test stimulus | Output independence; cold, no parallel drivers |
| OPT-START-<I/O>-<family> | I/O | User-visible startup mode | DARK-compatible path | LIT-compatible path; optional passive-limited DIM start | Cold/reconfigure UX; cold selection, no FPGA hard rail tie |
| OPT-ENABLE-<I/O>-<family> | I/O | Driver enable/default override | Normal hardware-limited path | Disabled driver, controlled startup override | Dark/lit confirmation; cold, current limit never bypassed |
| OPT-POLARITY-<I/O>-plain | I/O | Startup branch direct/inverted | DARK startup, fixed LOW-active runtime | LIT startup branch plus qualified takeover; runtime unchanged | Pulled-HIGH response; cold change, separate outputs not tied |
| OPT-BIAS-<I/O>-plain | I/O | Driver-side bias passive option | Qualified driver bias; FPGA internal pull-up untouched | Accessible driver-side pull-down / isolated forced-lit branch | Ramp comparison; cold; external FPGA pull-up excluded |
| OPT-READY-<I/O>-<family> | I/O | Optional driver enable gate / takeover source | Enable gate bypass; paired startup needs qualified takeover | Qualified user-pin or isolated bench marker; native-status comparison only if valid | Startup handoff; cold; not guaranteed by CONF_DONE |
| OPT-DIM-RANGE | U | Full versus experimental RV1 duty span | Full measured usable span -> brightness 0-255 | Replace endpoint/charge/discharge passives for 15%-70% experiment | Range/perception; passive replacement cold |
| OPT-DIM-TUNE | U | Timer tuning passives | Nominal qualified timer network | Large pads: endpoint A/B resistors, charge/discharge diodes, timing capacitor | Frequency/duty interaction; cold; no unspecified capacitor values |
| OPT-DIM-STIM | U | Dimmer source | Timer/RV1 | Isolated external 3V3-safe PWM input; endpoint test static levels where qualified | PWM-data interface tests; cold source selection |
| OPT-WAKE-DEB | U | Hardware debounce | Internal-pull-up-fed RC plus two Schmitt inversions | Same conditioner without added RC, qualified dedicated debouncer patch | Bounce/timing; cold passive/topology change |
| OPT-TIMEOUT | U | Optional timeout experiment | Disabled | Enabled by owner-provided test image/interface configuration | Dim/wake UX; no timeout requirement/default change |
| OPT-REG | P | Local stable 3V3 source | Qualified LDO branch | Qualified buck path; mutually exclusive external bench substitution | Loss/ripple/ramp; cold, no paralleled sources |
| OPT-LEDRAIL-<I/O> | I/O | Own LED supply | Qualified existing 5V / 3V3 branch as emitter needs | Own local LED regulator, independently isolated | Efficiency/headroom; cold; never parallel rails |
| OPT-PROTECT | P | Banana input protection path | Qualified reverse-polarity/overcurrent path | Isolated passive-fuse/diode comparison; guarded bypass test path | Drop/inrush; cold; bench limit, no unsafe fault test |
| OPT-STORE | P | Bulk storage bank selection | GRS entry bank retained | Additional replaceable capacitor bank / isolated storage connector | Startup/inrush/discharge; cold, stored-energy check |
| OPT-SHUNT-<branch> | P/I/O | Measurement insertion | Kelvin-accessible shunt or calibrated link | Qualified alternate shunt range / ammeter insertion | Branch power; cold, no ground-plane cut |
| OPT-JTAG-U | J/U | USM TAP participation | Included | Physical data bypass plus TCK/TMS/config isolation | HID-only programming; cold; disconnect U TDO before bypass |
| OPT-JTAG-H | J/H | HID TAP participation | Included | Physical data bypass plus TCK/TMS/config isolation | USM-only programming; cold; disconnect H TDO before bypass |
| OPT-JTAG-SOURCE | J | Programming source | Self-powered FT232H | Isolated external JTAG header at qualified levels | Bridge comparison; cold, one source; header does not power board |
| OPT-JTAG-DAMP | J | Source/return damping | Production circuit values at matching locations | Accessible qualified replacement passives | Ringing/loading; cold; retain protocol bias baseline |
| OPT-DISPLAY | I | Six binary LED instrumentation | Display disabled for power ranking; enable for code observation | Calibrated illumination/display branch | Debug overhead; cold supply change |

Bias/polarity/enable/ready rows are **four distinct startup experiment methods**, not four
mandatory redundant circuits per LED. Section C7.3 settles their population per family.
Option selection must isolate unused output/data paths as well as LED power; merely removing
an LED supply can back-power a device through data.

## 4. Test-point and instrumentation index

### 4.1 Probe scheme and placement

| Probe family | Required locations and placement |
| :--- | :--- |
| `TP-UI`, `TP-UO`, `TP-IU`, `TP-UH`, `TP-JU`, `TP-JH`, `TP-HJ` | Every indexed interface member individually, on each actual section crossing |
| `TP-PU/PI/PO/PJ/PH` | Relevant incoming/outgoing supply, both shunt sides and nearby GND at each crossing |
| `TP-<boundary>-GND` | Every boundary, even where GND is a plane rather than a skinny "trace"; multiple return probe locations where needed |
| `TP-<boundary>-<net>-Xn` | Extra physical crossing of any routed signal/rail through an intervening section |
| `TP-U-*` | Raw/conditioned wake, timer output/timing/wiper, USM supply/ramp/config/clock |
| `TP-I-*` | Each key node, shared Shift, mux inputs/outputs, native gates, LED-current paths, display bits |
| `TP-O-*` | Own case/select/mux/native-gate/current nodes, each representative lens branch |
| `TP-J-*` | USB/bridge supplies/native supports, source/TDO return, buffers/damping, isolation contacts |
| `TP-P-*` | Banana raw/protected/store/discharge/regulator/load terminals and every branch Kelvin pair |

"Test access everywhere" means observable functional nodes and individual option boundaries,
not damaging probe stubs on every oscillator/differential node. Sam must choose accessible,
short-stub differential/clock probe lands with loading review; Casey must specify suitable probes.
Use labels readable from the bench, access without removing keycaps where practical, ground
adjacent to fast signals, protected shunt clips and no probe slips between supply and signal.
Maintain continuous GND; signal probes do not authorize ground splits.

### 4.2 Current and energy accounting

| Metered branch | Purpose | Inclusion/exclusion |
| :--- | :--- | :--- |
| Raw banana/protected total | Whole-board input and protection loss | Storage charge/discharge separately identified |
| 3V3 regulator input/output | Conversion loss/ripple/ramp | Own regulator overhead included |
| USM logic | Timer, theme generator, wake/timeout overhead | Excludes bridge and HID |
| Shared HID logic | Common-device overhead | Report separately; never arbitrarily all assigned to I or O |
| Input selection/driver logic | External mux/adapter overhead | Unselected regions isolated; measurement path documented |
| Input LED, per selected option | Actual emitter/driver current | Compare at matched optical output and stimulus |
| Output selection/driver logic and own LED branch | Output cost independent of Input | Only one lens per active bank; unselected banks isolated |
| JTAG bridge | Programming/idle overhead | USB attached/detached state recorded |
| Six-bit display / optional debug | Debug overhead | Disabled for winner ranking unless explicitly included |
| Storage node / additional bank | Inrush, droop, discharge energy | Capacitor voltage and effective capacitance recorded |

Shunt selection remains a parameter: choose from maximum **qualified** branch current and
instrument resolution; verify burden voltage and resistor power `P=I^2*R` [C].
Current `I=V_shunt/R_shunt` and energy `integral(V_branch*I_branch dt)` [C] require actual
calibration/measurement. Differential/Kelvin measurement avoids lifting common GND.
Storage energy `E=0.5*C*(V_start^2-V_end^2)` [C] excludes ESR/converter loss; usable energy
comes from the measured branch integral. Set safe discharge voltage from qualified selected
parts and instrument access, not an invented universal threshold.

## 5. Pin-budget worksheets

### 5.1 Budget rules

These are **board interface demand worksheets**, not FPGA implementation or actual assignments.
Available user I/O, dedicated pin functions, bank restrictions and top/bottom capacity for
`10M04SCE144I7G` remain [U]. A 144-pin package name is not 144 user I/O.
Exact qualified package/device support and an owner-compatible pin allocation are G2.
No production connector pin is treated as spare.
Compare actual proposed pins with the production Encoder_Module/HID allocation before capture:
prefer unallocated pins [O] Entry 1, and record every necessary conflict as a PoC deviation.
The current MAX II map cannot establish SC/E144 availability; no production reassignment here.

USM themes fan out to two HID sections using twelve source outputs. For integrated-selection
comparisons, H receives twelve physical inputs on the I-facing side and twelve on the O-facing
side: intentionally no shared theme-selection input/internal selected-bus shortcut across I/O.
External mux reference paths still consume USM PWM without passing through H.
Within a HID section, mutually exclusive drive profiles may share a **documented patch-selected
pin group**; no two driven outputs or independently powered banks may be tied together.

### 5.2 USM MAX10

| Function | Direction | Planned user-pin demand [C/P] | Location / qualification |
| :--- | :--- | :--- | :--- |
| Theme C1-C4 RGB | Out | 12 | I/O-facing U side, each output star-routed to both sections |
| Normalized timer PWM | In | 1 | U-local, 3V3-safe LOW-time waveform |
| Raw wake pull-up/bias input | In | 1 | U-local; RC BEFORE buffer needs bias here |
| Conditioned wake | In | 1 | U-local; two inversions preserve active-low press |
| Space / Enter returns | In | 2 | U side facing I; same raw nodes feed I key muxes |
| Optional activity | In | 1 | U facing I; disabled/unpopulated default, reserve only |
| Qualified external clock option | In | 1 | U-local; necessity and availability [U] |
| Status/test/ready reserves | In/out | 2 | Provisional user pins, not presumed native status pins |
| Uncommitted bench-test reserves | In/out | 2 | Proposed margin, not verified spare capacity |
| **Provisional total user I/O** | | **23** | [C] 12+1+1+1+2+1+1+2+2; assumes listed optional interfaces |
| Native TCK/TMS/TDI/TDO | Native JTAG | 4 native contacts, not added as user I/O | [U] exact SC/E144 assignment |
| Supply/GND/pad/configuration native contacts | Native | [U] | Enumerate exact document pins before capture |

Dedicated debouncer or native configuration choices may change user-pin demand. If the raw
bias input cannot remain pulled-up as required through configuration/user mode, the debounce
reference needs requalification; do not quietly add an external pull-up.

### 5.3 Shared HID MAX10

Representative selected keyboard region: twelve sites [P], comprising eight ordinary cipher
keys, Space, Enter and two physical Shift keys. The two Shift switches form one logical
active-low node, and Space/Enter go to U, leaving nine proposed H key inputs [C: 8+1].
Manual selection connects one region; unselected switch/mux/driver banks must be fully isolated
from live inputs, theme feeds and supplies as necessary to prevent floating-powered logic and
back-power. Actual bank-isolation hardware is G2, not merely a LED-power jumper.

| Function | H side / direction | Demand [C/P] | Profile / assumption |
| :--- | :--- | :--- | :--- |
| Output copies of twelve theme signals | Top-facing / in | 12 | Required only for integrated Output comparison; separate physical inputs |
| Final-case indicator to own Output mux | Top-facing / out | 1 | Active-low case interface, derivation outside board scope |
| Three representative one-hot lens selects | Top-facing / out | 3 | One selected O bank; no nine-lens parallel driving |
| Optional integrated RGB triplet | Top-facing / out | 3 | Compare external mux; not shared with Input |
| Own driver inhibit / ready | Top-facing / out | 2 | One enabled Output family at a time |
| Pixel data reserve | Top-facing / out | 1 | Native protocol exception |
| External-driver interface reserve | Top-facing / in/out | 2 | Assumes two-wire local controller class; actual matrix interface [U] |
| **Output-side user demand** | | **24** | [C] 12+1+3+3+2+1+2 |
| Input copies of twelve theme signals | Bottom-facing / in | 12 | Physically distinct from Output copies |
| Ordinary cipher keys plus logical Shift | Bottom-facing / in | 9 | Selected region; Space/Enter inputs belong to U |
| Input drive-profile pin group | Bottom-facing / out | 15 | [P/C] 3 row + 4*3 colour-column scan lines; alternatively 9 pair/Shift outputs use subset, never simultaneous |
| Six binary display controls | Bottom-facing / out | 6 | Remain reserved even when display power is off |
| Own driver inhibit / ready | Bottom-facing / out | 2 | One enabled Input family at a time |
| Pixel data reserve | Bottom-facing / out | 1 | Native protocol; no assumed HIGH startup colour |
| External-driver interface reserve | Bottom-facing / in/out | 2 | Two-wire class assumption, native bias qualification [U] |
| Optional activity to U | Bottom-facing / out | 1 | Only for timeout experiment, disabled default |
| **Input-side user demand** | | **48** | [C] 12+9+15+6+2+1+2+1 |
| External clock option | Support-facing / in | 1 | Qualification [U] |
| General status/test reserves | Support-facing / in/out | 2 | Additional driver/status needs may consume these |
| **Provisional H user demand** | | **75** | [C] 24+48+1+2; not verified to fit E144 or required sides |
| Native JTAG contacts | Support-facing | 4 native contacts | [U] actual positions, not user-I/O capacity |
| Supply/GND/pad/native configuration | Support-facing | [U] | Do not force native power pins onto convenient sides |

The fifteen-pin scan estimate assumes a proposed 3x4 RGB lighting matrix, not scanned keyboard
contacts. Each mode needs qualified current/blanking hardware. A different driver can require
extra latch/clock/fault/reset signals; the 75 count is not a bound on every unknown candidate.
A direct full 42-key RGB-output approach needs 126 colour outputs alone [C: 42*3], before key/
support signals, and is not the proposed test architecture.

If 48 bottom-facing user pins are unavailable, first exploit within-Input profile reuse or
external logic/driver current stages with separate local interfaces; then revise region/profile
simultaneity. Do not move Input functions into Output-facing pins silently, and do not ask the
owner to certify a datasheet fact. Sam/Morgan must close this fit from exact local package data.
A board cannot be declared capture-ready while this worksheet remains unvalidated.

## 6. Component and data readiness matrix

### 6.1 Status rules

Candidates listed below already exist in local BOM/datasheets, except the owner-supplied MAX10
MPN. They are **not new selections or BOM rows**. No supplier PN is changed or questioned.
Murata is excluded. Component rows describe functional classes/data readiness, not procurement
tables or assigned RefDes. A library's generic package label is not a proven pad map.

S/F/3D = symbol / footprint / model file status. "Present" means local file/property inspection,
not pad-map, ERC, model-path resolution or fit approval. "No linked model" means no model link
was found in the candidate footprint, not proof a model is unavailable elsewhere.
Missing design data cannot be repaired by web lookup in this task.

| Functional block / class | Local candidate / authority | Local datasheet status | S/F/3D status [D/U] | Action / gate |
| :--- | :--- | :--- | :--- | :--- |
| Two single-supply FPGAs | [O] `10M04SCE144I7G` | Family Intel PDF only; no MAX10 MD found; exact SC/E144 pin/support data [U] | No matching candidate found in reviewed local library; all [U] | Owner exact device/package/config guide; Sam validated symbol/footprint/pad map; G2 |
| MAX10 reference support | EPT `10M04SAE144` schematic, SA dev-system manuals | Local PDFs present | SA reference does not qualify SC library or exposed pad | Do not reuse pinout/features/current without exact SC evidence; G2 |
| Quad 2:1 logic mux | Existing `74HC157PW-Q100,118`, consolidated BOM | `74HC_HCT157_Q100-datasheet.md` + PDF | S/F present; generic `SOP65P640X110-16N`; no linked 3D | Verify TSSOP pad geometry, supply, select ordering and LOW-forcing disable; G2 |
| Driver polarity / debounce conditioner | Existing `NL27WZ14DFT2G-Q`, local library/datasheet | `NL27WZ14-D.md` + PDF | S/F present; `SOT65P210X110-6N`; no linked 3D | Verify thresholds, two-inversion wake, native output/startup and partial-power operation; G2 |
| Dimmer timer | Existing `MIC1555YM5-TR`, BOM | `MIC1555-datasheet.md` + PDF | S/F present; `SOT95P280X145-5N`; no linked 3D | Qualify duty range/frequency/tuning passives and 3V3-safe PWM; G2 |
| RV1 potentiometer | Existing `3310P-001-503L`, local library | `Bourns-3310-datasheet.md` + PDF | S/F present; model file linked/present | Match exact value/taper/adjustment mechanics to range network; G2 |
| Wake tactile | Existing `B3F-1070`, BOM | `omron-en-b3f-switch-datasheet.md` + PDF | S/F present; footprint named `B3F1060`, linked `B3F-1070.stp` exists | Footprint-name mismatch requires dimensional/pin qualification, not MPN change; G2 |
| Wake RC / passive tuning | Resistor/capacitor/diode classes; existing local passive families | Resistor/MLCC/diode local MD/PDF; exact values not selected | Exact large pad/footprint choice [U] | Derive from thresholds/bias/time/rating; accessible pads; G2 |
| Dedicated debounce alternative | Device class only, no invented MPN | Controlling local candidate missing [U] | [U] all | Supply exact candidate document before populated capture; patch can remain unpopulated by approved scope |
| Keyboard switch / south optics | Cherry MX2A local datasheet; owner sample | `Cherry-MX2A SILENT RED-datasheet.md` + PDF; mechanical LED drawing insufficient | Complete switch/LED footprint [U], no matching model found | Exact variant, cap/stabilizer/south-emitter sample/drawing; G2 |
| Hot-swap socket | Existing `PG151101S11`, local canonical library | `HanElectricity-CPG151101S11-16-datasheet.md` + PDF | S/F present; `PG151101S11.stp` linked/present; vendor SW variant also present | Check underside mirror/orientation, holes, assembly face; does not establish south LED; G2 |
| Plain RGB emitter | Existing local RGB LED datasheets including `WP154A4SEJ3VBDZGW-CA`, `Kingbright-APFA2507Y2G2C_C2`; no selection | Local MD/PDF present; applicability to owner south path [U] | Exact selected emitter S/F/3D [U] | Owner/sample pinout, common-anode/cathode, dimensions, optical/rating data; G2 |
| Addressable pixel | Existing local SK6812MINI-E / Adafruit-4960 source | `Adafruit-4960_SK6812MINI-E_REV02_EN.md` + PDF | Exact pixel S/F/3D [U]; no matching model found in reviewed model folder | Supply exact actual pixel variant; check power/data/startup/mechanics; G2 |
| External PWM controller | Existing local PCA9685 source | `PCA9685-datasheet.md` + PDF | Exact selected package/library [U] | PWM outputs need separate current drive; local protocol/bias exception qualification; G2 |
| True matrix/current-control driver | Part class only | No selected controlling local candidate [U] | [U] all | Owner/local qualified candidate needed; do not call PCA9685 a matrix constant-current driver |
| Plain source/sink stages | Existing `SQ2319ADS-T1_BE3`, BSS138 family, local BOM | `vishay-sq2319ads-datasheet.md`, `BSS138-onsemi-datasheet.md` + PDFs | SQ S/F/model linked/present; exact `BSS138` symbol not found, variant status [U] | Match package/voltage/current; 5V high-side requires gate translation qualification; G2 |
| Lens / diffuser fixtures | Existing production output geometry plus owner sample | Exact optical/material/dimensions [U] | Exact selected mechanical model [U] | Owner actual lens/diffuser/mount dimensions; G2 |
| FT232H USB-JTAG bridge | Existing `FT232HL-REEL`, BOM / DEC-102 | `FT232H-datasheet.md` + PDF | S/F present; `QFP50P900X900X160-48N`; no linked 3D | Preserve self-powered supplies/bias/presence sense; validate native pad map; G2 |
| TCK/TMS buffer | Existing `SN74LVC2G125DCUR`, Cypher/library | `sn74lvc2g125-datasheet.md` + PDF | S/F present; `SOP50P310X90-8N`; no linked 3D | Preserve reference enable/damping; isolate sources/TAPs; G2 |
| Bridge crystal / bias | Existing `435F12012IET`, Cypher/BOM; existing passive classes | Local CTS crystal/passive MD/PDF | Exact assembly/model qualification [U] | Retain reference 12MHz/33pF/REF network; no speculative oscillator probing |
| USB connector / ESD / presence path | Existing Cypher connector/protection circuit classes | Local Molex/ESD/FT232H MD/PDF, exact PoC connector [U] | Selected S/F/3D [U] | Match owner bench cable, self-powered detection/EEPROM and grounding; G2 |
| Banana / load / jumper access | Connector/jumper/test-terminal classes | Exact bench-accessible candidates [U] | [U] selected parts | Owner connector method/stock or documents; ratings/access safety G2 |
| 3V3 LDO | Existing `TPS75733KTTRG3`, BOM | `tps757-datasheet.md` + PDF | S/F present; footprint named `TPS75933KTTR`; linked TPS757 model exists | Verify actual pad/thermal geometry despite generic name; stability/thermal/ramp G2 |
| 3V3 buck / local LED regulator | Regulator classes, EPT buck reference only | Exact selected locally supported candidate [U] | [U] selected parts | Qualified input/output/stability/EMI/layout data; G2 |
| Bulk entry capacitor | Existing GRS `CL31B106KBK6PJE` candidate | Local Samsung family MD/PDF | Exact selected library/model qualification [U] | Five 10uF bank per present rail, local bypass; actual voltage-bias capacity |
| Additional storage bank | Capacitor class; PM ADCR/LTC3350 are context, not PoC selection | Local PM/LTC3350/ADCR MD/PDF; exact additional bulk class/capacity [U] | [U] selected assembly | Confirm storage scale/capacitance/ESR/ratings/discharge before capture |
| Banana protection | Fuse/diode/controlled protection classes; local AP2331/LM74700/TPS sources are candidates only | Local MD/PDF present; suitability for chosen 5V load [U] | [U] selected assembly | Do not inherit system fuse thresholds without load/rating calculation; G2 |
| Current measurement | Kelvin shunt class; optional existing `INA219AIDR` observer | Local Susumu/Vishay shunt and INA219 MD/PDF | INA S/F present; `SOIC127P600X175-8N`; no linked 3D; shunt selected status [U] | External instruments baseline; telemetry not prerequisite; derive shunt burden/rating |
| Six-bit debug / startup witness | Ordinary LED / limiting/driver classes | Existing LED/passive source choices, exact selection [U] | [U] selected geometry | Own metered/disconnectable debug rail, accessible edge, no new numerical encoding gate |

### 6.2 Evidence qualification checklist

Before a block becomes "ready": identify exact controlling local datasheet revision, pinout and
ratings; reconcile symbol pin types/numbers and footprint pads/orientation; verify model path
and fit or explicitly waive nonessential 3D; calculate current/thermal/voltage/PWM/headroom from
qualified inputs; document startup/power-down behavior; enumerate native nets/probes; check
assembly/procurement constraints without changing protected MPN or supplier PN.
Native-driver pull-up requirements may conflict with no-external-pull-up preference: record the
exception or choose a documented compatible driver; never leave powered protocol inputs floating.

## 7. Layout inputs

### 7.1 Stackup and reference constraints

| Input | Proposed application / local evidence |
| :--- | :--- |
| Standard stackup | [D/P] GRS Section 2.3.1, `JLC041621-3313`: L1 signal/components, L2 solid GND, L3 power, L4 signal/shield |
| Physical copper/thickness | [D] Production Section 1.1: 2oz outer/1oz inner; nominal 1.6mm; not "2oz every internal layer" |
| PoC choice | [P] Start with standard 4-layer concept; dense shared-device/USB/driver routing may justify qualified 6-layer alternative during layout |
| JTAG/USB reference | [D] Production Cypher uses its own 6-layer PCBWay assignment; copying bridge circuit does not automatically copy that whole-board stackup |
| CI dimensions | [D] Local 4-layer outer 50Ohm 0.1425mm; 90Ohm diff 0.1468mm width / 0.2032mm spacing, subject to actual fab stackup validation |
| Canonical power rail | [D] GRS `3V3_ENIG` surface >=0.80mm and power pour; size other rails from qualified loads/actual copper, not hypothetical PoC currents |
| Ground | [D] Continuous reference plane, no skinny single return trace or isolation cut for measurement; local current-loop separation |
| Decoupling | [D] Five 10uF entry bank per present rail, per-IC bypass; MAX10 exact supply-pin count/support [U], no copied MAX II eight-cap count |
| Assembly | [D] Generic Spec-B L1-only conflicts with underside socket/owner key geometry; explicit PoC assembly-face exception G1/G2 |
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
| Grid pitch | [D] Cherry/local Input source 19.05mm |
| One active pitch envelope | [C] 3*19.05 x 4*19.05 = 57.15 x 76.20mm; not socket-only courtyard |
| Three side-by-side keyboard regions | [C] 171.45 x 76.20mm pitch area, before all margins/circuits |
| Three stacked regions | [C] 57.15 x 228.60mm pitch area, before margins/circuits |
| Whole-board width | [C] `W_I + W_USM + W_PJ + boundary/probe/edge margins`; unknown terms measured from qualified assemblies |
| Whole-board height | [C] `H_I + H_O + shared-device/probe lane + edge margins`; actual larger cap/stabilizer geometry may increase it |
| Additional bulk space | [U] From selected capacity/package and safe terminals/discharge clearance, not PM's full 50F bank by default |
| Lens regions | [P] Three representative lenses per enabled electrical option; fixture spacing from actual lens/diffuser drawing [U] |
| Alternatives | [P] Same-section replaceable coupons / revised region packing; preserve all technologies and the O/I/U/P/J boundaries |

Mechanical readiness needs actual cap/switch/LED/lens fit; neither socket courtyard nor pitch
proves the owner's recess/light path. Proposed outline remains a formula/envelope, not a made-up
manufacturing size. Owner G1 physical-capacity confirmation is not a before-test LED winner.

### 7.3 Placement and isolation rules

- Match concept C4 floorplan: O top-left, I bottom-left, U right, separate P/J zones far-right;
  H on O/I boundary, top-facing pins for O, bottom-facing for I.
- Put storage/protection/banana/load clips together; minimize charge/high-current loops; keep
  timing/wake and USB/JTAG away from noisy LED/regulator loops.
- Route independent USM theme branches to I and O; selected RGB and drive gates stay local.
  Space/Enter return to U; unlit wake and debounce remain U-local.
- Keep GND continuous; independently meter/isolate supply branches, not logic references.
  Isolation selectors must prevent powered data entering unpowered parts.
- Separate local LED current paths, logic/control and probe access; local LED regulator needs
  its own rail-plane/shielding/decoupling review, no Output/Input current sharing.
- Place external muxes/current stages near relevant emitters, accessible large tuning passives
  near their function, six-bit display at an accessible I edge, without obstructing keycaps.
- Place JTAG isolation/bypass and USB termination/ESD to preserve short real paths; avoid long
  off-board alternate-source stubs. Probe land access must not compromise SI/return paths.
- Treat shared-device native support as actual shared infrastructure, never permission to
  reuse per-HID selected palette signals or violate the required pin-facing allocation.
- Before layout completion, expand all crossing/native-net sets and attach physical probe/
  jumper placement, net labels and powered-down safe-change instructions to the atlas.

## 8. Decision register

Only real concept/capture inputs appear as G1/G2 questions. Owner choices expressly deferred
until probing remain G4. Engineering facts are resolved from documents, not voted on.
IDs are planning decisions, not new DEC-NNN files.

| ID / class | Question or data gate | Options / recommended default | Impact if unresolved |
| :--- | :--- | :--- | :--- |
| DECISION-CAPACITY G1 | Three representative keyboard regions and lens banks, versus smaller coupon approach? | Recommend three 3x4 regions with same-section patch reuse, three lenses per enabled O bank | Outline/circuit/connector capacity cannot be frozen |
| DECISION-START G1 | Confirm included startup tests and the distinction between pulled-HIGH and driver polarity | Recommend plain DARK/LIT path, family enable, accessible driver bias, ready pads; no external FPGA pull-up | Startup jumper intent remains electrically ambiguous |
| DECISION-PROTOCOL G1/G2 | Literal active-low/no-external-pull-up language conflicts with native protocols/DEC-102 support | Preserve JTAG/USB/native data polarity and required bridge/native bias as explicit exceptions | Cannot reproduce production bridge or safely qualify native controller |
| DECISION-STORAGE G1/G2 | Does "bulk-cap store" mean configurable PoC bank or copied managed PM UPS? | Recommend GRS entry bank plus selectable additional capacitor class; not full 50F UPS | Protection/discharge/space/energy requirements unbounded |
| DECISION-ENDPOINT G1/G2 | Numerical full 0-255 versus physical timer 0%-100% endpoints | Recommend measured finite-duty endpoints represent full value span; isolated endpoint stimulus | Extra endpoint switching may be needed; MIC1555 source alone not sufficient |
| DECISION-ASSEMBLY G1/G2 | Approve user-face keys and underside socket/support exception | Recommend explicit PoC face definition and qualified two-face assembly as needed | Generic L1-only rule conflicts with socket/LED fit |
| DECISION-DEVICE G2 | Exact SC/E144 ordering/package and support documents missing | Owner supplied `10M04SCE144I7G`; obtain authoritative local pinout/config/power guide | No safe support circuit, pin allocation or verified capacity |
| DECISION-PINS G2 | Does side capacity meet 24 O / 48 I / support demand and production-unallocated-pin preference? | Engineering closure from exact data/current maps; justify necessary PoC deviations, reuse within-HID profiles/external logic | Shared H placement/option coverage cannot be captured reliably |
| DECISION-CONFIG G2 | Required SC config/native pull networks versus no external FPGA pull-ups | Keep application internal bias; allow only documented essential native support after explicit exception | Startup/programming reliability not established |
| DECISION-EMITTER G2 | Exact keyboard/pixel/lens emitter variant, pinout, south optical/mechanical fit | Owner sample/document; retain all experiments whose fit is qualified | Current limiting/footprint/aperture/drive polarity cannot be assigned |
| DECISION-DRIVERS G2 | Exact constant-current/matrix/native interface candidate data missing | Existing documented PWM-plus-drive path; true matrix patch only with supplied local controlling data | Undefined channels/pins/default state/limits; do not fabricate MPN |
| DECISION-DEBOUNCE G2 | RC values and native buffer behavior under weak pull-up spread | Recommend two-inversion RC conditioner with separate raw bias pin; dedicated alternative only if qualified | Wake component cannot guarantee cleaned LOW-active signal |
| DECISION-DIMVALUES G2 | Timer/RV1 frequency and tuning passive values | Derive from local timer/actual capture interface; keep large endpoint/charge/discharge/cap pads | Full useful span and input compatibility not verified |
| DECISION-POWER G2 | Protection/regulator/rail/shunt/storage qualified components and maximum safe loads | Metered LDO baseline, isolated buck/LED-rail alternatives; use rated data and calculations | Cannot size thermal, limits, discharge or current loops |
| DECISION-USB G2 | Exact bench connector and VBUS-loss/EEPROM/reset/bias replication | Preserve local FT232H self-powered reference/DEC-102, USB presence only | Backpower/suspend/programming behavior undefined |
| DECISION-ACCESS G2 | Bench terminal/jumper/large-pad method and available instrument capabilities | Owner stock/docs; clip-safe pads plus differential/Kelvin instrumentation | Instrument burden/access and safe connector ratings unknown |
| DECISION-LAYOUT G3 | Stackup, assembly face, shared-device escape, full crossing list/CI/shielding | Start standard 4-layer; documented qualified alternative if necessary | Manufacturing/return/probe and current-loop sign-off incomplete |
| DECISION-BRIGHTNESS G4 | Low-but-legible default and final LED current | Measure optical/perceived brightness and whole-option power; nonzero battery baseline | Not a concept/capture blocker; final winner/default deferred |
| DECISION-RANGE G4 | Final dimmer range, including owner 15%-70% hypothesis | Compare full span and replaced-passive narrower setups | Not a concept/capture blocker |
| DECISION-STARTUX G4 | Preferred dark/lit/dim/ready startup experience | Compare native family and labelled surrogate separately | Not a concept/capture blocker |
| DECISION-TIMEOUT G4 | Timeout duration/dim level and whether useful | Disabled by default; optional USM test configuration | Not a requirement or capture blocker |
| DECISION-WINNER G4 | Final keyboard/lens technology | Select after recorded power/optical/UX tests | No premature component/production commitment |

No open question remains about Space/Enter shifted colours, digits/symbols, Shift shared logical
indication, wake illumination/pin ownership, theme-selection location or numerical ENC_DATA table.
Whether the **whole** package fits and how many useful tuning pads are needed are engineering
closure tasks: seven proposed passive positions (two endpoint resistors, two charge/discharge
resistors, two steering diodes, one timing capacitor) [P/C], subject to actual timer topology.
Do not ask the owner to supply a speculative PWM limit/current/threshold when source-derived
qualification or a PoC measurement is the right answer.

Independent bench-set per-section supply taps are not a new owner question: default is one
protected regulated source with independently metered/isolateable branches, plus **mutually
exclusive** external bench substitution for tests. Never parallel external/onboard sources.

## 9. Approval gates and handoff

| Stage | Required artifacts / responsible proposal owner | Authority |
| :--- | :--- | :--- |
| G1 concept | Owner reviews two R3 files; resolves concept capacity/startup/storage/protocol/endpoint/assembly interpretations | Izzy confirms concept; this is not capture/layout authorization |
| G2 capture preparation | Exact device/component/docs/library qualification; pin budget/side fit; option circuits/passive values/native-net expansions and safe current/energy limits | Morgan engineering data; owner supplies missing data/stock preferences |
| Capture authorization | Approved concept, G2 data, bounded option/circuit scope and handoff requirements | Separate explicit Izzy authorization for Sam |
| G3 layout | Exact footprint/face/floorplan/outline/stackup; return/thermal/CI/rail-loop/probe review | Sam, with Morgan review; separate authorized layout scope |
| Procedure preparation | Complete per-section plans, safe setup/configuration/probe atlas/expected-measured sheets | Casey with Morgan electrical data and Sam physical mappings |
| Build/test | Qualified populated assembly, safe setup, owner stimuli, documented options and measurement process | Explicit next-phase authority; no energizing unqualified circuits |
| G4 selection/production close-out | Recorded comparisons, uncertainty, owner decisions and approved follow-up specs | Izzy selects; no automatic production changes |
| Checkpoint | Coordinator updates discussion README/log and sanitized repo-local checkpoint package after delivery | Coordinator; no extra file written by Morgan here |

Sam handoff package: approved concept + readiness requirements, exact controlling local sources,
qualified symbols/footprints/3D or justified waivers, validated pin-facing worksheet, expanded
native/boundary nets, isolation/source-selection truth for every option, current/ramp/thermal/
limiting calculations, proposed assembly/stackup/floorplan, probe/jumper access and G3 checks.
No RefDes or actual capture files are included here.

Casey handoff package: requirement/test coverage matrix, per-section option ID list, expanded
probe/rail/shunt index, populated passive/driver limits, power-off/discharge/change procedure,
instrument capabilities/calibration assumptions, owner stimulus interface and expected-versus-
measured worksheets. Include native startup versus surrogate distinctions and uncertainty.
Writing internal FPGA logic or a numerical character table is not part of either handoff.

## 10. Carry-forward impacts on production documents

These are future review items **not applied** by this package.

| Area | Possible approved follow-up after results |
| :--- | :--- |
| Cypher-Input | Independent RGB/key selection, shared Shift indicators, south mechanics, chosen drive/current and power budget |
| Cypher-Output | Own final-case selection, chosen one-hot lens drive/optics; reconcile documented 40-versus-38 representative production count separately |
| USM | If adopted: twelve-theme-PWM implementation, dimmer interface/wake debounce/optional timeout; production definitive 16-signal maps not reassigned now |
| JTAG/Cypher | Two-TAP PoC does not automatically add production USM TAP or combine production Input/Output TAPs; topology requires separate approval |
| Power/standards | Actual measured MAX10/LED/driver currents, regulator losses, bias exceptions and approved assembly/stackup changes |
| DEC-035/base64 | `+`/`/` follow-up already tracked in README; existing DEC files append-only, no amendment written here |
| Production connector maps | Preserve approved mappings; PoC patch/12-PWM/display/instrumentation deviations documented, not silently propagated |
| Libraries/BOM | Qualified owner selections later; protected MPN/supplier numbers untouched; no new procurement row or RefDes now |

The PoC includes 12 source PWM lines rather than production's sixteen colour/illumination lines,
shared H rather than separate HID devices, an actual USM TAP rather than current USM pass-through,
representative regions rather than a complete keyboard/lens assembly, and removable instrumentation/
test rails/options. Each is a deliberate experimental deviation, not a production correction.

## 11. Consolidated data Izzy must supply or confirm before capture

Do not request post-test winners as prerequisites. This list separates owner-owned data from
engineering closure. If a document is unavailable locally, supplying it is a G2 action, not a
license for an unrequested web search.

| Required input | Owner action / recommended assumption | Closure |
| :--- | :--- | :--- |
| Concept interpretations | Confirm proposed three regions/lens capacity, startup methods, storage scope, protocol/native bias exceptions and assembly-face approach | G1 |
| Dimmer endpoint intent | Confirm numerical 0-255 over measured usable PWM span, not literal guaranteed timer 0%-100% | G1/G2 |
| Exact MAX10 data | Supply authoritative `10M04SCE144I7G` ordering/package pinout, bank/user-I/O availability, power/configuration/unused-pin/ramp support documentation | G2; highest-priority blocker |
| Actual switch/keycap/plate | Exact variant, south light-path sample/drawing, socket mounting and Space/Enter cap/stabilizer geometry; reported recess dimensions verified | G2 |
| Plain/pixel emitter data | Actual candidate local datasheets/sample pinout, common-anode/cathode, mechanical/emitting face, recommended current/PWM limits and native startup behavior | G2 |
| Lens/diffuser data | Actual dimensions, material/mounting/spacing sample; representative three-lens option footprint | G2 |
| Driver candidates | Exact local constant-current/matrix/pixel-interface candidate docs; if absent, explicitly approve unpopulated patch scope rather than guessing circuit/MPN | G2 |
| Power/storage candidates | Owner stock/connector method or local candidate documents; added capacitor scale/ratings/ESR, safe discharge, protection/regulator/LED-rail data | G2 |
| Bench access/instruments | Banana/USB/JTAG cable and terminal preferences/stock, soldering pad needs, instruments/probe/shunt resolution capabilities | G2 |
| Native support exceptions | Confirm preservation of required DEC-102 bridge/JTAG bias and any source-proven native configuration/driver bias exceptions | G1/G2 |
| Test stimuli/interface | Owner-provided test inputs/images sufficient for low-active themes/case/lens/display and optional timeout; no request to explain numerical encoding | Before tests; electrical levels/loads before capture |
| Fabrication/assembly limits | Current local fabricator stackup/maximum panel and assembly constraints if chosen process differs from local baseline | G3; outline constrained before fabrication |

Engineering, not owner judgment: validate library pin/pad/model mappings, derive timer/RC/current/
shunt/thermal values, close 23/75 user-pin demand against exact sides and native contacts, qualify
startup behavior/source isolation, expand all native/boundary sets and build the physical atlas.
Those tasks cannot be declared complete from family/reference data alone.

No hardware or production file is changed. Only the two named Round 3 documents are created;
the coordinator owns subsequent discussion/checkpoint bookkeeping.
