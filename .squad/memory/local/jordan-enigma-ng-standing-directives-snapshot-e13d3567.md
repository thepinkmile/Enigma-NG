---
id: e13d3567-e3e0-43da-af37-dadf5bf29fcb
class: LOCAL
loadGuidance: [ON-DEMAND]
title: "Enigma-NG standing directives snapshot"
author: "jordan"
createdAt: 2027-01-01T22:13:12.627Z
metadata: {}
---

Standing rules (loaded from .copilot/directives/, 2027-01-01):
1. SECONDARY: GIT IS OFF-LIMITS — never git commit/add/restore --staged/reset HEAD; only file writes/edits/moves permitted; commit only on literal trigger "Let's lock this in" or "Save state" in the live prompt.
2. PRIMARY: never modify MPNs or supplier PNs; BOM tables contain only RefDes/MPN/Manufacturer/Part Spec/Supplier PNs/Qty/Notes; Murata banned; no new RefDes without approval.
3. TERTIARY: design/Design_Log/ is append-only; never modify existing DEC-NNN_*.md.
4. QUATERNARY: never permanently delete files — move to .recycle-bin/.
5. SENARY: never modify files without explicit implementation approval; one isolated scope at a time.
6. Document rules: only "Last Updated" may change in design doc headers; design docs contain current design only.
7. Octonary: seed session DB from .copilot/todos/todos.sql + deps.sql; keep index.md/todos.sql/session DB in sync.
8. Checkpoints: numbered consecutively in .copilot/checkpoints/ (current highest 210); sanitized paths (no machine-specific absolute paths, no session IDs).
