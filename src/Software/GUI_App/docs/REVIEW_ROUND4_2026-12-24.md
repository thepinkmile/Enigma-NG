# Review Round 4 — 2026-12-24 (Avery, Software Tester)

| Field | Value |
| ----- | ----- |
| Scope | `fa21afc` content: topics in-app (Learn slice, topics.json pipeline, Strachey profile), `c2f9ba6` shell header titles; plus `a59a56a` (test warning cleanup, found on the branch — addresses round-3 §2) |
| Mode | Read-only review + test execution; no source files edited |
| Reviewer | Avery (Software Tester), Enigma-NG Squad |
| HEAD verified | `a59a56a` |

## 1. Test execution

| Suite | Result | Notes |
| ----- | ------ | ----- |
| `Tests\EnigmaNG.Models.Tests` | **70 / 70 passed** | Shared tree; unaffected by other agents' WIP |
| `Tests\EnigmaNG.Integration.Tests` | **22 / 22 passed** | Shared tree; unaffected |
| `Tests\EnigmaNG.UI.Tests` | **80 / 80 passed** | ⚠️ Run in a clean worktree at `a59a56a` under `temp\` — the shared tree does **not** compile: Alex's uncommitted `MapClusterer.cs` + `MapView.axaml.cs` WIP has 6 × CS1503 errors (`double` → `MachineLocation`). Noted, not fixed. Worktree removed after the run (`git worktree list` shows only main). |

**Total: 172 tests, 172 passed, 0 failed.** UI count 75 → 80 with the five new TopicsLibraryTests.

### Verdict per focus area

| # | Focus area | Verdict |
| - | ---------- | ------- |
| 1 | Topics pipeline + Learn slice | ✅ Correct |
| 2 | profiles.json regeneration | ✅ Correct |
| 3 | Header titles | ✅ Correct |
| 4 | Test suites | ✅ 172/172 (clean-worktree caveat above) |

## 2. Focus-area detail

### 1. Topics (`fa21afc`) — ✅

- **Generator fidelity** (spot-checked `hebern-lineage-and-esa` against the source doc): title = `# Title`;
  summary = metadata `What`; `when`/`where` exact; all 4 `Related` links normalised with correct kinds
  (timeline/hebern-rotor-1921, profile/edward-hebern, profile/william-friedman, configuration/sigaba);
  first image + caption extracted; 4 body sections with `## Sources` correctly excluded from sections and
  emitted as 5 sources. All six topics carry non-empty sections/sources/related (verified over the JSON).
  The regex guards (Field-header/separator-row skip, `in_meta_table` reset at an `##` heading) handle
  the one metadata table these docs actually contain.
- **TopicLibrary**: mirrors `ProfileLibrary` — `avares://Enigmatic/Content/topics.json` matches the new
  `AvaloniaResource Include="Content\topics.json"` csproj line; process-lifetime cache; case-insensitive
  deserialisation with `[JsonPropertyName]` pinning the wire shape.
- **Deep-link resolution**: profile/topic/configuration chips resolve by case-insensitive id against
  `ProfileLibrary` / `TopicLibrary` / `ConfigurationCatalog.All`; timeline links resolve by slug-year
  regex + label-token overlap (words > 4 chars) and only when exactly one distinct title matches —
  sound "honest over speculative" rule; verified the Hebern chip resolves uniquely
  (`hebern-rotor-1921` → year 1921 → "Hebern rotor patents"). Unresolvable chips are disabled
  (`IsEnabled="{Binding IsResolvable}"`).
- **Tests**: 5 new tests cover load + id/summary/sections/sources of all six studies, the Polish-study
  profile deep-links, Strachey presence in library and Profiles VM, view render + virtualised rail
  (asserts on item source, correctly avoiding unrealised-template flakiness), and the activation hook.

### 2. profiles.json regeneration — ✅

- The diff is **purely additive**: one +43-line Oliver Strachey entry; no existing profile touched, so no
  data loss versus the previous version. Entry carries full biography sections consistent with the
  library doc. `ProfilesLibraryTests` count updated 35 → 36, matching the 36 files in `src\Data\profiles`.

### 3. Header titles (`c2f9ba6`) — ✅

- `Navigate`'s title switch now reads "Hardware — History" and "Hardware — Live Model"; Configuration
  already carried the prefix. Every `SliceId` has an explicit title and the switch retains a
  `(slice.ToString(), string.Empty)` default, so no slice can be left without a title. All taglines are
  byte-identical to before — only titles changed. Smoke/RailFlyout header assertions updated to match.
- Not reviewed (uncommitted WIP by Jordan, out of scope): dynamic "Hardware — ⟨machine⟩" header helpers
  and the `SliceId.Topics` nav wiring visible in the shared tree.

### 4. Test suites — ✅ (with the WIP note)

- Shared-tree UI build failure is entirely inside Alex's uncommitted clustering WIP; the committed tree
  at `a59a56a` builds clean and is fully green. `a59a56a` also implements the round-3 §2 warning-cleanup
  list (TimelineFidelityTests + DashboardFidelityTests) — the committed tree's UI build no longer emits
  those warnings.

## 3. Findings

No blockers, no majors, no minors. Nits only:

| # | Severity | File | Description | Suggested fix |
| - | -------- | ---- | ----------- | ------------- |
| 1 | nit | `Tests/EnigmaNG.UI.Tests/TopicsLibraryTests.cs` | The timeline-chip resolution rule (year + token, unambiguous-only) has no test — the profile-chip path is covered but the heuristic itself is unverified. | Add a test asserting `hebern-lineage-and-esa`'s timeline chip resolves and an ambiguous slug does not. |
| 2 | nit | `GUI_App/Content/generate_topics.py` | The metadata-table regex would misread body table rows as metadata if a future study gained a table before its first `##` heading (none do today). | Stop table parsing at the first blank line after the table, or require the metadata block to precede any heading. |
| 3 | nit | `GUI_App/Slices/Topics/TopicsViewModel.cs`, `Content/TopicLibrary.cs` | `TopicLibrary._cache` is not thread-safe (fine today — UI-thread only, same as `ProfileLibrary`). | No action unless background loading lands. |
| 4 | nit | `TopicsLibraryTests.cs` | Missing trailing newline (end-of-file marker in the diff). | Add trailing newline. |

## 4. Bottom line

**172/172 green** on the committed tree; the Topics pipeline, Strachey regeneration and header titles are
all correct with four cosmetic nits. Reminder for the coordinator: the shared tree currently does not
compile (Alex's MapClusterer WIP) — any agent running UI tests there will hit the CS1503 errors until
that WIP lands or is stashed.

---

*Working as Avery (Software Tester) on the Enigma-NG Squad.*

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>
