# Keyboard Key and LED Backlight PoC Discussion

**Status:** PoC Round 9 discussion proposal **ready for owner review**, applying Entries 30-36.
Module Round 5 remains unchanged and ready for owner review; prior coordinator checks covered R5/R8.
The keyboard layout template is separately **owner-accepted** in Entry 38.
No capture, layout or manufacturing authorization.
**Last Updated:** 2026-12-07

**Tracking todo:** `cypher-input-led-independent-rgb-pwm-review` (in progress)
**Started:** 2026-11-24

This discussion tracks the long-lived work to select the keyboard key-switch configuration and the
LED backlight implementation for Cypher-Input (and Cypher-Output lenses), via a dedicated PoC
board. It is the single place to record decisions, open questions, and test results through to
conclusion, so they can be folded back into the design once PoC testing completes.

## Files

| File | Content |
| :--- | :--- |
| `README.md` | Scope, requirements, decision log, open questions, status (this file) |
| [poc-capture-readiness-r9.md](poc-capture-readiness-r9.md) | **Current:** R8 retained with Entries 30-36 applied: actual Space/Enter/Shift geometry, selected two-outer-switch Enter, current caps/no stabilizers, 18.25 mm KLE conversion and separate >=1 mm physical gap; unchanged module R5 pairing |
| [clarifications-r9.md](clarifications-r9.md) | **Current:** PH-1 answered, closed facts, remaining source/stock questions, separate engineering/verification gates and received KLE fold-in |
| [Module Round 5](../max10-encoder-module-discussion/module-pinout-proposal-r5.md) | Coordinated current module proposal and unchanged pin maps; four-page drawing in that folder |
| `options-analysis-r1.md` | Round 1 options analysis and PoC concept (Morgan, 2026-11-24) |
| `options-analysis-r2.md` | Round 2 PoC proposal integrating the completed owner answers and local MAX10 datasheet review (Morgan, 2026-11-27); superseded by Round 3 where they differ |
| `options-analysis-r3.md` | Round 3 historical concept / option-family definitions: partitioned board, option families, colour and mux model, USM, power/JTAG, test plan and gates (Morgan, 2026-11-27) |
| `poc-capture-readiness-r3.md` | Round 3 capture/layout data package: traceability, net and jumper indexes, test points, pin budgets, readiness matrix, decision register and owner data list (Morgan, 2026-11-27) |
| `owner-input-log.md` | Product owner's staged context, answers and review feedback (Entries 1-40) |
| [KEM_T2076_T52X-530_Datasheet.md](KEM_T2076_T52X-530_Datasheet.md#gap-filled-from-pdf) | Entries 39/40 capacitor PDF gap fill; T520 history/NRND and T521 recommendation, exact rows, colour check and temperature-dependent derating |
| [S16NPC-datasheet_FCR7350.md](S16NPC-datasheet_FCR7350.md#gap-filled-from-pdf) | Entry 39 CLIFF socket PDF conversion and page-cited drawing/rating gap fill; mounting unknowns identified |
| [enigma-ng-keyboard.json](enigma-ng-keyboard.json) | Owner's rough Keyboard Layout Editor layout (Entry 31); nominal units/presets, not qualified mounting dimensions |
| [enigma-ng-keyboard.png](enigma-ng-keyboard.png) | Owner's rendering of the supplied KLE layout; unchanged visual reference for later fold-in |
| [enigma-ng-keyboard-clearance-preview.json](enigma-ng-keyboard-clearance-preview.json) | **Owner-accepted keyboard layout template** (Entry 38); measured widths, 18.25 mm body unit, nominal gaps and Entry 37 alignment; not manufacturing-qualified |
| [enigma-ng-keyboard-clearance-preview.png](enigma-ng-keyboard-clearance-preview.png) | Owner-supplied PNG render of the accepted template, received with Entry 38 |
| [enigma-ng-keyboard-clearance-preview.svg](enigma-ng-keyboard-clearance-preview.svg) | Owner-supplied SVG render of the accepted template, received with Entry 38 |
| `clarifications-r3.md` | Remaining Round 3 owner clarifications after Entry 15 (33 numbered items with options, recommendations and a recommended answer set), including the MAX10 Encoder_Module board questions (Morgan, 2026-11-30) |
| `squad-replies-q4-q8.md` | Morgan's replies to the owner's requests on Q4 (theme-colour delivery options) and Q8 (key state explained), with flagged conflicts |
| `poc-capture-readiness-r4.md` | Round 4 capture/layout data package applying Entries 16-18: two identical Encoder_Modules, bias headers, GRS star bank, L1 assembly face, BOM mapping (Morgan, 2026-11-30); superseded by Round 5 where they differ |
| `clarifications-r4.md` | Round 4 elaborations (timeout and activity link, bias header, star bank, assembly face, Samtec files, BOM mapping) and every still-open item in full, with options, recommendations and an answer set (Morgan, 2026-11-30); answered by Entry 19 |
| `poc-capture-readiness-r5.md` | Round 5 capture/layout data package applying Entry 19: expander-selected 16-site lens field, code header, two THT bar displays, three per-key LED mounting columns, damping leg, USB-C, ID straps, replay links, pin budgets HID 88 / USM 22 of 92 (Morgan, 2026-11-30); superseded by Round 6 where they differ |
| `clarifications-r5.md` | Round 5 answers to Entry 19 (bulk caps and tantalum, USB roles, KiCad key-site check, bias-header set, L1/L4, `ENC_ACTIVE_N`, lens topology, displays, ID straps, pin budget), closure table, and open items R5-1 to R5-3 with defaults (Morgan, 2026-11-30); answered by Entry 20 |
| `poc-capture-readiness-r6.md` | Round 6 capture/layout data package applying Entries 20-21: Micro-B programmer port, all-ceramic damping leg (no electrolytic), 95 pull-select headers on every brought-out module user I/O, JTAG split termination (TCK 0 ohm + module RC fitted, TMS 33 ohm), no configuration contacts, FPGA-up module fit with HID 88 / USM 22 of 90 (2 spare) (Morgan, 2026-12-01); superseded by Round 7 where they differ |
| `clarifications-r6.md` | Round 6 open items R6-1, R6-2 and owner action OA-1 (Morgan, 2026-12-01); answered by Entry 22 |
| `poc-capture-readiness-r7.md` | Historical Round 7 package, superseded by R8 applying Entry 22: Micro-B `USB3076-30-A` approved with supplier PNs; OA-1 provisional switch geometry from the owner's drawing (R5.5.1); polymer tantalum classification and damping-leg target spec, position B not fitted until the part is named (R5.6); JTAG matched to module Round 4 (TCK 68 ohm + 100 pF, TDO 22 ohm on the module); carrier guide posts J1/J4 only (R8.3) (Morgan, 2026-12-01); supersedes Round 6 where they differ |
| `clarifications-r7.md` | Historical Round 7 open item R7-1 (KO-CAP T520 part to fit at damping position B), the OA-1 drawing-to-footprint mapping with the caliper checks still needed, and the complete outstanding list before TEMPEST (Morgan, 2026-12-01) |
| [poc-capture-readiness-r8.md](poc-capture-readiness-r8.md) | Historical Round 8: Entries 23-29, equal-value centre-KO-CAP star, lab stability scope, parallel contacts, one-input debounce/manual plan and module R5 pairing; superseded by R9 where Entries 30-35 differ |
| [clarifications-r8.md](clarifications-r8.md) | Historical Round 8 open items before Space/Enter measurements, KLE receipt and later keycap decisions; use CL9 for current questions |
| `cherry-mx-exact-dimensions-with-smd.webp` | Owner-supplied MX switch dimension drawing (Entry 22, OA-1); historical drawing source; sample caliper check closed in Entry 25 |
| `XVX-Keycaps-Page` | Owner-saved XVX Seaweed keycap product page and assets (Entry 28); product specifications and nominal Shift U sizes, but no verified wide-key mounting-socket dimensions |

## Nominal Clearance Preview

**Owner-accepted layout template, Entry 38:** use
`enigma-ng-keyboard-clearance-preview.json` as the keyboard-layout reference for subsequent
design work. Its filename is retained; the original JSON/PNG remain historical source inputs.
The matching owner-supplied PNG/SVG are visual references, not dimensioned manufacturing drawings.
Acceptance settles the layout template, not physical qualification or schematic/PCB authorization.

Import [enigma-ng-keyboard-clearance-preview.json](enigma-ng-keyboard-clearance-preview.json)
as KLE raw data to visualize the alternative and generate reference PNG/SVG files. The original
JSON and PNG are preserved byte-for-byte. Entry 36's Shift measurements are applied to this
separate preview and current R9/CL9. Entry 37 changes only the preview alignment and removes
the obsolete indicator; R9/CL9 are untouched by that follow-up. No new round or image is generated.

- **Unit and cap sizes:** for this preview only, 1U represents an 18.25 mm nominal body dimension,
  not a switch pitch. Normal caps are 1 x 1; all 1U-deep caps use 18.25 mm nominal depth,
  including Space/Enter. Their earlier measured depths (18.32/18.2 mm) remain recorded in the
  owner log and R9, not overwritten. The explicit 2U-tall keypad + remains 36.5 mm deep.
- **Measured widths:** Space uses 118.0/18.25 = 6.465753425U and Enter
  42.0/18.25 = 2.301369864U, rounded outward to nine decimal places. Normal and other multi-unit
  cap dimensions are not enlarged to create gaps. Entry 36 supplies left Shift 23.0 mm
  (1.260273973U) and right Shift 32.5 mm (1.780821918U), likewise outward-rounded, each with
  ONE centred switch socket. Original-source 1.25U/2U Shift widths remain unchanged in the
  original JSON, not in this measured-width preview. Keypad 0 2U and the tall + remain
  provisional source-unit dimensions, not measured envelopes.
- **Placement method:** initial top-left coordinates use 1.055 times the decoded source X/Y,
  with cap dimensions treated separately. Entry 37 then moves only the third-row alphabetic
  block (left Shift through right Shift, nine keys) right by 0.26375U = 4.8134375 mm.
  Left Shift and Q now share X = 0.26375U; the block's internal spacing is unchanged.
  Serialize using the actual widths: the offset before Z stays 0.058476027U and the compensating
  offset before keypad 1 is 0.592928082U. Keypad 1/2/3, the tall + and every other row stay fixed.
  After decal removal, keypad 0's relative offset is 2.604380136U, preserving its decoded
  position at (12.39625, 3.165) U.
  Adjacent normal caps have 1.055U = 19.25375 mm centre spacing and a separate
  0.055U = 1.00375 mm nominal edge gap. This is not a wholesale scaling of cap dimensions;
  measured wide caps and the tall + are checked using their own rectangles.
- **Preserved content:** four rows, exactly 42 physical keys including both measured Shift caps,
  with labels/order, colours and inherited styling/profiles preserved; **zero decals**.
  Entry 37 removes only the old dedicated shifted-status LED's icon/text indicator because the
  current design uses four theme colours. Keypad 0 explicitly retains `sm: "cherry"`, black text,
  alignment 7 and font 3; its inherited `f2`-then-`f` font-state sequence is preserved in separate
  property objects without an intervening decal. Editor presets remain source context, not component approval.
- **Validation:** independent decoding of the saved JSON checks all 861 physical-cap pairs,
  including diagonals and the multi-row +. Minimum nominal rectangle clearance is 1.00375 mm
  (for example Q-W, Q-A and 6-+); Space-Enter is about 2.33593749 mm. Nine-decimal outward width
  rounding does not reduce the minimum below 1 mm. Left Shift-Z is 1.06718749275 mm;
  M-right Shift is 1.00375 mm; right Shift-keypad 1 is 10.82093749650 mm.
- **Limits:** nominal visualization only, not qualified part/placement/motion tolerances, a final
  pitch or a footprint generator. The 0.00375 mm excess is a numeric margin, not a manufacturing
  allowance. KLE's bevel/render padding is not dimensional evidence. Actual socket offsets,
  selected two-outer-switch Enter wiring and mechanical/LED fit remain separate R9 data/gates.

## Scope (product owner, 2026-11-24)

1. Determine the best configuration for Kailh and Cherry-MX keyboard keys.
2. Determine how best to implement the keyboard backlight so the current is reduced to a
   manageable level - the full Enigma device may run from a battery.
3. Addressable "pixel" LEDs are attractive (themes/colour styles across the keyboard, future
   lighting driven by the USM 4-colour theme) but may be too costly in power. Explore all possible
   alternatives that give the best future options while keeping power as low as possible.
4. Design a PoC board implementing all options, with debugging tabs, so each option can be tested
   and a selection made.
5. The PoC board includes a MAX10, also used as a test board for programming a MAX10 via JTAG.
6. Current phase: options and basic design ideas only. **No schematic capture or PCB layout until
   the product owner confirms the PoC design.**

## Constraints carried forward

- USM role and USM/HID connector pin maps are approved and definitive (not reopened here).
- For the PoC, use all four styles: Colour1 normal baseline, Colour2 pressed, Colour3 shifted
  baseline, Colour4 shifted + pressed. This does not update production design documents.
- Owner's proposed theme path is a 555/RV1 PWM input to a USM MAX10 and four RGB triplets
  (12 PWM signals) to each HID. Two theme-pair muxes and per-key selection are PoC concepts;
  final signal definitions and production pin allocations remain open until testing and close-out.
- The PoC uses two MAX10 devices: a USM stand-in followed by one device combining the
  Cypher-Input and Cypher-Output logic. It does not replace the production JTAG topology.
- Nominal 5 V banana input and locally generated stable `3V3_ENIG`; use the production
  self-powered Cypher JTAG circuit, with USB as the PC data connection.
- Cherry-MX LED orientation is south/bottom edge for the owner's keycap light path. Individual-switch
  measurements are complete (Entry 25); Space/Enter geometry is recorded (Entries 30-33), and
  Shift widths/centred sockets are supplied (Entry 36, PH-1 answered). Actual cap/LED fit remains unqualified.
- Battery/default illumination is dim but not off. Timeout-to-dim or explicitly armed off is
  only an optional PoC experiment, disabled by default.
- Existing analog LED drive on Cypher-Input/Cypher-Output stays the default circuit until this
  discussion concludes.
- `Power_Budgets.md` LED figures stay as the ceiling until a final option is chosen.
- Existing I2C bus allocation and colour-store address `0x39` are provisional; the PoC does not
  rely on I2C to program its themes. Revisit at close-out if needed.
- LED mounting face (top hand-solder vs rear SMT) is undecided until the option is chosen.
- MAX10 production-replacement discussion (`cpld-production-replacement`) is deferred until after
  this PoC and the LED decision.
- Round 2 feedback (Entries 9-14 in `owner-input-log.md`) added these board rules:
  - **Partition:** Output lens options top-left, Input keyboard options bottom-left, USM on the
    right, and power plus JTAG in a far-right strip. The shared HID MAX10 sits on the
    Output/Input boundary (top pins to Output, bottom pins to Input). Only real shared signals
    cross a section boundary. Every crossing trace gets a test point, with GND and rail probes
    at every boundary.
  - **Signals:** Application signals are active-low using the MAX10 internal weak pull-up. A
    jumper selects whether LEDs start lit or dark at power-up, so both can be experienced.
  - **Theme selection:** Each HID section makes its own selection from the 12 USM theme signals;
    the USM never decides "shifted". All Shift keys are one logical modifier using C1 and C4 only.
  - **Keys:** Every ordinary key (letters, digits, `+`, `/`, Space, Enter) uses the same
    normal/shifted/pressed mapping. Invalid-with-Shift handling is firmware and buzzer, outside
    the board. The wake key is an unlit tactile button with hardware debounce, wired to a USM
    MAX10 pin.
  - **Dimmer:** Full 0-255 range, with large replaceable tuning pads. The 15%-70% range is only
    a hypothesis to test.
  - **Scope:** `ENC_DATA` coding and the character table are out of scope for the board; the HID
    sections only need the right colour on the right key or lens.
- No schematic capture, PCB layout, BOM changes, production pin-map changes, or component
  approvals until Izzy approves the PoC concept and separately authorizes the next phase.

## Reference material

- **MAX10 datasheets and development-kit material** (product owner, 2026-11-24): already
  downloaded to `.copilot/discussions/max-10-fpga-details/` (e.g. `MAX_FPGA_DEV_SYS_DS_V44.pdf`,
  `MAX_STDAN_FPGA_DEV_SYS_UM_V49.pdf`, `EPT_10m04_AF_S2_V4_Schematic.pdf`). Morgan reviewed the
  local MAX10 family datasheet (`Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf`, an image-only
  PDF) and the reference schematic, which covers the 10M04SA rather than the SC. Round 3 treats
  the family datasheet as controlling. The exact `10M04SCE144I7G` pinout was supplied later
  (Entry 16); the pin-connection, configuration and power documents are still missing (see below).
- **MAX10 markdown datasheet** (Morgan, 2026-11-30):
  `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`, built from the owner-supplied
  Altera E144 pin map (`10m04sc_with_OBL`) and the family datasheet. Section 8 lists the Intel documents
  still missing (Pin Connection Guidelines, E144 package drawing and Configuration User Guide first;
  `clarifications-r4.md` Item 30).
- **MAX10 Encoder_Module** (Entry 17 item 29): tracked in `.copilot/discussions/max10-encoder-module-discussion/`
  (pinout proposal, visual, open questions M-1 to M-17 and the TEMPEST readiness briefing).

## Decision log

| Date | Decision | By |
| :--- | :--- | :--- |
| 2026-11-24 | Discussion opened; PoC board to implement all candidate options plus a MAX10 JTAG programming test vehicle; no capture/layout before PoC design approval | Izzy |
| 2026-11-24 | MAX10 datasheet source is `.copilot/discussions/max-10-fpga-details/`; paused here for product-owner review of round 1 recommendations | Izzy |
| 2026-11-27 | 64-Character extra symbols are the RFC 4648 base64 characters `+` and `/` (`=` was an early error). Fix deferred to the PoC close-out changeset as its own DEC amending DEC-035 (see Close-out changeset item 1) | Izzy |
| 2026-11-27 | Owner completed Round 1 answers; Morgan's Round 2 proposal is ready for review. The proposed two-device PoC and mux architecture are not yet approved | Izzy / Morgan |
| 2026-11-27 | Round 2 feedback recorded (Entries 9-13): partitioned board, active-low signals, HID-local theme selection, shared Shift on C1/C4, selectable power-up behaviour, standard mapping for all ordinary keys, unlit debounced wake key | Izzy |
| 2026-11-27 | Round 2 feedback closed and Round 3 started to make the package ready for capture and layout (Entry 14). Morgan's Round 3 concept and capture-readiness package are ready for review; the concept is not yet approved | Izzy / Morgan |
| 2026-11-30 | Round 3 feedback (Entry 15): board floorplan accepted; illumination timeout in USM MAX10 firmware with a HID-to-USM key-activity link; the wake key gives a wake-up press with no ENC_DATA; the MAX10 Encoder_Module board (FPGA plus passives, Samtec connectors with owner pin rules) added to the PoC scope. Remaining clarifications requested | Izzy |
| 2026-11-30 | Clarifications, first batch (Entry 16): Samtec connectors for the PoC (item 15); oscillators on the carrier, not the module (item 19); the Encoder_Module is role-agnostic, a known programmable-logic pinout that should survive a future FPGA change, with any "ID" pins chosen by the carrier (item 23); HID module rotated 90 degrees (item 26); Altera E144 pin map supplied, with a markdown MAX10 datasheet suggested (item 30). Items 16-18 returned for a fuller explanation | Izzy |
| 2026-11-30 | Clarifications, second batch (Entry 17): one input bank per illumination option and a single example lens set driven by a 6-bit firmware value (item 1); per-pin pull-up, pull-down or none jumpers proposed (item 2); active-low applies only to the PoC test user I/O (item 3); bulk-cap store copies the per-board power-entry bulk caps (item 4); MIC1555 1-99% accepted (item 5); MAX II and old module specs ignored (item 7); activity net is `ENC_ACTIVE_N` (item 11); jumpers on the PoC, 0 ohm parts on the module (item 12); one GND-bar connector family with at most 2 adjacent I/O (item 16); Squad to propose the top connector and a visual (items 17-18); single VCC for all banks (item 20); expose all pins (item 24); 2 identical modules on the PoC (item 25); possibly several DECs (item 27); module tracked separately (item 29). Items 8-10, 12 and 21 returned for elaboration; TEMPEST question raised (item 22) | Izzy |
| 2026-11-30 | TEMPEST follow-up (Entry 18): informational briefing requested on what would let the Encoder_Module be reused in projects that have TEMPEST requirements; not a requirement unless specified later. "No requirement" is not an acceptable answer to a question about a non-required topic | Izzy |
| 2026-11-30 | Round 4 answers (Entry 19): `ENC_ACTIVE_N` is firmware-defined, a straight trace between module user I/O with no link or jumper; no stimulus header (all test signals from the MAX10s); every key maps to module user I/O; Space and Enter only in R-A; Output side becomes 12+ bare lens LEDs selected by the HID MAX10 from a 6 x 3 jumper header, all 4 theme colours; through-hole 6-bit bar displays on the right edge of both HID areas, fitted on L4; USM module rotated; per-key LED mounting options all supported for test; 3 ID pins, each selectable 3V3 or GND; JTAG pulls on the module, no debug LED; module diagram fixes (pin-1 dot, JTAG spacing and shielding, ID pins on J1, clocks near the FPGA, spare contacts used). Squad to give facts and recommendations, not defer decisions; PoC is not bound by current design rules. TEMPEST deferred. Squad may edit files in the discussions directory | Izzy |
| 2026-12-01 | Entry 20: Micro-USB programmer port for the PoC; pull-select headers on every module user I/O the PoC routes (carrier-defined pulls); the PoC verifies the external-pull rule rather than following it; local MAX 10 datasheet gap-filled (internet allowed for that task only); `nCONFIG` not exposed and pulled up; TCK end termination per XJTAG; electrolytic capacitors are the outright deny; MX2A uses the RGB-variant MX dimensions (caliper check to follow); a non-electrolytic damping leg | Izzy |
| 2026-12-01 | Entry 21: module drawing page 4 panel A matches page 1 exactly (pin 1 top-left) and panel B is the same image turned 90 deg clockwise (pin 1 top-right) | Izzy |
| 2026-12-01 | Entry 22: Micro-B `USB3076-30-A` approved (DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB `C6007475`); damping-leg tantalum is a polymer type (KEMET KO-CAP T520/T530); MX dimension drawing supplied; guide posts on top and bottom connectors only, logic to be verified; TDO 22 ohm and TCK 68 ohm parts approved if better; config pull-ups agreed; VCCA ferrite fitted first with easy rework to a 0 ohm | Izzy |
| 2026-12-02 | Entry 25 (OA-1 done): switch LED opening 2.4 mm east-west x 2.0 mm north-south, centred east-west, centre about 4.93 mm south of the post centre; no separate LED lead holes; recess 4.2 mm deep and unobstructed through full key travel; contacts 3.4 mm; printed footprint fit good; the owner's switches are the 3-pin (no-peg) type, but the PCB footprint with peg holes is kept so 5-pin switches also fit | Izzy |

## Round 1 questions (owner responses complete)

Answers are summarized here; the full staged record is in `owner-input-log.md`. Later feedback
(Entries 9-14) overrides these summaries where they differ; the current proposal is in
`poc-capture-readiness-r9.md`.

| # | Question (short) | Answer |
| :--- | :--- | :--- |
| 1 | Keycap / light path type | Shine-through is believed; LED must face south/bottom; design for worst-case light path. Geometry remains unverified. |
| 2 | Brightness / battery behaviour | Dim but legible; battery/default stays dim, not off. USM dimmer may intentionally turn it off. Timeout is optional PoC testing only. |
| 3 | Controller location | PoC has a USM MAX10 and a second MAX10 combining Input/Output logic; production implementation remains unselected. |
| 4 | Style lines / RV1 | 555 converts RV1 to PWM input for USM MAX10; themes are JTAG-programmed. Working interface is four RGB triplets (12 PWM lines); mux selection is tested in the PoC. |
| 5 | Colour4 meaning | C1 normal, C2 pressed, C3 shifted baseline, C4 shifted + pressed. |
| 6 | Cypher-Output | Use the simplest/cheapest approach for one active lens; select C2/C4 from final cipher-data case, not keyboard Shift. |
| 7 | How HID obtains colours | Receive theme signals and select locally; no I2C theme communication. Space/Enter return to USM for CM5 handling. |
| 8 | Key-state source | Shift chooses the available colour pair; each key selects normal/pressed locally. 64-char uppercase `ENC_DATA` indicates shifted; all Shift keys are one logical modifier. |
| 9 | PoC size / options / JTAG | Flexible, roughly numberpad-sized test areas; include production-style Cypher JTAG, 6-bit binary display, banana input and bulk-cap test access. |
| 10 | Power / meters | Nominal 5 V input and local stable 3V3; meters and load available. Microamp-range capability was not specified. |
| 11 | LED rail | A local HID rail is acceptable to consider, subject to full layer, shielding and inter-board decoupling review. PoC input is nominal 5 V with local stable 3V3; no production LED rail selected. |
| 12 | MAX10 part / datasheet | Likely `10M04SCE144I7G`; local family datasheet reviewed for Round 2, exact package guidance remains a capture gate. |
| 13 | PCB thickness / cutouts | Use candidate JLCPCB stackups in `Global_Routing_Spec.md`; details depend on approved design and physical testing. |
| 14 | TEMPEST | Not applicable to the keyboard/lampboard use case. |

## Historical Round 3 Decisions (Not Current Open Items)

Round 3 asks for confirmation of the concept, not for predictions of test results. Winners are
chosen after probing the built board (decision gate G4). Full detail is in
`poc-capture-readiness-r3.md` Sections 8, 9 and 11.

The board floorplan was accepted on 2026-11-30 (Entry 15). Entry 17 answered the six decisions
below; `clarifications-r4.md` section 5 records how each was closed and its follow-up items.

| Gate | Decision | Morgan's recommendation |
| :--- | :--- | :--- |
| G1 | Experiment capacity | Three 3x4 keyboard regions (12 key sites each, smaller than a 17-key numpad) plus a three-lens bank per enabled Output option |
| G1 | Startup experiments | DARK/LIT path selection, independent driver enable and optional ready-gate pads; no external FPGA pull-up parts. The MAX10 pull-up acts before and during configuration, so it does not delay a turn-off by itself |
| G1/G2 | Protocol and bias exceptions | Keep JTAG/USB/native-configuration polarity and the DEC-102 bridge bias as explicit exceptions to "active-low, no external pull-ups" |
| G1/G2 | Storage scope | An entry bulk bank plus a selectable extra capacitor bank near the banana inputs, not a copy of the 50 F managed UPS |
| G1/G2 | Dimmer endpoints | 0-255 spans the measured usable PWM duty range; a literal 0%-100% timer endpoint would need extra switching |
| G1/G2 | Assembly face | Keys on the user face with the socket on the underside, as a stated PoC exception to the generic single-side assembly guidance |

Those Round 3 blockers are historical, not the current gate list. The E144 pin map is preserved
in module R5; current functional budgets are HID 88 and USM 22 of 90. Individual-switch OA-1
is complete. Actual keycap placement, selected parts and engineering/vendor qualification remain
explicit in R9 and CL9. There is no new stimulus interface.

## Current Revision and Next Steps

- Review [R9](poc-capture-readiness-r9.md), [CL9](clarifications-r9.md) and unchanged module R5.
  R9 carries forward R8 and applies Entries 30-36 with traceability at its start and in CL9.
  Earlier rounds, prior owner-log entries and supplied KLE JSON/PNG remain unchanged.
- The five-position 5 V star is four 10 uF ceramics plus centre 10 uF KO-CAP. No external
  damping leg or dedicated hot-plug campaign remains. TPS757 output-C/ESR stability is a separate
  engineering gate, not evidence supplied by that input star.
- R-B offers RAW OR CONDITIONED to each existing input for the whole 12-key set. Parallel contacts
  precede conditioning; no per-contact GPIO or extra region. Casey's Entry 27 manual tests remain in R9.
- Space sample measurements: 117.9-118.0 x 18.32 mm, about 100 mm outer-to-outer stem spacing
  (about 50 mm each side of the centre). Selected wide Enter: 42.0 x 18.2 mm, outer sockets
  23.8 mm apart (11.9 mm each side). Three full MX housings do not fit at those adjacent centres;
  the owner confirms **two active outer switches, centre unused**, normally-open contacts in
  parallel to existing `ENTER_N` (Entry 33). Either closure asserts it; both must open to release.
  Final assembly/travel qualification is separate from that accepted choice.
  PH-1 is answered: left/right Shift are 23.0/32.5 mm wide, each with ONE centred switch socket
  and the existing single logical input. Height is shared reference data, not a repeated request.
- Nominal 1U reference (Entry 35): **18.25 x 18.25 mm**, socket centred both ways.
  The earlier 0.05 mm width/depth difference is treated as tapered-side measurement uncertainty.
  Use 18.25 mm per KLE unit and 18.25 mm nominal depth for 1U-deep keys; retain explicit taller
  KLE dimensions as original-source estimates and use measured wide-cap widths/socket geometry,
  including Entry 36's Shift data. No repeated width/socket/depth/height questions remain.
  The separate 1 mm gap gives 19.25 mm minimum nominal centre spacing in both directions for normal
  keys, before tolerance allowance. This is not a selected final pitch or qualified tolerance.
- The KLE JSON and PNG are received (Entries 31-32). Use letter-key 1 x 1 units for approximate
  sizes/positions, then ensure **at least 1 mm edge-to-edge between neighbouring keycaps** in
  the derived physical layout. Nominal cells do not replace measured cap/socket geometry or
  establish tolerance clearance; preserve the supplied source files. R9 Section 8.2.2 includes
  the initial coordinate/size conversion: Space 114.0625 mm and Enter 45.625 mm estimated widths
  do not replace their measured widths; the 2U-tall + retains a 36.5 mm nominal depth.
- Complete source and vendor checks, then obtain explicit capture/layout authorization.
  No bench tests have run. Prior coordinator checks covered R5/R8; the R9 discussion update
  is not hardware qualification. TEMPEST remains informational/deferred.

### Remaining Owner Questions

**None open on SRC-01.** The T521 selection is **CLOSED 2026-12-20**: the owner confirmed
`T521B106M016ATE100` for SRC-01 in place of the Entry 39 T520 candidate
(see [clarifications-r9.md](clarifications-r9.md) Section 3). Morgan's datasheet pre-verification
returned PASS with eight non-datasheet items deferred to the PoC bench
([poc-bench-test-plan.md](poc-bench-test-plan.md)). The T520 candidate, NRND finding and all its
codes are retained below as recommendation history.

Entry 40 answers SRC-05 supplier codes and supplies the T521's codes; Entry 39 already answered the
original SRC-01/SRC-09 source data. **No current owner-held sourcing-code/data question remains.**
The USB-Blaster JTAG entry-header pin map was frozen 2026-12-21 from the local Blaster user guide
(R9 Section 5.7.1); no owner confirmation is needed there. The input-protection population was
**decided 2026-12-21: no protection on the PoC board** (R9 Section 5.6.4, SRC-15); no open owner
decisions remain in this register.

PH-1 is answered; no Shift geometry question, renewed Enter switch-count decision,
Space/Enter measurement exercise or KLE-file request remains.
Other source selections needing engineering targets first, conditional alternatives and
post-test winners are not additional open-ended owner questions.

### Engineering and Verification Gates, Not Owner Questions

- Derive tolerance-aware placement from R9's KLE conversion and actual cap envelopes; demonstrate
  >=1 mm worst-case physical inter-key clearance, not just touching nominal cells.
- Qualify actual Enter seating/travel/return with two supported outer switches, unused-centre
  and underside clearance, combined force/rocking; qualify Space support/travel and each measured
  Shift's single-centred-switch fit. Receiving dimensions is not physical qualification.
- Complete selected test-device/package/footprint and electrical-interface qualification before
  capture; retain the sourcing register, including engineering-first/conditional items.
- TPS757 output-C/ESR targets and the input-protection path with the 2.0 A numeric bench-current
  limit were closed at discussion level on 2026-12-20 (R9 Sections 5.6.3/5.6.4); bench
  verification of both, plus debounce timing checks, remain. Connector mating/stacking is
  owner-held with ordered samples (Entry 51). Run normal startup/load-step and manual comparisons only after build.
- Obtain separate capture/layout and later production authorization; this update grants neither.

## Future Expansion Goals

Support stabilizer-based key variants and additional key styles later (owner Entry 30).
This PoC iteration and initial Enigma-NG version target the owner's currently selected keycaps;
no stabilizer-specific hardware, footprint or sourcing work is in the initial scope.

## Sourcing Requirements (Not a BOM)

This is the cross-package **requirements inventory**, not a procurement BOM or a claim that every
candidate is approved. It covers the current module R5 / PoC R9 generic and candidate items.
Confirmed parts are separate below. "Engineering first" means Morgan must issue the missing
computed target before asking the owner to purchase, not ask the owner to design the circuit.
Conditional alternatives are not new mandatory build features. No supplier/stock lookup was performed.

| ID / use | Need / status | Value, ratings, tolerance, package and fit target | Source or vendor data still needed |
| :--- | :--- | :--- | :--- |
| SRC-01 Centre entry-star capacitor | **CLOSED 2026-12-20:** owner confirmed `T521B106M016ATE100`; datasheet pre-verification PASS; non-datasheet items deferred to the PoC bench (bench test plan); CAD-asset inspection still gated | KEMET KO-CAP, 10 uF +/-20%, 16 V, B case 3.5 x 2.8 mm nominal / 2.0 mm max component height; 100 milliohm max at 25 deg C/100 kHz; 1.410 A RMS at 45 deg C/100 kHz; DCL 16 uA max at 25 deg C/5 min; -55 to +125 deg C, MSL 3. Category 5: 14.4 V recommended through 105 deg C, declining to 9.6 V at 125 deg C; 5.5 V passes both. Exact row black, not marked NRND | DigiKey = `399-16631-1-ND`; Mouser = `80-T521B106M16ATE100`; JLCPCB = `C2158705`. [T521 qualification/comparison](KEM_T2076_T52X-530_Datasheet.md#entry-40-t521-qualification-and-comparison), PDF pp. 25/33; same nominal B-case lands, downloaded CAD uninspected. Normal ripple/startup/thermal and assembly checks remain, R9 5.6.1 |
| SRC-01 history, Entry 39 | `T520B106M016ATE100`: superseded **by recommendation**, not silently replaced or approved for purchase; retain NRND history | KEMET KO-CAP, 10 uF +/-20%, 16 V; same B body/lands and 100 milliohm ESR; 1.10 A RMS at 45 deg C/100 kHz, max 105 deg C, category 4 / 12.8 V recommended. Blue exact row is manufacturer NRND | DigiKey = `399-5483-1-ND`; Mouser = `80-T520B106M16ATE100`; JLCPCB = `C2158076`. Original owner confirmations retained unchanged; [Entry 39 gap fill](KEM_T2076_T52X-530_Datasheet.md#gap-filled-from-pdf), PDF pp. 25/32 |
| SRC-02 Plain per-key RGB LEDs | Required samples for K1/K2/K3 mounting comparisons; **engineering targets issued 2026-12-20** | Common-anode R/G/B, south optical path; reverse-mount body target <= 2.0 x 1.6 x 1.1 mm class to fit the ~2.4 x 2.0 mm opening and 4.2 mm recess with travel allowance; top-mount column 2 only if actual package fits; channel current target 4-7 mA: series R = (Vrail - Vf)/I from the chosen emitter (existing 330 ohm works on a 5 V rail for Vf <= ~3.0 V channels, ~9/6/4 mA red/green/blue class); no guessed maximum body envelope | Exact pad/polarity/aperture, full-travel clearance, optical/Vf/current data from the chosen emitter; approximate 2.4 x 2.0 mm opening is not a land pattern |
| SRC-03 K4 addressable pixel | Required for K4; **owner confirmed the SK6812MINI-E library import satisfies this row** (2026-12-20) | SK6812MINI-E family, local datasheet `Adafruit-4960_SK6812MINI-E_REV02_EN`: VDD 5.2 V max, VIH = 0.7 x VDD = 3.5 V at 5.0 V, VIL = 0.3 x VDD; **the 3.3 V FPGA DIN is below VIH - a 5 V-domain drive or level shift is a capture requirement**; reverse-mount and any viable top-mount alternatives; per-pixel decoupling per datasheet | Exact variant/package and source codes are the owner's; off-state powering check before capture; no assumed direct 3.3 V compatibility |
| SRC-04 K5 PWM controller | Alternate on existing R-B, unselected order code; **engineering targets issued 2026-12-20** | PCA9685 family, 16 PWM channels, open-drain I2C bus compatible with the 3.3 V `IN_SCL`/`IN_SDA` pair with its fixed 10 kohm pull-ups; TSSOP-28 or QFN-48 hand-accessible package; outputs drive external driver FETs/gates for the actual LED rail, not LEDs directly; address pins set clear of the existing MCP23017/INA219 addresses; OE# and startup state must leave outputs off | Exact variant/package, source codes and logic/LED rail are the owner's; family datasheet alone is not an approved MPN |
| SRC-05 Carrier non-GP connectors | Owner-held source codes **answered by Entry 40**; required six total; module O5-1 closed (Entry 51) | Exact `QTS-025-01-L-D-A-K-TR`: 25/row, double row, 0.635 mm, -01, -L, -A, no -GP, -K, -TR; three/site | DigiKey = `SAM14279CT-ND`; Mouser = `200-QTS02501LDAKTR`; JLCPCB = `C7330986`. Non-GP QTS mates GP QSS; only the guide-post ears differ (Entry 51). Owner verifying mating with ordered samples. Owner CAD downloads held for the import go-ahead |
| SRC-06 Two bar displays | Required, unchosen; **engineering targets issued 2026-12-20** | Ten independent segments, six used; **common-anode** to match the carrier cathode-sink scheme (`IN_DISP_{0..5}_N` LOW = lit); nominal DIP-20/2.54 mm/7.62 mm rows pending actual drawing; Vf <= 2.2 V at 4 mA so the existing 330 ohm `ERJ-2RKF3300X` on `3V3_ENIG` gives (3.3 - Vf)/330 = 3.3-3.9 mA per segment (matching the ~4 mA start); resistor dissipation ~5 mW, 0402 class fine | Exact pin map/body, Vf/current/reverse ratings, polarity and source codes; do not power a generic/reversed part by assumption |
| SRC-07 Display sockets | Optional hand-swap convenience already in proposal | Two DIP-20 turned-pin sockets matching the selected display pitch/body; height/retention clear of caps | Exact mating/pin dimensions and source if used; no sockets required if displays are directly fitted |
| SRC-08 Headers and shunts | Required, unchosen generic hardware; **quantities and JTAG wording updated 2026-12-20** | 2.54 mm header quantities: 95 baseline bias/DEV 1x3 + 24 R-B selector 1x3 + 12 raw-bias-enable 1x2 + 2 display 1x2 + one 6x3 code block + **one new 10-pin USB-Blaster JTAG entry header (R9 Section 5.7.1; owner clarification: it is the JTAG entry point feeding the USM first, NOT an FT232H-bridge pinout connector)** + **one new 1x4 USM I2C test header (R9 Section 2.3, near the USM site)**. Shunts: 2-pin shunts for all bias/selector/code positions. Current/voltage ratings meet each signal/power branch with margin | Exact footprint, mating shunt/contact height and current rating; separate low-current selectors from power-branch jumpers; Blaster header pin map frozen 2026-12-21 (R9 Section 5.7.1); all new header GND pins connect directly to the GND pours, no dedicated traces; no generator header |
| SRC-09 Banana jacks | Entry 39 answered: `FCR7350B` (black), `FCR7350R` (red); voltage/interface PASS, overall CONDITIONAL on current-budget/fit; owner hand-fit after delivery, excluded from fab assembly | CLIFF S16N-PC, 4 mm shrouded gold-plated PCB THT sockets accepting shrouded/unshrouded plugs; 24 A / 1 kV CAT III. Four 1.20 mm holes on 10.16 mm square plus offset centreline 2.20 mm terminal hole; nominal 12.30 mm above PCB. Numeric bench-current limit chosen 2026-12-20: 2.0 A at 5.0 V with the qualified protection path, R9 5.6.4 (SRC-15); footprint/support and lead-access checks remain | DigiKey = `4654-FCR7350B-ND` (black) & `4654-FCR7350R-ND` (red); Mouser = Not Available; JLCPCB = `C6555263` (black) & `C6041087` (red), both require pre-order. Local [gap-filled datasheet](S16NPC-datasheet_FCR7350.md#gap-filled-from-pdf), PDF p. 1. Contact resistance, max PCB/panel thickness and torque not specified; no invented panel-nut mounting |
| SRC-10 Module mounting hardware | Required, unchosen; **engineering targets issued 2026-12-20** | Four standoffs/module (eight total), M3 fixing set; targets: M3 thread with >= 3 mm engagement, 3.2 mm clearance holes, 5.00 mm nominal standoff height per the current plan, re-checked against the actual assembled stack (module under-module part limit 4.4 mm, module R5 Section 16); insulation/conductivity chosen to the actual stack | Local datasheet candidates exist (`9774035151R`, `9774040151R` in `design/Datasheets`); exact tolerances/height/material/thread and source are the owner's; owner confirms stack height/tolerance with samples before purchase (Entry 51) |
| SRC-11 R-B debounce tuning passives | Required if hardware comparison fitted; **targets confirmed 2026-12-20, not final approvals** | 12 x 100 kohm +/-1% timing R (>= 0.063 W class; 0603 standard 0.1 W is ample - pressed-node current is only ~33 uW at 3.3 V); 12 x 100 nF timing C, X7R/X8R >= 16 V, +/-10% nominal with effective C verified at 3.3 V. Nominal RC = 10 ms gives illustrative 10.0/11.0 ms press/release delays and 13.2/16.1 ms at NL27WZ14 extreme thresholds (R9 5.12.2). Hand-swappable 0603/0805 target, smallest practical manual size | Exact part/package and C bias/temp/leakage; derive press/release bounds against real parts, R9 5.12. Existing 10 kohm bias, dual Schmitt and local bypass may be reused after qualification; no new logic MPN request |
| SRC-12 Timer and wake tuning network | **Engineering targets issued 2026-12-20**; generic manual-swap positions remain | MIC1555 dimmer with existing 50 kohm RV1: timing C target 1-10 nF X7R 0603; endpoint R target 1 kohm (limits CVCC peak current); charge/discharge path = RV1 + fixed limit R spanning ~1 kohm-100 kohm total; with the existing BAT54 steering diodes, f ~ 1/(0.693 x C x (Rcharge + Rdischarge)), giving roughly 1.4 kHz-144 kHz across the RV1 span for C = 1-10 nF - confirm audibly/flicker-free on the bench via the seven existing tuning pads. Wake RC: same 100 kohm/100 nF (10 ms) as the R-B set (R9 5.12.2 delays apply) | Final frequency/duty trimmed on the bench, not imposed beforehand. Existing BAT54 and RV1 are not unconfirmed new parts; exact R/C MPNs are the owner's against these targets |
| SRC-13 TPS757 output stability network | **Targets issued 2026-12-20** (R9 Section 5.6.3); bench verification remains | Rules: >= 47 uF effective, ESR >= 200 milliohm at the 47 uF reference, C x ESR >= 9.4e-6 (Figure 29), region moves with load current (Figures 19/20); ESR includes external series R and trace R. Rail accounting: module bulk 100 uF nominal (~75 uF effective at a conservative 75% bias-retention assumption - no local bias curve exists), pin bypass 4.4 uF. **Finding:** the all-MLCC parallel bank is milliohm-scale ESR, below the ~0.12 ohm boundary - read literally, unstable. **Issued target:** dedicated bulk branch at the output pin = polymer-tantalum (KO-CAP class) >= 47 uF effective, >= 6.3 V, + 0.22 ohm >= 0.1 W series R (branch ESR >= ~0.27 ohm, product >= 1.27e-5); documented fallback = ferrite isolation (>= 3 A, DCR <= 30 milliohm) of the distributed MLCC islands if bench load-step shows ringing. No wet electrolytic; the input KO-CAP is not reused | Exact cap/series-R MPNs are the owner's against these targets; mandatory 3V3 load-step ringing/settling check at the regulator pin before trusting the rail; do not copy C23; not an input damping experiment |
| SRC-14 Local regulator bypass and other unassigned passives | **Targets issued 2026-12-20** (R9 Section 5.6.3) | TPS757 local input ceramic: 1 x 1 uF X7R >= 10 V (inside the recommended 0.22-1 uF window), small fixed package; 100 nF X7R >= 10 V 0402 per carrier IC power pin; FT232H bypass per the Cypher reference circuit | Reuse exact qualified existing BOM parts where suitable; MPNs/packages are the owner's against these targets. Module bypass parts are unchanged, not counted as new unsourced parts |
| SRC-15 Input-protection completion / comparison | **REJECTED (owner, 2026-12-21): no protection components on this board - do NOT add; this is not a missing or deferred item.** Rationale: colour-coded red-positive/black-negative leads, 3-board MOQ quantity, current-limited lab supply; zero benefit on a PoC test board. A future production board would be a fresh decision - nothing is pre-defined here (R9 Section 5.6.4) | No protection parts, path or targets exist for this board. Bench setup only: 2.0 A supply current limit at 5.0 V (~1.7x the ~1.15 A worst-case estimate; first power-up 0.5 A per PST-02) + mandatory PST-01 DMM polarity check. Residual reverse-polarity risk accepted with those mitigations | No sourcing needed; closed |
| SRC-16 Optional buck / local LED rail / constant-current drive | Conditional existing experiments, not required additions to the default | Input 5 V; output rail, load/current, ripple and thermal target derived for selected emitter/region; mutually exclusive sources; smallest fit-for-purpose package | Exact regulator/driver MPN, inductor/passives and local datasheets only once engineering fixes the load/rail and option to populate. No invented approved power part |
| SRC-17 Optional carrier oscillators | Default DNF, no immediate purchase | 3.3 V logic compatible with MAX10 clock contacts; frequency/tolerance, enable/startup and small package derived for the owner's intended clock test | Engineer issues frequency/package target when needed; exact source data then. These carrier oscillators stay optional; the module carries its own 10 MHz oscillator, default on, see [module part requirements](../max10-encoder-module-discussion/part-requirements-r5.md#1-10-mhz-oscillator). No new generator header |
| SRC-18 Switch support / optical coupon materials | Space/Enter/Shift geometry received; engineering fit/support qualification pending | Support no-peg switches/current caps without binding, including two-outer-switch Enter and one centred switch per Shift; no stabilizers now; K6 optical coupon/diffuser/light-guide experiment sized to actual light path | Engineer qualifies support, clearance, travel and coupon material/dimensions from actual cap data; keep existing hot-swap socket MPN and optional peg holes |
| SRC-19 Output RGB lens | Existing candidate available; final optical selection after test | Existing `WP154A4SEJ3VBDZGW/CA`, 5 mm common-anode RGB reference, 16 sites / at least 12 fitted; exact lead geometry/current/Vf from local source | No supplier revalidation for the existing MPN. Owner only sources a different optical candidate if selected, with its local datasheet/fit; not silently interchangeable |
| SRC-20 Optional decoder / dedicated wake debouncer | Non-default alternatives only | 74HC154-class one-of-16 lens selection or dedicated wake conditioner only if that alternative is pursued; 3.3 V logic, required polarity/drive/startup, package qualified | No exact MPN selected/local approval; not a new required part or extra pin reservation |
| SRC-21 LED/display current-tuning resistors | Existing starting parts; substitutions conditional on test | Existing 330 ohm `ERJ-2RKF3300X` / 150 ohm `ERJ-3EKF1500V` retained where specified; new values/power from actual Vf and desired current, manual-change access | Engineer calculates current/power and issues any new value/package target; no MPN size sweep and no claim a generic LED already establishes it |

**Owner-held CAD assets, Entry 40:** symbol, footprint and 3D-model downloads are reported for
`T521B106M016ATE100` and `QTS-025-01-L-D-A-K-TR`. Location was not stated; assets were not searched
for or inspected. Later authorized import requires datasheet/pin/pad/geometry review and the
[NONARY library-sync gate](../../directives/nonary.md): synchronized symbol/description and
footprint formats, both 3D-model copies/references and library notes. No import is performed now.

All rows with missing values/geometry are deliberately **not capture-ready**. This inventory does not
ask the owner to guess engineering targets. Selecting a test part must precede its capture even when
the production winner will be chosen after testing. No obsolete damping parts appear here.
Existing muxes, Schmitt gates, timer/RV1/diodes, wake switch, FETs/expander, bias/links, LDO,
shunt/monitor, FT232H/buffer/crystal, USB ESD and hot-swap sockets remain the R9 Section 7.2 references;
their presence in a BOM is not blanket qualification of each PoC circuit.

### Confirmed Parts (Not Outstanding Sourcing)

| Part / confirmation | DigiKey | Mouser | JLCPCB |
| :--- | :--- | :--- | :--- |
| 22 ohm 1% 0402 `ERJ-2RKF22R0X`, Entry 24 | `P22.0LCT-ND` | `667-ERJ-2RKF22R0X` | `C413049` |
| 68 ohm 1% 0402 `ERJ-2RKF68R0X`, Entry 26 | `P68.0LCT-ND` | `667-ERJ-2RKF68R0X` | `C413060` |
| Micro-B `USB3076-30-A`, Entry 22 | `2073-USB3076-30-ACT-ND` | `640-USB3076-30-A` | `C6007475` |

These are the owner's exact confirmations, not independent supplier validation.
Existing module `QSS-025-01-L-D-A-GP-K` and guided carrier `QTS-025-01-L-D-A-GP-K-TR`
also retain their approved codes/packing unchanged. Non-GP QTS source codes are now answered by
Entry 40 in SRC-05; mating and stack confirmation is the owner-held sample check (Entry 51), not a squad gate.

## Close-out changeset (deferred; apply with the final PoC design-file updates)

Items the product owner has decided but asked to be applied together with the PoC close-out, not
before. Each keeps its own DEC where stated.

1. **Base64 extra symbols `+` and `/`** (owner, 2026-11-27; `owner-input-log.md` Entries 7 and 8).
   Replace `=` as a key with `/` in: `design/Software/CPLD_Logic/Encoder_Logic.md` (lines 212,
   218), `design/Mechanical/Keyboard_Assembly/Design_Spec.md` (line 46),
   `design/Mechanical/Lightboard_Assembly/Design_Spec.md` (line 27), `README.md` (line 142), and
   `design/Electronics/Cypher-Input/TEMP_Key_Mapping_Review.md` (lines 36, 38, 59; treatment of
   this holding file to be confirmed at close-out). Update Last Updated on each design doc.
   Record as its **own independent DEC** amending DEC-035 (DEC-035 itself is append-only), with a
   row in `design/Design_Log/index.md`. Line numbers are as found on 2026-11-27; re-check before
   applying.
2. **Cypher R50 value/footprint correction:** production description says 22 ohm while
   `ERJ-3EKF2200V` encodes 220 ohm (Consolidated BOM line 178). Defer coordinated authoritative
   spec/derived-BOM/footprint handling until close-out; do not edit now. Preserve smallest-fit
   direction and the confirmed shared 22 ohm 0402 source above; no existing-board rework rationale.
3. **ERJ thick-film label:** correct the production ERJ "Thin-Film" description in the coordinated
   close-out (Consolidated BOM line 175 and its authoritative board spec). No MPN or supplier PN change.
4. **Power_Module C23 role conflict:** `design/Electronics/Power_Module/Design_Spec.md` line 72
   describes LDO minimum-stability capacitance, while lines 327/468/783 identify the 1 uF MIC1555
   timing capacitor. Resolve ownership/network and the TPS757 output-C/ESR requirement together.
   Do not copy that conflict into the PoC and do not repurpose a production RefDes here.
5. **Final mechanical fold-in:** actual keycap geometry and the received KLE JSON/PNG inform
   qualified derived positions/sizes, with separate >=1 mm inter-key clearance and tolerance checks.
   Actual no-peg samples versus production switch variant remain
   a production reconciliation, not an authorized MPN substitution.
6. **Measured design choices:** fold selected lighting, module, power/bias/JTAG and debounce
   results into authoritative specs and derived artifacts only after owner approval. Any capacitor-policy
   or TEMPEST changes require their own later scope; no sealed DEC is modified now.
