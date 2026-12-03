# Keyboard and LED PoC - Options Analysis, Round 3

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-27  
**Status:** Consolidated proposal for Izzy's review; not an approved design  
**Scope:** Board concept, illumination options, interfaces, instrumentation and capture readiness.

> PROPOSAL ONLY. Concept confirmation and separate authorization are required before schematic
> capture or PCB layout. No production connector reassignment, component selection, RefDes
> assignment, BOM change or DEC is authorized. This package creates only this document and
> `poc-capture-readiness-r3.md`; all earlier files remain unchanged.

## 1. Executive summary

Build one partitioned, self-powered test vehicle with two MAX10 devices: a USM stand-in and a
shared HID device. Compare selectable keyboard and lens technologies at matched perceived
brightness, not merely equal PWM numbers. The reference keyboard uses external logic muxes,
separate current-limited drivers and south-positioned plain RGB LEDs. Include integrated-selection,
scanning, addressable and external-driver experiments without choosing a production winner.

The owner decides the winners **after probing the board**. The following choices unlock the
concept/capture handoff; none asks the owner to predict the test result:

| Decision | Recommended proposal | Gate |
| :--- | :--- | :--- |
| Physical experiment capacity | Three numpad-sized keyboard regions, shared within Input by powered-down patch selection; small lens bank per drive option | G1 |
| Startup experiments | Per-family DARK/LIT path selection, independent driver enable, optional ready-gate pads; no external FPGA pull-up parts | G1 |
| Mechanical/assembly approach | Keys on user face; socket/support assembly requires an explicit PoC exception to generic single-side assembly guidance | G1/G2 |
| Source completeness | Supply exact SC/E144 device/package/configuration data and actual LED/lens/driver candidates before capture | G2 |
| Passive tuning and dimmer endpoints | Full 0-255 interface range from measured finite-duty PWM; endpoint encoding is an interface contract, not a 0%-100% timer guarantee | G1/G2 |
| Storage scale | Entry-bank bulk storage plus selectable additional capacitor class near banana inputs, not a copied full Power Module UPS | G1/G2 |

G1 = before concept approval; G2 = before capture; G3 = during layout; G4 = resolved by testing.
The companion readiness file contains defaults, impacts and the consolidated data request.
No winner, LED current, brightness default number, timeout duration or PCB outline is approved.

### 1.1 Evidence labels

| Label | Meaning |
| :--- | :--- |
| [O] | Owner input, Entries 1-14; later entries control earlier conflicting answers |
| [D] | Directly read local design, DEC, library or non-MAX10 datasheet; not necessarily measured |
| [M] | Controlling local Intel MAX10 family datasheet; page/table cited |
| [R1] | Earlier analysis only; not device evidence and not a basis for capture |
| [C] | Calculation with stated assumptions; not a measured value |
| [P] | Proposed configuration or default, subject to approval |
| [U] | Unverified or unavailable controlling data |

Document IDs for requirements, options and probe locations are planning identifiers, **not**
component RefDes, assigned FPGA pins or BOM entries. All new net names are PoC working names.

## 2. Change log versus Round 2

Round 3 controls all conflicts. The explicit carry-forward references below retain analysis,
not unresolved owner questions or unverified numerical claims. This document and its companion
contain the board rules needed to review the concept independently of Round 2.

| Round 2 section | Disposition | Controlling change / retained scope |
| :--- | :--- | :--- |
| 1 | Revised | Entries 9/14: many selectable options, not a winner selected before probing |
| 2 | Revised | Evidence [O] now Entries 1-14; proposal remains unauthorized for capture |
| 3.1 | Superseded by Sections 4-6 | Entry 9: active-low interfaces, HID-local selection, partitioned measurement |
| 3.2 | Superseded by Section 5 | Entry 9: two Input pair muxes local to Input; independent Output selection |
| 3.3 | Superseded by Section 5 | Entries 9/12/13: shared Shift C1/C4; no shifted-invalid colour exception |
| 3.4 | Revised by Section 6 | Entry 9: full brightness range and replaceable tuning passives |
| 3.5 | Carried with qualification in Section 7 | Integrated selection and scanning are comparisons, not FPGA implementation instructions |
| 3.6 | Carried with qualification in Sections 5/9 | Logic is not current drive; exact SC/E144 pin feasibility remains [U] |
| 4.1 | Carried unchanged in Section 5 | C1 normal, C2 pressed, C3 shifted baseline, C4 shifted+pressed |
| 4.2 | Superseded by Section 5 table | Entry 12 supersedes Entries 9/10 exceptions; Entry 13 confirms |
| 4.3 | Carried and clarified in Section 5 | Final cipher case chooses Output C2/C4; keyboard Shift does not |
| 4.4 | Superseded/excluded | Entry 9: numerical code/character table and internal FPGA logic outside board scope |
| 5.1 | Revised by Sections 7/8 | Option ranking is experimental; device data and mechanics gate populated options |
| 5.2 | Carried analytical method in Section 10 | Measure whole option and overhead separately; no absolute current winner |
| 5.3 | Carried with revised branches in Section 10 | Entry 9: metered section/option branches; production budgets unchanged |
| 6.1 | Carried and clarified in Section 10 | USM -> one HID TAP; latter represents Input and Output roles |
| 6.2 | Carried unchanged as production baseline | DEC-102 bridge, except documented PoC isolation/measurement additions |
| 6.3 | Carried unchanged in Section 10 | Does not demonstrate two HID TAPs or full production chain |
| 7.1 | Carried with expanded local review in Section 9 | Family PDF controls; EPT documents only SA reference designs |
| 7.2 | Revised by Section 9 / readiness Section 6 | Exact device support and library gaps explicitly gate capture |
| 8.1 | Superseded by Sections 4/6-10 | Entry 9 partition and duplicated per-HID selection/drive paths |
| 8.2 | Revised by Section 7 | South required; local socket geometry does not validate LED offset |
| 8.3 | Superseded by Section 10 / readiness Section 4 | Entry 9: probes on every crossing and rail/GND at every boundary |
| 8.4 | Revised by Section 6 | Entries 12/13: unlit tactile wake, hardware debounce, USM pin, optional timeout |
| 9 | Revised by Section 11 | Complete procedure/configuration/result-record structure, including startup UX |
| 10.1 | Superseded by Section 12 / readiness Section 8 | No character-table gate, shifted-invalid or wake-colour question |
| 10.2 | Carried unchanged in Section 12 | Production close-out only after tests and separate approval |
| 11 | Revised by Section 13 | Expanded local evidence; no web lookup, no unverified reference-board transfer |

## 3. Settled design rules

| Rule | Controlling evidence |
| :--- | :--- |
| Nominal 5 V banana supply; stable local `3V3_ENIG`; USB carries PC data, not board power | [O] Entries 1/4/5; [D] DEC-102 |
| Two MAX10s; working owner candidate `10M04SCE144I7G`; USM then merged HID TAP | [O] Entries 3/5 |
| USM exposes 12 RGB theme PWM signals; JTAG-loaded theme values, no I2C theme-loading prerequisite | [O] Entry 4; Entry 9 location clarification |
| Input and Output independently select colours in their own areas; do not share selected buses or driver loops | [O] Entry 9 |
| All application assertions and illumination PWM use active-low working interfaces; FPGA input pull-ups internal | [O] Entry 9; protocol/driver-pin exceptions in Section 5 |
| All ordinary keys, including digits, symbols, Space and Enter, use the same Shift mapping | [O] Entries 12/13 supersede Entries 9/10 |
| All Shift keys are one logical modifier and share one C1/C4 mux output; individual LED currents remain limited | [O] Entry 9 |
| Output lights one lens at a time, with C2/C4 selected from final cipher case | [O] Entry 4/9; not keyboard Shift |
| Wake is unlit tactile, hardware-debounced, to USM; never generates cipher data | [O] Entries 5/12/13 |
| Timeout belongs to USM, optional and disabled by default; battery default remains dim, not off | [O] Entries 5/13 |
| Full brightness value 0-255; manually replaceable large tuning passives; 15%-70% only an experiment | [O] Entry 9 |
| South/bottom switch LED light path mandatory; owner-reported dimensions not verified | [O] Entry 1 |
| Every boundary trace has a probe; GND and relevant rails have probes at every boundary | [O] Entry 9 |
| Production connector pin maps definitive; 12 PWM versus 16 colour/illumination lines is a PoC deviation | [O] Discussion README; [D] USM/HID specs |
| No numerical encoding table, encryption, internal FPGA implementation, invalid-key software or buzzer policy work | [O] Entry 9/12 |

## 4. Board architecture and floorplan

Five identifiable sections: O = Output, I = Input, U = USM, P = Power, J = JTAG.
The shared HID MAX10 is a component on the O/I boundary, not a sixth functional section.
"Top/bottom pins" means physically facing O/I after orientation, not assumed package pin numbers.

```text
----------------------------------+----------------------+------------------+
| O: OUTPUT LENS OPTIONS           | U: USM               | J: JTAG          |
| own selection, drive, LED branch | MAX10, 12 theme PWM  | USB data bridge  |
| only one lens per enabled bank   | dimmer, wake/debounce| damping/isolation|
|                                  |                      | far-right edge   |
| -------- HID MAX10 ------------- |                      +------------------+
| top-facing pins -> O             | independent theme    | P: POWER         |
| bottom-facing pins -> I          | branches to O and I  | bananas, protect |
| I: KEYBOARD OPTION REGIONS       | Space/Enter returns  | bulk, discharge  |
| own pair muxes, Shift/key muxes   | optional timeout     | regulator/shunts |
| south LEDs; edge six-bit display |                      | far-right edge   |
+----------------------------------+----------------------+------------------+
```

Positions are [P] in response to Entry 9, not a routed board or dimensional drawing.
Keep P/J distinguishable within the owner's far-right power/programming strip.

| Crossing | Allowed content | Excluded shortcut |
| :--- | :--- | :--- |
| U -> I | Twelve source theme PWM channels; proposed optional activity/timeout interface if needed | Selected NORMAL/PRESSED generated in U |
| U -> O | Independently routed copies of the same twelve source theme channels | Input-selected palette or keyboard Shift |
| I -> U | Space/Enter raw active-low returns; optional activity notification | Wake routed through HID or cipher path |
| J -> U / shared HID | TCK, TMS, serial-chain data and qualified configuration access | Hidden Input-to-Output application buses |
| U -> shared HID | Actual inter-TAP TDO/TDI serial hop | Treating combined HID as two TAPs |
| P -> U/I/O/J/shared device | Independently isolatable/metred supply branches over common reference GND | Series powering one HID through the other |
| O/I boundary at shared device | Supply/configuration support genuinely shared by the single device; each local pin fanout stays on its own side | Sharing selected colour buses, lens/key controls or LED current loops |

JTAG, power and common reference GND are necessary infrastructure exceptions to "no sharing";
there is no functional Input-to-Output palette sharing. Optional activity is not automatically
populated: readiness Section 2 defines its reserved working interface and gate.
If a source branch physically traverses another area, probe **every** entry/exit; section
boundaries are not permission to split the GND plane or break signal return paths.

Duplication required relative to Round 2: Output gets its own C2/C4 mux, drivers, enables,
startup selectors, LED metering and optical tests. Input's NORMAL/PRESSED/SHIFT_RGB buses,
scan controls and startup controls are Input-local. Shared HID FPGA power is measured separately,
so its overhead is not dishonestly attributed entirely to one HID option.

## 5. Colour model, selection logic and signal conventions

### 5.1 Per-key wiring

C1 = normal; C2 = pressed; C3 = shifted baseline; C4 = shifted+pressed [O].
All triplets are low-active PWM at the **application interface**. HIGH means no commanded light;
LOW means commanded conduction after the selected driver's polarity translation.

| Key/lens class | Input-0 / Input-1 wiring at final RGB mux | Unshifted idle / pressed | Shifted idle / pressed |
| :--- | :--- | :--- | :--- |
| Letters | PRESSED / NORMAL; selector `KEY_N` | C1 / C2 | C3 / C4 |
| Digits | Same as letters, no exception wiring | C1 / C2 | C3 / C4 |
| `+`, `/` | Same as letters, no exception wiring | C1 / C2 | C3 / C4 |
| Space, Enter | Same as letters; switches additionally return to USM | C1 / C2 | C3 / C4 |
| All physical Shift keys | C4 / C1; selector shared logical `SHIFT_N` | C1 when logical Shift inactive | C4 when any Shift is held |
| Unlit wake | No LED, mux or theme connection; debounced `WAKE_N` to USM | No illumination | No illumination |
| Output lens | C4 / C2; selector `OUT_CASE_N` | C2 for ordinary final case | C4 for shifted final case |

For Shift indicators, the last two columns describe the **logical** shared state: every Shift
indicator uses the same C1/C4 mux output, even if only one physical Shift switch is pressed.
Each indicator retains its own current limiting; one shared mux is not one unlimited LED sink.

For the non-inverting quad 2:1 reference mux, S=LOW chooses I0 and S=HIGH chooses I1 [D].
Therefore active-low controls require the following deliberate input ordering:

```text
USM: C1_RGB_N  C2_RGB_N  C3_RGB_N  C4_RGB_N
                         |
                    Input-local
SHIFT_N -> pair mux NORMAL:  I0=C3, I1=C1 -> NORMAL_RGB_N
SHIFT_N -> pair mux PRESSED: I0=C4, I1=C2 -> PRESSED_RGB_N
KEY_N   -> each ordinary mux I0=PRESSED, I1=NORMAL -> KEY_RGB_N
SHIFT_N -> one Shift mux     I0=C4, I1=C1 -> all Shift indicators
                          -> polarity/enable option -> limiting/driver -> LED

USM source themes -> Output-local mux I0=C4, I1=C2, S=OUT_CASE_N
                  -> OUT_RGB_N -> separate drive -> selected lens only
```

Three mux bits carry RGB; fourth is unused. Tie unused logic inputs to a defined legal state
without tying any FPGA output to a rail; unused outputs remain unconnected [P].
External mux S is a selector, not a native active-low enable; the chosen wiring implements
the active-low application meaning. The reference `74HC157` enable HIGH forces outputs LOW [D],
which would command **ON** in the low-active interface. It is **not an LED-off safety control**.
Keep its enable in the normal enabled state; use a dedicated qualified driver inhibit.

### 5.2 Active-low exceptions and startup

| Interface | Rule / exception |
| :--- | :--- |
| Switches, optional activity/ready/inhibit assertions, theme PWM, six-bit display working lines | `_N`, asserted LOW; internal FPGA pull-up where applicable |
| Raw timer output | Native oscillator waveform; translate if necessary to `DIMMER_PWM_N`; LOW duration is the interface quantity |
| JTAG TCK/TMS/TDI/TDO, USB D+/D-, serial pixel data / local driver protocols | Clock/data protocols have defined waveforms, not assertion polarity; do not invert blindly |
| Native config/status pins and chip enables | Preserve datasheet polarity; `_N` adapter only where electrically justified |
| N-MOS gate or native PWM/driver input after adapter | May be HIGH-on; board interface remains LOW-commanded; annotate both sides |
| Rails, GND, crystal, analog timing and sense nets | Voltage/reference/analog quantities, not active-low signals |

The owner accepts both dark-first and lit-first startup experiences [O] Entry 11. Intel Table 17
specifies pull-ups **before and during configuration**, and optionally in user mode [M].
They are not a delayed action that turns the LEDs off after configuration.
With no external pull-up, pulled-HIGH causes DARK only through a high-means-off path.
LIT needs a high-means-lit driver path, or a driver-only default/override. Section 7.3 makes
this selectable without silently changing steady-state PWM semantics or dim-not-off defaults.

No uniform guarantee during rail ramp follows from Table 17. Driver safety must not depend
solely on firmware, weak pull-ups or CONF_DONE. Every forced-lit path retains current limiting.
Numerical code decoding, case derivation and FPGA implementation are intentionally excluded;
the board supplies the physical interfaces, not an ENC_DATA character table.

## 6. USM section

### 6.1 Dimmer range and tuning

| Feature | Proposal / evidence boundary |
| :--- | :--- |
| Timer | [D] Existing `MIC1555YM5-TR` class candidate, local datasheet; power from qualified 3V3 to avoid 5V FPGA input |
| RV1 | [D] Existing `3310P-001-503L` candidate; existing local symbol/footprint/model; actual range-network values remain [U] |
| Interface | [O] RV1 -> timer PWM-as-data -> USM MAX10 -> twelve theme PWM outputs; not asynchronous LED-rail chopping |
| Full range | [O] Brightness values 0-255 supported; [P] measured usable timer endpoints represent the entire value span |
| Important limit | [D] MIC1555 PDF p.13 discusses adjustable 1%-99% duty; it does not guarantee physical 0%-100% operation |
| Sensible default | [O] Low-but-legible nonzero battery illumination; [P] RV1 bench mark chosen after first optical calibration, no invented numeric value |
| Narrow range | [P] Alternate charge/discharge/endpoint passives, nominal experiment around owner-suggested 15%-70%; not an approved final span |
| Large tuning access | [P] Separate replaceable pads for charge and discharge resistors, two steering diodes, endpoint limiting resistors and timing capacitor |
| Endpoint testing | [P] Isolated external 3V3-safe PWM/static-level stimulus pads; do not wire an external source onto a driven timer output |
| Frequency | [U] `f_DIM` selected from timer data, capture resolution and visible-light testing; retain measurable period across RV1 travel |

Finite duty endpoints and numerical brightness endpoints are different requirements.
Recommended board contract: calibrate measured minimum/maximum LOW duty as the 0/255 endpoints;
selectable test stimulus can test explicit off/full-scale independently. This states an interface
requirement, not an FPGA algorithm. If the owner requires literal timer 0%/100% endpoints, additional
qualified endpoint switching is a G2 change; do not pretend the existing timer guarantees it.
Avoid a physical default at zero brightness; a deliberate user off-command remains permitted.

Each tuning pad pair gets a label, accessible solder area and adjacent timing/probe access.
Pad size is chosen for the owner's soldering method and the selected passives [U], not a guessed
package. A separate option table records installed values, LOW-duty limits, frequency and observed
brightness. Timer current from a particular datasheet condition is not the entire USM budget.

### 6.2 Theme outputs, wake and timeout

Twelve LOW-active theme PWM outputs are JTAG-programmed [O]. Route each to I and O independently
from the U area. Themes are not selected in U; nor does a local experimental external-driver
interface become a future production I2C module decision.

Space and Enter physical switches remain in I but their raw active-low return lines connect to
U [O]. This deviates from their current Input-side expander path [D]. Those raw lines also
select their local key muxes; internal U input pull-ups provide
bias. They need no extra USM-to-Input selected-colour bus.

| Wake option | Populated class / pin use | What it proves |
| :--- | :--- | :--- |
| Reference hardware debounce | Tactile switch, replaceable RC, dual Schmitt inverter used twice to preserve LOW press | Observable raw bounce, cleaned active-low wake and variable debounce delay |
| Conditioner comparison | Same raw-input bias/conditioning, selectable RC bypass with no unqualified floating input | Whether conditioning alone suppresses the measured switch bounce |
| Dedicated debouncer patch | Isolated input/output/rail pads; exact qualified device class/data [U] before population | Alternative delay/power behavior without altering wake semantics |

With no external FPGA pull-up, an RC node **before** a Schmitt buffer cannot rely on the pull-up
at the buffer's output. Reserve a U MAX10 **raw input/bias pin** with internal pull-up plus a
separate conditioned `WAKE_N` pin [P]. The raw pull-up biases the switch/RC path; two Schmitt
inversions retain LOW-press semantics. Enable the internal pull-up in the user-mode configuration.
Exact RC values follow the buffer thresholds, switch data, pull-up range and observed bounce.
Table 17's 7-34 kOhm resistance range alone gives about 4.86:1 RC charging-time variation [C],
assuming constant capacitance and threshold ratio; it is not a guaranteed debounce time.

The local `NL27WZ14` class is a candidate conditioner, not automatically a dedicated debounce IC.
Review its powered-down behavior, thresholds and output compatibility before capture.
Wake remains unlit, never enters cipher data, and never needs an RGB mux or theme pin.
Timeout is disabled in the initial configuration; optional test enable/duration/dim level belongs
to the owner's test interface/image, not a board-level firmware deliverable.

USM pin worksheet in readiness Section 5 counts twelve theme outputs, dimmer input, raw and
conditioned wake inputs, Space/Enter, optional activity, clock/status reserves and native JTAG/
support. "Plenty of spare pins" [O] is not verified until exact package/bank allocation.

## 7. Keyboard section

### 7.1 South LED mechanics

| Local evidence | What it establishes / does not establish |
| :--- | :--- |
| `PG151101S11.kicad_mod` | [D] Socket SMD pads at (-6.725,-1.27) and (6.725,1.27) mm; two 3.0 mm NPTH at (+3.175,+1.27) and (-3.175,-1.27) mm |
| Same footprint courtyard | [D] +/-8.25 by +/-3.195 mm; **socket** envelope, not complete switch/keycap clearance |
| `SW_PG151101S11.kicad_mod` | [D] Same socket pad/hole geometry, vendor-prefix variant; not a second LED-placement authority |
| Canonical footprint/model | [D] Canonical socket references `PG151101S11.stp`; local model exists; library notes identify underside mounting |
| Cherry Markdown | [D] 19.05 mm standard grid; no reliable south-LED dimensional drawing or keycap-light-path validation |
| Footprint absence | [U] No Cherry-MX2A complete switch/LED footprint found in the reviewed repo library; socket contains no LED pads or LED cutout |
| Owner geometry | [O/U] 15.63 mm housing square, 18.5 mm height, 5.08 mm LED offset, about 1.6 x 1.7 x 0.6 mm recess; owner-reported, unverified |

The socket coordinates alone **cannot** prove which assembled switch rotation puts the LED
south. Sam must check the exact switch variant, underside mirroring, keycap sample and LED
emitting face, then document south as the user-view bottom edge. Do not rotate solely to match
socket pin numbers. Plate, stabilizer and keycap overhangs remain [U], especially Space/Enter.
The local SK6812MINI-E document gives a 3.2 x 2.8 x 1.78 mm package [D]; comparing it literally
with the owner-reported recess indicates a fit concern, not proof of incompatibility:
reverse-mount aperture, emitter direction and actual sample geometry must be checked.

### 7.2 Final experimental option set

These options remain in the concept; missing device data gates **population**, not a premature
technology winner. No unsourced matrix driver is silently selected.

| Option | Populated functional classes | Mux / drive / selectable features | What it proves |
| :--- | :--- | :--- | :--- |
| K1 reference | Plain RGB LEDs, two pair muxes, ordinary-key quad muxes, one shared Shift mux, per-channel limiting and translated discrete current stages | External owner topology; driver enable/polarity; limiting passives accessible | Independent pressed RGB colour, south light path, mux/drive overhead, low-current legibility |
| K2 integrated selection | Same plain-emitter mechanical fixture; isolated alternate HID-generated local NORMAL/PRESSED/Shift outputs | Final per-key mux retained; external pair mux versus local HID selection patch | Theme-pair mux integration savings without three FPGA outputs per key |
| K3 FPGA-scanned plain RGB | Same plain-emitter fixtures, qualified row/column current stages and blanking/inhibit | Alternative scan patch isolates static drive; peak/current limits from emitter data | Matched-brightness energy, pulse limits, flicker/ghosting and pin economy |
| K4 addressable RGB | Qualified pixel chain, local decoupling, 3V3-safe data translation where required, supply/data isolation | Local serialized pixel protocol replaces direct PWM at emitter; owner colour roles still required | Pixel overhead, startup behavior, update/flicker, geometry and low-brightness performance |
| K5 external LED-control | Plain emitter fixtures with qualified external PWM/current-control board/device patch | Candidate PWM expander plus separate drive, or qualified matrix/current driver; exact native interface [U] | External-controller overhead, channel count, uniformity and power tradeoff |
| K6 optical reference coupon | One unilluminated key and plain-emitter/passive optical coupon within I | No separate FPGA implementation; interchangeable emitter/diffuser where mechanically valid | Ambient contrast and optical-efficiency baseline |

K5 can use locally documented PCA9685 PWM-control **only with separate current drive**; it is
not a matrix constant-current driver. A true matrix/current-control candidate lacks identified
controlling local part data [U]. Provide replaceable patch access; exact candidate/data is G2
before capturing that populated circuit. Local serialized protocols are explicit active-low
exceptions; ordinary switches and application PWM remain active-low.

Proposed three regions: R-A for K1/K2, R-B for K3/K5 selectable plain-LED drive, R-C for K4.
Each is a proposed 3 x 4 fixture of twelve key sites, not a full production keyboard. A representative
set can cover four letters, two digits, `+`, `/`, Space, Enter and two Shift keys [P/C: twelve].
No character-code values are assigned. The physical labels and exact cap widths remain G2.
K6 fits a local coupon/unused test site; do not enlarge the production character set.

Size limiting/protection/thermal capability for the worst-case **qualified** light path [O]
Entry 2, while budgeting default operation at measured low-but-legible current. These are
different design points; neither authorizes exceeding LED pulse/DC ratings. Record maximum
tested optical capability separately from default/battery mean current and fixed overhead.
The 26-character and numeric production variants use only C1/C2 [O] Entry 4; this four-colour
PoC can test that subset without changing the 64-character shifted mapping.

At 19.05 mm pitch [D], one twelve-cell region occupies a nominal 57.15 x 76.20 mm pitch envelope
[C: 3*19.05 by 4*19.05], **before** margins, probe lanes, mux/driver space and larger keycaps.
Three side-by-side regions imply 171.45 x 76.20 mm active-key pitch area [C]; stacked regions
imply 57.15 x 228.60 mm. These are minimum experiment envelopes, not PCB dimensions.
Recommended side-by-side regions keep the Input half wider but shallower. Alternatives: rotate
region packing, place options on same-section replaceable coupons, or reduce simultaneous region
count while retaining every selectable drive experiment. G1 confirms the physical capacity only.
No Input/Output shared selected bus is introduced by within-Input fixture reuse.

### 7.3 Startup jumpers: included methods and ranking

Ranked by simple bench implementation, not guaranteed power efficiency:

| Rank/method from Entry 11 analysis | Round 3 disposition | Cost / risks / MAX10 pull-up interaction |
| :--- | :--- | :--- |
| 1. Default-bias selector | Retain accessible **driver-side** pull-down/isolated default-override pads; exclude external FPGA pull-up arm | Large replaceable passive/pads; cannot override a driven FPGA by a hard rail tie; ramp and weak-pull-up loading require validation |
| 2. Enable/default selector | Include independent enable/disable plus current-limited startup override per I/O driver family | Jumper/driver gating parts and space; optional dim-limited passives; native enable polarity/current ratings [U] |
| 3. Polarity selector | Include direct/inverted **startup-branch** selector for plain/discrete I and O references | Translation/inverter and jumper; fixed LOW-active runtime path after qualified takeover; no tied inverter outputs |
| 4. Ready-gated enable | Reserve isolated ready/inhibit test pads per family; populate only after exact device/driver readiness qualification | User pin/gating parts, space, additional measurement; CONF_DONE not application-ready; startup ramp still [U] |

The plain-reference DARK path converts pulled-HIGH into no conduction. Its LIT comparison
allows a current-limited lit condition while that same input is pulled-HIGH, using selected
startup-driver polarity/default override. A static inversion of the runtime PWM path would
also invert colour meaning and is **not** the accepted paired-run implementation.
Use an isolated startup branch and qualified takeover interface (`I_READY_N` / `O_READY_N`,
or an isolated bench marker for the test) to release the override; thereafter the runtime
adapter retains LOW-commanded light in both modes. Exact user-pin/native availability and
driver gating are G2. Ready-gated **enable** remains a separate optional comparison.
Label and record the takeover source/configuration; never infer application-ready from CONF_DONE.
Forced DIM uses accessible limiting passives, not a made-up duty or current.

For scanned/constant-current driver families, include independent enable and a controlled
startup test branch; no assumption that native data/default registers produce a known colour.
For pixels, power/data gating tests the actual cold start, but does **not** guarantee a selected
lit colour before first valid data. Include a separate controlled plain-emitter startup witness
in the same optical area if the pixel family lacks a documented startup-lit capability [P].
Record it as a **surrogate**, not proof of pixel startup color. Exact family-specific default
state is G2 data; observed user preference is G4.

Risk controls: current limiting always present, isolate unused stages, no shoot-through or
simultaneous source/sink overrides, no data back-power, no FPGA pin strapped hard to a rail,
and discharge before changing options. LIT-start may spend more battery energy; measure it.
The normal low-but-legible dim default is unchanged by startup experimentation.

### 7.4 Six-bit display

Six ordinary binary LEDs near an accessible Input edge show the six provided bit signals [O].
Separate limiting/driving and switchable measurement supply isolate debug overhead. Working
active-low display lines mean LOW lights the corresponding indicated bit through the adapter.
The owner's test interface defines representation; no ENC_DATA-to-character numerical table is
required or inferred. Display OFF for optical/power rankings unless explicitly included.

## 8. Cypher-Output lens options

| Option | Populated classes / selection | Jumpers and evidence sought |
| :--- | :--- | :--- |
| O1 simplest reference | Shared RGB C2/C4 mux, qualified colour source stages, individual one-hot lens return/current limiting | Own case stimulus, own LED rail/metering, DARK/LIT polarity and enable; one lens lit |
| O2 controlled-current | Same lenses, separately qualified constant-current source/sink stages | Isolate O1, vary limiting setpoint by accessible qualified passives; colour/headroom/uniformity |
| O3 pixel comparison | Qualified addressable source behind lens, own data translation/decoupling | Own supply/data isolation, startup-enable test, native state [U]; compare overhead/diffusion |
| O4 optical/passive comparison | Interchangeable lens/diffuser and emitter spacing fixtures | Same electrical stimulus; record viewing angle, ambient legibility and stray illumination |

Use a proposed three-lens representative bank per enabled electrical option [P], sufficient
to see one-hot selection and neighboring-lens bleed; not a production lens-count assertion.
Only one bank enabled for baseline current comparisons; disabled banks must not share current
paths. O1 remains simplest recommendation because Output never needs independent colours at
every lens simultaneously. It has its own C2/C4 selection; no Input Shift or NORMAL/PRESSED bus.
During forced-lit startup designate one lens with a qualified hardware path; never allow a
floating one-hot decoder to light every lens. O2/O3 startup limitations follow Section 7.3.

Actual lens/emitter mechanics, native driver polarity and selected current-control data are [U]
and must be supplied/qualified before capturing their circuits. Existing production output docs
contain count inconsistencies (40 stated versus 38 listed in the 64-character variant) [D];
this PoC uses its explicitly proposed representative count and does not fix production here.

## 9. Both MAX10 devices, support and regulator options

### 9.1 Controlling device evidence

No MAX10 Markdown was found in the local datasheet tree. The controlling family source is
`Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf`, Intel 683794/M10-DATASHEET,
version 2022.10.31. It is image-based; previously reviewed pages were read using local in-memory
OCR. EPT schematic/manual/datasheet describe **10M04SA**, not the proposed **10M04SC**.

| Family evidence | Applicable boundary |
| :--- | :--- |
| [M] pp.6-7 Table 6: single-supply VCC_ONE/VCCIO nominal 3.3 V, 3.135-3.465 V operating range | Validate chosen single-supply OPN/support; no 5V FPGA input |
| [M] p.8 Table 8: recommended input maximum 3.6 V; power ramp maximum 10 ms | Input/rail measurements; no full ramp-state LED guarantee |
| [M] p.15 Table 17: pull-up min/typ/max 7/12/34 kOhm at 3.3 V +/-5% | Before/during configuration; optional in user mode; not precision resistance |
| [M] p.19 Table 20: 3.3 V LVTTL/LVCMOS input LOW <=0.8 V, HIGH >=1.7 V | Verify worst-case logic/driver loading; output guarantees require corresponding drive setting |
| [M] p.5 Table 4: +/-25 mA output absolute maximum | Stress limit, NEVER an approved direct LED current |
| [M] p.9: power depends on actual design; EPE/Power Analyzer recommended | No inherited MAX II or reference-board current budget |
| [M] p.60 Table 51: non-BST TCK period >=40 ns; BST/CONFIG_IO >=50 ns | Device timing under stated test conditions, not full PoC/production chain speed |
| [M] pp.62-63: 10M04 example configuration 0.6-2.7 ms; CONF_DONE-to-user 182.8-385.5 us | Particular mode assumptions; not total startup or application-ready deadline |

Exact `10M04SCE144I7G` package pinout, available user I/O by side/bank, pad/grounding, supply-pin
counts, filter/support requirements, JTAGEN/nCONFIG/nSTATUS/CONF_DONE/BOOT_SEL accessibility,
configuration bias and clock choices remain [U]. Industrial I7 family support is shown [M p.3],
but that does not verify the complete ordering string. EPT's 65 connector I/O and example currents
are board/example facts, not the proposed device's available pin count or power.

### 9.2 Required blocks and physical allocation

Both MAX10s need qualified rail entry/local bypass, every required supply/ground connection,
configuration/JTAG access, unused-pin policy, ramp/reset behavior and optional qualified clock.
Do not copy the MAX II eight-cap count or the SA reference pin numbers into SC capture.
Single-supply family VCCA filtering is a support requirement [M Table 6]; exact SC implementation
requires its controlling support guidance. Native config pull networks, if required, are flagged
against the owner's no-external-pull-up preference in readiness decision DECISION-CONFIG.

USM pin use follows Section 6. H top-facing pins belong to O; bottom-facing pins to I.
Do not use one FPGA input or selected-output bus to share Input/Output theme selection simply
because the device is common. Side-facing supply/JTAG/clock infrastructure is centrally located.
If exact package pin count/side allocation cannot support the options, use within-section
manual patch selection/external mux/current stages, not unauthorized cross-HID sharing.
The worksheet is a demand estimate; exact pin assignment is G2, routed escape is G3.
Entry 1's preference for production-unallocated pins is retained: compare the G2 allocation
against the existing production Encoder_Module/HID assignments and list every necessary PoC
deviation with its reason. No production pin is declared free or reassigned here; an old
MAX II package map does not establish free SC/E144 pins.

| 3V3 option | Local candidate/evidence | What remains |
| :--- | :--- | :--- |
| LDO reference | [D] Existing `TPS75733KTTRG3`, local datasheet/library; stable-output capacitors per selected datasheet | Thermal/load/ramp validation; not assuming the production 3A budget is PoC consumption |
| Buck comparison | [P] Regulator class with qualified 5V input/3V3 output; EPT buck is reference only | [U] Exact locally supported candidate, stability/EMI/layout data before population |
| External bench substitute | [P] Isolated test supply pads, mutually exclusive with onboard outputs | Overvoltage/backfeed prevention, sequencing and current-limit procedure |

Optional local HID LED rail needs its own decoupling/current loop, measured losses and shielding/
layer review. A 5V-sourced P-MOS cannot be assumed OFF with a 3.3V gate HIGH; use qualified
translation or a compatible driver. Keep FPGA VCCIO within the selected I/O standard's envelope.

## 10. Power, JTAG and measurement section

### 10.1 Banana input, storage and metering

| Block | Included proposal / qualification |
| :--- | :--- |
| Banana entry | Nominal 5 V input, return, clear polarity labels, protected probe/load terminals |
| Protection options | Qualified reverse-polarity and overcurrent stage; selectable passive diode/fuse comparison or guarded test bypass, never an unconditional unsafe path |
| Bulk near entry | [D] GRS five 10uF per-present-rail bank; [P] additional selectable replaceable capacitor bank/storage access near bananas |
| Storage distinction | [D] Power Module has LTC3350-managed 8x25F 2S4P = 50F, not merely an entry bulk capacitor |
| Recommended PoC scope | [P] Do not copy full PM UPS: bulk bank plus configurable capacitor class; exact added capacity/ESR/voltage/discharge circuit G2 |
| Safe option changes | Input/USB removed; discharge verified by meter; bleeder/load path qualified by stored energy and resistor ratings |
| Metering | Raw/total input, regulator input/output, USM, H logic, I selection/LED, O selection/LED, JTAG and display independently observable |
| Load test | Dedicated accessible load pads after protection and at regulated outputs; bench current limiting; no unjustified fault-current test |

For nominal 50uF at 5V, stored energy is 0.625 mJ [C: E=0.5*C*V^2]. This is a nominal-capacitance
example, not guaranteed usable hold-up or "the same" 50F PM storage. The owner's bulk request
is interpreted as PoC-accessible storage/inrush tests; storage scale is explicitly G1/G2.
Account for MLCC voltage bias, tolerance, ESR, discharge voltage and conversion loss.
Shunt values/ratings come from qualified maximum load and instrument resolution, not guessed
LED/FPGA current. Preserve common GND and use Kelvin differential sensing.

Current model: sum measured LED-channel mean currents, mux/driver logic, shared FPGA, USM,
bridge/regulator and debug overhead. For equal brightness, scanning does not inherently reduce
energy; required peak pulses need rating checks. Compare **whole active option** plus separately
reported common overhead. Production 42*3*10mA = 1.26A input and one lens*3*10mA = 30mA output
[D/C] are existing target ceilings, not currents approved for this PoC or evidence of brightness.
The production 3V3 rounded 2.22A / 3A LDO budget [D] is not a MAX10 consumption estimate.

### 10.2 Production-style JTAG bridge and isolation

```text
PC USB (data / presence sense only)
  -> self-powered FT232H / TCK,TMS buffers
  -> USM MAX10 TAP -> shared HID MAX10 TAP -> bridge TDO return
       [isolate + physical bypass]   [isolate + physical bypass]
```

DEC-102/Cypher Section 5 baseline [D]:

- FT232H AD0=TCK, AD1=TDI, AD2=TDO, AD3=TMS in MPSSE mode.
- VREGIN pin 40 and VCCD pin 39 both powered by 3V3; VCCD is an **input** here.
  VCCIO 12/24/46, VPLL 8 and VPHY 3 are also 3V3; VCCA 37/VCORE 38 remain internal 1.8V.
- Existing SN74LVC2G125 TCK/TMS buffering with enables grounded, 12MHz crystal/33pF loads,
  REF 12kOhm to GND, TEST grounded and reset bias/bypass form the reference, not USB-powered EPT wiring.
- Retain documented 33Ohm source/port and 22Ohm final-return damping at their matching locations.
  Do not multiply production port resistor banks onto nonexistent PoC connectors.
- USB VBUS is presence detection only; exact self-powered detection/EEPROM settings must follow
  the local FT232H source and DEC-102 before capture. No VBUS-to-3V3 supply tie.

The owner's no-external-FPGA-pull-up convention applies to application inputs. Existing bridge/
JTAG/config bias resistors conflict with a literal "no external pull-ups anywhere" reading.
Recommended explicit protocol/native-support exception preserves DEC-102; G1/G2 confirmation
records it instead of silently deleting required circuitry.

For each TAP, physical bypass must disconnect its TDO output and isolate its TCK/TMS/config/data
connections before leaving it unpowered. One and only one driver feeds each serial hop.
Powered protocol BYPASS is a separate test; it cannot make an unpowered TAP electrically safe.
Provide mutually exclusive source selection for an external qualified JTAG header, which must
not power the board. Accessible bypass/contact probes permit continuity and chain tests.
This two-TAP board tests USM -> combined HID ordering, not the full production chain/fanout or
separate Input/Output TAPs. No maximum programming rate is promised.

## 11. Test coverage and documentation plan

Tests below are board/optical/electrical/UX tests. Owner-provided stimuli/images supply themes,
case/lens selection and dimmer states; implementing those FPGA internals is outside this package.

| Test family | Board features / record | Scope boundary |
| :--- | :--- | :--- |
| Boundary continuity/levels | Every crossing/GND/rail probe, option/contact index | Actual net/probe expansion before capture; no numerical character table |
| South optics/legibility | Keycap/sample, K1-K6, interchangeable optics, controlled ambient | Owner acceptability versus measured brightness/current |
| Four colour roles | Pair/key/Shift mux probes; letters, digits, symbols, Space/Enter; Shift shared indication | External interface response; no cipher correctness test |
| Output independence | Own case/lens stimulus and O1-O4, one-hot observation | No Input Shift dependency |
| Power/brightness ranking | Isolated branches, debug-off mode, matched perception | Include active-option logic; report shared overhead separately |
| Dimmer full/narrow tuning | RV1, large pads, raw/normalized PWM access | Frequency/LOW-duty versus interface value and observed light |
| Wake/debounce/timeout | Raw/conditioned pads, RC alternatives, unlit button, optional enable | No cipher event from wake; timeout disabled baseline |
| Startup experience | Per-family DARK/LIT/optional DIM/ready setups, storage/shunt traces | Pixel surrogate clearly distinguished from native startup |
| Ramp/inrush/load/discharge | Banana/protection/store/regulator/load pads | Only qualified parts/bench-safe loads |
| JTAG chain/programming | USB bridge, TAP bypass/isolation, source/contact probes | Two actual TAPs; no full production-chain claim |
| Scan/pixel/external driver | Family-specific probes, limiting/rail options | Protocol/peak/headroom qualification before energizing |

Proposed documentation structure for Casey, with Morgan electrical inputs and Sam placement/
probe mapping; **not created in this task**:

| Deliverable | Required structure / recording fields |
| :--- | :--- |
| Master execution guide | Safe setup/discharge, instruments, test order, abort conditions from selected-part ratings, links to section plans |
| Per-section plans: P/J/U/I/O | Objective, dependencies, connections, stimulus, options, expected behavior, observation/measurement method |
| Option/jumper register | ID, population, passive values, source/rail selection, startup polarity/setup, powered-down change instructions |
| Boundary/test-point atlas | ID -> physical position/net/section, native polarity, expected envelope, probe type/loading, GND reference |
| Measurement worksheets | Date/board revision/operator, supply/current limit, instruments/calibration, jumper/passives, stimulus, expected versus measured placeholders, plots |
| Optical/UX sheets | Ambient/view angle/keycap/lens, colour/brightness rating, current, flash visibility/duration/preference, notes/photos |
| Startup comparison sheet | Cold start/reconfiguration, DARK/LIT/DIM/ready, config/ramp trace, time to dim/dark, branch current and bulk voltage |
| Results/decision report | Repeatability, uncertainty, mismatches, invalid tests, per-option advantages, owner accept/reject and production follow-up |

Startup procedure: select and discharge with power off; photograph jumper/passive setup; measure
rails/store and LED branch; cold-start DARK-compatible then LIT-compatible and optional DIM/ready
setups; repeat reconfiguration without power cycling; record visible flash, colour, brightness,
time to stable dark/dim and energy/current traces. Keep normal dimmer/stimulus identical. Record
preference separately from electrical measurements; no invented pass/fail thresholds.
Board-specific expected-value fields remain blank until qualified population data exists.

## 12. Risks and remaining gates

| Gate / risk | Resolution before proceeding |
| :--- | :--- |
| G1: physical option capacity, storage scope, startup/protocol exceptions | Owner confirms recommended concept, not technology winners |
| G2: exact MAX10 SC/E144 support and pin/side feasibility | Owner/local controlling documents; verified support/interface assignment worksheet |
| G2: emitter/lens/driver candidates and south assembly mechanics | Exact local data/samples, pinout/ratings, package/library validation; no invented MPN |
| G2: dimmer endpoints/debounce/driver startup | Document qualified circuit/values and the numerical-range interface interpretation |
| G2: safe power/storage/protection/JTAG bias | Selected parts, safe current/energy limits, USB presence/reset/config details |
| G3: shared-device escape, full crossing atlas, stackup/assembly/shielding | Sam closes geometry/return/thermal/CI routing evidence; no hidden shared HID bus |
| G4: legibility, final current, narrow range, optional timeout and startup preference | Owner probes documented options; do not reopen before-board winner questions |

The companion decision register groups the actionable questions and missing data. No actual
ENC_DATA table, encryption verification, invalid-Shift firmware or wake colour gate survives.
Source absence is a data gate, not evidence that the hardware cannot work.

After results and separate authorization, production docs may need independent RGB-PWM changes,
MAX10/power/JTAG reconciliation and layout updates. Do not modify them now. The base64 `+`/`/`
and DEC-035 follow-up is already tracked in the discussion README; no new or edited DEC here.
Sam owns approved capture/layout; Casey owns detailed test procedures; coordinator owns the
README/log/checkpoint. This proposal does not assign their implementation approval.

## 13. Sources

All sources local and read-only. Source paths below are repo-relative; no web lookup was used.

| Source | Role |
| :--- | :--- |
| `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md`, Entries 1-14 | [O] Controlling intent, later-entry precedence |
| Same folder `README.md`, `options-analysis-r1.md`, `options-analysis-r2.md`, `squad-replies-q4-q8.md` | Discussion constraints and explicitly qualified prior analysis |
| `.copilot\todos\cypher-input-led-independent-rgb-pwm-review.md` | Prior problem context only |
| `design\Electronics\Cypher-Input\Design_Spec.md`, `Board_Layout.md`, 26/10/64-character design documents | Production keyboard/interface/layout facts |
| `design\Electronics\Cypher-Output\Design_Spec.md`, `Board_Layout.md`, `Cypher_Output_64_Char_Design.md` | Production lens/interface facts; counts not silently reconciled |
| `design\Electronics\User_Settings_Module\Design_Spec.md`, `Board_Layout.md` | Definitive connector maps, Space/Enter, production pass-through and colour groups |
| `design\Electronics\Cypher\Design_Spec.md`, Sections 3/5 | Self-powered JTAG circuit/topology |
| `design\Electronics\Power_Module\Design_Spec.md`, DR-PM-07/10/17/18 and storage section | Distinction between entry bulk, backup bulk and managed supercap bank |
| `design\Electronics\Power_Budgets.md`, `Consolidated_BOM.md` | Unchanged production figures and existing candidate identities |
| `design\Standards\Global_Routing_Spec.md`, Sections 1-3 | Stackup/ground/bulk/bypass/discrete-drive and assembly constraints |
| `design\Production\JLCPCB_Manufacturing.md`, Section 1.1 | Local physical 4-layer stackup/CI dimensions; fabricator current limits not web-verified |
| `design\Design_Log\DEC-035_*.md`, `DEC-087_*.md`, `DEC-102_*.md`, `DEC-104_*.md`, `DEC-107_*.md` | Existing rationales only; append-only files untouched |
| `design\Datasheets\MIC1555-datasheet.md`, `Bourns-3310-datasheet.md`, `NL27WZ14-D.md`, `74HC_HCT157_Q100-datasheet.md` | Local timer, control, conditioning and logic-mux evidence |
| `design\Datasheets\FT232H-datasheet.md`, `sn74lvc2g125-datasheet.md`, `tps757-datasheet.md` | Existing bridge/buffer/regulator candidate data |
| `design\Datasheets\Cherry-MX2A SILENT RED-datasheet.md`, `HanElectricity-CPG151101S11-16-datasheet.md` | Switch/socket evidence limits |
| `design\Datasheets\Adafruit-4960_SK6812MINI-E_REV02_EN.md`, `PCA9685-datasheet.md` | Existing pixel/PWM-controller data, not approval or matrix-driver substitution |
| `src\Electronics\Library\SamacSys_Parts.kicad_sym`, `.pretty`, `.3dshapes`, `LIBRARY_NOTES.md` | Read-only candidate symbol/footprint/model inspection |
| `.copilot\discussions\max-10-fpga-details\Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf` | [M] Controlling Intel family envelope, cited pages/tables |
| Same folder `EPT_10m04_AF_S2_V4_Schematic.pdf`, PDF p.3/5 | [D] SA reference support/regulator examples; not SC authority |
| Same folder `MAX_FPGA_DEV_SYS_DS_V44.pdf`, pp.2/23, `MAX_STDAN_FPGA_DEV_SYS_UM_V49.pdf`, pp.7/8 | [D] SA development board/reference limits; not SC package/current evidence |
