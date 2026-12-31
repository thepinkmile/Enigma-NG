# Enigmatic App — Local TODO (app-session work queue)

App-local tracking for the Enigmatic desktop app work thread (kept here per owner directive —
this is NOT the global hardware backlog in `.copilot/todos/`). Full feedback detail with context
and dispatch grouping: `src\Software\GUI_App\TASK_LOG\OWNER_FEEDBACK_2026-12-31.md`.

Last updated: 2026-12-31 08:45 UTC (Taylor: A1/A2/B1 fixed on `squad/taylor-trace-fix`;
app state green 298/298 — Models 70, UI 206, Integration 22).

## Regression / broken (priority)

- [ ] **A8 CRITICAL** — Bletchley Park seen in the sea near Australia: re-verify map geography end-to-end (owner eyes outrank prior pin verification; suspect longitude sign/hemisphere or antimeridian wrap)
- [x] **A1/A2** — Signal Trace never shows regardless of toggle state; Trace Speed control not visible/working (Taylor: key presses re-armed to run the single-pass trace under the toggle; toolbar hint removed so TRACE SPEED fits the 960px minimum; speed re-paces live)
- [ ] **A3/A4/A5** — collapsed nav icons still left-aligned; no right chevron on Configuration/Educational sub-menu items; flyout requires click to switch between items
- [ ] **A6** — citation hyperlinks render black (use theme `LinkText`)
- [ ] **A7/A9** — globe doesn't zoom deep enough before map transition; pinch zoom stuck at full zoom (no zoom-out gesture); add timeline-style explicit zoom controls
- [x] **A10/A11** — Profiles/Configurations GridSplitters show resize cursor but cannot resize
  (Quinn): A11 root cause proven headless — the Configurations photo/splitter grid had the
  splitter in its LAST row, so the default `BasedOnAlignment → PreviousAndNext` behaviour
  looked for a nonexistent next row and `SetupDefinitionsToResize()` silently failed every
  drag. Pane restructured to header/photo/splitter/rest rows (splitter's own track excluded
  from the resize pair — pairing it caps growth at ~3px); explicit
  `ResizeDirection`/`ResizeBehavior` pinned on both splitters (A10 had the same
  default-dependent wiring). `PhotoTrackHeight` now collapses to 0 for photo-less configs.
  6 regression tests raise real Thumb drag events and assert row/column resize + clamps.
- [ ] **A12** — dashboard power "active" icon/text black (should be yellow/orange accent)

## Themed-styling directives

- [x] **B1** — Material Design toggle states: enabled/disabled theme colours; remove ON/OFF text from Signal Trace (Taylor: toolbar toggles are now check-state ToggleButtons — ToggleBg/ChipCheckedBg/Accent/Divider theme family, no state text)
- [x] **B2** — Profiles splitter: 3D bevel style, not flat light bar (Quinn): app-wide
  `GridSplitter` style in `App.axaml` applies a raised-bevel ControlTemplate (light top/left
  edge, dark bottom/right edge on a `SplitterFace` base — new palette tokens
  `SplitterFace`/`SplitterBevelLight`/`SplitterBevelDark`, no hex outside the palette
  block); flat `RailBg` background removed from both view-level splitters. Structural
  regression test asserts the bevel brushes render.
- [ ] **B3 MAJOR** — **visible scrollbars in EVERY scrollable region** (owner asked five times; missing or themed invisible)

## UX improvements

- [ ] **C1** — Timeline info pane: resizable draw + full-screen mode with edge tab
- [ ] **C2/C3** — Profiles search: filter on names only; highlight selected profile in list
- [ ] **C4** — Configurations setup redesign: keyboard/lampboard adjacency, rotor rectangles with dotted mid-line (input top/return bottom), reflector far right, direction arrows, no hidden scrollability
- [ ] **C5** — citations for ALL content (Profiles currently have none)

## Features

- [ ] **D1/D2** — add SIGABA (with step-router component) + Typex setup definitions; stop gating configs without hardware (only Apply disabled)
- [ ] **D4 (APPROVED)** — ContentApi app-side wiring: use the Content REST API for everything
- [ ] **D5 (APPROVED)** — create the DEC for ContentApi, including the citations-for-all-content decision
- [ ] **E4** — investigate stray `.NET Host` processes locking HardwareApi DLLs (recurred twice)
- [ ] **D3** — configuration workbench vision: ADR first, owner reviews before build (3D WYSIWYG toolbox, drag-drop, detail-card dialogs, deferred programmable step-router)

## Standing rules

Branch `feature/ai-app-gen`; local commits only, NEVER push; path-scoped commits, never `-A`;
worktree protocol (agent-owned rebases); daily 06:00 UTC check-ins; roster-only dispatch;
MaterialDesign theme colours only (no hex literals); visible scrollbars everywhere; citations on
all content; NuGet packages over hand-rolled scripts;
**`docs/` is software+API documentation ONLY (USAGE.md, api/, images/) — all planning/review/
design/task-tracking files live in `TASK_LOG/`** (owner directive 2026-12-31).