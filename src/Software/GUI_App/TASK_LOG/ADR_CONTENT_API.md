# ADR: Content API — Versioned REST Service for Educational Content

| Field | Value |
| ----- | ----- |
| Status | **Accepted (as DEC-111) — v2 revision** folding the owner's 11:23 UTC decisions A-018 / A-019 / A-020 (`TASK_LOG/DECISIONS.md`); DEC-111 stays as filed |
| Project | Enigma-NG |
| Author | Jordan (Senior Software Engineer) |
| Version | 0.1.0 |
| Associated Hardware Revision | Rev A (n/a — software-only) |
| Last Updated | 2027-01-01 |
| Design log | **DEC-111** (`design\Design_Log\DEC-111_contentapi-versioned-content-service-and-citations-for-all-content.md`) — stays as filed (already-approved decision). This ADR v2 carries the deltas and suggests a **DEC amendment** entry (`Amends: DEC-111`) for the Design_Log owner to file; no Design_Log file is touched here (TERTIARY). |

> **Revision note (v2, 2027-01-01):** the owner's 11:23 UTC review produced three
> architecture decisions, recorded as **A-018 / A-019 / A-020** in `TASK_LOG/DECISIONS.md`:
> (1) **A-020 generic storage** — Table-Per-Hierarchy: ONE table for all entity types
> (no per-entity tables), per-entity metadata in an EAV metadata table, EF projecting
> generic rows into concrete DTOs via per-plugin converters, with a migration path from
> the current per-entity schema (§3.1–§3.2); (2) **A-018 image blobs** — `ContentImage`
> gains the image bytes (BLOB) plus **MD5, SHA256 and SHA512**, hash-based dedup
> (filename = metadata only), and a `GET .../images/{id}/data` endpoint (§3.3, §5, §6);
> (3) **A-019 Abstractions libraries** — `EnigmaNG.ContentApi.Abstractions` and
> `EnigmaNG.HardwareApi.Abstractions` hold DTOs + interfaces shared by implementations
> and consumers; app-side content reads use clean DTOs, not `EnigmaNG.Models` behaviour
> types (§2, §7). **DEC-111 remains as filed** — an already-approved decision, not an ADR
> needing re-review; a suggested DEC amendment reference is recorded above and in §9.
>
> **Owner amendments (2026-12-31, applied throughout):** (1) separate API confirmed;
> (2) the SQLite file lives in the **ContentApi application directory**, not a user
> profile; (3) the DB is populated **externally by the owner's CI/CD pipeline** and
> shipped as a drop-in file; (4) **deduplication and cross-entity links are required**
> (citations become their own table linked to any catalog entity; profiles carry
> birth/death dates and achievements; locations dedupe); (5) **NO fallback chain** —
> API unavailable means a degraded system state on the dashboard and the Educational
> section disabled; (6) app-side wiring is **approved and implemented**, not deferred.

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
authoring format and becomes the **seed input**: the owner's CI/CD pipeline
imports it into a SQLite database file and ships that file to the deployment;
ContentApi serves it as versioned, queryable data. The app consumes ContentApi
through an `IContentClient` with **no fallback chain** (amendment 5): when the
service is unavailable the app shows a degraded system state and disables the
Educational section.

Content versions become **independent of app releases**: deploying an updated
database file to the ContentApi location is how extra/updated content reaches
the app, without redeploying the application.

## 2. Project layout

```text
src\Software\GUI_App\
  EnigmaNG.HardwareApi\                 (existing — DEVICE/RUNTIME data only)
  EnigmaNG.HardwareApi.Abstractions\    (NEW — A-019: DTOs + interfaces for
                                         the Hardware API)
  EnigmaNG.ContentApi\                  (CONTENT data: profiles, locations,
                                         timeline, configurations, topics)
    EnigmaNG.ContentApi.csproj          (Web SDK console, net11.0)
    Program.cs                          (minimal-API host, migration + seed bootstrap)
    Entities\                           (EF entity classes)
    ContentApiDbContext.cs              (EF Core DbContext, SQLite)
    Migrations\                         (EF Core migrations, embedded in assembly)
    Seeding\
      DataDirectorySeedLoader.cs        (parses src\Data\*.md into entities)
    appsettings.json                    (defaults: URL, DB path, seed directory)
  EnigmaNG.ContentApi.Abstractions\     (NEW — A-019: content DTOs + client
                                         interfaces shared by implementation
                                         and consumers)
```

**Abstractions libraries (A-019 — owner 11:23):** each API gets an **Abstractions**
project holding its **DTOs + interfaces**, referenced by BOTH the API implementation and
all consumers (app, plugins). `EnigmaNG.ContentApi.Abstractions` and
`EnigmaNG.HardwareApi.Abstractions` are the two instances. App-side content reads use
these **clean DTOs**, never `EnigmaNG.Models` behaviour types (§7) — consumers depend on
the contract, not on server-side or domain behaviour code.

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

Namespace `ThePinkMile.Enigmatic.ContentApi.Entities`. All seeded entities carry
a stable string `Id` (the source-file slug), a `ContentVersion` (integer, bumped
on every seed import that changes the row), and `UpdatedUtc`.

The table below defines the **logical** entity model — the shapes EF projects and the
REST surface serves. Under **A-020** the **physical** storage is generic: one table for
all entity types plus an EAV metadata table (§3.1), with a migration path from the
current per-entity schema (§3.2).

| Entity | Key fields | Notes |
| ------ | ---------- | ----- |
| `Profile` | `Id`, `Name`, `Summary`, `WhenText`, `BirthDate?`, `DeathDate?`, `Achievements?`, `WhereText`, `Latitude?`, `Longitude?`, `ImagePath`, `ImageCaption`, `BodyMarkdown`, `RelatedIds` (CSV), `SourceFile` | Maps 1:1 to `src\Data\profiles\*.md`. GPS parsed from the `Where` metadata field where present (drives the Map slice). **Lifecycle fields (amendment 4):** `BirthDate`/`DeathDate` from the `Born`/`Died` metadata rows, falling back to a conservative split of the `When` date span ("3 November 1874 – 14 May 1960"); `Achievements` from the `Achievements` row. Birth/death *place* links are `ContentLink` rows. |
| `MachineLocation` | `Id`, `Name`, `Latitude`, `Longitude`, `Description`, `SourceFile` | Extracted from profile/timeline `Where` fields and **deduplicated by normalized place name (amendment 4)** — many documents at Bletchley Park collapse into one row that the profile/timeline links point at. Map slice pins. |
| `TimelineEvent` | `Id`, `Title`, `WhenText`, `SortKey?` (nullable ISO date for chronology; null = "c. 9th century" style fuzzy dates sort to bounds), `WhereText`, `Latitude?`, `Longitude?`, `BodyMarkdown`, `RelatedIds`, `SourceFile` | Maps `src\Data\timeline\*.md`. |
| `MachineConfiguration` | `Id`, `Name`, `Description`, `VariantId?`, `BodyMarkdown`, `SourceFile` | Dossier companion to `ConfigurationCatalog` entries in `EnigmaNG.Models`; `VariantId` links a dossier to the runnable definition id when one exists (`enigma-i-wehrmacht`, `enigma-m4-naval`, …). Catalog *behavior* stays in Models; this entity carries the prose. |
| `Topic` | `Id`, `Title`, `Summary`, `WhenText`, `WhereText`, `ImagePath`, `ImageCaption`, `BodyMarkdown`, `SectionsJson`, `RelatedIds` (CSV), `SourceFile` | Mirrors the Topics pipeline output (`topics.json`) so the API can replace the embedded JSON as the Learn slice's source. |
| `ContentReference` | `Id` (`{entityType}:{entityId}#{ordinal}`), `EntityType`, `EntityId`, `Ordinal`, `Citation`, `Url?`, `License?`, `Note?`, `SourceFile?` | **Citations are their own table linked to any catalog entity (amendment 4)** — not an owned topic collection. `EntityType`/`EntityId` point at the cited row ("topic", "configuration", and as parser fidelity grows "profile", …), so the owner's citation policy is enforceable across every entity type. Unique on `(EntityType, EntityId, Ordinal)`. |
| `ContentLink` | `Id` (`{sourceType}:{sourceId}-{kind}-{targetType}:{targetId}`), `SourceType`, `SourceId`, `Kind`, `TargetType`, `TargetId`, `SourceFile?` | **Cross-entity link graph (amendment 4).** `Kind` names the relationship ("related", and later "birthplace"/"deathplace"/"event-location"); target entity kinds are resolved at seed time so consumers never guess. First wave populates "related" from the `RelatedIds` CSV of profiles/topics/timeline. |
| `ContentImage` | `Id` (filename), `Subject`, `License`, `Attribution`, `SourceUrl?`, `SourceFile`, **`ImageBytes` (BLOB), `Md5`, `Sha256`, `Sha512`** | **Image attribution metadata (owner follow-up 2026-12-31)** + **image blob storage (A-018, owner 11:23):** licence/attribution for every image in the corpus, seeded from `src\Data\images\manifest.md`; the entity now also carries the **image bytes** with a triple content hash, and **dedup is by content hash** (filename = metadata only). Content rows join by filename; the app restores `Attribution` on API-sourced profiles ("None required" renders as no attribution line). Detail in §3.3. |

Design notes:

- **BodyMarkdown** keeps the prose verbatim (front matter already parsed into
  typed columns); the app renders it. We deliberately do not fragment prose into
  per-paragraph rows — paragraphs are presentation, not data.
- **`SectionsJson`** on `Topic` preserves the pipeline's section structure
  (heading + paragraphs) for consumers that want typed sections; it is the
  serialized form of the current `topics.json` `sections` array.
- **Deduplication (amendment 4):** locations dedupe by normalized place name;
  citations live once in `ContentReference` regardless of how many entities cite
  a source's prose; links are resolved to typed targets so the same fact is not
  restated per consumer.
- Enum-free: no owned enums in any migration so the schema stays stable across
  waves.

### 3.1 Generic storage — Table-Per-Hierarchy + EAV metadata (A-020, owner 11:23)

**Decision (7.3.3-B):** ContentApi storage must be **GENERIC** —
**Table-Per-Hierarchy: ONE table for all entity types** (no per-entity tables), so
plugin-added entity types need **no schema change**.

- **One `ContentEntity` table** holds every entity row: stable `Id` (slug), entity-type
  discriminator, the shared columns (`ContentVersion`, `UpdatedUtc`, `SourceFile`), and
  its type-specific structured fields as **EAV metadata rows** rather than typed columns.
- **`ContentEntityMetadata` table (EAV):** one row per (entity ref, `Name`, `Value`) —
  per-entity fields such as `BirthDate`, `SortKey`, `BodyMarkdown`, `SectionsJson` live
  here.
- **EF projection:** the DbContext projects the generic rows into the **concrete DTOs**
  of the logical model above (which remain the REST shapes); **each plugin supplies a
  generic→concrete converter** for its own entity types — core converters ship with
  ContentApi.
- **Backwards compatibility:** old plugins **ignore extra data** — unknown entity types
  and unknown metadata rows pass through untouched, so newer content never breaks an
  older consumer.
- Binary payloads (image bytes, §3.3) are kept in a dedicated BLOB store keyed by entity
  id so the generic table stays free of blobs; every other field rides the generic row +
  EAV metadata.

### 3.2 Migration path from the current per-entity schema

The current ContentApi schema (per-entity tables + shipped migrations, including
`AddContentImages`) needs rework — the recorded impact of A-020. Path:

1. **Forward-only EF migration** creates the generic `ContentEntity` +
   `ContentEntityMetadata` tables alongside the existing per-entity tables.
2. **Data-copy migration** moves each per-entity row into a generic row + metadata rows
   (the entity's converter defines the field mapping); `Id`, `ContentVersion` and
   `UpdatedUtc` carry over unchanged, so ETag/`ContentVersion` semantics survive.
3. **Per-entity tables are dropped** in a subsequent migration — nothing reads them
   directly once the DbContext projects the generic rows.
4. **Shipped `.db` files upgrade** through the existing `Database.Migrate()` startup
   bootstrap; the owner's CI/CD seed pipeline targets the new schema directly.
5. **Plugin converters** ship with each plugin that adds entity types; no plugin needs
   to know the physical schema beyond the converter contract.

### 3.3 Image blob storage + triple hashing (A-018, owner 11:23)

- `ContentImage` gains the **image bytes (BLOB)** plus **MD5, SHA256 and SHA512**
  columns per image — owner production practice: filenames are bad dedup keys and a
  single hash risks collision, so all three hashes are stored.
- **Hash-based dedup:** identical bytes are stored once and shared between image rows;
  **filename is metadata only**.
- New endpoint **`GET /api/content/images/{id}/data`** serves the raw bytes (§6);
  attribution/licence metadata remains on the metadata row.
- The **seed importer copies the bytes** from `src\Data\images\` during ingest,
  computing all three hashes.
- Embedded resources remain **rejected** (they force app rebuilds — defeating the
  ContentApi purpose); the single portable `.db` artifact is the delivery vehicle.

## 4. SQLite file location, CI/CD population, and migrations strategy

- **File location (amendment 2):** configurable via `EnigmaNg:ContentDb`. Default:
  the **ContentApi application directory** (`AppContext.BaseDirectory\content.db`)
  — the DB is deployed alongside the service, NOT in a per-user profile folder
  (multi-user machines make profile storage wrong). The directory is created on
  demand. An override (`EnigmaNg:ContentDb` config or env var) keeps test runs and
  side-by-side installs hermetic.
- **Content population model (amendment 3 — the owner's ultimate vision):** the DB
  file is populated **externally by the owner's CI/CD pipeline**, which takes the
  markdown corpus + images and builds a ready-to-deliver `content.db`. Deploying an
  updated DB file to the ContentApi location is how extra/updated content reaches
  the app. The seed importer (`dotnet run -- --seed <dir>`) is the pipeline's build
  step and the local-dev equivalent; it upserts entities and bumps `ContentVersion`
  per changed row. Because the app-visible contract is purely the REST surface and
  ETag revalidation rides on `ContentVersion`, **dropping in a new `.db` just
  works** — no app redeploy, no manual migration.
- **Migrations:** EF Core Code-first migrations (`Migrations\` folder, embedded
  in the assembly — no `dotnet ef` needed at runtime). On startup the host calls
  `Database.Migrate()`, so both a freshly dropped-in `.db` and an older one are
  upgraded to the current schema automatically. Migrations are **schema-only**;
  content changes travel through the seed importer / dropped-in DB, never through
  migrations (a migration that mutates content would re-couple content to releases
  — the exact thing this ADR removes).

## 5. Seed import from `src\Data\`

`DataDirectorySeedLoader` walks the per-entity directories
(`profiles\`, `timeline\`, `configurations\`, `topics\`, `history\`) and parses
each Markdown file:

1. `| Field | Value |` metadata table → `Who`/`What`/`When`/`Where`/`Related`/
   `Born`/`Died`/`Achievements` become `Name`/`Summary`/`WhenText`/`WhereText`/
   `RelatedIds`/`BirthDate`/`DeathDate`/`Achievements`.
2. `Where` GPS patterns (`51.9981°N, 0.7411°W`) → `Latitude`/`Longitude`; the
   named place (GPS + parentheticals stripped) is **deduplicated by normalized
   slug** into one `MachineLocation` row that many source documents share.
3. `## Sources` section → parsed into `ContentReference` rows (`EntityType=
   "topic"`, citation + optional URL); `history\references.json` →
   `ContentReference` rows (`EntityType="configuration"`, keyed by
   ConfigurationCatalog definition id, carrying license/note).
4. `RelatedIds` CSV → **resolved into `ContentLink` rows** once the entity
   catalog is stored, so target entity kinds are typed and unresolvable targets
   are skipped rather than left dangling.
5. Remaining prose → `BodyMarkdown` verbatim.
6. `images\manifest.md` → `ContentImage` rows (filename-keyed attribution/
   licence; the manifest's `Filename`-headed tables are harvested, prose and
   other tables skipped; rows pruned when the manifest drops them). The importer
   also **copies the image bytes and computes MD5/SHA256/SHA512** (A-018, §3.3);
   dedup is by content hash.

The loader is a **stub-quality first wave**: correct on the current corpus shape,
tolerant of unknown fields, and reporting skipped files rather than failing the
import. Full-fidelity parsing (inline images, nested tables, birth/death *place*
extraction into `ContentLink`) is a later wave.

## 6. REST surface

Read-only in the first wave (content authoring stays in git):

| Endpoint | Purpose |
| -------- | ------- |
| `GET /health` | Liveness + content stats (entity counts, schema version). |
| `GET /api/content/{entity}` | Collection: `profiles`, `locations`, `timeline`, `configurations`, `topics`, `references`, `links`, `images`. Collection-level `ETag` (hash of `id:ContentVersion` keys); `304` on `If-None-Match`. |
| `GET /api/content/{entity}/{id}` | Single item by slug id. Item `ETag` = hash of the row's `ContentVersion` + `UpdatedUtc`; honors `If-None-Match` → `304`. `404` for unknown ids. |
| `GET /api/content/images/{id}/data` | Raw image bytes (A-018, §3.3). Item `ETag` from the image row's `ContentVersion`; honors `If-None-Match` → `304`; `404` for unknown ids. Attribution/licence metadata stays on the `images` collection rows. |

Unknown `{entity}` segments return `404` with a fixed error body (no reflection
over entity types by arbitrary name — the route table maps the known entities
explicitly). `references` and `links` expose the unified citation table and the
cross-entity link graph (amendment 4); consumers filter by `EntityType`/
`Source`/`Target` client-side.

**Versioning strategy for independent content versions:**

- Every row carries `ContentVersion`; every response embeds it, and the HTTP
  `ETag` derives from it. The collection `ETag` hashes the ordered
  `id:ContentVersion` keys — **ids alone are not sufficient**: a seed import (or
  a dropped-in `.db`) can replace content under stable ids, and the ETag must
  move with it or revalidating clients stay stale forever. This is what makes the
  "drop in a new `.db`" content-update path work (amendment 3).
- A whole-content version is exposed at `GET /health` (max `ContentVersion` +
  row counts), letting an operator diff "installed content" vs. "latest content"
  and copy a new `.db` when they differ — content updates without app updates.

## 7. App side: `IContentClient` — no fallback, degraded state (amendment 5)

**This reverses the original §7 fallback chain.** The owner's decision (2026-12-31):
*"The API either exists or it doesn't."* There is **no** live→cache→embedded chain.
When the Content API is unavailable the app does not silently serve stale or
embedded content; it enters a **degraded system state** and tells the user.

The app (EnigmaNG.App) consumes content through an `IContentClient` abstraction. Per
**A-019**, every type referenced here (`ContentRead<T>`, `LibraryProfile`, `TopicDoc`,
`ConfigurationCitation`) lives in **`EnigmaNG.ContentApi.Abstractions`** — clean
contract DTOs shared with the server; app-side content reads use these DTOs, **never
`EnigmaNG.Models` behaviour types** (§2):

```csharp
IContentClient
  event Action<bool>? AvailabilityChanged      // fires on availability flip
  bool IsAvailable { get; }
  Task<ContentRead<LibraryProfile>>       GetProfilesAsync(CancellationToken)
  Task<ContentRead<TopicDoc>>            GetTopicsAsync(CancellationToken)
  Task<ContentRead<ConfigurationCitation>> GetConfigurationCitationsAsync(CancellationToken)
```

`ContentRead<T>` carries `Items` (empty when not `LiveApi`) and a `Source` of
`LiveApi` / `Embedded` (test fixtures only) / `Unavailable`. `RestContentClient`
maps the REST payloads (topics pull their citations from `references` and their
chips from `links`) and never throws for unreachable content.

Degraded-state behaviour when the API is unavailable:

| Surface | Behaviour |
| ------- | --------- |
| Content reads | Report `ContentSource.Unavailable` with empty items; no embedded fallback is substituted. |
| Dashboard | Shows a **degraded system state** — a "CONTENT SERVICE — Content API unavailable — Educational content is offline" panel (amber), driven by `AvailabilityChanged`. |
| Educational navigation | The **Educational menu item / section is disabled** (`IsEducationalNavEnabled`); if the user is inside an Educational slice when availability flips false, they are returned to the Dashboard. There is no content to view in that section. |
| Recovery | When the API returns, `AvailabilityChanged(true)` restores the nav and clears the dashboard panel. |

Rationale: a museum kiosk with no reachable content service has nothing honest to
show in the Educational section, and silently serving a stale embedded copy would
mask the outage and violate the "content is versioned data, not app code" model.
Making the outage visible (dashboard + disabled nav) is the correct failure mode.

The app **never** opens the SQLite file directly — REST is the only contract, so
the DB file stays a ContentApi implementation detail. The embedded
`profiles.json`/`topics.json`/`references.json` resources remain in the app
**only as test/harness fixtures** (the `ContentSource.Embedded` path used by the
unit tests); production reads never fall back to them.

## 8. Citations pipeline (Rowan N-4/W-1)

Finding recap: the Topics generator strips inline Markdown links from article
bodies (so in-prose citations vanish), and the History slice's references had to
be hardcoded because no structured source data survived authoring.

Fit with ContentApi (amendment 4 — citations become their own table):

- **`ContentReference` is a first-class catalog table** (§3), linked to the cited
  entity by `EntityType`/`EntityId` — not an owned topic collection. Every article
  carries its sources as rows (`Citation`, `Url`, `License?`, `Note?`,
  `SourceFile`), independent of prose rendering. The generator may keep stripping
  inline links from `BodyMarkdown` — that is now *correct*, because the citations
  live beside the body, not inside it.
- The seed loader harvests `## Sources` sections from `src\Data\topics\*.md` into
  `ContentReference` rows (`EntityType="topic"`), and `history\references.json`
  into `EntityType="configuration"` rows keyed by definition id.
- The app's Topics slice reads references from `GET /api/content/references`
  (filtered to its topic) and the History slice reads machine citations from the
  same table (`EntityType="configuration"`), satisfying the owner's
  "sources per article" policy mechanically: an article with zero
  `ContentReference` rows is a lint-visible content defect, not an invisible one.
- Later wave: apply the same structured-reference treatment to profiles
  (`## Sources` already exists in those files) and widen the entity types the
  table accepts.

## 9. Consequences

- **Positive:** content versioned and updatable independently of app releases
  (drop-in `.db`); citations machine-readable, enforceable, and linked to any
  entity type; cross-entity link graph enables deep-linking and future graph
  queries; Hardware API charter untouched; outages are visible, not silently
  masked by stale content. v2 additions: **plugin-added entity types need no schema
  change** (TPH + EAV, A-020); **images ride the same portable `.db` with integrity
  hashes** (A-018); the **Abstractions split** (A-019) keeps consumers off server-side
  and Models types.
- **Negative / cost:** a second service to run and test; SQLite adds a
  persistence layer the Hardware API doesn't have; the seed parser is a new
  maintenance surface tied to the Markdown corpus shape; **with no fallback the
  Educational section is unavailable whenever ContentApi is down** — a deliberate
  trade (honesty over a stale offline copy) per amendment 5. v2 additions: EAV
  indirection makes ad-hoc SQL queries over typed fields harder (queries go through
  the DTO projection); per-entity converters are a new maintenance surface; the
  one-time schema rework (§3.2) touches the shipped migrations.
- **Mitigations:** minimal-API keeps ContentApi tiny; the CI/CD pipeline owns DB
  population so the running service only reads; parser is tolerant and reports
  skips; the degraded state is explicit and recoverable; the TPH migration is
  forward-only and data-preserving (§3.2); old plugins ignore extra data by
  contract (A-020 back-compat).
- **Design_Log note:** **DEC-111 stays as filed** (already-approved decision). A new
  Design_Log entry with `Amends: DEC-111` covering the A-018/A-019/A-020 deltas is
  **suggested** for the Design_Log owner to file — per the TERTIARY directive no
  existing DEC file is modified here.

## 10. Out of scope (later waves)

- Write endpoints (POST/PUT content) — authoring stays in git. **Note (owner,
  2026-12-31 blueprint):** the owner has **accepted a ContentApi ingest write
  surface for FUTURE plugin content** (blueprint §4 item 4 — plugin content
  migrations into the API database). No code now; the seed importer is the current
  write path, and any future ingest surface is a separate design.
- Full-text search, FTS5 indexes.
- Birth/death *place* extraction into `ContentLink` rows (the lifecycle date
  columns land now; place-link parsing is a later wave); structured references
  for profiles.
- A live-availability probe independent of content reads (the current signal is
  the first failed read; a dedicated `/health` poller is a later refinement).
