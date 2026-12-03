# Checkpoint 200 - USM JTAG docs closed; keyboard LED PoC discussion opened

**Recorded:** 2026-11-24T09:20:13+00:00
**State:** Paused at the user's request (laptop reboot for updates). The user is reviewing the
keyboard/LED PoC round 1 recommendations and will respond; do not progress that work until then.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint, the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`, then
`.copilot\discussions\keyboard-led-poc-discussion\README.md` and `options-analysis-r1.md`
(the user explicitly created/approved this discussion; other discussion folders remain
off-limits unless the user raises them - `max-10-fpga-details` was raised as the MAX10 datasheet
source only).

No commit is authorised; this pause/checkpoint request is not a commit trigger. No write Git
commands were run by the squad. The user committed part of this session's work themselves:
`f6b07bf` (USM/Cypher JTAG spec edits and drawio labels) and `c9225fa` (`deps.sql`). Still
uncommitted at pause: `.copilot\todos\index.md`, `todos.sql`, the LED todo detail file, the new
discussion folder, this checkpoint, and the plan/handoff/index updates.

## Completed this session (2026-11-24)

### USM JTAG documentation (user-approved)

- `design\Electronics\User_Settings_Module\Design_Spec.md` section 4 now explicitly states the
  Input-to-Output hop: USM joins `J3`/`J4` pin 33 (`TDO_INPUT`) to `J3`/`J4` pin 22
  (`TDI_OUTPUT`), independent of physical HID order; single driver because Input leaves its
  `_OUTPUT` JTAG pins NC and Output leaves its `_INPUT` pins NC. USM owns the chain mapping.
- `design\Electronics\Cypher\Design_Spec.md` JTAG Hub section now treats devices 1-2 as the USM
  sub-chain and refers to USM section 4 as authoritative (Cypher is not responsible for that
  mapping).
- Both `Last Updated` set to 2026-11-24; markdownlint passed.

### USM topology diagram labels (user-approved)

- `design\Diagrams\usm-connector-topology.drawio`: `plugboard` shape now reads "GND only - no
  components; all other J2 contacts NC"; edge `e7` now reads "USM-BOTTOM: GND (other contacts NC
  at Plugboard; JTAG R1-R3 on USM)". Topology unchanged.
- Re-rendered `design\Diagrams\renders\usm-connector-topology.png` (page 1) and visually verified.

### Todo tracking (index.md, todos.sql/deps.sql, session DB all synced)

- `usm-template2-template1-unification-review` -> **done**; detail file archived to
  `.recycle-bin\`; index row file column set to `-`.
- `usm-3-part-hid-module-mechanical-review` stays **pending** but now depends on
  `prototype-pcb-manufacturing` (mechanical implementation needs schematic capture, PCB layout
  and the first PoC boards). Only the 2026-11-05 flush/protrude connector convention is done;
  enclosure drawings, fastening, enclosure-doc updates and clearance remain.
- `cypher-input-led-independent-rgb-pwm-review` -> **in_progress**; its detail file links to the
  new discussion.
- Totals: 161 todos, 216 dependencies; 41 pending, 3 in progress, 113 done, 4 blocked.

### Keyboard/LED PoC discussion opened

User scope (2026-11-24): choose Kailh vs Cherry-MX key configuration; minimise backlight current
for possible battery operation; explore all alternatives to addressable pixels; design a PoC
board implementing every option with debug tabs; PoC includes a MAX10 also used as a JTAG
programming test vehicle. **Options and basic design ideas only - no schematic capture or PCB
layout until the user approves the PoC design.**

Morgan (Senior Electronics Engineer) delivered a read-only round 1 analysis, stored in
`.copilot\discussions\keyboard-led-poc-discussion\options-analysis-r1.md`. Headlines:

- Cypher-Input ranking: C (I2C scanned-matrix driver IC, plain RGB, ~4.0 V LED rail) > D (MAX10
  scanned matrix) > B (SK6812MINI-E addressable; ~1 mA per pixel standby) > A (existing analog;
  per-key colour needs ~84 analog-switch ICs on the 42-key board).
- Cypher-Output: keep analog A with an uppercase-keyed colour-style mux (lowest power).
- Scanning does not cut average energy; the levers are brightness target/light path, LED rail
  voltage, zero dark current, and behaviours (dim baseline, idle timeout, battery mode).
- Keys: MX form factor in hot-swap sockets, reverse-mount LED through a PCB cutout; Choc not
  recommended.
- PoC concept: sections A/A+, B, C, D, Output-lens; MAX10 with JTAG header; per-section
  jumpers, Kelvin shunts, INA219s, scope test points; colour styles from MAX10 USM emulation or a
  real USM connector.
- Flagged (not changed): `Certification_Evidence.md` lists commercial-grade 10M02SCE144C8G
  against a -40 to +85 C requirement; the "scanning cuts power" note in
  `merge-missing-components.md` is wrong.

14 open questions await the user (section 8 of the analysis; answer table in README).
MAX10 datasheet/dev-kit material is in `.copilot\discussions\max-10-fpga-details\` (recorded in
the discussion README; not yet reviewed).

## Next actions when the user returns

1. Wait for the user's response to the round 1 recommendations / open questions; record answers
   and decisions in the discussion README.
2. Then produce round 2 of the PoC concept (using the MAX10 material) for approval. No capture or
   layout before approval.
3. MAX10 production-replacement discussion stays deferred until after PoC/LED decisions and the
   completed Cypher merge.
4. Do not probe `.recycle-bin`, rewrite historical DECs/checkpoints, or run write Git commands
   without live approval.

Highest checkpoint is now 200; next is 201.
