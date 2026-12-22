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

## A-001 — Solution layout: solution file stays at `src\Software\GUI_App\EnigmaNG.sln`

- **What:** the solution file keeps its existing documented path (so the repo's build
  command `dotnet build .\src\Software\GUI_App\EnigmaNG.sln` is unchanged), while the new
  projects live as siblings under `src\Software\`:
  - `src\Software\GUI_App\` — the Avalonia app (recreated from scratch; placeholder moved to
    `.recycle-bin\GUI_App-placeholder-20261222\`)
  - `src\Software\EnigmaNG.Models\` — model layer (signal pipeline, stepping engine, variant
    contracts)
  - `src\Software\EnigmaNG.HardwareApi\` — stand-in REST API (device/runtime data only)
  - `src\Software\Tests\EnigmaNG.Models.Tests\`, `EnigmaNG.Integration.Tests\`,
    `EnigmaNG.UI.Tests\`
  - `src\Software\TASK_LOG\` — this log
- **Why:** preserves the repo convention for the build command while keeping project
  separation clean; the alternative (nesting everything under `GUI_App\`) would tangle the
  app project with library/test projects.
- **Commit:** (backfill)

## A-002 — Test runners: three projects, two runner styles

- **What:**
  - `EnigmaNG.Models.Tests` uses **xunit.v3.mtp-v2 + coverlet.MTP + Microsoft.Testing.Platform**
    (identical to `CodeBreakers.Enigma.Tests`).
  - `EnigmaNG.Integration.Tests` uses **Reqnroll 3.3.4 (Reqnroll.xunit) on classic xunit 2.9.3
    + VSTest** — Reqnroll has no Microsoft.Testing.Platform package, so it runs on the VSTest
    runner.
  - `EnigmaNG.UI.Tests` uses **Avalonia.Headless.XUnit 12.2.2 + xunit.v3 + VSTest**.
- **Why:** matches the CodeBreakers unit-test setup exactly where possible; Reqnroll simply
  does not support MTP, and mixing runners across projects is normal (`dotnet test` handles
  each project with its own runner).
- **Commit:** (backfill)

## A-003 — Task log location: `src\Software\TASK_LOG\`

- **What:** assumptions/additions log and time log live in `src\Software\TASK_LOG\` — inside
  the solution tree, separate from `design/Design_Log/`, `.copilot/`, and all historical files.
- **Why:** owner instruction — self-contained, not mixed with existing decision/historical logs.
- **Commit:** (backfill)

## A-004 — Placeholder removal via `.recycle-bin\`

- **What:** the old placeholder `src\Software\GUI_App\` (greeting-template shell) was moved
  whole to `.recycle-bin\GUI_App-placeholder-20261222\` rather than deleted, then recreated
  fresh at the original path.
- **Why:** QUATERNARY directive (never permanently delete) + owner approval to recreate from
  scratch.
- **Commit:** (backfill)