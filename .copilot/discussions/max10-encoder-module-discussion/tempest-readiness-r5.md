# TEMPEST-readiness R5 - One clock and carrier-controlled indication

**Status:** Proposal/discussion only; no capture, layout, ordering or compliance approval.
No design, BOM, DEC, GRS, standards, library or KiCAD changes are authorized.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-04
**Basis:** Owner Entries 44-50; delta to R4. Entries 47-50 govern clock, shell and proposal wording.

**Terminology [OR OIL:1804; RR DSM:95,293]:** **User IO** means the MAX10's **101 signal pads: 100 IO plus one Input_only**,
including JTAG/configuration functions, not 101 freely usable application signals. **Exposed pins** means the **200 numbered
module connector pins**, J1-J4. Blade tabs are additional GND terminations, outside that total (M5:88-94).
**[OR OIL:1837,1850,1863]** These are in-progress proposals until owner-declared production readiness at v1.0 or later on the
repository or respective spec. Allocation changes are not issues, risks or gaps; carriers follow the published pinout.

## 1. User IO versus exposed pins - reconciling 101, 92, 90 and 89

**[RR M5:76-82,360-363]** M5 proposes **96 User IO at exposed pins: 92 non-JTAG + four JTAG**.
Five stay local: JTAGEN, CONFIG_SEL, nCONFIG, nSTATUS and CONF_DONE. The 92 includes twelve
clock-capable User IO and DEV_CLRn/DEV_OE; it was never the MAX10's full User IO count.

**[RR M5:819-824; R4:244-266]** M5's 90 meant 92 minus DEV_CLRn/reset and DEV_OE when enabled as controls.
R4 then allocated User IO to oscillators/LED: two sources left 90, LED status left 89, before those two DEV reservations;
after them, 88 and 87. These were **User IO available for other application functions**, not fewer pads or exposed pins.
DSM's different 89 scenario also reserves CRC_ERROR (DSM:498-514); R5 does not reserve CRC_ERROR.

### 1.1 DEV_OE local; DEV_CLRn remains the carrier reset

**[OR OIL:1770; RR DSM:400-411; M5:773,819-824]** DEV_OE pad 122 is local; DEV_CLRn pad 121 stays external.
M5 labels active levels/device-wide behavior as general knowledge, not locally verified vendor guidance.
Use that stated polarity pending exact Quartus/vendor verification; it is not a new vendor guarantee.

| DEV_OE option [QR] | Consequence / trade-off |
| :--- | :--- |
| Disable the Quartus function | User IO pad 122 can serve the application if the tool confirms release; no global OE. Exposing it would require an alternative map rather than the chosen local-control arrangement |
| Enable function; tie inactive high locally; recommended | Use a **10 kohm pull-up to 3V3_ENIG**; pad 122 stays local. A hard tie can short a low-driving User IO to the rail if an image instead configures ordinary output mode; the resistor limits that current to about 0.35 mA |
| Local pull-up, also expose pad 122 | Allows a carrier override but requires an alternative map; an asserted low disables every output |

**[RR M5:820] [QR]** M5 proposes a 10 kohm DEV_OE pull-down: low means all outputs Hi-Z when the function is enabled.
R5 proposes the **local pull-up**, high for normal output operation, and **J1-29 as LED_RTN (M5 proposed DEV_OE)**.

**[QR; RR DSM:597-600,639,699-700]** At 10 uA leakage the 10 kohm pull-up gives 3.135 - 0.1 = 3.035 V;
verify actual DEV_OE limits, not ordinary User IO thresholds. No carrier global-OE interlock remains; reset is not isolation.
Keep **DEV_CLRn at J1-34, pad 121, with its proposed 10 kohm pull-up**; carrier low resets, open releases.
It is **one User IO carrying reset**, not another non-FPGA pin (M5:819).

### 1.2 Final exposed-pin budget and reconciliation to all 101 User IO

**[QR]** Pad 122 stays local; **J1-29 is LED_RTN**, **J2-36 is CLK_EN**. Share clock User IO pad 26 with J2-39
(Section 2.2); tee the LED from User IO pad 130/J1-30 (Section 3). J1-27 remains GND.

| Connector | Other User IO | Shared clock/LED User IO | JTAG User IO | 3V3_ENIG | GND | Reset User IO | CLK_EN | LED_RTN | RSVD | Exposed pins |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| J1 TOP | 14 | 1 | 4 | 6 | 23 | 1 | 0 | 1 | 0 | 50 |
| J2 SIDE-A | 22 | 1 | 0 | 4 | 22 | 0 | 1 | 0 | 0 | 50 |
| J3 SIDE-B | 27 | 0 | 0 | 2 | 21 | 0 | 0 | 0 | 0 | 50 |
| J4 BOTTOM | 25 | 0 | 0 | 4 | 21 | 0 | 0 | 0 | 0 | 50 |
| **Total** | **88** | **2** | **4** | **16** | **87** | **1** | **1** | **1** | **0** | **200** |

**[RR M5:328-332,537-540] [QR]** Relative to M5, only J2's GND count changes: 23 -> 22; J1 retains 23, including
four JTAG shields. All base pattern GNDs remain. The **two non-FPGA module-control exposed pins** are CLK_EN and LED_RTN;
reset is already counted under User IO. Read the total both ways, without overlap:

- **95 exposed pins carry User IO** = 88 other + two shared clock/LED + reset + four JTAG.
- **200 exposed pins** = 95 carrying User IO + 16 power + 87 GND + two module-control.
- **101 User IO** = those 95 reaching exposed pins + **six local-only**: the original five
  listed above plus DEV_OE pad 122. The oscillator's pad 26 still reaches J2-39 in this option.

**[QR]** Shared clock User IO is available with the local source disabled Hi-Z; LED User IO with LED_RTN open and matching
firmware. **88 User IO are available for unrelated application functions with clock/status operating**, 89 with one released,
90 with both released, subject to pad/VREF/tool/loading limits. The LED **removes no User IO from exposed pins**, but occupies
one User IO's function while generating status. Its open return is not ideal RF isolation. No extra User IO senses enable.

## 2. Single 10 MHz source - default on, carrier-controlled disable

**[OR OIL:1768,1790]** Drop the 100 MHz source and every manual switch.
**[OR OIL:1822]** Entry 47 supersedes Entries 45-46: **stock active-high OE, default on**; no FET, inverter or supply gating.
**[RR R4:54-73; DSM:714-717]** 10 MHz is within the transcribed PLL ranges; R4's 600/1000/1200 MHz VCO examples can produce
100 MHz/other rates arithmetically. Legal tuples, simultaneous outputs and routing await Quartus, not another oscillator.

### 2.1 Cheapest robust bias and clock-local exposed pin

**[OR OIL:1805] [GP]** Floating-enable supports older four-pin oscillator layouts where pin 1 was NC; most applications want
a clock at power-up. Not all parts have an internal pull; some forbid floating OE. Active-high OE is a class, not a part fact.
**[QR]** Recommend **one module 10 kohm, 1% pull-up from OE to 3V3_ENIG**, with OE at
**CLK_EN J2-36: tie to GND = clock off; leave open = clock on**.
One resistor gives a defined default even for parts requiring external bias; omit it only with an explicitly guaranteed
internal bias. Recommend the resistor as the cheapest robust generic implementation; actual part prices remain unquoted.

- **[QR]** Check OE VIH/VIL, leakage and internal bias across supply/temperature. With
  10 uA downward leakage, the pull-up gives at least `3.135 - 10.1k*10u = 3.034 V`;
  verify the candidate's actual OE limits and any internal pull-down, not FPGA thresholds.
- **[QR]** At low OE the external pull-up draws **3.3/10000 = 0.33 mA nominal**,
  **3.465/9900 = 0.35 mA maximum**, plus any specified internal pull-up current/leakage.
- **[GP/QR]** Keep the static route short over GND. Only if noise/exposure justifies them, consider **330 ohm series and
  1 nF at OE to GND**, not baseline parts: about 0.32 us pull-low/10 us release constants; low OE about 0.11 V from the
  external pull-up alone. Include delay at power-up/release; check thresholds, input slew, chatter and power ramps.
  An RC is neither glitch-free control nor an ESD rating. Add connector-side shunt protection to GND only if warranted;
  include leakage in the bias check. No selected protection MPN, live mating or independently powered OE drive.

**[RR M5:105-124,411-414,473-476,507,876-897] [QR]** J1 is TOP; pad 122 is on side T. CLK0/CLK1 pads 26-29 are on side L at
J2-39/41/40/42; CLK2/CLK3 pads 88-91 are on side R at J3-29/27/30/28. J1-29 is not clock-local: assign it LED_RTN.
Recommend **J2-36 CLK_EN** near the J2 clock group; M5 proposes GND there as an additional I/O flank for J2-34/pad 30,
not a clock flank (M5:249-256,538). R5 uses that segment for slow pad 30 and static OE, retaining base GSSG.
Pad 30 is VREF-capable, up to 48 pF as User IO (DSM:146,683), not a high-speed allocation in R5.
M5 labels no GND unassigned; this is the least-critical additional flank near CLK0, not an interchangeable-ground claim.
J2-46/48, J3-15/17 clock flanks, JTAG shields and selected-pair returns remain. J3-24's additional I/O flank is an
alternative if Quartus favors CLK2p, but offers no advantage for CLK0.

**[OR OIL:1822] [GP/QR]** Default-on means an emitter is present unless the integration disables it: the owner's chosen
default, not a quiet-by-default claim. Carrier integration must accept local-clock operation and the startup/ownership
contract; output-only OE does not prove a stopped oscillator core.

### 2.2 Shared net versus local-only clock pad

| Connectivity [QR] | Capability and SI/TEMPEST trade-off [GP] |
| :--- | :--- |
| **(a) Shared, recommended for this reusable variant** | Oscillator output through source damping -> User IO pad 26/CLK0n and exposed pin J2-39 on one net. With **Hi-Z disabled output**, the carrier can use that User IO for a clock or application function after tool/loading verification. When enabled, raw 10 MHz reaches J2-39; no other driver may drive it, and carrier routing/load forms part of the channel |
| (b) User IO clock pad stays local | Shorter unbranched path, no mandatory raw clock on the connector: preferable containment and easier termination. Pad 26 stays local; J2-39 would need a different assignment/NC in that alternative proposal |

**[QR]** "Remaining clocks exposed" also permits (b); recommend (a) for maximum reuse, accepting worse containment.
It cannot promise a local-only clock. Disabled-low is acceptable for (b), **not external drive of a shared net**.
Hi-Z retains capacitance/leakage and power-off restrictions. Before external drive, request source disable, wait its
specified disable time and ensure FPGA input/Hi-Z; remove every other driver before selecting the local source.
With both sources absent, define quiet input idle through carrier bias or a verified FPGA weak pull, not a floating receiver.

**[RR M5:876-887; DSM:418-439,876-878] [QR]** Recommend CLK0n **pad 26/J2-39** provisionally: local third-party evidence uses
it for a 50 MHz single-ended clock, not exact-device 10 MHz PLL proof. Compare pad 27/J2-41 and pad 88/J3-29 in Quartus.
All **12 clock-capable User IO reach exposed pins** under (a); **11 can serve other functions** with the local clock operating.
These are eight CLK input, two DPCLK and two PLL output pads, not twelve equivalent PLL inputs; all remain User IO.
A differential pair using pad 26 is unavailable while the oscillator drives it. Option (b) exposes eleven clock-capable pads.

### 2.3 Source requirements and startup contract

| Oscillator class requirement [QR], no MPN chosen | Evidence / qualification |
| :--- | :--- |
| 10 MHz, nominal 3V3 supply and LVCMOS; 40-60% duty | Rail 3.135-3.465 V; clock load includes 6 pF FPGA input plus actual routing/carrier load (DSM:597-600,686,717) |
| Initially +/-50 ppm total stability class | Include initial, temperature, supply/load and aging terms; not precision-reference or universal future-IC qualification |
| **OE active-high, output Hi-Z or low when disabled** | **Shared option (a) requires Hi-Z** across the permitted driven voltage range; known OE bias/thresholds and power-off injection behavior mandatory |
| Stock OE class; prefer core-stop if comparably simple/cheap | Output-only OE can leave the core running/emitting; document that trade-off rather than mandate a premium standby part |
| Defined startup/wake, disable time, jitter metric and edge/load limits | Startup budget is source-specific; DSM:734-735's clean-source <200 ps wording needs a defined metric/bandwidth, not interchange of jitter measures |
| Common compact SMT package, e.g. 3.2 x 2.5 mm class | No MPN selected; qualify padout, temperature/reflow, bypass and module-top can clearance; publish the assembled height |

**[QR]** Carrier holds reset while selecting ownership; wait XO startup/valid reference with PLL **areset asserted**,
release areset, wait lock, then synchronously release consumers. DSM:723-724's 1 ms PLL lock/relock maximum is not XO startup;
areset minimum is 10 ns (DSM:727). **[OR OIL Entry 51]** DEV_CLRn is the internal reset and resets everything: the HDL drives PLL areset from it.
The FPGA **cannot read CLK_EN without another User IO**, not allocated. Carrier timing must enforce sequencing; autonomous
reference qualification needs a verified independent timebase/detector, not a timer clocked by the missing source.
Before disabling, assert consumer/PLL resets with control still operational. No hot-switching/runt-pulse guarantee.

## 3. Status LED → passive test point pads (Decision R9-LED, 2026-12-16)

The LED branch is removed from the module and replaced with two passive NPTH test point pads at the former LED net origin (J1-30) and former LED_RTN (J1-29). No active loading, no mode-dependent behavior, no 2.2 kohm series resistor, no anti-parallel LED on the module. The pads are for probe-point contact only. TEMPEST T-8 no longer applies — see below.

User IO pad 130 / J1-30 is freed as a general-purpose user I/O. The carrier is free to add any LED, driver, or resistor on this net as required. Production boards that do not need probing can leave the NPTH pads DNP.

**[OR OIL:1769-1770] [QR]** Keep the User IO-to-exposed-pin main net continuous. Use **J1-30 / IO_B8_130 / pad 130**,
tee -> **2.2 kohm, 1% near the tee** -> two-lead anti-parallel LED -> **LED_RTN J1-29**, not locally tied to either rail.
Place the tee/resistor/LED top-side, preferably **outside the module-top can**; Section 5 covers inside-can visibility.
Always fitted/removable remains the proposed population.

**[RR M5:172,188,224,1102-1117; DSM:246; R3:181-185] [QR]** J1-30 is non-clock, outside the initial controlled-impedance
subset (Section 4), opposite LED_RTN J1-29 at connector position 15 across the blade. It is differential-capable, but R5
assigns it low-speed status/application use, not an advertised RX_T20 channel with J1-28.
J1-40/pad 123 is the non-pair alternative but not adjacent to LED_RTN; it is available for the PoC input pool in place of
pad 130 (ID3 unstrapped, no VREF use). This is proposal allocation, not an extra User IO cost.

**[QR]** Require both colours useful at 0.2-1 mA, **Vf about 1.6-2.3 V across specified current/temperature**;
do not assume high-Vf blue/white suitability. At 2.2 kohm and Vf 2.0 V, nominal current is 0.59 mA;
maximum `(3.465-1.6)/2178 = 0.86 mA`; minimum `(3.135-0.2-2.3)/2222 = 0.29 mA` with rail return.
Allowing 0.2 V drop at each GPIO gives about 0.20 mA; qualify the return driver to that budget.
Worst normal resistor power is about 1.6 mW; a shorted LED limits branch current to about 1.6 mA.
**[RR DSM:693-706]** Bank/aggregate current is closed: the 0.86 mA maximum is below the 2 mA at which 3.3 V LVCMOS levels
are guaranteed (DSM:700) with a drive setting that meets them. Check brightness and startup; +/-25 mA is not a design target.

### 3.1 Complete operating truth table

Colour A conducts from User IO toward return; colour B conducts the reverse way.
H/L mean compatible powered 3V3/GND levels, not arbitrary independently powered rails.

| LED_RTN state | User IO L | User IO H | User IO Hi-Z / carrier interaction |
| :--- | :--- | :--- | :--- |
| Open / unused | No intended DC light | No intended DC light | Carrier use of this User IO requires matching image; branch capacitance/coupling remains |
| Bonded to GND | Off | A | Input weak pull-up or external driver can light/load it; no unloaded-input promise |
| Bonded to 3V3_ENIG | B | Off | Weak pulls/leakage set state; this is the compatible active-low STATUS_N arrangement |
| Carrier GPIO L | Off | A | Same loading as GND; sink current must be rated |
| Carrier GPIO H | B | Off | Same loading as 3V3; source current must be rated |
| Carrier GPIO tracks User IO | Off | Off | Opposite levels select A/B; alternate opposite polarities to alternate colours, only in a defined indicator mode |
| Carrier GPIO Hi-Z | As open, if pulls disabled | As open, if pulls disabled | Check power-off clamps/leakage; Hi-Z is not guaranteed by firmware alone |

**[GP/QR]** Anti-parallel junctions clamp each other's reverse voltage near conducting Vf; still qualify ratings/transients.
The resistor limits branch current, **not direct FPGA/carrier contention on J1-30**. Terminated loading is nonlinear and
can produce data-correlated light; no simultaneous arbitrary application use/status promise. To avoid power-off backfeed,
retain common rails, unpowered mating and documented driver ownership.

**[QR]** Leave unused LED_RTN open, route it briefly over GND and assess ESD. It couples off-module, unlike an opened tee.
No default rail bleed: 1 Mohm could pass 1-2 uA and visibly glow. Return-to-User-IO bleed avoids that DC path but adds loading;
omit by default. Opening/removing the resistor gives stronger isolation.

**[RR R3:342-367; R4:216-219] [QR]** Keep fixed 1 Hz, 50% supervised heartbeat: no key/data/activity flashes, data-derived
PWM or fault messages. Return high uses STATUS_N; return low needs opposite image polarity. Colour/alternation must be
information-independent. Dark-before-ready needs return release or verified startup drive, not configuration weak pulls.
A stopped clock can freeze light on/off: no fail-dark/compliance claim. Record optical/RF tests and allow physical removal.

## 4. Signal-integrity first pass - analytic, not routed-board qualification

**[RR R3:145-173,181-185] [QR]** Retain **six layers, 1.6 mm nominal, 1 oz outer/1 oz inner, S/G/S/S/G/S**:
L1/L3 reference L2, L4/L6 reference L5; continuous GND, close references, larger L3-L4 gap. Keep source/bypass inside the
module-top can, damping at XO and L2/L5 return vias at transitions. Use R3's J4/J3 pair candidates as the initial
controlled-impedance subset for analysis, not a qualified channel claim.

- **[GP/QR]** 10 MHz has a 100 ns period, but edge rate sets SI. Illustratively, FR-4 at 6 ps/mm and a 1 ns edge give a
  10 mm stub 120 ps round-trip. Target connector spur <=5 mm initially; a carrier extension can dominate. A tee presents
  two transient line impedances in parallel. Use a compact trunk/tee; **22-47 ohm** is a source-series starting range,
  selecting `Rdriver + Rseries` near channel Z0 after extraction/IBIS, not validated without the XO.
  The local 27 ohm precedent is not a part/value selection (DSM:876-878).
- **[GP/QR]** Put the LED's 2.2 kohm immediately at the tee to isolate the branch resistively; minimize the undamped stub.
  Pad/LED/return coupling remains; this is not high-speed User IO. Keep CLK_EN static, RC only if justified;
  LED_RTN is slow/fixed-cadence, not a clock/data output.
- **[RR M5:170-173,249-256,537-540; HSC:504-531] [QR]** J1 retains
  **GND27 - LED_RTN29 - GND31**. J2 even positions 16-19 are
  **GND32 - slow User IO34 - CLK_EN36 - GND38**, a base GSSG segment.
  JTAG GSG, J2/J3 clock flanks and J4/J3 pair references remain. Ground blades and every GND exposed pin on both boards.
  Model the actual GSSG slow/static segment, not the isolation of an added GSG guard.
- **[RR HSC:291-313,449-460,504-531; QSPEC:255-261]** Samtec tests use GSG/GSSG with grounded blade, referenced to
  50 ohm SE / 100 ohm differential. Test-PCB effects are included; via/stub effects are not fully evaluated.
  GHz insertion-loss ratings do not qualify the proposed module/carrier channel's crosstalk or TEMPEST behavior.

**[QR]** Now: 87 GND exposed pins with base spacing retained; no second XO/switch; clock tee/LED loading identified.
Need **PCBWay stackup quote** for dielectric/Dk, copper, width/gap/tolerances; solver/channel simulation for launches,
return vias, carrier load and ringing/crosstalk; hardware edge/overshoot/duty/idle and conducted/radiated/optical tests.
No computed attenuation, exact trace width or certification is claimed.

## 5. Closed GND shell - carrier floor/fence, module-top can

**[OR OIL:1823] [QR]** The **floor is the carrier GND plane**; **walls are a carrier-mounted GND fence around the module
courtyard, including all stand-offs**; **lid is the module's top-side can only**. Retain R3:252-254's module-can provision.
No additional shield hardware enters the mated gap; this is not a carrier enclosure with its own overhead lid.
Equipment/enclosure fit is out of PoC scope.

- **[GP] Pros:** encloses **BtB connectors, their gap and underside paths**, not just the
  FPGA top side; uses the carrier floor and module-top can without consuming underside space.
- **[GP] Cons:** carrier courtyard area, seam/bond geometry, heat retention, service access
  and penetrations need qualification. Conducted emissions remain on escaping signals/power;
  no attenuation or TEMPEST compliance follows from the geometry alone.
- **[QR] Module:** provide can attachment pads, a continuous perimeter GND ring tied by a
  via fence to L2/L5, and a conductive roof transition from that ring to the top-can footprint.
  Publish maximum top/bottom component and assembled-can heights, outline, stand-off/fastener
  envelope and perimeter keep-out/bonding land. Retain GND-bonded mounting holes.
- **[QR] Carrier:** provide the GND fence footprint around module/stand-offs and a continuous
  GND floor; the **exclusion zone includes the whole fenced courtyard, fence footprint and
  stand-offs**, with only dimensioned connector/mounting/fence exceptions. Route signals
  under the fence on inner layers with continuous references; qualify boundary conditioning.

**[GP/QR] Seam options:** a ring/via fence anchors the bond but does not bridge an air seam. Set carrier fence height to
reach the module edge; use conductive overlap/flanges or spring fingers onto a top-side GND land, outside underside space.
An alternative is **PCBWay edge plating**, bonded to GND ring/planes, with the wall mating to that edge.
Fabrication availability, copper clearances, finish and cost need a quote; no vendor capability is assumed.
Ring-only non-contact coupling is not a verified seam bond. Select overlap/contact spacing for tolerances, corrosion
and repeatable service; the top-can-to-ring junction also needs continuity.

**[GP]** Long unbonded seams act as slots; half-wave resonance is roughly at `lambda/2`, shifted by geometry/dielectrics.
Use the highest significant edge/emission frequency, not just 10 MHz. First-pass `length/contact spacing <= lambda/20`
gives **15 mm at 1 GHz, 5 mm at 3 GHz** in free space: a heuristic, not attenuation proof. Slot width, overlaps and
contact impedance matter too. Measure assembled shell/seams over the required band before qualifying spacing/shielding.

**[RR R3:274-283,301,313-315] [GP/QR]** GND stand-offs, BtB GND pins and grounded blades bond module/carrier electrically;
short, wide seam bonds provide RF continuity. Parallel GND connections alone do not close a slot. PCB/FR-4 is not itself
a metal roof: ring, planes and can must complete the conducting boundary. Keep shared GND insulated from chassis;
no new chassis bond is implied.

**[RR R3:369-371] [QR]** Prefer the top-side LED **outside the can**, avoiding a lid hole; route its exit over continuous
GND, beneath the can boundary on an inner layer. If inside, lid-on visibility needs an aperture/light pipe and optical/RF
qualification; a light pipe is not an RF seal. Lid-off service viewing remains an option.

**[RR M5:917-932; QSPEC:388-397; R3:228-254] [QR]** Check underside part/solder/lead heights against the actual minimum
of the **5.00 mm nominal gap**, including bow/connector/stand-off tolerances and the published exclusion zone.
No carrier components under the module beyond defined interfaces; fence hardware does not reduce the gap.
Top-can clearance is separate. Removing the switch/100 MHz source simplifies the envelopes.

## 6. Updated decisions, pending evidence and later guided merge

| Item | R5 disposition [QR], following owner Entries 44-50 [OR] | Status |
| :--- | :--- | :--- |
| T-1 / T-9 | Readiness evidence only; whole-device assessment deferred; standard RED/BLACK meaning retained | Unchanged |
| T-2 / T-3 | Six-layer 1 oz S/G/S/S/G/S; carrier floor/fence, module-top can, whole-courtyard exclusion zone | Stack/channel/seam evidence pending; equipment fit dropped |
| T-4 / T-5 / T-6 | Carrier conditioning/domain ownership; mounting holes and carrier shield GND, not chassis; no blanket User IO resistors | GND rule retained; shield boundary updated |
| T-7 | One 10 MHz source, default on; active-high OE with **one 10 kohm pull-up**, CLK_EN J2-36; shared User IO pad 26/J2-39 | 0.33 mA external bias current at low OE; no FET/inverter; [PLL/input gap closed for pads 26/27](pll-quartus-evidence.md); XO/SI evidence pending |
| T-8 | **CLOSED** — LED removed, replaced with passive NPTH test point pads (Decision R9-LED). No active loading on J1-30; no mode-dependent behavior. User IO pad 130 / J1-30 freed as general-purpose I/O. | TEMPEST concern eliminated by LED removal |
| DEV / budget | DEV_OE local high through 10 kohm; J1-34 reset; 95 User IO reach exposed pins, six stay local; 200 exposed pins total | Other 88 + shared two + reset one + JTAG four User IO; no double counting |

**Owner Quartus evidence [OR] [QR]:** [Recorded PLL check](pll-quartus-evidence.md) closes the tested PLL/input-route gap
for **pads 26/27 into PLL_1**, 10 MHz in, simultaneous 100/50/48/12/12 MHz out; R5's pad 26/J2-39 choice is confirmed.
Pad 88 uses the global network in this fit, not the on-module oscillator route. Remaining: **25 MHz arithmetic only**,
PIN_88 warning 15055 confirmed; PIN_26/27 PLL warnings **not reported**. [One PLL, PLL_1, is confirmed](pll-quartus-evidence.md).
**[OR OIL Entry 51]** DEV_OE is held enabled; DEV_CLRn is the internal reset and resets everything, with the HDL
driving PLL areset from it.

**[QR] Other gates:** local XO/LED data: OE bias/timing/Hi-Z, Vf/brightness/ESD/power-off loading; bank/current limits
closed (0.86 mA <= 2 mA, DSM:700); stack/PDN, SI, interface clearance, shield seams/thermal/light path and
emission measurements. Switch sourcing/library gaps are retired. No MPN, supplier number, new RefDes or order introduced.

**[QR] Later owner-guided merge only:** new amending DEC for historical choices (never edit an existing DEC);
reconcile R3's grounding/stack exceptions; update M5 map, pad dispositions, counts, bias/source/LED and carrier rules
(Sections 7-15,20-21), P9 allocation/keep-outs, GND fence/inner-layer escapes and firmware/startup profiles, then
generic-standard/variant specs and height/light-path/evidence manifest. Account once for the clock (M5:1098-1117).
No design merge, capture, layout or procurement is authorized now.

## 7. Superseded R3/R4 statements and source key

- **R4:93-99, Section 2.3 recommendation:** two proposed references become one 10 MHz,
  default on, with Section 2.1's bias/control. R4 Section 2.2 arithmetic survives.
- **R4:101-145, Section 2.4:** drop the 100 MHz source/differential-source rows, two-source
  characterization and switch-access wording; replace source requirements with Section 2.3.
  Raw-source non-export preference is replaced by the explicit shared-net trade-off.
- **R4:157-227, Sections 3/3.1/3.2/3.3:** switch-isolated, shipped-enabled STATUS_N branch
  becomes carrier-return anti-parallel loading; no switch/access/physical-isolation claim.
  Section 3.4 switch-library investigation is retired from this scope, not re-audited.
- **R4:244-272, Section 4:** replace two-source/DEV/LED table and source-pad isolation
  assumptions with Section 1's 200-exposed-pin / 101-User-IO reconciliation and shared modes.
- **R4:281-305, Section 5 T-7/T-8 rows, confirmation/gaps/merge:** replace pair/switch
  confirmation and related gaps with Entries 44-50 and Section 6; drop equipment fit.
- **R4:307-317, Section 6:** its supersession summary no longer describes the current
  preferred source/LED arrangement. R3:105-129 and :338-361 allocations/topology, plus its
  Section 8 frequency question/T-7/T-8 rows, are replaced where incompatible. Retain R3
  stack, grounding, exclusion and optical-timing rules.
- **R3:228-254:** extend the exclusion zone to the **whole fenced courtyard**, including the
  specified fence footprint. **Retain R3:155,252-254's top-side can and separate headroom**;
  retain R4:108-125's applicable under-can source/return guidance, not its two-source details.
- **R3:369-371; R4:206-227:** outside-can LED placement remains preferred. An inside-can
  variant needs a qualified light path rather than assuming an opaque lid permits viewing.
  Entry 47 corrects the interpretation of Entry 46 that omitted the module-top can.

**[OR]** Owner position; **[RR]** checked local fact; **[GP]** general engineering practice;
**[QR]** recommendation/calculation. Aliases below define all file:line citations.

| Alias | Repo-relative file |
| :--- | :--- |
| OIL | `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` |
| M5 | `.copilot\discussions\max10-encoder-module-discussion\module-pinout-proposal-r5.md` |
| R3 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r3.md` |
| R4 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r4.md` |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |
| HSC | `design\Datasheets\Samtec-hsc-report_qts-qss-05mm.md` |
| QSPEC | `design\Datasheets\Samtec-qss-qts-product-specification.md` |
| P9 | `.copilot\discussions\keyboard-led-poc-discussion\poc-capture-readiness-r9.md` |

R1-R4 and M5 remain unchanged. Only OIL Entries 44-50 and this R5 are changed in this task.
