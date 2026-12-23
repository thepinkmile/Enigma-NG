# Checkpoint 215 — Pipelines complete: KD / Swiss-K / Tirpitz + live settings + post-war timeline

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 214 (punch-list round 3 + packaging gate)

## What this checkpoint covers

1. **Live hardware-connection settings** (`9cce991`) — `HardwareConnectionSettings` singleton
   carries the REST base URL and poll interval; the hardware client resolves absolute URIs per
   request and the dashboard re-times its poll timer on the next tick. The Settings page's
   "REST API base URL" and "Telemetry poll (ms)" controls are now real, not cosmetic.
2. **Post-war timeline content** (`1b7c0da`) — Ultra declassification (1974), Brown apology
   (2009), royal pardon (2013), Turing law (2017), £50 note (2021); axis extended 1952 → 2025;
   ruler-tick tests are now axis-relative.
3. **KD / Swiss-K / Tirpitz loadable pipelines** (`f3bc2c8`):
   - `Alpha26KdVariant` — nine-notch rotors I–III + rewirable UKW-D (FRA machine wiring);
     multi-notch schedule approximated by the first documented turnover.
   - `Alpha26SwissKVariant` — Swiss Air Force rotors I–III + commercial UKW; the
     stationary-rightmost-rotor anomaly is noted, not modelled.
   - `Alpha26TirpitzVariant` — eight rotors + UKW-T; the unique ETW has no pipeline stage.
   - Configurations slice now lists 11 catalog-driven machines (Swiss-K and Tirpitz with CC0/
     CC-BY-SA photos); History gains matching dossiers (11 machines).
   - **Enigma Z stays descriptive, honestly**: the library documents the Z103 wirings but its
     driven UKW is not an involution and the model's reflector contract requires one.
   - Tests: registration + reciprocal-simulator theories extended; catalog 18 → 21 definitions.
4. **Stryker re-probe** — dotnet-stryker 5.2.0 confirmed as the latest release; the net11.0/
   xunit.v3 0%-kill anomaly remains a documented harness limitation (manual mutation probes
   prove the suite kills realistic mutations).

## Verification

- Full suite green: **Models 70 / UI 25 / Integration 8**; build 0 warnings / 0 errors.
- Screenshots recaptured for Configurations (11 catalog entries) and History.
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG round 4 entry; CONTENT_INTEGRATION §5 status updated.
- ASSUMPTIONS next ID **A-017** (none added this round).

## Open items (carry forward)

- Stryker harness anomaly (documented stopgap: targeted manual mutation probes).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading still awaits the §4 theatre-tagging decision.
- Enigma Z pipeline blocked on the reflector-involution contract (owner decision if ever
  revisited); 28-contact A&B/C and TypeX/SIGABA/NEMA/CCM families stay descriptive.
