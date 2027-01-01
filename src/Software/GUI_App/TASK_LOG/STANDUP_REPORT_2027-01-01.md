# Stand-up Report — 2027-01-01 07:30 UTC

> Compiled overnight by the Squad coordinator from all session artifacts. Branch
> `feature/ai-app-gen`, local commits only. Agenda per owner 2027-01-01 01:05: (1) what was fixed,
> (2) ideas awaiting judgement, (3) review feedback/questions for the layout discussion,
> (4) TODO↔discussion overlap, (5) squad-agreed implementation plan, (6) assumptions walk.

---

## 1. What was fixed (merged + verified)

All merges `--no-ff` into `feature/ai-app-gen`; tree verified green after each wave.
Last full verification after Quinn merge: **332/332** (Models 70 · UI 240 · Integration 22),
build 0 warnings. Jordan's ContentApi branch adds more on rebase (pending merge).

| Item | Fix | Owner | Merge |
| --- | --- | --- | --- |
| A1/A2 Signal Trace + Trace Speed; B1 toggle theming | trace re-armed under toggle; toolbar hint removed; live speed re-pace; MD check-state toggles, no ON/OFF text | Taylor | `cdaad6b` |
| A3/A4/A5 shell nav | rail style `Stretch` fix (prior fix defeated by pinned Left); persistent chevrons; flyout hover-switch via OverlayInputPassThrough | Alex | `03cc07e` |
| E4 stray `.NET Host` orphans | Windows job object `KILL_ON_JOB_CLOSE` + tree-kill Stop(); 3 launcher tests | Alex | `03cc07e` |
| A8 CRITICAL map geography | pins/projection/coastlines verified CORRECT; root causes = ZoomToCluster stale-centroid/scale mismatch + flat→globe hand-off clobber; 15 golden tests proven failing pre-fix | Sam | `24ca57d` |
| A7/A9 globe zoom + controls | globe max zoom 3×→7× + depth-based hand-off; −/+/7-dot controls; wheel fix | Sam | `24ca57d` |
| B3 MAJOR visible scrollbars | root cause: all ScrollBar template part brushes resolve NULL under Material/Fluent themes; app-wide palette-painted style + arrow converter; 11 slices audited | Rowan | `c85d68b` |
| A6 citation links black | Avalonia 12 AccessText foreground bug; app-wide style binds to HyperlinkButton Foreground; also fixed Settings licence links | Jamie | `0c7ebde` |
| C2/C3 Profiles search + highlight | name-only filtering; selected-item ChipCheckedBg+Accent highlight | Jamie | `0c7ebde` |
| dotnet-tools manifest | vpk 1.2.161 + dotnet-stryker 5.2.0 + DemaConsulting.DoxygenTool 1.18.0; restore verified | Jamie | `0c7ebde` |
| A10/A11 GridSplitters | invalid ResizeBehavior wiring pinned explicitly; Configurations pane restructured; 6 real-drag regression tests | Quinn | `9fbce5b` |
| B2 bevel splitter | app-wide bevel GridSplitter template + palette tokens | Quinn | `9fbce5b` |
| D4 ContentApi wiring + D5 DEC-111 | Topics/History/Profiles via IContentClient; no-fallback degraded state + Educational disabled; ETag/programming-status fixes; **image attribution entity + REST + seed harvest**; workbench ADR v0.2 blueprint-aligned; DEC-111 filed (index row added) | Jordan | `44f1641` |

## 2. TODO ↔ discussion overlap (owner requested 01:30)

**Superseded/parked (marked `[~]` in TASK_LOG/TODO.md):**
- **C1** timeline pane resize + edge tab → docking model absorbs it.
- **C4** configurations redesign → D3 workbench / 3D Viewer template absorbs it.
- **D1** SIGABA step-router part → workbench StepperController; Typex + Apply-only gating remain.

**Valid fixes — do NOT invest further (blueprint reworks the surface):**
- Map zoom/pan polish → Geo Viewer LOD rework (A8 golden suite remains the gate).
- Nav flyout refinements → menu becomes the accordion; flyouts retire.
- Splitter/resize work → docking replaces it (Quinn's fix holds until then).
- Scrollbar styling → rotor-list/building-block styles will restyle (current fix holds).
- Profiles list details → entity lists become rotor-styled tool drawers.

**Still fully live:** coverage programme (top priority), C5 citations (lands in Content Viewer +
citations table), D3 ADR revision, A12 dashboard accent, Typex, idea backlog (some ideas fold into
the blueprint: DEMO mode → drawer toggle; plugboard wiring → workbench; kiosk → Settings).

## 3. Review feedback & questions for the layout discussion (FULL detail)

Reports: `.copilot/discussions/materialdesign-layout-blueprint/REVIEWS_*.md` +
`RESEARCH_PLUGIN_LIBRARIES_2027-01-01.md`. **Owner answers already recorded in NOTES.md** for
Alex Q1–Q4 (5 Jan cut, ingest write surface, no live reload, paths app-relative) and Rowan Q1–Q10
(ambient rotor + bandit idea, vertical tabstrip, AvaloniaDock conditional, menu width, title bar,
fixed dashboard slots, animated band-fill, keep hand-rolled map, settings scope, EmptyState).

### 3.1 Taylor (3D/interaction) — BLOCKING, unanswered
- **T-Q1 Workbench scene — machine or graph?** Controllers (Stepper/Routing) have no physical home;
  SIGABA topology breaks positions/orders. Options: (a) exploded machine + floating logical nodes
  (recommended), (b) split physical/wiring views, (c) abstract node canvas.
- **T-Q2 Stepping topology — auto-detect or declare?** Recommend derive+validate; confirm step
  links render visually distinct from data links.
- **T-Q3 Blank rotor semantics** — blanking disc in real slot; hard-reject outside 5-rotor stack;
  no char-map/ring props (step pass-through only)? Does 64-position max apply to position pins
  independent of alphabet size (10-Numeric rotor still 64 physical positions)?
- Nice: T-Q4 drawer consolidation confirm; T-Q5 char-map excluded from bulk edit; T-Q6 snap-to-slot
  drops; T-Q7 export reference-by-ID + embed overrides.
- Proposals: B-T1 shared 3D base + canonical document model (load-bearing); B-T2 picking needs zero
  upstream TinyFFR changes; B-T4 export schema sketch; B-T5 cluster pin bundles (×6/×64 badges);
  B-T7 CM5 = 2D schematic primary.

### 3.2 Sam (Geo/platform) — BLOCKING, owner deferred to morning
- **S-Q1 Event GPS coverage**: commit to back-filling event coordinates across the timeline corpus?
  Author format? (Seed loader only parses strict `51.99°N, 0.74°W` patterns today.)
- **S-Q2 Offline map content scope**: (a) worldwide vector z0–14 + style, (b) worldwide raster
  z0–16 (simplest, most storage), (c) curated regions (Europe + key sites, few GB). 4TB removes
  storage but not authoring/CM5 render cost. Renderer architecture forks here.
- Nice: S-Q3 zoom depth — building-level enough for Enigma sites? "Street-view" = map or 3D
  imagery? S-Q4 OSM attribution line on kiosk acceptable, or public-domain-only (no streets)?
- Proposals: S-B1 extend hand-rolled renderer behind `IMapRenderer` seam (no library v1); S-B2
  staged tiles (Natural Earth 10m vector first); S-B3 A8 golden suite = gate + new LOD cases;
  S-B4 CM5 2D panel = PRIMARY view; S-B5 **ParseGps sign fix before event pins** (negative-longitude
  guard would drop Western/southern sites — A8-class bug on the content side).

### 3.3 Alex (integration) — Q5–Q8 nice-to-answer, unanswered
- Contract version policy (strict vs ranges); dotted menu-key namespace; dashboard pane contributor
  policy (recommend one owner per pane); per-plugin CycloneDX license bundles (recommend yes).
- Proposals B1–B9 all AGREED by owner 2026-12-31 ~20:15 (see NOTES.md).

### 3.4 Rowan (UI/UX) follow-up — 2 approve-blanks, unanswered
- **Bandit-reel**: adopt click-to-centre ON for navigation-class RotorLists, OFF in Dense mode;
  momentum variant rejected; literal reel rendering deferred.
- **Settings set**: ship now — text-scale presets, reduce motion, reset layout, demo/kiosk toggle;
  design-now/implement-later — theme toggle (blocked by theme convergence), sound (when landed).

### 3.5 Plugin research — confirm
- **McMaster.NETCore.Plugins 2.0.0** as ALC substrate (net8.0 target → .NET 11 spike week 1;
  maintenance mode → vendored copy ready); **wieslawsoltes/Dock** for docking (AvaloniaDockApplication
  is ARCHIVED — corrects earlier shorthand); Prism.Avalonia fails ALC requirement; Asv.Avalonia.Plugins
  = prior art to study. Contract shape `IEnigmaPlugin` proposed. Avalonia unload/reload open issue
  #17129 confirms load-at-startup-only model.

### 3.6 Avery (test strategy) — approve-blanks 1–10 in her report; A1+A2 IMPLEMENTATION
DISPATCHED tonight per owner's coverage-first directive (baseline numbers pending in her worktree).

## 4. Ideas awaiting owner judgement (approve-blank collections)

- **Taylor** (9): DEMO/attract mode; sound design (default muted); clickable 3D plugboard; power-on
  self-test; key-press animation; double-step callout; 2D machine panel; trace pause/step; visitor
  takeaway card. + 5 detail findings (CLEAR resets to AAA; stale 3D labels; unbounded trace queue;
  X-RAY not persisted; dead MachineScene API).
- **Alex** (10): crash-proofing + file logging; `--kiosk` mode; ContentApi managed-child + degraded
  wiring; settings persistence; Velopack flow; CI workflow; content-health chip; F-03/F-05;
  diagnostics bundle; non-blocking launcher. + 7 detail findings (ETag — FIXED by Jordan; folder
  naming — resolved app-relative; programming-status — FIXED; --help gap; Content-Type enforcement;
  Settings stubs).
- **Avery** (10, inline per owner request 08:54): 1 COV-1 script + ReportGenerator (**DONE/merged**);
  2 UI traits B1–B7 (**DONE/merged**); 3 Stryker `testProjects`/`testPath` fix + baseline re-run
  (likely fixes the 0% harness anomaly); 4 mutation-probes.json + CI expect-failure runner (4 seeded
  probes); 5 InterUnit suites (`Models.Tests/InterUnit/`, `UI.Tests/InterUnit/`, Type=InterUnit);
  6 new `EnigmaNG.ContentApi.Tests` project (WebApplicationFactory + SQLite; Jordan's seed/wiring
  tests live in existing suites for now); 7 snapshot UX golden-image tests (~15 views, Windows-CI
  comparison, seeded demo data); 8 `tests-coverage.yml` CI workflow (PR = B1 + changed slices,
  nightly = full + upload); 9 `MigrationTesting.md` release checklist (Velopack matrix, EF fixtures,
  drop-in-.db first case); 10 COV-2 sequencing Models → ContentApi → App ViewModels (branch 51.8%
  top gap) → MachineScene tail.
- **Rowan**: RotorList/accordion/docking proposals B1–B7 (building-block build order).
- **Sam**: S-B1–S-B5 (see 3.2).

## 5. Squad-agreed implementation plan

`.copilot/discussions/materialdesign-layout-blueprint/IMPLEMENTATION_PLAN.md` — Stages A–F
(A coverage-first, B shell+scaffold, C docking spike, D view templates, E plugin host, F 3D
workbench). Reviewer confirmations requested 01:10; **responses: record here when they land**.
Owner sign-off at this stand-up.

## 6. Decisions walk (standing agenda item — closed)

`DECISIONS.md` (reclassified from `ASSUMPTIONS.md` by owner 2027-01-01 — no open assumptions
remain) A-001…A-024: all owner-resolved. Wave-1/2 agents recorded no new entries
(their findings live in TASK_LOG/TODO.md + review reports). Next ID A-025.

## 7. Overnight completions (since 01:35 compile)

### 7.1 Coverage baseline — FIRST-EVER (Avery, Stage A1/A2 merged `270a952b`)

| Test type | Aggregate line | Per-assembly highlights |
| --- | --- | --- |
| **Unit (Models.Tests)** | **91.1%** (818/898) | ✅ **owner target ≥90 MET**; Models branch 71.3% |
| **Integration** | 28.1% (354/1256) | HardwareApi 98.7%/90.9% br, Contracts 100%; Models 0% (suite doesn't exercise it — drags aggregate) |
| **UI** | 72.1% (4905/6802) | App 70.8% line / **51.8% branch**, Models 80.8%, Contracts 73.8% |
| **AllTests merged** | 74.7% (5308/7099), 54.3% branch | — |

- **COV-2 gaps confirmed by data**: App branch coverage (51.8%) and ContentApi (zero tests until
  Jordan's rebase adds some).
- Infrastructure shipped: `Tests/run-coverage.ps1` + `Tests/coverlet.json` (shared exclusions:
  per-OS heads, generated feature.cs) + ReportGenerator 5.6.5 in dotnet-tools manifest; per-type
  HTML + `CoverageSummary.md` + merged AllTests report.
- UI traits: `[Trait("Slice",…)]`/`[Trait("Batch","B1–B7")]` on all 30 UI test classes;
  `--filter "Batch=B5"` → 106 Map tests verified; 4 pre-existing CS8600 warnings fixed; build 0
  warnings; totals unchanged (Models 70 / UI 240 / Integration 22).

### 7.2 Implementation plan — SQUAD-AGREED (5/5)
Sam ✅ · Alex ✅ (3 deltas applied) · Rowan ✅ (3 observations applied) · Taylor ✅ (3 deltas
applied) · Avery ✅. Awaiting owner sign-off. `IMPLEMENTATION_PLAN.md` updated.

### 7.3 Jordan follow-up round — COMPLETE (merged `44f1641d`)
- **Workbench ADR v0.2** (`TASK_LOG/ADR_CONFIG_WORKBENCH.md`) — blueprint-aligned: shared 3D base +
  Live/Configuration wrappers, tool tabstrip + dockable drawers, drag-drop-reorder + signal links,
  single-type multi-select bulk edit, known-hardware double dropdowns, versioned export/import with
  plugin pins, full Section-6 taxonomy. One flagged non-conflict: the deferred programmable
  step-router (text + Scratch-like view) has no blueprint counterpart — kept as future wave.
  **READY FOR OWNER REVIEW.**
- **Image attribution implemented**: `ContentImage` entity (filename-keyed, deduped), seeded from
  `src\Data\images\manifest.md`; new `images` REST collection with ETag; profiles keep attribution
  via filename join; graceful no-attribution fallback; migration `AddContentImages`.
- **Timeline/Map/Configurations API extension — REPORT ONLY, awaiting go**: API side already
  complete (seed loader + REST serve timeline/locations/configurations); app-side gap ≈ M (a day
  incl. tests): 3 IContentClient reads + mappings, VM refresh swaps with selection preservation,
  degraded gating per the owner's API-sourced rule. Shape decision needed: reuse Models types vs
  new DTOs for map pins / timeline rows. **Owner/coordinator decision requested.**
- Validation on his branch: 0 warnings; Models 70 / UI 247 / Integration 27.

### 7.4 Final verification (07:35 UTC) — GREEN
- Post-Jordan-merge: build 0 warnings/0 errors; **Models 70 · UI 253 · Integration 27 = 350/350**.
- Still open — owner decisions:
- Owner decisions queued: workbench ADR review; Timeline/Map/Config wiring go/no-go; Taylor Q1–Q3;
  Sam S-Q1–S-Q4; Rowan's 2 approve-blanks; plugin-library confirm; plan sign-off.