---
id: 78324e13-2d64-421a-8e44-aeb914b59691
class: POLICY
loadGuidance: [ALWAYS]
title: "Owner policy: test-coverage targets per test type (unit 90%, integration 75%, zero surviving mutations)"
author: "Izzy (owner, via Copilot CLI)"
createdAt: 2026-12-31T13:00:11.402Z
metadata: {}
---

### 2026-12-31T12:36Z: Owner directive — coverage targets
**By:** Izzy (owner)
**What:** Coverage targets per test type: Unit ≥90%; Inter-unit ≥75%; Integration ≥75%; Mutation = zero surviving mutations; UI tests = every feature/user-action tested, categorised into batches (per-change batches now, full suite overnight in CI/CD); UX tests = every behaviour and visual style checked via snapshots/visual inspection where possible; Migration testing = manual upgrade-path testing for app updates and DB migration deployments (expected only from a v1.0 official release). Do NOT run coverage reports until the coverage-reporting task (COV-1) is actioned; a follow-on task (COV-2) implements extra tests to reach the targets.
**Why:** Owner request 2026-12-31; targets recorded in `src\Software\GUI_App\TASK_LOG\TODO.md` §Coverage programme.
**Scope:** All Enigmatic app test work from COV-1 onward.
