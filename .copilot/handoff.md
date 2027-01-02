# Enigma-NG Handoff

This file is the generic repo-local handoff note for session-to-session context that is useful to
keep near the design docs but is **not** itself a source of design truth.

---

## ⏭️ Next Session — Start Here

**2027-01-02 - checkpoint 231 addendum (post-merge; Izzy reboots today).** Address the owner as
**Izzy** (never "owner"). Follow `.copilot\SESSION_START.md` as usual (directives + squad init +
global todo seed — unchanged, never skip). Then read, in order:
1. `.copilot\checkpoints\231-feedback-round3-adr-v03-research-and-remediation.md` **§6 addendum**
2. `.copilot\plan.md` → **Current Status**
3. `.copilot\discussions\materialdesign-layout-blueprint\NOTES.md` **§7** (Izzy's 08:25/09:36
   decisions — the authoritative feedback record for today)
4. `src\Software\GUI_App\TASK_LOG\DECISIONS.md` (A-001…A-024 — all owner rulings; **no open
   assumptions exist**)
5. `src\Software\GUI_App\TASK_LOG\TODO.md` (work queue)

**State at handoff:** `feature/ai-app-gen`, tree clean. ALL overnight waves MERGED per Izzy's
approval: `bb816d73` Sam (location registry/parser/dedup/E1–E8), `634db5d7` Alex (SIGABA verified
content + ECM Mark II definition), `dc4079f0` Avery (Models 70→194, mutation 51.28%→70.85%, golden
pins updated), `9dc1f006` Jordan (PoE+ contrast + CLEAR fixes). **Post-merge 498/498 green
(Models 194 · UI 260 · Integration 44), build 0/0.** Perf snapshot recorded (`e2c79a95`).

---

### DETAILED ACTION PLAN (Izzy's ruling — execute in order; do NOT skip ahead)

**Phase 0 — Session resume (immediate)**
- Run SESSION_START; recreate the daily **07:30 UTC stand-up schedule** if absent (schedules are
  session-scoped and do not survive the reboot).
- Verify tree clean + `dotnet build` 0/0 + the three suites green (expect 498/498).

**Phase 1 — Approved dispatches (launch as background agents)**
- **⚠️ FIRST — Map → ContentApi data-path fix (A-025), launch immediately at session start** (Izzy
  directive 2027-01-02, its own task): the Map slice reads pin coordinates from the **embedded static
  resource** (`GeoRegistry` → baked-in `locations.json`) and never touches ContentApi (`IContentClient`
  has no locations method) — a deviation from the Content-API-for-all-educational-content architecture
  (owner 2026-12-31, no fallback) and from A-023 (content references DB location entities). **Fix:**
  add `IContentClient.GetLocationsAsync` + a ContentApi endpoint; `MapViewModel` reads `MachineLocation`
  rows from the DB like every other slice; keep `locations.json` as the **seed** source only
  (registry → seed → DB → API → map single-source) so coordinate fixes flow via DB re-seed, not rebuild.
  **Sequencing constraint: this MUST be in place before any ADR v2 / TPH implementation begins** — when
  Izzy gives the ADR v2 go-ahead, the TPH work builds on this corrected path. Route to a backend/content
  agent (Jordan or a ContentApi specialist); coordinate with the TPH work so they don't collide.
- **Remove dependency auto-start + document correct startup (A-026)** (Izzy directive 2027-01-02): the
  app must NOT launch its own dependencies — in the real system **systemd** starts them. Remove the
  `HardwareApiLauncher.TryLaunch()` auto-start from `EnigmaNG.Desktop\Program.cs` (and the related
  `ENIGMANG_HARDWARE_API_EXE` auto-launch help text). Document the correct startup so it matches
  Izzy's VS solution debugging configuration (multi-project start-up): **ContentApi (:5218) →
  HardwareApi (:5219) → App**. Update the root copilot-instructions "run the desktop app" line + any
  TASK_LOG/agent-launcher notes. Can run in parallel with A-025 (no file overlap).
- **Stryker research agent** (Izzy item 2): investigate community fixes for the static-initializer /
  MTP harness artifact (~186 of 216 survivors are false). Sources: Stryker.NET GitHub issues/PRs,
  xunit.v3/vstest interaction, available flags/configs. **No decompilation.** Deliverable: options
  matrix + recommendation, INCLUDING feasibility of a lazy-initialisation refactor of hot static
  initialisers (Izzy's likely endgame — static initialisers are a bad smell to him — but that is a
  PRODUCTION change needing his explicit sign-off). Route to Avery (mutation owner) or a research agent.
- **typex.md content-fix wave** (APPROVED): correct the factual errors flagged in
  `TASK_LOG/TYPEX_RESEARCH_2027-01-01.md` §7.3 — "no reflector / not self-reciprocal" (wrong: Typex
  is reflective), "2 notches per rotor" (wrong: 4–9), "Mk III most widely used" (wrong: Mark II),
  overstated "never broken" (Germans briefly exploited Dunkirk/Tobruk captures). Add citations; mark
  verified. Same pattern as Alex's SIGABA wave.
- **Hardware-squad note task** (QUEUED — Izzy wants it for the ONLINE hardware squad so no wrong
  hardware gets built): add a verified-historical-details note to the hardware docs. Authoritative
  sources: recreated `.copilot/discussions/sigaba-discussion/sigaba-design.md` (+ §8 audit),
  `TASK_LOG/SIGABA_RESEARCH_2027-01-01.md`, `TASK_LOG/TYPEX_RESEARCH_2027-01-01.md`. Key SIGABA facts
  the firmware must honour: 5 stepping magnets selecting any 1–4 of 5 cipher rotors per keystroke
  (never 0, never all 5); control-bank cam cascade (wheel 3 every keystroke, wheel 4 via wheel-3 cam,
  wheel 2 via both, wheels 1 & 5 static per message); routing 26→9 leads → 9-of-10 index paths → 10
  paired into 5 magnet leads (pairs {0,9},{1,2},{3,4},{5,6},{7,8}); control chain fed by 4 constant
  live wires (CSP-889 F/G/H/I; CSP-2900 = 6 injections + alternating direction); index wheels 5×10
  static/manual; cipher bank one-way no reflector; 26-pole mode switch O/P/R/E/D; paper-tape output;
  positions latched per keystroke (clutch lockout); rotor maze wirings UNPUBLISHED. Confirm scope
  with Izzy before dispatching.

**Phase 2 — Housekeeping**
- **Worktree cleanup**: all five worktrees' waves are merged — verify nothing unmerged remains, then
  move `wt-sam-geo`, `wt-alex-sigaba`, `wt-avery-tests`, `wt-jordan-ui`, `wt-avery-coverage` to
  `.recycle-bin\` (QUATERNARY) and delete the merged `squad/*` branches. Keep `feature/ai-app-gen`.
  (Izzy previously required verification before removal.)
- Commit any remaining session artifacts (path-scoped).

**Phase 3 — Izzy's ADR reviews (his task; support, don't pre-empt)**
- Izzy reviews **ADR v2 (ContentApi)** → on his approval, dispatch **Jordan** to implement: TPH
  single-table storage + EAV metadata table + plugin converters; image BLOB + MD5/SHA256/SHA512
  (hash dedup, filename = metadata); Abstractions libraries for BOTH APIs
  (`EnigmaNG.ContentApi.Abstractions`, `EnigmaNG.HardwareApi.Abstractions`); seed-loader adaptation;
  **unlock seed-all-entity-types** (configurations/topics — was held for TPH); forward-only migration
  path from the per-entity schema; test fixtures — standardise the DB test pattern (Izzy suggested
  ThrowawayDb; current pattern = temp per-class SQLite + WebApplicationFactory + `EnigmaNg:ContentDb`
  connection-string swap + IDisposable cleanup + real Migrate() — adopt/standardise whichever he
  prefers).
- Izzy reviews **ADR v0.3 (workbench)** → fold any feedback (v0.4 if needed).

**Phase 4 — Deeper discussions with Izzy (after his ADR reviews; roll outcomes into ADR v0.3)**
- **Multi-chain / parallel signal paths** (model extension #3): Izzy thought SIGABA has a
  software-defined static-input component for the control rotors — clarify what Alex's proposal means
  and decide the model.
- **Mode-switch representation** (#5): explain to Izzy what O/P/R/E/D actually does (encipher/decipher
  duality by reversing maze connections, no reflector) and decide.
- **Typex G3** (arbitrary non-pair plugboard permutations) + **G4** (two stators per stack) +
  **step-before-encipher ordering** (affects firmware stepping) — discuss each in depth. (G1 ring
  setting and G2 multi-notch are ALREADY covered — RingSetting field + Izzy's trigger-array step
  config; G5 rotor orientation ≈ char-map flag per Izzy.)
- **CPLD discussion** for the online hardware squad — confirm the correct stepping info so the
  hardware squad builds from verified facts.

**Phase 5 — After discussions**
- Launch the **layout-discussion implementation** (IMPLEMENTATION_PLAN.md stages A–G) once Izzy signs
  off the plan + ADR v0.3.
- **Kiosk teaching session** (queued by Izzy — after layout tasks launch): OS-level kiosk config on
  CM5 (autostart etc.; NO special build) + the "hardening" options (likely a v1.1 milestone item).
- **Dead-data cleanup** — DEFERRED until after layout implementation (Izzy: unused bits expected
  during transition; Name-strings display once Custom component definitions land; **Id→GUID** is
  Izzy's future preference).
- **Double-step callout** topic (queued discussion from earlier stand-up).

---

**Git rules:** explicit pathspecs (`git commit -- <paths>`), never `-A`; local commits only, never
push. **Standing rules:** repo-bound artifacts go in `src\Software\GUI_App\TASK_LOG\` (never session
storage); no tool decompilation (public GitHub source/docs/issues only); mutation-testing way-forwards
are Avery's responsibility (no escalation to Izzy); no mutation skips without Izzy's per-case
sign-off; **file copies preserve old timestamps — touch or force-rebuild after copying (Avalonia BAML
incremental trap)**; D1 Apply-only gating is SETTLED (no gap); kiosk = OS config, no special build.
**Known launcher issue:** the automated Strata perf-CSV poller stops at the 12 h `MaxSamples` cap —
see `.copilot\agent-launchers\PERF-CSV-CAPTURE-ISSUE.md` (online model to fix before next session).

### Prior handoff (2027-01-01 - checkpoint 231)
the standard startup process (directives + squad initialisation + global todo seed) is unchanged
and must not be skipped or replaced. Then read
**`.copilot\checkpoints\231-feedback-round3-adr-v03-research-and-remediation.md`**, the Current
Status section of `.copilot\plan.md`, and `src\Software\GUI_App\TASK_LOG\TODO.md` (work queue).
The authoritative feedback record is
`.copilot\discussions\materialdesign-layout-blueprint\NOTES.md`; owner decisions A-001…A-024 live
in `src\Software\GUI_App\TASK_LOG\DECISIONS.md` (reclassified from ASSUMPTIONS.md — **there are
no open assumptions**; entries are owner rulings). State at handoff: `feature/ai-app-gen` @
`aed0fa5e`, tree clean; Stryker mutation testing working (~54–56%, `765ccbe`); workbench ADR
**v0.3** + ContentApi ADR **v2** committed awaiting owner review; content DB seeded for owner
verification; research reports in `TASK_LOG\` (SIGABA + location; Typex in flight). **Five agents
were in flight overnight** (Sam location-fix wave, Alex SIGABA content recreation, typex-research,
Avery test-gap closure, Jordan PoE+/CLEAR fixes) — check their worktrees/branches for results and
merge or hold per owner feedback. **Morning tasks:** 07:30 UTC stand-up report → run the
agent-launcher performance log for the session (owner wants Strata-tuning stats) → refresh
checkpoint/plan/handoff → PAUSE for owner feedback. Cadence: daily **07:30 UTC** stand-ups
(moved from 06:00 to align with the owner's office arrival after 2027-01-04); extension to
~2027-01-05; owner shuts down 2027-01-04 and returns to work 04/01. Working model: per-agent
worktrees on `squad/{agent}-{task}` branches, agent-owned rebases, coordinator merges `--no-ff`.
**Git rules:** explicit pathspecs (`git commit -- <paths>`), never `-A`; local commits only,
never push. **New standing rules (2027-01-01):** repo-bound agent artifacts go in
`src\Software\GUI_App\TASK_LOG\` — never session storage (violation remediated; POLICY memory
stored); no tool decompilation (public GitHub source/docs/issues only); mutation-testing
way-forwards are Avery's responsibility (no owner escalation); no mutation skips without owner
per-case sign-off.

**Additionally (additive to the normal startup):** recreate the morning stand-up schedule —
schedules are session-scoped and do not survive reboots. Create via the schedule tool: cron
`30 7 * * *`, prompt: *"Daily 07:30 UTC stand-up for the Enigmatic app (owner Izzy reviews at
~07:30, aligned to his office arrival after 2027-01-04; extension runs to ~2027-01-05). By now:
ensure ALL work in progress is committed, the solution builds with 0 warnings, all three test
suites are green. Collect the results of any in-flight agent worktrees (check `.copilot/checkpoints/231-*.md`
section 3 for the roster), merge or hold per owner feedback. Prepare the stand-up report: today's
changes (commit hashes + summaries), agent results, test totals, open owner-decision queue from
the checkpoint. AFTER presenting the report: run the agent-launcher performance log for the
session (owner wants latest Strata stats for parameter tuning — `.copilot/agent-launchers/`).
There are NO open assumptions to walk — decisions live in `src\Software\GUI_App\TASK_LOG\DECISIONS.md`
(A-001…A-024, all owner rulings). Then PAUSE and wait for the owner's feedback. Branch
feature/ai-app-gen, local commits only, never push, path-scoped git add with explicit pathspecs,
never -A. Use only the repo's Squad roster (.squad/team.md) for dispatches."*

### Prior handoff (2027-01-01 - checkpoint 230)

**2026-12-31 - checkpoint 230 (reboot handoff).** Follow `.copilot\SESSION_START.md` as usual —
the standard startup process (directives + squad initialisation + global todo seed) is unchanged
and must not be skipped or replaced. For THIS work thread, session state is app-local:
**`src\Software\GUI_App\TASK_LOG\TODO.md`** (work queue) with full detail in
**`src\Software\GUI_App\TASK_LOG\OWNER_FEEDBACK_2026-12-31.md`** (feedback round 2, organised A–E
with dispatch grouping). Headlines: **A8 critical** (owner sees Bletchley Park in the sea near
Australia — re-verify map geography end-to-end), **B3 major UX** (visible scrollbars in every
scrollable region — asked five times), **A1** (Signal Trace regression), **D4/D5 approved**
(ContentApi app-side wiring for everything + create the DEC including the citations-for-all-content
decision), **E4** (stray `.NET Host` processes locking HardwareApi DLLs — investigate root cause),
**D3** (configuration workbench vision — ADR first, owner reviews before build). State at handoff:
green at `bf520c8` (293/293 tests, 0 warnings, launch smoke OK), everything committed, no agents
running. Cadence: daily **06:00 UTC** check-ins; extension to ~2027-01-05. Working model:
per-agent worktrees on `squad/{agent}-{task}` branches, agent-owned rebases, coordinator merges
`--no-ff`. **Git rules:** explicit pathspecs (`git commit -- <paths>`), never `-A`; local commits
only, never push.

**Additionally (additive to the normal startup):** recreate the nightly check-in schedule —
schedules are session-scoped and do not survive reboots. Create via the schedule tool: cron
`0 6 * * *`, prompt: *"Daily 06:00 UTC check-in for the Enigmatic app (owner Izzy reviews at
~06:00; extension runs to ~2027-01-05). By now: ensure ALL work in progress is committed, the
solution builds with 0 warnings, all three test suites are green, and the app is in a working
state (do NOT auto-launch the app — the owner opens the solution himself). Prepare a concise
progress report: what was completed (commit hashes + one-line summaries), current test totals,
app state, open questions. Then PAUSE and wait for the owner's feedback. If something is broken
at 06:00, fix it before reporting. Branch feature/ai-app-gen, local commits only, never push,
path-scoped git add with explicit pathspecs, never -A. Use only the repo's Squad roster
(.squad/team.md) for dispatches."*

### Prior handoff (2026-12-31 - checkpoint 229)

**2026-12-31 - checkpoint 229.** Follow `.copilot\SESSION_START.md`, then read the current section
of `.copilot\plan.md` and `.copilot\checkpoints\229-owner-feedback-round-and-worktree-waves.md`.
The owner's 2026-12-30 feedback round is COMPLETE and merged (timeline UX, shell nav + background
API launch, dashboard scroll/wireframe, LiveModel trace rework, map geography/framing fix,
profiles/config photo + reflector-path fixes, Settings CycloneDX licenses + font size, 5
crypto-history articles with citations). Overnight worktree waves added: per-platform head
projects (`EnigmaNG.Linux`, `EnigmaNG.Mac`), ContentApi ADR + EF/SQLite skeleton (DEC-111
candidate), UX audit fixes (N-1/N-2/N-3/N-5), and a 257-literal MaterialDesign theme sweep with
WCAG AA fixes. Suite: **288/288 green** (Models 70 / UI 196 / Integration 22), build 0 warnings,
launch smoke OK at `37d4c81`. Cadence: **daily 06:00 UTC check-ins** — working app, green suites,
everything committed, then PAUSE for owner feedback until ~2027-01-05. Working model: per-agent
worktrees on `squad/{agent}-{task}` branches, agent-owned rebases, coordinator merges `--no-ff`.
Open: citations rendering pipeline (N-4/W-1), N-8/N-9 consistency, ContentApi app-side wiring,
DEC-111 file. **Git rules:** explicit pathspecs (`git commit -- <paths>`), never `-A`; local
commits only, never push.

### Prior handoff (2026-12-30 - checkpoint 228)

**2026-12-30 - checkpoint 228.** Follow `.copilot\SESSION_START.md`, then read the current section
of `.copilot\plan.md` and `.copilot\checkpoints\228-post-hibernation-recovery-and-production-sweep.md`.
Post-hibernation recovery is COMPLETE: globe view mode (`eb4e7bd`), dashboard hardware health/fault
surface (`fdf4e40`), Doxygen gate-prep (`90b0268`), and a startup-crash DI fix with regression guard
(`a5123bc`). Production sweep passed: clean-checkout 207→208 tests green, lint clean, screenshots
captured (session folder), Velopack repack verified. Cadence: **daily 22:00 UTC check-ins** —
working app, green suites, everything committed by check-in, then PAUSE for owner feedback until
~2027-01-05. Open candidates pending owner feedback: globe interaction polish, `GUI_App\GUI_App`
folder rename, `PER_OS_BUILD_PLAN.md` lint cleanup. **Shared-worktree rule unchanged:** commit with
explicit pathspecs (`git commit -- <paths>`), never `git add -A`; local commits only, never push.

### Prior handoff (2026-12-24 - checkpoint 227)

**2026-12-24 - checkpoint 227.** Follow `.copilot\SESSION_START.md`, then read the current section
of `.copilot\plan.md` and `.copilot\checkpoints\227-squad-routed-rebuild-arc.md`. The owner's GUI
rebuild brief on `feature/ai-app-gen` is being executed by the Squad team as bounded parallel
assignments in one shared worktree (deadline 2026-12-30 09:00 UTC, local commits only). Latest
state: TinyFFR 3D port with 2D fallback, per-OS build split (`EnigmaNG.App` core + thin
`EnigmaNG.Desktop` head), map geography/theatre/clustering, wireframe-fidelity rounds (dark-text
sweep, rail flyouts, timeline, dashboard), hardware config-apply + fault simulation, educational
Topics in-app, review rounds 1–4 merged. Suite green: Models 70 / UI 88 / Integration 22; UI
project 0 warnings. Remaining: packaging-gate round (screenshots/Velopack/Doxygen), dashboard
fault surface (in flight), review round 5 (in flight), folder-rename fast-follow, optional globe
stretch. **Shared-worktree rule:** commit with explicit pathspecs (`git commit -- <paths>`),
never `git add -A`; do not leave files staged across long intervals; report (don't fix)
out-of-scope build breakage.

### Prior handoff (2026-12-22 - checkpoint 210)

**2026-12-22 - checkpoint 210.** Follow `.copilot\SESSION_START.md`, then read the current section
of `.copilot\plan.md` and `.copilot\checkpoints\210-strata-0189-launcher-fixes-local-session-ready.md`.
The local AI launchers are FIXED and proven end to end (do NOT redo or re-test them from a local
session): Strata engine 0.1.89 runs with the crash workaround `--set STRATA_PREFILL_LAYER_MAJOR=0`
(~2,120-2,190 tok/s on the ~75K-token session-start prompt), launches cannot download engines
(empty `--feed` guard), tuning is opt-in (`-Tune`), port-8080 reuse checks the engine identity, the
whole Strata process tree stops on exit, and the llama.cpp script has no YaRN and working perf
capture. Start a local session with `.\.copilot\agent-launchers\launch-copilot.ps1 -Provider strata`
(or `start-qwen-strata.ps1`). While served by local Strata, never restart/stop/update/re-tune Strata
or live-test launchers (the session's own model would die): those need an ONLINE session. Known,
owner-acknowledged states: `deps.sql` stops loading at line 149 (temporary until the owner
re-creates the todo list; do NOT fix) and `repo-state.md`'s "Current highest: 198" is stale (next
checkpoint: 211). **Priorities are unchanged from checkpoint 209** (owner review of the consolidated
path via this first local session; online-provider changes; llama.cpp phase 2; basalt; sourcing
table feedback; backlog tree review frozen; capture go-decision/instrument inventory owner-triggered
only), plus the two launcher follow-ups recorded in full in `plan.md`: (1) the owner posts the
drafted 0.1.89 crash evidence on Niko1221/Strata#10724 and the team tracks the fix; (2) the
`kv-resident` experiment (online session only; current evidence is against a change). All launcher
and checkpoint changes are uncommitted for owner review (SECONDARY).

### Prior handoff (2026-12-21 - checkpoint 209)

**2026-12-21 - checkpoint 209.** Follow `.copilot\SESSION_START.md`, then read
`.copilot\checkpoints\209-poc-closures-backlog-tree-launcher-consolidation.md`. All squad-side
PoC pre-capture closures are DONE (T521 closed, library 159/159/136/136, Blaster pin map frozen,
break-off-tab JTAG adopted, DEC-110 seals the protection rejection, I2C provision + Pi scope rule,
PST-05 re-criteria) — do NOT redo any of it. **First tasks, in the owner's stated order:**
(1) review WITH the owner whether the new consolidated launcher scripts (`launch-copilot.ps1` /
`launch-strata.ps1`, phase 1, dry-run verified) worked as expected in his proof session;
(2) if proven, discuss and apply the online-provider changes (default resume of the owner's online
session — ID provided by owner at apply time, not persisted per sanitisation — plus the
default-prompt callout about offline progress and reviewing changes since the last checkpoint),
then implement the llama.cpp consolidation (phase 2); (3) research and implement the basalt variant
(`D:\basalt-v0.9.0`, NVFP4 model). In parallel: re-present the component sourcing table
(`poc-parts-sourcing-table.md`, 12 rows) for the owner's sourcing feedback — he suspects some
components may be documented incorrectly. The backlog tree is FROZEN pending his full review.
Capture go-decision and instrument inventory: owner-triggered only — do not push.

### Prior handoff (2026-12-19 - checkpoint 208)

**2026-12-19 - checkpoint 208.** Follow `.copilot\SESSION_START.md`, then read
`.copilot\checkpoints\208-library-symbol-restore-mod-rebuilds-cleanup.md`. The overnight
owner-authorised work is DONE: 19 missing symbols restored (library now 158/158/135/135, all four
formats validate clean), 7499111121A and SIT1602 `.mod` blocks rebuilt, `3D_Models` extensions
cleaned, redundant vendor zips and strays retired, agent-scripts index lint fixed, Scribe decisions
pass-2 complete. Do NOT redo any of it. Awaiting the owner: (1) T521B106M016ATE100 joint
requirements review (closes the clarifications-r9 SRC-01 row), (2) backlog re-ordering review (ready
set + anomalies in checkpoint 208 section 6), (3) three questions: SK6812MINI-E source zip is gone
from the repo (re-supply or drop?), SIT1602 `.mod` graphics are 10x-scale placeholders (full
graphics rebuild?), and the 16 cosmetic unnamed alignment-hole `.mod` blocks (defer?). No launcher
tuning this session - owner wants real-session stats vs the committed baseline first. Tonight's
git-tracked changes (4 discussion-file retirements, agent-scripts index.md, checkpoint set) await
owner review/commit per SECONDARY.

### Prior handoff (2026-12-19 - checkpoint 207)

**2026-12-19 - checkpoint 207.** The library fix-and-verify task is COMPLETE - do NOT re-run the
checkpoint 206 repair order. Follow `.copilot\SESSION_START.md`, then read
`.copilot\checkpoints\207-library-repair-verification-launcher-tuning.md` for the open items:
(1) owner-triggered perf recording before the laptop reboot (this session's strata engine predates
the capture scripts; record manually via `/metrics` counter deltas per
`.copilot\agent-launchers\performance-log.md` - the team must not sample proactively), (2) backlog
re-ordering review (owner suspects wrong order / missing blockers), (3) T521B106M016ATE100
requirements joint review (closes PoC CL9 Q1), (4) full library verification pass (139-vs-158
symbol accounting, `.mod`-vs-`.pretty` divergence list, `3D_Models` `.stp` quirk renames,
agent-scripts index legacy lint), (5) owner decision on the 7499111121A legacy `.mod` `$MODULE`
block rebuild (LED pads NPTH-vs-THT + mirrored coordinates), (6) review of the tuned launcher
scripts and first real-session perf CSVs. All of today's file changes are uncommitted - git
staging and commits are owner-only per SECONDARY.

### Prior handoff (2026-12-18 - checkpoint 206)

**2026-12-18 - checkpoint 206.** Follow `.copilot\SESSION_START.md`, then read
`.copilot\checkpoints\206-session-reconciliation-and-library-load-failure.md` and resume in its
order: (1) repair `SamacSys_Parts.kicad_sym` so it loads in KiCad 10 (BOM + line-1 splice;
compare against `.bak`/backups on disk first, never git), (2) repair the `.lib`+`.dcm` load
failure, (3) fix the `.mod` sync gaps (`7499111121A`/`SIT1602` `$INDEX` entries, stale
`LAN-TRANSFORMER-WE-RJ45LAN`, `$EndMODULE` mismatch, `$EndLIBRARY`), (4) then the owner-approved
full library verification pass with re-scoped, script-driven spawns (agents must NOT read whole
library files — that crashed two sessions), (5) owner to review/commit the staged SESSION_START
and max10 R5 discussion changes. `3034TR` remains a capture hold; the LED review is superseded
by Decision R9-LED (test-point pads).

### Prior handoff (2026-12-07 - checkpoint 205)

Use `.copilot\checkpoints\205-kicad-capture-holds-then-led.md` for the two pin-mapping discrepancies.

1. Resolve **`3034TR` and `7499111121A`** in the private KiCad 10 library using the symbols,
   footprints and 3D models the owner has downloaded for both. The downloads are **not yet
   inspected or imported**. Verify the physical pin mapping in both formats before closing
   either hold. If the library is missing, ask for the owner's private backup; do not use Git.
2. Then review the **two-lead bicolour status LED** against `part-requirements-r5.md` section 2
   when the owner supplies a candidate. The owner is sourcing it; no search is needed now.

Samtec `-K` denotes the polyimide pick-and-place dot, not a functional difference. No connector
change or owner decision is pending on that point. Only handoff documents were updated for
this pause; production fold-in still waits for the designed, manufactured and tested PoC.

### Prior session update (2026-12-03, checkpoint 204)

**2026-12-03 morning update: ERM8 reconciliation complete after checkpoint 204; PoC R9
and module R5 await owner review.** Read
`.copilot\checkpoints\204-kicad-library-import-repair-notes-audit.md` for the overnight snapshot,
then the morning follow-up below, which closes its ERM8 re-download request.

**Earlier 2026-12-02 update: PoC R9 keycap revision ready for owner review; module R5 unchanged.**

Follow `.copilot/SESSION_START.md`, then the current `.copilot/plan.md` section and
`.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md` Entries 29-38.
The owner explicitly authorized applying accumulated keycap input to the discussion revision
before TEMPEST. Checkpoint 204 is latest; checkpoint 203's hot-plug/open-item guidance predates
current corrections. Canonical todos are unchanged.

Morgan delivered PoC `poc-capture-readiness-r9.md`, `clarifications-r9.md` and updated its README.
Module `module-pinout-proposal-r5.md`, its questions/drawing/four PNGs and README are unchanged.
Prior coordinator consistency checks covered R5/R8; do not imply R9 has qualified hardware.
Owner approval and engineering/physical qualification remain open. Earlier rounds, prior owner-log
entries, original KLE JSON/PNG, historical state sections and all user-staged/uncommitted work are preserved.

Key corrections: equal-value star with only its centre KO-CAP; ordinary lab startup/stability
instead of the separate A/B hot-plug arrangement; both resistor supplier lists confirmed; all
module QSS sockets retain receiving holes and the carrier uses one guided connector J1 as the
proposal default; completed OA-1 measurements; parallel contacts and raw/debounced selection
share one FPGA input per logical key across the R-B set; Casey's proposed manual tests are in
R9 Section 5.13 (source Entry 27). No bench tests have run.

The PoC README contains the cross-package sourcing requirements. Remaining engineering includes
mixed-connector mating/tolerances, selected package interfaces, TPS757 output-C/ESR stability,
the input-protection path and debounce timing. These are not owner calculation questions.
The five-capacitor input star does not qualify the LDO output network.

R9 now incorporates Entries 30-36:

- Space measured 117.9-118.0 x 18.32 mm; middle stem centred, outer stems about 100 mm apart,
  working offsets about +/-50 mm. These are sample data, not qualified fit/tolerances.
- Wide rectangular Enter measured 42.0 x 18.2 mm, outer sockets 23.8 mm apart and symmetric:
  **two active outer switches, centre unused**, normally-open contacts parallel into existing
  `ENTER_N`. Do not reopen the choice; seating, full travel, return, rocking and clearance still
  require engineering/physical checks. No stabilizers/extra GPIO or new firmware interface.
- Common 10.65 mm height is reference only; irrelevant to this 2-D work. Current available caps
  define PoC/initial Enigma-NG scope; stabilizer-based variants remain future expansion.
- Received KLE JSON/PNG remain untouched. Normal letter key = 1 x 1; nominal 1U body
  18.25 x 18.25 mm, centred socket. R9 Section 8.2.2 uses 18.25 mm per unit for dimensions and
  initial coordinates, retains explicit multi-unit sizes (including 2U-tall +) and distinguishes
  estimates from measured Space/Enter widths/depths/socket spacings.
- Minimum 1 mm physical neighbouring-cap edge gap remains additive/separate, giving >=19.25 mm
  nominal centres for adjacent normal caps both ways before tolerance allowance. Not final pitch.
  Engineering adjusts derived positions and qualifies the worst-case gaps.
- PH-1 answered by Entry 36: left Shift 23.0 mm wide, right Shift 32.5 mm wide, ONE centred
  switch socket each; common nominal depth 18.25 mm and existing one logical input per Shift.
  Original KLE widths 1.25U/2U remain rough estimates, not measured envelopes.

**Accepted keyboard template, Entry 38:** use `enigma-ng-keyboard-clearance-preview.json`
for subsequent layout work, retaining its filename. Entry 37 removes the obsolete Shift-status
decal and aligns the third-row alphabetic block with Q while keeping the keypad fixed; both
physical Shift keys remain. The owner supplied matching PNG/SVG renders, linked in the PoC
README. Original JSON/PNG stay untouched. The minimum nominal gap remains 1.00375 mm, not a
qualified manufacturing allowance. Acceptance is of the template, not the complete R9/module
R5 proposals or schematic/PCB authorization. No new physical tests are claimed.

**Entry 39 sourcing:** SRC-01 `T520B106M016ATE100` and SRC-09 `FCR7350B`/`FCR7350R` are
recorded with owner supplier codes and qualified against local gap-filled Markdown datasheets
beside each PDF. Both are CONDITIONAL: the T520 row is NRND (blue font, PDF p. 25, independently
confirmed); the sockets need a current budget and footprint/support work and are owner hand-fit.
Voltage derating passes (5.5/16 V = 34.4% versus 80%). For PDF-only datasheets, run
`.copilot\agent-scripts\generate_markdown_datasheets.py` (use `--local-only` outside
`design\Datasheets`), then gap-fill with page citations.

**Entry 40 sourcing:** `T521B106M016ATE100` is recommended for SRC-01 instead of the NRND T520
(black, not NRND; same B case and lands; ESR 100 mOhm; ripple 1.41 A; 125 C rating; derated
14.4 V through 105 C so 5.5 V passes). Comparison lives in
`KEM_T2076_T52X-530_Datasheet.md#entry-40-t521-qualification-and-comparison`. Owner supplier codes
for T521 and SRC-05 `QTS-025-01-L-D-A-K-TR` are recorded verbatim; the T520 row stays as history.

Exact remaining owner questions (CL9 Section 3 / PoC README):

These questions are not prerequisites to discussing TEMPEST.

1. Confirm `T521B106M016ATE100` as the SRC-01 selection (Entry 40 recommendation).

**Library work (2026-12-02/03, owner-approved, complete, checkpoint 204):** Jordan's
`.copilot\agent-scripts\import_kicad_part.py` (dry-run default, `--apply`, `--check-notes`,
`--retire`) imported the T521 symbol, footprint `T521B` and model plus the QTS `-K` 3D model.
Morgan's `repair_kicad_library.py` (with `repair_kicad_sym.py`) fixed every pre-existing
load-breaking defect; KiCad 10 loads all formats (coordinator-verified). Sam fully audited
`src\Electronics\Library\LIBRARY_NOTES.md` (0 items missing from the notes). Owner rule: update
the notes with every library change and run `repair_kicad_library.py --validate` afterwards.
Temp sources are retired to `.recycle-bin\library-retired-20261203\`; backups stay in
git-ignored `temp\`. The remaining library follow-ups are listed in checkpoint 204, except
the ERM8 re-download request closed below.

**Morning follow-up complete (2026-12-03):** fresh ERM8 archives reconciled
`ERM8-010-05.0-S-DV-K-TR` across all library formats. Its modern and active legacy symbols now
use `01`-`20`, matching the installed SMD pad identifiers. Existing footprint geometry and
unrelated symbols/modules are unchanged. Both footprint formats reference the supplied model
at -90 degrees about X; the `.stp`/`.step` copies match the original archive. Model lead/peg
alignment is checked, not physically qualified. Counts: 154 modern symbols, 155 legacy
symbols, 139 `.dcm` entries, 129 `.pretty`, 111 `.mod` modules / 107 index entries, 84
`3dshapes` and 134 `3D_Models` files. The audit has 139 remaining findings, down from 142;
no symbols, footprints or models are absent from the notes.

`LIBRARY_NOTES.md` and the agent-script index are updated; new
`.copilot\agent-scripts\reconcile_erm8_010.py` defaults to verification without changing
library sources. It creates ignored validation output under `temp\_import_work\`; it does
not access `.recycle-bin`. Original downloads remain unchanged. The six-file pre-import
backup and manifest are at `src\Electronics\Library\temp\_erm8_backup_20261203T091054Z\`.
Temp source copies were moved to `.recycle-bin\library-retired-20261203-erm8-54ffd229d525\`.

Process deviation: the import agent reported listing that new retirement destination once
in a separate shell check, contrary to the no-access rule. Do not repeat that access; verify
future moves from source paths only.

The owner has parked the licensing/archive/history decision and will perform any Git removal
manually. No repository copying, tracking, ignore-rule or history changes are authorized.

Other part/footprint/interface selections, computed targets, physical-fit/tolerance checks,
power and debounce qualification stay in the separate engineering gate list, not owner questions.
No Shift width/socket/depth/height question, Space/Enter remeasurement, Enter count decision or
missing-KLE request remains. Actual Shift support/travel/return and clearance remain engineering checks.
Do not infer mounting-stem spacing from nominal key widths. No production edits, capture/layout,
firmware implementation, git writes or canonical todo-status changes are authorized (the
library import, repair, notes audit and morning ERM8 reconciliation are separately
owner-approved). TEMPEST
questions follow this revision; no TEMPEST requirements are approved.

### Prior session update (2026-12-01, checkpoint 203)

**2026-12-01 shutdown handoff: checkpoint 203.**

Follow `.copilot\SESSION_START.md` in full, then read
`.copilot\checkpoints\203-encoder-module-r4-poc-r7-owner-entries-23-24.md`, both discussion
READMEs (`keyboard-led-poc-discussion` and `max10-encoder-module-discussion`), and
`owner-input-log.md` Entries 15-24 (later entries control earlier ones).

Current accepted proposals: PoC `poc-capture-readiness-r7.md` and `clarifications-r7.md`; module
`module-pinout-proposal-r4.md`, `open-questions-r4.md` and `module-pinout-r4.drawio`. The local
MAX10 datasheet is `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md`.

Izzy's Entries 23 and 24 were logged as **note only**. Act on them first:

- **Bulk-cap star (owner correction):** all star capacitors the same value, and only the centre
  one is the KEMET KO-CAP polymer tantalum. r7 got this wrong (no tantalum in the star, plus a
  separate OPT-STORE-DAMP leg with positions A and B). Send Morgan a PoC Round 8 to fix it, remove
  the damping leg, and re-check the hot-plug peak against the 6 V `TPS75733KTTRG3` input limit.
  Check the result against the owner log before accepting it.
- **Part-size rule:** smallest fit-for-purpose part; larger only for parts Izzy will change by
  hand. There is no board yet, so rework is not a reason to upsize.
- **`ERJ-2RKF22R0X`** (0402, module TDO 22 ohm, confirmed): DigiKey `P22.0LCT-ND`, Mouser
  `667-ERJ-2RKF22R0X`, JLCPCB `C413049`.
- **Sourcing table:** add a README table with full requirements for every part Izzy still has to
  source (`ERJ-2RKF68R0X`, `QTS-025-01-L-D-A-K-TR`, the KO-CAP, and any others).
- **Close-out notes:** Power_Module C23 conflict, BOM line 175 thin-film label, BOM line 178 CYP
  R50 MPN (220 ohm part), and the RFC 4648 `+`/`/` DEC amending DEC-035.

Then OA-1 (Izzy's MX switch caliper check) and the TEMPEST discussion (T-1 to T-9).

**No PoC or module design is approved.** No production design files, BOMs, DECs or todo statuses
changed; no schematic capture or layout until Izzy authorises it.

Counts: 161 todos, 216 dependencies; 41 pending, 3 in progress, 113 done, 4 blocked.
No commit authorised. Highest checkpoint is 203; next is 204.

### Prior session update (2026-11-27, checkpoint 202)

**2026-11-27 handoff: checkpoint 202.**

Follow `.copilot\SESSION_START.md` in full, then read
`.copilot\checkpoints\202-keyboard-led-poc-round-3-proposal.md`,
`.copilot\discussions\keyboard-led-poc-discussion\README.md`,
`options-analysis-r3.md`, and `poc-capture-readiness-r3.md`.

The owner gave Round 2 feedback in `owner-input-log.md` Entries 9-13 and started Round 3 in
Entry 14. Morgan's Round 3 concept and capture-readiness package are ready for Izzy's review and
supersede `options-analysis-r2.md` where they differ. They describe a partitioned PoC floorplan
(Output, Input, USM and power/JTAG sections, with the shared HID MAX10 on the Output/Input
boundary), active-low application signals, HID-local theme selection, keyboard options K1-K6 and
Output options O1-O4, the USM dimmer and wake design, the MAX10/power/JTAG support circuits, a
test plan, and a data package for later capture and layout. Read them for specifics.

Waiting on Izzy: the six G1 decisions (experiment capacity, startup experiments, protocol/bias
exceptions, storage scope, dimmer endpoints, assembly face) and the G2 data, led by the
authoritative `10M04SCE144I7G` pinout, configuration and power documents. The repo footprint
library has no LED position data, so the south-LED alignment cannot be extrapolated, and the
provisional 23/75 user-I/O demands are unverified against the real E144 package.

**No PoC design is approved.** Do not start schematic capture or PCB layout until Izzy approves
the concept and explicitly authorizes that phase. No production design files, BOMs, DECs or todo
statuses were changed. The `+`/`/` RFC 4648 correction is deferred to PoC close-out as a separate
DEC amending DEC-035. Production MAX10 replacement remains deferred until after PoC/LED decisions
and the Cypher merge.

Counts: 161 todos, 216 dependencies; 41 pending, 3 in progress, 113 done, 4 blocked.
No commit authorised. Highest checkpoint is 202; next is 203.

### Prior session update (2026-11-05, checkpoint 199)

**2026-11-05 shutdown handoff: checkpoint 199.**

Follow `.copilot\SESSION_START.md` in full, then read
`.copilot\checkpoints\199-usm-authority-bom-jtag-shutdown-handoff.md`.
The user paused for shutdown after receiving the detailed USM/JTAG handoff.

**Do not reopen pin-map unification.** HID left-pair and USM hub interfaces are independently
defined and explicitly approved. Alex's independent review corrected the earlier rejected
framing using DEC-103 through DEC-107 and checkpoint 195.

Completed: USM connector BOM is one male `J1` plus three female `J2/J3/J4`; the consolidated
BOM mirrors those allocations and removes the user-approved obsolete shared JST row; the
64-character Output document now receives colour/brightness from USM via dedicated `J3`
signals. The three changed files passed their checks. No pin table or diagram changed.

The role-named JTAG chain is `TDI_INPUT -> Input ENC -> TDO_INPUT -> TDI_OUTPUT -> Output ENC
-> TDO_OUTPUT`. USM returns this to Cypher's onward chain, not directly to the final FT232H
return. The checkpoint contains the exact pin-by-pin trace, ENC connector positions,
broadcasts, either HID physical ordering, evidence, and the schematic-continuity limitation.

**Still unapplied and awaiting approval:** one USM sentence explicitly joining branch pin 33
`TDO_INPUT` to branch pin 22 `TDI_OUTPUT`, and two Plugboard-termination labels in
`design\Diagrams\usm-connector-topology.drawio` (shape `plugboard`, edge `e7`). These are
documentation clarifications, not a new mapping decision or topology redesign.

Plugboard PCB is GND-only; required passives belong on USM. Patch-jack signals use the direct
spade-terminal wiring loom. MAX 10 discussion is deferred until AFTER PoC/LED decisions AND
the current Cypher discussion is fully merged and resolved.

Squad policy and five-todo reconciliation scopes are complete. Counts: 161 todos, 215
dependencies; 43 pending, 2 in progress, 112 done, 4 blocked. The USM unification todo remains
pending in canonical tracking; no closure or SQL change was made in this latest scope.
No commit is authorised or made. Highest checkpoint is 199; next is 200.

### Prior session update (2026-11-05, checkpoint 198)

**2026-11-05 session update (checkpoint 198): session bootstrap hardened; Squad state loading
added; git rule clarified.**

**Follow `.copilot/SESSION_START.md` in full (including the new Step 2 - Load Squad State), then
read checkpoint 198.**

No design files changed. The Squad coordinator never loads the Squad memory store with the `local`
state backend, so `SESSION_START.md` Step 2 now does it explicitly (`squad_state_health`, then
every active Squad policy in `.squad/memory/index.json`); `.github/copilot-instructions.md` and
`.copilot/directives/repo-state.md` mirror the step.

**Git rule clarified (SECONDARY):** read-only git commands (`status`, `log`, `diff`, `show`,
`blame`) are fine. Destructive or write commands, including `git config` in any form, need the
user's explicit live-session approval; commits still need a trigger phrase. This supersedes the
stricter "including read-only" wording in the checkpoint 196 entry below.

Housekeeping: TERTIARY next DEC is now DEC-110; `deps.sql` gained its closing PRAGMA and the two
missing `post-merge-final-design-bom-sweep` deps; `todos/index.md` gained that todo's row.

**Next:** resume the pin-map discussion for `usm-template2-template1-unification-review`
(renaming done; pin-map unification still open), then start
`cypher-input-led-independent-rgb-pwm-review`.

### Prior session update (2026-10-29, checkpoint 197)

**Read checkpoint 197 in full before doing anything else this next session.**

`merge-update-top-level-docs` (all 14 file-by-file sub-todos: Boards_Overview, System_Architecture,
Consolidated_BOM, Electrical_Design, Power_Budgets, Global_Routing_Spec, Certification_Evidence,
JLCPCB_Manufacturing, PAS_PowerModule_V1, Lab_Tests, User_Manual, Maintenance_Guide,
Classroom_Guide, root README) and `merge-diagrams-review` are both done. `merge-remove-old-boards`
is in progress — file moves are complete (Stator/Reflector/Extension/JTAG_Module to
`.recycle-bin/`, Actuation_Module to `.copilot/discussions/max-10-fpga-details/` for a possible
future MAX 10 FPGA redesign), but the todo isn't marked done yet pending a final
cross-reference sanity check.

**Two new retrospective DEC entries created** (decisions that existed but were never formally
logged): DEC-108 (STA-05/STA-06 shunt resistor and power figure reconciliation) and DEC-109 (ENC
module BtB connector topology + TTD/TTD_RETURN naming convention, previously only recorded in a
now-retired discussion document).

**Discussion folders retired this session**: `cypher-engine-discussion` (user-moved, duplicate of
`cypher-system-discussion`), `usm-redesign` (promoted content now lives in `design/Diagrams/`),
`cypher-system-discussion` (promoted content now lives in board specs + DEC-109).

**No known open inconsistencies remain.** Next: finish `merge-remove-old-boards` sign-off, then
continue down the merge chain (`merge-consistency-review`/`merge-missing-components`, parallel,
both gated on the not-yet-started LED/keyboard PoC — `cypher-input-led-independent-rgb-pwm-review`)
or start the PoC first, per the user's direction next session.

### Prior session update (2026-10-14, checkpoint 196)

**Read checkpoint 196 in full before doing anything else this next session.** It includes an
important incident note: never run *any* git command (including read-only `status`/`fsck`)
without the user's explicit live-session approval — a prior unauthorised `git checkout --` this
session permanently discarded an hour of the user's uncommitted manual diagram edits.

Both follow-on items queued at the end of checkpoint 195 are now done:

1. `mini-stack-connector-flush-protrude-review` — flush/protrude mating descriptions added to
   Stack-Input/Output/Interposer/Blanking; a real male/female MPN bug on Stack-Output's `J6` was
   found and fixed.
2. `usm-extension-discussion-diagrams-integration` — `usm-connector-topology.drawio` and
   `cypher-and-stack-configuration-diagrams.drawio` created in `design/Diagrams/`, rendered to PNG,
   and embedded in the relevant `Design_Spec.md` files.

**No known open inconsistencies remain.** Next: start `cypher-input-led-independent-rgb-pwm-review`
— LED + keyboard component PoC planning for Cypher-Input/Cypher-Output (analog multi-colour-bank
vs. addressable LED decision).

### Prior session update (2026-10-09, checkpoint 195)

**Read checkpoint 195 in full before doing anything else this next session.**

This closes out the multi-session USM redesign effort. Cypher itself (the last remaining board)
was rebuilt this session, plus two full consistency-review passes were run across
Cypher/Cypher-Input/Cypher-Output/Cypher-Plugboard/USM/Controller, finding and fixing: an MPN
mismatch, a stale cross-reference, several historical-wording violations, and a gap where USM's
own `Board_Layout.md` had been missed by the earlier flush/protruding connector-mating fix (now
extended to USM's `J1`-`J4`).

**No known open inconsistencies remain across this board set.** Two live follow-on items are
queued, in no stated order - ask the user which to start with:

1. `mini-stack-connector-flush-protrude-review` - check the mini-stack sub-system's own
   `Board_Layout.md` files for the same male/female mating-convention mismatch.
2. `cypher-input-led-independent-rgb-pwm-review` - planning small test boards for the LED
   implementation PoC (analog multi-colour-bank vs. addressable LED decision).

### Prior session update (2026-10-06, checkpoint 194)

**Read checkpoint 194 in full before doing anything else this next session.**

Cypher-Output and Cypher-Plugboard have both been rebuilt by hand this session (mirroring
Cypher-Input's approach from checkpoint 193) and reviewed/corrected directly by the user.

**What changed and is confirmed good:**

1. `Cypher-Output/{Design_Spec.md,Board_Layout.md}` + all 3 variant files — RefDes renumbered,
   connector tables de-duplicated, USM 4-colour-style signal repointing,
   `ENC_ACTIVE_INPUT_N`/`ENC_ACTIVE_OUTPUT_N` correctly resolved as two distinct signals (not one
   relayed under two names), stale "broadcast from Cypher-Input"/`RV1` references removed from
   all variant files (caught on a second pass after the user asked whether the variant files were
   updated too), SW1 kept (no DEC change needed) with its PCBA-exclusion rationale corrected
   (THT part, not single-sided-SMT).
2. **Connector mating convention fixed repo-wide:** male connectors protrude, female connectors
   sit flush (was backwards) — fixed across `Cypher`, `Cypher-Input`, `Cypher-Output`,
   `Cypher-Plugboard` `Board_Layout.md` files. New todo `mini-stack-connector-flush-protrude-review`
   properly persisted to `.copilot/todos/` (not just the session DB).
3. New placeholder rule `Global_Routing_Spec.md §4.1a` (~0.02mm mating tolerance, unconfirmed),
   cross-referenced from all four Cypher-system `Board_Layout.md` files.
4. `Cypher-Plugboard/{Design_Spec.md,Board_Layout.md}` — `R1`-`R3` JTAG termination removed
   entirely (moved to USM per DEC-103) - this board now has **no active components at all**; `J2`
   retargeted from the old retired HID JTAG template to USM's own bottom Hub connector; BOM qty
   bug fixed; a GND/`3V3_ENIG` NC-vs-continuity contradiction was caught and fixed (GND must stay
   continuous for return-path integrity, `3V3_ENIG` is genuinely NC).

**Not yet done (blocks `usm-redesign-implementation` completion):** **Cypher** itself still has
the stale pre-redesign connector topology (`J5`/`J6` out of sync with the already-rebuilt
Cypher-Input/Cypher-Output). Full scope is in checkpoint 194's "Not Yet Done" section. Do this
next, using the same careful one-file-at-a-time approach.

### Prior session update (2026-09-23, checkpoint 193)

**Read checkpoint 193 in full before doing anything else this next session.**

Following the 2026-09-18 revert (background agent had damaged 8 of 9 files), USM and Cypher-Input
have both been rebuilt by hand this session — no background agents, one file at a time, each
diff-checked before moving on — and reviewed/corrected directly by the user.

**What changed and is confirmed good:**

1. `User_Settings_Module/{Design_Spec.md,Board_Layout.md}` — role as HID colour/audio/JTAG-I2C
   spine; **4** colour styles (corrected mid-session from an initial 3, see DEC-107); two
   connector templates (Hub Connector Template = `J1`/`J2`; HID-Facing Connector Template =
   `J3`/`J4`), both full pin maps moved into `Board_Layout.md` only (not duplicated in
   `Design_Spec.md`, matching existing repo convention).
2. `Cypher-Input/{Design_Spec.md,Board_Layout.md}` + all 3 variant files — RefDes renumbered
   (`J1`/`J2` Cypher pair, `J3` USM connector, `J4`-`J6` ENC mount), connector tables de-duplicated
   to ownership pointers, USM 4-colour-style signal repointing, `ENC_ACTIVE` propagation-delay
   note added, 64-Char variant's Shift behaviour corrected (global state, not per-key).
3. **Naming convention fixed repo-wide:** bare "Template 1/2/3" replaced everywhere with
   functional names ("Cypher Left Pair Template", "Hub Connector Template", "HID-Facing Connector
   Template") — confirmed via repo-wide grep, no bare numeric template names remain anywhere in
   `design/Electronics`.
4. DEC-107 created (4-colour-style signal expansion rationale).
5. Todos updated/created: `encoder-module-pin-agnostic-redesign-review` (recreated on disk, plus a
   new note about Cypher-Input's `J4` table incorrectly showing all 64 `PB[]` positions for every
   variant), `usm-template2-template1-unification-review` (new — captures user's idea to unify
   the Hub Connector Template with the Cypher Left Pair Template for future flexibility, not to be
   actioned yet), `todo-clean-up-requirement-details` (expanded with the `DR-CYPI-09`→`11a`
   numbering-gap example), `cypher-input-led-independent-rgb-pwm-review` (two notes: addressable
   LEDs would move to rear face + join JLCPCB SMT assembly if chosen; Colour4 could be a "shifted +
   pressed" 4th indicator — both open ideas, not decided).

**Recurring review-issue checklist (from checkpoint 193) — check proactively before presenting
Cypher-Output/Cypher-Plugboard/Cypher next session:**

1. Historical/past-tense wording in "current design only" docs.
2. Describing another board's own internal wiring from this board's own spec.
3. Bare numeric template names instead of functional names.
4. Connector pin maps duplicated in `Design_Spec.md` instead of living only in `Board_Layout.md`.
5. FR/DR entries citing prose "Section N" instead of pointing directly to `Board_Layout.md`.
6. Directional/logic errors in passthrough descriptions (which physical position actually relays).
7. Falsely resolved open items (e.g. asserting an ESD/standard requirement doesn't apply when it's
   actually just not covered by the standard at all — say so honestly instead).

**Not yet done (blocks `usm-redesign-implementation` completion):** Cypher-Output,
Cypher-Plugboard, and Cypher still need the same rebuild Cypher-Input just received — full
per-board scope is in checkpoint 193's "Not Yet Done" section. Do this next, in that order, using
the same careful one-file-at-a-time approach.

### Prior session update (2026-09-18, checkpoint 192)

**2026-09-18 session update (checkpoint 192): USM redesign connectors finalised; implementation
partially damaged, paused for weekend handoff.**

**Read checkpoint 192 in full before doing anything else this next session.**

The USM redesign's connector-level decisions are fully settled after a very long interactive
pin-mapping session with the user (three shared templates finalised: HID-to-Cypher left pair,
Cypher↔USM↔Plugboard hub connector, USM-to-HID left connector). `Cypher-Input/Design_Spec.md`,
`Board_Layout.md`, and `Cypher_Input_64_Char_Design.md` are correctly implemented and verified
against git history.

A background-agent implementation pass across the other 4 boards (`Cypher-Output`,
`Cypher-Plugboard`, `Cypher`, `User_Settings_Module`) was destructive despite explicit
"surgical, don't touch unrelated content" instructions — it discarded large amounts of
legitimate pre-existing content on top of the intended edits (net 883 insertions / 2221
deletions across the 8 files it touched, confirmed via `git diff --stat` against pre-agent
`HEAD`). The user is handling the revert/keep decision themselves via their own git workflow
before next session resumes — **do not assume any of those 8 files are correct without checking
`git status` first.**

**What changed and is confirmed good this session:**

1. USM redesign connector pin-maps finalised (Template 1/2/3 — see checkpoint 192 for full
   tables and the exact wiring rules for each).
2. `Cypher-Input/Design_Spec.md`/`Board_Layout.md` — RefDes renumbered (`J1`/`J2` = Cypher left
   pair, `J3` = USM connector, `J4`-`J6` = ENC module mount), connector pin-map ownership moved to
   `Cypher/Board_Layout.md §4` and `User_Settings_Module/Board_Layout.md` respectively (no more
   duplicated full pin tables on the HID board's own docs), `ENC_ACTIVE_INPUT_N`/
   `ENC_ACTIVE_OUTPUT_N` propagation-delay constraint documented explicitly (must only
   originate/terminate at Cypher, never tapped by an intermediate HID board).
3. `Cypher_Input_64_Char_Design.md` — restored from a badly-gutted state (background agent had
   stripped ~75% of the file and changed its title/header format) back to full original detail,
   with only the genuinely-affected LED section (§5) rewritten to remove the obsolete `U9`/`D9`/
   `R9` local Colour-A/B mux (colour is now USM-sourced) and correctly state the real behaviour:
   Shift is a **global** state — holding it switches **all** keys from Colour1 to Colour3
   baseline (since Shift changes `[a-z]`→`[A-Z]`), with the pressed key still showing Colour2 on
   top of whichever baseline is active.
4. New todos: `usm-3-part-hid-module-mechanical-review` (mechanical, deferred),
   `encoder-module-pin-agnostic-redesign-review` (Encoder Module should become CPLD/FPGA +
   passives only, with direct pin→connector mapping owned by the module and per-carrier-board
   usage tables — triggered by the `ENC_ACTIVE_N` single-role-pin gap found this session),
   `usm-redesign-implementation` (master tracking todo, status currently `done` in the DB from
   the background agent's pass but should likely be flipped back to `in_progress` — see
   checkpoint 192).
5. `cypher-input-led-independent-rgb-pwm-review.md` updated with the corrected Shift/colour
   behaviour, an I2C-bus-allocation preference (fold onto `I2C1` unless over-populated; if a
   dedicated bus is still needed, lean towards `I2C6` not `I2C2`, to keep `I2C{1-4}` free for an
   unrelated future discussion), and a note that the `0x39` colour-store address is provisional.
6. `usm-cfg-refmap-removal-review.md` archived to `.recycle-bin/todos/` as superseded.

**What's broken and needs fixing next session (after the user's git decision):**

`Cypher-Output/{Design_Spec.md,Board_Layout.md}`, `Cypher-Plugboard/{Design_Spec.md,
Board_Layout.md}`, `Cypher/{Design_Spec.md,Board_Layout.md}`,
`User_Settings_Module/{Design_Spec.md,Board_Layout.md}` — all need the same careful,
one-section-at-a-time, diff-checked treatment used to fix `Cypher-Input`. **Do not dispatch
another single large background-agent pass for this** — it produced this exact problem once
already. DEC-103 through DEC-106 (created this session, documenting the topology/role decisions)
are believed sound as decision records even if the implementation files need redoing — just
double-check they don't cite pin numbers/specifics that end up not matching after a revert.

### Prior session update (2026-09-11, checkpoint 191)

**2026-09-11 session update (checkpoint 191):** `jdb-ft232h-3v3-vregin` is now **done**.
Investigation found the todo's referenced part number (`FT232HPQ-TRAY`) was actually FTDI's
unrelated "HP" USB Type-C/Power-Delivery chip family, not a Rev C variant of the plain FT232H — no
part substitution was needed. The already-specified `FT232HL-REEL` already supports 3.0–3.6V
`VREGIN` on Rev C silicon (current production stock by default). Implementing this also surfaced
and fixed a genuine pre-existing defect: Cypher's `5V_USB` net was a phantom/stale leftover from
the pre-merge JTAG Daughterboard architecture, never actually present on the current post-DEC-098
dock. DEC-102 created.

**What changed:**

1. `Cypher/Design_Spec.md §5` — `VREGIN` (pin 40) and `VCCD` (pin 39, now an explicit trace, not
   previously wired) both moved to `3V3_ENIG`; the `5V_USB` net and its entry filter (`C27`)
   removed entirely; FR-CYP-01/DR-CYP-08 updated; new DR-CYP-11 added.
2. `Power_Budgets.md` — FT232H's full 100 mA consolidated onto `3V3_ENIG` (was split 10 mA
   `3V3_ENIG` / 100 mA `5V_MAIN` via the retired `5V_USB` net). `3V3_ENIG` typical total
   2,193 mA → 2,283 mA (headroom 27% → 24%); `5V_MAIN` total 10.79 A → 10.69 A (utilisation
   89.9% → 89.1%).
3. New DEC-102 + `Design_Log/index.md` and `directives/tertiary.md` DEC counter updated (now 103).

**Review follow-up (same "current design only" violation class as prior sessions) — the user
caught several more contrastive/historical sentences, all fixed inline:**

- `Cypher/Design_Spec.md §5`: removed "becomes an input... not self-generated as it would be in
  5V mode", "bypass/pass-through mode rather than 5V-to-3.3V regulation", and a trailing
  "unaffected by the VREGIN rail choice... both reference designs require..." comparison.
- `Cypher/Design_Spec.md` DR-CYP-11: removed the same "not self-generated... under 5V VREGIN"
  parenthetical.
- `Power_Budgets.md` 3V3_ENIG table row: removed "no 5V rail required" (redundant inside a table
  already scoped to 3V3_ENIG).
- `Power_Budgets.md` 5V_MAIN scope note: removed the "FT232H draws no 5V_MAIN... fully
  self-powered" sentence (a consumer table doesn't need to justify an absence).
- `Power_Budgets.md` LED margin note: replaced an "Updated 2026-09-11: FT232H's 0.1 A moved off
  5V_MAIN..." narrative with a plain statement of the current 89.1% figure, pointing to
  `Document History` for the change trail instead.

**Next session — start here:** the user has requested a **User Settings Module review** before
continuing to the LED/PWM task — they have changes in mind that may impact Cypher, Cypher-Input,
and Cypher-Output. This has not yet started; scope is not yet defined. Once resolved, resume:

1. `cypher-input-led-independent-rgb-pwm-review` — independent per-channel RGB PWM + LED part
   reconsideration; feeds directly into the planned Mock Keyboard test rig.
2. `cpld-production-replacement` — MAX10 FPGA discussion.
3. `footprint-requests-pending` — alongside the final BOM sweep.
4. `system-assembly-harnesses` / `system-config-variants-diagrams` — after the above.

**Explicitly out of scope (standing rule, unchanged):** `Mechanical/Keyboard_Assembly`,
`Lightboard_Assembly`, `Plugboard_Assembly`, `Boards_Overview.md`, `System_Architecture.md`, and
`Consolidated_BOM.md` all remain deferred until the full electronics design merge is complete and
signed off — do not touch as side effects of other work.

See `plan.md`'s "Current Status" section, and **checkpoint 191**
(`191-ft232h-3v3-vregin-self-powered-5v-usb-retired.md`), for the fully detailed writeup.

---

## Previous session (2026-09-04 through 2026-09-11, checkpoint 190 — Controller/Cypher dock rework reviewed & approved; v2.0 items re-prioritised)

**2026-09-11 session update:** the user completed their review of the 2026-09-04 Controller/
Cypher dock rework (`merge-ctl-dock-usb-allocation` / `merge-update-ctl-board`, DEC-098/099/100)
and it is now **fully done and approved** — no pending review gate remains. Four small follow-up
corrections came out of the review, plus a re-prioritisation of several previously-deferred v2.0
todos.

**Review follow-up fixes (all reviewed inline, no new DEC needed except item 3):**

1. Removed two more leftover historical/contrastive sentences in `Controller/Design_Spec.md` the
   user caught (an "entirely native to the Cypher Board" JTAG-removal explainer on FR-CTL-04, and
   four "Relocated from GPIO X..." notes in the GPIO mapping table) — same "current design only"
   violation class as the original DEC-098/099/100 pass, just missed first time round.
2. Fixed a board-boundary violation the user flagged: `Cypher/Design_Spec.md §7` and
   `Power_Module/Design_Spec.md §3` each named the *other* board's INA219 despite having no direct
   connection to each other — removed both cross-references (system-wide views belong only in
   `Controller/Design_Spec.md` and `Power_Budgets.md`).
3. **DEC-101 created:** Cypher's INA219 (`U2`) I²C address changed `0x45` → `0x40` to match the
   Power Module's `U10` default address — safe since the two devices are on independent I²C buses
   (`I2C0`/`I2C1`); simplifies both hardware (no address-strap components) and future monitoring
   software (identical driver code, only the bus differs). Logged the pre-existing stale `0x45`/
   "Stator" references left in `Boards_Overview.md`, `Electrical_Design.md`,
   `Software/Linux_OS/Power_Management.md`, `Software/GUI_App/Design_Spec.md`, and a dashboard
   `.drawio` wireframe into `merge-update-top-level-docs.md`'s notes for later.
4. Found (while investigating item 3) a genuine pre-existing gap unrelated to this session's dock
   rework: `Power_Budgets.md`'s 3V3_ENIG table never budgeted Stack-Input's native STM32G071K8T3TR
   MCU at all. Added a 30 mA (6× 5 mA) placeholder, sourced from the local `stm32g071.md`
   datasheet's Run-mode `IDD` table, flagged unverified pending firmware/driver-circuit
   finalisation. Confirmed `U1` is already `STM32G071K8T3TR` (64KB flash) in the BOM, not a
   placeholder part — noted `STM32G071KBT3TR` (128KB) only as a fallback if 64KB proves
   insufficient once firmware exists; logged both into `post-merge-final-design-bom-sweep.md`'s
   notes.

**Todo re-prioritisation (user, 2026-09-11) — of five previously-blocked "v2.0" items:**

- `cpld-production-replacement` — **unblocked**; tied to the `max-10-fpga-details` and (partially)
  `rp2040-discussion` discussion threads already present in `.copilot/discussions/`.
- `jdb-ft232h-3v3-vregin` — **unblocked**; the Rev C FT232H part is now available/sourced.
- `display-addon-board`, `display-aperture`, `ctl-t1-coilcraft-v2-review` — confirmed still
  correctly deferred to v2.0, no change.
- `cypher-input-led-independent-rgb-pwm-review` — its `merge-final-review` dependency was
  **removed** from `todo_deps` (was gating it on full design-merge sign-off); user wants to pick
  it up directly after `jdb-ft232h-3v3-vregin` since its outcome will guide a physical Mock
  Keyboard test rig for the Cypher-Input board (component validation + power-draw probing), and
  the user is not confident in the currently-selected RGB LED part (SK6812MINI-E candidate) either.
- `footprint-requests-pending` — rescheduled (note only, no dependency change) to run alongside
  `post-merge-final-design-bom-sweep` rather than as a standalone earlier task.

**Explicitly out of scope (standing rule, unchanged):** `Mechanical/Keyboard_Assembly`,
`Lightboard_Assembly`, `Plugboard_Assembly`, `Boards_Overview.md`, `System_Architecture.md`, and
`Consolidated_BOM.md` all remain deferred until the full electronics design merge is complete and
signed off — do not touch as side effects of other work.

See `plan.md`'s "Current Status" section, and **checkpoint 190**
(`190-controller-cypher-dock-rework-reviewed-ina219-aligned-v2-todos-reprioritised.md`), for the
fully detailed writeup.

---

## Previous session (2026-09-04, Controller/Cypher dock rework implemented, pending review at the time)

**2026-09-04 session update:** `merge-ctl-dock-usb-allocation` and `merge-update-ctl-board` are
now **done** (implemented, **not yet reviewed by the user**). This session split the Controller↔
Cypher dock into a power-only Molex connector (`J4`) and a signal-only Samtec connector (`J5`),
fully reallocating the old Stator dock to the Cypher Board; retired the JM (`J12`) and AM (`J11`)
docks from the Controller entirely; and introduced a 6-bank CM5 I²C architecture plus reserved
PWM/GPCLK test pads on Cypher. DEC-098, DEC-099, DEC-100 created this session.

**⚠️ Do not start the next task until the user has reviewed and approved this change set.** The
user explicitly paused here to review before continuing. If resuming after an interruption with
no recorded approval, ask the user rather than assuming it's been reviewed.

**1. Controller ↔ Cypher dock split by electrical function** (DEC-098) — `J4` becomes power-only
(Molex, unchanged part numbers: 5x `GND` on power-pitch, 8x `5V_MAIN` + 7x `3V3_ENIG` on
signal-pitch, rated 4.5A/contact); `J5` becomes signal-only (new Samtec QSS/QTS-025 family,
reusing existing qualified parts: `USB_D_PLUS`/`MINUS`, `I2C1` active + `I2C2`/`I2C3`/`I2C4`/`I2C6`
reserved, `PWM0[0-3]` + `GPCLK[0]`/`GPCLK[1]` reserved, all remaining pins `GND`). Full pin maps
worked out interactively with the user across many rounds (mating-order safety, ground-wedge
physical layout, column ordering/symmetry, PWM staggering for shielding) — see
`Controller/Board_Layout.md §3.2` and `Cypher/Board_Layout.md §1` for the final agreed maps.

**2. CM5 I²C bank architecture** (DEC-099) — expanded from one shared bus to six: `I2C0`
(PM-dedicated, GPIO8/9, freed by AM retirement, routed via Controller `J3`) plus `I2C1` (existing
active Cypher-peripherals bus, unchanged) + `I2C2`/`I2C3`/`I2C4`/`I2C6` (reserved/NC on Cypher for
a future "Rotor-Cypher-Software-Updates" discussion not yet in the repo) via `J5`. Relocated
`ROTOR_EN_N`/`PM_IO_INT_N`/`USB_FAULT_N`/`PWR_GD` to free GPIO for `I2C2`/`I2C3`. Moved Controller
DSI1 (`J9`) from CM5 MIPI0 to MIPI1 (real pin-level routing change, not just a label change) to
free `I2C6`'s shared GPIO pair. Reserved 4x `PWM0` + 2x `GPCLK` channels routed to bare
copper test-pad loops on Cypher (`TP1`-`TP12`, signal+paired-GND), flagging the DEC-022 buffering
precedent for any future production use.

**3. JM and AM retirement from the Controller** (DEC-100) — removed `J12`/`MH9`-`MH12` (JM dock)
and `J11`/`MH5`-`MH8`/GPIO8 `ACTUATE_REQUEST_N`/`R4` (AM dock) entirely; both functions are already
native elsewhere (JTAG bridge on Cypher; solenoid MCU on Stack-Input, one per mini-stack). This is
a Controller-side dock removal only — the Actuation Module circuitry itself was **not** removed
from the system.

**4. Full FR/DR/BOM renumbering on the Controller** — closed the gaps left by removing JM/AM
content, per the established project convention (DEC-055/DEC-080). New FRs/DRs added for the
dock split, I²C architecture, and PWM/GPCLK reservation land at the end of the renumbered sequence
with no gaps.

**5. Corrected a real mid-session mistake** — an earlier pass deleted the "servo rail" 5V_MAIN
line from `Power_Budgets.md` entirely (wrongly treating dock-removal as power-removal). The user
caught this: the solenoid was never removed from the system, only its host connector moved. Fixed
by relocating (not deleting) the line to "Stack-Input Board solenoid actuation (via Cypher `J4`)";
total restored to 10.79 A / 89.9%. Corrected directly in DEC-100 itself (not a new amending DEC),
since the user confirmed DEC-100 was not yet reviewed/sealed at the time of the fix — this
exchange is also why `.copilot/directives/tertiary.md` now has an explicit rule: ask the user
whether a same-task, not-yet-reviewed DEC is sealed before choosing in-place-edit vs.
new-amending-DEC.

**Known discovered issues, deferred by explicit user direction (not fixed this session):**

- `Boards_Overview.md`/`System_Architecture.md` — broadly stale (pre-merge Stator/Reflector/JM/AM/
  Extension architecture). User confirmed: leave until all discussions are merged and the full
  design has had at least one complete review; full rewrite expected then
  (`merge-update-top-level-docs` todo, already existed).
- `Consolidated_BOM.md` — similarly stale. User confirmed: leave until all components/datasheets/
  KiCAD footprints are located and verified at the end (`post-merge-final-design-bom-sweep` todo,
  already existed).

**Next session:** once the user has reviewed and approved this change set, resume the
previously-confirmed task order from `plan.md`'s "Current Status" section:
`jdb-ft232h-3v3-vregin` → `cpld-production-replacement` → `footprint-requests-pending` →
`cypher-input-led-independent-rgb-pwm-review` → the 2 deferred items
(`system-assembly-harnesses`, `system-config-variants-diagrams`).

**Explicitly out of scope (standing rule):** `Mechanical/Keyboard_Assembly`, `Lightboard_Assembly`,
and `Plugboard_Assembly` design specs still describe the pre-Cypher standalone-board architecture
and are stale relative to the current electronics design. Per explicit user direction, do not
touch mechanical or software sections — those get a dedicated overhaul pass only after the
electronics design is fully merged.

No new checkpoint has been created for this session yet — see `plan.md`'s "Current Status" section
for full detail until one exists.

---

## Previous session (2026-09-03, checkpoint 189)

**2026-09-03 session update (checkpoint 189):** `merge-cypher-board-j3j6-pinouts` and
`merge-actuate-request-routing` are now **done**. This session closed out Cypher's last two
unresolved connectors (`J3`/`J4`), then traced the resulting `ACTUATE_REQUEST_IN_N`/`OUT_N`
signal through every board in the Rotor Mini-Stack chain, fixing real gaps at each stop.
DEC-090 through DEC-097 created this session.

**1. Cypher `J3`/`J4` fully 50-pin allocated** (DEC-090, DEC-092, DEC-093). `J3`: added
`3V3_ENIG` ×4, `5V_MAIN` ×4, `ACTUATE_REQUEST_IN_N`/`OUT_N`; confirmed `ENC_ACTIVE_N` is
HID-local-only and never belongs on this connector (resolved a real contradiction with
Stack-Input's prior assumption). `J4`: mirrors `J3`'s template, `ACTUATE_REQUEST_REF_IN_N`/
`REF_OUT_N` added (renamed from generic names to match the `ENC_IN_REF`/`ENC_OUT_REF` precedent).

**2. `ACTUATE_REQUEST` end-to-end signal path defined** (DEC-093) — a full quad-pass round trip
originating and terminating at Cypher's own CPLD U1, mirroring the existing `ENC_DATA` cipher
signal's own four-pass structure (forward STA chain → reflect at Blanking → back REF chain →
CPLD reflection at Cypher → forward REF chain → reflect at Blanking → back STA chain in reverse
rotor order → terminate at Cypher). Extended into every board: Rotor (`J3`/`J6` ENC connectors,
new ESD ICs U12/U13), Stack-Interposer (SIG-BLOCK-G/H on spare pins, no new component),
Stack-Output (own `J1`/`J2` fully pinned, `J5` gains ESD IC U9, all wiring is passive since this
board has no active ICs), Stack-Input (front-OUT/rear-IN "NC" assumptions corrected to describe
real two-pass traffic, new ESD ICs U11/U12), and Cypher itself (`J3` pin 35 changed from NC to a
real CPLD input + new R51 pull-up — U1 now verifies the round trip completed, per DEC-097).

**3. Stack-Blanking Board corrected** (DEC-096) — was still using the pre-DEC-090 model
(`ACTUATE_REQUEST_N` as a dead-ending signal, R5 terminator) and a stale `ENC_ACTIVE_N`
termination (R1) that was never actually routed there. Both removed; R2-R4 renumbered to R1-R3
(TCK/TMS/CPLD_RESET_N only). Two new passive bridging paths added for the round trip's two
turnarounds.

**4. Connector ownership model corrected** (DEC-094, amends DEC-018) — `J3`/`J4` (and the
equivalent Stack-Input/Stack-Output `J1`/`J2` templates) were owned by the wrong board. Moved
IC-STA-CHAIN to Stack-Input and IC-REF-CHAIN to Stack-Output (was Cypher for both), matching the
same "repeatedly-instantiated board owns the template" reasoning DEC-018 already used for the
Rotor Interface. This surfaced real drift — Stack-Output's docs still referenced a closed todo
and a stale "board not yet created" note for Stack-Interposer, which already exists.

**5. Historical/rationale wording sweep** — per `document-rules.md` ("current design only"),
removed numerous violations across Cypher and all four Stack-* boards in several review rounds
with the user (stale absence-explanations, ownership rationale, "previously spare... no new
component required" narrative, "changed from servo to solenoid", ~13 BOM rows of "(from EXT/AM
...)" provenance notes referencing pre-merge board names). Also caught a genuine **functional**
error this way: Stack-Input's own `J1` still claimed Cypher as connector-definition-owner after
DEC-094 had already reassigned that ownership. Confirmed with the user that "Stator"/"Reflector"
as Cypher Board role names (mapping to the historical Enigma machine's own components, not the
old separate PCB boards) are legitimate and should stay. New todo
**`design-docs-current-only-sweep`** created to extend this review repo-wide later.

**Next session:** user is doing a final manual review of this whole change set. Once approved,
next up is the **Controller board update** (`merge-ctl-dock-usb-allocation` →
`merge-update-ctl-board`) — see `plan.md` for the full confirmed task order after that
(`jdb-ft232h-3v3-vregin` → `cpld-production-replacement` → `footprint-requests-pending` →
`cypher-input-led-independent-rgb-pwm-review` → the 2 deferred items).

**Explicitly out of scope (standing rule):** `Mechanical/Keyboard_Assembly`, `Lightboard_Assembly`,
and `Plugboard_Assembly` design specs still describe the pre-Cypher standalone-board architecture
and are stale relative to the current electronics design. Per explicit user direction, do not
touch mechanical or software sections — those get a dedicated overhaul pass only after the
electronics design is fully merged.

See `.copilot/checkpoints/189-cypher-j3j4-complete-actuate-request-path-defined-connector-ownership-fixed.md`
for full detail.

---

## Previous session (2026-08-19, checkpoint 188)

**2026-08-19 session update (checkpoint 188):** `merge-create-plugboard` is now **done**. This
session created the full Cypher-Plugboard Board design and fixed two rounds of real issues
surfaced during review.

**1. Board created** (`design/Electronics/Cypher-Plugboard/` - 5 files: common `Design_Spec.md`/
`Board_Layout.md` + 3 variant files). **Renamed from the originally-planned "Plugboard Board"** to
"Cypher-Plugboard" per explicit user request, for file-explorer grouping consistency with the
rest of the Cypher family (Cypher, Cypher-Input, Cypher-Output). Electrical scope mirrors
Stack-Blanking: a pure JTAG-spoke terminator (R1-R3, 10 kOhm, on TCK/TMS/`CPLD_RESET_N`), no
plugboard-signal-specific pins per DEC-088. Jack field, by variant:

- **64-Character:** 7 rows, 64 positions / 128 jacks (`J3`-`J130`) - digits row (10) + 3
  uppercase rows + 3 lowercase rows. Made deliberately symmetrical per user direction: `+`
  appended to the short uppercase row and `/` to the short lowercase row, so all 6 letter rows
  are evenly 9 wide (rather than an uneven 9/9/8 split).
- **26-Char Classic:** 3 rows, 26 positions / 52 jacks (`J3`-`J54`) - natural 9/9/8 split,
  uppercase only.
- **10-Numeric:** 2 rows, 10 positions / 20 jacks (`J3`-`J22`) - 5/5 split.

Each "plug" position is **2 jack sockets** (one per plugboard pass, Pass 1 + Pass 2) placed
**side-by-side horizontally** (not stacked vertically) - user-directed, to minimise the overall
enclosure height.

**2. `TTD_HID_IN`/`TTD_HID_PASS`/`TTD_HID_OUT` confirmed as a definite NC** on this board's `J2` -
initially documented as an "open item" pending confirmation of whether a single-HID-board
configuration might need termination here. The user corrected this directly: each HID board
(Cypher-Input, Cypher-Output) already has its own local TDI pull-up close to its own CPLD (via
the generic Encoder Module's R3 - confirmed by checking `Encoder_Module/Design_Spec.md §5` JTAG
Chain Integrity, which every ENC module instance already carries), and the system always requires
both a Cypher-Input and a Cypher-Output board connected - there is no valid single-HID-board
configuration to worry about. Fixed in both `Design_Spec.md` and `Board_Layout.md`, with a
citation to the Encoder Module's R3 for traceability.

**3. Jack socket sourced: Switchcraft 12A.** User provided the part with datasheet in hand
(`design/Datasheets/Switchcraft-12A-datasheet.pdf`, already downloaded) - DigiKey `SC1089-ND`,
Mouser `502-12A`, **no JLCPCB PN** (manually assembled/panel-mounted, not part of the JLCPCB PCBA
order). Datasheet also confirmed useful mechanical detail not previously assumed: 3/8-32 UNEF-2A
threaded bushing, washer+nut hardware shipped unassembled, and exactly 3 terminals (`Tip`,
`Tip-Shunt` - the normally-closed switch contact, and `Sleeve`) - updated the wiring description
to specify `Tip`+`Tip-Shunt` tied to one spade jumper (decode-role terminal) and `Sleeve` to a
second spade jumper (encode-role terminal), both running to the Cypher Board's own `J20+` bank.

**4. Major mechanical correction - the PCB does NOT carry the jack field.** The first draft
incorrectly assumed the jack field and its character silkscreen lived on this board's own PCB
(mirroring how the mechanical section was drafted for Cypher-Input/Cypher-Output). The user
corrected this significantly: **this board's PCB is a thin connector strip along the top edge
only** - just large enough for `J1`/`J2`/R1-R3 - **identical across all three variants**. **The
entire jack field mounts directly to a separate machined metal enclosure**, not the PCB. This
matters electrically as well as mechanically: every jack's threaded metal bushing makes direct
contact with that enclosure, keeping the whole external jack field on a continuous `GND_CHASSIS`
network - consistent with the rest of the system's external connectors, and still dissipating
through the single `GND_CHASSIS`-to-GND bond that remains on the Power Module only (per
`design/Standards/Global_Routing_Spec.md §5`). Character labels are engraved/printed on the metal
enclosure, **not** PCB silkscreen. The enclosure itself is sized per variant, scaling in height
with the row count; the PCB strip is identical regardless of variant. Rewrote §2 Architecture, §4
Plugboard Jack Field (full rewrite), §6 PCB Fabrication, §7 Thermal & ESD, §8 Branding, the
mermaid diagram, and `Board_Layout.md`'s orientation convention to match; added `FR-PLB-06`
(chassis-bonding requirement) and `DR-PLB-09` (chassis bonding mechanism); updated all three
variant files' overview paragraphs to drop the stale "shared board outline sized for 64-Character
with keepout" framing, since each variant's enclosure is now independently sized.

**5. `merge-cypher-board-j3j6-pinouts` status update.** While closing out this todo, confirmed
and recorded in that todo's own file: the **J5/J6 portion is now fully resolved** (both fully
50-pin allocated in `Cypher/Board_Layout.md §4`, including this session's `TTD_HID_*` rename and
the Cypher-Output I2C passthrough fix from the prior session) - **remaining scope is J3/J4 only**
(still only 26/24 of 50 contacts defined on the main rotor-stack-side connectors, `Stack-Input`/
`STA`-side and `Stack-Output`/`REF`-side). Also corrected a stale 2026-08-06 note in that todo
assuming Cypher-Output "will need" its own I2C GPIO expander address - superseded by the
confirmed no-I2C-bus design.

**`merge-create-plugboard` marked done.** Its old planning todo file
(`.copilot/todos/merge-create-plugboard.md`) has been archived to `.recycle-bin/` - checkpoint 188
is the authoritative summary of what was actually built.

**Next session starts with either `merge-cypher-board-j3j6-pinouts` (J3/J4 only) or
`merge-ctl-dock-usb-allocation` → `merge-update-ctl-board`** - both are ready (all dependencies
satisfied); ask the user which they'd like to tackle first.

**Session paused here (2026-08-19) due to the user's Copilot token budget** - their subscription
renews in ~2 weeks, so there may be a gap before the next session picks this up.

**Explicitly out of scope:** `Mechanical/Keyboard_Assembly`, `Lightboard_Assembly`, and
`Plugboard_Assembly` design specs still describe the pre-Cypher standalone-board architecture and
are stale relative to the current electronics design. Per explicit user direction, do not touch
mechanical or software sections — those get a dedicated overhaul pass only after the electronics
design is fully merged.

---

## Previous session (2026-08-17, checkpoint 187)

**2026-08-17 session update (checkpoints 187):** `merge-create-cypher-output` is now **done**.
This session closed out the remaining review of the Cypher-Output draft and fixed several real
issues surfaced during that review:

1. **Fixed a real `5V_MAIN` power bug:** `Cypher-Output/Design_Spec.md §6` incorrectly claimed
   `5V_MAIN` was unconsumed/passthrough-only, but no anode-side LED drive circuit existed anywhere
   in the doc. Designed and added the missing circuit - colour-bank P-MOSFETs (U1-U3, sourced from
   local `5V_MAIN`, gated by received `RED/GREEN/BLUE_DRIVE_N`), a shared brightness termination
   switch (U4, BSS138), and a new `5V_MAIN` entry decoupling bank (C6-C10). Real worst case is only
   **30mA** (not ~1.2A) since only one lens is ever lit at a time on this board (unlike
   Cypher-Input, which lights its whole key bank simultaneously). `Power_Budgets.md` updated:
   5V_MAIN total 10.76A → **10.79A** (89.9% of the LMQ61460-Q1's 12.0A capacity).
2. **Fixed a cross-board documentation bug:** `Cypher-Input/Design_Spec.md §3a`/DR-CYPI-17
   incorrectly asserted that Cypher-Output has its own I2C GPIO expander needing an address from
   the reserved `0x39-0x3E` block - Cypher-Output actually has no I2C bus connection at all.
   Removed the Cypher-Output-internals claim from Cypher-Input's spec (per user direction: a
   board's own spec should not assert design details about a *different* board, only legitimate
   cross-references); cleaned up stale "future Cypher-Output board" wording throughout
   Cypher-Input's `Design_Spec.md` now that it is a real, drafted board.
3. **LED power-reduction options captured in `merge-missing-components.md`:** discussed options
   to reduce the LED bank's power draw - row/column scanning/multiplexing, higher-efficacy LED
   parts, capped max brightness, dedicated regulator, addressable-LED-enables-software-control.
   User's direction: **SK6812MINI-E + row/column scanning**, with capped brightness as a possible
   further step depending on how bright the scanned result looks in practice. Added a **PoC test
   board** step to the todo before committing to this direction: a small board with a handful of
   SK6812MINI-E pixels, current-measurement probe hooks (shunt/Kelvin-sense, mirroring the
   `CSS2H-2512R-R010ELF` precedent), **and Kailh PG151101S11 sockets + real Cherry MX2A-71NB
   switches/keycaps** so the full mechanical + LED stack-up can be validated together (light
   transmission through the light-pipe cutout, clearance, perceived brightness/flicker).
4. **Renamed the ambiguous `TTD` signal group** on the Cypher HID interconnect (`Cypher/
   Board_Layout.md §4` `J6`; Cypher-Input's & Cypher-Output's `J5`/`J7`) to describe the actual
   fixed logical chain, independent of which board physically sits closest to the Cypher Board:
   - Pin 37 (top row) → **`TTD_HID_IN`** - Cypher Board's TDI → Cypher-Input's own real TDI
   - Pin 36 (bottom row) → **`TTD_HID_PASS`** - Cypher-Input's own real TDO → Cypher-Output's own
     real TDI
   - Pin 40 (bottom row) → **`TTD_HID_OUT`** - Cypher-Output's own real TDO → back to the Cypher
     Board

   This also fixed a genuine pre-existing wiring bug: Cypher-Output's original wiring table had
   been copy-pasted identically from Cypher-Input's (both boards wiring pin 37 to their own TDI,
   pin 36 to their own TDO), which would **not** actually form a valid serial JTAG chain - the two
   boards must wire these 3 pins differently from each other, each driving the pin(s) that belong
   to its own role and passing the other board's pin(s) straight through, unconnected to its own
   CPLD. Fixed in `Cypher/Board_Layout.md`, `Cypher-Input/Board_Layout.md` + `Design_Spec.md`,
   `Cypher-Output/Board_Layout.md` + `Design_Spec.md`. The unrelated, system-wide `TTD`/
   `TTD_RETURN` naming used elsewhere (Controller `J1/J2`, Cypher `J3/J4`, Stator/Reflector/
   Extension/Rotor chain, JTAG Module) was left untouched - that is a different physical chain.
5. **Fixed a missing I2C passthrough:** pins 27/28 (`I2C_SDA`/`I2C_SCL` on the shared template)
   had been incorrectly marked `GND` on Cypher-Output instead of a passthrough - restored so
   Cypher-Input's I2C bus can still reach the Cypher Board when Cypher-Output sits directly
   beneath it (not connected to Cypher-Output's own circuitry, since it has no I2C device).

See `.copilot/checkpoints/187-cypher-output-complete-ttd-rename-i2c-passthrough-fixed.md` for the
full write-up.

**`merge-create-cypher-output` marked done.** Its old planning todo file
(`.copilot/todos/merge-create-cypher-output.md`) has been archived to `.recycle-bin/` - it was
stale relative to the final built design (assumed an I2C expander that doesn't exist, a 3-bit
`BOARD_ROLE_ID` scheme superseded by DEC-089's 4-bit widening, etc.). Checkpoints 186-187 are the
authoritative summary of what was actually built.

**Next session starts with `merge-create-plugboard`** - all its dependencies are now satisfied
(`design-discussion-merge`, `merge-grs-6layer-stackup`, `merge-create-cypher-input`,
`merge-create-cypher-output`). Well-scoped by DEC-088: passive HID-chain termination (mirrors
Stack-Blanking) + mechanical-only jack-field mounting, wired via spade harness to the Cypher
Board's own `J20+` spade bank. See `.copilot/todos/merge-create-plugboard.md` for the current
detail/notes before starting.

After `merge-create-plugboard`:

1. `merge-cypher-board-j3j6-pinouts` - verify current status first; DEC-089's J5/J6 pin-map rework
   (and this session's TTD/I2C fixes) may have substantially or fully resolved it already.
2. `merge-ctl-dock-usb-allocation` → `merge-update-ctl-board`.
3. RGB LED part sourcing remains deferred to `merge-missing-components` (SK6812MINI-E candidate
   under evaluation, not yet approved - user is leaning toward this part + row/column scanning; a
   PoC test board step has been added before committing, see point 3 above).

**Explicitly out of scope:** `Mechanical/Keyboard_Assembly`, `Lightboard_Assembly`, and
`Plugboard_Assembly` design specs still describe the pre-Cypher standalone-board architecture and
are stale relative to the current electronics design. Per explicit user direction, do not touch
mechanical or software sections — those get a dedicated overhaul pass only after the electronics
design is fully merged.

---

## Previous session (2026-08-16, checkpoint 186)

**2026-08-16 session update (checkpoint 186):** Two major threads this session.

**1. `BOARD_ROLE_ID` redesign (DEC-089).** Widened from a 3-bit enumerated index to a 4-bit
capability bitmask (bit0=Characters, bit1=Numbers, bit2=Special, bit3=Custom), with an
`AND`-based compatibility rule on the Cypher Board's CPLD comparator producing
`HID_VARIANT_ID[3:0]`. CPLD pin budget was freed by replacing the old `CFG_REFMAP[5:0]` parallel
bus (removed from User Settings Module Bank 2) with a JTAG-based UFM write for reflector-map
selection. The strap migrated from the Cypher Board's `J6` (right, JTAG template - no spare
budget once widened) to `J5` (left, has headroom). Went through several rounds of user-directed
refinement: removed all historical/narrative wording from design docs (state only current facts -
history belongs in the DEC log + git, not prose like "formerly"/"moved here"); removed
"spare"/"reserved" pin labels (every pin needs a specific current allocation - unallocated pins
are just `GND`); rebuilt the `J5` pin map for **180° rotational symmetry** with an **equal 8/8/8
`3V3_ENIG`/`5V_MAIN`/GND split**, RGB/brightness signals split diagonally, and
`BOARD_ROLE_ID_IN[3:0]`/`BOARD_ROLE_ID_OUT[3:0]` each occupying a full row-block, diagonally
opposed and *not* row-adjacent (per explicit user request for visual/electrical independence);
moved `I2C_SDA`/`I2C_SCL` on the Cypher Board's `J6` template to a single adjacent pin pair
(27/28). Applied consistently across `Cypher/`, `Cypher-Input/`, and all 3 Cypher-Input variant
files.

**2. Cypher-Output Board created** (`design/Electronics/Cypher-Output/` - 5 files, mirrors
Cypher-Input's structure: common Design_Spec.md/Board_Layout.md + 3 variant files). Key
architecture, confirmed interactively with the user during drafting:

- ENC module runs in the `LBD_DEC` role: decodes `cypher-bits[5:0]` into a one-hot
  `plain-bits[63:0]` lens-position select output.
- **Per-position discrete N-channel MOSFETs (2N7002K, Q1-Qxx)** gate each lens - **not** a shared
  MOSFET-per-colour-channel topology like Cypher-Input (which lights its whole key bank
  simultaneously with one shared colour; Cypher-Output needs individual one-hot addressing since
  only one lens is ever lit). This was explicitly justified against directly sinking each LED
  through its own CPLD pin: researched the MAX II Device Handbook and confirmed drive-strength
  settings (8mA/16mA at 3.3V LVTTL/LVCMOS) apply symmetrically to both sourcing (IOH) and sinking
  (IOL); a single pin sinking a lit position's full worst-case current (up to 30mA for 3 channels
  through a shared cathode) would exceed that rating even though under the ±25mA absolute max -
  an unreliable VOL/VOH margin, not outright pin damage. Rationale note added to `Design_Spec.md`.
- **No local colour/brightness generation and no I2C GPIO expander at all** -
  `BOARD_ROLE_ID_OUT[3:0]` is a pure hardwired strap; colour/brightness are received entirely as
  broadcast signals from Cypher-Input via `J4`/`J6`.
- **The 64-Character variant carries the custom-support switch (SW1)** - a panel-mount SPDT
  switch toggling `BOARD_ROLE_ID_OUT[3]` between `0b0111` (default) and `0b1111` (custom-support
  enabled), placed in a keyless keepout zone mirroring Cypher-Input's RV1 location (this board
  has no RV1/brightness dial of its own). **Note:** mid-session this was mistakenly removed
  entirely, then correctly restored per explicit user correction - it belongs on Cypher-Output,
  not Cypher-Input.
- Fixed a lens-count slip introduced mid-session: 64-Character variant is **40 lenses**
  (D1-D40/Q1-Q40), not 42 - Shift/Space/Enter have no lens (nothing to display).
- Removed a redundant "Custom-support strap" row from the common `Design_Spec.md`'s Circuit
  Responsibility table per user request (already fully covered in the 64-Character variant file).

**3. Design review findings (surfaced by user during Cypher-Output review, all fixed):**

- **5V_MAIN power budget gap (significant):** Cypher-Input's LED bank (U5-U7, one shared
  P-MOSFET per colour channel, lighting the entire key bank simultaneously) draws from
  `5V_MAIN`, not `3V3_ENIG` - and this **had never been budgeted anywhere in the system**. Added
  a `5V_MAIN` entry decoupling bank to Cypher-Input (`DR-CYPI-14a`, C9-C13); documented the
  combined worst-case current across all 3 channels simultaneously (mixed colour, e.g.
  white/yellow/cyan) = **1.26A** (64-Character variant) - distinct from the existing 420mA
  single-channel MOSFET-rating figure, which stays correct for the per-MOSFET check but was
  insufficient for the shared-rail figure. Added this line item to `Power_Budgets.md`'s 5V_MAIN
  Load Analysis (system total revised 9.50A → 10.76A, 89.7% of the LMQ61460-Q1's 12A capacity).
- **Also fixed a pre-existing stale figure in the same table**, unrelated to the LED work: the
  User Settings Module indicator-rail row still showed the old pre-Bank-2-removal 0.24A figure,
  even though `User_Settings_Module/Design_Spec.md` itself was already correctly updated to
  0.10A earlier this session (Bank 2/`CFG_REFMAP` removal, DEC-089) - this cross-reference just
  hadn't been propagated.
- **LED mounting-face open item now cross-referenced on both boards:** a reverse-mount
  addressable LED candidate (SK6812MINI-E, `merge-missing-components.md`) could allow rear-face
  mounting instead of top-face hand-soldering. Added matching "open item" callouts to both
  `Cypher-Input/Design_Spec.md` and `Cypher-Output/Design_Spec.md`, and updated the todo to
  require both boards be updated together if this is ever decided.
- **Connector "ownership" wording backwards:** both HID boards' `Design_Spec.md` J4-J7
  Interconnects subsections read as if the HID board owned the pin-level connector template (it
  doesn't - the Cypher Board does; the HID board only owns its own physical placement/gender).
  Corrected in both files, and removed misleading `(KBD_ENC role)`/`(LBD_DEC role)` suffixes from
  the J4-J7 heading (those are ENC-module CPLD roles, not properties of the interconnect).

**`merge-create-cypher-output` is NOT yet complete.** The user is continuing a document review of
the Cypher-Output files next session before marking it done. **Do not mark it complete until the
user explicitly says the review is finished.** The old wiring-notes draft in
`.copilot/todos/merge-create-cypher-output.md` is now stale relative to what was actually built -
treat checkpoint 186 as the authoritative summary instead.

**Explicitly out of scope:** `Mechanical/Keyboard_Assembly`, `Lightboard_Assembly`, and
`Plugboard_Assembly` design specs still describe the pre-Cypher standalone-board architecture and
are stale relative to the current electronics design. Per explicit user direction, do not touch
mechanical or software sections — those get a dedicated overhaul pass only after the electronics
design is fully merged.

Likely next steps:

1. Continue/finish the user's Cypher-Output document review (unknown scope - follow their lead).
2. Once confirmed complete, mark `merge-create-cypher-output` done, checkpoint, and move to
   `merge-create-plugboard` (well-scoped by DEC-088).
3. Then `merge-cypher-board-j3j6-pinouts` — verify current status first, since this session's
   DEC-089 pin-map rework may have substantially or fully resolved it already.
4. RGB LED part sourcing remains deferred to `merge-missing-components` (SK6812MINI-E candidate
   under evaluation, not yet approved; VDD-vs-3V3_ENIG concern still unresolved for that
   candidate; affects both Cypher-Input and Cypher-Output together if adopted).

### Process item to review (user-flagged, 2026-08-06 — partially resolved 2026-08-13/14)

Two directive files currently contain mutable "next value" state that gets updated as design
work proceeds:

- `.copilot/directives/tertiary.md` — still reads `**Next entry: DEC-086**` (stale - actual next
  entry is now DEC-088, since DEC-086 and DEC-087 have both been created this and the prior
  session; not correcting the directive file itself without explicit instruction, per the
  flagged concern below)
- `.copilot/directives/repo-state.md` — **the user has explicitly asked for this counter to be
  kept up to date going forward** (2026-08-13); it now correctly reads
  `**Current highest: 183. Next: 184.**`. The `tertiary.md` DEC-number counter has not received
  the same explicit instruction and is left untouched pending user direction.

Directives are meant to be written and updated only by the repository owner (per the standing
convention that directives define non-negotiable rules, not evolving state). Tracking values like
"next DEC number" or "next checkpoint number" is exactly the kind of thing that belongs in
`plan.md`/`handoff.md` instead, since the agent needs to update it every time a new DEC or
checkpoint is created. Flagging for the user to decide how to restructure this - not changing the
directive files themselves without explicit instruction.

### What changed in this session (2026-08-14)

1. **Session re-initialised properly** after an apparent mid-task interruption from the prior
   session - followed `SESSION_START.md` in full, confirmed the `Electronics/Encoder/` →
   `Electronics/Encoder_Module/` change was a legitimate rename/rewrite (not data loss - briefly
   over-archived it to `.recycle-bin/` in error, reverted once the user clarified), and wrote the
   missing checkpoint (182) for that prior work plus synced `plan.md`/`handoff.md`.
2. **Cypher-Input LED colour architecture fully reworked (DEC-087)**, following user review of
   `Board_Layout.md §1`: colour selection moved entirely off the ENC module's `plain-bits` bus
   (all 64 `PB[]` positions now reserved purely for cipher-path keyswitches, on every variant) and
   onto a local, software-configurable RGB circuit. U4 (PCA9534A) GPIO defines colour code(s); the
   64-Char Extended variant (the only one with a Shift key) adds a local hardware mux (`U9`,
   `74HC157PW-Q100,118` - reused from the Cypher Board's own keyboard-source mux) plus a
   diode-OR Shift-sense network (`D9` `BAT54C`, `R9`) to switch between two software-configured
   colours in real time; Classic/10-Numeric drive one fixed-but-configurable colour directly, no
   mux needed.
3. **Brightness control moved to the LED bank's termination.** RV1/555 (U1) no longer feeds the
   ENC module's `GCLK0` pin - its PWM output now gates `U8` (`BSS138`), a shared cathode-return
   switch downstream of all colour selection, broadcast (along with the 3 colour signals) to the
   future Cypher-Output board via the **left** connector pair (`J4`/`J6`) rather than the JTAG
   chain-through pair. `GREEN_PWM_N`/`YELLOW_PWM_N` (previously on the JTAG pair) are retired -
   updated in both `Cypher-Input/Board_Layout.md` and the canonical template owner,
   `Cypher/Board_Layout.md §4`.
4. **LED part is now an explicit placeholder.** The previous Kingbright APFA2507Y2G2C-C2 bicolour
   part is retired; BOM rows across all 3 variant files show `TBD` pending the user's own
   confirmation of a part that fits under the Cherry MX2A-71NB keyswitch cutout - explicitly not
   sourced by the agent, per the established sourcing-responsibility convention and this session's
   direct user instruction ("Don't try to locate the part").
5. **`.copilot/todos/merge-create-cypher-output.md` updated** to describe the simplified LED
   architecture that board will need (broadcast-only, no local colour/brightness generation), and
   the `Encoder_Module/Board_Layout.md §1a` `plain-bits` usage note was corrected to remove the
   now-stale "LED drive outputs on Cypher-Input" example.
6. **Checkpoint 183 + DEC-087 created**; `plan.md`/`handoff.md` synced; `repo-state.md`'s
   checkpoint counter updated to 183/184 per explicit user instruction (2026-08-13) that this
   counter should be kept current going forward - see the process-item note above.

### What changed in this session (2026-08-09)

1. **4-connector HID board architecture** replaces the original single-connector model for
   Cypher-Input/Cypher-Output: 2 male connectors at the top edge (mate upward), 2 female at the
   bottom edge (mate downward), inset from the board sides for mechanical stability. Left pair =
   3V3_ENIG/GND/Plugboard passthrough (signals TBD); right pair = shared JTAG+signal template,
   identical regardless of which board occupies which physical slot ("either order" support).
   Connector Definition Ownership for the shared right-pair template moved to
   `Cypher/Board_Layout.md §4`.

2. **Revised 37-device JTAG chain order**: FT232H → Cypher-Input CPLD (device 1) →
   Cypher-Output CPLD (device 2) → 4x Plugboard Encoder Modules (devices 3-6) → Cypher Board's
   own U1 CPLD (device 7) → 30x Rotor CPLDs (devices 8-37) → `TTD_RETURN` → FT232H. U1 moved
   from chain position 1 to position 7 - all "static" CPLDs now precede the "dynamic" Rotor
   stack. `TTD` naming convention applied consistently at every hop (no `TDI`/`TDO`/`_FWD`/`_RET`
   suffixes), matching the existing Rotor mini-stack convention.

3. **Full 50-pin shared connector map resolved** (was previously only JTAG): `ENC_DATA[5:0]`
   (pins 3-14, row = generating/consuming board, other row = passthrough), `BOARD_ROLE_ID[2:0]`
   (pins 17-22, same row convention; encoding MSB-to-LSB: `000`=64-Char, `001`=26-Char,
   `010`=10-Numeric, rest reserved), `CPLD_RESET_N` (pin 23 only - reduced from 2 pins since it's
   broadcast/unchained), `ENC_ACTIVE_KBD_N` (pin 24, renamed from draft placeholder
   `ENC_ACTIVE_INPUT_N` to match the Cypher Board's existing internal net name), `I2C_SDA`/
   `I2C_SCL` (pins 29/31, single pin each - renamed from `I2C_SCL_PASS`/`I2C_SDA_PASS`),
   `GREEN_PWM_N`/`YELLOW_PWM_N` (pins 30/32), plus the `TTD`x3/`TMS`/`TCK` JTAG block.

4. **Caught and corrected an in-session error**: initially guessed a JLCPCB PN for the new
   right-angle male connector (J4/J5) without checking existing parts; corrected to reuse the
   already-approved `QTS-025-01-L-D-RA-P` part data from Stack-Input's J1 (same MPN, same
   supplier PNs). Also corrected the Cypher Board's own connector MPN/orientation from an
   initially-wrong right-angle female guess to the correct vertical female
   `QSS-025-01-L-D-A-GP-K` (matching the existing Stack-Input/Cypher J3/J4 "hub" pattern).

5. **New todo created**: `merge-create-plugboard` - termination/blanking board for the bottom of
   the Cypher-Input/Cypher-Output local stack, mirroring Stack-Blanking's role for the rotor
   mini-stack chain. Termination resistor values (10 kOhm ERJ-2RKF1002X; TCK pull-down, TMS +
   CPLD_RESET_N pull-up) copied from `Stack-Blanking/Design_Spec.md §3`. Added as a dependency of
   `merge-update-top-level-docs`.

6. **Todo detail files updated**: `merge-create-cypher-input.md` (both blocking items resolved,
   full resolved-items log added), `merge-create-cypher-output.md` (mirrored wiring notes for
   all resolved signal groups), `merge-create-plugboard.md` (new).

### Key facts (Cypher-Input Board, updated 2026-08-09)

- Two variants documented in one Design_Spec: **26-Char Classic** (QWERTZ, 26 letters, mimics
  original Enigma, no Shift/digits/symbols/Space/Enter) and **64-Char Extended** (42 keys: 26
  letters + 10 digits + 2 base64-extra symbols `+`/`/` + 2 Shift + Space + Enter; RFC 4648 base64
  alphabet). Component types identical between variants; only quantities/PB[] allocation/I2C
  address differ.
- ENC module connects via Hirose DF40C BtB connectors (90-pin DP + 24-pin DP + 10-pin DP)
- Mechanical keyboard switches: MX2A-71NB (Cherry) in PG151101S11 (Kailh) hot-swap sockets
- LED circuit: APFA2507Y2G2C-C2 bicolor LEDs; 555 PWM brightness (MIC1555YM5-TR); P-MOSFET
  (SQ2319ADS-T1_BE3) high-side switch; 130Ω (AT0402CRD07130RL) and 120Ω (AT0402CRD07120RL)
  current-limit resistors — all confirmed sourcing per source discussion rows 14/16/17
- Rotary brightness dial: 3310P-001-503L (Bourns 50kΩ)
- Connector to Cypher Board (revised 2026-08-09): 4 connectors J4/J5 (top, male,
  QTS-025-01-L-D-RA-P) + J6/J7 (bottom, female, QSS-025-01-L-D-RA-K) - see `Board_Layout.md §4`
  for the full pin map
- On-board I2C GPIO expander (U4, PCA9534A) provides board-type identification per variant (0x38
  Extended, 0x39 Classic, 0x3A-0x3E reserved for further variants) and, on the Extended variant
  only, reads Space/Enter outside the cipher pipeline. Connects to `I2C_SCL`/`I2C_SDA` (pins
  31/29) — **not** a pure passthrough.
- Source entries: discussion doc Entries 16-20 in `extension-mechanical-usage.md`

### What changed in this session (2026-08-06)

1. **Cypher-Input Board draft created** (`merge-create-cypher-input`, in_progress — not done):
   - `design/Electronics/Cypher-Input/Design_Spec.md`
   - `design/Electronics/Cypher-Input/Board_Layout.md`
   - Two variants documented (26-Char Classic, 64-Char Extended); dual BOM Qty columns mirroring
     Rotor's ROT-26/ROT-64 pattern
   - New I2C GPIO expander (U4, PCA9534A) for board-type identification + non-cipher key I/O

2. **I2C address allocation** (PCA9534A chosen over MCP23017 — MCP23017's fixed address space
   would be entirely consumed by existing devices):
   - 0x38 = Cypher-Input 64-Char Extended
   - 0x39 = Cypher-Input 26-Char Classic
   - 0x3A-0x3E reserved for further keyboard variants (Cypher-Output needs its own address from
     this range when designed)
   - 4 system-wide I2C address tables updated: `Electronics/Electrical_Design.md`,
     `Electronics/System_Architecture.md`, `Electronics/Boards_Overview.md`,
     `Controller/Design_Spec.md §4.1`
   - Fixed a pre-existing `PCA9534A`/`PCA9534APWR` naming inconsistency in `Boards_Overview.md`

3. **Sourcing corrections**: initial draft had incorrect/fabricated supplier PNs for the LED and
   current-limit resistors; corrected to the exact MPNs/PNs already confirmed in the source
   discussion (rows 14/16/17). Established convention going forward: only populate MPN/supplier
   PNs for parts explicitly given in the source discussion or already approved elsewhere in the
   system BOM — sourcing genuinely new components is the user's job, not the agent's.

4. **Todo detail files updated** to target follow-on work:
   - `merge-create-cypher-input.md` (status → in_progress; full context; open items)
   - `merge-create-cypher-output.md` (needs own I2C address from 0x3A-0x3E; shares non-passthrough bus)
   - `merge-cypher-board-j3j6-pinouts.md` (I2C_SCL_PASS/I2C_SDA_PASS no longer NC/passthrough-only)

5. **Fixed a stale reference in `plan.md`**: "Critical Standing Rules" said next Design Log
   entry = DEC-084, but DEC-084 and DEC-085 already exist (per `design/Design_Log/index.md`).
   Corrected to DEC-086, matching the `tertiary.md` directive.

### Files created this session (2026-08-06)

**New:**
`design/Electronics/Cypher-Input/Design_Spec.md` · `design/Electronics/Cypher-Input/Board_Layout.md`
`.copilot/checkpoints/180-cypher-input-draft-two-variants-i2c-board-id.md`

**Modified:**
`design/Electronics/Electrical_Design.md` · `design/Electronics/System_Architecture.md` ·
`design/Electronics/Boards_Overview.md` · `design/Electronics/Controller/Design_Spec.md`
`.copilot/todos/merge-create-cypher-input.md` · `.copilot/todos/merge-create-cypher-output.md` ·
`.copilot/todos/merge-cypher-board-j3j6-pinouts.md` · `.copilot/todos/index.md` ·
`.copilot/todos/todos.sql`
`.copilot/checkpoints/index.md` · `.copilot/plan.md` · `.copilot/handoff.md`

---

## Previous session (2026-07-25)

### What changed in this session (2026-07-25)

1. **Stack-Interposer Board design files created** (`merge-create-stack-interposer` ✅):
   - `design/Electronics/Stack-Interposer/Design_Spec.md`
   - `design/Electronics/Stack-Interposer/Board_Layout.md`
   - Connectors: J1/J2 = TMMH-115-01-L-D-ES (Samtec straight/vertical male)
   - Mating connectors: J6 on both Stack-Output and Stack-Input = SQT-115-01-L-D-RA
   - DR-SINT-04: pin-to-pin mapping; L2/L3 traces laid out as if mirrored due to connector orientation
   - German data plate: STAPELBRUCKE (printed as STAPELBRÜCKE)

2. **Stack-Output J6 connector updated** (2BHR-30-VUA → SQT-115-01-L-D-RA):
   - DR-SOUT-06, J6 section, BOM row all updated
   - Now matches Stack-Input J6

3. **Stack-Input J6 mating connector reference updated** (2BHR-30-VUA → TMMH-115-01-L-D-ES):
   - DR-SIN-02, J6 section updated; pinout reference resolved to Board_Layout.md §3

4. **Front-elevation diagram added**:
   - New page "Mini-Stack Front View" in `design/Diagrams/cypher-system-layout.drawio`
   - Render: `design/Diagrams/renders/03-Mini-Stack-Front-View.png`
   - Shows ROT boards as vertical discs on shaft; all connectors labelled; 4 signal flow lines

5. **Library imports completed** (all now fully in all 4 KiCAD formats):
   - TMMH-115-01-L-D-ES (new part — Stack-Interposer J1/J2)
   - SQT-115-01-L-D-RA (was incomplete — Stack-Input/Stack-Output J6)
   - 3310P-001-503L, APFA2507Y2G2C-C2, DF40C-10/24/90 DP/DS × 6, PG151101S11

6. **`generate_markdown_datasheets.py` fixed**: hardcoded `D:\` path → `Path(__file__).resolve().parent.parent.parent`

### Files created this session

**New:**
`design/Electronics/Stack-Interposer/Design_Spec.md` · `design/Electronics/Stack-Interposer/Board_Layout.md`
`design/Datasheets/Samtec-sqt-tmmh-datasheet.md`
`design/Diagrams/renders/03-Mini-Stack-Front-View.png`
`.copilot/checkpoints/179-stack-interposer-board-design-complete.md`

**Modified:**
`design/Electronics/Stack-Output/Design_Spec.md` · `design/Electronics/Stack-Input/Design_Spec.md`
`design/Diagrams/cypher-system-layout.drawio`
`design/Datasheets/_generated_markdown_inventory.json`
`src/Electronics/Library/SamacSys_Parts.*` (all 4 formats + 3D)
`src/Electronics/Library/LIBRARY_NOTES.md`
`.copilot/agent-scripts/generate_markdown_datasheets.py`
`.copilot/todos/todos.sql` · `.copilot/todos/index.md`
`.copilot/checkpoints/index.md` · `.copilot/plan.md` · `.copilot/handoff.md`
`.copilot/directives/repo-state.md`

---


bottom of each Rotor Mini-Stack, bridging Stack-Input J6 (SQT-115 right-angle female) to
Stack-Output J6 (2BHR-30-VUA THT male header).

Key facts:

- Passive board; carries SIG-BLOCK-A/D/E signals (ENC_DATA forward, ENC_DATA return, TTD)
- Bidirectional: SIG-BLOCK-A + TTD: Stack-Output → Stack-Input; SIG-BLOCK-D: Stack-Input → Stack-Output
- Stack-Input side connector: SQT-115-01-L-D-RA right-angle female (mates with Stack-Input J6)
- Stack-Output side connector: 2BHR-30-VUA 30-pin THT male header (mates with Stack-Output J6)
- Pin map defined in Entry 20 of `.copilot/discussions/cypher-system-discussion/extension-mechanical-usage.md`
- 4-layer stackup; GND outer layers for shielding; signal routing on inner layers

Reference file for cypher-system discussion:
`.copilot/discussions/cypher-system-discussion/extension-mechanical-usage.md` (only this folder is in-scope)

### What changed in this session (2026-07-12)

1. **Stack-Output Board design files created** (`merge-create-stack-output` ✅):
   - `design/Electronics/Stack-Output/Design_Spec.md`
   - `design/Electronics/Stack-Output/Board_Layout.md`
   - FR-EXT-03/05/07 inherited; FR-SOUT-01–08, DR-SOUT-01–07 new
   - J2 rear stacking connector ownership: Cypher Board J4 (not "this board")
   - JTAG spoke termination: R1–R3 (10 kΩ idle-state bias; mirrors Cypher R3/R5/R6)
   - J4 power pins: 0Ω links R4/R5 fitted for prototype (DEC-085)
   - ERJ-2GE0R00X footprint not in KiCAD library — marked ✘

2. **DEC-085 created** (`design/Design_Log/DEC-085_*`):
   - Stack-Output J4 Power-Pin 0Ω Links for Prototype Test Flexibility
   - Accepted — confirm after prototype testing
   - Next DEC: DEC-086; tertiary.md updated

3. **Stack-Blanking Board design files created** (`merge-create-stack-blanking` ✅):
   - `design/Electronics/Stack-Blanking/Design_Spec.md`
   - `design/Electronics/Stack-Blanking/Board_Layout.md`
   - Passive board: 2× QTS-025-01-L-D-A-GP-K-TR vertical male + 5× 10 kΩ resistors
   - Bridges SIG-BLOCK-A→B, C→D, E→F (TTD→TTD_RETURN)
   - Terminates: ENC_ACTIVE_N (R1), TCK (R2), TMS (R3), CPLD_RESET_N (R4), ACTUATE_REQUEST_N (R5)
   - Transport mode: J1/J2 mate directly with Cypher Board J3/J4
   - Stackup: GND pour L1/L4; signal routing L2/L3 only

4. **System-wide BOM consistency sweep:**
   - Replaced all `| Yes |` with `| ✔ |` in Footprint Available columns across 15 files
   - 12 Design_Spec.md files, 2 Rotor variant files, Consolidated_BOM.md
   - JTAG_Integrity.md left unchanged (options analysis table, not a BOM)

### Files created this session

**New:**
`design/Electronics/Stack-Output/Design_Spec.md` · `design/Electronics/Stack-Output/Board_Layout.md`
`design/Electronics/Stack-Blanking/Design_Spec.md` · `design/Electronics/Stack-Blanking/Board_Layout.md`
`design/Design_Log/DEC-085_stack-output-j4-power-pin-zero-ohm-links-prototype-test.md`

**Modified:**
`design/Design_Log/index.md` · `.copilot/directives/tertiary.md` · `.copilot/directives/repo-state.md`
15× board Design_Spec.md files + Consolidated_BOM.md (BOM consistency sweep)
`.copilot/todos/todos.sql` · `.copilot/todos/index.md` · `.copilot/plan.md` · `.copilot/handoff.md`
`.copilot/checkpoints/index.md`

---

1. Created design discussion merge todo hierarchy:
   - `design-discussion-merge` parent + 16 sub-tasks
   - Persisted to `todos/todos.sql`, `todos/deps.sql`, `todos/index.md`, 17 detail files
2. Created `design/Diagrams/` folder:
   - `cypher-system-layout.drawio` (moved from cypher-system-discussion folder)
   - `renders/01-Rotor-Mini-Stack-Architecture.png`
   - `renders/02-Mini-Stack-Vertical-Stack-Portrait.png`
3. GRS §2.3.4 added: PCBWay 6-layer stackup for Cypher Board; CI trace widths TBD with PCBWay
4. Cypher Board design files created:
   - `design/Electronics/Cypher/Design_Spec.md` — STA + REF + JM circuits consolidated
   - `design/Electronics/Cypher/Board_Layout.md` — J1–J6 connector pinouts; J5/J6 Entry 19 table
   - CFG_ROUTE table corrected: 13 valid configs (0–12); 13–15 reserved; rules embedded
5. Stack-Input Board design files created:
   - `design/Electronics/Stack-Input/Design_Spec.md`
   - `design/Electronics/Stack-Input/Board_Layout.md`
   - Solenoid actuation (not servo); dual homing switches; ACTUATE_REQUEST_N ≠ ENC_ACTIVE_N
   - J4 carries power to ROT 1; no ground-loop restriction
   - Service header pinouts (J7-J10) owned by Board_Layout §5-§8
6. Markdownlint cleanup:
   - Removed unnecessary MD013/MD055/MD056 inline disables from Cypher Board spec
   - Fixed pre-existing MD013 violation in GRS §6

### Files created this session

**New:**
`design/Diagrams/cypher-system-layout.drawio` · `design/Diagrams/renders/*.png`
`design/Electronics/Cypher/Design_Spec.md` · `design/Electronics/Cypher/Board_Layout.md`
`design/Electronics/Stack-Input/Design_Spec.md` · `design/Electronics/Stack-Input/Board_Layout.md`
`.copilot/todos/design-discussion-merge.md` + 16 merge todo detail files

**Modified:**
`design/Standards/Global_Routing_Spec.md` · `.copilot/todos/todos.sql` · `.copilot/todos/deps.sql`
`.copilot/todos/index.md` · `.copilot/plan.md` · `.copilot/handoff.md`
`.copilot/checkpoints/index.md` · `.copilot/directives/repo-state.md`

---
   - session DB seeded from SQL (`todos=116`, `todo_deps=141`).
2. State reconciliation completed for merged-thread continuity:
   - fixed unified-discussion path references in session-state docs,
   - restored missing checkpoint index row for checkpoint 156.
3. Working baseline aligned for merged discussions:
   - Cypher/Extension unified spec + RP2040 + SIGABA + extension mechanical discussion are now the active source set for main-design integration.

### Current session state

- No design implementation files modified (session-state reconciliation only).
- Checkpoint/state tracking is now coherent for single-thread execution from this merged context.
- Next phase is translating merged discussion decisions into design-doc updates.

### Immediate next-session actions

1. Read:
   - `.copilot/discussions/cypher-engine-discussion/cypher-extension-unified-discussion.md`
   - all RP2040 and SIGABA discussion files.
2. Build a single implementation map from merged discussion decisions to target design files.
3. Apply design updates in controlled batches with checkpointed progress.

---

## 2026-06-02 session result (ENC topology + datasheet coverage; no new checkpoint)

### What happened

Three parallel workstreams completed:

1. **Datasheet coverage** — `panasonic-ERJ-PC3-datasheet.md` and three ERM8/ERF8 supplementary markdown files generated from PDFs via the local Python script. `_generated_markdown_inventory.json` rebuilt with all mappings correct.

2. **Samsung CL31B106KBK6PJE library** — All four library formats verified complete (`.lib`, `.kicad_sym`, `.pretty/CAPC3216X190N.kicad_mod`, legacy `.mod` block). `src/Electronics/Library/temp/` fully cleaned up.

3. **ENC connector topology (Entry 16)** — Three-connector ENC interface defined and documented in `.copilot/discussions/extension-mechanical-usage.md`. TBD rows Q15, Q17, Q18 updated to ✅ Partial; Q24 text improved. `Last Updated` header updated to `2026-06-02 (entry 16)`.

### Files changed this session

**Created:** `design/Datasheets/panasonic-ERJ-PC3-datasheet.md` · `design/Datasheets/erm8-erf8-product-spec-notes.md` · `design/Datasheets/erm8-erf8-product-spec.md` · `design/Datasheets/erm8-erf8-qualification-test-report.md`  
**Modified:** `design/Datasheets/_generated_markdown_inventory.json` · `src/Electronics/Library/SamacSys_Parts.mod` · `.copilot/discussions/extension-mechanical-usage.md` · `.copilot/plan.md` · `.copilot/handoff.md`  
**Cleaned up:** `src/Electronics/Library/temp/` (empty)

---



### What happened

`copilot-dir-restructure` workstream completed. The monolithic `.copilot/agent-directives.md`
(~38 KB) and `.copilot/todo-list.md` (~37 KB) split into focused per-topic files.

New structure:
- `.copilot/directives/` — 14 files (index.md + one file per directive/rule group)
- `.copilot/todos/index.md` — summary table only (replaces todo-list.md)
- `.copilot/todos/todos.sql` — Agent SQL INSERT block for todos
- `.copilot/todos/deps.sql` — Agent SQL INSERT block for dependencies
- `.copilot/SESSION_START.md` — generic session bootstrap (load directives → seed DB → read plan/handoff)

Old files retired to `.recycle-bin/`: `agent-directives.md`, `todo-list.md`.
`copilot-dir-restructure` detail file also retired.

### Key numbers

- **Next checkpoint = 170**
- **Next DEC = DEC-084**
- **review-pass-11** is now unblocked (`copilot-dir-restructure` done)

### Files changed this session

**New directory:** `.copilot/directives/` — 14 files  
**New files:** `.copilot/todos/index.md` · `.copilot/todos/todos.sql` · `.copilot/todos/deps.sql` · `.copilot/SESSION_START.md`  
**Updated:** `.copilot/plan.md` · `.copilot/handoff.md` · `.github/copilot-instructions.md` · `.copilot/todos/copilot-dir-restructure.md` (status → done)  
**Moved to .recycle-bin/:** `.copilot/agent-directives.md` · `.copilot/todo-list.md` · `.copilot/todos/copilot-dir-restructure.md`

---


### What happened

`design-log-restructure` workstream completed. The monolithic `design/Design_Log.md` (83 DEC entries,
~295 KB) split into `design/Design_Log/` — 83 per-DEC files (`DEC-NNN_{kebab-title}.md`) plus
`index.md` (preamble + full DEC table). Original retired to `.recycle-bin/`. One-time split script
also retired.

Also corrected `todo-list.md` SQL blocks for `data-plate-standardisation` (status → done; dep rows
removed from review-pass-11). Committed as `cad6a88`.

`extension-mechanical-usage` marked as in-progress (ongoing tracked discussion).

### Key numbers

- **Next checkpoint = 169**
- **Next DEC = DEC-084** — create as `design/Design_Log/DEC-084_{kebab-title}.md` + row in `index.md`
- **Pass-10:** 91/91 board findings resolved ✅; all INT MINOR/MEDIUM findings closed ✅
- **review-pass-11** blocked by: `copilot-dir-restructure` only (design-log-restructure ✅ done)

### Files changed this session

**New directory:** `design/Design_Log/` — 83 DEC files + `index.md` (84 files total)

**Moved to .recycle-bin/:** `design/Design_Log.md` · `.copilot/todos/design-log-restructure.md` ·
`.copilot/scripts/split_design_log.py`

**Updated:** `.github/copilot-instructions.md` · `README.md` · `.copilot/agent-directives.md` ·
`.copilot/plan.md` · `.copilot/todo-list.md` · `.copilot/todos/review-pass-11.md` ·
`.copilot/todos/review-pass-12.md` · `design/Electronics/Controller/PoE_Power_Analysis_Coilcraft_v2.md` ·
`design/Electronics/Electrical_Design.md` · `design/Electronics/Extension/Design_Spec.md` ·
`design/Electronics/JTAG_Module/JTAG_Integrity.md` · `design/Electronics/Rotor/Design_Spec.md` ·
`design/Mechanical/Rotor/Design_Spec.md` ·
`design/Mechanical/Rotor_Stack_Assembly/Design_Spec.md` ·
`design/Software/CPLD_Logic/Rotor_Logic.md`

---



### What happened

`data-plate-standardisation` workstream completed. All 10 board Design_Spec.md files now carry a
standard Data Plate bullet. GRS §6 metadata format formalised. USM Board_Layout.md errant blockquote
removed. USM-P10-09 closed RESOLVED.

German board names agreed and applied:

| Board | Revision Block Text | Layer |
|-------|---------------------|-------|
| Rotor | `WALZE-{variant} [Rotor] V1.0` | L4 |
| Reflector | `REFLEKTOR [Reflector] V1.0` | L4 |
| Controller | `LEITWERK [Controller] V1.0` | L6 |
| Extension | `ERWEITERUNG [Extension] V1.0` | L4 |
| Stator | `STATOR [Stator] V1.0` | L4 |
| Power Module | `STROMVERSORGUNG [Power Module] V1.0` | L4 |
| Actuation Module | `STELLWERK [Actuation Module] V1.0` | L4 |
| User Settings Module | `EINSTELLWERK [Settings] V1.0` | L4 |
| JTAG Module | `PROGRAMMIERWERK [JTAG Module] V1.0` | L4 |
| Encoder | `KODIERWERK [Encoder] V1.0` | L4 |

Also fixed CTL §10.2 orphaned continuation line (duplicate GRS §6 reference from old Branding bullet).

### Key numbers

- **Next checkpoint = 168**
- **Next DEC = DEC-084**
- **Pass-10:** 91/91 board findings resolved ✅; all INT MINOR/MEDIUM findings closed ✅
- **review-pass-11** blocked by: `design-log-restructure`, `copilot-dir-restructure` (both pending)

### Files changed this session

**Design files:** `design/Standards/Global_Routing_Spec.md` (§6 metadata format) · all 10 board
`Design_Spec.md` files (Data Plate bullets) · `User_Settings_Module/Board_Layout.md` (blockquote
removed) · All Last Updated → 2026-05-22

**Session tracking:** `.copilot/review-report.md` (USM-P10-09 RESOLVED) · `.copilot/plan.md` ·
`.copilot/handoff.md` (this entry) · `.copilot/todos/data-plate-standardisation.md` (status → done)



### What happened

Closed all 5 remaining tracked INT MINOR and INT MEDIUM findings:

- **INT-P10-040** ✅ RESOLVED — T1 confirmed TDK B82806D0060A120 in both `Controller/Design_Spec.md`
  and `Consolidated_BOM.md`; Bourns reference is gone post-DEC-062. No file change needed.
- **INT-P10-006** ✅ RESOLVED — `CTL Design_Spec.md §4.1` already contains the current-generation
  I²C bus map (all boards, single I²C-1 bus, GPIO 2/3). TPS25751 correctly absent — it is on a
  dedicated manufacturing programming path via J4 (battery connector) `PROG_EN_N` + U19 MUX
  (DR-PM-21). No new DEC entry needed.
- **INT-P10-010** ❌ INVALID — Design_Log.md is append-only; Board Connector Inventory cannot
  and should not be updated in-place. Board Design_Specs are the authoritative connector reference.
- **INT-P10-041** ❌ INVALID — PRIMARY DIRECTIVE: Mouser `595-PD4E05U06QDQARQ1` is the correct
  abbreviated PN (Mouser drops leading letters from TI MPNs). Should never have been raised.
- **INT-P10-043** ❌ INVALID — "Superseded by" banners in living docs violate both the append-only
  Design_Log policy and the no-history-in-design-files policy.

Also confirmed full parallel audit of all 91 Phase A board findings (7 agents) — all cleanly applied
in design files.

### Key numbers

- **Next checkpoint = 167**
- **Next DEC = DEC-084**
- **Pass-10:** 91/91 board findings resolved ✅; all INT MINOR/MEDIUM findings closed ✅
- **review-pass-11** blocked by: `data-plate-standardisation`, `design-log-restructure`, `copilot-dir-restructure`

### Files changed this session

`.copilot/review-report.md` (INT-P10-040/006 RESOLVED; INT-P10-010/041/043 INVALID; Remaining Open Items INT line cleared) ·
`.copilot/plan.md` (Current Status updated; Next Session Start Point item 5 updated) ·
`.copilot/handoff.md` (this entry)

---



### What happened

Verified JM-P10-04 and JM-P10-05 were already applied in a prior session:

- **JM-P10-04** — `Design_Spec.md` §6 lines 207–212 contain the "UART/MPSSE Mode-Switch Contention
  (Informational)" bullet. No file change required.
- **JM-P10-05** — `Board_Layout.md` §6.1 5V_USB row already corrected to ≤ 120 mA peak with full
  derivation footnote (Table 5.2: Ireg ≈ 54 mA + Iccphy ≈ 60 mA = 114 mA). No file change required.

Closed **REF-P10-05** (previously the sole remaining partial):
- `SamacSys_Parts.kicad_sym` already has `Connector_IDC:IDC-Header_2x15_P2.54mm_Vertical` assigned
  to the 2BHR-30-VUA symbol — standard KiCAD built-in generic IDC header; no supplier library required.
- Both `Reflector/Design_Spec.md` and `Consolidated_BOM.md` already show Footprint Downloaded ✔.
- Supplier request is now moot; tracking updated to RESOLVED.

Tracking updated: review-report.md Phase A Summary now reads **91 resolved, 0 partial, 0 open** (91 total).
`plan.md` updated. Pass-10 is 100% clean.

### Key numbers

- **Next checkpoint = 167**
- **Next DEC = DEC-084**
- **Pass-10:** 91/91 resolved ✅ — zero partials, zero open
- **review-pass-11** blocked by: `data-plate-standardisation`, `design-log-restructure`, `copilot-dir-restructure`

### Files changed this session

`.copilot/review-report.md` (JM-P10-04/05 closed; REF-P10-05 closed; Phase A TOTAL updated to 91/0/0) ·
`.copilot/plan.md` (Pass-10 status updated; all partials cleared) ·
`.copilot/handoff.md` (this entry)

---



### What happened

Session added two new structural todos (`design-log-restructure`, `copilot-dir-restructure`) as
blockers for `review-pass-11`, then resolved the four remaining AM and USM Pass-10 findings — all
of which were stale or had already been applied manually:

- **AM-P10-03** — callouts already present in `Board_Layout.md` lines 56/61; not checked off
- **USM-P10-06** — "DPDT" absent from entire `Design_Log.md`; user confirmed already fixed manually; no DEC entry required or created
- **USM-P10-08** — J1 pin-1 callout already present at `Board_Layout.md` line 69; not checked off
- **USM-P10-09** — deferred to `data-plate-standardisation`; full corrective actions documented in that todo's detail file

Full audit of the Phase A Summary table in `review-report.md` found 5 stale rows (STA, EXT, ENC
were significantly out of sync; REF summary line also wrong). All corrected. Phase A total now
correctly reads: **88 resolved, 1 partial, 2 open** out of 91 total findings.

`plan.md` DEC-080/081 descriptions corrected (agent error in prior session — descriptions did not
match actual Design_Log entries).

### Key numbers

- **Next checkpoint = 167**
- **Next DEC = DEC-084**
- **Pass-10 open findings: 2** (JM-P10-04, JM-P10-05 only)
- **review-pass-11** blocked by: `data-plate-standardisation`, `design-log-restructure`, `copilot-dir-restructure`

### Pass-10 open findings (2 remaining)

| Finding | Sev | Board | Summary |
|---------|-----|-------|---------|
| JM-P10-04 | LOW | JM | `Design_Spec.md` §6: UART power-on contention window undocumented — **next up** |
| JM-P10-05 | LOW | JM | `Board_Layout.md` §5: "400mA peak" 5V_USB ≈4× actual; no derivation footnote |

### Files changed this session

`.copilot/plan.md` · `.copilot/todo-list.md` · `.copilot/review-report.md` ·
`.copilot/todos/design-log-restructure.md` (created) · `.copilot/todos/copilot-dir-restructure.md` (created) ·
`.copilot/todos/data-plate-standardisation.md` (§4 expanded) ·
`.copilot/checkpoints/167-am-usm-p10-closed-report-audit-corrected.md` (created) ·
`.copilot/checkpoints/index.md`

---



### What happened

This session continued Pass-10 findings resolution (EXT fully closed 9/9; STA closed 3/3; AM
partially closed 2/3) then branched into two significant side-tasks:

1. **Samsung CL31B106KBK6PJE standardisation (DEC-082)** — 87 bulk reservoir cap placements across
   11 boards upgraded from 25V 0805 to 50V 1206 AEC-Q200. Full KiCAD library import in all 4
   formats + 3D models completed. Supplier PNs (`DigiKey: 1276-CL31B106KBK6PJECT-ND`,
   `Mouser: 187-CL31B106KBK6PJE`, `JLCPCB: C43935922`) propagated to all 13 BOM rows,
   `Consolidated_BOM.md`, and `Global_Routing_Spec.md` §3.2. `DR-PM-17/18` updated with new
   derating figures.

2. **`all_boards_bom.json` retired (DEC-083)** — full audit revealed 43 missing entries, ~60
   RefDes mismatches, 11 wrong MPNs. File moved to `.recycle-bin/`; `agent-directives.md` BOM
   Authority Rules updated. `bom_audit_report.md` also retired.

Checkpoint 165 written. `todo-list.md` synced (INSERTs corrected for `download-missing-3d-models`
→ `done` and `tps25751-i2c-review` → `done`).

### Key numbers

- **Next checkpoint = 166**
- **Next DEC = DEC-084**
- **Review pass 10 fully closed.** Review pass 11 blocked by `data-plate-standardisation` (pending).

### Pass-10 open findings (6 remaining)

| Finding | Sev | Board | Summary |
|---------|-----|-------|---------|
| AM-P10-03 | LOW | AM | Board_Layout §2: J2–J5 missing GRS §7.1 pin-1 marker callout — **next up** |
| USM-P10-06 | LOW | USM | DEC-072 says "DPDT" — correct = SPDT; append DEC-084 (amends DEC-080) |
| USM-P10-08 | LOW | USM | Board_Layout: GRS §7.1 pin-1 marker compliance not confirmed |
| USM-P10-09 | LOW | USM | Board_Layout: GRS §6 data plate not mentioned |
| JM-P10-04 | LOW | JM | Design_Spec §6: UART power-on contention window undocumented |
| JM-P10-05 | LOW | JM | Board_Layout §5: "400mA peak" 5V_USB ≈4× actual; no derivation footnote |

### Files changed this session

`design/Design_Log.md` (DEC-082, DEC-083 appended) ·
`design/Datasheets/Samsung-CL31B106KBK6PJ-datasheet.md` (created) ·
`design/Electronics/Consolidated_BOM.md` · `design/Standards/Global_Routing_Spec.md` §3.2 ·
All 11 board `Design_Spec.md` BOM tables · `src/Electronics/Library/` (all 4 KiCAD formats + 3D) ·
`.copilot/agent-directives.md` · `.copilot/todo-list.md` ·
`.copilot/checkpoints/166-samsung-50v-cap-complete-bom-json-retired.md` ·
`.copilot/checkpoints/index.md`

Retired: `design/Electronics/all_boards_bom.json` · `.copilot/bom_audit_report.md`

---

## 2026-05-18 session result (P10 Recovery: all findings applied — checkpoint 163)

### All 54 remaining P10 findings applied across 11 boards + BOM

Phase A verification (prior session) found 37/91 Pass 10 findings resolved after commit `75b3707`,
8 partial, 46 open. This session resolved all remaining 54 findings.

**Boards updated:** CTL, ROT, STA, ENC, REF, EXT, JM, PM, AM, USM, Consolidated BOM.  
**DEC-080 appended** — SPDT/DPDT terminology correction for USM SW1–SW10 (amends DEC-072).  
**ERM8-010** in BOM corrected from `Yes|✔` → `No|Pending` (library gap: footprint absent).

Key technical facts:
- AM path: `design/Electronics/Actuation_Module/`; USM path: `design/Electronics/User_Settings_Module/`
- JLC041621-3313 = correct 4-layer stackup for ROT and ENC
- ERA-2AEB1333X (0402 133kΩ) was the **wrong** MPN in DEC-073 — corrected in-place to ERJ-PC3B1333V (0603 133kΩ thick-film) this session
- Permanent library gaps carried to Pass 11: `1.5SMBJ36CA` (CTL D2), `2BHR-30-VUA` (REF J4/EXT J7-J8), `ERM8-010` footprint (REF/EXT/ROT J3)
- JM §6 connector correction: "Controller J12 ↔ Stator J10" (was J5/J12 error)

**Key numbers: Next checkpoint = 165. Next DEC = DEC-082.**

---

## 2026-05-17 session result (Todo restructuring and review-pass gate — checkpoint 162)

### Pass 10 closed; C20 upgraded; library import complete (committed 75b3707)

All 38 Pass 10 findings resolved and committed in the previous part of this session.
C20 upgraded to TDK CGA9N1X7R1V476M230KC (47µF 35V X7R 2220 AEC-Q200); library imported to all 4 formats.
Temp library directory cleaned to `.recycle-bin/library-temp-20260517/`.

### Todo dependency restructuring

Six todo dependency changes applied this session (DB + todo-list.md kept in sync):

| Todo | Change |
|---|---|
| `bom-pre-prototype-check` | Added dep on `consolidate-design-spec-content` |
| `bom-pre-production-check` | Added deps on `compliance-testing`, `emc-testing`, `environmental-testing`, `security-testing` |
| `consolidate-design-spec-content` | Replaced dep on `interim-electronics-review-3` with dep on new `review-clean-passes-gate` |
| `system-config-variants-diagrams` | Added dep on `prototype-pcb-manufacturing` |
| `interim-electronics-review-1` | Restored dep on `consolidate-design-spec-content` (re-added after circular dep was resolved) |

Circular dependency resolved: the old `interim-electronics-review-1 → consolidate-design-spec-content` dep caused a loop via `interim-electronics-review-3`. Now that consolidation deps on the gate (not on gate 3), the cycle is broken and the dep is safe to restore.

### New todos added

| ID | Title | Blocked by |
|---|---|---|
| `review-clean-passes-gate` | Gate: two consecutive clean review passes achieved | all `review-pass-x` todos (7–12) |
| `review-pass-12` | Design review pass 12 | `review-pass-11` |

`review-clean-passes-gate` is the canonical aggregator for all review passes. It must be **manually** closed when 2 consecutive clean passes are confirmed. Any new `review-pass-x` must be added as a dep here. `consolidate-design-spec-content` gates on this instead of individual passes.

### 3-way sync state

- Session SQL DB: fully seeded from updated `todo-list.md` Agent SQL block — 113 todos total (34 pending, 72 done, 7 blocked)
- `todo-list.md` summary table and SQL block: in sync with session DB
- Detail files: `todos/review-clean-passes-gate.md` and `todos/review-pass-12.md` created

### Open items entering next session

- `download-missing-3d-models` — READY (0 unmet deps); 33 parts still need STP; drop zips into `src\Electronics\Library\temp\` and import
- `extension-mechanical-usage` — READY (0 unmet deps)
- `review-pass-11` — blocked by `download-missing-3d-models`
- Uncommitted disk changes: `.copilot/todo-list.md`, `.copilot/todos/review-clean-passes-gate.md`, `.copilot/todos/review-pass-12.md` (staged but not committed — await "Let's lock this in")

**Key numbers:** Next checkpoint = 163. Next DEC = DEC-077. Session DB: 34 pending, 72 done, 7 blocked.

---



### tps25751-i2c-review resolved (DEC-075)

Option C selected and fully implemented:
- **ADCIN config:** ADCIN1=LDO_3V3 (decoded 7), ADCIN2=GND (decoded 0) → SafeMode + I2Ct address 0x20 (no resistors needed; direct ties only)
- **U18 M24512-RDW6TP** (64KB SO8N EEPROM) added to PM BOM at I2C address 0x50 on isolated I2Cc bus; E2=E1=E0=GND per DS6520 §2.3/Table 3
- **J6** 5-pin 2.54mm THT header (61300511121) added to PM BOM for I2Ct field programming; isolated from system I2C-1
- **R47/R48** (I2Cc pull-ups), **R49/R50** (I2Ct pull-ups) — all 4.7kΩ ERJ-3EKF4701V; extend existing R5/R6 row (qty 2→6)
- **C78** 100nF CL05B104KB5NNNC decoupling for U18 VCC; extends existing 100nF group (qty 24→25)
- **DR-PM-20/21/22** added to PM requirements table
- **DEC-075** appended to Design_Log.md
- **Maintenance_Guide §5** added as placeholder (programming procedure + required tools TBD)
- STM-M24512-RDW6TP-datasheet.md generated (DS6520 Rev 31, 47 pages)
- M24512-RDW6TP and 61300511121 added to footprint-requests-pending.md

### Open items from this session
- `INT-P10-001` in `.copilot/review-report.md` still marked "false positive" — update to "resolved: DEC-075" (still outstanding)
- Maintenance_Guide.md §5 programming procedure is placeholder — tool and cable spec TBD
- U18/J6 footprints + 3D models pending download (user rate-limited)
- DigiKey PN `497-2700-1-ND` for M24512 should be verified before ordering

**Key numbers:** Next checkpoint = 162. Next DEC = DEC-076.

---

## 2026-05-16 session result (Library import, todo sync, directives hardened — checkpoint 160)

### Library: 5 official parts imported and fully synchronised

Official Hirose DF40 and TPS component files imported from Mouser/SamacSys zips and fully
synchronised across STP, `.kicad_mod`, symbol, and legacy `.mod` SHAPE3D.

| MPN | STP | kicad_mod | kicad_sym | legacy SHAPE3D |
|-----|-----|-----------|-----------|----------------|
| DF40C20DP04V51 | ✔ replaced | ✔ replaced | ✔ replaced | ✔ added |
| DF40HC3520DS04V51 | ✔ new | ✔ new | ✔ replaced | ✔ added |
| TPS23730RMTR | ✔ new | ✔ replaced | ✔ replaced | ✔ added |
| TPS25751DREFR | ✔ new | ✔ replaced | ✔ replaced | ✔ added |
| TPS259804ONRGER | ✔ new | ✔ replaced | ✔ replaced | ✔ added |

DF40C procurement note (Mouser MPN quirk: `DF40C-20DP-0.4V(51)` vs `DF40C20DP04V51`) added to
`Consolidated_BOM.md`, `Actuation_Module/Design_Spec.md`, `JTAG_Module/Design_Spec.md`.

### Todo system updates

- `download-missing-3d-models` — 33 parts still needing STP; user hit daily download limit;
  resume next session by dropping zips into `src\Electronics\Library\temp\`
- `review-pass-11` — added; blocked by `download-missing-3d-models` AND `review-pass-10`
- `review-pass-9` — marked done (all three layers)
- `board-interconnect-diagram` — status corrected `pending` → `done` in SQL block + session DB
- Session DB seeded from full `todo-list.md` Agent SQL block: 109 todos, 95 deps

### OCTONARY directive hardened

- **SESSION START — MANDATORY FIRST ACTION**: seed session DB before any other work
- **3-way sync rule**: all status/new-todo/dep changes must update summary table + Agent SQL INSERT + session DB together
- "Delete detail file on close" corrected → "archive to `.recycle-bin/`"

**Next:** drop remaining 3D model zips into `temp\`, import, mark `download-missing-3d-models`
done, then run `review-pass-10`.

**Key numbers:** Next checkpoint = 161. Next DEC = DEC-073. Session DB: 33 pending, 70 done, 6 blocked.

---

## 2026-05-15 session result (DIRECTIVE_VIOLATION_FIX commit — checkpoint 159 merged)

### Post-Pass-9 housekeeping and DIRECTIVE_VIOLATION_FIX commit

A prior agent had made an unauthorized git commit (SECONDARY directive violation). This session completed all outstanding working-copy fixes and then committed them as `DIRECTIVE_VIOLATION_FIX: Pass 9 review fixes; library imports; all-board BOM ticks` (commit `5cd847a`).

**Changes included in this session's commit:**
- `JTAG_Module/Design_Spec.md` — code block column alignment + table Signal column widened for `TDD_RETURN`; Last Updated → 2026-05-15
- `Controller/Design_Spec.md` — D2 (1.5SMBJ36CA) footprint Pending → ✔; +28 further BOM ticks; Last Updated → 2026-05-15
- `USM/Design_Spec.md` — 16 BOM ticks; Last Updated corrected 2026-05-27 → 2026-05-15
- All 10 board Design_Spec files — ~179 total footprint-status ticks (Pending → ✔)
- `SamacSys_Parts.lib` / `.dcm` / `.kicad_sym` — 21 new parts added
- `SamacSys_Parts.pretty/` — 12 new `.kicad_mod` footprints
- `SamacSys_Parts.3dshapes/` — 19 new `.stp` 3D models
- `.copilot/checkpoints/` — 159 + 160 merged into single checkpoint 159; old files recycled
- `.copilot/todos/review-pass-9.md` — removed (todo already marked done)

**New parts imported:** ERJ-2RKF3300X, ERJ-2RKF1003X, WP154A4SEJ3VBDZGW/CA, BSS138LT1G, SQ2319ADS-T1_BE3, ERF8-010-05.0-S-DV-K-TR, BHR-20-VUA, 0436500519 (=43650-0519), CWF1610A-180K, 219-6LPSTR, PH1-07-UA, ERM8-005-05.0-S-DV-K-TR, + 9 ERJ supporting variants.

**Remaining Pending BOM rows (no downloads yet available):**
| Board | RefDes | MPN | Reason |
|-------|--------|-----|--------|
| Extension | J3 | ERM8-010-05.0-S-DV-K-TR | 10-pin variant — not downloaded |
| Extension | J7, J8 | 2BHR-30-VUA | Not downloaded |
| Reflector | J3 | ERM8-010-05.0-S-DV-K-TR | Not downloaded |
| Reflector | J4 | 2BHR-30-VUA | Not downloaded |
| Rotor | C16–C19 | AC0402FRNPO9BN330 | No download available |
| Rotor | J3 | ERM8-010-05.0-S-DV-K-TR | Not downloaded |
| Rotor | J10 | RS1-07-G | Not downloaded |
| Rotor | R5–R6 | SG73S1ERTTP4701F | No download available |
| Stator | J10 | 2BHR-30-VUA | Not downloaded |
| Stator | J11, J12 | 2195620015 | Not downloaded |

**Next:** `review-pass-10` is unblocked (54 deferred Pass 9 findings). Other unblocked: `extension-mechanical-usage`, `system-config-variants-diagrams`, `consolidate-design-spec-content`, `footprint-requests-pending` (remaining rows above).

**Key numbers:** Next checkpoint = 160 (when user approves). Next DEC = DEC-073. `review-report.md` ≈ 1487 lines, complete through Pass 9.

---

## 2026-05-14 session result (Review Pass 9 complete — checkpoint 159)

### Review Pass 9: all fixes applied

75 findings reviewed; 16 fixed, 5 closed, 54 deferred to Pass 10.

**Design file changes:**
- `Power_Module/Design_Spec.md` — R8/R22 net 3V3_ENIG → 5V_MAIN (MIC1555 must be active at power-on)
- `Controller/Design_Spec.md` — Phantom PRTR5V0U2X removed; D2 1.5SMBJ36CA ESD section added; VREF phantom removed; CM5 socket wording generalised
- `Controller/Board_Layout.md` — J14→J13, J15→J14 throughout §7
- `JTAG_Module/Design_Spec.md` — TTD_RETURN propagated; USB trace width → GRS §2.3 cross-ref
- `JTAG_Module/Board_Layout.md` — USB trace width → GRS §2.3 cross-ref
- `USM/Design_Spec.md` — R2–R11 330Ω series resistors added; R11→R1 CFG_APPLY_N pull-up renumber
- `Consolidated_BOM.md` — 9 BOM corrections; ERJ-2RKF3300X and 1.5SMBJ36CA rows added
- `Global_Routing_Spec.md` — §3.2 bypass cap proximity wording
- `Datasheets/Bourns-1-5smbj-datasheet.md` — H1 title fix
- `Design_Log.md` — DEC-072 appended; next = DEC-073
- `SamacSys_Parts.kicad_sym` — 1.5SMBJ36CA symbol inserted (30532 lines)
- `SamacSys_Parts.pretty/DIONM5436X244N.kicad_mod` — DO-214AA footprint created

**Housekeeping:** `review-report.md` now complete through Pass 9 (Pass 6 Fix Status + full Pass 7/8/9 sections); `review-pass-9` todo closed.

**New parts:** ERJ-2RKF3300X (330Ω 0402), 1.5SMBJ36CA (36V TVS DO-214AA/SMB).

**Next:** `review-pass-10` is now unblocked (54 deferred Pass 9 findings). Other unblocked: `extension-mechanical-usage`, `system-config-variants-diagrams`, `consolidate-design-spec-content`.

---

## 2026-05-14 session result (ENC connector review complete — checkpoint 158)

### enc-connector-review-pre-pcb closed

- **J2 → J1 typo** fixed in `Encoder/Design_Spec.md` §9: placement note for the 20-pin IDC header incorrectly referenced J2 (a spade terminal); corrected to J1.
- **Bypass cap placement**: GRS §3 (CPLD: within 2mm) and §3.2 (per-IC: within 1mm) confirmed adequate — no additional DR needed.
- `review-pass-8` tracking error corrected (checkpoint 152 had incorrectly reset it to pending; checkpoint 136 confirms it was done).

**Files updated:** `Encoder/Design_Spec.md`, `.copilot/todo-list.md`.

Next unblocked todos: `review-pass-9`, `extension-mechanical-usage`, `system-config-variants-diagrams`.

---



### USM SPDT switch topology resolved — R1-R10 removed, R11 → R1, DEC-071 appended

Switch wiring changed from pull-down resistor topology to dual-terminated scheme:
NC → GND, NO → 3V3_ENIG, COM → CFG_* GPIO (U1). Both throws hard-terminated; no pull resistors needed.
R1–R10 (switch pull-downs) removed. R11 (CFG_APPLY_N pull-up) renumbered R1.
LED architecture confirmed independent (U2/U3 under software control only).

**Files updated:** `USM/Design_Spec.md`, `USM/Board_Layout.md`, `Consolidated_BOM.md`, `Design_Log.md` (DEC-071).

Next unblocked todos: `enc-connector-review-pre-pcb`.

---


### README.md system architecture diagram finalised

A `flowchart BT` Mermaid diagram was added to `README.md` under
`## 🗺️ System Architecture`. The diagram represents all boards, their subgraph
groupings, and directional signal connections at a high level.

**Subgraphs:** PWR · CTRL · ENCS · STATOR · RSTACK (Group 1 only) · EXTRSTACK ·
REF standalone

**Key edges:**
- `PWR --> CTRL` Link-Alpha (5V_MAIN · 3V3_ENIG)
- `CTRL --> STATOR` Link-Beta (ENC_DATA · JTAG · I²C)
- `KBD --> STA` ENC_IN[5:0]; `STA --> LBD` ENC_OUT[5:0]; `PLG <--> STA` bidirectional
- `STA --> ROT` Tri-connector Bus (Power · JTAG · ENC_DATA)
- `ROT --> REF` ENC_DATA; `ROT <---> EXT` bidirectional
- `REF --> STA` TTD_RETURN; `STA --> REF` ENC_IN + 5V_MAIN · 3V3_ENIG via ribbon
- Invisible rank hints: `REF ~~~ RSTACK ~~~ STATOR ~~~ PWR`; `ENCS ~~~ CTRL`; `EXTRSTACK ~~~ RSTACK`

**Confirmed:** Power to Reflector and Extension is delivered directly from the
Stator via ribbon cable — NOT via the rotor chain. `STA --> REF` edge is
intentional.

**Groups 2–6 omitted** pending `extension-mechanical-usage` architecture review.
Note added to that todo to reinstate in diagram after review.

Also this session:
- `ctl-t1-coilcraft-v2-review.md` status → blocked (v2.0 item)
- `todo-list.md` updated accordingly
- Checkpoint 155 internal header corrected (was labelled "151")

Next workstreams (unblocked): `usm-spdt-switch-floating-review`,
`enc-connector-review-pre-pcb`.

---

## Canonical design sources

Use the active `design/` documents as the authoritative record:

- `design/Design_Log.md`
- `design/Electronics/Consolidated_BOM.md`
- board-level `design/Electronics/*/Design_Spec.md`
- board-level `design/Electronics/*/Board_Layout.md`
- relevant mechanical and software `Design_Spec.md` files
- `design/Datasheets/` for preserved vendor and project-side reference material

## 2026-05-13 session result (post-reboot cleanup — checkpoint 152)

Todo-list full audit and cleanup completed.

**Corrections applied to `.copilot/todo-list.md` (12 edits):**
- 10 component diagram todos corrected `done` → `pending` (grep confirmed zero `block-beta` hits
  across all Design_Spec.md files)
- Stale file links cleared to `—` for 9 done todos (bulk-caps, ctl-l02-refdes-gap,
  enc-cpld-spare-pins-rule, jtag-pin1-silkscreen-grs, jtag-integrity-resistor-value-reconcile,
  mcp23017-gpb7-silicon-fixed-review, rot-i2c-residual-removal, am-button-review-production,
  ctl-t1-tdk-a120-component-analysis)
- `ctl-t1-tdk-topology-confirm` and `ctl-t1-tdk-library-import` changed `pending` → `done`
  (user confirmed both complete)
- Blocked By cleaned for: `interim-electronics-review-1` (trimmed to 3 relevant blockers),
  `interim-electronics-review-2`, `prototype-pcb-manufacturing`, `full-pn-review`,
  `ctl-t1-coilcraft-v2-review` (was blocked by now-done `ctl-t1-transformer-decision`)
- SQL section: `mcp23017-gpb7-silicon-fixed-review`, `ctl-t1-tdk-library-import`,
  `ctl-t1-tdk-topology-confirm` all updated `'pending'` → `'done'`

**Missing detail files created:**
- `.copilot/todos/usm-spdt-switch-floating-review.md` — SPDT switch pin mapping + pull-down check
- `.copilot/todos/consolidate-design-spec-content.md` — Design_Spec.md simplification (blocked by
  `enc-connector-review-pre-pcb`)
- `.copilot/todos/ctl-t1-coilcraft-v2-review.md` — v2.0 Coilcraft review (now unblocked)

All changes written to disk; user to review and commit ("Let's lock this in").

Next workstreams (unblocked): `usm-spdt-switch-floating-review`, `enc-connector-review-pre-pcb`.

## 2026-05-13 session result (CFG_APPLY_N correction — checkpoint 153)

Corrected the `CFG_APPLY_N` Stator U8 pin assignment error introduced in DEC-032 (GPA[4] was
wrong; correct pin is GPA[6]). All affected design files updated.

**Files corrected:**
- `design/Electronics/Stator/Design_Spec.md` — user manually fixed (DR-STA-13, DR-STA-15, U8
  pin table, note block all now show GPA[6])
- `design/Electronics/User_Settings_Module/Design_Spec.md` — §6 step 4: "U8 GPA[4]" → "U8 GPA[6]"
- `design/Electronics/User_Settings_Module/Board_Layout.md` — U1 pin table `GPB[7]` → `GPA[6]`;
  signal table `U1.GPB[7]` → `U1.GPA[6]`; Last Updated 2026-05-13
- `design/Design_Log.md` — DEC-070 updated in-place (user-authorised, not yet locked in):
  Amends field updated; D6 added; Files Changed updated; DEC-071 (written in error) removed

## 2026-05-13 session result

Two workstreams completed across this session date.

### JTAG integrity resistor value reconcile (checkpoint 148)

All JTAG series termination and line-length data updated to match the new 6-layer 2oz Controller
Board stackup (JLC061621-3313). Four Design_Spec files updated (CTL, EXT, JM, AM) and
`Global_Routing_Spec.md` §8 updated with correct propagation velocity and length values.
Discussion and todo files moved to `.recycle-bin/`.

### MCP23017 GPA[7]/GPB[7] silicon restriction review (checkpoints 149–151)

**Root cause:** MCP23017 I²C variant (DS20001952D) pins GPA[7] and GPB[7] are output-only;
restriction is silicon-level, present in all die revisions, applies to pin 7 of each port only.

**Violation found and resolved:**
- USM U1 GPB[7] was assigned `CFG_APPLY_N` (Input) — silicon violation
- Resolved: `CFG_APPLY_N` moved from USM U1 GPB[7] → GPA[6] (per DEC-070 D1)
- GPA[7] and GPB[7] on all six MCP23017 instances are now spare/NC or correctly output-assigned

**DEC-070 enriched with four supplemental points:**
- D1: CFG_APPLY_N reassignment to GPA[6]
- D2: all USM and Stator MCP23017 pin tables documented with directional details
- D3: all GPA[7]/GPB[7] cells confirmed output-only with silicon restriction note
- D4: no part replacement needed — restriction is pin-7 only; 14 other GPIO fully bidirectional;
  SPI variant (MCP23S17) would remove restriction but requires SPI bus wiring — not warranted
- D5: U6 (Stator 0x20) function clarified as ENC service-bus monitoring — read-only telemetry;
  monitors ENC_IN[5:0] + ENC_ACTIVE_KBD_N + ENC_OUT[5:0] + ENC_ACTIVE_LBD_N via Stator CPLD;
  all 14 active pins are inputs (GPA[0:6], GPB[0:6]) — no silicon violation on U6

**Design files updated (all Last Updated: 2026-05-13):**
- `design/Design_Log.md` — DEC-070 date corrected; Context/Decision/Rationale/Files Changed
  sections enriched with all four supplemental points; DS20001952D citations added
- `design/Electronics/User_Settings_Module/Design_Spec.md` — FR-USM-04, DR-USM-07, pin tables,
  §4.2, §6 Operation updated; U1/U2/U3 silicon restriction note blocks added; DS20001952D §1
  citation on all six GPA[7]/GPB[7] inline cells
- `design/Electronics/Stator/Design_Spec.md` — U6 pin table added; U7/U8 pin tables added;
  all tables include directional details; silicon note blocks updated with pin-7-only scope;
  DS20001952D §1 citation on all six GPA[7]/GPB[7] inline cells

**Bookkeeping:** `.copilot/todos/mcp23017-gpb7-silicon-fixed-review.md` → `.recycle-bin/`;
`.copilot/todo-list.md` Last updated: 2026-05-13. Checkpoint 151 created.

All changes are written to disk; user to review and commit ("Let's lock this in").

Next workstreams: `usm-spdt-switch-floating-review`, `enc-connector-review-pre-pcb`,
`consolidate-design-spec-content` (blocked by enc-connector-review-pre-pcb).

## 2026-05-12 session result (follow-up)

DEC-068/069 workstream fully closed. Three post-implementation fixes applied:

- **Mermaid diagram bug (PM Design_Spec.md):** All four J4/J5 and F3/F4 node labels were swapped.
  Corrected to: J4=Battery, J5=USB-C, F3=Battery path, F4=USB-C path.

- **DEC-069 `### Voltage Rating Selection` added:** Documents 24V derivation (EPR unavailable,
  battery max transient 19.7V → 20V floor, 24V chosen, 0ZRB at 30VDC gives 6V margin, THT
  justified as no AEC-Q200 SMD part exists at 6A/12A/≥24V spec).

- **DEC-068 Q1 voltage derating added:** CL32B226KAJNNNE 25V rated at 11–16.9V input = 1.5–2.3×
  derating, consistent with C1–C15 on same rail.

- **Third full audit pass** of discussion file confirmed all technical content mirrored in DECs.
  No remaining gaps — discussion file status confirmed Closed/Implemented.

Lint: markdownlint exit 0 on both files.

Open action (not in todos): Confirm PM enclosure max sustained ambient temperature — 0ZRB at 85°C
derated to 2.64A hold, below 5.35A worst-case system load.

## 2026-05-14 session result

PM per-input polyfuse protection + UVLO recalculation (DEC-069) fully applied across all design
files. KiCAD libraries updated for both new parts in prior sessions.

Main outcomes:

- **PM polyfuse protection (DEC-069):** Bel Fuse 0ZRB0600FF1A polyfuses (F2/F3/F4) added
  upstream of each LM74700 OR-ing FET (PoE, USB-C, Battery inputs). CE/UKCA compliance
  requirement. THT package forced — no qualifying SMD part (6A hold/12A trip, AEC-Q200, ≥24V)
  exists.

- **UVLO recalculation:** R1 changed 232kΩ → 226kΩ (ERJ-3EKF2263V) to account for polyfuse
  hold-state drop (≤40 mΩ × 5.35A = 0.214V) so eFuse EN_UVLO threshold remains at ≈11V source.
  OVLO silicon-fixed at 16.9V — unaffected.

- **Design files updated:**
  - `design/Electronics/Power_Module/Design_Spec.md` — DR-PM-06, DR-PM-19 added; mermaid
    rebuilt; protection description, R1 body, startup timeline, BOM all updated (Last Updated: 2026-05-14)
  - `design/Electronics/Consolidated_BOM.md` — F2/F3/F4 row inserted; R1 row updated
  - `design/Design_Log.md` — DEC-069 appended

- **Discussion closed:** `.copilot/discussions/pm-bulk-caps-and-per-input-protection.md` status
  set to "Closed / Implemented (DEC-068, DEC-069; all design file changes applied 2026-05-14)"

- **Lint clean:** markdownlint exit 0 on all three design files after two MD013 line-wrap fixes.

- **KiCAD library imports (earlier in session thread):** `SamacSys_Parts.kicad_sym` and
  `SamacSys_Parts.lib` / `.dcm` updated with 0ZRB0600FF1A and ERJ-3EKF2263V.

All changes are written to disk; user to review and commit ("Let's lock this in").

Next workstreams: `jtag-integrity-resistor-value-reconcile`, `mcp23017-gpb7-silicon-fixed-review`,
`usm-spdt-switch-floating-review`, `consolidate-design-spec-content`.

## 2026-05-11 session result

The latest repository state includes the completed stackup workstream (DEC-065) and the document
header metadata policy clarification.

Main outcomes:

- **Stackup workstream complete (DEC-065):** All 10 board Design_Spec.md files updated with correct
  JLCPCB stackup codes (`JLC041621-3313` for 4-layer boards, `JLC061621-3313` for the Controller),
  authoritative JLCPCB-calculator impedance values, and correct `§9` Board_Layout sections for the
  Controller. `JLCPCB_Manufacturing.md` and `Global_Routing_Spec.md` fully rewritten for the new
  stackup codes. `Design_Log.md` has DEC-065 appended. `stackup-impedance-analysis.md` moved to
  `.recycle-bin/`.

- **Metadata policy clarified:** `agent-directives.md` now has an unambiguous "Document Header
  Metadata" section. Rule: `Last Updated` **must** be updated on every content change. `Version`
  and all other header fields (`Status`, `Author`, `Associated Hardware Revision`) are the user's
  responsibility only and must never be touched by agents.

- **Last Updated date sweep:** All 13 files modified during the stackup workstream had their
  `Last Updated` corrected to `2026-05-11`. `JLCPCB_Manufacturing.md` also had an anomalous future
  date (`2026-07-11`) corrected to `2026-05-11`.

- **Molex USB connector drawing markdown:** Generated from the user's downloaded Molex drawings;
  inventory JSON updated accordingly.

All changes are written to disk; user to review and commit ("Let's lock this in").

## 2026-04-26 session result

The latest repository state now includes the Encoder CPLD consolidation and logic-spec capture,
the battery-connector candidate note, and the new shared Actuation Module architecture for
Controller + Extension actuation.

Main outcomes:

- stale `probe` / `diagnostic` wording was removed from active design specs and board layouts
- board-layout headings were normalized so section numbering is file-local and `§` stays reserved
  for cross-document references
- the Reflector simplified layout was corrected to remove the duplicate Data Plate label
- Controller / Stator / Settings wording was cleaned up so I2C ownership, pass-through behavior,
  and servo ownership live in the correct documents
- the Stator Settings-board connector refdes was normalized from `J_CFG` to `J13`
- `.github/workflows/wiki-sync.yml` was updated to exclude `design/Datasheets`
- active component refdes were normalized to numeric refs across the design docs and consolidated
  BOM; this was committed as `7829f8a` (`Normalize design document refdes`)
- all markdown document metadata `Version` headers were reset to `v.0.1.0` by explicit user
  direction because the project is still in design phase
- local datasheet PDFs under `design/Datasheets/` now have generated markdown companions, those
  markdown datasheets were reviewed in category batches, and design-doc references were migrated
  from `.pdf` links to the corresponding `.md` datasheets
- Encoder Modules now use the common `EPM570T100I5N` part, external per-line debounce RC networks
  were retired from the active design, and role is selected by programming rather than by
  role-specific PCB population
- a new logic-spec document now exists at `design/Software/CPLD_Logic/Encoder_Logic.md` covering
  sampled 64-bit debounce, 64-to-6 encode, and 6-to-64 decode requirements for later VHDL work
- `design/Design_Log.md` now records this as **DEC-041**, which supersedes active Encoder-board
  assumptions around `EPM240T100I5N` and external RC debounce
- the active Encoder baseline now also explicitly records:
  - MAX II **weak pull-up** as the intended input-bias baseline for encode-role pins
  - internal/UFM oscillator use as the preferred debounce timebase
  - 64-character keyboard mapping as the primary `KBD_ENC` definition, with 26-character and custom
    educational keyboard mappings acknowledged as variant/follow-on work
  - generic `ENCODER MODULE` board-identification silkscreen only; role-specific silkscreen labels
    are no longer required
- the active HID connector contract now also records:
  - generic Encoder connector **pin 8 = `ENC_ACTIVE_N`**
  - `KBD_ENC` drives `ENC_ACTIVE_N` LOW only while a debounced keypress is active
  - the Stator source-select path switches both `ENC_DATA[5:0]` and the activity sideband so the
    physical keyboard and `CM5_KEY_DATA[5:0]` / `CM5_KEY_ACTIVE_N` stay aligned
  - `LBD_DEC` uses `ENC_ACTIVE_N` to blank all outputs when the selected keyboard source is idle
  - `design/Design_Log.md` records this connector and HID-blanking update as **DEC-042**
- the Power Module battery-connector review now has a dedicated candidate-note document,
  `design/Electronics/Power_Module/Millitary_Battery_Connection_Option.md`, which captures:
  - Glenair candidate `807-216-00ZNU6-6DY`
  - ODU AMC NP as an alternate military circular-connector lead pending sales-team feedback
  - a newly noted ODU advantage: panel-mount connector plus wiring-harness availability may avoid a
    custom PM interposer and may also simplify the prototype battery-pack / adapter build
  - Heilind-only sourcing with JLCPCB **consignment-only** assembly expectation
  - the provisional 6-pin vs 5-signal mapping caution
  - confirmed `Y` keying as the standard battery keying intended to prevent mating with data-only
    ports on standard in-service devices such as STAR-PAN and STAR-PAN NG
  - the preferred PM-side **interposer / daughterboard** integration approach
  - a separate prototype-only adapter board direction using the same female receptacle
  - a linked combined markdown datasheet extraction at `design/Datasheets/Glenair-807-216-datasheet.md`
    generated from the Glenair drawing PDF and the 807 NW catalogue PDF
  - closure of the battery-connector review workstream at the candidate-document stage, with the
  remaining connector specifics to be rechecked during the final deep-dive and manual review
  before the design is considered a complete Version 1 release
- the old direct Controller-local servo model has now been retired from the active docs in favour
  of a shared **Actuation Module (AM)** service board:
  - one AM is hosted on the Controller for the main depression-bar actuation path
  - each Extension hosts one AM to regenerate group-boundary carry into the next 5-rotor group
  - the host/AM contract is intentionally minimal: grouped `5V_MAIN`, `3V3_ENIG`, `GND`, and one
    active-low `ACTUATE_REQUEST`
  - the AM owns local servo homing, one-shot request capture, servo PWM generation, and local
    `PWR` / `HOMED` / `ACT` LEDs
- the AM now reserves separate local **J5 SWD** and **J6 UART/bootloader** service headers plus local
  **SW1 NRST** and **SW2 BOOT0** tactile buttons so the selected MCU can be programmed before first use
  with either path
- the AM board-layout note now uses separate TOP / BOTTOM views to make the fitted-side versus
  manual-fit-side intent explicit
- the AM now documents a reduced daughterboard decoupling scheme rather than a full 5x bulk-entry bank:
  C2-C3 = local STM32 100nF decouplers, C4 = 4.7uF on `3V3_ENIG`, C5 = 10uF on `5V_MAIN` near the
  servo power path; this is derived from the JTAG Module decoupling precedent but strengthened for the servo load
- BOM audit pass: active board design-spec BOMs currently show no open `TBD` / empty-supplier placeholder
  rows apart from the intentional CM5 distributor-only entry, and the consolidated AM section now carries
  explicit per-board and Rev A total counts for the current two-module design
- Pass 2 electronics review is complete. All findings F-42–F-66 have been resolved, applied, or
  deferred per user decisions. The fix agent applied the bulk of changes; the orchestrator corrected
  a critical agent error (SET-MAJ-1: bulk caps mis-specified as bypass caps) and three findings that
  were missed (PM-MAJ-2, PM-MIN-2, REF-MIN-1). Audit trail (F-42–F-66) appended to
  `.copilot/review-report.md`. All Pass 2 design changes remain uncommitted, awaiting user "Let's lock
  this in."
- this does **not** close the repo-local `rerun-deep-reviews` workstream; that remains the final
  pre-V1 cross-discipline review gate after electrical, mechanical, and software work are complete and
  each board has a full KiCAD project with exported production Gerbers

## 2025-05 size-down pass (checkpoint 073)

Size-down pass from the electronics deep-review cycle is fully implemented and committed (`9927b8d`).

Key changes:

- All 1206 50V 10µF bulk caps (CL31B106KBHNNNE) replaced with 0805 25V equivalents
  (Samsung CL21B106KAYQNNE) across AM, CTL, ENC, EXT, REF, ROT, STA
  — voltage margins: 7.6× on 3V3\_ENIG, 5.0× on 5V\_MAIN (both exceed 2× mandatory derating)
- Stator 0603 10kΩ resistors (R2–R41, ERJ-3EKF1002V) consolidated to 0402 ERJ-2RKF1002X
- Stator 0603 75Ω resistors (R7–R38, ERJ-3EKF75R0V) consolidated to 0402 ERJ-2RKF75R0X;
  ERJ-3EKF75R0V eliminated from system entirely
- Consolidated BOM fully updated with corrected counts and supplier codes
- `design/Standards/Global_Routing_Spec.md` §3 updated to 25V/0805 as standard bulk cap rule
  with voltage margin notes
- Samsung CL21B106KAYQNNE markdown datasheet generated and committed:
  `design/Datasheets/Samsung-1276_CL21B1-datasheet.md`
- D1/D2/D3 fixes committed (`da3df20`): AM GND ring retained (no isolation), ESD removed from
  all internal connectors, switch debounce time set to 10ms

## 2025-05 datasheet hygiene pass (checkpoint 074)

Datasheet coverage audit and hygiene pass completed and committed.

Key changes:

- `design/Electronics/Consolidated_BOM.md` §11 Samtec links fixed:
  `samtec-erm8-erf8-datasheet.md` (combined, non-existent) replaced with
  `erf8-xxx-xx.x-xxx-dv-xxxx-xx-mkt-datasheet.md` and
  `erm8-xxx-xx.x-xxx-dv-xxxx-xx-mkt-datasheet.md` (both confirmed present)
- BOM §11: 5 new entries added: Samsung CL21B106KAYQNNE, KAM05CR71A105KH,
  CC1206KKX7R8BB106, TDK CGA9N3X7R1E476M230KB, TDK CGA6P3X7R1H475K250AD
- `design/Datasheets/_generated_markdown_inventory.json`: 7 new `pdf_to_markdown` entries
- Orphaned `Kyocera-AVX-KGP-datasheet.{md,pdf}` deleted (KGP stack cap, zero BOM references)
- `.copilot/checkpoints/057-size-down-pass-complete.md` fully removed from git index

## 2025-05 electronics deep-review cycle complete (checkpoint 075)

All accumulated electronics deep-review findings committed as one coherent set (`41b6d07`).

Key changes:

- **Power Module:** ROTOR\_EN→ROTOR\_EN\_N rename; TPS25751/PD topology note added;
  C53–C57 internal-reg bypass caps added (LTC3350 INTVCC/DRVCC/VCC2P5,
  STUSB4500 VREG\_1V2/VREG\_2V7); BOM note updated to C21–C57;
  Consolidated BOM: PM 1µF 0805 count 3→7, PM 10µF 1206 count 1→2
- **Controller:** U5/U6 GbE ESD arrays (TPD4E05U06QDQARQ1, pair AB + pair CD)
  added — same part as U4, placed before J8 magnetics; resolves CTL-M2
- **Rotor:** Section 6 Thermal & ESD added; DEC-042 unshielded variant confirmed;
  ROT-04 header pin descriptions corrected
- **Settings Board:** R81–R98 (18× 1kΩ gate pull-downs), C5/C6 (2× 10µF 0805) added
- **Stator:** J5–J12 connector name fixes applied
- **Extension:** FR-EXT-06 ACTUATE\_REQUEST pull-up corrected to 3V3\_ENIG
- **Design Log:** DEC-045 (Samtec ERM8/ERF8 ESD for external rotor connectors)
- **Standards:** Global\_Routing\_Spec §9 hot-swap ESD exception clause added
- **Consolidated BOM:** CL21B106KAYQNNE SBD +2; ERJ-2RKF1003X SBD +18;
  330Ω JLCPCB part corrected to C278592; TPD4E05U06 note updated with U4/U5/U6 roles

Open items not yet actioned:

- **CTL-H1:** explicitly deferred by user
- **Rotor ESD TVS (PRTR5V0U10AZ):** pending final sourcing; Section 6 placeholder retained
- **Category C:** battery connector sourcing (awaiting supplier email responses)

## 2026-04-29 second deep-review cycle resolved (checkpoint 076)

All outstanding findings from the second electronics deep-review cycle resolved and committed.

Key changes:

- **DEC-046** written: 50V bypass/decoupling cap rating retained on all non-PM boards (no approved
  25V equivalents; cost delta negligible; PM input-side caps require 50V for derating margin)
- **Controller:** R1 (stale reset pull-up) and R2 (stale 100Ω differential termination) removed;
  R3–R6 renumbered to R1–R4 with no gaps
- **Rotor:** ESD section rewritten — phantom signals removed; U5–U12 array count corrected;
  `ENC_IN[5:0]` / `ENC_OUT[5:0]` now correctly listed
- **Power Module:** PM-H5 removed from spec body (not a design item; review suppression in handoff);
  ODU added as alternate military battery socket supplier alongside Glenair
- **Encoder:** "no longer a silkscreen requirement" → "is not a silkscreen requirement"
- **Stator:** retired servo requirements removed; FR-STA-13 typo fixed; requirements renumbered
- **Consolidated BOM:** 100Ω CTL termination row removed; 10kΩ CTL count 5→4 (total 22→21)

## 2025-07-05 BOM rebuild and part correction (checkpoint 077)

Consolidated BOM fully rebuilt from individual board Design_Spec.md files and CSD17578Q5A part
correction committed.

Key changes:

- **`design/Electronics/Consolidated_BOM.md`**: Completely rebuilt from `all_boards_bom.json`
  (sourced from all 10 board specs). 200 component rows, 115 unique MPNs. Both Section 1 (full
  table with all supplier PNs) and Section 2 (MPN quantity summary) present. Passes lint clean.
- **CSD17483F4T → CSD17578Q5A correction**: Q1/Q2/Q3 on Power Module were incorrectly specified
  as CSD17483F4T (1.5A FemtoFET PICOSTAR 3-pin). Correct part is CSD17578Q5A (30V/25A/5.9mΩ
  SON 5×6mm). DigiKey `296-48512-1-ND`, Mouser `595-CSD17578Q5A`, JLCPCB `C2871447`.
- **`design/Electronics/Power_Module/Design_Spec.md`**: Q1/Q2/Q3 row and design notes updated.
- **`design/Electronics/all_boards_bom.json`**: CSD17483F4T → CSD17578Q5A row corrected.
- **`design/Design_Log.md`**: DEC-047 written for CSD17578Q5A correction.
- Nexperia vs NXP: `74HC157PW-Q100,118` now correctly shows **Nexperia** in the consolidated BOM.
- LMQ61460AFSQRJRRQ1 Mouser PN `595-Q61460AFSQRJRRQ1` confirmed correct (Mouser drops "LM" prefix).

## 2026-05-xx Pass 3 electronics review complete (checkpoints 100–101)

19 findings (F-67–F-87) resolved across 15 files. Key changes:

- Signal renames: `LED_nPWR`→`LED_PWR_N`, `I2C1`→`I2C-1`, `DEV_CLRN`→`DEV_CLR_N`,
  `ACTUATE_REQUEST`→`ACTUATE_REQUEST_N`; requirement-ID prefix `FR/DR-SBD-`→`FR/DR-USM-`
- New DRs: DR-EXT-14/15 (connector locking + keying), DR-PM-14 (rail sequencing),
  DR-CTL-17 (DF40 insertion force), DR-ENC-05 (FDC pull-up), DR-USM-11 (debounce)
- 5 new deferred todos added to `todo-list.md`

## 2026-05-xx Rotor RefDes renames (checkpoints 096–097, 102)

- Variant suffix convention: `U3`→`U3A` (Board A), `U3`→`U3B` (Board B); bypass caps and
  all associated refs (C16A/B, C17A/B, C22A-C25A/B, L5A-L8A/B) renamed throughout
- Consecutive renumber: former R2–R7 gap closed → R1–R6; all BOM and design files updated
- DEC-052 logged in `design/Design_Log.md`
- Files updated: `Rotor/Design_Spec.md`, `Rotor/Board_Layout.md`, `Rotor_26_Char_Design.md`,
  `Rotor_64_Char_Design.md`, `Consolidated_BOM.md`

## 2026-05-xx Pass 4 electronics review complete (checkpoints 103–105)

10 findings (F-88–F-97) + additional EXT-P4-2 standoffs + DF40 connector swap:

- F-88: CTL `I2C1_SDA/SCL`→`I2C_SDA/SCL`; F-89: CTL trace-width note mm/mil corrected
- F-90: EXT DR-EXT-13 pin 2→pin 15; F-91: PM BOM note range rewritten
- F-93: STA `KEY_CM5_ACTIVE_N`→`KEY_CM5_ACTIVE` ×2; F-94: STA DR-STA-12/15 pull-up docs
- F-95: AM `ACTUATION_HOME`→`ACTUATION_HOME_N`; F-96: AM C4 BOM note + DEC-046 cross-ref
- F-97: System_Architecture `ROTOR_EN`→`ROTOR_EN_N`
- EXT-P4-2: Würth `9774040151R` M2.5×4.0mm SMT standoffs BOM row added
- **DF40 swap:** Samtec ERM8/ERF8 replaced across AM/CTL/EXT with Hirose DF40C-20DP-0.4V(51)
  (plug on AM J1) and DF40HC(3.5)-20DS-0.4V(51) (receptacle on EXT J9, CTL J11). AM J2, EXT J10,
  CTL J16 retired. M2.5×3.5mm Würth `9774035151R` standoffs on CTL MH5-8 / EXT MH5-8.
  DR-EXT-10 retired connector row removed.
- New datasheets: Hirose DF40 catalog, Würth 9774035151R, TE 1-1674231-1, TI CSD17578Q5A

## 2026-05-xx Character normalisation complete (checkpoint 106, commit d226689)

- Approved character matrix created: `.copilot/allowed-character-matrix.md`
- 74 `design/` files normalised; em/en dashes→`-`, curly quotes→ASCII, `✅`/`✓`→`✔`,
  `×`→`x`, `½`→`1/2`, `″`→`"`
- German ALL-CAPS umlaut exception: `Ä`, `Ö`, `Ü` permitted in display-label strings
  (e.g. `GRENZFLÄCHE`); documented in character matrix
- Box-drawing characters permitted in `Board_Layout.md` files only
- `.copilot/checkpoints/` files exempt from normalisation rules
- New directive added to `agent-directives.md` pointing to character matrix

## Next return summary

When resuming, read `.copilot/checkpoints/107-session-state-sync-pre-reboot.md` for current state.

Next checkpoint will be **108**.

**Immediate next action:** Verify Pass 3, Rotor RefDes changes, and Pass 4 fixes against current
design files (Steps 1–2 of the plan), then run Review Pass 5 (Step 3). See plan.md §Next Session
Start Point for the full ordered work plan.

## 2026-05-xx Pass 1 review cycle complete (checkpoint 081)

Full electronics deep-review Pass 1 is complete. 42 findings resolved across all 11 boards
plus integration. All user decisions D-1 through D-7 actioned. No uncommitted design debt.

Key changes (summary — see checkpoint 081 for full detail):

- **Agent directives:** SECONDARY DIRECTIVE; review cycle process; global read-first rule;
  general MOQ blanket suppression rule added
- **Standards:** `Global_Routing_Spec.md` §3.2 Per-IC Bypass Capacitors rule added
  (100nF Samsung CL05B104KB5NNNC / JLCPCB C1525 as standard)
- **Power Module:** D4 TVS added — Bourns SMBJ18A-Q (DO-214AA; 18V standoff; 600W;
  Mouser `652-SMBJ18A-Q`; DigiKey `118-SMBJ18A-QCT-ND`; JLCPCB `C1979859` Extended)
- **Controller:** DR-CTL-16 added; C26/C27 100nF bypass caps for U2/U3 (CL05B104KB5NNNC)
- **JTAG Module:** Y1 crystal changed to CTS 435F12012IET (12MHz, 20pF, ±20ppm,
  −40 to +85°C; DigiKey `110-435F12012IETTR-ND`; Mouser `774-435F12012IET`; JLCPCB `C19766404`)
- **JTAG Module:** RESET# → RESET_N throughout; DR-JM IDs renumbered 01–16; ESD statement fixed;
  inverted stackup cross-reference note added
- **Actuation Module:** DR-AM-18 removed; R6 BOM row removed; ACTUATE_REQUEST_N/ACTUATION_HOME_N
  signal renames; Thermal & ESD §7 added; no-external-pull-up note added to firmware spec
- **Rotor Board_Layout:** U5–U8 (Board A) and U9–U12 (Board B) ESD array entries added
- **Extension / Reflector / Settings Board:** DEC-045 cross-refs; stackup strings standardised;
  Thermal & ESD sections added; structural section renumbering for Settings Board
- **Stator Board_Layout:** U5/U6 mux, U7 I²C, U8 JTAG header sections added as functional entries
- **Design_Log:** DEC-043 supersession note; QUE-002 amended to record supersession
- **New datasheets:** `bourns-smbj-q-datasheet.md` and `CTS-crystals-435-datasheet.md`
- **Consolidated BOM:** D4 TVS, C26/C27 bypass, Y1 crystal, AM R4/R5 range, and other row
  corrections applied


## Standing Directives

All standing operational rules, the PRIMARY DIRECTIVE on part number protection, data-lookup order,
version-metadata policy, BOM authority rules, and review suppression notes are consolidated in
`.copilot/agent-directives.md`. Read that file at session start — it takes precedence over any
general defaults.

All deferred work items, TBDs, and open certification actions are tracked in `.copilot/todo-list.md`.
Consult that file rather than re-scanning the repo. Update it when new items are identified or
existing items are closed.

**SQL todo tracking:** At the start of each session, the in-session SQLite database (`todos`,
`todo_deps`) must be populated from `todo-list.md`. Use the INSERT statements in the
"SQL Reconstruction Reference" section at the bottom of that file. Use `INSERT OR IGNORE` so the
script is safe to re-run. This session SQL is ephemeral (does not survive across sessions); the
`todo-list.md` file is the canonical record and must be updated whenever statuses or dependencies
change.

## Remaining follow-up work

These are still open design review items, but they are not yet committed design decisions:

1. Review how Extensions should be used mechanically, including whether interconnect choices for the
   Stator / Reflector / Extension chain should change.
2. Add and review board-level coupons and PAS-oriented test coverage.
3. During later schematic capture, treat the remaining exact package pin/pad assignment work as one
   combined pin-mapping task across the AM STM32, Stator mux U7, and the Encoder / Stator / Rotor CPLD
   parts, aligned with the planned KiCAD project and shared component-library setup; this same
   workstream also preserves the chosen external `J5` / `J6` pinouts, the local `SW1` / `SW2`
   tactile pair on `NRST` / `BOOT0`, and the agreed logical signal roles while locking the exact
   STM32 pad assignment and default `BOOT0` bias network behind them.
4. During the final deep-dive and manual review before declaring Version 1 complete, re-confirm the
   chosen military battery connector details, especially the remaining 6-pin contact assignment,
   `BATT_PRES_N` position, reserved/unused contact behaviour, cable selection, and interposer fit.

---

## Post-2026-04-26 sessions (checkpoint 209 state save)

This section covers all design review work completed between the 2026-04-26 handoff and the
pre-shutdown state save at checkpoint 209.

### Pass 5 electronics review

Pass 5 was a full electronics review across all boards. All findings F-98–F-110 were triaged and
resolved:

- **F-98**: `PWR_BUT` renamed to `PWR_BUT_N` (active-low confirmed); propagated to CTL, PM,
  System_Architecture.md, Software/Linux_OS/Power_Management.md, RPi-cm5-datasheet.md,
  CTL/Board_Layout.md; `DEC-054` appended to Design_Log.md
- **F-99**: `USB_FAULT` renamed to `USB_FAULT_N` (TPS2065C open-drain, active-low)
- **F-100**: MH1–MH4 notes corrected (chassis mounting holes — no standoffs, no BOM row)
- **F-101**: Stator mounting hole spec added (DR-STA-17); Board_Layout §12 added
- **F-102/103**: Rotor Board A and Board B mounting holes specified; Board_Layout §9 added
- **F-104**: Rotor 100nF bypass cap BOM notes corrected
- **F-105/106/107**: Rotor_64_Char and Rotor_26_Char variant C16/C17 notes corrected
- **F-108**: DF40 connector swap deferred; became its own workstream (DEC-059 / later DEC-058)
- **F-109**: Silkscreen rule review completed and appended to Global_Routing_Spec.md
- **F-110**: USM mounting hole section added to Board_Layout.md
- `design/Production/JLCPCB_Manufacturing.md` created; link added from Global_Routing_Spec.md
- DEC-054 appended (signal polarity naming convention)

### Pass 5 supplementary work

- **RefDes audit** across all boards: FR/DR identifiers audited; consecutive renumbering applied;
  committed as a batch
- **Consolidated BOM F-108 updates**: DF40 connector swap applied to Consolidated_BOM.md (DEC-055,
  DEC-056)
- **DEC-056**: Board-level DF40 swaps committed — all boards upgraded from their previous BtB
  connector to Hirose DF40C series
- **DEC-057**: Mounting hole RefDes standardisation rules formalised and applied across all boards;
  GRS §4.3 added
- **DEC-058**: JTAG Module BtB connector upgraded to Hirose DF40C-20DP; JDB renamed to JTAG Module
  (JM) throughout all design docs — all occurrences of `JDB` updated to `JM`
- **DEC-059**: (see Design_Log.md for full entry)
- **DEC-060**: JTAG Daughterboard officially renamed to JTAG Module; all cross-references updated

### Pass 6 electronics review

Pass 6 ran across all boards and produced 101 findings. HIGH findings were triaged first:

- CTL-P6-03/04/05: R4 pull-up network and PoE passive documentation corrected
- JM (JDB) BtB connector: DF40 upgrade validated; connector pinout confirmed
- `bom-func-notes-sweep` done: PM equations added to spec body; all BOM functional notes normalized
- Board statuses: All boards confirmed "In Review" post-Pass 6 (EXT remained "Draft")
- MH RefDes standardisation (`mh-refdes-standardise` todo) completed and committed (checkpoint 127)
- ENC connector RefDes renumbering completed (checkpoint 128)

### Pass 7 electronics review

Pass 7 was the most recent completed review pass. Key items from Pass 7:

- **NEW-GRS-7-01**: Global_Routing_Spec.md §3.2 JLCPCB PN for the 10µF 0805 bulk cap corrected
  from stale value to `C960916` (Samsung CL21B106KAYQNNE); user verified before change
- **NEW-STA-01**: Stator DR-STA-12 updated to specify I²C address pin configuration for the
  onboard mux IC (was unspecified)
- **NEW-BO-7-01**: Board statuses audited; all boards set to "In Review" except EXT which stays
  "Draft" pending outstanding todo; EXT board status confirmed by user
- **DEC-061** appended to Design_Log.md covering all Pass 7 resolutions
- Board status table updated in Boards_Overview.md / each Design_Spec.md header

### KiCAD library work

- **Library migration**: All SamacSys component libraries migrated from legacy KiCAD 5 format
  (`.lib`/`.dcm`/`.mod`) to modern KiCAD 6+ format (`.kicad_sym`/`.kicad_mod`). Both formats
  are retained for compatibility
- **3034TR symbol**: Symbol gap identified in `SamacSys_Parts.kicad_sym` — 3034TR was present in
  legacy formats but absent from the modern `.kicad_sym` file. Symbol added manually:
  - 3 pins: `+_1` (pin 1), `-` (pin 3), `+_2` (pin 2)
  - Reference prefix corrected from SamacSys default `U` to `BT` (battery holders)
  - Body polyline rectangle added; all 12 standard KiCAD properties set
  - File grew from 29,614 → 29,848 lines
  - Modern footprint `3034TR.kicad_mod` added by user to `SamacSys_Parts.pretty/`
- **SG73S1ERTTP4702D**: Placeholder entry in BOM — footprint download still pending

### T1 transformer investigation (CTL)

T1 on the Controller Board is the PoE flyback transformer. Current BOM entry (Coilcraft POE600F-12L)
was rejected because JLCPCB **cannot machine-fit** that part. Three candidates investigated:

| Part | Status | Notes |
|------|--------|-------|
| Coilcraft POE600F-12L | ❌ Rejected | JLCPCB cannot machine-fit |
| Bourns POE060-FD20120S | ⚠️ Candidate | JLCPCB consignment; 1.71:1 turns ratio; 250 kHz; 1875 Vac hipot; DCR 39/90/12 mΩ |
| Würth 750318938 | ✅ Preferred | TI TIDA-050045 reference design uses TPS23730 ACF (same IC as CTL); validated at 5V — CTL uses 12V |

- Aux/secondary winding swap rejected: aux winding wire gauge not rated for 5 A
- **Würth 750318938 datasheet PDF** at `design/Datasheets/Wurth-750318938-datasheet.pdf`
- **Markdown datasheet not yet generated** — generate at next session using agent script in
  `.copilot/agent-scripts/`
- **No BOM change until user explicitly confirms (PRIMARY DIRECTIVE)**
- Next action: generate Würth markdown, complete side-by-side comparison, present to user

### Design_Log.md state

- Last appended entry: **DEC-061** (Pass 7 resolutions)
- **Next entry: DEC-062** — do NOT use any lower number; append-only

### Board status summary (checkpoint 209)

| Board | Status |
|-------|--------|
| PM | In Review |
| CTL | In Review (T1 pending) |
| Stator | In Review |
| Rotor (26-char) | In Review |
| Rotor (64-char) | In Review |
| Reflector | In Review |
| EXT | Draft |
| JM (JTAG Module) | In Review |
| USM | In Review |
| ENC | In Review |
| AM | In Review |

### Pending todos (checkpoint 209)

- `review-pass-8`: pending — clean review after all Pass 7 changes
- `connector-stacking-height-review`: pending (deferred to prototype)
- `enc-connector-review-pre-pcb`: pending (pre-PCB gate)
- `jdb-ft232h-3v3-vregin`: blocked (FT232H Rev C availability)

---

## 2026-05-10 Stackup / Impedance-Recalc work (checkpoint 090 state)

Active todo: `stackup-impedance-recalc` — **in progress, not yet committed**.

All current boards specify stackups where the impedance-controlled prepreg dielectric height
makes the GRS-specified 5 mil / 50 ohm trace width geometrically impossible. This workstream
replaces all board stackup codes and CI trace width rules with verified values.

### Decisions confirmed (user, 2026-05-10)

- **All 4-layer boards**: `JLC041621-3313` (2oz outer / 1oz inner / 3313 prepreg)
  - W50_outer approx 5.1 mil, W50_inner approx 6.6 mil, margin +3.1 mil above 3.5 mil floor
  - CI service required

- **CTL (6-layer)**: `JLC061621-3313` (2oz outer / 1oz inner / 3313 prepreg)
  - Same trace widths as 4-layer; CI service required
  - Two independent justifications: Ethernet BI_DB crossover (pins 3 and 6) cannot be routed on
    a single inner layer; USB 3.0 Molex 48406-0003 SS pairs require separate inner layers per port

- **PM (6-layer)**: `JLC061621-3313` (same physical stackup as CTL)
  - CI service NOT required (PM carries zero CI signals — no USB data, no GbE MDI, no HDMI)
  - Justified independently: 2oz outer for fills; 1oz inner preferred over H/HOZ for current capacity
  - 41mm x 81mm supercap shadow zone, Type VII thermal vias, GND_CHASSIS ring all compatible

Net result: one stackup per layer-count group; no mixed variants.

### Pending before any design file changes

1. **JLCPCB calculator verification** — user must manually run the JLCPCB impedance calculator for
   both stackups and record authoritative trace widths. See `.copilot/discussions/stackup-impedance-analysis.md`
   Section 20 for exact inputs required (50 ohm microstrip/stripline, 90 ohm diff microstrip, 100 ohm
   diff stripline; both stackup codes). IPC-2141A estimates in the analysis file are for reference only.

2. After calculator results are in hand and user approves, **SENARY approval required per file**:
   - `design/Production/JLCPCB_Manufacturing.md`
   - `design/Standards/Global_Routing_Spec.md`
   - All 10 board `Design_Spec.md` files (separate approval each)
   - `design/Design_Log.md` (append-only; check last DEC number — currently DEC-061, next is DEC-062)

3. **Open question still pending**: JM / AM layer order convention (GND as bottom layer for carrier-
   mounted boards).

### Archive

Full analysis in `.copilot/discussions/stackup-impedance-analysis.md` (approx 830 lines):
- All six JLCPCB copper weight combination stackup data
- 10-option comparison table with eliminations
- RJ45 THT and USB 3.0 connector routing analysis
- Calibrated IPC-2141A formula and calibration point
- PM analysis
- JLCPCB calculator guide
