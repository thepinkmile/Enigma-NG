# SESSION_SWITCH

Re-sync prompt for a session that was paused, resumed or left open while another session worked on
this repository (for example when switching between an online and an offline session). A brand-new
session does not need this file: `SESSION_START.md` already loads the full repo state.

## Before you switch

1. In the session you are leaving, finish or checkpoint the work (see `directives/repo-state.md`).
2. Stop that session. Only one session should edit the repository at a time.
3. Stage the changes you accept, as usual, so the next `git diff` shows only new edits.

## Prompt to paste into the session you are returning to

> Another session worked on this repository while this one was paused. Re-sync from repo state
> before doing anything else, and do not modify any file:
>
> 1. Run `git status`, `git log -10 --oneline`, `git diff` and `git diff --cached` (read-only) and
>    summarise what changed.
> 2. Re-read `.copilot/plan.md`, the latest section of `.copilot/handoff.md`,
>    `.copilot/checkpoints/index.md` and any checkpoint newer than the last one you know of.
> 3. Re-read every directive or Squad policy file that changed and refresh the matching memories
>    (`SESSION_START.md` Steps 1 and 2).
> 4. Compare `.copilot/todos/todos.sql` and `.copilot/todos/deps.sql` with the session database and
>    update the database wherever they differ (OCTONARY).
> 5. Give me a short delta summary (what changed, what is next) and wait for my instruction.
