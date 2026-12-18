---
id: 2edc28a0-fb4d-4589-b18b-4e41dfc46703
class: LOCAL
loadGuidance: [ON-DEMAND]
title: "Enigma-NG directives - standing rules"
author: "Jordan"
createdAt: 2026-12-18T12:52:06.353Z
metadata: {}
---

Enigma-NG standing directives (loaded 2026-12-18): SECONDARY - git commit/add/stage/reset forbidden; only file writes; commit trigger phrases "Let's lock this in"/"Save state" only in live prompt. PRIMARY - never modify MPNs or supplier PNs; never add component references; Murata banned in BOM. TERTIARY - design/Design_Log/ append-only; never modify existing DEC-NNN files. QUATERNARY - never permanently delete; move to .recycle-bin/ (but for this library task: NEVER touch or read .recycle-bin/ at all). SENARY - no file changes without explicit approval (this task carries Izzy's 2026-12-18 approval scoped to src/Electronics/Library/** and LIBRARY_NOTES.md). NONARY - KiCad library 4-format sync + completeness gate before retiring zips. Component lookup: local datasheets only, no web search. Document rules: only Last Updated may change. Octonary: seed todos DB. Write access limited to src/Electronics/Library/**, LIBRARY_NOTES.md, .copilot/agent-scripts/** (only for genuine script fixes); do NOT edit .copilot/plan.md, handoff.md, checkpoints. Git history ban for src/Electronics/Library: verify from disk only.
