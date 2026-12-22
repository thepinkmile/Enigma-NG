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

## Suspected cause / next steps

- Mutant DLL injection is logged into all three test `bin` folders, yet every mutant
  "survives" — the VSTest host may be loading the pre-mutation assembly, or Stryker
  5.2 may not fully support .NET 11 (`net11.0`, SDK 11.0.101) mutant orchestration.
- Next attempts:
  1. Re-run with `--concurrency 1 -V debug` and inspect a single mutant's runner log.
  2. Try Stryker on `net10.0` target if a multi-target is introduced.
  3. Check Stryker issue tracker for `net11.0` / xunit.v3 VSTest support.

HTML reports are written to `src/Software/GUI_App/StrykerOutput/<timestamp>/reports/`
(git-ignored; regenerate on demand).
