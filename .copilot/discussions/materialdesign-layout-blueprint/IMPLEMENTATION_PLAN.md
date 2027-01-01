# Enigmatic Layout/Plugin Implementation Plan — DRAFT for squad agreement + owner judgement
(Coordinator synthesis, 2027-01-01 01:10 UTC. Consolidates: owner directives 2026-12-31/01-01,
Alex B1–B9, Rowan R1 + B1–B7 build order, Taylor B-T1–B-T7, Sam S-B1–S-B5, plugin-library
research, coverage targets. Reviewer confirmations pending — noted below.)

## ⚠ OWNER STAGE-ORDER RULING (2027-01-01, stand-up chunk) — supersedes letter order below
The squad-agreed A–F sequence is reordered so ALL functionality lands before docking/plugin
features. Authoritative order:

| New order | Content (source stage) |
| --- | --- |
| **A** | Test coverage programme (was A) |
| **B** | Shell + page scaffold (was B) |
| **C** | View templates (was D) |
| **D** | 3D workbench (was F, incl. F0 ADR gate + Taylor R1 phases) |
| **E** | Docking spike + drawers (was C — now gated behind functionality) |
| **F** | Plugin host (was E — E1 spike/E2 contracts/E3 ingest) |
| **G** | **NEW: bit-by-bit migration of existing slices to plugins** (each slice ported behind the plugin contract post-F, per-slice, owner-ordered) |

Rationale (owner): "get all the functionality in place before we add the docking and plugin
features." Stage G is new scope — previously built-ins moved behind the contract as a single
phase-1 step inside E2; it is now its own stage after the plugin host.

## Guiding principles (owner-set)
- Coverage programme is the TOP implementation priority (owner 2027-01-01 01:05): all coverage
  implementations + existing code covered per targets, ideally before/alongside layout work.
- Owner is willing to forego a working app version if the layout changes require it.
- Layout blueprint is decided in principle; implementation stages below need owner sign-off at
  the 07:30 stand-up.
- Local commits only; path-scoped commits; never push; worktree protocol.

## Stage A — Test coverage programme (owner priority; runs FIRST/in parallel)
- **A1 COV-1 reporting**: `Tests/run-coverage.ps1` (per-project `--collect:"XPlat Code Coverage"`
  into `artifacts/coverage/<type>/`) + ReportGenerator (add to `.config/dotnet-tools.json`)
  merging Cobertura → per-test-type HTML + `CoverageSummary.md` + merged AllTests; shared
  `coverlet.json` exclusions (heads, generated feature.cs) recorded in report header.
- **A2 UI test traits/batches**: `[Trait("Slice",…)]`/`[Trait("Batch","B#")]` across the UI suite
  (B1 Smoke/Shell … B7 Library/Config per Avery's mapping); additive, survives slice re-hosting.
- **A3 Mutation path**: stryker-config `testProjects`/`testPath` fix + baseline re-run;
  `mutation-probes.json` + runner (4 seeded probes) as CI expect-failure job.
- **A4 Inter-unit suites** (owner definition): `Models.Tests/InterUnit/` (config→pipeline→output
  chains, private-through-public-wrapper) + `UI.Tests/InterUnit/` (wire DTO→service→VM), tagged
  `Type=InterUnit`.
- **A5 `EnigmaNG.ContentApi.Tests`**: WebApplicationFactory + temp SQLite (zero coverage today;
  Jordan's rebase adds some — extend from there).
- **A6 COV-2 gap-driven tests to targets** (Unit ≥90, Inter-unit ≥75, Integration ≥75, mutation
  zero-survivors on probe set): Models first → ContentApi → App ViewModels; UX golden snapshots
  (Windows-CI comparison, ~15 views); MigrationTesting.md checklist (v1.0+).

## Stage B — Shell + page scaffold (pre-5 Jan target, per Alex B9)
- **B1 Title/status bars + menu**: custom camo title bar (no interactions; subtitle from page
  definitions), pinned status bar; static nav menu rebuilt as TreeView accordion — up to 3 levels,
  one-expanded-per-level, ancestor highlighting, Material.Icons everywhere (retire Unicode glyphs),
  rotor-list chrome (ambient; click-to-centre on nav-class lists per Rowan follow-up), content-driven
  width (no overflow, owner Q4).
- **B2 Page-content-area scaffold**: tool tabstrip (vertical, collapses to icon strip), centre
  view-content host, right action drawer — **non-dockable initially** (owner-permitted); per-user
  settings store (`%LOCALAPPDATA%\Enigmatic\`) + reset-layout escape hatch.
- **B3 Shared building blocks** (Rowan build order — **sequenced, not parallel**; Card/panel and
  section-header are prerequisites for B1's menu chrome): RotorList → Card/panel (kill 8×
  duplicates) → section header/toolbar row → status chip → EmptyState → settings row → photo card
  → zoom cluster.
- **B4 Re-host the 10 existing slices** on the scaffold behind an **internal slice-host interface
  (pre-contract)** — formalise behind the plugin contract (`EnigmaNG.Plugin.Abstractions`) in E2
  (Alex delta 1: Stage B must not implicitly depend on Stage E's API); no external plugins yet;
  in-pane titles retire (title bar owns titling).
- **B6 Menu-key registry + slice-key migration seeded in Stage B** (Alex delta 2): core-owned
  dotted menu-key registry and the `--slice` enum→string-key migration land HERE (not E2);
  resolve the canonical `%LOCALAPPDATA%` folder (`Enigmatic` brand per owner's app-relative-paths
  ruling) with an **ADR amendment before B2 writes any settings code** (owner answered Q4
  2026-12-31 20:15 — record it in the ADR to close the split).
- **B5 Theme convergence** (Rowan R2) BEFORE real Material controls land; A12 dashboard accent fix;
  dashboard fixed pane slots + `IPaneContributor` interface stubbed.

## Stage C — Docking (post-gate, spike-gated)
- **C1 Spike**: wieslawsoltes/**Dock** (`Dock.Avalonia`) on win-x64 + **CM5 linux-arm64 validation**
  (Rowan R4); restyle tab headers/splitters with Material tokens; per-page layout persistence +
  reset (**reset extends to pane POSITIONS, not just widths, once docking lands** — Rowan);
  fallback = hand-rolled tabbed groups if the spike fails. Tool/action drawers become
  dockable panes; default L→R arrangement preserved.

## Stage D — View templates
- **D1 Content Viewer**: banner/profile layout modes (one template, BannerMode enum); Related
  Content + Citations always-trailing sections; extend ContentApi wiring to Timeline/Map/
  Configurations (owner gating clarification: all content from API; degraded state disables
  API-dependent slices); image attribution/license metadata in ContentApi + seed harvest.
- **D2 Timeline**: animated band-fill (deselected lane shrinks, remainder grow) — animation MUST
  honour the reduce-motion gate (suppressed in headless tests, per Rowan); filters into right
  drawer; zoom stays canvas overlay.
- **D3 Geo Viewer**: `IMapRenderer` seam FIRST (Sam S-R4), then LOD/eased-zoom/cluster-resolve on
  the hand-rolled renderer (owner Q8 ruling); `ParseGps` sign fix + golden tests BEFORE event-pin
  content work (Sam S-B5); Stage-1 data = Natural Earth 10m vector (public domain); A8 golden
  suite = regression gate + new LOD golden cases; street-level tiles deferred pending S-Q2/S-Q3.
- **D4 Settings/About** (core templates, not plugins): Settings/About left-drawer list swap;
  plugin list pane (host-fed, degraded variants); licensing pane reuses CycloneDX table + search.

## Stage E — Plugin host (January sessions, post-deadline)
- **E1 Spike (owner ruling 2027-01-01 11:23 — A-021):** **DUAL SPIKE** — vet then spike BOTH
  `Asv.Avalonia.Plugin` (owner leaning) and `McMaster.NETCore.Plugins` 2.0 on .NET 11 (research
  recommendation; maintenance-mode tension noted); hand-rolled ALC fallback only if both fail.
  Library rules apply first: no restricted/paid/unmaintained/archived licences. Judge implementation
  fit + maintainability, then commit to one. **Explicit constraint (Alex delta 3, owner
  ruling 2026-12-31 20:15): v1 plugin lifecycle is load-at-startup / restart-to-unload — the spike
  must not silently reopen "unload" scope** (Avalonia #17129 makes true unload unreliable anyway).
- **E2 Contract + built-ins**: `EnigmaNG.Plugin.Abstractions` (`IEnigmaPlugin`: Identity,
  ConfigureServices, RegisterViews, RegisterMenuItems, MigrateContentAsync); menu-key registry
  (core-owned dotted keys; unknown parent → skip + degraded); dashboard pane contributors; built-in
  slices move behind the contract (phase 1), external ALC plugins from `plugins/` (phase 2).
- **E3 Content ingest**: `POST /api/ingest/{pluginId}` (+ offline mode), ownership columns,
  `PluginIngestLog` idempotency, `Origin=Plugin:<id>` additive rows (Alex B4); auth story
  (local-only default, token-gated).

## Stage F — 3D workbench (after Jordan's revised ADR; phased per Taylor R1)
- **F0** Jordan's ADR revision vs blueprint (in flight) — owner reviews.
- **F1** Shared 3D base: `MachineSceneViewBase` + canonical renderer-agnostic document model;
  CM5 gets the 2D schematic as PRIMARY view (Sam S-B4).
- **F2 GATE (Taylor delta 1):** the workbench data model is BLOCKED on the owner's answers to
  Taylor's Q1–Q3 (machine-vs-node scene; topology auto-detect vs declare; Blank-rotor slot/
  importer semantics) and Jordan's revised ADR — design finalises only after; nobody starts on the
  wrong scene model.
- **F2** Phases: display-only → selection/properties (single-type multi-select, bulk ring/step,
  char-map single-only) → drag-drop-link editing (snap-to-slot, step/data link distinction,
  cluster pin bundles) → canned-settings double dropdown (**built-in registry only at first** —
  external preset feeds follow E3, Taylor delta 3) → versioned export/import wizard (formatVersion
  + per-component min plugin/version pins + embed overrides).
- **B-T6 placement (Taylor delta 2):** DEMO/attract-mode toggle + idle auto-start → Stage B4
  (LiveModel re-host, as a right-drawer toggle); double-step callout overlay → F1 (rides the
  shared 3D base).

## Cross-cutting rules
- A8 golden suite gates ALL map work; DEC updates as decisions seal; no external-repo PRs without
  owner review; MaterialDesign theme colours only; visible scrollbars; citations on all content.

## Squad agreement status
- Drafted by coordinator from: Alex (B1–B9), Rowan (R1, B1–B7), Taylor (B-T1–B-T7), Sam
  (S-B1–S-B5), Avery (test strategy), plugin research.
- Confirmation requests sent to Alex, Rowan, Taylor, Sam, Avery (2027-01-01 01:10 UTC); responses
  recorded here when they land. Owner final sign-off at 07:30 stand-up.

### Responses
- **Sam — CONFIRM** (01:40 UTC): staging/ordering/item placement all check out (D3 seam→LOD→
  ParseGps gating, F1 CM5-2D-primary, A8 cross-cutting gate). Minor non-blocking note: D1's
  wiring extension has a soft data dependency on S-B5's ParseGps fix if event GPS is in scope.
- **Alex — CONFIRM after deltas 1–3, now applied** (01:45 UTC): B4 reworded to pre-contract
  internal slice-host interface; new B6 seeds menu-key registry + slice-key migration + ADR folder
  amendment in Stage B; E1 records the load-at-startup/restart-to-unload constraint explicitly.
- **Rowan — CONFIRM** (01:50 UTC) with three non-blocking observations, all applied: B3 read as
  SEQUENCED (Card/section-header prerequisite for menu chrome); D2 band-fill animation honours the
  reduce-motion gate; C1 reset extends to pane positions once docking lands.
- **Taylor — CONFIRM after deltas 1–3, now applied** (01:55 UTC): F2 gate on owner Q1–Q3 +
  revised ADR; B-T6 placed (attract mode → B4, double-step callout → F1); F2 dropdown built-in
  registry only until E3.
- **Avery — CONFIRM** (07:25 UTC): Stage A ordering A1→A2→A3→A4→A5→A6 matches her report; A1/A2
  already IMPLEMENTED and merged (`270a952b`) — baseline numbers in the stand-up report §7.

## STATUS: SQUAD-AGREED (5/5 — Sam, Alex, Rowan, Taylor, Avery) — awaiting owner sign-off at
## the 07:30 stand-up.