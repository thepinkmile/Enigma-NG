# Checkpoint 216 — Map cross-references, motion preference, packaging gate

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 215 (pipelines complete: KD / Swiss-K / Tirpitz)

## What this checkpoint covers

1. **Map ↔ Timeline cross-references** (`b9b7bc1`) — `MachineLocation.Events` hand-mapped
   cross-references (Bletchley: establishment/Bombe/Geese letter; Berlin: Scherbius/ChiMaAG;
   Warsaw/Bydgoszcz: Polish breakthrough/Pyry; Lorient: Tirpitz captures; Matapan decrypts;
   Dollis Hill: Colossus; Washington: PURPLE/SIGABA); the location detail pane lists them
   under the description. Root README desktop-app section refreshed.
2. **Reduce motion honoured in 3D** (`492d091`) — `MachineViewport3D.PressKey` skips the
   decorative key-depress animation when Settings → Reduce motion is on, matching the Live
   Model signal-path pulse gate.
3. **Packaging gate**: full screenshot pass (all nine slices + no-hardware + demo-telemetry),
   configuration.png recaptured in hardware mode, Doxygen regenerated, Velopack win-x64
   release repacked (unsigned, `%TEMP%\enigmatic-releases`).
4. **Stryker re-probe** (carried from 215): dotnet-stryker 5.2.0 confirmed latest; the
   net11.0/xunit.v3 0%-kill anomaly stays a documented harness limitation.

## Verification

- Full suite green: **Models 70 / UI 25 / Integration 8**; build 0 warnings / 0 errors.
- USAGE §9 capture note: Configuration deep-link requires the stand-in API (hardware-gated).
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG round 5 entry; CONTENT_INTEGRATION §5 current.
- ASSUMPTIONS next ID **A-017** (none added this round).

## Open items (carry forward)

- Stryker harness anomaly (stopgap: targeted manual mutation probes).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading awaits the §4 theatre-tagging decision.
- Enigma Z pipeline blocked on the reflector-involution contract; 28-contact A&B/C and
  TypeX/SIGABA/NEMA/CCM families stay descriptive.
