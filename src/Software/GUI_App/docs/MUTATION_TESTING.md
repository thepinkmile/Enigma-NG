# Mutation testing baseline (Stryker)

> **Status:** baseline attempt recorded 2026-12-22 (autonomous week task).
> **Tool:** `dotnet-stryker` 5.2.0, installed portably to `%TEMP%\stryker`
> (owner-waived NuGet tooling; no global install, no environment changes).

## What is in place

- `src/Software/GUI_App/stryker-config.json` — solution-context config mutating
  `EnigmaNG.Models` (`**/*.cs`), coverage analysis off.
- `Tests/EnigmaNG.Models.Tests` migrated from the MTP-only runner
  (`xunit.v3.mtp-v2`, exe) to the VSTest-compatible runner
  (`Microsoft.NET.Test.Sdk` + `xunit.v3` + `xunit.runner.visualstudio` +
  `coverlet.collector`), matching `EnigmaNG.UI.Tests`. All 57 tests pass via
  `dotnet test` after the migration.
- Run command (from `src/Software/GUI_App`):
  `& "$env:TEMP\stryker\dotnet-stryker.exe" -f stryker-config.json`

## Baseline result (2026-12-22)

- 715 mutants created; 89 compile-error, 67 ignored (block-already-covered),
  559 tested.
- **Score: 0% — 559/559 survived.** This result is *not* credible as a test-quality
  signal (see below) and is recorded as the harness baseline.

## Sanity check (manual)

A deliberate mutation of `RotorStage.cs` (`_position - _ringSetting` → `_position`)
was applied directly and `dotnet test` **failed 2 tests** (`RotorStageTests`), then
the file was reverted. The test suite therefore does kill realistic mutations; the
0% score reflects a Stryker harness problem, not weak tests.

Further manual stopgap probes (2026-12-23), each applied, tested and reverted:

| Mutant | File | Tests failed |
| --- | --- | --- |
| `rotors[slot - 1]` → `rotors[slot]` (turnover neighbour) | `Stepping.cs` | 3 (`Middle_Steps_When_Fast_Is_At_Turnover`, `Middle_Rotor_Anomaly_*`) |
| `values[i] = v` → `values[i] = (v + 1) % len` (wiring parse off-by-one) | `Wiring.cs` | 26 of 70 model tests |
| `StepDelta(rotor.Position)` → `StepDelta(rotor.Position + 1)` (A-007 pre-step off-by-one) | `Stepping.cs` | 1 (`PerPosition_Step_Profile_Overrides_Uniform_Direction_And_Magnitude`) |

Both mutants were killed, confirming the stepping and wiring contracts are covered by
assertions that fail on realistic regressions.

## Suspected cause / next steps

- Mutant DLL injection is logged into all three test `bin` folders, yet every mutant
  "survives" — the VSTest host may be loading the pre-mutation assembly, or Stryker
  5.2 may not fully support .NET 11 (`net11.0`, SDK 11.0.101) mutant orchestration.
- **Follow-up probe (2026-12-23):** a focused run mutating only `MachineSimulator.cs`
  at concurrency 1 still reported 88 tests found (all three suites) and 0 kills out of
  50 mutants — the anomaly is harness-level (mutated assembly not effective at test
  time), not scope- or concurrency-related.
- Next attempts:
  1. Try Stryker on a `net10.0` target if a multi-target is introduced.
  2. Check Stryker issue tracker for `net11.0` / xunit.v3 VSTest support.
  3. As a stopgap, run targeted manual mutations in CI-style scripts (the RotorStage
     probe above is the template).

HTML reports are written to `src/Software/GUI_App/StrykerOutput/<timestamp>/reports/`
(git-ignored; regenerate on demand).
