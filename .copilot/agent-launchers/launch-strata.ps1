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
    REQUIRED (except with -StopServer). Path of the JSON handoff file to write for the main launcher.
.PARAMETER StopServer
    Stop-only mode: shut down the Strata server on -ListenerPort and its whole process tree
    (supervisor, server, engine, picture reader) via "strata launch --stop", wait for every
    process to exit, force-stop any survivor, then exit. Used by launch-copilot.ps1 cleanup.
.PARAMETER Tune
    Run Strata's quick speed tuning before the model starts (--tune quick; about 10 minutes on
    this card); the default is --tune skip. Either way Strata applies any tuning result it saved
    earlier for these choices. Reach it as launch-copilot.ps1 -Provider strata -Tune (the main
    launcher forwards options it does not know to this script).
.NOTES
    Phase 1 of the launcher consolidation (owner-approved 2026-12-21). The tuned
    start-qwen-strata.ps1 remains the working launcher until this path is proven.
    Manual parsing only, deliberately NO param() block (see launch-copilot.ps1 .NOTES):
    a param() block makes PowerShell bind forwarded Copilot values such as --prompt
    positionally to the first parameter.
    Engine (2026-12-22): passes --set STRATA_PREFILL_LAYER_MAJOR=0 (engine 0.1.89 crashes on
    long prompts on this card without it) and, when an engine is installed, an empty folder as
    the launch's --feed so "strata launch" never downloads a newer engine; update deliberately
    with "strata update". See index.md "Engine notes".
#>

$ErrorActionPreference = "Stop"

# --- Parser: own options bind here; anything unrecognized is passed through to copilot
#     via the handoff (the main launcher decides how to forward it) ---
$EngineCmd    = "strata"
$DataDir      = "D:\Strata-data"
$ListenerPort = 8080
$ContextSize  = 524288
$HandoffPath  = $null
$StopServer   = $false
$Tune         = $false
$ExtraCopilotArgs = New-Object System.Collections.Generic.List[string]
for ($i = 0; $i -lt $args.Count; $i++) {
    $arg = [string]$args[$i]
    $name = $arg
    $inline = $null
    if ($arg -match '^--?([A-Za-z]+):(.*)$') {
        $name = "-$($Matches[1])"
        $inline = $Matches[2]
    }
    if ($name -eq '-StopServer') {
        $StopServer = $true
    } elseif ($name -eq '-Tune') {
        $Tune = $true
    } elseif ($name -in '-EngineCmd', '-DataDir', '-ListenerPort', '-ContextSize', '-HandoffPath') {
        if (-not [string]::IsNullOrEmpty($inline)) { $value = $inline }
        elseif ($i + 1 -lt $args.Count) { $i++; $value = [string]$args[$i] }
        else { throw "$name needs a value." }
        switch ($name) {
            '-EngineCmd'     { $EngineCmd = $value }
            '-DataDir'       { $DataDir = $value }
            '-HandoffPath'   { $HandoffPath = $value }
            default {
                # -ListenerPort / -ContextSize: positive whole numbers only
                $parsed = 0
                if (-not [int]::TryParse($value, [ref]$parsed) -or $parsed -le 0) {
                    throw "$name needs a positive whole number, not '$value'."
                }
                if ($name -eq '-ListenerPort') { $ListenerPort = $parsed } else { $ContextSize = $parsed }
            }
        }
    } else {
        $ExtraCopilotArgs.Add($arg)
    }
}
if (-not $StopServer -and [string]::IsNullOrEmpty($HandoffPath)) {
    throw "-HandoffPath is required (launch-strata.ps1 is called by launch-copilot.ps1 -Provider strata)."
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

function Test-IsStrataProcess {
    # Identity rule shared by cleanup and server reuse: a process counts as Strata only if it is
    # named strata* or runs from %LOCALAPPDATA%\Strata (the server is Strata's bundled python.exe).
    param($P)
    $StrataRoot = Join-Path $env:LOCALAPPDATA 'Strata\'
    return [bool]($P -and (($P.Name -like 'strata*') -or
        ($P.ExecutablePath -and $P.ExecutablePath.StartsWith($StrataRoot, [StringComparison]::OrdinalIgnoreCase))))
}

function Get-PortListenerProcess {
    param([int]$ListenPort)
    $OwnerPid = Get-NetTCPConnection -LocalPort $ListenPort -State Listen -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty OwningProcess
    if (-not $OwnerPid) { return $null }
    return Get-CimInstance Win32_Process -Filter "ProcessId=$OwnerPid" -ErrorAction SilentlyContinue
}

function Get-StrataEngineInUse {
    # The installed Qwen (q4_lite shape) engine "strata launch" will run, from Strata's own JSON
    # listing; $null when none is installed or the listing cannot be read.
    param([string]$FeedDir)
    $ErrorActionPreference = 'Continue'   # local: a strata stderr line must not throw (PS 5.1)
    try {
        $Json = (& $EngineCmd components engines --json --feed $FeedDir 2>$null) -join "`n" | ConvertFrom-Json
        return @($Json.families | Where-Object { $_.shape -eq 'q4_lite' } | ForEach-Object { $_.engines } |
            Where-Object { $_.active }) | Select-Object -First 1
    } catch { return $null }
}

function Get-StrataProcessTree {
    # A Strata server is a process TREE: a supervisor python.exe -> the python.exe listening on the
    # port -> strata.exe (engine) + strata-vision.exe (picture reader). Stopping only the listener
    # leaves the supervisor and engine running (VRAM/RAM held, and the supervisor can restart it).
    # Find the listener, climb to the top-most Strata ancestor, then collect every descendant.
    # A non-Strata port owner (see Test-IsStrataProcess) is reported and left running.
    param([int]$ListenPort)
    $All  = @(Get-CimInstance Win32_Process -ErrorAction SilentlyContinue)
    $ById = @{}
    foreach ($P in $All) { $ById[[int]$P.ProcessId] = $P }
    $Tree = New-Object System.Collections.Generic.List[object]
    $Owners = @(Get-NetTCPConnection -LocalPort $ListenPort -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique)
    foreach ($OwnerPid in $Owners) {
        $Node = $ById[[int]$OwnerPid]
        if (-not (Test-IsStrataProcess $Node)) {
            if ($Node) { Write-Warning "Port $ListenPort is held by PID $OwnerPid ($($Node.Name)) which does not look like Strata; leaving it running." }
            continue
        }
        while ($true) {
            # Creation-time check guards against a recycled parent PID.
            $Parent = $ById[[int]$Node.ParentProcessId]
            if (-not (Test-IsStrataProcess $Parent) -or $Parent.CreationDate -gt $Node.CreationDate) { break }
            $Node = $Parent
        }
        $Queue = New-Object System.Collections.Generic.Queue[object]
        $Queue.Enqueue($Node)
        while ($Queue.Count -gt 0) {
            $Cur = $Queue.Dequeue()
            if (@($Tree | Where-Object { $_.ProcessId -eq $Cur.ProcessId }).Count) { continue }
            $Tree.Add($Cur)   # breadth-first: parents before children
            foreach ($Child in $All) {
                if ($Child.ParentProcessId -eq $Cur.ProcessId -and $Child.CreationDate -ge $Cur.CreationDate) { $Queue.Enqueue($Child) }
            }
        }
    }
    return $Tree.ToArray()
}

function Test-ProcessAlive {
    # Same PID AND same start time, so a recycled PID is never mistaken for the original process.
    param($P)
    $Live = Get-Process -Id $P.ProcessId -ErrorAction SilentlyContinue
    if (-not $Live) { return $false }
    try { return ([math]::Abs(($Live.StartTime - $P.CreationDate).TotalSeconds) -lt 2) } catch { return $true }
}

function Stop-StrataInstance {
    # Only ever called for a server THIS script started (or on its own failure path).
    Write-Host "`nStopping background Strata server and engine (freeing VRAM/RAM)..." -ForegroundColor Cyan
    $ErrorActionPreference = 'Continue'   # local: a strata stderr line must not abort shutdown (PS 5.1 + 2>&1)
    $Tree = @(Get-StrataProcessTree -ListenPort $Port)
    # 1. Strata's own shutdown ("strata stop" does not exist in this CLI; "strata launch --stop"
    #    stops what "strata launch" started: supervisor, server, engine and picture reader).
    try { & $EngineCmd launch --stop 2>&1 | ForEach-Object { Write-Host "  $_" -ForegroundColor DarkGray } } catch {}
    # 2. Wait for every process recorded above to exit.
    $Alive = @()
    $Deadline = (Get-Date).AddSeconds(30)
    do {
        $Alive = @($Tree | Where-Object { Test-ProcessAlive $_ })
        if ($Alive.Count -eq 0) { break }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $Deadline)
    # 3. Fallback: force-stop what is left, top of the tree first so the supervisor cannot restart the engine.
    foreach ($P in $Alive) {
        Write-Warning "Strata process $($P.ProcessId) ($($P.Name)) did not exit; stopping it."
        Stop-Process -Id $P.ProcessId -Force -ErrorAction SilentlyContinue
    }
    if ($Alive.Count) { Start-Sleep -Seconds 2 }
    $Left = @($Tree | Where-Object { Test-ProcessAlive $_ })
    $PortHeld = @(Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue).Count -gt 0
    if ($Left.Count -or $PortHeld) {
        Write-Warning ("Strata cleanup incomplete: processes still running: $(@($Left | ForEach-Object { "$($_.ProcessId) ($($_.Name))" }) -join ', '); port $Port held: $PortHeld.")
    } else {
        Write-Host ("Strata stopped: $($Tree.Count) process(es) exited (" + (@($Tree | Group-Object Name | ForEach-Object { "$($_.Name) x$($_.Count)" }) -join ', ') + "), port $Port is free.") -ForegroundColor Green
    }
}

# --- Stop-only mode: launch-copilot.ps1 calls this (via the handoff lifecycle) when copilot exits ---
if ($StopServer) {
    Stop-StrataInstance
    return
}

$StartedByScript = $false
try {
    # --- Start Strata (if not already listening) + readiness wait (cap 120 polls) ---
    $ServerReady = $false
    $HealthOk = $false
    try {
        $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 1 -ErrorAction Stop
        $HealthOk = ($resp.StatusCode -eq 200)
    } catch { }
    if ($HealthOk) {
        # Reuse only a Strata server: any server answering /health (e.g. llama-server) used to be
        # treated as Strata. Decided outside the health try/catch so this throw cannot start a server.
        $Listener = Get-PortListenerProcess -ListenPort $Port
        if (-not (Test-IsStrataProcess $Listener)) {
            $Who = if ($Listener) { "$($Listener.Name) (PID $($Listener.ProcessId))" } else { 'a process that could not be identified' }
            throw "Port $Port answers but is held by $Who, not Strata. Stop that server (or pass -ListenerPort) and run this again."
        }
        $ServerReady = $true
        Write-Host "Reusing existing Strata server on port $Port..." -ForegroundColor Cyan
    } else {
        Write-Host "Starting Strata ($Family / $ModelPack | $StrataContext | $KvCache KV | Vision CPU)..." -ForegroundColor Cyan
        # Engine-update guard: "strata launch" downloads and switches to a newer engine from the
        # signed feed whenever the engine in use is not pinned, and Strata never pins its newest
        # engine (that is how the untested 0.1.89 arrived unannounced). Naming an empty folder as
        # this launch's feed makes that check find no feed, and Strata then runs the installed
        # engine. A folder feed is never remembered, so a deliberate "strata update" still works.
        # With no engine installed (first run) the real feed is used so launch can install one.
        $NoFeedDir = Join-Path $env:TEMP 'strata-launch-no-feed'
        New-Item -ItemType Directory -Path $NoFeedDir -Force | Out-Null
        $EngineInUse = Get-StrataEngineInUse -FeedDir $NoFeedDir
        $FeedGuardArgs = @()
        if ($EngineInUse) {
            $FeedGuardArgs = @('--feed', $NoFeedDir)
            Write-Host ("Strata engine $($EngineInUse.version)$(if ($EngineInUse.pinned) { ' (pinned)' }); launch-time engine " +
                "downloads are blocked (run 'strata update' to update deliberately).") -ForegroundColor DarkGray
        } else {
            Write-Warning "No installed Strata engine was found; this launch may download one from the update feed."
        }
        # STRATA_PREFILL_LAYER_MAJOR=0 (2026-12-22): engine 0.1.89 auto-enables layer-major prefill
        # for long prompts and then crashes on this RTX 5070 (CUDA illegal memory access), even with
        # Strata's defaults; with it off, 0.1.89 passed 62K-token prompts at ~2,230 tok/s.
        # Tuning: --tune skip unless -Tune. Strata stores only a decisive tune; on 0.1.89 every
        # quick tune here ended "busy PC" (stores nothing), so each launch re-measured ~10 min.
        # Any saved tuning for these choices is still applied at start (--tune skip included).
        $TuneMode = if ($Tune) { 'quick' } else { 'skip' }
        if ($Tune) {
            Write-Host "Tuning requested (-Tune): Strata measures settings before starting (about 10 minutes)." -ForegroundColor DarkGray
        }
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
            --tune $TuneMode `
            --set vram-reserve-mib=650 `
            --set kv-resident=16384 `
            --set prefill=4096 `
            --set STRATA_PIN_BY_NEED=1 `
            --set STRATA_PREFILL_LAYER_MAJOR=0 `
            @FeedGuardArgs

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

    # --- Perf-capture paths (the poller itself starts after the handoff exists, see below) ---
    $RepoRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    $PerfDir  = Join-Path $RepoRoot 'temp\agent-launcher-perf'
    if (-not (Test-Path $PerfDir)) { New-Item -ItemType Directory -Path $PerfDir -Force | Out-Null }
    $PerfCsv     = Join-Path $PerfDir 'strata-perf.csv'
    $PerfScript  = Join-Path $PSScriptRoot 'launch-strata-perf.ps1'
    $PollerStarted = $false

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
            # The main launcher stops a server this script started by running
            # "& stopScript @stopArgs" (full process-tree shutdown, see Stop-StrataInstance).
            startedByScript = $StartedByScript
            port            = $Port
            stopScript      = $PSCommandPath
            stopArgs        = @('-StopServer', '-EngineCmd', $EngineCmd, '-ListenerPort', "$Port")
        }
        perf            = [ordered]@{
            csvPath       = $PerfCsv
            pollerStarted = $PollerStarted
        }
        extraCopilotArgs = @($ExtraCopilotArgs)
        handoffUtc        = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss')
    }
    $Utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($HandoffPath, ($Handoff | ConvertTo-Json -Depth 6), $Utf8NoBom)
    Write-Host "Handoff written -> $HandoffPath" -ForegroundColor Green

    # --- Detached perf-capture poller (capture infrastructure only; no tuning params) ---
    # Started only now: the poller exits on its first check when the handoff file it watches does
    # not exist yet, so starting it before the handoff was written could end capture at once.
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
        $Handoff.perf.pollerStarted = $true
        [System.IO.File]::WriteAllText($HandoffPath, ($Handoff | ConvertTo-Json -Depth 6), $Utf8NoBom)
        Write-Host "Perf capture running -> $PerfCsv (30 s samples, exits when handoff removed)" -ForegroundColor DarkGray
    } catch {
        Write-Warning "Perf capture could not start (server/session unaffected): $_"
    }
} catch {
    # Failure before a successful handoff: never leave a server this script started behind.
    if ($StartedByScript -and -not (Test-Path $HandoffPath)) {
        Stop-StrataInstance
    }
    throw
}