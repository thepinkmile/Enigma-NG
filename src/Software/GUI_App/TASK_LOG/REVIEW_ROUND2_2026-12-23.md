# Review Round 2 — 2026-12-23 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `03fc336` feat(live-model) TinyFFR 3D port and `2b188a3` refactor(build) EnigmaNG.Desktop rename, on `feature/ai-app-gen` |
| Mode | Read-only review + test execution; no source files edited |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |
| Date | 2026-12-23 |

## 1. Test execution

| Suite | Result | Notes |
| ----- | ------ | ----- |
| `Tests\EnigmaNG.Models.Tests` | **70 / 70 passed** | Clean build, 126 ms |
| `Tests\EnigmaNG.Integration.Tests` | **22 / 22 passed** | Clean build, 546 ms |
| `Tests\EnigmaNG.UI.Tests` | **51 / 52 passed — 1 FAILURE** | Run in a throw-away worktree at `7a6f0a1` (the shared tree carried another agent's in-flight Timeline WIP that does not compile: `TimelineView.axaml.cs(105-106)` CS0117 on `Ellipse.BorderBrush`). The failing test is finding #1 below. |

**Total: 144 tests executed, 143 passed, 1 failed.**

Nullable warnings in/near the new code: `DashboardConfigurationTests.cs(154,76)` CS8625 and
`RailFlyoutTests.cs(102,9)` CS8600 + CS8603 (the latter carried over from round 1). No warnings in
the new Visualization/ files themselves.

### Verdict per focus area

| # | Focus area | Verdict |
| - | ---------- | ------- |
| 1 | LabMachine adapter vs MachineSimulator | ✅ Correct (see §2 verified-clean) |
| 2 | MachineScene lifecycle | ✅ Sound (one nit, finding #5) |
| 3 | Capability probe | ✅ Correct |
| 4 | csproj wiring / rename | ❌ **Blocker** — OBJ meshes not in the repository (finding #1); everything else verified |
| 5 | Test runs | ⚠️ UI suite red on clean checkout because of finding #1 |
| 6 | Dark-text leftovers in new LiveModelView | ✅ Resolved — `a7de59a` lifted all four `#3D6B60` sites (now lines 46/68/76/84 `#6E9C8E`); `0b34f73` also lifted the three MapView sites |

## 2. Findings

Severity: blocker / major / minor / nit.

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | **blocker** | `.gitignore:89` (`*.obj`) + `GUI_App/Assets/Models/` | The 13 generated OBJ meshes referenced by `EnigmaNG.Desktop.csproj` (`None Include="Assets\Models\*.obj"`) and required at runtime by `MachineScene.Mesh()` were **never committed** — the root `.gitignore` `*.obj` rule swallows them; only `README.md` is tracked (`git ls-files` confirms). Proven: in a clean worktree at `7a6f0a1`, `SmokeUiTests.MachineScene_Constructs_And_Exploded_Flag_Toggles` fails with `Could not load asset '…\Assets\Models\case-base.obj'` (51/52). It passes in Jordan's tree only because his local ignored files exist and ride into the test output via ProjectReference copy-to-output. Any fresh clone or CI run is red. | Add a negation to `.gitignore` (`!src/Software/GUI_App/GUI_App/Assets/Models/*.obj`) and force-add the 13 meshes (owner of `Assets/Models` + csproj = Jordan). |
| 2 | minor | `GUI_App/Slices/LiveModel/LiveModelViewModel.cs` (`LoadConfiguration`) | `RotorPositions = "AAA"` is set unconditionally even when the loaded configuration carries non-A initial windows — the window readout is stale until the first key press. The 3D scene is also not reset on configuration load (only view init and Clear call `scene.Reset`), so its rotor labels show the previous machine until the next stroke animates. | Derive the displayed window from the configured machine (e.g. `Machine.Positions`) and reset/rebuild the hosted scene when `LoadConfiguration` runs while the slice is visible. |
| 3 | minor | `GUI_App/Slices/LiveModel/LiveModelViewModel.cs` (`PressKey`) | `RotorPositions` is published in slot order (fastest-first, straight from `Pipeline.Rotors`) while `KeyStroke.Before/After`, the scene rotor labels and `LabMachine.Positions` are all scene order (rotor I first). Two conventions coexist on the same screen; with no per-rotor labels the readout is ambiguous. | Publish `Machine.Positions` (scene order) or label the display; pick one convention. |
| 4 | nit | `GUI_App/Slices/LiveModel/LiveModelView.axaml.cs` (`_sceneFailed`) | Any scene-initialization failure permanently blocks scene creation for the life of that view instance — a *transient* renderer error is never retried on navigation back. The static `_capabilityUnavailable` cache only latches on genuine native-load failures, which is right. | Consider clearing `_sceneFailed` on `Unloaded` so re-navigation can retry non-native failures. |
| 5 | nit | `Tests/EnigmaNG.UI.Tests/DashboardConfigurationTests.cs:154`, `RailFlyoutTests.cs:102` | Nullable warnings CS8625 / CS8600 + CS8603 in test files (RailFlyout pair carried over from round 1 finding #8). | Null-guard the assignments. |
| 6 | nit | `GUI_App/Slices/LiveModel/LiveModelViewModel.cs` | File ends without a trailing newline (visible in the `03fc336` diff). | Add trailing newline. |

### Verified clean

- **Adapter correctness (focus 1)**: `LabMachine` golden vector `"AAAAA"→"BDZGO"` matches the
  oracle-verified model vectors (`SimulatorTests`, `VariantCatalogTests`). Rotor mapping is consistent
  everywhere: `BuildSimulator` lays scene I/II/III into slots 2/1/0, `Press` maps hop slot → scene rotor
  `2 − slot`, and `SceneOrder` reverses back. Disc-contact locals match the model exactly:
  `RotorStage.Forward` computes `index = Mod(input + (position − ring))`, and `LabMachine` reports
  `LocalInput = Mod(from + offset)` / `LocalOutput = Mod(to + offset)` with the same offset — the output
  side reconstructs the wiring contact. Nine-hop trace construction matches `MachineSimulator` (5 forward
  hops including reflector + 4 return hops); keyboard/lampboard are never traced so the adapter's
  `default:` throw is unreachable. `Configure` validates all inputs before mutating state
  (test-proven), and the decrypt round-trip test is green.
- **Lifecycle (focus 2)**: `Loaded` guards on `_scene is null && !_sceneFailed && !_capabilityUnavailable`
  (double-load safe); `Unloaded` disposes the TinyFFR loop **before** the scene; `MachineScene.Dispose` is
  idempotent (`_disposed` guard) and the constructor disposes partially-built state before rethrowing;
  `DataContextChanged` unsubscribes from the previous VM; the `KeyPicked` lambda is owned by the disposed
  scene, so no view leak. Rapid navigation away/back re-initializes cleanly.
- **Capability probe (focus 3)**: `IsNativeLoadFailure` covers `DllNotFoundException`,
  `EntryPointNotFoundException` and `PlatformNotSupportedException` through the inner-exception chain
  (depth ≤ 4); the static `_capabilityUnavailable` cache is only touched on the UI thread (Loaded path),
  so no race; fallback panel + reason text become visible, and non-native failures get a distinct
  `SceneStatus` message.
- **csproj wiring (focus 4, minus finding #1)**: OBJ `None` items carry both `CopyToOutputDirectory` and
  `CopyToPublishDirectory` = `PreserveNewest` (deliberately not AvaloniaResources); propagation into the
  test output via ProjectReference works as designed (verified present in the main tree's test `bin`).
  `Egodystonic.TinyFFR.Avalonia 1.0.0` is referenced directly without `ExcludeAssets`, natives riding the
  core package transitively — correct for the desktop host. Rename (`2b188a3`) is complete: `Enigmatic.slnx`
  points at `GUI_App/EnigmaNG.Desktop.csproj`, all six pubxml comment lines updated, UI.Tests
  ProjectReference updated, `USAGE.md` / `PER_OS_BUILD_PLAN.md` / `.github/copilot-instructions.md`
  updated; zero stale `GUI_App.csproj` references remain anywhere. AssemblyName/namespace intentionally
  unchanged.
- **Dark text (focus 6)**: no `#3D6B60`/`#2A5040` remains in `LiveModelView.axaml` at HEAD; Jordan's
  follow-up `a7de59a` lifted exactly the four flagged lines (46/68/76/84 → `#6E9C8E`) and also hardened
  the glyph-leniency env var into a `[ModuleInitializer]` (the static-constructor version raced test
  ordering — the smoke test would fail for anyone without his uncommitted fix).

### Housekeeping note

The UI suite was run in a temporary linked worktree (`scratch_avery_wt/`, first checkout attempt needed
`core.longpaths` due to long asset filenames under `.copilot/discussions/`). Per the owner rule the
worktree has been **deleted** (not moved to `temp\`): `git worktree list` shows only the main checkout,
`git worktree prune` run, and the directory no longer exists. Nothing under it was ever staged.

## 3. Bottom line

**One blocker**: the TinyFFR OBJ meshes are git-ignored and absent from the repository, so the committed
UI suite is red on any clean checkout/CI (proven at 51/52 in a fresh worktree). Route to Jordan — the fix
is a `.gitignore` negation plus force-adding 13 files under `GUI_App/Assets/Models/`. The adapter,
lifecycle, capability probe and rename are otherwise solid; findings #2–#3 are small LiveModel polish
items for Jordan, #4–#6 are nits.

---

*Working as Avery (Software Tester) on the Enigma-NG Squad.*

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
