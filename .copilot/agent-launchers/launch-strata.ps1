<#
.SYNOPSIS
    Strata provider script for the consolidated launcher path (launch-copilot.ps1).

    Owns the Strata server lifecycle ONLY: start-or-reuse, readiness wait, model-ID
    read-back, detached perf-capture poller, and a JSON handoff file that the main
    launcher (launch-copilot.ps1) consumes to write the copilot providers config and
    launch copilot. This script never launches copilot and never stops a server it
    did not start (except on its own failure, see cleanup).

.PARAMETER EngineCmd
    Strata CLI command name or full path (default "strata" from PATH, with the
    %LOCALAPPDATA%\Strata\terminal\current\bin\strata.cmd fallback).
.PARAMETER DataDir
    Strata data directory (default D:\Strata-data, auto-detected when missing).
.PARAMETER ListenerPort
    Server port (default 8080).
.PARAMETER ContextSize
    Context window in tokens (default 524288).
.PARAMETER HandoffPath
    REQUIRED. Path of the JSON handoff file to write for the main launcher.
.NOTES
    Phase 1 of the launcher consolidation (owner-approved 2026-12-21). The tuned
    start-qwen-strata.ps1 remains the working launcher until this path is proven.
#>
param(
    [string]$EngineCmd    = "strata",
    [string]$DataDir      = "D:\Strata-data",
    [int]$ListenerPort    = 8080,
    [int]$ContextSize     = 524288,
    [Parameter(Mandatory)][string]$HandoffPath
)

$ErrorActionPreference = "Stop"

# --- Parser: own options bind here; anything unrecognized is passed through to copilot
#     via the handoff (the main launcher decides how to forward it) ---
$ExtraCopilotArgs = New-Object System.Collections.Generic.List[string]
for ($i = 0; $i -lt $args.Count; $i++) {
    $arg = [string]$args[$i]
    $name = $arg
    $inline = $null
    if ($arg -match '^--?([A-Za-z]+):(.*)$') {
        $name = "-$($Matches[1])"
        $inline = $Matches[2]
    }
    if ($name -in '-EngineCmd', '-DataDir', '-ListenerPort', '-ContextSize', '-HandoffPath') {
        if (-not [string]::IsNullOrEmpty($inline)) { $value = $inline }
        elseif ($i + 1 -lt $args.Count) { $i++; $value = [string]$args[$i] }
        else { throw "$name needs a value." }
        switch ($name) {
            '-EngineCmd'     { $EngineCmd = $value }
            '-DataDir'       { $DataDir = $value }
            '-ListenerPort'  { $ListenerPort = [int]$value }
            '-ContextSize'   { $ContextSize = [int]$value }
            '-HandoffPath'   { $HandoffPath = $value }
        }
    } else {
        $ExtraCopilotArgs.Add($arg)
    }
}

# --- Strata paths & model config (same auto-detection behaviour as the tuned script) ---
if (-not (Get-Command $EngineCmd -ErrorAction SilentlyContinue)) {
    $FallbackCmd = Join-Path $env:LOCALAPPDATA "Strata\terminal\current\bin\strata.cmd"
    if (Test-Path $FallbackCmd) {
        $EngineCmd = $FallbackCmd
        Write-Host "strata not on PATH; using $EngineCmd (pass -EngineCmd to override)." -ForegroundColor Yellow
    }
}
$StrataDataDir = $DataDir
$Family        = "qwen4-35b-a3b"
$ModelPack     = "ud-iq4_xs"
$KvCache       = "q4_0"
$Port          = $ListenerPort
if (-not (Test-Path $DataDir)) {
    foreach ($Candidate in @((Join-Path $HOME "Documents\Strata"), (Join-Path $HOME "Strata-data"))) {
        if (Test-Path $Candidate) {
            $DataDir = $Candidate
            $StrataDataDir = $DataDir
            Write-Host "Auto-detected Strata data dir at $StrataDataDir (pass -DataDir to override)." -ForegroundColor Yellow
            break
        }
    }
}
$BaseUrl    = "http://127.0.0.1:$Port/v1"
$HealthUrl  = "http://127.0.0.1:$Port/health"
$ModelsUrl  = "$BaseUrl/models"
$MetricsUrl = "http://127.0.0.1:$Port/metrics"

# Convert numeric token count to Strata's --context format (e.g., 524288 -> 512k)
$StrataContext = if ($ContextSize % 1024 -eq 0) { "$([int]($ContextSize / 1024))k" } else { "$ContextSize" }

function Stop-StrataInstance {
    # Only ever called for a server THIS script started (or on its own failure path).
    Write-Host "`nStopping background Strata server (freeing VRAM/RAM)..." -ForegroundColor Cyan
    try { & $EngineCmd stop --port $Port 2>$null } catch {}
    $PortOwners = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique
    foreach ($PidToKill in $PortOwners) {
        if (-not $PidToKill -or $PidToKill -le 0) { continue }
        # Identity check before killing: only processes that look like Strata
        # (name "strata*" or executable under %LOCALAPPDATA%\Strata); anything else is left running.
        $Proc = Get-Process -Id $PidToKill -ErrorAction SilentlyContinue
        if (-not $Proc) { continue }
        $LooksLikeStrata = ($Proc.ProcessName -like "strata*") -or
                           ($Proc.Path -and ($Proc.Path -like "$env:LOCALAPPDATA\Strata\*"))
        if ($LooksLikeStrata) {
            Stop-Process -Id $PidToKill -Force -ErrorAction SilentlyContinue
        } else {
            Write-Warning ("Port $Port is held by PID $PidToKill ($($Proc.ProcessName)) which does not look like Strata; leaving it running.")
        }
    }
}

$StartedByScript = $false
try {
    # --- Start Strata (if not already listening) + readiness wait (cap 120 polls) ---
    $ServerReady = $false
    try {
        $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 1 -ErrorAction Stop
        if ($resp.StatusCode -eq 200) {
            $ServerReady = $true
            Write-Host "Reusing existing Strata server on port $Port..." -ForegroundColor Cyan
        }
    } catch {
        Write-Host "Starting Strata ($Family / $ModelPack | $StrataContext | $KvCache KV | Vision CPU)..." -ForegroundColor Cyan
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

    # --- Detect exact model ID exposed by the server ---
    try {
        $ExactModelId = (Invoke-RestMethod -Uri $ModelsUrl -TimeoutSec 5).data[0].id
    } catch {
        $ExactModelId = "strata"
    }
    Write-Host "Connected model ID: $ExactModelId" -ForegroundColor Cyan

    # --- Detached perf-capture poller (capture infrastructure only; no tuning params) ---
    $RepoRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    $PerfDir  = Join-Path $RepoRoot 'temp\agent-launcher-perf'
    if (-not (Test-Path $PerfDir)) { New-Item -ItemType Directory -Path $PerfDir -Force | Out-Null }
    $PerfCsv     = Join-Path $PerfDir 'strata-perf.csv'
    $PerfScript  = Join-Path $PSScriptRoot 'launch-strata-perf.ps1'
    $PollerStarted = $false
    try {
        Start-Process -FilePath "powershell.exe" -WindowStyle Hidden -ArgumentList @(
            '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PerfScript`"",
            '-Url', "`"$MetricsUrl`"",
            '-CsvPath', "`"$PerfCsv`"",
            '-Model', "`"$ExactModelId`"",
            '-ContextTokens', "$ContextSize",
            '-WatchPath', "`"$HandoffPath`""
        ) | Out-Null
        $PollerStarted = $true
        Write-Host "Perf capture running -> $PerfCsv (30 s samples, exits when handoff removed)" -ForegroundColor DarkGray
    } catch {
        Write-Warning "Perf capture could not start (server/session unaffected): $_"
    }

    # --- Token limits (same derivation as the tuned script) ---
    $MaxOutputTokens = [math]::Min(32768, [int]($ContextSize / 4))

    # --- Write the JSON handoff for the main launcher (UTF-8 no BOM) ---
    $Handoff = [ordered]@{
        providerName    = 'strata'
        providerType    = 'openai'
        baseUrl         = $BaseUrl
        modelId         = $ExactModelId
        wireModel       = $ExactModelId
        contextTokens   = $ContextSize
        maxPromptTokens = ($ContextSize - $MaxOutputTokens)
        maxOutputTokens = $MaxOutputTokens
        vision          = $true
        wireApi         = 'completions'
        auth            = [ordered]@{ apiKey = 'strata-local' }
        lifecycle       = [ordered]@{
            startedByScript     = $StartedByScript
            engineCmd           = $EngineCmd
            port                = $Port
            stopCommand         = @($EngineCmd, 'stop', '--port', "$Port")
            portKillNamePattern = 'strata*'
        }
        perf            = [ordered]@{
            csvPath       = $PerfCsv
            pollerStarted = $PollerStarted
        }
        extraCopilotArgs = @($ExtraCopilotArgs)
        handoffUtc        = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss')
    }
    $Json = $Handoff | ConvertTo-Json -Depth 6
    [System.IO.File]::WriteAllText($HandoffPath, $Json, (New-Object System.Text.UTF8Encoding($false)))
    Write-Host "Handoff written -> $HandoffPath" -ForegroundColor Green
} catch {
    # Failure before a successful handoff: never leave a server this script started behind.
    if ($StartedByScript -and -not (Test-Path $HandoffPath)) {
        Stop-StrataInstance
    }
    throw
}