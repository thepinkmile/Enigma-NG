# Review Round 3 — 2026-12-24 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `11883d6` shell nav grouping, `dc2147f` dashboard fidelity, `45892bb` timeline fidelity, `bda5736` map theatre categories; light touch on `960cec8` (verified in clean-checkout round) and `bf3ab08` (LiveModel minors) |
| Mode | Read-only review + test execution; no source files edited |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |
| Date | 2026-12-24 |

## 1. Test execution

| Suite | Result | Notes |
| ----- | ------ | ----- |
| `Tests\EnigmaNG.Models.Tests` | **70 / 70 passed** | 138 ms |
| `Tests\EnigmaNG.Integration.Tests` | **22 / 22 passed** | 805 ms |
| `Tests\EnigmaNG.UI.Tests` | **80 / 80 passed** | 3 s. Run on the shared tree, which carries Jamie's uncommitted Content/ WIP (profiles.json edit, new topics.json/Topics slice, ProfilesLibraryTests edit) — no interference observed; the WIP compiled and every test, including ProfilesLibraryTests, passed. |

**Total: 172 tests across three suites, 172 passed, 0 failed.** UI count is up from 75 (clean-checkout
round) — the fidelity commits added RailFlyout/Dashboard/Timeline/Map coverage.

### Verdict per focus area

| # | Focus area | Verdict |
| - | ---------- | ------- |
| 1 | Shell nav grouping | ✅ Correct |
| 2 | Dashboard fidelity | ✅ Correct |
| 3 | Timeline fidelity | ✅ Correct |
| 4 | Map theatre categories | ✅ Correct |
| 5 | Test suites | ✅ 172/172 green (WIP caveat above) |
| 6 | Build-warning cleanup list | ✅ Listed precisely in §2 |

## 2. Build warnings for the test authors' cleanup round (do-not-fix list)

Current tree build (8 warnings; the round-2 `RailFlyoutTests.cs(102,9)` CS8600/CS8603 pair and the
`DashboardConfigurationTests.cs(154,76)` CS8625 are **resolved** — fixed in `bf3ab08`):

| File | Line:Col | Warning |
| ---- | -------- | ------- |
| `Tests/EnigmaNG.UI.Tests/DashboardFidelityTests.cs` | 203:76 | CS8625 — cannot convert null literal to non-nullable reference type |
| `Tests/EnigmaNG.UI.Tests/DashboardFidelityTests.cs` | 136:9 | xUnit2013 — use `Assert.Single` instead of `Assert.Equal` on collection size |
| `Tests/EnigmaNG.UI.Tests/TimelineFidelityTests.cs` | 164:56 | CS8600 + CS8602 — null literal into non-nullable / possible null dereference |
| `Tests/EnigmaNG.UI.Tests/TimelineFidelityTests.cs` | 173:58 | CS8600 + CS8602 — same pattern |
| `Tests/EnigmaNG.UI.Tests/TimelineFidelityTests.cs` | 182:59 | CS8600 + CS8602 — same pattern |

Non-warning nit for the same pass: `ThermalWarmBrushConverter.cs`, `TheatreToBrushConverter.cs`,
`ShellViewModel.cs` and `MainWindow.axaml.cs` all end without a trailing newline.

## 3. Focus-area detail

### 1. Shell nav (`11883d6`) — ✅

- `Navigate` expands the wireframe section per slice: Configuration/History/LiveModel → Hardware;
  Timeline/Map/Profiles/Configurations → Educational. No-Hardware reachability preserved: only
  `SliceId.Configuration` is blocked in No-Hardware mode; History and Live Model stay openable, and
  `HardwareSubNavVisible` no longer gates on hardware so the section itself opens.
- Saved-config handoff: `OpenSavedConfiguration` guards on `IsHardwareNavEnabled` and a non-null
  `Definition`, then `LoadDefinition` + navigate — identical to the Configurations-slice
  `SetCurrentAction` flow, so every loadable machine works through both entry points; non-loadable
  machines are listed with `CanOpen=false` (disabled button + explanatory tooltip) per the wireframe.
- Flyout and expanded sub-nav lists match exactly: Hardware = History, Configuration (gated),
  Custom... (gated), Live Model, saved-config list; Educational = Timeline, Map, Profiles,
  Configurations. `RailFlyoutTests` (+167 lines) covers grouping, gating and the saved-config flow.

### 2. Dashboard (`dc2147f`) — ✅

- JTAG rows: `IdentifyComponentsAsync` is wrapped in try/catch, so the round-1 loud
  `NotSupportedException` default lands on the honest "—" placeholder — no crash path.
- Two-column split: `ActivityEntries` is a get-only `ObservableCollection` mutated in place
  (Clear/Add/Insert/RemoveAt), so the `CollectionChanged` subscription can never go stale;
  `RebuildActivityColumns` re-splits on every change and always ends in a consistent state.
- Thermal chip: WARM at CPU ≥ 60 °C or eFuse ≥ 55 °C (matches the stated envelope thresholds);
  demo path labels its synthetic values "(demo)".
- PoE fallback: honest "48V nominal — no PoE telemetry sensor" when no sensor matches; demo
  synthesises a sine-drifted readout.

### 3. Timeline (`45892bb`) — ✅

- Chip filters ↔ ruler visibility: the three ToggleButton chips bind two-way to `ShowGerman` /
  `ShowAsiaPacific` / `ShowAllied`; the ruler tracks bind `IsVisible` to the same flags — chip and
  ruler cannot disagree. "◇ All" calls `ShowAllTheatres()`.
- Zoom-level dots: `ZoomLevelIndex` is a log-scale mapping of `PixelsPerYear` clamped to
  [0, ZoomDotCount−1] — monotonic in zoom by construction; `BuildZoomDots` runs inside `Rebuild`,
  which fires on `PixelsPerYear`/`Selected` changes and track size changes, so the indicator stays
  in sync.
- Right-pane selection binds `Selected.*` and `Rebuild` on selection change keeps marker highlight
  in sync; "Full range" reset (`OnZoomReset`) preserved with tooltip.
- Marker tiers: plain dots < 24 px/yr, + year/stem at ≥ 24, + title at ≥ 60 — consistent with the
  wireframe legend and covered by `TimelineFidelityTests`.

### 4. Map theatre categories (`bda5736`) — ✅

- `TheatreFilter` drives `VisibleLocations` with the selection-fallback preserved and
  `VisibleLocationCount` notified for the footer count; `MapView` rebuilds pins on
  `TheatreFilter` changes.
- New pins project through the untouched `WorldMapData` functions: Tokyo 35.68/139.69, Midway
  28.20/−177.38 (near the antimeridian — data is split there, no crossing artifact), Bern
  46.95/7.44, Madrid 40.42/−3.70; all in-range and sanity-covered by the new projection-range test.
- Legend matches the chips (German/Allied/Asia-Pacific/Other + Selected-as-legend-only); pin fills
  via `TheatreColors` mirror the legend colours. `AllianceToBrushConverter` removal left **no dead
  references** — the only remaining `AllianceFilter` mention in the repo is the historical audit
  doc (`WIREFRAME_FIDELITY_AUDIT.md`), which is a record, not code.

### Light touch (`960cec8`, `bf3ab08`)

- `960cec8` already verified end-to-end in the 2026-12-24 clean-checkout round (13/13 OBJs,
  signature test green).
- `bf3ab08` addresses round-2 findings #2/#3/#4: `RotorPositions` now publishes
  `_machine.Positions` (scene order, consistent with `KeyStroke.Before/After`), `_sceneFailed`
  clears on Unloaded so transient failures retry on re-navigation, and the test-file null nits are
  gone. Verified in the current build/test run.

## 4. Findings

No blockers, no majors. Nits only — none block merge, all optional:

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | nit | `GUI_App/Shell/ShellViewModel.cs:274-283` vs `:159-166` | `OpenSavedConfiguration` re-implements the `SetCurrentAction` handoff body instead of invoking it — future changes to the handoff (e.g. closing flyouts, marking current) would need two edits. | Call `SetCurrentAction(item.Config)` (guarded) or extract one shared method. |
| 2 | nit | `GUI_App/Shell/ShellViewModel.cs:153` | `SavedConfigurations` is a one-shot constructor snapshot. Fine today because `ConfigurationsViewModel.Configurations` is a static `Build()` catalog — but a future "save configuration" feature would not appear in the rail. | Re-derive on demand or subscribe if saving lands. |
| 3 | nit | `GUI_App/Slices/Dashboard/DashboardViewModel.cs` (PoE match) | `t.Rail.Contains("48")` could match an unrelated rail whose name contains "48". | Match an explicit sensor id / rail allow-list once the real PoE sensor naming exists. |
| 4 | nit | `GUI_App/Slices/Map/MapView.axaml.cs` (`TheatreColors`) | Asia/Pacific unselected stroke `#E65100` is identical to `SelectedStroke`, so a selected Pacific pin and an unselected one share the outline colour (fill still differs). | Pick a distinct stroke for AsiaPacific. |
| 5 | nit | see §2 | Trailing-newline nits in four touched files. | Add trailing newlines in the warning-cleanup pass. |

## 5. Bottom line

All four fidelity commits are sound: **172/172 tests green**, every focus area verified correct, the
round-2 warning list is down to 8 (all in the two new fidelity test files, itemised in §2), and the
only findings are five nits. No fixes required this round.

---

*Working as Avery (Software Tester) on the Enigma-NG Squad.*

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
