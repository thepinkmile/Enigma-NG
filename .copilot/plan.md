# Enigma-NG Session Plan

> Canonical state: `.copilot/plan.md` in the repository root (tracked in git).
> At the start of a new session, read `.copilot/SESSION_START.md` and follow its steps,
> then this file and `.copilot/handoff.md`, then the latest relevant checkpoint(s) in `.copilot/checkpoints/`.

---

## Current Status (2027-01-02 09:50 UTC — checkpoint 231 addendum; ALL WAVES MERGED)

**Resume here first.** Read `.copilot\checkpoints\231-feedback-round3-adr-v03-research-and-remediation.md`
(incl. §6 addendum). Branch `feature/ai-app-gen`, tree clean at the merge commits.

**Merged 2027-01-02 (Izzy-approved):** `bb816d73` Sam location wave (registry, parser+dedup
fixes, E1–E8, pins de-hardcoded) · `634db5d7` Alex SIGABA content (verified scheme,
SigabaEcmMark2Variant + definition) · `dc4079f0` Avery test-gap closure (Models 70→194,
mutation 51.28%→70.85%, golden pins updated for SIGABA) · `9dc1f006` Jordan UI fixes
(PoE+ contrast, CLEAR resets to loaded initials). **Post-merge: Models 194 · UI 260 ·
Integration 44 = 498/498 green, build 0/0.** Perf snapshot: `e2c79a95`.

**Izzy reboots his laptop today.** Post-reboot sequence (his ruling, updated 2027-01-02 ~10:20 UTC):
**FIRST (immediately at session start, its own task) — fix the Map → ContentApi data path (A-025):**
the map currently reads pins from an embedded static resource (`GeoRegistry`/`locations.json`) instead
of ContentApi; add `IContentClient.GetLocationsAsync` + endpoint, have `MapViewModel` read
`MachineLocation` DB rows, keep `locations.json` as seed source only. **This must land before any
ADR v2 / TPH work begins.** Then **remove the app's dependency auto-start (A-026):** delete
`HardwareApiLauncher.TryLaunch()` from `EnigmaNG.Desktop\Program.cs` (systemd owns service start in
production) and document the correct startup — ContentApi (:5218) → HardwareApi (:5219) → App, matching
Izzy's VS multi-project debug configuration. Then launch the Stryker-research agent → he reviews ADR
v2 → approve → dispatch Jordan (TPH implementation) → he reviews ADR v0.3 → deeper discussions
(multi-chain, mode-switch, Typex G3/G4, step-order) → CPLD discussion for the online hardware squad →
queue further tasks. Approved pending: typex.md content-fix wave; hardware-squad note task (verified
SIGABA/Typex details for the hardware docs). Decisions record: NOTES.md §7; `TASK_LOG/DECISIONS.md`
A-001…A-026. No open assumptions.

**Standing rules:** research/analysis artifacts go in repo `TASK_LOG\` (never session storage);
no tool decompilation (public GitHub source/docs/issues only); mutation-testing outcome is
Avery's responsibility (no way-forward escalation); no mutation skips without Izzy's per-case
sign-off; file copies preserve old timestamps — touch/force-rebuild after copying (Avalonia
BAML incremental trap).

The sections below are historical (checkpoint ≤ 231 arcs).

---

## Active workstream: Enigmatic app rebuild (Squad-routed, checkpoint 227)

The Squad team is executing the owner's GUI rebuild brief on branch `feature/ai-app-gen`
(local commits only, deadline 2026-12-30 09:00 UTC) as bounded parallel assignments in one
shared worktree. Read `.copilot\checkpoints\227-squad-routed-rebuild-arc.md` (latest) for the
full arc since checkpoint 226: TinyFFR 3D machine-scene port with capability probe + 2D
fallback, per-OS build migration (`EnigmaNG.App` core + thin `EnigmaNG.Desktop` head), map
geography/theatre-categories/clustering, wireframe fidelity rounds (dark-text sweep,
collapsed-rail flyouts, timeline right-pane + chips + zoom dots, dashboard JTAG rows /
two-column activity / Thermal Monitor chip / dynamic PoE+), hardware configuration-apply
endpoint + fault simulation, wireframe audit + amendments, educational Topics in-app
(`topics.json` pipeline + Learn slice, Strachey profile surfaced), and review rounds 1–4
with Scribe decision merges. Suite at sync: Models 70 / UI 88 / Integration 22, UI project
0 warnings.

**Remaining work:**

- Screenshot / Velopack / Doxygen packaging-gate round (post-migration repack).
- Dashboard fault surface (hardware health faults) — in flight.
- Review round 5 — in flight.
- Folder-rename fast-follow for the per-OS build migration.
- Globe / rotating-map stretch — optional.

Session-specific logs live
in `src\Software\GUI_App\TASK_LOG\` (ASSUMPTIONS.md — next ID A-017; TIMELOG.md;
CONTENT_INTEGRATION.md). Do not touch `feature/ai-app-gen` from launcher-lineage sessions; the
rebuild sessions own that branch until the deadline. Shared-worktree rule: commit with explicit
pathspecs (`git commit -- <paths>`), never `git add -A`, and do not leave files staged across
long intervals.

---

## Current Status (2026-12-22 - checkpoint 210; Strata 0.1.89 adopted with crash workaround, launchers fixed and proven, local session ready)

**Resume here first.** Read
`.copilot\checkpoints\210-strata-0189-launcher-fixes-local-session-ready.md`.

The local AI launchers work again and were proven end to end on 2026-12-22. Strata engine 0.1.89
(arrived by automatic update; crashed on long prompts even with Strata's defaults) now runs with
`--set STRATA_PREFILL_LAYER_MAJOR=0` and reads the ~75K-token session-start prompt at ~2,120-2,190
tok/s (0.1.84: ~1,490). Launches can no longer download engines (empty `--feed` guard), speed tuning
is opt-in (`-Tune`), servers on port 8080 are reused only if they belong to the same engine, the
whole Strata process tree is shut down on exit, the llama.cpp script no longer adds wrong YaRN
scaling and its perf capture works. Control 0.1.90 is active; engine 0.1.84 stays installed as the
fallback. All launcher and checkpoint changes are uncommitted (git is owner-only). No design files
changed. Next-session priorities are unchanged from checkpoint 209 (below), plus the two launcher
follow-ups recorded in full here.

### Starting a local session

From the repo root in a VS Code terminal (agent `squad` and the SESSION_START prompt are defaults):

```powershell
.\.copilot\agent-launchers\launch-copilot.ps1 -Provider strata      # consolidated path
.\.copilot\agent-launchers\start-qwen-strata.ps1                    # standalone Strata launcher
.\.copilot\agent-launchers\start-qwen-llama.ps1                     # llama.cpp (~4.3 min session start)
```

Copilot flags pass through unchanged (e.g. `--yolo`, `--prompt "..."`). Expect the model ready in
~55 s and the session-start prompt read in ~35 s on Strata. On exit the launcher stops the engine.

Rules while a session is served by this local Strata engine:

- Never restart, stop, re-tune or update Strata from inside it (`strata launch`, `strata update`,
  `strata components use`, `-Tune`, any launcher live test on port 8080): the session's own model
  would die. Launcher live tests, engine A/B tests, follow-up 2 and the llama.cpp phase-2 tests need
  an ONLINE session.
- Memory tools are unavailable on a custom provider; use SESSION_START's fallback. Omit model
  parameters on spawns.
- `deps.sql` stops loading at line 149 (`;` ends the INSERT early). Owner-acknowledged temporary
  state until he re-creates the todo list: do NOT fix it; expect the sql tool's syntax error.
- `repo-state.md` "Current highest: 198" is stale; list `.copilot/checkpoints/` (next: 211).

### Next-session priorities (revised by owner 2026-12-22, local proof session)

1. ~~Owner review of the consolidated launcher path~~ **DONE 2026-12-22** — the local session on
   the consolidated scripts is the proof session; owner considers it proven. Standing item: record
   any launcher misbehaviour observed during this or later local sessions.
2. Online-provider changes — **scope revised by owner 2026-12-22**: modify the startup default
   prompt ONLY when a previous-session ID is passed for the online provider. The ID is supplied at
   apply time, never persisted (sanitisation), and its mere presence triggers the slight startup
   prompt change (review offline progress since the last checkpoint). No default resume of the ID
   itself. **IMPLEMENTED 2026-12-22** in `launch-copilot.ps1` (`-Online` resume-prompt variant,
   dry-run verified); live check pending with the owner's online session.
3. Research and implement the basalt variant (NVFP4 model; paths in `agent-launchers/index.md`) —
   action once task 2 is complete. **IMPLEMENTED 2026-12-22**: `launch-basalt.ps1` provider script
   with `-Provider basalt`; machine setup done (cuBLAS 13 DLLs copied into `D:\basalt-v0.9.0\bin\`,
   `uv sync` run, doctor clean except busy port 8080). **First live session pending — owner to
   test with the online copilot configuration; the squad must not launch or test basalt from a
   local session (it would end the session's own model).** No perf poller yet (follow-up).
4. **NEW TASK (owner holiday programme, details pending)** — after task 3, the owner injects a new
   task unrelated to current work: the squad builds and refines it autonomously for ~1 week while
   the owner is away over the Christmas holidays. Work happens on a dedicated branch; the owner
   grants minor git privileges for that branch only while he is away. Full details to be provided
   by the owner at kickoff.
5. Re-present the PoC parts sourcing table (12 rows) for the owner's sourcing feedback — resumes
   when the owner is back (after the new task).
6. Owner's full backlog tree review (todo changes frozen).
7. Capture go-decision and instrument inventory: owner-triggered only, do not push.
8. Launcher follow-ups 1 and 2 below.

### Launcher follow-up 1 - Strata engine 0.1.89 crash: upstream evidence and fix tracking

**Status:** open (owner direction 2026-12-22). Filing on GitHub is an external write: the owner
posts (or explicitly approves a squad member posting).

Goal: add this machine's evidence to the existing upstream issue (do NOT open a duplicate), track
the upstream fix, then decide whether the launchers' workaround can be dropped.

Upstream status (checked 2026-12-22 ~11:45 UTC with `gh issue list -R Niko1221/Strata`; all OPEN,
no fix released; repository <https://github.com/Niko1221/Strata>):

| Issue | Relevance |
| --- | --- |
| #10724 | **Root-cause thread**: "0.1.89 layer-major prefill: NULL expert-blob deref when the staging ring is full - root cause, determinism evidence, fix sketch". Several confirmations (RTX 4070 Ti SUPER, 4060 Ti, 4070, 4080), one with the same UD-IQ4_XS pack. Best place for our comment |
| #10806 | Same symptom and workaround on Windows / RTX 4070 ("PLE rows' upload failed: illegal memory access"; `STRATA_PREFILL_LAYER_MAJOR=0` fixes it); maintainer comment links it to #10724 |
| #10821 | Watch item: macOS report that 0.1.89 MTP drafting sometimes makes the model ignore the user message. Not seen here (every launcher test replied with the exact requested text), but our sessions use MTP drafting |
| #10761, #10772, #10726, #10745, #10720 | Watch items: 0.1.89 decode regressions on other hardware (CPU expert miss pool). Not seen here (decode 80-107 tok/s) |

Evidence from this machine:

- Environment: Windows 11 Pro build 26300; Intel Core Ultra 9 275HX; 63.4 GiB RAM; NVIDIA GeForce
  RTX 5070 Laptop GPU 8 GB (8151 MiB), compute capability 12.0 (sm_120, Blackwell), driver 610.91;
  Strata PCIe probe 28.5 GB/s host->device. Strata `0.2.38 (build 0.1.90)`; engine
  `strata-q4-lite` 0.1.89 (CUDA); 0.1.84 on the same machine and settings never crashed.
- Model and settings: `qwen4-35b-a3b` UD-IQ4_XS pack, 512K context, `--kv q4_0`, `--vision cpu`,
  MTP drafting on, `--set vram-reserve-mib=650 --set kv-resident=16384 --set prefill=4096
  --set STRATA_PIN_BY_NEED=1`. Apparently the first sm_120 / 8 GB report (all others sm_89, 12-16 GB).
- Engine log (`%LOCALAPPDATA%\Strata\launch\ud-iq4_xs-512k.engine.log`), the same sequence four
  times (the fourth ended with `prefill moe_scatter_add: an illegal memory access was
  encountered`). The NULL expert address matches #10724. Our log has no `staged_blobs_ok` line,
  because that line comes from #10724's debug patch.

```text
strata prefill: layer-major pp-pool prefill auto-enabled for spilled experts (each layer's experts stream once per super-chunk of up to 32768 tokens; STRATA_PREFILL_LAYER_MAJOR=0 disables)
prefill fused experts (native): expert blobs must be in device memory at 2-byte aligned addresses (expert 8: 0000000000000000, memory type 0); this launch and every later one in this process take the unstaged kernel (same results, slower)
dequant launch: an illegal memory access was encountered
```

- Same morning: pure Strata defaults (no `--set`) failed with "prefill: the PLE rows' upload failed:
  an illegal memory access was encountered" (as #10806); speed tuning failed with that error (HTTP
  400 from the worker); Copilot then got "503 The engine stopped 3 times in 10 minutes".
- Strata's post-update test start sends only short prompts, so it accepted 0.1.89.

| A/B run (2026-12-22, prompts built from the repo's design docs) | Result |
| --- | --- |
| 0.1.89, launcher settings, no workaround | Crash on the ~60K-token prompt right after "layer-major ... auto-enabled" |
| 0.1.89, pure Strata defaults | Crash ("PLE rows' upload failed") |
| 0.1.89 + `STRATA_PREFILL_LAYER_MAJOR=0`, Control 0.1.84 | No faults: 4,228 tokens at 2,117 tok/s; 62,473 tokens at 2,254 tok/s |
| 0.1.89 + `STRATA_PREFILL_LAYER_MAJOR=0`, Control 0.1.90 | No faults: 62K tokens at 2,233 tok/s |
| 0.1.89 + workaround, full Copilot launches | ~75.5K-token prompts at 2,122-2,193 tok/s, decode 80-107 tok/s |
| 0.1.84, same settings | No faults: 62K tokens at 1,516 tok/s; 75.5K at 1,492 tok/s |

Draft comment for #10724 (owner to review and post; contains no user-name paths):

```markdown
Another confirmation, first one I've seen on Blackwell / 8 GB: RTX 5070 Laptop GPU 8 GB (sm_120),
driver 610.91, Windows 11 (build 26300), Core Ultra 9 275HX, 64 GB RAM. Strata 0.2.38 (Control
0.1.90), engine strata-q4-lite 0.1.89 CUDA. Qwen4-35B-A3B UD-IQ4_XS pack, 512K context, KV q4_0,
vision on CPU, MTP on, `--set kv-resident=16384 prefill=4096 vram-reserve-mib=650 STRATA_PIN_BY_NEED=1`.

Deterministic on a ~60K-token prompt, four times in a row, same signature:
    layer-major pp-pool prefill auto-enabled for spilled experts ...
    prefill fused experts (native): expert blobs must be in device memory at 2-byte aligned addresses (expert 8: 0000000000000000, memory type 0) ...
    dequant launch: an illegal memory access was encountered
(once `prefill moe_scatter_add: an illegal memory access`). Pure defaults (no --set) fail with
"PLE rows' upload failed: an illegal memory access" as in #10806.

`STRATA_PREFILL_LAYER_MAJOR=0` fixes it: 62K tokens at 2,233-2,254 tok/s, ~75.5K at 2,122-2,193
tok/s, no faults, versus 1,492-1,516 tok/s on engine 0.1.84 with the same settings (0.1.84 never
crashed). Happy to test a fixed build.
```

Next steps:

1. Owner reviews the draft and posts it on #10724 (optionally a one-line link on #10806).
2. Watch #10724 / #10806 for a fixed engine. When the feed offers a newer engine, update
   deliberately (`strata update`; launches cannot download), then from an ONLINE session test it
   with a 60K+ token prompt **with and without** the workaround before relying on it.
3. If the fixed engine passes without the workaround, compare prompt-read speed both ways
   (layer-major prefill is meant to be faster for spilled experts). Remove
   `--set STRATA_PREFILL_LAYER_MAJOR=0` from `start-qwen-strata.ps1` and `launch-strata.ps1` only if
   that is not slower, and update `agent-launchers/index.md` (Engine notes).
4. If #10821 is confirmed on CUDA, or a local session shows the model ignoring messages, raise it
   with the owner (`--drafting off` is Strata's switch).
5. Fallback if 0.1.89 misbehaves: `strata components use 0.1.84` (pins it; not yet run with the new
   `STRATA_PREFILL_LAYER_MAJOR=0` flag). The repro request is the measurement script in follow-up 2.

### Launcher follow-up 2 - Strata kv-resident window experiment

**Status:** open (owner direction 2026-12-22). Run from an ONLINE session only; change the
launchers only with owner approval.

Question: would raising the launchers' `--set kv-resident=16384` (the conversation-memory (KV)
window kept in GPU memory; KV beyond it streams from system RAM) make real Copilot sessions faster
on engine 0.1.89?

Evidence so far: Strata's quick tuner tried "Keep more of the conversation in graphics memory"
(`kv_resident_64k` = `--kv-resident 65536`, everything else equal) in both 2026-12-22 launcher tests
(source `%APPDATA%\Strata\presets\history.jsonl`; peak host memory ~35.6 GB in every run):

| Time | Run | Decode tok/s | Prompt read tok/s |
| --- | --- | --- | --- |
| Tune 1, 10:40 | base (16384) | 81.0 | 2,267.4 |
| Tune 1, 10:42 | kv_resident_64k | 100.3 | 1,731.4 |
| Tune 1, 10:44 | kv_resident_64k | 100.8 | 1,621.0 |
| Tune 1, 10:46 | base r2 | 78.6 | 2,420.2 |
| Tune 1, 10:47 | base end | 103.5 | 2,433.3 |
| Tune 2, 10:52 | base (16384) | 98.2 | 2,474.0 |
| Tune 2, 10:54 | kv_resident_64k | 94.4 | 1,833.5 |
| Tune 2, 10:56 | kv_resident_64k | 103.6 | 1,738.0 |
| Tune 2, 10:57 | base r2 | 104.7 | 2,403.8 |
| Tune 2, 10:59 | base end | 107.1 | 2,381.1 |

- Tune 1 reported +26.0% decode, but against two unusually low base readings (81.0, 78.6); it
  needed +55.6% to count. Tune 2 reported **-2.5%** (needed +18.1%). (The 2026-12-22 session first
  summarised this as "about 26% faster"; the full history does not support that.)
- Every candidate run read prompts **25-33% slower** (1,621-1,834 vs 2,267-2,474 tok/s). Sessions
  start with a ~75K-token prompt, so ~35 s would become ~45 s.
- Current evidence points AGAINST 65536. Open question: the tuner's decode test may use a short
  context, while the resident window should matter most when decoding deep into a long
  conversation (75K+ tokens).

Experiment:

1. For each `kv-resident` value 16384 (current), 32768 and 65536, start Strata with the launcher's
   exact settings except that value:
   `strata launch --family qwen4-35b-a3b --model ud-iq4_xs --context 512k --kv q4_0 --vision cpu
   --data-dir <data dir> --access local --port 8080 --no-tui --yes --tune skip
   --set vram-reserve-mib=650 --set kv-resident=<N> --set prefill=4096 --set STRATA_PIN_BY_NEED=1
   --set STRATA_PREFILL_LAYER_MAJOR=0 --feed %TEMP%\strata-launch-no-feed`.
2. Run the script below three times with `-TargetTokens 4000,60000,75000 -MaxTokens 512` (long
   prompt, then a long answer, so decode is measured deep in the context). Take exact rates from
   the engine log lines `strata serve: prompt N tokens = ... read in X ms (Y tok/s), G generated in
   Z ms (W tok/s)`. Record GPU memory in use once loaded (`nvidia-smi
   --query-gpu=memory.used --format=csv,noheader`; 8 GB card, 650 MiB kept free).
3. Stop with `strata launch --stop`; confirm port 8080 is free before the next value.
4. Compare medians: 75K prompt read and decode after it. A useful value must win on the
   session-start case and must not cut prompt reading noticeably. Report the table to the owner;
   only on approval edit `kv-resident=` in both Strata launchers, update the `--set kv-resident`
   row in `agent-launchers/index.md`, and re-run the launcher end-to-end tests.
5. Do not add results to `performance-log.md` without the owner. Keep
   `STRATA_PREFILL_LAYER_MAJOR=0` in every run. Alternative with no launcher edit: an occasional
   `-Tune` launch (any saved result is applied on later starts; unlikely to save while baseline
   decode varies 78.6-107.1 tok/s).

Measurement script (used for the 2026-12-22 crash A/B with `max_tokens` 48; `-MaxTokens` added).
Save it to a temp file and run it from the repo root. The nonce defeats prompt-cache reuse; small
`-MaxTokens` values can give blank answers because Qwen4's thinking uses up the limit, which does
not affect the rates.

```powershell
param(
    [int[]]$TargetTokens = @(23, 4000, 60000),
    [int]$MaxTokens = 48,
    [string]$Base = 'http://127.0.0.1:8080/v1',
    [string]$CorpusDir = (Join-Path (Get-Location) 'design')
)
$ErrorActionPreference = 'Stop'
$model = (Invoke-RestMethod "$Base/models" -TimeoutSec 10).data[0].id
$corpus = (Get-ChildItem $CorpusDir -Recurse -Filter *.md | Sort-Object FullName |
    ForEach-Object { Get-Content $_.FullName -Raw }) -join "`n"
"model=$model corpusChars=$($corpus.Length)"
foreach ($t in $TargetTokens) {
    $nonce = [guid]::NewGuid().ToString('N')
    $chars = [Math]::Min($corpus.Length, [int]($t * 3.2))
    $content = if ($t -le 50) { "Test $nonce. Reply with the single word READY." }
               else { "Test $nonce. Project documentation follows.`n$($corpus.Substring(0, $chars))`n`nIn one short sentence, what is this project?" }
    $body = @{ model = $model; max_tokens = $MaxTokens; temperature = 0; stream = $false
               messages = @(@{ role = 'user'; content = $content }) } | ConvertTo-Json -Depth 5
    $sw = [Diagnostics.Stopwatch]::StartNew()
    try {
        $r = Invoke-RestMethod "$Base/chat/completions" -Method Post -ContentType 'application/json' `
             -Body ([Text.Encoding]::UTF8.GetBytes($body)) -TimeoutSec 1800
        "target=$t OK prompt_tokens=$($r.usage.prompt_tokens) completion_tokens=$($r.usage.completion_tokens) wall=$([Math]::Round($sw.Elapsed.TotalSeconds,1))s"
    } catch {
        "target=$t FAILED after $([Math]::Round($sw.Elapsed.TotalSeconds,1))s: $($_.Exception.Message) $($_.ErrorDetails.Message)"
    }
}
```

### Prior status (2026-12-21 - checkpoint 209; PoC pre-capture closures done, backlog re-ordered, launcher phase 1 built)

Read
`.copilot\checkpoints\209-poc-closures-backlog-tree-launcher-consolidation.md`.

All squad-side pre-capture closures for the keyboard/LED PoC and encoder module are complete: T521
SRC-01 closed (pre-verification PASS), SK6812MINI-E imported and SIT1602/MAX10 verified (library
159/159/136/136), Blaster JTAG pin map frozen with the owner's break-off-tab source selection
adopted, input-protection chain rejected and sealed in DEC-110, I2C 2x6 IDC provision with the
J1-47/J1-45 pin assignment and the Pi scope rule, PST-05 re-criteria (log ~20-30 degC operational;
owner-provided IEC figures as absolute max only). The backlog was re-structured per owner direction
(new PoC tasks, corrected dependency chains incl. the owner-specified review spine, consolidated
`deep-design-review-process`) and is FROZEN pending the owner's tree review. Launcher: perf capture
root-caused and fixed, vision declaration added to both current launchers, consolidation phase 1
built and dry-run verified (`launch-copilot.ps1` + `launch-strata.ps1` + perf poller); phase 2
(llama) pending a proof session; basalt variant planned. Next-session priorities (owner-stated):
consolidated-script review -> online-provider changes (session resume + prompt callout; ID
sanitised) -> llama.cpp implementation -> basalt research/implementation; plus re-presenting the
parts sourcing table for the owner's feedback.

### Prior status (2026-12-19 - checkpoint 208; symbol gap restored, .mod rebuilds done, store clean)

Read
`.copilot\checkpoints\208-library-symbol-restore-mod-rebuilds-cleanup.md`.

Overnight follow-up to checkpoint 207, owner-authorised: Scribe completed the decisions pass-2 inbox
cleanup (14 stale entries verified-merged and tombstoned). Jordan's read-only audit proved the
"full library verification pass" was NOT done and found a real 19-symbol gap in `.kicad_sym` (lost
between 12-07 and 12-15, pre-dating the repair), confirmed the 7499111121A `.mod` block is the old
renamed LAN-TRANSFORMER footprint (not vendor data), found SIT1602's padless `.mod` block, and swept
the repo for third-party content. The writer phase then restored the 19 symbols (139 -> 158, skipping
the superseded `7499111121A`), rebuilt the 7499111121A and SIT1602 `.mod` blocks from the verified
`.pretty` footprints, renamed 35 `3D_Models` `.stp` files and retired 4 stale/duplicate models,
retired the redundant ERM8/10M04 vendor zips and the two strays, and fixed the agent-scripts index
lint. Final validation: 158/158/135/135 all exit 0; both markdown files lint clean. Owner-morning
items: the T521 joint review, the backlog re-ordering review, and three questions (SK6812MINI-E
source gone; SIT1602 `.mod` graphics placeholders; cosmetic alignment-hole naming). Tonight's
git-tracked changes (4 discussion-file deletions + index.md + checkpoint set) await owner commit.

### Prior status (2026-12-19 - checkpoint 207; library repaired, verified and current)

Read
`.copilot\checkpoints\207-library-repair-verification-launcher-tuning.md`.

The owner-approved KiCad library fix-and-verify task is COMPLETE: all four formats load in KiCad 10
(139 symbols / 158 `.lib`+`.dcm` / 135 footprints / 135 modules), the 3034TR footprint was repaired
from vendor data (capture hold lifted), Wurth 150060RV75240 was imported, 7499111121A was brought to
full NONARY compliance, and T521/QSS/QTS were verified against their vendor sources with the
discussion-folder packages retired. `LIBRARY_NOTES.md` reflects true state and lints clean. The
Squad decisions backlog (20 + 4 entries) was merged into `.squad\decisions.md`, the agent-scripts
folder was audited and triaged (16 indexed scripts remain), and `.copilot\agent-launchers\` gained
an index, a performance log with semi-automatic tokens/sec capture, and tuned launcher scripts
awaiting owner review. Open items: owner-triggered perf recording before the laptop reboot,
backlog re-ordering review, the T521 requirements joint review, the full symbol-accounting
verification pass, the 7499111121A legacy `.mod` block rebuild decision, and launcher/perf-CSV
review. All of today's changes are uncommitted - git is owner-only (SECONDARY).

### Prior status (2026-12-18 - checkpoint 206; library load failure open)

**Resume here first.** Read
`.copilot\checkpoints\206-session-reconciliation-and-library-load-failure.md`.

The owner-approved KiCad 10 library fix-and-verify task was dispatched and the agent crashed
(context exceeded) before producing a report. Read-only validation then confirmed:
`SamacSys_Parts.kicad_sym` does NOT load in KiCad 10 (BOM + line-1 structural defect) and
`.lib`+`.dcm` also fails to load; `.pretty` and `.mod` load but `.mod` has known sync gaps
(`7499111121A`, `SIT1602` missing from `$INDEX`; stale `LAN-TRANSFORMER-WE-RJ45LAN` entry;
`$EndMODULE` mismatch; missing `$EndLIBRARY`). No changes were applied. Repair first, then
resume the full verification pass with script-driven, re-scoped spawns (no whole-file reads).
Checkpoint 206 also records the reconciliation of the uncheckpointed 12-12 to 12-17 sessions
and the staged-but-uncommitted SESSION_START / max10 R5 discussion changes awaiting owner review.

### Prior status (2026-12-07 - checkpoint 205; paused)

First resolve the private KiCad 10 library pin mappings for **`3034TR` and `7499111121A`**.
The owner has downloaded both vendor symbol/footprint/3D packages; neither was processed for
this checkpoint. Then review the owner's two-lead bicolour status LED candidate when supplied.
Samtec `-K` is the polyimide pick-and-place dot and is not a functional issue or an open task.
See `.copilot\checkpoints\205-kicad-capture-holds-then-led.md` for the exact checks.
Production fold-in waits until the PoC is designed, manufactured and tested.

### Prior status (2026-12-03 - ERM8 reconciliation complete after checkpoint 204; PoC R9 and module R5 await owner review)

The owner explicitly authorized applying accumulated Entries 30-36 to the current discussion
revision before the TEMPEST discussion. Morgan delivered PoC R9/CL9 and updated the PoC README.
Read `.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md` Entries 29-38 for
current context; R9 applies through Entry 36, and Entries 37-38 refine/accept the separate layout
template. R9 retains R8's earlier corrections. Checkpoint 203 predates them and is not
the current source for hot-plug scope or outstanding owner questions.

Current PoC files are `poc-capture-readiness-r9.md`, `clarifications-r9.md` and `README.md` in
the keyboard/LED discussion. Module R5, its questions/drawing/PNGs and module README are unchanged.
Prior coordinator checks covered R5/R8, not new hardware qualification. R9 is ready for owner
review, not approved for capture/layout/manufacture. Earlier rounds, prior owner-log entries, original KLE sources,
historical plan/handoff sections and all user-staged/uncommitted work are preserved.

Retained R8 scope:

- Five equal 10 uF star capacitors, only the centre a KO-CAP; no separate A/B damping leg or
  dedicated hot-plug campaign. Normal lab-supply startup, ripple and load changes are the scope.
- Confirmed 22 ohm and 68 ohm supplier numbers; smallest fit-for-purpose parts except deliberate
  hand-swapped positions; complete sourcing-requirements tables.
- Retain alignment pins and module GP-receiving sockets on all four edges; one guided carrier
  connector J1 as the proposal default. Exact mating/tolerance qualification remains open.
- OA-1 switch measurements and footprint fit are complete (Entry 25). Keep the PCB pattern for
  3/5-pin compatibility. Parallel switches under one keycap use ONE logical-key FPGA input.
- Raw/debounced jumper selection uses that same input across the 12-key R-B set. Casey's Entry 27
  manual plan is retained in R9 Section 5.13; no firmware implementation or bench tests.
- Power_Module C23 conflict, resistor value/description corrections and RFC 4648 amendment are
  recorded for later production fold-in, without changing production files.

Applied in R9 Sections 5.5 and 8.2, with Entries 30-36 traceability:

- Space: measured 117.9-118.0 x 18.32 mm, centred middle stem, about 100 mm outer spacing
  (about 50 mm either side). Approximate geometry, not qualified fit/tolerances.
- Selected rectangular Enter: measured 42.0 x 18.2 mm; two active outer switches at +/-11.9 mm,
  23.8 mm apart on the depth centreline; centre unused. Normally-open contacts parallel to
  existing `ENTER_N`, no stabilizers/extra GPIO. Choice closed; assembly/travel qualification open.
- Current available caps only for PoC/initial Enigma-NG; stabilizer-based variants future.
  Common 10.65 mm height is reference only, irrelevant to 2-D work; no repeated height request.
- Received KLE JSON/PNG remain unchanged rough inputs. R9 Section 8.2.2 converts dimensions and
  initial coordinates at 18.25 mm per unit, preserving explicit multi-unit sizes. Nominal
  1U = 18.25 x 18.25 mm; common 1U depth does not overwrite measured Space/Enter data.
- Minimum 1 mm physical neighbouring-cap edge gap is separate. Normal-key nominal centre
  spacing is at least 19.25 mm both ways before tolerance allowance, not final pitch.
  Engineering adjusts/checks derived placement with actual envelopes and tolerances.
- PH-1 answered, Entry 36: left Shift 23.0 mm, right Shift 32.5 mm, ONE centred switch socket
  each; nominal depth 18.25 mm and existing single logical input per Shift. Original-source
  1.25U/2U (22.8125/36.5 mm) remain estimates, not actual widths. No new hardware or GPIO.

The separate `enigma-ng-keyboard-clearance-preview.json` is the **owner-accepted keyboard
layout template** (Entry 38). Entry 37 removes the old Shift-status decal and aligns the
third-row alphabetic block's left edge with Q, retaining keypad positions. Both physical Shift
keys remain. Matching owner-supplied `.png` and `.svg` renders are present and linked from the
PoC README; the original JSON/PNG remain untouched. Minimum nominal cap gap is 1.00375 mm,
not a manufacturing tolerance allowance. Template acceptance does not approve capture/PCB
layout, qualify physical fit, or approve all R9/module R5 proposals.

**Entry 39 sourcing:** SRC-01 candidate `T520B106M016ATE100` (KO-CAP, 10 uF, 16 V, B case;
5.5/16 V = 34.4% versus 80% category-4 limit) is CONDITIONAL: the exact row is NRND (blue font,
PDF p. 25; KEMET points to T521), plus bench/fit checks. SRC-09 `FCR7350B`/`FCR7350R` (CLIFF
4 mm shrouded PCB THT, 24 A / 1 kV) is CONDITIONAL on current budget and footprint/support; owner
hand-fits after delivery. Owner supplier codes are recorded verbatim in the README register.
Gap-filled Markdown datasheets sit beside both PDFs in the discussion folder.

**Entry 40 sourcing:** `T521B106M016ATE100` is recommended for SRC-01 in place of the NRND T520
(not NRND; same B case/lands, 100 mOhm ESR, 1.41 A ripple, 125 C rating; 14.4 V derated limit
through 105 C, 5.5 V use passes). Owner supplier codes for T521 and SRC-05
`QTS-025-01-L-D-A-K-TR` are recorded verbatim in the README register; T520 kept as history.

Remaining owner questions (CL9 Section 3):

These questions are not prerequisites to discussing TEMPEST.

1. Confirm `T521B106M016ATE100` as the SRC-01 selection (Entry 40 recommendation).

**Library work complete (2026-12-02/03, owner-approved, checkpoint 204):** T521 symbol,
footprint `T521B` and model plus the QTS `-K` 3D model are imported in every format with new
`.copilot\agent-scripts\import_kicad_part.py`. Every pre-existing load-breaking defect in
`SamacSys_Parts` (present at HEAD) is repaired with new `repair_kicad_library.py`; KiCad 10 now
loads all formats (now 154 modern symbols, 155 legacy symbols, 129 `.pretty`, 111 `.mod`).
`LIBRARY_NOTES.md` is fully audited
and current (owner rule: update it with every library change). Temp sources retired to
`.recycle-bin\library-retired-20261203\`; backups kept in git-ignored `temp\`. Library owner
decisions (QTS -K model reference, T521 `.lib` pin names, SamacSys/CADENAS licence versus the
public repo, remaining `.lib`/`.mod` divergences, sync gaps, NONARY updates and metadata
investigations) are listed in checkpoint 204; none block TEMPEST. Its ERM8 re-download request
is now closed by the morning follow-up below.

**Morning follow-up complete (2026-12-03):** `ERM8-010-05.0-S-DV-K-TR` is reconciled using
the fresh downloads. Modern and legacy symbol pins are now `01`-`20`, exactly matching the
installed footprint's SMD pad identifiers. The legacy symbol is active; existing footprint
geometry and unrelated symbols/modules are preserved. Both footprint formats reference the
supplied model at -90 degrees about X, with matching `.stp`/`.step` copies. This is library
and model-geometry verification, not hardware qualification. `LIBRARY_NOTES.md` and the script
index are current; `.copilot\agent-scripts\reconcile_erm8_010.py` provides repeatable checks.
The inventory audit has 139 remaining findings (down from 142), with no library items missing
from the notes. Original downloads are unchanged; temp source copies were retired and the
backup remains at `src\Electronics\Library\temp\_erm8_backup_20261203T091054Z\`.

The licensing/archive/history decision is parked at the owner's request. The owner will
handle any Git removal manually; no repository copying, ignore-rule, tracking or history
changes are authorized.

Shift input is closed; do not request width/socket/depth/height again. Physical fit remains an
engineering gate, not a missing owner measurement.

Separate engineering/verification gates: physical cap support/seating/travel/return and
tolerance-aware >=1 mm gaps; test-part/footprint/interface qualification; mixed-connector
mating/tolerances and module evidence; TPS757 output-C/ESR, input protection and debounce timing.
Engineering derives remaining sourcing targets; conditional alternatives/post-test winners
are not open-ended owner questions. The input star is not an output-stability solution.
TEMPEST remains informational and deferred. No capture/layout, production BOM/spec/DEC/library
edits, git writes or canonical todo-status changes are authorized by this discussion update
(the library import, repair, notes audit and 2026-12-03 ERM8 reconciliation are separately
owner-approved).

Latest checkpoint is **204** (`204-kicad-library-import-repair-notes-audit.md`); next is
**205**. Nothing is committed or staged by Squad; commit only on "Let's lock this in" or
"Save state".

### Prior status (as of 2026-12-01 - Encoder_Module R4 and PoC r7 accepted; owner Entries 23-24 noted, checkpoint 203)

**Resume from `.copilot\checkpoints\203-encoder-module-r4-poc-r7-owner-entries-23-24.md`.**
Owner Entries 15-24 are logged in
`.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md`. The PoC now uses two
identical, role-agnostic MAX10 Encoder_Modules (`10M04SCE144I7G`), designed in
`.copilot\discussions\max10-encoder-module-discussion\`. Current accepted proposals: PoC
`poc-capture-readiness-r7.md` / `clarifications-r7.md` and module
`module-pinout-proposal-r4.md` / `open-questions-r4.md` / `module-pinout-r4.drawio`. Quinn's
informational `tempest-readiness-r1.md` (T-1 to T-9) waits until the non-TEMPEST items close.

Entries 23 and 24 are logged but **not applied** (owner: note only). Queued next:

1. PoC Round 8: rework the bulk-cap star to equal-value capacitors with **only the centre** a
   KEMET KO-CAP polymer tantalum (owner correction; r7 wrongly has no tantalum in the star plus a
   separate OPT-STORE-DAMP leg with positions A/B, which must be removed); re-check the hot-plug
   peak against the `TPS75733KTTRG3` 6 V input limit.
2. Apply the part-size rule: smallest fit-for-purpose part; larger only for parts the owner will
   change by hand.
3. Record `ERJ-2RKF22R0X` supplier numbers (DigiKey `P22.0LCT-ND`, Mouser `667-ERJ-2RKF22R0X`,
   JLCPCB `C413049`); the module TDO 22 ohm resistor is confirmed.
4. Add a README sourcing-requirements table for every part the owner must still source
   (`ERJ-2RKF68R0X`, `QTS-025-01-L-D-A-K-TR`, the KO-CAP, and any other candidates).
5. Close-out notes: Power_Module C23 role conflict (Design_Spec line 72 versus lines 327, 468 and
   783), `Consolidated_BOM.md` line 175 "Thin-Film" label on a thick-film ERJ part, BOM line 178
   CYP R50 MPN is the 220 ohm part, and the RFC 4648 `+`/`/` DEC amending DEC-035.
6. Owner action OA-1 (MX switch caliper check), then the TEMPEST discussion.

Everything is a proposal: no production design, BOM, DEC or todo changes, no schematic capture or
layout, and no commit until the owner says "Let's lock this in" or "Save state".
`cypher-input-led-independent-rgb-pwm-review` remains **in progress**. The production MAX10
replacement discussion remains deferred until after the PoC/LED decisions and the Cypher merge.

Canonical totals: 161 todos / 216 dependencies; 41 pending, 3 in progress, 113 done, 4 blocked.
Highest checkpoint: **203**; next: **204**. No commit authorised for remaining changes.

### Prior status (as of 2026-11-27 - Keyboard/LED PoC round 3 package ready for owner review, checkpoint 202)

**Resume from `.copilot\checkpoints\202-keyboard-led-poc-round-3-proposal.md`.**
The owner gave Round 2 feedback (Entries 9-13 in
`.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md`) and started Round 3
(Entry 14). Morgan's Round 3 concept (`options-analysis-r3.md`) and capture-readiness package
(`poc-capture-readiness-r3.md`) are ready. They are proposals, not an approved PoC design, and
supersede `options-analysis-r2.md` where they differ.

Round 3 applies the owner's partitioned floorplan (Output top-left, Input bottom-left, USM right,
power/JTAG far right, shared HID MAX10 on the Output/Input boundary), active-low application
signals, HID-local theme selection from the 12 USM theme PWM lines, one logical Shift modifier,
one key mapping for all ordinary keys, an unlit debounced wake key, a full 0-255 dimmer range with
tuning pads, and a jumper-selectable power-up behaviour. It adds keyboard options K1-K6, Output
options O1-O4, MAX10/power/JTAG options, a measurement plan, and a data package (traceability,
probe IDs, jumper matrix, decision register G1-G4, Sam/Casey handoff packages).

Open for the owner: the six G1 decisions (experiment capacity, startup experiments,
protocol/bias exceptions, storage scope, dimmer endpoints, assembly face) and the G2 data, led by
the authoritative `10M04SCE144I7G` pinout/configuration/power documents. No production design
files, schematic, layout, BOM, DEC, or todo statuses changed. No schematic capture or PCB layout
until the owner approves the PoC design and separately authorises that phase. The RFC 4648
`+`/`/` correction remains deferred to PoC close-out as its own DEC amending DEC-035.

`cypher-input-led-independent-rgb-pwm-review` remains **in progress**. The production MAX10
replacement discussion remains deferred until after PoC/LED decisions and the Cypher merge.

Canonical totals: 161 todos / 216 dependencies; 41 pending, 3 in progress, 113 done, 4 blocked.
Highest checkpoint: **202**; next: **203**. No commit authorised for remaining changes.

### Prior status (as of 2026-11-05 - USM corrections complete; paused for shutdown, checkpoint 199)

**Resume from `.copilot\checkpoints\199-usm-authority-bom-jtag-shutdown-handoff.md`.**
The user-approved HID left-pair and USM hub maps are independent and definitive. There is
**no remaining pin-map unification decision**; the earlier review's contrary framing was
withdrawn after an independent reconstruction from DEC-103 through DEC-107 and checkpoint 195.

Applied: USM connector BOM corrected to one male `J1` and three female `J2/J3/J4`, corresponding
consolidated allocations corrected (obsolete shared JST row removed with approval), and the
64-character Output colour-source paragraph corrected to USM's dedicated `J3` signals.
Pin maps and diagrams are unchanged. No commit was made.

The intended JTAG chain is `TDI_INPUT -> Input ENC -> TDO_INPUT -> TDI_OUTPUT -> Output ENC
-> TDO_OUTPUT`, returning through USM to Cypher's onward chain. Checkpoint 199 preserves the
exact connector/pin trace, either physical HID order, source references, and limitations.
The suggested explicit USM middle-hop sentence and two residual Plugboard-termination labels
in `usm-connector-topology.drawio` are **not yet approved or applied**.

Squad policy updates and the five-todo status reconciliation are complete. Canonical totals:
161 todos / 215 dependencies; 43 pending, 2 in progress, 112 done, 4 blocked.
`usm-template2-template1-unification-review` still has pending tracking status; its stale premise
must not reopen approved design choices. No task closure is included in this checkpoint.

**Next:** resume that documentation-only follow-up when the user returns, then keyboard/LED PoC
planning when directed. MAX 10 discussion is only AFTER PoC/LED decisions AND the current Cypher
discussion is fully merged and resolved. Plugboard PCB is GND-only; passives belong on USM;
patch-jack signals use the separate direct spade-terminal loom.

Highest checkpoint: **199**; next: **200** (use the checkpoint index). Older status/merge recaps
below are retained as historical audit evidence, not current instructions.

### Prior status (as of 2026-11-05 - session bootstrap hardened; Squad state loading added; git rule clarified, checkpoint 198)

No design files changed. `.copilot/SESSION_START.md` gains Step 2 (Load Squad State:
`squad_state_health`, then every active Squad policy in `.squad/memory/index.json`), mirrored in
`.github/copilot-instructions.md` and `.copilot/directives/repo-state.md`. SECONDARY was
clarified: read-only git commands are permitted; destructive or write commands (including
`git config` in any form) need the user's explicit live-session approval; commits still need a
trigger phrase. This supersedes the stricter "including read-only ones" wording in the checkpoint
196/197 entries below. Housekeeping: TERTIARY next DEC corrected to DEC-110; `deps.sql` closing
PRAGMA plus the missing `post-merge-final-design-bom-sweep` deps and index row added. See
checkpoint 198 for full detail.

**Next session:** follow `SESSION_START.md` in full (including Step 2), read checkpoint 198,
resume the pin-map discussion for `usm-template2-template1-unification-review`, then start
`cypher-input-led-independent-rgb-pwm-review`.

### Prior status (as of 2026-10-29 — top-level docs merge sweep complete; old boards retired, checkpoint 197)

`merge-update-top-level-docs` (all 14 file-by-file sub-todos) and `merge-diagrams-review` are both
**done**. `merge-remove-old-boards` is **in progress** (file moves complete; retiring boards
Stator/Reflector/Extension/JTAG_Module moved to `.recycle-bin/`, Actuation_Module moved to
`.copilot/discussions/max-10-fpga-details/` for a possible future redesign; JTAG_Integrity.md
rescued and relocated to Cypher before it could be lost). Two new retrospective DEC entries
(DEC-108, DEC-109) were created to permanently capture decisions that had only ever been recorded
in working discussion documents or an in-document "conflict resolution" log, both of which are now
removed/retired per the current-design-only rule. See checkpoint 197 for full detail.

**Next session:** read checkpoint 197 in full, finish verifying `merge-remove-old-boards` has no
remaining live cross-references, mark it done, then continue down the merge chain
(`merge-consistency-review`/`merge-missing-components`, both gated on the not-yet-started LED/
keyboard PoC — `cypher-input-led-independent-rgb-pwm-review`) or start the PoC first, per the
user's direction.

### Prior status (as of 2026-10-14 — USM/extension diagrams integrated; mini-stack flush/protrude review complete, checkpoint 196)

Both follow-on items from checkpoint 195 are now **done**: `mini-stack-connector-flush-protrude-review`
and `usm-extension-discussion-diagrams-integration`. No known open inconsistencies remain across the
Cypher system, USM, or mini-stack board set. See checkpoint 196 for full detail, including an
important incident note on git misuse (never run git commands without the user's explicit
live-session approval, including read-only ones).

**Next session:** read checkpoint 196 in full, then start `cypher-input-led-independent-rgb-pwm-review`
(LED + keyboard component PoC planning for Cypher-Input/Cypher-Output — analog multi-colour-bank vs.
addressable LED decision).

### Prior status (as of 2026-10-09 — USM redesign implementation complete, checkpoint 195)

**`usm-redesign-implementation` is DONE.** All five boards (User Settings Module, Cypher-Input,
Cypher-Output, Cypher-Plugboard, Cypher) have been rebuilt around the new connector topology,
reviewed/corrected by the user, and cross-checked in two full consistency-review passes (plus a
third pass extending the flush/protruding connector-mating fix to USM, which had been missed in
the first pass). No known open inconsistencies remain across this board set.

**Next session:** read checkpoint 195 in full, confirm git state is clean on `main`, then ask the
user which of the two live follow-on items to tackle: `mini-stack-connector-flush-protrude-review`
(check the mini-stack sub-system for the same male/female mating-convention mismatch already fixed
on the Cypher system + USM) or the LED implementation PoC planning
(`cypher-input-led-independent-rgb-pwm-review`).

### Prior status (as of 2026-10-06 — Cypher-Output/Cypher-Plugboard rebuilt & reviewed, checkpoint 194)

**⏸️ Paused for user availability — start next session by reading checkpoint 194 in full before
doing anything else.**

Cypher-Output and Cypher-Plugboard have both been fully rebuilt (mirroring Cypher-Input's
approach from checkpoint 193) and reviewed/corrected by the user directly. A repo-wide connector
mating-convention error (male/female flush-vs-protruding was backwards) was also found and fixed
across all four Cypher-system `Board_Layout.md` files, and a new placeholder tolerance rule was
added at `Global_Routing_Spec.md §4.1a`.

**Not yet done** (blocks `usm-redesign-implementation` completion): **Cypher** itself still needs
the same rebuild treatment - its own `J5`/`J6` pin maps are still the stale pre-redesign
templates, out of sync with the already-rebuilt Cypher-Input/Cypher-Output. See checkpoint 194
"Not Yet Done" section for the exact scope.

**Next session must start with:** re-read checkpoint 194 in full, confirm git state is clean on
`main`, then redo Cypher itself (the last board blocking `usm-redesign-implementation`), one file
at a time, diff-checked before moving to the next.

### Prior status (as of 2026-09-23 — USM/Cypher-Input rebuilt & reviewed, checkpoint 193)

**⏸️ Paused for a token-limit reset — start next session by reading checkpoint 193 in full before
doing anything else.**

Following the checkpoint-192 revert, the User Settings Module and Cypher-Input have both been
fully rebuilt by hand (no background agents) and reviewed/corrected by the user directly:

- **USM** (`Design_Spec.md`/`Board_Layout.md`): role as HID colour/audio/JTAG-I2C spine; **4**
  colour styles (not 3 — corrected mid-session, DEC-107); two connector templates, now named by
  function only ("Cypher Left Pair Template" lives on Cypher, "Hub Connector Template" and
  "HID-Facing Connector Template" live on USM — no more bare "Template 1/2/3").
- **Cypher-Input** (`Design_Spec.md`, `Board_Layout.md`, 3 variant files): RefDes renumbered,
  connector pin maps de-duplicated (ownership pointers only), USM 4-colour-style signal repointing,
  `ENC_ACTIVE` propagation-delay note, 64-Char variant's LED behaviour corrected (Shift = global
  state, not per-key).

Checkpoint 193 documents the full detail plus a **"Recurring review issues" checklist** — 7
issue classes the user caught repeatedly across both boards (historical wording, cross-board
assertions, bare numeric template names, duplicated connector tables, indirect FR/DR
cross-refs, passthrough-direction logic errors, falsely-resolved open items). **Actively check
for all 7 before presenting Cypher-Output/Cypher-Plugboard/Cypher for review next session**, to
save review cycles.

**Not yet done** (blocks `usm-redesign-implementation` completion): Cypher-Output,
Cypher-Plugboard, and Cypher still need the same rebuild treatment Cypher-Input just got — see
checkpoint 193 "Not Yet Done" section for the exact per-board scope.

**Next session must start with:** re-read checkpoint 193 in full, confirm git state is clean on
`main`, then redo Cypher-Output next (mirroring Cypher-Input's approach), one file at a time,
diff-checked before moving to the next.

### Prior status (as of 2026-09-18 — USM redesign connectors finalised, checkpoint 192)

**⚠️ Session paused mid-implementation for a clean weekend handoff — start next session by reading
checkpoint 192 in full before doing anything else.**

The User Settings Module (USM) redesign's connector-level and role-level decisions are now fully
settled (three shared connector pin-map templates finalised pin-by-pin with the user; USM's new
role as HID colour/brightness/audio + JTAG/I2C spine; Cypher-Plugboard reduced to a purely
mechanical connector board). `Cypher-Input/Design_Spec.md`, `Board_Layout.md`, and
`Cypher_Input_64_Char_Design.md` are correctly updated and verified.

**However:** a background agent's implementation pass across the other 4 boards
(`Cypher-Output`, `Cypher-Plugboard`, `Cypher`, `User_Settings_Module` — Design_Spec.md +
Board_Layout.md each) was destructive — it discarded large amounts of legitimate pre-existing
content on top of the intended edits (confirmed via `git diff --stat`: net 883 insertions / 2221
deletions across those 8 files). The user is handling the git-level revert/keep decision
themselves before next session resumes. **Do not assume any of those 8 files are in a good state
without checking `git status`/`git diff --stat` first.** See checkpoint 192 for the full
per-file table and the exact next steps.

**Next session must start with:** confirm what the user decided for the flagged files, then
redo any still-needed changes file-by-file with the same careful, diff-checked-before-moving-on
approach used to fix `Cypher-Input` (not another single large background-agent pass).

Once the connector/role implementation across all 5 boards is confirmed correct and complete, the
user's stated next step is to move on to planning small test boards for the LED
implementation PoC (`cypher-input-led-independent-rgb-pwm-review` — analog RGB drive vs.
addressable LEDs, still an open decision).

### Prior status (as of 2026-09-11 — FT232H 3.3V VREGIN complete, checkpoint 191)

`jdb-ft232h-3v3-vregin` is now **done**. Investigation found the todo's referenced part number
(`FT232HPQ-TRAY`) was actually FTDI's unrelated "HP" USB Type-C/Power-Delivery chip family, not a
Rev C variant of the plain FT232H — no part substitution needed. The already-specified
`FT232HL-REEL` already supports 3.0–3.6V `VREGIN` on Rev C silicon (current production stock by
default). Implementing this also surfaced and fixed a genuine pre-existing defect: Cypher's
`5V_USB` net was a phantom/stale leftover from the pre-merge JTAG Daughterboard architecture,
never actually present on the current post-DEC-098 dock. DEC-102 created — see checkpoint 191 for
full detail.

Files changed this session:

- `Cypher/Design_Spec.md §5` — `VREGIN` + `VCCD` (pin 39, now an explicit trace) moved to
  `3V3_ENIG`; `5V_USB` net and its entry filter (`C27`) removed entirely; FR-CYP-01/DR-CYP-08
  updated; new DR-CYP-11 added.
- `Power_Budgets.md` — FT232H's full 100 mA consolidated onto `3V3_ENIG` (was split
  10 mA `3V3_ENIG` / 100 mA `5V_MAIN` via the retired `5V_USB` net). `3V3_ENIG` typical total
  2,193 mA → 2,283 mA (headroom 27% → 24%); `5V_MAIN` total 10.79 A → 10.69 A (utilisation
  89.9% → 89.1%).
- New DEC-102 + `Design_Log/index.md` and `directives/tertiary.md` DEC counter updated (now 103).
- **Review follow-up (same "current design only" violation class as prior sessions):** removed
  several more contrastive/historical sentences the user caught across `Cypher/Design_Spec.md`
  and `Power_Budgets.md` (e.g. "becomes an input... not self-generated as it would be in 5V mode",
  "no 5V rail required" inside a table already scoped to 3V3_ENIG, an "Updated 2026-09-11:
  moved off 5V_MAIN..." narrative note) — all rewritten to state only the current design fact,
  pointing to `Document History`/DEC citations for the change trail instead of narrating it inline.

**⏭️ Next session — start here:** the user has requested a **User Settings Module review** before
continuing to the LED/PWM task — they have changes in mind that may impact Cypher, Cypher-Input,
and Cypher-Output. This has not yet started. Once that's scoped and resolved, resume the
confirmed next-task order below.

Confirmed next-task order:

1. **User Settings Module review** (new, not yet started) — user-driven changes that may impact
   Cypher/Cypher-Input/Cypher-Output; scope not yet defined.
2. `cypher-input-led-independent-rgb-pwm-review` — independent per-channel RGB PWM + LED part
   reconsideration; feeds directly into the user's planned Mock Keyboard test rig.
3. `cpld-production-replacement` — MAX10 FPGA discussion (`max-10-fpga-details`,
   `rp2040-discussion`); likely mechanical implications for Rotor boards.
4. `footprint-requests-pending` — scheduled alongside the final BOM sweep, not standalone.
5. `system-assembly-harnesses` and `system-config-variants-diagrams` — deferred until the above
   list is complete.

Also still queued (not yet scheduled): `design-docs-current-only-sweep` — a repo-wide sweep for
historical/rationale wording that shouldn't be in "current design only" docs (previously only
covered Cypher + Stack-* boards; see the todo for the specific patterns to search for).

### Prior session recap (2026-09-04 through 2026-09-11, checkpoint 190 — Controller/Cypher dock rework reviewed & approved; v2.0 items re-prioritised)

`merge-ctl-dock-usb-allocation` and `merge-update-ctl-board` are **done and user-reviewed**
(review completed 2026-09-11). The 2026-09-04 Controller/Cypher dock rework (split power-only
Molex `J4` / signal-only Samtec `J5` dock, JM/AM retirement from the Controller, 6-bank CM5 I²C
architecture, PWM/GPCLK test pads on Cypher — DEC-098/099/100) is now closed out. Since the
review, three small follow-up corrections were made (all reviewed inline, no new DEC needed):

1. Removed two more leftover historical/contrastive sentences the user caught in
   `Controller/Design_Spec.md` (an "entirely native to the Cypher Board" JTAG-removal explainer on
   FR-CTL-04, and four "Relocated from GPIO X..." notes in the GPIO mapping table) — same
   "current design only" rule as `document-rules.md`, just missed in the original pass.
2. Fixed a board-boundary violation: `Cypher/Design_Spec.md §7` and `Power_Module/Design_Spec.md
   §3` each referenced the *other* board's INA219 by name, despite the two boards having no
   direct connection — removed both cross-references (system-wide view belongs only in
   `Controller/Design_Spec.md` and `Power_Budgets.md`).
3. **DEC-101 created:** Cypher Board's INA219 (`U2`) I²C address changed `0x45` → `0x40`, matching
   the Power Module's `U10` default address — safe since the two devices are on independent I²C
   buses (`I2C0`/`I2C1`), and simplifies both hardware (no address-strap components) and future
   monitoring software (identical driver code, only the bus differs).
4. Found and fixed a genuine pre-existing gap while investigating (3): `Power_Budgets.md`'s
   3V3_ENIG Allocation Table never budgeted Stack-Input's native STM32G071K8T3TR MCU current draw
   at all (pre-dates this session). Added a 30 mA (6× 5 mA) placeholder line, sourced from the
   local `stm32g071.md` datasheet's Run-mode `IDD` table; flagged as unverified pending firmware
   clock config and the still-TBD solenoid driver circuit. Typical total 2,163 mA → 2,193 mA.
   Confirmed `U1` is already `STM32G071K8T3TR` (64KB flash) — not a placeholder part; noted
   `STM32G071KBT3TR` (128KB) as a fallback only if 64KB proves insufficient once firmware exists.
5. Logged all of the above pre-existing "known stale" documentation items (old `0x45`/"Stator"
   INA219 references scattered across `Boards_Overview.md`, `Electrical_Design.md`,
   `Software/Linux_OS/Power_Management.md`, `Software/GUI_App/Design_Spec.md`, and a dashboard
   wireframe) into `merge-update-top-level-docs.md`'s notes, and the `U1` part/BOM follow-up into
   `post-merge-final-design-bom-sweep.md`'s notes — both to be actioned at their existing scheduled
   passes, not now.

**Todo re-prioritisation (user, 2026-09-11):** of the five previously-blocked "v2.0" items, two
were unblocked:

- `cpld-production-replacement` — unblocked, tied to the `max-10-fpga-details` and (partially)
  `rp2040-discussion` discussion threads already in `.copilot/discussions/`.
- `jdb-ft232h-3v3-vregin` — unblocked at the time (subsequently completed — see "Current Status"
  above), the Rev C FT232H part is now available/sourced.
- `display-addon-board`, `display-aperture`, `ctl-t1-coilcraft-v2-review` remain correctly
  deferred to v2.0 — no change.

`cypher-input-led-independent-rgb-pwm-review` had its `merge-final-review` dependency **removed**
(was gating it on the full design-merge sign-off) so it can be picked up after
`jdb-ft232h-3v3-vregin` — the user wants its outcome to guide a physical Mock Keyboard test rig
for the Cypher-Input board (component validation + power-draw probing) before the final
Cypher-Input design is locked in, and is not confident in the currently-selected RGB LED part
(SK6812MINI-E candidate, see `merge-missing-components.md`) either. `footprint-requests-pending`
is rescheduled (note only, no dependency change) to run alongside
`post-merge-final-design-bom-sweep` rather than standalone.

See checkpoint 190 for the full detailed writeup of everything summarised above.

### Prior session recap (2026-09-04, checkpoint 190 detail — Controller/Cypher dock rework implemented, pending review at the time)

`merge-ctl-dock-usb-allocation` and `merge-update-ctl-board` were implemented but not yet reviewed
at the end of this session. This session split the Controller↔Cypher dock into a power-only Molex
connector (`J4`) and a signal-only Samtec connector (`J5`), fully reallocating the old Stator dock
to the Cypher Board; retired the JM (`J12`) and AM (`J11`) docks from the Controller entirely (both
functions already native elsewhere — JTAG bridge on Cypher, solenoid MCU on Stack-Input); and
introduced a 6-bank CM5 I²C architecture (`I2C0` PM-dedicated, `I2C1` active Cypher-peripherals,
`I2C2`/`I2C3`/`I2C4`/`I2C6` reserved for a future Rotor-Cypher-Software-Updates discussion), plus
reserved PWM/GPCLK channels routed to bare test pads on Cypher. Full FR/DR/BOM renumbering applied
to the Controller (no gaps, per project convention). DEC-098, DEC-099, DEC-100 created.

Files changed this session:

- `Controller/Design_Spec.md` and `Board_Layout.md` — JM/AM sections removed; FR/DR fully
  renumbered; `J4`/`J5` redefined; GPIO/I²C matrix rebuilt; MIPI1 routing; PWM/GPCLK reservation.
- `Cypher/Design_Spec.md` and `Board_Layout.md` — `J1`/`J2` redefined to match; stale
  Stator-copied JTAG cluster removed from `J2`; new `TP1`-`TP12` test pads.
- `Power_Module/Design_Spec.md` — `I2C-1` → `I2C0` renamed where it's PM's own bus.
- `Power_Budgets.md` — servo/solenoid rail line relocated (not removed) to reflect its native
  Stack-Input attachment via Cypher's `J4`; total unchanged at 10.79 A / 89.9%. (Note: an earlier
  pass in this same session incorrectly deleted this line entirely — caught and corrected before
  session end; see DEC-100's Impact section, corrected in-place since it was not yet reviewed.)
- `Global_Routing_Spec.md`, `PoE_Power_Analysis.md` — stale `DR-CTL-NN` cross-references fixed.
- New DEC-098 (dock split), DEC-099 (I²C banks/MIPI swap/PWM-GPCLK), DEC-100 (JM/AM retirement) +
  `Design_Log/index.md` and `directives/tertiary.md` DEC counter updated.
- **New directive added:** `.copilot/directives/tertiary.md` now requires asking the user whether
  a DEC written earlier in the same still-open task is already approved/sealed before deciding
  in-place-edit vs. new-amending-DEC.

**Known discovered issues, deferred (not fixed this session, by user direction):**

- `Boards_Overview.md` and `System_Architecture.md` are broadly stale (still describe the
  pre-merge Stator/Reflector/JM/AM/Extension architecture). User confirmed: leave until all
  discussions are merged and the full design has had at least one complete review — full rewrite
  expected at that point (`merge-update-top-level-docs` todo, already existed).
- `Consolidated_BOM.md` is similarly stale. User confirmed: leave until all components/datasheets/
  KiCAD footprints are located and verified at the end (`post-merge-final-design-bom-sweep` todo,
  already existed).

### Prior session recap (2026-09-03, checkpoint 189 — ACTUATE_REQUEST signal path complete)

`merge-cypher-board-j3j6-pinouts` and `merge-actuate-request-routing` are now **done**
(checkpoint 189). This session closed out Cypher's last two unresolved connectors (`J3`/`J4`),
then traced the resulting `ACTUATE_REQUEST_IN_N`/`OUT_N` signal through every board in the Rotor
Mini-Stack chain, fixing real gaps found at each stop. DEC-090 through DEC-097 created. See
`.copilot/checkpoints/189-cypher-j3j4-complete-actuate-request-path-defined-connector-ownership-fixed.md`
for full detail.

**User did a final manual review of this whole change set**, then confirmed the task order that
was carried out at the start of the following session (see "Current Status" above):

1. User's manual review of this session's change set.
2. **Controller board updates** — `merge-ctl-dock-usb-allocation` → `merge-update-ctl-board`:
   define USB D+/D- on Cypher's `J1` dock; remove JM (`J12`) and AM (`J11`) from Controller (user
   believes no JTAG traces should remain on Controller now that JM is native to Cypher — needs
   verifying against the actual schematic); add a Cypher-facing dock connector (old Stator dock
   `J4`/`J5` are being reallocated to serve this role, since Cypher is the Stator's electronic
   replacement); retarget Link-Beta from Stator to Cypher.
3. `jdb-ft232h-3v3-vregin` — quick fix, native to Cypher's JTAG bridge section.
4. `cpld-production-replacement` — MAX10 FPGA discussion; likely mechanical implications for
   Rotor boards.
5. `footprint-requests-pending` — review/resolve outstanding footprints.
6. `cypher-input-led-independent-rgb-pwm-review` — pending user's own test board results for
   switches/LED components.
7. `system-assembly-harnesses` and `system-config-variants-diagrams` — deferred until the above
   list is complete.

Also queued (not in the above sequence yet): `design-docs-current-only-sweep` — a repo-wide sweep
for historical/rationale wording that shouldn't be in "current design only" docs (this session's
sweep only covered Cypher + Stack-* boards; see the todo for the specific patterns to search for).

### Prior session recap (2026-08-19, checkpoint 188 — Cypher-Plugboard complete)

`merge-create-plugboard` is **done** (checkpoint 188). This session created the full
Cypher-Plugboard Board design (5 files: `Design_Spec.md`, `Board_Layout.md`, and 3 variant files
under `design/Electronics/Cypher-Plugboard/` - renamed from the originally-planned "Plugboard
Board" for file-explorer grouping with the rest of the Cypher family), then fixed two rounds of
real issues surfaced during review:

1. **Board created:** electrical scope mirrors Stack-Blanking (pure JTAG-spoke terminator, R1-R3
   10 kOhm on TCK/TMS/`CPLD_RESET_N`, no plugboard-signal-specific pins per DEC-088). Jack field:
   64-Character (7 rows, 64 positions/128 jacks, `J3`-`J130` - digits row + 3 uppercase rows +
   3 lowercase rows, `+`/`/` appended to even out the short rows to a symmetrical 9/9/9 each),
   26-Char Classic (3 rows, 26 positions/52 jacks, natural 9/9/8 split), 10-Numeric (2 rows, 10
   positions/20 jacks, 5/5 split). Each "plug" = 2 jack sockets (one per plugboard pass) placed
   side-by-side horizontally, not stacked.
2. **`TTD_HID_IN`/`TTD_HID_PASS`/`TTD_HID_OUT` confirmed NC** (no termination needed) - each HID
   board already has its own local TDI pull-up via the generic Encoder Module's R3
   (`Encoder_Module/Design_Spec.md §5`), and the system always requires both a Cypher-Input and a
   Cypher-Output board connected (no valid single-HID-board configuration).
3. **Jack socket sourced:** Switchcraft 12A ("E12A"), DigiKey `SC1089-ND`, Mouser `502-12A`, no
   JLCPCB PN (manually assembled). Datasheet: `design/Datasheets/Switchcraft-12A-datasheet.pdf`.
4. **Major mechanical correction:** the PCB is a **thin connector strip along the top edge only**
   (`J1`/`J2`/R1-R3, identical across all variants) - the entire jack field mounts to a **separate
   machined metal enclosure**, not the PCB, with every jack's threaded bushing bonding directly to
   that enclosure. This keeps the whole external jack field on a continuous `GND_CHASSIS` network,
   still dissipating through the single `GND_CHASSIS`-to-GND bond on the Power Module only.
   Character labels are engraved/printed on the enclosure, not PCB silkscreen. Enclosure sized per
   variant (scales with row count); PCB strip identical regardless of variant.
5. **`merge-cypher-board-j3j6-pinouts` status update:** confirmed the J5/J6 portion is now fully
   resolved (both 50-pin allocated, including the `TTD_HID_*` rename and Cypher-Output I2C
   passthrough fix) - remaining scope is **J3/J4 only** (still 26/24 of 50 contacts defined).

See `.copilot/checkpoints/188-cypher-plugboard-complete.md` for full detail.

`merge-create-cypher-output` is **done** (checkpoint 187). That session closed out the remaining
review of the Cypher-Output draft (checkpoint 186) and fixed several real issues surfaced during
that review:

1. **Fixed a real `5V_MAIN` power bug:** `Cypher-Output/Design_Spec.md §6` incorrectly claimed
   `5V_MAIN` was unconsumed/passthrough-only, but no anode-side LED drive circuit existed anywhere
   in the doc. Designed and added the missing circuit - colour-bank P-MOSFETs (U1-U3, sourced from
   local `5V_MAIN`, gated by received `RED/GREEN/BLUE_DRIVE_N`), a shared brightness termination
   switch (U4, BSS138), and a new `5V_MAIN` entry decoupling bank (C6-C10). Real worst case is only
   **30mA** (not ~1.2A) since only one lens is ever lit at a time. `Power_Budgets.md` updated:
   5V_MAIN total 10.76A → **10.79A** (89.9% of the LMQ61460-Q1's 12.0A capacity).
2. **Fixed a cross-board documentation bug:** `Cypher-Input/Design_Spec.md` incorrectly asserted
   that Cypher-Output has its own I2C GPIO expander needing an address from the reserved
   `0x39-0x3E` block - Cypher-Output actually has no I2C bus connection at all. Removed the
   Cypher-Output-internals claim from Cypher-Input's spec; cleaned up stale "future Cypher-Output
   board" wording throughout.
3. **LED power-reduction options captured in `merge-missing-components.md`:** row/column
   scanning, higher-efficacy parts, capped brightness, dedicated regulator, addressable-LED
   software control. User is leaning toward **SK6812MINI-E + row/column scanning**. Added a
   **PoC test board** step (current-probe hooks + real Kailh sockets/keyswitches for full
   mechanical+LED validation) before committing to this direction.
4. **Renamed the ambiguous `TTD` signal group** on the Cypher HID interconnect (`Cypher/
   Board_Layout.md §4` `J6`; Cypher-Input's & Cypher-Output's `J5`/`J7`) to `TTD_HID_IN`
   (Cypher Board → Cypher-Input's real TDI), `TTD_HID_PASS` (Cypher-Input's real TDO →
   Cypher-Output's real TDI), and `TTD_HID_OUT` (Cypher-Output's real TDO → back to the Cypher
   Board). This also fixed a genuine pre-existing wiring bug: Cypher-Output's original wiring
   table had been copy-pasted identically from Cypher-Input's, which would not form a valid
   serial JTAG chain. The unrelated system-wide `TTD`/`TTD_RETURN` naming elsewhere (main rotor
   chain) was left untouched.
5. **Fixed a missing I2C passthrough:** pins 27/28 (`I2C_SDA`/`I2C_SCL`) on Cypher-Output's
   `J5`/`J7` had been incorrectly marked `GND` instead of a passthrough - restored so
   Cypher-Input's I2C bus can still reach the Cypher Board when Cypher-Output sits closest to it.

See `.copilot/checkpoints/187-cypher-output-complete-ttd-rename-i2c-passthrough-fixed.md` for full
detail.

1. **`BOARD_ROLE_ID` architecture redesign (DEC-089):** widened from a 3-bit enumerated index to
   a 4-bit capability bitmask (bit0=Characters, bit1=Numbers, bit2=Special, bit3=Custom) with an
   `AND`-based compatibility rule on the Cypher Board's CPLD comparator. CPLD pin budget was freed
   by replacing the old `CFG_REFMAP[5:0]` parallel bus (removed from User Settings Module Bank 2)
   with a JTAG-based UFM write for reflector-map selection. `BOARD_ROLE_ID` migrated from the
   Cypher Board's `J6` to `J5` (which has spare pin budget).
2. **Cypher-Output Board design created** (`design/Electronics/Cypher-Output/` - all 5 files:
   common Design_Spec.md/Board_Layout.md + 3 variant files, mirroring Cypher-Input's structure).
   Key architecture: ENC module in `LBD_DEC` role decodes to a one-hot `plain-bits` lens-select
   output; per-position discrete N-channel MOSFETs (2N7002K) gate each lens; no local colour/
   brightness generation (broadcast received from Cypher-Input); the 64-Character variant carries
   a custom-support SPDT switch (SW1) toggling `BOARD_ROLE_ID_OUT[3]`.

See `.copilot/checkpoints/186-cypher-output-drafted-power-budget-fixes.md` and
`.copilot/checkpoints/187-cypher-output-complete-ttd-rename-i2c-passthrough-fixed.md` for full
detail.

### Completed merge sub-tasks

| Sub-task | Result |
| --- | --- |
| `merge-grs-6layer-stackup` | GRS §2.3.4 added (PCBWay 6-layer; Cypher Board) |
| `merge-create-cypher-board` | `design/Electronics/Cypher/` created (Design_Spec + Board_Layout) |
| `merge-create-stack-input` | `design/Electronics/Stack-Input/` created (Design_Spec + Board_Layout) |
| `merge-create-stack-output` | `design/Electronics/Stack-Output/` created (Design_Spec + Board_Layout) |
| `merge-create-stack-blanking` | `design/Electronics/Stack-Blanking/` created (Design_Spec + Board_Layout) |
| `merge-create-stack-interposer` | `design/Electronics/Stack-Interposer/` created (Design_Spec + Board_Layout) |
| `merge-create-cypher-input` | `design/Electronics/Cypher-Input/` complete; 3 variants (Classic/64-Char/10-Numeric); DEC-086/087/088 applied |
| `merge-create-cypher-output` | `design/Electronics/Cypher-Output/` complete; 3 variants (Classic/64-Char/10-Numeric); checkpoints 186-187 |
| `merge-create-plugboard` | `design/Electronics/Cypher-Plugboard/` complete; 3 variants (64-Char/26-Char/10-Numeric); checkpoint 188 |

### Current merge focus

**Done: `merge-create-cypher-input`** — keyboard input panel board (checkpoint 185, DEC-088).

**Done: `merge-create-cypher-output`** — lightboard output panel board (checkpoints 186-187).
All 5 board files complete (common Design_Spec.md/Board_Layout.md + 3 variant files). Actual
architecture differs from the original planning todo, which is now archived to
`.recycle-bin/merge-create-cypher-output.md` (stale relative to the final design - see checkpoints
186/187 for the authoritative summary):

- **No I2C GPIO expander at all** on this board - `BOARD_ROLE_ID_OUT[3:0]` is a pure hardwired
  strap, and there is no other I2C-worthy function on this board (no keys to read, no local
  colour config to drive). Pins 27/28 on `J5`/`J7` are a passthrough (not GND) so Cypher-Input's
  I2C bus can still reach the Cypher Board.
- **Per-position discrete N-channel MOSFETs (2N7002K, Q1-Qxx)**, not a shared 3-MOSFET-per-colour-
  channel topology like Cypher-Input - each lens position needs individual one-hot addressing
  from the ENC module's `LBD_DEC` decode output, whereas Cypher-Input lights its entire key bank
  simultaneously with one shared colour.
- **Local colour-bank/brightness switching hardware (U1-U4) added** to actually consume the
  local `5V_MAIN` entry for the LED bank's anode-side current (checkpoint 187 fix) - real
  worst case is 30mA (not ~1.2A), since only one lens is ever lit at a time.
- `BOARD_ROLE_ID_OUT[3:0]` values: 26-Char Classic=`0b0001`, 10-Numeric=`0b0010`, 64-Character=
  `0b0111` (default) / `0b1111` (custom-support enabled via SW1, a panel-mount SPDT switch unique
  to this variant).
- 64-Character variant is **40 lens positions** (not 42) - Shift/Space/Enter have no lens.

**Done: `merge-create-plugboard`** — Cypher-Plugboard Board, the HID-chain termination + jack
field board (checkpoint 188). Renamed from "Plugboard Board" to "Cypher-Plugboard" for
file-explorer grouping; old planning todo archived to `.recycle-bin/merge-create-plugboard.md`:

- Pure JTAG-spoke terminator (R1-R3, mirrors Stack-Blanking), no plugboard-signal-specific pins
  per DEC-088; `TTD_HID_*` and LED broadcast/`BOARD_ROLE_ID` signals all NC (confirmed correct -
  local pull-ups already exist on each HID board's own Encoder Module, and both HID boards are
  always required).
- **PCB is a thin connector strip along the top edge only** (`J1`/`J2`/R1-R3, identical across
  all variants) - the entire jack field mounts to a **separate machined metal enclosure**, not
  the PCB, with every jack's threaded bushing bonding directly to that enclosure to keep the
  external jack field on the system's `GND_CHASSIS` network (still single-bonded at the Power
  Module only). Character labels are engraved/printed on the enclosure, not PCB silkscreen.
- Jack socket confirmed: Switchcraft 12A, DigiKey `SC1089-ND`, Mouser `502-12A`, no JLCPCB PN
  (manually assembled).
- 64-Character: 7 rows/64 positions/128 jacks; 26-Char Classic: 3 rows/26 positions/52 jacks;
  10-Numeric: 2 rows/10 positions/20 jacks. Each "plug" = 2 jack sockets side-by-side
  horizontally (one per plugboard pass), not stacked.

Next up:

- `merge-cypher-board-j3j6-pinouts` — **J5/J6 portion now resolved** (this session confirmed both
  fully 50-pin allocated, including the `TTD_HID_*` rename and Cypher-Output I2C passthrough fix).
  **Remaining scope is J3/J4 only** (still 26/24 of 50 contacts defined on the main rotor-stack
  connectors) - see `.copilot/todos/merge-cypher-board-j3j6-pinouts.md`.
- `merge-ctl-dock-usb-allocation` → `merge-update-ctl-board`

## Board Design Status

| Board | Status | Notes |
| --- | --- | --- |
| Power Module (PM) | In Review | All P10 findings closed |
| Controller Board (CTL) | In Review | T1 decision complete (DEC-067); all P10 closed; JM/AM removal implemented 2026-09-04 (`merge-update-ctl-board`, DEC-098/099/100), user-reviewed and approved 2026-09-11 (checkpoint 190) |
| Stator | **Retired** | Circuits migrated to Cypher Board; removed from `design/Electronics/` (checkpoint 197) |
| Rotor (26-char) | In Review | All P10 findings closed |
| Rotor (64-char) | In Review | All P10 findings closed |
| Reflector | **Retired** | Circuits migrated to Cypher Board; removed from `design/Electronics/` (checkpoint 197) |
| Extension Board (EXT) | **Retired** | Circuits split into Stack-Input + Stack-Output; removed from `design/Electronics/` (checkpoint 197) |
| JTAG Module (JM) | **Retired** | Circuits migrated to Cypher Board; Controller-side dock removed 2026-09-04 (DEC-100); removed from `design/Electronics/` (checkpoint 197) |
| User Settings Module (USM) | In Review | All P10 findings closed; redesigned as HID colour/audio hub and JTAG/I2C spine (DEC-103/104/105/107, checkpoints 192-195), now hosting the HID assembly's JTAG `R1`-`R3` termination |
| Actuation Module (AM) | **Retired** | Circuits migrated native to Stack-Input Board; Controller-side host dock removed 2026-09-04 (DEC-100); removed from `design/Electronics/` (checkpoint 197) |
| **Cypher Board** | **In Review** | Created 2026-07-05; consolidates STA + REF + JM; J5/J6 HID interconnect redesigned 2026-08-09 (4-connector architecture, shared board-agnostic template); J1/J2 Controller dock split into power-only Molex/signal-only Samtec 2026-09-04 (DEC-098), TP1-TP12 PWM/GPCLK test pads added; FT232H moved to 3.3V VREGIN self-powered operation 2026-09-11, 5V_USB net retired (DEC-102); HID/USM hub connector topology reworked (DEC-103) and board rebuilt for the USM redesign (checkpoint 195) |
| **Stack-Input Board** | **Draft** | Created 2026-07-05; EXT input-side + native solenoid AM |
| **Stack-Output Board** | **Draft** | Created 2026-07-12; J6 updated to SQT-115-01-L-D-RA (from 2BHR-30-VUA); DEC-085 |
| **Stack-Interposer Board** | **Draft** | Created 2026-07-25; TMMH-115-01-L-D-ES J1/J2; SQT-115-01-L-D-RA mating; mirror-corrected routing note |
| **Stack-Blanking Board** | **Draft** | Created 2026-07-12; passive termination; 5× termination resistors |
| **Cypher-Input Board** | **Draft, complete** | Created 2026-08-06; three variants (26-Char Classic, 64-Character, 10-Numeric per DEC-086); JTAG/connector architecture resolved 2026-08-09; common/variant-file restructure + single I2C address per DEC-086 (2026-08-12); LED colour architecture reworked to local RGB circuit per DEC-087 (2026-08-14); Plugboard/5V_MAIN architecture resolved per DEC-088 (2026-08-16); `BOARD_ROLE_ID` widened to 4-bit capability bitmask + J5 migration per DEC-089 (2026-08-16); 5V_MAIN entry decoupling bank added for LED bank load (2026-08-16) - no blocking items remain; RGB LED part still TBD (see `merge-missing-components`); rebuilt for the USM redesign (checkpoint 193); LED drive/part choice open in `cypher-input-led-independent-rgb-pwm-review` |
| **Cypher-Output Board** | **Draft, complete** | Created 2026-08-16 (checkpoint 186); completed 2026-08-17 (checkpoint 187); three variants mirroring Cypher-Input (26-Char Classic, 64-Character, 10-Numeric); per-position discrete MOSFET LED select (no shared-colour-bank topology); local colour-bank/brightness switching hardware (U1-U4) added for the LED bank's `5V_MAIN` anode-side current; no local I2C expander (I2C passthrough restored on `J5`/`J7` pins 27/28); 64-Character variant carries the custom-support switch (SW1); `merge-create-cypher-output` marked done; rebuilt for the USM redesign (checkpoint 194) |
| **Cypher-Plugboard Board** | **Draft, complete** | Created and completed 2026-08-18/19 (checkpoint 188); renamed from "Plugboard Board"; three variants (64-Character: 7 rows/128 jacks, 26-Char Classic: 3 rows/52 jacks, 10-Numeric: 2 rows/20 jacks); pure JTAG-spoke terminator (mirrors Stack-Blanking), no plugboard-signal pins per DEC-088; PCB is a thin connector strip (`J1`/`J2`/R1-R3 only, identical across variants) - jack field mounts to a separate machined metal enclosure, chassis-bonded per-jack; Switchcraft 12A jack confirmed (DigiKey `SC1089-ND`, Mouser `502-12A`, no JLCPCB PN) - `merge-create-plugboard` marked done; later reduced to a mechanical/connector-only board (DEC-106) - USM's `R1`-`R3` now terminate the JTAG lines - and rebuilt (checkpoint 194) |
| **Encoder Module (ENC)** | **In Review** | Renamed from `Electronics/Encoder/`; DF40C BtB interconnect (`J1`-`J3`) replaces legacy IDC ribbon + spade terminals; canonical connector owner for Cypher/Cypher-Input/Cypher-Output ENC mounts (2026-08-13); `encoder-module-pin-agnostic-redesign-review` pending |

## Open Pass-10 Findings (0 remaining — all closed ✅)

All 91 Pass-10 findings are resolved. REF-P10-05 closed: 2BHR-30-VUA uses KiCAD built-in `Connector_IDC:IDC-Header_2x15_P2.54mm_Vertical`.

## Open Workstreams

### Immediate (resume here)

Use checkpoint **205**: resolve `3034TR` and `7499111121A` first, then review the
owner-sourced module status LED. Leave the following broader workstreams queued:

1. **Design Discussion Merge** (`design-discussion-merge` — in_progress)
   - `merge-create-cypher-output` — **done** (checkpoints 186-187).
   - `merge-create-plugboard` — **done** (checkpoint 188), board renamed to Cypher-Plugboard.
   - `merge-cypher-board-j3j6-pinouts` / `merge-actuate-request-routing` — **done** (checkpoint 189).
   - `merge-ctl-dock-usb-allocation` / `merge-update-ctl-board` — **done and user-reviewed**
     (2026-09-11) - see the checkpoint 190 recap above for full detail.
   - `merge-diagrams-review`, `merge-update-top-level-docs` and `merge-remove-old-boards` -
     **done** (checkpoint 197).
   - Remaining (dependency-gated, after `cypher-input-led-independent-rgb-pwm-review`):
     `merge-consistency-review` and `merge-missing-components` -> `todo-clean-up-requirement-details`
     -> `merge-final-review`.
   - Full sequence tracked in `.copilot/todos/design-discussion-merge.md`
2. **Pending pinout work** (`merge-cypher-board-j3j6-pinouts`) — **done** (checkpoint 189, all of
   J3/J4/J5/J6 fully 50-pin allocated).
3. Keep `cpld-production-replacement` deferred until PoC design, manufacture and testing,
   owner selection of the final options, and completion of the current Cypher merge.

### Deferred / Blocked

- `battery-connector-final-review` — blocked: awaiting supplier response
- `display-addon-board`, `display-aperture`, `ctl-t1-coilcraft-v2-review` - blocked (v2.0).
- `cpld-production-replacement` - pending, deliberately deferred until PoC/LED decisions and
  completion of the current Cypher merge. Its former v2.0 designation was removed with approval;
  this does not make it pre-PoC work. `jdb-ft232h-3v3-vregin` is done.

### Process items to review

- **Directive files hold mutable "next value" state** (`tertiary.md` — next DEC number;
  `repo-state.md` — next checkpoint number). Directives should only be written/updated by the
  repository owner; tracked state like this arguably belongs in `plan.md`/`handoff.md` instead,
  since the agent updates it every time a new DEC or checkpoint is created. See `handoff.md`
  "Process item to review" (2026-08-06) for detail. Not changing the directive files without
  explicit instruction.

## Key Design Decisions (recent — 2026-08-16 session)

| Decision | Summary |
| --- | --- |
| DEC-089: `BOARD_ROLE_ID` capability bitmask + J5 migration | Widened `BOARD_ROLE_ID` from a 3-bit enumerated index to a 4-bit capability bitmask (bit0=Characters, bit1=Numbers, bit2=Special, bit3=Custom) with an `AND`-based compatibility comparator; freed CPLD pins by replacing `CFG_REFMAP[5:0]` with a JTAG UFM write; migrated the strap from Cypher Board `J6` to `J5` (spare pin budget); rebuilt the `J5` pin map for 180° rotational symmetry with an equal 8/8/8 `3V3_ENIG`/`5V_MAIN`/GND split |
| DEC-088: Plugboard/5V_MAIN architecture | Plugboard board's electrical role is passive HID-chain termination only (no plugboard signals at all); physical patch jacks mount mechanically-only on it, wired via spade-to-spade harness directly to Cypher Board's own `J20+` spade bank (bottom edge of rear face); `J4`/`J6` left pair gains `5V_MAIN` pins |
| Cypher-Output per-position MOSFET topology (2026-08-16) | Each lens position gated by its own discrete N-channel MOSFET (2N7002K), driven directly by the ENC module's one-hot decoded `plain-bits` output - not a shared-colour-bank topology like Cypher-Input, since only one lens is ever lit at a time; justified against direct CPLD-pin sinking via MAX II drive-strength research (8/16mA rating vs. up to 30mA worst-case per-position load) |
| Cypher-Input LED bank draws from `5V_MAIN` (2026-08-16) | Previously undocumented/unbudgeted; added a `5V_MAIN` entry decoupling bank (DR-CYPI-14a) and a 1.26A worst-case line item to `Power_Budgets.md` (system total 9.50A → 10.76A, 89.7% of 12A capacity) |
| DEC-087: LED colour architecture (2026-08-14) | Colour selection moved entirely off `plain-bits` onto a local RGB circuit (U4 GPIO + mux/Shift-sense on 64-Character variant only); brightness gates a shared cathode-return switch; broadcast to Cypher-Output via left connector pair |
| DEC-086: Cypher-Input restructure (2026-08-12) | Common/variant-file split (mirrors Rotor); 10-Numeric variant added; single shared I2C address (`0x38`), `BOARD_ROLE_ID[2:0]` is the sole variant identifier (superseded by DEC-089's 4-bit widening) |
| Single-sided JLCPCB assembly (2026-08-16) | Only LEDs (+ RV1 on Cypher-Input, + SW1 on Cypher-Output's 64-Character variant) are top-face/hand-soldered; everything else rear-face/automated SMT, per `JLCPCB_Manufacturing.md §3.1`'s single-sided-only constraint |
| 64-Character variant naming (2026-08-16) | Renamed from "64-Char Extended" to "64-Character", matching the Rotor board's "64-Character Variant" convention |

### Prior decisions (2026-08-09 session)

| Decision | Summary |
| --- | --- |
| 4-connector HID board architecture | Cypher-Input/Cypher-Output each carry 4 connectors (2 male top, 2 female bottom, inset from board sides) instead of 1; left pair = power/LED broadcast/reserved 5V_MAIN, right pair = shared JTAG+signal template; lets either board attach to the Cypher Board in either order |
| Revised 37-device JTAG chain order | FT232H → Cypher-Input CPLD (1) → Cypher-Output CPLD (2) → 4x Plugboard Encoder Modules (3-6) → Cypher Board's own U1 CPLD (7) → 30x Rotor CPLDs (8-37) → `TTD_RETURN` → FT232H; all "static" CPLDs precede the "dynamic" Rotor stack; U1 moved from position 1 to 7 |
| `TTD` naming convention enforced | JTAG serial data signal named `TTD` at every hop (matches existing Rotor mini-stack convention); superseded the draft's `JTAG_TDI_FWD`/`JTAG_TDO_RET`/etc. naming |
| Full 50-pin shared connector map resolved | `ENC_DATA[5:0]`, `BOARD_ROLE_ID[2:0]`, `CPLD_RESET_N` (single pin), `ENC_ACTIVE_INPUT_N`, `I2C_SCL`/`I2C_SDA`, plus `TTD`/`TMS`/`TCK` — see `Cypher/Board_Layout.md §4` |
| `BOARD_ROLE_ID[2:0]` encoding | MSB-to-LSB: `000`=64-Char, `001`=26-Char, `010`=10-Numeric, `011`-`111` reserved |

### Prior decisions (2026-08-06 session)

| Decision | Summary |
| --- | --- |
| Cypher-Input: two variants, one document | 26-Char Classic (QWERTZ, 26 letters) and 64-Char Extended (42 keys, base64 RFC 4648) share one circuit topology; dual BOM Qty columns mirror Rotor's ROT-26/ROT-64 pattern |
| I2C board-identification scheme | PCA9534A (not MCP23017 — address space would be exhausted) at a variant-specific address so the system can identify which keyboard is connected; 0x38 = Extended, 0x39 = Classic, 0x3A-0x3E reserved for further variants |
| Sourcing responsibility | Agent may only populate MPN/supplier PNs for parts explicitly given in the source discussion or already approved elsewhere in the system BOM; sourcing genuinely new components is the user's job |

### Prior decisions (2026-07-05 session)

| Decision | Summary |
| --- | --- |
| Cypher Board stackup | 6-layer PCBWay (GRS §2.3.4); JLCPCB not suitable |
| CFG_ROUTE table | 13 valid configurations 0–12; 13–15 reserved; rules embedded in Cypher Design_Spec |
| Actuation | Solenoid replaces servo; dual homing switches (retracted + extended) |
| ACTUATE_REQUEST_N | Separate signal from ENC_ACTIVE_N on stacking connectors |
| Stack-Input J4 power | J4 carries power to ROT 1; no ground-loop restriction (single J1 entry) |

## Library Status

| File | Status |
| --- | --- |
| `SamacSys_Parts.kicad_sym` | CL31B106KBK6PJE + 12 Samtec QSS/QTS symbols present ✅ |
| `SamacSys_Parts.lib` / `.dcm` | CL31B106KBK6PJE present; 12 Samtec symbols appended to `.lib` ✅ |
| `SamacSys_Parts.pretty/` | CL31B106KBK6PJE + 12 Samtec QSS/QTS footprints present ✅ |
| `SamacSys_Parts.mod` | CL31B106KBK6PJE + 12 Samtec QSS/QTS `$MODULE` backports present ✅ |
| `SamacSys_Parts.3dshapes/` | CL31B106KBK6PJE + 12 Samtec STEP models present ✅ |
| `3D_Models/` | CL31B106KBK6PJE + 12 Samtec STEP models present ✅ |
| `src/Electronics/Library/temp/` | Holds `LIB_4960.zip` (Adafruit #4960 SK6812MINI-E KiCad export; gitignored) - import only if the part is formally selected (see `merge-missing-components`) |

## Critical Standing Rules

- **NEVER commit** without "Let's lock this in" or "Save state" from user in live session.
  Read-only git (status/log/diff/show/blame) is fine; any other write or destructive git command
  (including `git config` in any form) needs the user's explicit live-session approval (SECONDARY)
- **Design Log restructured** — `design/Design_Log/` (per-DEC files); next entry = **DEC-110** as `DEC-110_{title}.md` + `index.md` row; NEVER modify existing DEC files; NEVER create as `design/Design_Log.md`
- **PRIMARY DIRECTIVE**: Never modify any MPN/supplier part numbers without explicit user confirmation
- **Last Updated** dates must be updated on every content change; **Version** is user-only
- Move unwanted files to `.recycle-bin/`; never delete permanently
- **OCTONARY**: Seed session DB from `todos/todos.sql` + `todos/deps.sql` as MANDATORY FIRST ACTION
- **review-clean-passes-gate**: when adding a new `review-pass-x`, add it as a dep on the gate
- **Board_Layout.md files are visualisation-only** — no design narrative or spec prose
- **BOM Notes are procurement-only** — no function descriptions, signal names, or design rationale
- **BOM authority**: `Consolidated_BOM.md` = system; board `Design_Spec.md` = board (per DEC-083)

## Next Session Start Point

Follow `.copilot\SESSION_START.md` as usual — the standard startup process (directives + squad
initialisation + global todo seed) is unchanged. For the Enigmatic app work thread, session state
is app-local: **`src\Software\GUI_App\TASK_LOG\TODO.md`** (work queue) +
**`src\Software\GUI_App\TASK_LOG\OWNER_FEEDBACK_2026-12-31.md`** (full feedback detail). Additionally
(additive, not a replacement): recreate the nightly 06:00 UTC check-in schedule — cron `0 6 * * *`;
exact prompt text is in `.copilot\handoff.md` (schedules are session-scoped and do not survive
reboots).
feedback round 2 (regressions A1–A12, styling B1–B3, UX C1–C5, features D1–D5, answers E1–E4).
Headlines: map geography bug (Bletchley seen in sea near Australia — A8, critical), visible
scrollbars everywhere (B3, asked five times), Signal Trace regression (A1), ContentApi app-side
wiring approved (D4) + DEC creation (D5), stray host-process investigation (E4), configuration
workbench vision ADR-first (D3).
Active workstream: **Enigmatic app** on `feature/ai-app-gen` (local commits only, never push),
dispatched via named Squad-roster members. Cadence: **daily 06:00 UTC check-ins** — working app,
all suites green, everything committed by check-in, then PAUSE for owner feedback until the
extension window ends (~2027-01-05). Owner-mandated working model: **per-agent worktrees +
`squad/{agent}-{task}` branches**, agent-owned rebase/conflict resolution, coordinator merges
`--no-ff`.

### Earlier archive and PoC notes (historical)

The old wiring-notes draft `.copilot/todos/merge-create-cypher-output.md` has been archived to
`.recycle-bin/` (the actual implemented architecture differed in several ways from that early
plan - no I2C expander at all; per-position discrete MOSFETs, not a shared 3-MOSFET colour-bank;
`BOARD_ROLE_ID_OUT` values per DEC-089's 4-bit scheme). Checkpoints 186-187 are the authoritative
summary of what was actually built. Likewise, `.copilot/todos/merge-create-plugboard.md` has been
archived to `.recycle-bin/` - checkpoint 188 is the authoritative summary of the Cypher-Plugboard
Board as actually built (thin PCB strip + separate machined metal enclosure for the jack field,
not a single PCB as originally assumed).

After those two: RGB LED part sourcing remains deferred to `merge-missing-components`
(SK6812MINI-E candidate under evaluation, not yet approved; user is leaning toward this part +
row/column scanning to reduce power draw; a PoC test board step with Kailh sockets/keyswitches has
been added to that todo before committing - see checkpoint 187). Mechanical/software sections
remain out of scope until a dedicated overhaul pass after the electronics merge completes.
