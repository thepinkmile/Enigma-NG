---
updated_at: 2026-12-21T21:45:00+00:00
focus_area: Checkpoint 209 written — PoC pre-capture closures done; next session starts with consolidated-script proof review
active_issues: []
---

# What We're Focused On

## End-of-session status (2026-12-21)

Checkpoint 209 complete. All squad-side PoC pre-capture closures done: T521 SRC-01 closed,
library 159/159/136/136 (SK6812MINI-E in, SIT1602 rebuilt, MAX10 verified, qualifier mismatch
resolved, EnigmaNG naming = option (a)), Blaster pin map frozen, break-off-tab JTAG adopted,
DEC-110 seals the protection rejection, I2C 2x6 IDC provision + Pi scope rule, PST-05 re-criteria.
Backlog re-ordered per owner (tree rev 4) and FROZEN pending his review. Launcher: perf capture
fixed, vision var in both current launchers, consolidation phase 1 built + dry-run verified;
phase 2 (llama) and basalt variant planned.

**Next session priorities (owner-stated):** (1) review with owner whether consolidated scripts
worked; (2) online-provider changes (session resume + prompt callout; ID sanitised — retrieve at
apply time) then llama.cpp phase 2; (3) basalt research/implementation; (4) re-present parts
sourcing table for owner feedback. Capture go-decision + instrument check: owner-triggered only.

## Model policy

Offline session on local Qwen4. Omit model parameters on all spawns; fusion online otherwise.