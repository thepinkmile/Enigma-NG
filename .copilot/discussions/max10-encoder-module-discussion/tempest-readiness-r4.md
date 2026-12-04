# TEMPEST-readiness R4 - Two references and selectable LED loading

**Status:** Proposal/discussion only, nothing approved for capture, layout or ordering.
No TEMPEST compliance claim; no design, BOM, DEC, GRS, standards or KiCAD change authorized.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-03
**Basis:** Owner Entry 43; concise delta to R3, not a replacement for its unchanged provisions.

## 1. Scope and checked sources

**[OR]** Owner position; **[RR]** checked local fact; **[GP]** general engineering practice;
**[QR]** recommendation/calculation. Source gaps are not additional owner policy questions.

| Alias | Repo-relative file |
| :--- | :--- |
| OIL | `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` |
| R3 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r3.md` |
| M5 | `.copilot\discussions\max10-encoder-module-discussion\module-pinout-proposal-r5.md` |
| P9 | `.copilot\discussions\keyboard-led-poc-discussion\poc-capture-readiness-r9.md` |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |
| BOM | `design\Electronics\Consolidated_BOM.md` |
| ROT | `design\Electronics\Rotor\Design_Spec.md` |

**[OR OIL:1751-1752]** The owner proposes 10 MHz plus 100 MHz and a user-selectable LED branch
on one User IO contact. **[QR]** Treat both as reusable SoM features, not keyboard-specific
requirements. Existing rules expose merge consequences, not a veto on this discussion.

## 2. Clock evidence and what 100 MHz adds

### 2.1 Re-verified MAX10 limits

| Item | Local evidence [RR] | Consequence |
| :--- | :--- | :--- |
| PLL input / PFD | 5-472.5 MHz / 5-325 MHz, DSM:714-715 | Both 10 and 100 MHz lie inside these numeric ranges |
| VCO / duty cycle | 600-1300 MHz / input 40-60%, DSM:716-717 | Select legal multiplication/division and source duty cycle |
| PLL outputs | External output <=472.5 MHz; -7 global PLL output <=450 MHz, DSM:720-721 | Not an arbitrary-pin output guarantee |
| Clock network | 10M04 -I7 clock-tree limit 416 MHz, DSM:710 | Do not treat 450 MHz as this device's usable global-network limit |
| Startup | PLL lock/relock <=1 ms, DSM:723-724 | Does not specify oscillator startup, POR or clock-switch latency |
| Single-ended inputs | Clock pins use bank DC levels, DSM:439,736; 3V3 LVCMOS VIL<=0.8 V, VIH>=1.7 V, DSM:699-700 | Nominal 3V3 source is a compatible DC proposal, not 5V-tolerant clocking |

**[RR DSM:732-736,905-906]** Maximum frequency depends on I/O standard and Quartus;
exact clock-to-PLL mapping remains open. **100 MHz on a dedicated 3V3 LVCMOS input is a
credible candidate below the numeric PLL/network limits, but not yet a locally verified
pin/standard-specific guarantee.** Confirm the exact assignment and input timing in Quartus.
The 50 MHz single-ended reference-board precedent is LVTTL, not proof of 100 MHz LVCMOS.
**[RR DSM:876-878]**

**[RR DSM:418-427,489-493]** CLK0/1 pads 26-29 and CLK2/3 pads 88-91 form differential RX
pairs. **[QR]** A 100 MHz differential-clock variant is possible in principle, using a true
pair, but must verify receiver standard, common-mode/swing, termination and fixed-3V3 bank
compatibility. **[RR DSM:737-739]** The listed LVDS data rates do not themselves establish a
100 MHz differential clock's duty-cycle/input-mode legality. No extra rail is proposed.

### 2.2 Arithmetic: a second oscillator is not needed merely to obtain 100 MHz

**[GP]** For an integer PLL, use `fPFD=fREF/N`, `fVCO=fREF*M/N`, `fOUT=fVCO/C`.
**[QR]** These candidates satisfy the transcribed frequency ranges and remain below 416 MHz:

| fREF MHz | N | M | fPFD / fVCO MHz | Example C -> output MHz |
| :--- | :--- | :--- | :--- | :--- |
| 10 | 1 | 60 | 10 / 600 | 6 -> 100; 12 -> 50; 24 -> 25; 25 -> 24; 50 -> 12; 60 -> 10 |
| 10 | 1 | 100 | 10 / 1000 | 8 -> 125; 10 -> 100; 20 -> 50; 40 -> 25; 100 -> 10 |
| 10 | 1 | 120 | 10 / 1200 | 12 -> 100; 25 -> 48; 50 -> 24; 100 -> 12; 120 -> 10 |
| 100 | 1 | 6 | 100 / 600 | 6 -> 100; 60 -> 10 |

**Evidence boundary [RR DSM:42-44,903-906]:** local sources do not establish M/N/C ranges,
counter modes, output-counter count or exact SC PLL resources. These are **frequency-compatible
candidates, not validated PLL configurations**. Quartus must confirm each tuple, routing and
simultaneous-output set; the rows represent alternative VCO settings, not concurrent promises.
The local family PDF is image-only: rechecked PDF pp.18-19,26-28,54 yielded no extractable text;
the transcribed DSM is the usable local evidence (DSM:14-17). No clocking guide or Quartus
executable was available for additional validation. Not every audio/media rate follows from
either reference using a legal integer PLL.

### 2.3 Four architectures compared

All comparisons below are **[GP]** with **[QR]** engineering interpretation.

| Architecture | Useful property | Cost / limitation |
| :--- | :--- | :--- |
| 10 MHz only; PLL-derived 100 MHz | Lowest source count; PLL output is frequency/phase related to its reference while locked | Consumes PLL resources; 100 MHz waits for configuration/lock; source and PLL both affect jitter; startup phase is not automatically repeatable |
| Both fitted, separate clock inputs | Direct references without spending a PLL merely for 100 MHz; useful independent clock/resource choices for future applications | Two pads, source power/area, bypass and stronger high-frequency activity; independent XOs drift and are not phase-locked, despite nominal 10:1 frequency ratio |
| Both fitted, selected/gated | Select one internal root and disable the unused source where supported | Still two pads with separate inputs; needs verified clock-control/reset sequence. OE may only stop output, not the oscillator. An external clock mux could use one FPGA pad, but adds hardware, noise/delay and control requirements |
| 100 MHz only; divide for 10 MHz | One source; divide-by-ten gives a related slow reference, no PLL needed for that division | Fabric-derived output needs proper clock routing/timing, or use a clock-enable instead. Cannot supply a divided clock before user logic operates; continuously carries the higher-frequency source |

**[GP]** Separate oscillators need CDC/reset-domain treatment. A PLL-derived clock has a
defined frequency relationship while locked, not guaranteed phase across arbitrary resets.
Neither architecture guarantees lower jitter without source/PLL measurements. Dynamic load
power scales approximately as `C*V^2*f`: the documented 6 pF clock input alone represents
about 6.5 mW at 3.3 V/100 MHz versus 0.65 mW at 10 MHz, excluding routing and source losses.
**[RR DSM:436] [QR]** This is a switching-load estimate, not the oscillator supply budget.

**[QR] Recommendation:** provide **two separately routed, population-selectable 10 MHz and
100 MHz source positions**, normally both fitted for the reusable variant. Default 10 MHz
enabled and 100 MHz output disabled, with a service strap to enable it. Prefer true core
standby; an OE-only candidate must explicitly record that its core still runs. Do not spend
a GPIO on enable by default. Applications needing both enable both; the lower-source-count
population remains 10-only, without claiming that configuration is always the quietest.
This follows the owner's proposed pair without claiming that the second source is essential.

### 2.4 TEMPEST/EMC and source specification

**[GP]** A 100 MHz CMOS clock has harmonics at hundreds of MHz and beyond; edge rate,
asymmetry, load and return discontinuities govern the spectrum, not frequency alone.
Two sources add possible beat/mixing products and supply modulation; a can does not remove
conducted clock current or information-correlated modulation.

**[QR]** Keep both sources, immediate bypass and source-to-FPGA routes inside the fence,
close to their destination pads and away from seams/LED-switch access. Use L1 over L2 or
appropriate inner routing over uninterrupted GND in R3's six-layer, 1 oz S/G/S/S/G/S proposal.
**[RR R3:145-173]** Do not split return planes or power oscillators from filtered VCCA.
Provide source-local damping where SI analysis requires it; this conditions an on-module
source, not a blanket resistor on every generic User IO. The local 50 MHz example has
source series damping, but its value is not a 100 MHz selection. **[RR DSM:876-878]**
Choose damping/drive for load, edge and overshoot; place it at the actual oscillator output.

**[GP]** Differential signaling can reduce common-mode radiation/ground bounce when balanced,
but mismatch and return discontinuities undo that benefit; it consumes two input pads and
can add bias/termination power. **[QR]** Start with short, damped 3V3 LVCMOS routes under the
can; retain a differential 100 MHz variant only after receiver/SI verification, not because
100 MHz inherently demands it. Reserve fence/lid geometry for both sources and characterize
both-on, each-only and disabled states with the actual lid. No attenuation is predicted.
Bond the fence/can to module GND and retain carrier-GND mounting; neither switch access nor
the can creates a chassis bond. **[RR R3:274-283,301,313-315]**

**[QR]** Do not export the raw 100 MHz source by default. An explicit clock-output interface
is acceptable only with declared voltage/load, controlled return/impedance, source termination,
connector/trace SI and equipment-level emission assessment. Prefer a verified FPGA forwarding
or buffered output to a tee off the source input; account for its extra output function.
Carrier-supplied 100 MHz remains valid: it avoids a second local source and may preserve
system coherence, but brings clock energy through the connector. A local source shortens
that path and controls loading, at the expense of module power, heat and shielded area.

| Proposed source requirements [QR], not vendor facts | Qualification / sourcing gate |
| :--- | :--- |
| 10 and 100 MHz; nominal 3V3 supply; initially XO-class +/-50 ppm total over specified temperature/aging | Declare initial, temperature, supply/load and aging budget separately; precision applications may need another population class |
| 3V3 LVCMOS, 40-60% duty, documented drive into >=6 pF plus actual route/parasitics | Verify pin-standard timing, overshoot, edge rate and duty at the FPGA; no assumed 100 MHz guarantee |
| Clean-clock jitter/phase-noise specification | DSM:734-735 requests a clean source below 200 ps; confirm metric/bandwidth, not interchange RMS phase jitter with peak cycle jitter |
| Defined enable polarity/default, disabled output, startup-to-valid, standby current and wake time | Verify core-stop versus output-only disable; define a safe idle input if tri-stated, hold consumers in reset while off, and wait for stable reference/PLL lock before synchronized release |
| Low-profile SMT oscillator package class, preferably about 3.2 x 2.5 mm; target <=1.2 mm height | Proposed envelope only; confirm actual padout, courtyard, temperature rating, reflow, bypass and can clearance; differential options need their own footprint |

**[QR]** Engineering prepares local candidate datasheets, operating-temperature/current
budgets, jitter/startup comparisons and package drawings for owner part approval. No MPN is
selected here; the checked BOM timing item is a crystal, not a qualified 10/100 MHz source.
**[RR BOM:159,190]** Missing candidate evidence is not permission for web component research.

### 2.5 Generic standard versus MAX10 variant

**[QR]** The standard publishes frequencies/stability/output types, source-consumed versus
external/output contacts, population and enable truth tables, disabled-output/loading states,
startup requirements and permitted source combinations. Preserve the clock-contact framework,
not an assumption that all future ICs accept these clocks. The MAX10 variant owns exact
pads/banks, I/O standards, PLL tuples, clock-control resources, reset sequence and measured
route/loading limits. The carrier selects a documented configuration, never two drivers on
one net. No automatic source selection or universal future-device timing is implied.

## 3. LED option: isolate the branch, not merely the light

**[OR OIL:1752]** Default uses one User IO, selectable for external use. **[QR]** Retain R3's
active-low `STATUS_N` (R3:338-341) and cover both readings without another owner question:

- **Disconnect and free:** retain the FPGA-to-connector trace continuously; a switch disconnects
  only the local LED/resistor branch. Load matching external-I/O firmware before carrier use.
- **Carrier-hosted indicator:** open/omit the module branch; the same connector contact can
  feed a carrier LED/resistor or buffered indicator. That contact remains a status output
  while the image generates status; it is not simultaneously arbitrary external I/O.

**Proposed topology [QR]:** `FPGA GPIO -- continuous main net -- existing User IO contact`.
At a tee, connect `switch -- LED cathode`; the LED anode returns through its current-limiting
resistor to incoming nominal 3V3. Put the **switch nearest the tee**, not only in the LED's
supply leg. Opening it isolates the LED/resistor and their long branch from the main net;
the short tee-to-contact trace and switch capacitance still remain. No new connector pin.

### 3.1 Options and failure modes

| Option | Benefits | Trade-offs / failure modes [GP] |
| :--- | :--- | :--- |
| Series SPST DIP/slide, recommended | Reversible user option, no control GPIO; default closed for LED | Finite open capacitance/leakage and short stub; contact contamination/oxidation, handling ESD, accidental setting and vibration. Qualify dry-circuit contacts at sub-mA LED current |
| 0 ohm link / solder bridge | Lowest profile, simple assembly-time selection; remove/open at tee | Rework needed; wrong population or solder bridge reconnects LED. Residual pad capacitance/stub; not a finger-operated option |
| Fit/omit LED branch, R3 baseline | Fewest normal parts; removal possible | Repeated changes impractical; deleting only LED leaves a longer branch/resistor capacitance unless layout isolates it at tee |
| Electronic isolation / buffer | Strap or firmware selection, no moving contact | Input/off capacitance, leakage, power-off backfeed and supply noise remain. One FET may leave a body-diode path; supply-side LED gating does not free the GPIO load. Use validated isolation, not assumed disconnection; firmware enable costs another GPIO if dedicated |
| SPDT GPIO-to-LED-or-connector selector | Can disconnect the carrier during default LED operation | Inserts a contact/discontinuity in the external signal path, adds failure/height; still cannot change FPGA firmware direction automatically |

**[QR] Recommendation:** a **single-pole, latching, low-profile SMT slide/DIP-style switch**
in the local branch, shipped LED-enabled; prefer a one-pole slide over a bulky multi-position
DIP. Keep a documented solder-link population alternative if the qualified switch cannot
fit the top envelope. No automatic sensing GPIO is justified: switch position and firmware
profile form one service configuration. A second sensing pole/strap read by the FPGA would
need a separately budgeted input, not a free automatic feature.

### 3.2 What the carrier actually sees

| Branch / firmware state | Carrier contract [QR] |
| :--- | :--- |
| Closed, STATUS image: default | FPGA status output plus LED load. Carrier may observe within stated load limits, not drive it |
| Open, STATUS image | Local LED isolated, but FPGA still drives heartbeat: **not a freed external input** |
| Open, external-I/O image | Available carrier user pin within its published bank/route limits; agree direction/ownership before driving |
| Closed, external-I/O image | Carrier driving low sinks LED current and lights it; connected FPGA output can contend. Not the advertised unloaded external mode |
| Module branch open, carrier LED fitted | Carrier supplies/limits/buffers its LED appropriately; manifest declares that external load and status firmware |

**[QR]** Change switches unpowered, then select/verify the matching image before attaching
an active carrier driver. Opening a mechanical contact does **not** make an FPGA output
high-impedance. The manifest must state pin/contact, branch setting, assembly default,
firmware identity/direction, residual open-state loading and safe carrier connection sequence.

### 3.3 Emissions, mechanics and assembly

**[GP]** An open contact is not an RF shield: parasitic capacitance couples energy into the
disconnected branch, and accessible metal/actuation brings ESD and reliability exposure.
**[QR]** Put the tee/switch/LED outside the opaque can, on a non-clock GPIO outside the
controlled-impedance subset; cross the fence underneath over continuous GND, without a lid
hole or light pipe. Keep the main User IO route short/branch-free apart from the measured tee.
Declare maximum usable edge rate/loading after SI validation; isolation does not guarantee
a high-speed or differential pin. Do not claim zero leakage or zero optical modulation.

**[RR R3:342-367]** Retain fixed-cadence, application-progress-supervised status with no
data/activity PWM, and the 0.2-1 mA series-resistor/drive checks. **[QR]** Off disables the
intended optical channel, not every RF/conducted path. Keep physical LED removal available
for stringent integrations and record the evaluated branch/firmware state.

**[RR M5:917-932; R3:234-254]** The 5.00 mm nominal gap is not switch headroom; the carrier
exclusion zone remains empty except mating/mounting interfaces. Put no switch underneath.
Top-side switch/actuation and both oscillator packages must clear the actual can and
equipment envelope. M5's 1.60 mm FPGA height is explicitly unverified; do not infer a switch
height allowance from it. Prefer SMT/no protruding tails; quote reflow compatibility,
inspection, retention/contact life, vibration behavior and access with the lid fitted.
An insulated service actuator outside the can is preferable to a chassis-touching metal lever.

### 3.4 What local switch/library evidence actually exists

**[RR BOM:134-135,142,154; ROT:309-324]** Local records contain panel toggle/tactile/momentary
switches and a six-position, 2.54 mm THT DIP used for rotor settings. Those are precedents,
not a selected one-pole SMT switch or proof of its height/contact suitability.

**[RR, direct filesystem inspection]** In `src\Electronics\Library`, `LIBRARY_NOTES.md`,
`SamacSys_Parts.kicad_sym`, `.lib`, `.dcm` and `.mod` are absent in this working tree.
`SamacSys_Parts.pretty` contains only `T521B.kicad_mod`;
`src\Electronics\Library\SamacSys_Parts.pretty\T521B.kicad_mod:1-4` identifies an SMD
polarized-capacitor footprint, not a switch. No DIP/slide/jumper symbol or footprint was
verified present. No low-profile-switch library readiness is established by BOM checkmarks.
This is a local-inventory evidence gap, not a claim about installed/global KiCAD libraries.
No library file or part number was changed.

## 4. Pin budget: default versus selectable external mode

**[RR M5:76-82]** Keep `92 user + 4 JTAG + 16 power + 88 GND = 200`, **zero RSVD**.
**[QR]** General external-I/O ceiling is `92 - S - L - E`, minus two if DEV_CLRn/DEV_OE
are reserved: S = local-source input pads; L = one while status owns the LED pin, zero when
isolated **and** configured for external I/O; E = dedicated enable/sense GPIOs, default zero.

| Source input pads / branch mode | No DEV reservation | DEV_CLRn/DEV_OE reserved |
| :--- | :--- | :--- |
| None / isolated external mode | 92 | 90 |
| One SE source / isolated external mode | 91 | 89 |
| One SE source / default LED status | 90 | 88 |
| Two SE sources / isolated external mode | **90** | **88** |
| Two SE sources / default LED status | **89** | **87** |
| 10 MHz SE + 100 MHz differential / isolated external mode | 89 | 87 |
| 10 MHz SE + 100 MHz differential / default LED status | 88 | 86 |

**[QR]** With the recommended two-SE-source build, 89/87 is the conservative default
general-I/O budget; 90/88 is conditional on isolation plus firmware/carrier agreement.
Disabling a fitted oscillator's OE does not reclaim its pad; source isolation and routing
population changes are required. Additional clock-output functions also consume general
I/O. These are allocation ceilings, not completed per-edge/pad capability guarantees.

**[RR M5:876-883]** Example candidate routes are 10 MHz to pad 26/J2-39 and 100 MHz to
pad 88/J3-29; differential 100 MHz would also need pad 89/J3-27. **[QR]** Confirm legal
clock routing first. Isolate source-consumed connector positions explicitly in the variant
map; never allow a carrier source and local push-pull oscillator onto the same net.
External clocks use other clock inputs or mutually exclusive physical source-selection
links. Internal selection requires verified clock-control resources, not arbitrary LUT muxing.

## 5. Updated dispositions, carried gaps and future merge

| Item | R4 disposition [QR], based on owner proposal [OR OIL:1751-1752] | Status |
| :--- | :--- | :--- |
| T-1 / T-9 | Readiness evidence only; whole-device scheme/lab deferred; no RED/BLACK role assigned | Closed directions retained |
| T-2 / T-3 | Six-layer 1 oz recommendation, qualified CI subset and empty carrier zone retained; check added source/switch/can envelopes | Closed directions; engineering fit/SI gates |
| T-4 / T-5 / T-6 | Carrier-owned generic conditioning/domain use and GND mounting retained; source-specific local damping justified above | Closed directions retained |
| T-7 | Two independently routed 10/100 MHz positions, fitted reusable variant with defined enable states; 10-only population retained | Frequency/source candidate confirmation only |
| T-8 | Default fitted heartbeat LED with manual branch isolation; firmware change required for arbitrary external use | Engineering recommendation; no intent question left |

**Only owner-held confirmation:** accept the proposed 10/100 MHz source pair and, when local
candidate evidence is supplied, approve oscillator parts/population. The wording "maybe" is
not ordering approval. Engineering resolves pads, switch implementation and qualification;
all new components still require normal owner approval before any later implementation.

**Carried/new evidence gates, not extra policy questions:**

- **[RR DSM:42-44,732-736,904-909]** Quartus M/N/C legality, simultaneous clock resources,
  exact 100 MHz 3V3/differential input standards, pin routing and switching/reset behavior.
- **[RR DSM:14-17; BOM:190] [QR]** Actual oscillator datasheets: stability, distinct jitter
  metrics, startup/standby behavior, current, package and temperature/reflow qualification.
- **[RR R3:212-220,245-254] [QR]** Quoted stack/impedance, source launches, can fit, thermal
  budget and mechanical tolerances; actual open-switch capacitance/leakage/contact ratings.
- **[RR, direct filesystem inspection; Section 3.4]** Missing local notes/symbols/switch footprints: obtain reviewed
  local candidate data and validate library completeness later; no import authorized now.

**[QR] Later guided merge:** update M5's source/LED/contact/population/carrier rules
(M5:76-82,868-906,1047-1055); P9's LED and carrier allocations/keep-outs
(P9:102,107,1295-1298); generic-standard and MAX10-variant specifications, firmware profiles,
assembly instructions and configuration-specific emission evidence together. Carry forward
R3's GND/standards reconciliation and new amending DEC obligation (R3:274-283,301,313-315);
never amend an existing DEC in place. No GRS rule is silently imposed or changed here.

## 6. R3 statements superseded

- **Section 3.3 and Section 8 T-7:** replace the preferred single 10 MHz position with the
  two-position architecture above; replace the frequency-menu question with pair/candidate
  confirmation. R3's no-shared-drivers and variant-specific clock-routing cautions remain.
- **Section 7 and Section 8 T-8:** replace the fixed status-only pin/removal-only option with
  default-connected, manually isolatable LED loading and an external-I/O firmware mode.
  Keep active-low 3V3 signaling, honest heartbeat semantics, optical cautions and removal.
- **Section 7 pin totals:** status mode retains R3's two-source 89/87; isolated external mode
  can recover one pin to 90/88. Merely opening the switch or disabling a clock is insufficient.

R1/R2/R3 remain unchanged. Other R3 positions are carried only where they interact above;
no production, standards, DEC, BOM, library or KiCAD file is edited.
