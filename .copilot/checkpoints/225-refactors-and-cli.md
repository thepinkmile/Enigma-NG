# Checkpoint 225 — Refactors, CLI help, platform checks (rounds 46–49)

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 224 (polish + platform verification)

## What this checkpoint covers

1. **Timeline dataset refactor** (`c89692b`) — the 40-event three-theatre list moved from
   `TimelineViewModel` into `TimelineEvents.cs` (`TimelineEventsData`); content is now
   reviewable/diffable in one place. Behaviour unchanged.
2. **Dashboard demo refactor** (`1d78bf2`) — demo-telemetry synthesis (gauges, encoder,
   activity feed) extracted into `DashboardViewModel.Demo.cs` (partial), separated from
   the hardware polling path. Behaviour unchanged.
3. **Gate**: Doxygen regenerated (Program.cs help text documented); Velopack repacked in
   round 42; linux-arm64 and osx-arm64 publishes verified (rounds 44–45, checkpoint 224).

## Verification

- Full suite green after both refactors: **Models 70 / UI 30 / Integration 10**; build
  0 warnings / 0 errors.
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG rounds 46–49 entries committed with each round.
- ASSUMPTIONS next ID **A-017** (none added this batch).

## Open items (carry forward)

- Stryker harness anomaly (stopgap: four manual mutation probes recorded, all killed).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading awaits the CONTENT_INTEGRATION §4 decision.
- Enigma Z pipeline blocked on the reflector-involution contract; 28-contact A&B/C and
  TypeX/SIGABA/NEMA/CCM families stay descriptive; M3/KD/Zählwerk/Railway lack photos.
