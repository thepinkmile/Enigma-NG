# Checkpoint 199 - USM authority, BOM corrections, and JTAG shutdown handoff

**Recorded:** 2026-11-05T15:42:18.308+00:00
**State:** Paused at the user's request for shutdown; resume when the user returns.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint and the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`. This checkpoint supersedes checkpoint 198's
suggestion that another USM pin-map unification decision is needed. Historical records remain
unchanged; they are an audit trail, not the current work queue.

The user requested storage of the preceding detailed handoff, not additional implementation.
Three approved design-document fixes are already applied. The JTAG clarification and two
diagram-label corrections below are suggestions only: they have NOT been approved or applied.
The canonical USM todo is still pending. Do not silently close it or reopen the settled
architecture.

No commit is authorised. This shutdown request is not a commit trigger. No staging, commits,
branch changes, configuration changes, or other write Git commands were performed.

## Settled design authority

- HID left-pair connectors and USM hub connectors are independent physical interfaces. Their
  different maps are intentional. Connector-owner `Board_Layout.md` tables are explicitly
  user-approved and definitive; there is no remaining retain-versus-unify decision.
- USM took over the former HID right-pair responsibilities. An I2C-connected USM peripheral
  generates the configured colour theme; dedicated colour-style signals travel from USM to
  each HID board's right-edge connector. The Output board does not receive colour control
  through an I2C colour-delivery interface or from Cypher-Input.
- User-approved draw.io diagrams are the best topology reference. Do not redesign them based
  on stale todos or prose. Only the two specific termination labels below were independently
  established as inconsistent.
- Cypher-Plugboard PCB is GND-only. Required termination/bias passives belong on USM.
  Patch-jack signals use a separate wiring loom from rear Cypher spade terminals directly to
  the panel-mounted jack terminals, not the HID/USM interconnect or Plugboard PCB.
- MAX 10 versus EPM CPLD discussion is deferred until AFTER the keyboard/LED PoC and LED
  decisions, and AFTER the current Cypher discussion is fully merged and resolved. It is
  not pre-PoC work.

Historical authority: DEC-103 through DEC-107 and checkpoint 195. DEC-103 preserves the
HID left-pair interface while moving the former right-pair responsibilities to USM;
DEC-104/107 establish USM's lighting role and four colour styles; DEC-106 removes Plugboard
termination. Do not amend these historical records.

The earlier review's unification framing was rejected and withdrawn. Alex independently
reconstructed the history and JTAG chain. Morgan, the rejected review author, must not revise
or advise on that rejected analysis.

## Approved document changes already applied

### USM board BOM

File: `design\Electronics\User_Settings_Module\Design_Spec.md`

- `QTS-025-01-L-D-RA-P`: references corrected to `J1`, quantity 1.
- `QSS-025-01-L-D-RA-K`: references corrected to `J2, J3, J4`, quantity 3.
- Four connectors total: one male and three female.
- Functional Notes removed from these two touched rows, replaced with `-`.
- No MPN, supplier code, pin table, requirement, or unrelated BOM row changed.

### Derived consolidated BOM

File: `design\Electronics\Consolidated_BOM.md`

- Existing male row now references `CYPI: J1, J3; USM: J1`: CYPI quantity 2 retained,
  USM quantity 1 added, row System quantity 3.
- Existing female row now references `CYPI: J2; USM: J2, J3, J4`: CYPI quantity 1 retained,
  USM quantity 3 added, row System quantity 4.
- The user explicitly approved removal of the complete obsolete shared
  `B6B-PH-K-S(LF)(SN)` row (`USM: J1; STA: J13`).
- Functional descriptions removed from the touched Samtec rows; physical specifications
  and supplier identifiers retained. This is not a full procurement reconciliation.

Preserved identifiers:

| MPN | DigiKey | Mouser | JLCPCB |
| --- | --- | --- | --- |
| QTS-025-01-L-D-RA-P | QTS-025-01-L-D-RA-P-ND | 200-QTS02501LDRAP | C7267889 |
| QSS-025-01-L-D-RA-K | QSS-025-01-L-D-RA-K-ND | 200-QSS02501LDRAK | C6156774 |

### Output colour source

File: `design\Electronics\Cypher-Output\Cypher_Output_64_Char_Design.md`

The paragraph at approximately lines 65-70 now attributes LED colour and brightness to
the User Settings Module's dedicated colour-style signals on `J3`, never `plain-bits`.
It no longer attributes this broadcast to Cypher-Input.

All three documents have `Last Updated` set to `2026-11-05`. Version, Author and hardware
revision were preserved. No keyboard/Shift behaviour, circuit choice, pin map or diagram changed.

## JTAG mapping established by the independent review

`TDI` enters a device's JTAG TAP; `TDO` leaves it. `_INPUT` and `_OUTPUT` identify the
HID ROLE, not signal direction relative to USM or physical upper/lower position.
Consequently, the middle hop is `TDO_INPUT` feeding `TDI_OUTPUT`.

Logical chain:

`Cypher -> USM -> Input ENC -> USM -> Output ENC -> USM -> Cypher onward chain`

### Example: Input upper, Output lower

USM `J3` is upper and `J4` is lower. These are USM references, not HID connector numbers.

| Hop | Documented allocation |
| --- | --- |
| Source | Cypher `U17 AD1` -> Cypher `J6` pin 33 `TDI` -> USM `J1` pin 33 `TDI` |
| Input entry | USM `J3` pin 29 `TDI_INPUT` -> Input `J3` pin 29 -> Input ENC TDI |
| Input return | Input ENC TDO -> Input `J3` pin 33 `TDO_INPUT` -> USM `J3` pin 33 |
| USM middle hop | USM branch pin 33 `TDO_INPUT` -> branch pin 22 `TDI_OUTPUT` |
| Output entry | USM `J4` pin 22 `TDI_OUTPUT` -> Output `J3` pin 22 -> Output ENC TDI |
| Output return | Output ENC TDO -> Output `J3` pin 18 `TDO_OUTPUT` -> USM `J4` pin 18 |
| Cypher return | USM `J1` pin 34 `TDO` -> Cypher `J6` pin 34 -> Cypher Mount1 `J8`, column 10 Row B, TDI |

This is NOT yet the final FT232H return: the chain continues through the Cypher-mounted device.

On both HID boards, carrier `J5` column 10 Row B mates with ENC `J2` column 10 Row B
and reaches ENC `U1 TDI`. ENC `U1 TDO` returns through ENC `R6` and ENC `J2` column 11
Row A to carrier `J5` column 11 Row A. Device package-pad numbers remain deferred in the
source; do not invent them.

### Either HID physical ordering

If Output is upper and Input lower, swap USM `J3` and `J4` in the example, not the
role-specific signal names or pin numbers. Both branches carry the role-specific contacts.

- Input `J3` pins 22/18 are NC.
- Output `J3` pins 29/33 are NC.
- USM bottom hub `J2` pins 33/34 are NC.

Thus no second active driver is introduced by joining the corresponding role contacts.
The Plugboard is not a serial-chain stage.

### Broadcasts, separate from the serial chain

| Signal | Cypher J6 / USM J1 pin | USM J3/J4 and HID J3 pins | Carrier J5 / ENC J2 |
| --- | --- | --- | --- |
| TCK | 30 | 41 and 10 | column 7, Row A |
| TMS | 29 | 37 and 14 | column 9, Row A |
| CPLD_RESET_N | 21 | 27 and 24 | column 8, Row B |

USM `R1` is TCK 10 kohm pull-down; `R2` is TMS 10 kohm pull-up; `R3` is reset 10 kohm
pull-up. These establish idle bias, not impedance-matched loads. Broadcasts reach the
bottom hub, but Plugboard leaves non-GND contacts NC.

### Suggested USM sentence - NOT applied

Cypher's specification describes the logical middle hop, but USM's own text does not explicitly
spell out the pin-to-pin join. Suggested addition after its `Design_Spec.md` line 156:

> USM connects `J3` pin 33 and `J4` pin 33 (`TDO_INPUT`) to `J3` pin 22 and `J4` pin 22
> (`TDI_OUTPUT`), carrying the Input-role ENC module's TDO to the Output-role ENC module's
> TDI regardless of physical board order.

This would clarify the intended connection, not reassign pins. The review confirms documented
allocations/routing, NOT schematic copper continuity; absence of the sentence is not evidence
of an open circuit.

### JTAG evidence

All paths below are relative to `design\Electronics\`.

- `Cypher\Board_Layout.md:255-282`; `Cypher\Design_Spec.md:550-570`.
- `User_Settings_Module\Board_Layout.md:49-138`; `Design_Spec.md:154-174`.
- `Cypher-Input\Design_Spec.md:415-423`; `Board_Layout.md:136-140`.
- `Cypher-Output\Design_Spec.md:421-429`; `Board_Layout.md:131-135`.
- `Encoder_Module\Board_Layout.md:158-176`.
- `Cypher-Plugboard\Board_Layout.md:70-75`.

## Two exact diagram labels - NOT changed

File: `design\Diagrams\usm-connector-topology.drawio`.
Page: `USM Connector Topology`.

- Shape `plugboard`, approximately line 31: `JTAG spoke terminator (R1-R3)`.
- Edge `e7`, approximately line 67: its label includes
  `JTAG (spoke terminates, R1-R3)` on the Plugboard/USM-bottom connection.

Alex confirmed these labels also appear in the linked existing PNG. They conflict with
GND-only Plugboard and USM-local passives. Correcting their placement wording is suggested;
no topology redesign is proposed or authorised. If approved later, keep the source and
rendered image consistent.

The stack-configuration drawing's Pass 1/Pass 2 labels describe jack assembly/harness paths,
not PCB signal routing. Opposite physical HID orderings in illustrations are valid.

## Earlier work completed since checkpoint 198

- Updated the three relevant Squad policies for Git limits, non-permanent deletion, and
  repository directive/Squad-state bootstrap. Their intended index timestamps were corrected.
- Reconciled four canonical todos to done: `merge-ctl-dock-usb-allocation`,
  `merge-update-ctl-board`, `merge-update-top-level-docs`, `jdb-ft232h-3v3-vregin`.
  Completed detail files were archived and their live index links removed.
- Kept `cpld-production-replacement` pending. Removed `(v2.0)` from the two CPLD/FT232H
  task titles with user approval.
- User clarified that `.squad` is Squad-owned: routine edits there do not need repeated
  permission. This does not authorise design-file edits or write Git commands.
- Governed Squad decisions already record that ownership rule, MAX 10 sequencing, the direct
  patch-jack loom, and the settled USM interface authority. Do not persist duplicates simply
  because a compacted session does not display every memory.

Database snapshot: 161 todos, 215 dependencies; 43 pending, 2 in progress, 112 done, 4 blocked.
`usm-template2-template1-unification-review` remains pending in canonical tracking despite its
now-obsolete architectural premise. No todo status, SQL seed, dependency or detail file was
changed during the USM rectification or this shutdown checkpoint.

## Verification and persistence

Markdownlint passed on the three modified design files; `git diff --check` passed.
A focused validator initially assumed global MPN-row uniqueness in the consolidated BOM.
That assumption was too strong: existing separate board allocations can share an MPN.
The corrected read-only validator passed, checking one allocation for each USM J1-J4 reference,
USM quantities 1/3, touched-row System quantities 3/4, preserved supplier codes, obsolete JST
removal, Output source wording and dates. No extra design edit was needed.

Before checkpoint creation, the tracked diff contained only the three design documents plus
`.squad\memory\index.json` and `.squad\memory\audit.jsonl`. Earlier morning work no longer
appeared in that diff; do not infer or claim who committed it.

This handoff is self-contained: no session-only agent result, machine path or raw session ID
is needed to resume. Checkpoint 199, its index entry, current plan and current handoff are
the persistence set. Highest checkpoint is now 199; next is 200. The index, not an older
informational counter in a directive, determines numbering.

## Next actions when the user returns

1. Resume from the existing JTAG explanation, not another pin-map unification review.
2. Await explicit approval before applying the USM middle-hop sentence or the two diagram
   labels. Neither is an open architecture decision.
3. If directed to close the USM todo, synchronise its canonical tracking layers and archive
   according to repository rules; do not silently close it during resume.
4. Proceed to keyboard/keys and four-colour illumination PoC planning when the user is ready.
   MAX 10 remains after PoC/LED decisions AND completion of the current Cypher merge.
5. Do not probe `.recycle-bin` or `.copilot\discussions`, rewrite historical DECs/checkpoints,
   change approved maps, or run write Git commands without the required live approval.
