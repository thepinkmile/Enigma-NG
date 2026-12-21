<#
.SYNOPSIS
    Detached /metrics perf-capture poller for the consolidated strata launcher path
    (launch-copilot.ps1 -> launch-strata.ps1 -> this script).

    Samples the Strata server's /metrics endpoint (JSON, build 0.1.84+) every 30 s and
    appends one CSV row per sample to the documented schema in performance-log.md:
      UtcTimestamp, Engine, Model, ContextTokens, LiveDecodeTokS, LivePrefillTokS,
      PromptTokensTotal, GeneratedTokensTotal

    Lifecycle: runs detached (Start-Process) so it outlives the provider script. It exits
    when (a) the handoff file it watches disappears (the main launcher deletes it in its
    finally block after copilot exits), (b) MaxSamples is reached (1440 = 12 h default cap,
    guards against an orphaned loop if the parent dies abruptly), or (c) the endpoint has
    been unreachable for 120 consecutive samples (~1 h).

    Prometheus-text responses are still parsed as a fallback (older engines).
.NOTES
    Capture infrastructure only - contains no tuning parameters.
#>
param(
    [Parameter(Mandatory)][string]$Url,
    [Parameter(Mandatory)][string]$CsvPath,
    [Parameter(Mandatory)][string]$Model,
    [Parameter(Mandatory)][string]$ContextTokens,
    [Parameter(Mandatory)][string]$WatchPath,
    [int]$IntervalSec   = 30,
    [int]$MaxSamples    = 1440,
    [int]$MaxMisses     = 120
)

$Header = 'UtcTimestamp,Engine,Model,ContextTokens,LiveDecodeTokS,LivePrefillTokS,PromptTokensTotal,GeneratedTokensTotal'
if (-not (Test-Path $CsvPath)) { Set-Content -Path $CsvPath -Value $Header }

$misses = 0
for ($i = 0; $i -lt $MaxSamples; $i++) {
    if (-not (Test-Path $WatchPath)) { break }   # main launcher removed the handoff: session over
    try {
        $Text = (Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 5).Content
        $misses = 0
        $Decode = $Prefill = $PromptT = $GenT = ''
        $J = $null
        try { $J = $Text | ConvertFrom-Json } catch { $J = $null }
        if ($null -ne $J) {
            # Strata JSON metrics (build 0.1.84+): live gauges + cumulative totals
            if ($null -ne $J.live.tok_s)               { $Decode  = $J.live.tok_s }
            if ($null -ne $J.live.prefill_tok_s_mean) { $Prefill = $J.live.prefill_tok_s_mean }
            if ($null -ne $J.totals.prompt_tokens)    { $PromptT = $J.totals.prompt_tokens }
            if ($null -ne $J.totals.output_tokens)    { $GenT    = $J.totals.output_tokens }
        } else {
            # Fallback: Prometheus text format
            $Decode  = [regex]::Match($Text, '(?m)^live_tok_s\s+([-\d.eE]+)').Groups[1].Value
            $Prefill = [regex]::Match($Text, '(?m)^live_prefill_tok_s_mean\s+([-\d.eE]+)').Groups[1].Value
            $PromptT = [regex]::Match($Text, '(?m)^vllm:prompt_tokens_total\s+([-\d.eE]+)').Groups[1].Value
            $GenT    = [regex]::Match($Text, '(?m)^vllm:generation_tokens_total\s+([-\d.eE]+)').Groups[1].Value
        }
        if ($Decode -or $Prefill -or $PromptT -or $GenT) {
            $Line = '"{0}",strata,"{1}",{2},"{3}","{4}",{5},{6}' -f `
                (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss'), $Model, $ContextTokens, `
                $Decode, $Prefill, $PromptT, $GenT
            Add-Content -Path $CsvPath -Value $Line
        }
    } catch {
        $misses++
        if ($misses -ge $MaxMisses) { break }   # server gone for ~1 h: stop capturing
    }
    Start-Sleep -Seconds $IntervalSec
}