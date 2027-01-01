# Taylor — Firmware/3D/Interaction Review: MaterialDesign Layout Blueprint (2026-12-31, read-only)

## A. Clarification questions for the owner

- **Q1 [BLOCKING] What is the workbench scene — machine or graph?** Section 3 says "drop components
  onto the canvas and wire them together in required positions/orders", but Section 6's
  StepperController/RoutingController are software-defined with NO physical home in an Enigma
  chassis; controller-driven SIGABA topology actively breaks "positions/orders". Options:
  (a) physical exploded machine view with controllers as floating logical nodes alongside;
  (b) split physical-layout view + wiring-diagram view; (c) fully abstract node canvas.
  Recommendation: **(a)** — preserves machine identity, controllers get a "rail" in the scene.
- **Q2 [BLOCKING] Stepping topology: auto-detected or declared?** Odometer chain vs
  controller-driven. Recommend **derive + validate** (no user declaration; links validated against
  the derived topology). Confirm step IN/OUT links render visually distinct from data-path links.
- **Q3 [BLOCKING] Blank rotor semantics.** Confirm: (a) Blank renders as a visible blanking disc
  occupying a real slot; (b) importer hard-rejects Blank outside a 5-rotor stack position;
  (c) Blank exposes no character-map/ring properties (step pass-through only?). Also: does the
  64-position (0–63) system max apply to position pins independent of alphabet size — i.e. a
  10-Numeric rotor still has 64 physical positions? (Affects pin model + character-map editor.)
- Q4 [nice] Live Model action drawer consolidation: all toolbar controls move to the right drawer,
  toolbar row retires? (Keyboard SEND capture will be preserved via host-level key relay.)
- Q5 [nice] Bulk-edit scope: char maps are per-rotor unique wiring — bulk-applying is almost always
  a mistake. Confirm char-map editor only for SINGLE selection; bulk edit covers ring/step (+
  plugboard passes) only.
- Q6 [nice] Drop semantics: snap-to-legal-slot (keyboard bay, rotor slots, plugboard face) vs free
  placement? Recommendation: snap-to-slot with legality check.
- Q7 [nice] Export: embed or reference char maps? Recommendation: reference-by-ID with min-plugin
  pin + "embed overrides" escape hatch for edited maps.

## B. Implementation proposals (approve-blank)

- **B-T1 Shared 3D base: one scene host, two wrappers.** `MachineSceneViewBase` owns the TinyFFR
  scene view, capability probe, 2D fallback panel, camera, and the CANONICAL WORKBENCH DOCUMENT
  MODEL (components + links, renderer-agnostic). LiveModelWrapper = read-only sim + simulation
  drawer; WorkbenchWrapper = edit mode. CM5 2D fallback becomes a **schematic view over the same
  document** (same interactions minus 3D camera), not a "no 3D here" message.
- **B-T2 Picking/selection: no upstream dependency.** TinyFFR already provides everything
  (ray casting + intersection queries against explicit hit lists, per-instance highlight materials,
  screen-space projection). Workbench extends the existing pick pattern to per-component hit
  proxies; marquee select via projected-centre bounds; double-click detection stays in the Avalonia
  host layer. Zero upstream asks required (A-014 policy honoured).
- **B-T3 Canned-settings data flow.** Preset registry keyed (componentType, subType, presetId),
  fed by plugin manifests + content DB. Double dropdown binds to a CannedSettingsSource; choosing a
  preset instantiates it; later edits mark the component detached-from-preset (custom).
- **B-T4 Export/import schema sketch** (versioned JSON envelope): formatVersion; components[] with
  id/type/subType/preset{pluginId,minPluginVersion,presetId}/overrides{ring,step}/ports{pos-in,
  pos-out,step-in,step-out}; links[] with from/to/kind. Import wizard validates envelope version,
  plugin presence + min versions, then topology (single stepping topology, Blank-in-5-slot rule,
  reflector involution, plugboard pass count).
- **B-T5 Signal-routing link rendering.** Bezier tube primitives coloured by kind (data amber,
  step cyan, plug red). 6-bit pin bundles render as ONE connector cluster per port with a ×6/×64
  badge — not individual lines. Link creation = click source port → drag → click target port, with
  legality validation.
- **B-T6 Earlier filed ideas slot into the shared base:** DEMO/attract mode = Live Model drawer
  toggle + shell idle auto-start; key-press animation + clickable 3D plugboard already exist in
  MachineScene (KeyMotionChanged, PlugPicked/SelectedPlug) and ride along; double-step callout =
  overlay label during step animation, simulation-drawer option.
- **B-T7 CM5 strategy.** No upstream native port dependency; document-model-first means CM5 gets
  the full workbench as a 2D schematic; 3D degrades gracefully; 30-rotor cap bounds scene
  complexity.

## C. Risks / red flags

1. **Workbench scope is the D3 vision, not a viewer tweak (HIGH)** — weeks not days; behind the
   5 Jan gate; phase: display-only → selection/properties → edit/linking → import/export.
2. **Scene mutation vs TinyFFR's static scene (MED)** — pre-allocate instance pools or rebuild cost
   bites during drag interactions.
3. **Taxonomy-vs-slot collision (MED)** — Q1 must precede the workbench data model.
4. **Two renderers = two interaction surfaces (MED)** — enforce interaction logic in the
   document/host layer, renderers as pure views.
5. **Bulk-edit UX trap (LOW)** — exclude char maps from bulk edit (Q5).
6. **Preset drift (LOW)** — reference-by-ID needs min-plugin pin + embed-override strategy (Q7).

**Bottom line:** B-T1 (shared 3D base + canonical document model) is the load-bearing decision;
Section 6's taxonomy fits it cleanly PROVIDED Q1–Q3 are answered first.