# ADR: Configuration Workbench — Visual Custom-Machine Builder (D3, blueprint-aligned)

| Field | Value |
| ----- | ----- |
| Status | **Draft v0.3 — owner review pending** (folds the completed owner v0.2 review: NOTES.md 2027-01-01 14:18 / 14:53 / 15:18 UTC; no DEC filed until approved) |
| Project | Enigma-NG |
| Author | Jordan (Senior Software Engineer) |
| Version | 0.1.0 |
| Associated Hardware Revision | Rev A (n/a — software-only) |
| Last Updated | 2027-01-01 |
| Source requests | OWNER_FEEDBACK_2026-12-31.md items **D3** (workbench vision), **D1** (SIGABA/Typex); blueprint: `.copilot/discussions/materialdesign-layout-blueprint/NOTES.md` §2, §3 (3D Viewer addenda), §6 (component taxonomy); owner v0.2 review rulings (NOTES.md, 2027-01-01) |

> **Revision note (v0.3):** the owner's v0.2 review is COMPLETE (14:18 UTC) with SIGABA model
> clarifications (15:18 UTC). This revision folds in ALL of his rulings: reflector limit relaxed
> to **1 per 5-rotor mini-stack** (§2); **Stator re-classified SOFTWARE-DEFINED** with up to 6
> mini-stacks and Hardware-API-detected availability (§3.1); **Blank re-defined** as a normal
> rotor configured pure pass-through (§3.2); double-dropdown **"Custom..." + Save** behaviour
> (§4); 3D viewer **mini-stack adding** + **"load detected hardware layout" button**
> (IZZY-ADDENDUM-1, §4.1); interim 2D editor **rejected** and "step-router" **retired** —
> **StepperController** is the correct name (§6, §9); **Wave 4 split** — full-scripting blocks
> first, abstraction layers as wrappers (§6.2, §8); all six §9 items **resolved by owner
> ruling** (§9); §10/§11 corrections (workbench NOT gated on docking/plugins; governing
> theming-scope statement); SIGABA canned-profile model inputs (§6); and a reserved **Typex
> placeholder section** (§12).
>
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
(the defined scripting-language model first, with simple-script and Scratch-like
wrappers layered on top — §6.2, §8 Wave 4) is deferred.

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

**Reflector limit — relaxed (owner ruling 14:18):** today's pipeline validation ("at most
one Reflector") becomes **1 reflector per 5-rotor mini-stack**, and the reflector is
**optional per stack**. This enables **2× complete 5-rotor processes merged by a
RoutingController** (§6.1) — e.g. the SIGABA-family topologies where two cipher banks run
independently.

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
| Stator | **software-defined** | The Enigma-NG stator (30-rotor mini-stack system). **Re-classified by owner ruling (14:18):** SOFTWARE-DEFINED, not hardware — **optional per mini-stack**, sitting on the **right side** of each mini-stack (reflector = left side). Configurable character map like a rotor but **static / non-rotating**; historical configurations are **pass-through**. |
| Rotor | hardware | Sub-types below; settings §3.3. |
| Reflector | hardware | Settings §3.3. |
| Plugboard | hardware | Settings §3.3. |
| StepperController | **software-defined** | Inputs/outputs + calculation script; pre-canned static SIGABA profile first (§6). |
| RoutingController | **software-defined** | Inputs/outputs + routing script (merging inputs → distributing outputs; may map at BIT level). Powers the "link components for signal routing" workbench feature. |

**Mini-stacks and sub-type reach (owner ruling 14:18):** the system supports **up to 6
mini-stacks** per configuration — not all necessarily present; the **Hardware REST API
supplies the detected availability** (see §4.1). **Keyboard, Lampboard and Plugboard gain
the rotor sub-types** (§3.2) like Rotor. Where such a component does not support the
maximum charset of the installed rotors, the system **degrades the charset** accordingly;
variants can **mix within one full configuration** (e.g. SIGABA).

### 3.2 Sub-types

- **10-Numeric** — SIGABA / Zählwerk-style numeric rotors.
- **26-Character** — the historical rotor type (Latin-26; `VariantRegistry` wirings).
- **64-Character** — the owner's custom base64 set (A-005 / `MachineAlphabet.Base64_64`).

Sub-types apply to **Rotor** and — per the owner's v0.3 ruling — also to **Keyboard,
Lampboard and Plugboard**; Stator, StepperController and RoutingController are
software-defined and carry no rotor sub-types.

**Blank is NOT a distinct variant** (owner correction 14:18): it is a **normal rotor
configured as pure pass-through** within a mini-stack. It remains the means by which 5
physical hardware rotors in a mini-stack replicate machines with less than a multiple of 5
rotors (the owner's physical SIGABA replica; odd rotor counts generally).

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
  concept** (component-type presets: rotor wirings, keyboard layouts, …) and lives in
  **ContentApi (owner ruling §9.5, Option A — see §5.3)** together with the owner-accepted
  future plugin content-migration write surface.
- **"Custom..." in the double dropdown (owner ruling 14:18):** when a component's current
  configuration no longer matches any pre-canned setting, the second dropdown shows
  **"Custom..."** plus a **Save** button that stores the configuration as a **new pre-canned
  setting for that component + sub-type**.
- **Interim surface — WITHDRAWN (owner ruling 14:18, §9.1):** NO interim 2D stage-list
  editor. The workbench feature works first; structural features (docking/plugin hosting)
  come later (§8 sequencing note). The `StageChain` control remains an auxiliary
  signal-order preview (§2 table) only, not an authoring host.

### 4.1 Mini-stack adding + detected hardware layout (IZZY-ADDENDUM-1)

- The Configuration **3D viewer supports adding mini-stacks**: a mini-stack is a
  **mechanical component** providing extra rotor spacing. A configuration allows
  **minimum 1 and maximum 6 mini-stacks** (matching the §3.1 cap; detected hardware
  availability bounds what is actually usable).
- The Configuration page gains a **"load detected hardware layout" button** that
  pre-loads the workbench from the discovered hardware (the Hardware REST API availability
  report, §3.1) so the user then configures specifics on top of the real layout. The button
  is **disabled when no hardware is present** (owner ruling §9.2 — the only
  hardware-gated actions are **Apply** and this preload).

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
- **Canned-settings library home — Option A: ContentApi (owner ruling, §9.5).** The
  canned-settings library lives in ContentApi. User-custom configurations are **also**
  stored there as a **derived configuration type** — origin is determinable, so
  user-created entries are **excluded from the timeline etc.** Saves to the shared store
  raise a **confirmation popup** (shared-location security risk). Additions recorded by
  the owner: a **user-configurable profile export directory** as the default export
  target (§7), and **startup in-memory injection** — after the ContentApi connection
  instantiates, exported configuration files load as temporary **in-memory** configs. The
  injection also works **without ContentApi available** — feasible via the existing
  degraded-mode wiring of `IContentClient` (ContentApi ADR §7); stated here for v0.3.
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
- **First-bank input model (owner clarification 15:18):** the SIGABA canned profile
  initially **replicates the historical 4-live-wire control input** — the control bank is
  driven by 4 live wires, possibly via a software-defined **static-input block**. Users may
  map **ANY input** into the system (message keystrokes could wire to feed both parts if
  required).
- **Fan-in validation rule (owner clarification 15:18):** fan-out (1 output → many inputs)
  is **native**; fan-in (many outputs → 1 input) is a drive conflict resolvable **only via
  a RoutingController merge**. Encoded as a **workbench validation rule**: direct fan-in
  links are rejected, with the workbench prompting a RoutingController insertion instead.
- **Index/numeric bank default:** the numeric bank is set at the initial state and **never
  stepped** by default (historical behaviour — static/manual); users **MAY wire stepping
  into it** via the relevant components if they wish.
- **Naming (v0.3 correction):** "step-router" is **retired** — it was an artefact of a
  previous faulty assumption (that StepperController and RoutingController are the same
  component type — technically wrong; owner ruling 14:18). **StepperController** is the
  correct name, used exclusively from v0.3.

### 6.1 RoutingController (signal routing)

The sibling software-defined component covers the workbench's **signal-link**
wiring: number of inputs/outputs + a routing script (merging inputs, distributing to
outputs; may map at BIT level rather than integer position). First wave: the
RoutingController is declared in the taxonomy and its links are representable; its
scripting surface follows the StepperController's programmable wave.

### 6.2 Programmable successor (deferred — owner)

**Order REVERSED (owner ruling 14:18):** the **defined scripting-language model comes
FIRST**; the simplification layers — a **simple script** view, then a **Scratch-like
block visual** for younger students (D3) — are layered **on top** as wrappers. They
**coexist**: the higher abstraction wraps the lower; none replaces the others.
Properties for number of inputs/outputs only, for now. **Design hook planted now:** the
stepping/routing script is an abstraction (fixed profile today, programmable later) so
the SIGABA profile is not re-authored when this lands, and the initial workbench
implementation is programmability-ready — canned scripts are simply the first scripts.

## 7. Export / import (blueprint §3 addendum 2)

- **Export to file:** the finished configuration serialises to a **versioned
  envelope**; each component definition specifies only its **minimum required plugin +
  version** to support it (per-component-setting basis). Generic, shareable,
  forward/backward compatible.
- **Import wizard:** validates required plugin presence/versions against the installed
  set, then populates the workbench.
- **Apply:** unchanged — Apply to hardware is gated on hardware availability (D2);
  authoring/saving/exporting is not. **Bulk configuration on hardware-less instances is
  supported** (owner ruling §9.2): ONLY **Apply** is hardware-gated — the "load detected
  hardware layout" preload button (§4.1) is likewise disabled without hardware.
- **Export target default (owner idea, §9.5):** exports default to the
  **user-configurable profile export directory**, feeding the startup in-memory injection
  path (§5.3).
- The export envelope supersedes any ad-hoc "save as custom configuration" file shape;
  the in-app custom-configuration store continues to read `MachineDefinition`
  documents (the envelope's payload).

## 8. Waves (revised)

1. **Wave 1 — data contract:** §3 taxonomy as data (Models/ContentApi catalog
   entities), `MachineDefinition`/stage extensions for Stator/StepperController/
   RoutingController + sub-types (Keyboard/Lampboard/Plugboard included per §3.2),
   and the versioned export/import format. **No interim 2D editor** (owner ruling
   §9.1) — the interim stage-list editor proposal is dropped.
2. **Wave 2 — Configuration 3D Viewer view:** the shared 3D base wrapper (T2) with
   drag-and-drop re-order, signal/step link wiring (§3.4), 3D picking → properties
   drawer, the double-dropdown canned-settings UX incl. "Custom..." (§4), mini-stack
   adding and the detected-hardware-layout button (§4.1) — delivered as a feature
   **first**; integration into the page-content-area docking model follows later
   (§10 correction), it is not a prerequisite.
3. **Wave 3 — canned-settings view + canned library:** authoring pre-canned settings
   (rotors first), the library as first-class data in ContentApi (§5.3 Option A, incl.
   the derived user-configuration type, confirmation popup, export directory and
   startup in-memory injection), and the import wizard.
4. **Wave 4 — programmable StepperController/RoutingController (SPLIT per owner
   ruling):** provide the blocks required for **FULL SCRIPTING FIRST** (the defined
   scripting-language model), **then** the abstraction layers — simple script, then
   Scratch-like blocks — **as wrappers** around the common code blocks. The abstractions
   coexist with the full language; the higher abstraction wraps the lower (§6.2).

**Sequencing note (v0.3 correction):** the workbench is **NOT gated** on the docking
framework or plugin-host decisions — feature first, then split into the docking/plugin
model (owner ruling, §10). Wave 1 is host-agnostic; Waves 2–3 land as working features
and are docked in afterwards.

## 9. Owner rulings on the v0.2 flags (14:18 UTC — all resolved)

All six items v0.2 flagged for the owner have been ruled on:

1. **Interim 2D editor — REJECTED.** No interim stage-list editor: the feature works
   first; structural features (docking/plugin hosting) come later. Waves updated
   accordingly (§8).
2. **Bulk configuration on hardware-less instances — YES.** Drawer bulk editing (T2)
   works with no hardware present; ONLY **Apply** is hardware-gated (and the
   detected-hardware preload button, §4.1, is disabled without hardware).
3. **"Step-router" — RETIRED.** It came from a previous faulty assumption (that the
   StepperController and RoutingController are the same component type — technically
   wrong). **StepperController** is the correct name (§6).
4. **Stator — ANSWERED by §3.1.** Software-defined; optional per mini-stack; right side
   of the stack (reflector = left side); static configurable character map; historical
   configurations are pass-through.
5. **Canned-settings library home — Option A: ContentApi.** Full detail, including the
   derived user-configuration type, confirmation popup, user-configurable export
   directory and startup in-memory injection (with and without ContentApi available),
   recorded in §5.3.
6. **Programmable-language order — REVERSED.** The defined scripting-language model is
   defined FIRST; simplification wrappers (simple script, then Scratch-like blocks) are
   layered on top; they **coexist** — the higher abstraction wraps the lower (§6.2,
   §8 Wave 4).

## 10. Consequences

- **Positive:** users author real, valid, appliable, **exportable/shareable** machines;
  the SIGABA stepping contract is fixed now via the StepperController (unblocking D1);
  the workbench rides the blueprint's shared 3D base and docking model instead of
  forking them; taxonomy is data-driven around the owner's actual hardware.
- **Negative / cost:** the 3D viewer is
  slot-snapped WYSIWYG (not free-form 3D); the StepperController needs a runtime
  stepping-engine hook in `EnigmaNG.Models` (separate item); export/import adds a
  versioned file format to maintain.
- **Correction (owner, 14:18):** the workbench is **NOT gated** on the docking/plugin
  systems — feature first, then split. The v0.2 "Waves 2–3 wait on the docking/plugin
  decisions" cost item is withdrawn.
- **Mitigations:** Wave 1 is host-agnostic and ships value early; SIGABA is scoped
  (pre-canned profile); the script abstraction protects later programmability from
  churning SIGABA definitions.

## 11. Out of scope (later waves / other owners)

**Governing statement (owner ruling, 14:18):** the ADR owns **nothing about theming or
style beyond the workbench implementation and its drawer/tool content** — that statement
covers all itemised out-of-scope theming/style items (the docking/plugin library choice
and the map-library item are removed from this list accordingly).

- **Building any of this** — design only; owner reviews before a wave starts.
- Navigation/menu registration (shell owner — Alex; ultimately plugin menu contributions).
- The runtime stepping-engine hook consuming StepperController profiles
  (`EnigmaNG.Models` implementation item).
- Free-form 3D manipulation (slot-snapped WYSIWYG only).
- Any change to map/globe, LiveModel trace, GridSplitters, or global scrollbar styles.

## 12. Typex canned profile (placeholder)

Deep **Typex research is in flight** (separate agent; report pending). This section is a
reserved placeholder for:

- the **Typex canned profile** (stepping/routing topology and pre-canned settings) once
  the research establishes it; and
- any **taxonomy gaps** the research reveals (§3 additions, new sub-types, or component
  types the workbench must support).

No findings are speculated or recorded here; this section is filled from the research
report when it lands.
