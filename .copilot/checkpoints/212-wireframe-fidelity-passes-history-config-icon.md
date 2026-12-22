# Checkpoint 212 - Wireframe-fidelity passes 2-3: per-machine History, configuration panels, icon, gauges

**Recorded:** 2026-12-23 (continuation of the autonomous week; supersedes nothing in 211)
**State:** Second and third wireframe-fidelity passes are complete on `feature/ai-app-gen`
(local commits, no push). Every screen now mirrors its wireframe render closely; all three
test suites green (Models 57 / UI 23 / Integration 8); build 0 warnings.

## What changed since checkpoint 211

1. **Critical image fix** (`e54cd02`): `EmbeddedImageConverter` decoded via the file-path
   `Bitmap("avares://...")` constructor, so portraits/place photos silently never rendered in
   the running app — the root cause of the owner's "no images showing" report. Now decodes from
   the `AssetLoader.Open` stream. All nine screenshots recaptured with real imagery.
2. **History** (`0051490`): rebuilt as per-machine dossiers (Enigma I, M4 Shark, Abwehr G,
   Zählwerk A28, Railway K) with a machine ComboBox, library-sourced prose, period photographs
   and per-machine rotor/reflector spec tables resolved through the variant registry.
3. **Configurations** (`67bbfae`, `15b2a4a`, `9753b06`): rotor-specification table (wiring /
   turnover / notes), period photographs, StageChain visual pipeline, and the full historical
   machine list (16 entries: 5 pipelined + 11 descriptive + TypeX/SIGABA/NEMA).
4. **Configuration (hardware)** (`79df928`): Steckerbrett 26-socket grid (amber when cabled)
   and a key-space calculation panel (rotor order x ring x start x reflector x plugboard),
   recomputed on selection changes.
5. **Timeline** (`1fd157d`, `8969763`): 33 events including library-researched PURPLE/Magic
   (1940), Banburismus (1941) and Colossus/Tunny (1943); three new library documents added to
   `src/Data/timeline` and indexed.
6. **Map** (`f63fb04`): Dollis Hill and Washington D.C. pins for the new events.
7. **Dashboard** (`95237ce`): CPU/RAM as ring gauges (amber/cyan) replacing progress bars.
8. **Branding** (`725d0f8`): generated app icon (amber rotor ring, System.Drawing only) wired
   as `ApplicationIcon` + window icon; Velopack 1.0.0 release repacked with it.
9. **Docs**: Doxygen regenerated (`ff5b9cd`); USAGE.md screen guide refreshed; TASK_LOG
   (TIMELOG + A-014/A-015) current.

## Verification snapshot (2026-12-23)

- Build 0 warnings / 0 errors; Models 57, UI 23, Integration 8 — all green.
- Screenshots recaptured and visually verified against the wireframe renders
  (`design/Software/GUI_App/Wireframes/renders/`).
- Velopack win-x64 1.0.0 repacked in `%TEMP%\enigmatic-releases` (unsigned).

## Open items (unchanged from 211 §3 plus)

- Stryker harness anomaly on net11.0 (documented in `docs/MUTATION_TESTING.md`).
- Full runtime content-library loading for Timeline/Map (theatre-tagging decision,
  `TASK_LOG/CONTENT_INTEGRATION.md` §4).
- Velopack code signing needs an owner certificate.
- Next checkpoint number: 213. Next assumption ID: A-016.
