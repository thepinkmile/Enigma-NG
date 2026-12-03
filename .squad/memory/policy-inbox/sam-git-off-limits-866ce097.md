---
id: 866ce097-b1c8-45c8-8aeb-a077795de1ed
class: POLICY
loadGuidance: [ALWAYS]
title: "Git off limits"
author: "Sam"
createdAt: 2026-11-04T23:21:43.994Z
metadata: {}
---

Read-only git commands such as status, log, diff, show, and blame are permitted. Do not run git commit, add, restore --staged, reset HEAD, or any other command that writes to or can destroy repository state (including git config) without explicit approval for that specific command in the current live session. Stage and commit only when the current prompt contains the exact trigger "Let's lock this in" or "Save state"; each trigger is single-use, and context compaction voids approval. Source: .copilot/directives/secondary.md
