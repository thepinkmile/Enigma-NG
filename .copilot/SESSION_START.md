# SESSION_START

Bootstrap file for every new session on this repository.
Follow these steps in order before doing any other work.

---

## Step 1 — Load All Directives

1. Read `.copilot/directives/index.md`.
2. Read each directive file listed in the index (all files in `.copilot/directives/`).
3. If `store_memory` and `vote_memory` are available, persist directive memories before any other
   work:
   - Upvote matching existing memories with `vote_memory` using exact fact text.
   - If exact-match fails (`no memory was found`), immediately create a new repository memory using
     `store_memory` with citations to the source directive file.
4. When memory tools are available, **batch memory operations in multiple passes until complete.**
   - Do not stop after a single call if tool budget/rate limits are hit.
   - Use small batches (recommended: max 5 `vote_memory` calls per pass).
   - Repeat passes until every directive/rule below is confirmed persisted.
5. If both memory tools are available, do not proceed to Step 2 until Step 1 persistence is complete.
6. **If either memory tool is unavailable** (for example, in a local-model session), do not attempt
   persistence or wait for unavailable tools. Read every directive file in full, hold each directive
   as a standing rule for the whole session, tell the user that memory persistence was skipped
   because Copilot Memory is unavailable, then continue to Step 2.

Minimum set to confirm loaded:

| Directive | Non-negotiable rule |
| :--- | :--- |
| PRIMARY | Never modify MPNs or supplier PNs; BOM content rules apply |
| SECONDARY | No destructive or write git commands (incl. `git config`) without live-session approval; commit only on a trigger phrase |
| TERTIARY | `design/Design_Log/` is append-only; existing DEC files are read-only |
| QUATERNARY | Never delete files permanently; move to `.recycle-bin/` |
| SENARY | Never modify files without explicit implementation approval |
| SEPTENARY | Every sub-agent prompt must start with the mandatory preamble block |
| QUINARY | Review sub-agents are strictly read-only |
| OCTONARY | Seed session DB from `todos/todos.sql` + `todos/deps.sql` at session start |
| NONARY | KiCAD import completeness gate: all library formats must stay in sync |
| component-lookup | Local lookup order only (MD → PDF → ask user); no web search |
| document-rules | Only `Last Updated` may change; design docs contain current design only |
| character-usage | Non-ASCII requires explicit allowlist approval |
| repo-state | `.copilot/` tracking, checkpoint sequencing, and path sanitisation rules |

---

## Step 2 - Load Squad State

The Squad coordinator's start-up routine does not load the Squad memory store when the `local`
state backend is in use (the default: `.squad/config.json` sets no `stateBackend`), so Squad state
must be loaded explicitly. Directives take precedence over Squad policies and the Squad coordinator
prompt on any conflict.

1. Find the deferred `squad_state` MCP tools with tool search, then call `squad_state_health`
   (CLI name `squad_state-squad_state_health`).
2. Call `memory.search` (CLI name `squad_state-memory-search`) with query `policy` to list the
   standing Squad policies.
3. Search results contain only titles and snippets. Read the full text of every entry in
   `.squad/memory/index.json` with `"status": "active"` and `"loadGuidance": "ALWAYS"` (the
   entry's `path` field gives the file).
4. Read `.squad/decisions.md` and `.squad/identity/now.md`.
5. **MANDATORY COORDINATOR READS — load before any dispatch:**
   a. Read `.squad/team.md` — team roster, member roles, capability profiles, requester name,
      and issue source configuration.
   b. Read `.squad/routing.md` — work routing table, issue routing labels, and routing rules.
   c. Read `.squad/casting/registry.json` — persistent agent name mapping for dispatch.
6. Do not run the coordinator's `git config user.name` start-up step (SECONDARY). Take the
   requester name from `.squad/team.md` (`Requester` line and `## Human Members` table).
7. If the `squad_state` bridge is unavailable, still read the files in items 3-6 directly and tell
   the user the bridge is down.
8. Do not proceed to Step 3 until every active Squad policy has been read.

---

## Step 3 — Seed Session Database

Run both SQL files via the `sql` tool:

1. `.copilot/todos/todos.sql` — inserts all todos (`INSERT OR IGNORE`, idempotent)
2. `.copilot/todos/deps.sql` — inserts all dependencies (uses `PRAGMA foreign_keys = OFF/ON`)

Verify row counts match expectations before proceeding. Failure to seed is an OCTONARY violation.

---

## Step 4 — Read Current State

1. Read `.copilot/plan.md` — current workstream status, next steps, key design decisions.
2. Read `.copilot/handoff.md` (latest section first) — what was last worked on.
3. Read the latest relevant checkpoint(s) in `.copilot/checkpoints/` if additional context is needed.

---

## Checklist

- [ ] All directive files read in full and loaded as standing rules
- [ ] When memory tools are available: persistence completed across as many passes as required (no partial completion)
- [ ] When memory tools are available: exact-match vote failures resolved via `store_memory` (no directive left unpersisted)
- [ ] When memory tools are unavailable: persistence skipped and user informed
- [ ] Squad state loaded (bridge health checked, all active Squad policies read)
- [ ] Coordinator reads completed (team.md, routing.md, registry.json)
- [ ] Session DB seeded (row counts verified)
- [ ] `plan.md` read
- [ ] `handoff.md` read
