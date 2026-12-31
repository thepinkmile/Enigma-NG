# ADR: Content API — Versioned REST Service for Educational Content

| Field | Value |
| ----- | ----- |
| Status | Draft — owner review pending |
| Project | Enigma-NG |
| Author | Jordan (Senior Software Engineer) |
| Version | 0.1.0 |
| Associated Hardware Revision | Rev A (n/a — software-only) |
| Last Updated | 2026-12-31 |
| Design-log candidate | **DEC-111** (next free id per `design\Design_Log\index.md`; DEC file intentionally NOT created until owner review) |

---

## 1. Context and decision

The app's educational content — profiles, locations, timeline events, machine
configurations, and topics — is authored as Markdown in the per-entity directory
tree `src\Data\` (30 profiles, ~37 timeline events, ~21 configuration dossiers,
plus the Topics pipeline that feeds `EnigmaNG.App\Content\topics.json`). Two
problems follow from that layout:

1. **Content is coupled to app releases.** Any correction to a biography or a
   timeline event ships only inside a new build. A museum kiosk that is
   installed once can never receive a content fix.
2. **Citations are unstructured.** The owner's citation policy requires a source
   per article. Today citations live only as free-form `## Sources` prose lists
   (or, in the generated Topics pipeline, inline Markdown links that the
   generator strips — Rowan's N-4/W-1 finding — which is why the History slice's
   references had to be hardcoded). Nothing machine-readable survives the
   authoring → app path.

**Decision:** introduce a new REST API project, **`EnigmaNG.ContentApi`**, sitting
next to `EnigmaNG.HardwareApi`, that hosts the app's CONTENT entities behind a
**SQLite + EF Core** backend. The `src\Data\` per-entity tree remains the
authoring format and becomes the **seed input**: ContentApi imports it on demand
and then serves it as versioned, queryable data. The app consumes ContentApi
through an `IContentClient` with an embedded-seed fallback chain so the museum
kiosk keeps working fully offline.

Content versions become **independent of app releases**: the SQLite database (or
a content snapshot exported from it) can be updated on the kiosk without
redeploying the application.

## 2. Project layout

```
src\Software\GUI_App\
  EnigmaNG.HardwareApi\        (existing — DEVICE/RUNTIME data only)
  EnigmaNG.ContentApi\         (NEW — CONTENT data: profiles, locations,
                                timeline, configurations, topics)
    EnigmaNG.ContentApi.csproj   (Web SDK console, net11.0)
    Program.cs                   (minimal-API host, migration + seed bootstrap)
    Entities\                    (EF entity classes)
    ContentApiDbContext.cs       (EF Core DbContext, SQLite)
    Migrations\                  (EF Core migrations, embedded in assembly)
    Seeding\
      DataDirectorySeedLoader.cs (parses src\Data\*.md into entities)
    appsettings.json             (defaults: URL, DB path, seed directory)
```

Rationale for a separate project rather than endpoints inside
`EnigmaNG.HardwareApi`: the Hardware API's charter is device/runtime data
(mockable stand-in for the Pi REST API) and deliberately excludes content; the
Content API has a different lifecycle (content can change far more often than
firmware), a different persistence story (SQLite vs. in-memory simulation), and
a different deployment (it may run on the kiosk itself). Splitting keeps both
charters clean and lets the two services be versioned and updated separately.
Both projects register in `Enigmatic.slnx`.

The service listens on `http://127.0.0.1:5218` by default
(HardwareApi owns 5219), overridable via `EnigmaNg:Url`.

## 3. EF model

Namespace `ThePinkMile.Enigmatic.ContentApi.Entities`. All entities carry a
stable string `Id` (the source-file slug), a `ContentVersion` (integer, bumped
on every seed import that changes the row), and `UpdatedUtc`.

| Entity | Key fields | Notes |
| ------ | ---------- | ----- |
| `Profile` | `Id`, `Name`, `Summary`, `WhenText`, `WhereText`, `Latitude?`, `Longitude?`, `ImagePath`, `ImageCaption`, `BodyMarkdown`, `RelatedIds` (CSV), `SourceFile` | Maps 1:1 to `src\Data\profiles\*.md`. GPS parsed from the `Where` metadata field where present (drives the Map slice). |
| `MachineLocation` | `Id`, `Name`, `Latitude`, `Longitude`, `Description`, `SourceFile` | Extracted from profile/timeline `Where` fields; distinct rows per named location (Bletchley Park, Baghdad, Bletchley hut sites…). Map slice pins. |
| `TimelineEvent` | `Id`, `Title`, `WhenText`, `SortKey?` (nullable ISO date for chronology; null = "c. 9th century" style fuzzy dates sort to bounds), `WhereText`, `Latitude?`, `Longitude?`, `BodyMarkdown`, `RelatedIds`, `SourceFile` | Maps `src\Data\timeline\*.md`. |
| `MachineConfiguration` | `Id`, `Name`, `Description`, `VariantId?`, `BodyMarkdown`, `SourceFile` | Dossier companion to `ConfigurationCatalog` entries in `EnigmaNG.Models`; `VariantId` links a dossier to the runnable definition id when one exists (`enigma-i-wehrmacht`, `enigma-m4-naval`, …). Catalog *behavior* stays in Models; this entity carries the prose. |
| `Topic` | `Id`, `Title`, `Summary`, `WhenText`, `WhereText`, `ImagePath`, `ImageCaption`, `BodyMarkdown`, `SectionsJson` | Mirrors the Topics pipeline output (`topics.json`) so the API can replace the embedded JSON as the Learn slice's source. |
| `TopicReference` | `Id` (PK), `TopicId` (FK), `Ordinal`, `Citation`, `Url?`, `SourceFile?` | **Structured References list — the owner's citation policy made machine-readable.** One row per source per topic/article; `Citation` is the human-readable source, `Url` the resolvable link. Owned collection `Topic.References`. |

Design notes:

- **BodyMarkdown** keeps the prose verbatim (front matter already parsed into
  typed columns); the app renders it. We deliberately do not fragment prose into
  per-paragraph rows — paragraphs are presentation, not data.
- **`SectionsJson`** on `Topic` preserves the pipeline's section structure
  (heading + paragraphs) for consumers that want typed sections; it is the
  serialized form of the current `topics.json` `sections` array.
- **Related cross-links** (`RelatedIds`) are CSV of target ids on the skeleton
  for simplicity; a later wave may promote them to a join table if the app needs
  bidirectional graph queries.
- Enum-free skeleton: no owned enums in the first migration so the schema stays
  stable across waves.

## 4. SQLite file location and migrations strategy

- **File location:** configurable via `EnigmaNg:ContentDb`. Default:
  `%LOCALAPPDATA%\EnigmaNG\content.db` on Windows,
  `~/.local/share/enigma-ng/content.db` on Linux (kiosk). The directory is
  created on demand. A development override (`--content-db path` or env var)
  keeps test runs hermetic.
- **Migrations:** EF Core Code-first migrations (`Migrations\` folder, embedded
  in the assembly — no `dotnet ef` needed at runtime). On startup the host calls
  `Database.Migrate()`, so deploying a new ContentApi build upgrades the schema
  automatically. Migrations are **schema-only**; content changes travel through
  the seed importer, never through migrations (a migration that mutates content
  would re-couple content to releases — the exact thing this ADR removes).
- **Content updates:** `dotnet run -- --seed <dir>` (or re-running with the seed
  flag) upserts entities from `src\Data\` and bumps `ContentVersion` per changed
  row. The kiosk can equivalently receive a `.db` file or an exported snapshot;
  either way the app-visible contract is the REST surface below.

## 5. Seed import from `src\Data\`

`DataDirectorySeedLoader` walks the per-entity directories
(`profiles\`, `timeline\`, `configurations\`, `topics\`) and parses each
Markdown file:

1. `| Field | Value |` metadata table → `Who`/`What`/`When`/`Where`/`Related`
   become `Name`/`Summary`/`WhenText`/`WhereText`/`RelatedIds`.
2. `Where` GPS patterns (`51.9981°N, 0.7411°W`) → `Latitude`/`Longitude`;
   named places additionally upsert `MachineLocation` rows.
3. `## Sources` section → parsed into `TopicReference`-style entries for topics
   (citation + optional URL); for other entities retained in `BodyMarkdown`.
4. Remaining prose → `BodyMarkdown` verbatim.

The loader is a **stub-quality first wave**: correct on the current corpus shape,
tolerant of unknown fields, and reporting skipped files rather than failing the
import. Full-fidelity parsing (inline images, nested tables) is a later wave.

## 6. REST surface

Read-only in the first wave (content authoring stays in git):

| Endpoint | Purpose |
| -------- | ------- |
| `GET /health` | Liveness + content stats (entity counts, schema version). |
| `GET /api/content/{entity}` | Collection: `profiles`, `locations`, `timeline`, `configurations`, `topics`. Collection-level `ETag` (hash of row ids + `ContentVersion`s); `304` on `If-None-Match`. |
| `GET /api/content/{entity}/{id}` | Single item by slug id. Item `ETag` = hash of the row's `ContentVersion` + `UpdatedUtc`; honors `If-None-Match` → `304`. `404` for unknown ids. |

Unknown `{entity}` segments return `404` with a fixed error body (no reflection
over entity types by arbitrary name — the route table maps the five known
entities explicitly).

**Versioning strategy for independent content versions:**

- Every row carries `ContentVersion`; every response embeds it, and the HTTP
  `ETag` derives from it. Clients (the app's `IContentClient`) cache locally and
  revalidate with `If-None-Match`, so kiosk refreshes are cheap.
- A whole-content version is exposed at `GET /health` (max `ContentVersion` +
  row counts), letting an operator diff "installed content" vs. "latest content"
  and copy a new `.db`/snapshot when they differ — content updates without app
  updates.

## 7. App side: `IContentClient` and fallback chain (later wave — design only here)

The app (EnigmaNG.App) gains an `IContentClient` abstraction:

```
IContentClient
  Task<ContentSnapshot> GetProfilesAsync(CancellationToken)
  Task<ContentSnapshot> GetTopicsAsync(CancellationToken)
  ... (per entity)
```

Resolution order (the **fallback chain**):

1. **Live API** — probe `GET /health` at the configured URL (short timeout).
   On success, serve from REST, caching responses to disk keyed by `ETag`.
2. **Cached snapshot** — if the API is unreachable but a cached snapshot exists
   from a previous successful sync, serve the cache (stale-while-error).
3. **Embedded seed** — the app ships the current `src\Data\` corpus (or the
   flattened `topics.json`-style snapshot) as embedded resources, exactly as
   today. This is the museum-kiosk floor: with no network at all the app is
   fully functional.

Failure modes and handling:

| Failure | Behavior |
| ------- | -------- |
| API down / timeout at startup | Fall through to cache, then embedded seed. No user-visible error; a dashboard chip may show "content: offline copy". |
| API returns 5xx | Same fall-through; cached ETags retained for later revalidation. |
| `304` on revalidation | Keep cached copy (cheapest path). |
| Partial entity missing in API response | Per-entity fallback, not whole-client: profiles can come from the API while topics fall back to embedded seed. |
| Schema drift (old cached snapshot, new API) | Cached snapshot stores its schema version; mismatched versions invalidate the cache and drop to embedded seed rather than mis-parsing. |
| Seed DB corrupt/locked | ContentApi recreates from seed on next `--seed` run; app never writes to the DB, only reads REST. |

The app **never** opens the SQLite file directly — REST is the only contract, so
the DB file stays a ContentApi implementation detail.

## 8. Citations pipeline (Rowan N-4/W-1)

Finding recap: the Topics generator strips inline Markdown links from article
bodies (so in-prose citations vanish), and the History slice's references had to
be hardcoded because no structured source data survived authoring.

Fit with ContentApi:

- The `Topic` entity's **`References` list is structured data** (§3): every
  topic/article carries its sources as rows (`Citation`, `Url`, `SourceFile`),
  independent of prose rendering. The generator may keep stripping inline links
  from `BodyMarkdown` — that is now *correct*, because the citations live
  beside the body, not inside it.
- The seed loader harvests `## Sources` sections from `src\Data\topics\*.md`
  (and the references section of generated topics) into `TopicReference` rows.
- The app's History/Topics slices should read references from
  `GET /api/content/topics/{id}` instead of hardcoded lists, satisfying the
  owner's "sources per article" policy mechanically: a topic with zero
  `TopicReference` rows is a lint-visible content defect, not an invisible one.
- Later wave: apply the same structured-reference treatment to profiles and
  configuration dossiers (`## Sources` already exists in those files).

## 9. Consequences

- **Positive:** content versioned and updatable independently of app releases;
  offline kiosk floor preserved; citations machine-readable and enforceable;
  Hardware API charter untouched.
- **Negative / cost:** a second service to run and test; SQLite adds a
  persistence layer the Hardware API doesn't have; the seed parser is a new
  maintenance surface tied to the Markdown corpus shape.
- **Mitigations:** minimal-API keeps ContentApi tiny (~few hundred LOC); the
  embedded-seed fallback means ContentApi is an enhancement, not a dependency;
  parser is tolerant and reports skips.

## 10. Out of scope (later waves)

- Wiring the app to `IContentClient` (explicitly deferred).
- Write endpoints (POST/PUT content) — authoring stays in git.
- Full-text search, FTS5 indexes.
- Promoting `RelatedIds` to a join table; structured references for
  non-topic entities.
- DEC-111 filing in `design\Design_Log\` — pending owner review of this ADR.