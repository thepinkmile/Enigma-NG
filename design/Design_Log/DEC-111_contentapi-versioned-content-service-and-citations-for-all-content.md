# DEC-111 - ContentApi Versioned Content Service, Citations for All Content, and No-Fallback Degraded State

|Field|Value|
|:---|:---|
|**Decision ID**|DEC-111|
|**Status**|Decided|
|**Date**|2026-12-31|
|**Author**|Izzyonstage & GitHub Copilot|
|**Amends**|-|
|**Related**|ADR_CONTENT_API.md (src\Software\GUI_App\TASK_LOG), DEC-083|

## Context

The app's educational content - profiles, locations, timeline events, machine
configuration dossiers, and topic studies - is authored as Markdown in the
per-entity directory tree `src\Data\`. Two problems follow from that layout:

1. **Content is coupled to app releases.** Any correction to a biography or a
   timeline event ships only inside a new build. A museum kiosk installed once
   can never receive a content fix without a redeploy.
2. **Citations are unstructured.** The owner's citation policy requires a source
   per article, but citations lived only as free-form `## Sources` prose (or, in
   the generated Topics pipeline, inline Markdown links the generator strips).
   Nothing machine-readable survived the authoring-to-app path, and the History
   slice's references had to be hardcoded.

The owner reviewed the ContentApi ADR on 2026-12-31 and approved it with
amendments. This DEC records the resulting decisions; the full technical design
lives in `src\Software\GUI_App\TASK_LOG\ADR_CONTENT_API.md`.

## Decision

**1. Separate Content API.** A new REST service, `EnigmaNG.ContentApi`, hosts all
CONTENT entities behind a SQLite + EF Core backend. Content has nothing to do
with hardware, so it is a separate service from `EnigmaNG.HardwareApi` (which
keeps its device/runtime-data charter). The two services are versioned, updated,
and deployed independently.

**2. Application-directory database, CI/CD-populated.** The SQLite content
database (`content.db`) lives in the **ContentApi application directory**,
deployed alongside the service - NOT in a per-user profile folder (multi-user
machines make profile storage wrong). The database file is populated **externally
by the owner's CI/CD pipeline**, which takes the Markdown corpus plus images and
builds a ready-to-deliver `.db`. Deploying an updated database file to the
service location is how extra or updated content reaches the app, without an app
redeploy. "Drop in a new `.db`" is the supported content-update path; the app
never opens the database file directly (REST is the only contract).

**3. Deduplication and cross-entity links are required.** Content in the database
is deduplicated where possible (locations dedupe by normalized place name; a
citation exists once regardless of how many entities cite it), and there are
**links between all entity types**. Profiles carry dates of birth/death and
achievements; locations of birth/death/events are linked. A unified `ContentLink`
table records typed cross-entity edges (source kind/id, relationship kind, target
kind/id), resolved at seed time so consumers never guess target types.

**4. Citations are their own table, linked to any entity.** References become a
first-class `ContentReference` table - not an owned topic collection - with
`EntityType`/`EntityId` columns pointing at the cited row in the content catalog
("topic", "configuration", and as parser fidelity grows "profile", ...). This
makes the owner's **citations-for-all-content** policy machine-enforceable: an
article with zero `ContentReference` rows is a lint-visible content defect. Every
article must carry its citations.

**5. No fallback - degraded system state.** The API either exists or it does not.
There is NO live-to-cache-to-embedded fallback chain. When the Content API is
unavailable: (a) the dashboard shows a **degraded system state** ("Content API
unavailable - Educational content is offline"); and (b) the **Educational menu
item / section is disabled**, because there is no content to view in that
section. Recovery restores navigation and clears the panel. The app never
silently substitutes stale or embedded content for a live outage.

## Rationale

- **Separation of data from UI** (the owner's stated goal): content becomes
  versioned, queryable data updated independently of the application binary.
- **App-directory DB** matches how the service is deployed and avoids the
  multi-user profile-storage trap; CI/CD population keeps the build step out of
  the running service.
- **Dedup + links + citations table** turn the corpus from a bag of Markdown
  files into a queryable content graph, enabling deep-linking and making the
  citation policy checkable rather than aspirational.
- **No fallback** is a deliberate honesty trade: a kiosk with no reachable
  content service has nothing truthful to show in the Educational section, and a
  silent stale copy would mask the outage and re-couple content to app releases.
  A visible, recoverable degraded state is the correct failure mode.

## Impact

- New project `EnigmaNG.ContentApi` (SQLite + EF Core, minimal-API) registered in
  `Enigmatic.slnx`; EF model with `Profile` (lifecycle fields), deduplicated
  `MachineLocation`, `ContentReference`, and `ContentLink` entities; schema-only
  migrations.
- App-side `IContentClient` / `RestContentClient` wire the Topics, History, and
  Profiles slices to the REST API; the embedded `profiles.json` / `topics.json` /
  `references.json` resources remain only as test/harness fixtures.
- Dashboard shows the degraded-state panel; shell disables the Educational
  section when the API is unavailable (`IsEducationalNavEnabled`).
- Collection `ETag` hashes `id:ContentVersion` keys (not ids alone) so a dropped-in
  `.db` or seed import that changes content under stable ids still invalidates
  revalidating clients.
- Hardware API charter untouched. The citations-for-all-content policy now applies
  to every entity type as parser fidelity grows.
