---
id: 277ad915-3490-4930-a330-7eaff8708daf
class: POLICY
loadGuidance: [ALWAYS]
title: "Policy: prefer NuGet packages + MaterialDesign theme colours"
author: "Izzy (owner, via Copilot CLI)"
createdAt: 2026-12-30T22:11:27.991Z
metadata: {}
---

### 2026-12-30T22:05Z: Owner directives
**By:** Izzy (owner)
**What:** (1) Do not re-invent the wheel — if a NuGet package provides needed functionality (e.g. license information generation), use it instead of hand-rolled scripts. Avery's GenerateLicenses.ps1 for the Settings dependencies/licenses table must be replaced with a NuGet-package-based approach. (2) Avoid statically defined colour values in AXAML files — use MaterialDesign theme colours/brushes instead (app uses the MaterialDesign library). A sweep of hardcoded colours → theme resources is required.
**Why:** Owner request — maintainability, theming consistency, and not duplicating existing ecosystem tooling.
**Scope:** All current and future app work.
