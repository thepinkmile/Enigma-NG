# Checkpoint 202 - Keyboard/LED PoC Round 3 package ready

**Recorded:** 2026-11-27T17:03:21+00:00
**State:** Waiting for Izzy to review Morgan's Round 3 concept and capture-readiness package.
Both files are proposals, not an approved PoC design. Schematic capture and PCB layout remain
out of scope until the owner confirms the concept and separately authorizes that phase.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint, the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`, and
`.copilot\discussions\keyboard-led-poc-discussion\README.md`, `options-analysis-r3.md` and
`poc-capture-readiness-r3.md`. Entries 9-14 of `owner-input-log.md` are the owner's Round 2
feedback and Round 3 request; later entries control earlier ones. The user explicitly authorized
this named discussion and the local MAX10 reference materials. Do not inspect unrelated
discussion folders.

No commit is authorized. No production design, schematic, layout, BOM, DEC, or todo status
changes were made for this checkpoint. The `cypher-input-led-independent-rgb-pwm-review` todo
remains in progress.

## Completed

- The owner closed the Round 2 feedback (Entries 9-13) and started Round 3 (Entry 14): identify
  as much as possible so the work is ready for schematic capture and PCB layout, then checkpoint.
- Morgan created two files in the discussion folder: `options-analysis-r3.md` (the concept, 13
  sections) and `poc-capture-readiness-r3.md` (the capture/layout data package, 11 sections).
  Both pass markdownlint and are ASCII-only. `options-analysis-r2.md` now carries a superseded
  banner, and the README and the owner log header were brought up to date.
- The concept implements the owner's rules: a partitioned floorplan (Output top-left, Input
  bottom-left, USM right, power and JTAG far right, shared HID MAX10 on the Output/Input
  boundary); only real shared signals cross sections, with a test point on every crossing and
  GND/rail probes at each boundary; active-low application signals; HID-local theme selection
  from the 12 USM theme PWM lines; one logical Shift modifier on C1/C4; the same mapping for
  all ordinary keys; an unlit, hardware-debounced wake key to a USM MAX10 pin; a full 0-255
  dimmer range with replaceable tuning pads; and a jumper-selectable power-up behaviour.
- It offers keyboard options K1-K6 in three 3x4 regions and Output options O1-O4 with
  three-lens banks, plus the USM dimmer/wake design, MAX10 support, power and JTAG options
  (self-powered Cypher JTAG bridge per DEC-102) and a measurement and documentation plan.
- The readiness package adds requirement traceability, a net index with probe IDs, the jumper
  matrix, pin-budget worksheets, a component/data readiness matrix, layout inputs, a decision
  register (gates G1-G4), Sam and Casey handoff packages and a consolidated owner data list.
- Coordinator spot-checks found no errors: all cited local source paths exist; the cited MPNs
  have library symbols and appear in `Consolidated_BOM.md` (except `RV1`, below); the MIC1555
  1%-99% duty and 74HC157 enable-high claims match the local datasheets; and the
  `PG151101S11` footprint geometry matches the report.

## Technical boundaries and unresolved gates

- Treat both files as review artifacts only. Do not select parts, alter production pins,
  assign RefDes or create capture/layout until separately approved.
- **G1 decisions for Izzy:** experiment capacity (three 3x4 keyboard regions and three-lens
  Output banks); startup experiments; protocol/bias exceptions to "active-low, no external
  pull-ups" (JTAG/USB/native configuration and the DEC-102 bridge); storage scope (entry bank
  plus selectable capacitors, not the 50 F managed UPS); dimmer endpoints (0-255 over the
  measured usable duty range, not a literal 0%-100% timer); assembly face (keys on the user
  face, socket on the underside).
- **G2 data for Izzy:** the top blocker is the authoritative `10M04SCE144I7G` pinout,
  configuration and power documentation. Also needed: switch, keycap and south-LED mechanics;
  emitter, lens and driver candidates; power and storage parts; bench connectors; the stimulus
  interface. Winners are chosen after probing the built board (G4), not before.
- The local footprint `PG151101S11` is only the hot-swap socket. It has no LED pads and no
  Cherry-MX switch/LED footprint exists in the library, so the south-LED alignment cannot be
  extrapolated from it. The owner-reported geometry stays unverified.
- The provisional USM (23) and shared HID (75) user-I/O demands are unverified against the real
  E144 pin and side capacity. No board outline or cost figure exists, only region-envelope
  formulas.
- Library naming mismatches need qualification at capture, not an MPN change: `B3F-1070` uses a
  footprint named B3F1060, and `TPS75733KTTRG3` uses one named TPS75933KTTR. `RV1`
  (`3310P-001-503L`) is in the USM Design_Spec table and the KiCad library but has no row in
  `Consolidated_BOM.md`. That is pre-existing and untouched.
- The RFC 4648 alphabet correction to `+` and `/` (not `=`) remains deferred to PoC close-out as
  its own DEC amending append-only DEC-035. Do not apply it to design documents in this phase.
- Production MAX10 replacement remains deferred until after the PoC/LED decision and Cypher merge.
- Git state: nothing is committed. Several files in this changeset are already staged in the git
  index, some with later unstaged edits; the working-tree copies are the complete, current
  versions.

## State and next actions

Canonical todo totals remain 161 todos / 216 dependencies: 41 pending, 3 in progress, 113 done,
4 blocked. No todo files or session DB status changed.

1. Izzy reviews `options-analysis-r3.md` and `poc-capture-readiness-r3.md` and answers the G1
   decisions, or redirects the concept.
2. Izzy supplies the G2 data, starting with the MAX10 SC/E144 documents.
3. Obtain explicit concept approval, then separate authorization for schematic capture and PCB
   layout (Sam) and for test procedures (Casey).
4. After the PoC is built and tested, record measurements and the selected options in the
   discussion, then plan the approved production close-out changes.

Highest checkpoint is 202; next is 203.
