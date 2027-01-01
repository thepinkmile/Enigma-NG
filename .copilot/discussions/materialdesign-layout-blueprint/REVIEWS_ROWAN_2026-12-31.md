# Rowan (UI/UX) — Blueprint Review: MaterialDesign Layout Blueprint (2026-12-31, read-only)

Current-state claims verified (Material.Icons referenced in csproj + licenses only, zero XAML usage).

## A. Clarification questions for the owner

- **Q1 (BLOCKING) Rotor-step scroll: literal or ambient?** "Scrolling reads like a rotor stepping"
  could mean (a) the list SNAPS per item/rotor-step on scroll, or (b) purely visual flavor (edge
  curvature + shadow) with normal free scrolling. Snapping changes behavior fundamentally and
  fights accessibility guidance. Strong recommendation: (b) flavor-only, snapping opt-in per list.
- **Q2 (BLOCKING) Tool-tabstrip orientation when collapsed.** Vertical (icon strip like the nav
  rail) or horizontal? Vertical-consistent recommended — one collapse idiom everywhere.
- **Q3 (BLOCKING) Docking framework decision timing.** Building-block work can't be finalized
  against an unknown pane API. Lock AvaloniaDock as the candidate to SPIKE first now, so shell
  chrome work doesn't stall?
- Q4 (nice) Menu overflow at 3 levels: accept menu scrolling, or level-3 items flat-with-rails to
  save horizontal space? 3-level tree inside 240px gets tight by level 3.
- Q5 (nice) Title bar interactions: standard window buttons, drag region, double-click-maximize?
  Does the page title carry a subtitle/tagline or strictly one line?
- Q6 (nice) Dashboard pane extension points: fixed slots (core owns grid positions, plugin fills
  content — recommended) or plugins add whole panes?
- Q7 (nice) Timeline band-fill: animate or snap when a band is disabled? Do drawer filters include
  theatreChip filters + zoom, or does zoom stay as overlay chrome on the canvas?
- Q8 (nice) Geo Viewer offline scope gate: if no viable linux-arm64 candidate lands, is the
  fallback the hand-rolled renderer with a SMOOTHED transition, or defer the page?
- Q9 (nice) Settings scope beyond font size: layout reset, theme (dark/light vs fixed camo?),
  licensing pane depth?
- Q10 (nice) Empty-state policy: standardize one EmptyState block (icon + line + optional action)?

## B. Implementation proposals (approve-blank)

- **B1 RotorList building block:** ONE `RotorList` control (ListBox subclass/style) owning rounded
  edges (container corner radii, not per-item), inset top/bottom shadow gradients ("behind the
  pinned bars"), shared scroll presentation token for nav menu + every entity/tool list drawer.
  Templated ListBox + reusable `RotorChrome` style; free-scrolling look only (per Q1); optional
  `RotorList.Snapping=false` attached property. CM5 perf: no per-item shadows/BoxShadows (static
  container only); headless-safe via `RotorMotion.Enabled` respecting reduce-motion. Over-decoration
  risk: container-only treatment, no item-row theming; `RotorList.Dense` drops gradients for >~50
  items; deny rotor chrome on popups/dropdowns/overlays.
- **B2 Menu accordion:** TreeView-based accordion (Material styling), one-expanded-per-level via
  shared expansion coordinator (TreeView doesn't natively enforce it), ancestor highlighting via
  `HasActiveDescendant` attached property. **Adopt Material.Icons for ALL menu/tool/status items;
  retire Unicode glyphs** (already installed, unused); plugin icons = icon-name strings resolved
  against the Material set (fallback: generic glyph + warning). Chevrons = rotating Path (150ms),
  not glyph swap. Tooltips: Material ToolTip, 400ms delay, collapsed mode + keyboard focus. Three
  visually distinct states: active (filled pill + accent), expanded (chevron only), ancestor
  (subtle accent bar, no fill).
- **B3 Tabstrip + docking:** AvaloniaDock as pane engine (spike per Q3), restyle tab headers/
  splitters with Material tokens; do NOT hand-roll unless the spike fails. Default L→R dock
  regions, locked nav rail; layout persisted in per-user JSON store + "reset layout" in Settings.
  Collapse-to-tabs = vertical icon strip (24-32px) matching nav rail idiom; double-click edge to
  re-expand. Action drawers get distinct visual weight (card token + accent top edge).
- **B4 View templates:** ONE shared page-chrome template (compact context line + optional inline
  actions; in-view header reduces since title now lives in the title bar — in-pane 20-22px titles
  RETIRE, double-titling fix). Content Viewer: Related Content = chip row under sectionTitle
  (deep-links); Citations = compact numbered list (link + accessed-date), not collapsible;
  title-image vs profile-image = two layout modes (BannerMode enum) of ONE template. Timeline:
  band-fill via Grid row-height recalc; animate 200ms if Q1=flavor; filters in right drawer, zoom
  overlay on canvas (recommended, pending Q7). Geo Viewer UX contract (framework-independent):
  (a) eased continuous zoom with LOD thresholds (continents → countries → pins), (b) clustering
  that visibly resolves into single pins, (c) zoom-cluster control consistent with Timeline —
  spec now, renderer choice later (T3 research).
- **B5 Settings/About:** left-drawer Settings/About list = rotor-list pattern (zero new chrome);
  plugin list pane = two-column list (name, version+status) with failed variant chip; licensing
  pane REUSES the existing CycloneDX table (licenses.cdx.json) with search box — no new data path.
- **B6 Building-block disposition (build order):** 1 RotorList → 2 Card/panel (kill 8× duplicates)
  → 3 Section header/toolbar row (+ shared page chrome) → 4 Status chip (converge 4 families) →
  5 Empty/degraded state block → 6 Settings row → 7 Photo card w/ Scrim caption → 8 Zoom cluster
  (Timeline/Geo only). Retired/merged: list+detail selector (dissolves into RotorList + docking);
  page chrome/scaffold (folds into #3).
- **B7 Accessibility/consistency:** WCAG AA contrast on camo title bar + ancestor-highlight states;
  fix App.axaml dark-theme form-control patches BEFORE Material control adoption (cascade risk);
  keyboard paths for custom title bar + dock splitters (pane focus cycling, splitter resize via
  keys or Settings-width fallback); TreeView arrow/home/end semantics; AutomationProperties.Name
  on every icon-only button; all rotor-chrome insets in scalable units; test at 150% text scale.

## C. Risks / red flags

1. **R1 (HIGH) Scope stacking** — docking + plugins + rotor chrome + 6 view templates + offline map
   is a simultaneous platform rewrite. Recommend staged plan: shell/menu → rotor list + blocks →
   docking spike → view templates → plugins. Confirm staging.
2. **R2 (HIGH) Dark-theme style debt** — Material toolkit integration is style-only; App.axaml
   carries patches for broken controls; adopting real Material controls could cascade. Budget a
   theme-convergence task before B2/B3 build.
3. **R3 (MED) Rotor-step over-decoration** on dense lists + CM5 software-rendered GL.
4. **R4 (MED) Docking library maturity on linux-arm64** — validate AvaloniaDock (and MapLibre-class
   candidates) on the CM5 target, not just win-x64; the kiosk target decides the architecture.
5. **R5 (MED) Menu taxonomy ownership** — unknown-parent-key behavior must be defined (ignore +
   warning in Settings plugin pane) before plugin docs are written.
6. **R6 (LOW) Geo licensing + storage** (T3 research) and kiosk citation-link browser-launch policy
   need an owner ruling when research lands.