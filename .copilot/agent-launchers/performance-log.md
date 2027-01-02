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

### 2026-12-20  --  strata  (INITIAL / PARTIAL ANALYSIS -- session in progress, NOT a tuning decision)

| Field | Value |
| :--- | :--- |
| Engine version | strata build 0.1.84 (per /metrics engine block) |
| Launcher | start-qwen-strata.ps1 (tuned version; owner restarted the session with the new tuned script) |
| Model | qwen4-35b-a3b-ud-iq4_xs (strata ud-iq4_xs, Qwen4-35B-A3B MTP) |
| Context | 524288 |
| Offload | engine block: expert_cache_mib 1343 (827 of 10240 expert slots resident); vram_free_mib 749 at capture |
| Threads | pool_workers 15 |
| KV cache | q4_0 (kv_resident 16384) |
| Batch | engine prefill_cap 1024, prefill_stages 1 (baseline entry recorded prefill_cap 2048 -- engine-side difference worth noting at formal review) |
| Spec decode | mtp drafting (spec 12, mtp_max 3, lookup 3); acceptance 95,093/124,028 = 76.7% |
| Strata --set keys | not independently re-verified for this entry; the /metrics engine block above reflects the tuned launch config. Exact --set list to be confirmed at the formal entry. |
| Prefill (avg tok/s) | ~642 token-weighted (4,025,069 non-reuse prompt tokens / 6,268.5 s prompt time). 85.4% of all 27.64M prompt tokens were served from conversation-cache reuse (23.61M reused). Source: single /metrics snapshot 2026-12-20 09:18 UTC, engine cumulative totals block -- same exact-aggregate method as the 2026-12-19 baseline entry. |
| Decode (avg tok/s) | 29.9 token-weighted (163,986 output tokens / 5,489.6 s decode). Same snapshot. |
| Requests measured | 198 (cumulative engine totals since 2026-12-19 21:39 UTC -- the tuned launcher's server start; spans the server's whole lifetime including overnight idle and earlier sessions, not just this interactive session) |
| Hardware notes | RTX 5070 Laptop 8 GB (7.01/8.55 GB VRAM at capture), Core Ultra 9 275HX (24c/24t), RAM 64.6/68.1 GB; GPU 74 C at 66.5 W/85 W limit at capture; PCIe gen5 negotiated at x8 width (engine still flags width 8 of max 16 as bottleneck); plugged in |
| Change under test | Tuned strata launcher vs the 2026-12-19 baseline (pre-tuning) entry |
| Free notes | INITIAL/PARTIAL -- session still in progress; formal tuning determinations wait for complete-session stats (owner rule: no guess-work analysis). AUTOMATED CAPTURE UNAVAILABLE for this session: temp\agent-launcher-perf\strata-perf.csv is absent (the directory exists, created 2026-12-19 21:39 UTC, but contains no rows -- the 30 s /metrics polling job produced no persisted samples; investigate at formal review, no fix attempted here). Numbers above are therefore from a single manual /metrics snapshot, mid-session. Owner qualitative comment (verbatim): "this session does indeed feel very much quicker to respond that the previous one. startup was noticably quicker even with the tuning step". Baseline comparison (CAVEATED -- different workload mix, snapshot mid-session, server totals span ~11.6 h incl. idle): baseline decode 55.1 tok/s vs 29.9 here; baseline prefill ~1,221 tok/s vs ~642 here. The apparent drop is not interpretable from partial data -- short tool-call-heavy turns depress both averages relative to the baseline's long-form review workload -- and no conclusion should be drawn until a complete-session capture exists. |
### 2027-01-02  --  strata  (manual /metrics snapshot; cumulative engine totals; automated poller inactive this session)

| Field | Value |
| :--- | :--- |
| Engine version | strata build 0.1.89 (per /metrics engine block) |
| Launcher | strata launcher lineage (consolidated path); automated perf-capture poller NOT persisting rows this session (temp\agent-launcher-perf\strata-perf.csv last row 2026-12-31 20:12 UTC) -- manual /metrics snapshot per the established method |
| Model | qwen4-35b-a3b-ud-iq4_xs (strata ud-iq4_xs, Qwen4-35B-A3B MTP) |
| Context | 524288 |
| Offload | engine block: expert_cache_mib 1326 (816 of 10240 expert slots resident); vram_free_mib 739 at capture; conversation_cache_mib 3584 (4 slots) |
| Threads | pool_workers 16 |
| KV cache | q4_0 (kv_resident 16384) |
| Batch | engine prefill_cap 2304, prefill_stages 1 (2026-12-20 entry recorded prefill_cap 1024 -- config difference worth noting at formal review) |
| Spec decode | mtp drafting (spec 12, mtp_max 3, lookup 3); acceptance 1,265,521/1,782,380 = 71.0% |
| Strata --set keys | not independently re-verified for this entry; the /metrics engine block reflects the launch config in effect |
| Prefill (avg tok/s) | ~2000 token-weighted (194,559,859 non-reuse prompt tokens / 97,278.3 s prompt time). 46.4% of all 362,870,405 prompt tokens were served from conversation-cache reuse (168,310,827 reused). Source: single manual /metrics snapshot 2027-01-02 07:33 UTC, engine cumulative totals block -- same exact-aggregate method as prior entries |
| Decode (avg tok/s) | 83.4 token-weighted (2,131,654 output tokens / 25,567.1 s decode). Same snapshot |
| Requests measured | 2146 (cumulative engine totals since 2026-12-31 08:11:59 UTC -- spans the server's whole lifetime: 2026-12-31 session + overnight idle + 2027-01-01/02 work sessions, ~47.4 h total, NOT just the latest interactive session) |
| Hardware notes | RTX 5070 Laptop 8 GB (7.03/8.55 GB used at capture), Core Ultra 9 275HX (24c/24t), RAM 59.2/68.1 GB; GPU 58 C at 7.4 W/115 W limit (idle at capture); PCIe gen5 negotiated at x8 width (engine still flags width 8 of max 16 as bottleneck); plugged in |
| Change under test | Session-lifetime cumulative snapshot vs the 2026-12-19 baseline (decode 55.1, prefill ~1,221) and the 2026-12-20 INITIAL/PARTIAL entry (decode 29.9, prefill ~642 -- mid-session snapshot, not comparable) |
| Free notes | Best recorded decode (~83) and prefill (~2,000) on this machine to date, BUT heavily caveated: (1) cumulative totals span ~47.4 h incl. overnight idle and multiple sessions -- not a single-workload measurement; (2) a strata child process restarted 2027-01-01 18:48 local while server totals date from 2026-12-31 08:11 UTC (restart provenance unverified); (3) automated CSV poller inactive since 2026-12-31 20:12 UTC -- investigate at next launcher review; (4) workload is coordinator-orchestration-heavy (many short tool-call turns plus long sub-agent prompts) -- token mix differs from the Dec 19 baseline's long-form review workload. Config deltas vs the Dec 20 entry: prefill_cap 1024 -> 2304, pool_workers 15 -> 16, conversation_cache present (3584 MiB / 4 slots). Owner will use these stats to attempt additional strata parameter tuning. |
