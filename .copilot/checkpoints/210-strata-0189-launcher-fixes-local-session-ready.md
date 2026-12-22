# Checkpoint 210 - Strata 0.1.89 adopted with crash workaround; launchers fixed and proven; local session ready

**Recorded:** 2026-12-22
**State:** The local Strata launchers work again. Strata engine 0.1.89 (which arrived by
automatic update and crashed on long prompts) now runs with a crash workaround and is faster than
0.1.84. Launches can no longer download engines by themselves, speed tuning is opt-in, and every
launcher was proven end to end with full Copilot runs and clean shutdowns. The owner can start a
local AI session with the fixed scripts. Two launcher follow-ups are recorded in full in
`.copilot/plan.md`. No design files changed. Nothing is committed (git is owner-only).

## 1. What broke (owner report, morning of 2026-12-22)

The local Strata session (checkpoints 207-209) had updated and consolidated its own launch
scripts. Afterwards both the consolidated and the original launcher failed: Strata's speed tuning
failed, the engine crashed repeatedly, and Copilot received "503 The engine stopped 3 times in
10 minutes". Root causes found in this online session:

- **Strata engine bug, not a launcher setting.** An unpinned `strata launch` had auto-updated the
  Qwen4 engine (`strata-q4-lite`) from 0.1.84 to 0.1.89. On long prompts 0.1.89 auto-enables
  "layer-major pp-pool prefill" for spilled experts and then hits a NULL expert blob and a CUDA
  "illegal memory access". The crash happens with Strata's pure defaults too. The vision
  declaration was NOT the cause (removing it did not help).
- **Launcher bugs**, all fixed and backed up first (see section 2): `param()` blocks bound
  forwarded Copilot arguments positionally; the providers file used an unqualified model ID; the
  cleanup used a non-existent `strata stop` and left the engine running; servers on port 8080 were
  reused without checking what they were; the perf poller could start before its handoff file
  existed; the llama.cpp perf capture read an empty log; the llama.cpp script added wrong YaRN
  rope scaling.

## 2. Launcher changes (all in `.copilot/agent-launchers/`, uncommitted)

Backups (git-ignored `temp/`): `temp/agent-launcher-backup-2026-12-22/` (before any edit today),
`-b` (after the cleanup fix), `-c` (before the tuning change). The owner's original out-of-repo
launchers were only read, never edited.

- **Argument handling:** all launchers parse their own options manually (no `param()` block), so
  Copilot flags such as `--prompt`, `-p`, `-i`, `-s` and `--yolo` pass through untouched. Verified
  in Windows PowerShell 5.1 and PowerShell 7.
- **Consolidated providers file:** model selected as `strata-local/<id>` (Copilot CLI requires the
  provider-qualified ID) and `maxOutputTokens` set.
- **Full shutdown:** both Strata launchers record the whole Strata process tree (supervisor and
  server `python.exe`, `strata.exe`, `strata-vision.exe`, plus console hosts) from the port owner,
  run `strata launch --stop`, wait for every recorded process (PID + start time) and force-stop
  survivors. A run prints e.g. `Strata stopped: 8 process(es) exited (python.exe x2, conhost.exe x4,
  strata-vision.exe x1, strata.exe x1), port 8080 is free.` `launch-strata.ps1 -StopServer` is the
  stop-only mode; the consolidated handoff carries `lifecycle {startedByScript, port, stopScript,
  stopArgs}` and `launch-copilot.ps1` calls it in its `finally` block.
- **Engine-download guard:** when an engine is installed, both Strata launchers pass an empty
  folder (`%TEMP%\strata-launch-no-feed`) as the launch's `--feed`. A launch then cannot download
  or switch engines; Strata runs the installed one. A folder feed is never remembered, so a
  deliberate `strata update` still works. Each launch prints the engine version it will run.
- **Crash workaround:** both Strata launchers pass `--set STRATA_PREFILL_LAYER_MAJOR=0`.
- **Tuning opt-in:** both Strata launchers pass `--tune skip` by default; `-Tune` (also
  `launch-copilot.ps1 -Provider strata -Tune`) runs `--tune quick` (~10 minutes). Strata applies
  any saved tuning result on every start either way. Reason: on 0.1.89 both quick tunes ended
  "busy PC" (measurements too noisy), which saves nothing, so every launch re-tuned for ~10 minutes.
- **Reuse identity:** a server already on the port is reused only if it belongs to the same
  engine (Strata launchers: process named `strata*` or running from `%LOCALAPPDATA%\Strata`;
  llama launcher: `llama-server`). Anything else is named in an error, left running, and the
  launcher exits with code 1.
- **Perf poller ordering** (`launch-strata.ps1`): the handoff is written before the detached
  poller starts, then rewritten with `perf.pollerStarted=true`.
- **llama.cpp:** no rope scaling at any context size (the GGUF declares a native 1,048,576-token
  context; Strata's own fitter agrees). Perf capture now reads `llama-server.log.err`, where current
  `llama-server` builds write everything.
- **Docs:** `agent-launchers/index.md` updated for all of the above (engine notes, guard, tuning,
  reuse rule, verification results, rope note; three old markdownlint errors fixed; lints clean).

## 3. Machine state (outside the repo)

- Strata Control 0.1.90 is active (`strata --version`: `strata 0.2.38 (build 0.1.90)`), installed
  with `strata update --no-engine --yes`. Rollback: move
  `%LOCALAPPDATA%\Strata\components\control\active.json` aside, or set `STRATA_NO_HANDOVER=1`.
- Engine 0.1.89 is in use (newest Windows CUDA engine; unpinned, so only the launch guard stops
  updates). Engine 0.1.84 stays installed as the fallback: `strata components use 0.1.84` (pins it;
  not yet run with the new `STRATA_PREFILL_LAYER_MAJOR=0` flag).
- The Strata model folder's IQ4_XS part 2 (`Qwen4-35B-A3B-UD-IQ4_XS-00002-of-00002.gguf`) is a hard
  link to the `...UD-Q4_K_XL-00002-of-00002.gguf` that Strata downloaded (same content; SHA-256
  checked 2026-12-22), so llama.cpp loads the same files Strata uses with no second download.
- `%TEMP%\strata-launch-no-feed` exists and must stay empty (the launchers re-create it).
- Today's test leftovers are in the repo's `.recycle-bin/` (fake `/health` folders, the stub
  `strata.cmd`, and two draft todo files whose content now lives in `plan.md`).

## 4. Verification (2026-12-22, all passed)

Each run ended with port 8080 free, no Strata or llama processes, and 0 MiB GPU memory in use.

| Test | Result |
| --- | --- |
| Parse check, all 5 launchers, PS 5.1 + 7 | OK; line endings unchanged |
| Consolidated, 0.1.89, tuning on (before opt-in) | Exact reply; 75,552-token prompt read at 2,192.8 tok/s (0.1.84: 1,492.3); no layer-major crash; poller rows written |
| Standalone, 0.1.89, tuning on | Exact reply; 75,517 tokens at 2,169.9 tok/s; 8 processes stopped |
| Engine guard | Strata's feed check time stayed at its pre-test value through every guarded launch |
| llama.cpp | Exact reply; no rope/YaRN flags; prefill 294.2 tok/s, decode 21.8 tok/s logged to `llama-perf.csv` |
| Foreign listener on 8080 | All 3 launchers refused it, exit code 1, foreign server left running |
| `-Tune` plumbing (stub `strata.cmd`) | `--tune skip` by default, `--tune quick` with `-Tune`, both launchers; `-Tune` never leaked to Strata or Copilot |
| Consolidated + standalone, default (no `-Tune`) | No tuning; 97-99 s per single-prompt session end to end; 2,130.5 / 2,122.1 tok/s prompt reads |

## 5. Findings worth keeping

- Strata's "512K is more than the model was trained on (256K). Setup adds rope scaling" launch
  message is stale generic text: the model is natively 1M and Strata correctly adds no rope flags.
- Upstream already tracks the crash: Niko1221/Strata#10724 (root cause: NULL expert blob in
  layer-major prefill, many confirmations including the same UD-IQ4_XS pack) and #10806 (same
  symptom and workaround). Watch item #10821: on macOS, 0.1.89 MTP drafting sometimes ignores the
  user message (not seen here).
- Strata's tuner candidate "keep more of the conversation in graphics memory" (`kv-resident`
  65536) measured +26% then -2.5% decode across the two tunes and read prompts 25-33% slower in
  every run. The earlier "+26% faster" reading in this session was not supported.
- llama.cpp reads prompts about 7x slower than Strata (294 vs ~2,190 tok/s): a session start takes
  ~4.3 minutes on llama.cpp versus ~35 s on Strata.

## 6. Running a local session with the fixed scripts

From the repo root in a VS Code terminal (default agent `squad`, default SESSION_START prompt):

```powershell
.\.copilot\agent-launchers\launch-copilot.ps1 -Provider strata      # consolidated path
.\.copilot\agent-launchers\start-qwen-strata.ps1                    # standalone Strata launcher
.\.copilot\agent-launchers\start-qwen-llama.ps1                     # llama.cpp (slow prefill)
```

Copilot flags pass through (e.g. `--yolo`, `--prompt "..."`). Expect the model ready in ~55 s and
the session-start prompt read in ~35 s. On exit the launcher stops the whole engine.

Rules for a session that is served by this local Strata engine:

- Never restart, stop, re-tune or update Strata from inside it (`strata launch`, `strata update`,
  `strata components use`, `-Tune`, launcher live tests on port 8080): the session's own model would
  die. Launcher live tests, engine A/B tests and the llama.cpp phase-2 tests need an ONLINE session.
- Memory tools are unavailable on a custom provider; follow SESSION_START's fallback (hold
  directives as standing rules). Omit model parameters on spawns (offline rule).
- `deps.sql` stops loading at line 149 (a `;` ends the INSERT early). The owner acknowledged this
  as a temporary in-place state until he re-creates the todo list: do NOT fix it; expect the sql
  tool to report a syntax error for the rest of that file.
- `repo-state.md` still says "Current highest: 198"; that line is stale. List
  `.copilot/checkpoints/` instead (next number after this checkpoint: 211).

## 7. Open items for the next session (priority order, owner-stated in checkpoint 209)

1. Owner review of the consolidated launcher path: the first full local session on these scripts
   is the proof session; record anything that misbehaves.
2. If proven: discuss and apply the online-provider changes (default resume of the owner's online
   session, ID supplied by the owner at apply time and not persisted; default prompt telling the
   online session to review offline progress since its last checkpoint). Then the llama.cpp
   consolidation (phase 2, `launch-llama.ps1`); its live tests need an online session.
3. Research and implement the basalt variant (NVFP4 model; paths in `agent-launchers/index.md`).
4. Re-present the PoC parts sourcing table (12 rows) for the owner's sourcing feedback.
5. Owner's full backlog tree review (todo changes frozen; he plans to re-create the todo list).
6. Capture go-decision and instrument inventory: owner-triggered only, do not push.
7. Launcher follow-ups 1 and 2, recorded in full in `.copilot/plan.md`: (1) owner posts the drafted
   evidence comment on Niko1221/Strata#10724 and the team tracks the fix; (2) the `kv-resident`
   experiment, online session only, evidence currently against a change.

## Settled context (carried forward)

- Library validation baseline: 159/159/136/136, all exit 0; LIBRARY_NOTES current and lint-clean.
- Git is owner-only (SECONDARY); the owner reviews and commits.
- Offline model policy: omit model parameters on all spawns.
- Next DEC entry after DEC-110: DEC-111.
