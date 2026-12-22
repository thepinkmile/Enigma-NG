<#
.SYNOPSIS
    Basalt provider script for the consolidated launcher path (launch-copilot.ps1).

    Owns the Basalt server lifecycle ONLY: doctor check, start-or-reuse, readiness
    wait, model-ID read-back, and a JSON handoff file that the main launcher
    (launch-copilot.ps1) consumes to write the copilot providers config and launch
    copilot. This script never launches copilot and never stops a server it did not
    start (except on its own failure, see cleanup).

    Basalt (D:\basalt-v0.9.0, v0.9.0) is a local inference engine (a Strata fork)
    serving the same Qwen4-35B-A3B family through an OpenAI-compatible /v1 endpoint.
    Model pack: NVFP4 (models\Qwen4-35B-A3B-NVFP4.basalt); on this 8 GB card the
    routed experts that do not fit in VRAM stay in system RAM.

.PARAMETER BasaltDir
    Basalt installation directory (default D:\basalt-v0.9.0); the server executable
    is <BasaltDir>\bin\basalt.exe.
.PARAMETER ModelFile
    The .basalt model pack (default <BasaltDir>\models\Qwen4-35B-A3B-NVFP4.basalt).
.PARAMETER ListenerPort
    Server port (default 8080).
.PARAMETER ContextSize
    Context window in tokens (default 524288); basalt accepts up to 1048576.
.PARAMETER KvFormat
    KV cache format (default int8, the format recommended for Qwen4-35B-A3B;
    fp16 and nvfp4 also accepted).
.PARAMETER PleIo
    N-gram table IO mode: direct (default; rows read from the SSD) or ram (table
    locked in RAM; needs a rotational disk or prefers faster reads).
.PARAMETER HandoffPath
    REQUIRED (except with -StopServer). Path of the JSON handoff file to write for
    the main launcher.
.PARAMETER StopServer
    Stop-only mode: shut down the Basalt process tree that listens on
    -ListenerPort, wait for it to exit, force-stop survivors, then exit. Used by
    launch-copilot.ps1 cleanup via the handoff lifecycle.
.PARAMETER SkipDoctor
    Skip the pre-start "basalt doctor" machine check.
.NOTES
    Manual parsing only, deliberately NO param() block (see launch-copilot.ps1
    .NOTES): a param() block makes PowerShell bind forwarded Copilot values such as
    --prompt positionally to the first parameter.
    Machine setup performed 2026-12-22: cuBLAS 13 DLLs (cublas64_13.dll,
    cublasLt64_13.dll) copied from the Strata 0.1.89 engine folder into
    <BasaltDir>\bin\, and "uv sync" run in <BasaltDir> (Python 3.14 .venv).
    No perf poller yet (follow-up); the handoff carries an empty perf section.
#>

$ErrorActionPreference = "Stop"

# --- Parser: own options bind here; anything unrecognized is passed through to copilot
#     via the handoff (the main launcher decides how to forward it) ---
$BasaltDir    = "D:\basalt-v0.9.0"
$ModelFile    = $null
$ListenerPort = 8080
$ContextSize  = 524288
$KvFormat     = "int8"
$PleIo        = "direct"
$HandoffPath  = $null
$StopServer   = $false
$SkipDoctor   = $false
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
    } elseif ($name -eq '-SkipDoctor') {
        $SkipDoctor = $true
    } elseif ($name -in '-BasaltDir', '-ModelFile', '-ListenerPort', '-ContextSize', '-HandoffPath', '-KvFormat', '-PleIo') {
        if (-not [string]::IsNullOrEmpty($inline)) { $value = $inline }
        elseif ($i + 1 -lt $args.Count) { $i++; $value = [string]$args[$i] }
        else { throw "$name needs a value." }
        switch ($name) {
            '-BasaltDir'   { $BasaltDir = $value }
            '-ModelFile'   { $ModelFile = $value }
            '-HandoffPath' { $HandoffPath = $value }
            '-KvFormat'    { $KvFormat = $value }
            '-PleIo'       { $PleIo = $value }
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
    throw "-HandoffPath is required (launch-basalt.ps1 is called by launch-copilot.ps1 -Provider basalt)."
}
if ($KvFormat -notin @('fp16', 'int8', 'nvfp4')) {
    throw "-KvFormat must be one of fp16, int8, nvfp4 (Qwen4-35B-A3B), not '$KvFormat'."
}
if ($PleIo -notin @('direct', 'ram')) {
    throw "-PleIo must be 'direct' or 'ram', not '$PleIo'."
}

# --- Basalt paths ---
$Exe = Join-Path $BasaltDir 'bin\basalt.exe'
if (-not (Test-Path $Exe)) { throw "basalt.exe not found at $Exe (pass -BasaltDir to override)." }
if (-not $ModelFile) { $ModelFile = Join-Path $BasaltDir 'models\Qwen4-35B-A3B-NVFP4.basalt' }
if (-not (Test-Path $ModelFile)) { throw "Model pack not found at $ModelFile (pass -ModelFile to override)." }

$BaseUrl    = "http://127.0.0.1:$ListenerPort/v1"
$HealthUrl  = "http://127.0.0.1:$ListenerPort/health"
$ModelsUrl  = "$BaseUrl/models"
$RepoRoot   = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$PerfDir    = Join-Path $RepoRoot 'temp\agent-launcher-perf'
if (-not (Test-Path $PerfDir)) { New-Item -ItemType Directory -Path $PerfDir -Force | Out-Null }
$ServerLog  = Join-Path $PerfDir 'basalt-server.log'

function Test-IsBasaltProcess {
    # Identity rule shared by cleanup and server reuse: the port listener is the
    # server's python.exe (basalt.exe launches "python -m serve.server" from the
    # install's .venv), so a process counts as Basalt only if it is named basalt*
    # or runs from inside the Basalt installation directory.
    param($P)
    $Root = $BasaltDir.TrimEnd('\') + '\'
    return [bool]($P -and (($P.Name -like 'basalt*') -or
        ($P.ExecutablePath -and $P.ExecutablePath.StartsWith($Root, [StringComparison]::OrdinalIgnoreCase))))
}

function Get-PortListenerProcess {
    param([int]$ListenPort)
    $OwnerPid = Get-NetTCPConnection -LocalPort $ListenPort -State Listen -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty OwningProcess
    if (-not $OwnerPid) { return $null }
    return Get-CimInstance Win32_Process -Filter "ProcessId=$OwnerPid" -ErrorAction SilentlyContinue
}

function Get-BasaltProcessTree {
    # The Basalt server is a small process tree: the hidden powershell wrapper this
    # script started -> basalt.exe -> python.exe (the server on the port) and
    # optionally basalt-vision.exe (the --vision dynamic sidecar). Collect the
    # wrapper (when recorded) plus every descendant of the port listener inside the
    # installation; a non-Basalt port owner is reported and left running.
    param([int]$ListenPort, $RootPid = $null)
    $All  = @(Get-CimInstance Win32_Process -ErrorAction SilentlyContinue)
    $ById = @{}
    foreach ($P in $All) { $ById[[int]$P.ProcessId] = $P }
    $Tree = New-Object System.Collections.Generic.List[object]
    $Seeds = @()
    if ($RootPid) {
        $Node = $ById[[int]$RootPid]
        if ($Node) { $Seeds += $Node }
    }
    foreach ($OwnerPid in @(Get-NetTCPConnection -LocalPort $ListenPort -State Listen -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty OwningProcess -Unique)) {
        $Node = $ById[[int]$OwnerPid]
        if (-not (Test-IsBasaltProcess $Node)) {
            if ($Node) { Write-Warning "Port $ListenPort is held by PID $OwnerPid ($($Node.Name)) which does not look like Basalt; leaving it running." }
            continue
        }
        $Seeds += $Node
    }
    foreach ($Seed in $Seeds) {
        $Queue = New-Object System.Collections.Generic.Queue[object]
        $Queue.Enqueue($Seed)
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

function Stop-BasaltInstance {
    # Only ever called for a server THIS script started (or on its own failure path).
    param([int]$RootPid = 0)
    Write-Host "`nStopping background Basalt server (freeing VRAM/RAM)..." -ForegroundColor Cyan
    $Tree = @(Get-BasaltProcessTree -ListenPort $ListenerPort -RootPid $(if ($RootPid) { $RootPid } else { $null }))
    # Children first so the server exits before its launcher wrapper.
    foreach ($P in @($Tree | Sort-Object { $_.CreationDate } -Descending)) {
        Stop-Process -Id $P.ProcessId -Force -ErrorAction SilentlyContinue
    }
    $Alive = @()
    $Deadline = (Get-Date).AddSeconds(30)
    do {
        $Alive = @($Tree | Where-Object { Test-ProcessAlive $_ })
        if ($Alive.Count -eq 0) { break }
        Start-Sleep -Milliseconds 500
    } while ((Get-Date) -lt $Deadline)
    foreach ($P in $Alive) {
        Write-Warning "Basalt process $($P.ProcessId) ($($P.Name)) did not exit; stopping it."
        Stop-Process -Id $P.ProcessId -Force -ErrorAction SilentlyContinue
    }
    if ($Alive.Count) { Start-Sleep -Seconds 2 }
    $Left = @($Tree | Where-Object { Test-ProcessAlive $_ })
    $PortHeld = @(Get-NetTCPConnection -LocalPort $ListenerPort -State Listen -ErrorAction SilentlyContinue).Count -gt 0
    if ($Left.Count -or $PortHeld) {
        Write-Warning ("Basalt cleanup incomplete: processes still running: $(@($Left | ForEach-Object { "$($_.ProcessId) ($($_.Name))" }) -join ', '); port $ListenerPort held: $PortHeld.")
    } else {
        Write-Host ("Basalt stopped: $($Tree.Count) process(es) exited (" + (@($Tree | Group-Object Name | ForEach-Object { "$($_.Name) x$($_.Count)" }) -join ', ') + "), port $ListenerPort is free.") -ForegroundColor Green
    }
}

# --- Stop-only mode: launch-copilot.ps1 calls this (via the handoff lifecycle) when copilot exits ---
if ($StopServer) {
    Stop-BasaltInstance
    return
}

$StartedByScript = $false
$WrapperPid = 0
try {
    # --- Start Basalt (if not already listening) + readiness wait ---
    $ServerReady = $false
    try {
        $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 1 -ErrorAction Stop
        if ($resp.StatusCode -eq 200) { $ServerReady = $true }
    } catch { }
    if ($ServerReady) {
        # Reuse only a Basalt server: any other process on the port (e.g. Strata) is
        # refused so the two engines can never shadow each other.
        $Listener = Get-PortListenerProcess -ListenPort $ListenerPort
        if (-not (Test-IsBasaltProcess $Listener)) {
            $Who = if ($Listener) { "$($Listener.Name) (PID $($Listener.ProcessId))" } else { 'a process that could not be identified' }
            throw "Port $ListenerPort answers but is held by $Who, not Basalt. Stop that server (or pass -ListenerPort) and run this again."
        }
        Write-Host "Reusing existing Basalt server on port $ListenerPort..." -ForegroundColor Cyan
    } else {
        # Machine check first: doctor names each missing piece (driver, GPU, cuBLAS,
        # Python packages) with its fix. It also fails when the port is busy, which
        # cannot happen here (nothing answered /health a moment ago).
        if (-not $SkipDoctor) {
            Write-Host "Running 'basalt doctor'..." -ForegroundColor DarkGray
            $DoctorOut = & $Exe doctor 2>&1
            $DoctorOut | ForEach-Object { Write-Host "  $_" -ForegroundColor DarkGray }
            if ($LASTEXITCODE -ne 0) {
                throw "basalt doctor reported errors (above). Fix them or pass -SkipDoctor to start anyway."
            }
        }
        Write-Host "Starting Basalt (Qwen4-35B-A3B NVFP4 | $ContextSize context | $KvFormat KV | ple-io $PleIo | vision dynamic)..." -ForegroundColor Cyan
        # Hidden wrapper so the server survives this script and its console; all output
        # goes to basalt-server.log (temp/ is git-ignored scratch).
        $ServeArgs = @(
            'serve', "`"$ModelFile`"",
            '--host', '127.0.0.1',
            '--port', "$ListenerPort",
            '--max-context', "$ContextSize",
            '--kv', $KvFormat,
            '--ple-io', $PleIo,
            '--vision', 'dynamic',
            '--health-loading', '503'
        ) -join ' '
        $WrapperCmd = "& '$Exe' $ServeArgs *>&1 | Out-File -FilePath '$ServerLog' -Encoding utf8"
        $Wrapper = Start-Process -FilePath "powershell.exe" -WindowStyle Hidden -WorkingDirectory $BasaltDir -PassThru -ArgumentList @(
            '-NoProfile', '-ExecutionPolicy', 'Bypass', '-Command', $WrapperCmd
        )
        $WrapperPid = $Wrapper.Id
        $StartedByScript = $true
        Write-Host "Server log -> $ServerLog" -ForegroundColor DarkGray

        # --health-loading 503: /health answers 503 while the pack loads and 200 only
        # when it is ready. The 34 GB pack loads from SSD with experts spilling to RAM,
        # so allow up to ~15 minutes (450 polls at 2 s + request time).
        $MaxAttempts = 450
        $Attempt = 0
        while (-not $ServerReady -and $Attempt -lt $MaxAttempts) {
            try {
                $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
                if ($resp.StatusCode -eq 200) { $ServerReady = $true }
            } catch {
                # 503 (still loading), connection refused (server not up yet), etc.
                # A dead wrapper (bad flags, refused start) ends the wait early.
                if ($Wrapper.HasExited) {
                    throw "Basalt server exited during start-up (exit code $($Wrapper.ExitCode)). See $ServerLog"
                }
                Write-Host "." -NoNewline -ForegroundColor DarkGray
                Start-Sleep -Seconds 2
                $Attempt++
            }
        }
        if (-not $ServerReady) {
            throw "Timed out waiting for Basalt to become ready at $HealthUrl. See $ServerLog"
        }
        Write-Host "`nBasalt ready!" -ForegroundColor Green
    }

    # --- Detect exact model ID exposed by the server ---
    try {
        $ExactModelId = (Invoke-RestMethod -Uri $ModelsUrl -TimeoutSec 5).data[0].id
    } catch {
        $ExactModelId = "qwen4"
    }
    Write-Host "Connected model ID: $ExactModelId" -ForegroundColor Cyan

    # --- Token limits (same derivation as the other providers) ---
    $MaxOutputTokens = [math]::Min(32768, [int]($ContextSize / 4))

    # --- Write the JSON handoff for the main launcher (UTF-8 no BOM) ---
    $Handoff = [ordered]@{
        providerName    = 'basalt'
        providerType    = 'openai'
        baseUrl         = $BaseUrl
        modelId         = $ExactModelId
        wireModel       = $ExactModelId
        contextTokens   = $ContextSize
        maxPromptTokens = ($ContextSize - $MaxOutputTokens)
        maxOutputTokens = $MaxOutputTokens
        vision          = $true
        wireApi         = 'completions'
        auth            = [ordered]@{ apiKey = 'basalt-local' }
        lifecycle       = [ordered]@{
            # The main launcher stops a server this script started by running
            # "& stopScript @stopArgs" (process-tree shutdown, see Stop-BasaltInstance).
            startedByScript = $StartedByScript
            port            = $ListenerPort
            stopScript      = $PSCommandPath
            stopArgs        = @('-StopServer', '-BasaltDir', $BasaltDir, '-ListenerPort', "$ListenerPort")
        }
        perf            = [ordered]@{
            # Perf poller not wired for Basalt yet (follow-up, like the llama.cpp one);
            # the server's own /metrics endpoint stays available meanwhile.
            csvPath       = ''
            pollerStarted = $false
        }
        extraCopilotArgs = @($ExtraCopilotArgs)
        handoffUtc        = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss')
    }
    $Utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($HandoffPath, ($Handoff | ConvertTo-Json -Depth 6), $Utf8NoBom)
    Write-Host "Handoff written -> $HandoffPath" -ForegroundColor Green
} catch {
    # Failure before a successful handoff: never leave a server this script started behind.
    if ($StartedByScript -and -not (Test-Path $HandoffPath)) {
        Stop-BasaltInstance -RootPid $WrapperPid
    }
    throw
}