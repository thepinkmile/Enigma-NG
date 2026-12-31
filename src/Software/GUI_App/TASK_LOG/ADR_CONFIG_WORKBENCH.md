# ADR: Configuration Workbench — Visual Custom-Machine Builder (D3)

| Field | Value |
| ----- | ----- |
| Status | **Draft — owner review pending** (no DEC filed until approved; DEC id to be assigned from `design\Design_Log\index.md` at approval time) |
| Project | Enigma-NG |
| Author | Jordan (Senior Software Engineer) |
| Version | 0.1.0 |
| Associated Hardware Revision | Rev A (n/a — software-only) |
| Last Updated | 2026-12-31 |
| Source requests | OWNER_FEEDBACK_2026-12-31.md items **D3** (workbench vision), **D1** (SIGABA/Typex definitions); related **C4** (Configurations setup redesign), **D2** (ungate custom configs) |

---

## 1. Context and decision

The app today lets a visitor **select** a historical machine (the educational
Configurations slice) or **tweak** the hardware machine's rotors/plugboard/reflector
(the hardware Configuration page), but there is no surface where a user **authors a
machine from its components**. The owner's vision (D3) is a custom-configuration
**workbench**: the user picks available components (rotor types, character sets),
connects them into a signal path, and double-clicks each component to open a
detail card that configures it. Historical setups become **presets** that populate
the workbench with defaults. The ideal form is a **3D WYSIWYG toolbox** built from
the Live Model's 3D models with drag-and-drop.

Two hard requirements come with it:

- **SIGABA needs a custom step-router component** — a component that takes input
  from the first two rotor banks and determines which of the main rotors step. The
  classic Enigma stepping model (`SteppingTrigger`: `Always` /
  `NextFasterAtTurnover` / `SelfAtTurnover`) cannot express SIGABA's cam/drum
  stepping, so a new component type is required. **Define it now; SIGABA-only for
  the moment.**
- **Deferred upgrade:** a **programmable** step-router with a mini inline code view
  — text code plus a Scratch-like visual for younger students.

**Decision:** introduce a **Configuration Workbench** as a new authoring surface
that produces the existing `MachineDefinition` document (the app's canonical,
serializable machine description). The workbench is delivered in **three waves** of
increasing ambition so the useful 2D core lands before the 3D toolbox and the
programmable router:

1. **Wave 1 — 2D component workbench (MVP):** palette of component types, a stage
   canvas that assembles a `MachineDefinition`, a `StageChain` signal-path preview,
   and detail-card dialogs for per-component configuration. Historical presets load
   into the canvas. Output is a saveable custom `MachineDefinition` that the
   hardware Configuration page and Live Model can already consume.
2. **Wave 2 — 3D WYSIWYG toolbox:** drag-and-drop assembly using the Live Model's
   TinyFFR scene and the existing part meshes, with 3D picking wired to the same
   detail-card dialogs.
3. **Wave 3 — programmable step-router:** the step-router component gains a
   user-programmable stepping function with a mini inline code view (text + a
   Scratch-like block visual).

This ADR is **design only** — nothing is built here; the owner reviews the shape
before any wave starts.

## 2. Relationship to the existing architecture

The workbench is an **authoring front-end over the existing model**, not a new
machine format. Everything it produces is a `MachineDefinition`
(`EnigmaNG.Models\MachineDefinition.cs`):

- `MachineDefinition` — `Id`, `Name`, `Description`, `SourceVariantId`, an ordered
  `Stages` list, and an optional `Stepping` rule set. This is already the
  source-of-truth document for saved components, historical replicas, and the
  owner's custom configurations.
- `MachineStageDefinition` — one stage: `Kind` (`MachineStageKind`), rotor wiring
  references (`RotorVariantId`/`RotorWiringId`), ring/position, turnover override,
  plugboard pairs, reflector references, and a display label.
- `MachineStageKind` — `Keyboard`, `Rotor`, `Plugboard`, `Reflector`, `Lampboard`.
- `MachinePipeline` (`EnigmaNG.Models\MachinePipeline.cs`) — the runtime validator:
  exactly one `Keyboard` (first), exactly one `Lampboard` (last), at most one
  `Reflector` (never an endpoint), at least three stages. The workbench reuses
  these rules for live validation instead of inventing new ones.

Existing pieces the workbench builds on (do **not** duplicate):

| Piece | Location | Role in the workbench |
| ----- | -------- | --------------------- |
| `ConfigurationCatalog.All` | `EnigmaNG.Models` | Historical presets that populate the canvas (Wave 1). |
| `VariantRegistry.CreateWithBuiltIns()` | `EnigmaNG.Models` | Source of rotor/reflector wiring options for the palette and detail cards. |
| `StageChain` control | `EnigmaNG.App\Controls` | The 2D signal-path preview under the stage canvas (Wave 1). |
| `MachineScene` + part meshes | `EnigmaNG.App\Visualization`, `Assets\Models\*.obj` | The 3D WYSIWYG toolbox surface and drag targets (Wave 2). |
| `MachineScene.PickModel` / `KeyPicked` / `PlugPicked` | `EnigmaNG.App\Visualization` | 3D picking that opens detail cards (Wave 2). |
| Hardware `ConfigurationViewModel` handoff | `Slices\Configuration` / `Slices\Configurations` | The "set as current / apply" flow a finished workbench definition feeds. |

**Boundary note:** the workbench is a new slice. Its **navigation registration**
(rail item, flyout/sub-menu placement) belongs to the shell owner (Alex) and is
explicitly **out of scope** for the workbench ADR/waves — the waves build the
slice and its view-model only; the coordinator wires navigation when the slice is
ready. The workbench also does not touch map/globe, LiveModel trace, GridSplitters,
or global scrollbar styles (other agents own those).

## 3. Component model and palette

The palette lists the **component types** a user can drop onto the canvas. Each
palette entry maps to one or more `MachineStageDefinition` kinds:

| Component | Stage kind(s) | Configuration surface (detail card) |
| --------- | ------------ | ----------------------------------- |
| Keyboard | `Keyboard` | Label only (fixed endpoint). |
| Rotor (by character set) | `Rotor` | Wiring id within the chosen variant, ring setting, initial position, turnover override. |
| Plugboard | `Plugboard` | Cable pairs (any permutation — one-way or symmetric, per TASK_LOG A-006). |
| Reflector | `Reflector` | Reflector wiring id (must be an involution). |
| Lampboard | `Lampboard` | Label only (fixed endpoint). |
| **Step-router** (SIGABA) | new `StepRouter` kind | See §6 — which rotor banks feed it, which bank it drives, stepping profile. |

**Character sets / domains.** Rotors are generic over domain size (10, 26, 64 —
`RotorStage` is domain-size agnostic). The palette groups rotor families by
**character set**: Latin-26 (standard Enigma), Numeric-10 (SIGABA / Zählwerk style),
Base64 (future). Selecting a rotor family constrains the wiring options in its
detail card to that domain's variants. This directly serves the owner's "select
available components (rotor types, character sets)" requirement and the SIGABA
numeric-rotor case (D1).

**Palette sourcing.** Rotor/reflector options come from `VariantRegistry` (the
same source the Configurations and History slices use), so the palette never
drifts from the catalog. Character-set families are declared as a small registry
domain list; a family with no built-in variants yet (e.g. Base64) appears but is
honestly marked "wiring pending" rather than hidden.

## 4. Wave 1 — 2D component workbench (MVP)

The MVP is a **2D** authoring surface (no 3D required):

- **Component palette** (left rail): the component types from §3, grouped by
  character set. Drag (or click-to-add) places a component on the canvas.
- **Stage canvas** (centre): the ordered stage list rendered as cards in signal
  order. Components can be reordered (drag within the list) and removed. The
  canvas enforces the `MachinePipeline` structural rules live: it keeps exactly one
  Keyboard first and one Lampboard last, allows at most one Reflector, and refuses
  to produce an invalid pipeline (the "Apply/Save" action is disabled with an
  inline explanation while invalid).
- **Signal-path preview:** the existing `StageChain` control renders the assembled
  definition's true signal order (forward pass, reflector, return pass), so the
  user sees the real route while editing.
- **Detail-card dialog:** double-click (or "Configure") on a stage opens a modal
  detail card scoped to that component's kind (§3 table). The card edits the
  `MachineStageDefinition` fields and writes back on save.
- **Presets:** a "Start from" picker lists `ConfigurationCatalog.All`; choosing one
  populates the canvas with its stages as editable defaults (the owner's
  "historical setups become presets" requirement).
- **Output:** "Save as custom configuration" serialises the canvas to a
  `MachineDefinition` and hands it to the existing custom-configuration store the
  hardware Configuration page's catalog selector already reads (D2: building a
  custom config is **not** gated on hardware presence — only "Apply" to hardware
  is gated).

**Why 2D first:** it delivers the authoring value (components → valid, saveable,
appliable `MachineDefinition`) on proven 2D surfaces (`StageChain`, modal dialogs),
de-risks the data model, and gives Wave 2 a stable document to render in 3D.

## 5. Wave 2 — 3D WYSIWYG toolbox

Wave 2 upgrades the canvas to the owner's ideal form: a **3D toolbox built from the
Live Model's models with drag-and-drop**.

- **Scene surface:** reuse `MachineScene` (TinyFFR) and the existing part meshes
  (`rotor.obj`, `plugboard.obj`, `reflector.obj`, `key.obj`, `lamp.obj`, case
  parts, gears, shafts). The workbench instantiates the same meshes the Live Model
  uses, so the toolbox "looks like" the machine being built.
- **Drag-and-drop:** the palette drags a component into the 3D scene; the scene's
  existing picking (`PickModel`) resolves the drop slot and inserts the stage at
  that position in signal order. MachineScene already owns ray-picking and part
  instancing, so the workbench adds a **drop/pick adapter** rather than a new
  renderer.
- **Detail cards from 3D:** double-clicking a 3D part (rotor, plugboard, reflector)
  opens the same detail-card dialog as Wave 1 (shared view-model/command layer, so
  the 2D and 3D surfaces never diverge).
- **Honest scoping:** TinyFFR is a render/animation engine, not a full 3D editor.
  Wave 2 is a **constrained** WYSIWYG: parts snap to signal-order slots along the
  machine's axis (not free-form 3D placement), and the scene shows the assembled
  machine updating live. Free-form 3D manipulation is explicitly out of scope.

## 6. SIGABA step-router component (define now; SIGABA-only)

SIGABA's stepping is not classic Enigma carry-stepping. Per the owner (D1/D3), the
target shape is: **five numeric rotors whose multi-input stepping, through one
mechanism, determines which of the main rotors step** — a step-router that "takes
input from the first two rotor banks and determines the stepping of the third bank."
The existing `SteppingTrigger` enum (`Always` / `NextFasterAtTurnover` /
`SelfAtTurnover`) cannot express this, so a dedicated component is introduced.

**New stage kind:** add `MachineStageKind.StepRouter` (and a matching
`MachineStageDefinition` payload, or a side-car `StepRouterDefinition` referenced
by the stage). The router is a **non-translation** stage: it does not map letters,
it **drives stepping** of other rotor stages.

**Data model (first wave — fixed SIGABA profile):**

```text
StepRouterDefinition
  Id                  stable id
  Kind                "sigaba-step-router" (closed set for now; extensible later)
  InputBanks          rotor-bank descriptors that feed the router
                      (e.g. the first two rotor banks: their positions / notch states)
  DrivenBank          the rotor bank whose stepping the router determines
                      (e.g. the third bank / the main rotor bank)
  SteppingProfile     the fixed SIGABA cam/drum profile: for each input combination,
                      which driven rotor(s) step and by how much (magnitude/direction)
  Label               display label
```

- **SIGABA-only for the moment:** `SteppingProfile` ships as the one built-in SIGABA
  profile; the component is selectable only when the machine's character set is
  Numeric-10 and the machine is flagged SIGABA-family. Other machines do not see it
  (no speculative generalisation).
- **Interaction with the stepping engine:** the workbench records the router on the
  `MachineDefinition`; the runtime stepping engine gains a hook to consult a
  `StepRouterDefinition` when computing next positions (a follow-up implementation
  item in `EnigmaNG.Models`, out of this ADR's build scope). The ADR's job is to
  fix the **component contract** now so SIGABA definitions are representable.
- **Validation:** a pipeline with a step-router must have at least one driven rotor
  bank and one input bank; the router is not a signal endpoint.

## 7. Wave 3 (deferred) — programmable step-router

The owner's deferred upgrade: the step-router's `SteppingProfile` becomes
**user-programmable**, with a **mini inline code view**:

- **Text code:** a small expression/language describing the stepping function
  (e.g. `step driven when inputA.atNotch and inputB.position == 3`). Scoped,
  sandboxed, and validated against the rotor banks — not a general-purpose language.
- **Scratch-like visual:** the same function expressed as snap-together blocks for
  younger students, kept in sync with the text view (one source of truth, two
  projections).
- **Design hook planted in Wave 1/2:** `SteppingProfile` is an interface/abstraction
  (fixed profile today, programmable profile later) so Wave 3 does not require
  re-authoring SIGABA definitions. The programmable router is explicitly **not**
  part of the SIGABA-only first wave.

## 8. Validation, output, and handoff

- **Live validation:** the canvas validates against `MachinePipeline` rules as the
  user edits (endpoint counts, reflector uniqueness, step-router bank presence);
  Save/Apply is disabled with an inline reason while invalid.
- **Output:** a valid canvas serialises to a `MachineDefinition` — the same document
  type as presets and the owner's custom configs — so it flows through the existing
  save/apply path with no new persistence format.
- **Handoff:** "Set as current configuration" reuses the Configurations→Configuration
  handoff (`SetCurrentAction`); "Apply to hardware" stays gated on hardware presence
  (D2: only Apply is gated — authoring/saving is not).
- **Citations:** per the standing citations-for-all-content policy (DEC-111), any
  workbench preset/dossier surfaced in the UI carries its `## Sources` citations
  through the ContentApi references table; the workbench itself adds no new
  visitor-facing prose beyond labels.

## 9. Consequences

- **Positive:** users author real, valid, appliable machines from components; the
  SIGABA step-router contract is fixed now (unblocking D1); the 3D vision is
  delivered incrementally on proven surfaces; everything reuses `MachineDefinition`,
  `VariantRegistry`, `StageChain`, and `MachineScene` (no new machine format, no
  duplicated renderer).
- **Negative / cost:** three waves of UI work; the 3D toolbox (Wave 2) is a
  constrained WYSIWYG, not free-form 3D editing (a deliberate scope limit); the
  step-router needs a runtime stepping-engine hook in `EnigmaNG.Models` (a separate
  implementation item); navigation integration depends on the shell owner.
- **Mitigations:** Wave 1 delivers standalone value before the expensive 3D work;
  the step-router is SIGABA-scoped (no speculative generality); the programmable
  router is deferred behind an abstraction so it does not churn SIGABA definitions.

## 10. Out of scope (later waves / other owners)

- **Building any of this** — this ADR is design only; the owner reviews before a
  wave starts.
- Navigation/rail registration for the workbench slice (shell owner — Alex).
- The runtime stepping-engine hook that consumes a `StepRouterDefinition`
  (`EnigmaNG.Models` implementation item, sequenced after the SIGABA definition
  exists).
- Free-form 3D manipulation (Wave 2 is slot-snapped WYSIWYG only).
- Typex modelling (D1 also names Typex; it is a separate machine-family definition,
  not part of the workbench or the SIGABA step-router).
- Programmable step-router text/block editor (Wave 3 — deferred by the owner).
- Any change to map/globe, LiveModel trace, GridSplitters, or global scrollbar
  styles (other agents own those).
