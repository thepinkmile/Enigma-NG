# TEMPEST-readiness briefing: Encoder_Module (Quinn, read-only)

**Status:** For information only, awaiting owner review. Nothing is approved and no design
requirement is set.
**Source:** Quinn (Security Officer), read-only review, 2026-11-30. Requested in owner Entry 18,
`.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md`. The coordinator copied
both of Quinn's replies word for word. Only the Markdown layout was changed, so the file passes
the repo linter: long lines wrapped, blank lines added, and bold labels turned into headings.
Quinn's text was already ASCII. The coordinator also checked the key citations against the repo
files.

## How to read this briefing

- Tags used:
  - **[RR]** is a repo rule or a datasheet fact held in the repo. File and line are given.
  - **[GP]** is general practice from my professional knowledge, not a repo source.
  - **[QR]** is my own recommendation.
- Path aliases:
  - **GRS** = `design/Standards/Global_Routing_Spec.md`
  - **ENC** = `design/Electronics/Encoder_Module/Design_Spec.md`
  - **DSm** = `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`
  - **CR3** = `clarifications-r3.md`
  - **OIL** = `owner-input-log.md`
- Every new position, footprint or part below is a candidate only. Each needs your approval (PRIMARY directive). No part numbers are named.

## 1. What TEMPEST certification applies to

- **What gets certified.** A TEMPEST evaluation covers the whole equipment as fielded: the enclosure, cables,
  power entry and operating modes together. A plug-in module is never certified on its own. **[GP]**
- **NATO.** SDIP-27 sets three levels:
  - Level A is the strictest and assumes the attacker is close.
  - Levels B and C assume the attacker is further away.

  SDIP-28 zoning lets lower-level equipment be used where the building's own attenuation makes up the difference. **[GP]**
- **US.** The US lineage is NSTISSAM TEMPEST/1-92, with Levels I to III, plus separate RED/BLACK installation
  guidance. I am confident of how these frameworks are structured, not of current document numbers. **[GP]**
- **What the module can do on its own.** It can make the sources weaker, contain what is left, and keep RED and BLACK signals separable.
- **What only the carrier or system can do.** The enclosure, filtered cable entries, RED/BLACK cabling,
  power-entry filtering, and the keyboard and lamp hardware. Today the repo relies on the enclosure for
  internal connectors **[RR GRS:395-396]**.
- **The strongest module-level provision: one module per security domain.** Enigma-NG already uses one module
  per role **[RR ENC:20-25]**. Putting RED and BLACK logic in one FPGA needs a separation design flow that a
  certifying authority has evaluated. I know of none for MAX10, so treat that as uncertain. **[GP]**

## 2. Tiered provisions

| Provision | Tier | Channel | Module cost |
| :--- | :--- | :--- | :--- |
| L4 a continuous GND pour, with no signals under U1 | 0 | Radiated | Routing pressure on L1 |
| Ring of vias around the board edge, stitching L1 to L4, pitch 2.5 mm or less | 0 | Radiated | Edge strip |
| FPGA exposed pad to GND with a via array | 0 | Radiated, return path | None |
| Side-based pin groups with GND columns at group boundaries | 0 | Crosstalk, conducted on I/O | Connector positions |
| Shield-fence pad ring around U1, its bypass caps and the VCCA filter | 1 | Radiated | Ring about 1.5 mm wide; stack-height margin |
| Supply-entry series position (0 ohm by default) plus pi-filter caps | 1 | Conducted on power | 1 position plus 1-2 caps |
| Separate VCCIO feed position for each FPGA side | 1 | Conducted on power, RED/BLACK coupling | 4 positions; split L3 pour |
| Series-resistor arrays on every I/O, plus optional cap-to-GND positions | 1 | Conducted on I/O, radiated | Largest area and assembly cost |
| 0 ohm links on the JTAG lines; JTAGEN on a 0 ohm link | 1 | Conducted on I/O, access | 5 positions |
| Status LED as an unfitted (DNP) footprint | 1 | Optical | 2 positions |
| Fit can and lid, ferrites, higher R or RC, no LED, possibly 6 layers | 2 | All | Parts, assembly, stack height |

## 3. Power entry and decoupling

- **VCCA filter.** VCCA must be fed from VCC_ONE through a filter **[RR DSm:316]**. The vendor reference
  design uses a 600 ohm / 0.5 A ferrite and 6 x 0.1 uF **[RR DSm:787-789]**. This filter is required anyway,
  so put it inside the fence.
- **Per-pin bypass.** Each supply pin gets 100 nF within 1 mm **[RR GRS:182-183]**, with vias straight to the planes.
- **Bulk bank.** The 5 x 10 uF star bank sits at the rail entry **[RR GRS:160-162]**. Place it on the FPGA
  side of the Tier 1 series position, with one small cap on the connector side, to form a pi filter. **[QR]**
  - The series position is fitted with 0 ohm by default. A TEMPEST build fits a ferrite or inductor.
  - Morgan should size it for resonance and for the voltage dip during configuration, and add damping. **[QR]**
- **Why this helps.** High-frequency current then comes from the local caps, so the carrier's 3V3_ENIG only
  sees a smoothed DC draw. Filtering reduces the data-dependent current signature; it never removes it.
  **[GP]**
- **Plane capacitance.** Close L2-L3 spacing adds plane capacitance. **[GP]**
- **Connector pins.** Interleave the 3V3 and GND pins on the top connector **[RR CR3:292]**. This keeps the current loops small.

## 4. I/O provisions

- **Edge rate.** Use the lowest current strength that still meets the output specs **[RR DSm:638-639]**, and a
  slow slew setting if the device offers one. Slew control is not in the local sources, so check it. This is a
  firmware choice and costs nothing. Keyboard and lamp signals switch at kHz rates, so fast nanosecond edges
  buy nothing. **[QR]**
- **Series termination.** Put a series resistor at the module end of every I/O. Production already does this for TDO (R6, within 2 mm) **[RR ENC:234-235]**. **[QR]**
  - Use 4-way arrays to save area.
  - Fit 0 ohm or a low value by default.
  - A TEMPEST build fits a higher value plus a cap to GND, giving an RC low-pass on slow lines.
  - Every pin gets the same position, so the module stays role-agnostic.
- **RED/BLACK pin grouping.** Each MAX10 side corresponds to fixed banks **[RR DSm:483-486]**: left = banks
  1A/1B/2, bottom = 3/4, right = 5/6, top = 7/8. The clock inputs are on the left and right sides only **[RR
  DSm:490]**. **[QR]**
  - Convention: each side's banks go to their own connector, forming groups L, B and R.
  - The top connector carries power and management only **[RR OIL:601]**.
  - The carrier declares each group RED, BLACK or unused. The module only names groups, never roles, so it stays role-agnostic.
  - The module guarantees:
    - no two groups share a connector;
    - a full GND column at every group or bank boundary;
    - a separate VCCIO feed position for each side;
    - no clock shared between groups.
- **The GND-bar connector family.** The central ground wedge shields one pin row from the other **[RR
  Controller/Board_Layout.md:90-93]**. Your GND, I/O, I/O, GND rule limits same-row neighbours to pairs and
  gives each signal a nearby return path **[RR OIL:600]**. For TEMPEST I would add: **[QR]**
  - two GND columns at any RED/BLACK boundary;
  - never a RED and a BLACK signal on adjacent pins;
  - the wedge soldered to L2 with many vias.

## 5. Clocking

- **Sources.** A clock is the strongest narrowband emitter, and data modulates it. The module sees three sources:
  - the carrier oscillator, through the side-connector clock pins **[RR OIL:544]**;
  - the on-chip internal oscillator, 55-116 MHz **[RR DSm:689]**, used by the UFM serial interface and the watchdog **[RR DSm:691-692]**;
  - the PLL, whose oscillator runs at 600-1300 MHz **[RR DSm:660]**.
- **Firmware choices** (no hardware cost, but they cost power and logic):
  - leave the internal oscillator and PLL unused unless needed;
  - gate global clocks when idle (MAX10 clock-control blocks; general knowledge, not checked locally);
  - register every output on one clock, so there are no data-dependent glitches;
  - use constant-activity processing on a fixed schedule, independent of key events;
  - add pseudo-random dummy switching to mask real activity. **[GP]**
- **Spread spectrum.** It lowers EMC peaks but does not hide information: a correlating receiver can still
  follow it. If you want it, it is a carrier oscillator choice. Spread-spectrum generation in the MAX10 PLL is
  not confirmed in local sources. **[GP]**
- **Hardware.** A Tier 1 termination position at each module clock input, with GND columns on both sides. **[QR]**

## 6. Mechanical

- **Shield can with option (a).** The fence sits on L1 around U1, its bypass caps and the VCCA filter. The lid
  faces the carrier, so the stack height must clear the can plus tolerance. The QTS lead styles give 5-22 mm
  **[RR CR3:364-365]**. A two-piece can (fence plus lid) allows rework and probing. Stitch the fence pads to
  L2 at about 1-2 mm pitch. **[QR]**
- **Layer count.** A continuous fence forces every signal to leave U1 on an inner layer. In the 4-layer stack,
  L3 is the power plane **[RR GRS:88-91]**. Signals would then have to cross the fence through gaps, which act
  as leaks, or the power plane would have to be split.
  - The repo already uses a 6-layer stackup (JLC061621-3313) **[RR GRS:98]**. Six layers allow buried signal routing between two GND planes. **[QR]**
  - This is the only provision that cannot be added later. It costs fabrication price, not BOM.
- **Free partial alternative.** Make L4 solid GND, put a GND pour on the carrier under the module, use
  connectors on all four sides, and fit GND standoffs at the corners. Together these form a partial box.
  **[QR]**
- **Mounting holes.** Tie them to GND and to the carrier's GND through metal standoffs. They then stitch the corners, and must never float. **[QR]**
  - Never put module holes on GND_CHASSIS against carrier GND, because that makes a second ground bond **[RR GRS:307-308; DEC-057:30-33]**.
  - This conflicts with the current DR-ENC-05 **[RR ENC:86]**.
- **Edge stitching.** Use a via ring at 2.5 mm pitch or less, as on the Power Module **[RR Certification_Evidence.md:329]**. Edge plating is a Tier 2 option only. **[QR]**

## 7. Optical, acoustic and access channels

- **LEDs.** An LED driven by data can leak that data optically. **[GP]**
  - Use an unfitted (DNP) footprint. If an LED is fitted, drive it only with static status.
  - With the module mounted parts-down, the LED is hidden anyway. **[QR]**
- **Acoustic.** X7R ceramic caps **[RR GRS:160]** can audibly "sing" when the load current changes at audio rates, such as keystroke rate. **[GP]**
  - Tier 2 candidate: a different capacitor dielectric.
  - Firmware: avoid audio-rate current steps.
- **JTAG and configuration.**
  - Tier 1: 0 ohm links on the four JTAG lines, plus pull resistors on the FPGA side so the JTAG port stays parked. A fielded unit can then be built with JTAG physically disconnected. **[QR]**
  - JTAGEN behaviour is not in local sources **[RR DSm:338]**. My understanding, unverified, is that it controls JTAG pin sharing; it is not a security lock.
  - The MAX10 family supports encrypted internal configuration **[RR DSm:723]**. JTAG secure mode and a unique chip ID are general knowledge, not confirmed for the SC device.
  - A plus point: the MAX10 configures from its internal flash **[RR DSm:722]**, so no configuration bitstream crosses the connector at power-up.

## 8. Verification

- **Formal testing.** The whole equipment is tested in a shielded chamber by an accredited lab. Its receivers look for emissions that correlate with known RED data. **[GP]**
- **Informal testing on the PoC.** **[QR]**
  - Use magnetic and electric near-field probes with a spectrum analyser or SDR.
  - Compare idle against a repeated key pattern, and look for spectral lines that switch with the pattern.
  - For conducted emissions, measure current through a shunt in the module's 3V3 feed.
- **PoC carrier provisions (candidates).** **[QR]**
  - A shunt or 0 ohm position with Kelvin test pads in each module's 3V3_ENIG feed.
  - GND test lugs near each connector.
  - Test pads on one clock and on one I/O per group.
  - An external bench-supply feed option.
- **A/B comparison.** The PoC has two identical modules **[RR OIL:607]**. Fit one as the baseline and the other with the Tier 1 positions populated.

## 9. Recommendation and decisions

**Put on the first design:** all Tier 0 items, plus:

- the supply pi-filter position;
- the VCCIO feed positions;
- the JTAG 0 ohm links;
- the LED as an unfitted footprint;
- GND-tied mounting holes;
- the fence pad ring, if the stack height allows it.

**Leave for a TEMPEST variant:** the can lid, ferrites, higher series R or RC, removing the LED, and the firmware masking techniques. **[QR]**

**Decisions for you:**

- **Decision T-1:** Should TEMPEST-readiness (Tier 0 and Tier 1) be a design goal for the module?
- **Decision T-2:** 4 or 6 layers? Decide now; it cannot be added later.
- **Decision T-3:** Reserve the fence pad ring, and accept the stack-height margin it needs?
- **Decision T-4:** Series-resistor positions on every I/O, or only on outputs and clocks?
- **Decision T-5:** Mounting-hole net: GND (needs a new DEC amending DEC-057) or GND_CHASSIS?
- **Decision T-6:** Adopt the one-group-per-connector convention for RED/BLACK?
- **Decision T-7:** May a TEMPEST variant carry an oscillator inside the can? This breaks the passives-only rule.
- **Decision T-8:** Status LED fitted, unfitted, or removed?
- **Decision T-9:** If TEMPEST becomes a requirement: which target level (SDIP-27 A/B/C or a national scheme), whether to require one security domain per module, and which test lab?

## Coordinator notes (not part of Quinn's text)

- Citations spot-checked against the repo files on 2026-11-30, all matching: DSm:316, 338, 483,
  490, 638, 660, 689, 723 and 787-789; GRS:88-91, 98, 160-162, 182-183, 307-308 and 395-396.
- The `ENC:` citations point to the old MAX II production Encoder_Module specification. For this
  module, owner item 7 (Entry 17) says that specification is irrelevant, so those lines are
  precedent only. The DR-ENC-05 mounting-hole conflict therefore does not bind the new module;
  the GRS daughterboard rule (GRS:307-308) still applies.
- Separate VCCIO feed positions are compatible with owner item 20 (one VCC for all banks): when
  fitted with 0 ohm parts, every bank still runs from the single carrier VCC.
- GRS:160-162 defines the bulk entry bank as 5 x 10 uF X7R in a symmetrical star/spoke pattern.
  It does not mention a centre tantalum (owner item 4 recollection); the PoC Round 4 work is
  checking where that came from.

## Appendix A - Quinn first-pass reply (item 22, superseded by the briefing above)

Copied word for word; this is Quinn's first reply, sent before the briefing above. Owner Entry 18 notes that this first reply led with "no repo requirement",
which is why the briefing above was requested.

### Quinn: TEMPEST review of item 22 option (a)

**1. Verdict: conditional.** The repo has no TEMPEST, EMSEC or emanation requirement. A search of `design/`
finds none. `.copilot/review-report.md:2398-2399` notes that the GRS grounding rules do not make the design
TEMPEST-resistant. So there is no *known* issue. Option (a) is a good starting shape: with the parts facing
down, the FPGA sits between the carrier's GND plane and the module's back face. The QTS ground wedge also
shields the two pin rows from each other (`Controller/Board_Layout.md:90-93`). There are still gaps.

#### 2. Risks (my hypotheses; none has been tested)

- **Floating metal.** The item 22 recommendation leaves the hole pads unconnected
  (`clarifications-r3.md:368-369`). The GRS puts a GND_CHASSIS pour on L4 (`GRS:91`). If nothing ties these
  down, the pour and the standoffs are loose conductors that can pick up and re-radiate noise.
- **Conflicting rules for the holes.** `DR-ENC-05` (`Design_Spec.md:86`) and `DEC-057:22-24` call the module
  chassis-mounted, with holes on GND_CHASSIS. Mounted parts-down on a carrier, it behaves like a daughterboard
  (`GRS:307-308`, `:330-331`; `DEC-057:30-33`).
- **Plaintext on the module.** In the `KBD_ENC` role (`Design_Spec.md:20`), every keystroke appears on the module's pins. Clocked switching can then emit signals that track keystrokes.
- **Clocks on the chip itself.** Keeping oscillators on the carrier (`owner-input-log.md:544`) does not remove
  all clock sources. The FPGA has an internal oscillator at 55-116 MHz (`10M04SCE144I7G-datasheet.md:689`) and
  a PLL running at 600-1300 MHz (`:660`).
- **Open sides.** The gaps between connectors are open slots. The taller lead styles (`clarifications-r3.md:364-365`) make them larger.
- **Status LED.** An LED driven by data is an optical leak (`clarifications-r3.md:344`).

#### 3. Low-cost mitigations

- Connect the FPGA's exposed pad to the GND plane. **Datasheet rule** (`datasheet.md:236`).
- Use solid GND and power planes. **Repo rule** (`GRS:84-91`; `DEC-017:60-61`).
- Make L4 a solid pour with no signals under the FPGA. Stitch L4 to L2 with a ring of vias around the edge,
  spaced 2.5 mm or less, as on the Power Module (`Certification_Evidence.md:329`). **Quinn recommendation.**
- Put the holes, the L4 pour and the connector ground wedge on one net, and never leave them floating. **Quinn recommendation.**
- Solder the ground wedge to L2 with many vias. Keep the owner's GND, I/O, I/O, GND spacing (`owner-input-log.md:600`). **Owner rule, plus Quinn recommendation.**
- Route clocks short, on L1, over unbroken L2, with no layer changes and GND on both sides. Put series termination at the source on the carrier. **Quinn recommendation.**
- Use the lowest stack height that clears the parts. This is already Morgan's default (`clarifications-r3.md:369-371`).
- In the FPGA image: use the slowest slew rate and the lowest current strength that still meets the output
  specs (`datasheet.md:638-639`). Leave the internal oscillator and PLL off unless needed, and do not drive
  any LED from data. **Quinn recommendation.**
- Optionally, add a ring of GND pads around the FPGA so a shield can be fitted later. Edge plating is not
  needed. **Quinn recommendation.** A shield can is a new part and needs your approval (PRIMARY directive). It
  would also need a taller stack.

#### 4. Owner decisions

1. Is TEMPEST a formal requirement, and if so to which standard? This depends on whether the machine is for
   demonstration only or must protect real information (`review-report.md:2415-2416`). Without a requirement,
   the items above are good practice, not something you can test against.
2. Which net do the holes and the L4 pour go on? Either GND, treating the module as a daughterboard (this needs a new DEC amending DEC-057), or GND_CHASSIS through the carrier.
3. Should the board reserve shield-can pads?
4. Keep or drop the status LED?
