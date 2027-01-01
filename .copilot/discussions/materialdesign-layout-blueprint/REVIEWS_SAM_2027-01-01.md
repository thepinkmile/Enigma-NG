# Sam — Blueprint Review: Map/Geography/Platform Perspective (2027-01-01, read-only)

Builds on Alex + Rowan reviews; no repetition. Verified current state: Map slice fully hand-rolled
(`WorldMapLayer`/`GlobeLayer` draw embedded Natural Earth 110m coastlines — public domain — on a
2048×1024 equirectangular canvas with camera transform; `MapClusterer` groups pins; A8 suite pins
projection math, cluster zoom-to-centre, both flat↔globe hand-offs incl. A7 depth fix, A9 zoom
controls). ADR already carries `Latitude?`/`Longitude?` on Profile/TimelineEvent and non-null
lat/long on MachineLocation, parsed by `DataDirectorySeedLoader.ParseGps` from `Where` strings.

## A. Clarification questions for the owner

- **S-Q1 [BLOCKING] Event GPS coverage in ContentApi.** "Events included based on where they
  occurred" needs event coordinates; plumbing exists (`TimelineEvent.Latitude?`) but the seed
  loader only extracts GPS from a strict `51.99°N, 0.74°W`-pattern `Where` string. Committing to
  back-fill coordinates across the timeline corpus, and in which format do content authors write
  them? Determines "events on a map" vs "locations with a few event pins". Content-pipeline work
  (different owner) than the viewer team.
- **S-Q2 [BLOCKING] Offline map content scope.** Options differ ~100× in effort: (a) worldwide
  vector tiles z0–~14 + local style; (b) worldwide raster z0–~16 (simplest renderer, most storage);
  (c) curated regions only (Europe + key sites, a few GB). 4TB NVMe removes storage but not
  authoring/updating the pack or CM5 render cost. Renderer architecture forks here.
- S-Q3 [nice] Expected zoom depth — do Enigma-relevant sites need STREET detail? Sam's read:
  Bletchley/Cairo/Deggershof/Baghdad benefit from building-level detail at most; worldwide
  street-view is a large lift for marginal Enigma value. Country/city level skips street tile packs
  entirely. Also: "street-view level" = street-level MAP or Google-Earth-style 3D imagery? (Latter
  has hard licensing/kiosk constraints.)
- S-Q4 [nice] Attribution policy for the kiosk — OSM-derived content requires on-screen
  attribution (licence condition). Permanent attribution line acceptable, or public-domain-only
  data (today = Natural Earth class, no streets)?

## B. Implementation proposals (approve-blank)

- **S-B1 Geo Viewer: spec Rowan's UX contract now; extend the hand-rolled renderer for v1; keep a
  renderer-swap seam.** Eased continuous zoom (animated scale/translate interpolation), LOD
  thresholds (coastline → regional → pin bands keyed off scale), cluster-to-pin resolve (cluster
  radius shrinks with scale) are all contained extensions of `WorldMapLayer`/`MapViewModel`, not a
  rewrite. Define a thin `IMapRenderer` seam so a tile renderer can drop in later. New offline
  library NOT recommended for v1 (no first-party Avalonia binding; CM5 GL unvalidated; owner's Q8
  answer already sanctioned "keep hand-rolled and improve").
- **S-B2 Offline tiles: stage it.** Stage 1 (v1): downloaded higher-resolution VECTOR data —
  Natural Earth 10m coastlines (public domain, tens of MB, same ring format) + optional country/
  admin polygons; no licence, no tile server, fits the existing pipeline. Stage 2 (post-January,
  only if S-Q3 demands street detail): MBTiles-style local raster pack (easiest renderer; worldwide
  z0–16 ≈ 50–150GB; z19 packs run into TBs) or vector tiles + local style (~10–15GB z0–14 but
  needs a vector renderer we don't have). Licensing: OSM = ODbL (attribution + share-alike);
  Google Maps/Earth effectively excludes offline caching; Natural Earth = public domain. CM5: raster
  blitting cheap even software-rendered; vector/GL renderers must be benchmarked on CM5 first.
- **S-B3 A8 golden suite = regression gate for any Geo Viewer rework.** Freeze as acceptance gate
  (all A8 cases green); add new golden cases for the LOD rework: LOD-band selection at scale
  thresholds, eased-zoom interpolation endpoints, cluster-resolve scale points (cluster dissolves
  into exactly its member pins at a defined zoom), per-theatre pin rendering order. Pure-math/
  headless in the existing `MapGoldenGeographyTests` pattern — no pixel-diffing.
- **S-B4 Platform matrix: formalise the degrade ladder.** ONE capability-degrade policy: 3D Viewer
  renders TinyFFR where natives exist, else the 2D machine panel; Geo Viewer renders identically on
  all platforms (pure 2D Avalonia, no GL) unless Stage-2 picks a GL renderer. Filed idea #7: YES —
  CM5 kiosk should get the 2D machine panel as its PRIMARY LiveModel view (guaranteed experience),
  3D as bonus; workbench drag-drop UX must not depend on a renderer that doesn't exist on the kiosk.
- **S-B5 Fix `DataDirectorySeedLoader.ParseGps` sign handling BEFORE event pins become first-class.**
  Parser only matches unsigned decimals with N/S/E/W letters; the guard rejects negatives BEFORE
  hemisphere normalisation — any extension accepting signed decimals (`-73.98, 40.75`, what authors
  paste from map services) would silently drop every Western/southern-hemisphere site, recreating
  the A8 bug class on the content side. Fix: (i) regex accepts optional leading minus; (ii) move
  range validation AFTER sign normalisation (±90/±180 on signed result); (iii) golden seed-loader
  tests for signed pairs in all four sign combinations + hemisphere-letter forms. Cheap; gates
  S-Q1 back-fill.

## C. Risks / red flags

- **S-R1 (HIGH) Event-map scope creep** — "events where they occurred" is a content-corpus project
  wearing a viewer ticket. Sequence: parser fix → content GPS audit → viewer work.
- **S-R2 (HIGH) Map licensing/kiosk trap** — Google-Earth-class imagery out (ToS/offline/attribution);
  OSM in but attribution + update-policy obligations; only public-domain avoids both. Owner ruling
  needed (S-Q4) before any tile pack download.
- **S-R3 (MED) CM5 render performance unknown** for any GL/tile renderer — validate on actual kiosk
  hardware early (same gate as AvaloniaDock, Rowan R4); today's 2D renderer is the safe baseline.
- **S-R4 (MED) Renderer seam before LOD work** — `IMapRenderer` must exist before LOD logic, or it
  gets welded into ~800 lines of MapView code-behind and a future swap becomes a rewrite.
- **S-R5 (LOW) Antimeridian/hi-latitude regression surface** — new data paths keep the same
  projection contract; re-run A8 canaries (Midway, Sydney) on any new dataset import.