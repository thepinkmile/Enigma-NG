# Review Round — 2026-12-23 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | Commits `a6ac6ac`, `df2b0a4`, `254ef5b`, `288f0a9`, `4117d9e`, `9e33df7` on `feature/ai-app-gen` (since `71e44d7`) |
| Mode | Read-only review + test execution; no source files edited |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |
| Date | 2026-12-23 |

## 1. Test execution

| Suite | Result | Notes |
| ----- | ------ | ----- |
| `Tests\EnigmaNG.Models.Tests` | **70 / 70 passed** (0 failed, 0 skipped) | Clean build, 132 ms |
| `Tests\EnigmaNG.Integration.Tests` | **22 / 22 passed** (0 failed, 0 skipped) | Clean build, 443 ms |
| `Tests\EnigmaNG.UI.Tests` | **50 / 50 passed** (0 failed, 0 skipped) | ⚠️ Built and ran despite Jordan's uncommitted WIP being in the tree (Visualization/, LiveModel, csproj, `MachineViewport3D.cs` deletion). Results reflect the WIP tree, not pure HEAD; treat as indicative only. 2 nullable warnings: `RailFlyoutTests.cs(102,9)` CS8600 + CS8603 (file is also modified in the WIP tree — may already be addressed by Jordan). |

**Total: 142 tests executed, 142 passed, 0 failed.**

## 2. Findings

Severity: blocker / major / minor / nit. No blockers found in committed files.

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | minor | `GUI_App/Slices/Map/MapView.axaml:58, 73, 104` | Dark-theme readability sweep (`254ef5b`) missed this file: three `Foreground="#3D6B60"` labels at FontSize 9–10 on `#001A12`/`#002B22` panels. Contrast ≈ 3.0:1 — below WCAG AA 4.5:1 for small text, exactly the class of complaint the sweep targeted. | Lift to `#6E9C8E` (the colour the sweep standardised on), or larger where space-constrained. |
| 2 | minor | `GUI_App/Slices/LiveModel/LiveModelView.axaml:46, 68, 76, 84` (HEAD) | Four more `Foreground="#3D6B60"` at FontSize 10–11, same miss as #1. **File is actively edited by Jordan (WIP)** — do not touch; flag for Jordan's next commit. | Same as #1; coordinate with Jordan. |
| 3 | nit | `GUI_App/App.axaml:17` | `TextBox PlaceholderForeground="#3D6B60"` retains the pre-sweep dim colour. Placeholders are intentionally lower-emphasis, but they sit below the bar the sweep set (`#6E9C8E`). | Consider `#6E9C8E` at reduced opacity, or leave as intentional. |
| 4 | nit | `GUI_App/Controls/StageChain.cs:94, 105, 118` | Code-behind brushes not covered by the XAML sweep: connector pen/arrowheads `#3D6B60`, and default stage-kind fill `#37474F` (very dark blue-grey on dark panels). Decorative rather than text, so lower risk, but the `#37474F` block fill may read as an empty/blank stage. | Lift arrow/pen to `#6E9C8E`; consider a brighter default fill. |
| 5 | minor | `GUI_App/Slices/Hardware/HardwareContracts.cs:36-58` | `IHardwareClient` default members `ApplyConfigurationAsync` → `false` and `GetHealthAsync` → `null` make a *forgotten override* indistinguishable from a genuine device rejection/unreachable response. Intentional (documented) so stubs compile, but it can silently mask a missing implementation in any new client. | Prefer defaults that throw `NotSupportedException`, or enforce implementation via an abstract base class; keep the quiet defaults only for test stubs. |
| 6 | nit | `GUI_App/Slices/Hardware/HardwareApiClient.cs:94-95` | `GetHealthAsync` doc says "Null when the API is unreachable or unsupported", but `GetFromJsonAsync` throws `HttpRequestException` on unreachable; only *unsupported* (non-2xx with empty body) yields null. Callers must try/catch for the documented contract to hold. | Wrap in try/catch returning null, or correct the doc comment. |
| 7 | minor (observation) | `GUI_App/Slices/Dashboard/DashboardViewModel.cs` | `GetHealthAsync`/`IdentifyComponentsAsync` have **no production callers** — `/api/hardware/identify` and `/api/hardware/health` are exercised only by integration tests. The dashboard shows `ActiveConfiguration` but no fault/health surface, so simulated failure profiles are invisible in the GUI. | If fault display is planned, wire health into the dashboard; otherwise record as deliberate API-first scoping. |
| 8 | nit | `Tests/EnigmaNG.UI.Tests/RailFlyoutTests.cs:102` | CS8600/CS8603 nullable warnings during build (may be WIP-only; file modified in tree). | Null-guard the assignment if still present at commit time. |

### Verified clean (no action)

- **Map projection (`df2b0a4`)**: `WorldMapData.ProjectX/ProjectY` constants (2048×1024, 360°/180°) are exact
  inverses of `UnprojectX/UnprojectY`; `WorldMapLayer` graticule and `MapViewModel.WorldX/WorldY` both delegate
  to the same functions, so coastlines and pins cannot drift. No hardcoded geographic pixel positions remain in
  `MapView.axaml.cs` — pin/label offsets (±11/±60 px etc.) are constant-size screen-space UI chrome, not geography.
- **Enclave/hole fill**: one `StreamGeometry` per landmass with `FillRule.EvenOdd` correctly renders Natural Earth
  interior rings (e.g. Lesotho) as holes; separate landmasses render independently, so no unintended subtraction.
  Scanned all embedded rings for antimeridian crossings: none above 84°S latitude (the Antarctica base-edge wrap
  is along the invisible bottom edge — harmless).
- **Hardware apply endpoint (`a6ac6ac`)**: `ApplyConfiguration` validates the JSON definition **before** switching
  profile or mutating stored state, so a rejected payload (invalid JSON → 400, unknown profile → 400 via
  `ArgumentException`) leaves state untouched. Canonical re-serialisation on store is consistent. Fault-profile
  inventories are pure functions of the profile string (deterministic). "Incompatible config" is deliberately not
  an apply-time rejection — it surfaces as faults from `/api/hardware/health`; that separation is sound but see
  finding #7 (no GUI consumer).
- **Content (`4117d9e`)**: `src/Data/index.md` counts are correct — 36 profile files = "Profiles (36 files)",
  6 topic files = 6 Topic Studies rows, Strachey row present. Spot-checked `hebern-lineage-and-esa.md` and
  `enigma-in-operational-use.md` (plus `bletchley-park-and-gccs.md`): every doc ends with a source list carrying
  URLs and licence notes (CC BY-SA Wikipedia, "(copyright; cited)" books, public-domain patent); Mammoth/Biggram
  treatment is hedged as promised. Verified link targets exist (`hebern-rotor-1921.md`, `edward-hebern.md`,
  `sigaba.md`, both referenced images). `markdownlint` exit 0 on topics, Strachey profile, and index.
- **Docs (`288f0a9`, `9e33df7`)**: plan-only; `9e33df7` honestly records that TinyFFR 1.1.0/1.2.0 native gaps persist and mandates graceful 2D fallback — no code impact.

## 3. Bottom line

No blockers. All three runnable suites are green (142/142, with the UI suite caveated for WIP). The two minor
actionable items for the sweep owner are the leftover `#3D6B60` text in `MapView.axaml` (finding #1) and
`LiveModelView.axaml` (finding #2, Jordan's file); the hardware-API items (#5–#7) are design nits worth a
follow-up ticket rather than fixes in this round.

---

*Working as Avery (Software Tester) on the Enigma-NG Squad.*

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
