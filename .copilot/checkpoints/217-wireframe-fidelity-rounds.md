# Checkpoint 217 — Wireframe-fidelity rounds 6–12

- **Date:** 2026-12-23 (UTC)
- **Branch:** `feature/ai-app-gen` (local commits only — no push)
- **Deadline:** 2026-12-30 09:00 UTC (standing owner directive: keep iterating; do not stop)
- **Previous checkpoint:** 216 (map cross-refs, motion preference, packaging gate)

## What this checkpoint covers

A systematic screen-by-screen comparison of every implemented slice against
`design\Software\GUI_App\Wireframes\renders\`, fixing fidelity gaps:

1. **Dashboard** (`756d354`) — Signal Encoder panel gained wireframe-faithful detail rows
   (CPLD state, encoded-message count, last-encode latency; demo-labelled under Demo
   telemetry, honest placeholders in educational mode); Recent Activity fills with
   timestamped synthetic entries in demo mode.
2. **Content** (`f6fe73f`) — Tommy Flowers PD portrait sourced from Wikimedia Commons;
   manifest updated (Flowers added; Tutte/Grotjan recorded as researched-no-free-image);
   profiles.json regenerated (33 profiles, 20 with images).
3. **Configurations** (`573207c`) — list rail moved to the right per wireframe 08.
4. **Map** (`44d63ac`) — alliance filter chips (All/Allied/Axis) narrowing pins + list with
   selection fallback; on-map legend (honest two-alliance data model).
5. **Timeline** (`ffd7260`) — event titles appear on markers when zoomed ≥60 px/yr
   (wireframe-05 card feel, graceful dots at full range).
6. **Profiles** (`e8849d8`) — list rail moved to the right per wireframe 07.
7. **Hardware Configuration** (`501d795`) — rotor section rebuilt as side-by-side
   BLATT I/II/III + UKW cards per wireframe 03; fixed wiring shown as a bold label when
   Historical mode locks the rotor type.

Live Model (04) reviewed and intentionally left as-is: the owner exempted the 3D
visualisation from strict wireframe fidelity.

## Verification

- Full suite green throughout: **Models 70 / UI 26 / Integration 8**; build 0 warnings.
- Screenshots recaptured per changed slice (dashboard ×3, configurations, map, timeline,
  profiles, configuration-in-hardware-mode via `cap-config-hw.ps1`).
- Doxygen regenerated — output unchanged (already current).
- Markdown lint clean on touched docs.

## Session logs

- TIMELOG rounds 6–12 entries committed with each round.
- ASSUMPTIONS next ID **A-017** (none added this batch).

## Open items (carry forward)

- Stryker harness anomaly (stopgap: targeted manual mutation probes).
- Velopack artifacts unsigned; owner cert decision pending.
- Timeline/Map runtime library loading awaits the CONTENT_INTEGRATION §4 theatre-tagging decision.
- Enigma Z pipeline blocked on the reflector-involution contract; 28-contact A&B/C and
  TypeX/SIGABA/NEMA/CCM families stay descriptive.
