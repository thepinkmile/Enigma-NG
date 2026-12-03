---
updated_at: 2026-11-05T02:14:59.173Z
focus_area: Session bootstrap hardening (directives + Squad state loading)
active_issues: []
---

# What We're Focused On

Hardened the session bootstrap: `.copilot/SESSION_START.md` Step 2 now loads Squad state
(`squad_state_health` plus every active Squad policy) right after the directives, and the
SECONDARY git rule was clarified (read-only git commands are fine; destructive or write commands,
including `git config`, need Izzy's live-session approval).

Next up: the pin-map discussion for `usm-template2-template1-unification-review`, then
`cypher-input-led-independent-rgb-pwm-review`.
