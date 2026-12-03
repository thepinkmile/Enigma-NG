# Checkpoint 201 - Keyboard/LED PoC Round 2 proposal ready

**Recorded:** 2026-11-27T09:51:22.153+00:00
**State:** Waiting for Izzy to review Morgan's Round 2 proposal. The proposal is not an
approved PoC design. Schematic capture and PCB layout remain out of scope until the owner
approves the concept and explicitly authorizes that phase.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint, the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`, and
`.copilot\discussions\keyboard-led-poc-discussion\README.md` plus `options-analysis-r2.md`.
The user explicitly authorized this named discussion and the local MAX10 reference materials.
Do not inspect unrelated discussion folders.

No commit is authorized. No production design, schematic, layout, BOM, DEC, or todo status
changes were made for this checkpoint. The `cypher-input-led-independent-rgb-pwm-review` todo
remains in progress.

## Completed

- The owner completed the staged Round 1 context and answers (Entries 1-8 in
  `owner-input-log.md`); Morgan prepared `options-analysis-r2.md`.
- The proposal was corrected to reflect that digits and RFC 4648 `+`/`/` characters keep
  invariant cipher codes while the global Shift state still selects C3/C4 illumination.
  Physical Shift-indicator mapping remains an implementation choice, not a settled owner
  decision; topology consequences are described in the proposal.
- The discussion README now records Round 2's review status, the local MAX10 family datasheet
  and reference-schematic review, and the remaining device/package pin/configuration gate.
  Its rail response reflects the owner's allowance to consider a local HID rail subject to
  complete layer, shielding, and inter-board decoupling review; no production LED rail is selected.
- Round 2 describes a two-MAX10 PoC (USM stand-in plus merged Input/Output logic), intended
  JTAG order, 5 V input and local stable 3V3, production-style self-powered Cypher JTAG bridge,
  555/RV1 PWM, four RGB theme triplets, requested muxes, LED-current drive separation, the
  south-facing MX LED path, dim-not-off default, optional timeout experiment, and test/measurement
  gates.
- `.copilot\plan.md`, `.copilot\handoff.md`, and this checkpoint index were synchronized.

## Technical boundaries and unresolved gates

- Treat the proposal as a review artifact only. Do not select parts, alter production pins, or
  create capture/layout until separately approved.
- Family-level datasheet/reference evidence does not establish exact `10M04SCE144I7G`
  pin/configuration guidance or a successful Quartus fit; resolve those before capture.
- Review the explicit theme-pair selection and output-case path, physical Shift-indicator mapping,
  driver/current options, LED geometry and optical behavior, JTAG/USB states, power/thermal
  measurements, and character-table verification in the Round 2 proposal.
- The RFC 4648 alphabet correction to `+` and `/` (not `=`) remains deferred to PoC close-out as
  its own DEC amending append-only DEC-035. Do not apply it to design documents in this phase.
- Production MAX10 replacement remains deferred until after the PoC/LED decision and Cypher merge.

## State and next actions

Canonical todo totals remain 161 todos / 216 dependencies: 41 pending, 3 in progress, 113 done,
4 blocked. No todo files or session DB status changed.

1. Izzy reviews `options-analysis-r2.md` and responds to its proposal-level topology and
   implementation gates.
2. Obtain explicit PoC concept approval and separate authorization before starting schematic
   capture or PCB layout.
3. After the PoC is built and tested, record measurements and the selected option in the
   discussion, then plan the approved production close-out changes.

Highest checkpoint is 201; next is 202.
