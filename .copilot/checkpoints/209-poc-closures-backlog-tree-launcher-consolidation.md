# Checkpoint 209 - PoC pre-capture closures, backlog tree re-ordering, launcher consolidation phase 1

**Recorded:** 2026-12-21
**State:** The keyboard/LED PoC and encoder-module designs have all squad-side pre-capture
closures complete. The backlog was re-structured per owner direction (new PoC tasks, corrected
dependency chains, consolidated deep-review process) and frozen pending the owner's tree review.
Launcher consolidation phase 1 is built and dry-run verified; the vision declaration is in both
current launchers. DEC-110 seals the PoC input-protection rejection. Library validation stands at
159/159/136/136, all four formats exit 0.

## 1. T521 SRC-01 closed (2026-12-20)

- Morgan's datasheet pre-verification (KEMET T2076_T52X-530): PASS on all 11 requirement rows, no
  FAILs; eight non-datasheet items deferred to the bulk-caps PoC bench per owner direction.
- Owner confirmed `T521B106M016ATE100` as SRC-01; the clarifications-r9 §3 SRC-01 row is CLOSED;
  the decision is merged in `.squad/decisions.md` (Scribe pass-2 follow-up).

## 2. Library work (2026-12-20 / 2026-12-21)

- SK6812MINI-E imported from the owner-re-supplied `LIB_4960.zip` — all five NONARY gates PASS;
  `4960` -> `SK6812MINI-E` equivalence recorded; source retired. Library now 159/159/136/136.
- SIT1602: full `.mod` rebuild (correct-scale graphics, pads, pin-1 marker) + model-ref convention
  fix (`${KICAD10_3DMODEL_DIR}` dangling path normalised; `.step` -> `.stp`).
- MAX10 `10M04SCE144I7G`: verified CAPTURE-COMPLETE (145-pin symbol both formats, footprint, 3D
  both stores) — the earlier readiness claim of a missing E144 symbol was wrong.
- Alignment-hole finding resolved: purely a legacy `.mod` representation difference for
  non-functional mechanical holes; no data wrong; no re-download; naming untouched (owner ruling).
- Naming decision (owner): compiled library is named/registered `EnigmaNG` (option (a): dual
  registration stays, NO mass re-prefix — "work for the sake of it without any tangible
  benefit"). `EnigmaNG` nickname already registered in the Power Module project tables.
- 20-symbol qualifier mismatch RESOLVED (owner: "resolve it now"): aligned to bare style; 0
  mismatches/disagreements across all 158 comparable symbols; measured set corrected in
  LIBRARY_NOTES (16 restored + alias + 3 pre-existing cases).
- Owner refreshed his local private backups with the latest library files (his action, 2026-12-21).
  Backups kept until the library is physically used in capture/layout (owner rule).

## 3. Backlog tree re-ordering (2026-12-20 / 2026-12-21)

Owner-directed restructuring, all synced across session DB / `index.md` / `todos.sql` / `deps.sql`:

- NEW tasks: `poc-board-design` [in_progress], `encoder-module-poc-board` [pending, distinct
  parent], `rotor-block-assembly-discussion` [pending, queued future topic: encoder module per
  rotor, I2C config, bidirectional actuation], `requirements-definition-review` [pending],
  `deep-design-review-process` [pending, recurring review-fix-review until two consecutive clean
  full runs — replaces numbered review-pass-11/12 + gate].
- `cypher-input-led-independent-rgb-pwm-review` -> BLOCKED on the two PoC boards;
  `encoder-module-pin-agnostic-redesign-review` -> in_progress sub-task of
  `encoder-module-poc-board`; `design-discussion-merge` depends on the LED review;
  `extension-mechanical-usage` depends on `design-discussion-merge`; `cpld-production-replacement`
  depends on `encoder-module-poc-board` (MAX 10 = replacement candidate).
- Owner-corrected review spine (cycle resolved): IER-1 -> consolidate-design-spec-content ->
  merge-final-review -> post-merge-final-design-bom-sweep -> deep-design-review-process ->
  IER-2 -> (leads into per-component mechanical design sub-tasks).
- `requirements-definition-review` + `design-docs-current-only-sweep` both gated on
  merge-consistency-review.
- Tree diagrams rev 1-4 in `.copilot/discussions/backlog-dependency-tree/` (owner's layered format:
  in-progress top row, dependencies only in rows above); rev 4 current. Owner's structural blueprint
  (per-board stage chain, Enigma-NG Device task tree, GitHub Issues migration) captured in
  `task-structure-blueprint.md`. TODO CHANGES FROZEN pending the owner's full tree review.

## 4. Bench test plan + PoC design closures (2026-12-20 / 2026-12-21)

- `poc-bench-test-plan.md` v1.1: 11 tests (PST-01..PST-11) with tools, settings, criteria, result
  sheets, evidence rules, DEC evidence-package checklist. Owner instrument inventory integrated
  (thermal camera, 100 MHz FFT scope, 3 DMMs, calipers, 2x 30 A current-limited PSUs, 2x digital
  loads, USB-Blaster + Quartus host, 8/12-channel logic analyser TBC).
- Blaster JTAG header pin map FROZEN (R9 §5.7.1, from `g_usb_blstr_v2.5-876789.pdf`):
  1 TCK / 2 GND / 3 TDO / 4 VCC(TRGT)=3V3_ENIG via 0 R / 5 TMS / 6-8 NC / 9 TDI / 10 GND;
  2.54 mm 2x5 THT, pin 1 top-left.
- JTAG source selection: owner's BREAK-OFF TAB idea ADOPTED (R9 §5.7.1) — on-board FT232H circuit
  on a routed-slot breakaway tab; Blaster header in line at the break on the buffer-input nodes;
  buffer star stays on the main board; physical irreversible exclusivity; 3 boards = natural A/B.
  Mux + 0-ohm links demoted to documented rejected alternatives.
- Input-protection chain: CONSIDERED AND REJECTED (owner) — sealed in DEC-110
  (`design/Design_Log/DEC-110_poc-input-protection-rejected.md` + index row). PoC board carries no
  protection population; PST-01 has a mandatory DMM polarity check; bench limit 2.0 A @ 5.0 V
  (0.5 A first power-up) is the sole overcurrent defence.
- I2C provisions: SDA = USM J1-47 (FPGA 110), SCL = USM J1-45 (FPGA 111); 2x6 shrouded IDC box
  header + 12-way ribbon to Pi GPIO adapter (SDA=GPIO2, SCL=GPIO3); `PI_5V_FEED` 0 R positions DNP
  by default (budget caveat vs 2.0 A bench limit); ribbon GNDs common the planes. Roles: PoC/encoder
  FPGA always SLAVE; Pi Test Controller MASTER; control mechanism deferred to a future owner
  discussion. PI SCOPE RULE: the Pi is attached ONLY for PST-11 and firmware/software work — all
  other tests assume no Pi attached.
- PST-05 criteria (owner): primary = LOGGING operational surface temps against a ~20-30 degC
  expectation band; owner-provided assumed public IEC 62368-1 details (plastic TS1 77 degC,
  aluminium 60-70 degC, TS2 +10K) recorded as ABSOLUTE MAX only, pending verification; 85 degC
  KO-CAP gate kept as secondary certification-headroom check.
- Parts sourcing worksheet v1.1: `poc-parts-sourcing-table.md` (12 rows incl. break-off-tab and IDC
  provisions; SRC-15 absent = rejected). Presented to the owner for sourcing + feedback; feedback
  pending.

## 5. Readiness review (Alex, 2026-12-20)

Pre-schematics review of both discussions: LED theming CONFIRMED; power/JTAG/I2C were PARTIAL and
are now all closed per section 4. Encoder module finalisable modulo the owner's capture
authorization; keyboard/LED PoC pre-capture gates all closed. Capture go-decision and instrument
inventory are owner-triggered only (owner process rule 2026-12-21: do not push these).

## 6. Launcher work (2026-12-20 / 2026-12-21)

- Perf-capture failure root-caused and FIXED: strata serves `/metrics` as JSON, the poller parsed
  Prometheus text (0 matches, silent no-op). JSON-first parsing + flush-per-sample + failure
  warning; verified live. Fix effective from the next launcher start.
- Initial/partial perf entry recorded in `performance-log.md` with the owner's verbatim comment
  ("this session does indeed feel very much quicker..."); marked uninterpretable vs baseline per the
  no-guess-work rule.
- VISION: root cause confirmed — the CLI treats BYOK models as text-only unless declared.
  `COPILOT_PROVIDER_VISION=true` added to BOTH current launchers (effective next launch).
- Consolidation phase 1 (owner-approved): backup at `temp/agent-launcher-backup-2026-12-21/`;
  NEW `launch-copilot.ps1` (main: online|strata|llamacpp, per-PID providers config with vision
  capability, stale-temp sweep, identity-checked cleanup), `launch-strata.ps1` (provider lifecycle,
  readiness, JSON handoff), `launch-strata-perf.ps1` (detached poller). Dry-run verified against
  the live server (reuse, model read-back, handoff + config written, no orphans). Old scripts stay
  working until the consolidated path is proven. Phase 2 (llama) pending a proof session.
- PLANNED: basalt variant (`D:\basalt-v0.9.0`, model
  `D:\basalt-v0.9.0\models\Qwen4-35B-A3B-NVFP4.basalt`, NVFP4 GPU acceleration) recorded in
  `agent-launchers/index.md` — to be added after the consolidation is proven.
- PLANNED (owner note, 2026-12-21, apply in the next strata session after review): the `online`
  provider option should default to resuming the owner's current online session (session ID provided
  by the owner — NOT persisted here per the repo-state sanitisation rule; retrieve at apply time)
  and use a default prompt calling out that offline sessions have progressed the known-working
  todos, so the session must review all changes since its last known checkpoint.

## 7. Owner process rules (2026-12-21)

- Do NOT push the capture go-decision or the instrument-inventory check until the owner raises them.
- No protection-chain residue anywhere in the PoC design definitions (rejected items must be worded
  so future sessions cannot mistake them for missing/deferred work).
- Launcher changes require a backup before consolidation edits (done); old scripts retired only
  after the new path is proven.

## 8. Open items for the next session (priority order, owner-stated)

1. Review WITH the owner whether the new consolidated scripts worked as expected (proof session).
2. If proven: discuss + apply the online-provider changes (session resume + default-prompt callout,
   section 6), then implement the llama.cpp consolidation (phase 2).
3. Then research + implement the basalt variant (section 6).
4. Re-present the component sourcing table to the owner; his sourcing feedback is pending (some
   components he suspects may be documented incorrectly).
5. Owner's full backlog tree review (todo changes frozen until then).
6. Capture go-decision + instrument inventory: owner-triggered only.

## Settled context (carried forward)

- Library validation baseline: 159/159/136/136, all exit 0; LIBRARY_NOTES current and lint-clean.
- Git is owner-only (SECONDARY); the owner has been committing reviewed changes throughout.
- Offline model policy: omit model parameters on all spawns.
- Next DEC entry after DEC-110: DEC-111.
