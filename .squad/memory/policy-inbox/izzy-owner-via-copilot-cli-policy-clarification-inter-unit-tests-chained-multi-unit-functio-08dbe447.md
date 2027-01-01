---
id: 08dbe447-d901-48d7-a4eb-7fc380f6a52c
class: POLICY
loadGuidance: [ALWAYS]
title: "Policy clarification: Inter-Unit tests = chained multi-unit function-path tests (owner definition)"
author: "Izzy (owner, via Copilot CLI)"
createdAt: 2026-12-31T13:25:48.244Z
metadata: {}
---

### 2026-12-31T13:21Z: Owner clarification — Inter-Unit test tier definition
**By:** Izzy (owner)
**What:** "Inter-unit tests" (target ≥75% coverage) are tests that use MULTIPLE units chained for a given function: composable processes/function chains, private functions accessed through their public wrappers (traditional unit testing only checks the wrapper's input/output), and layer-transition paths such as DB DTO → system classes → UI DTOs. Distinct from: unit tests (single function I/O), component tests (next level up, e.g. REST endpoint tests), and module-level tests (e.g. hosting the API with all middleware executing). Also confirmed: the initial coverlet.collector additions to the test csproj files may be kept.
**Why:** Owner clarification 2026-12-31 13:21 UTC, resolving the COV-1 open question.
**Scope:** COV-1/COV-2 test-infrastructure work and all future test categorisation in the Enigmatic app.
