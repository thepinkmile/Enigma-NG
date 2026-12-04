# TEMPEST-readiness R2 - Owner answers and engineering response

**Status:** Proposal/discussion only, nothing approved. No TEMPEST requirement or certification
claim; no authorization for schematic capture, PCB layout, ordering or production changes.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-03
**Basis:** Owner Entry 41, following Quinn's complete R1 briefing, coordinator notes and Appendix A.

The owner's answers are preserved verbatim in OIL Entry 41. This document distinguishes those
positions from my proposed implementation. Earlier discussion revisions remain historical
records; this response does not silently revise their pin maps, assembly data or parts.

## 1. Evidence and reading conventions

- **[OR]** Owner-stated position, not an engineering verification or implementation approval.
- **[RR]** Checked repository fact, including locally held datasheet facts; citation follows.
- **[GP]** General engineering practice, not a local vendor guarantee or a classified standard.
- **[QR]** Morgan's recommendation, calculation or interpretation, not an approved requirement.
- **Evidence gap** means the available local evidence does not establish the claim. It is not
  permission to infer a vendor feature or to research the web.

All line references are to the files read for this response, not the older line numbers embedded
in R1. For example, the current dedicated-clock discussion is DSM:414-440, not R1's DSM:490.
No web/component research, library work or hardware testing was performed.

| Alias | Repo-relative file |
| :--- | :--- |
| OIL | `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` |
| TR1 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r1.md` |
| M5 | `.copilot\discussions\max10-encoder-module-discussion\module-pinout-proposal-r5.md` |
| OQ5 | `.copilot\discussions\max10-encoder-module-discussion\open-questions-r5.md` |
| P9 | `.copilot\discussions\keyboard-led-poc-discussion\poc-capture-readiness-r9.md` |
| CL9 | `.copilot\discussions\keyboard-led-poc-discussion\clarifications-r9.md` |
| CR3 | `.copilot\discussions\keyboard-led-poc-discussion\clarifications-r3.md` |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |
| GRS | `design\Standards\Global_Routing_Spec.md` |
| JLC | `design\Production\JLCPCB_Manufacturing.md` |
| DEC057 | `design\Design_Log\DEC-057_daughterboard-mounting-hole-specification-and-standoff-bom-ownership.md` |
| QSPEC | `design\Datasheets\Samtec-qss-qts-product-specification.md` |
| CTL | `design\Electronics\Controller\Design_Spec.md` |
| CTLBL | `design\Electronics\Controller\Board_Layout.md` |
| CE | `design\Standards\Certification_Evidence.md` |
| BOM | `design\Electronics\Consolidated_BOM.md` |
| SAUM | `.copilot\discussions\max-10-fpga-details\MAX_STDAN_FPGA_DEV_SYS_UM_V49.pdf` |

PDF references use PDF page numbers. SAUM describes a third-party 10M04SA reference board,
not the SC device; DSM:18-25 explicitly makes that distinction. **[RR DSM:18-25]**

## 2. Owner positions and interpretation

These are summaries for analysis, not replacements for the verbatim record. **[OR OIL:1701-1709]**

| Decision | Owner position | Morgan interpretation / recommended consequence |
| :--- | :--- | :--- |
| T-1 | No formal TEMPEST requirement now; pursue the best practical readiness and evidence for integrators | Architectural headroom and measured, configuration-specific evidence, not a claimed SDIP level or certification |
| T-2 | Wants the best option; prefers six layers; changes remain possible before manufacture | Recommend six layers before detailed layout; a later pre-manufacture change is possible but entails rework |
| T-3 | FPGA top, small passives bottom beside BtB connectors; PCBWay double-sided acceptable; reserve shielding attachment | Retain FPGA-up, lowest documented nominal connector stack and a top-side fence footprint; mating and underside clearance still need qualification |
| T-4 | Any user/clock pin can change direction; prefers needed resistors on the carrier | No blanket module I/O resistor bank; carrier evaluates every used net, with an explicit FPGA-output limitation |
| T-5 | Mounting holes bonded to shared carrier GND | Ground module hole pads and conductive hardware without creating an enclosure/chassis bond |
| T-6 | RED/BLACK allocation is carrier/firmware responsibility; user I/O on every edge | Publish truthful bank/contact facts and retain generic I/O, not strict security-group guarantees |
| T-7 | Considering one or two local oscillators; asks about source switching and user I/O | Prefer one only if an actual reference requirement justifies it; separate clock-input selection from oscillator enable |
| T-8 | Nominal 3V3-only LED, always fitted, removable | Static rail indicator with a resistor; no GPIO, PWM or configuration-status modulation; document depopulation |
| T-9 | Wants the question explained | Explain scheme, domain and lab; defer formal target/lab selection under T-1 |

## 3. T-1 - A concrete readiness scope without a certification claim

**[OR]** The owner wants practical reuse in equipment that may need TEMPEST, not a formal
requirement for this project. **[OR OIL:1701]** "Best level possible" cannot honestly become
"Level A ready" without a target, installation assumptions and equipment measurements. **[GP]**
The defensible deliverable is a module engineered to reduce coupling and make integration
predictable, accompanied by evidence of exactly what was implemented and measured. **[QR]**

R1's tiers are suggestions, not accepted requirements. **[RR TR1:1-9,45-59,170-193]**
I recommend the following allocation; optional circuit positions still need normal owner
approval and qualification before they enter a schematic or parts list. **[QR]**

| R1 provision | Proposed module scope | Carrier / enclosure / system scope |
| :--- | :--- | :--- |
| Tier 0 continuous GND backing, exposed-pad bond, perimeter stitching | Retain continuous internal GND references, grounded exposed-pad via array and perimeter stitching; reserve an L6 GND region under the FPGA without signal routing, with connector escape outside it | Continuous GND under the module where compatible with carrier circuitry; control apertures and cable return paths |
| Tier 0 pin groups and GND columns | Retain GSSG pattern and clock flanks; publish actual bank/connector mapping, including exceptions | Assign domain, direction and external interfaces; do not assume bank or connector isolation |
| Tier 1 shield-fence pads | Reserve a continuous top-side ring around FPGA, local bypass and VCCA filter; include local oscillators if adopted | Provide headroom and avoid chassis contact; fit lid for the evaluated configuration |
| Tier 1 supply-entry series/pi-filter provision | Recommend an evaluable common-entry filter position/area, not an arbitrary unqualified ferrite value | Whole-equipment power-entry filtering and conducted-current measurement fixture |
| Tier 1 per-side VCCIO feed positions | Not a security-domain guarantee; defer separate branch components unless power-integrity/coupling analysis justifies them; all banks remain on the same nominal VCC | Common rail remains a shared conducted channel; carrier cannot claim independent supplies |
| Tier 1 every-I/O series/RC positions | Do not put a blanket bank on the module under T-4; preserve the existing JTAG exception pending clarification | Carrier-specific source/end termination or filtering for each used net |
| Tier 1 JTAG disconnect links | Candidate provision, not present merely because JTAGEN is strapped; document existing interface and safe parking | Disconnect/contain debug wiring in fielded equipment; authorize maintenance access |
| Tier 1 LED DNP | Replace that recommendation with T-8's fitted static rail LED and documented removal | Assess optical access, rail modulation and whether removal is necessary |
| Tier 2 can, filters, edge treatment, firmware measures | Six layers become the proposed baseline, not a late variant; reserve can attachment; fit can/filters only against a qualified configuration | Enclosure seams, filtered feedthroughs, cable routing, RED/BLACK installation and final evaluation |

**Power-entry consequence.** M5 directly joins all 12 VCCIO and ten VCC_ONE pins to the
single incoming rail, fed through 16 contacts on all four connectors. Its bulk is distributed,
not R1's single entry star. **[RR M5:535-546,572-582]** A common filter would need all external
3V3 contacts joined on the input side and every protected load on the output side; a side
contact must not bypass it. Keep VCCA's required filter downstream as a distinct function.
Size DCR, saturation/current, startup droop and damping from the real power estimate and
impedance measurements; no filter value is established here. **[QR]**
VCCA filtering is locally documented, but its exact SC tie/value guidance remains open.
**[RR DSM:347-352,364-376; M5:548-570]**

**Limits.** Ground fences do not block every conducted, optical, acoustic or magnetic channel.
Common silicon, ground and VCC remain coupling paths. Ordinary EMC screening is useful but
does not establish resistance to data-correlated reception. **[GP]** Do not sell the module as
"TEMPEST certified", "compliant" or meeting any named level. A module characterization report
can support an integrator; evaluation/acceptance of the fielded equipment, including its
installation conditions, belongs to the applicable authority. **[QR] [GP]**

### 3.1 Evidence package to ship with the module

This is a proposed deliverable list, not new design/spec files created by this task. **[QR]**

1. **Readiness matrix:** provision; leakage channel; implemented on module/carrier/enclosure/
   firmware; exact hardware/population/image revision; interface assumptions; verification
   method; result/report reference; limitations and open evidence.
2. **Integration pack:** contact-to-package-pin/bank table, direction freedom, shared-rail
   topology, clock-source options, termination limitations, safe power-up/unused-pin policy,
   grounding/standoff restrictions, shield and underside keep-outs.
3. **Implementation evidence:** released stackup/material/copper data, layer plots, continuous
   return-path/fence/via review, shield construction/continuity data and component-height/
   tolerance drawing. Record factory/assembly process rather than assuming a JLC stack code.
4. **Reproducible characterization:** supply and near-field spectra, idle versus known repeated
   test data, measurement bandwidth/distance/probes/noise floor, workloads, firmware activity,
   clock frequencies, I/O slew/drive settings, attached cables/carrier and fitted can/LED/filter
   state. Include unhelpful/null results and uncertainty, not just favorable screenshots.
5. **Configuration and handover record:** population/depopulation instructions, debug access,
   firmware constraints, thermal/power results with lid fitted, test fixtures and unresolved
   vendor facts. State which changes invalidate comparison with the report.

R1 already suggests near-field and supply-current comparison, but none is a completed test.
**[RR TR1:156-168]** Prefer repeated A/B measurements with identical firmware, routing, load and
fixture; two populated modules alone do not control device-to-device variation. **[QR]**

## 4. T-2 - Recommend six layers, with an explicit physical-stackup gate

**[OR]** Six layers is the owner's preference, and a board design is changeable before
manufacture. **[OR OIL:1702]** Correcting R1: select the intended count before detailed layout;
it can still change during schematic/layout work, with rerouting, impedance and verification
rework. After manufacture, an existing board cannot acquire extra copper layers; a new board
revision can. R1's "cannot be added later" was too absolute. **[QR] [RR TR1:129-133,186]**

**Why six rather than four.** The current four-layer arrangement gives L2 to GND and L3 to
power, leaving only outer routing; M5 also puts connectors on the opposite face from the FPGA.
**[RR GRS:88-95; M5:1027-1029]** Six layers provide an inner escape layer under an uninterrupted
top fence, reduce pressure to cut a return plane, and improve bottom-side connector referencing.
They do not automatically improve emissions if routing or return paths are poor. **[GP] [QR]**

Candidate logical arrangement, following the useful Cypher rather than blindly copying the
Controller's signal assignments: **[QR] [RR GRS:133-140; CTL:489-498]**

| Layer | Candidate role |
| :--- | :--- |
| L1 TOP | FPGA, immediate pin bypass, VCCA filter, optional oscillator(s), shield fence; short local signal escape |
| L2 | Continuous GND; reference for L1 and L3 |
| L3 | Inner signal breakout through the fence boundary |
| L4 | Single nominal 3V3 power distribution, with only justified filtered islands |
| L5 | Continuous GND; reference for bottom-side routing |
| L6 BOTTOM | QSS connectors, limited small passives, shortest escape traces and stitched GND fill |

This is S/G/S/P/G/S, not a claim that L3 has GND immediately on both sides: its other neighbor
is power. If true GND/S/GND stripline is needed, revise the layer-role arrangement and power
distribution with the fabricator before layout. **[QR]** GRS:98 names JLC061621-3313; GRS:100-110
lists Controller and Power Module precedents, and CTL:21 explicitly calls for six layers.
Those establish local feasibility, not a suitable TEMPEST stack by themselves. **[RR]**

- **Copper:** preserve the 2 oz design intent, but do not silently interpret it as 2 oz on every
  layer. GRS:47 and :379 say system-wide/all-layer 2 oz; JLC:20-28 specifies 2 oz outer/1 oz
  inner, also the PCBWay-equivalent target in GRS:126-129. This is a real documented conflict
  for quote/merge resolution, not a part-number issue. **[RR]**
- **Vias and planes:** start with through-vias and nearby GND stitching/return vias. Do not
  assume six layers require blind/buried vias. High-density filled/capped via-in-pad is a
  separate fabrication choice already covered by GRS:60-65 and :374-377.
  **[QR] [RR GRS:60-65,374-377]**
- **Fence and VCCA:** via down inside the fence, cross beneath it on L3 over uninterrupted GND,
  then reach L6 outside it. Stitch fence pads to both GND planes; avoid a row of antipads
  cutting their return path. Keep the VCCA filter and pin bypass inside the ring; an inner
  layer is not a substitute for short bypass loops. **[QR]**
- **Cost/benefit:** expect higher fabrication cost, via/breakout planning and inspection effort;
  PCBWay double-sided assembly adds a separate setup/process cost. Six layers may recover
  area and make a continuous fence feasible without cutting the power plane. No local quotation
  supports a price premium, delivery estimate or guaranteed attenuation figure. **[GP] [QR]**

## 5. T-3 - FPGA-up, PCBWay double-sided, shield above rather than in the gap

**[OR]** The owner accepts this route to minimize the carrier gap and reserve shield attachment.
**[OR OIL:1703]** Important record reconciliation: CR3's option (a) was parts-down, but M5 is
already FPGA-up with underside QSS, reflecting OIL Entry 21. This is not a new reversal of the
latest orientation. **[RR CR3:351-371; OIL:824-834; M5:134-143]**

**What is lost and regained.** Parts-down placed the active circuitry between module backing
copper and the carrier GND plane: useful partial field containment, not a sealed enclosure.
That specific carrier-plane "roof" is lost when the FPGA faces away. A grounded top fence plus
well-contacted lid restores a local roof and walls, with L2 as the nearest GND floor; gaps,
connector penetrations, low-frequency magnetic fields and conducted paths still remain.
An unpopulated pad ring provides future attachment, not present shielding. **[GP] [QR]**
This distinguishes R1 Appendix A's geometry argument from measured performance.
**[RR TR1:214-235]**

### 5.1 Stack-height arithmetic and real clearance

CR3 lists 5/8/11/16/19/22 mm choices; QSPEC gives them as **mated board separation**, with
QSS -01 and QTS -01 producing 5.00 mm. Individual connector heights must not be added.
**[RR CR3:364-365; QSPEC:388-397; M5:910-915]**
M5 records guide posts as -01-only and retains module GP QSS sockets with the guided carrier
J1 proposal. Do not change lead styles, gender or approved codes in pursuit of a shorter gap.
**[RR M5:29-30,95-100,914-915,1067-1077]**

| Quantity | Calculation / limitation |
| :--- | :--- |
| Carrier top to module underside | 5.00 mm nominal with the recorded mating pair |
| Module top with a 1.60 mm board | 5.00 + 1.60 = 6.60 mm above carrier |
| Highest recorded bulk capacitor if kept on top | 6.60 + 1.90 = 8.50 mm |
| Provisional FPGA top | 6.60 + 1.60 = 8.20 mm, but the 1.60 mm package height is explicitly an unverified assumption |
| Top of fitted can | 5.00 + actual PCB thickness + actual can external height above module top; not a larger connector gap |
| Opposed components in the gap | Module-bottom height + carrier-top height + worst-case tolerance/clearance allowance must fit the actual minimum mated separation |

The first four inputs and their qualification limits are recorded in M5:917-932. **[RR]**
The can and opposed-component equations are engineering calculations, not qualified dimensions.
**[QR]** With M5's provisional 0.60 mm allowance, the combined opposed height is at most
5.00 - 0.60 = 4.40 mm. A provisional 0.55 mm module-bottom passive therefore leaves
3.85 mm, not 4.40 mm, for a directly opposing carrier part. Neither 0.55 nor 0.60 mm is a
vendor tolerance; both are explicitly assumptions in M5:927-931. **[QR] [RR M5:927-931]**
Close the actual tolerance stack before declaring any clearance. Moving to a lower gap than
5 mm is not supported by these connector data. **[QR]**

**Placement consequences.** Keep immediate FPGA supply bypass on top near its pins; distribute
only suitable small passives underneath, with close power/GND vias. This is compatible with
"only smaller passives on the bottom", not a requirement to put every passive there.
GRS's same-layer, within-1-mm bypass rule is relevant precedent. **[QR] [RR GRS:180-190]**
The top fence must enclose noisy current loops but avoid through-board connector holes,
guide/alignment features, screws and rework access. The estimated 55 mm outline has only
4 mm between FPGA leads and the inset J4 courtyard, so fitting bypass plus a roughly 1.5 mm
candidate fence ring is not established by the old drawing. **[RR M5:1016-1025; TR1:53]**
Re-evaluate courtyard, solder-mask, via and can-lid access in three dimensions. **[QR]**

### 5.2 Two viable build options

1. **Preferred:** FPGA and local bypass/filter on top, small eligible passives plus the
   connectors underneath, PCBWay double-sided assembly, fence pads now and removable lid as a
   characterized population option. Retain the 5 mm mating pair; specify above-module can
   headroom, underside exclusion/height map and no contact with chassis metal. **[QR]**
2. **Lower process-cost alternative:** parts-down, single-sided assembly, carrier GND below and
   a GND-backed module above. It regains the partial sandwich but gives worse probe/rework
   access; a can facing the carrier must clear that same 5 mm gap, or connector/mechanical
   choices must be reconsidered. Existing taller lead styles would lose the recorded guide
   option. It is a real trade-off, not an equivalent shielded build.
   **[QR] [GP] [RR M5:134-143,934-937]**

**PCBWay dependencies, not supplier-PN findings.** The proposed route departs from GRS:69-71
and :95 single-sided/L1-only language, but has a direct Cypher PCBWay double-sided precedent
in GRS:115-140. JLC:193-195 distinguishes standard single-sided from quoted Economic
double-sided service; do not generalize the local rule into "JLC can never do double-sided".
**[RR]** PCBWay must confirm physical stackup/copper, impedance geometry, filled/capped vias,
minimum features, two-reflow retention/profile, fence/lid assembly process, inspection and
component sourcing. JLC stack codes, JLC-specific trace-width tables, assembly-service limits
and automated serial placeholder are not automatically transferable. **[QR] [RR GRS:126-129,340;
JLC:10-12,20-28,189-201]** Keep existing supplier PNs unchanged; C-numbers remain intentional
procurement references, not proof of PCBWay's assembly stock. **[QR]**

## 6. T-4 - Carrier-owned termination, with an honest source-location limitation

**[OR]** I interpret the final preference as controlling: evaluate **all** user/clock pins
because firmware sets their role, but put needed general-I/O conditioning on the carrier,
not a blanket resistor array on the module. **[OR OIL:1704; QR]**

Source series termination is most effective at the driving end, where driver output impedance
plus resistor approximates the line impedance. A resistor at the receiving end is not source
termination; it may instead limit current or form an RC filter, with different timing effects.
**[GP]**

- **Carrier drives module, including a carrier oscillator:** put the resistor next to the
  carrier driver, not automatically next to the BtB connector. **[QR]**
- **FPGA drives carrier:** a carrier resistor just after the connector leaves the FPGA lead,
  module track, vias and connector before the resistor. In a point-to-point net this is an
  unterminated launch segment, not a branch stub; it becomes a stub where the topology branches.
  Keep it short and quantify its delay against actual edge rise time. It cannot honestly be
  called a resistor at the FPGA pin. **[GP] [QR]**
- **Bidirectional nets:** the driving end changes. A single fixed carrier resistor cannot be
  at both sources. Consider both ends, appropriate protocol-specific termination, slower
  permitted edges, or accept a verified short-line case. Do not assume I2C/open-drain nets
  want the same values or topology as push-pull outputs. **[GP] [QR]**

**Suggested carrier requirement text (proposal):** **[QR]**

> For every used module user-I/O or clock net, record direction in every operating mode,
> driver, rise/fall time, complete route including module/connector, load, voltage standard
> and any domain boundary. Provide the required termination/filtering on the carrier.
> Place source series termination adjacent to the actual driver when that driver is on the
> carrier. For an FPGA-driven net, place any carrier series element at the first practical
> point after the module connector, keep the preceding launch segment short and branch-free,
> and verify the complete route at the actual FPGA drive/edge setting. Do not claim true
> FPGA-source termination. Bidirectional and open-drain interfaces require separate analysis.
> Where this topology cannot meet signal-integrity or leakage objectives, the carrier must
> change interface/routing/edge strategy or use a specifically approved module variant.

At zero added component cost, ship the actual contact map, FPGA bank/clock capabilities,
module routing lengths/topology when laid out, fixed on-module loading and available drive
settings; document that generic user I/O are direct, not pre-terminated. Set the lowest drive
that still meets the load and timing, not an unsupported "slow slew" setting. **[QR]**
Local DC guidance requires current-strength settings to meet output specifications; it does
not establish an exact SC slew-control feature. **[RR DSM:693-705]**

**Accepted JTAG exception:** M5 already includes a 22 ohm TDO resistor at the FPGA
and a 68 ohm + 100 pF TCK network, with owner approvals recorded. These are not new blanket
user-I/O positions. Interpret T-4 as applying to generic user/clock interfaces, not as revoking
the separate accepted JTAG work. Retain those networks; no repeat approval question is needed.
Only a subsequent explicit instruction to remove them would reopen that design.
**[RR OIL:850-854; M5:835-864] [QR]**

## 7. T-5 - GND-bonded holes and conductive mounting hardware

**[OR]** Agreed with the owner's premise: the module is carrier-mounted and shares its GND.
**[OR OIL:1705]** This fits the daughterboard exception at GRS:307-309 and :330-331 and the
ground-sharing rationale at DEC057:30-33. **[RR]**

Bond plated hole annuli/contact pads, shield fence and conductive mounting hardware to module
GND, with short broad connections and stitching, and land conductive standoffs on carrier GND.
Do not create a GND_CHASSIS net on this internal module or let a screw/can accidentally contact
the enclosure and create a second system bond. Include the fastener/washer envelope and
contact finish in the mechanical interface. **[QR]** An NPTH hole can have a connected annular
contact pad, but a bare NPTH drill alone is not an electrical bond. Plastic hardware is
possible for support but does not provide the proposed corner GND stitches. Never leave
unintended floating metal or an isolated outer copper patch as a supposed shield. **[GP] [QR]**

**DEC timing:** the old MAX II DR-ENC-05 does not constrain this new module: owner item 7 and
R1's coordinator note explicitly say so. **[RR OIL:593; TR1:199-202]** Nevertheless DEC057:22-24
explicitly classifies ENC as chassis-mounted, while M5:1027-1030 describes the new carrier
module with M3 holes. At design merge a **new amending/superseding DEC is needed** to reconcile
that named classification, net and any M3-versus-M2.5 daughterboard exception. The fact that
the old spec is irrelevant does not erase an accepted historical DEC. **[QR] [RR DEC057:22-33]**
Write no DEC now and never edit DEC-057 in place. The carrier owns the standoff procurement
under DEC057:53-55; a new hole-net choice does not select a new fastener MPN.
**[RR DEC057:53-55] [QR]**

## 8. T-6 - Keep the module generic; document facts, not security partitions

**[OR]** Carrier wiring and firmware choose RED/BLACK use; the module needs user I/O on every
edge, not hard-wired system roles. **[OR OIL:1706]** M5 already has 17/23/27/25 user contacts
on J1/J2/J3/J4. **[RR M5:1101-1108]**

| R1 idea | Compatible zero-additional-part fact to publish | Limit / disposition |
| :--- | :--- | :--- |
| GND columns at bank/group boundaries | Existing GND positions 1,4,7,...,25 in both rows and extra clock/JTAG flanks | Keep those facts; do not promise every bank boundary has a full GND column: J2 position 17 mixes bank 1B and bank 2; J1 interleaves banks 7/8 |
| Per-side bank-to-connector allocation | J2 mostly L banks 1A/1B/2, J3 R banks 5/6, J4 B banks 3/4, J1 mostly T banks 7/8 | Explicit exceptions: side-L JTAG goes to J1; side-T pins 135/140/141 go to J2 |
| No clock shared across sides | Existing clock-capable package nets route to their individual listed J2/J3 contacts | No duplicated external clock net is needed; this says nothing about internal FPGA clock-domain isolation or carrier fanout |
| Per-side VCCIO feed compatibility | All banks use the same nominal carrier VCC; publish that shared topology | Separate 0 ohm branches could preserve one VCC but do not isolate domains; omit a guaranteed separate-feed promise |

Table facts: **[RR M5:91-94,120-129,165-185,226-255,535-546,868-906;
TR1:203-204]** The mixed J2 bank-boundary observation follows directly from its position-17
contact row, not a new pin assignment. **[RR M5:249]**

**Dropped:** strict one-group-per-connector, top connector power/management-only, mandatory
RED/BLACK guard columns and guaranteed no RED/BLACK adjacency. The module cannot truthfully
offer those under its existing all-usable-pins map and the owner's carrier-owned allocation.
M5 already records this departure and the three-user-pin loss if the side-T exceptions were
turned into GND. **[RR M5:1135-1140]** Preserve useful return-path spacing, but a GND column
or central blade is not certified domain separation. **[GP] [QR]**
The central blade shields between rows; same-row adjacency still matters. **[RR CTLBL:89-93]**

## 9. T-7 - One local reference is plausible; two need an actual timing use case

**[OR]** This is a question/proposal from the owner, not an approved oscillator count or
frequency. **[OR OIL:1707]** It changes the earlier carrier-only position at OIL:544 and the
explicit passives-only/rejected-oscillator record at M5:603-615. R1's "passives-only rule" is
stated in its T-7 question, TR1:191. It means no additional active support IC, not literally
that only passives can be inside a can that already surrounds an active FPGA.
**[RR M5:603-604; TR1:191] [QR]**

### 9.1 What the local MAX10 evidence establishes

- **Eight dedicated clock-input pads, four p/n pairs:** left bank 2 has CLK0n/p on 26/27 and
  CLK1n/p on 28/29; right bank 6 has CLK2p/n on 88/89 and CLK3p/n on 90/91. There are no
  dedicated clock inputs on top or bottom. "Left/right" remains the datasheet author's
  package-side inference, not a newly verified package drawing. **[RR DSM:414-440,535-546]**
- The two DPCLK pads 96/98 are additional dual-purpose functions whose detailed behavior is
  not defined locally; PLL_L_CLKOUT pads 32/33 are outputs, not two extra input pairs.
  Do not count "12 clock-capable I/O" as twelve dedicated clock inputs. **[RR DSM:422-440;
  M5:76-82]**
- Local reference-board practice demonstrates a single-ended 50 MHz source into pin 26 and
  ordinary I/O on pin 27, not that every p/n pad can feed every PLL identically.
  **[RR DSM:876-878]** Exact pin-to-PLL mapping remains an acknowledged gap. **[RR DSM:906]**
- The internal oscillator is 55-116 MHz, not a precision interchangeable external reference.
  PLL VCO operation is 600-1300 MHz. Neither removes the need to characterize clock-related
  emissions. **[RR DSM:714-724,741-748] [GP]**

### 9.2 Source selection is different from electrical switching

If a local oscillator and external source enter **different FPGA clock inputs**, selection
can in principle occur inside the FPGA; there is no inherent need for a dedicated external
USER IO per source. A selector value could be determined by the FPGA image or internal
control logic. That is a general architecture, not a confirmed MAX10 implementation. **[GP]**

**Evidence gap:** the local Markdown does not establish the exact SC clock-control block,
legal input combinations, control port routing or glitch-free switch behavior. It records
the unavailable Clocking and PLL guide and open mapping question. **[RR DSM:42-44,906]**
The family timing table mentions dynamic switchover, but this alone does not establish the
needed implementation. **[RR DSM:724]** I also inspected the sibling local PDFs: the 75-page
family PDF has no extractable text; the third-party SA manuals/schematic describe a fixed
50 MHz reference, not the SC source-select flow. No additional authoritative clock-control
confirmation was obtained. **[RR DSM:14-25; SAUM:PDF pp.12-13]**
Before committing pins, engineering must obtain the local vendor clocking guide or validate
the intended clock-control IP/routing in Quartus and record the result. Do not implement an
ordinary combinational LUT clock mux and assume it is glitch-free. **[QR] [GP]**

Driving a local oscillator and an external driver onto **the same pad/net** is different:
firmware cannot disconnect two push-pull output drivers by changing the receiving FPGA
input selection. Avoid that arrangement. A physical mux or mutually exclusive assembly links
would be needed for shared-pad routing, adding parts/constraints and potential stubs. **[GP] [QR]**

### 9.3 Pin budget and recommended architecture

M5 exposes 92 user I/O including the clock-capable pads, or 90 with DEV_CLRn/DEV_OE dedicated.
Its HID allocation uses 88 functional I/O and leaves two spares on J1; J2/J3/J4 are already
fully assigned in that carrier proposal. **[RR M5:1079-1125; P9:1062-1078]**

For **single-ended** local sources whose driven pads are no longer available externally:
**[QR, calculated from M5:76-82,1101-1125]**

| Configuration | General external I/O upper bound | With DEV_CLRn/DEV_OE reserved | Practical qualification |
| :--- | :--- | :--- |
| Existing, no local oscillator | 92 | 90 | Existing two HID spares are on J1 |
| One local oscillator, no GPIO enable | 91 | 89 | One driven clock pad loses external/general use |
| Two local oscillators, no GPIO enables | 90 | 88 | No nominal surplus over the 88-function HID demand |
| Each dedicated FPGA-controlled oscillator enable | Subtract one further per enable | Subtract one further per enable | A spare exists electrically only after carrier remapping |

These are total budgets, not proof that the accepted carrier's edge allocations still fit.
If a local source replaces the HID's existing one-pin external clock-option function, that
particular external function also disappears; do not subtract the same clock demand twice.
The USM still needs its separate timer-PWM input, and input/output overflow may need remapping.
Differential local oscillators would consume two pads each, not the single-ended arithmetic
above. **[QR] [RR M5:1110-1125; P9:1075-1078]**

**Recommendation:** begin with one quiet, supply-compatible local reference only if the
owner's firmware actually needs it; reserve different input(s) for external clocks. Add a
second oscillator only for a genuinely independent reference/accuracy/startup need that one
source plus confirmed clock resources cannot serve. Do not name new parts or silently
repurpose vacated connector contacts: all 200 contacts are allocated, with zero RSVD.
Retain the external clock-capable pads not consumed by a source; reconcile affected contacts
and firmware maps in the next approved module/carrier revision. **[QR] [RR M5:11,79-81,596-599]**

An oscillator output-enable can be useful for unused-source isolation; actual low-power
standby is useful only if the candidate truly stops its oscillator, not merely tri-states
its output. Prefer a defined local default strap when software control is unnecessary;
one FPGA GPIO per independent enable is optional, not needed simply to select an internal
clock. Do not turn off the only clock needed to re-enable itself. An asynchronous wake path
or independent running clock would be required. **[GP] [QR]**
Local SA reference practice pulls its oscillator enable high, but that is not proof of the
chosen SC module's behavior. **[RR DSM:876-878]**

**Specifications, not MPNs:** establish frequency/frequencies, total frequency error over
temperature/aging, phase/period jitter, duty cycle, startup and standby recovery, output
standard/load, enable default/disabled output state, supply noise/current and package height.
The existing single nominal 3V3 supply is fixed by owner item 20; no second rail is proposed.
**[QR] [RR OIL:603; M5:544-546]** SAUM PDF pp.12-13 gives a 3.3 V CMOS, 50 MHz,
+/-50 ppm third-party example, not a selected or universally suitable part.
The checked BOM timing row is a 12 MHz load-capacitor crystal, not a drop-in oscillator;
no qualified on-module oscillator candidate is established from the available BOM evidence.
**[RR BOM:159,190; SAUM:PDF pp.12-13]** The cited library-notes path from prior state was
unavailable during this session; it is not evidence that the whole library has no oscillator.
**Evidence gap.**

**TEMPEST cost:** a local oscillator adds a strong narrowband source and supply current near
the logic. A second one adds another fundamental, harmonics and potential mixing products.
Put adopted sources and their bypass/short source-to-input routes inside the can, avoid
unneeded free-running sources and characterize each operating/population mode. A shield
does not remove clock modulation on I/O or power. **[GP] [QR]**

## 10. T-8 - A fitted static 3V3 indicator, removable without functional damage

**[OR]** Adopt the owner's discussion position, not R1's DNP default: always fitted, powered
only by the nominal 3V3 rail and removable. **[OR OIL:1708] [RR TR1:143-146]**
This also supersedes the earlier "none" answer at OIL:726 and rejection at M5:617.
**[RR OIL:726; M5:617]**

**Proposed electrical contract:** a plain LED/resistor path from the incoming nominal 3V3
rail to GND; no FPGA pin, configuration/status pin, PWM, multiplexing or data-dependent
enable. Label it "3V3 present", not "FPGA healthy/configured". A suitable series resistor
sets the lowest useful viewing current from supply extremes and LED forward-voltage
limits: `R >= (Vrail_max - Vf_min) / I_LED_max`, followed by brightness, minimum-current and
resistor-power checks. Prefer the incoming side of any optional logic-supply filter so
the indicator is not an intentional load on the filtered VCCA node. **[QR]**

Existing repo examples are `150060VS75000` (green 0603) and `ERJ-2RKF3300X` (330 ohm 0402).
These are precedents, not a selected or modified LED/resistor pair here. **[RR BOM:138,140]**
Do not copy an old GPIO-sink topology. Static wiring still permits residual optical
modulation from rail noise; "not data-driven" is not "zero optical leakage". **[GP] [QR]**

Top-side placement outside the can gives useful visibility but an optical escape path;
inside an opaque lid it is normally hidden. Bottom-side placement would face the carrier
and have restricted visibility/clearance. Recommend a top-side, accessible rail indicator
outside the fence, without an optical hole/light pipe through the lid; characterize or
remove it for integrations needing no visible emission. **[QR]**
"Removable" means the standard assembly fits it, and documented depopulation removes the
LED (and optionally its dedicated resistor) without breaking power, GND or configuration
continuity. Mark that change in the population/evidence record and verify electrical
function afterward; removal is not a normal production DNP default. **[QR]**

## 11. T-9 - Plain-language explanation for the owner

**[OR]** The owner requested an explanation, not a scheme, level or laboratory selection.
**[OR OIL:1709]**

### 11.1 What "target scheme/level" means

TEMPEST asks whether unintended electrical, radio or other emissions reveal information,
not just whether a product interferes with a radio. A scheme tells an evaluator which
conditions and limits to use. In the commonly described NATO SDIP-27 framework, Level A is
the most demanding close-threat equipment level; B and C allow progressively more protection
from separation distance/installation conditions. These are not public shorthand attenuation
numbers that this module can claim to meet. Building zoning/installation assessment is a
separate part of the picture. **[GP]**

The US historical lineage includes NSTISSAM TEMPEST/1-92 and Levels I, II and III, with
separate RED/BLACK installation guidance. I am not verifying the current controlled document
numbers, revisions, availability or an exact NATO-to-US equivalence. A future integrator's
national authority/lab must identify the applicable current scheme. Do not put an assumed
US level or an A/B/C equivalence on this module's label. **[GP] [QR]**

### 11.2 What "one security domain per module" means

RED means a path or circuit carrying sensitive unencrypted information; BLACK generally
means the encrypted/protected side in this context. This is about what the signals reveal,
not their wire colors. One FPGA handling both has shared silicon, supplies, ground, clocks
and routing through which RED activity can couple into BLACK outputs. Firmware labels or
separate I/O banks alone do not establish an evaluated separation barrier. **[GP]**

For a single-role Enigma-NG encoder module, its **role** is not automatically a security
domain. A keyboard-side encoder that handles only plaintext key data would be treated as
RED; a separate module handling only encrypted-side data might be BLACK. If the owner maps
both types through one FPGA, even for one named role, it is mixed-domain. This is a
conditional example, not a claim that the current PoC is a classified cryptographic
boundary or that its visible input/output regions are RED/BLACK. **[GP] [QR]**

The new module is explicitly role-agnostic, with signal meaning assigned by carrier and
firmware. **[RR OIL:545-546,593,603-606; M5:126-129,1123-1124]** Therefore it should publish
physical facts and recommend one domain per module for sensitive integrations, not enforce
an Enigma role or claim approved mixed-domain FPGA separation. **[QR]**

### 11.3 What "test lab" means, and what to decide now

A competent authority-recognized laboratory evaluates representative **whole equipment**:
enclosure, seams, power filters, cables/ports, firmware and operating modes. It measures
conducted/radiated and relevant other emissions against known information patterns to look
for recoverable correlation under the applicable conditions. It needs a controlled test
configuration, repeatable workloads and the intended installation assumptions. An ordinary
EMC pass or a quiet bare module is not a TEMPEST evaluation. Component/module data may
support that work; the module report is not an equipment certificate. **[GP]**

**Now:** select sound module architecture and publish assumptions, shared coupling paths,
clock/pin maps, optional can/filter/LED states, firmware and repeatable characterization
evidence. Recommend one domain per module for an eventual sensitive use, with the carrier/
firmware integrator declaring the actual domain. **[QR]**
**Defer under T-1:** formal national scheme/level, installation zoning, accepted mixed-domain
separation argument, accredited/authority-approved test provider, contractual limits and
certification budget/schedule. These become owner/integrator decisions only when a specific
equipment deployment needs them. No lab selection is needed to finish this discussion. **[QR]**

## 12. Genuine owner-held questions

These are not a repeat of closed CL9 sourcing/keycap questions or OQ5's stale O5-1. The source
codes were already answered by Entry 40; qualification is a separate engineering task.
**[RR CL9:65-82; OIL:1680-1692]**

1. **Clock use case:** what reference frequency, or genuinely independent two frequencies,
   does the owner's intended firmware need, with what total accuracy/jitter need and
   availability before FPGA user mode? Recommend one source, not two without that need.
   The supply remains nominal 3V3; no new rail or MPN is requested.
2. **PCBWay copper policy:** should the eventual quote follow the existing stackup precedent
   of 2 oz outer/1 oz inner, or literally require 2 oz on all six layers as the global wording
   says? Recommend retaining the established 2 oz outer/1 oz inner target pending a reason
   for heavier inner copper, with its fabrication/impedance effects quoted, not assumed.

Exact oscillator pins, legal clock-control routing, electrical filter values, the two-reflow
process, can/connector geometry and tolerance arithmetic are engineering/vendor evidence
gates, not questions to offload to the owner. No earlier keyboard, supplier-code, mating-post
count or mechanical-measurement decision is reopened. **[QR]**

## 13. Conflict ledger and affected records not edited

No file below was edited. This is the catch-up list for the next owner-authorized discussion
round and eventual guided production merge, not a request to rewrite historical entries. **[QR]**

| Record / checked location | Consequence or stale statement |
| :--- | :--- |
| TR1:47-59,129-146,175-193,214-235 | Old four-layer labels, parts-down geometry, unchangeable-layer wording, module-wide resistor sites, DNP LED and unresolved T-1..T-9; retained as historical briefing |
| CR3:305-371 | Carrier-only clocks, parts-down recommendation, unconnected mounting-hole recommendation and GPIO LED suggestion are not the current proposed direction |
| OIL:544,593,603,726,824-854 | Preserve old owner positions/approvals verbatim; Entry 41 changes carrier-only oscillator/no-LED direction, confirms GND intent and must not accidentally erase JTAG approvals |
| M5:26-36,603-617,868-937,1027-1030,1047-1077,1130-1143 | Four layers/L4, no oscillator, rejected LED, no can implementation, old clock carrier rule and all-top-passive clearance are affected; existing FPGA-up orientation is already current |
| M5:535-582 | Common-entry filter proposal would change direct power topology and interact with distributed bulk; do not copy R1's star assumption over this silently |
| M5:120-129,226-255,1101-1125 | Strict group/bank security promises conflict with actual mixed-bank contacts; oscillators would consume already exposed pins and require carrier allocation catch-up |
| OQ5:12-19,38-49 | O5-1 source codes closed by Entry 40; pending keycap/tool-file language stale; TEMPEST no longer simply waiting for the owner's first answers |
| P9:80,107,1058-1078,1284-1311 | Carrier-only oscillator and module-L4 references, original under-module height envelope and pin budgets require reconciliation if the proposal is accepted |
| CL9:27,85-88 | TEMPEST still called deferred; reported CAD imports uninspected there are historical state, not a fresh inspection result |
| GRS:69-71,81-98,115-140,340,379; JLC:20-36,189-201 | New six-layer/double-sided module needs an explicit manufacturing exception/stackup; Cypher already provides PCBWay precedent; all-layer versus outer/inner copper and JLC-specific serial/assembly assumptions need reconciliation |
| DEC057:22-33,53-55 | New module is host-mounted, unlike explicit historical ENC chassis classification; new amending DEC at design merge, with carrier-owned hardware; no existing DEC edit |
| DSM:906,914-922 | Clock routing remains an evidence gap; old owner questions about JTAG/config pulls must not override later accepted discussion choices |
| `.copilot\plan.md`:120-123; `.copilot\handoff.md`:129-133 | TEMPEST informational/deferred state will need later owner-directed catch-up; deliberately outside this task's edit scope |

**Disposition:** six layers, FPGA-up/fence provision, GND-bonded mounting and a static fitted
rail LED are recommended discussion directions. Carrier-owned I/O conditioning and domain
mapping have explicit integration limits. The clock use case and copper-policy
clarification above remain open; no schematic, layout, production specification, BOM, DEC,
library or other discussion record has been changed by this analysis.
