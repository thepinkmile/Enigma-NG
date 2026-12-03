# Keyboard and LED PoC - Round 3 Owner Clarifications

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-11-30  
**Status:** Open questions for the owner  
**Reflects:** Owner Entries 1 to 15 in `owner-input-log.md`  
**Companion to:** `options-analysis-r3.md` and `poc-capture-readiness-r3.md`. This file does not
replace them.

> PROPOSAL ONLY. Nothing in this file is a decision. It assigns no RefDes, BOM row, MPN, FPGA pin
> number or DEC, and it changes no production design file. If a value is not in a local datasheet,
> it is asked here or listed in group D. It is not guessed.

**How to reply:** answer by item number, for example "accept recommendations except 15 and 26;
15 = ..., 26 = ...". **BLOCKING** means schematic capture or PCB layout of that part cannot start
until it is answered. **NON-BLOCKING** items have a stated default. Morgan uses the default if
you do not answer.

## 1. What Entry 15 settles

| Topic | Settled by Entry 15 | Effect on the Round 3 files |
| :--- | :--- | :--- |
| Floorplan | Accepted | The `options-analysis-r3.md` section 4 partition is the baseline: O top-left, I bottom-left, U right, P/J far-right strip, shared HID on the O/I boundary. It is not asked again. |
| Timeout | Implemented in USM MAX10 firmware. The USM dims or turns off the illumination after a timeout | Confirms Entry 13. The dim-not-off default (Entry 5) stays. Duration and dim-or-off are firmware settings (item 14). |
| HID-to-USM activity link | A real interface, no longer an optional reserve | Replaces the r3 `ACTIVITY_N` reserve (`poc-capture-readiness-r3.md:77`, `:244`, `:282`). Both pin budgets already count one pin each, so USM 23 and HID 75 do not change. |
| Wake key | Connected to the USM. It gives a wake-up press with no ENC_DATA, like Space and Enter | The r3 wake path is unchanged: tactile switch, RC plus two-inversion debounce, then `WAKE_RAW` and `WAKE_N` into the USM (`poc-capture-readiness-r3.md:113`). |
| Encoder_Module | The MAX10 Encoder_Module board (FPGA plus passives) is now in PoC scope | New scope; see group C. The owner's pin rules are listed below. |

Owner pin rules for the module, as given in Entry 15:

- Power, JTAG and 2 user I/O (for future I2C) go on the Samtec connector(s) with the GND bar
  along the top edge.
- Clock pins go on the topmost pins of the side-edge Samtec connectors.
- The remaining user I/O go on the other side-connector pins and on a bottom connector.
- At least one row of GND pins separates the clock pins from the I/O pins.
- No more than 2 user I/O sit together without a GND pin between them. Map pins as if they were
  differential pairs.
- All bypass capacitors are on the module.
- The PoC connects only the module pins it needs. The rest are NC unless a pin must not float.

### 1.1 Proposed activity link (PROPOSAL, not a decision)

| Property | Proposal |
| :--- | :--- |
| Net name | `KEY_ACTIVITY_N`. It replaces the r3 reserve name `ACTIVITY_N` and is kept separate from the production `ENC_ACTIVE_N`. |
| Path | One point-to-point net from a shared HID MAX10 output (Input-facing side) to a USM MAX10 input |
| Polarity | Active-low per Entry 9: LOW = HID key activity, HIGH = idle |
| Idle bias | The USM MAX10 internal weak pull-up. No external pull-up part. |
| Assertion | Level: LOW while any debounced HID key, Shift included, is held (items 9 and 10) |
| Probe | Boundary test point `TP-IU-KEY-ACTIVITY-N` with an adjacent GND probe at the I/U crossing (Entry 9) |
| Pins | 1 HID user I/O and 1 USM user I/O. Both are already in the r3 budgets. |
| Production | No change to any production interface. The production `ENC_ACTIVE_N` is not reused (item 11). |

## 2. Remaining owner clarifications

### A. Round 3 G1 items not yet answered

#### 1. Experiment capacity - BLOCKING

- **Question:** how many keyboard regions and lenses must the board carry?
- **Options:**
  - (a) Three 3x4 keyboard regions, used one at a time. Each has 12 sites: 8 cipher keys, Space,
    Enter and 2 Shift. Add a three-lens bank for each enabled Output option.
  - (b) One 3x4 region plus one three-lens bank (a smaller coupon board).
  - (c) More regions. This sets the outline and connector capacity before any test.
- **Recommendation:** (a). The outline, the region-selection hardware and the HID demand of 75 I/O
  all depend on this answer.
- **Ref:** `poc-capture-readiness-r3.md:429`, section 5.3.

#### 2. Startup experiments - BLOCKING

- **Question:** which startup behaviours must the board be able to test?
- **Options:**
  - (a) DARK/LIT path selection, an independent driver enable for each family, and optional
    ready-gate pads. No external FPGA pull-up parts.
  - (b) As (a), plus external pull-up/pull-down footprints on FPGA pins to force a startup state.
  - (c) One fixed startup state only (dark).
- **Recommendation:** (a). The MAX10 internal pull-up acts before and during configuration (r3,
  Table 17), so the pull-up level and the driver polarity are tested separately.
- **Ref:** `poc-capture-readiness-r3.md:430`.

#### 3. Protocol and native-support exceptions - BLOCKING

- **Question:** may protocol and native configuration nets keep their native polarity and their
  required bias parts, as exceptions to "active-low, no external pull-ups" (Entry 9)?
- **Options:**
  - (a) Yes, as listed exceptions:
    - JTAG TCK/TMS/TDI/TDO;
    - USB D+/D-;
    - the DEC-102 FT232H bridge bias network;
    - pixel and driver data protocols;
    - analog nets;
    - only those MAX10 configuration pull networks that the exact SC documents require.
  - (b) Apply "active-low, no external pull-ups" literally everywhere. The production bridge could
    not then be reproduced, and configuration may become unreliable.
- **Recommendation:** (a). This answer also closes DECISION-CONFIG.
- **Ref:** `poc-capture-readiness-r3.md:431`, `:437`, `:526`.

#### 4. Storage scope - BLOCKING

- **Question:** what does "bulk-cap store" mean for the PoC?
- **Options:**
  - (a) The GRS bank of 5x 10 uF per rail at the entry point, plus a selectable extra capacitor
    bank near the banana inputs.
  - (b) A copy of the Power Module's managed 50 F UPS.
  - (c) The entry bank only.
- **Recommendation:** (a).
- **Ref:** `poc-capture-readiness-r3.md:432`.

#### 5. Dimmer endpoints - BLOCKING

- **Question:** what does "full 0-255" mean for the 555/RV1 dimmer?
- **Options:**
  - (a) 0-255 spans the measured usable PWM duty range of the timer, with an isolated endpoint
    stimulus for tests.
  - (b) A guaranteed literal 0% and 100% duty. This needs extra endpoint-switching hardware: the
    MIC1555 PDF (p.13) discusses only an adjustable 1%-99% duty.
- **Recommendation:** (a).
- **Ref:** `poc-capture-readiness-r3.md:433`; `options-analysis-r3.md:233`.

#### 6. Assembly face - BLOCKING

- **Question:** which face carries the keys, and which carries the hot-swap sockets and south
  LEDs?
- **Options:**
  - (a) Keys on the user face and sockets on the underside. This is a named PoC exception to the
    GRS section 2.2 rule that all parts go on L1, so two-sided assembly is used where needed.
  - (b) Everything on L1. This conflicts with the socket and LED fit.
- **Recommendation:** (a). The module's own mounting face is item 22.
- **Ref:** `poc-capture-readiness-r3.md:434`; `design/Standards/Global_Routing_Spec.md` section 2.2.

#### 7. Production-pin preference with the new module - BLOCKING

- **Question:** Entry 1 asked the PoC to prefer FPGA pins that production leaves unallocated. Does
  that still apply now that the MAX10 sits on a new module with its own connector map?
- **Options:**
  - (a) No. The PoC module pin map is new, and the production MAX II allocations do not constrain
    it. The map is recorded as part of the module design.
  - (b) Yes. Keep the production MAX II signal-to-function mapping wherever possible.
- **Recommendation:** (a). The MAX II TQFP-100 map cannot be carried to E144 anyway
  (`poc-capture-readiness-r3.md` section 5.1).
- **Ref:** DECISION-PINS, `poc-capture-readiness-r3.md:436`.

#### 8. Test stimulus interface - NON-BLOCKING (Morgan default)

- **Question:** how are test stimuli applied?
- **Options:**
  - (a) Owner-provided MAX10 images over JTAG, the physical keys and wake button, and the r3
    bench-test reserve pads.
  - (b) As (a), plus a dedicated stimulus header for a bench signal generator.
- **Recommendation:** (a). This is also the default.
- **Ref:** `poc-capture-readiness-r3.md:527`.

### B. Timeout, activity link and wake (Entry 15)

#### 9. Activity link assertion form - NON-BLOCKING (firmware only)

- **Question:** is the link a level or a pulse?
- **Options:**
  - (a) Level: LOW while any debounced HID key is held.
  - (b) Pulse: a fixed-width LOW for each new press.
  - (c) A toggle on each press.
- **Recommendation:** (a), which is also the default. Every option uses the same single net, so
  the PCB does not change. A level is the easiest to probe and cannot be missed.

#### 10. Which keys count as activity - NON-BLOCKING (firmware only)

- **Question:** should Shift on its own restart the timeout? Shift creates no ENC_DATA event.
  Space, Enter and wake already reach the USM directly, so the USM can count them as activity
  without the link.
- **Options:**
  - (a) The HID asserts the link for every debounced HID key, Shift included. The USM adds Space,
    Enter and wake locally.
  - (b) Only keys that produce ENC_DATA count, as with the production `ENC_ACTIVE_N`, which Shift
    never raises (`squad-replies-q4-q8.md:146-147`).
- **Recommendation:** (a), which is also the default.

#### 11. Dedicated net or reuse of ENC_ACTIVE_N - BLOCKING

- **Question:** the production `KBD_ENC` drives `ENC_ACTIVE_N` LOW only for a debounced printable
  key (`design/Electronics/Encoder_Module/Design_Spec.md:61-62`,
  `design/Electronics/Encoder_Module/Board_Layout.md:184`). Should the activity link be a new
  dedicated net, or this signal?
- **Options:**
  - (a) A dedicated `KEY_ACTIVITY_N` on its own HID pin and its own USM pin. Both are already
    budgeted.
  - (b) Route the HID's `ENC_ACTIVE_N` to the USM, and accept that Shift alone does not count.
  - (c) Both, selected by a link.
- **Recommendation:** (a). Production `ENC_ACTIVE_N` keeps its meaning, and the pin budgets do not
  change.

#### 12. Activity link break and isolation - BLOCKING

- **Question:** should the link have a removable break at the I/U boundary?
- **Options:**
  - (a) Direct copper with no break.
  - (b) A removable link next to the boundary test point. It could be a jumper or a zero-ohm part
    from an existing local family, chosen at G2; no RefDes is assigned here. The timeout can then
    be tested with the link open, and the net isolated while the HID is unpowered.
- **Recommendation:** (b). r3 keeps the timeout experiment disabled by default
  (`poc-capture-readiness-r3.md:152`) and requires isolation against back-power (section 5.3).

#### 13. Wake path ownership - NON-BLOCKING (Morgan default)

- **Question:** Entry 15 settles that wake is a USM key press with no ENC_DATA. Does it stay
  USM-local?
- **Options:**
  - (a) USM-local only: tactile switch, RC plus NL27WZ14 two-inversion debounce, and `WAKE_RAW` and
    `WAKE_N` on 2 USM pins. No connection to the HID or the activity link.
  - (b) Also fan the wake signal out to the HID.
- **Recommendation:** (a), which is also the default. The USM drives the themes, so only the USM
  needs the wake signal.

#### 14. Timeout firmware settings - NON-BLOCKING (firmware only)

- **Question:** what are the timeout duration, dim or off, and dim level, and is the timeout
  enabled in the baseline image?
- **Options:**
  - (a) Disabled in the baseline image. Owner test images set the duration and dim-or-off. Dim, not
    off, is the default mode (Entry 5).
  - (b) Enabled in the baseline image.
- **Recommendation:** (a), which is also the default. Settings change via the JTAG image, with no
  timeout DIP switch or jumper. This has no effect on the PCB.

### C. The MAX10 Encoder_Module board

#### 15. Connector family and pitch - BLOCKING (top priority)

- **Conflict:** production uses three Hirose DF40C 0.4 mm plugs:
  - J1 `DF40C-90DP-0.4V(51)`, 90-pin, on the left edge;
  - J2 `DF40C-24DP-0.4V(51)`, 24-pin, bottom-right;
  - J3 `DF40C-10DP-0.4V(51)`, 10-pin power, top-right.

  Sources: `design/Electronics/Encoder_Module/Design_Spec.md:84` (DR-ENC-03), `:254-256`
  (placement), `:268-270` (BOM); `design/Electronics/Encoder_Module/Board_Layout.md:16`, `:21-22`.
  Entry 15 asks for "Samtec connectors with the GND bar".
- **Options (families already in the repo):**
  - (a) Samtec QTS/QSS (Q Strip), 0.635 mm pitch, with a centre ground blade. This is the only
    repo family with a GND bar.
    - Used at `design/Electronics/Controller/Board_Layout.md:87-89`: J5, QSS-025/QTS-025,
      "2 center-GND-bar (1/row) + 24 usable pins/row".
    - Used at `design/Electronics/Stack-Output/Board_Layout.md:46`: "center GND bar at
      column 13 (pins 25/26)".
    - Pitch: `Samtec-qss-qts-product-specification.md:126`. Positions -025/-050/-075 per row:
      `Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md:121-122`. Current rating 1.3 A:
      `Samtec-qss-qts-product-specification.md:138`.
  - (b) Samtec ERM8/ERF8 (Edge Rate), 0.8 mm pitch, no ground bar.
    - Used on the Rotor and Stack boards (`design/Electronics/Rotor/Board_Layout.md:70-72`).
    - Pitch: `erm8-erf8-product-spec.md:121-122`. Current rating 2.2 A: `:132`.
    - All GND would be ordinary pins.
  - (c) Keep Hirose DF40C 0.4 mm, as in production. This contradicts Entry 15.
- **Recommendation:** (a), with the QTS terminal on the module and the QSS socket on the carrier
  (item 22).

#### 16. Meaning of "GND bar along the top edge" and the separation rules - BLOCKING

- **Question:** which reading do you intend?
- **Options for the GND bar:**
  - (a) A QTS/QSS connector along the module's top edge. Its GND bar is the connector's own centre
    ground blade, running its full length between the two pin rows
    (`design/Electronics/Controller/Board_Layout.md:89-92`). All module connectors use the same
    family.
  - (b) Only the top connector is a GND-bar type. The side and bottom connectors use another
    family.
- **Options for the separation rules**, reading a side connector as running vertically:
  - (c) Along each long pin row, at most 2 adjacent user I/O and then a GND pin (G S S G). Pairs
    run along a row, which is how Samtec characterises QTS/QSS pairs
    (`Samtec-hsc-report_qts-qss-05mm.md:520-528`). The "row of GND" between clocks and I/O is one
    full connector position (both pins) of GND.
  - (d) Every other connector position is GND, with vertical pairs across the blade. About half
    the pins are then signals.
- **Recommendation:** (a) and (c).

#### 17. Connector count and placement - BLOCKING

- **Question:** how many module connectors are there, and where?
- **Options:**
  - (a) Four connectors:
    - top: power, JTAG, configuration and the 2 I/O;
    - left and right sides: clocks at the topmost positions, then a GND position, then I/O;
    - bottom: I/O only.
  - (b) Three connectors: top plus two sides, with no bottom connector.
  - (c) Top plus one side plus bottom.
- **Recommendation:** (a), which is how Entry 15 reads. Morgan can set the positions per row
  (-025, -050 or -075) from the I/O count once items 15, 24 and 30 close.

#### 18. Top connector contents - BLOCKING

- **Question:** what exactly goes on the top (GND-bar) connector?
- **Options:**
  - (a) Put all of the following on the top connector:
    - several 3V3_ENIG pins with an equal number of GND pins (count from the item 30 power data);
    - JTAG TCK/TMS/TDI/TDO;
    - the reset `CPLD_RESET_N` to the device clear pin, as production `DEV_CLRN`;
    - the native configuration and status pins that need host access. Per the local SA reference:
      nCONFIG, nSTATUS, CONF_DONE and JTAGEN. The exact set comes from the SC documents;
    - the 2 future-I2C user I/O.
  - (b) Only power, the four JTAG pins and the 2 I/O. Reset and all configuration pins are
    strapped on the module.
- **Recommendation:** (a). On the PoC, configuration access maps to the r3 `USM_CONFIG_ACCESS` and
  `HID_CONFIG_ACCESS` sets (`poc-capture-readiness-r3.md:83-84`). The 2 I2C I/O are NC on the
  PoC. I2C pull-ups belong on the host, not on the module.

#### 19. Clock source and clock pins - BLOCKING

- **Question:** where do clocks come from, and which clock pins does the module expose?
- **Options for the source:**
  - (a) No oscillator on the module. All clocks come from the host through the side-connector
    clock pins. This matches "FPGA with passives only". It also gives production GCLK0 a pin: GCLK0
    is fed by the carrier 555, but no J2 pin carries it, and J1/J3 carry only plain-bits, GND and
    power (`design/Electronics/Encoder_Module/Board_Layout.md:129-131`).
  - (b) An oscillator site on the module (an active part, not a passive).
  - (c) Rely on a MAX10 internal oscillator. Local text does not confirm this (group D).
- **Options for the pins:**
  - (d) Expose all four dedicated clock inputs as pairs (8 pins). In the local SA reference only
    (`.copilot/discussions/max-10-fpga-details/EPT_10m04_AF_S2_V4_Schematic.pdf` p.3):
    - CLK0 and CLK1 are on the left side (pins 26-29, names `DIFFIO_RX_L*`);
    - CLK2 and CLK3 are on the right side (pins 88-91, names `DIFFIO_RX_R*`).

    That suits a left and a right side connector.
  - (e) Expose only the positive clock pins (4 pins).
- **Recommendation:** (a) and (d), pending SC confirmation (item 30). On the PoC, the USM timer
  PWM goes to one USM clock pin. The HID gets no external clock unless a test needs one.

#### 20. Supply, VCCIO and bulk capacitors - NON-BLOCKING (Morgan default)

- **Question:** how is the single-supply SC device powered?
- **Options:**
  - (a) The core supply and every VCCIO bank run from 3V3_ENIG on the top connector. VCCA
    filtering and all bypass parts sit on the module, plus the GRS 5x 10 uF entry bank, as
    production C9-C13.
  - (b) Bring each bank's VCCIO out to connector pins so a host can set bank voltages.
- **Recommendation:** (a), which is also the default. The system is 3.3 V only: r3 cites
  single-supply 3.135-3.465 V from Table 6. Entry 15 also puts all bypass parts on the module. The
  exact VCCA filter and bypass count come from the SC documents (item 30).

#### 21. JTAG/configuration pulls, TDO resistor and status LED - NON-BLOCKING (Morgan default)

- **Question:** where do the bias parts and the status LED go?
- **Options:**
  - (a) On the module:
    - the JTAG and configuration bias resistors that the SC documents require;
    - a TDO series resistor near the device, as production R6;
    - the production status LED D1 with R1, driven active-low by one user I/O
      (`design/Electronics/Encoder_Module/Design_Spec.md:228-235`).
  - (b) Pulls on the host, and no LED.
- **Recommendation:** (a), which is also the default. It uses existing production part classes and
  no new MPN. The SC data decides whether the MAX II 10 kOhm pull set carries over; it is not
  copied blindly.

#### 22. Module mechanics: outline, holes, mounting face, stack height and gender - BLOCKING

- **Question:** how is the module built and mounted?
- **Options:**
  - (a) All of the following:
    - Rectangular outline, sized by Morgan from the connector lengths.
    - MH1-MH4 M3 holes in GRS Pattern A, as DR-ENC-05
      (`design/Electronics/Encoder_Module/Design_Spec.md:86`). These also give Samtec's
      recommended board-to-board standoffs (`Samtec-qss-qts-product-specification.md:385`).
    - A single-sided module (`Design_Spec.md:12`) mounted parts-side down, so the mated stack
      height must clear the tallest module part.
    - The QTS terminal on the module and the QSS socket on the carrier, mirroring production
      plugs on the module (`Design_Spec.md:84`, `:203-214`).
    - Stack height from the QTS lead styles: 5, 8, 11, 16, 19 or 22 mm
      (`Samtec-qss-qts-product-specification.md:388-397`).
  - (b) As (a), but parts-side up, with the connectors on L4 (two-sided module assembly).
  - (c) A fixed outline from the owner.
- **Recommendation:** (a). On the PoC carrier, the module's hole pads stay unconnected, so no
  extra GND to GND_CHASSIS bond is made (GRS section 5). Morgan can default the stack height to
  the lowest QTS lead style that clears the module parts, once the part heights are known
  (item 30).

#### 23. Six-role universality - BLOCKING

- **Question:** must the module still be able to serve all six production roles (`KBD_ENC`,
  `LBD_DEC`, `PLG_PASS1_DEC/ENC`, `PLG_PASS2_DEC/ENC`;
  `design/Electronics/Encoder_Module/Design_Spec.md:20-25`)?
- **Options:**
  - (a) Yes. Expose at least the production logical budget plus JTAG and reset
    (`design/Electronics/Encoder_Module/Board_Layout.md:187-188`):
    - 64 plain-bits;
    - 6 cypher-bits;
    - `ENC_ACTIVE_N`.

    The status LED is on the module. One module design can then later replace the MAX II module.
  - (b) No. A PoC-only module, sized for the PoC; the production module is designed later.
- **Recommendation:** (a). It fits the "reusable interconnect" intent and costs only connector
  positions.

#### 24. Module I/O exposure versus PoC demand - BLOCKING

- **Question:** how many user I/O must the module expose, and what happens if the E144 falls
  short?
- **Options:**
  - (a) Expose every SC E144 user I/O that JTAG, configuration or clock functions do not use. The
    PoC carriers connect only what they need (Entry 15 NC rule).
  - (b) Expose a fixed count, for example the 71 production signals plus the 2 I2C pins.
- **If the count falls short** of the HID demand (75, provisional): first reduce demand by reusing
  Input profiles or using external logic (r3 section 5.3). Do not move Input functions to
  Output-facing pins.
- **Recommendation:** (a). The count cannot be checked until the item 30 data arrives.

#### 25. How the PoC hosts the modules - BLOCKING

- **Question:** which PoC MAX10s go on modules?
- **Options:**
  - (a) Two identical modules: one for the USM stand-in and one for the shared HID.
  - (b) The HID on a module, with the USM MAX10 soldered directly to the PoC board.
  - (c) Both soldered down, with the module built and tested separately.
- **Recommendation:** (a). One design serves two sites, and the JTAG chain order stays J to U to
  HID (r3 section 4). The USM uses about 23 module pins; the rest are NC.

#### 26. HID module orientation and the Output/Input pin split - BLOCKING

- **Question:** r3 maps the shared HID's top-facing pins to Output and its bottom-facing pins to
  Input (`options-analysis-r3.md` section 4; Entries 9 and 10). On the module, the top connector
  carries power and JTAG, so a literal top/bottom split no longer works. Which mapping applies?
- **Options:**
  - (a) Turn the HID module 90 degrees clockwise on the O/I boundary:
    - the top connector (power/JTAG) faces the U/P/J side to the right;
    - the left side connector faces Output (24 pins);
    - the right side connector faces Input;
    - the bottom connector faces the left board edge and takes the Input overflow (Input demand
      is 48).
  - (b) No rotation. The top connector faces Output but carries no Output I/O, so Output signals
    route round from a side connector.
  - (c) Another orientation chosen by the owner.
- **Recommendation:** (a). It keeps the accepted floorplan and puts power/JTAG nearest the
  far-right strip. "Output-facing / Input-facing connector" replaces "top/bottom pins". The
  no-sharing rule between O and I functions still applies.

#### 27. Production documents and DEC timing - NON-BLOCKING

- **Question:** when do the production Encoder_Module documents and its carriers change? The
  carriers are Cypher J7-J18 and Cypher-Input J1-J3
  (`design/Electronics/Encoder_Module/Design_Spec.md:203-214`).
- **Options:**
  - (a) At PoC close-out. For now, the PoC module is documented as a PoC deviation. After test,
    production adoption (MAX10, the Samtec interface and carrier receptacles) gets its own DEC (next
    free number, currently DEC-110) and design-file updates.
  - (b) Now. Raise the DEC and update the production documents before PoC capture.
- **Recommendation:** (a). The production DF40C documents stay as they are until then. This matches
  the deferred MAX10 production replacement (`README.md:60-61`).

#### 28. Production device versus PoC device - NON-BLOCKING

- **Question:** `design/Standards/Certification_Evidence.md:604` names "Intel MAX 10
  10M02SCE144C8G" as the preferred MAX II successor, but the PoC uses `10M04SCE144I7G` (owner).
  Must the module footprint and pin map work for both?
- **Options:**
  - (a) Yes. Design the module so other SC densities in the same E144 package fit, checked against
    the SC pinout documents.
  - (b) The PoC device only.
- **Recommendation:** (a), if the SC documents show a common E144 pinout. Otherwise, record the
  difference. No MPN change is proposed.

#### 29. Where the module work is tracked - NON-BLOCKING

- **Question:** where is the module design recorded?
- **Options:**
  - (a) This discussion keeps the PoC carrier use. A new discussion folder holds the reusable MAX10
    Encoder_Module (pin map, connectors, DEC preparation) and is linked to the deferred
    `cpld-production-replacement` todo.
  - (b) Everything stays in this discussion.
- **Recommendation:** (a). The module outlives this PoC.

### D. G2 data still needed

#### 30. MAX10 `10M04SCE144I7G` device documents - BLOCKING (highest priority)

- **Needed:**
  - The SC E144 pinout: function, bank and side of each pin; the dedicated clock, JTAG and
    configuration pins; VCC_ONE/VCCIO/VCCA/GND; and the exposed pad.
  - The user I/O count.
  - The pin-connection guidelines.
  - Power guidance: VCCA filtering and power ramp.
  - Configuration guidance: JTAGEN, nCONFIG, nSTATUS, CONF_DONE, BOOT_SEL, DEV_CLRN, and handling
    of unused pins.
  - The package drawing, including the height (for item 22).
- **Checked locally:**
  - `design/Datasheets`: no MAX10 file.
  - `.copilot/discussions/max-10-fpga-details/Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf`: 75
    pages, image only, no text layer. r3 used it for its electrical tables; no E144 pin table was
    found in it.
  - `EPT_10m04_AF_S2_V4_Schematic.pdf`, `MAX_FPGA_DEV_SYS_DS_V44.pdf` and
    `MAX_STDAN_FPGA_DEV_SYS_UM_V49.pdf`: all cover the 10M04SA, not the SC.
- **Options:**
  - (a) The owner supplies the Intel SC/E144 pinout and the pin-connection, power and
    configuration guides as local files.
  - (b) Proceed from the SA reference. This is not acceptable for capture
    (`poc-capture-readiness-r3.md:319`).
- **Recommendation:** (a).

#### 31. Samtec data for the chosen family - BLOCKING (after item 15)

- **Present locally:**
  - QTS/QSS vertical and right-angle drawings;
  - the product specification (rating, stack heights);
  - the 5 mm high-speed report;
  - the right-angle characterisation, power and qualification reports;
  - the mated document;
  - ERM8/ERF8 drawings, specification and qualification report.
- **Missing:**
  - A recommended PCB land pattern for the chosen vertical lead style and position count. A text
    search of the local drawings found none; the specification refers to Samtec's web prints
    (`Samtec-qss-qts-product-specification.md:133`).
  - Power derating data for the vertical (not right-angle) parts.
  - Library symbol, footprint and 3D status. This was not checked in this pass.
- **Options:**
  - (a) The owner supplies the footprint drawings for the chosen family and lead style.
  - (b) Sam derives the land pattern from the drawing dimensions.
- **Recommendation:** (a).

#### 32. Clock source data - NON-BLOCKING

- **Needed only if item 19 picks (b) or (c):** a local datasheet for an oscillator candidate, or
  the SC internal-oscillator documentation.
- **Options:** (a) not needed, as in the item 19 recommendation; (b) the owner supplies the data.
- **Recommendation:** (a), which is also the default.

#### 33. Carried-over r3 G2 data - BLOCKING for the related option circuits

- **Needed** (`poc-capture-readiness-r3.md:519-527`):
  - switch, keycap and plate data, and the south-LED mechanics;
  - plain and pixel emitter data;
  - lens and diffuser data;
  - driver candidates;
  - power and storage candidates;
  - bench access and instruments, including the USB bench connector.
- **Options:**
  - (a) The owner supplies each item.
  - (b) Approve unpopulated patch areas where data is missing (r3 rule, `:523`).
- **Recommendation:** (a) where the data is available, and (b) for drivers with no local data.

## 3. Recommended answer set

Reply "accept recommendations except N" to adopt every row below except item N.

| Item | Recommended answer |
| :--- | :--- |
| 1 | Three 3x4 regions plus a three-lens bank per enabled Output option |
| 2 | DARK/LIT path, per-family enable, ready pads; no external FPGA pull-ups |
| 3 | Keep the protocol, DEC-102 bridge and SC-required configuration bias as listed exceptions |
| 4 | GRS entry bank plus a selectable extra capacitor bank; not the 50 F UPS |
| 5 | 0-255 spans the measured usable duty; isolated endpoint stimulus |
| 6 | Keys on the user face, sockets on the underside (named PoC exception) |
| 7 | The new module pin map is not constrained by the production MAX II allocation |
| 8 | Images over JTAG, physical keys and wake, reserve pads; no stimulus header |
| 9 | Level: LOW while any debounced HID key is held |
| 10 | Every HID key, Shift included; USM adds Space, Enter and wake locally |
| 11 | Dedicated `KEY_ACTIVITY_N`; production `ENC_ACTIVE_N` not reused |
| 12 | Removable link next to `TP-IU-KEY-ACTIVITY-N` |
| 13 | Wake stays USM-local |
| 14 | Timeout disabled in the baseline image; dim-not-off; set via test images |
| 15 | Samtec QTS (module) / QSS (carrier), 0.635 mm, centre ground blade |
| 16 | GND bar = connector centre blade, same family everywhere; G S S G along rows; a GND position between clocks and I/O |
| 17 | Four connectors: top, left, right, bottom |
| 18 | Top: 3V3_ENIG/GND, JTAG, reset, SC-required configuration/status pins, 2 I2C I/O (host pull-ups) |
| 19 | No module oscillator; all four clock pairs on the side connectors |
| 20 | All supplies on 3V3_ENIG; VCCA filter, bypass and entry bank on the module |
| 21 | Pulls, TDO resistor and status LED on the module |
| 22 | Pattern A holes, parts-side down, QTS on the module, lowest stack height that clears the parts |
| 23 | Keep six-role universality (71 production signals plus JTAG/reset) |
| 24 | Expose every available user I/O; the PoC connects only what it needs |
| 25 | Two identical modules (USM and HID) |
| 26 | Rotate the HID module 90 degrees clockwise: left faces Output, right and bottom face Input |
| 27 | Production documents and DEC at PoC close-out |
| 28 | Keep the module compatible with other E144 SC densities if the pinout allows |
| 29 | New discussion for the reusable module, linked to `cpld-production-replacement` |
| 30 | Owner supplies the SC/E144 pinout and guides |
| 31 | Owner supplies the Samtec footprint drawings for the chosen parts |
| 32 | No oscillator data needed |
| 33 | Owner supplies the r3 section 11 data; unpopulated patches where no data exists |

## 4. Local sources checked (read-only)

- `.copilot/discussions/keyboard-led-poc-discussion/`: `README.md`, `owner-input-log.md`
  (Entries 1-15), `options-analysis-r3.md`, `poc-capture-readiness-r3.md`,
  `squad-replies-q4-q8.md`.
- `design/Electronics/Encoder_Module/Design_Spec.md` and `Board_Layout.md`.
- `design/Electronics/Controller/Board_Layout.md` (J5), `design/Electronics/Stack-Output/Board_Layout.md`
  (QTS map), `design/Electronics/Rotor/Board_Layout.md` (ERM8/ERF8).
- `design/Standards/Global_Routing_Spec.md` sections 2.2, 2.3.1, 3, 4, 4.3 and 5;
  `design/Standards/Certification_Evidence.md:604`.
- `design/Datasheets`: Samtec QTS/QSS drawings, product specification and reports; ERM8/ERF8
  drawings and specification; Hirose DF40 catalogue (no MAX10 file present).
- `.copilot/discussions/max-10-fpga-details/`: the family datasheet PDF and the EPT 10M04SA
  documents (not edited).
