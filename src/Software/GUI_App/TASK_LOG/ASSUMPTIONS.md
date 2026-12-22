# GUI App Rebuild — Assumptions & Owner-Reviewable Additions

> **Purpose:** every assumption made, and every beneficial addition created, during the
> 2026-12-22 → 2026-12-30 GUI App rebuild task is recorded here with full detail so the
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
    + VSTest** — Reqnroll has no Microsoft.Testing.Platform package, so it runs on the VSTest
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
- **Owner decision point:** if the intent was ever to mirror the reference's asymmetric
  behaviour (unlikely — it contradicts the historical machines this task must replicate),
  say so and the involution enforcement can be relaxed.
- **Commit:** `82d5fdb` (before = parent `2123240`).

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
- **Commit:** `82d5fdb` (before = parent `2123240`).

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

## A-009 — Avalonia 12: `IsVisible` is a plain bool (no tri-state Visibility enum)

- **What:** show/hide in the shell binds booleans directly (`IsVisible="{Binding IsRailExpanded}"`).
  There is no `Visibility.Visible/Collapsed/Hidden` enum in Avalonia 12 — an early draft of a
  `BoolToVisibilityConverter` failed to compile (CS0103) and was removed.
- **Why:** matches the framework; one less converter and one less failure mode.
- **Effect if changed:** none expected; if a future Avalonia reintroduces tri-state visibility,
  these bindings keep working (bool → visible).
- **Commit:** M3 commit `78c22e7`.

## A-010 — Palette lives at application level; Style setters use literal hex

- **What:** the 15 palette brushes (CanvasBg, RailBg, Accent, …) live in `App.axaml`
  `<Application.Resources>`. Root-level element attributes and bindings reference them via
  `{StaticResource}` everywhere. `{StaticResource}` inside **Style setters** does NOT resolve
  (it does not walk the resource tree at populate time), so style setters use the literal hex
  values instead (e.g. `#005D4F`, `#80CBC4`).
- **Why:** empirically established across two failures: (1) app-level palette + window Style
  setter → "Static resource 'ToggleBg' not found"; (2) window-level palette + child UserControl
  Style setter → "Static resource 'NavText' not found". Root-level attributes resolve against
  the application level in both cases.
- **Effect if changed:** if the palette changes, the literal-hex Style setters must be updated
  in lockstep (MainWindow rail-toggle/railNav/railSubNav states, Dashboard panelTitle/panel).
  A future Avalonia that fixes setter resolution would let these revert to `{StaticResource}`.
- **Commit:** M3 commit `78c22e7` (window-scoped attempt); final form lands with M4a.

## A-011 — GUI duplicates the REST DTOs instead of referencing EnigmaNG.HardwareApi

- **What:** `Slices/Hardware/HardwareContracts.cs` declares GUI-side DTOs with explicit
  `[JsonPropertyName]` attributes matching the stand-in API's camelCase wire format (including
  the `i2CAddress` quirk, A-008), rather than referencing the HardwareApi project's records.
- **Why:** EnigmaNG.HardwareApi is a web-app project (own entry point); referencing it from the
  Avalonia app would drag the web stack into the GUI and couple the two release cycles. The
  explicit attributes make the wire contract self-documenting on the GUI side.
- **Effect if changed:** if the API's wire format changes, the GUI DTOs must be updated too
  (the integration tests pin the API side; a contract test could be added later).
- **Commit:** M3 commit `78c22e7`.

## OPEN QUESTION — traversal semantics for stages placed AFTER the reflector

- **Current behaviour (M1):** every non-reflector stage is traversed exactly twice — once
  forward in list order, once backward in reverse list order — and the reflector once. This
  reproduces classic Enigma exactly and gives every plugboard pass a forward+backward
  traversal wherever it sits (consistent with "two passes through the plugboard").
- **Alternative reading:** stages physically located after the reflector might be intended to
  be traversed ONCE (return side only).
- **Action for owner:** confirm which semantics matches the physical machine; the simulator's
  traversal loop is the single place this would change. Flagged here so the decision is visible
  at review time.
- **Status:** open (no commit needed — current behaviour is the M1 default).

## A-004 — Placeholder removal via `.recycle-bin\`

- **What:** the old placeholder `src\Software\GUI_App\` (greeting-template shell) was moved
  whole to `.recycle-bin\GUI_App-placeholder-20261222\` rather than deleted, then recreated
  fresh at the original path.
- **Why:** QUATERNARY directive (never permanently delete) + owner approval to recreate from
  scratch.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)