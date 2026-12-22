# GUI App Rebuild — Time Log

> Task window: **2026-12-22 14:58 UTC (start, owner-advanced) → 2026-12-30 09:00 UTC (hard end).**
> Owner instruction: keep working for the full duration; once all specified work is exhausted,
> refactor and improve style/functionality until the end time.

| Date (UTC) | Session focus | Notes |
| --- | --- | --- |
| 2026-12-22 | 14:58 start. M0 scaffold: placeholder recycled, 6-project solution created (GUI_App, Models, HardwareApi, 3 test projects), task log established. | First commit `1881ba3` (sibling layout). |
| 2026-12-22 | ~16:20 owner correction: all projects must live INSIDE `src\Software\GUI_App\`. Restructured (M0 files moved, paths updated, A-001 rewritten). Commit `2123240`. | Clean restructure commit, no M1 content mixed in. |
| 2026-12-22 | ~17:00 M1 model layer: alphabets (10/26/64), validated wirings (involution enforcement), generic rotor stages, configurable stepping engine (classic carry + multi-bidirectional rules), configurable signal pipeline (movable/multi-pass plugboards, 0-1 reflectors), simulator with signal trace, variant plugin contract + registry with assembly discovery, built-in variants (Alpha26 historical I-V + UKW A/B/C from `src/Data`, Numeric10, Base64-64), serializable machine definitions. Golden vectors oracle-verified against the CodeBreakers reference (no-plugboard only — see A-006). 39 unit tests green; integration + UI suites green. Scaffold markers retired to `.recycle-bin\m1-scaffold-retired\`. | M1 commit `82d5fdb`. |
| 2026-12-22 | ~17:20 M2 stand-in REST API: IHardwareService + SimulatedHardwareService (INA219 telemetry per Design_Spec, canonical configuration store, programming stub), endpoint set (/health, /api/hardware/status, /api/telemetry, /api/configuration GET/PUT, /api/programming/*), Reqnroll BDD feature + steps (WebApplicationFactory, per-scenario isolation). 7/7 integration green; full solution builds 0 warnings; Models 38 + UI 1 green. | M2 commit `e9b950d`. |