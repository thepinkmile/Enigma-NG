---
id: ecf8d0a0-0d16-4296-b046-6e9a6da817d9
class: POLICY
loadGuidance: [ALWAYS]
title: "Owner policy: no external-repo PRs without manual owner review; stick with TinyFFR 3D library"
author: "Izzy (owner, via Copilot CLI)"
createdAt: 2026-12-31T11:04:17.781Z
metadata: {}
---

### 2026-12-31T10:39Z: Owner policies
**By:** Izzy (owner)
**What:** (1) 3D rendering: do NOT build a self-built 3D renderer — stick with the TinyFFR library (Egodystonic.TinyFFR.Avalonia). If it lacks needed features, file issue feedback upstream; if time allows, fork and prepare suggested changes. (2) ⛔ NEVER action/submit PRs (or otherwise act) on external repositories until the owner has manually reviewed any suggested changes to them. (3) Release artifacts must never be committed to the repo — CI/CD's job. Portable tools needed later may be promoted into the repo (owner decides per tool). (4) Live Model must always be available regardless of hardware; candidate idea (pending approval): SEND button dropdown sub-item "execute on hardware" when hardware is configured.
**Why:** Owner answers to assumptions review, 2026-12-31 10:39 UTC.
**Scope:** All Enigmatic app work; all external-repo interactions.
