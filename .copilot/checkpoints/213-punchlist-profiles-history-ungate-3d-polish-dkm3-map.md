# Checkpoint 213 — Owner punch-list round: profiles, History ungate, 3D polish, D/K/M3 pipelines, map prose

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 212 (wireframe-fidelity passes 2–3)

## What this checkpoint covers

The owner's post-wireframe punch-list round, worked continuously:

1. **Profiles library repair + enrichment** (`bac4d6a`)
   - `src\Data\profiles\william-tutte.md`: fixed the corrupted self-contradictory `When`
     placeholder, the `Queen's' College` typo and the non-standard "Bletogram" claim.
   - New profiles: **Tommy Flowers** (Colossus) and **Genevieve Grotjan** (PURPLE stepping
     insight), cross-linked to existing timeline content.
   - `profiles.json` regenerated 30 → 33 profiles (19 with images); UI test count updated.
2. **History slice ungated from hardware nav** (`5e0db37`, assumption **A-016**)
   - The slice holds per-machine dossiers (educational), so it moved from the Hardware to the
     Educational sub-nav and is reachable in No-Hardware mode; only Configuration stays gated.
   - Header tagline, USAGE.md and the gating smoke test updated; history screenshot recaptured.
3. **Timeline layout fix** (`a6fa2cf`): theatre tracks stretch to fill the pane (26/`*`/`*`/`*`
   grid rows) with vertically centred markers rebuilt on every track size change.
4. **3D Live Model visual polish** (`2b19aa5`): gunmetal case, brass nameplate, dark keys,
   ivory lampboard glass, gradient backdrop + fill light, decorative Steckerbrett plug cables;
   fixed lampboard back-face culling (reversed quad winding).
5. **Settings/Configuration UI fixes** (`b4a7fd2`): app-level dark `Button` style (fixes
   dark-on-dark "Save Config"); duplicate Settings title removed; Reduce-motion label clarified
   with tooltip; Configuration screenshot recaptured **with the stand-in HardwareApi running**
   (the previous capture was the No-Hardware dashboard fallback).
6. **Loadable pipelines for Enigma D, K and M3** (`f57ed3a`): new `Alpha26M3NavalVariant`
   (rotors I–VIII + UKW-B/C), catalog definitions `enigma-m3-naval`, `enigma-d-commercial`,
   `enigma-k-commercial` (commercial rotors I–III + driven/commercial UKW, no plugboard);
   Configurations slice promotes them to catalog-driven entries with period photos; model tests
   extended (catalog 15 → 18 definitions).
7. **Map place descriptions enriched** (`a88bf6e`): all 15 locations now carry 2–4 sentence
   library-consistent prose; the list+detail column is wrapped in a ScrollViewer so longer text
   cannot clip.

## Verification

- Full suite green: **Models 64 / UI 23 / Integration 8**; build 0 warnings / 0 errors.
- Screenshots recaptured for dashboard, history, timeline, configuration, configurations,
  settings, map, live model, profiles (harness scripts in `%TEMP%`).
- Markdown lint clean on all touched docs.

## Session logs

- `src\Software\GUI_App\TASK_LOG\ASSUMPTIONS.md` — A-016 added (History ungated); next ID **A-017**.
- `src\Software\GUI_App\TASK_LOG\TIMELOG.md` — punch-list round entries.
- `src\Software\GUI_App\TASK_LOG\CONTENT_INTEGRATION.md` — D/K/M3 pipeline status.

## Open items (carry forward)

- Stryker harness anomaly on net11.0/xunit.v3 (documented, not fixed).
- Velopack release artifacts unsigned; repack pending owner decision on signing.
- Timeline/Map runtime library loading still awaits the §4 theatre-tagging decision in
  `CONTENT_INTEGRATION.md`.
- Remaining descriptive Configurations entries (A&B, Funkschlüssel C, Swiss-K, KD, T, Z,
  Printing, CCM, TypeX, SIGABA, NEMA) stay honest "wiring pending" until the library documents
  their wirings.
