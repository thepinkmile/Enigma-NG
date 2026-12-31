# Checkpoint 229 — Owner feedback round + first worktree-mode overnight waves

- **Date:** 2026-12-30/31 (overnight)
- **Branch:** `feature/ai-app-gen` (local commits only, never pushed)
- **Checkpoint HEAD:** `37d4c81`
- **Trigger:** Owner returned 2026-12-30 ~15:21 UTC, reviewed the app live, and delivered a large
  feedback batch (~20 items). Check-in cadence moved from 22:00 to **daily 06:00 UTC** (schedule #10).
  Owner also mandated: per-agent **worktrees + local branches** with agent-owned rebase/conflict
  resolution, **NuGet packages over hand-rolled scripts**, **MaterialDesign theme colours over
  hardcoded AXAML literals**, **Wikipedia-style citations on all articles**, per-platform head
  projects (repeat request), and a **ContentApi (SQLite + EF Core)** direction for independent
  content versioning.

## Owner feedback round (shared tree, direct dispatch)

| Commit | Agent | Item |
| --- | --- | --- |
| `e336ae9` | Jamie | Timeline scroll/zoom conventions, visible scrollbars, selection UX |
| `f790dfa`+`e6449e4` | Alex | Shell nav accordion, History→Educational, centred rail icons, ▸ hover arrows, blink fix, background HardwareApi launch |
| `8f908e1`+`9ba4c89` | Jordan | Dashboard scrollable overflow + Recent Activity bottom full-width; repaired the two fidelity tests (UiTestBootstrap was missing — headless ran an empty Application) |
| `d45cd51`/`a13a33f` | Taylor | LiveModel: canvas fill, single-pass trace, speed slider, corrected 13-node path chain, Enter/SEND gating |
| `a2b7387` | Sam | Map: pins/projection verified CORRECT (all 19 within 0.06°); bug was framing (CentreOnSelected only zoomed in) — fixed; globe↔map zoom transition; location list under map |
| `d8940c3` | Quinn | No empty photo frames; reflector→lampboard path verified WRONG in all 21 configs — StageChain now shows full return pass; resizable photos |
| `3b9a5e8`+`454d914` | Avery | Settings: CycloneDX SBOM licenses table (hand-rolled ps1 deleted per owner directive) + font-size control (LayoutTransformControl) |
| `913f4e1` | Rowan | UX audit: 18 findings (N-1..N-11) |
| `02e9d28` | Jamie | 5 crypto-history articles with citations (Caesar, al-Kindi, Koch/Damm rotor race, people, long arc); topics 6→11 |
| `59895f6` | coord | Cross-file compile corrections + test premise fixes (Avery) |

## Overnight worktree waves (owner-mandated protocol)

Each agent worked in `Enigma-NG-wt-{agent}` on `squad/{agent}-{task}`, notified READY TO MERGE,
rebased own conflicts, coordinator merged `--no-ff`; worktrees/branches removed after merge.

| Merge | Branch | Content |
| --- | --- | --- |
| `659f75c` | alex-platform-projects | **Per-platform heads**: `EnigmaNG.Linux` + `EnigmaNG.Mac` new heads; Desktop = Windows head; profiles moved; self-contained publish smokes verified (linux-x64, osx-arm64, win-x64) |
| `76fa620` | taylor-livemodel-overflow | N-2: LiveModel scrolls at 960×600, keyboard reachable |
| `a7a3cd0` | jamie-timeline-keyboard | N-3: Timeline EVENTS ListBox + keyboard nav + auto-pan |
| `7382194` | quinn-audit-fixes | N-1: Configurations scroll (Critical); N-5: deep-link selection handoff |
| `97c7d1c` | jordan-contentapi | **ContentApi ADR** (DEC-111 candidate) + EF Core 11/SQLite skeleton: 36 profiles/71 locations/42 events/21 configs/11 topics/90 references seeded; ETag versioning verified; citations pipeline spec |
| `37d4c81` | rowan-theme-sweep | **Theme sweep**: 257 hex literals → theme resources (palette 15→30 keys); N-10 WCAG AA fixes (all ≥4.5:1) |

## Final state at checkpoint
- **Tests: 288/288 green** (Models 70 · UI 196 · Integration 22); build 0 warnings/0 errors; app launch smoke OK.
- **New projects:** EnigmaNG.Linux, EnigmaNG.Mac, EnigmaNG.ContentApi (skeleton).
- **Policies recorded** (.squad/memory): article citations; NuGet-over-scripts; MaterialDesign theme colours; worktree protocol (agent-owned rebases).

## Addendum (final overnight polish, merged pre-check-in)
- **`bbce152`** (Sam, `af0b7c9`) — **citations pipeline** (N-4/W-1): generator harvests `## References`/`## Sources` into structured per-topic `references` (ContentApi-compatible shape); Topics renders numbered citations + tappable URLs; History hardcoded repo-path refs replaced by data-driven `src\Data\history\references.json` (public sources only). UI 197.
- **`6e3947d`** (Rowan, `a27165a`) — **N-8/N-9 consistency**: Map theatre chips get Timeline-style checked state; wheel=pan / Ctrl+wheel+pinch=zoom standardised across Map/LiveModel/Timeline with updated hint text. UI 201.
- **Final verification**: build 0 warnings/0 errors (after killing an orphaned HardwareApi host locking DLLs — environmental), **293/293 green** (Models 70 · UI 201 · Integration 22), launch smoke OK at `6e3947d`. Check-in gate: **PASS**.

## Open items (documented, NOT started — awaiting owner)
- ContentApi app-side wiring (IContentClient + fallback chain) — explicitly a later wave per ADR.
- DEC-111 file creation (owner review of ADR_CONTENT_API.md first).
- Rowan's N-6/N-7 (font-scale viewport squeeze at 1.5×; flyout scaling) — deferred polish.
- Inline-link preservation in topic bodies (generator strips to label text; documented in docstring per ADR §8).