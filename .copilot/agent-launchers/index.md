# Agent Launchers  --  Index

Scripts in this folder start a local LLM inference engine and launch the GitHub Copilot CLI
against it, session-only, from inside a VS Code terminal. Two engines are supported, both serving
the same model family (Qwen4-35B-A3B, UD-IQ4_XS quantization) through an OpenAI-compatible
`/v1` endpoint on port 8080:

| Script | Engine | What it launches |
| :--- | :--- | :--- |
| `start-qwen-llama.ps1` | llama.cpp (`llama-server.exe`) | Raw `llama-server` with hand-tuned flags |
| `start-qwen-strata.ps1` | Strata Terminal (`strata` CLI) | `strata launch`, which downloads/selects the engine and serves the model |

Both scripts use hybrid argument parsing: engine/path/port settings bind through a `param()`
block, while everything else (Copilot CLI flags such as `-i`, `-p`, `-s`, `-C` and `--yolo`)
passes through a manual parser and is forwarded to `copilot` verbatim. Param names deliberately
avoid the `i`/`p`/`s`/`c` prefixes so PowerShell prefix-matching cannot swallow a Copilot flag.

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
| `launch-copilot.ps1` | Main launcher. `-Provider online\|strata\|llamacpp`. Owns: copilot arg assembly (agent/resume/default prompt), providers-config writer, session env vars (incl. `COPILOT_PROVIDER_VISION`), stale per-PID temp sweep (>1 day), online branch (no config, explicit unset of `COPILOT_PROVIDERS_CONFIG`), post-session cleanup (env, handoff/config files, identity-checked server stop only when the provider started it). `-SkipCopilotLaunch` debug switch prints the command without launching. |
| `launch-strata.ps1` | Strata provider script (moved from `start-qwen-strata.ps1` guts): start-or-reuse, 120-poll readiness, model-ID read-back, tuning flags unchanged (`--tune quick`, `--set vram-reserve-mib=650 kv-resident=16384 prefill=4096 STRATA_PIN_BY_NEED=1`), detached perf poller, JSON handoff (providerType/baseUrl/modelId/wireModel/token limits/vision/wireApi/auth/lifecycle/extraCopilotArgs). Never launches copilot; never stops a reused server. |
| `launch-strata-perf.ps1` | Detached 30 s `/metrics` poller (JSON-first, Prometheus fallback -- the 2026-12-20 fix). Exits when the handoff file is removed, after 1440 samples (12 h cap), or after 120 consecutive unreachable samples. Writes the documented `strata-perf.csv` schema. |

**Phase status (2026-12-21):** phase 1 complete -- vision env var added to both tuned scripts,
consolidated strata path built and dry-run verified (`-SkipCopilotLaunch`: handoff + providers
config written correctly against the live server, cleanup and poller exit confirmed). The tuned
`start-qwen-*.ps1` scripts remain the working launchers until the consolidated path is proven with
full sessions. **Phase 2 pending:** `launch-llama.ps1` provider script (log-parse perf hook,
RISK/EXPERIMENT-flagged server args move with it), then old-script retirement (owner decision).

**PLANNED -- basalt provider (after consolidation is proven):** owner has basalt at
`D:\basalt-v0.9.0` with model `D:\basalt-v0.9.0\models\Qwen4-35B-A3B-NVFP4.basalt` (NVFP4 --
should use GPU hardware acceleration). To be added as `launch-basalt.ps1` + a `basalt` value for
`-Provider`, once the strata path has a proven full session. Not implemented.

## Prerequisites (both scripts)

- GitHub Copilot CLI (`copilot`) on `PATH`.
- Port 8080 free (or an existing compatible server already listening  --  the scripts detect it and
  reuse it instead of starting a second one).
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
`D:\llama.cpp\llama-server.log` (+ `.err`).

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
| `-ContextSize <tokens>` | `-c` value; default 524288 (512k). Above 262144 the script adds static YaRN scaling (`--rope-scaling yarn`, `--rope-scale <ctx/262144>`, `--yarn-orig-ctx 262144`) |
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
model, serves it, and manages shutdown (`strata stop`).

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

Unrecognized flags forward to `copilot`.

**What the launch configures** (`strata launch ... --no-tui --yes --tune quick`):

| Setting | Value here | Meaning |
| :--- | :--- | :--- |
| `--context` | `512k` (from `-ContextSize`) | Serving context window |
| `--kv` | `q4_0` | 4-bit conversation (KV) cache |
| `--vision cpu` | CPU vision reader | Picture reader runs on CPU (Strata's rule: GPU only for 24 GB+ cards) |
| `--access local` | 127.0.0.1 only | Server not reachable from the network |
| `--port` | 8080 | OpenAI-compatible endpoint |
| `--tune quick` | on | One-time ~20 min calibration per model/context on this card; later launches reuse the stored tuned result |
| `--set vram-reserve-mib=650` | 650 MiB | VRAM kept free for other programs (desktop, browser) |
| `--set kv-resident=16384` | 16384 tokens | Resident (non-streamed) KV window; Strata's CUDA cards stream K/V beyond this |
| `--set prefill=4096` | 4096 | Prefill batch size (Strata's default for this GGUF route) |
| `--set STRATA_PIN_BY_NEED=1` | on | Experts pinned to GPU only as needed (RAM-backed otherwise) |

**Notes:**

- Waits up to 120 polls (~4 minutes) for `/health`, then fails with a timeout error.
- On exit, env vars are removed and  --  only if this script started the server and
  `-KeepServerAlive` was not passed  --  `strata stop --port 8080` runs, followed by a fallback
  that only force-stops port owners verified to look like Strata (process name `strata*` or
  executable under `%LOCALAPPDATA%\Strata`); any other process on the port is reported and left
  running.
- `strata launch --yes` never restarts a model that is serving different settings; the script's
  own health check avoids colliding with a running server.
- Measured throughput per session belongs in `performance-log.md`.

---

## Engine notes: llama.cpp vs Strata

- **llama.cpp** (`start-qwen-llama.ps1`): the upstream `ggml-org/llama.cpp` project, run directly
  via `llama-server.exe`. Every flag is hand-written in the script, so tuning is explicit and
  auditable but manual; model acquisition is manual (`-hf` download or pre-placed GGUF shards).
  Docs: https://github.com/ggml-org/llama.cpp (server flags: `tools/server/README.md`).
- **Strata** (`start-qwen-strata.ps1`): **Strata Terminal** (v0.1.84 installed under
  `%LOCALAPPDATA%\Strata`), an open-source wrapper/orchestrator  --  https://github.com/Niko1221/Strata
  ("Big AI models on any consumer hardware"). It is not itself the inference engine: `strata
  launch` fetches a separately versioned engine build for this GPU from a signed release feed,
  downloads model packs, derives a tuned run configuration (context/KV/vision/VRAM reserve),
  serves it, and provides `strata status` / `strata stop` / presets / a monitor. For Qwen4-35B-A3B
  the engine component is the `strata-q4-lite` build of the Strata engine program. Local docs ship
  inside the install (`docs\TERMINAL_LAUNCH.md`, `docs\MANAGEMENT_PROTOCOL.md`); the engine's own
  flag-level API (`CORE-API.md`) is not published.
- **Practical difference:** the llama script owns the server lifecycle and flags itself; the Strata
  script delegates engine selection and tuning to Strata's own policies, exposing only a handful of
  `--set` overrides. Both expose the same OpenAI-compatible API to Copilot CLI and share the
  `D:\Strata-data` folder.