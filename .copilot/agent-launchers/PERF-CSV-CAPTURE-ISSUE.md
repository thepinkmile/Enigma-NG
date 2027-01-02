# PERF CSV Capture Issue — automated Strata /metrics poller stops early

Date identified: 2027-01-02 (coordinator session, post-merge / pre-reboot)
Component: `launch-strata-perf.ps1` (detached /metrics poller) + its invocation in `launch-strata.ps1`
Severity: **High for the performance-log workflow** — automated capture silently produces no data
for any session/server lifetime beyond 12 hours, forcing manual `/metrics` snapshots.
Scope: capture infrastructure only. No tuning parameters are involved. Keep this file ASCII-only.

---

## 1. Symptom (what the owner sees)

The Strata launcher is supposed to write one CSV row per 30 s `/metrics` sample to
`<repo>\temp\agent-launcher-perf\strata-perf.csv` (git-ignored), so session token/sec stats can be
folded into `.copilot\agent-launchers\performance-log.md` automatically.

In practice the CSV **stops being written well before the session ends**:

- The `performance-log.md` 2026-12-20 entry records: *"AUTOMATED CAPTURE UNAVAILABLE for this
  session: strata-perf.csv is absent ... the 30 s /metrics polling job produced no persisted
  samples."*
- The `performance-log.md` 2027-01-02 entry records: *"automated perf-capture poller NOT persisting
  rows this session (strata-perf.csv last row 2026-12-31 20:12 UTC) -- manual /metrics snapshot per
  the established method."*

So for the entire 2027-01-01 / 2027-01-02 work period there are **zero CSV rows**, and the owner had
to hand-run `/metrics` snapshots to get the decode (~83 tok/s) and prefill (~2,000 tok/s) numbers.

## 2. Root cause (primary) — the 12-hour `MaxSamples` cap

`launch-strata-perf.ps1` defaults:

```powershell
param(
    ...
    [int]$IntervalSec   = 30,
    [int]$MaxSamples    = 1440,   # 1440 * 30 s = 43,200 s = exactly 12 hours
    [int]$MaxMisses     = 120
)
```

`launch-strata.ps1` starts the poller **without passing `-MaxSamples`** (see the invocation block,
~lines 371-385):

```powershell
Start-Process -FilePath "powershell.exe" -WindowStyle Hidden -ArgumentList @(
    '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PerfScript`"",
    '-Url', "`"$MetricsUrl`"",
    '-CsvPath', "`"$PerfCsv`"",
    '-Model', "`"$ExactModelId`"",
    '-ContextTokens', "$ContextSize",
    '-WatchPath', "`"$HandoffPath`""
) | Out-Null
```

So every session's poller runs on the default `MaxSamples = 1440` and **exits after exactly 12
hours**, even when the Strata server and the Copilot session are still alive. The loop guard is:

```powershell
for ($i = 0; $i -lt $MaxSamples; $i++) { ... }
```

### Evidence (2026-12-31 launch)

| Event | Timestamp (UTC) | Source |
| :--- | :--- | :--- |
| Strata server start (cumulative totals origin) | 2026-12-31 08:11:59 | performance-log 2027-01-02 entry |
| Perf poller started (handoff written) | 2026-12-31 08:12:01 | `handoff-9748.json` `handoffUtc` |
| **Last CSV row written** | **2026-12-31 20:12:19** | `strata-perf.csv` tail |
| Gap between poller start and last row | **12 h 00 m 18 s** | = `MaxSamples 1440 x 30 s` |
| Server still running / session still active | through 2027-01-02 (>= 47.4 h lifetime) | performance-log 2027-01-02 entry |

The poller hit the 1440-sample cap and exited **30+ hours before the work period ended**, so the CSV
has no rows for 2027-01-01 / 2027-01-02. The last CSV counter values are also frozen at the 12-hour
mark (`PromptTokensTotal 119,619,280 / GeneratedTokensTotal 615,589` unchanged across the final rows)
— far below the server's real cumulative totals (362M / 2.1M) at the 2027-01-02 snapshot, confirming
capture stopped early rather than the totals being reset.

Note: the poller's *other* two exit paths are fine — (a) the handoff file the poller watches is
deleted by the main launcher's `finally` block on a clean session end, and (b) `MaxMisses = 120`
(~1 h unreachable) stops an orphaned loop. The problem is purely that `MaxSamples` fires first on any
long-lived server.

## 3. Secondary observations (fix alongside, lower severity)

1. **`ContextTokens` column has mixed types.** 19 of 2,912 rows (2026-12-21) contain the literal
   string `512k` instead of the numeric `524288`. The column should always be the resolved numeric
   token count. Verify `$ContextSize` passed as `-ContextTokens` in `launch-strata.ps1` is always the
   numeric value (the handoff JSON correctly shows `contextTokens: 524288`, so the `512k` rows likely
   predate a fix or came from a different launch path — confirm and normalize).

2. **Live gauge columns are point-in-time and empty when idle.** `LiveDecodeTokS` /
   `LivePrefillTokS` come from `live.tok_s` / `live.prefill_tok_s_mean`, which are blank whenever
   there is no active request. Measured: decode populated in only **693 / 2,912 rows (~24%)**. This
   is expected behaviour, not a bug — but it means a simple mean of the gauge columns *understates*
   the true session rate. Accurate session averages must use the **counter deltas**
   (`PromptTokensTotal` / `GeneratedTokensTotal`, first-vs-last row divided by the wall-clock span),
   exactly as `performance-log.md` already prescribes. Consider adding a note to the CSV schema or
   derived columns so the fold-in step is unambiguous.

3. **Idle rows are noisy.** Because the cumulative counters are always present, the poller writes a
   row every 30 s even when fully idle (frozen counters, empty gauges) — ~2,880 rows/day, mostly
   duplicates. Optional: skip a row when nothing changed since the previous sample.

4. **No liveness watchdog / restart.** Once the poller exits (cap, orphan, crash) nothing restarts
   it and nothing signals that capture has stopped; the only detection is noticing the last-row
   timestamp. A heartbeat or a supervisor that re-launches the poller while the server is up would
   make capture gap-free.

## 4. Suggested fix directions (for the online model to implement)

- **Raise or remove the `MaxSamples` cap.** Options, in order of preference:
  - (a) Pass an explicit, large `-MaxSamples` from `launch-strata.ps1` (e.g. `20160` = 7 days at
    30 s) so the cap never fires inside a realistic session, **and** keep `MaxMisses` (liveness) +
    handoff-file deletion (clean exit) as the real termination signals; or
  - (b) Drop the hard sample cap entirely and rely on handoff-file deletion + `MaxMisses`; or
  - (c) Make the cap configurable/documented and surface the configured value in the handoff JSON so
    it is auditable.
  Whatever is chosen, keep the two existing exit paths (handoff removal, unreachable-for-~1 h) — they
  are correct.
- **Normalize `ContextTokens`** to the numeric token count on every row.
- **Document the gauge-vs-counter methodology** next to the CSV schema so fold-in uses counter deltas
  for averages (gauges are instantaneous, blank when idle).
- **Optional:** add a lightweight watchdog/heartbeat so a dead poller is noticed (or auto-restarted)
  while the server is up.

## 5. Verification after the fix

1. Start a Strata session via the launcher; confirm a `strata-perf.csv` row appears within ~30 s.
2. Confirm the run **continues past the 12-hour mark** (the previous failure boundary) — i.e. rows
   keep accruing with the server alive.
3. Confirm capture **stops cleanly** when the session ends (handoff file removed) — no orphaned loop.
4. Confirm `ContextTokens` is numeric on every new row.
5. Fold one real session into `performance-log.md` using counter deltas and sanity-check the decode /
   prefill averages against a manual `/metrics` snapshot.

## 6. Relevant files

- `launch-strata-perf.ps1` — the poller (params, loop, JSON/Prometheus parsing, row write).
- `launch-strata.ps1` — server start + handoff write + detached poller invocation (~lines 320-400).
- `launch-copilot.ps1` — top-level launcher (deletes the handoff file in its `finally` block).
- `performance-log.md` — documents the intended capture + the manual fallback; entries 2026-12-20 and
  2027-01-02 already flag this issue.
- `<repo>\temp\agent-launcher-perf\strata-perf.csv` — the capture output (git-ignored).
- `<repo>\temp\agent-launcher-perf\handoff-9748.json` — the 2026-12-31 handoff (poller watch target).