# Checkpoint 198 - Session bootstrap hardened; Squad state loading added; git rule clarified

## Status

No design files changed this session. Work was limited to session-bootstrap, directive and
todo-tracking housekeeping in `.copilot/`, `.github/copilot-instructions.md` and
`.squad/identity/now.md`. The next design work is unchanged: the open pin-map discussion on
`usm-template2-template1-unification-review`, then `cypher-input-led-independent-rgb-pwm-review`.

## What changed this session

### Squad state now loaded explicitly at session start

The Squad coordinator's start-up routine never loads the Squad memory store when the `local` state
backend is in use (the default: `.squad/config.json` sets no `stateBackend`), so the 16 standing
Squad policies in `.squad/memory/` were being missed.

- `.copilot/SESSION_START.md` - new **Step 2 - Load Squad State**: find the deferred
  `squad_state` MCP tools with tool search, call `squad_state_health`, run `memory.search` for
  `policy`, then read the full text of every active/ALWAYS entry in `.squad/memory/index.json`,
  plus `.squad/decisions.md` and `.squad/identity/now.md`. The requester name comes from
  `.squad/team.md`; the coordinator's `git config user.name` step is never run. Old Steps 2-3
  renumbered to 3-4; checklist item added.
- `.github/copilot-instructions.md` - Initialization list gains the Squad state step (now 1-4);
  blank line added before the list (clears its MD032 warning).
- `.copilot/directives/repo-state.md` - Session Start read order gains the Squad state item
  (now 1-7).
- `.squad/identity/now.md` - focus updated from "Squad team initialization" to session bootstrap
  hardening.

### SECONDARY git rule clarified

After checkpoint 197, an agent attempted `git config user.name` because the Squad coordinator's
start-up routine asks for it; the user rejected the call. The user then clarified the rule:

- Read-only git commands (`status`, `log`, `diff`, `show`, `blame`) are **permitted**.
- Destructive or write commands (`checkout`, `switch`, `restore`, `reset`, `revert`, `clean`,
  `stash`, `rm`, `mv`, `merge`, `rebase`, `cherry-pick`, `pull`, `push`, branch or tag creation
  or deletion, and `git config` in any form) need the user's explicit live-session approval,
  through any tool (shell, MCP servers, IDE integrations).
- Commits still need a commit trigger phrase in the current prompt.

`.copilot/directives/secondary.md` gains the section **Other Destructive or Write Git Commands**
recording this, and the SECONDARY row in `SESSION_START.md` was reworded to match. This
**supersedes** the "never run any git command, including read-only ones" wording in checkpoints
196-197 and in the older `plan.md`/`handoff.md` entries. The matching Copilot repository memory
was corrected (old over-broad memory downvoted, corrected memory stored).

### Housekeeping

- `.copilot/directives/tertiary.md` - "Next entry" corrected from DEC-108 to **DEC-110** (DEC-108
  and DEC-109 already exist).
- `.copilot/todos/deps.sql` - closing `PRAGMA foreign_keys = ON;` added (matches its header
  comment and OCTONARY); the two deps already listed in the
  `post-merge-final-design-bom-sweep` detail file (`extension-mechanical-usage`,
  `consolidate-design-spec-content`) added to the seed and the session DB.
- `.copilot/todos/index.md` - missing `post-merge-final-design-bom-sweep` row added (pending);
  Last updated set to 2026-11-05.
- `.copilot/todos/usm-3-part-hid-module-mechanical-review.md` - progress note added: board-side
  flush/protrude work is done; enclosure items 1-4 remain open; both Mechanical specs still
  describe the old panel-mounted USM.
- Seed files verified against a scratch database: 161 todos, 215 deps, no foreign-key violations.

### Todo status clarifications (no status changes)

- `usm-template2-template1-unification-review` - the connector renaming (location and usage
  designations instead of template numbers) is done, but the pin-map unification question is
  still open, so the todo stays pending. The user chose to discuss it next.
- `usm-3-part-hid-module-mechanical-review` - stays pending (see the progress note above).

## Next session must start with

1. Follow `.copilot/SESSION_START.md` in full, including the new Step 2 (Load Squad State).
2. Read this checkpoint.
3. Resume the pin-map discussion for `usm-template2-template1-unification-review`. Any sub-agent
   prompt must start with the SEPTENARY preamble, and review sub-agents stay read-only.
4. Then start `cypher-input-led-independent-rgb-pwm-review` (LED + keyboard PoC planning for
   Cypher-Input/Cypher-Output).
