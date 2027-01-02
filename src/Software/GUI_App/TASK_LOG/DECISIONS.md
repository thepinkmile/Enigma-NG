# GUI App Rebuild — Decisions Log (owner rulings & approved additions)

> **Purpose (reclassified 2027-01-01 by owner directive):** every squad assumption raised during
> the rebuild was presented to the owner and answered — **there are no open assumptions**. Each
> entry below is therefore an **owner decision/ruling** (or an approved addition), recorded with
> full detail. Entry IDs keep their original `A-NNN` numbering for cross-reference stability
> (NOTES.md, TODO.md, stand-up reports); read them as `DECISION-NNN`.
>
> **Original purpose:** every assumption made, and every beneficial addition created, during the
> 2026-12-22 → 2026-12-30 GUI App rebuild task is recorded here so the
> owner can decide to keep or remove each one. This log is intentionally NOT part of
> `design/Design_Log/` or any historical/checkpoint file — the task is self-contained.
>
> **Commit references:** each entry names the commit that introduced the item. "Before"
> state = that commit's parent (`git show <hash>~1`); "after" state = the commit itself
> (`git show <hash>`). Where an entry's own hash was not yet known at write time it is
> backfilled as `(backfill)` and updated in the next commit.
>
> **Branch:** all work is on `feature/ai-app-gen`, local commits only (no push).

---

## A-001 — Solution layout: everything inside `src\Software\GUI_App\`

- **What:** the solution and ALL its projects live inside `src\Software\GUI_App\`
  (owner correction 2026-12-22 — the initial M0 commit had placed the library/test projects
  as siblings under `src\Software\`; restructured before any further milestone work):
  - `src\Software\GUI_App\EnigmaNG.sln` — solution (path unchanged, so the repo's build
    command `dotnet build .\src\Software\GUI_App\EnigmaNG.sln` still works)
  - `src\Software\GUI_App\GUI_App\` — the Avalonia app (recreated from scratch; placeholder
    moved to `.recycle-bin\GUI_App-placeholder-20261222\`)
  - `src\Software\GUI_App\EnigmaNG.Models\` — model layer (signal pipeline, stepping engine,
    variant contracts)
  - `src\Software\GUI_App\EnigmaNG.HardwareApi\` — stand-in REST API (device/runtime data only)
  - `src\Software\GUI_App\Tests\EnigmaNG.Models.Tests\`, `EnigmaNG.Integration.Tests\`,
    `EnigmaNG.UI.Tests\`
  - `src\Software\GUI_App\TASK_LOG\` — this log (inside the solution folder, per instruction)
- **Why:** owner instruction — the solution belongs inside the GUI_App directory; this also
  keeps the whole task self-contained in one folder tree.
- **Commit:** `1881ba3` created the sibling layout; the restructure commit (this entry's
  update) is referenced in TIMELOG. Before = `1881ba3`.

## A-002 — Test runners: three projects, two runner styles

- **What:**
  - `EnigmaNG.Models.Tests` uses **xunit.v3.mtp-v2 + coverlet.MTP + Microsoft.Testing.Platform**
    (identical to `CodeBreakers.Enigma.Tests`).
  - `EnigmaNG.Integration.Tests` uses **Reqnroll 3.3.4 (Reqnroll.xunit) on classic xunit 2.9.3
    and VSTest** — Reqnroll has no Microsoft.Testing.Platform package, so it runs on the VSTest
    runner.
  - `EnigmaNG.UI.Tests` uses **Avalonia.Headless.XUnit 12.2.2 + xunit.v3 + VSTest**.
- **Why:** matches the CodeBreakers unit-test setup exactly where possible; Reqnroll simply
  does not support MTP, and mixing runners across projects is normal. Note: the MTP unit-test
  project is run by executing its built test executable directly (`dotnet test` on the solution
  reports the MTP project as unsupported — same as the CodeBreakers solution); the two VSTest
  projects run under `dotnet test` normally.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)

## A-003 — Task log location: `src\Software\TASK_LOG\`

- **What:** assumptions/additions log and time log live in `src\Software\TASK_LOG\` — inside
  the solution tree, separate from `design/Design_Log/`, `.copilot/`, and all historical files.
- **Why:** owner instruction — self-contained, not mixed with existing decision/historical logs.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)

## A-005 — Base64-64 alphabet presentation: standard base64 character set

- **What:** the 64-character variant domain presents as the standard base64 alphabet
  `A-Z a-z 0-9 + /` (`MachineAlphabet.Base64_64`).
- **Why:** the rotor-configuration database stores permutations by POSITION (p0..p63), so
  the wiring data is alphabet-independent; the character presentation is a UI choice.
  Standard base64 was the obvious default for a "64-base64chars" variant.
- **Effect if changed:** only display strings change — wirings, definitions and tests are
  position-based and unaffected.
- **Commit:** `82d5fdb` (before = parent `2123240`).
- **OWNER CONFIRMED (2026-12-31):** correct as-is — displays the standard base64 chars as per the
  relevant RFC. Keep.

## A-006 — CodeBreakers' plugboard is ASYMMETRIC; this model uses the historical symmetric involution

- **What:** the CodeBreakers reference `Plugboard` stores connections one-directionally
  (`_connections[source] = destination`) — a pair (A,B) maps A→B in BOTH passes but never
  B→A. A real Enigma plugboard swaps both ways (an involution). `EnigmaNG.Models` therefore
  enforces `Wiring.IsInvolution` at plugboard/reflector stage construction.
- **Consequence for test vectors:** golden vectors captured from the CodeBreakers oracle are
  only reused where NO plugboard is involved (the no-plugboard vectors — e.g. the classic
  `AAAAA → BDZGO` — exercise rotors/reflector/stepping only and remain valid). Plugboard
  behaviour is instead covered by property tests (involution + encode/reset/decode
  round-trip), which a correct plugboard machine must satisfy.
- **RESOLVED (owner, 2026-12-22):** the owner's plugboard is **one-way traversal** by design
  (electrically, a self-crossing pair would short). Historical machines are mimicked by
  configuring **two passes with opposing (inverse) wirings** and positioning them accordingly;
  the passes may also sit at different points between keyboard and lampboard on custom builds.
  So the reference's asymmetric behaviour was correct for this hardware. **Action:** relax the
  involution enforcement at plugboard stage construction (plugboard = any permutation); keep
  `IsInvolution` as a utility and as the reflector's requirement; historical presets become
  two inverse plugboard stages (M6).
- **Commit:** `82d5fdb` (before = parent `2123240`); involution relaxation lands with the
  plugboard model change.

## A-007 — Stepping: classic carry formula as the historical default, rules as data

- **What:** `SteppingRuleSet.HistoricalClassic(n)` reproduces the classic Enigma carry:
  the fast rotor always steps; every other rotor steps when the next-faster rotor is at its
  turnover OR when it is itself at its turnover (the middle-rotor anomaly). All directives
  are computed from the PRE-STEP state and applied together. This matches the CodeBreakers
  reference exactly for 3-rotor machines (verified against its oracle trace
  `ADU → ADV → AEW → BFX → BFY → BFZ`, embedded as a test).
- **Why:** the owner's machine defines stepping per configuration (multi-bidirectional,
  multi-position, externally coupled); the historical behaviour is one DATA configuration of
  the generic `SteppingEngine`, not hardwired logic — per the task brief.
- **Owner hardware clarification (2026-12-22):** each rotor is an EEPROM whose 6-bit value is
  the char index; the remaining bits (≥2) encode step **direction + magnitude**, and a
  12-bit output with 16-bit address lets position + input data select the output bits. A
  per-rotor config decides which positions trigger a step, redirectable to **any** rotor in the
  stack (historically the adjacent one). Historical = single-step forwards only.
- **Owner decision (2026-12-22):** model stepping **per-position** — direction/magnitude may
  vary by rotor position, matching the EEPROM bits. `SteppingRule` gains an optional positional
  profile; `HistoricalClassic` stays uniform forward-1.
- **Commit:** `82d5fdb` (before = parent `2123240`); per-position extension lands next.

## A-008 — REST API wire contract: camelCase JSON, and `I2cAddress` serialises as `i2CAddress`

- **What:** the stand-in API (and any future client of it) uses .NET Web-default JSON:
  camelCase property names and string enums. One visible quirk: the `TelemetryReading.I2cAddress`
  property serialises as `i2CAddress` because System.Text.Json's camelCase policy only lowercases
  the leading uppercase run ("I" → "i", then stops at the digit).
- **Why:** consistent, conventional wire format; the quirk is .NET behaviour, not a typo.
- **Effect if changed:** GUI/API clients must read `i2CAddress` (integration test step
  `ThenTheSensorReportsAddress` documents this). If the property were renamed (e.g. `Address`),
  the wire key changes too.
- **Commit:** `e9b950d` (before = parent `82d5fdb`).
- **OWNER CONFIRMED (2026-12-31):** no issue with the casing — it is property-transfer formatting,
  not a UI concern. Keep.

## A-009 — Avalonia 12: `IsVisible` is a plain bool (no tri-state Visibility enum)

- **What:** show/hide in the shell binds booleans directly (`IsVisible="{Binding IsRailExpanded}"`).
  There is no `Visibility.Visible/Collapsed/Hidden` enum in Avalonia 12 — an early draft of a
  `BoolToVisibilityConverter` failed to compile (CS0103) and was removed.
- **Why:** matches the framework; one less converter and one less failure mode.
- **Effect if changed:** none expected; if a future Avalonia reintroduces tri-state visibility,
  these bindings keep working (bool → visible).
- **Owner confirmation (2026-12-22):** the tri-state expectation was a WPF hangover (the
  CodeBreakers author is a WPF developer); standard Avalonia bool `IsVisible` is correct.
- **Commit:** M3 commit `78c22e7`.

## A-010 — Palette lives at application level; Style setters use `{DynamicResource}`

- **What:** the palette brushes (CanvasBg, RailBg, Accent, … — extended to ~30 tokens by the
  2026-12-31 theme sweep) live in `App.axaml` `<Application.Resources>`, which is the single
  source of colour truth: no other `.axaml` file contains hex literals. Element attributes and
  bindings reference them via `{StaticResource}`. `{StaticResource}` inside **Style setters**
  does NOT resolve (it does not walk the resource tree at populate time), so style setters use
  `{DynamicResource Key}` instead, which resolves at runtime against the control's resource
  tree and therefore reaches the application-level palette.
- **Why:** `{StaticResource}`-in-setter failure was empirically established across two failures:
  (1) app-level palette + window Style setter → "Static resource 'ToggleBg' not found";
  (2) window-level palette + child UserControl Style setter → "Static resource 'NavText' not
  found". Root-level attributes resolve against the application level in both cases. The theme
  sweep verified `{DynamicResource}` in setters resolves correctly (build + UI tests + app
  launch, 2026-12-31).
- **Effect if changed:** palette changes are made **only** in `App.axaml` `<Application.Resources>`;
  no view or style-setter lockstep edits are needed any more.
- **Commit:** M3 commit `78c22e7` (window-scoped attempt); final literal-hex form lands with M4a;
  superseded by the Rowan theme sweep (`squad/rowan-theme-sweep`).

## A-011 — REST DTOs move to a shared `EnigmaNG.HardwareContracts` library

- **Original (M3):** `Slices/Hardware/HardwareContracts.cs` duplicated the API's records on the
  GUI side with explicit `[JsonPropertyName]` attributes, to avoid referencing the web-app
  project.
- **Owner decision (2026-12-22):** pull the DTOs into their own library referenced by **both**
  `EnigmaNG.HardwareApi` and `GUI_App`. **Action:** create `EnigmaNG.HardwareContracts`
  (net11.0 class library) holding the wire DTOs (`HardwareStatus`, `TelemetryReading`,
  `ProgrammingStatus`, plus the new `SystemStats`) with explicit `[JsonPropertyName]` attributes
  so the camelCase wire format (incl. the `i2CAddress` quirk, A-008) is defined once; both sides
  reference it and the GUI-side duplicates are removed.
- **Commit:** M3 commit `78c22e7` (duplication); shared library lands next.

## OPEN QUESTION — traversal semantics for stages placed AFTER the reflector

- **Current behaviour (M1):** every non-reflector stage is traversed exactly twice — once
  forward in list order, once backward in reverse list order — and the reflector once. This
  reproduces classic Enigma exactly and gives every plugboard pass a forward+backward
  traversal wherever it sits (consistent with "two passes through the plugboard").
- **Alternative reading:** stages physically located after the reflector might be intended to
  be traversed ONCE (return side only).
- **RESOLVED (owner, 2026-12-22):** the owner's plugboard is **one-way** by design; the two
  available passes exist specifically to avoid the historical "can't encode the same letter
  twice" short-circuit. Historical machines are mimicked by configuring both passes with
  **opposing (inverse) wirings** and positioning them accordingly; custom builds may place the
  passes at different points between keyboard and lampboard. This does not change the
  simulator's traverse-everything-twice loop (each one-way pass is still traversed on both the
  forward and return side); it changes the plugboard **wiring constraint** (see A-006: one-way
  wirings allowed) and the historical **preset** (two inverse passes).
- **Status:** resolved — fold into the plugboard model change (A-006).

## A-004 — Placeholder removal via `.recycle-bin\`

- **What:** the old placeholder `src\Software\GUI_App\` (greeting-template shell) was moved
  whole to `.recycle-bin\GUI_App-placeholder-20261222\` rather than deleted, then recreated
  fresh at the original path.
- **Why:** QUATERNARY directive (never permanently delete) + owner approval to recreate from
  scratch.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)

## A-012 — Live Model available in No-Hardware mode

- **What:** `SliceId.LiveModel` is no longer refused in No-Hardware mode. The Live Model nav
  entry moved from the (hardware-gated) Hardware sub-nav to the always-available Educational
  sub-nav, and the header changed from "Hardware — Live Model" to the mode-neutral "Live
  Model". History and Configuration remain hardware-gated.
- **Why:** the owner explicitly asked that "the visualization when in No-Hardware mode … allow
  the exploded view with the signal path animations like in the codebreakers app." The Live
  Model slice (M5: `SignalPathVisual` exploded view + animated signal path) IS that
  visualisation, and `LiveModelViewModel`'s own doc calls it "the pure software model (the
  owner's exploded-view / signal-path visualisation target)" in No-Hardware mode — yet the
  shell gated LiveModel behind hardware detection, making it unreachable in exactly the mode
  the owner requested. This resolves the conflict: Live Model mirrors the physical machine
  when connected and runs the pure software simulator otherwise.
- **Before/After:** Before = `6988728~1` (LiveModel hardware-gated); After = `6988728`.
- **Status:** implemented — reversible if the owner prefers Live Model to stay hardware-only.
- **OWNER CONFIRMED (2026-12-31):** Live Model should ALWAYS be available. New candidate idea
  (owner: "maybe", not yet approved for build): when hardware is available and configured, the
  SEND button could gain a dropdown sub-item **"execute on hardware"** (default remains simulation).
  Tracked as a backlog candidate — awaiting owner go-ahead.

## A-013 — M6 rotor-slice selection, reflectors and custom configuration set

- **What:**
  - **Slice:** extracted the **top 128 rows by `score_total`** plus the single `selected=1`
    row from `rotor_configurations.db` (33,763,177 × 64-char permutations), read-only, into
    `EnigmaNG.Models\Data\base64-rotor-slice.json` (embedded). The original DB was NOT
    modified (owner: "copy this and only modify the copy"; "take a smaller slice").
  - **Reflectors:** the DB rows are rotor permutations, not reflectors, so three 64-position
    **fixed-point-free involutions** were constructed (`ukw-64-a/b/c`) rather than sourced.
  - **Custom set:** 10 configurations spanning 3/5/10/15/20/25/30 rotors, varying reflector,
    one **dual-plugboard-pass** variant (owner's dual-traversal plugboard), each drawing a
    different offset window of the rotor catalogue for variety. Plus a historical **Enigma I**
    replica definition. Sigaba-style coupled stepping is deferred (owner said "maybe").
- **Why:** owner wants a good selection without the 7.5 GB DB, variant-owned wiring (never
  over the REST API), and configurations that replicate historical models + the custom
  64-char machine. Top-scored rotors (fixed_point_count = 0) are the highest-quality wirings
  by the DB's own metrics.
- **Before/After:** Before = `9611e6e~1` (identity-only variant); After = `9611e6e` (slice +
  catalog) and `6737df1` (loader).
- **Status:** implemented — slice size / reflector scheme / configuration mix all adjustable.
- **OWNER CONFIRMED (2026-12-31):** fine to start with — the custom configuration page will allow
  users to alter these to any possible configuration anyway.

## A-014 — Self-contained software 3D renderer for the Live Model

- **What:** the Live Model 3D viewport (`MachineViewport3D`) is a purpose-built software
  rasterizer on Avalonia's `DrawingContext` (perspective projection, painter's-algorithm
  depth sort, normal-based back-face culling, Lambertian flat shading) rather than a 3D
  library.
- **Why:** Avalonia 12 has no built-in 3D stack, and the candidate library (TinyFFR.Avalonia)
  pulls native SDL2/assimp runtimes that risk crashing the headless UI test host. A managed
  renderer keeps `dotnet test` safe and the dependency surface at zero.
- **Scope:** low-poly procedural Enigma (body, rotor windows, plugboard, QWERTZ keys, hinged
  lampboard lid), drag-orbit + scroll-zoom, key-press and lamp animations wired to the
  simulator. Face count kept ~450 for perf.
- **Status:** implemented — upgrade path to a real 3D library remains open if the owner wants
  photorealistic visuals later.
- **SUPERSEDED + OWNER POLICY (2026-12-31):** the self-built rasterizer has since been REPLACED by
  the TinyFFR port (`Egodystonic.TinyFFR.Avalonia` 1.0.0, `MachineScene` + capability probe with
  2D fallback for architectures without native libs — win-arm64, linux-arm64/CM5, osx-x64).
  Owner decision: **do NOT build a self-built 3D renderer — stick with the library.** If TinyFFR
  lacks something we need: (1) add a task to give issue feedback to the upstream repo; (2) if time
  allows, fork the repo and submit suggested changes ourselves. ⛔ **No PRs / actioning on external
  repos until the owner has manually reviewed any suggested changes** (standing rule).

## A-015 — Tooling placement for docs/packaging tasks

- **What:** Doxygen 1.18.0 portable, `dotnet-stryker` 5.2.0 and `vpk` 1.2.161 were installed
  into `%TEMP%` (no global tools, no environment changes); generated API docs are committed
  under `docs\api\html\`; Velopack release artifacts (Setup.exe / Portable.zip / nupkg,
  unsigned, ~260 MB) stay in `%TEMP%\enigmatic-releases` and are NOT committed.
- **Why:** owner directive — portable tools in TEMP, no installs; heavy binaries must not
  bloat the repo. Owner decides later whether to install/promote them.
- **Status:** implemented — regeneration commands documented in `docs\USAGE.md` §9 and
  `TASK_LOG\MUTATION_TESTING.md`.
- **OWNER RULE (2026-12-31):** promotion depends on future usage — **if a portable tool will be
  needed later, promote it into the repo**. **Release artifacts must NEVER be committed** — that is
  the CI/CD pipeline's job when that stage arrives. Per-tool promote/keep decisions (Doxygen,
  stryker, vpk) still to be made at the next stand-up, weighing repo size.

## A-016 — History slice is educational (ungated from hardware)

- **What:** the History slice (wireframe 02) now contains per-machine **dossiers** — selector,
  period photograph, library prose, references and a rotor-spec table generated from the
  variant model. It contains no device/runtime data, so it is no longer gated behind the
  hardware nav: it moved from the Hardware sub-nav to the **Educational** sub-nav, is
  reachable in No-Hardware mode (like Live Model per A-012), and its header tagline changed
  from "Power events, rotor programming history and diagnostics" to "Machine dossiers —
  wiring, rotor specifications and references". Only **Configuration** stays hardware-gated.
- **Why:** the dossier content is educational; gating it meant the owner (running
  No-Hardware mode on this laptop) could never see the screen the wireframes define. The
  stale tagline and nav placement were leftovers from an earlier device-history concept.
  USAGE.md §2 already described the dossier as educational — this aligns code with docs.
- **Commit:** this commit. Before = the previous HEAD (`bac4d6a`).
- **Status:** implemented — `ShellViewModel.Navigate` gate, `MainWindow.axaml` nav move,
  `SmokeUiTests.Shell_Refuses_Hardware_Slices_In_NoHardware_Mode` updated, USAGE.md §4
  updated.

## A-017 — Implementation stage order re-ruled by owner (2027-01-01)

- **What:** Squad plan A–F reordered: A=coverage, B=shell+scaffold, C=view templates,
  D=3D workbench, E=docking spike, F=plugin host, **G=new: bit-by-bit migration of existing
  slices to plugins**. All functionality lands before docking/plugin features.
- **Why:** owner directive — "get all the functionality in place before we add the docking and
  plugin features". Recorded in IMPLEMENTATION_PLAN.md header.
- **Status:** recorded; plan sign-off implied by ordering ruling.

## A-018 — ContentApi image storage: blob in DB with triple hashing (owner 11:23)

- **What:** `ContentImage` gains the image bytes (BLOB) plus **MD5, SHA256 and SHA512** columns;
  dedup/verification by content hashes, filename is metadata only. Embedded resources rejected
  (forces app rebuilds).
- **Why:** owner production practice — filenames are bad dedup keys; single hash risks collision.
  Single portable .db content artifact matches the kiosk drop-in-update workflow.
- **Status:** approved for implementation (queued; Jordan/ContentApi).

## A-019 — Abstractions library per API (owner 11:23)

- **What:** each API (ContentApi **and** HardwareApi) gets an **Abstractions** project holding its
  DTOs + interfaces, referenced by both the API implementation and all consumers (app, plugins).
  ContentApi app-side reads use clean DTOs, not EnigmaNG.Models behaviour types.
- **Status:** approved for implementation (queued).

## A-020 — ContentApi generic storage: TPH + EAV metadata (owner 11:23)

- **What:** all content entity types stored via **Table-Per-Hierarchy in one table** (no
  per-entity tables) so plugin-added entity types need no schema change; per-entity metadata in a
  **metadata table (entity ref, Name, Value)**; EF projects generic rows into concrete DTOs; each
  plugin supplies a generic→concrete **converter**; old plugins ignore extra data (back-compat).
- **⚠ Impact:** current per-entity schema + migrations need rework (design task, Jordan).
- **Status:** approved as target architecture; rework queued.

## A-021 — Plugin library: dual spike before commitment (owner 11:23)

- **What:** short spike of **both** `Asv.Avalonia.Plugin` (owner leaning) and
  `McMaster.NETCore.Plugins` (research recommendation) before choosing; hand-rolled ALC avoided
  if possible. Library rules apply (no restricted/paid/unmaintained/archived licences).
  Dotted menu-key namespace + Alex's plugin scheme lock agreed.
- **Status:** recorded; spike sits at Stage F (E1) of the reordered plan.

## A-022 — Workbench scene, stepping wiring, rotor variants (owner 11:23, re-answer)

- **What:** scene = Machine (LiveModel-style); software-defined components = ghosted blocks under
  the rotors in the enclosing box. Rotors expose DATA in/out + STEPPING in/out (trigger,
  direction, step-count); StepperController outputs feed ONLY rotor stepping connectors; SIGABA
  topology as owner described (5×26-Char → RoutingController → 5×10-Numeric → StepperController →
  3rd set 26-Char); odometer = step-out → next step-in. Blank rotor = normal rotor, direct
  pass-through. Each variant sized to its charset; **24-Greek variant under consideration**.
  Programmability-readiness: script-typed StepperController/RoutingController from day one
  (canned scripts = first implementations; no rewrite when VHDL-like scripting lands).
- **Status:** recorded; feeds Jordan's ADR revision + Stage D. SIGABA topology fact-check queued.

## A-023 — Location policy (owner 11:23)

- **What:** research agent launched to identify location details; content entities reference
  **location entities** (which carry lat/lon) — no duplicated coordinates; every entity with a
  location reference gets a map pin. Negative-longitude: parser/extension tasks own conversion;
  researched content must conform to current format; converted raw inputs must **record the
  original value** in the content.
- **Status:** research dispatched; policy recorded.

## A-024 — Testing rules consolidation (owner 11:23)

- **What:** B1–B7 traits enforced on all NEW tests; **Stryker config fix = P1 (explicit go)**;
  NO mutation skips without explicit good reason + owner sign-off per case (probes are extra
  verification, never an excuse); InterUnit suites to implement; ContentApi.Tests project approved
  (existing tests may migrate to fit); snapshot goldens added but only REQUIRED to pass on release
  PRs (develop→main); tests-coverage.yml deferred with CI (owner+Keboo); MigrationTesting becomes
  a **PR template** for release/upgrade PRs; COV-2 sequencing agreed (full coverage before layout
  changes, except tests that the layout changes would make irrelevant).
- **Status:** recorded; Stryker fix dispatched to Avery.

## A-025 — Map pins must come from ContentApi, not an embedded resource (owner 2027-01-02)

- **What:** the Map slice reads pin coordinates from an **embedded static resource** (`GeoRegistry`
  deserialising `locations.json` baked into `EnigmaNG.App`), bypassing ContentApi entirely —
  `IContentClient` has no locations method and `MapViewModel` never touches it. This deviates from
  the architecture where ALL educational content reads go through the Content REST API (owner
  decision 2026-12-31, no fallback; Educational section disabled when the API is down) and from
  A-023 (content entities reference location **entities** — the DB `MachineLocation` rows). The DB
  already has a `MachineLocation` table seeded from the same registry; the GUI just never reads it.
  The embedded-resource approach also caused the owner-visible stale-map bug (a coordinate fix needs
  a full rebuild to re-embed; a stale embedded resource renders a stale map).
  **Fix:** add `IContentClient.GetLocationsAsync` + a ContentApi endpoint; `MapViewModel` reads
  `MachineLocation` rows from the DB like every other slice. Keep `locations.json` as the **seed**
  source only (registry → seed → DB → API → map stays single-source) so coordinate fixes flow through
  a DB re-seed, not a rebuild.
- **Sequencing constraint (owner):** this is its **own task, launched immediately at next-session
  start**, and it MUST be in place **before any ADR v2 / TPH implementation work begins** — when the
  owner gives the ADR v2 go-ahead, the TPH work must build on this corrected data path.
- **Status:** recorded; queued as the first task of the next session (pre-TPH).

## A-026 — The app must not launch its own dependencies (owner 2027-01-02)

- **What:** `EnigmaNG.Desktop\Program.cs` currently auto-starts the Hardware API as a background
  child process (`HardwareApiLauncher.TryLaunch()`). The app **must not** launch its dependencies —
  in the real system these are started by the OS via **systemd**. **Remove the auto-start code** from
  the app.
- **Documentation:** the correct startup must be documented so it works the same way as the owner's
  VS solution debugging configuration (multi-project start-up): **ContentApi (:5218) → HardwareApi
  (:5219) → App**. Update the run instructions (root copilot-instructions "run the desktop app" line
  and any TASK_LOG/agent-launcher notes) to reflect starting both APIs first, then the app.
- **Status:** recorded; queued as a first-batch task (next session).
