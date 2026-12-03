---
id: bcd73285-65cf-400f-989b-cf543ada68a3
class: POLICY
loadGuidance: [ALWAYS]
title: "Repo Copilot directives loaded"
author: "Jamie"
createdAt: 2026-11-04T23:39:04.682Z
metadata: {}
---

Standing directives loaded from `.copilot/directives/index.md` and all referenced files. PRIMARY — never modify MPNs or supplier PNs, add component references, or alter BOM content without the required approval; board specs are the BOM authority and Murata is banned. SECONDARY — read-only git commands are permitted; any write or destructive git command requires explicit approval for that command in the current live session; stage or commit only on an exact current-prompt trigger. TERTIARY — existing Design Log DEC files are append-only and read-only; ask before correcting a DEC written in the still-open task if it may be unsealed. QUATERNARY — never permanently delete files; move removals to root `.recycle-bin/`, which must be treated as non-existent and never probed. SENARY — do not modify files without explicit implementation approval; work one isolated scope at a time. SEPTENARY — every sub-agent prompt starts with the mandatory preamble. QUINARY — review sub-agents are strictly read-only. OCTONARY — seed session DB from both todo SQL files and keep todo status/dependency changes synchronized across the index, SQL, and session DB. NONARY — KiCAD library imports require all formats synchronized and the completeness gate. `component-lookup` — local Markdown, then PDF, then ask; no web search. `document-rules` — design docs contain current design only; only `Last Updated` may change. `character-usage` — non-ASCII design-document characters must be approved in the allowlist. `repo-state` — keep `.copilot/` tracked state synchronized, checkpoints consecutive and complete, and paths sanitized. `drawio-tool` — use the full executable path, render every page to PNG, and visually verify edits.
