# Owner Feedback Log — 2026-12-31 07:26 UTC (post-check-in round 2)

Recorded verbatim-organised by the coordinator for handoff. Source: Izzy (owner), after morning
review of the build at `bf520c8`. **This file is the work queue for the next session.**

## A. Regressions / broken (highest priority)

| # | Area | Issue |
| --- | --- | --- |
| A1 | LiveModel | **Signal Trace no longer shows regardless of toggle state** (regression from the trace rework `a13a33f`) |
| A2 | LiveModel | Trace Speed control "is not very visible and doesn't work" |
| A3 | Shell nav | Collapsed navigation icons **still left-aligned** (Alex's `f790dfa` fix evidently didn't take effect — verify) |
| A4 | Shell nav | **Still no right chevron** on Configuration/Educational items to show sub-menus (hover affordance missing) |
| A5 | Shell nav | Blinking fixed, but flyout doesn't switch when moving mouse between menu items — requires a click first (hover-intent behaviour wrong) |
| A6 | Topics/History | **Citation web links render black** — hard to see; must use theme colour (`LinkText` resource exists — hyperlink styling not picking it up) |
| A7 | Map/Globe | Globe **still doesn't zoom in enough before transitioning** to Map view |
| A8 | Map | **CRITICAL GEOGRAPHY: Bletchley Park appears to be in the sea around Australia.** Sam's `a2b7387` verification said pins were correct — the owner sees otherwise. Suspect longitude sign/hemisphere or antimeridian wrap bug in the flat view or cluster/zoom path. Re-verify end-to-end with golden tests; owner's eyes outrank prior verification |
| A9 | Map | Pinch-to-zoom partially works but **stops at full zoom and won't accept the zoom-out gesture**; also add explicit zoom controls (buttons/slider) like the Timeline has |
| A10 | Profiles | GridSplitter between picture and text: **resize cursor shows but cannot resize** (same class of bug as A11) |
| A11 | Configurations | Image fills/zooms now, but **resize bar shows cursor and cannot resize** — GridSplitter broken (likely fallout from removing invalid `DragRow`/`DragColumn` attached props; need proper GridSplitter row/column wiring) |
| A12 | Dashboard | Power "active" icon and text are **black** — should be the yellow/orange theme accent |

## B. Themed-styling rules (owner directive)

| # | Area | Issue |
| --- | --- | --- |
| B1 | LiveModel | Toggle buttons need **enabled vs disabled theme colours**; remove the "ON"/"OFF" text from Signal Trace; follow Material Design styling rules for these buttons |
| B2 | Profiles | The light colour bar (GridSplitter) between picture and text is ugly — make it a **3D bevel splitter**, not a thick lighter-green rectangle |
| B3 | **ALL slices** | **MAJOR UX: visible scrollbars.** Owner has asked FIVE times for actual scrollbar controls as a visual affordance that content scrolls. They are missing or themed invisible. Every scrollable region must show a real, visible scrollbar. "This is a MAJOR UX issue and should have been caught by Rowan." |

## C. UX improvements

| # | Area | Issue |
| --- | --- | --- |
| C1 | Timeline | Info pane should be a **resizable draw**; eventually full-screen mode covering the timeline with a small edge tab to click back to default size |
| C2 | Profiles | Search filters oddly: only finds relevant content after 3 characters; owner asks what text it searches — **should filter on profile NAMES only**, not full content |
| C3 | Profiles | **Highlight the selected profile** in the right-hand selection list |
| C4 | Configurations | **Setup details redesign**: keyboard on top, lampboard directly under it (input/output adjacent); rotors as taller rectangles with a dotted mid-line (top = input path, bottom = return path); reflector far right; **arrows between boxes** showing encoding direction; goal = negate the need for scrolling (current hidden scrollability is "very bad UX") |
| C5 | Content | **Citations for ALL content** — some content has none (Profiles contain no citations). Locate/assign citation references for every entity type |

## D. Feature requests (bigger)

| # | Area | Issue |
| --- | --- | --- |
| D1 | Configurations | **No SIGABA or Typex setup definitions** — add them. SIGABA: 5 numeric rotors whose multi-input stepping through one way determines which of the main 5 rotors step (the owner's physical machine replicates this with attached components) |
| D2 | Configurations | **Stop gating configurations when no hardware is present** — only the Apply button should be disabled; users may build custom configs on another machine before moving to hardware |
| D3 | Configurations | **Custom-configuration workbench (vision)**: user selects available components (rotor types, character sets), connects them, double-clicks each for a details-card dialog to configure that component. Historical setups become presets that populate the workbench with defaults. Ideally a 3D WYSIWYG toolbox using the Live Model's 3D models with drag-and-drop. SIGABA needs a custom **step-router** component (takes input from first 2 rotor banks to determine stepping of the 3rd bank) — define it now, SIGABA-only for the moment. DEFERRED UPGRADE: programmable step-router with mini inline code view (text code + Scratch-like visual for younger students) |
| D4 | ContentApi | Owner green-lit **app-side wiring: use the Content REST API for everything** (separation of data from UI) |
| D5 | Design Log | Create the **DEC for the ContentApi decision**, and it must also record the owner's decision that **all content should have citations** |

## E. Owner answers to coordinator questions (2026-12-30 check-in)

1. ContentApi app-side wiring: **DO IT** — use the new Content REST API for everything.
2. DEC: **APPROVED** to add; must include the citations-for-all-content decision.
3. Linux/Mac runtime verification: **not needed for now** — Kevin Bost will check Mac eventually; CI/CD pipeline to come; not automatically possible today.
4. Stray host processes: **INVESTIGATE** — the orphaned `.NET Host` locking HardwareApi DLLs recurred twice (PIDs 39344, 63880). Ensure the app's API-child lifecycle doesn't leave stray hosts; fix root cause.

## Suggested dispatch grouping for next session

1. **Regressions block (A1–A6, A12)**: Taylor (LiveModel trace/speed), Alex (shell nav A3–A5), Sam (map A7–A9 incl. the Bletchley/Australia bug — re-verify with owner-eyes priority), Jamie (citations link colour A6 if Topics-side, else Sam).
2. **Splitter/resize block (A10, A11, B2)**: Quinn (GridSplitter wiring across Profiles/Configurations + bevel styling).
3. **Scrollbar mandate (B3)**: Rowan — cross-slice audit + fix; she owns UX.
4. **Configurations redesign (C4, D1, D2)**: Jordan after A-block clears (biggest surface).
5. **ContentApi wiring + DEC (D4, D5)**: Jordan's ADR is the spec; implement wiring + create DEC file.
6. **Profiles search/highlight (C2, C3)**: small — Jamie or Quinn.
7. **Host-process investigation (E4)**: Alex (he built HardwareApiLauncher).
8. **Citations for all content (C5)**: Sam (data) after pipeline lands.
9. **Workbench vision (D3)**: multi-session epic — ADR first, owner reviews before build.

## Constraints reminder

Branch `feature/ai-app-gen`, local commits only, NEVER push; path-scoped commits (`git commit -- <paths>`), never `-A`; worktree protocol (agent-owned rebases); daily 06:00 UTC check-ins; roster-only dispatch (`.squad/team.md`); MaterialDesign theme colours only (no hex literals); visible scrollbars everywhere; citations on all content.