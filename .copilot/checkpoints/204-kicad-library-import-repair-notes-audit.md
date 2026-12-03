# Checkpoint 204 - KiCad library import, load repair and LIBRARY_NOTES audit

**Recorded:** 2026-12-03T00:15:00+00:00
**State:** Paused for overnight run and morning shutdown (owner travelling). The owner-approved
library work is complete and verified: T521 and the QTS `-K` 3D model are imported in every
format, every pre-existing load-breaking defect in `SamacSys_Parts` is repaired, and
`LIBRARY_NOTES.md` is fully audited and current. The PoC is still at R9 and the module at R5,
both awaiting owner review. Nothing is committed or staged by Squad.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint, the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`, then:

- `src\Electronics\Library\LIBRARY_NOTES.md` (sections "Library sync status" and
  "Import Notes for Agents")
- `.copilot\agent-scripts\index.md` (sections for `import_kicad_part.py`,
  `repair_kicad_sym.py` and `repair_kicad_library.py`)
- `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` Entries 29-40 and the
  PoC README sourcing register (only because the owner has raised that discussion)

Then take the owner's answers to "Owner decisions pending" below, and start TEMPEST when the
owner is ready (it is not blocked by any library item).

## Completed since checkpoint 203

- **PoC and module (before this library work):** PoC R8 and R9 (keycap inputs, Entries 25-36),
  module R5, the owner-accepted keyboard template `enigma-ng-keyboard-clearance-preview.json`
  (Entries 37-38), and the Entry 39/40 sourcing work. See the current plan section for
  details. The only open owner question there is to confirm `T521B106M016ATE100` for SRC-01.
- **Datasheet script (Jordan):** `generate_markdown_datasheets.py` gained `--local-only`
  (no design index rewrite) plus three fixes. The owner staged that change.
- **Import script (Jordan):** new `.copilot\agent-scripts\import_kicad_part.py` with
  `test_import_kicad_part.py`. It implements NONARY STEP A-E: dry-run by default, `--apply`
  with a timestamped backup under `temp\`, new/legacy format fallback, `--check-notes` audit and
  `--retire` (move only). Round-trips 11/11 exact.
- **Parts imported (Jordan, insertion-only, verified against the pre-import backup):**
  - `T521B106M016ATE100` symbol in `.kicad_sym`, `.lib` and `.dcm`; footprint `T521B` in
    `.pretty` and `.mod`; model `T521B106M016ATE100` in `SamacSys_Parts.3dshapes` (`.stp`) and
    `3D_Models` (`.step`). Pads 1.8 x 2.23 mm at +/-1.46 mm, pin 1 anode = pad 1, matching
    `KEM_T2076_T52X-530_Datasheet.md`.
  - `QTS-025-01-L-D-A-K` 3D model in both model folders. The existing QTS footprint still
    references the non-K model (owner decision 2).
- **Library repair (Morgan; coordinator-verified):** the library did not load in KiCad 10 even at
  HEAD. New `repair_kicad_library.py` (imports `repair_kicad_sym.py`) fixed:
  - `.kicad_sym`: `3310P-001-503L` spliced inside `1123684-7`; unterminated inch-mark strings in
    the `1211` and `RS1-05-G` descriptions (rebuilt from `.dcm`); displaced/nested/line-reversed
    `3034TR`, `B82806D0060A120`, `PA4343.333NLT`, `0ZRB0600FF1A` and `ERJ-3EKF2263V` blocks;
    three stray `)`.
  - `.dcm`: 19 blank lines. `.pretty`: UTF-8 BOM in `CAPC5750X280N.kicad_mod`.
  - `.mod`: scientific-notation numbers in four modules; duplicate malformed `CAPC3216X190N`;
    `$EndLIBRARY` moved to the end (nine modules were after it).
  - Coordinator checks with KiCad 10 `kicad-cli`: `.kicad_sym` exit 0, 158 unit SVGs
    (154 symbols); `.lib` + `.dcm` exit 0, 154 symbols; `.pretty` 129/129; `.mod` 111/111.
    Brackets balanced; symbol names (154), MPNs (140) and `.mod` names (111) unchanged; T521
    block unchanged; `.dcm` diff removes blank lines only; `--validate` reports already clean.
  - Backups: `src\Electronics\Library\temp\_import_backup_*` and
    `temp\_repair_backup_20261203T000248Z\` (git-ignored; kept for owner review).
- **LIBRARY_NOTES.md audit (Sam; coordinator-verified):** full rewrite from a programmatic parse;
  155 inventory rows; counts, naming equivalences and a footprint-vs-model table corrected; a
  "Library sync status" section (fixed defects, remaining divergences, sync gaps); Import Notes
  rules 6 (`import_kicad_part.py`) and 7 (`repair_kicad_library.py --validate` after any library
  change). Lint exit 0. `--check-notes`: 0 symbols, footprints or models missing from the notes;
  142 issues remain, all pre-existing sync gaps (2 are rows that correctly use standard KiCad
  footprints).
- **Temp sources retired:** the three zip copies and their extracted folders were moved to
  `.recycle-bin\library-retired-20261203\`. Discussion-folder originals and `LIB_4960.zip` are
  untouched.
- **Rule recorded:** `LIBRARY_NOTES.md` must be updated with every library change (owner).

## Library counts (after repair)

| File / directory | Count |
| :--- | :--- |
| `SamacSys_Parts.kicad_sym` | 154 symbols |
| `SamacSys_Parts.lib` | 154 `DEF` (153 shared with `.kicad_sym`) |
| `SamacSys_Parts.dcm` | 139 `$CMP` |
| `SamacSys_Parts.mod` | 106 `$INDEX`, 111 `$MODULE` (all unique) |
| `SamacSys_Parts.pretty` | 129 footprints |
| `SamacSys_Parts.3dshapes` | 84 `.stp` |
| `3D_Models` | 134 files |

## Owner decisions pending

1. Confirm `T521B106M016ATE100` as the SRC-01 selection (Entry 40 recommendation).
2. Should the existing QTS footprint reference the new `QTS-025-01-L-D-A-K` model instead of the
   non-K model?
3. Regenerate the T521 legacy `.lib` pin names as `+`/`-` (the vendor file names both pins `~`;
   `.kicad_sym` already uses `+`/`-`)?
4. Licensing: SamacSys clause 3 forbids distributing models usable as PCB library components
   outside your own company, which conflicts with a public repository. CADENAS terms not read.
5. Re-download `ERM8-010-05.0-S-DV-K-TR` (the only re-download candidate: `.lib` entry commented
   out and pins differ). Then decide whether to resolve the 17 `.lib`/`.kicad_sym` pin-position
   mismatches (14 mirrored top-to-bottom: `10164227-1004A1RLF`, `1674231-1`, `2007435-1`,
   `2195630015`, `3034TR`, `48406-0003`, `7499111121A`, `B3F-1070`, `B6B-PH-K-S_LF__SN_`,
   `F52Q-1A7H1-11015`, `PH1-05-UA`, `POE600F-12LB`, `RS1-05-G`, `SM04B-SRSS-TB_LF__SN_`; other:
   `NE555DR`, `PG151101S11`, `TMMH-115-01-L-D-ES`) and the 3 `.mod`/`.pretty` pad mismatches
   (`3034TR`, `SOIC127P600X175-8N`, `SQT-115-01-L-D-RA`).
6. Fix the non-breaking sync gaps: 16 symbols missing from `.dcm`; 21 `.pretty` footprints
   missing from `.mod` and 3 the other way; 5 modules missing from `$INDEX`; 3D model mirroring
   gaps; an absolute model path in `SOT95P240X120-3N`.
7. Proposed NONARY updates: legacy `.mod` model offsets are inches (KiCad 10 reads mm);
   `$EndLIBRARY` must be last; one 3D extension per folder; use the import and repair scripts.
8. Sam's open questions: `SG73S1ERTTP4702D` manufacturer (ROHM or KOA); `1674231-1` versus BOM
   `1-1674231-1`; `435F12012IET` and `750318938` have no symbol; meaning of the QSS/QTS `-GP` and
   `-A` suffixes.

## Next actions

1. Present the owner decisions above when the owner returns; act only on explicit approval.
2. TEMPEST discussion (T-1 to T-9) can start whenever the owner is ready.
3. After any further library change: run `import_kicad_part.py` (dry run, then `--apply`),
   `repair_kicad_library.py --validate`, `import_kicad_part.py --check-notes`, and update
   `LIBRARY_NOTES.md` in the same change.

## Rules carried forward

- Everything in the discussions is a proposal. No production design, BOM, DEC or canonical todo
  edits, and no commits until the owner says "Let's lock this in" or "Save state".
- Never read or list `.recycle-bin\` or the discussion `KiCAD\` subfolder; deletions are moves to
  `.recycle-bin\` only.
- `LIBRARY_NOTES.md` is updated with every library change.
- Component data: local Markdown, then local PDF, then ask the owner; no web.
- Lint from the repo root: `.\node_modules\.bin\markdownlint.cmd <file>`.

## State

Canonical todo totals unchanged: 161 todos / 216 dependencies; 41 pending, 3 in progress, 113
done, 4 blocked. Session-only todos for this work are done and were not added to the canonical
files.

Git: nothing committed by Squad and no commit authorised. The owner staged checkpoints 200-203,
plan, handoff, `generate_markdown_datasheets.py` and other earlier work. Unstaged: the library
files, `LIBRARY_NOTES.md`, the four new scripts, `agent-scripts\index.md` edits, plan, handoff,
the checkpoint index and this checkpoint. `.kicad_sym` and `.lib` are Git LFS objects.

Highest checkpoint is 204; next is 205.
