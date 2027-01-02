# Discussion Notes — MaterialDesign Layout Blueprint (owner-raised, 2026-12-31)

> Owner-raised discussion; notes maintained per the discussions-folder scope decision.
> Status: owner is providing his vision in free-form sections. No code impact until the full
> blueprint exists; then the squad proposes the common-implementation vs plugin-vertical-slice split.

## Section 1 — Shell layout (owner, 2026-12-31 16:17 UTC)

"The initial bit is exactly as the app is already — just to ensure we have a full layout picture
moving forwards."

- **Main window structure:**
  - **Top: title bar** — this is where each page's title is located. Sensible fixed size.
  - **Bottom: status bar** — sensible fixed size.
  - **Middle: main content area** between them.
- **Main content area, left: collapsible menu**
  - Icons for ALL menu items; **root AND child items live in the menu itself** (not flyouts).
  - Collapsed: icons only, text as tooltip; **chevron icon to the right** on items that have
    sub-items. Chevron points **down when collapsed**, **up when expanded**.
  - **Active-page highlighting**: when a menu item is the active page, that item AND all its
    parent items are highlighted (website-navigation style ancestor highlighting).
- **Main content area, right: page-content-area** (the slice host).

### ASCII interpretation (coordinator, 2026-12-31 16:17 UTC — presented to owner for confirmation)

Expanded (Educational ▸ Topics active; parents highlighted; chevron UP):

```
+--------------------------------------------------------------+
|  TITLE BAR            "Topics"   (page title lives here)     |
+-------------+-----------------------------------------------+
|  MENU       |                                               |
|  [#] Dashboard                                               |
|  [#] Live    ^                                              |
|      - Model |                                              |
|      - Map   |            PAGE CONTENT AREA                |
|  [#] Educ    ^              (slice host /                  |
|      *Topics    <- active item highlighted                 |
|      - History   <- parent "Educ" ALSO highlighted         |
|  [#] Config                                                 |
|              (chevron UP = menu expanded)                   |
+-------------+-----------------------------------------------+
|  STATUS BAR                                                 |
+--------------------------------------------------------------+
```

Collapsed (icons only; tooltip text; chevron DOWN on items with sub-items):

```
+--------------------------------------------------------------+
|  TITLE BAR            "Topics"                               |
+---+----------------------------------------------------------+
|   |                                                          |
|[#]|                                                          |
|[#]v   <- has sub-items: chevron points DOWN when collapsed; |
|[#]     hover shows the item's text as tooltip               |
|[#]v                                                          |
|   |            PAGE CONTENT AREA                            |
+---+----------------------------------------------------------+
|  STATUS BAR                                                 |
+--------------------------------------------------------------+
```

### Clarifications — ANSWERED by owner (2026-12-31 16:42 UTC)
1. **RESOLVED**: title bar + status bar pinned at their locations, full window width. Menu MAY be
   scrollable depending on item count. Owner polish ideas: slight **shadow at top and bottom of
   the menu** so it looks like it passes *behind* the title/status bars; **rounded edges similar
   to the side-on aspect of a rotor** — scrolling then reads "like a rotor stepping".
2. **RESOLVED**: expansion pushes the content area; **accordion style — only ONE item expanded at
   each level**. Currently 2 levels; **future may reach 3 levels — design for up to 3 now**.
3. **RESOLVED**: custom-drawn title bar, following the **current colour theme (camo green with
   yellow/orange font)**.

### Standing note from owner
All further sections describe the **page-content-area** only; the main-window layout above is
settled and will not be re-described.

## Section 2 — page-content-area structure (owner, 2026-12-31 16:42 UTC)

The page-content-area has **3 main sections**:

- **LEFT — expandable tabstrip of TOOL drawers.** Each tab is a *tool* for the page.
  - Most common tool: the **content-navigation entity list** (today's right-hand ListBox showing a
    small view of each entity — History/Profiles/Configurations/Topics; likely also Map/Timeline
    event lists).
  - Configuration pages: a **toolbox of components** that can be added to the configuration
    (seeds the D3 workbench vision).
  - Other tool drawers/tabs possible in future.
- **RIGHT — action-items drawer (when the page needs one).** Examples the owner gave:
  configuration-set buttons; Live Model controls (toggle buttons, trace-speed slider, message
  textbox, SEND button, cypher-text box, CLEAR/RESET).
- **MIDDLE — view-content-area (ALWAYS present).** Fills the remaining space; shows the content
  for the selected sub-item, or the main selected content. **Templates for this area will vary by
  content type** (owner has a few — coming next).

### ASCII interpretation (coordinator — presented to owner)

```
+-------------------------------------------------------------------+
|  TITLE BAR                      "Page Title"                     |
+------+---------+----------------------+--------------------------+
| NAV  | TOOL    | TOOL PANEL           |  VIEW-CONTENT-AREA       |
| RAIL | TABSTRIP|  (active tool:       |  (always fills remaining |
| (S1: |  (vert- |   e.g. ENTITY LIST   |   space — the page's     |
| menu |  ical    |   or TOOLBOX)        |   main content / the      |
| accordion)     |                      |   selected sub-item's    |
|      | [List]  |  small-view entity  |   view)                  |
|      | [Box]   |  cards / components |                          |
|      | [future]|                      |  TEMPLATES vary by       |
|      |         |                      |  content type (next)     |
|      |         |                      |                          |
|      |         |                      | +----------------------+ |
|      |         |                      | | RIGHT DRAWER (opt)   | |
|      |         |                      | | action items: buttons| |
|      |         |                      | | toggles, slider,     | |
|      |         |                      | | inputs, SEND/CLEAR   | |
|      |         |                      | +----------------------+ |
+------+---------+----------------------+--------------------------+
|  STATUS BAR                                                     |
+-------------------------------------------------------------------+
```

### Addendum — right drawer model (owner, 2026-12-31 17:24 UTC)

The righthand tab/drawer area should behave like **Visual Studio's combined window panels**:
multiple views stacked/tabbified in the same area — VS-style docking: tabbed panel groups,
drag-to-combine/uncombine, auto-hide tabs, resizable group splitters.

Implications (coordinator notes):
- The right drawer is not a single fixed panel but a **dockable panel region** — several action
  drawers can stack or tab together per page.
- This makes the **docking-framework choice** a first-class blueprint decision (ties into the
  plugin-architecture discussion and the owner's possible NuGet packages). Candidates to verify
  later: AvaloniaDock (wieslawsoltes — VS-style docking port for Avalonia), Avalonia.Dock
  (free-docking, less VS-like), or a hand-rolled tabbed-panel group if the need is modest.
  NOT decided — for the plugin-architecture deep-dive.

### Q1 — ANSWERED by owner (2026-12-31 17:31 UTC) + plugin-model declaration
1. **RESOLVED**: clicking a tab swaps the active tool; the tool panel CAN collapse to show only
   the tabs; default tool = the entity list **if available**.
   **Plugin declaration**: the default tool — and ALL tools and views — are defined by the plugin
   interface: **all tools and views are provided by plugins**.
   **Menu contribution**: plugins also define which menu items are present in the main menu — a
   plugin can declare a **top-level menu item**, or list a **sub-item by referencing the parent
   menu item's KEY**.

Implications (coordinator notes — feed the plugin-architecture deep-dive):
- The core shell must own a **stable menu-item key registry/taxonomy**; plugins attach to keys,
  they don't invent menu structure. (Open detail for later: behaviour when a plugin references an
  unknown/missing parent key — ignore, warn, or fail-load.)
- The plugin interface evidently must expose: menu contributions (keyed), tools (id, icon, panel
  content, default-flag), and views (templates for the view-content-area).
- This reshapes the current hard-coded shell (10 VMs in ctor, hard-coded rail buttons/DataTemplates
  per Rowan's catalog §5) into a plugin-hosted model.

### Addendum 2 — full docking model (owner, 2026-12-31 17:31 UTC, after docking note)

**ALL tools and control drawers — including the entity content/list drawers — are dockable
items**; users may arrange them wherever they wish. **Default layout** preserves the
left-to-right navigation flow:

1. main menu (nav)
2. page-content-area entity-list tool
3. view-content-area (centre)
4. right action drawer (if the page needs one)

Implications (coordinator notes):
- Docking-framework choice moves from "right-drawer detail" to a **core blueprint decision** —
  the whole page region is a docking surface with a document/host centre for the view-content-area.
  VS-style docking (e.g. AvaloniaDock) fits the stated model better than free-docking.
- Per-user layout persistence (Q3 decision) now covers pane positions/sizes/groups, not just
  drawer widths — same JSON store decision applies (or the framework's layout persistence,
  verified at implementation).
- Plugin interface must declare each tool/drawer as a **dockable pane provider** (id, icon, title,
  default dock region/order) — feeds the plugin-architecture deep-dive.
- **RESOLVED (owner, 2026-12-31 17:55 UTC)**: the **main menu is NOT dockable** — it remains
  static shell chrome (leftmost, pinned, per Section 1). Only **page-level tools/drawers** are
  dockable panes. The default left-to-right order still reads: main menu (static) → entity-list
  tool → view-content-area → right action drawer.

### Addendum 3 — rotor styling extends to all list drawers (owner, 2026-12-31 17:55 UTC)

**Any list-type drawer/tab is styled the same way as the main menu**: rotor-like rounded edges
(side-on rotor aspect), top/bottom shadow tucking behind the pinned bars, and scrolling that reads
as a **rotor stepping motion**. The rotor look is therefore the app-wide visual language for all
vertical list/scroll surfaces — main menu AND every entity-list/tool drawer — not a one-off for
the nav rail.

Implementation note (coordinator): the rotor-step scroll effect and rounded edge treatment belong
in ONE shared style/control (a "rotor list" building block) so every list drawer inherits it —
ties into Rowan's shared-building-block candidate list (item 5, list+detail selector).

## Section 3 — view-content-area templates (owner, 2026-12-31 18:40 UTC)

For the initial app the view-content-area has **four view templates**; the basics must be an
**interface** so new view templates can be added later (plugins implement the interface).

1. **3D Model Viewer** — Live Model page AND the custom-configuration workbench page: user drops
   required components onto the canvas and "wires" them together in required positions/orders.
   **Double-clicking a component opens the righthand drawer** with that component's properties
   drawer to configure its parameters. (Workbench = the D3 vision; Jordan's ADR in progress.)
2. **Content Viewer** — entity display pages: optional **title image at top** (events-style) OR
   **profile image on the left** (profiles-style); remaining space = content; final two sections:
   - **Related Content** — links to relevant pages, including across menu sub-items/views.
   - **Citations** — clickable hyperlinks to cited webpages confirming the details in the content
     text/images. (Aligns with the citations-for-all-content policy + ContentApi citations table.)
3. **Timeline View** — same central content as the existing timeline page (3 bands as now).
   **All timeline filters move to the righthand drawer.** If a band is disabled, the remaining
   bands vertically fill the view area.
4. **Geo Viewer** — global view of locations AND events (events placed where they occurred).
   Smoothly zoomable to a good distance so events separate into single pins at least; **better
   global→map transition than the current big jump** (owner dislike). Owner notes: unsure whether
   a world/map library is in use; suspects good Google-Earth-like libraries exist that can zoom to
   effectively street-view level.
   - Current state (Rowan catalog): map is HAND-ROLLED — custom Canvas `WorldMapLayer`/`GlobeLayer`
     with local coastline data; Sam's merged A7 fix improved the globe hand-off depth (owner to
     re-verify visually). No map library in use today.

### Implications (coordinator notes)
- View-template interface = another plugin-provided contract (alongside tools, menu contributions):
  id, display name/icon, view-host content, parameters (e.g. entity type for Content Viewer).
- Related Content + Citations need the cross-entity link model from the ContentApi amendments
  (cross-entity links, citations table) — the Content Viewer is the app-side face of it.
- Geo Viewer library question is a research item: offline-capable tile rendering vs network tile
  services (kiosk constraints); candidate investigation needed before the blueprint finalises it.
- Timeline filter placement has an apparent contradiction with the earlier answer (see Q below).

### Addendum — 3D Viewer template refinement (owner, 2026-12-31 19:55 UTC)

For BOTH uses (Live Model + Configuration workbench) **almost all of the 3D viewer is shared**;
the main difference is the **action drawer**:

- **Live Model:** displays the **current configuration**; action drawer/tab carries the
  **simulation properties** — traces, exploded, x-ray settings (i.e. today's LiveModel toggles +
  trace controls + message/SEND/cypher/clear/reset move into the right drawer per Section 2).
- **Configuration page: TWO views:**
  1. **3D Viewer view** — displays the components; user **drags and drops components to re-order
     them** and **links components for signal routing** between them; **double-click opens the
     component settings** in the right drawer (per T2: single component type selectable; same-type
     multi-select with VS-style bulk property editing).
  2. **Canned-settings view** — for creating **canned (preset) settings for rotors** (and by
     extension other component types).
- **Adding components:** a component is added to the 3D viewer as a **top-level component type**;
  the settings pane's **FIRST property is a dropdown selecting a pre-canned configuration** for
  that component type — e.g. Keyboard = 10-Numeric / 26-Char / 64-Char; Rotor = existing historical
  variants, custom configurations; etc. Owner believes this gives the best configuration UX.
- **Apply / Export / Import:** the configuration page allows **applying the configuration** (when
  hardware is available — consistent with D2: only Apply is gated) or **exporting it to a file**
  to share with others; plus an **import wizard** to import a previously exported configuration
  set.

### Addendum 2 — component pre-canned settings + export format (owner, 2026-12-31 20:00 UTC)

- Pre-canned settings are driven by **"known hardware"**: a **DOUBLE DROPDOWN** — first selects
  the component **sub-type**, second lists **all pre-canned settings for that sub-type**.
- **Export format**: as **generic as possible** — each definition specifies only its **minimum
  required plugin + version** to support the configuration, on a **per-component-setting basis**;
  the **export format itself carries a version** (future extensibility).
- Owner offered to list the **top-level component types** he knows of (the items he is actually
  creating hardware for) — coordinator answered YES; list to be captured when provided.

Implications (coordinator notes):
- Confirms T2: ONE shared 3D base template, two view wrappers (Live Model / Configuration) with
  different action drawers.
- Sub-type model: component type → sub-types → pre-canned settings (e.g. Keyboard → 10-Numeric /
  26-Char / 64-Char). "Known hardware" framing suggests sub-types/canned settings map to real
  hardware variants the owner builds — the taxonomy should stay open-ended (data-driven, not
  hard-coded), fed by the plugin/content model.
- Export/import: versioned envelope + per-component min plugin-version pins → forward/backward
  compatible configuration files; import wizard validates required plugin presence/versions.
- **Canned-configuration library** becomes a first-class data concept: component-type presets
  (rotor wirings, keyboard layouts, …) authored in the canned-settings view, consumed by the
  settings dropdown. Likely lives with the content/model catalog (rotor_configurations.db slice /
  ContentApi entities) — design detail for the blueprint.
- Export/import file format (versioned, shareable) is a new deliverable; ties into D2 ungating and
  the future plugin content model.

### T1–T4 — ANSWERED by owner (2026-12-31 19:01 UTC)
- **T1 RESOLVED**: the earlier "left drawer" answer was wrong. Timeline: **left drawer = the
  location/event entity list(s)**; **action controls (filters, zoom) = right drawer**. This is only
  the initial DEFAULT — users can dock panes elsewhere (consistent with the docking model).
- **T2 RESOLVED**: **two templates over a shared 3D model base** (live simulation + workbench).
  Properties drawer rules: **only one component TYPE selectable at a time** (no 26-char rotor +
  10-numeric rotor, no rotor + non-rotor); **multiple instances of the SAME type CAN be selected**
  → drawer shows the values common to all selections and **blank for differing values**; changing a
  value applies it to ALL selected components (VS configuration-properties multi-edit pattern).
- **T3 RESOLVED**: Geo Viewer should work **OFFLINE** — ideally via **downloaded map content**;
  storage is cheap (owner's device can take a 4TB NVMe for map data if needed). Street-level zoom
  is therefore in scope IF an offline-capable renderer/tile approach is viable.
  → **Research item for blueprint finalisation**: offline-capable tile rendering candidates
  (e.g. MapLibre-GL-Native-class renderers with local sources, MBTiles-style local tile packages,
  or extending the current hand-rolled renderer with downloaded vector tiles); licensing + kiosk
  storage budget + CM5 (linux-arm64) render performance to verify. No decision yet.
- **T4 RESOLVED**: YES — "Related Content" (internal linked entities) and "Citations" (external
  weblinks) are ALWAYS the last two sections of the Content Viewer flow. Citations naturally need
  internet when clicked, but exist for correctness/attribution of the content provided.

## Section 4 — Plugin architecture (owner, 2026-12-31 19:45 UTC)

- **Isolation:** each plugin loads in its **own AssemblyLoadContext** — no dependency version
  conflicts between plugins or with the app.
- **Discovery:** assembly binaries in the **main application directory's `plugins` folder**.
- **Materialisation:** the plugin implementation is created via its **default empty constructor
  ONLY**.
- **Registration:** the implementation exposes methods called by the host to register each kind of
  contribution:
  1. **View templates** → added to the DI container.
  2. **Tools / property-drawer templates** → added to DI.
  3. **Main menu items** → added to DI so the menu is **built dynamically at startup** (per
     Section 2: top-level item, or sub-item keyed to a parent menu-item KEY owned by the core).
  4. **Content migrations** → sent to the Content API to update/add content to the API database —
     **if feasible** — so content can live inside the relevant plugin and avoid swapping the fully
     populated database file. (Owner flagged feasibility as an open question — team to answer in
     the blueprint.)
  5. **License details** → for the Settings licensing section.
  6. **Plugin name + version** → displayed on the Settings page as a new list pane.
- **Library candidate:** `natemcmaster/DotNetCorePlugins`
  (https://github.com/natemcmaster/DotNetCorePlugins) — evaluate as the basis for loading/
  unloading; alternatives welcome if they fit better. **Evaluation task dispatched (research).**

## Section 5 — Settings & About viewer templates (owner addendum, 2026-12-31 19:45 UTC)

Two more view templates the owner had forgotten:

- **Settings Viewer** — modifiable app settings (e.g. font size). **API Service Locations are
  defined ONLY in `app-settings.json`** and are NOT user-modifiable.
- **About Viewer** — main pane: app blurb + app version info; another pane: **plugin list with
  version details**; a **licensing pane**: table of all dependencies and their licenses.
- Navigation: the Settings menu item shows the **Settings** view initially; the **left drawer lists
  "Settings" and "About" as list items to swap the view** (consistent with the entity-list tool
  pattern; default placement, user can re-dock).

### Interaction note (coordinator)
- Q3's persistence decision now splits cleanly: `app-settings.json` = deployment-owned config
  (API service locations, not user-modifiable); the per-user store (`%LOCALAPPDATA%\Enigmatic\`)
  = user preferences (font size, layout/docking persistence). To be confirmed in the blueprint.
- Plugin content migrations interact with the ContentApi amendments (DB in API app directory,
  CI/CD-populated). Feasibility answer owed by the team.

### Plugin content combination (owner addendum, 2026-12-31 ~19:50 UTC)

A plugin could contain **any combination** of:

1. **Viewer template/implementation** (view-content-area templates)
2. **Listing/tool dockable drawer implementation(s)**
3. **Content entity** (single or multiple)
4. **Menu item definition(s)** — **REVISED RULE**: plugins may ONLY specify **sub-items**, and only
   where the **top-level menu item already exists**. (Supersedes Section 4's "a plugin can declare
   a top-level menu item" — the core owns the top-level taxonomy entirely; plugins attach under it
   by parent KEY.)
5. **Dashboard pane definition** (e.g. an addition to the gauges pane) — the Dashboard's view must
   therefore expose pane extension points that plugins can contribute to.

## Section 6 — Component taxonomy (AUTHORITATIVE owner input, 2026-12-31 20:10 UTC)

The owner's actual hardware component set. These are the items he is creating hardware for; the
blueprint's component-type/sub-type/pre-canned-dropdown taxonomy must be data-driven around them.

### Top-level components
| Component | Nature |
| --- | --- |
| Keyboard | hardware |
| Lampboard | hardware |
| Stator | hardware |
| Rotor | hardware |
| Reflector | hardware |
| Plugboard | hardware |
| StepperController | **software-defined** |
| RoutingController | **software-defined** |

Software-defined components will eventually allow a custom **VHDL-style scripting language** for
their functionality, with properties for number of inputs/outputs only (for now).

### Sub-types (hardware components only)
- **10-Numeric**
- **26-Character** (essentially the historical rotor type)
- **64-Character** (owner's custom base64 character set — matches A-005/MachineAlphabet.Base64_64)
- **Blank** (rotor ONLY — allows 5 physical hardware rotors in a mini-stack to replicate machines
  with less than a multiple of 5 rotors)

### Component settings
- **Rotor:** character map (input position → output position); ring setting (offset of the first
  face character to position 0); step setting (trigger positions, direction and count for stepping
  the NEXT rotor in the chain — matches A-007's per-position stepping / owner EEPROM design).
- **Reflector:** character map (maps half the positions to the other half non-sequentially to
  enable reflection).
- **Plugboard:** number of passes (1 or 2; may be more in future versions — consistent with A-006's
  one-way plugboard + two-inverse-pass historical mimicry).
- **StepperController:** number of inputs; number of outputs; calculation script (pre-canned and
  static initially, to replicate the SIGABA stepping mechanism).
- **RoutingController:** number of inputs; number of outputs; routing script (merging of inputs and
  distribution to outputs; may map at the BIT level instead of integer position).

### Hardware wiring facts (inform the workbench link model)
- ALL real hardware components have a **6-bit pin set for the position number** (0–63 → 64
  independent positions = the system maximum).
- Rotors additionally expose a **6-bit stepping OUTPUT** and **6-bit stepping INPUT**.
- Two stepping topologies to support in the workbench:
  1. **Odometer-style** (historical): rotor step outputs wired to the next rotor's step input.
  2. **Controller-driven** (SIGABA): rotor data outputs feed a StepperController's inputs; the
     controller's outputs connect to the rotors to be stepped.

### Coordinator alignment notes
- Taxonomy is consistent with existing design decisions: A-005 (64-char base64 domain), A-006
  (plugboard passes), A-007 (per-position stepping / EEPROM bits), D3 (step-router = the future
  programmable StepperController; the "deferred programmable step-router" from the feedback log).
- The double-dropdown pre-canned model now reads: component type → sub-type → canned settings for
  that sub-type ("known hardware" framing).
- Export format (owner, ~20:00): versioned envelope; per-component definitions pin only their
  min required plugin + version.

### Review request (owner, 2026-12-31 19:45 UTC)
ALL team members review the entire blueprint from their own perspective; each raises clarification
questions and suggests implementation details for the owner to confirm/deny BEFORE this discussion
is finalised as ready for implementation.

**Time-box (owner, 2026-12-31 19:55 UTC):** the owner is awake until just after midnight
(New Years Eve). The squad must review and ask questions / propose details BEFORE then — top
priority until he goes to bed. After that, remaining tasks continue overnight until the morning
stand-up, expected ~07:30 UTC (later than usual due to NYE).

## Alex review — RESOLVED by owner (2026-12-31 ~20:15 UTC)

Full report: `REVIEWS_ALEX_2026-12-31.md`. Owner answers:

1. **5 Jan cut CONFIRMED (aligns with B9):** as much as possible, but the MAIN thing is
   consolidating the layout templates, views and docking drawers (these may even be NON-dockable
   to begin with). The rest is tackled in extra sessions after the deadline when the owner is back
   in the office.
2. **ContentApi write surface ACCEPTED** (ingest endpoint) — owner: cleanest way to keep relevant
   content alongside the vertical slices while keeping compilation/filtering via the API. Owner
   asked whether simply pointing a configuration at the DB file and having the app apply EF
   migrations directly would be useful — **coordinator/team answer: NOT recommended** — direct app
   EF writes break the ADR's REST-only contract, create two schema writers, and fail when
   ContentApi is remote; the ingest endpoint keeps one writer per concern (see B4 design).
3. **No live plugin reload** — discovery at app startup ONLY (DI registration makes runtime
   discovery impractical anyway). Matches B2.
4. **Folder naming / paths:** "Enigmatic" is the app name, the solution is EnigmaNG — whichever is
   easier. Deeper ruling: **do NOT hardcode file paths** — files should be referenced relative to
   the directory of the relevant application executable. Applied rule: deployment-owned files
   (content.db, app-settings.json) resolve relative to their owning executable's directory;
   per-user settings live in the per-user config directory with the folder name derived, not
   hardcoded (canonical brand folder: `Enigmatic`).
5. **Baseline proposals B1–B8: AGREED** ("I believe I agree with all the mentioned baseline
   proposals"), especially the initial prototype readiness by 5 Jan.

## Rowan review — questions ANSWERED by owner (2026-12-31 22:51 UTC)

Full report: `REVIEWS_ROWAN_2026-12-31.md`. Owner answers:

- **Q1 RESOLVED**: **ambient/flavour-only** is good enough; a future update may add a user setting
  to switch to literal stepping style. **Owner's new idea**: the selection area sits in the MIDDLE
  and the list **rotates so the selected item is centre-positioned** — like a one-arm-bandit /
  casino reel. (Coordinator: flagged to Rowan for a feasibility/UX evaluation — interaction,
  accessibility and CM5 perf implications before committing.)
- **Q2 RESOLVED**: **vertical tab strip** — keep the similar feel for everything in the app.
- **Q3 RESOLVED**: AvaloniaDock **locked in conditionally** — "happy if the squad believes it is
  the best option"; the spike + linux-arm64 validation (Rowan R4) remains the gate.
- **Q4 RESOLVED**: **no menu overflow** — the menu expands to the width required to fit all
  visible menu items (content-driven width, not a fixed 240px rail width).
- **Q5 RESOLVED**: **no title-bar interactions**; a **subtitle IS allowed**, defined by the page
  definition details.
- **Q6 RESOLVED**: **fixed dashboard pane slots** (core owns positions; plugins fill content).
- **Q7 RESOLVED**: band-fill **animated** — deselected lane shrinks as the remainder grow to fill;
  zoom control **stays as canvas overlay**.
- **Q8 RESOLVED**: if no viable offline map library exists → **keep the hand-rolled renderer and
  incrementally improve it with general textures**.
- **Q9 RESOLVED**: font size is currently the only setting; more to come later. Owner invites
  suggestions (dark/light theming toggle floated by owner). Coordinator suggestions pending owner
  pick: layout/docking reset, reduce-motion (accessibility), sound on/off (ties to Taylor's filed
  sound idea), kiosk/demo-mode toggle, text-scale presets.
- **Q10 RESOLVED**: standardised **EmptyState block approved** (add it if useful — it is).
- Owner also **agreed with the review's notable items**: Material.Icons adoption (retire Unicode
  glyphs), retire double-titling, reuse CycloneDX table for licensing, and the dark-theme style
  debt convergence before real Material controls land.

## Owner follow-ups (2026-12-31 22:51 UTC)

1. **Jordan's D3 workbench ADR**: the owner wants Jordan to review the layout blueprint discussion
   (it covered significant redesign in the workbench's area — page-content-area, 3D Viewer
   addenda, component taxonomy) and revise his ADR if it makes a difference; then possibly roll it
   into this discussion's work. Relayed to Jordan.
2. **Educational gating CLARIFIED**: disable anything whose content is unavailable **because it
   comes from the API — in theory ALL content comes from the API**. So Timeline/Map/Configurations
   should be content-API-driven too (the ADR's EF model already has TimelineEvent, MachineLocation
   and MachineConfiguration entities); the degraded-state rule then applies to any API-dependent
   slice. Extending the app wiring to those slices is within D4's "API for everything" approval —
   Jordan to assess and report scope before implementing.
3. **Image attribution CLARIFIED**: the owner expects **metadata about ALL images stored in the
   ContentApi** — attribution/licence data belongs there, stored/linked to the image. Current EF
   model carries ImagePath/ImageCaption only; Jordan to assess adding image attribution/license
   metadata (+ seed-loader harvest from the corpus) so API-sourced profiles keep their attribution.

## Rowan follow-up — filed (2027-01-01 00:05 UTC)

`REVIEWS_ROWAN_FOLLOWUP_2027-01-01.md`: bandit-reel evaluation (recommendation: **click-to-centre,
ON for navigation-class lists, OFF in Dense mode; momentum variant rejected; literal reel rendering
deferred**) + prioritised Settings proposals (ship 1–4 now: text-scale presets, reduce motion,
reset layout, demo/kiosk toggle; 5–6 designed-now/implemented-later: theme toggle pending
theme-convergence, sound once landed). Awaiting owner confirm/deny.

## Taylor review — filed (2027-01-01 00:00 UTC)

`REVIEWS_TAYLOR_2026-12-31.md`: 3 blocking workbench questions (machine-vs-graph scene; stepping
topology auto-detect vs declare; Blank rotor semantics + 64-position pin question) + shared-3D-base
proposal (B-T1) as the load-bearing decision. Awaiting owner answers.

## Sam review — filed (2027-01-01 00:20 UTC)

`REVIEWS_SAM_2027-01-01.md`: 2 blocking questions (S-Q1 event GPS back-fill commitment + author
format; S-Q2 offline map content scope — vector/raster/curated) + 2 nice (zoom depth/street detail;
OSM attribution policy). Proposals: extend hand-rolled renderer for v1 behind an `IMapRenderer`
seam (no library for v1); staged offline tiles (Natural Earth 10m vector first; MBTiles/vector
tiles post-January only if street detail demanded); A8 golden suite = regression gate + new LOD
golden cases; CM5 gets the 2D machine panel as PRIMARY view; fix `ParseGps` sign handling before
event pins become first-class (A8-class bug on the content side). Awaiting owner answers.

## Owner stand-up feedback — chunks (from 2027-01-01 08:20 UTC; NO ACTION until owner finishes)

### Sam block (08:36 UTC)
- S-Q1: owner asked for elaboration — coordinator explained (event GPS back-fill vs ship-with-
  existing-coordinates; corpus articles mostly lack coordinate strings). Decision pending.
- S-Q2: **CM5-first rendering** — atlas-style fills acceptable (land/sea colours, white icy poles);
  better graphics only if CM5 handles them; **storage minimal to fit 16–32GB eMMC**.
- S-Q3: street-view zoom = **simple road-map style sufficient**; no 3D buildings in v1.
- S-Q4: attribution line fine (educational app); **NO paid-licence content**. (OSM explained.)
- Proposals S-B1–S-B5: **AGREED conditional on CM5-working** (constraint now explicit).
- Negative-longitude: coordinator clarified content values are NOT wrong (hemisphere-letter format
  parses correctly); the fix is parser-side (normalise-then-validate). If event-coordinate back-fill
  happens, owner's research-and-verify instruction applies to the new content.

### Rowan block (08:49 UTC)
- **Bandit-reel: AGREED as recommended** (click-to-centre ON for navigation-class RotorLists, OFF
  in Dense; momentum rejected; literal reel rendering deferred). Owner notes this restates his own
  earlier idea — closed.
- **Settings set — revised by owner:**
  - Text-scale presets, reduce motion, reset layout: **ACCEPTED**.
  - Theme toggle (design-now/implement-later): accepted as stated (blocked by theme convergence).
  - **Demo/kiosk toggle: NO** — irrelevant when complete for the v1 release.
  - **Sound on/off + volume: NO (leaning)** — the only audio will be a **Buzzer on the USM hardware
    component, NOT software-driven** (except debug buzz pulses). ⚠ Interaction flag: Taylor's filed
    idea #2 "sound design (default muted)" conflicts with this — drop/re-scope when ideas are
    triaged; also check Taylor's attract-mode idea against the demo/kiosk NO (settings toggle
    rejected; the drawer DEMO button question remains for idea triage).

### Plugin-research block (08:53 UTC)
- Owner's library caveats (STANDING RULE for any library): **NO restricted licence, NO paid
  library, MUST fulfil our needs, MUST NOT be unmaintained or archived.** Newer/less-mature
  libraries ARE allowed if they work for our needs.
- ⚠ Tension flagged to owner: **McMaster.NETCore.Plugins is in official MAINTENANCE MODE** (issue
  #117; no new features; last substantive work Dec 2024; net8.0-only target) — not archived, PRs
  accepted, Apache-2.0, forkable, but arguably fails the "not unmaintained" caveat. Options
  presented: accept maintenance-mode-as-good-enough (fork-ready), hand-rolled ALC host (~1.5k LOC,
  zero licence/maintenance exposure, full control), or Asv.Avalonia.Plugins (young but ACTIVE,
  Avalonia-native — allowed under the "newer is fine" rule; single-vendor risk). Decision pending.
- Docking unaffected: wieslawsoltes/Dock is ACTIVE (passes); archived AvaloniaDockApplication
  already excluded.

### Ideas block (09:46 UTC) — owner rulings + elaboration requests
- **Taylor:** NO demo/attract mode (functional/educational ONLY); NO sound (USM buzzer only);
  plugboard-click asked-about (clarified: 2D Steckerbrett works; the 3D scene's PlugPicked plumbing
  is unwired); POST self-test YES (can trigger USM buzzer beep-patterns for diagnostics);
  key-press animation asked-about (clarified: scene event exists, view unwired); double-step
  callout → separate discussion topic AFTER standup+ADR feedback; 2D machine panel + trace
  pause/step + takeaway card → elaborated in chat; findings ALL to be fixed, with CLEAR re-scoped:
  reset to the LOADED config's initial positions (not "AAA"); ⚠ wording rule: stop referring to
  settings as 3-letter strings — machine mimics ALL machine types (rotor count varies).
- **Alex:** crash-proofing + logging YES — **Serilog, daily-rotated file logger, default max 5
  files, configurable (possibly a Settings entry)**; kiosk flag — owner believes hardware build is
  FORCED-kiosk (no flag needed), open to arguments; ContentApi managed-child item misunderstood
  (clarified: app-side launcher parity + degraded wiring, nothing to do with hardware data);
  settings persistence YES (per-user folder, same as dock config); **Velopack DEFERRED to Kevin
  Bost (@Keboo)** (may reuse example-app appId); **CI workflow DEFERRED** (owner + Keboo, later);
  content-health chip questioned (clarified: empty-store detection vs his validity-scoring idea —
  both on table); F-03/F-05 → elaborated from SECURITY_REVIEW_HARDWARE_API.md; diagnostics bundle +
  non-blocking launcher → elaborated; --help gap / Content-Type enforcement / Settings stubs →
  elaborated.
- **Avery:** Stryker = **P1** (validates baseline coverage accuracy); mutation-probes → elaborated;
  InterUnit — owner notes it's HIS definition (Avery item = placement only, confirmed);
  ContentApi.Tests understanding confirmed with temp-SQLite nuance; snapshot UX flake concern →
  mitigation advice given, owner's call; tests-coverage.yml = PR coverage report — **deferred with
  CI (owner+Keboo)**; MigrationTesting.md → elaborated; COV-2 sequencing agreed (squad discretion)
  with KEY rule: **full coverage BEFORE the big layout changes — EXCEPT tests that would become
  irrelevant under the discussion changes (add those after implementation)**.
- **Rowan:** proposals need full elaboration (provided in chat).
- **Sam:** owner believes answered — only S-Q1 decision (back-fill vs ship-with-existing) remains.

### Jordan ADR revisions — COMPLETE (18:45 UTC; merged to feature/ai-app-gen for owner review)
- **ADR_CONFIG_WORKBENCH.md → Draft v0.3** (owner review pending): all 14:18/15:18 rulings folded
  in — reflector per mini-stack, Stator software-defined, K/L/P sub-types + charset degradation,
  Blank = pass-through rotor, Custom.../Save dropdown, §4.1 mini-stack adding (1–6) + load-detected-
  hardware button, Option A canned library + derived user-config type + popup + startup injection,
  SIGABA 4-live-wire/fan-in→RoutingController rules, language-model-first, Wave 4 split, §9 resolved,
  §10/§11 corrected, §12 Typex placeholder. markdownlint clean.
- **ADR_CONTENT_API.md → v2**: Abstractions libraries (A-019), TPH+EAV generic storage + forward-only
  migration path (A-020), image BLOB + triple hashes (A-018), `GET /images/{id}/data`, DTOs in
  Abstractions. DEC-111 stays as filed (suggested `Amends: DEC-111` note; Design_Log untouched).

### Avery Stryker follow-up — COMPLETE (17:50 UTC): REAL mutation score achieved
- **Rebased** onto 4524ea41 (clean FF, zero conflicts; 70/70 Models.Tests green post-rebase).
  Changed files uncommitted in wt-avery-coverage: stryker-config.json (MTP runner + scoping),
  Models.Tests.csproj (OutputType=Exe + IsTestProject for MTP), MUTATION_TESTING.md (full record),
  stryker-config-scoped.json (new).
- **Route (upstream-verified, professional):** VsTest+xunit.v3 permanently broken (Stryker #3117,
  #3920 — xunit.v3 runs tests out-of-process); Stryker 5.x **MTP runner** resolves it (#3094);
  setup matches Stryker's official UnitTests.XUnit integration project; VSTest/coverlet flow
  preserved. No decompilation (rule honoured; stored as POLICY memory).
- **REAL SCORE: 53.98% / 56.14% / 55.74%** across three consecutive 31s runs (399–415 killed,
  1 timeout = genuine infinite loop, no errors).
- **Survivor triage (326):** ~210 catalog/description STRING mutants (real test gap — top
  priority), ~15 guard-condition (missing ArgumentOutOfRangeException boundary tests), ~60
  exception-message strings (near-equivalent). No excludes added (no-skip rule honoured).
- **Merge status:** pending owner word (build-affecting csproj change; owner mid app-review).
- Slot freed → coverage-script retirement dispatched to Avery (owner-approved queue item).

### SIGABA addendum research — COMPLETE (16:35 UTC; report appended, prior sections intact)
- **New decisive sources:** CSP 1100(C) Navy Operating Instructions (16 May 1944, declassified —
  read in full; the machine *as actually used*), Pekelney ECMApp.java (1996, preserves historical
  wiring tables), GeorgeLasry/sigabajf (Bouchaudy 2024), hckme4/SigabaMK2 (independent
  convergence). NSA Mucklow + Cryptologia theses unreachable (403/rate-limited) → UNVERIFIED.
- **Item 1 multi-trace — owner's memory CORRECT but reframed:** simultaneous multi-pin activity
  exists only in the **CONTROL bank** (4 fixed injection lines F,G,H,I on CSP-889; 6 on CSP-2900)
  and **INDEX bank** (up to 4 of 10). The **cipher/alphabet maze is strictly one circuit at a
  time** (CSP 1100(C) §203(c)) — never scrambles multiple message characters. Stepping: 1–4 of 5
  per keystroke, ≥1 guaranteed ("120 possible ways" = 5!).
- **Muxing feasibility — owner's belief VERIFIED, mathematically exact:** rotor mazes are
  stateless position-dependent permutations; parallel traces don't interact → time-division
  evaluation ≡ parallel hardware. 6-bit encoding suffices; NO encoder-hardware changes; visual
  accuracy unaffected. Historical grouping tables preserved and digit-for-digit identical between
  Pekelney and Lasry (CONTROL_INDEX_889; index→magnet pairs {0,9},{1,2},{3,4},{5,6},{7,8}).
  Caveats: C1 control cam cascade modelled separately from cipher magnets; C2 CSP-2900 = 6
  injections + alternating direction; C3 positions latched per keystroke (clutch lockout).
- **Item 2 reconciliation — owner's "patent vs actual version" hypothesis NOT SUPPORTED:** no
  source (1944 patent, 1944 operating instructions, Pekelney, Lasry, SigabaMK2, Crypto Museum,
  Wikipedia, GitHub survey) describes the 4-line F1–F4 + K3-parity scheme; all converge on
  **5 magnets / 10 index outputs paired / 26→9 control grouping / 1–4 energized**. The only real
  variant (CSP-2900) changes injection count/direction, not the magnet scheme. Patent filed
  during service by the Navy inventors matches the fielded manual on every mechanism detail.
  `sigaba-design.md`'s stepping scheme appears in NO source — reconstruction artefact (its
  companion file admits tables were "generated by a flawed gemini instance").
- **Recommendation (owner decision — no repo file modified):** drive replica CPLD/stepping from
  patent + CSP 1100(C) scheme; treat sigaba-design.md stepping section as non-historical.
- **Confidence:** HIGH (two 1944 primaries + three convergent implementations); MEDIUM-HIGH on the
  negative claim (bounded by unread NSA/Cryptologia sources).

### Owner clarifications — SIGABA model (15:18 UTC; v0.3 + SIGABA profile inputs)
1. **First-bank input:** owner's prior understanding wrong — **replicate the historical 4-live-wire
   implementation initially** (possibly via another software-defined block for the static input
   value). **Flexibility:** users may map ANY input into the system — message keystrokes could wire
   to feed both parts if required. Owner's wiring question answered in chat: fan-out (1 output →
   many inputs) is native; fan-in (many outputs → 1 input) is a drive conflict resolved ONLY via a
   RoutingController merge — recommend encoding as a workbench validation rule.
2. **Index bank:** owner confirms understanding — numeric bank set at initial state, never stepped
   (historical). **Flexibility:** allow users to wire stepping into it via the relevant components
   if they wish; default SIGABA preset leaves index wheels static/manual.

### Owner feedback block (14:53 UTC) — SIGABA / Stryker / ADR §9.5
- **SIGABA:** owner clarifies his model — control wheels = FIRST 5 rotors feeding the middle
  numeric bank via RoutingController; numeric bank defines cipher-wheel stepping via
  StepperController; his only inaccuracy was "3 wheels stepped" → corrected to **any 1–4 of 5 per
  keystroke** (matches report). Asks for ASCII-art connection explanation + wheel roles.
  Printed-output agreement: his machine uses lampboard as by-product + app cipher textbox instead
  of paper tape. **NEW RESEARCH REQUESTS:** (1) multi-pin/multi-trace replication — historical
  wheels had multiple pins active simultaneously; his system = 6-bit/6 static pins + rotary
  encoders; can muxing + software-defined per-rotor routing layers replicate this? (2) reconcile
  `sigaba-design.md` (F1–F4 + K3 parity) vs patent (5 magnets, 26→9) — "patent for one thing,
  actual used version the other" is possible; leave no open-source stone unturned.
- **Stryker — owner rulings (HARD RULES):** (1) mutation-testing outcome is **Avery's
  responsibility** — no escalation of technical way-forwards to the owner; make Stryker work.
  (2) **DECOMPILING TOOLS IS FORBIDDEN** — Stryker is open-source on GitHub; use normal
  professional routes (public source, docs, issues) — "never do that again without my
  permission". Follow-up dispatched to Avery with these rulings.
- **ADR §9.5 RESOLVED:** **Option A** (canned-settings library in ContentApi). User-custom
  configs also stored in ContentApi as a **derived configuration type** (origin-determinable;
  user-created ones excluded from timeline etc.). Default save location = ContentApi **with a
  confirmation popup** (shared-location security risk). NEW IDEA: **user-configurable profile
  export directory** as default export target; **startup injection** — after ContentApi
  connection instantiates, load exported files as temp IN-MEMORY configs; injection should also
  allow setting configurations **without ContentApi available** (feasibility: yes — existing
  degraded-mode wiring supports it; recorded for v0.3).
- **Owner asked:** any more outstanding clarifications/questions → answered in chat (first-bank
  input: message vs 4 live wires; index-bank static vs active confirmation).

### Owner ADR v0.2 review — COMPLETE (14:18 UTC; feeds Jordan's v0.3; NO new work until owner releases)
- **§2 Machine Pipeline:** reflector limit relaxed — **1 reflector per 5-rotor mini-stack**
  (optional per stack). Enables 2× complete 5-rotor processes merged by a RoutingController.
- **§3.1 Stator re-classified:** Stator is **SOFTWARE-DEFINED** (not hardware): sits optionally on
  the **right side of each mini-stack** (reflector = left side); configurable character map like a
  rotor but **static/non-rotating** (historical config = pass-through). System supports **up to 6
  mini-stacks**, not all necessarily present — **Hardware REST API supplies detected availability**.
  **Keyboard, Lampboard and Plugboard also carry the rotor sub-types** — system degrades if they
  don't support the max charset of installed rotors (variants can mix within a full config, e.g.
  SIGABA).
- **§3.2 Blank correction:** Blank is NOT a distinct variant — it is a **normal rotor configured
  as pure pass-through** within a mini-stack.
- **§4 Double-dropdown addition:** if a component's configuration no longer matches a pre-canned
  setting → second dropdown shows **"Custom..."** + **Save** button to store the configuration as a
  new pre-canned setting for that component + sub-type.
- **IZZY-ADDENDUM-1:** Configuration 3D viewer must allow **adding mini-stacks** (mechanical
  component providing extra rotor spacing); **min 1, max 6 mini-stacks** per configuration. Plus a
  **"load detected hardware layout" button** on the Configuration page (disabled when no hardware
  present) so the user pre-loads the workbench from discovered hardware, then configures specifics.
- **§8 Wave 4 split:** provide the blocks required for FULL SCRIPTING first, then abstraction
  layers (simple script → Scratch-like blocks) as wrappers around common code blocks.
- **§9 rulings:** (1) NO interim 2D editor — feature works first, structural features later;
  (2) bulk configuration on hardware-less instances = **YES**, ONLY Apply is hardware-gated
  (hardware-preload button also disabled without hardware); (3) **"step-router" came from a
  previous faulty assumption** (that Stepper/RoutingController are the same component type —
  technically wrong); **StepperController is the correct name**; (4) Stator question answered by
  §3.1 comment; (5) **needs elaboration from coordinator** (canned-settings library home — answered
  in chat); (6) language order REVERSED — **defined scripting-language model FIRST, then
  simplification wrappers (simple script, then Scratch-like blocks) on top; they coexist**, higher
  abstraction wraps lower.
- **§10 correction:** 3D workbench is NOT gated on docking/plugin systems — feature first, then
  splitting. Negative item as written is wrong.
- **§11 correction:** docking/plugin LIBRARY choice is irrelevant to workbench implementation
  (only the dockable-tools/drawers + plugin-content DESIGN matters); map library has nothing to do
  with the workbench — remove. Governing statement: **the ADR owns nothing about theming/style
  beyond the workbench implementation and its drawer/tool content** — that covers all itemised
  out-of-scope items.
- **Owner next:** will review the completed agent reports (SIGABA / Avery / Sam) and respond
  BEFORE any new agent work is triggered.

### Avery Stryker fix — COMPLETE (13:40 UTC, changes uncommitted in wt-avery-coverage, pending owner release)
- **Config fixed:** old config used camelCase `testProjects` (rejected by Stryker 5.2 kebab-case
  schema). New `stryker-config.json` + scoped RotorStage variant; two hidden constraints found by
  decompiling Stryker 5.2 — must run from `src\Software` (slnx auto-detect bans test-projects) and
  the `dotnet stryker` shim must be bypassed (tool DLL invoked directly). Documented in
  MUTATION_TESTING.md.
- **Discovery now works:** 70 tests, 897 mutants, 741 tested, 4m52s (scoped: 54s).
- **Score still 0% — root-caused, NOT a test gap:** mutants compile behind runtime
  `MutantControl.IsActive(id)` guards and Stryker's in-proc data collector never activates under
  vstest 18.12 + net11 testhost + xunit.v3 3.2.2 (proven 3 ways incl. manual armed-mutant run —
  all 70 tests still passed). All 741 "survivors" are harness false-survivors.
- **All 4 manual probes re-run: KILLED.** Owner no-skip rule honoured (zero excludes added).
- **Owner decision needed for a real score:** MTP route (`xunit.v3.mtp-v2` + `Exe`, conditional so
  `dotnet test`/coverlet still work; `test-runner: mtp` file-based activation) vs waiting for an
  upstream Stryker/xunit.v3 fix. Then expand to UI/Integration suites + per-survivor triage.

### SIGABA research — COMPLETE (13:35 UTC, report in session files/sigaba-research-2027-01-01.md)
- **Primary source: US Patent 6,175,625 (Safford & Seiler, ECM Mark II)** + Crypto Museum.
- **Verdict: owner's model is a reasonable abstraction with ONE significant divergence.**
  - FAITHFUL: 15 rotors / 3 banks of 5; 26-contact cipher + control wheels, 10-contact stationary
    index wheels; one-way path, no reflector; last-5-only encryption; wiring patterns unpublished
    (consistent with owner's classified note).
  - **DIVERGENT — addendum (c) conflation:** the "3 middle rotors, rotor 2 slow / 4 medium /
    3 fast" pattern is the historical **CONTROL-wheel cascade** (patent: meterwise operation of
    3rd/4th/2nd control wheels; 1st & 5th static per text). The **cipher bank** steps via **5
    independent stepping magnets — any 1–4 of the 5 code wheels step per keystroke** (never 0,
    never all 5). Owner attached control-wheel behaviour to the cipher bank.
  - Divergent: lampboard assumption (historical output = printed paper tape via 26-pole mode
    switch O/P/R/E/D).
  - Novel abstraction: RoutingController (real routing = passive fixed wiring 4 live wires →
    control wheels → 9 leads → 9-of-10 index paths → 5 paired output leads → stepping magnets;
    control chain powered independently of the message).
- **Recommendations (owner decision):** StepperController SIGABA profile = cipher bank as 5
  magnets / 1–4-of-5 selection (NOT middle-three-only); control cascade (3→4→2, wheels 1&5
  static) as a SEPARATE profile; RoutingController = static permutation profile fed by live
  wires, not the message.
- **⚠ Reconciliation flag:** repo `.copilot/discussions/sigaba-discussion/sigaba-design.md`
  describes a 4-line (F1–F4) + K3-parity scheme NOT matching the patent's 5-magnet/26→9 scheme —
  reconcile before it drives any CPLD logic.
- Gaps: NSA/CSS sites unreachable; Mucklow/Savard/Lee/Lasry cited via Crypto Museum as UNVERIFIED
  pointers; all mechanical findings rest on the directly-read 1944 patent (authoritative).

## 6. Overnight agent results (collected post-checkpoint-231; merges HELD for stand-up review)

### Avery — Stryker test-gap closure COMPLETE (~00:10 UTC, `wt-avery-tests`, uncommitted, merge held)
- **Tests 70 → 186, all green** (5 new files: guard boundaries ~50, catalog data integrity golden
  pins, variant data integrity, config loader, signal trace; 2 extended).
- **Mutation score: 51.28% baseline → 70.85% final** (524 killed / 216 survived); scoped
  `ConfigurationCatalog.cs` run = **100% killed**.
- **Key discovery:** ~186 of 216 remaining survivors are **Stryker/MTP static-initializer harness
  artifacts** (mutated static initializers never re-run under the reused test host) — proven by
  scoped runs + manual probe-then-revert. Other 30: 21 guard exception-message strings (left per
  triage), 9 provably equivalent/unreachable. **Zero unexplained gaps.** No excludes added.
- **Dead-data candidates (owner review):** variant/rotor/reflector/alphabet display `Name`
  strings consumed by no production code (wire into UI or remove); unreachable MachinePipeline
  endpoint-reflector guard + MachineSimulator "Unexpected stage kind" arms.
- **Status:** Models 186/186 · UI 253/253 · Integration 27/27 · build 0/0. MUTATION_TESTING.md
  updated with full results.
- **⚠ MERGE-ORDER CAVEAT:** Alex's wave adds `sigaba` config (21→22) + `SigabaEcmMark2Variant`
  (variants 9→10); Avery's golden-pin tests assert the OLD counts (21 configs / 9 variants).
  Merge Alex FIRST, then re-run + update Avery's golden pins before merging hers.

### Jordan — PoE+ contrast + CLEAR fixes COMPLETE (~23:45 UTC, `wt-jordan-ui`, uncommitted, merge held)
- **Fix 1 (PoE+ black status):** root cause = `DashboardView.axaml:127` reused
  `SocketPaletteConverter` (Configuration plugboard palette) — `CabledText = #001208` near-black
  intended as label-on-amber, invisible on dark dashboard. Fixed with new
  `PowerStateBrushConverter` resolving **theme resource keys** (active→Accent, idle→MutedText)
  via TryGetResource — no hex literals; legitimate ConfigurationView use untouched. Regression
  test added (foreground == theme Accent, not black).
- **Fix 2 (CLEAR reset):** root cause = `Clear()` called `ResetRotorPositions(0,0,0)` — three
  hardcoded zeros. Fixed: resets to `_initialRotorPositions` captured **count-agnostically** from
  the live pipeline in constructor + LoadConfiguration; display default derived from machine.
  New test: non-A windows → CLEAR restores loaded initials (not "AAA"); existing AAA default test
  still passes.
- **Validation:** build 0/0; **UI 255 · Models 70 · Integration 27** all green. 5 files changed
  (4 modified + 1 new converter). Scope control documented (SocketPaletteConverter, historically-
  accurate 3-rotor strings, LabMachine scene limits, hex-literal converters left alone).

### Typex research — COMPLETE (~23:30 UTC; report in `TASK_LOG/TYPEX_RESEARCH_2027-01-01.md`, 54.5 KB)
- **Structure (VERIFIED, 5+ sources):** reflective 5-rotor Enigma derivative — 26-key keyboard
  (Z=FIGS/V=LETTS/X=space protocol) → single-ended input plugboard → reversed entry disc →
  **2 static stator rotors** (never step; plugboard role on early marks — validates the owner's
  Stator concept) → 3 stepping rotors → reflector (fixed early; rewirable 13-pair plugboard from
  ~Nov 1941/Mark 22) → 26 printer solenoids + tape. Ring settings; reversible wiring inserts
  (14-insert A–N set); doubled contacts = redundancy only, NO multi-trace.
- **Stepping (VERIFIED, declassified OP-20-G + CyberChef code tested against a real machine):**
  fast rotor every keystroke; medium on fast-notch (double-step anomaly); slow on medium-notch;
  4–9 notches per rim (published sets exist); step-before-encipher ordering.
- **Wiring:** official wirings **CLASSIFIED** (GCHQ CyberChef 2019, Virtual Typex 2020, rd13/typex
  confirm). Genuine partial wirings PUBLIC: OP-20-G 1945 rotor tables (SP-02390/02391, wheel-5
  specs, CryptoCellar CC BY-NC-SA via Wayback), Comer-deduced standard reflector, Enigma-
  emulation profile (attested at BP), CyberChef Apache-2.0 randomised set.
- **Mapping:** structural fit excellent (1 mini-stack of 5, 1 reflector, all 26-char, 6-bit pins
  suffice). **Gaps G1–G5:** ring-setting register, multi-notch stepping sets, arbitrary
  (non-pair) plugboard permutation, two stators per stack, rotor orientation flag + step-
  before-crypt verification. Five canned profiles proposed (Mark II, Mark 22, Enigma-emulation,
  OP-20-G historical, Mark III).
- **⚠ `src/Data/configurations/typex.md` contains errors** (flagged, NOT modified per SENARY):
  "no reflector" (wrong), "2 notches per rotor" (wrong), "Mk III most widely used" (wrong —
  Mark II), overstated "never broken". Content-fix wave needed — owner stand-up decision.
- **Run gaps:** 3 CryptoCellar PDFs unreachable via Wayback (retry recommended); Cheetham
  HistoCrypt 2025 + Bill's Cryptography Page unreachable; AIR 20/1531 text-less scans.
- **Public-sources-only guardrail honoured** (owner legality directive); classified facts
  recorded as such.

### Alex — SIGABA content correction wave COMPLETE (~23:00 UTC, `wt-alex-sigaba`, uncommitted, merge held)
- **sigaba-design.md fully recreated** with provenance banner (verified vs US 6,175,625 +
  CSP 1100(C) + Pekelney/Lasry/SigabaMK2); invalid F1–F4/K3 scheme replaced in place with the
  verified scheme (4 live wires, 26→9 grouping, 9-of-10 index feed, 10→5 pairs, 5 magnets /
  1–4-of-5, cam cascade 3→4→2, multi-trace table, mux-exactness, CSP-2900 variant, §8 audit of
  removed scheme). Old version backed up to `.recycle-bin/`.
- **sigaba-stepping.md**: NOT-AUTHORITATIVE banner added (its 4-line CPLD basis matches no
  source; must not be compiled). Full CPLD rewrite deliberately NOT done — pending owner approval.
- **src/Data content:** `configurations/sigaba.md` recreated (verified banner + sources; Mucklow/
  Lasry-2023 marked UNVERIFIED); `topics/allied-rotor-machines-typex-sigaba.md` wrong
  "ten cipher wheels" claim fixed (+ mirrored in `topics.json`); timeline SIGABA entry sharpened;
  `history/references.json` sigaba entry added = verification marking via existing machinery.
- **Models:** new `SigabaEcmMark2Variant` (structural placeholders — wirings unpublished) +
  `sigaba` ConfigurationCatalog definition (Keyboard → Control C1–C5 → Index I1–I5 static →
  Cipher K1–K5 → printer endpoint; no reflector/plugboard). Pipeline-buildable; simulation
  intentionally blocked (`NotSupportedException`) pending stepping extensions — no silent fallback.
- **Tests:** variant count 21→22; new `SigabaDefinitionTests` (7). **Models 77/77 · Integration
  27/27**, build 0/0, markdownlint clean; Sam's seed loader untouched.
- **Model extension proposals (owner/Jordan):** StepperController/RoutingController stage kinds;
  Printer/TapeOutput stage kind; multi-chain parallel paths (control chain vs message path);
  verification metadata (VerifiedDate/VerifiedAgainst — ADR v2 TPH absorbs); mode-switch property.
- **Follow-ups pending owner:** CPLD rewrite approval; SIGABA UI promotion; DB re-seed after merge.
- **Merge note:** overlaps Sam's wave on `src/Data` markdown (timeline/topic files) — conflict-
  careful merge required at stand-up.

### Sam — location fix wave COMPLETE (~22:30 UTC, `wt-sam-geo`, uncommitted, merge held)
- **New:** `src/Data/locations.json` canonical registry (100 entries); `LocationRegistry.cs`
  (schema-free, TPH-rework-safe, no migrations); app-side `GeoRegistry.cs`; 16 integration +
  5 UI tests (B5 trait).
- **Modified (28):** `ParseGps` double-sign fix + registry-driven `UpsertLocationsAsync` + legacy
  duplicate pruning; `MapViewModel` — all 19 pins registry-sourced, −177.38 / Cape Matapan
  hardcodes removed; CONTENT_INTEGRATION.md §6; **22 `src/Data` markdown files** — E1–E8
  corrections + 10 double-sign rows normalised, originals recorded inline
  (`[corrected 2027-01-01: raw …]`); E5 (Różycki loss) marked unverified, not seeded.
- **Verification:** build 0/0; **Models 70/70 · UI 258/258 · Integration 44/44** (new tests).
- **Registry:** 89 Verified · 8 Approximate · 3 Unverified (flagged, never guessed); Bletchley
  converged to one row (legacy 3 duplicates pruned); still-unresolvable documented (Riverbank,
  Elmers School, Gayhurst, Boxmoor, Marylebone).
- **Holds respected:** no configurations/topics seeding; no schema changes — TPH-ready.

## 7. Owner feedback 2027-01-02 (08:25 + 09:36) — decisions + merge execution

### Naming
- Owner's name is **Izzy** — do not refer to him as "owner" in communications.

### Merge execution (approved 09:36, "do the merges now") — ALL COMPLETE
- `bb816d73` Sam location fix wave · `634db5d7` Alex SIGABA content wave ·
  `dc4079f0` Avery test-gap closure (golden pins updated: configs 21→22 @ index 11,
  variants 10→11, sigaba TheoryData pin) · `9dc1f006` Jordan UI fixes.
- No Sam/Alex file overlap (verified). Golden-pin maintenance done as part of Avery's merge.
- Post-merge: **Models 194 · UI 260 · Integration 44 = 498/498 green, build 0/0.**
- Build gotcha found: file copies preserve old timestamps → Avalonia XAML (BAML) precompiler
  skips changed views on incremental builds → touch files or force rebuild after copies.

### Izzy's answers/decisions (08:25 + 09:36)
1. **Test DB:** confirmed — integration tests already use REAL SQLite (temp per-class GUID dirs +
   WebApplicationFactory + `EnigmaNg:ContentDb` connection-string swap + IDisposable cleanup +
   real Migrate()). Matches ThrowawayDb's guarantees; adopt/standardise the library when Jordan
   touches fixtures for TPH.
2. **SIGABA↔CPLD:** app work has NO CPLD dependency — CPLD belongs to the physical replica's
   firmware (sysfs driver-mapped files; drivers + firmware own CPLD specifics, driven by detected
   EncoderModule versions). `sigaba-stepping.md` is a hardware-side doc; its non-historical
   stepping basis flagged, hardware-side fix OPTIONAL and separate from the app.
3. **Stryker artifact:** explained (static initializers run once per reused MTP host process →
   mutated versions never execute → false survivors). Izzy: research community fixes first; his
   leaning = lazy-initialisation refactor (static initialisers = bad smell) — production change,
   needs his sign-off.
4. **Dead data:** DEFERRED until after layout-discussion implementation (unused bits expected
   during transition). Name-strings will be displayed once Custom component definitions (workbench)
   let users name configurations; **Id should become GUID** (Izzy preference — text strings bad as
   Ids); Id-as-text noted for future work.
5. **TPH:** start AFTER Izzy reviews ADR v2 post-reboot (his sequence: reboot → ADR v2 review →
   approve → dispatch Jordan).
6. **D1 Apply-only gating:** SETTLED — no gap (Apply only when hardware exists). Removed from queue.
7. **Kiosk:** NO special build — OS configuration on CM5 (autostart etc.) handles it. **Teaching
   session queued** (kiosk + hardening options; hardening likely v1.1 milestone) — after layout
   implementation tasks launch.
8. **Model extensions:** #1 StepperController/RoutingController stage kinds — **APPROVED**.
   #2 Printer stage kind — **REJECTED** (config can specify "Printer"; his hardware routes via
   lampboard; the app IS the printer). #3 multi-chain — **DISCUSSION** (Izzy thought SIGABA has a
   software-defined static-input component for control rotors — discuss depth). #4 verification
   metadata — **TPH absorbs**. #5 mode-switch — **DISCUSSION** (Izzy wants to understand what it
   does).
9. **Typex gaps:** G1 ring-setting — **already supported** (RingSetting = offset from start
   position to first face character; confirmed in MachineStageDefinition). G2 multi-notch —
   **covered by Izzy's step-config design** (trigger array + direction + step-count). G3
   arbitrary plugboard permutation — **DISCUSSION**. G4 two stators/stack — **DISCUSSION**.
   G5 rotor orientation — Izzy: likely a char-map flag (default A→B, flag flips to B→A).
   Step-before-encipher ordering — **DISCUSSION** (affects firmware stepping).
   **typex.md content-fix wave APPROVED** (correct factual inaccuracies like SIGABA).
10. **Izzy's post-reboot sequence:** reboot → I launch Stryker-research agent (+ golden-pin
    maintenance if needed — done) while he reviews ADR v2 → he approves → dispatch Jordan (TPH) →
    he reviews ADR v0.3 → deeper discussions of "interesting" items (#3, #5, G3, G4, step-order) →
    CPLD changes discussion (for the online hardware squad) → then queue further tasks.

### Hardware-squad note task (queued)
- Izzy wants the verified historical details added as a note to the hardware docs so the ONLINE
  hardware squad doesn't build wrong hardware. Authoritative corrected sources now: recreated
  `sigaba-design.md` (verified scheme + §8 audit of removed scheme), `TASK_LOG/SIGABA_RESEARCH`,
  `TASK_LOG/TYPEX_RESEARCH`. Awaiting Izzy's go to dispatch (or include post-reboot).

### Owner feedback block (12:45 UTC) — QUEUED; hold all implementation until workbench ADR review done
- **Topics/Profiles seeding:** queue a task to seed the owner's local ContentApi DB so he can
  verify fixes (run ContentApi with `--seed src\Data` / SeedDirectory).
- **Selected-entity highlight in lists:** owner withdraws the request — template/layout changes
  would make it pointless. Record only.
- **ADR reviews:** (1) owner will review workbench ADR v0.2 acknowledging deltas, answering the
  input points so they fold into v0.3; (2) **QUEUE: ContentApi ADR v2** folding A-018/A-019/A-020
  (blob+triple-hash, Abstractions libraries, TPH+EAV); (3) DEC-111 design-log entry = already-made
  approved decision, NOT an ADR needing review.
- **Avery 1:** **retire `run-coverage.ps1`**; USAGE.md to document the raw dotnet commands;
  owner + Keboo review at CI implementation.
- **SIGABA wiring addendum (owner):** the LAST 5 rotors are the only ones used for encryption;
  signal runs **one direction, left→right** (differs from other historical variants); stepping
  rotates only the **3 middle rotors of that last set of 5** — rotor 2 slow, rotor 4 medium,
  rotor 3 fast. → forwarded to the SIGABA research agent.
- **Rowan B1–B7: APPROVE ALL.**
- **Sam locations:** (1) queue proper fix — must work properly BEFORE layout-template changes;
  (2) dedup fix agreed; (3) seed ALL entities (configurations/topics) agreed but **hold until the
  TPH scheme is implemented**; (4) coordinate-error fixes (E1–E8) approved; (5) further research to
  resolve the 9 unverifiable + ~8 approximates — **100% verified target; otherwise mark content
  with verification status → UI chip**; eventual Bletchley Park expert review before final v1.
  Recommendations (canonical registry etc.) **approved → queue tasks**.
- **HOLD directive:** no further implementation action until owner finishes the workbench ADR
  review (this morning's feedback closes after that).

### Sam location research — COMPLETE (12:50 UTC, report in session files/location-research-2027-01-01.md)
- ~84 located places; **74 verified** (OSM Nominatim live / uboat.net), ~8 approximate, **9
  unverifiable flagged not guessed** (incl. Oleksandrivka ~250 km geocoder conflict; Rejewski loss
  point inland Algeria).
- **ROOT CAUSES of the owner's map bugs found:**
  1. **Broken double-sign format** (`-77.03°W`) in 10 pairs / 8 files — `ParseGps` silently
     rejects them (frank-rowlett, genevieve-grotjan, tommy-flowers, william-tutte,
     hebern-rotor-1921, midway-jn25-1942, purple-cipher-1940 contribute NO pin). Parser-side fix
     per owner ruling; originals recorded.
  2. **Dedup defeated** — `ExtractPlaceName` keeps whole Where-text as slug → one row per DOCUMENT;
     Bletchley alone spawns 3 near-duplicate rows (all ~400 m from OSM truth). DEC-111
     "one row per real place" intent broken.
  3. **Configurations + topics never seeded** (loader scans profiles/ + timeline/ only) → Berlin,
     Bern, Tokyo, Madrid, Lisbon, Uster, Tempelhof get no pins.
  4. **8 content coordinate errors (E1–E8)** with corrections + originals recorded (Pyry ~240 km
     off; Brescia ~27 km; Midway lon ~100 km; U-559 inconsistency; Delft/The Hague conflation…).
  5. Hemisphere-letter convention (`51.9981°N, 0.7411°W`) itself is **standard and correct**;
     `ParseGps` handles it — the Australia plot is a sign/convention defect downstream, not the
     corpus format.
- **Recommendation (pending owner approval):** canonical location registry (slug → name + WGS84 +
  source URL) referenced by content ids — matches owner's S-Q1 reference-not-duplicate policy;
  fix double-sign parser gap; converge hardcoded MapViewModel fallback pins onto registry.

### Open-items response block (12:00 UTC) — owner follow-up to remaining-questions list
1. **Coverage wrapper script**: owner questions why `run-coverage.ps1` exists at all if dotnet
   tools + NuGet do the work. Coordinator answer: it's a thin orchestration wrapper (config →
   runsettings → `dotnet test` → `dotnet reportgenerator` → merge); no CI yet, so it was the
   trigger. Recommendation: retire it once CI lands; document the raw commands meanwhile. Pending
   owner confirm.
2. **"No shipped code" correction (owner)**: NOTHING is shipped — owner alone determines v1 /
   feature freeze until then; "rework of shipped code" is not a valid objection — "just do it".
   STANDING RULE recorded. ContentApi TPH/blob/Abstractions rework is normal pre-release work.
3. **SIGABA deep research — DISPATCHED** (owner encouragement): verify the 5×26-Char →
   RoutingController → 5×10-Numeric → StepperController → 3rd-set-26-Char topology against
   historical sources; rotor wirings acknowledged as likely-classified (not pursued). Report →
   session files.
4. **Rowan status**: follow-up approve-blanks ALREADY ANSWERED + recorded — bandit-reel: owner
   agrees (click-to-centre, offset-ease; literal reel deferred); Settings set: 1 text-scale,
   2 reduce-motion, 3 reset-layout, 5 theme design-now ACCEPTED; 4 demo/kiosk REJECTED; 6 sound
   REJECTED; 7 deferred. B1–B7 implementation proposals re-presented to owner for verdict (he
   believed they were answered; they were elaborated in chat but never explicitly ruled on).
5. **Timeline (owner)**: blueprint discussion must be **ready to start implementation after
   tomorrow's stand-up (2027-01-02)**; owner shuts down **2027-01-04** (moves to office, back at
   work 04/01); squad continues from wherever work left off until **v1 implementation complete**.
6. **Worktrees — reviewed + cleaned**: 8 existed at `D:\_DATA_\Repositories\github\wt-*`
   (SIBLING dirs of the repo — why owner saw only avery's). All branches verified merged into
   `feature/ai-app-gen`; 7 clean worktrees moved to `.recycle-bin\` (QUATERNARY-safe, gitignored);
   `wt-avery-coverage` KEPT (active — Stryker fix in progress, dirty file = her stryker-config
   edit). Merged branches retained; prune done.

### App review comments (11:40 UTC) — owner manual review, NOT yet actioned
0. **Topics + Profiles pages show NO content** (owner 11:45): coordinator diagnosis in progress —
   likely cause: content is API-sourced (owner rule) and the ContentApi DB was never seeded
   (`--seed <dir>` / `EnigmaNg:SeedDirectory` required; empty store = empty pages). Answering in
   chat; fix = seed run, not code, pending owner confirm.
0b. **Dashboard → Power Sources → PoE+ → Status text renders black** (owner 11:55, "How was this
   missed?") — contrast/theme brush defect, same family as the known AccessText/HyperlinkButton
   foreground issue. (Riley/UI domain.)
1. **Trace Speed Slider still broken** — screenshot with red circle in `.izzy_issues\` (solution
   directory). (Taylor domain — trace slice.)
2. **3D Model view cannot be zoomed** — only vertical scroll; original example project had full
   **pan-tilt-zoom (PTZ)** controls. Why is PTZ missing? (TinyFFR scene domain.)
3. **Locations/Map page still wrong** — Bletchley Park plotted in Australia (issue NOT fixed);
   pins drift from Australia to the sea around Australia while zooming; globe→map zoom transition
   jumps because the transition target is the MIDPOINT zoom of the incoming view instead of
   **max-zoom-out of the map when transitioning from max-zoom-in of the globe** (and vice versa
   when zooming out). Owner: "I would have expected a UX review to pick this up." (Sam domain —
   map slice; relates to the negative-longitude/parser issue already ruled on.)

### Final feedback block (11:23 UTC) — owner review COMPLETE, feedback applied
- **Taylor Q1–Q3 RE-ANSWERED (owner: prior answers existed but were lost; these are authoritative):**
  - **T-Q1:** Scene = "Machine" (same as LiveModel view). Software-defined components render as
    **ghosted blocks under the rotors within the enclosing box**. Very close to recommended
    option A; properties per Section-6 taxonomy.
  - **T-Q2:** Stepping is **defined by configuration/wiring**, not hardcoded. Every rotor has TWO
    connection sets: **DATA** (in/out — character/position value) and **STEPPING** (in/out —
    trigger, direction, step-count BITS). A rotor's DATA output may feed a StepperController
    input; a StepperController output may feed **ONLY** rotor stepping connectors. SIGABA example
    (owner): 5× 26-Char rotors scramble → RoutingController converts → 5× 10-Numeric rotors →
    output feeds StepperController whose stepping outputs connect to the 3rd set (26-Char)
    ("owner believes accurate — fact-check queued"). Odometer style = rotor step-output → next
    rotor step-input. Initially static coded implementations; future programmability VHDL-like.
  - **T-Q3:** Blank rotor = normal rotor configured as **direct pass-through** (DATA/STEPPING
    out == in). 64 = max of 6-bit value; each variant has exactly its charset size (10-Numeric =
    10, 26-Char = 26…). **New variant under consideration: 24-Greek** (Greek alphabet chars).
- **Sam:** S-Q1 → **launch a research agent** to identify required location details; entities link
  to **location entities** and use that entity's lat/lon for map pins (no duplicated coordinates);
  preference: location entities carry lat/lon as required, everything else references them; ANY
  entity with a location reference gets a map pin. S-Q4 → visible attribution accepted (avoids
  re-inventing the map view). Negative-longitude: future extension tasks own parser updates +
  validation; researched content must conform to current format; if raw input needs conversion,
  **record the original value in the content** alongside the converted value.
- **Menu keys:** dotted namespace agreed as detailed; **plugin scheme lock (Alex's proposal) agreed.**
- **Plugin library:** owner on the fence; prefers avoiding hand-rolled; leaning **Asv.Avalonia.Plugin**.
  **DECISION: short spike of BOTH Asv.Avalonia.Plugin and McMaster.NETCore.Plugins before committing**
  (judge implementation fit + maintainability). Must pass library rules (licence/maintenance) first.
- **Avery 1–10:** (1) coverage reporting — owner believes a NuGet package does this (CI pulls report
  into PR comment); investigate/replace custom script expectation → answered in chat. (2) **Enforce
  B1–B7 traits on all new tests** (rule). (3) **"Go ahead and fix this Stryker config" — P1, explicit
  approval** (validates baseline coverage + mutation validity). (4) **No mutation skips** — manual
  probes are NOT an excuse to ignore wrong code; nothing skipped without explicit good reason +
  owner sign-off per case. (5) InterUnit suites — happy, implement. (6) ContentApi.Tests — agreed;
  some existing tests may migrate to the correct project. (7) Snapshot goldens — **YES to adding,
  but only REQUIRED to execute+pass on release PRs (develop→main)**, not every PR (owner: brittle
  on colour/font changes). (8) tests-coverage.yml — only when GitHub Actions CI exists (owner+Keboo).
  (9) MigrationTesting → owner asks why a checklist doc; **suggests converting to a PR template**
  → answered in chat: agreed, becomes a release/upgrade PR template. (10) COV-2 sequencing agreed.
- **7.3.2 CONFIRMED:** image **BLOB in DB** + store **MD5, SHA256 AND SHA512** per image; dedup by
  actual content hashes (owner: filenames are metadata only, bad for dedup; single hash risks
  collision — production practice uses all three).
- **7.3.3 CONFIRMED:** clean DTOs for ContentApi reads. **NEW ARCHITECTURE RULE: an "Abstractions"
  library per API containing DTOs + interfaces, shared by implementation AND consumers — applied to
  BOTH ContentApi and HardwareApi.**
- **7.3.3-B CONFIRMED (major schema decision):** ContentApi storage must be **GENERIC** —
  **Table-Per-Hierarchy: ONE table for all entity types** (no per-entity tables), so plugin-added
  entity types need no schema change. Per-entity metadata in a **metadata table (entity ref +
  Name + Value, EAV)**. EF projects the generic rows into concrete DTOs; **each plugin defines a
  converter** generic→concrete. Backwards compatibility: old plugins ignore extra data.
  ⚠ Impact: current ContentApi schema (per-entity tables + AddContentImages migration) needs
  rework — queued as a design/implementation task (Jordan).

### Stand-up item 7.3 block (10:00 UTC)
1. **Programmable step-router blueprint**: owner wants a FULL blueprint defined now for the future
   programmable StepperController/RoutingController feature (scripted stepping/routing), so the
   INITIAL workbench implementation is programmability-ready — no rewrite when the feature lands.
   → Queued as a design topic; must feed Jordan's ADR revision (data model carries script-typed
   StepperController/RoutingController components from day one, canned scripts = first scripts).
2. **ContentImage storage**: owner asks whether image BYTES should live in the DB (blob) instead
   of file-path-only metadata, or as embedded resources. → Squad recommendation presented in chat:
   BLOB in DB (single portable content artifact, rides ContentVersion/ETag + the
   "updated .db file" kiosk workflow); embedded resources REJECTED (forces app rebuilds — defeats
   ContentApi purpose). Owner decision pending.
3. **Timeline/Map/Configurations API extension**: owner happy to accept squad's best shape, with
   hard constraint: ALL content entity types pushed into and retrieved from the Content API.
   → Squad position: new DTOs (not Models types) for app-side reads; API already serves all 8
   collections; remaining work = app-side consumption (≈1 day) + future ingest write surface.
   Decision pending owner confirm.

### Alex block (08:46 UTC)
- Q5 contract version policy: **NuGet-style RANGES with semver** (only major = breaking), e.g.
  `[2.1.3=>3.0.0)`.
- Q6 menu-key namespace: owner asked what "dotted" means — coordinator explained (hierarchical
  stable string keys, `edu.topics.historical`); confirmation pending.
- Q7 dashboard panes: **no ownership issue** — plugins register `ITelemetryGadget` (core adds the
  existing 2 gauges); view displays all gadgets at view construction.
- Q8 per-plugin licensing: plugin provides **`IEnumerable<LicenseInfo>`** at discovery; population
  is the plugin's business; **use the same library/setup as the main app** for consistency.

## Plugin-library research — filed (2027-01-01 00:10 UTC)

`RESEARCH_PLUGIN_LIBRARIES_2027-01-01.md`: **McMaster.NETCore.Plugins 2.0.0 recommended as the
ALC-isolation substrate** (maintenance mode, net8.0 target — spike on .NET 11 week 1; Apache-2.0,
forkable; empty-ctor pattern documented; discovery DIY). **Docking: wieslawsoltes/Dock (Dock.Avalonia,
active)** — note AvaloniaDockApplication is ARCHIVED (corrects the earlier "AvaloniaDock" shorthand
in Rowan's review). Prism.Avalonia fails the ALC requirement. Asv.Avalonia.Plugins = closest prior
art to study. Contract shape proposed (IEnigmaPlugin: Identity, ConfigureServices, RegisterViews,
RegisterMenuItems, MigrateContentAsync). Avalonia unload/reload remains an open Avalonia issue
(#17129) — confirms the owner's load-at-startup/no-live-reload ruling. Awaiting owner confirm.

### Q2–Q4 — ANSWERED by owner (2026-12-31 17:31 UTC)
2. **RESOLVED**: YES — all entity lists unify into the left-hand tool drawer; navigation flows
   left→right (tool → view). This is the stated reason for the unification.
3. **RESOLVED**: ALL drawers/tabs are **user-resizable**; sizes persist per user across reboots.
   Storage: owner's choice delegated to the squad (per-user app-settings.json in the profile
   directory OR DB-stored).
   **Squad decision (coordinator): JSON settings file** — per-user
   `%LOCALAPPDATA%\Enigmatic\` (standardising the folder name per Alex's naming-split finding;
   existing `UiSettingsStore` JSON pattern already lives there). Rationale: UI layout preferences
   are small key/value data, no query/transaction needs; the DB path (ContentApi) is for CONTENT
   and stays deployment-owned, not user-owned; JSON matches the existing precedent and survives
   independently of the content DB lifecycle. Docking-layout persistence will hook into the same
   store (or the docking framework's own persistence, verified at implementation time).
4. **RESOLVED**: exactly ONE view-content-area per page — confirmed. Timeline refinement: its
   left tool drawer would host **filter + zoom controls** for the timeline view (replacing today's
   chip row + −/+/dot zoom row as free-floating page elements).

### Cross-references
- Rowan read-only current-state catalog: DONE — session
  `files/page-structure-catalog-rowan-2026-12-31.md`. Headlines relevant to Section 1:
  - Shell header (64px) exists today but 4 list-slices ALSO carry in-pane titles (double titling) —
    the blueprint's title-bar-as-page-title resolves this; in-pane titles retire.
  - Rail nav is hard-coded buttons + Click handlers with hover FLYOUTS for children — the owner's
    in-menu accordion (up to 3 levels, one-expanded-per-level, ancestor highlighting) REPLACES the
    flyout model; parent highlighting is new behaviour.
  - Zero Material controls are used in views today (toolkit styles only) — convergence means
    actually adopting Material Card/Chip/NavigationRail-class controls or formalising shared styles.
  - `Border.panel` duplicated in 8 views; chips exist in 4 families; pane widths in 6 values —
    the shared-building-block targets.
  - Plugin-slice blocker: ShellViewModel takes all 10 VMs as ctor params; no ISlice abstraction;
    MainWindow hard-codes nav + DataTemplates + section membership.
- Related merged work: A3–A5 shell nav fixes (collapsed icon alignment, chevrons, hover flyout) —
  superseded in part by this blueprint's in-menu accordion.