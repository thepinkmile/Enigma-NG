# ADR: Configuration Workbench — Visual Custom-Machine Builder (D3, blueprint-aligned)

| Field | Value |
| ----- | ----- |
| Status | **Draft v0.2 — revised against the MaterialDesign Layout Blueprint** (NOTES.md 2026-12-31); owner review pending (no DEC filed until approved) |
| Project | Enigma-NG |
| Author | Jordan (Senior Software Engineer) |
| Version | 0.1.0 |
| Associated Hardware Revision | Rev A (n/a — software-only) |
| Last Updated | 2026-12-31 |
| Source requests | OWNER_FEEDBACK_2026-12-31.md items **D3** (workbench vision), **D1** (SIGABA/Typex); blueprint: `.copilot/discussions/materialdesign-layout-blueprint/NOTES.md` §2, §3 (3D Viewer addenda), §6 (component taxonomy) |

> **Revision note (v0.2):** the owner's layout blueprint covered significant redesign in
> the workbench's area. This revision adopts the blueprint as authoritative where it
> speaks: the workbench is the **Configuration page** (3D Viewer view + canned-settings
> view) over a **shared 3D base** with the Live Model; the component palette is the
> page's **toolbox tool** in the left tool tabstrip; per-component configuration is a
> **VS-style right-drawer properties panel** (not modal dialogs); the component model is
> the **§6 authoritative taxonomy**; the SIGABA "step-router" is the software-defined
> **StepperController** component. §9 flags the residual tensions for the owner.

---

## 1. Context and decision

The app today lets a visitor **select** a historical machine (Configurations slice) or
**tweak** the hardware machine's rotors/plugboard/reflector (Configuration page), but
there is no surface where a user **authors a machine from its components**. The owner's
D3 vision is a custom-configuration **workbench**: pick available components (rotor
types, character sets), connect them, configure each via a detail surface; historical
setups become **presets**; ideally a **3D WYSIWYG toolbox** with drag-and-drop.

The layout blueprint (NOTES.md) then fixed the workbench's **hosting and shape**:

- The workbench is **not a free-standing slice**. It is the **Configuration page** of
  the page-content-area model (§2/§3 of the blueprint): a LEFT **toolbox tool** in the
  tool tabstrip (the component palette — "seeds the D3 workbench vision"), a MIDDLE
  **view-content-area** running the shared **3D Viewer** view template, and a RIGHT
  dockable **properties drawer**.
- The Configuration page carries **TWO views** (blueprint §3 addendum): the **3D
  Viewer view** (drag-and-drop re-order + signal-link wiring + double-click settings)
  and a **canned-settings view** (authoring pre-canned component settings).
- The 3D Viewer is **one shared base template** with two wrappers — Live Model and
  Configuration (T2) — so the workbench inherits the Live Model's 3D foundation
  rather than building a new renderer.
- Component configuration is **not modal dialogs**: double-clicking a component opens
  the **right-drawer properties panel** — only ONE component TYPE selectable at a
  time; multiple instances of the SAME type selectable together with VS-style bulk
  property editing (common values shown, differing values blank, edits apply to all).
- The component taxonomy is the owner's **§6 authoritative list**, and the settings
  UX is the **DOUBLE dropdown**: component sub-type → all pre-canned settings for
  that sub-type ("known hardware" framing).

**Decision:** build the workbench as the blueprint's Configuration page, in waves
(§8), producing `MachineDefinition` documents (the app's canonical serializable
machine description) plus the new **versioned export/import** format (§7). The SIGABA
stepping requirement is satisfied by the software-defined **StepperController**
component with a pre-canned static SIGABA profile (§6); its programmable successor
(text + Scratch-like inline code view; eventually the blueprint's VHDL-style
scripting language for software-defined components) is deferred (§6.3).

This ADR remains **design only** — nothing is built here.

## 2. Relationship to the existing architecture

The workbench authors over the **existing model**; everything it produces is a
`MachineDefinition` (`EnigmaNG.Models\MachineDefinition.cs`):

- `MachineDefinition` — `Id`, `Name`, `Description`, `SourceVariantId`, ordered
  `Stages`, optional `Stepping` rule set. Already the source-of-truth document for
  saved components, historical replicas and custom configurations.
- `MachineStageDefinition` / `MachineStageKind` — stage payloads (rotor wiring refs,
  ring/position, turnover override, plugboard pairs, reflector refs, label).
- `MachinePipeline` — runtime validation (one Keyboard first, one Lampboard last, at
  most one Reflector, ≥3 stages), reused for live validation.

**Blueprint alignment note:** the §6 taxonomy is richer than today's
`MachineStageKind` (which has no Stator, StepperController, RoutingController, and no
sub-type dimension). Wave 1 therefore extends the **data contract** (Models and/or
ContentApi entities) so the taxonomy is **data-driven and open-ended** — fed by the
plugin/content model — rather than hard-coded in UI. The existing `MachineDefinition`
stays the serializable machine document; taxonomy metadata (component types, sub-types,
canned settings) lives beside it as catalog data.

Existing pieces the workbench builds on (do **not** duplicate):

| Piece | Location | Role in the workbench |
| ----- | -------- | --------------------- |
| `ConfigurationCatalog.All` | `EnigmaNG.Models` | Historical presets that populate the canvas. |
| `VariantRegistry.CreateWithBuiltIns()` | `EnigmaNG.Models` | Rotor/reflector wiring options (26-Character canned settings). |
| `MachineScene` + part meshes | `EnigmaNG.App\Visualization`, `Assets\Models\*.obj` | The shared 3D base the Configuration 3D Viewer view wraps. |
| `MachineScene.PickModel` / `KeyPicked` / `PlugPicked` | `EnigmaNG.App\Visualization` | 3D picking that opens the properties drawer. |
| `StageChain` control | `EnigmaNG.App\Controls` | Signal-order preview while editing (interim/auxiliary surface). |
| Hardware `ConfigurationViewModel` handoff | `Slices\Configuration` / `Slices\Configurations` | The "Apply" flow (gated on hardware, D2) a finished definition feeds. |

**Boundary notes:** navigation/menu registration belongs to the shell owner (Alex) and,
per the blueprint's plugin model, ultimately to **plugin menu contributions keyed to the
core's menu-item registry** — out of scope here. The workbench does not touch map/globe,
LiveModel trace, GridSplitters, or global scrollbar styles (other agents own those).

## 3. Component taxonomy (authoritative — blueprint §6)

The taxonomy is the owner's actual hardware component set. The workbench's palette,
sub-type dropdowns and canned-settings lists are **data-driven around it** (open-ended,
fed by plugin/content data — never hard-coded UI lists).

### 3.1 Top-level components

| Component | Nature | Notes |
| --------- | ------ | ----- |
| Keyboard | hardware | |
| Lampboard | hardware | |
| Stator | hardware | The Enigma-NG stator (30-rotor mini-stack system); first-class component in the workbench. |
| Rotor | hardware | Sub-types below; settings §3.3. |
| Reflector | hardware | Settings §3.3. |
| Plugboard | hardware | Settings §3.3. |
| StepperController | **software-defined** | Inputs/outputs + calculation script; pre-canned static SIGABA profile first (§6). |
| RoutingController | **software-defined** | Inputs/outputs + routing script (merging inputs → distributing outputs; may map at BIT level). Powers the "link components for signal routing" workbench feature. |

### 3.2 Sub-types (hardware components only)

- **10-Numeric** — SIGABA / Zählwerk-style numeric rotors.
- **26-Character** — the historical rotor type (Latin-26; `VariantRegistry` wirings).
- **64-Character** — the owner's custom base64 set (A-005 / `MachineAlphabet.Base64_64`).
- **Blank** — **rotor only**: lets 5 physical hardware rotors in a mini-stack replicate
  machines with less than a multiple of 5 rotors (directly relevant to the owner's
  physical SIGABA replica and to odd rotor counts generally).

### 3.3 Component settings

- **Rotor:** character map (input → output position); ring setting (offset of the first
  face character to position 0); **step setting** — trigger positions, direction and
  count for stepping the **NEXT rotor in the chain** (matches A-007 per-position
  stepping / the owner's EEPROM design).
- **Reflector:** character map (half the positions mapped non-sequentially to the other
  half to enable reflection).
- **Plugboard:** number of **passes** (1 or 2 now; more in future versions — consistent
  with A-006 one-way plugboard + two-inverse-pass historical mimicry).
- **StepperController:** number of inputs; number of outputs; calculation script
  (pre-canned and static initially, to replicate the SIGABA stepping mechanism).
- **RoutingController:** number of inputs; number of outputs; routing script.

### 3.4 Hardware wiring facts (inform the workbench link model)

- ALL real hardware components carry a **6-bit position pin set** (0–63 → 64 independent
  positions = the system maximum).
- Rotors additionally expose a **6-bit stepping OUTPUT** and **6-bit stepping INPUT**.
- Two stepping topologies the workbench must support:
  1. **Odometer-style** (historical): a rotor's step output wired to the next rotor's
     step input.
  2. **Controller-driven** (SIGABA): rotor data outputs feed a StepperController's
     inputs; the controller's outputs connect to the rotors to be stepped.

The workbench's "link components for signal routing" (drag between components) is the
UI expression of these pins: signal links AND step IN/OUT links, typed by pin
(6-bit position pins, 6-bit step pins), validated against the taxonomy.

## 4. Workbench UX (blueprint §2/§3 hosting)

- **Toolbox tool (left tabstrip):** the component palette — top-level component types
  (§3.1), grouped by sub-type where applicable. A component is added to the 3D viewer
  as a **top-level component type**; its **FIRST property in the settings pane is the
  DOUBLE dropdown** (sub-type → pre-canned settings for that sub-type, "known
  hardware").
- **3D Viewer view (middle, shared base):** components rendered from the shared 3D
  base (Live Model's `MachineScene` + part meshes). The user **drags and drops
  components to re-order them** and **links components for signal routing** between
  them (§3.4 pins). Slots snap to the machine's signal-order axis — constrained
  WYSIWYG, **not** free-form 3D placement.
- **Properties drawer (right, dockable):** double-clicking a component opens its
  settings here. **T2 selection rules:** only ONE component TYPE selectable at a time;
  multiple instances of the SAME type selectable together → the drawer shows values
  common to all selections, **blank for differing values**, and a change applies to
  ALL selected components (VS bulk property edit).
- **Canned-settings view (second Configuration view):** authoring **pre-canned settings
  for rotors** (and, by extension, other component types) — the source the double
  dropdown consumes. The **canned-configuration library is a first-class data
  concept** (component-type presets: rotor wirings, keyboard layouts, …); likely lives
  with the content/model catalog (ContentApi entities — see §5.3 and the owner-accepted
  future plugin content-migration write surface).
- **Interim surface:** until the docking framework and plugin host land (blueprint
  decisions still open), a functional stage-list editor on the existing
  `StageChain`/panel surfaces may serve as the interim host for the same data
  contract — flagged in §9 as a sequencing question for the owner.

## 5. Presets, canned settings, and content integration

### 5.1 Historical presets

`ConfigurationCatalog.All` entries (and future ContentApi `MachineConfiguration`
dossiers) "start from" populate the workbench with editable defaults — the owner's
"historical setups become presets" requirement.

### 5.2 Double dropdown ("known hardware")

Settings pane first property: sub-type selection → all pre-canned settings for that
sub-type (e.g. Keyboard → 10-Numeric / 26-Char / 64-Char; Rotor → historical variants,
custom configurations). The taxonomy stays open-ended so new hardware variants appear
as data, not code.

### 5.3 ContentApi integration

- Citations/related-content for any workbench-authored dossier flow through the
  ContentApi **citations table + cross-entity links** (DEC-111) — the Content Viewer's
  Related Content + Citations sections are the app-side face of that model.
- The owner has **accepted the ContentApi ingest write surface for FUTURE plugin
  content** (blueprint §4 item 4: plugin content migrations). No code now; the
  workbench's canned-settings library should be designed so plugin-provided presets
  can migrate into it later.
- **Image attribution/licence metadata** (owner follow-up 2026-12-31): image metadata
  belongs in the ContentApi image table (attribution/licence linked to each image),
  so workbench-surfaced component/machine imagery keeps provenance. (Tracked
  separately from this ADR; implemented under D4.)

## 6. SIGABA stepping — StepperController (define now; SIGABA-only)

The owner's D1/D3 requirement: five numeric rotors whose multi-input stepping, through
one mechanism, determines which of the main rotors step — a component that "takes input
from the first two rotor banks and determines the stepping of the third bank." The
classic `SteppingTrigger` model (`Always` / `NextFasterAtTurnover` / `SelfAtTurnover`)
cannot express SIGABA's cam/drum stepping.

The blueprint names this component: the **StepperController** (§3.1) — a
software-defined component with **number of inputs, number of outputs, and a
calculation script**. Alignment:

- **First wave — pre-canned static profile:** the StepperController ships with the one
  built-in **SIGABA stepping profile** (fixed cam/drum behaviour: for each input
  combination, which driven rotor(s) step and by how much). Selectable only for
  SIGABA-family machines (Numeric-10); no speculative generalisation. The owner's
  physical SIGABA replica (attached components; 5 numeric rotors + Blank-rotor
  mini-stack replication, §3.2) is the reference implementation.
- **Link model:** controller-driven topology (§3.4 topology 2) — rotor data outputs →
  StepperController inputs; controller outputs → step IN of the rotors to be stepped.
  The workbench records these links on the definition; the runtime stepping engine
  gains a hook to consult a StepperController profile when computing next positions
  (a follow-up `EnigmaNG.Models` implementation item, sequenced after the SIGABA
  definition exists).
- **Validation:** a pipeline with a StepperController must have ≥1 input bank and ≥1
  driven rotor bank; the controller is not a signal endpoint.
- **Naming:** the feedback log's "step-router" IS the StepperController (blueprint §6
  coordinator note). The ADR adopts the blueprint name; "step-router" remains as the
  informal alias.

### 6.1 RoutingController (signal routing)

The sibling software-defined component covers the workbench's **signal-link**
wiring: number of inputs/outputs + a routing script (merging inputs, distributing to
outputs; may map at BIT level rather than integer position). First wave: the
RoutingController is declared in the taxonomy and its links are representable; its
scripting surface follows the StepperController's programmable wave.

### 6.2 Programmable successor (deferred — owner)

The StepperController/RoutingController scripts become **user-programmable** with a
**mini inline code view**: text code plus a **Scratch-like block visual** for younger
students (D3), converging with the blueprint's eventual **VHDL-style scripting
language** for software-defined components (§6). Properties for number of
inputs/outputs only, for now. **Design hook planted now:** the stepping/routing
script is an abstraction (fixed profile today, programmable later) so the SIGABA
profile is not re-authored when this lands.

## 7. Export / import (blueprint §3 addendum 2)

- **Export to file:** the finished configuration serialises to a **versioned
  envelope**; each component definition specifies only its **minimum required plugin +
  version** to support it (per-component-setting basis). Generic, shareable,
  forward/backward compatible.
- **Import wizard:** validates required plugin presence/versions against the installed
  set, then populates the workbench.
- **Apply:** unchanged — Apply to hardware is gated on hardware availability (D2);
  authoring/saving/exporting is not.
- The export envelope supersedes any ad-hoc "save as custom configuration" file shape;
  the in-app custom-configuration store continues to read `MachineDefinition`
  documents (the envelope's payload).

## 8. Waves (revised)

1. **Wave 1 — data contract + interim editor:** §3 taxonomy as data (Models/ContentApi
   catalog entities), `MachineDefinition`/stage extensions for Stator/StepperController/
   RoutingController + sub-types, the versioned export/import format, and a functional
   stage-list editor (StageChain-based interim host) with the right-drawer-style
   properties surface (single-type selection, same-type multi-select bulk edit) —
   delivering authoring value before the docking/plugin groundwork lands.
2. **Wave 2 — Configuration 3D Viewer view:** the shared 3D base wrapper (T2) with
   drag-and-drop re-order, signal/step link wiring (§3.4), 3D picking → properties
   drawer, and the double-dropdown canned-settings UX — hosted in the page-content-area
   docking model once the blueprint's docking-framework and plugin-host decisions land.
3. **Wave 3 — canned-settings view + canned library:** authoring pre-canned settings
   (rotors first), the library as first-class data (ContentApi-aligned), and the
   import wizard.
4. **Wave 4 (deferred) — programmable StepperController/RoutingController:** mini
   inline code view (text + Scratch-like blocks), converging with the VHDL-style
   scripting language for software-defined components.

**Sequencing dependency flag (§9):** Waves 2–3 hosting depends on two open blueprint
decisions — the **docking framework** (AvaloniaDock vs alternatives; "NOT decided — for
the plugin-architecture deep-dive") and the **plugin host** (DotNetCorePlugins
evaluation dispatched). Wave 1 is deliberately host-agnostic so it can proceed
independently.

## 9. Conflicts / tensions to flag for the owner

The owner may roll this ADR into the blueprint discussion; these are the points where
the draft (or this revision) needs an owner ruling:

1. **Interim 2D editor vs 3D-first.** The blueprint's Configuration page is 3D-centric,
   but its hosting (docking framework, plugin host) is undecided. This ADR proposes a
   thin **interim stage-list editor (Wave 1)** so authoring value lands before those
   decisions; the alternative is committing to 3D-first and waiting. **Owner to pick.**
2. **Detail surface form.** Draft v0.1 proposed modal detail-card dialogs; the blueprint
   mandates the right-drawer properties panel. **Revised to the drawer** — confirming
   the drawer also serves bulk multi-select editing (T2) on hardware-less machines.
3. **Step-router naming.** Adopted the blueprint's **StepperController** name; the
   feedback log's "step-router" is kept as an informal alias only.
4. **Stator in the workbench.** The §6 taxonomy adds **Stator** as a top-level hardware
   component; the draft predates it. Wave 1 models it as a component type; whether the
   workbench exposes stator internals (rotor-bank composition) or treats it as a
   container is a blueprint question.
5. **Canned-settings library home.** Proposed beside the content/model catalog
   (ContentApi-aligned) so plugin migrations can feed it; the blueprint leaves the home
   open ("design detail for the blueprint").
6. **Programmable-language convergence.** D3's text + Scratch-like view vs §6's
   eventual VHDL-style language: treated as one roadmap (blocks now, language later);
   confirm they are intended to converge rather than coexist.

## 10. Consequences

- **Positive:** users author real, valid, appliable, **exportable/shareable** machines;
  the SIGABA stepping contract is fixed now via the StepperController (unblocking D1);
  the workbench rides the blueprint's shared 3D base and docking model instead of
  forking them; taxonomy is data-driven around the owner's actual hardware.
- **Negative / cost:** Waves 2–3 wait on the docking/plugin decisions; the 3D viewer is
  slot-snapped WYSIWYG (not free-form 3D); the StepperController needs a runtime
  stepping-engine hook in `EnigmaNG.Models` (separate item); export/import adds a
  versioned file format to maintain.
- **Mitigations:** Wave 1 is host-agnostic and ships value early; SIGABA is scoped
  (pre-canned profile); the script abstraction protects later programmability from
  churning SIGABA definitions.

## 11. Out of scope (later waves / other owners)

- **Building any of this** — design only; owner reviews before a wave starts.
- Docking-framework choice and plugin-host implementation (blueprint/plugin-architecture
  deep-dive; DotNetCorePlugins evaluation is a dispatched research item).
- Navigation/menu registration (shell owner — Alex; ultimately plugin menu contributions).
- The runtime stepping-engine hook consuming StepperController profiles
  (`EnigmaNG.Models` implementation item).
- Free-form 3D manipulation (slot-snapped WYSIWYG only).
- Typex modelling (separate machine-family definition; not the workbench, not the SIGABA path).
- Map-library research (Geo Viewer — separate blueprint item).
- Any change to map/globe, LiveModel trace, GridSplitters, or global scrollbar styles.
