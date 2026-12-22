# GUI App Rebuild — Assumptions & Owner-Reviewable Additions

> **Purpose:** every assumption made, and every beneficial addition created, during the
> 2026-12-22 → 2026-12-30 GUI App rebuild task is recorded here with full detail so the
> owner can decide to keep or remove each one. This log is intentionally NOT part of
> `design/Design_Log/` or any historical/checkpoint file — the task is self-contained.
>
> **Commit references:** each entry names the commit that introduced the item. "Before"
> state = that commit's parent (`git show <hash>~1`); "after" state = the commit itself
> (`git show <hash>`). Where an entry's own hash was not yet known at write time it is
> backfilled as `(backfill)` and updated in the next commit.
>
> **Branch:** all work is on `feature/ai-app-gen`, local commits only (no push).

---

## A-001 — Solution layout: everything inside `src\Software\GUI_App\`

- **What:** the solution and ALL its projects live inside `src\Software\GUI_App\`
  (owner correction 2026-12-22 — the initial M0 commit had placed the library/test projects
  as siblings under `src\Software\`; restructured before any further milestone work):
  - `src\Software\GUI_App\EnigmaNG.sln` — solution (path unchanged, so the repo's build
    command `dotnet build .\src\Software\GUI_App\EnigmaNG.sln` still works)
  - `src\Software\GUI_App\GUI_App\` — the Avalonia app (recreated from scratch; placeholder
    moved to `.recycle-bin\GUI_App-placeholder-20261222\`)
  - `src\Software\GUI_App\EnigmaNG.Models\` — model layer (signal pipeline, stepping engine,
    variant contracts)
  - `src\Software\GUI_App\EnigmaNG.HardwareApi\` — stand-in REST API (device/runtime data only)
  - `src\Software\GUI_App\Tests\EnigmaNG.Models.Tests\`, `EnigmaNG.Integration.Tests\`,
    `EnigmaNG.UI.Tests\`
  - `src\Software\GUI_App\TASK_LOG\` — this log (inside the solution folder, per instruction)
- **Why:** owner instruction — the solution belongs inside the GUI_App directory; this also
  keeps the whole task self-contained in one folder tree.
- **Commit:** `1881ba3` created the sibling layout; the restructure commit (this entry's
  update) is referenced in TIMELOG. Before = `1881ba3`.

## A-002 — Test runners: three projects, two runner styles

- **What:**
  - `EnigmaNG.Models.Tests` uses **xunit.v3.mtp-v2 + coverlet.MTP + Microsoft.Testing.Platform**
    (identical to `CodeBreakers.Enigma.Tests`).
  - `EnigmaNG.Integration.Tests` uses **Reqnroll 3.3.4 (Reqnroll.xunit) on classic xunit 2.9.3
    + VSTest** — Reqnroll has no Microsoft.Testing.Platform package, so it runs on the VSTest
    runner.
  - `EnigmaNG.UI.Tests` uses **Avalonia.Headless.XUnit 12.2.2 + xunit.v3 + VSTest**.
- **Why:** matches the CodeBreakers unit-test setup exactly where possible; Reqnroll simply
  does not support MTP, and mixing runners across projects is normal. Note: the MTP unit-test
  project is run by executing its built test executable directly (`dotnet test` on the solution
  reports the MTP project as unsupported — same as the CodeBreakers solution); the two VSTest
  projects run under `dotnet test` normally.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)

## A-003 — Task log location: `src\Software\TASK_LOG\`

- **What:** assumptions/additions log and time log live in `src\Software\TASK_LOG\` — inside
  the solution tree, separate from `design/Design_Log/`, `.copilot/`, and all historical files.
- **Why:** owner instruction — self-contained, not mixed with existing decision/historical logs.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)

## A-004 — Placeholder removal via `.recycle-bin\`

- **What:** the old placeholder `src\Software\GUI_App\` (greeting-template shell) was moved
  whole to `.recycle-bin\GUI_App-placeholder-20261222\` rather than deleted, then recreated
  fresh at the original path.
- **Why:** QUATERNARY directive (never permanently delete) + owner approval to recreate from
  scratch.
- **Commit:** `1881ba3` (before = parent `59fb4c3`)