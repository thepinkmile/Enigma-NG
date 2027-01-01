# Alex — Systems Integration Review: MaterialDesign Layout Blueprint (2026-12-31, read-only)

## A. Clarification questions for the owner

1. **[BLOCKING] What is "must land before 5 Jan" exactly?** The blueprint bundles shell re-layout,
   docking framework, plugin host, 4+ view templates, offline Geo, and 3D workbench. Integration
   read: none of that fits safely in ~4 days on top of the current app. Proposed cut (see B9):
   before 5 Jan = new shell layout + page scaffold + existing-content pages on it; plugin host
   design lands as a doc, implementation follows in January. Please confirm the cut.
2. **[BLOCKING] ContentApi write path.** Today the ADR is explicit: the app never writes to the
   DB; REST is read-only for the app, DB is CI/CD-populated and deployment-owned. Plugin content
   migrations require a write/ingest endpoint (and auth for it). Accept adding an ingest endpoint
   (or an offline `ingest` CLI mode) to ContentApi as part of this work? Biggest new surface.
3. **[BLOCKING] Plugin unload semantics.** True ALC unload is only achievable when nothing roots
   the plugin (Avalonia views, event handlers, timers commonly prevent it). Accept
   "restart to load/unload plugins" for v1 (load at startup, no runtime unload), or is live unload
   a hard requirement? Drives the whole DotNetCorePlugins evaluation weight.
4. **[BLOCKING] Folder-name conflict.** Q3 decision says per-user store is
   `%LOCALAPPDATA%\Enigmatic\`; ADR_CONTENT_API.md places `content.db` at
   `%LOCALAPPDATA%\EnigmaNG\`. Two names, one product. Which is canonical (`Enigmatic`)?
5. [Nice-to-answer] Plugin contract version policy: strict match or min-version ranges?
6. [Nice-to-answer] Menu key namespace: hierarchical dotted scheme (`"edu.topics.historical"`)
   locked now even for 2 levels?
7. [Nice-to-answer] Dashboard panes: only a dedicated "dashboard plugin", or any plugin may
   contribute? (Recommendation: one owner per pane.)
8. [Nice-to-answer] Per-plugin license bundles: manifest requires a CycloneDX/license file per
   plugin so the About licensing pane aggregates without scanning? (Recommendation: yes.)

## B. Implementation proposals (confirm/deny)

- **B1 — Migration path: incremental, built-ins-first.** Split shell into `EnigmaNG.Shell` (core:
  window, menu engine, dock host, template host, settings) + `EnigmaNG.Plugin.Abstractions`
  (contract assembly; will reference Avalonia types since views are contributions). Phase 1:
  refactor the 10 slices behind `IPlugin`-shaped contracts but keep them compiled-in, default-ALC
  ("built-in plugins" via a `CorePluginHost`). Phase 2: external ALC-loaded plugins from
  `plugins/`. Core keeps: window chrome, menu taxonomy, docking surface, settings/licensing/about,
  hardware detection, status bar, DI root. Big-bang rewrite rejected.
- **B2 — Plugin lifecycle & discovery.** `plugins/<PluginName>/<PluginName>.dll`; optional
  `dependencies/` folder probed by the ALC resolver. Manifest: embedded attribute or `plugin.json`
  — id, name, version, contract-version range, content-bundle version, license file ref. Load at
  startup only; no unload in v1. Failure isolation: per-plugin load/registration wrapped; failing
  plugin disabled, logged, listed "degraded" in About; shell always starts; view instantiation
  guarded.
- **B3 — ALC mechanics.** Shared ALC keeps: host, contract assembly (mandatory), Avalonia core +
  Material.Avalonia, DI. Plugins compile against the same Avalonia version (contract-version check
  enforces). Plugin XAML pre-compiled; plugin themes merged BEFORE first view instantiation
  (cross-ALC resource lookup after view creation is a known pitfall). DI: plugin instances exposed
  as factory registrations of contract interfaces; plugin-internal DI stays inside. DotNetCorePlugins
  acceptable as the loader (wrap behind our own `IPluginHost` so it's swappable); note it doesn't
  solve Avalonia view rooting/unload and provides no sandboxing (full-trust, VS-extension style).
- **B4 — Content migrations: recommended design.** Plugin ships a content bundle (JSON + optional
  media) declared in the manifest with `contentVersion`. ContentApi gains `POST /api/ingest/
  {pluginId}` (or offline `--ingest <folder>` mode): validates schema, upserts entities scoped by
  an owned-by-plugin key column, records `(pluginId, contentVersion, checksum)` in a
  `PluginIngestLog` table → idempotent. Plugin-ingested rows additive, flagged
  `Origin=Plugin:<id>`; CI/CD baseline not overwritten; manual edits to plugin-owned rows
  rejected/warned. App start pushes bundles newer than ingested; failures surface in status bar/
  About, never block startup. Trade-offs: +1 write surface + auth (mitigate: local-only binding,
  token-gated); entities carry ownership columns; seed loader stays the CI/CD path — two writers,
  one arbiter (ownership). Direct SQLite writes by the app rejected (violates ADR REST-only).
- **B5 — Menu key registry.** Core owns static code-defined taxonomy of stable dotted string keys;
  keys never renamed, only added (retire = hide). Plugins contribute sub-items by parent key only.
  Unknown parent key → skip contribution, log warning, plugin "degraded". Core declares slot order
  per top-level item; plugin sub-items sort by declared Order then name. `--slice <id>` deep-links
  migrate from `SliceId` enum to string keys (enum retires) — confirm.
- **B6 — Dashboard pane extension points.** Named slots (`dashboard.gauges`, `dashboard.activity`)
  + `IPaneContributor { PaneId, Order, CreateContent() }`; each contributed control renders inside
  an error boundary.
- **B7 — Docking scope.** AvaloniaDock (wieslawsoltes) as first candidate — verify Avalonia 12 /
  net11 compat; fallback to minimal hand-rolled tabbed groups if stale. Main menu static
  (owner-confirmed). Per-page dock layout serialized to per-user JSON (or framework persistence,
  verified). Docking lands AFTER the 5 Jan gate.
- **B8 — Settings/About split.** `app-settings.json` = deployment-owned, read-only in UI (API
  locations shown greyed/annotated). Per-user `%LOCALAPPDATA%\Enigmatic\` JSON = user prefs (font
  size, layouts). Settings + About are CORE templates, not plugins (must render with zero/broken
  plugins); plugin list pane reads from the plugin host.
- **B9 — Sequencing vs 5 Jan. PROPOSED SPLIT — confirm.**
  - Must land before 5 Jan: shell layout (title/status bars, accordion menu with ancestor highlight,
    3-level plumbing), page-content-area scaffold (tool drawer + center + right drawer, rotor-list
    styling), existing 10 slices re-hosted on the scaffold, per-user settings store, shared
    building blocks (card, chip, list) at least for demo slices.
  - Follows in January: plugin host (B1–B6), AvaloniaDock integration, 3D workbench,
    canned-configuration library, export/import wizard, offline Geo viewer, ContentApi ingest.
  - Rationale: production-ready app with content focus next; a plugin host landing days before a
    competition is the classic way to arrive with a broken demo.

## C. Risks / red flags

1. Scope-vs-deadline collision (HIGH) — B9's cut needed; #1 item.
2. Avalonia ALC unload effectively unsupported (HIGH) — ALC gives dependency isolation, not true
   unload; reset expectations now if VS-grade unload is expected.
3. ContentApi write surface doesn't exist (HIGH) — B4 needs ingest endpoint + ownership columns +
   auth; ADR amendments required; unstarted work.
4. AvaloniaDock maturity (MED) — verify Avalonia 12 + net11 + layout serialization; keep the
   hand-rolled fallback real.
5. Folder naming split Enigmatic vs EnigmaNG (MED) — resolve before any settings code lands.
6. Contract drift (MED) — manifest contract-version check must hard-fail; versioning discipline
   from day one.
7. Deep-link breakage (LOW) — SliceId enum → string keys touches --slice parsing, header switch,
   cross-slice wiring; schedule inside B1 Phase-1.
8. XAML/resources across ALCs (MED) — plugin themes registered before view creation; host-side
   plugin-view factory owns merge-then-instantiate order.