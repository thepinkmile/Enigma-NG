# Checkpoint 222 — Live status bar + full-window captures (rounds 35–36)

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 221 (live device panels)

## What this checkpoint covers

1. **Status bar wired** (`d912fce`) — `ShellViewModel` polls `/api/programming/status` and
   `/api/configuration` every 5 s while connected (programming label + progress, active
   configuration name; one-shot refresh after hardware detection). The status bar was
   previously bound but never updated.
2. **Capture-harness fix** — bitmaps were sized from `GetClientRect`, cropping the bottom
   status bar out of every screenshot; now sized from `GetWindowRect`. **All eleven
   screenshots recaptured** with the status bar visible (clock, network/power sources,
   Active Config, Ready). USAGE §9 capture note updated.
3. **Gate**: Velopack win-x64 repacked (unsigned); Doxygen regen confirmed unchanged.

## Verification

- Full suite green: **Models 70 / UI 29 / Integration 10**; build 0 warnings / 0 errors.
- Screenshot spot-checks: dashboard (hardware + educational), timeline, history — status
  bar and all round-32/33 panels render correctly.
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG rounds 35–36 entries committed with each round.
- ASSUMPTIONS next ID **A-017** (none added this batch).

## Open items (carry forward)

- Stryker harness anomaly (stopgap: three manual mutation probes recorded, all killed).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading awaits the CONTENT_INTEGRATION §4 decision.
- Enigma Z pipeline blocked on the reflector-involution contract; 28-contact A&B/C and
  TypeX/SIGABA/NEMA/CCM families stay descriptive.
