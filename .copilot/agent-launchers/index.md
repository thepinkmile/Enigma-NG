# Agent Launchers  --  Index

Scripts in this folder start a local LLM inference engine and launch the GitHub Copilot CLI
against it, session-only, from inside a VS Code terminal. Two engines are supported, both serving
the same model family (Qwen4-35B-A3B, UD-IQ4_XS quantization) through an OpenAI-compatible
`/v1` endpoint on port 8080:

| Script | Engine | What it launches |
| :--- | :--- | :--- |
| `start-qwen-llama.ps1` | llama.cpp (`llama-server.exe`) | Raw `llama-server` with hand-tuned flags |
| `start-qwen-strata.ps1` | Strata Terminal (`strata` CLI) | `strata launch`, which downloads/selects the engine and serves the model |

All launcher scripts parse their arguments manually and deliberately have NO `param()` block: a
`param()` block makes PowerShell bind forwarded Copilot values (for example the text after
`--prompt`, or `--yolo`) positionally to the first declared parameter. Each script recognises only
its own exact option names (`-Name value` or `-Name:value`); everything else (Copilot CLI flags
such as `-i`, `-p`/`--prompt`, `-s`, `-C` and `--yolo`) is forwarded to `copilot` verbatim. Option
names deliberately avoid the `i`/`p`/`s`/`c` prefixes so they never shadow a Copilot flag.

Related file: `performance-log.md` in this folder records measured tokens/sec per session so
configuration changes can be compared against actual effects. Both launchers capture performance
automatically: samples/aggregates land in git-ignored `<repo>\temp\agent-launcher-perf\` CSVs
(`llama-perf.csv`, `strata-perf.csv`); folding a session into the log stays manual (owner reviews
each entry).

---

## Consolidated launchers (launch-copilot.ps1) -- IN PROGRESS, phase 1 complete

Owner-approved consolidation (design review approved 2026-12-21): one main script with a
`--provider`-style `-Provider` parameter, deferring to provider-specific scripts that own the
server lifecycle and emit a JSON handoff file; the main script writes a per-PID providers config
and launches copilot identically for every provider.

| Script | Role |
| :--- | :--- |
| `launch-copilot.ps1` | Main launcher. `-Provider online\|strata\|llamacpp\|basalt`. Owns: copilot arg assembly (agent/resume/default prompt), providers-config writer (adds `maxOutputTokens`; selects the model by its provider-qualified ID, e.g. `--model strata-local/qwen4-35b-a3b-ud-iq4_xs`, which Copilot CLI requires for providers-file models), session env vars (incl. `COPILOT_PROVIDER_VISION`), stale per-PID temp sweep (>1 day), online branch (no config, explicit unset of `COPILOT_PROVIDERS_CONFIG`), post-session cleanup (env, handoff/config files, and -- only when the provider started the server -- `& lifecycle.stopScript @lifecycle.stopArgs` from the handoff). `-SkipCopilotLaunch` debug switch prints the command without launching. **Online resume prompt (owner decision 2026-12-22):** with `-Provider online -SessionId <id>`, copilot gets `--resume=<id>` AND the startup default prompt in a variant that adds one callout -- review the offline progress recorded since the latest checkpoint. The ID is supplied at run time and never persisted; local providers keep the old behaviour (no startup prompt on resume). |
| `launch-basalt.ps1` | Basalt provider script: `basalt doctor` machine check (skippable with `-SkipDoctor`), start-or-reuse (reuses only a Basalt-owned listener; any other process on the port is named and the script exits 1), readiness wait via `/health` with `--health-loading 503` (200 means loaded; up to ~15 min for the 34 GB NVFP4 pack), model-ID read-back from `/v1/models`, JSON handoff in the same schema as `launch-strata.ps1` (empty `perf` section -- no poller yet, follow-up). Never launches copilot; never stops a reused server. Options: `-BasaltDir` (default `D:\basalt-v0.9.0`), `-ModelFile` (default `<BasaltDir>\models\Qwen4-35B-A3B-NVFP4.basalt`), `-ListenerPort` (8080), `-ContextSize` (524288; basalt accepts up to 1048576), `-KvFormat` (`int8` default -- the format recommended for Qwen4-35B-A3B; `fp16`/`nvfp4` also accepted), `-PleIo` (`direct` default or `ram`), `-StopServer` (stop-only mode). Server serve flags: `--host 127.0.0.1 --port N --max-context N --kv <kv> --ple-io <mode> --vision dynamic --health-loading 503`; the server runs in a hidden powershell wrapper from `-BasaltDir` with all output to `temp\agent-launcher-perf\basalt-server.log`. Shutdown stops the whole recorded process tree (wrapper, `basalt.exe`, the server `python.exe`, and the `basalt-vision.exe` sidecar). |
| `launch-strata.ps1` | Strata provider script (moved from `start-qwen-strata.ps1` guts): start-or-reuse (reuses a server only when the port's listener is a Strata process; anything else is refused with exit code 1), 120-poll readiness, model-ID read-back, the same launch flags as `start-qwen-strata.ps1` (`--tune skip`, or `--tune quick` with `-Tune`, which `launch-copilot.ps1 -Provider strata -Tune` forwards here; `--set vram-reserve-mib=650 kv-resident=16384 prefill=4096 STRATA_PIN_BY_NEED=1 STRATA_PREFILL_LAYER_MAJOR=0`, plus the launch-time engine-download guard `--feed <empty folder>`), detached perf poller, JSON handoff (providerType/baseUrl/modelId/wireModel/token limits/vision/wireApi/auth/lifecycle `{startedByScript, port, stopScript, stopArgs}`/perf `{csv, pollerStarted}`/extraCopilotArgs). The handoff is written before the poller starts (the poller exits as soon as the handoff is missing) and rewritten with `pollerStarted=true` once it runs. `-StopServer` stop-only mode performs the full Strata shutdown described under `start-qwen-strata.ps1` notes. Never launches copilot; never stops a reused server. |
| `launch-strata-perf.ps1` | Detached 30 s `/metrics` poller (JSON-first, Prometheus fallback -- the 2026-12-20 fix). Exits when the handoff file is removed, after 1440 samples (12 h cap), or after 120 consecutive unreachable samples. Writes the documented `strata-perf.csv` schema. |

**Phase status (2026-12-21):** phase 1 complete -- vision env var added to both tuned scripts,
consolidated strata path built and dry-run verified (`-SkipCopilotLaunch`: handoff + providers
config written correctly against the live server, cleanup and poller exit confirmed). The tuned
`start-qwen-*.ps1` scripts remain the working launchers until the consolidated path is proven with
full sessions. **Phase 2 pending:** `launch-llama.ps1` provider script (log-parse perf hook,
RISK/EXPERIMENT-flagged server args move with it), then old-script retirement (owner decision).

**Verified 2026-12-22 (Strata engine 0.1.84):** cold-start, single-prompt Copilot runs (about 75K
prompt tokens each, the session-start context) through `launch-copilot.ps1 -Provider strata`,
`start-qwen-strata.ps1` and `start-qwen-llama.ps1`; each answered, then exited with no Strata or
llama processes left, port 8080 free and 0 MiB GPU memory in use.

**Verified 2026-12-22 (Strata engine 0.1.89, Control 0.1.90):** the same runs after the engine
switch, the download guard, `STRATA_PREFILL_LAYER_MAJOR=0`, the reuse identity checks, the poller
ordering fix and the llama YaRN removal. Prompt read speed on the ~75.5K-token session-start
prompt: consolidated Strata 2,192.8 tok/s, standalone Strata 2,169.9 tok/s (0.1.84: 1,492.3),
llama.cpp 294.2 tok/s. Strata's feed-check time stayed unchanged across every guarded launch, the
Strata poller and the llama log capture both appended CSV rows, and every run ended with no
Strata or llama processes, port 8080 free and 0 MiB GPU memory in use. With a non-engine process
answering `/health` on port 8080, all three launchers refused to reuse it (exit code 1) and left
it running. After tuning became opt-in (`-Tune`), both Strata launchers were re-run without it:
no tuning ran, each finished its single-prompt session in 97-99 s end to end (2,130.5 and
2,122.1 tok/s prompt reads), with the same clean exit.

**Basalt provider (implemented 2026-12-22, live verification pending):** basalt v0.9.0 at
`D:\basalt-v0.9.0` -- a local inference engine (a fork of Strata) serving the same
Qwen4-35B-A3B family through an OpenAI-compatible `/v1` endpoint; native support for this
machine's RTX 5070 (sm_120 Blackwell), with experts that do not fit in 8 GB VRAM kept in
system RAM. Model pack: `models\Qwen4-35B-A3B-NVFP4.basalt` (34.3 GB, NVFP4 experts + int8
dense + DFlash 2 drafter + MTP + vision tower in one file). Added as `launch-basalt.ps1` +
the `basalt` value for `-Provider` (table row above).

Machine setup performed 2026-12-22 (outside the repo):

- `cublas64_13.dll` and `cublasLt64_13.dll` copied from the Strata 0.1.89 engine folder
  (`%LOCALAPPDATA%\Strata\components\shapes\q4_lite\engine\0.1.89-windows-x86_64-cuda-cuda13\`)
  into `D:\basalt-v0.9.0\bin\` -- basalt loads cuBLAS 13 at run time and the doctor names a
  missing DLL.
- `uv sync` run in `D:\basalt-v0.9.0`: Python 3.14 `.venv` with the packages `uv.lock` pins
  (the system Python 3.11 is too old for the server).
- `basalt doctor` then reports everything clean except a busy port 8080 (the Strata server of
  the running session).

Verification status: both scripts pass a PowerShell syntax parse; the online resume-prompt
behaviour was dry-run verified (`-SkipCopilotLaunch`: fresh, resumed, and user-prompt cases
all assemble correctly); the basalt port guard was verified against the live Strata server
(refused with exit code 1, nothing started). **First live basalt session is pending** -- it
needs port 8080 free, so run it after the Strata-served session ends (or with
`-ListenerPort` on another port); the ~15-minute readiness allowance covers the cold 34 GB
pack load. No perf poller for basalt yet (the handoff's `perf` section is empty); wiring one
is a follow-up, like the llama.cpp log-parse hook.

## Prerequisites (both scripts)

- GitHub Copilot CLI (`copilot`) on `PATH`.
- Port 8080 free, or already held by the same engine's server: the llama script reuses only a
  `llama-server` listener, the Strata scripts only a Strata listener. Any other process answering
  on the port is named in an error and left running, and the script exits with code 1 instead of
  starting a second server.
- A machine-specific layout that both scripts assume by DEFAULT (every path is now overridable
  via parameters and, when the default is missing, auto-detected  --  see each script's option
  table):
  - `D:\llama.cpp`  --  llama.cpp build directory containing `llama-server.exe` (llama script only)
  - `D:\Strata-data`  --  shared model/data folder (`models\qwen4-35b-a3b\...` GGUF shards, or the
    Strata data dir)
- Known limitation (warned by both scripts): if `%USERPROFILE%\.copilot\settings.json` (or
  `$COPILOT_HOME\settings.json`) sets `fusionTier`, resuming offline (`-SessionId` /
  `-ContinueLast`) will most likely fail with "Auto is unavailable for this account". Start a
  fresh session instead.

---

## start-qwen-llama.ps1

**Purpose:** Starts `llama-server` (llama.cpp) in the background with a tuned argument set for an
8 GB VRAM GPU + 64 GB RAM laptop, exports session-only `COPILOT_*` environment variables pointing
the Copilot CLI at `http://127.0.0.1:8080/v1`, launches Copilot CLI (with `--yolo`, and `--agent
squad` when `.github\agents\squad.agent.md` exists in the current folder or a parent), and cleans
up env vars and the server process on exit.

**Model:** `unsloth/Qwen4-35B-A3B-MTP-GGUF:UD-IQ4_XS`, expected locally at
`D:\Strata-data\models\qwen4-35b-a3b\Qwen4-35B-A3B-UD-IQ4_XS-00001-of-00002.gguf`. If that file is
missing, the script falls back to `-hf unsloth/Qwen4-35B-A3B-MTP-GGUF:UD-IQ4_XS` (downloads from
Hugging Face at server start). An `mmproj-BF16.gguf` in the same folder is loaded with
`--no-mmproj-offload` when present (vision projector stays in RAM, preserving VRAM). Server log:
`D:\llama.cpp\llama-server.log` (+ `.err`; current llama-server builds write everything to `.err`).

**Shared second model part:** llama.cpp finds the rest of a split model by file name
(`...-00002-of-00002.gguf`). Strata stores shard 2 once under the `UD-Q4_K_XL` name because it is
byte-identical across quantizations (one tensor, `per_layer_token_embd.weight`). The upstream
`UD-IQ4_XS/...-00002-of-00002.gguf` has the same size (11,520,258,240 bytes) and SHA-256
(`419b9385...`), so `Qwen4-35B-A3B-UD-IQ4_XS-00002-of-00002.gguf` in the same folder is an NTFS
hard link to Strata's file (no extra disk space). If a Strata update replaces its file, the link
keeps the old data; recreate it with
`New-Item -ItemType HardLink -Path <IQ4_XS-00002 path> -Target <UD-Q4_K_XL-00002 path>`.

**Usage:**

```powershell
# Fresh session with the Squad agent and the default SESSION_START prompt
.\.copilot\agent-launchers\start-qwen-llama.ps1

# Resume a named session, no default prompt
.\.copilot\agent-launchers\start-qwen-llama.ps1 -SessionId <id>

# Smaller context, keep the server alive after Copilot exits
.\.copilot\agent-launchers\start-qwen-llama.ps1 -ContextSize 262144 -KeepServerAlive

# Quick non-reasoning replies (disables Qwen4 thinking mode)
.\.copilot\agent-launchers\start-qwen-llama.ps1 -FastMode

# Model shard/model dir/other drives relocated (defaults shown; paths auto-detect when missing)
.\.copilot\agent-launchers\start-qwen-llama.ps1 -LlamaDir E:\llama.cpp -ModelsDir E:\models -ListenerPort 8081

# Anything not recognized is forwarded to copilot (examples)
.\.copilot\agent-launchers\start-qwen-llama.ps1 -Agent '' --no-logo
```

**Script options:**

| Option | Effect |
| :--- | :--- |
| `-LlamaDir <dir>` | Directory containing `llama-server.exe`; default `D:\llama.cpp`. Auto-detection (common install locations, then `where.exe` on PATH) runs only when this is not supplied and the default is missing |
| `-ModelsDir <dir>` | Folder holding the model GGUFs; default `D:\Strata-data\models`. Auto-detected (`~/Documents\Strata\models`, `~/Strata-data\models`) only when not supplied and missing |
| `-ModelFile <file>` | Explicit GGUF shard; default derived from `-ModelsDir` (the UD-IQ4_XS shard); `-hf` download fallback when absent |
| `-MmprojFile <file>` | Explicit vision projector file; default `mmproj-BF16.gguf` derived from `-ModelsDir` |
| `-ListenerPort <port>` | Server port; default 8080 (named to avoid clashing with Copilot's `-p`) |
| `-SessionId <id>` | Passes `--resume=<id>` to Copilot CLI |
| `-ContinueLast` | Passes `--continue` to Copilot CLI |
| `-ContextSize <tokens>` | `-c` value; default 524288 (512k). No rope scaling is added: Qwen4-35B-A3B's GGUF declares a native 1,048,576-token context (`qwen4exp.context_length`), so the static YaRN this script used to add above 262144 was removed (2026-12-22) |
| `-FastMode` | Non-reasoning sampling (`--temp 0.7 --top-p 0.8 --top-k 20 --presence-penalty 1.5`) plus `enable_thinking:false` chat-template kwarg |
| `-KeepServerAlive` | Leaves `llama-server` running after Copilot CLI exits |
| `-NoDefaultPrompt` | Skips the automatic SESSION_START.md startup prompt |
| `-Agent <name>` | `--agent <name>`; defaults to `squad` if the agent file is found, use `-Agent ''` to force none |

**Notes:**

- Key server flags: `-ngl all` (all layers to GPU), `-dev CUDA0`, `-sm none`,
  `-cmoe --moe-cache-mib 1024` (MoE experts kept in RAM with a 1 GiB GPU cache for hot experts;
  `--moe-cache-fit` is the documented auto-sizing alternative), `-np 1` (single user),
  `-t 12` / `-tb 24` (generation vs prompt-processing threads), `-fa on`,
  `-ctk q4_0 -ctv q4_0` (4-bit KV cache for large context in 8 GB VRAM; a quality-first
  `-ctk q8_0` alternative requires a reduced `-c`), `-b 2048 -ub 1024`, `--cache-reuse 256`
  (KV chunk reuse across requests), `--jinja`, and MTP speculative decoding
  (`--spec-type draft-mtp --spec-draft-n-max 4`).
- Output/prompt token caps are derived from the context:
  `COPILOT_PROVIDER_MAX_OUTPUT_TOKENS = min(32768, ctx/4)`.
- On exit the script removes all session-only env vars and stops the background server unless
  `-KeepServerAlive` was passed or an existing server was reused.
- The readiness loop is capped at 120 polls (~4 minutes at 2 s/poll, matching the strata script);
  on exhaustion it throws and the `finally` block cleans up (server stopped, env vars stripped).
- Measured throughput per session belongs in `performance-log.md`.

---

## start-qwen-strata.ps1

**Purpose:** Starts a model server through the **Strata Terminal** CLI (`strata launch`) instead of
driving `llama-server` directly, then wires the Copilot CLI to it the same way. Strata chooses and
downloads the engine package for this graphics card, resolves the tuned run configuration for the
model, serves it, and manages shutdown (`strata launch --stop`; this CLI has no `strata stop`).

**Model:** family `qwen4-35b-a3b`, model pack `ud-iq4_xs`, data dir `D:\Strata-data`, KV cache
`q4_0`, context default 524288 (converted to Strata's `512k` form; any multiple of 1024 is
accepted). The exact model ID is read back from the server's `/v1/models` endpoint (fallback name:
`strata`).

**Usage:**

```powershell
# Fresh session (squad agent, default SESSION_START prompt)
.\.copilot\agent-launchers\start-qwen-strata.ps1

# Resume the most recent local session
.\.copilot\agent-launchers\start-qwen-strata.ps1 -ContinueLast

# 256k context, keep the server running afterwards
.\.copilot\agent-launchers\start-qwen-strata.ps1 -ContextSize 262144 -KeepServerAlive

# No agent
.\.copilot\agent-launchers\start-qwen-strata.ps1 -Agent ''

# Different data dir / port / strata CLI location
.\.copilot\agent-launchers\start-qwen-strata.ps1 -DataDir E:\Strata-data -ListenerPort 8081 -EngineCmd E:\strata\bin\strata.cmd
```

**Script options:** same Copilot passthrough shapes as the llama script (`-SessionId`,
`-ContinueLast`, `-ContextSize`, `-KeepServerAlive`, `-NoDefaultPrompt`, `-Agent`; `-Agent`
defaults to `squad` unconditionally here), plus:

| Option | Effect |
| :--- | :--- |
| `-EngineCmd <cmd>` | Strata CLI name or full path; default `strata` from PATH. Auto-fallback to `%LOCALAPPDATA%\Strata\terminal\current\bin\strata.cmd` only when not supplied and not on PATH |
| `-DataDir <dir>` | Strata data directory; default `D:\Strata-data`. Auto-detected (`~/Documents\Strata`, `~/Strata-data`) only when not supplied and missing |
| `-ListenerPort <port>` | Server port; default 8080 (named to avoid clashing with Copilot's `-p`) |
| `-Tune` | Runs Strata's quick speed tuning before the model starts (`--tune quick`, about 10 minutes on this card); without it the launch passes `--tune skip`. Ignored when an existing server is reused |

Unrecognized flags forward to `copilot`.

**What the launch configures** (`strata launch ... --no-tui --yes --tune skip`, or `--tune quick` with `-Tune`):

| Setting | Value here | Meaning |
| :--- | :--- | :--- |
| `--context` | `512k` (from `-ContextSize`) | Serving context window |
| `--kv` | `q4_0` | 4-bit conversation (KV) cache |
| `--vision cpu` | CPU vision reader | Picture reader runs on CPU (Strata's rule: GPU only for 24 GB+ cards) |
| `--access local` | 127.0.0.1 only | Server not reachable from the network |
| `--port` | 8080 | OpenAI-compatible endpoint |
| `--tune skip` | default (`--tune quick` with `-Tune`) | No speed measurement before the start. Strata still applies any tuning result it saved earlier for these choices, on every start. Skipping is the default (2026-12-22) because Strata stores only a decisive tune: on engine 0.1.89 both quick tunes here ended "busy PC" (baseline decode readings ranged 78.6-107.1 tok/s, too noisy to judge its only candidate, `kv-resident` 65536, which measured +26% then -2.5% on decode and read prompts 25-33% slower), so every launch re-measured for ~10 minutes and then ran the standard settings anyway. Launch to ready takes about 55 s when skipping. Follow-up 2 in `.copilot/plan.md` (kv-resident experiment) |
| `--set vram-reserve-mib=650` | 650 MiB | VRAM kept free for other programs (desktop, browser) |
| `--set kv-resident=16384` | 16384 tokens | Resident (non-streamed) KV window; Strata's CUDA cards stream K/V beyond this |
| `--set prefill=4096` | 4096 | Prefill batch size (Strata's default for this GGUF route) |
| `--set STRATA_PIN_BY_NEED=1` | on | Experts pinned to GPU only as needed (RAM-backed otherwise) |
| `--set STRATA_PREFILL_LAYER_MAJOR=0` | off | Keeps engine 0.1.89 from auto-enabling layer-major prefill, which crashes on long prompts on this card (see Engine notes) |
| `--feed <empty folder>` | `%TEMP%\strata-launch-no-feed` | Engine-download guard, added only when an engine is installed: the launch finds no feed and runs the installed engine instead of downloading a newer one. A folder feed is never remembered, so `strata update` still updates deliberately |

**Notes:**

- Waits up to 120 polls (~4 minutes) for `/health`, then fails with a timeout error.
- On exit, env vars are removed and  --  only if this script started the server and
  `-KeepServerAlive` was not passed  --  the whole Strata process tree is shut down. A Strata
  server is four processes (plus their console hosts): a supervisor `python.exe`, the server
  `python.exe` that listens on the port, the `strata.exe` engine and the `strata-vision.exe`
  picture reader. The script records that tree first (from the port owner, climbing to the
  top-most Strata ancestor; a process counts as Strata only if it is named `strata*` or runs from
  `%LOCALAPPDATA%\Strata`), runs `strata launch --stop`, waits up to 30 s for every recorded
  process to exit (PID plus start time, so a reused PID is never targeted), force-stops any
  survivor top of the tree first so the supervisor cannot restart the engine, then reports
  `Strata stopped: N process(es) exited (...), port 8080 is free.` or a cleanup warning. A
  non-Strata process on the port is reported and left running.
- `strata launch --yes` never restarts a model that is serving different settings; the script's
  own health check avoids colliding with a running server, and reuses it only when the port's
  listener passes the same Strata identity rule (otherwise it stops with an error naming the
  process).
- At start the script prints the engine version Strata will run (read from
  `strata components engines --json`) and that launch-time engine downloads are blocked. If no
  engine is installed yet, the guard is skipped with a warning so the first launch can download
  one.
- Measured throughput per session belongs in `performance-log.md`.

---

## Engine notes: llama.cpp vs Strata

- **llama.cpp** (`start-qwen-llama.ps1`): the upstream `ggml-org/llama.cpp` project, run directly
  via `llama-server.exe`. Every flag is hand-written in the script, so tuning is explicit and
  auditable but manual; model acquisition is manual (`-hf` download or pre-placed GGUF shards).
  Docs: <https://github.com/ggml-org/llama.cpp> (server flags: `tools/server/README.md`).
  No rope scaling is passed: Qwen4-35B-A3B is natively 1M tokens (see the rope note below).
- **Strata** (`start-qwen-strata.ps1`): **Strata Terminal** (Control 0.1.90, `strata --version`
  reports `strata 0.2.38 (build 0.1.90)`, installed under `%LOCALAPPDATA%\Strata`), an
  open-source wrapper/orchestrator  --  <https://github.com/Niko1221/Strata>
  ("Big AI models on any consumer hardware"). It is not itself the inference engine: `strata
  launch` fetches a separately versioned engine build for this GPU from a signed release feed,
  downloads model packs, derives a tuned run configuration (context/KV/vision/VRAM reserve),
  serves it, and provides `strata status` / `strata launch --stop` / presets / a monitor. For
  Qwen4-35B-A3B the engine component is the `strata-q4-lite` build of the Strata engine program.
  **Engine in use (2026-12-22):** 0.1.89, the newest Windows CUDA engine (0.1.84 stays installed
  as the fallback: `strata components use 0.1.84`). Engine 0.1.89 auto-enables "layer-major
  pp-pool prefill" for long prompts when experts spill, then crashes on this RTX 5070 (CUDA
  "illegal memory access"), with Strata's default settings too, so this is a Strata bug rather
  than a launcher setting. Both Strata launchers pass `--set STRATA_PREFILL_LAYER_MAJOR=0`, which
  avoids it and reads long prompts faster than 0.1.84 (62K tokens: 2,233-2,254 tok/s vs 1,516;
  75.5K tokens: ~2,170-2,193 tok/s vs 1,492). Strata's own update test-start uses short prompts
  only, which is why it accepted 0.1.89. Upstream tracks the bug as Niko1221/Strata#10724
  (root cause: NULL expert blob in layer-major prefill) and #10806; follow-up 1 in
  `.copilot/plan.md` holds this machine's evidence and the plan for dropping the workaround once a
  fixed engine ships.
  **Update guard:** Strata never pins its newest engine (`strata components use newest`, using
  the newest version, or `strata update` all turn update-following back on), and an unpinned
  `strata launch` downloads and switches to any newer engine. The launchers therefore pass an
  empty folder as the launch's `--feed`, so a launch never downloads an engine. To update
  deliberately, run `strata update` and test the result with a long prompt before relying on it.
  **Rope note:** launch prints "512K is more than the model was trained on (256K). Setup adds rope
  scaling", but this is stale generic text. The GGUF declares `qwen4exp.context_length =
  1048576`, and Strata's own Qwen4 fitter treats the model as native 1M and correctly adds no
  rope/YaRN flags (the engine runs `--max-context 524288` unscaled).
  Local docs ship inside the install (`docs\TERMINAL_LAUNCH.md`, `docs\MANAGEMENT_PROTOCOL.md`);
  the engine's own flag-level API (`CORE-API.md`) is not published.
- **Practical difference:** the llama script owns the server lifecycle and flags itself; the Strata
  script delegates engine selection and tuning to Strata's own policies, exposing only a handful of
  `--set` overrides. Both expose the same OpenAI-compatible API to Copilot CLI and share the
  `D:\Strata-data` folder.
