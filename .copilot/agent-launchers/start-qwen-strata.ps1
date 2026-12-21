<#
.SYNOPSIS
    Starts Strata in the background, sets session-only Copilot CLI env vars,
    and launches GitHub Copilot CLI (Squad + YOLO) inside the current VS Code terminal.
.PARAMETER SessionId
    Optional Copilot CLI session ID or name to resume (passes --resume=<SessionId>).
.PARAMETER ContinueLast
    Optional switch to resume the most recent local session (passes --continue).
.PARAMETER ContextSize
    Context window in tokens (default: 524288 = 512k; use 1048576 for 1M).
    Automatically maps to Strata's --context flag and reserves up to 32768 tokens for output.
.PARAMETER KeepServerAlive
    Keep Strata running in the background after you exit Copilot CLI.
.PARAMETER NoDefaultPrompt
    Skip sending the automatic SESSION_START.md startup prompt.
.PARAMETER Agent
    Custom agent to run (default: "squad"). Use -Agent '' to force none.
.PARAMETER EngineCmd
    Strata CLI command name or full path (default: "strata", resolved from PATH). When it is not on
    PATH, the script falls back to %LOCALAPPDATA%\Strata\terminal\current\bin\strata.cmd.
.PARAMETER DataDir
    Strata data directory holding the model packs (default: D:\Strata-data). When not supplied and
    the default is missing, ~/Documents\Strata and ~/Strata-data are tried.
.PARAMETER ListenerPort
    Server port (default: 8080). Deliberately NOT named -Port so it cannot hijack Copilot's -p flag.
.NOTES
    Hybrid parsing: settings options (engine command, data dir, port) bind through the param()
    block; every other argument (including Copilot flags such as -i, -p, -s, -C, and --yolo) goes
    through the manual parser. Param names avoid the i/p/s/c prefixes so PowerShell prefix-matching
    cannot swallow a Copilot flag.
#>

param(
    [string]$EngineCmd     = "strata",            # NEW: was invoked as bare "strata" everywhere below
    [string]$DataDir       = "D:\Strata-data",    # NEW: was hardcoded $StrataDataDir below
    [int]$ListenerPort     = 8080                 # NEW: was hardcoded $Port below
)

$SessionId       = $null
$ContinueLast    = $false
$ContextSize     = 524288
$KeepServerAlive = $false
$NoDefaultPrompt = $false
$Agent           = "squad"
$ExtraCopilotArgs = New-Object System.Collections.Generic.List[string]

for ($i = 0; $i -lt $args.Count; $i++) {
    $arg = [string]$args[$i]
    $name = $arg
    $inline = $null
    if ($arg -match '^-([A-Za-z]+):(.*)$') {
        $name = "-$($Matches[1])"
        $inline = $Matches[2]
    }

    if ($name -in '-SessionId', '-ContextSize', '-Agent') {
        if (-not [string]::IsNullOrEmpty($inline)) {
            $value = $inline
        } elseif ($i + 1 -lt $args.Count) {
            $i++
            $value = [string]$args[$i]
        } else {
            throw "$name needs a value."
        }
        switch ($name) {
            '-SessionId' { $SessionId = $value }
            '-Agent'     { $Agent = $value }
            '-ContextSize' {
                $parsed = 0
                if (-not [int]::TryParse($value, [ref]$parsed) -or $parsed -le 0) {
                    throw "-ContextSize needs a positive whole number of tokens, not '$value'."
                }
                $ContextSize = $parsed
            }
        }
    } elseif ($name -in '-ContinueLast', '-KeepServerAlive', '-NoDefaultPrompt') {
        switch ($name) {
            '-ContinueLast'    { $ContinueLast = $true }
            '-KeepServerAlive' { $KeepServerAlive = $true }
            '-NoDefaultPrompt' { $NoDefaultPrompt = $true }
        }
    } else {
        $ExtraCopilotArgs.Add($arg)
    }
}

$ErrorActionPreference = "Stop"

# --- Strata Paths & Model Config (EngineCmd/DataDir/ListenerPort are script parameters) ---
# NEW: auto-detect the strata CLI only when the default name is not on PATH and no -EngineCmd given
if (-not $PSBoundParameters.ContainsKey('EngineCmd') -and -not (Get-Command $EngineCmd -ErrorAction SilentlyContinue)) {
    $FallbackCmd = Join-Path $env:LOCALAPPDATA "Strata\terminal\current\bin\strata.cmd"
    if (Test-Path $FallbackCmd) {
        $EngineCmd = $FallbackCmd
        Write-Host "strata not on PATH; using $EngineCmd (pass -EngineCmd to override)." -ForegroundColor Yellow
    }
}
# NEW: aliases so the rest of the script keeps using $StrataDataDir / $Port unchanged
$StrataDataDir  = $DataDir
$Family         = "qwen4-35b-a3b"
$ModelPack      = "ud-iq4_xs"
$KvCache        = "q4_0"
$Port           = $ListenerPort
# NEW: auto-detect the data dir only when -DataDir was NOT supplied and the default is missing
if (-not $PSBoundParameters.ContainsKey('DataDir') -and -not (Test-Path $DataDir)) {
    foreach ($Candidate in @((Join-Path $HOME "Documents\Strata"), (Join-Path $HOME "Strata-data"))) {
        if (Test-Path $Candidate) {
            $DataDir = $Candidate
            $StrataDataDir = $DataDir
            Write-Host "Auto-detected Strata data dir at $StrataDataDir (pass -DataDir to override)." -ForegroundColor Yellow
            break
        }
    }
}
$BaseUrl        = "http://127.0.0.1:$Port/v1"
$HealthUrl      = "http://127.0.0.1:$Port/health"
$ModelsUrl      = "$BaseUrl/models"

$DefaultPrompt  = "Hi Squad, This is a new session so please start by loading my session state starting with .copilot/SESSION_START.md, .copilot/plan.md and .copilot/handoff.md, then review the latest checkpoint and provide me with the current list of tasks we need to work on in order of priority."

# Convert numeric token count to Strata's --context format (e.g., 524288 -> 512k)
$StrataContext = if ($ContextSize % 1024 -eq 0) { "$([int]($ContextSize / 1024))k" } else { "$ContextSize" }

function Stop-StrataInstance {
    Write-Host "`nStopping background Strata server (freeing VRAM/RAM)..." -ForegroundColor Cyan
    # NEW: invoke the (possibly parameterised/fallback) strata CLI instead of bare "strata"
    try { & $EngineCmd stop --port $Port 2>$null } catch {}
    $PortOwners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($PidToKill in $PortOwners) {
        if (-not $PidToKill -or $PidToKill -le 0) { continue }
        # NEW: identity check before killing - the old code killed ANY process listening on the
        # port. Only stop processes that look like Strata (name "strata*" or executable under
        # %LOCALAPPDATA%\Strata - the server runs as the bundled python there); anything else is
        # reported and left running.
        $Proc = Get-Process -Id $PidToKill -ErrorAction SilentlyContinue
        if (-not $Proc) { continue }
        $LooksLikeStrata = ($Proc.ProcessName -like "strata*") -or
                           ($Proc.Path -and ($Proc.Path -like "$env:LOCALAPPDATA\Strata\*"))
        if ($LooksLikeStrata) {
            Stop-Process -Id $PidToKill -Force -ErrorAction SilentlyContinue
        } else {
            Write-Warning ("Port $Port is held by PID $PidToKill ($($Proc.ProcessName), $($Proc.Path)) " +
                "which does not look like Strata; leaving it running.")
        }
    }
}

# --- Warn if offline resume will hit Copilot's fusionTier bug ---
if ($SessionId -or $ContinueLast) {
    $CopilotHome   = if ($env:COPILOT_HOME) { $env:COPILOT_HOME } else { Join-Path $HOME ".copilot" }
    $SettingsFile  = Join-Path $CopilotHome "settings.json"
    $HasFusionTier = $false
    if (Test-Path $SettingsFile) {
        try { $HasFusionTier = [bool](Get-Content $SettingsFile -Raw | ConvertFrom-Json).fusionTier } catch {}
    }
    if ($HasFusionTier) {
        Write-Warning ("Resuming offline will most likely fail: $SettingsFile sets fusionTier, and Copilot CLI then " +
            "rejects every resume without a GitHub account ('Auto is unavailable for this account'), even with --model. " +
            "Start a fresh offline session instead (omit -SessionId/-ContinueLast).")
    }
}

$StartedByScript = $false
$PerfJob         = $null   # NEW: background /metrics perf-capture job (see below); stopped in finally

try {
    # --- Start Strata in Background (if not already listening on $Port) ---
    $ServerReady = $false
    try {
        $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 1 -ErrorAction Stop
        if ($resp.StatusCode -eq 200) {
            $ServerReady = $true
            Write-Host "Reusing existing Strata server on port $Port (token limits assume -ContextSize $ContextSize)..." -ForegroundColor Cyan
        }
    } catch {
        Write-Host "Starting Strata ($Family / $ModelPack | $StrataContext | $KvCache KV | Vision CPU)..." -ForegroundColor Cyan
        # NEW (rec2): --tune quick = one-time ~20 min calibration per model/context on this card;
        # already-tuned choices reuse the stored result, so later launches skip re-measuring.
        # NEW: invoke the (possibly parameterised/fallback) strata CLI instead of bare "strata"
        & $EngineCmd launch `
            --family $Family `
            --model $ModelPack `
            --context $StrataContext `
            --kv $KvCache `
            --vision cpu `
            --data-dir $StrataDataDir `
            --access local `
            --port $Port `
            --no-tui `
            --yes `
            --tune quick `
            --set vram-reserve-mib=650 `
            --set kv-resident=16384 `
            --set prefill=4096 `
            --set STRATA_PIN_BY_NEED=1

        $StartedByScript = $true

        $MaxAttempts = 120
        $Attempt = 0
        while (-not $ServerReady -and $Attempt -lt $MaxAttempts) {
            try {
                $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
                if ($resp.StatusCode -eq 200) { $ServerReady = $true }
            } catch {
                Write-Host "." -NoNewline -ForegroundColor DarkGray
                Start-Sleep -Seconds 2
                $Attempt++
            }
        }
        if (-not $ServerReady) {
            throw "Timed out waiting for Strata to respond at $HealthUrl"
        }
        Write-Host "`nStrata ready!" -ForegroundColor Green
    }

    # --- Detect exact model ID exposed by Strata ---
    try {
        $ModelsResponse = Invoke-RestMethod -Uri $ModelsUrl -TimeoutSec 5
        $ExactModelId   = $ModelsResponse.data[0].id
    } catch {
        $ExactModelId   = "strata"
    }
    Write-Host "Connected model ID: $ExactModelId" -ForegroundColor Cyan

    # Semi-automatic perf capture (Izzy-approved). Polls the server's /metrics endpoint
    # every 30 s in a background job and appends one CSV row per sample to
    # <repo>\temp\agent-launcher-perf\strata-perf.csv (git-ignored). Polling gauges were chosen
    # over a single exit-time counter snapshot because the live tok_s / prefill_tok_s_mean
    # gauges give continuous rate readings even when requests overlap; the token counters are
    # recorded too so exact session averages (counter delta / wall time) can still be computed
    # offline from the first and last rows. Best-effort only: the job swallows its own errors, and
    # the finally block stops it before any cleanup, so capture can never block strata shutdown.
    # The 1440-sample (12 h) cap prevents an orphaned infinite loop if the parent dies abruptly.
    # FIX 2026-12-20: Strata build 0.1.84 serves /metrics as single-line JSON (Content-Type
    # application/json), NOT Prometheus text. The original Prometheus-style regexes therefore
    # never matched, the write branch never ran, and the CSV stayed empty for the whole session.
    # The job now parses JSON first (live.tok_s / live.prefill_tok_s_mean / totals.prompt_tokens /
    # totals.output_tokens) and falls back to the Prometheus regexes only if the response is not
    # JSON, so a future engine that reverts to text format is still captured. Rows are appended
    # with Add-Content (exactly one header, written once when the file is created; each row is
    # flushed by the closing Add-Content call). The documented 8-column schema is unchanged.
    try {
        $RepoRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
        $PerfDir  = Join-Path $RepoRoot 'temp\agent-launcher-perf'
        if (-not (Test-Path $PerfDir)) { New-Item -ItemType Directory -Path $PerfDir -Force | Out-Null }
        $PerfCsv  = Join-Path $PerfDir 'strata-perf.csv'
        $MetricsUrl = "http://127.0.0.1:$Port/metrics"
        $PerfJob = Start-Job -ScriptBlock {
            param($Url, $CsvPath, $Model, $Context)
            $Header = 'UtcTimestamp,Engine,Model,ContextTokens,LiveDecodeTokS,LivePrefillTokS,PromptTokensTotal,GeneratedTokensTotal'
            if (-not (Test-Path $CsvPath)) { Set-Content -Path $CsvPath -Value $Header }
            for ($i = 0; $i -lt 1440; $i++) {
                try {
                    $Text = (Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 5).Content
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
                            (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss'), $Model, $Context, `
                            $Decode, $Prefill, $PromptT, $GenT
                        Add-Content -Path $CsvPath -Value $Line
                    }
                } catch { }   # server not up yet / transient scrape failure: just try again next tick
                Start-Sleep -Seconds 30
            }
        } -ArgumentList $MetricsUrl, $PerfCsv, $ExactModelId, $StrataContext
        if ($PerfJob.State -eq 'Failed') {
            Write-Warning "Perf capture job failed to start (launcher unaffected): $(($PerfJob | Receive-Job -ErrorAction SilentlyContinue) -join ' ')"
            $PerfJob = $null
        } else {
            Write-Host "Perf capture running -> $PerfCsv (30 s samples)" -ForegroundColor DarkGray
        }
    } catch {
        Write-Warning "Perf capture could not start (launcher unaffected): $_"
        $PerfJob = $null
    }

    # --- Set Session-Only Environment Variables for Copilot CLI ---
    $env:COPILOT_PROVIDER_TYPE     = "openai"
    $env:COPILOT_PROVIDER_BASE_URL = $BaseUrl
    $env:COPILOT_PROVIDER_API_KEY  = "strata-local"
    $env:COPILOT_MODEL             = $ExactModelId
    # Declares image-input capability for the BYOK model: the Copilot CLI treats BYOK/local
    # models as text-only otherwise, so images returned by tools would never reach the model.
    $env:COPILOT_PROVIDER_VISION   = "true"
    $env:COPILOT_OFFLINE           = "true"
    $env:SQUAD_OFFLINE             = "true"

    # Reserve output headroom so Copilot compacts before overflowing the server window
    $MaxOutputTokens = [math]::Min(32768, [int]($ContextSize / 4))
    $env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS = "$MaxOutputTokens"
    $env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS = "$($ContextSize - $MaxOutputTokens)"

    # --- Build Copilot CLI Arguments ---
    $CopilotArgs = @("--model", $ExactModelId, "--yolo")

    if ($Agent) {
        $CopilotArgs += @("--agent", $Agent)
    }

    if ($SessionId) {
        $CopilotArgs += "--resume=$SessionId"
    } elseif ($ContinueLast) {
        $CopilotArgs += "--continue"
    }

    # Inject default SESSION_START prompt unless resuming or user passed their own -i / -p
    $UserSuppliedPrompt = ($ExtraCopilotArgs -contains '-i') -or ($ExtraCopilotArgs -contains '--interactive') -or
                          ($ExtraCopilotArgs -contains '-p') -or ($ExtraCopilotArgs -contains '--prompt')
    if (-not $NoDefaultPrompt -and -not $SessionId -and -not $ContinueLast -and -not $UserSuppliedPrompt) {
        $CopilotArgs += @("-i", $DefaultPrompt)
    }

    if ($ExtraCopilotArgs.Count -gt 0) {
        $CopilotArgs += $ExtraCopilotArgs.ToArray()
    }

    # --- Launch Copilot CLI ---
    copilot @CopilotArgs

} finally {
    # NEW: stop the perf-capture job FIRST and best-effort, so it can never prevent the env
    # cleanup or the strata shutdown below from running.
    if ($PerfJob) {
        try {
            Stop-Job $PerfJob -ErrorAction SilentlyContinue
            Remove-Job $PerfJob -Force -ErrorAction SilentlyContinue
        } catch { Write-Warning "Perf job cleanup failed (cleanup continues): $_" }
    }

    # Always restore normal VS Code terminal environment on exit
    Remove-Item Env:COPILOT_PROVIDER_TYPE, Env:COPILOT_PROVIDER_BASE_URL, Env:COPILOT_PROVIDER_API_KEY, Env:COPILOT_MODEL, Env:COPILOT_PROVIDER_VISION, Env:COPILOT_OFFLINE, Env:SQUAD_OFFLINE, Env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS, Env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS -ErrorAction SilentlyContinue

    if ($StartedByScript -and -not $KeepServerAlive) {
        Stop-StrataInstance
    }
}
