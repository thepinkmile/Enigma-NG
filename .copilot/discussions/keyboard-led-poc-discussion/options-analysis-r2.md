# Keyboard and LED PoC - Options Analysis, Round 2

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-27  
**Status:** Complete proposal for Izzy's review; not an approved design  
**Scope:** Keyboard illumination, output lenses, theme selection, power measurement and two-device
MAX10 JTAG proof of concept.

> PROPOSAL ONLY. No schematic capture, PCB layout, production connector reassignment, component
> selection, new RefDes approval, BOM change, todo change or DEC is authorized by this document.
> Existing production circuits and power-budget figures remain unchanged. This is the only new
> file in this changeset.
>
> **Superseded by `options-analysis-r3.md` and `poc-capture-readiness-r3.md`** where they differ,
> following the owner's Round 2 feedback (`owner-input-log.md` Entries 9 to 14). Kept as the
> record of the Round 2 proposal.

## 1. Executive recommendation

Recommend **plain RGB LEDs with logic-level colour selection followed by separate current-drive
stages** as the primary keyboard experiment. Build a comparable owner-topology section with two
theme-pair muxes and one quad 2:1 logic mux per key; compare it against MAX10-integrated selection
and an FPGA-scanned section. Include addressable pixels and a matrix-driver evaluation section,
but do not retain Round 1's matrix-driver-first ranking without evidence.

For Cypher-Output, recommend the simpler **shared RGB drive, Colour2/Colour4 selection from final
cipher data, and one-hot per-lens current switching**. There is no reason to pay for a mux and
three independent PWM outputs at every lens when only one lens is illuminated.

Reasons:

- Low-but-legible, continuously dim keyboard lighting makes fixed controller overhead important.
  A plain LED has no embedded pixel controller, although its external drivers and muxes still
  consume power.
- The owner's PWM delivery and switch-selected mux topology naturally fit plain LEDs. They do
  not require an I2C colour store or a system lighting bus.
- Keeping the owner's external mux implementation as the reference lets the PoC establish whether
  integrated logic actually saves components and energy, rather than merely moving consumption
  into the FPGA or exceeding its pin budget.
- An efficient light path and an appropriately limited current are the principal energy levers.
  Scanning changes peak current and wiring, not necessarily energy at equal brightness.
- Two MAX10 devices and a production-equivalent, self-powered Cypher JTAG bridge directly test
  the requested programming boundary.

**Confidence:** high in the signal/current separation, JTAG supply interpretation and corrected
owner requirements; medium in the architectural ranking; low in numerical consumption and
mechanical fit until measured. Recommendations are conditional on LED geometry, low-current
brightness, driver compliance, exact MAX10 pin planning and the selection exceptions in Section 3.
No absolute power winner or chosen LED is established.

## 2. Evidence boundaries and settled requirements

Evidence labels used below:

| Label | Meaning |
| :--- | :--- |
| [O] | Settled owner input, Entries 1-8 and the live Round 2 scope |
| [D] | Directly read repository design/DEC statement; not necessarily a measured device fact |
| [M] | Directly reviewed Intel device datasheet; PDF page/table cited |
| [R1] | Earlier analysis claim, not independently device-verified in this restricted-source round |
| [C] | Calculation from stated assumptions, not a measured or guaranteed value |
| [P] | Proposed test configuration or alternative; requires later approval |
| [U] | Unknown or insufficient evidence |

The owner has completed the answers. The older README's unanswered table and owner-log
"Collecting" banner do not reopen those answers. Round 1, the todo narrative and the Q4/Q8 reply
are context, not controlling requirements where Entries 4-8 supersede them.

The PoC uses nominal **5 V banana input**, stable local **`3V3_ENIG`**, the Cypher JTAG circuit
per DEC-102, and **two MAX10 devices**. USB is the PC data connection, not the bridge power
source. USM themes are loaded/programmed over JTAG; no I2C theme-write dependency is proposed.
Future I2C-like Encoder_Module communication is a separate discussion.

Battery default is **dim, not off**. The owner may deliberately turn illumination off with the
dimmer. Timeout and a non-cipher wake key are optional experiments, disabled by default.
The SOUTH/bottom switch edge is mandatory for the owner's keycap light path.

The working colour interface is **four RGB PWM triplets: 12 signals per HID**. Production
connectors still define 16 colour/illumination signals; there are no approved spare pins.
ILLUMINATION signal meanings and any pin reassignment wait for PoC selection and close-out.

## 3. Explicit signal architecture and topology reconciliation

### 3.1 Power and theme path

```text
Bench supply set to nominal 5 V
  -> banana input -> input measurement -> production-equivalent entry bulk bank
     +-> 5V_MAIN -> isolated LED-option branches -> LED current-drive stages
     +-> local 3V3 regulator -> 3V3_ENIG
          +-> Cypher-style self-powered FT232H + TCK/TMS buffer
          +-> USM-emulation MAX10
          +-> merged Input/Output MAX10
          +-> 555/RV1 converter and compatible logic

RV1 -> 555 PWM converter -> synchronization/duty capture in USM MAX10
JTAG -> USM theme storage/configuration -> synchronous RGB duty scaling
     -> C1_RGB, C2_RGB, C3_RGB, C4_RGB (12 PWM signals, test breakouts)

Input Shift state -> two theme-pair muxes
     C1/C3 -> NORMAL_RGB (3 signals)
     C2/C4 -> PRESSED_RGB (3 signals)
Each key's own switch -> that key's quad 2:1 logic mux
     NORMAL_RGB / PRESSED_RGB -> selected RGB (3 signals)
     -> compatible gate/control drive -> 3 LED current paths -> RGB LED

Final cipher data + output-valid -> independent case decode
     -> C2_RGB/C4_RGB selection -> shared RGB current drive
     -> one-hot output-lens selection -> one illuminated lens or all blank
```

The diagram is a functional proposal, not a netlist. Signal labels without `_N` are abstract,
active-high test notation. Existing production `_N` naming is preserved; later implementation
must explicitly define PWM polarity, mux enables and driver inversion. No 5 V logic is directly
connected to MAX10 inputs. LED current never flows through a logic mux or an FPGA pin.

### 3.2 Exact mux channel interpretation

For each colour `Ci`, `Ci_RGB` means three **one-bit PWM waveforms**, not a three-bit palette
index and not a three-bit brightness value. The owner's phrase "4-bit 2:1 mux" is interpreted as
four parallel one-bit 2:1 selectors sharing one select:

| Stage | Input A, select 0 | Input B, select 1 | Used outputs | Fourth channel |
| :--- | :--- | :--- | :--- | :--- |
| Theme mux for normal colour | C1 R/G/B | C3 R/G/B | NORMAL R/G/B | Unused |
| Theme mux for pressed colour | C2 R/G/B | C4 R/G/B | PRESSED R/G/B | Unused |
| Each key's mux | NORMAL R/G/B | PRESSED R/G/B | Key R/G/B | Unused |

Select 0/1 above describes logical not-pressed/pressed and unshifted/shifted states; an actual
active-low switch node may require inversion or swapped A/B assignment. Unused logic inputs
must be held at defined levels, not left floating. Nothing authorizes assigning the fourth
channel an illumination, blanking or current-return function.

Thus the owner's ordinary-key topology is **12 PWM inputs -> two RGB triplets -> six PWM
signals distributed to the per-key muxes**, with three selected outputs per LED. It does not
mean two muxes together carry only two PWM wires, nor that one quad mux can select all 12 inputs.

**Physical location remains underspecified.** "At the theme input" does not establish that Shift
selection must occur inside/on USM. Recommend [P] placing it at the HID theme-input boundary,
after the 12-signal USM broadcast. Selecting inside USM would require a keyboard Shift return
and a separate final-output-case selector; neither feedback route is currently allocated.
USM must not be assumed to receive `ENC_DATA`.

### 3.3 Two exceptions the six-wire fanout cannot silently solve

1. **Shift indicators:** the owner specifies one logical Shift key, Colour1 when unpressed and
   Colour4 when pressed. Provide a dedicated C1/C4 selection path or separate MAX10 selection
   [P] rather than assume every physical indicator follows the ordinary key mux. If each physical
   indicator follows its own switch, a released Shift must still receive C1 while the other Shift
   holds the ordinary NORMAL bus at C3; that requires access to C1 outside the selected pair.
   This consequence is conditional on the physical-indicator mapping, not a settled owner
   decision or a proposed use of the spare fourth mux bit.
2. **Independent output case:** the keyboard may be unshifted while final cipher data is
   uppercase, and vice versa. One global theme-pair selection driven by keyboard Shift cannot
   also select the output colour correctly. Preserve raw C2/C4 at the Output boundary and select
   there using final cipher data. The two requested theme-input muxes describe the ordinary
   keyboard path; they cannot eliminate this independent output selection.

All Shift switches produce one logical Shift modifier (`OR` of their debounced pressed states).
The owner establishes C4 for pressed Shift and non-shifted C1 for unpressed Shift, but does not
settle how that logical indication maps to multiple physical LEDs when only one Shift is held.
Per-switch C1/C4 indication and shared logical-state indication are implementation alternatives
[P], not owner-approved physical-indicator decisions. Keep that mapping explicit at review.

Digits and `+`/`/` never shift **their cipher character**. The global six-wire keyboard topology
nevertheless gives them C3/C4 while Shift is held, just like the global baseline described in
Entry 4 Q8 and the input variant's Section 5. This is settled: their character codes remain
invariant while their global illumination palette changes. Section 4 makes that distinction
explicit. No digit/symbol exemption or C1/C2 bypass is required; the same six-wire selected-pair
fanout serves these keys.

### 3.4 555/RV1 PWM as data, not an asynchronous light chopper

The main proposal keeps the owner's converter:

1. Run a suitable 555/RV1 converter at a MAX10-compatible output voltage [P]; exact timer,
   range, frequency and support values remain unselected.
2. Synchronize its input into the USM MAX10 clock domain; measure high time and period.
3. Form `dimmer = high_count / period_count`, with explicit validity and missing-edge handling.
   Detect static endpoints separately so a legitimate user-selected zero is not automatically
   mistaken for converter failure.
4. For each of 12 theme channels, form
   `scaled_duty = round(theme_duty * dimmer)` [P], retaining sufficient intermediate precision.
5. Update complete colour registers together at a PWM frame boundary. Generate PWM from a common
   timebase; selection changes must not produce unintended bright fragments.

This avoids a second asynchronous PWM multiplying the first in the LED current path.
Resolution, filtering, frequency and update latency are test variables, not fixed device facts.
Define a low nonzero default for normal operation and missing-input recovery; allow deliberate
off at the dimmer's validated off position. A fault must also remain current-safe.

An **experimental baseline only** may AND the timer PWM with a colour PWM to measure beats,
low-duty variability and hue change. It is not the main proposal. No MIC1555 supply/current/range
claim from the Q4 reply is treated as independently verified here.

### 3.5 Integration and simpler switching alternatives

| Alternative | What is retained | What changes / condition |
| :--- | :--- | :--- |
| Owner external mux reference | Two theme muxes, each key's own select, distinct LED drive | Ordinary keyboard uses `N + 2` quad mux packages for `N` keys; Shift exception and Output selection are additional |
| Theme muxes inside merged HID MAX10 | USM outputs all 12 PWMs; Shift selects C1/C3 and C2/C4 | Six selected outputs drive external per-key muxes; functional equivalence with two packages removed, subject to timing/pin fit |
| Selection before PWM generation | Same four themes, global Shift and per-key pressed rules | Capture incoming duties and select registers, then generate local PWM; avoids waveform-switch glitches but adds capture latency and logic |
| All per-key selection inside MAX10 | Same truth table and no per-key logic-mux package | Direct drive needs about `3N` control outputs plus key/theme/interface pins; not presumed to fit a production Encoder_Module |
| Plain LEDs in MAX10-scanned matrix | Same displayed colours and independent key acquisition | External row switches/current sinks remain; scan, blanking and stalled-row safety needed |
| Driver IC carrying per-channel PWM | Same local HID decisions; USM themes still JTAG loaded | Replaces mux/driver fanout with local driver transactions; board-local I2C is a conditional alternative, not an approved interface |

Integrating the two theme muxes is the strongest first simplification: the merged HID MAX10
already has key state and can apply the same selection. Integrating per-key muxes is not
automatically better because FPGA outputs and routing can become the dominant cost.

Other lower-package-count logic arrangements or analog switches can be considered only after
their own local datasheets establish compatible thresholds, leakage, dynamic consumption and
signal/current ratings. A quad mux's spare channel does not imply a three-channel replacement
will consume less. Round 1's `74LVC2G3157` A+ arrangement is an alternative signal-selection
approach, not evidence that those parts can supply the LED load.

### 3.6 Driver stages and pin constraints

For the external per-key reference, use one independently limited path per R/G/B die:

- **Common-anode LED hypothesis:** three low-side switched/current-sink paths per key.
- **Common-cathode LED hypothesis:** three high-side switched/current-source paths per key.
- A part with independent terminals may permit other arrangements. Its pinout is not known.

The selected mux outputs control those paths through compatible gate/control inputs. Resistive
limiting versus constant-current drive is an experiment; neither eliminates voltage headroom
loss. A bare common cathode switch per key cannot independently choose three shared RGB
waveforms for simultaneous normal and pressed colours.

Count the entire chain: two theme muxes, `N` key muxes, `3N` current-control channels and
either `3N` current-limit resistors or the equivalent constant-current circuitry, plus enables,
decoupling and any necessary level/gate translation. Driver arrays may reduce packages, not the
number of independent current paths. No mux or FPGA LED-current rating is inferred.

A 3.3 V logic output directly controlling a P-MOSFET whose source is at 5 V may leave a nonzero
negative gate-source voltage in its supposed off state. Validate or translate that drive; do not
carry forward the production narrative's unconditional "HIGH means off" assumption.

Production PB positions are reserved for keys/one-hot lenses, not free LED outputs [D].
The USM HID template allocates eight power contacts, four I2C contacts, sixteen colour contacts,
ten JTAG/reset contacts and twelve ground contacts: all 50 are assigned [D].
Removing four illumination signals conceptually does not approve four newly free contacts.

Perform a later pin ledger for each device and each candidate, including clock/configuration
reservations, switches, raw 12-PWM reception, selected six-PWM outputs, LED controls,
`ENC_DATA[5:0]`, valid/reset, binary display, UI/wake inputs and output-lens selection.
For example, fully integrated direct RGB needs **126 LED-control outputs for 42 keys alone**
[C], before every other interface. It is not a plausible assumption of spare production pins.
External muxes avoid that particular `3N` FPGA-output cost. A second production Encoder_Module
is a pin-budget contingency only, not a goal or consequence already established by this PoC.

## 4. Colour, key and final-cipher truth tables

### 4.1 Colour roles

| Colour | Settled meaning |
| :--- | :--- |
| C1 | Unshifted normal keyboard backlight |
| C2 | Unshifted pressed-key indication; normal-case active output lens |
| C3 | Shifted normal keyboard backlight |
| C4 | Shifted pressed-key indication; uppercase active output lens |

The old Colour4-reserved and Output-Colour3 descriptions are superseded for the PoC only.
All themes are independently programmable RGB values; the owner has not required a particular
colour or a three-times-brighter pressed key.

### 4.2 Keyboard truth table

`S` is the single logical Shift modifier, `K` that physical key's pressed state. The rows assume
lighting enabled and the dimmer not deliberately off. "Pressed" for the reference external mux
means its own switch-derived select; compare raw and debounced control in the PoC.

| Variant / key class | S | K | Normal/pressed pair | Key LED | Cipher / UI meaning |
| :--- | :---: | :---: | :--- | :--- | :--- |
| 64-char letter | 0 | 0 | C1/C2 | C1 | No new event |
| 64-char letter | 0 | 1 | C1/C2 | C2 | Corresponding lowercase character on accepted event |
| 64-char letter | 1 | 0 | C3/C4 | C3 | No new event |
| 64-char letter | 1 | 1 | C3/C4 | C4 | Corresponding uppercase character on accepted event |
| 64-char digit or `+`/`/` | 0 | 0/1 | C1/C2 | C1/C2 respectively | Same digit/symbol; no uppercase form |
| 64-char digit or `+`/`/` | 1 | 0/1 | C3/C4 globally | C3/C4 respectively | Same digit/symbol; Shift never changes its code |
| 64-char Shift, all switches released | 0 | 0 | Dedicated C1/C4 selection proposed | C1 | No printable event |
| 64-char depressed Shift | 1 | 1 | Dedicated C1/C4 selection proposed | C4 | One logical modifier; no cipher data |
| 64-char released physical Shift while another is held | 1 | 0 | Physical-indicator mapping not settled | C1 per-switch or C4 shared-logical [P] | No additional modifier or cipher event |
| 64-char Space/Enter | 0 | 0/1 | C1/C2 | C1/C2 respectively | UI event only, routed to USM, no cipher data |
| 64-char Space/Enter | 1 | 0/1 | C3/C4 globally | C3/C4 respectively | UI event only; meaning does not change |
| 26-char letter | Not applicable | 0/1 | C1/C2 | C1/C2 respectively | Single-case alphabet; no Shift, Space or Enter |
| 10-numeric digit | Not applicable | 0/1 | C1/C2 | C1/C2 respectively | Digit event; no Shift |
| 10-numeric Space/Enter | Not applicable | 0/1 | C1/C2 | C1/C2 respectively | UI event only, no cipher data |
| Optional USM wake key | Either | 1 | Separate experimental indicator, if any | Not a cipher-key colour requirement | Wake illumination only; never assert cipher-valid |

The digit/symbol illumination rows implement the owner's settled global pair topology, not a
case-changing digit. Their invariant codes do not exempt them from the C3/C4 illumination pair.

Both physical Shift closures feed one logical modifier. Test both held, release one while holding
the other, and release the last. Ordinary-key normal backlighting must track the logical state.
Evaluate the physical Shift-indicator mapping explicitly; neither per-switch nor shared-logical
indication is treated as an approved physical mapping.

### 4.3 Cypher-Output truth table

| Output variant / final data class | Output-valid | Keyboard Shift | Lens behaviour |
| :--- | :---: | :--- | :--- |
| Any variant | False (`ENC_ACTIVE_OUTPUT_N` HIGH) | Irrelevant | All lenses dark |
| 64-char, final lowercase letter | True | Irrelevant | Its letter position, C2 |
| 64-char, final uppercase letter | True | Irrelevant | Same letter position, C4 |
| 64-char, final digit or `+`/`/` | True | Irrelevant | Its digit/symbol position, C2 |
| 26-char supported letter | True | Irrelevant | Its letter position, C2; no shifted theme |
| 10-numeric supported digit | True | Irrelevant | Its digit position, C2; no shifted theme |
| Unsupported/invalid test code | As injected | Irrelevant | Proposed safe blank plus debug indication; protocol policy remains to be approved |

The lamp colour indicates **final cipher character class**, not the source key's class.
Inject lowercase-to-uppercase and uppercase-to-lowercase test transformations. A loopback alone
does not prove that distinction, and encryption need not preserve source case.

### 4.4 Actual encoding evidence and its limits

The allowed input variant document, Sections 2-3, establishes 26 physical letters with two cases,
10 digits and `+`/`/`: **64 logical values**, on PB[0:25], PB[26:35] and PB[36:37], with Shift
on PB[38:39]. These are **physical PB indices**, not a numerical `ENC_DATA` lookup table.

No complete numerical 0-63-to-character table appears in the allowed Input/Output design sources.
They establish alphabet composition, case semantics and physical positions, not which six-bit
values are uppercase. The earlier Q4/Q8 reply and owner log refer to a software table outside
this round's permitted read set and record its `+`/`=` inconsistency. That is secondary evidence,
not a directly reverified encoder implementation.

Consequently:

- Six-bit data is a character index, not full ASCII. Do not test ASCII bit 5 or assume it contains
  a standalone Shift bit.
- Do not equate PB order with code order, or silently adopt RFC alphabet indices as the existing
  production encoding.
- At the later implementation gate, establish one agreed exhaustive 64-entry encode/decode table
  and an uppercase-membership function from the actual logic source. Use that table for both
  input generation and final-output decoding, then test every code.
- For the PoC proposal, final data carries the exact character as owner intent [O]; case decode
  is conditional on that table. The PoC can prove logic with an explicitly declared test table,
  but must not claim it has already verified the production code table or encryption transform.

There is also a physical count discrepancy in the allowed Output 64-char file: Section 2 says
40 lenses while excluding Shift/Space/Enter and listing **26 + 10 + 2 = 38** printable positions.
Its PB table uses only PB[0:37]. Use representative printable lenses for PoC testing and reserve
production count reconciliation for close-out; do not invent two extra characters or Shift lamps.
The parent's Output spec also lists 12 numeric lenses while describing 10 digit positions.
Neither discrepancy changes the one-active-lens power model.

## 5. Updated LED option comparison and ranking

### 5.1 Ranking under the completed requirements

| Input rank | Option | Fit to owner's architecture | Principal condition / tradeoff |
| :---: | :--- | :--- | :--- |
| 1 | A2: plain RGB, owner muxes plus separate per-channel drive | Directly implements two-stage selection without colour communications | More mux/driver packages; qualify low-duty behaviour, gate drive and south-side fit |
| 1, conditional simplification | A2-integrated: theme/per-key selection in MAX10 | Same functional rules, fewer external logic muxes | Wins only if fitted pin/logic budget and measured FPGA overhead justify it |
| 2 | D: MAX10-scanned plain RGB matrix with external current drive | HID decisions remain local; no mandatory system I2C | Higher peak currents, blanking, ghosting and stalled-scan protection; no inherent energy saving |
| 3 | B: addressable RGB pixels | Local MAX10 captures themes and generates pixel frames | Fixed pixel overhead, low-level resolution, south-side clearance, supply/data compatibility |
| 4, conditional | C: LED matrix-driver IC | Works via local MAX10 driver control, not by reintroducing USM I2C themes | Needs controlling local driver datasheet and approval for any local bus; power/scan capability unknown |
| Not compliant alone | A: existing shared analog banks | Can display one colour across whole keyboard | Cannot simultaneously show normal and pressed colours without per-key selection |
| Experimental comparator | A+: Round 1 analog-switch selection | Potentially meets normal/pressed selection with suitable drive | Earlier package/current assumptions not reverified; compare against quad logic mux approach |
| Not a full-theme solution | E: white baseline plus RGB highlight | Can provide dim baseline and a coloured pressed key | Fixed white baseline violates independently programmable C1/C3; extra optical/mechanical burden |

This is a ranking of **fit and evidence**, not a claimed measured current ordering.
If a verified matrix driver meets the owner's interface intent and demonstrates better dim-level
performance, C may move up. If an addressable part has much lower measured standby or better
optical efficiency, B may move up. If direct MAX10 integration cannot fit, keep the external mux
reference or scan/driver alternatives rather than assume a second production module.

For Output: shared plain RGB drive plus independent C2/C4 selection ranks first; matrix/FPGA
scanning is unnecessary for one active lens unless common hardware justifies it; addressable
pixels are least attractive when every installed dark pixel consumes standby current.

### 5.2 Current boundaries: model before measurement

Define `Ipk[c]` as the **qualified** LED-channel on-current and `d[c]` its PWM duty, for each
colour. For a directly driven lit key:

`Iavg,key = sum(Ipk[c] * d[c])`.

For `N` keyboard keys, `Iavg,LED = sum_over_keys(Iavg,key)`. Add driver/mux consumption
separately. If all RGB waveforms coincide, `Ipeak,LED <= N * sum(Ipk[c])` [C].
For Output, only the active lens contributes LED current; dark-position controller leakage
still counts.

| Boundary | Plain RGB/direct mux | Scanned matrix (C or D) | Addressable B |
| :--- | :--- | :--- | :--- |
| Default/typical current | Unknown until Izzy chooses a legible level; calculate from measured channel current and duty | Same measured-brightness comparison, plus scan/driver overhead | LED current plus all powered pixel controllers; verify low-code behaviour |
| Powered, deliberately dark | External driver/mux/FPGA leakage and switching; not guaranteed zero | Driver/scan/FPGA idle or shutdown consumption; shutdown specification unknown | `N * Istandby,pixel` plus board logic; standby unknown in this round |
| Peak current | Sum of simultaneous channel on-currents, independent of low average duty | Active-row current; individual LED pulse current may need to rise with scan ratio | Part-dependent internal on-current and PWM phase; not inferable from average code alone |
| Worst-case safe sizing | Qualified max channel currents, all-on/failed-control case, driver and thermal limits | Qualified pulse limits, scan duty and a stuck row; do not multiply current without LED evidence | Manufacturer-qualified full-code ceiling and hardware rail protection |
| Common overhead | Both MAX10 devices, JTAG bridge, regulator, 555, debug loads | Same, plus row/sink controls and driver logic | Same, plus serial-data translation/gating and pixel controllers |

Round 1 used 2 mA average per colour and a 3x pressed current. Those are **not owner brightness
requirements** and are not retained as typical consumption. Its assumed 50% optical loss, 90%
battery conversion efficiency and universal benefit from a 4 V LED rail are also not established.

Useful direct-drive arithmetic [C], assuming equal average current in all three channels and
excluding every logic/driver/regulator overhead:

| Illustrative average per channel | 12-key LED load | 26-key LED load | 42-key LED load | One output lens | 42-key power at 5 V |
| :--- | :---: | :---: | :---: | :---: | :---: |
| 0.1 mA | 3.6 mA | 7.8 mA | 12.6 mA | 0.3 mA | 63 mW |
| 0.5 mA | 18 mA | 39 mA | 63 mA | 1.5 mA | 315 mW |
| 2 mA (Round 1 comparison only) | 72 mA | 156 mA | 252 mA | 6 mA | 1.26 W |
| 10 mA (existing design target, not selected part limit) | 360 mA | 780 mA | 1,260 mA | 30 mA | 6.30 W |

The first two rows are proposed measurement points, not assurances of readability.
Even the 0.1 mA-average case could pulse at 10 mA with 1% duty: all coincident keyboard
channels would then still step by 1.26 A on the 42-key model [C]. Low average does not remove
peak, capacitor or driver-sizing obligations.

For scan ratio `1/r`, approximately
`Iavg,channel = Ipk,channel * PWM_duty / r` [C]. Maintaining average LED current may require
higher pulse current, but LED efficiency and maximum pulse ratings must be verified; no
`r`-times-current permission is implied. Test optical equivalence, not only arithmetic.

Round 1 reports approximately 1 mA standby per SK6812MINI-E pixel and nominal channel currents
of 12 mA, or 5 mA for its SK6805MINI-E comparison [R1]. These are **conditional historical
comparison values**, not directly qualified Round 2 device specifications:

- At 1 mA standby, 42 powered dark pixels would consume about 42 mA / 210 mW at 5 V [C].
  Forty populated output pixels would consume 40 mA before the one active lens; 38 would consume
  38 mA. Verify actual pixel count and standby.
- At 12 mA/channel plus 1 mA static, full RGB on 42 pixels would be about 1.554 A [C];
  at 5 mA/channel plus the same assumed static it would be about 0.672 A [C].
  These are not guaranteed peak or maximum device ratings and must not set protection values.
- No trustworthy typical/shutdown figure or rail range is available here for the proposed
  IS31FL37xx-class matrix driver, TLC5916-class sinks or alternative pixel families. The older
  estimates are not carried forward as facts.

### 5.3 LED rail and local 3V3 budget

Use **5V_MAIN for the LED reference sections** [P]. Compare a separately isolated adjustable
LED-only bench branch if later approved; label it experimental, not a new production rail.
Never parallel an external source with 5V_MAIN.

For direct resistive drive, check at supply and LED tolerances:

`I = (VLED - VF - Vswitch) / R`.

For constant-current drive, maintain
`VLED >= VF,max + driver_compliance + wiring_drop`.

Lower voltage reduces dissipation only while the LED/driver still has required headroom.
A 3.3 V LED branch may not sustain blue/green current or selected pixels. A nominal 4 V rail is
not automatically sufficient. No specific LED forward voltage is transferred from Round 1's
different Kingbright reference into the as-yet-unselected keyboard LED.

Keep LED branches separately measured from `3V3_ENIG`; the shared logic rail must remain stable.
An optional LED-only 3.3 V experiment would need its own validated current budget and must not
quietly consume production logic-rail headroom.

Proposed local regulator budget:

`I3V3 = IUSM_MAX10 + IHID_MAX10 + IFT232H + Ibuffer/mux + I555 + Idebug + margin`.

MAX10 terms are unknown and design-dependent [M, datasheet p.9]. The repository allocates
100 mA to FT232H [D], not a measured PoC result. Do not substitute the MAX II 50 mA/device
budget or USM's old 10 mA colour-store placeholder for MAX10 power.

Compare a production-like 5-to-3.3 V LDO reference with an efficient local regulator alternative
[P], without selecting a part. For an LDO, dissipation is approximately
`(5 - 3.3) * I3V3`; at an illustrative 0.3 A this is 0.51 W [C], not a predicted load.
For a switching regulator, input power is `3.3 * I3V3 / efficiency` plus any separately
specified overhead. Efficiency is to be measured, not assumed.

The production power budget still states 3 A LDO limit, 2.22 A rounded logic budget, 0.78 A margin,
and 10.59 A system 5 V worst case [D]. None proves that production MAX10 substitution or a new
rail is already affordable. Measure the PoC total at the banana input as well as downstream
branches; low LED current may leave FPGA/bridge overhead dominant.

## 6. Two-MAX10 JTAG proof and production-circuit facts

### 6.1 Requested chain versus current documents

```text
PC USB data -> FT232H MPSSE
  AD1/TDI -> USM MAX10 TDI
  USM MAX10 TDO -> merged Input/Output MAX10 TDI
  merged MAX10 TDO -> return conditioning -> FT232H AD2/TDO

FT232H AD0 -> production TCK buffer/damping -> both MAX10 TCK
FT232H AD3 -> production TMS buffer/damping -> both MAX10 TMS
Functional reset -> separately defined MAX10 reset behaviour, not the TDI/TDO chain
```

**Physical PoC chain:** two TAPs, USM then merged HID.  
**Production logical intent:** USM -> Cypher-Input -> Cypher-Output.  
The second physical PoC TAP represents two application roles; it is not two virtual TAPs and
does not validate a three-physical-device chain.

Current USM Section 4 has no local FPGA TAP: it broadcasts upstream TDI to Input, joins
Input TDO (HID pin 33) to Output TDI (pin 22), and returns Output TDO (pin 18) to hub TDO.
Its bottom Plugboard-side TDI/TDO remain NC [D]. Current Cypher JTAG Hub therefore numbers Input
first, Output second, then four Plugboard ENC modules, Cypher and 30 rotors: 37 CPLDs [D].
The owner's USM TAP insertion is a proposed architectural change requiring later chain/software
renumbering. Do not wire it in parallel with the old direct entry; insert it **in series before**
the HID input entry and retain one driver per joined return net.

### 6.2 Facts to replicate from Cypher, not from USB-powered examples

The following are repository circuit facts [D], from Cypher Section 5 and DEC-102:

- FT232H MPSSE mapping: AD0 TCK, AD1 TDI, AD2 TDO, AD3 TMS.
- FT232H `VREGIN` pin 40 and `VCCD` pin 39 are both `3V3_ENIG`; VCCD is an **input** in this
  3.3 V operating mode. `VCCIO` pins 12/24/46, `VPLL` pin 8 and `VPHY` pin 3 are also 3V3.
- FT232H `VCCA` pin 37 and `VCORE` pin 38 use its internal 1.8 V regulator output, not an
  externally supplied 3.3 V connection. Do not confuse these with MAX10 VCCA.
- TCK/TMS use the existing SN74LVC2G125 buffer topology, both enables tied low.
- Existing bridge support includes the 12 MHz crystal, two 33 pF load capacitors, REF pin 5
  with 12 kOhm bias to ground, TEST pin 42 grounded, RESET_N pin 34 with 10 kOhm pull-up, and
  supply bypassing. These existing references are not newly selected PoC parts.
- Cypher specifies 33 Ohm source damping on TDI and buffered TCK/TMS, additional
  first-device/port damping, 10 kOhm idle pulls, and 22 Ohm final return damping.
  Some port-to-RefDes assignments are explicitly unresolved; do not invent them.
- USM locally specifies TCK 10 kOhm pull-down, TMS 10 kOhm pull-up, and functional
  `CPLD_RESET_N` 10 kOhm pull-up. These supplement the hub bias for disconnected-branch tests.

Replicate the relevant bridge, bias and branch/return conditioning as a **test topology**, then
measure it. Do not indiscriminately add every production port resistor in series on one short
PoC trace or infer that a quoted source-impedance estimate is a MAX10 timing guarantee.

The production bridge's USB link is internal to CM5 and does not use VBUS-loss detection.
The PoC introduces an external PC connector [O]; keep it data-only/self-powered, but explicitly
test USB-present/banana-off and hot-plug behaviour. VBUS presence detection, isolation and safe
attachment behaviour are not established by the production internal-link assumption. They are
follow-on implementation checks, not grounds to restore a USB supply rail.

### 6.3 What the combined device does and does not prove

It can prove:

- Enumeration of two physical TAPs, ordered programming/BYPASS operations and independent
  programming of USM and merged HID.
- Theme load, reset/startup defaults, RGB output and 555-duty capture across an actual
  device boundary.
- Keyboard encoding, switch-based selection, final-data case decode and one-hot lens blanking
  as separately testable blocks inside the merged device.
- JTAG readback of deliberately defined diagnostic registers/events, **if that access path is
  implemented and validated**.

It cannot prove:

- The eventual three-device HID chain, full 37-device load, revised full-system numbering,
  production connector fanout or timing over real inter-board wiring.
- Separate Input/Output device pin fit, resource use or total production current.
- Existing rotor encryption, end-to-end pipeline delays or source-case preservation.
- That JTAG programming alone provides Space/Enter transport or arbitrary runtime register
  access. Those need an explicit host-visible register/scan mechanism and host software.

Space/Enter are proposed to be sensed locally and forwarded to USM [O]. Define a separate
non-cipher event latch/readback experiment over JTAG [P], including acknowledge/clear and event
loss tests. No dedicated production return pins are assumed, and no I2C implementation is added.

## 7. MAX10 support implications for `10M04SCE144I7G`

### 7.1 Source review and applicability

A filename search and Markdown content search in `design\Datasheets\` found MAX II material and
FT232H references, **not a controlling MAX10 Markdown datasheet**. The owner-provided
`Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf` was therefore reviewed locally. It is Intel
document **683794 / M10-DATASHEET, version 2022.10.31**, 75 PDF pages.
The file is image-based; the relevant electrical/configuration pages were read by local OCR.
Page numbers below refer to PDF pages, matching the visible document numbering.

This is a **family electrical datasheet**, not the complete OPN/package pin-connection guide.
It covers 10M04 and I7 timing but does not independently decode every feature/package suffix in
`10M04SCE144I7G`. The single-supply interpretation of SC is the working PoC hypothesis; exact
OPN support, physical pinout and capabilities must be confirmed in the later Quartus/device
and controlling pin-guideline review. No full pin list is approved here.

| Reviewed fact | Source | PoC implication / remaining boundary |
| :--- | :--- | :--- |
| Single-supply `VCC_ONE` powers core/periphery through an on-die regulator; 3.3 V operating range is 3.135-3.465 V | pp.6-7, Table 6 | Local 3V3 needs tolerance, ripple and transient margin; do not feed VCC_ONE from 5 V |
| 3.3 V VCCIO operating range is 3.135-3.465 V; all I/O banks must be powered in user mode | p.6, Table 6, footnote 2 | Power every required bank; an unused bank is not permission to omit supply connections |
| VCCA must connect to VCC_ONE through a filter; corresponding 3.3 V range is 3.135-3.465 V | pp.6-7, Table 6, footnote 1 | Provide filtered analog/PLL supply and local bypass; exact filter design/values remain unselected |
| VCC_ONE, VCCIO and single-supply VCCA absolute maximum is 3.9 V | p.4, Table 2 | Absolute maximum is not an operating setpoint; scope overshoot before enabling the FPGA |
| Recommended general DC input voltage extends to 3.6 V | p.8, Table 8 | A 5 V 555 or other 5 V logic input is not directly acceptable |
| Absolute output current per pin is +/-25 mA | p.5, Table 4 | Not a current-drive design target and not permission to power RGB dies from I/O |
| 3.3 V LVTTL: VIL max 0.8 V, VIH min 1.7 V; VOL max 0.45 V at 4 mA, VOH min 2.4 V at -4 mA, with corresponding drive setting | p.19, Table 20 | Check loaded mux/driver thresholds, gate charge and current-strength selection; not 5 V CMOS compatibility |
| Industrial junction operating range is -40 to +100 C with the stated start-of-test qualification | p.8, Table 8 / footnote 6; I7 listed p.3, Table 1 | Do not confuse ambient target, junction temperature and speed-grade label; thermal verification still required |
| Supply ramp maximum is 10 ms; no absolute minimum specified, characterized minimum 200 us | p.8, Table 8 / footnote 7 | Probe ramp and repeated power/brownout; include bulk-cap/inrush effects |
| Power depends strongly on resources; use EPE before design and Quartus Power Analyzer after place-and-route | p.9, Supply Current and Power Consumption | No fixed MAX10 static/typical current is supplied here; estimate later and measure both devices separately |
| Config/user-mode weak pull-up at VCCIO 3.3 V: 7/12/34 kOhm min/typ/max | p.15, Table 17 | Do not rely on floating gate/mux controls; hardware off-state needs deliberate design |
| Flash specification: 10,000 erase/reprogram cycles per applicable smallest erase/program block; retention 20 years at 85 C or 10 years at 100 C | p.8, Table 9 and footnote 8 | Infrequent owner theme updates fit the intent; avoid flash writes on dimmer/keypress events; exact access method remains to be proven |
| Non-BST/non-CONFIG_IO TCK minimum period 40 ns, high/low 20 ns; BST/CONFIG_IO period 50 ns, high/low 25 ns | p.60, Table 51 | Family ceilings correspond to 25/20 MHz respectively; start the PoC slower and verify board timing |
| JTAG TMS setup 3 ns, other listed setup 2 ns, hold 10 ns; TDO clock-to-output max 15 ns at 3.3 V for non-BST, 18 ns for BST/CONFIG_IO, CL=10 pF | p.60, Table 51 | Include buffer, damping, trace and actual TDO loading; no assertion that full-system chain runs at the family ceiling |
| 10M04 internal uncompressed, unencrypted configuration without initialized memory: 0.6-2.7 ms; CONF_DONE-to-user-mode 182.8-385.5 us | pp.62-63, Tables 55 and 57 | These are not USB/JTAG programming times or complete power-to-ready limits; hold LED drive safe until functional readiness |

### 7.2 Required support blocks and explicitly unknown details

Propose separately measurable VCC_ONE and VCCIO branches for each device, without bypassing
required VCCA filtering or ground connectivity. Provide close supply-pin bypass and local bulk
storage as a functional requirement; exact quantities, values and physical placements need
package/pin guidance before capture. Include regulator transient response and internal-regulator
input current, not only LED load.

The local EPT reference schematic is **not controlling**. Its PDF page 3 shows a symbol labelled
`10M04SAE144`, VCC_ONE/VCCIO bypass, filtered VCCA, a 50 MHz oscillator and a ground node
numbered 145. It also shows JTAGEN, nCONFIG, nSTATUS, CONF_DONE and BOOT_SEL. These establish
useful support-block examples, **not a verified SC I7 package map, exposed-pad instruction or
approved pull/strap values**. The drawing's sheet labels are inconsistent with PDF page order;
citations here use PDF page numbers.

Before capture, resolve:

- Exact SC/E144 supply and ground pins, any exposed pad and its solder/ground requirements.
  Do not carry Round 1's unconditional pad instruction into an approved footprint.
- JTAGEN and dual-purpose JTAG ownership, configuration-status pins, BOOT_SEL, nCONFIG and
  unused-pin settings from controlling package/configuration guidance. Retain programming access
  through startup and user mode; do not adopt generic 10 kOhm pulls without checking the pin role.
- Functional `CPLD_RESET_N` mapping versus configuration restart or DEV_CLRN. These are not
  interchangeable, and TAP reset through TMS is distinct again.
- Exact clock-source support and accuracy. A suitable independent FPGA timebase is required for
  duty capture/PWM; FT232H's 12 MHz crystal is not automatically the FPGA system clock.
  Reference-board 50 MHz is not a mandatory PoC frequency. Internal oscillator use remains
  conditional on exact-device documentation and measured stability.
- Exact SC ADC, UFM/CFM capacity/access, initialized-theme storage and configuration-security
  features. Family ADC/encrypted-configuration tables do not prove their availability on this OPN.
  No ADC is needed for the approved PWM-input approach.
- User I/O count, bank-specific constraints, simultaneous-switching limits and combined design
  fit. No unsourced LE, oscillator-accuracy or static-current estimate is asserted.

A MAX10's existence or "security features" does not by itself establish CE compliance. This PoC
tests electrical and programming behaviour, not certification.

## 8. Proposed PoC blocks and instrumentation

### 8.1 Board-level test vehicle

| Block | Proposed content / purpose |
| :--- | :--- |
| Power entry | Clearly labelled nominal-5 V banana sockets; current-limited bench operation; accessible input measurement and guarded isolation |
| Bulk-cap store | Replicate the HID entry-bank model documented as 5 x 10 uF per present rail, near its entry; expose input/5V/3V3 probing and discharge measurement |
| Local 3V3 | Stable regulator block with accessible input/output current and ripple measurement; separately measurable USM MAX10, HID MAX10 and bridge loads |
| Cypher-style JTAG | Production-equivalent self-powered bridge, TCK/TMS buffer, crystal/bias/reset/bypass and relevant damping; USB data connector for PC |
| USM emulator | JTAG-programmed four-theme store; RV1/555 PWM input; coherent 12-channel scaled output; optional non-cipher UI/wake diagnostic readback |
| Merged HID logic | Keyboard state, one logical Shift, encoding, independent final-output decoding, selectable LED-option control; no assumed encryption implementation |
| Owner-mux section | Roughly numberpad-sized representative switch group, two theme muxes and per-key mux/driver paths, including explicit Shift exceptions |
| Integrated/scan section | Same LED/light-path comparison where possible; external current drive; phase/scan/blanking controls |
| Addressable section | Comparable south-facing optical cells; separate rail/current measurement and safe data translation/gating; expansion to model full population |
| Matrix-driver section | Comparable cells/evaluation interface, conditional on a qualified local driver source and later local-bus decision |
| Output section | Representative letter/digit/`+`/`/` lenses, C2/C4 selector and one-hot drive; case test independently injectable |
| Binary display | Six LEDs near a board edge, bit order labelled `[5:0]`, showing input ENC_DATA; separately gated/metred debug load |
| Test controls | Variant/mode selection, deliberate off, optional timeout/wake, output-data injection, reset/fault tests; no permanent production control allocation |

Use comparable representative cells rather than a single LED for all conclusions. A possible
12-switch set is three letters, three digits, `+`, `/`, two Shift switches, Space and Enter [P].
Reconfigure modes to exercise 26-char and 10-numeric rules without claiming it reproduces their
entire physical keyboard. Each materially relevant option remains in the comparison; a driver
without a controlling datasheet has a conditional section, not invented support circuitry.
Only the selected test section needs to drive actively at once; do not claim all options fit
simultaneously in one unverified pin budget.

The documented bulk banks are **entry decoupling**, not evidence of a complete Power Module
energy-storage subsystem. A 50 uF nominal bank at 5 V stores only 0.625 mJ [C, `E=CV^2/2`].
The allowed sources do not specify any additional "same bulk-cap store" assembly. Do not invent
supercapacitors, battery emulation or a hold-up target. If the owner intends a different store,
its exact production reference must be identified before capture.

### 8.2 South LED and mechanical experiment

Every switch cell must put its illumination source at the **SOUTH/bottom edge**. North placement
is not an alternative to the requirement. Compare top-mounted compact and reverse-mounted
light-through-board implementations only where both illuminate the required south light path.
Keep actual keycap/switch/socket combinations the same between power comparisons.

Entry 1's 15.63 mm housing, 18.5 mm height, 5.08 mm LED offset and approximate
1.6 x 1.7 x 0.6 mm recess/package figures are owner-reported and unverified. Do not turn them
into a cutout, footprint or clearance rule. The existing KiCad footprint was not read or
modified in this restricted input set; footprint-to-physical-sample verification is a follow-on
gate, not a claimed completed check.

The Input spec gives approximately 19.05 mm MX pitch [D]. Keep the Cherry MX/Kailh hot-swap
ecosystem as the reference; low-profile Choc remains outside the selected mechanical hypothesis
and lacks controlling local evidence in this round.

GRS Section 2.3.1 gives the standard four-layer JLC041621-3313 logical stackup: signal/GND/power/
signal-shield, with repo-wide 2 oz guidance. Use it as the starting fabrication hypothesis.
Board thickness/cutouts and assembly face remain dependent on actual stackup and switch/LED
geometry; do not infer them from a nominal layer count. The GRS generic single-sided face wording
and HID-specific rear-SMT/top-hand-solder descriptions also require explicit PoC assembly
orientation at the capture gate. No routing, footprint or layout is produced now.

### 8.3 Measurement boundaries and test points

Provide conceptual isolation/measurement points, without assigning new RefDes:

- Banana total input before and after the bulk-bank branch; local-regulator input/output;
  separate bridge, both FPGA devices, and each LED/driver branch.
- LED rail and logic/mux rail separately accessible. Meter the difference between LED photons'
  current path and control overhead, including deliberately dark but powered operation.
- Kelvin shunt measurement for peaks and larger loads, plus a removable series measurement link
  for sensitive DMM ranges. Check meter burden and shunt drop at the DUT before interpreting
  low-current readings.
- Scope contacts with adjacent local ground for 555 PWM, synchronized-duty diagnostics,
  all 12 theme PWMs, both selected triplets, representative key-mux outputs, LED current
  waveforms, matrix row/column controls and addressable data before/after translation.
- JTAG TDI at entry, USM TDO/HID TDI hop, final TDO, buffered TCK/TMS and both device-end
  clocks; accessible configuration status/reset and rail ramp probing.
- Bulk-cap current, terminal voltage and discharge path; verify effective capacitance, ESR,
  inrush and droop rather than assuming the nominal capacitor sum.
- Optical sensor/viewing reference and temperature measurement locations for LEDs, drivers,
  FPGA devices and regulator.

Fast peaks require a scope/current waveform measurement, not an averaging telemetry IC alone.
Do not assume the existing INA219/shunt arrangement resolves the smallest proposed LED currents.
Optional telemetry is a separate debug load and bus, not a new dependency for themes.

### 8.4 Debug segregation and optional timeout

The six binary LEDs show raw code bits, **not six additional cipher characters**. Gate off their
current and any debug status LEDs when comparing power/brightness; measure bridge attached,
idle and active separately. A debug code-source selector may compare input and final output,
but default display remains the requested depressed-key/input `ENC_DATA`.
When no printable event is valid, blank or clearly mark stale display state through debug
instrumentation; a retained code must not look like a live keypress.

Proposed timeout experiment [P]:

- Default mode: timeout disabled; low nonzero keyboard lighting continues on battery.
- Test mode A: adjustable idle interval, such as 10/30/60 s, then reduced but nonzero dim level.
- Test mode B: explicitly armed timeout-to-off comparison; never selected automatically or at boot.
- Separate wake control restores the pre-timeout level. Its path cannot assert
  `ENC_ACTIVE_INPUT_N`, change `ENC_DATA`, or create an output lamp event.
- Compare whether ordinary key activity merely resets the timer or also wakes; any ordinary
  printable key must still obey its normal data-entry semantics. Do not make the special wake
  key a hidden cipher key.

Log mode, interval, pre/post level, elapsed idle time and wake source in each measurement.
Reset/reprogramming must return to the default dim/no-timeout mode, not leave off behaviour armed.

## 9. Measurement and test matrix

Acceptance thresholds and final tradeoffs belong to **Izzy**. The expectations below establish
what each experiment must reveal; they are not approved brightness, battery-life or thermal
criteria.

| Test | Sweep / stimulus | Measurements and evidence | Decision exposed |
| :--- | :--- | :--- | :--- |
| Optical fit/readability | Actual south-oriented switch/keycap, top/reverse mounting, each R/G/B and all four themes | Legibility at fixed ambient/viewing geometry; housing collision, halo, legend uniformity | Lowest usable current and viable light path |
| Equal-brightness power | Every option at matched visual/photometric level, not matched register value | Banana watts, LED current, control overhead and per-colour duty | Architecture energy winner at useful brightness |
| Default battery mode | Dim baseline, no typing, then representative typing; no timeout | Full input average, separate LED/logic currents | Battery benefit without default-off behaviour |
| Low-level dimmer | RV1 full travel, static endpoints, illustrative 0.1/0.5/2 mA equivalent points | Lowest stable duty, monotonicity, hue, visible steps and update latency | Adequate dimming resolution and deliberate off |
| Synchronous versus AND | Sweep timer/PWM rates and very low duties; steady and moving RV1 | LED waveform, optical modulation spectrum, beat/hue variation | Whether experimental AND is acceptable; synchronous main-path validation |
| Worst-case drive | Qualified current settings, full RGB, simultaneous all-key on, abrupt off/on | Instantaneous current, droop, overshoot, driver voltage and temperature | Safe maximum capability distinct from default brightness |
| Scan fault | Normal scan plus stalled row/clock and blanking-boundary changes | Per-die pulse current, ghosting, stuck-row energy and hardware limiting | Scan safety and brightness-equivalent efficiency |
| Powered dark overhead | Dimmer deliberately off; debug disabled; idle/active FPGA and bridge | Separate mux, driver, pixel and FPGA currents | Fixed overhead significance at dim levels |
| Addressable integrity | Dark/low/full codes, complete chain, rail sweep inside later-qualified limits | Pixel current, low-code resolution, update/flicker, data thresholds and unpowered leakage | Whether pixel convenience offsets its overhead |
| Driver IC evaluation | Later-qualified device, local bus active/idle and loss of control | Quiescent current, scan/current limits, frame latency and behaviour on bus failure | C ranking and whether local bus is worthwhile |
| Keyboard truth table | Each key class, both Shifts together, release one, Space/Enter, bounce and multiple keys | Key select/LED channels, accepted ENC_DATA/valid, non-cipher event latch | Faithful topology and debounce/arbitration policy |
| Final-output independence | All 64 agreed codes; inject case-changing transforms; vary keyboard Shift separately | Correct physical lens, C2/C4, no-active blanking and invalid-code handling | Case derived from final data, not source Shift |
| JTAG discovery/programming | Scan both TAPs, program each while the other bypasses, repeat power cycles | Chain order/IDs, verified images, theme defaults/readback, status timing | Two-device programming proof |
| Runtime JTAG events | Space/Enter/wake events during idle, polling, programming and repeated presses | Host-visible delivery, acknowledge/clear, lost/duplicate event counts | Whether proposed JTAG UI transport is actually implemented |
| JTAG electrical margin | Low TCK first, then controlled speed/load increase; LEDs switching concurrently | TCK/TMS/hop/return timing, overshoot, errors and repeatability | Board-level margin, not a full-chain guarantee |
| USB/power sequencing | USB only, banana only, attach/detach PC, power loss/recovery | Rail back-power, input leakage, enumeration, safe LED startup | External-PC adaptation of production self-powered circuit |
| Bulk-cap/local 3V3 | Cold start, load steps, current-limit start, brownout and controlled discharge | Ramp versus 10 ms bound, inrush, effective C, ESR, FPGA/JTAG recovery | Adequate store and regulator transient/thermal margin |
| Thermal soak | Dim/default and qualified worst-case settings, each option | LED/driver/regulator/FPGA temperatures and drift in optical/current readings | Safe current ceiling and operating envelope |
| Timeout/wake | Disabled default, reduced-dim mode, explicitly armed off mode | Power/latency, restoration, zero cipher-valid events from special wake | Optional feature value without changing default behaviour |
| Debug subtraction/scaling | Binary/status displays off/on, bridge idle/active, representative/full load | Measurement burden and fixed versus population-dependent power | Credible full-board extrapolation |

Record actual part/version, image, clock/PWM/scan settings, rail voltage at the DUT, ambient
conditions, meter/shunt setup and uncertainty with every result. Fit a model of fixed overhead
plus population-dependent LED/controller current; do not multiply a small section's total power
by 42 and thereby multiply shared FPGA/bridge overhead.

Before interpreting tests as a selection, present Izzy with matched-brightness results, measured
worst-case peaks, thermal observations, manufacturing implications and behavioural discrepancies.
No numerical pass limit has been invented for legibility, flicker, battery life or wake latency.

## 10. Risks, necessary resolution gates and close-out

### 10.1 Remaining technical gates, not reopened owner answers

| Gate | Why necessary | Proposed disposition |
| :--- | :--- | :--- |
| Theme mux location / six-channel exceptions | Independent output case needs separate selection; a per-switch Shift-indicator mapping would also need C1 outside the shifted pair | Review the explicit local-selection proposal and physical Shift-indicator mapping before capture |
| Numerical character table | No exhaustive table in the permitted sources; PB indices are not cipher codes | Verify actual encode/decode logic at the later authorized implementation gate |
| Exact MAX10 support/pin fit | Family datasheet and SA reference do not establish SC package/configuration pins | Controlling OPN/pin/configuration guidance plus Quartus fit before capture |
| LED and driver qualification | No approved LED geometry/current/headroom facts | Local controlling datasheets and physical samples; no part selection by inference |
| Runtime JTAG non-cipher transport | Programming is not automatically a communication channel | Define and prove registers/host access, event handling and configuration interruptions |
| External USB attachment safety | Production internal-link assumptions differ from the PoC PC cable | Check self-powered enumeration and unpowered-board states |
| Exact bulk store | Allowed HID sources specify entry banks, not another storage assembly | Use those banks as reference; identify any intended additional assembly before capture |
| Production count/interface reconciliation | Output printable count, 12/16 colour lines and PB ownership differ from proposed implementation | Deferred close-out changeset, not silent connector or BOM edits |

Further answers are not needed to justify battery-dim default, south orientation, two devices,
JTAG-loaded themes, final-cipher case, the `+`/`/` alphabet or globally shifted digit/symbol
illumination with invariant character codes. Those are settled.
Any unqualified driver/matrix/pixel option remains a documented uncertainty, not a reason to
invent a support circuit or power number.

### 10.2 Follow-on close-out, only after testing and explicit approval

1. Record measurements and Izzy's selected PoC/production option, current ceiling, useful default
   and optional timeout decision. No selection or schematic/layout approval is implied here.
2. Reconcile USM theme storage/dimmer/JTAG device insertion; the current I2C-store placeholder,
   Colour4-reserved narrative and 16-line connector definition require an approved update.
   Update affected design files and new DEC entries amending relevant DEC-104/107 provisions.
3. Reconcile Input/Output colour-drive, Shift exceptions, mounting/assembly faces, output
   position counts, non-cipher UI routing and production pin ledger. Amend affected rationale
   from DEC-087 through a new decision; existing DEC files stay untouched.
4. Validate and update power allocation from measured FPGA, regulator, LED and driver loads;
   preserve the existing ceilings until approved. Any new production LED rail requires its own
   power, decoupling and inter-board review, not this proposal alone.
5. Revisit production MAX10 replacement separately; the merged PoC is not approval to change
   Encoder_Module parts, add a second module or assume certification compliance.
6. **Independent RFC 4648 correction DEC:** at owner-directed PoC close-out, create its own
   new DEC **amending DEC-035**, replacing the erroneous `=` alphabet-key interpretation with
   `+` and `/`. Do not fold this into the LED/PoC DEC and never edit DEC-035 in place.
   Re-check the affected paths recorded in owner-log Entry 8 and discussion README: encoder
   logic, keyboard/lightboard mechanical specs, root README and non-authoritative temporary
   mapping review. Padding `=` is not a 65th cipher value. No correction is applied now.
7. Reconcile discussion/todo/document state only in a separately approved close-out scope.
   Supplier PNs and MPNs remain protected, with no supplier-format findings. No BOM function,
   usage or signal notes are introduced.

## 11. Source and evidence notes

Only local sources were used; no web searches. Paths below are repo-relative. The source list
distinguishes directly reviewed evidence from older analysis claims.

| Source | Sections / pages and use |
| :--- | :--- |
| `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` | Entries 1-8: south orientation/unverified dimensions, dim default, two devices, nominal 5 V/local 3V3, mux topology, JTAG themes, final case and independent RFC correction |
| `.copilot\discussions\keyboard-led-poc-discussion\README.md` | Scope and proposal-only gate; deferred close-out changeset; older unanswered state not controlling |
| `.copilot\discussions\keyboard-led-poc-discussion\options-analysis-r1.md` | Sections 2-7: candidate inventory and historical comparison values, explicitly not independently device-verified here |
| `.copilot\discussions\keyboard-led-poc-discussion\squad-replies-q4-q8.md` | Theme delivery/555 and key-state alternatives; older assumptions superseded by completed owner input |
| `.copilot\todos\cypher-input-led-independent-rgb-pwm-review.md` | Scope, existing-drive preservation, later pin/rail/I2C and mounting implications; stale colour/communication assumptions not adopted |
| `design\Electronics\Cypher-Input\Design_Spec.md` | Sections 1, 3/3a, 4-8: key counts, PB reservation, Space/Enter, existing shared banks, 10 mA target, entry banks and assembly |
| `design\Electronics\Cypher-Input\Board_Layout.md` | Orientation and Sections 1-5: production PB/CB/JTAG interfaces and assigned connector roles, no free LED-PB assumption |
| `design\Electronics\Cypher-Input\Cypher_Input_64_Char_Design.md` | Sections 2-5: alphabet/physical PB allocation and global shifted baseline; no numerical ENC_DATA table |
| `design\Electronics\Cypher-Input\Cypher_Input_26_Char_Design.md` | Sections 1-5: single-case letters, no Shift/Space/Enter |
| `design\Electronics\Cypher-Input\Cypher_Input_10_Numeric_Design.md` | Sections 1-5: 10 digits plus non-cipher Space/Enter; no Shift |
| `design\Electronics\Cypher-Output\Design_Spec.md` | Sections 1, 3-8: one-hot/valid blanking, shared colour drive, per-position current switch, 30 mA design target and assembly |
| `design\Electronics\Cypher-Output\Board_Layout.md` | Orientation and Sections 2, 4-5: role-dependent valid input and Output JTAG consumption |
| `design\Electronics\Cypher-Output\Cypher_Output_64_Char_Design.md` | Sections 2-3: printable lens/PB mapping and contradictory stated 40 count versus 38 printable positions |
| `design\Electronics\User_Settings_Module\Design_Spec.md` | Sections 2, 4-6: current I2C placeholder, authoritative Input-to-Output JTAG hop, idle pulls and entry bank |
| `design\Electronics\User_Settings_Module\Board_Layout.md` | Sections 2-3: hub/HID pin maps, raw four-style signals and assigned 50 contacts |
| `design\Electronics\Cypher\Design_Spec.md` | JTAG Hub in Section 3 and Section 5 only: current 37-CPLD chain, bridge support/power, MPSSE and signal conditioning |
| `design\Electronics\Power_Budgets.md` | Logic and 5 V allocation tables: existing ceilings/FT232H allowance; not a MAX10 power estimate |
| `design\Standards\Global_Routing_Spec.md` | Stackup guidance, particularly Section 2.3.1: four-layer logical starting point; no thickness/assembly inference |
| `design\Design_Log\DEC-035_hid-keyboard-and-lightboard-use-a-40-position-qwerty-derived-layout-for-the-64-character-code-space.md` | Summary/Decision: recorded `+`/`=` error; read-only, independent amendment at close-out |
| `design\Design_Log\DEC-087_cypher-input-led-colour-architecture-moved-off-plain-bits-onto-local-rgb-select-circuit.md` | Decision: local mux/555 history and pure keyswitch PB intent; no in-place amendment |
| `design\Design_Log\DEC-102_cypher-ft232h-3v3-vregin-self-powered-5v-usb-net-retired.md` | Decision: controlling production 3V3 bridge-power interpretation |
| `design\Design_Log\DEC-104_user-settings-module-role-reworked-as-hid-colour-audio-hub-and-jtag-i2c-spine.md` | USM responsibilities; later amendment boundary |
| `design\Design_Log\DEC-107_usm-hid-connector-four-colour-style-signal-expansion.md` | Four independent styles and existing connector definition; later amendment boundary |
| `.copilot\discussions\max-10-fpga-details\Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf` | Intel 683794, 2022.10.31; locally OCR-reviewed pp.3-10, 14-20, 60-63; controlling family electrical facts cited in Section 7 |
| `.copilot\discussions\max-10-fpga-details\EPT_10m04_AF_S2_V4_Schematic.pdf` | PDF p.3: SA-labelled FPGA support example; p.5 local 5-to-3V3 regulator example; reference only, not controlling SC device guidance |
| `.squad\agents\senior-electronics-engineer\history.md`, `charter.md`; `.squad\decisions.md` | Morgan's scope/review responsibilities; no active shared decisions recorded |

**Review outcome requested:** Izzy can approve or revise the PoC concept and its explicit topology
extensions after reviewing this proposal. That review is still separate from authorizing schematic
capture, PCB layout, component approval or production-document close-out.
