# Review Round 5 — 2026-12-24 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `750c908` project split (EnigmaNG.App core + thin EnigmaNG.Desktop head) and `c468079` docs status update; verified at `c468079` (HEAD moved to `504cba7` during the review — Jordan's dashboard fault surface — after the test runs) |
| Mode | Read-only review + test/publish runs in a clean worktree; no source files edited |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |

## 1. Test and publish execution

All runs in a pristine worktree at `c468079` under `temp\r5-verify` (removed afterwards;
`git worktree list` shows only the main checkout, prune run).

| Check | Outcome |
| ----- | ------- |
| Solution build (`Enigmatic.slnx`) | ✅ 0 errors, 0 compiler warnings in the filtered run |
| `Tests\EnigmaNG.Models.Tests` | ✅ **70 / 70 passed** |
| `Tests\EnigmaNG.Integration.Tests` | ✅ **22 / 22 passed** |
| `Tests\EnigmaNG.UI.Tests` | ✅ **88 / 88 passed** (incl. the MachineScene smoke test with natives supplied by the test project's direct TinyFFR reference) |
| Publish smoke (`dotnet publish GUI_App\EnigmaNG.Desktop.csproj`) | ⚠️ Output verified, **but the profile did not apply** — see blocker #1 |

**Total: 180 tests, 180 passed, 0 failed.**

### Verdict per focus area

| # | Focus area | Verdict |
| - | ---------- | ------- |
| 1 | Split completeness | ⚠️ Code split complete, but the six publish profiles are **not in the repository** (blocker #1) |
| 2 | avares URI re-pointing | ✅ Correct — no stale references |
| 3 | Native flow | ✅ Wiring correct; publish output carries natives + 13 OBJs (profile application unverifiable until #1 is fixed) |
| 4 | Clean-checkout verification | ✅ 180/180 green — and it is exactly the clean checkout that exposed blocker #1 |

## 2. Findings

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | **blocker** | `.gitignore:207` (`*.pubxml`) + `GUI_App/GUI_App/Properties/PublishProfiles/` | All six RID publish profiles (win-x64, win-arm64, linux-x64, linux-arm64, osx-x64, osx-arm64) are matched by the pre-existing `*.pubxml` ignore rule and have **never been committed** (`git ls-files` on `Properties/` is empty; `git log` on the file returns nothing; `git check-ignore` hits `.gitignore:207`). They exist only on the author's machine. On any clean checkout the per-OS publish workflow is broken: `dotnet publish /p:PublishProfile=…` emits **NETSDK1198 "profile not found"** and silently produces a framework-dependent, non-self-contained publish — the exact commands documented in `USAGE.md`, `PER_OS_BUILD_PLAN.md` and `.github/copilot-instructions.md` cannot work. This is the same masked-by-local-files failure class as the round-2 OBJ blocker; the split commit's "six-RID publish smoke" was evidently run where the untracked files exist. | Add a negation `!src/Software/GUI_App/GUI_App/Properties/PublishProfiles/*.pubxml` to `.gitignore` and commit the six profiles; re-run one RID publish smoke on a clean checkout to confirm the profile applies (SelfContained + RID). Route to Taylor (split owner). |
| 2 | nit | `GUI_App/Program.cs` (`--help` text) | The slice list in the help text omits `Topics` (nav wired in `4506a33`). | Add Topics to the usage string. |
| 3 | nit (info) | `Tests/EnigmaNG.UI.Tests/EnigmaNG.UI.Tests.csproj` | The direct TinyFFR reference supplies natives for the **host RID only** (documented in the csproj comment): on a host without natives (e.g. linux-arm64 CI) the MachineScene smoke test would fail while everything else passes. Fine for win-x64/linux-x64 CI. | If CI ever targets an uncovered RID, skip the smoke test there or add the native package conditionally. |

### Verified clean

- **Split completeness (focus 1, code side)**: the old `GUI_App\GUI_App` directory retains exactly the
  intended head files — `Program.cs`, `EnigmaNG.Desktop.csproj`, `app.manifest`, `Assets\enigmatic.ico`
  (all tracked) plus the git-ignored `GUI_App.csproj.user` IDE file. Everything else moved to
  `EnigmaNG.App` (pure renames in the diff — zero content churn beyond the four avares strings and two
  converters). `Enigmatic.slnx` gains `EnigmaNG.App`; the head references the core; the core references
  Models + HardwareContracts. OBJ meshes, images, profiles/topics.json and icons all moved with the core,
  and the `.gitignore` OBJ negation follows the new path.
- **avares URIs (focus 2)**: zero `avares://Enigmatic/` references remain anywhere in code — the only
  survivors are historical prose (the plan doc describing the re-point, and round-4's report). All four
  assembly-qualified strings now read `avares://EnigmaNG.App/…` (MainWindow icon, EmbeddedImageConverter,
  ProfileLibrary, TopicLibrary), matching the library's AssemblyName; the 88-test UI suite (which
  exercises image/content loading headlessly) passes on the clean checkout.
- **Native flow (focus 3)**: core references `Egodystonic.TinyFFR.Avalonia` with `ExcludeAssets="native"`;
  the head references it **without** the exclusion (CodeBreakers pattern). The head's publish output was
  inspected: `TinyFFR.Native.dll` + `libTinyFFR.Native.so` + `libTinyFFR.Native.dylib` with SDL2 and
  assimp natives, and **13/13 OBJ meshes** under `Assets\Models\` — the file-based AssetLoader path.
  Per-RID selection could not be exercised because of blocker #1 (the profile never applied), but the
  wiring itself is correct.

## 3. Bottom line

The split itself is clean and the committed tree is fully green (180/180). One **blocker** must be routed
before the per-OS build deliverable is usable anywhere but the author's machine: the six publish profiles
are git-ignored and uncommitted (finding #1) — the same local-files-masking class as round 2. Suggested
follow-up after the fix: one clean-checkout `win-x64` publish smoke asserting
`SelfContained=true` + RID-specific natives.

---

*Working as Avery (Software Tester) on the Enigma-NG Squad.*

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
