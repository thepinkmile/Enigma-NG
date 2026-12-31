# Squad Decisions

## Active Decisions

Merged from `.squad/decisions/inbox/` on 2026-12-19 by Scribe; follow-up merge 2026-12-20. Original decision dates are kept per entry.

### User directive: LIBRARY_NOTES.md must always be current

**Author:** Izzy (thepinkmile) (via Copilot)
**Date:** 2026-12-02

#### 2026-12-02T22:35:35+00:00: User directive

- **What:** `src/Electronics/Library/LIBRARY_NOTES.md` must always be kept fully up to date with anything added to (or changed in) the KiCAD library, so the squad can see what is in the library without deep searches through the library files.
- **Why:** User request — captured for team memory. Verbatim: "That should always be kept up-to-date with anything added so the squad are able to see what is in the library without having to do deep searches in all the files."

### User directive: Squad-owned files do not need separate permission

**Author:** Izzy (via Copilot)
**Date:** 2026-11-05

- **What:** Anything in the `.squad/` directory is owned by Squad. The squad does not need to ask Izzy for permission to change its own files.
- **Why:** User clarification of the ownership and approval boundary. Verbatim: "Anything in the `.squad` directory is owned by the squad. You do not need to keep asking me for permission to change your own files."

### User directive: T521B106M016ATE100 confirmed acceptable as SRC-01, pending joint requirements review

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: Owner confirmation — SRC-01 tantalum capacitor selection

- **What:** `T521B106M016ATE100` (KEMET/Skypper... PO-CAP style T521 B-case, 10 uF, 16 V) is CONFIRMED ACCEPTABLE as the SRC-01 selection for the keyboard LED PoC input star, conditional on it satisfying the PoC requirements (owner states all suppliers have this part available). This adopts the Entry 40 recommendation over the NRND `T520B106M016ATE100`.
- **Why:** Owner decision 2026-12-19. Final joint review of the requirements satisfaction is scheduled AFTER the KiCad library fix-and-verify task completes.
- **Follow-up:** Review T521 requirements satisfaction together (owner + coordinator) once library work is done; then close PoC CL9 Section 3 Question 1.

#### 2026-12-20: Owner decision — T521B106M016ATE100 confirmed as SRC-01

**By:** Izzy (Product Owner), via Copilot
**What:** Izzy confirmed `T521B106M016ATE100` as the PoC SRC-01 input-star capacitor selection ("happy that the new component is correct and suitable"), superseding the Entry 39 T520 candidate. Morgan's datasheet pre-verification (KEMET T2076_T52X-530, 11 requirement rows) returned PASS with no FAILs; eight items not datasheet-answerable (startup/settling, ripple spectrum, thermal, effective capacitance under bias, layout clearance, order-time stock check, owner CAD-asset inspection, lifetime interpretation) are deferred to the bulk-caps PoC board per the owner's explicit direction.
**Why:** Owner confirmation 2026-12-20; closes the clarifications-r9 §3 SRC-01 row (PoC CL9 Q1). Pre-verification only — the part is not bench-qualified.

### User directive: answer questions about non-required topics substantively

**Author:** Izzy (via Copilot)
**Date:** 2026-11-30

#### 2026-11-30T12:49:22+00:00: User directive

- **What:** When the owner asks about a topic the project does not require (for example TEMPEST), "there is no requirement" is not a valid answer. Give a substantive, informational answer (what could or should be done, the options and their cost) so the owner can judge whether the topic is viable as a requirement. Such answers are informational and do not change the design unless the owner later specifies it.
- **Why:** User request, captured for team memory. Quote: "Just saying there is no requirement when I ask a question is not a valid answer in my opinion. I may ask questions about non-required things in order for me to determine if they are viable to be requirements."

### User directive: 2026-11-30 PoC advice style

**Author:** Izzy (via Copilot)
**Date:** 2026-11-30

- **What:** On PoC/test boards, do not treat current design rules (GRS, DR-*, DECs) as gospel. Give facts and real options tied to what was asked, not "(a) do nothing because a rule exists". Resolve anything the team can research, compute or check (heights, standards, library contents, best practice) instead of asking the owner. Do not request MPNs/datasheets for parts the owner will source later. Post only genuinely open items, each with enough context to answer without cross-referencing.
- **Why:** User request — captured for team memory.

### User directive: library git history ban

**Author:** Izzy (via Copilot)
**Date:** 2026-12-07

- **What:** Never use git history (commits, reflog, refs, objects, git show/cat-file) for src/Electronics/Library. The library must never be restored, compared or verified against git. If library files are missing, ASK the owner to restore from his personal private backup ONLY. Never record library-related commit IDs in any squad artifact.
- **Why:** Licensing restriction — the library should never have been in git.

### User directive: discussions folder edit scope (SENARY scope clarification)

**Author:** Izzy (via Copilot)
**Date:** 2026-11-30

- **What:** Inside an owner-raised discussion, the team may create and edit files in `.copilot/discussions/` without separate approval, because that area exists for discussion work. The "no file edits without approval" rule covers the real design files (design specs, BOM, DECs and the like). When the PoC options have been tested and verified and the owner has decided, the results are merged into the design as a guided, approved process.
- **Why:** User request — captured for team memory.

### User directive: offline session model rule (Qwen4 local)

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: User directive — offline session, omit model parameters

- **What:** This session runs offline on a local LLM (Qwen4, `COPILOT_MODEL=qwen4-35b-a3b-ud-iq4_xs`). `SQUAD_OFFLINE` was not set in the shell environment but the owner directs that the session be treated as offline. All agent spawns must OMIT the model parameter (inherit the local session model); do not apply cloud model overrides from `.squad/config.json` (`gpt-6.1-sol`, `gpt-5.6-luna`) — passing them causes spawn failures (observed: `400 tools[4] has no name` on a `gpt-6.1-sol` spawn).
- **Why:** Owner correction 2026-12-19 after Jordan's spawn failed with the cloud-model override.
- **Follow-up:** Consider clearing `agentModelOverrides` in `.squad/config.json` or setting `SQUAD_OFFLINE=true` in the offline launcher environment — owner decision pending.

### MAX 10 follows PoC decisions and completed Cypher merge

**Author:** Squad
**Date:** 2026-11-05

User-directed sequencing, 2026-11-05: the MAX 10 FPGA versus EPM CPLD discussion (cpld-production-replacement) is not pre-PoC work. It comes only after the current Cypher-system discussion is fully merged and resolved, which is after the PoC board and LED decisions. This corrects the earlier proposed pre-PoC queue; a pending todo with no recorded dependency does not override this sequence.

### Plugboard patch-jack loom is separate from PCB interconnects

**Author:** Squad
**Date:** 2026-11-05

Plugboard patch-jack signals run through a wiring loom directly from spade terminals on the rear of the Cypher board to terminals on the jacks mounted to the plugboard's mechanical face. They do not travel through HID/USM board connectors or the Cypher-Plugboard PCB. The PCB's defined interconnect/termination functions are separate from that jack-signal path. An outstanding PCB connector-pin-map compatibility question must not be presented as a missing Cypher-to-jack electrical connection. Sources: user clarification, 2026-11-05; design/Electronics/Cypher-Plugboard/Design_Spec.md:34-47; design/Electronics/Cypher/Design_Spec.md:65.

### Approved USM interfaces are settled, not awaiting unification

**Author:** Squad
**Date:** 2026-11-05

User clarification, 2026-11-05: existing pin tables in the relevant connector-owner Board_Layout.md files were explicitly approved and are definitive. HID left-pair connectors and USM hub connectors are intentionally independent physical interfaces with different pin maps; the stale unification todo must not be treated as an outstanding redesign decision. USM took over the former HID right-pair functionality: an I2C-connected peripheral provides the configured colour theme and distributes the corresponding style signals into each HID board's right-edge connector. The current draw.io diagrams are user-approved and the best topology reference; do not change them merely to match prose. The plugboard PCB is GND-only, with all required passives on USM. The requested JTAG review must reconstruct actual source pin names rather than treating the user's provisional TDI/TDO wording as a new approved map.

### Initial keyboard scope and future stabilizer variants

**Author:** Squad (Coordinator)
**Date:** 2026-12-02

2026-12-02 owner directive: the current PoC iteration and initial Enigma-NG keyboard target the currently selected keycaps. Stabilizer-based key variants are a future expansion goal for supporting more key styles, not an initial-version requirement. Do not add stabilizer-specific hardware, footprints or sourcing to the current scope without new authorization. The owner's statement that the current sockets are all the same is a reported observation, not physical fit qualification. Source: .copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md, Entry 30. This records scope only and does not authorize edits to production specifications or sealed decisions.

### Keyboard minimum inter-key clearance

**Author:** Squad (Coordinator)
**Date:** 2026-12-02

2026-12-02 owner directive: when deriving the physical keyboard layout from the rough KLE source, include at least 1 mm edge-to-edge between neighboring keycaps for tolerance allowance. KLE dimensions/positions use the normal letter key as 1x1 and are usable for approximate layout; their nominal cells do not establish measured cap-edge clearance or mounting-stem spacing. Preserve the supplied JSON/PNG and apply the physical-clearance check to the derived layout. Record tolerance qualification as future mechanical work, not a claim that the current sketch passes. Source: .copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md, Entry 32. No production edit, new footprint or schematic/layout authorization is implied.

### Keyboard nominal 1U body reference is 18.25 mm square

**Author:** Squad (Coordinator)
**Date:** 2026-12-02

2026-12-02 owner clarification, keyboard/LED PoC discussion Entry 35: treat the normal cap's measured 18.2 versus 18.25 mm difference as tapered-side measurement uncertainty, not intentional rectangular geometry. Adopt a nominal 18.25 x 18.25 mm 1U body reference and 18.25 mm depth for 1U-deep keys. Scale the owner's rough KLE dimensions and initial coordinates by 18.25 mm per unit, preserving explicit multi-unit heights and previously measured wide-cap widths/socket spacings. The minimum 1 mm physical inter-key gap is separate; normal-key nominal centre-spacing minima are 19.25 mm both ways before tolerance allowance, not a finalized pitch. Retain raw measurements as history. Next Shift intake needs widths and socket geometry, not repeated depth or height measurements. Discussion-only input; no production edits or source JSON changes authorized. Source: .copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md, Entry 35.

### Wide Enter uses two active outer switches

**Author:** Squad (Coordinator)
**Date:** 2026-12-02

2026-12-02 owner confirmation, keyboard/LED PoC discussion Entry 33: selected wide Enter uses two active MX switches in its outer sockets, 23.8 mm centre-to-centre, with the centre socket unused. Both normally-open contacts are parallel into the existing single ENTER_N input; no extra GPIO or stabilizer hardware. This closes the switch-count choice previously left as a recommendation in Entry 31. It does not claim separately completed travel/return/assembly qualification or authorize production edits or capture. R5/R8 and supplied KLE sources await scoped incorporation. Source: .copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md, Entry 33.

### Owner-accepted keyboard layout template

**Author:** Squad (Coordinator)
**Date:** 2026-12-02

2026-12-02, owner-input-log Entry 38: the owner accepts .copilot\discussions\keyboard-led-poc-discussion\enigma-ng-keyboard-clearance-preview.json as the keyboard-layout template for subsequent design work, retaining its filename. It includes measured Space/Enter/Shift widths, the nominal 18.25 mm body unit, separate >=1 mm nominal gaps, and Entry 37's removed Shift-status decal and third-row alphabetic alignment with Q while the keypad stays fixed. Matching owner-supplied PNG/SVG renders are visual references. Preserve the original enigma-ng-keyboard.json and PNG. Template acceptance is not approval of the complete R9/module R5 proposals, physical-fit/tolerance qualification, capture/PCB layout, or production edits. Source: .copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md Entry 38; README template section.

### PDF-only datasheets: generate Markdown with the agent script, then squad gap-fills

**Author:** Squad (Coordinator); owner directive from Izzy (thepinkmile) (via Copilot)
**Date:** 2026-12-02

#### 2026-12-02T21:50:38+00:00: User directive

- **What:** When a datasheet is supplied only as PDF, run `.copilot\agent-scripts\generate_markdown_datasheets.py` on it to produce a Markdown datasheet beside the PDF, then have the squad fill any gaps the text layer did not capture (citing PDF pages, marking unreadable values as unconfirmed). Do not bypass the script with ad-hoc extraction. Owner also authorised adding a script option to convert locally without rewriting `design\Datasheets\_generated_markdown_inventory.json`.
- **Why:** Owner correction after the coordinator told Morgan to avoid the script; keeps Markdown-first component lookup consistent and reusable.
- **References:** .copilot/agent-scripts/generate_markdown_datasheets.py, SRC-01, SRC-09, owner-input-log Entry 39.

### KiCad library imports go through import_kicad_part.py (NONARY automation)

**Author:** Jordan (senior-software-engineer)
**Date:** 2026-12-02

KiCad library imports go through `.copilot/agent-scripts/import_kicad_part.py` (NONARY automation); conventions fixed for raw .pretty, upgraded .kicad_sym, prefixed Footprint refs, inch Of offsets.
References: Izzy (thepinkmile), Sam (LIBRARY_NOTES audit), .copilot/directives/nonary.md.

Decision (2026-12-02, owner-approved task):

1. New vendor parts are imported with `python .copilot\agent-scripts\import_kicad_part.py [--apply] <zip>...`. It is dry-run by default; `--apply` backs up to src/Electronics/Library/temp/_import_backup_<ts>/, makes insertion-only edits with rollback, and runs kicad-cli 10 validation. `--check-notes` is a read-only LIBRARY_NOTES/four-format audit. `--retire` moves the temp zips and extracted dirs to .recycle-bin.
2. Conventions:
   - .pretty files keep the raw vendor bytes. This is the prevailing convention: 61 raw SamacSys files.
   - .kicad_sym blocks come from `kicad-cli sym upgrade` (tab-indented, version 20251024) and are appended before the file's final ')'.
   - Symbol Footprint property / .lib F2 use the `SamacSys_Parts:<fp>` prefix (NONARY plus recent precedent).
   - Vendor legacy .lib/.mod files are used when supplied; otherwise the built-in NEW->LEGACY converters generate them. Round-trip tests in test_import_kicad_part.py: 11/11 exact.
   - New $MODULE blocks go before the first $EndLIBRARY.
   - $SHAPE3D Of offsets stay in inches (library convention; KiCad 10 reads them as mm, a known quirk).
3. T521B106M016ATE100 was imported with the package footprint `T521B`, shared across the T521 B-case series (CWF1610A100K naming precedent). The QTS-025-01-L-D-A-K model was added to both 3D dirs; the existing QTS footprint model ref is unchanged (owner decision pending).
4. Pre-existing library damage was found, NOT fixed:
   - .kicad_sym does not load: unterminated inch-mark strings at lines 24186 (1211) and 25406 (RS1-05-G); extra ')' in the 3034TR..PA4343 region and in 74LVC2G3157DP-Q10J, 43650-0619 and M24512-RDW6TP; 3310P spliced in 1123684-7.
   - .dcm blank lines 650-752 and 837 make .lib+.dcm fail in KiCad 10.
   - CAPC5750X280N.kicad_mod has a BOM, which makes the whole .pretty fail.
   - 5 .mod modules fail to load.

### SamacSys_Parts library repaired in place by format-only/structural fixes; divergences report-only

**Author:** senior-electronics-engineer (Morgan)
**Date:** 2026-12-03

SamacSys_Parts library repaired in place by format-only/structural fixes; divergences report-only.
References: Jordan (senior-software-engineer) import_kicad_part.py, Sam LIBRARY_NOTES.md update pending, .copilot/agent-scripts/repair_kicad_library.py.

Owner approval (Izzy, verbatim): "Please attempt to identify which items are breaking the library and if possible fix them or list what components they are so I can re-download them."

Decision: repair the load-breaking defects in src/Electronics/Library/SamacSys_Parts.* with `.copilot/agent-scripts/repair_kicad_library.py --apply`. All repairs are in-place recovery from data already in the library. No MPN, value or supplier PN was changed. Applied 2026-12-03T00:02:48Z; backup is at src/Electronics/Library/temp/_repair_backup_20261203T000248Z/.

What was repaired:

- `.kicad_sym`:
  - moved 5 spliced or nested symbols back to library level (3310P-001-503L, B82806D0060A120, PA4343.333NLT, 0ZRB0600FF1A, ERJ-3EKF2263V);
  - restored the line-reversed blocks B82806D0060A120 and PA4343.333NLT, and rejoined the 3034TR tail;
  - rebuilt the 2 unterminated Description strings (1211, RS1-05-G) from the `.dcm`;
  - removed 3 stray root `)` lines.
- `.dcm`: removed 19 blank lines outside `$CMP` blocks.
- `.pretty`: removed the UTF-8 BOM from CAPC5750X280N.kicad_mod.
- `.mod`:
  - rewrote 10 `DA` coordinates from scientific notation to exact decimals (0ZRB0600FF1A, 2195630015, 9774035151R, 7448031002);
  - removed the malformed duplicate CAPC3216X190N, which is identical to the kept copy after normalisation;
  - moved the mid-file `$EndLIBRARY` to EOF.

Result: in KiCad 10 every format now loads. `.kicad_sym` 154/154 symbols export; `.lib`+`.dcm` 154; `.pretty` 129/129; `.mod` 111/111. The 5 repaired modules' pads match `.pretty`.

Report-only — not changed, owner decision:

- the `.lib` `#DEF ERM8-010-05.0-S-DV-K-TR` line, whose pins diverge from `.kicad_sym`;
- 38 pre-existing `.lib` vs `.kicad_sym` pin divergences (Y-mirror, name-only `~`, NE555DR, PG151101S11, TMMH-115-01-L-D-ES);
- 3 `.mod`/`.pretty` pad divergences (3034TR, SOIC127P600X175-8N, SQT-115-01-L-D-RA);
- all sync gaps listed by `import_kicad_part.py --check-notes`.

Future re-imports should keep using the script; it is idempotent.

### ERM8-010 reconciled: symbol pins zero-padded to match installed footprint pads; CADENAS Y-up model uses rotate -90 0 0

**Author:** Morgan
**Date:** 2026-12-03

References: src/Electronics/Library/LIBRARY_NOTES.md, .copilot/agent-scripts/reconcile_erm8_010.py, .copilot/directives/nonary.md.

Context: the owner re-downloaded ERM8-010-05.0-S-DV-K-TR and asked for it to be added to the library. The SnapMagic download is PARTREV L; the CADENAS STEP is AP242, mm units, CC BY-ND 4.0. On 2026-12-03 it was reconciled with .copilot/agent-scripts/reconcile_erm8_010.py.

Decisions:

1. The installed footprint SAMTEC_ERM8-010-XX.X-X-DV-XX has pads 01..20 and was left unchanged (NONARY STEP E). The .kicad_sym pins were 1..20, so pins 1..9 connected to no pad. The symbol pins are now 01..20. This matches the vendor symbol and the existing SnapMagic Samtec QSS/QTS parts, whose symbols and footprints are already zero-padded.
2. LIBRARY_NOTES Import Notes rule 4 says to strip leading zeros from SnapMagic pads. It now also states that installed footprints are never renumbered, and that the installed SAMTEC_QSS/QTS/ERM8-010 footprints keep 01..09 pads with matching symbols. The owner may want to revisit rule 4 for future imports.
3. The legacy .lib entry is restored as an active DEF: header and DRAW generated from the corrected modern symbol, original F-lines kept verbatim. It is not the old mismatched block uncommented. Its pin-name offset is now 20 mil (was 30).
4. The CADENAS ERM8 model is Y-up, so the model ref is rotate (-90 0 0) with offset 0 and scale 1, in both .pretty and .mod. A KiCad 10 STL fit check on a scratch board supports this:
   - the body matches the Fab outline (14.0 x 5.6 mm);
   - lead tails are centred on all 20 pads;
   - the pegs are centred in the NPTH holes;
   - the polarity notch is at pad 01.
   This is geometry only, not hardware validation.

### ERF8-005-05.0-S-DV-L-K-TR not required; Convert-LegacyKiCadLibrary.ps1 retired

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: Owner verdict — ERF8-005-05.0-S-DV-L-K-TR not needed

- **What:** The part `ERF8-005-05.0-S-DV-L-K-TR` (the one hardcoded target of `Convert-LegacyKiCadLibrary.ps1` that is absent from all library formats) is NOT required for the project. The one-shot script `Convert-LegacyKiCadLibrary.ps1` is being retired to `.recycle-bin/agent-scripts-retired-20261219/` as superseded by `import_kicad_part.py`.
- **Why:** Jamie's agent-scripts audit (2026-12-19) flagged the script as the only uncertain retire candidate because 15/16 of its targets were present; Izzy confirmed the missing part is not needed.
- **Follow-up for the library verification pass:** the absence of `ERF8-005-05.0-S-DV-L-K-TR` from the library is NOT a gap and must not be raised as an inconsistency in the LIBRARY_NOTES completeness audit.

### 3034TR repair authorised from vendor zip; Wurth 150060RV75240 import approved

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: Owner decisions — 3034TR repair + Wurth 150060RV75240 import

- **What:** (1) `3034TR`: the vendor download in `.copilot/discussions/keyboard-led-poc-discussion/` (`3034TR.zip`, `3034TR--3DModel-STEP-630548.STEP`) is the source of truth; the library part is to be FIXED accordingly (current defect: `.pretty` footprint pads 1,1,2 vs symbol pins 1/2/3; Jordan's 2026-12-19 verdict NOT RESOLVED). This explicitly overrides the NONARY do-not-replace caution for this part. Source files move to `.recycle-bin/` once verified complete. (2) Wurth `150060RV75240` (currently absent from the library; sources in the same discussion folder): IMPORT NOW via the NONARY workflow, dispatched as a follow-up after Sam's verification/repair task completes (no concurrent library writers).
- **Why:** Owner answers to the two flags raised in Jordan's library repair report (2026-12-19).
- **Follow-up:** Sam repairs 3034TR + verifies part imports + cleans up discussion-folder vendor files; then a separate agent runs the 150060RV75240 NONARY import; LIBRARY_NOTES.md updated for both.

### 7499111121A completion fixes approved (fix-all), queued after Wurth import

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: Owner decision — complete Wurth 7499111121A import (fix-all)

- **What:** All three outstanding gaps on `7499111121A` (WE-RJ45) are approved for fixing: (1) add the missing `(model ...)` 3D reference to its `.pretty` footprint, (2) correct the `3D_Models` copy extension `.stp` → `.step`, (3) fix the legacy `.mod` block pads `17/18` → `S1/S2` to match vendor/symbol. Also add the `WE-RJ45_7499111121A` ↔ `7499111121A` alias to `LIBRARY_NOTES.md` §2 equivalence tables. After verification, retire the held source files (`WE-RJ45_7499111121A.zip`, `7499111121A+(rev1).stp`) to `.recycle-bin/discussion-files-retired-20261219/`.
- **Why:** Sam's verification classified the part PARTIAL (NONARY conditions 2 and 4 failed; material legacy-format pad divergence). Izzy chose "fix all three".
- **Sequencing:** Runs AFTER Jordan's 150060RV75240 import completes — single-writer discipline on the library. Owner: Sam (discovered/classified the gaps) unless re-routed.

### agent-scripts cleanup queued after Jordan's import: retire single-use, index reusable

**Author:** Izzy (Product Owner), via Copilot CLI session
**Date:** 2026-12-19

#### 2026-12-19: Owner directive — agent-scripts cleanup after library imports complete

- **What:** Once Jordan finishes the last of the KiCAD imports (Wurth 150060RV75240, in progress), clean up `.copilot/agent-scripts/`: single-use scripts created during the library repair/import work (e.g. Jordan's diagnostic/bisection helpers: `inspect_kicad_sym_structure.py`, `extract_sym_pins.py`, `extract_pin_types.py`, `bisect_lib.py`, `bisect_kicad_sym.py`, `fix_lib_7499111121a.py`, `locate_nested_lib.py`, `test_sym_variants.py`, and any the import task adds) should be MOVED to `.recycle-bin/` unless reusable; reusable ones stay and must be documented in `index.md`.
- **Why:** Owner request 2026-12-19 — the folder accumulated one-shot scripts from the library fix work.
- **Queue position:** Runs after Jordan's import report, parallel-safe with Sam's 7499111121A fix-all task (different file scopes: `.copilot/agent-scripts/` vs `src/Electronics/Library/`). Owner: Jamie (author of the prior audit + index.md conventions), dispatched when his launcher-task follow-up completes. QUATERNARY applies — moves only, never delete. Established library scripts (`import_kicad_part.py`, `repair_kicad_library.py`, `repair_kicad_sym.py`, `sym_sync_lib_to_kicad_sym.py`, `test_import_kicad_part.py`) are expected KEEP + indexed; classification is evidence-based, not assumed.

### Rotor fast/slow convention: III-fast standardised in Enigmatic (wireframe audit gap #1)

**Author:** Alex (Systems Integration Engineer / Lead)
**Date:** 2026-12-23

#### Context

Wireframe-fidelity audit gap #1 verification (`TASK_LOG/WIREFRAME_FIDELITY_AUDIT.md` → Correction section, commit `7a6f0a1`).

#### Decision

The Enigmatic app **standardises the "III-fast" rotor convention**: in the
signal-order pipeline (slot 0 = fastest, first rotor the signal meets), the
classic Enigma I arrangement is **[III (fast), II (middle), I (slow)]** — i.e.
physically, rotor I sits in the right-hand (fast) slot only under the opposite
convention; this codebase names the fast slot's classic wiring "III".

Concretely, the following are aligned on III-fast and must stay aligned:

- `ConfigurationCatalog.EnigmaIWehrmacht()` — stages listed III → II → I
  (signal order), labelled "(fast)"/"(middle)"/"(slow)" accordingly.
- `ConfigurationViewModel` defaults — `FastRotor = "III"`, `SlowRotor = "I"`.
- `ConfigurationView.axaml` rotor cards — BLATT I — SLOW … BLATT III — FAST.
- `SteppingEngineTests` / `SimulatorTests` "classic" arrangements.
- `VariantCatalogTests.EnigmaI_Definition_Loads_To_The_Golden_Vector` —
  `AAAAA → BDZGO`.

#### Rationale

1. **Walzenlage is a historical convention, not a fact.** The daily German key
   sheet prescribed rotor placement each day; there was no fixed "historical
   default" making rotor I unambiguously the fast rotor. Any teaching claim of
   the form "Rotor I is historically FAST" is therefore unsupportable.
2. **The golden vector depends on the convention.** Cross-verified against the
   independent PyEnigma reference library and a throwaway probe on
   `EnigmaNG.Models`: fast rotor = I yields `FTZMG`; fast rotor = III yields
   `BDZGO`. The canonical, widely-reproduced test vector `AAAAA → BDZG…`
   corresponds to **III in the fast slot**, which is the arrangement this
   codebase's oracle-verified tests pin.
3. **Engine physics is independent of the convention.** German Wikipedia
   (*Enigma Maschine → Funktion*) confirms the current enters the right-hand
   (fast) rotor first, traverses right → middle → left, reflects and returns —
   matching `MachinePipeline`'s documented "slot 0 = fastest" contract. Only
   the *naming* of which classic wiring occupies the fast slot is conventional.
4. **Flipping to the wireframe's I-fast labelling would regress verified
   behaviour** (golden vector + oracle trace alignment) for zero technical gain.

#### Consequences / follow-ups

- Wireframe 03's "SLOT 1 — FAST = ROTOR I" labels use the opposite convention;
  recommend amending the wireframe (or annotating it) rather than changing UI.
- Any future rotor-order UI work must keep catalog, VM defaults, XAML labels and
  tests on the same convention (see audit Correction section for the evidence
  trail).

### Shell nav grouping: History + Live Model under Hardware (wireframe gap #4)

**Author:** Jordan (Senior Software Engineer)
**Date:** 2026-12-23
**Branch:** feature/ai-app-gen

#### Context

`src\Software\GUI_App\TASK_LOG\WIREFRAME_FIDELITY_AUDIT.md` gap #4 flagged a structural
nav deviation: the app nested History and Live Model under **Educational**, while the
wireframes group them under **HARDWARE**.

Wireframe evidence (design\Software\GUI_App\Wireframes\):

- `00-app-navigation-flow.drawio` — HARDWARE section (`nav-hw-hist`, `nav-hw-cfg`,
  `nav-hw-lm`) contains **History, Configuration, Live Model**; EDUCATIONAL
  (`nav-edu-tl`, `nav-edu-map`, `nav-edu-prof`, `nav-edu-cfgs`) contains **Timeline,
  Map, Profiles, Configurations**. Note `nav-hw-sub-note`: "Nav rail shows saved
  configs: Custom, Enigma I, M4, TypeX…".
- `00-app-shell.drawio` — expanded Hardware sub-nav lists `Custom...`, a separator,
  then saved configs (`Enigma I — Wehrmacht`, `Enigma M4 — Kriegsmarine`,
  `TypeX — RAF`, `SIGABA — US Army/Navy`, "…scroll for more"); tab row confirms the
  Hardware grouping (History | Configuration | Live Model).
- `02-hardware-history.drawio` — diagram name "Hardware — History", tab row
  History | … | Live Model.

#### Decision

Follow the wireframes (owner's standing directive: "everything matches the wireframes
as closely as possible"):

1. **Hardware** rail section now contains History, Configuration (+ Custom…), Live
   Model, plus the saved-configurations list from the same catalog data source the
   educational Configurations slice uses (`ConfigurationsViewModel.Configurations`).
2. **Educational** keeps Timeline, Map, Profiles, Configurations.
3. Selecting a saved configuration opens Hardware Configuration with that definition
   loaded (reuses the existing educational → hardware "Set as Current Configuration"
   handoff flow). Machines whose wiring is not in the content library yet (TypeX,
   SIGABA, NEMA, descriptive entries) stay **listed but disabled** with an explanatory
   tooltip — honest labelling until their wirings are modelled.
4. The Hardware section header stays enabled in No-Hardware mode (History and Live
   Model remain educational-only-available per the existing contract); only
   Configuration and the saved-config list gate on hardware detection.
5. Collapsed-rail flyouts mirror the new grouping.

#### Consequences

- `ShellViewModel`: section-expansion routing in `Navigate`, `HardwareSubNavVisible`
  no longer gated on hardware, new `SavedConfigurations` /
  `SavedConfigurationItem` / `OpenSavedConfiguration`.
- `MainWindow.axaml(.cs)`: regrouped Hardware/Educational flyouts and sub-navs,
  saved-config `ItemsControl`s, `OnNavSavedConfig` handler.
- `RailFlyoutTests.cs`: updated counts/flow, new grouping + saved-config tests.
- Header titles for History/Live Model left as-is (out of gap #4 scope; wireframe 02
  shows a dynamic "Hardware — <machine>" title which belongs with the History
  technical-section work, gap #2).

## Governance

- All meaningful changes require team consensus
- Document architectural decisions here
- Keep history focused on work, decisions focused on direction