# Agent Scripts — Index

Scripts in this folder are used by Copilot agents to automate KiCAD library management and documentation generation for the Enigma-NG project.

## Private Library Prerequisite

Before using these scripts to import, repair, convert or audit the project library, restore
the private library at `src\Electronics\Library`. It is not included in a public clone: request
access from the repository owner, who provides it privately on a per-request basis subject
to third-party licensing restrictions.

Follow [KiCad Setup and Private Library](../../README.md#kicad-setup-and-private-library)
for the directory structure and `ENIGMAN_FOOTPRINT_DIR` configuration. The variable configures
KiCad's project library references; it does not change the scripts' repository-relative
library location. Preserve the existing ignore rule and do not force-add library contents.
Scripts unrelated to the library, such as datasheet conversion, do not require this asset.

---

## bisect_kicad_sym.py

**Purpose:** Bisects a `.kicad_sym` file to find symbol blocks that fail to load. Parses the file
into top-level symbol blocks (string-aware paren matching), probes subsets with
`kicad-cli sym export svg`, and reports the failing symbol(s). Read-only.

**Usage:**

```powershell
python .copilot\agent-scripts\bisect_kicad_sym.py <sym-file> <kicad-cli> <workdir>
```

**Notes:**

- Generic diagnostic for any `.kicad_sym` file; developed during the 2026-12-19 library repair
- For whole-library repair prefer `repair_kicad_library.py --validate`, which does per-item
  bisection internally; use this when triaging a hand-edited or freshly imported file in isolation
- `test_sym_variants.py` (retired to `.recycle-bin/agent-scripts-retired-20261219/`) imported its
  `parse_blocks()` helper; nothing currently indexed depends on it

---

## bisect_lib.py

**Purpose:** Bisects a legacy `.lib` file to find `DEF` blocks that fail `kicad-cli sym upgrade`.
Builds minimal libraries (header + subset of `DEF` blocks) in the output directory and reports
which single blocks (or minimal prefix) fail. Read-only.

**Usage:**

```powershell
python .copilot\agent-scripts\bisect_lib.py <lib> <kicad-cli> <outdir>
```

**Notes:**

- Generic diagnostic for any EESchema-LIBRARY-format `.lib` file
- Companion to `bisect_kicad_sym.py` for the legacy format

---

## bom_append_new_boards.py

**Purpose:** Appends per-board BOM rows from each board's own `Design_Spec.md` `§Bill of Materials`
table into `design/Electronics/Consolidated_BOM.md`, mapping each board's 12-column schema
(RefDes | Specification | MPN | Manufacturer | DigiKey PN | Mouser PN | JLCPCB PN |
Alt Supplier + PN | Notes | Footprint Available | Footprint Downloaded | Qty) onto the
Consolidated BOM's wider per-board-Qty-column schema. Edit the `boards` list at the top of the
script (board folder name → consolidated board code) before running.

**Usage:**

```powershell
python .copilot\agent-scripts\bom_append_new_boards.py
```

**Notes:**

- Reusable whenever a new board's BOM is ready to fold into the Consolidated BOM (saved as a
  reusable script during the checkpoint-197 top-level docs merge sweep)
- Appended rows are NOT deduplicated against existing shared-component rows — run a manual
  reconciliation pass afterwards if components are shared across boards
- System Qty for appended rows equals that board's own per-board Qty (assumes one board per
  system); adjust manually for boards present multiple times per system or variant-specific boards
- Only pulls the board's own BOM table — per-variant-only parts are not pulled and must be
  merged separately; retiring-board column removal is a separate one-off transform

---

## convert_mod_to_pretty.py

**Purpose:** Converts a KiCAD legacy `.mod` footprint library into individual `.kicad_mod` files inside a `.pretty` directory, using KiCAD's `pcbnew` LEGACY plugin.

Also provides backport mode to re-append `.kicad_mod` files back into a `.mod` file (Step 3 of the library upgrade workflow).

**Usage:**

```powershell
# Forward conversion: .mod → .pretty
python convert_mod_to_pretty.py <input.mod> <output.pretty/>

# Backport mode (Step 3): .kicad_mod → appended to .mod
python convert_mod_to_pretty.py --backport <source.pretty/> <output.mod>
```

**Notes:**

- Requires KiCAD 10.0 Python at `C:\Program Files\KiCad\10.0\bin\python.exe`
- `FootprintSave` on SEXP-loaded footprints hangs in both KiCAD 9.0 and 10.0 (known bug). Use pure text extraction for backports instead.
- `backport_kicad_mod_to_legacy()` at line 94 is broken due to this hang; use `fp_backport_step3.py` or direct text manipulation as the workaround.

---

## extract_sym_pins.py

**Purpose:** Extracts pin and property details for one named symbol from
`src\Electronics\Library\SamacSys_Parts.kicad_sym` (string-aware balanced block extraction).
Prints a compact summary only.

**Usage:**

```powershell
python .copilot\agent-scripts\extract_sym_pins.py <SYMBOL_NAME>
```

**Notes:**

- Without an argument it defaults to the 2026-12-19 debug symbol; always pass a symbol name
- Read-only; complements `repair_kicad_library.py --compare-lib` when spot-checking a single
  symbol's pins, types and properties

---

## fp_backport_step3.py

**Purpose:** Step 3 helper — backports specific named footprints from `SamacSys_Parts.pretty/` into `SamacSys_Parts.mod` by saving each to a fresh temp `.mod` file.

It extracts the resulting `$MODULE` block as text and appends it to the main `.mod`. Avoids the legacy plugin hang on the `7448031002` entry.

**Usage:**

```powershell
python fp_backport_step3.py
```

**Notes:**

- Hardcoded paths point to the repo's `SamacSys_Parts.mod` and `.pretty/`
- Requires KiCAD 10.0 `pcbnew` module accessible on the Python path
- This script was superseded by direct text extraction from SamacSys zip files once the root issue (LEGACY plugin hang on SEXP-loaded footprints) was confirmed. Kept for reference.

---

## fp_convert_one.py

**Purpose:** Single-footprint subprocess converter. Loads one named footprint from a `.mod` file and saves it as a `.kicad_mod` file in a `.pretty` directory.

Runs as a child process so that a KiCAD plugin crash or hang only kills the child, not the calling batch process.

**Usage:**

```powershell
python fp_convert_one.py <mod_path> <footprint_name> <pretty_dir>
```

**Exit codes:**

| Code | Meaning                                |
| ---- | -------------------------------------- |
| 0    | Success — prints `OK`                  |
| 1    | Unhandled exception                    |
| 2    | `FootprintLoad` returned `None`        |
| 3    | Footprint name not found in the `.mod` |

**Notes:**

- Requires KiCAD 10.0 Python and `pcbnew`
- Called by the batch conversion workflow. Can also be run manually to convert a single entry.

---

## generate_markdown_datasheets.py

**Purpose:** Generates structured Markdown datasheet files from component PDF datasheets.

Reads PDFs from `design/Datasheets/`, extracts key content using `pdfplumber`/`pypdf`, and writes/updates the inventory at `design/Datasheets/_generated_markdown_inventory.json`.

**Usage:**

```powershell
# Default: convert the given PDFs (or every design/Datasheets/*.pdf) and rebuild the inventory
python generate_markdown_datasheets.py [<pdf> ...]

# Local-only: convert only the given PDF(s); the inventory is not touched
python generate_markdown_datasheets.py --local-only <pdf> [<pdf> ...]
```

**Local-only mode (`--local-only`, alias `--no-inventory`):**

- Writes `<name>.md` beside each given PDF and never rebuilds or modifies `_generated_markdown_inventory.json`
- Use for PDFs outside `design/Datasheets/` (e.g. datasheets supplied under `.copilot/discussions/`)
- Requires at least one PDF path; every path must be an existing `.pdf` file, otherwise it exits with an error before writing anything
- A PDF inside `design/Datasheets/` is still converted, but a warning is printed because the inventory will not reflect it; run again without `--local-only` to refresh the inventory
- Run `python generate_markdown_datasheets.py --help` for the full option list

**Notes:**

- Requires `pdfplumber` and `pypdf` Python packages
- Resolves the repo root from the script's own location, so it runs from any working directory; relative PDF paths resolve against the current working directory
- Explicit PDF paths are validated (existing `.pdf` file) before anything is written, in both default and local-only modes
- `_generated_markdown_inventory.json` is the full datasheet index — do not delete or truncate it
- Manual PDF-to-MD mappings are defined near the top of the script for multi-catalogue PDFs (e.g. Glenair 807)
- When searching for part details, prefer: markdown datasheet → local PDF → online (in that order)

---

## import_kicad_part.py

**Purpose:** End-to-end importer for vendor KiCad downloads (SamacSys, SnapEDA, CADENAS, Ultra Librarian) into
`src/Electronics/Library/SamacSys_Parts.*`. It follows the NONARY workflow (`.copilot/directives/nonary.md`): STEP A extract, STEP B detect, STEP C
check what already exists, STEP D/E apply only what is missing, then the Completeness Gate. Every part ends up in all four formats (`.kicad_sym`,
`.lib` + `.dcm`, `.pretty`, `.mod` `$INDEX` + `$MODULE`), with the 3D model in `SamacSys_Parts.3dshapes/` (`.stp`) and `3D_Models/` (`.step`). If a
source supplies only one format, the script generates the other: NEW → LEGACY with built-in converters, and LEGACY → NEW with `kicad-cli sym upgrade`
/ `fp upgrade`.

**Usage:**

```powershell
# Dry run (default): plan, convert and validate in temp/_import_work/ only
python .copilot\agent-scripts\import_kicad_part.py <vendor.zip> [<model.zip> ...]

# Apply: back up, insert, validate (rolls back automatically on failure)
python .copilot\agent-scripts\import_kicad_part.py --apply <vendor.zip> [<model.zip> ...]

# Rename the footprint or model when a vendor name clashes or is unhelpful
python .copilot\agent-scripts\import_kicad_part.py --apply --footprint-name NEW --model-name NEW <vendor.zip>

# Read-only audit: LIBRARY_NOTES.md coverage + four-format sync gaps (exit 1 if issues)
python .copilot\agent-scripts\import_kicad_part.py --check-notes

# Retire temp/ zip copies + extracted dirs to .recycle-bin\library-retired-YYYYMMDD\
python .copilot\agent-scripts\import_kicad_part.py --retire <vendor.zip>            # preview
python .copilot\agent-scripts\import_kicad_part.py --retire --apply <vendor.zip>    # move
```

**Modes and options:**

- (none): Dry run. No library file is touched. Scratch goes to the git-ignored `temp/_import_work/<ts>/`
- `--apply`: STEP A copies each zip into `temp/` and extracts it to `temp/_<source>_extracted/<ZIPNAME>/`. Every library file to be modified is backed
up to `temp/_import_backup_<ts>/` (with `MANIFEST.txt`). The script then inserts, proves each edit is a pure insertion, and validates with kicad-cli.
  Any failure restores the backups
- `--check-notes`: Read-only audit of `LIBRARY_NOTES.md` and the four library formats (see below)
- `--retire`: Preview the move of the temp zip copies and extracted dirs; add `--apply` to actually move them (plus `--include-work` for
  `_import_work/`). Never deletes anything and never lists `.recycle-bin/`
- `--footprint-name`, `--model-name`: Rename the imported footprint or model, including model refs and `$SHAPE3D` paths
- `--source`: Override the detected vendor kind (`samacsys`, `snapeda`, `cadenas`, `ultralibrarian`, `vendor`)
- `--legacy-symbol-source`, `--legacy-footprint-source`: `vendor` (default): use the vendor's `.lib` / `.mod` when present. `generated`: convert from
  the modern file
- `--pretty-format`: `raw` (default; vendor bytes, the prevailing `.pretty` convention) or `upgraded` (kicad-cli normalised)
- `--footprint-ref-style`: `prefixed` (default, `SamacSys_Parts:<fp>`) or `bare` for the symbol Footprint property
- `--kicad-cli`: Path to kicad-cli (default: KiCad 10, or the `KICAD_CLI` environment variable)

**Completeness Gate:** the report lists every asset as `ADD`, `present`, or `GAP pre-existing` for each format: `.kicad_sym`, `.lib`, `.dcm`,
`.pretty`, `.mod` `$INDEX`, `.mod` `$MODULE`, `3dshapes` and `3D_Models`. If an asset is already present, the script compares it with the zip (pins:
number, name, type, position, orientation; pads: number, type, shape, position, size, drill, layers) and reports any differences. It never replaces
existing assets. Exit codes: `0` OK, `1` plan errors or `--check-notes` issues, `2` failure (rolled back).

**`--check-notes` reports:**

- `.kicad_sym` structural health (string-aware paren depth, unterminated strings, nested symbols)
- symbols in `.lib` but not `.kicad_sym` and vice versa, plus `.lib` / `.dcm` mismatches
- `.dcm` lines KiCad rejects
- `.pretty` vs `.mod` `$MODULE` / `$INDEX` gaps, duplicates, and blocks after `$EndLIBRARY`
- `3dshapes` vs `3D_Models` mismatches, missing or absolute model refs, and unloadable `.pretty` files
- symbol Footprint properties pointing at missing footprints
- library items absent from `LIBRARY_NOTES.md`, and inventory rows that reference absent items

**Notes:**

- Stdlib Python 3 only. Resolves the repo root from the script's own location.
- Library files keep their encoding and line endings. Edits are insertions only: a `.kicad_sym` block goes before the final `)`, `.lib` before `#End
  Library`, `.dcm` before `#End Doc Library`, the `.mod` `$INDEX` entry before `$EndINDEX`, and the `$MODULE` block before the first `$EndLIBRARY`.
- The `.kicad_sym` block comes from `kicad-cli sym upgrade`, so it matches the library's tab-indented `(version 20251024)` format.
- `.mod` `$SHAPE3D` `Of` offsets are written in inches (library convention). KiCad 10's legacy reader interprets them as mm, and validation accounts
  for this.
- Converters fail loudly on anything they cannot represent, so nothing is written partially. Examples: derived symbols, custom pad shapes, and filled
  arcs over 180°. Unfilled symbol arcs over 180° are split in two, and roundrect pads become rect (with a warning).
- If a library file already fails to load in KiCad (pre-existing damage), the importer checks the pre-image. It reports the damage as pre-existing and
  validates the new entry in isolation instead.

---

## inspect_kicad_sym_structure.py

**Purpose:** Read-only structural inspection of `src\Electronics\Library\SamacSys_Parts.kicad_sym`
(string-aware tokenizer, comment stripping). Prints a summary only: top-level symbol count,
structural health (paren balance, nesting anomalies), no writes.

**Usage:**

```powershell
python .copilot\agent-scripts\inspect_kicad_sym_structure.py
```

**Notes:**

- Fast first-pass triage before running `repair_kicad_library.py` or
  `import_kicad_part.py --check-notes`, which cover the same ground with more detail
- Stdlib Python 3 only; read-only

---

## test_import_kicad_part.py

**Purpose:** Round-trip tests for the NEW → LEGACY converters in `import_kicad_part.py`. They use parts that already exist in both formats:

- symbols: `.kicad_sym` → `symbol_to_legacy` → `kicad-cli sym upgrade` → compare pins and graphics
- footprints: `.kicad_mod` → `footprint_to_legacy` → `kicad-cli fp upgrade` → compare pads, graphics and model refs

**Usage:**

```powershell
python .copilot\agent-scripts\test_import_kicad_part.py [--symbol NAME ...] [--footprint NAME ...]
```

**Notes:**

- Read-only for the library. Scratch goes to `<repo>/.kicad_import_scratch/roundtrip_<ts>/`; move it to `.recycle-bin/` afterwards.
- Also compares the generated legacy entry against the library's existing legacy entry. Those results are informational and show pre-existing format
  drift.

---

## repair_kicad_library.py

**Purpose:** Library-wide repair of load-breaking defects in `src\Electronics\Library\SamacSys_Parts.*`. Every fix is name/content based (never line
numbers), so the script can be re-run after later imports; an already-clean library reports `library already clean - no changes`.

- `.kicad_sym`: structural repair via `repair_kicad_sym.py` (spliced/nested symbols, line-reversed blocks, unterminated strings, stray closers)
- `.dcm`: removes blank lines outside `$CMP` blocks (KiCad's doc-lib reader rejects them and the `.lib` then fails to load)
- `.pretty`: strips a leading UTF-8 BOM (one BOM file stops the whole folder loading)
- `.mod`: rewrites scientific-notation `DA` coordinates as exact decimals, removes a duplicate `$MODULE` only when it is identical after format
  normalisation, and moves a mid-file `$EndLIBRARY` to the end of the file
- `.lib`: checked only (for example a commented-out `#DEF` line); never written

**Usage:**

```powershell
python .copilot\agent-scripts\repair_kicad_library.py [--validate] [--compare-lib] [--json REPORT.json] [--output-dir DIR] [--diff-dir DIR]
python .copilot\agent-scripts\repair_kicad_library.py --apply [--compare-lib] [--json REPORT.json]
```

**Notes:**

- Dry run by default. `--validate` loads the original and repaired copies of every format with `kicad-cli` 10 in a temp dir: whole `.kicad_sym`
  plus a per-symbol SVG export, `.lib`+`.dcm` upgrade, `.pretty` folder upgrade, and `.mod` upgrade, with per-item bisection of failures. It also
  compares `.mod` pads and graphics against `.pretty`.
- `--apply` implies `--validate` and writes only if nothing is unresolved and every check passes. It re-hashes the targets to detect concurrent
  edits (exit 3), backs up each changed file to `<lib dir>\temp\_repair_backup_<UTC>\`, and verifies the backup and written hashes.
- Exit codes: `0` clean or applied, `2` unresolved defects, failed validation or missing `kicad-cli`, `3` file changed during the run.
- `--compare-lib` (report only) compares `.kicad_sym` pins and properties with the upgraded `.lib`. Mismatches are pre-existing divergence and are
  never "fixed" by this script.
- Sync gaps (missing `.dcm`, `$INDEX`, `.mod` or 3D entries) are not repaired. Use `import_kicad_part.py --check-notes` to list them.
- Reuses `parse_sexpr`, `fp_pads` and `fp_graphics` from `import_kicad_part.py`. Stdlib Python 3 only.

---

## repair_kicad_sym.py

**Purpose:** Structural repair engine for `SamacSys_Parts.kicad_sym`, used by `repair_kicad_library.py` and runnable on its own. It works
block-by-block by symbol name:

- moves symbols spliced inside another symbol back to library level (byte-identical apart from a splice indent prefix)
- restores line-reversed blocks only if the reversed text is a valid block
- rebuilds unterminated `Description` strings from the matching `.dcm` entry
- removes stray library-level `)` lines

**Usage:**

```powershell
python .copilot\agent-scripts\repair_kicad_sym.py [--lib FILE] [--dcm FILE] [--legacy-lib FILE] [--validate] [--compare-lib] [--output FILE] [--json FILE] [--diff FILE]
python .copilot\agent-scripts\repair_kicad_sym.py --apply
```

**Notes:**

- Dry run by default and idempotent. Untouched symbol blocks stay byte-identical; tab indentation and line endings are preserved.
- `--apply` backs up to `src\Electronics\Library\temp\_repair_backup_<timestamp>\` before writing. Prefer `repair_kicad_library.py --apply` so
  all library formats are repaired and validated together.
- Anything it cannot repair with confidence is reported as unresolved and blocks `--apply`.

---

## reconcile_erm8_010.py

**Purpose:** One-off reconciliation of `ERM8-010-05.0-S-DV-K-TR` (footprint `SAMTEC_ERM8-010-XX.X-X-DV-XX`) in
`src\Electronics\Library\SamacSys_Parts.*`, using the SnapMagic and CADENAS re-downloads of 2026-12-03. It changes only this component:

- `.kicad_sym`: pin numbers and names `1`..`9` become `01`..`09`, so the symbol matches the footprint pads and the vendor symbol. Properties
  are not changed.
- `.lib`: the commented-out `#DEF` block becomes an active `DEF`. The header and `DRAW` section are generated from the modern symbol with
  `import_kicad_part.symbol_to_legacy`; the original `F0`..`F9` field lines are kept verbatim. The `.dcm` entry is not changed.
- `.pretty`: adds the model reference (`rotate -90 0 0`). Pads and graphics are not changed.
- `.mod`: adds `$SHAPE3D` and the missing `$INDEX` entry. Pads are not changed.
- 3D: replaces `SamacSys_Parts.3dshapes\ERM8-010-05.0-S-DV-K-TR.stp` and `3D_Models\ERM8-010-05.0-S-DV-K-TR.step` with the exact
  downloaded bytes, only if the existing files differ from the download solely in the STEP `FILE_NAME` header.

**Usage:**

```powershell
python .copilot\agent-scripts\reconcile_erm8_010.py
python .copilot\agent-scripts\reconcile_erm8_010.py --apply [--kicad-cli PATH]
```

**Notes:**

- Dry run by default and idempotent. A reconciled library reports `ERM8-010 already reconciled - no changes`. Each run keeps its evidence in
  `src\Electronics\Library\temp\_import_work\erm8_reconcile_<UTC>\`.
- Before writing, it checks:
  - symbol pins against the vendor symbol;
  - `.lib` (upgraded by `kicad-cli`) against the modern symbol: pins, names, body and key properties;
  - `.mod` against `.pretty`: pads (`repair_kicad_library.canon_pad`) and model;
  - pin numbers against SMD pad numbers.
- It also runs a KiCad 10 STL fit check on a scratch board: every pad has a lead tail, the pegs are centred in the NPTH holes, and the polarity
  notch is at pad `01`. Finally it loads a staged copy of the whole library with `kicad-cli`.
- `--apply` re-hashes the targets (exit `3` if a file changed during the run), backs them up to
  `src\Electronics\Library\temp\_erm8_backup_<UTC>\` with `manifest.json`, writes, and then validates the live library again.
- Exit codes: `0` applied, already reconciled or dry run passed; `2` a check failed; `3` a file changed during the run.
- Once the extracted vendor files have been retired, the vendor comparisons are skipped. The script then checks that the two model copies
  are identical.
- Requires the extracted downloads in `temp\_snapeda_extracted\` and `temp\_cadenas_extracted\` for the first apply. Reuses
  `import_kicad_part.py` and `repair_kicad_library.py`.

---

## sym_sync_lib_to_kicad_sym.py

**Purpose:** Syncs symbols present in `SamacSys_Parts.lib` (legacy format) but missing from
`SamacSys_Parts.kicad_sym`: extracts the missing `DEF` blocks from the `.lib`, upgrades each to
the modern format with `kicad-cli sym upgrade`, and inserts the resulting `(symbol ...)` blocks
into the `.kicad_sym` before its final `)`. Sub-unit symbols (`_N_N` suffixes) are skipped.

**Usage:**

```powershell
& "C:\Program Files\KiCad\10.0\bin\python.exe" .copilot\agent-scripts\sym_sync_lib_to_kicad_sym.py
```

**Notes:**

- Older one-directional sync tool; for new imports prefer `import_kicad_part.py` (four-format
  sync with the NONARY completeness gate), which supersedes this for normal workflows
- The `KICAD_CLI` constant near the top of the script points at a KiCad 9.0 `kicad-cli` path;
  update it (or the environment) if your KiCad install differs
- Writes only to `src\Electronics\Library\SamacSys_Parts.kicad_sym`; run
  `import_kicad_part.py --check-notes` afterwards to confirm `.kicad_sym` / `.lib` parity

---

## todos_inserts.py

**Purpose:** Parses `.copilot/todos/todos.sql` and prints individual `INSERT OR IGNORE INTO todos`
statements (id, title, status) to stdout for seeding the session SQL database (OCTONARY todo
tracking workflow).

**Usage:**

```powershell
python .copilot\agent-scripts\todos_inserts.py               # print INSERT statements
python .copilot\agent-scripts\todos_inserts.py > inserts.sql # redirect to a file
```

**Notes:**

- Uses repo-relative paths only — resolves the repo root from the script's own location, so it
  runs from any working directory
- Handles `todos.sql` only; `deps.sql` rows still need to be applied to the session DB separately
- Titles with embedded single quotes are escaped
