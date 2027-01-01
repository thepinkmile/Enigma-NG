# Enigmatic App — Local TODO (app-session work queue)

App-local tracking for the Enigmatic desktop app work thread (kept here per owner directive —
this is NOT the global hardware backlog in `.copilot/todos/`). Full feedback detail with context
and dispatch grouping: `src\Software\GUI_App\TASK_LOG\OWNER_FEEDBACK_2026-12-31.md`.

Last updated: 2026-12-31 13:55 UTC (merged: Taylor A1/A2/B1 `cdaad6b`, Alex A3–A5/E4 `03cc07e`,
Sam A8/A7/A9 `24ca57d`, Rowan B3 `c85d68b`; integrated verification pending).

## Regression / broken (priority)

- [x] **A8 CRITICAL** — map geography (Sam, `bd6fc7f`/merged `24ca57d`): pins/projection/coastlines
  verified CORRECT; root causes were (1) `ZoomToCluster` stale-scaled-pixel centroid + new scale
  mismatch flinging the camera into empty ocean (Bletchley landed at screen x=20556), (2) flat→globe
  hand-off centre clobbered by VM centre-on-selection. Fixed + 15 golden geography tests proven to
  fail pre-fix. Owner to re-verify visually at next check-in.
- [x] **A1/A2** — Signal Trace never shows regardless of toggle state; Trace Speed control not visible/working (Taylor: key presses re-armed to run the single-pass trace under the toggle; toolbar hint removed so TRACE SPEED fits the 960px minimum; speed re-paces live)
- [x] **A3/A4/A5** — shell nav (Alex, `65b66a5`/merged `03cc07e`): A3 root cause = `Button.railNav`
  style pinned `HorizontalContentAlignment=Left` so the Centre binding never applied (prior fix
  `f790dfa` was correct but defeated); style now `Stretch` + arranged-geometry guard test. A4:
  persistent chevron when rail expanded. A5: flyout `OverlayInputPassThroughElement` restores
  hover-intent switching (Avalonia 12 light-dismiss overlay was swallowing pointer moves).
- [x] **A6** — citation hyperlinks (Jamie, `ddda9aee`/merged `0c7ebde`): root cause = Avalonia 12
  renders HyperlinkButton content via an `AccessText` part whose foreground resolves to Black;
  app-wide style now binds AccessText to the HyperlinkButton's own Foreground (theme-token driven;
  also fixed the silently-affected Settings licence links). 2 regression tests.
- [x] **A7/A9** — globe/map (Sam, merged `24ca57d`): globe max zoom 3×→7× with depth-based hand-off
  at 2× fitted theatre scale; Timeline-family explicit zoom controls (−/+, 7-dot indicator, Fit);
  zero-delta wheel no longer misread as zoom-out. Pinch zoom-out gesture: verify at check-in.
- [x] **A10/A11** — GridSplitters (Quinn, `cad9d4c`/merged `9fbce5b`): root cause = invalid
  ResizeBehavior wiring (Avalonia 12 default BasedOnAlignment→PreviousAndNext looked for a next
  row/column that didn't exist in Configurations; Profiles worked only by coincidence). Splitters
  pinned explicitly (ResizeDirection + PreviousAndNext); Configurations detail pane restructured;
  photo-less configs collapse the photo track. 6 regression tests with real Thumb drags.
- [ ] **A12** — dashboard power "active" icon/text black (should be yellow/orange accent)

## Themed-styling directives

- [x] **B1** — Material Design toggle states: enabled/disabled theme colours; remove ON/OFF text from Signal Trace (Taylor: toolbar toggles are now check-state ToggleButtons — ToggleBg/ChipCheckedBg/Accent/Divider theme family, no state text)
- [x] **B2** — 3D bevel splitter (Quinn, merged `9fbce5b`): app-wide bevel GridSplitter template +
  palette tokens SplitterFace/SplitterBevelLight/SplitterBevelDark; flat RailBg bars removed.
- [x] **B3 MAJOR** — visible scrollbars (Rowan, `26c1364`/merged `c85d68b`): root cause proven by
  headless probe — all ScrollBar template part brushes resolve to NULL under Material/Fluent
  themes (structurally present, painted transparent). Fixed app-wide in `App.axaml` (palette
  track/thumb/arrows + orientation-aware arrow converter); all 11 slices route through the shared
  style; 3 regression tests assert painted+visible.

## UX improvements

- [~] **C1** — SUPERSEDED by blueprint (2027-01-01): docking model makes drawers user-resizable/
  re-arrangeable; the edge-tab concept is absorbed into dockable panes. Parked.
- [x] **C2/C3** — Profiles (Jamie, merged `0c7ebde`): search now filters on profile NAMES only
  (placeholder/tooltip updated; no 3-char minimum existed — odd feel came from role/body-adjacent
  matching); selected item highlighted with ChipCheckedBg + Accent outline. Tests cover both.
- [~] **C4** — SUPERSEDED by blueprint (2027-01-01): the 3D Viewer workbench template + D3 ADR
  absorb the configurations redesign (drag-drop components, signal links, canned settings). Parked;
  re-scope against Jordan's revised ADR if the workbench slips.
- [ ] **C5** — citations for ALL content (Profiles currently have none)

## Features

- [ ] **D1/D2** — add SIGABA (with step-router component) + Typex setup definitions; stop gating
  configs without hardware (only Apply disabled). PARTIALLY ABSORBED: the SIGABA step-router lives
  in the workbench/D3 ADR (StepperController, Section 6 taxonomy); Typex setup definition and the
  Apply-only hardware gating (now content-availability gating per owner 2026-12-31 clarification)
  remain live.
- [ ] **D4 (APPROVED)** — ContentApi app-side wiring: use the Content REST API for everything
- [ ] **D5 (APPROVED)** — create the DEC for ContentApi, including the citations-for-all-content decision
- [x] **E4** — stray `.NET Host` processes: root cause = orphaned child on hard app death; fixed
  with Windows job object `KILL_ON_JOB_CLOSE` + tree-kill `Stop()` (Alex, `5b1fc43`, merged `03cc07e`)
- [ ] **D3** — configuration workbench vision: ADR first, owner reviews before build (3D WYSIWYG toolbox, drag-drop, detail-card dialogs, deferred programmable step-router). **ADR draft is Jordan's next task after D4/D5 — notify owner when ready (parallel review).**

## Owner ADR amendments 2026-12-31 (applied to ADR + D4 implementation by Jordan)

- [ ] **ContentApi**: SQLite in the **API application directory** (not user profile); DB populated
  externally by owner's CI/CD (markdown+images → DB file); "drop in new .db" = content update path
- [ ] **ContentApi**: dedup content; **cross-entity links** (people ↔ dates/birth/death/achievements
  ↔ locations/events); **citations as own table** linked to catalog entities
- [ ] **ContentApi**: **NO fallback** — API absent ⇒ dashboard degraded-state chip + Educational
  menu item disabled. Wiring approved (not deferred); ADR §10 to be amended

## Follow-ups for other sessions (NOT this sprint — app focus until 5 Jan)

- [ ] **TinyFFR platform-support session** (owner directive): fork the project in a dedicated
  session; investigate what's needed for linux-arm64 (Pi5/CM5 — owner believes the library should
  work there) and win-arm64/osx-x64 natives; also evaluate **mobile support**. Upstream issue
  feedback per A-014 policy; no external PRs without owner review.
- [x] **dotnet-tools manifest (DONE — Jamie, `0090898`/merged `0c7ebde`)**: add
  `.config/dotnet-tools.json` at `src\Software\GUI_App\` with `vpk` 1.2.161, `dotnet-stryker`
  5.2.0 and `DemaConsulting.DoxygenTool` 1.18.0 (dotnet wrapper for Doxygen — found via NuGet,
  owner approved all three); TEMP portables retired afterwards. Devs just `dotnet tool restore`.

## Coverage programme (owner directive 2026-12-31 12:45 UTC; PROMOTED 2027-01-01 01:05 UTC)

**Owner priority update 2027-01-01 01:05:** ideally ALL test-coverage implementations done and
existing code covered per the targets below — coverage work is now the TOP implementation priority
(ahead of layout implementation). Owner is willing to forego a working app version if needed for
the layout changes. Stand-up agenda: what was fixed, ideas for judgement, review feedback/questions,
and the squad-agreed implementation plan.

Owner coverage targets (standing policy):

| Test type | Target |
| --- | --- |
| Unit tests | ≥ 90% |
| Inter-unit tests | ≥ 75% |
| Integration tests | ≥ 75% |
| Mutation tests | Zero surviving mutations |
| UI tests | Every feature/user-action tested; categorised into runnable batches (per-change batches now, all overnight in CI/CD) |
| UX tests | Every behaviour + visual style checked (snapshots / visual inspection where possible) |
| Migration testing | Manual upgrade-path testing for app updates + DB migrations (from v1.0 official release onward) |

- [x] **COV-1 — DONE (Avery, `0ea0ac6`/merged `270a952b`)**: `Tests/run-coverage.ps1` +
  `Tests/coverlet.json` + ReportGenerator 5.6.5 in manifest; per-type HTML + CoverageSummary.md +
  merged AllTests. **First baseline: Unit 91.1% (target ≥90 MET), Integration 28.1% aggregate
  (HardwareApi 98.7%/Contracts 100%), UI 72.1% (App branch 51.8%), merged 74.7%.** A2 UI traits
  shipped too (Slice/Batch B1–B7 on all 30 classes; batch filtering verified; 4 CS8600 warnings
  fixed). Mutation state unchanged (`MUTATION_TESTING.md` — Stryker harness anomaly; A3 queued).
  **"Inter-unit tests" DEFINED by owner 2026-12-31**: tests that use multiple units chained for a
  given function — exercising composable processes/function chains rather than a single function's
  input/output. Testing private functions reached through their public wrappers; layer-transition
  paths (e.g. DB DTO → system classes → UI DTO). Distinct from component tests (next level up,
  e.g. REST endpoint tests) and module-level tests (e.g. hosting the API with all middleware).
- [ ] **COV-2 — Implement extra tests to raise coverage to targets** (follow-on from COV-1,
  gaps-driven; includes UI test categorisation into batches and snapshot/visual UX test approach).

## Design discussion queued (owner, 2026-12-31 12:36 UTC — start when owner is back)

- [ ] **MaterialDesign page-structure convergence** — deep-dive discussion on MaterialDesign
  library controls; converge page/screen structure on a single pattern/style for simpler future
  extension: common shared building blocks, then move pages to a vertical-slice style via plugins
  (plugin architecture to be discussed and planned fully in the same session). Needs detailed
  MaterialDesign knowledge — Rowan (UI/UX) lead + Jordan; prepare options for owner approval,
  not open-ended questions.

## Final wave (owner directive 2026-12-31 08:34 UTC)

- [ ] **Squad-wide app review** — EVERY roster member reviews the app from their own domain
  perspective and submits suggestions (change / implement / polish / fix). Read-only review agents
  (QUINARY), batches of max 4. Consolidated into one report presented to the owner at the next
  06:00 UTC check-in/stand-up. Runs AFTER waves 1–2 merges so reviewers see the fixed app.

## Next stand-up agenda additions (owner request 2026-12-31 10:10 UTC)

- [x] **Assumptions review** — DONE: file reclassified `ASSUMPTIONS.md` → `DECISIONS.md`
  (owner 2027-01-01: he answered every question, so entries are decisions, not assumptions).
  A-001…A-024 all resolved; IDs kept for cross-reference stability.
- [ ] **Open squad questions** — consolidate unanswered questions from all agents into one list for
  the owner to answer at the stand-up.
- [ ] **Proactive idea proposals** — owner directive 2026-12-31: squad must bring ready-made ideas
  he can approve without detailed Q&A (competition standard).
  - Taylor report filed (session `files/ideas-taylor-2026-12-31.md`): top-3 = DEMO/attract mode,
    optional sound design (default muted), clickable 3D plugboard; + 6 nice-to-haves; + 5 detail
    findings (CLEAR resets rotor positions to AAA instead of loaded config; stale 3D rotor labels
    after config load; unbounded trace queue; X-RAY toggle not persisted; dead MachineScene public
    API).
  - Alex report filed (session `files/ideas-alex-2026-12-31.md`): top-3 = crash-proofing + file
    logging, `--kiosk` hardened mode, ContentApi managed-child + degraded-state wiring; + 7
    nice-to-haves (settings persistence, Velopack flow, CI workflow, content-health chip, F-03/F-05,
    diagnostics bundle, non-blocking launcher); + 7 detail findings (ContentApi ETag ignores
    ContentVersion — breaks drop-in-.db path; Enigmatic-vs-EnigmaNG data-folder split; broken
    `GetProgrammingStatusAsync` fallback; --help omits ContentApi; no Content-Type enforcement on
    config PUT; Settings stubs).
  - Avery report filed (session `files/ideas-avery-2026-12-31.md`): full COV-1/COV-2 blueprint —
    run-coverage.ps1 + ReportGenerator, UI trait batches B1–B7, Stryker `testProjects` config fix
    (likely root cause of the 0% anomaly), mutation-probes CI harness, InterUnit suite patterns,
    new ContentApi.Tests project (zero coverage today), golden-image snapshot UX, migration
    checklist. 10 prioritized approve-blanks.
  - Consolidation into the stand-up proposal list pending (awaiting Jordan/Quinn/Jamie + final-wave
    reviews).

## Owner feedback 2027-01-01 12:45 — QUEUED (hold: no implementation until workbench ADR review complete)

- [x] **Seed owner's local ContentApi DB** — DONE 15:55 UTC (coordinator, main checkout):
  `dotnet run --project EnigmaNG.ContentApi -- --seed <abs>\src\Data` → **36 profiles, 71
  locations, 42 timeline events, 21 configurations, 11 topics, 110 references, 370 links, 37
  images, 0 skipped**. DB: `EnigmaNG.ContentApi\bin\Debug\net11.0\content.db`. NOTE: 71 locations
  still carry the dedup defect (Sam's fix wave in progress, not merged).
- [x] **ContentApi ADR v2 + Workbench ADR v0.3** — DONE (Jordan, `a458c38d`): v0.3 owner-review-
  pending with all 14:18/15:18 rulings; v2 folds A-018/A-019/A-020; markdownlint clean.
- [x] **Retire `run-coverage.ps1`** — DONE (Avery): script moved to `.recycle-bin/`; USAGE.md §2
  "Coverage reporting (manual)" documents raw `dotnet test --collect` + `dotnet reportgenerator`
  commands + merged AllTests command + CI note; coverlet.json retained as manual/CI exclusion
  reference. Owner + Keboo review at CI implementation.
- [~] **Location fix wave (P — before layout-template changes):** DISPATCHED 15:52 (Sam,
  `wt-sam-geo`, branch squad/sam-geo-fix) — parser double-sign fix, dedup fix, canonical registry,
  E1–E8 corrections, verification-status marking, MapViewModel convergence; configurations/topics
  seeding HELD until TPH.
- [ ] **Seed ALL entity types** (configurations/topics carry Where coords) — HOLD until TPH
  scheme (A-020) implemented.
- [ ] **Verification-status research wave:** resolve the 9 unverifiable + ~8 approximate locations
  (further research; 100%-verified target); where unverifiable, mark content with verification
  status → **UI chip** in viewer; plan Bletchley Park expert review pass before final v1.
- [ ] **Workbench ADR v0.3** (Jordan) — after owner's v0.2 review: fold T-Q1–Q3 re-answers
  (machine scene + ghosted software-defined blocks, DATA/STEPPING wiring, blank = pass-through),
  programmability-readiness requirement, owner's §9 rulings.
- [x] **Rowan B1–B7: APPROVE ALL** (owner 12:45).
- [x] **Selected-entity list highlight: WITHDRAWN** by owner (template changes would obsolete it).
- [x] **SIGABA addendum** (last-5 encrypt only; one-way left→right; 3 middle rotors stepped —
  2 slow/4 medium/3 fast) forwarded to sigaba-research agent.

## Owner feedback applied 2027-01-01 11:23 UTC (A-017…A-024; NOTES.md final block)

- [ ] **STRYKER CONFIG FIX — P1 (owner explicit go)**: fix `stryker-config.json`
  (`testProjects`/`testPath` missing → 0% anomaly), verify mutations run and baseline mutations
  are killed. **Dispatched to Avery (background).** No mutation skips without owner sign-off.
- [ ] **Location research — dispatched** (owner S-Q1): research agent identifies lat/lon for all
  location entities; content references location entities (no duplicated coords); every
  location-referencing entity gets a map pin; converted raw values keep their original recorded.
- [ ] **ContentApi generic-storage rework (A-020)**: TPH single-table entity storage + EAV
  metadata table + plugin converters. Design task first (Jordan) — current per-entity schema +
  migrations need rework; interacts with A-018/A-019.
- [ ] **ContentApi image blobs + triple hashing (A-018)**: BLOB + MD5/SHA256/SHA512 columns,
  hash-based dedup, `GET .../images/{id}/data`; seed importer copies bytes.
- [ ] **Abstractions libraries (A-019)**: `EnigmaNG.ContentApi.Abstractions` +
  `EnigmaNG.HardwareApi.Abstractions` (DTOs + interfaces) consumed by implementations and app.
- [ ] **Timeline/Map/Configurations app-side wiring (~1 day)**: 3 IContentClient reads via new
  DTOs, VM refresh with selection preservation, degraded gating. Go pending with A-019/A-020 shape.
- [ ] **Plugin dual spike (A-021)**: Asv.Avalonia.Plugin vs McMaster.NETCore.Plugins — licence/
  maintenance vetting first, then short implementation spikes; decide at Stage F.
- [~] **SIGABA topology fact-check (A-022)** — research COMPLETE (patent-verified; owner
  clarifications recorded 15:18); follow-up in flight (multi-trace replication + sigaba-design.md
  reconciliation, owner 14:53). Feeds Jordan's ADR + canned profiles.
- [~] **Typex deep research** — DISPATCHED 15:20 (typex-research, background): structure,
  stepping, public vs classified wirings, component-block mapping + taxonomy gaps. Closes the
  Typex half of D1 non-absorbed items. Owner reviewing on completion.
- [~] **SIGABA content correction wave** — DISPATCHED 16:50 (Alex, `wt-alex-sigaba`, branch
  squad/alex-sigaba-content): owner decision 16:44 — remove invalid SIGABA info (sigaba-design.md
  F1–F4/K3 scheme), recreate all SIGABA content from the verified research with full citations,
  update pre-canned SIGABA configuration definition to the real historical machine, mark entities
  verified (schema proposals only — no unilateral EF changes), local DB re-seed after merge.
- [ ] **Workbench blueprint (T-Q1..Q3 + programmability-readiness)**: machine scene with ghosted
  software-defined blocks; DATA/STEPPING pin wiring; blank = pass-through; script-typed
  controllers from day one; 24-Greek variant parked as future consideration. Feeds Jordan's ADR.
- [ ] **CLEAR fix re-scope**: reset to loaded config's initial positions (not "AAA"); app wording
  must not assume 3-letter settings (machine mimics all types). Findings list: ALL to be fixed.
- [ ] **Serilog logging**: daily-rotated file logger, default max 5 files, configurable (Settings
  candidate). POST power-on self-test approved (USM buzzer diagnostic patterns).
- [x] **NO demo/attract mode; NO sound** (USM buzzer only) — rejected ideas recorded.
- [ ] **Snapshot goldens**: add, but required to pass only on release PRs (develop→main).
- [ ] **MigrationTesting → PR template** for release/upgrade PRs (owner 11:23 item 9).
- [ ] **Enforce B1–B7 traits on all new tests** (standing rule from 11:23 item 2).
- **Deferred to owner + Kevin Bost (@Keboo)**: Velopack flow, GitHub Actions CI (incl.
  tests-coverage.yml PR reporting), kiosk forced-build decision.

## Standing rules

Branch `feature/ai-app-gen`; local commits only, NEVER push; path-scoped commits, never `-A`;
worktree protocol (agent-owned rebases); daily 06:00 UTC check-ins; roster-only dispatch;
MaterialDesign theme colours only (no hex literals); visible scrollbars everywhere; citations on
all content; NuGet packages over hand-rolled scripts;
**`docs/` is software+API documentation ONLY (USAGE.md, api/, images/) — all planning/review/
design/task-tracking files live in `TASK_LOG/`** (owner directive 2026-12-31).