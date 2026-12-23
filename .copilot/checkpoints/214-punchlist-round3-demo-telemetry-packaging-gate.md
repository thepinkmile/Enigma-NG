# Checkpoint 214 — Punch-list round 3 + verification/packaging gate

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 213 (owner punch-list round 1)

## What this checkpoint covers

1. **Timeline period photographs** (`14958a1`) — `TimelineEvent` gains optional
   Image/Caption/Attribution; 14 events carry licence-tracked portraits and machine photos
   (Scherbius, Rejewski, Friedman, Churchill, Turing, Bombe reconstruction, Bletchley mansion,
   Enigma I/K/G/M4, Lorenz SZ42, Grazier memorial, UKUSA signing). The detail pane shows the
   photo with a caption + attribution overlay, mirroring History/Map.
2. **Demo telemetry mode** (`2d826c5`, `5448470`) — owner asked for dynamic power/thermal data
   so the gauges can be demoed. Settings toggle + `--demo-telemetry` startup flag; in
   No-Hardware mode the Dashboard synthesises smooth sine-driven INA219/CPU/RAM samples
   (dial + ring gauges and thermal graph animate), every value labelled `(demo)`. UI test +
   USAGE §5.1/§5.9/§9 updated; `dashboard-demo.png` captured.
3. **3D viewport** (`2d826c5`) — lit rotor letter windows on the front face; closer default
   camera.
4. **Verification / packaging gate**:
   - Full suite green: Models 64 / UI 24 / Integration 8; build 0 warnings / 0 errors.
   - Self-contained publishes verified for **linux-x64** and **osx-arm64** (six publish
     profiles + `RuntimeIdentifiers` in the csproj satisfy the owner's Windows/Linux/macOS ask).
   - Doxygen regenerated (`76b9f96`).
   - Velopack win-x64 release repacked (Setup.exe / Portable.zip / nupkg, unsigned) into
     `%TEMP%\enigmatic-releases` — old release dir removed first (vpk refuses equal versions).

## Session logs

- `src\Software\GUI_App\TASK_LOG\TIMELOG.md` — rounds 2–3 entries.
- ASSUMPTIONS next ID **A-017** (no new assumptions this round).

## Open items (carry forward)

- Stryker harness anomaly on net11.0/xunit.v3 (documented, not fixed).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading still awaits the §4 theatre-tagging decision in
  `CONTENT_INTEGRATION.md`.
- Remaining descriptive Configurations entries stay honest "wiring pending" until the library
  documents their wirings.
