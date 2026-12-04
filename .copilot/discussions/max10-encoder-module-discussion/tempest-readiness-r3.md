# TEMPEST-readiness R3 - Generic module follow-up

**Status:** Proposal/discussion only, nothing approved. No TEMPEST compliance claim or
authorization for schematics, layout, manufacturing, standards, BOM or DEC changes.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-03
**Basis:** Owner Entry 42; changes to R2 only, with supersessions listed in Section 9.

## 1. Evidence conventions and scope

**[OR]** Owner position; **[RR]** checked repository fact; **[GP]** general engineering
practice or explicitly identified external background; **[QR]** recommendation/calculation.
Evidence gaps are engineering/vendor verification gates, not unanswered owner questions.

| Alias | Repo-relative file |
| :--- | :--- |
| OIL | `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` |
| R2 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r2.md` |
| M5 | `.copilot\discussions\max10-encoder-module-discussion\module-pinout-proposal-r5.md` |
| P9 | `.copilot\discussions\keyboard-led-poc-discussion\poc-capture-readiness-r9.md` |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |
| GRS | `design\Standards\Global_Routing_Spec.md` |
| JLC | `design\Production\JLCPCB_Manufacturing.md` |
| QSPEC | `design\Datasheets\Samtec-qss-qts-product-specification.md` |
| HSC | `design\Datasheets\Samtec-hsc-report_qts-qss-05mm.md` |
| DEC057 | `design\Design_Log\DEC-057_daughterboard-mounting-hole-specification-and-standoff-bom-ownership.md` |

For the grounding inventory, `E/<board>` means `design\Electronics\<board>\Design_Spec.md`;
`E/<board>/BL` means `design\Electronics\<board>\Board_Layout.md`. All citations were checked
against the current files, not copied from historical line references.

**[OR OIL:1726-1733]** This is a reusable SoM-style interface, not a keyboard accessory.
MAX10 is its first programmable-device variant. Existing HID allocations illustrate migration
cost only; they do not determine the generic standard's clocks or capabilities.

## 2. T-9 - Closed-deferred; retain the standard RED/BLACK meanings

**[OR OIL:1725]** Scheme, level and laboratory selection are deferred to the whole device.
T-9 is therefore **closed-deferred**, not an outstanding module decision.

**[GP]** Respectfully, the owner's terminology is reversed relative to the convention in
[Wikipedia, "Red/black concept"](https://en.wikipedia.org/wiki/Red/black_concept)
(checked 2026-12-03): RED carries sensitive/classified **plaintext**; BLACK carries
**encrypted ciphertext**. Its examples describe encryption devices as "blackers", converting
red to black, and unencrypted red keys versus encrypted black keys. This is public background,
not a current controlled TEMPEST standard; BLACK does not mean every associated signal is non-sensitive.

**[RR R2:516-533]** R2 Section 11.2 already uses that plaintext/ciphertext distinction and
must not be flipped. A case-insensitive paired-term search of all `design` Markdown for
`RED[/ _-]+BLACK|BLACK[/ _-]+RED` found no matches; no project definition was established by
that check. **[QR]** At whole-device definition, use the standard meaning in the glossary,
or explicitly identify any project-specific definition and its difference from external texts.
No module requirement changes: this module assigns neither RED nor BLACK roles.
**[RR M5:126-129; R2:333-354]**

## 3. T-7 - Frequency menu for a generic SoM

### 3.1 The 1 MHz and 10 MHz proposals

**[RR DSM:714-724,732-739]** The local MAX10 table gives PLL input
**5-472.5 MHz**, PFD input **5-325 MHz**, VCO **600-1300 MHz**, and input duty cycle
40-60%, with I/O-standard/tool qualifications. Thus **1 MHz is below the documented direct
PLL input minimum**; this is not an evidence gap. **[GP]** It can be a fabric/counter reference
subject to routing/timing verification, or sampled by a faster domain, but cannot directly
drive that PLL. Fabric division cannot create a faster reference.

**[QR]** **10 MHz is a sound default candidate, not a universal reference for every future
IC/clock.** It is inside those ranges; divide-by-ten gives 1 MHz without another oscillator.
Other rates need legal PLL ratios/resources and suitable jitter/accuracy. Future variants
must verify their own limits. **[GP]** Many FPGA PLLs have several-MHz input minimums;
the specific MAX10 evidence, not that generalization, controls here.

### 3.2 Short menu for owner selection

All uses/trade-offs below are **[GP]**, not selected parts or verified stock/package/grade
availability. Derivation examples require engineering verification of legal PLL settings.

| Reference | Common use / deriving other clocks | Trade-offs, including startup and emissions |
| :--- | :--- | :--- |
| **1 MHz** | Instrumentation/counters; divide for slow enables; no direct MAX10 PLL multiplication | Less ubiquitous as a generic CMOS XO than 10/25/50 MHz. Lowest fundamental, not necessarily slower edges/fewer high harmonics. Startup source-specific |
| **10 MHz** | Instrumentation/reference distribution; divide to 1 MHz; PLL synthesis for faster logic | Common reference frequency; modest fundamental. Larger multiplication may affect noise, not an automatic jitter penalty. Specify startup |
| **12 MHz** | MCU/USB reference family; PLL-derived 24/48/96 MHz families | Familiar stock frequency, not proof of USB accuracy/jitter. Different harmonic comb; source-specific startup/noise |
| **24 MHz** | MCU/USB/media timing; divide to 12 MHz, multiply to 48/96 MHz | Familiar stock frequency; moderate multiplication. Higher fundamental than 10/12 MHz; no inherent startup/jitter advantage |
| **25 MHz** | Ethernet/networking; PLL-derived 100/125 MHz families; slow counter enables | Familiar stock frequency; 10 MHz requires more than integer division. Higher-frequency harmonics; source-specific startup/noise |
| **50 MHz** | FPGA development; divide to 25/10/1 MHz; multiply for faster logic | Familiar stock frequency/local precedent. Less multiplication can help, but more high-frequency activity; no guaranteed jitter/startup advantage |

**[RR DSM:876-878]** The local third-party board supplies 50 MHz to pad 26; it is precedent,
not a selection. **[GP]** Specify frequency error over temperature/aging, phase noise,
integrated/period jitter, supply/load sensitivity, startup-to-valid-output and enable recovery.
**[RR DSM:723-724]** The 1 ms PLL lock/relock maximum is not oscillator startup time.

### 3.3 Standard contract, variant implementation and pin cost

**[QR]** The generic standard publishes orientation, nominal 3V3/GND supply, clock-contact
locations/count, electrical directions/limits and capability/population manifest. Preserve
the twelve optional clock-capable J2/J3 positions, distinguishing inputs, outputs and
ordinary I/O. Future variants declare supported subsets, not universal silicon compatibility.
New contacts require allocation changes.
**[RR M5:76-82,1047-1055]**

**[RR DSM:414-440,906]** MAX10 has eight dedicated input pads in four pairs on banks 2/6;
DPCLK functions are locally undefined; PLL_L_CLKOUT is output. Exact PLL routing is open.
Pads, PLL maps, switching IP and divider solutions are **variant engineering**.

| Population option [QR] | Pin/cost/complexity consequence | TEMPEST consequence [GP] |
| :--- | :--- | :--- |
| No source fitted; all clocks external | Preserves 92 external user-I/O upper bound; carrier supplies reference and startup behavior | No local XO source, but clock still enters via connector and carrier |
| One fixed-frequency source fitted | One single-ended clock pad consumed: 91 external general I/O, or 89 with DEV_CLRn/DEV_OE reserved; simplest autonomous variant | One local fundamental/harmonic source and supply-current path to characterize |
| One footprint with documented population options, recommended | Same fitted pin cost; unpopulated option can reclaim its clock contact only with explicitly selected routing links. Specify source and carrier links as mutually exclusive; no tee stub/driver collision | Allows one source or external-only evaluation without two free-running sources; every population state needs its own record |
| Two independent sources | 90 external general I/O, or 88 with DEV_CLRn/DEV_OE reserved; additional source, routing, supply current and qualification | Two sources and possible mixing products; no second source justified merely to obtain 1 MHz |

**[RR M5:76-82,1101-1125]** The current map allocates all 200 contacts:
`92 user + 4 JTAG + 16 power + 88 GND = 200`, **zero RSVD**.
Subtract driven pads from 92; a differential source consumes two. Each dedicated FPGA
output-enable costs another I/O, as does the LED. Declare source-consumed connector contacts
unavailable, never implicitly repurposed. Do not double-count a replaced HID clock function. **[QR]**

**[GP]** No external USER IO per source is inherently needed: separate clock inputs can be
selected internally if the variant permits, under image/internal control. Oscillator enable
is a separate optional GPIO. Two drivers sharing a net need hardware isolation; firmware
input selection cannot disconnect them. Do not assume glitch-free LUT muxing or disable the
only clock needed to re-enable itself.
**[RR DSM:42-44,906]** The local evidence does not establish a legal MAX10 switching flow.

**[QR] Recommendation:** one population-selectable source position, normally fitted at
**10 MHz**, remaining clock inputs external, no dedicated enable GPIO by default. Keep the
source and bypass inside the shield boundary. The owner selects frequency/frequencies from
the menu; engineering then verifies ratios, startup, source specifications and exact pads.
This is a reusable default, not a clock choice inferred from the current keyboard firmware.

## 4. T-2 - Resolve copper and optional controlled-impedance User IO

**[OR OIL:1727]** The owner delegates the best stackup choice and requests future differential
reuse, not a new project-specific differential interface.

**[RR]** "Existing precedent" meant exactly:

- **GRS:115-129:** Cypher uses PCBWay, six layers and double-sided assembly; the physical
  target is 1.6 mm, **2 oz outer/1 oz inner**, with PCBWay geometry/impedance confirmation.
- **JLC:20-28:** that document decodes its stackup copper field as **2 oz outer/1 oz inner**;
  it does not establish a PCBWay stack or six-layer module requirement.
- **GRS:47,379:** system-wide 2 oz, explicitly on every layer in the latter clause. These
  conflict with the outer/inner wording; citing the precedent did not resolve that conflict.

**[QR] Resolved recommendation:** quote a symmetric **six-layer, 1.6 mm nominal,
1 oz finished outer / 1 oz inner** module, not 2 oz all-layer or Cypher's heavier outer copper.
**[GP]** At comparable dielectric spacing, thicker copper changes impedance geometry,
typically narrowing required traces, and complicates fine-space etch/dimensional control.
One-ounce outer copper eases breakout/pairs; one-ounce inner planes retain useful spreading.
**[QR]** Local evidence establishes neither a 2 oz need nor unconditional 1 oz sufficiency.
Validate rail widths, voltage drop, temperature rise and transient PDN impedance.

| Layer [QR] | Role and nearest intended reference |
| :--- | :--- |
| L1 | FPGA, bypass, clock source, fence and short signal escape; reference L2 GND |
| L2 | Uninterrupted GND reference/fence floor |
| L3 | Inner signals, selected pairs, wide power distribution pours where compatible; reference L2 GND |
| L4 | Inner signals and power pours; reference L5 GND |
| L5 | Uninterrupted GND reference |
| L6 | BtB connectors, small passives and short signals; reference L5 GND |

**[QR]** **S/G/S/S/G/S** replaces R2's S/G/S/P/G/S. Quote close signal-to-GND spacing and a
larger L3-L4 central separation; avoid parallel overlapping inner routes/broadside coupling.
This is not GND/S/GND stripline. Sized power pours/traces/vias replace a full L4 power plane;
verify PDN/decoupling. **[GP]** Continuous GND references avoid returns crossing split power
islands or relying on reference-change capacitors. Power pours cannot replace L2/L5.

**[QR]** At L1-to-L6 BtB transitions, preserve paired via geometry/length, use nearby GND
return vias connecting L2/L5 and the connector blade/ground contacts, minimize launch
discontinuities and stubs, and include pads/vias/connector in the channel model. Match delay
through bends and transitions, not only visible straight lengths. Keep the quiet L6 area
under the FPGA proposed in R2; these four routing layers need not all carry high-speed pairs.
**[RR R2:78-80; M5:88-94]**

### 4.1 Actual pairs and connector evidence

**[RR DSM:443-489]** The pin table identifies true TX/RX pairs on bottom banks 3/4;
other banks list RX pairs, not equivalent true transmitters. Controlled impedance alone does
not make two arbitrary GPIOs a differential transmitter. Candidate subset examples are:

| Pair | MAX10 p/n pads | Module p/n contacts | Checked consequence |
| :--- | :--- | :--- | :--- |
| B1 TX/RX | 39 / 38 | J4-5 / J4-3 | Adjacent positions 3/2 in the same odd row, flanked by GND positions 1/4 |
| B3 TX/RX | 43 / 41 | J4-6 / J4-4 | Same adjacent positions in the even row; not a pair across the blade |
| R28 RX | 100 / 102 | J3-11 / J3-9 | Adjacent positions 6/5 in the odd row; not a true-TX guarantee |

**[RR M5:269-272,299-301]** These are existing mappings, not proposed pin reassignment.
**[RR DSM:737-739]** Local single-supply -I7 tables give up to 290 Mbps for true bottom-bank
LVDS TX and high-speed RX, 200 Mbps for low-speed RX, under their stated conditions.
**Evidence gate:** confirm the selected standard is legal at this variant's fixed nominal
3V3 VCCIO, including bank restrictions/termination, in the vendor guide and Quartus;
pin names and trace impedance do not prove voltage-standard compatibility.
**[RR DSM:597-607,905; M5:1050-1053]**

**[RR QSPEC:255-261]** The connector specification uses 50 ohm SE / 100 ohm differential
system impedance and lists a 5 mm-stack bandwidth rating based on insertion loss.
**[RR HSC:291-313,449-460,504-531]** The actual characterization includes GSSG differential
testing with a grounded center blade; it includes test-PCB effects and does not evaluate
all via/stub effects. Its figures are not a measured channel guarantee for M5 or arbitrary
GPIO assignments. The existing map provides useful same-row pair adjacency and GND spacing.

### 4.2 Proposed optional-subset wording, not applied

> **[QR]** A variant advertising controlled-impedance User IO shall publish a named subset
> of eligible contacts, supported directions/electrical standards and a verified module
> channel definition. Other User IO remains generic and carries no differential/impedance
> guarantee. The carrier shall preserve the declared pair, polarity and return path and
> verify the complete link. No new RED/BLACK separation or blanket termination is implied.

| Required published field [QR] | Proposed starting allocation / evidence |
| :--- | :--- |
| Pair/contact list | Above candidates; final subset only after escape routing and tool validation; identify true TX, RX-only and any clock conflicts |
| Impedance | Propose 50 ohm SE and 100 ohm differential, initially +/-10%; fabrication targets, not promised measured values or protocol universality |
| Length/delay matching | Propose within-module intra-pair routed-length mismatch <=0.5 mm; publish actual lengths, via counts and extracted delay/skew including package/launch assumptions; carrier/system budget separately allocated |
| Reference | Record layer and reference for every segment: L1/L3 to L2, L4/L6 to L5; no plane splits; document return-via transitions |
| Fabrication/channel evidence | Quoted finished copper, dielectric/Dk, width/gap, etch/impedance tolerances, approved stack drawing, connector model/configuration and coupon/TDR or equivalent verification results |

**[QR]** Engineering tightens skew/impedance budgets for the interface/edge rate. PCBWay must
confirm geometry, tolerances, minimum features, vias and quote availability; local evidence
does not prove this build capability. Do not copy JLC widths.
**Departures:** GRS:47,379 all-layer 2 oz; :81-95 old four-layer module and L4 chassis/assembly
assumptions; :69-71 L1-only prototype placement. The copper and S/G/S/S/G/S arrangement
also differ from the Cypher example at :128,135-140; propose a **module-specific exception**,
not a silent rewrite of every other board. R2's copper question is closed by this analysis.

## 5. T-3 - Carrier exclusion zone and independent shield headroom

**[OR OIL:1730]** Nothing is to be fitted on the carrier under the module.
**[RR QSPEC:388-397; M5:910-937]** Separation is 5.00 mm nominal, not a qualified minimum.
Underside passives occupy that gap; the old 4.4 mm/0.6 mm assumptions prove no tolerance.

**Proposed requirement [QR]:**

> Every carrier shall implement a top-side no-fitted-component zone equal to the module's
> projected outline expanded outward by 1.0 mm as a provisional placement margin, increased
> where the published worst-case XY envelope requires it. Within that zone, only the specified
> mating connector assemblies, guide features and corner mounting hardware are permitted,
> in their dimensioned interface windows. No other components, sockets, probe contacts,
> soldered wires, THT leads from the opposite face or other protrusions may enter the gap.
> Flat carrier copper/traces, solder-mask-covered vias and flush test pads remain allowed
> outside interface-specific electrical/mechanical keep-outs; no raised test fittings, solder
> bumps or probing with the module fitted. Exposed copper must have documented clearance to
> every underside conductor and fastener; use mask coverage by default.
>
> The module shall publish an outline/datum-based carrier keep-out drawing with explicit
> connector/mounting exceptions, underside maximum-height map and worst-case Z-clearance
> envelope. Demonstrate clearance from the actual minimum mated separation, component/solder
> heights, PCB bow, placement and standoff/connector tolerances; 5.00 mm nominal alone is
> insufficient. Apply placement/3D DRC including opposite-face lead intrusion, then inspect
> the first fully assembled mated articles and close the measured tolerance stack.

**[QR]** The zone allows beneficial uninterrupted GND. Its provisional 1.0 mm margin is not
a Samtec tolerance. The separate top-side fence/lid envelope includes package, lid and
rework clearance above the module, not a greater connector gap.
**[RR P9:107,1295-1307]** The accepted HID envelope currently permits <=4.4 mm components;
it must be replanned around the empty zone, possibly moving circuitry or enlarging usable
carrier area. No fit within the existing carrier placement is established here.

## 6. T-5 - Carrier-only modules use GND; enclosure features remain chassis

**[OR OIL:1731]** The owner proposes this as a standards-level rule, not just an ENC exception.
**[RR GRS:303-331]** The daughterboard exception already supports carrier-only GND; named ENC
classification/chassis assumptions conflict. Broaden R2 Section 7, retaining GND mounting,
carrier-owned standoffs, sole system bond and a new amending DEC.

**[RR E/User_Settings_Module:19-35,66,205-208,214-215; E/User_Settings_Module/BL:184-188]**
USM is the **User Settings Module**: user-facing brightness dial, chassis-net holes, internal
BtB connectors, but explicitly deferred mounting location/method. Its intended chassis class
is consistent with that net, not proof of final enclosure attachment. Engineering must close
the owner's intended mechanical bond, not infer it from the name.

**Draft standards rule [QR]:**

> A carrier-only module with no direct enclosure contact shall bond its mounting contact pads
> and conductive support hardware to shared signal/power GND, and shall not create a local
> GND_CHASSIS domain. Its local GND shield/lid shall remain insulated from enclosure metal.
> An externally mounted, enclosure-contacting assembly shall connect its mechanical chassis
> features and external shield return path to GND_CHASSIS, isolated from local GND except at
> the equipment's defined system bond. The carrier shall distinguish module-GND supports
> from its own chassis mounts. In Enigma-NG the sole galvanic bond remains on the Power Module.
> A mixed carrier-mounted/exterior-facing assembly requires an explicit mechanical and
> electrical classification: isolated chassis shield features or insulated GND mounting,
> verified ESD/return paths and no accidental additional GND-to-chassis bridge.

**[GP]** Neither a connector nor an external face proves mechanical bonding class. A GND can
or GND standoff touching enclosure metal creates another bond; preserve metalwork ESD/shield
returns rather than diverting them through logic GND. Other hosts define their own system
bond; this generic module must not create one.

### 6.1 Affected-rule and board inventory, not edits

All rows below are **[RR]** locations and **[QR]** proposed disposition. `E` expands as in
Section 1. Chassis boards do not become daughterboards merely because they use BtB connectors.

| Record / checked lines | Effect of the proposed rule |
| :--- | :--- |
| GRS:56-58,69-71,81-95 | Retain enclosure-only chassis features; explicitly exempt carrier-only modules from bottom GND_CHASSIS pours and inherited four-layer/single-sided assumptions |
| GRS:202-210 | Keep chassis mounting/landing-strip continuity on enclosure boards; distinguish insulated local GND cans from chassis landing features |
| GRS:243-254 | Keep carrier ownership of purchased supports; clarify classification by actual attachment, not merely a connector or existence of a stock standoff; allow defined module hole/contact construction |
| GRS:296,300-331 | CM5-versus-chassis groups already fit; generalize daughterboard exception and record mixed-class treatment; preserve the Power Module sole bond |
| DEC057:14-38,42-55 | Replace named-only classification with a new amending DEC; historical ENC-as-chassis conflicts. M2.5 NPTH daughterboard rule also conflicts with the proposed module's four M3 holes (M5:1022,1030); document an explicit construction exception, do not silently resize |
| E/Encoder_Module:86,128-134 | Future SoM specification must use carrier GND, not the old ENC chassis domain; old hardware is not silently reclassified |
| E/Controller:30-35,76,164-166; E/Controller/BL:197-205,257-265 | Already conforms: CM5 supports are GND; carrier chassis holes are GND_CHASSIS. Preserve both groups |
| E/User_Settings_Module:66,205-208; E/User_Settings_Module/BL:184-188 | Intended external/chassis class remains GND_CHASSIS; verify deferred mechanical return path, not an automatic GND conversion |
| E/Cypher-Input:141,225-229,465-467; E/Cypher-Output:149,218-222,472-474 | Chassis holes remain chassis under their documented class; new SoM attachment supports on these carriers need separately identified GND interfaces |
| E/Cypher:87,187-193,846-847 | Same distinction: keep chassis holes; identify GND module supports without joining domains |
| E/Stack-Input:55,141-144,349; E/Stack-Output:55,112-115,260 | Existing chassis mounts remain so; being vertical/BtB-connected does not establish carrier-only mechanical mounting |
| E/Stack-Interposer:52,80-88,185; E/Stack-Blanking:55,93-96,170 | Existing chassis-net hole declarations remain unless a later actual mechanical redesign makes them carrier-only; no such redesign is established |
| E/Rotor:53-60,90; E/Rotor/BL:377-393 | Keep stationary hole/support-rod chassis continuity. A rotor stack is not automatically a carrier daughterboard; the rotating shroud is explicitly floating |
| E/Power_Module:69,196,501-505; E/Power_Module/BL:217-220 | Keep enclosure mounts and sole system bond; no net change |
| E/Cypher-Plugboard:108-110,144-150,270; E/Cypher-Plugboard/BL:21-26 | Keep metal jack bushings/enclosure and PCB chassis features; do not convert the external ESD return to signal GND |

**[QR] Minimal future merge:** new amending DEC, never DEC-057 in place; GRS clauses above;
new module spec/mechanical interface; actual carrier support/keep-out/interface records
(Cypher, Cypher-Input, Cypher-Output, PoC as applicable). Other chassis records are verification
checks, not mandatory rewrites. Close USM's deferred mechanical attachment/spec/layout.
Synchronize `design\Electronics\System_Architecture.md:130-138` classification language as
needed; its sole-bond rule remains. No component, BOM or hole-net change is applied here.

## 7. T-8 - Running status, not power present

**[OR OIL:1708,1733]** Retain nominal 3V3 only, always fitted and removable; reject R2's
plain rail indicator. The indication must honestly identify its source and limits.

| Option | What the evidence supports / what it cannot prove |
| :--- | :--- |
| Configuration-done pin | **[RR DSM:794-806; M5:782-804]** CONF_DONE is pad 138, internal with a pull-up/test pad, not a connector contact. Its rising edge precedes user mode by 182.8-385.5 us (DSM:781-800); it cannot alone prove running application logic or PLL lock |
| Firmware/user-logic GPIO, recommended | **[GP]** A supervised fixed-cadence heartbeat demonstrates that the implemented health/clock logic is progressing. It does not prove all application behavior correct; a free-running counter alone can blink while useful logic is stuck |
| Buffered configuration indication | **[RR DSM:873-875]** A local third-party SA design drives a transistor gate from CONF_DONE to switch an LED, avoiding direct LED loading. This is a configuration-state precedent, not a verified SC startup/health circuit or a new selected component |

**Evidence gap [RR DSM:806; M5:801-804]:** CONF_DONE/nSTATUS open-drain behavior, drive and full
release/startup polarity are unverified. A rising completion event proves neither safe LED
drive nor health; do not load its 10 kohm pull-up with an LED. No locally verified independent
watchdog/status output supplies zero-user-I/O application health.

**[QR] Recommendation and electrical contract:**

- Reserve one ordinary non-clock user GPIO, outside the selected differential subset, as
  active-low `STATUS_N` for the fitted variant. Connect incoming nominal 3V3 through its own
  series resistor/LED to that GPIO as a low-current sink; no other supply or VCCA load.
  Until a future map explicitly allocates it, this is a proposed function, not an assigned pin.
- Default firmware: dark before readiness; a fixed 1 Hz, 50% heartbeat after configuration,
  required-clock validation and startup self-check, supervised by meaningful application
  progress with a bounded timeout. No key/data/activity flashes, data-derived rates/PWM or
  fault-code messages. A stopped clock can freeze the LED either way: document that limit;
  a fail-dark guarantee requires independent supervision, not this simple indicator. **[GP]**
- Target about 0.2-1 mA useful viewing current, with
  `R >= (3.465 V - Vf_min) / I_LED_max`, followed by VOL/headroom, brightness and resistor-power
  checks across tolerances. Use the lowest validated drive setting meeting sink/load/timing;
  do not use the +/-25 mA absolute maximum as a design current.
  **[RR DSM:597-607,693-706]** LVCMOS DC specifications include 2 mA IOL; bank/package current
  limits remain locally unavailable. Verify startup/weak-pull behavior and aggregate limits.
- No extra connector exists: `200 = 92 user + 4 JTAG + 16 power + 88 GND`, zero RSVD.
  The LED reserves **one of those 92**, leaving 91 general I/O, or 89 with DEV_CLRn/DEV_OE
  reserved. With one local single-ended source as well: `92 - 1 LED - 1 clock = 90`, or
  `88` after the two DEV reservations; two sources plus LED leave `89/87`.
  **[RR M5:76-82] [QR]** If its existing contact remains connected, declare it status-output
  only in the fitted manifest; the carrier must not drive it. Do not silently call it spare
  generic I/O. Remapping/pin validation is engineering work, not a new owner question.
- Generic standard: define semantics/removable loading; each variant maps an output and
  publishes lost external capability. CONF_DONE cannot promise the same application health.

**[GP]** A potential data-dependent **optical channel** remains through supply/clock
modulation or health-state correlation. **[QR]** Use information-independent timing and
workload emission tests. Fit the normal LED; document removal of its dedicated LED/resistor
branch without breaking power/configuration/other routing. Record population/firmware and
revalidate. Removal, not firmware alone, strongly mitigates unacceptable optical emission.

**[QR]** Place it top-side, service-visible and accessible for removal, outside the opaque
can without a light pipe/aperture through the lid; route its exit over continuous GND.
It need not be visible outside the equipment. Underside placement conflicts with the limited
clearance and visibility. **[RR M5:601-618]** Accessible L1 3V3_ENIG and two GND pads already
exist, plus VCCA/configuration test pads. Retain them: cheap rail verification is worthwhile,
but no duplicate power-test-point set or power-present LED is justified.

## 8. Consolidated decisions and genuinely owner-held selection

Owner summaries below are **[OR OIL:1701-1709,1725-1733]**; recommendations are **[QR]**.
Closed means no further owner answer needed for this discussion, not implementation approval.

| Decision | Owner position | Current recommendation | Status |
| :--- | :--- | :--- | :--- |
| T-1 | No formal TEMPEST requirement; best practical readiness/evidence | Configuration-specific integrator evidence, not a module level/certificate | Closed direction; R2 scope retained |
| T-2 | Six layers; choose best option; support selected future differential uses | 1 oz outer/1 oz inner, S/G/S/S/G/S; optional published impedance subset; quote/PI/SI validation | Engineering-resolved proposal |
| T-3 | FPGA-up, small passives below, can provision; empty carrier zone | 5 mm nominal stack, dimensioned no-component zone with interface exceptions; separate can headroom | Closed direction; tolerance/fit gates |
| T-4 | Carrier-specific I/O/clock conditioning | Preserve carrier responsibility and R2's source-location/bidirectional caveats; do not disturb accepted JTAG networks | Closed direction |
| T-5 | Carrier modules GND; external modules chassis | Apply actual mechanical/return-path classes, GND supports for this SoM, isolated chassis features and sole system bond | Closed direction; future standards merge |
| T-6 | Carrier/firmware owns domains; User IO on every edge | No module RED/BLACK assignment or certified separation promise; keep truthful physical maps | Closed direction |
| T-7 | Generic reusable standard; owner selects frequencies from menu | One population-selectable source position, normally 10 MHz; divide for 1 MHz, retain other external inputs | **Frequency selection open** |
| T-8 | Running status, not power; 3V3, fitted/removable | One-GPIO supervised fixed heartbeat with honest limits and removal procedure | Engineering-resolved proposal |
| T-9 | Whole-device decision later; terminology concern raised | Scheme/level/lab deferred; retain standard plaintext-RED/ciphertext-BLACK meanings | **Closed-deferred** |

**Only owner-held question:** which frequency/frequencies from **1, 10, 12, 24, 25, 50 MHz**
should be selected? Recommend **one 10 MHz source**, not separate 1 MHz and 10 MHz oscillators.
If the owner selects two, engineering assesses resource/pin consequences and whether synthesis
meets the requested references. Copper, exact pads, resistor values, oscillator qualification,
mechanical tolerances and legal clock routing are not further policy questions to return.

**[QR] Integrator deliverables:** retain R2's readiness evidence scope, adding the generic
standard/variant capability manifest, clock/LED population and firmware contract, stack/CI
channel and return-path data, carrier keep-out/height map and grounding-class drawing.
Ship reproducible operating modes and configuration-specific conducted/radiated/optical
characterization with limits, setup and untested states clearly identified; do not substitute
an EMC result for TEMPEST evaluation. Whole-device authorities determine acceptance.

## 9. Superseded R2 text and newly affected records

**[RR]** R2 is unchanged. This revision supersedes only:

| R2 checked location | Replacement |
| :--- | :--- |
| R2:62,86,465-493 | T-8 static/power LED, no-GPIO wiring and zero LED pin cost: replaced by Section 7 running-status contract |
| R2:145-166,565-568 | S/G/S/P/G/S and preserve-2-oz/outer-inner copper question: replaced by Section 4 engineering choice and quoted exception |
| R2:211-221 | Opposing-carrier component allowance as an integration option: replaced by Section 5 empty zone; arithmetic remains historical, not permission to fit parts |
| R2:306-329 | ENC-only grounding treatment broadened by Section 6 class rule; GND/no-second-bond and new-DEC obligations retained |
| R2:61,357-365,409-436,561-564 | Firmware-use-case/keyboard-spare-led clock selection basis: replaced by Section 3 generic menu/default; physical pad arithmetic retained and LED cost added |
| R2:63,497-498,555-573,596-600 | T-9 explanation still awaiting response and two owner questions: now closed-deferred T-9 and frequency selection only |

**[QR]** Retain R2 Section 11.2's RED/BLACK convention and Sections 6/8's carrier termination
and role-agnostic limits. Other unchanged provisions are not reopened.

New findings or **new consequences beyond R2's stale-record ledger**; none edited:

- **[RR DEC057:42-49; E/Controller:164-166; E/Controller/BL:197-205,257-265]** DEC-057's old
  CTL hole groups assign CM5 to MH1-MH4, chassis to MH9-MH12 and JDB to MH13-MH16; current
  Controller uses MH13-MH16 for CM5 and MH1-MH4 for chassis. The new amending DEC must reconcile
  that classification/group conflict, not perpetuate old numbers or edit the old DEC.
- **[RR `design\Electronics\Boards_Overview.md:68`;
  `design\Electronics\System_Architecture.md:56-58`; DEC057:22-24]** Shared overviews already
  call ENC a generic daughterboard while the DEC explicitly denies that class.
- **[RR M5:1049-1055; P9:102,107,1295-1298]** Beyond R2's general stale-clock/LED/height notes,
  the future contract must distinguish the optional differential subset, status-loaded contact,
  source population and strict no-fitted-components zone. The old 4.4 mm permission is no
  longer a fallback even if its tolerance arithmetic were closed.
- **[RR E/User_Settings_Module:205-208; E/User_Settings_Module/BL:184-188]** USM's intended
  external classification still lacks a final documented mechanical mounting/return path.

Only the authorized one-word correction/Entry 42 and this new R3 are changed this round.
No GRS, DEC, design specification, BOM, library, earlier revision or other discussion was edited.
