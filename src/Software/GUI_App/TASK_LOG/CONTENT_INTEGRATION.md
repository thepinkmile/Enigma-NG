# Content Library Audit & In-App Integration Plan

> Companion to `DECISIONS.md` (formerly `ASSUMPTIONS.md`) / `TIMELOG.md`. Records the state of the educational
> content library at `src\Data` and the plan to surface it inside the app. Written during
> the 2026-12-22 → 2026-12-30 rebuild so the owner can review on return.

---

## 1. The content library already exists and is rich

`src\Data` is a complete, well-sourced educational dataset (master index:
`src\Data\index.md`). It is **original prose with citations**, not copied text, and the
images are PD / CC / CC0 / OGL (see `src\Data\images\manifest.md`).

| Folder | Count | Contents |
| ------ | ----- | -------- |
| `profiles/` | 30 | Julius Caesar → Alan Turing; includes Rejewski, Różycki, Zygalski, Welchman, Knox, Denniston, Travis, Hinsley, Milner-Barry, Lever Batey, Korn, Schmidt, Fasson & Grazier, etc. |
| `timeline/` | ~37 | c. 700 BC → 2021: Caesar, al-Kindi, Alberti, Trithemius, Vigenère, Babbage, Polish Enigma break (1932), Bletchley Park (1939), first Bombe (1940), U-110/U-559 captures, M4 blackout (1942), Kursk, D-Day, Pyry, SIGABA, TypeX, NEMA/Spanish break, Ultra declassification (1974), Turing pardon (2013), Turing law (2017), Turing £20 note (2021). |
| `configurations/` | ~21 | Every major machine: Enigma A/B/C/D/G/I/K/KD/M3/M4/T/Z/Zählwerk, NEMA, SIGABA, TypeX, Combined Cipher Machine, plus `rotor_configurations.md` (38 KB) and `enigma-ng-custom.md` (the owner's machine). |
| `images/` | 33 + manifest | Portraits, machine photos, components, locations — all licence-tracked. |

Each document follows a consistent shape: a `| Field | Value |` metadata table
(`Who` / `What` / `When` / `Where` / `Related`), embedded images, prose sections, and a
`## Sources` list. `index.md` already defines the **Application View Mapping**:

| App view | Source | Ordering |
| -------- | ------ | -------- |
| Timeline | `timeline/` | `When` (chronological) |
| Map | `profiles/` + `timeline/` | GPS in `Where` |
| Profiles | `profiles/` | `Who` |
| Configurations | `configurations/` | `What` |

**Conclusion:** the owner's "add educational content if we don't already have" is largely
satisfied at the library level. What remains is surfacing it in the app.

---

## 2. The gap

The app's educational slices (Timeline, Map, Profiles, Configurations) currently render
**representative hardcoded content** in their view-models — not the library. So the rich
dataset is not yet visible in the running app.

---

## 3. Integration plan (recommended)

### 3.1 Make the library reachable by the app

`src\Data` lives outside the app's build output, so a published/installed app cannot read
it from a relative path. Two viable options:

- **A. Embed as Avalonia resources (recommended).** Mirror the image approach already used:
  link the markdown + images into the app as `AvaloniaResource` (e.g.
  `Link="Content\Timeline\%(Filename)%(Extension)"`), then load via
  `AssetLoader.Open("avares://GUI_App/Content/Timeline/….md")`. Self-contained, no runtime
  path dependency. Cost: ~90 small `.md` files embedded (text compresses well).
- **B. Build-time JSON snapshot.** A pre-build step (or committed artefact) flattens the
  library into one `content.json` the app embeds and deserialises. Faster runtime, but adds
  a build step and a second source of truth.

### 3.2 Content service

Add a `IContentLibrary` service (GUI_App) that:

- enumerates the embedded content,
- parses the `| Field | Value |` metadata table + prose (the format is uniform),
- exposes typed records (`TimelineEntry`, `ProfileEntry`, `ConfigurationEntry`) with
  `When`/`Where`/`Who`/`What`/`Related`/`Sources`/`Image`.

### 3.3 Per-view loaders

- **Profiles** — cleanest fit: library profiles map 1:1 to the Profiles slice (already shows
  portraits + attribution). Load the 30 profiles instead of the 12 hardcoded.
- **Configurations** — map `configurations/*.md` to the Configurations slice (complements the
  M6 `MachineDefinition` catalogue with the prose dossier per machine).
- **Map** — `Where` already carries GPS coordinates (e.g. Bletchley `51.9975°N, 0.7406°W`);
  parse them to place richer pins than the current 9 hardcoded locations.
- **Timeline** — **needs a design decision** (see §4): the library is chronological and not
  theatre-tagged, but the rebuilt Timeline view is three theatre tracks.

### 3.4 Effort / risk

Profiles is a small, low-risk win. Timeline is the only view that needs a structural
decision before wiring. Full integration is a multi-slice task best done as its own focused
pass (with fresh context), not folded into another milestone.

---

## 4. Open design decision — Timeline theatre mapping

The rebuilt Timeline (wireframe 05) shows three tracks: **German / Asian-Pacific / Allied**.
The library timeline is chronological across all eras and theatres without theatre labels.
Options for the owner to choose:

1. **Tag library entries with a theatre** (add a `Theatre` field to each `timeline/*.md`) and
   drive the three tracks from the library — most faithful, requires editing ~37 files.
2. **Keep the curated three-track milestones** as-is and add a fourth chronological
   "All eras" track sourced from the library.
3. **Derive theatre heuristically** from `Where`/`Who` (brittle; not recommended).

Until this is decided, the Timeline view keeps its curated milestone set.

---

## 5. Status

- Library: **complete and rich** — and grown during the rebuild: researched events added for
  PURPLE/Magic (1940), Banburismus (1941), Colossus/Tunny (1943-44) and Midway/JN-25 (1942).
- In-app surfacing: **Profiles done** (full biographies via `Content/profiles.json` +
  `ProfileLibrary`, 33 profiles incl. Tutte, Flowers and Grotjan; live name/role search;
  20 portraits, the rest manifest-researched as licence-unavailable). **Timeline** carries
  40+ curated three-track events with library-sourced dates/facts and period photographs
  (15 events); full runtime library loading still awaits the §4 theatre-tagging decision.
  **Map done** — 15 locations with enriched descriptions, related-timeline-event
  cross-references, alliance filters and centre-on-select camera.
  **Configurations** lists every library-documented historical machine (19 entries) with
  period photographs (incl. Typex Mark XXII and SIGABA M-134-C, CC-licensed), setup chains
  and rotor-spec tables; per-machine prose dossiers (11 machines) live in the History
  slice. Enigma D, K, M3, KD, Swiss-K and Tirpitz carry **loadable pipelines**; the Enigma
  Z wirings are documented but its driven UKW is not an involution (the model's reflector
  contract requires one), and the 28-contact A&B/C machines plus the TypeX/SIGABA/NEMA/CCM
  families stay descriptive until modelable wirings exist.
- No library content was rewritten; the library is used read-only as the source of truth
  (new events follow its format and citation conventions).

---

## 6. Canonical location registry (2027-01-01 fix wave — Sam)

**Problem (location research report 2027-01-01):** the seed loader extracted one
`MachineLocation` row per DOCUMENT from free-text Where strings — ~80 near-duplicate rows
(Bletchley alone had 3), multi-place Where strings produced one junk row, 10 coordinate pairs
in the broken `-77.03°W` double-sign format were silently dropped, and the Map slice carried
hardcoded pins that had drifted from the corpus (Midway −177.38 vs content −178.5).

**Design (owner rulings 2027-01-01: reference-not-duplicate, parser-side fixes, verification
status, hold configurations/topics entity seeding):**

- **`src\Data\locations.json`** — the canonical registry: slug → Name + WGS84 lat/lon +
  source URL + source + verification (`Verified` / `Approximate` / `Unverified`) + curator
  note + resolution aliases. 100 entries: 89 verified, 8 approximate (area/sea markers),
  3 unverified (Sponheim Abbey, Oleksandrivka, Naval Communications Annex — content values
  kept, never guessed; UI chip wiring pending). Coordinates live here ONLY — content entities
  reference location entities.
- **`EnigmaNG.ContentApi\Seeding\LocationRegistry.cs`** — registry parsing + Where-text
  resolution (segment split, bracketed curator annotations ignored, nearest-canonical-
  coordinate wins when several places share a clause) and **`WhereGeoParser`** — accepts the
  hemisphere convention AND the legacy double-sign form (normalised, raw text preserved,
  rejections logged — never silently dropped). Schema-free pure logic, deliberately kept out
  of the EF model so it survives the TPH/EAV storage rework (ContentApi ADR v2) unchanged;
  no new columns or migrations — current schema only.
- **Seed loader** — `UpsertLocationsAsync` upserts one row per registry entry (Id = slug),
  attributes each entry to the first referencing profiles/timeline document (SourceFile +
  description), and PRUNES rows the registry no longer lists (the Bletchley convergence).
  Profiles/timelines keep their first-pair Latitude/Longitude, now populated for the former
  double-sign documents too. Configurations/topics entity seeding stays on hold per owner.
- **App convergence** — `EnigmaNG.App\Content\GeoRegistry.cs` reads the SAME file (embedded
  as `avares://EnigmaNG.App/Content/locations.json`); `MapViewModel`'s 19 curated pins take
  their coordinates exclusively from the registry (hardcoded constants removed — Cape Matapan
  moved 34.90→36.3855, Midway −177.38→−177.3679). Unknown slugs throw; no fallback constants.
- **Content corrections** — E1–E8 from the research report applied to `src\Data` markdown
  (Pyry, Brescia, Midway, U-559 ×3, Delft/The Hague split, Berlin-Tempelhof ×5 canonicalised,
  North Sea/Baltic relabelled) plus the 10 double-sign rows normalised; every change records
  the original raw value inline (`[corrected 2027-01-01: raw …]`) and in the registry note.
  E5 (Różycki loss point) is marked unverified in content, not seeded (owner decision).
- **Tests** — `ContentApiGeoSeedTests` (parser variants incl. rejected/ambiguous forms,
  resolution/dedup/convergence, prune, double-sign entity coordinates) and
  `MapRegistryConvergenceTests` (B5: pins == registry, Midway/Matapan regressions,
  verification status, throw-on-unknown-slug). `ContentApiSeedTests` fixture updated to the
  registry shape.

**Status:** wave complete in worktree `wt-sam-geo` (branch `squad/sam-geo-fix`); build
0 warnings/0 errors; Models 70/70, UI 258/258, Integration 44/44. Remaining known gaps
(documented, not guessed): Riverbank/"Abbey Potomac", Elmers School annexe, Gayhurst
outstation, Boxmoor, Marylebone — mentioned without coordinates and not resolvable via
Nominatim; no registry rows. Bletchley Park expert review pass planned before final v1.
