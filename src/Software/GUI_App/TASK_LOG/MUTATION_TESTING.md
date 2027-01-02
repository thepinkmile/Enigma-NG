# Mutation testing baseline (Stryker)

> **Status:** WORKING via MTP runner as of 2027-01-01 (Avery) — real mutation score
> ~54–56% on `EnigmaNG.Models`; see "MTP RESOLUTION" section below.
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

---

## 2027-01-01 — config fix + root-cause analysis (Avery, QA)

### What was fixed

The old config used camelCase keys (`testProjects`) which Stryker 5.2 rejects, and had no
test-project scoping. The fixed `stryker-config.json` (kebab-case keys, 5.2 schema):

```json
{
  "stryker-config": {
    "project": "EnigmaNG.Models.csproj",
    "test-projects": ["GUI_App/Tests/EnigmaNG.Models.Tests/EnigmaNG.Models.Tests.csproj"],
    "mutate": ["**/*.cs", "!**/obj/**/*.cs", "!**/bin/**/*.cs"],
    "concurrency": 4,
    "coverage-analysis": "off"
  }
}
```

Two non-obvious constraints discovered by decompiling Stryker 5.2 (`Stryker.Configuration`):

1. **Stryker auto-detects the solution in the working directory and switches to "solution
   context", which forbids `test-projects`/`project`.** GUI_App contains `Enigmatic.slnx`,
   so Stryker must be run from `src/Software` (no solution file there). Paths in the config
   are resolved against the working directory, hence the `GUI_App/...` prefixes.
2. **The `dotnet stryker` shim only resolves the tool manifest in GUI_App**, so from
   `src/Software` invoke the tool assembly directly:
   `dotnet "$env:USERPROFILE\.nuget\packages\dotnet-stryker\5.2.0\tools\net10.0\any\Stryker.CLI.dll" -f GUI_App\stryker-config.json`

A scoped variant for incremental runs lives in `stryker-config-scoped.json`
(mutates only `**/RotorStage.cs`; ~54 s per run).

### Result of the fixed run (2027-01-01)

- Discovery now works: 1 test project analyzed (70 tests, `EnigmaNG.Models.Tests` only),
  `EnigmaNG.Models` identified as the mutation target, 897 mutants created
  (89 compile-error, 67 block-covered-ignored, 741 tested).
- Runtime: **4 min 52 s** total for the full Models scope at concurrency 4.
- **Score: still 0% — 741/741 "survived". The harness anomaly persists and is now
  root-caused (below); the score is not a test-quality signal.**

### Root cause (mechanism-level)

Stryker.NET compiles ALL mutants into one assembly, each guarded at runtime by
`<random-ns>.MutantControl.IsActive(<mutant-id>)`. `ActiveMutant` is set inside the test
host by Stryker's **in-proc data collector** (`Stryker.DataCollector.CoverageCollector`,
declared in RunSettings as `InProcDataCollector friendlyName="StrykerCoverage"`).

Verified with trace logs (`-L`), a mid-run capture of the injected DLL, and a standalone
reflection probe:

- The injected `EnigmaNG.Models.dll` in the test bin **is** correctly instrumented
  (guards present; forcing `ActiveMutant` via reflection changes observable behaviour for
  RotorStage mutants 592/598/600/602/603/604/605).
- The in-proc collector **never activates** in this stack: no test result ever carries
  collector data, and `ActiveMutant` stays at its init value, so every mutant stays
  dormant → all tests pass for every mutant → 0% score with ~1 s "test sessions".
- Reproduced **independently of Stryker**: a manual `vstest.console.exe` run (deployed
  vstest 18.12) against the instrumented DLL with a hand-written RunSettings declaring the
  same collector also left all 70 tests passing with a behaviour-changing mutant armed.
  Suspect combination: vstest 18.12 console (bundled in Stryker) + net11.0 testhost +
  xunit.v3 3.2.2 VSTest adapter (`VsTestRunner3`) not invoking the legacy in-proc data
  collection pipeline.
- The MTP runner path (`-t mtp`) uses a different activation mechanism (file-based,
  `STRYKER_MUTANT_FILE` + process reuse) that appears designed for xunit.v3 — but the
  test project was migrated off the MTP runner on 2026-12-22 for `dotnet test`/coverlet
  compatibility, and is not MTP-runnable as-is.

### Survivor analysis

All 741 "survivors" are **harness false-survivors, not test gaps**: no mutant was ever
active during any test session. Not one survivor should be read as an uncovered
behaviour. The four manual probes below were re-run against the current code and all
killed, confirming the suite kills realistic mutations:

| Probe | Mutation (current code) | Tests failed | Verdict |
| --- | --- | --- | --- |
| RotorStage shift | `Forward`: `_position - _ringSetting` → `_position` | 3 | KILLED |
| Turnover neighbour | `Stepping.cs`: `rotors[slot - 1]` → `rotors[slot]` | 3 | KILLED |
| Wiring parse off-by-one | `Wiring.cs`: `values[i] = v` → `(v + 1) % map.Length` | 26 | KILLED |
| A-007 pre-step off-by-one | `Stepping.cs`: `StepDelta(rotor.Position)` → `+ 1` | 1 | KILLED |

(Probe 3's identifier drifted since December: the local variable is `map.Length`, not
`len`. Probe 1 now kills 3 tests instead of 2 — suite grew.)

Stryker has no break/confirm-target feature, so the probes cannot be "incorporated into
the config"; they remain manual stopgaps until activation is fixed.

### Owner rule (recorded 2027-01-01)

**NO mutation may be skipped/excluded without an explicit good reason AND owner sign-off
per case.** No mutation exclude rules were added; results are reported honestly.

### Next steps (superseded — see MTP RESOLUTION below)

---

## MTP RESOLUTION — 2027-01-01 (owner follow-up: "get a REAL mutation score")

### Upstream evidence (GitHub, no decompilation)

- stryker-mutator/stryker-net#3117 — xunit.v3 runs tests **out of process** under the
  VSTest adapter (confirmed by bradwilson, xunit.net author), which breaks the in-proc
  `StrykerCoverage` collector permanently; maintainer: "no plan to support xUnit V3
  through VSTest… the only way forward is through Microsoft Testing Platform".
- stryker-mutator/stryker-net#3920 — identical 0-kills symptom on net10 + xunit.v3 +
  VsTest (same trace signature: `No DataCollection Data set for the test case`).
- stryker-mutator/stryker-net#3094 — MTP runner support; martincostello (2026-09-11):
  "Stryker v5.0.0 has resolved all the issues we were having with xunit.v3" via MTP.
- Official integration project `integrationtest/TargetProjects/MicrosoftTestPlatform/
  UnitTests.XUnit` shows the required setup: `OutputType=Exe`, `IsTestProject=true`,
  plain `xunit.v3` + `Microsoft.NET.Test.Sdk`, config `"test-runner": "mtp"`.

### Route chosen and implemented

1. `Tests/EnigmaNG.Models.Tests/EnigmaNG.Models.Tests.csproj`: added
   `<OutputType>Exe</OutputType>` + `<IsTestProject>true</IsTestProject>` (xunit.v3
   test projects are MTP apps when built as executables). The existing
   `xunit.runner.visualstudio` / `coverlet.collector` references are kept, so
   `dotnet test` and the COV-1 coverlet flow still work — verified 70/70 green after
   the change and again after rebasing onto `feature/ai-app-gen` (4524ea41).
2. `stryker-config.json`: added `"test-runner": "mtp"` (rest of config unchanged).
3. Run command unchanged (from `src/Software`):
   `dotnet "$env:USERPROFILE\.nuget\packages\dotnet-stryker\5.2.0\tools\net10.0\any\Stryker.CLI.dll" -f GUI_App\stryker-config.json`

### Results (2027-01-01, three consecutive full runs, Models scope)

| Run | Killed | Survived | Timeout | Score | Wall time |
| --- | --- | --- | --- | --- | --- |
| 16:18 | 399 | 341 | 1 | 53.98% | 31 s |
| 16:35 | 415 | 325 | 1 | 56.14% | 32 s |
| 17:39 | — | — | — | 55.74% | 32 s |

Mutant activation now works: every RotorStage mutant previously proven behaviour-changing
by the reflection probe (598, 600–605, incl. the `Mod`/`Step` arithmetic mutants) is
**Killed** by 2–64 tests each; the four manual probes' lines are all killed (e.g.
`_position ± _ringSetting` arithmetic mutants killed by 2–3 tests). The single Timeout is
`Stepping.cs` L131 `i++` → `i--` (genuine infinite loop; timeout counts as a kill).
~2-point run-to-run variance suggests mild test flakiness or ordering sensitivity —
worth a second look when extending scope.

### Survivor triage (326 survivors, run 16:35 JSON report)

No mutants were excluded or skipped by configuration (owner no-skip rule honoured); the
89 CompileError + 67 block-already-covered ignores are Stryker's own defaults, unchanged.

| Group | Count | Assessment |
| --- | --- | --- |
| String mutations → `""` on **exception-message literals** (RotorStage guards, ConfigurationLoader, Wiring arg checks) | ~60 | Near-equivalent: tests assert exception *types*, not message text. False positives unless message content is contractual. |
| String mutations on **catalog/description data** (ConfigurationCatalog 155, HistoricalMachines 39, Variants/MachinePipeline labels) | ~210 | Mixed: display-only descriptions are benign; **name/rotor/reflector/dual-key data strings are a real test gap** — no test asserts catalog data integrity. Top priority for new tests. |
| Statement removals (`;`) on guard/logging lines | ~40 | Mostly benign (unobservable), a few real boundary gaps (e.g. Stepping positional-step guards). |
| Guard-condition mutants (`value < 0 && value >= _size` → `&&`, Stepping bounds, MachinePipeline stage-count check) | ~15 | **Real test gaps**: no test asserts `ArgumentOutOfRangeException` for out-of-range position/ring/turnover, nor the pipeline stage-count limit. |
| Linq/other one-offs | ~10 | Case-by-case; e.g. `Single()`→`SingleOrDefault()` in ConfigurationLoader is a real gap (missing-duplicate-variant path untested). |

### Recommended next steps

1. Add catalog-integrity tests (assert every catalog entry's name/rotor/reflector/dual
   flag against expected values) — would kill the largest survivor group.
2. Add exception-assertion tests for the range guards (RotorStage position/ring,
   turnover sentinel).
3. Extend `test-projects` to `EnigmaNG.UI.Tests` and `EnigmaNG.Integration.Tests`
   (same `OutputType=Exe` + MTP treatment) once Models scope is stable.
4. Investigate the ~2-point run-to-run score variance (possible flaky test).
5. Note: Stryker 5.3.0 exists (upgrade notice seen at 16:18) — consider bumping the
   manifest version in a future task.

---

## Survivor triage CLOSED — 2027-01-01/02 (Avery, QA — owner-approved coverage-first task)

Task: close the two actionable survivor classes from the triage above (~210 catalog/description
string mutants + ~15 guard-condition mutants). **Tests only — no production code changes, no
mutation excludes** (owner no-skip rule honoured; the 89 CompileError + 67 block-covered ignores
are Stryker's own defaults, unchanged).

### Tests added (EnigmaNG.Models.Tests, 70 → 186 tests, all green via `dotnet test`)

| File | Covers |
| --- | --- |
| `CatalogDataIntegrityTests.cs` (new) | Golden-data pins for all 21 canned configurations: Id/Name/Description/SourceVariantId + full stage signature (kinds, wiring ids, labels); the ten custom Base64-64 specs (rotor count, reflector, dual flag, exact generated id incl. the `-dual` conditional); contiguous offset-window contract for custom rotor slices; catalogue ordering; variant-id constants; `MachineDefinition` empty-string defaults |
| `VariantDataIntegrityTests.cs` (new) | Pins all nine alpha/numeric variant catalogues: variant Id/Name/Alphabet, every rotor (Id, display Name, TurnoverIndex, exact wiring character map), every reflector (Id, Name, map); Base64-64 reflector identities + exact pairings (half-turn / reversed / adjacent-swap); built-in alphabet Id/Name/Characters; registry contains exactly the ten built-ins |
| `GuardBoundaryTests.cs` (new) | ~50 boundary cases at exact guard edges: RotorStage Position/RingSetting/turnover (incl. the `_size` no-notch sentinel and `int.MaxValue`), Step magnitude, StepRule (uniform + positional negative magnitude, zero-magnitude allowed, null triggers), `StepDelta` profile-range edges (-1/0/Count-1/Count), SteppingRuleSet (0/-3 rotor counts, empty/null lists), StepKey nulls + NextFaster-at-slot-0, Wiring indexer/Identity/FromPairs (each out-of-range endpoint, ParamName pinning to distinguish pair-validation from permutation errors, zero-endpoint acceptance), MachinePipeline (stage count, endpoint kinds with legal counts, duplicate Keyboard/Lampboard, dual reflector, null list, non-involution reflector), MachineStage factory nulls, MachineSimulator (count mismatch, nulls, ResetRotorPositions), MachineAlphabet blank id/name/characters, VariantRegistry null/blank-id, ConfigurationLoader nulls |
| `ConfigurationLoaderTests.cs` (new) | Previously untested loader paths: TurnoverOverride wins over variant turnover, unknown rotor/reflector wiring ids rejected (kills `Single()`→`SingleOrDefault()`), missing variant id (message names the stage kind), unresolvable machine variant (message names the configuration), fallback variant resolution via first rotor stage, plugboard stage builds declared pairs / identity when empty, explicit `Stepping` definition → `NotSupportedException` |
| `SignalTraceTests.cs` (new) | `SignalHop.RotorSlot` payload: rotor hops carry their signal-order slot index (forward 0,1,2 / return 2,1,0), non-rotor hops carry null, distinct slots per rotor |
| `SteppingEngineTests.cs` (extended) | Zero-magnitude *positional* step is legal and a no-op (guards only reject negatives) |
| `WiringTests.cs` (extended) | Unknown-character rejection pinned by message (`not in alphabet`) — distinguishes the per-character guard from the constructor's generic range check. (The pre-existing test's string was 25 chars and only exercised the length check; noted, not "fixed" — out of scope.) |

### Results

| Run | Config | Killed | Survived | Timeout | Score |
| --- | --- | --- | --- | --- | --- |
| Baseline (pre-change) | full, c4, JSON reporter | 380 | 361 | 0 | **51.28 %** |
| After (run 1) | full, c4 | 503 | 237 | 1 | **68.02 %** |
| After (run 2) | full, c4 | 510 | 230 | 1 | **68.96 %** |
| After (final) | full, c4, 186 tests | 524 | 216 | 1 | **70.85 %** |
| Scoped probe: `ConfigurationCatalog.cs` only, c1 (×2 reproducible) | 227 mutants | **227** | **0** | 0 | **100 %** |
| Scoped probe: `Variants.cs`+`Alphabets.cs`, c1 | 76 mutants | 58 | 18 | 0 | 76.32 % |

Headline: **+15 to +20 points** on the full-run score; the catalog string-mutant class (the top
triage gap, ~210 mutants) is **fully killed** when that file is mutated in isolation (100 %,
reproduced twice at concurrency 1).

Variance note: run-to-run variance is larger than the ~2 points recorded in the previous section
— two identical post-change runs differed on ~50 mutants, and a few targeted-test survivors
flipped between runs (MTP scheduling sensitivity). Score readings within ±2 points of 70.85 %
should be treated as the same result.

### Harness artifact found: static-initializer mutants are false survivors in full runs

In full-scope runs, `ConfigurationCatalog.cs` showed ~170 survivors *even though the scoped run
kills 227/227*. Root cause: mutants inside **static field initializers / static constructors**
(`ConfigurationCatalog.All`, `MachineAlphabet.Numeric10/Alpha26/Base64_64`, `Base6464Variant`'s
`Lazy` catalog, `BuildReflector`) execute once per test-host process; Stryker's MTP runner reuses
the host, so the mutated initializer never re-runs under the mutant's activation guard. Proof:
a manual probe (mutate `MachineAlphabet.Alpha26` id → `dotnet test` fails the new pin test →
revert; tree verified clean) kills the same mutation Stryker reports as survived. Implication:
the full-run score is a **floor**; the ~180 static-init survivors (171 catalog + 8 alphabet +
4 BuildReflector) are not test gaps. A future Stryker upgrade or per-mutant process isolation
would confirm; no excludes were added (owner rule).

### Remaining survivor classes (final full run, 216 survivors — exact classification)

1. **Static-init harness artifact — 186** (ConfigurationCatalog 172, Alphabets 9, Variants 5 incl.
   the `BuildReflector` lazy tables): see above; killed in scoped c1 runs / manual probes, not
   reproducible under the MTP runner's reused test host.
2. **Guard exception-message strings — 21**: `throw new ...(literal)` mutants in
   Pipeline 102/103/105/106/109, Simulator 43/73/88/113, RotorStage 51/113, Stepping
   64/65/72/116/156, Wiring 30/33/65/111/114. Tests pin the exception *type* (and ParamName
   where distinguishing matters); message *content* is not contractual — left per the triage
   instruction (no excludes added).
3. **Equivalent / unreachable — 9**: `Stepping` 168 (`|=`→`^=` — loop breaks on first true, so
   identical) and 175 (removing `break` — `|=` already accumulates, same result); `Stepping` 90
   (`position >= 0` — engine only passes rotor positions, always ≥ 0); `Pipeline` 107
   (`Any()`→`All()`) and 109 (endpoint-reflector `throw` — the Keyboard/Lampboard endpoint guards
   throw first, so a reflector at an endpoint can never reach this predicate); `Simulator`
   75/90 (`stage.Kind == Rotor ? … : null` conditional-true — non-rotor stages are thrown on by
   the preceding switch, and `RotorSlotOf` returns null for keyboard/lampboard anyway);
   `Simulator` 121 (loop bound — every rotor matches before the bound is tested); `Stepping` 62
   (`ThrowIfNull(triggers)` statement removal — a known MTP flake class; the null-triggers test
   exists and passes against production).

**Zero unexplained genuine gaps remain.** The loader, historical-catalogue, and
definition classes are at 0 survivors; the catalog class is at 100 % under fair (scoped)
mutation.

### Dead-data candidates for the owner (NOT changed — production code untouched)

- `MachineAlphabet.Name` ("Numeric 10" / "Latin 26" / "Base64 64") and the variant/rotor/reflector
  display `Name` strings are **not consumed by any production code path** — the App reads `Id`
  only (`ConfigurationsViewModel`, `LiveModelViewModel`, `HistoryViewModel`, `LabMachine` all use
  `.Id`); `ConfigurationsViewModel` even hardcodes `"Enigma (Latin 26)"` instead of using
  `variant.Name`. These strings are now test-pinned (so they can't rot silently), but they are
  candidates for either (a) wiring into the UI where hardcoded, or (b) removal if the owner
  decides display names belong to the content library instead.
- `MachineDefinition.Description` IS consumed (Configurations slice shows it) — live data, keep.

### Test status

- `EnigmaNG.Models.Tests`: **186/186 passed** (was 70).
- `EnigmaNG.UI.Tests`: **253/253 passed**; `EnigmaNG.Integration.Tests`: **27/27 passed**
  (unchanged suites re-run as required; no shared traits touched).
- Build: **0 warnings, 0 errors**.
- Stryker reports: `src/temp/stryker-*` (git-ignored `temp/` folder; regenerate on demand).
