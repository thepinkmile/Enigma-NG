---
id: dadcfc0e-48b9-4602-9df5-0986f9956395
class: POLICY
loadGuidance: [ALWAYS]
title: "Enigma-NG standing directives (read 2027-01-01 research sub-agent)"
author: "typex-research-subagent"
createdAt: 2027-01-01T20:48:02.497Z
metadata: {}
---

Standing Enigma-NG directives: SECONDARY - never git commit/add/stage/unstaged/reset/checkout/config or any state-writing git command; read-only git (status/log/diff/show/blame) OK; only trigger "Let's lock this in"/"Save state" in live prompt. PRIMARY - never modify MPNs/supplier PNs; never add new RefDes/BOM rows without approval; Murata banned; BOM tables contain only RefDes/MPN/Manufacturer/Part Spec/Supplier PNs/Qty/Procurement Notes. TERTIARY - design/Design_Log/ append-only, never modify existing DEC-NNN files; next is DEC-110. QUATERNARY - never permanently delete; move to .recycle-bin/. SENARY - never modify files without explicit implementation approval; one scope at a time. SEPTENARY - sub-agent prompts must include mandatory preamble block.
