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
.PARAMETER Tune
    Run Strata's quick speed tuning before the model starts (--tune quick; about 10 minutes on
    this card). Without it the launch passes --tune skip. Either way Strata applies any tuning
    result it saved earlier for these choices. Has no effect when an existing server is reused.
.NOTES
    Manual parsing only: every launcher option (including the settings options above) is
    matched by its exact name in the loop below; every other argument (including Copilot flags
    such as -i, -p, -s, -C, --prompt and --yolo) is forwarded to Copilot CLI verbatim.
    There is deliberately NO param() block: with one, PowerShell binds unrecognised values
    positionally to its parameters (e.g. "--prompt 'text'" became -EngineCmd/-DataDir).
    Engine guard (2026-12-22): "strata launch" is given an empty folder as its update feed
    (--feed %TEMP%\strata-launch-no-feed) whenever an engine is installed, so a launch can
    never download and switch to an untested engine; "strata update" still updates on request.
    --set STRATA_PREFILL_LAYER_MAJOR=0 works around the engine 0.1.89 long-prompt crash.
    A server already on the port is reused only if it is Strata (process identity check).
    Tuning (2026-12-22): --tune skip by default. On engine 0.1.89 every quick tune ended "busy PC"
    (too noisy to judge), which saves nothing, so each launch re-measured for ~10 minutes.
    -Tune opts back in; a result Strata does save is applied on every later start.
#>

$EngineCmd        = "strata"
$DataDir          = "D:\Strata-data"
$ListenerPort     = 8080
$EngineCmdSpecified = $false
$DataDirSpecified   = $false
$SessionId       = $null
$ContinueLast    = $false
$ContextSize     = 524288
$KeepServerAlive = $false
$NoDefaultPrompt = $false
$Tune            = $false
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

    if ($name -in '-SessionId', '-ContextSize', '-Agent', '-EngineCmd', '-DataDir', '-ListenerPort') {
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
            '-EngineCmd' { $EngineCmd = $value; $EngineCmdSpecified = $true }
            '-DataDir'   { $DataDir = $value; $DataDirSpecified = $true }
            default {
                # -ContextSize / -ListenerPort: positive whole numbers only
                $parsed = 0
                if (-not [int]::TryParse($value, [ref]$parsed) -or $parsed -le 0) {
                    throw "$name needs a positive whole number, not '$value'."
                }
                if ($name -eq '-ListenerPort') { $ListenerPort = $parsed } else { $ContextSize = $parsed }
            }
        }
    } elseif ($name -in '-ContinueLast', '-KeepServerAlive', '-NoDefaultPrompt', '-Tune') {
        switch ($name) {
            '-ContinueLast'    { $ContinueLast = $true }
            '-KeepServerAlive' { $KeepServerAlive = $true }
            '-NoDefaultPrompt' { $NoDefaultPrompt = $true }
            '-Tune'            { $Tune = $true }
        }
    } else {
        $ExtraCopilotArgs.Add($arg)
    }
}

$ErrorActionPreference = "Stop"

# --- Strata Paths & Model Config (EngineCmd/DataDir/ListenerPort are parsed launcher options) ---
# Auto-detect the strata CLI only when the default name is not on PATH and no -EngineCmd given
if (-not $EngineCmdSpecified -and -not (Get-Command $EngineCmd -ErrorAction SilentlyContinue)) {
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
# Auto-detect the data dir only when -DataDir was NOT supplied and the default is missing
if (-not $DataDirSpecified -and -not (Test-Path $DataDir)) {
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
        Write-Host "Reusing existing Strata server on port $Port (token limits assume -ContextSize $ContextSize)..." -ForegroundColor Cyan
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
        # Tuning: --tune skip unless -Tune. Strata stores only a decisive tune; on 0.1.89 every
        # quick tune here ended "busy PC" (stores nothing), so each launch re-measured ~10 min.
        # Any saved tuning for these choices is still applied at start (--tune skip included).
        $TuneMode = if ($Tune) { 'quick' } else { 'skip' }
        if ($Tune) {
            Write-Host "Tuning requested (-Tune): Strata measures settings before starting (about 10 minutes)." -ForegroundColor DarkGray
        }
        # STRATA_PREFILL_LAYER_MAJOR=0 (2026-12-22): engine 0.1.89 auto-enables layer-major prefill
        # for long prompts and then crashes on this RTX 5070 (CUDA illegal memory access), even with
        # Strata's defaults; with it off, 0.1.89 passed 62K-token prompts at ~2,230 tok/s.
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
