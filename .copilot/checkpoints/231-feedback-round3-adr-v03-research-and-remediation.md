# Checkpoint 231 — Owner feedback round 3, ADR v0.3/v2, research wave, artifact-rule remediation

**Date:** 2027-01-01 ~21:45 UTC · **Branch:** `feature/ai-app-gen` @ `aed0fa5e` (pre-overnight-merges)
**Owner:** asleep; squad runs autonomously until 07:30 UTC stand-up. Owner reboots laptop tomorrow
morning (Windows updates) — this checkpoint + plan + handoff are his clean-start path.

---

## 1. What happened today (2027-01-01)

### Stand-up + feedback round 3
- 07:30 stand-up report delivered (`TASK_LOG/STANDUP_REPORT_2027-01-01.md`); owner feedback in
  chunks 08:20–15:18, all recorded in
  `.copilot/discussions/materialdesign-layout-blueprint/NOTES.md` (the authoritative record).
- **Plan stage-order ruling (owner):** A=coverage → B=shell+scaffold → C=view templates →
  D=3D workbench → E=docking spike → F=plugin host → **G=new: bit-by-bit slice-to-plugin
  migration**. All functionality before docking/plugin features.
- **Decisions A-017…A-024** (now in `TASK_LOG/DECISIONS.md`; file reclassified from
  `ASSUMPTIONS.md` by owner — "no open assumptions, they are decisions"): ContentApi image
  **BLOB + MD5/SHA256/SHA512** (A-018); **Abstractions libraries for both APIs** (A-019);
  **TPH single-table + EAV metadata generic storage** (A-020); plugin **dual spike** Asv vs
  McMaster (A-021); workbench scene/wiring rulings (A-022); location policy (A-023); testing
  rules (A-024: traits enforced, Stryker P1, no mutation skips w/o owner sign-off, goldens
  release-PR-only, migration testing → PR template).

### Owner app-review findings (recorded, NOT yet actioned except where noted)
- Trace Speed Slider broken; 3D view has no PTZ; **map wrong** (Bletchley in Australia, pin
  drift, globe↔map zoom-transition jumps — root causes found by location research); Topics/
  Profiles empty (**fixed — DB seeded 15:55 UTC**: 36 profiles/11 topics/etc.); Dashboard
  PoE+ Status text black; CLEAR resets to "AAA" instead of loaded config.
- Owner rulings: all findings to be fixed; map fixes BEFORE layout-template work; no demo/
  attract mode; no sound (USM buzzer only); Rowan B1–B7 approved.

### Research wave (all reports now in `TASK_LOG/` per owner rule)
- **SIGABA** (`SIGABA_RESEARCH_2027-01-01.md`): verified vs US Patent 6,175,625 + CSP 1100(C)
  (1944) + Pekelney/Lasry/SigabaMK2. Owner model faithful except the original "3 middle rotors
  fixed speeds" (that's the control cascade; cipher bank = 5 magnets, any 1–4 of 5 per keystroke
  — owner corrected himself). Multi-trace mux replication **verified mathematically exact** on
  his 6-bit/rotary-encoder hardware. `sigaba-design.md` F1–F4+K3 scheme = reconstruction
  artefact in NO source → **owner ordered full content recreation** (Alex wave in flight).
- **Location** (`LOCATION_RESEARCH_2027-01-01.md`): root-caused the map bugs — double-sign
  parser gap, dedup defeated (one row per document), configurations/topics never seeded, 8
  coordinate errors (E1–E8). Fix wave dispatched to Sam (registry + parser + dedup + E1–E8 +
  verification-status marking), BEFORE layout-template work.
- **Typex** (retry in flight after infra timeout; guardrailed to **public/open sources only**,
  classified facts recorded as such): report → `TASK_LOG/TYPEX_RESEARCH_2027-01-01.md`.

### ADRs
- **Workbench ADR v0.3** + **ContentApi ADR v2** committed (`a458c38d`), markdownlint clean.
  v0.3 folds every 14:18/15:18 owner ruling (§9.5 Option A, fan-in→RoutingController rule,
  language-model-first, mini-stacks 1–6 + load-detected-hardware button, Typex placeholder).
  Owner to review v0.3 at stand-up. DEC-111 unchanged (Design_Log append-only).

### Commits today (feature/ai-app-gen)
`4524ea4` bookkeeping + PDF · `765ccbe` Stryker MTP fix (**real score 53.98/56.14/55.74%**,
399–415 killed; upstream-verified route, no decompiling) · `496e0e6` notes/memory sync ·
`a458c38` ADR v0.3/v2 · `aed0fa5` coverage-script retirement (USAGE.md raw commands).
Tree clean at handoff. 7 stale worktrees culled to `.recycle-bin/`; 7 stale squad branches
deleted (all verified merged).

## 2. Rule violation + remediation (owner caught it — owned, no excuses)
Research artifacts were written to **session storage** instead of repo `TASK_LOG/` — violates the
owner's rule that agents may not write outside the repo (TASK_LOG explicitly permitted).
**Remediated:** SIGABA + location reports copied into `TASK_LOG/`; Typex agent redirected to
`TASK_LOG/TYPEX_RESEARCH_2027-01-01.md`; POLICY memory stored; **standing rule: all repo-bound
agent artifacts go in `src/Software/GUI_App/TASK_LOG/`**.

## 3. In flight at handoff (overnight — collect results at stand-up)
| Agent | Worktree/branch | Task |
| --- | --- | --- |
| Sam | wt-sam-geo / squad/sam-geo-fix | Location fix wave (registry, parser, dedup, E1–E8, verification marking) |
| Alex | wt-alex-sigaba / squad/alex-sigaba-content | SIGABA content recreation (owner-ordered; citations; verified marking; definition update) |
| typex-research | read-only | Typex research → TASK_LOG (public sources only) |
| Avery | wt-avery-tests / squad/avery-test-gaps | Close Stryker survivor gaps (~210 string mutants + ~15 boundary tests) |
| Jordan | wt-jordan-ui / squad/jordan-ui-fixes | PoE+ black-text fix + CLEAR reset-to-loaded-config fix |

## 4. Morning sequence (owner's requests, 21:45 UTC)
1. **Stand-up 07:30 UTC** — report all of today's changes + agent results; owner reviews.
2. **Run the agent-launcher performance log for this session** AFTER the report (owner wants
   latest stats to tune Strata parameters) — `.copilot/agent-launchers/` (this session's
   launcher lineage: strata-local/qwen4-35b-a3b-ud-iq4_xs).
3. Checkpoint 231 + plan + handoff are ALREADY WRITTEN (this file) so the owner can reboot
   cleanly; update again in the morning with overnight results before the stand-up.
4. Then PAUSE for owner feedback (per SESSION_START protocol).

## 5. Open owner-decision queue (for stand-up)
- ADR v0.3 review (workbench) + v0.2 §9.5 already resolved (Option A).
- Stryker merge already done (`765ccbe`); Avery's gap-closure results pending.
- Typex scope decision after research lands (entity + related content + reproduction definition).
- `sigaba-design.md` disposition after Alex's recreation wave.
- Kiosk forced-build confirmation; D1 Apply-only-gating discussion; double-step callout topic.
- ContentApi rework timing (TPH wave) vs coverage programme sequencing.
- Worktree cleanup of the five in-flight worktrees after merges.

## 6. POST-CHECKPOINT ADDENDUM (2027-01-02 stand-up; merges EXECUTED)

All five waves MERGED per Izzy's approval (order Sam → Alex → Avery → Jordan):
`bb816d73` Sam location wave · `634db5d7` Alex SIGABA content · `dc4079f0` Avery test-gap
(golden pins updated: configs 21→22 @11, variants 10→11, sigaba TheoryData pin) ·
`9dc1f006` Jordan PoE+/CLEAR fixes. Post-merge: **Models 194 · UI 260 · Integration 44 =
498/498 green, build 0/0**. Perf snapshot recorded (`e2c79a95`).

Izzy's 08:25/09:36 decisions (full record in NOTES.md §7): dead-data DEFERRED post-layout
(Id→GUID preference noted); TPH starts AFTER his ADR v2 review; D1 gating SETTLED (no gap);
kiosk = OS config, NO special build, teaching session queued (hardening = v1.1 candidate);
model extensions #1 APPROVED / #2 REJECTED / #3+#5 DISCUSSION / #4 TPH-absorbed; Typex G1+G2
already covered, G3/G4/step-order DISCUSSION, G5 = char-map flag idea; **typex.md content-fix
wave APPROVED**; Stryker: research first, lazy-init refactor likely (needs sign-off);
hardware-squad note task QUEUED (verified details for the online hardware squad).

Izzy's post-reboot sequence: reboot → Stryker-research agent launched → his ADR v2 review →
approve → Jordan (TPH) → ADR v0.3 review → deeper discussions (#3/#5/G3/G4/step-order) →
CPLD discussion → queue further tasks.