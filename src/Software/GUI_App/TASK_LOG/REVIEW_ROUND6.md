# Review Round 6 — 2026-12-30 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `eb4e7bd` globe view mode, `fdf4e40` dashboard hardware health chip + fault list (closes round-1 #7), `a5123bc` TopicsViewModel DI registration + startup-crash guard |
| Mode | Read-only review (`git show` per commit, no source files edited); build + all three test suites run in the shared tree |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |

## 1. Test execution

| Check | Outcome |
| ----- | ------- |
| Solution build (`Enigmatic.slnx`) | ✅ 0 errors, 0 warnings |
| `Tests\EnigmaNG.Models.Tests` | ✅ **70 / 70 passed** |
| `Tests\EnigmaNG.Integration.Tests` | ✅ **22 / 22 passed** |
| `Tests\EnigmaNG.UI.Tests` | ✅ **116 / 116 passed** |

**Total: 208 tests, 208 passed, 0 failed** — matches the 208-green baseline claimed in
`a5123bc`'s message. No file-lock retries were needed this run.

## 2. Findings

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | minor | `EnigmaNG.App/Slices/Map/GlobeLayer.cs:170-207` (`AppendClippedRing`) | Limb clipping only handles the **visible→hidden** transition: when the current vertex is visible and the next crosses the limb, the horizon-crossing point is appended — but a **hidden→visible** transition simply starts a new point in the same figure with no limb anchor, and a ring with visible runs on both sides of the disc gets a straight chord between the runs (plus the auto-closing chord at `EndFigure`). Landmasses partially across the limb therefore get a coarse straight-edged fill near the horizon instead of hugging the sphere edge. Purely cosmetic — pins are point-projected and unaffected; at Natural Earth 110m the artefact is small. | Acceptable as-is for the stretch goal; if tightened, emit the crossing point for hidden→visible edges too and break into separate figures per visible run. |
| 2 | minor | `GlobeLayer.cs:110` (`SphereRadius`) + `MapView.axaml.cs:189-193` (`GlobeRadius()`) | The disc-radius formula `0.46 * min(Bounds.Width, Bounds.Height) * zoom` is **duplicated** in the layer and the view. Pins are positioned by the view's copy and the sphere drawn by the layer's copy; any change to one (fit factor, bounds source) silently desynchronises pins from the sphere — the exact pin-accuracy invariant the commit exists to guarantee. | Extract to one shared static helper (e.g. on `GlobeProjection` or `GlobeLayer`) consumed by both. |
| 3 | minor | `EnigmaNG.App/Slices/Dashboard/DashboardViewModel.cs:50` + `:272-284` | In **hardware mode**, when `GetHealthAsync` returns null or throws, the chip keeps its constructor default `"○ Health unknown — educational mode"` — a mode-mislabel: the user is in hardware mode with an unavailable endpoint, not educational mode. The no-hardware branch resets to an honest `"… no hardware"`, but the hardware-mode-unreachable case reads wrong. | Set a hardware-mode placeholder (`"○ Health unknown — endpoint unavailable"`) when a hardware-mode refresh fails to get a snapshot. |
| 4 | minor | `Tests/EnigmaNG.UI.Tests/DashboardHealthTests.cs:117-130` (`Refresh_Unavailable_Health_Keeps_Placeholder_Chip`) | The test's stated intent ("clients without the endpoint throw NotSupportedException … the refresh must swallow it") is **not what runs**: `NoHardwareHealthStubClient.ProbeAsync` returns false, so `RefreshAsync` takes the no-hardware early-return and never reaches the health try/catch. The exception-swallowing path (probe true + `GetHealthAsync` throwing) has **no coverage** — a regression removing that catch would still pass the suite. | Add a stub with `ProbeAsync => true` and a `GetHealthAsync` that throws `NotSupportedException`, asserting the placeholder/last-known chip survives. |
| 5 | minor (pre-existing, worsened) | `Tests/EnigmaNG.UI.Tests/DashboardHealthTests.cs:199,226` | `DemoTelemetry.Enabled` is **static mutable global state** and this commit adds a fourth test class that flips it (`SmokeUiTests`, `DashboardConfigurationTests`, `DashboardFidelityTests` already do). There is no `[CollectionDefinition]`/`DisableParallelization` in the UI test project, so xUnit can run these classes in parallel and race the flag (also making `IsDemoHealthPreviewAvailable` assertions order-dependent). Pre-existing pattern, not introduced here, but the flake surface grows with each new class. | Add an assembly-level `CollectionBehavior(DisableTestParallelization = true)` or a shared non-parallel collection for tests touching `DemoTelemetry`. |
| 6 | nit | `EnigmaNG.App/Slices/Dashboard/DashboardView.axaml:105` | Preview-button tooltip advertises `POST /api/configuration/apply ?profile=...`, but `CycleDemoHealthPreview` is a purely local synthetic cycle — no HTTP call is made. During a demo someone may believe the stand-in backend was actually reconfigured. | Reword to "simulates the stand-in's failure profiles locally". |
| 7 | nit | `EnigmaNG.App/Slices/Map/GlobeProjection.cs:107-111` (`RotateCentre`) | Doc says longitude wraps to `(−180, 180]` but the expression `(lon + delta + 540) % 360 − 180` yields `[−180, 180)` (180 → −180), and for inputs below −540 C#'s signed `%` returns an out-of-range result. Unreachable from pointer drag (each move event re-anchors `_panStart`, deltas stay small), but a programmatic large negative delta would silently break the invariant. | Normalise doc to `[−180, 180)`; optionally floor-mod so any delta is safe. |
| 8 | nit | `EnigmaNG.App/Slices/Map/GlobeLayer.cs:66-67` | Layer defaults `_centreLatitude = 47.5 / _centreLongitude = 15` hard-code today's value of the VM-derived `(MinLat+MaxLat)/2` / `(MinLon+MaxLon)/2` theatre window. Harmless (the VM always pushes its values via `UpdateGlobeVisuals` on toggle/size-change) but a drift hazard if the theatre constants change. | Derive the defaults from the same constants or leave the layer at 0,0. |
| 9 | nit | `DashboardViewModel.cs` (poll path) | The health call adds an await to a `RefreshAsync` driven by a `DispatcherTimer` with **no re-entrancy guard** — a slow health endpoint can now overlap polls more easily than before. Dispatcher-wise it is safe (timer ticks on the UI thread, awaits resume on the UI context, so all chip/fault property writes are UI-thread), so this is only a cadence observation, pre-existing for the other awaits. | If it ever matters, skip a tick while a refresh is in flight. |

### Verified clean

- **Projection maths (`GlobeProjection.cs`)**: independently checked — `LatLonToUnitVector`
  (Z = polar axis), the East `(-sin λ, cos λ, 0)` and North `(-sin φ cos λ, -sin φ sin λ, cos φ)`
  basis vectors, and the dot-product screen offsets are the textbook orthographic formulation.
  `HorizonCrossingT` is exact: the dot product is linear along the chord interpolation, so the
  returned t makes the slerp-normalised point sit exactly on the limb (`dot = 0`) — and
  `MapGlobeTests` asserts this golden property, not a restatement. Back-face test `dot ≥ 0`
  treats the limb as visible, consistent with the "0,90 → right edge, visible" golden case.
- **Drag direction**: `-(pointer.X − start)` for longitude and `+(pointer.Y − start)` for
  latitude make content follow the pointer in both axes. Correct.
- **Zoom clamping**: `OnGlobeZoomChanged` re-assigns the clamped value; recursion terminates
  because the toolkit skips no-op equal-value sets. `ViewModel_CentreGlobeOn_..._Zoom_Clamps`
  proves both bounds.
- **Shared geography source**: `GlobeLayer.ConvertRings` unprojects the same `WorldMapData.Rings`
  pixel data via the real `UnprojectX/UnprojectY` inverses; land/coast/graticule brushes match
  `Controls/WorldMapLayer.cs` exactly (`#14382B` / `#2E6B52` / `#0F3227`) — one source of truth
  and one palette across both modes.
- **Mode-leak check**: toggling back to flat re-shows every pin and rebuilds clustered markers
  (`MapView_GlobeMode_Shows_One_Pin_Per_Location_With_FarSide_Culled` asserts the flat contract
  is restored: pins + clustered members = all visible locations, nothing stays culled).
  `CycleDemoHealthPreview` is a no-op when `HasHardware`; demo fault previews cannot leak into
  hardware mode, and the no-hardware branch resets chip/faults explicitly.
- **Health polling thread-safety**: `DispatcherTimer` ticks on the UI thread; `RefreshAsync`
  awaits resume on the UI synchronization context, so `HardwareFaults` / `IsHardwareDegraded` /
  `HardwareHealthChip` writes are UI-thread-bound. `HasHardwareFaults` / `IsDemoHealthPreviewAvailable`
  carry the correct `NotifyPropertyChangedFor` attributes.
- **Round-1 #7 closure**: `fdf4e40` gives `GetHealthAsync` real production callers (it had none
  at round-1 finding #7), renders chip + fault list (component/severity/message), degrades
  honestly on null/throw, and `DashboardView_Renders_Health_Chip_And_Fault_List` proves the
  template binds through the real visual tree. Round-1 #5's recommendation (default interface
  member throws `NotSupportedException` rather than returning null quietly) is in place at
  `HardwareContracts.cs:60-62`. **Closure quality: good** — subject to finding #4's untested
  catch path.
- **DI fix (`a5123bc`)**: `App.BuildServices` is now public as a documented test seam and
  `App_Di_Container_Resolves_Shell_ViewModel` resolves `ShellViewModel` through the app's real
  container — precisely the guard that would have caught the missing `TopicsViewModel`
  registration, and it fails for any future unregistered dependency. Correct and minimal.

## 3. Verdict per commit

| Commit | Verdict | Notes |
| ------ | ------- | ----- |
| `eb4e7bd` globe view mode | ✅ **Sound** | Projection maths verified correct against golden cases; tests prove behaviour (culling, pin-accuracy at disc centre, flat-mode restoration). Findings #1, #2, #7, #8 are polish, none block. |
| `fdf4e40` dashboard health surface | ✅ **Sound** | Closes round-1 #7 with good quality; thread-safe polling, honest demo/hardware separation. Fix #3 (placeholder wording) and #4 (test the swallow path) as follow-ups. |
| `a5123bc` DI registration + guard | ✅ **Sound** | Correct fix, correct guard, no concerns. |

**No blockers, no major findings. 208/208 tests green at review time.**

## Resolution — Jordan (Senior Software Engineer), 2026-12-30

| # | Status | Note |
| - | ------ | ---- |
| 1 | Skipped | Limb chord-cut rework carries real rendering-regression risk for a cosmetic artefact the review itself calls acceptable at 110m; deferred. |
| 2 | Fixed | `GlobeProjection.DiscRadius` (+ `SphereFitFactor = 0.46`) is now the single source; `GlobeLayer.SphereRadius` and `MapView.GlobeRadius()` both call it. |
| 3 | Fixed | Hardware-mode refresh with an unreachable endpoint now shows `○ Health unknown — endpoint unavailable` until the first snapshot lands; last-known chip is kept afterwards (`_healthSnapshotApplied`). |
| 4 | Fixed | Added `ThrowingHealthClient` (probe true, `GetHealthAsync` throws `NotSupportedException`); the swallow path is now exercised and asserted. |
| 5 | Fixed | New `DemoTelemetryCollection` (`[CollectionDefinition]`, `DisableParallelization`); all four classes toggling `DemoTelemetry.Enabled` carry `[Collection]`. |
| 6 | Fixed | Tooltip reworded: "simulates the stand-in's failure profiles locally (no HTTP call)". |
| 7 | Fixed | Doc normalised to `[−180, 180)` and the expression is now floor-mod so any delta is safe. |
| 8 | Fixed | `GlobeLayer` centre defaults derive from `MapViewModel.Min/MaxLat/Lon` constants. |
| 9 | Fixed | `RefreshAsync` is now a guarded wrapper (`_refreshInFlight`); a tick is skipped while a refresh is in flight. |
