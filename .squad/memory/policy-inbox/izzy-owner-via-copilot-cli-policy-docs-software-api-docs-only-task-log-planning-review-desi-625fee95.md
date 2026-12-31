---
id: 625fee95-737b-4df4-8920-5b56c6b26f11
class: POLICY
loadGuidance: [ALWAYS]
title: "Policy: docs/ = software+API docs only; TASK_LOG/ = planning/review/design"
author: "Izzy (owner, via Copilot CLI)"
createdAt: 2026-12-31T07:43:49.015Z
metadata: {}
---

### 2026-12-31T07:45Z: Owner directive — docs/ vs TASK_LOG/ separation
**By:** Izzy (owner)
**What:** `src\Software\GUI_App\docs\` is ONLY for content used as documentation of the software app and its APIs (USAGE.md, generated api/, images/). Anything related to planning, reviewing, or designing (review rounds, audits, ADRs, plans, verification reports, feedback logs, task tracking) belongs in `src\Software\GUI_App\TASK_LOG\`. App work-thread session state (TODO.md, TIMELOG.md, ASSUMPTIONS.md, CONTENT_INTEGRATION.md, feedback logs) is app-local in TASK_LOG — NOT in the global `.copilot\todos\` backlog and NOT in docs/.
**Why:** Owner correction 2026-12-31 — the coordinator had been accumulating review/planning artifacts in docs/ and app todos in the global seed file.
**Scope:** All Enigmatic app work, all future sessions. Reorganization executed 2026-12-31 (commit dc2a829): 16 files moved docs/ → TASK_LOG/, references updated.
