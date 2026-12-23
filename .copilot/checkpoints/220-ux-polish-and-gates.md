# Checkpoint 220 — UX polish rounds 25–30 + gates

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 219 (content photos, 3D UX, search)

## What this checkpoint covers

1. **Mutation probes** (`b7c3f57`) — two manual stopgap probes recorded in
   `docs/MUTATION_TESTING.md`: a `Stepping.cs` turnover-neighbour mutant killed by 3
   tests; a `Wiring.cs` parse off-by-one killed by 26. Both reverted; suite green.
2. **3D idle drift** (`81ff7a7`) — slow rotation when not dragged; MotionPreference-aware;
   timer lifecycle bound to the visual tree.
3. **README refresh** (`f9c78ec`) — desktop section documents 3D interactions and the
   educational-slice filters/search.
4. **Map centre-on-select** (`0346f95`) — the camera recentres on the selected pin
   (zoom preserved) when selection changes from list or pin.
5. **Nine-screen regression capture** (`ab5f0ea`) — full screenshot pass after the
   layout-heavy rounds; configuration recaptured in hardware mode.
6. **Settings reset-to-defaults + Timeline zoom reset** (`5f633f2`) — Reset restores the
   stand-in URL, 1 s polling and turns off motion/demo (new UI test); the timeline gains a
   "Full range" button resetting axis zoom.

## Verification

- Full suite green: **Models 70 / UI 29 / Integration 8**; build 0 warnings / 0 errors.
- Doxygen regenerated — output unchanged (GUI controls are outside the documented API set).
- Velopack win-x64 release repacked (unsigned) into `%TEMP%\enigmatic-releases`.
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG rounds 25–30 entries committed with each round.
- ASSUMPTIONS next ID **A-017** (none added this batch).

## Open items (carry forward)

- Stryker harness anomaly (stopgap: targeted manual mutation probes — now three recorded).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading awaits the CONTENT_INTEGRATION §4 decision.
- Enigma Z pipeline blocked on the reflector-involution contract; 28-contact A&B/C and
  TypeX/SIGABA/NEMA/CCM families stay descriptive.
