# Review Round 7 — 2026-12-30 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `2b85941` dashboard active configuration display, `19ac5d8` API request body cap + error hygiene, content-sync sanity for `f5cc266`/`96bb7ef` |
| Mode | Read-only review (`git show` per commit, no source files edited); baseline build + all three test suites run in the shared tree |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |

## 1. Test execution

| Check | Outcome |
| ----- | ------- |
| Baseline at `96bb7ef` (build) | ✅ 0 errors, 0 warnings |
| `Tests\EnigmaNG.Models.Tests` | ✅ **70 / 70 passed** |
| `Tests\EnigmaNG.Integration.Tests` | ✅ **22 / 22 passed** |
| `Tests\EnigmaNG.UI.Tests` | ✅ **119 / 119 passed** |

**Total: 211 tests, 211 passed, 0 failed** — the 208-green round-6 baseline plus the three
configuration-display tests added by `2b85941`. No regressions, no new warnings.

## 2. Findings

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| L-1 | Low | `EnigmaNG.App/Slices/Dashboard/DashboardViewModel.cs` (~line 431) | A rotor stage whose `rotorWiringId` is missing or non-string is silently skipped, so the rendered rotor count can understate the actual machine. Separately, the plugboard/name `GetString() ?? ""` fallback can append an empty token to the display string. Display-only — no functional or state-machine impact. | Cosmetic polish: either render a placeholder for malformed stages or clamp the stage list; use a non-empty fallback token. |
| L-2 | Low | `Tests/EnigmaNG.UI.Tests/DashboardConfigurationTests.cs` (~line 137) | The educational-mode test resets `DemoTelemetry.Enabled` to `false` in its `finally` block instead of saving the previous value and restoring it. Fragile if a future test in the same collection ever expects `true` as the starting state. | Save-and-restore the flag in the test fixture rather than hard-coding `false`. |

### Verified clean

- **Formatter correctness (`2b85941`)**: stage-order rotor rendering, `" · "` joins between
  stages, the `"plugboard off"` empty-case string, and the name-less fallback all verified
  against the real formatter output — exact-string assertions, not restatements.
- **State machine**: `MarkConfigUnavailable` correctly gates on `_configSnapshotApplied`;
  all three legs (applied / not-yet-applied / unavailable) are covered by tests.
- **Demo label honesty**: the `"(demo)"` suffix comes from the real formatter path, not a
  duplicated literal in the test or view.
- **Test quality**: assertions are exact-string matches on the displayed configuration; the
  tests would fail on formatting drift, not just on presence.
- **Body cap sizing (`19ac5d8`)**: the 1 MiB request limit has >500× headroom over the largest
  legitimate `MachineDefinition` payload (~2 KB). Oversized bodies are rejected with **400**
  via `BadHttpRequestException` — the correct status code for this ASP.NET Core path.
- **Cancellation semantics**: `RequestAborted` propagates correctly —
  `OperationCanceledException` is not swallowed, so aborted requests still cancel cleanly.
- **`Task.Run` removal**: safe; the handler has no blocking synchronous work that required
  thread offload.
- **Error hygiene**: no `e.Message` from any exception reaches a response body; the
  `LogWarning` level is appropriate for rejected-request telemetry.
- **Content sync sanity (`f5cc266` / `96bb7ef`)**: `topics.json` (42 KB) and `profiles.json`
  are committed and parse as valid JSON. **PASS.**

### Minor note (not a finding)

- The API warning log fires once per 400 rejection, which is noisy under adversarial scan
  traffic. Acceptable at this deployment's scale; revisit only if the endpoint is ever
  exposed beyond the local machine.

## 3. Verdict per commit

| Commit | Verdict | Notes |
| ------ | ------- | ----- |
| `2b85941` active configuration display | ✅ **Sound** | Formatter, state machine, and demo labelling all verified; tests are good quality. L-1/L-2 are optional polish, neither blocks. |
| `19ac5d8` API body cap + error hygiene | ✅ **Sound** | Cap sizing, 400 semantics, cancellation propagation, and message hygiene all correct. No findings. |
| `f5cc266` / `96bb7ef` content sync | ✅ **PASS** | JSON assets committed and parse cleanly. |

**No blockers, no needs-fix items. 211/211 tests green at review time. L-1 and L-2 noted for
optional polish only.**
