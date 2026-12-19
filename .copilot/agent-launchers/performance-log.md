# Agent Launchers  --  Performance Log

Purpose: record the tokens/sec actually achieved in real Copilot sessions on each local engine,
together with the full configuration in effect, so launcher/config changes can be compared against
measured effects over time and drive continuous improvement.

Rules for this file:

- Append one entry per measured session at the bottom of `## Entries` (newest last).
- Never edit or delete a past entry except to correct a clear transcription error (note the fix).
- Never invent numbers: only record values actually observed from the engine's own output.
- Keep the file ASCII-only.

---

## How to measure

### llama.cpp (`start-qwen-llama.ps1`)

The script redirects `llama-server` stdout to `D:\llama.cpp\llama-server.log` (path follows
`-LlamaDir` if overridden). For every completed request the server prints timing lines shaped like:

```text
prompt eval time = <ms> ms / <n> tokens (<pp> tokens per second)   <- prefill / prompt ingest
eval time        = <ms> ms / <n> tokens (<tg> tokens per second)   <- generation / decode
```

Procedure:

1. Run a normal working session with the launcher (no artificial prompts).
2. After finishing, extract all `prompt eval time` / `eval time` lines from the log
   (e.g. `Select-String -Path D:\llama.cpp\llama-server.log -Pattern 'tokens per second'`).
3. Drop the first request after a server start (cold model load / cache warm-up skews prefill).
4. Average the remaining `tokens per second` figures separately for prefill and decode; record
   both, plus the request count they came from.
5. Cross-check with `http://127.0.0.1:8080/metrics` (Prometheus format) if the server is still up.

Automated capture (built into the launcher): the script's `finally` block now parses those same
log lines itself and appends one pre-aggregated CSV row to `<repo>\temp\agent-launcher-perf\
llama-perf.csv` (git-ignored). Fields: `UtcTimestamp, Engine, Model, ContextTokens, ServerConfig`
(the verbatim server argument list), `PrefillTokS, DecodeTokS` (token-weighted session averages),
`PromptTokens, GeneratedTokens, Requests`. Fold-in: copy the row's rates into a log entry and
fill the remaining template fields from the session; if the CSV row is missing (server produced
no completed requests), fall back to the manual procedure above.

### Strata (`start-qwen-strata.ps1`)

The Strata server exposes `http://127.0.0.1:8080/metrics` in Prometheus format (the same source
the monitor's Overview view reads). Relevant series (Strata Terminal 0.1.84 / engine 0.2.34):

| Metric | Meaning |
| :--- | :--- |
| `live_tok_s` | Live decode (generation) rate, tokens/sec |
| `live_prefill_tok_s_mean` | Prompt-reading (prefill) rate of the running request |
| `vllm:prompt_tokens_total` / `vllm:generation_tokens_total` | Counters for finished requests |
| TTFT / inter-token-latency histograms | Time-to-first-token and per-token gaps |

Procedure:

1. Run a normal working session with the launcher.
2. During/after representative work, sample `http://127.0.0.1:8080/metrics`
   (e.g. `curl.exe -s http://127.0.0.1:8080/metrics | Select-String 'live_tok_s|prefill_tok_s'`);
   or read the Strata monitor Overview (speed tiles) / browser Monitor while working.
3. For session averages, prefer counter deltas over a window:
   `(generation_tokens_total delta / decode seconds)` and
   `(prompt_tokens_total delta / prefill seconds)`; single-sample `live_*` gauges are point
   values, note the sampling moments if used.
4. Record both rates plus the observation method (gauge samples vs counter deltas).

Automated capture (built into the launcher): the script now starts a background job that samples
`/metrics` every 30 seconds for the whole session and appends one CSV row per sample to
`<repo>\temp\agent-launcher-perf\strata-perf.csv` (git-ignored). Fields: `UtcTimestamp, Engine,
Model, ContextTokens, LiveDecodeTokS, LivePrefillTokS, PromptTokensTotal,
GeneratedTokensTotal`. Fold-in: compute the session averages from the CSV -- either the simple
mean of the `Live*TokS` columns (skip blanks), or exact aggregates from the counter deltas
(first vs last row of `PromptTokensTotal` / `GeneratedTokensTotal` divided by the wall-clock
span); then fill the log entry template and note the method used. The job is stopped by the
script's `finally` block, so no cleanup path is affected.

### Both engines

Note anything that shares the GPU or CPU during the session (browser, games, builds, another
model server), the power state (plugged in / battery), and anything unusual  --  these dominate
variance more than most flags.

---

## Entry template

Copy this block to the end of `## Entries` for each measured session and fill in every field:

```markdown
### YYYY-MM-DD  --  <engine: llama.cpp | strata>

| Field | Value |
| :--- | :--- |
| Engine version | <e.g. llama.cpp b13516 / strata 0.2.34 (build 0.1.84)> |
| Launcher | <script name; defaults or list overridden params> |
| Model | <full ID, e.g. unsloth/Qwen4-35B-A3B-MTP-GGUF:UD-IQ4_XS or strata model ID> |
| Context | <tokens, e.g. 524288> |
| Offload | <llama: -ngl, -cmoe/--moe-cache-mib, -ot; strata: PIN_BY_NEED, vram-reserve-mib> |
| Threads | <llama: -t/-tb; strata: pool-cores/STRATA_PIN_BY_NEED if set> |
| KV cache | <type, e.g. q4_0/q4_0 or strata --kv> |
| Batch | <llama: -b/-ub; strata: prefill=...> |
| Spec decode | <llama: --spec-type/--spec-draft-n-max; strata: mtp/drafting state> |
| Strata --set keys | <strata only: full list, e.g. vram-reserve-mib=650 kv-resident=16384 ...> |
| Prefill (avg tok/s) | <value + source, e.g. log average over 23 requests> |
| Decode (avg tok/s) | <value + source> |
| Requests measured | <count> |
| Hardware notes | <GPU-sharing processes, power state, temperature throttling if seen> |
| Change under test | <what changed vs the previous entry, or "baseline"> |
| Free notes | <anything else worth remembering> |
```

---

## Entries

<!-- Append new session entries below this line, newest last. No fabricated numbers. -->

### 2026-12-19  --  strata

| Field | Value |
| :--- | :--- |
| Engine version | strata build 0.1.84 (per /metrics engine block) |
| Launcher | start-qwen-strata.ps1 (original PRE-tuning version; defaults: --context 512k --kv q4_0 --vision cpu --access local --port 8080 --no-tui --yes) |
| Model | qwen4-35b-a3b-ud-iq4_xs (strata ud-iq4_xs, Qwen4-35B-A3B MTP) |
| Context | 524288 |
| Offload | STRATA_PIN_BY_NEED=1; vram-reserve-mib=650; engine expert_cache_mib 1355 (834 of 10240 experts resident); vram_free_mib 735 at capture |
| Threads | pool_workers 15 (STRATA_PIN_BY_NEED=1) |
| KV cache | q4_0 (kv_resident 16384) |
| Batch | prefill=4096 (script --set); engine prefill_cap 2048, prefill_stages 1 |
| Spec decode | mtp drafting (spec 12, mtp_max 3, lookup 3); acceptance 239,411/308,469 = 77.6% |
| Strata --set keys | vram-reserve-mib=650, kv-resident=16384, prefill=4096 |
| Prefill (avg tok/s) | ~1,221 aggregate token-weighted (26.78M processed tokens / 21,926 s prompt time); per-request big-read range 1,040-1,180. Source: engine totals block, single snapshot 2026-12-19 21:25 UTC. 49.9% of all 53.47M prompt tokens were served from cache reuse (26.69M reused) |
| Decode (avg tok/s) | 55.1 token-weighted session average (415,511 output tokens / 7,538.5 s decode); per-request range 36.7-108.7; engine tok_s_mean 52.8. Source: same snapshot |
| Requests measured | 439 |
| Hardware notes | RTX 5070 Laptop 8 GB (7.03/8.55 GB VRAM at capture), Core Ultra 9 275HX (24c/24t), RAM 51.1/68.1 GB; GPU 68 C at 33 W/115 W mid-turn; PCIe gen5 negotiated at x8 width (engine bottleneck flag: width 8 of max 16); plugged in |
| Change under test | Baseline -- original pre-tuning strata configuration (reference point for the tuned launcher: --tune quick, safe-kill, param blocks) |
| Free notes | Manual capture per owner approval (this engine predates the automated /metrics polling job). Method: single /metrics JSON snapshot; averages from the engine's cumulative totals block (exact aggregates, not gauge samples). Session span 10 h 38 m (engine uptime from ~10:47 UTC). Workload: library repair/verification day (coordinator + 4 sub-agents). Cache reuse saved ~26.7M token re-reads. PCIe x8 width flagged by the engine as a potential bottleneck -- worth investigating slot/link in future tuning. |