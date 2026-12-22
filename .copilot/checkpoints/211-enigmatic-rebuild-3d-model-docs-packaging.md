# Checkpoint 211 - Enigmatic app rebuild: owner-feedback remediation, 3D Live Model, docs/packaging stretch tasks

**Recorded:** 2026-12-22 (autonomous week session, 2026-12-22 -> 2026-12-30 09:00 UTC deadline)
**State:** All owner feedback items and all stretch tasks are implemented and committed locally
on branch `feature/ai-app-gen` (local commits only; NO push, per owner). The app is renamed
**Enigmatic** (namespaces `ThePinkMile.Enigmatic`), the solution is `.slnx` with six publish
profiles (win/linux/osx x64+arm64), and every screen matches the wireframe intent: real map with
zoom/pan, zoomable three-track timeline, full profile biographies, historical-only configurations
with a visual setup chain and set-as-current handoff, hardware configuration catalogue, and a
software-rendered **3D Enigma viewport** in the Live Model. Docs (USAGE.md with real screenshots,
Doxygen API docs) and packaging (Velopack, Stryker baseline) are in place. Build 0 warnings;
Models 57 / UI 20 / Integration 8 tests green.

## 1. Session shape

The owner left for the Christmas holidays and asked for one week of uninterrupted autonomous work
(until 2026-12-30 09:00 UTC) with: keep iterating, never stop, recreate the wireframe renders,
"slick" UI, log assumptions instead of asking questions. Mid-task the owner returned briefly with
a large feedback list (missing map background, images not showing, text overflow, one-sentence
bios, incomplete pipelines, "boxes and lines" instead of a 3D model, black text, confusing
"Reduce motion", configurations flow) plus structural demands (rename, namespaces, .slnx,
multi-OS builds) and tool unblocks (Stryker/Velopack via NuGet; Doxygen portable and built-in
Windows screenshot tools in `%TEMP%`; no environment changes or installs).

## 2. Delivered (commit order, all on `feature/ai-app-gen`)

1. Content integration pass: Profiles 12 -> 16 -> 30 with full biographies
   (`GUI_App/Content/generate_profiles.py` -> embedded `profiles.json` + `ProfileLibrary`);
   Map 9 -> 13 locations; Timeline landmark events; Configurations factual fixes.
2. `8684b4a` Enigmatic rebrand: AssemblyName `Enigmatic`, root namespace
   `ThePinkMile.Enigmatic` across all projects, image pipeline fix (forward-slash `Link`s),
   dark form-control styles (fixes black text), `MotionPreference` wiring, Profiles layout fix.
3. `7700f7a` `Enigmatic.slnx` (modern format; old .slm removed), six publish profiles,
   `RuntimeIdentifiers` for all six RIDs, docs updated.
4. `ea130d4` Timeline zoom: clamped `PixelsPerYear` (12-120), adaptive ruler, cursor-anchored
   wheel zoom + buttons; 3 tests.
5. `3c01fed` Map real background: CC BY-SA 4.0 equirectangular topographic world map (2048x1024,
   downscaled), scale+translate camera, wheel zoom around cursor, drag pan, screen-space pins.
6. `7c94b27` Historical pipelines: M4 naval, Zaehlwerk A28, Railway K and Abwehr G wirings from
   the content library as real variants (9 tests); no-notch rotor sentinel.
7. `2979fbd` Configurations restructure: educational slice historical-only (5 full-pipeline +
   3 honestly-labelled descriptive); "Set as Current Configuration" hands off to the hardware
   Configuration page; hardware page gains a "Based on configuration" catalogue with prefill,
   rotor-type lock and edit-on-top-of-base apply.
8. `c5b73bd` **3D Live Model**: `MachineViewport3D` — self-contained software 3D rasterizer
   (perspective, painter sort, normal culling, Lambert shading) with a procedural low-poly
   Enigma (body, rotor windows, plugboard, QWERTZ keys, hinged lampboard lid), drag-orbit,
   scroll-zoom, key-press + lamp animations wired to the simulator. No native deps, so headless
   tests stay safe (A-014).
9. `12b8c5c` Screenshots for all nine screens via the built-in Windows `PrintWindow` API
   (owner-waived tooling), embedded in `docs/USAGE.md`; Map avares crash fix
   (`Bitmap("avares://...")` is a FILE-PATH constructor — use `AssetLoader.Open` + stream);
   `--slice <SliceId>` startup deep-link for capture automation.
10. `c852303` Doxygen 1.18.0 portable (in `%TEMP%`) generates `docs/api/html` (committed);
    Doxyfile project renamed; one doc-comment warning fixed.
11. Stryker baseline: Models test project migrated MTP -> VSTest-compatible runner; solution-level
    `stryker-config.json`; baseline run recorded in `docs/MUTATION_TESTING.md` — 715 mutants,
    all reported "survived" (0%), which a manual mutation sanity check proves is a harness
    anomaly (a deliberate RotorStage mutation kills 2 tests), suspected net11.0/xunit.v3 issue.
12. `0ff1bcd` Velopack: NuGet hook `VelopackApp.Build().Run()` in `Program.Main`; verified
    `vpk pack` chain produces `Enigmatic-win-Setup.exe` / Portable.zip / full nupkg (~260 MB,
    unsigned, kept in `%TEMP%`, not committed) (A-015).
13. `1fd157d` Timeline enriched 17 -> 30 events with library-sourced dates/facts.
14. `e54cd02` **Critical image fix**: `EmbeddedImageConverter` decoded via
    `new Bitmap("avares://...")` (file-path constructor) so portraits silently never rendered
    in the running app — root cause of the owner's "no images showing". Now decodes from the
    `AssetLoader.Open` stream. All screenshots recaptured with real portraits/photos.
15. StageChain control: colour-coded chip-and-arrow pipeline visual on the Configurations detail
    (the owner's "visual representation of the setup").

## 3. Standing constraints for the remainder of the week

- Branch `feature/ai-app-gen` only; `git add` + local commit; **never push**. Commit trailer
  `Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>`.
- No environment changes/installs. Portable tools live in `%TEMP%` (Doxygen, vpk, stryker,
  capture scripts). NuGet additions were owner-waived (Stryker, Velopack, coverlet.collector).
- Screenshots: launch `EnigmaNG.HardwareApi.exe` first, then `Enigmatic.exe --slice <Screen>`,
  capture with PrintWindow (`PW_RENDERFULLCONTENT`); harness script pattern documented in
  `docs/USAGE.md` §8.
- Tests: Models/UI/Integration all run via `dotnet test` now (Models migrated off MTP).
  Markdown lint: `.\node_modules\.bin\markdownlint.cmd <files>`.
- Log assumptions in `src/Software/GUI_App/TASK_LOG/ASSUMPTIONS.md` (next ID: **A-016**) and keep
  `TIMELOG.md` current; owner reads these on return.
- Known open items if time remains: full runtime content-library loading for Timeline/Map
  (theatre-tagging decision in `TASK_LOG/CONTENT_INTEGRATION.md` §4); Stryker harness investigation
  on net11.0; Velopack code signing (needs owner cert); further wireframe-fidelity polish.

## 4. Verification snapshot (2026-12-22)

- `dotnet build src/Software/GUI_App/Enigmatic.slnx` — 0 warnings, 0 errors.
- Models 57, UI 20, Integration 8 — all green.
- All nine `docs/images/*.png` recaptured at 1280x720 with the fixed image pipeline; visually
  verified (dashboard gauges + thermal graph, history dossier photo, configuration catalogue,
  3D Live Model, three-track timeline, world map + pins + place photo, profiles portraits,
  configurations setup chain, settings dark styles).
- Velopack 1.0.0 win-x64 release packed successfully in `%TEMP%\enigmatic-releases`.

## Settled context (carried forward)

- Git is owner-only for the mainline; this branch's local commits were explicitly authorised.
- Offline model policy: omit model parameters on all spawns.
- Next DEC entry after DEC-110: DEC-111. Next checkpoint number: 212.
