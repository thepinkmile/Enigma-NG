<#
.SYNOPSIS
    Starts llama-server in the background, sets session-only Copilot CLI env vars,
    and launches GitHub Copilot CLI (Squad + YOLO) inside the current VS Code terminal.
.PARAMETER SessionId
    Optional Copilot CLI session ID or name to resume (passes --resume=<SessionId>).
.PARAMETER ContinueLast
    Optional switch to resume the most recent local session (passes --continue).
.PARAMETER ContextSize
    Context window in tokens (default: 524288 = 512k; the model is natively 1048576 = 1M).
    No rope scaling is added at any size (Qwen4-35B-A3B's GGUF declares a 1M native context).
.PARAMETER FastMode
    Optional switch to disable Qwen4 thinking mode for quick non-reasoning replies.
.PARAMETER KeepServerAlive
    Keep llama-server running in the background after you exit Copilot CLI.
.PARAMETER NoDefaultPrompt
    Skip sending the automatic SESSION_START.md startup prompt.
.PARAMETER Agent
    Custom agent to run (passes --agent <name>). Defaults to "squad" when .github\agents\squad.agent.md
    exists in the current folder or a parent; otherwise no agent is passed. Use -Agent '' to force none.
.PARAMETER LlamaDir
    Directory containing llama-server.exe (default: D:\llama.cpp). When not supplied and the default
    path is missing, common install locations and PATH are searched automatically.
.PARAMETER ModelsDir
    Folder that holds the model GGUFs (default: D:\Strata-data\models); auto-detected the same way.
.PARAMETER ModelFile
    Explicit GGUF shard to serve (default: the UD-IQ4_XS shard under $ModelsDir\qwen4-35b-a3b;
    the script falls back to an -hf download when that file is absent).
.PARAMETER MmprojFile
    Explicit multimodal-projector file (default: mmproj-BF16.gguf under $ModelsDir\qwen4-35b-a3b).
.PARAMETER ListenerPort
    Server port (default: 8080). Deliberately NOT named -Port so it cannot hijack Copilot's -p flag.
.NOTES
    Manual parsing only: every launcher option (including the settings options above) is
    matched by its exact name in the loop below; every other argument (including Copilot flags
    such as -i, -p, -s, -C, --prompt and --yolo) is forwarded to Copilot CLI verbatim.
    There is deliberately NO param() block: with one, PowerShell binds unrecognised values
    positionally to its parameters (e.g. "--prompt 'text'" became -LlamaDir/-ModelsDir).
#>

$LlamaDir          = "D:\llama.cpp"
$ModelsDir         = "D:\Strata-data\models"
$ModelFile         = ""        # empty = derive from $ModelsDir
$MmprojFile        = ""        # empty = derive from $ModelsDir
$ListenerPort      = 8080
$LlamaDirSpecified  = $false
$ModelsDirSpecified = $false
$SessionId        = $null
$ContinueLast     = $false
$ContextSize      = 524288
$FastMode         = $false
$KeepServerAlive  = $false
$NoDefaultPrompt  = $false
$Agent            = $null
$AgentSpecified   = $false
$ExtraCopilotArgs = New-Object System.Collections.Generic.List[string]

for ($i = 0; $i -lt $args.Count; $i++) {
    $arg = [string]$args[$i]
    $name = $arg
    $inline = $null
    if ($arg -match '^-([A-Za-z]+):(.*)$') {
        $name = "-$($Matches[1])"
        $inline = $Matches[2]
    }

    if ($name -in '-SessionId', '-ContextSize', '-Agent', '-LlamaDir', '-ModelsDir', '-ModelFile', '-MmprojFile', '-ListenerPort') {
        if (-not [string]::IsNullOrEmpty($inline)) {
            $value = $inline
        } elseif ($i + 1 -lt $args.Count) {
            $i++
            $value = [string]$args[$i]
        } else {
            throw "$name needs a value."
        }
        switch ($name) {
            '-SessionId'  { $SessionId = $value }
            '-Agent'      { $Agent = $value; $AgentSpecified = $true }
            '-LlamaDir'   { $LlamaDir = $value; $LlamaDirSpecified = $true }
            '-ModelsDir'  { $ModelsDir = $value; $ModelsDirSpecified = $true }
            '-ModelFile'  { $ModelFile = $value }
            '-MmprojFile' { $MmprojFile = $value }
            default {
                # -ContextSize / -ListenerPort: positive whole numbers only
                $parsed = 0
                if (-not [int]::TryParse($value, [ref]$parsed) -or $parsed -le 0) {
                    throw "$name needs a positive whole number, not '$value'."
                }
                if ($name -eq '-ListenerPort') { $ListenerPort = $parsed } else { $ContextSize = $parsed }
            }
        }
    } elseif ($name -in '-ContinueLast', '-FastMode', '-KeepServerAlive', '-NoDefaultPrompt') {
        switch ($name) {
            '-ContinueLast'    { $ContinueLast = $true }
            '-FastMode'        { $FastMode = $true }
            '-KeepServerAlive' { $KeepServerAlive = $true }
            '-NoDefaultPrompt' { $NoDefaultPrompt = $true }
        }
    } else {
        $ExtraCopilotArgs.Add($arg)
    }
}

$ErrorActionPreference = "Stop"

# --- Paths & Config (LlamaDir/ModelsDir/ModelFile/MmprojFile/ListenerPort are parsed launcher options) ---
# Auto-detect the engine dir only when -LlamaDir was NOT supplied and the default is missing
if (-not $LlamaDirSpecified -and -not (Test-Path (Join-Path $LlamaDir "llama-server.exe"))) {
    foreach ($Candidate in @("D:\llama.cpp", "C:\llama.cpp", (Join-Path $HOME "llama.cpp"), "C:\Program Files\llama.cpp")) {
        if (Test-Path (Join-Path $Candidate "llama-server.exe")) {
            $LlamaDir = $Candidate
            Write-Host "Auto-detected llama.cpp at $LlamaDir (pass -LlamaDir to override)." -ForegroundColor Yellow
            break
        }
    }
    if (-not (Test-Path (Join-Path $LlamaDir "llama-server.exe"))) {
        $OnPath = (& where.exe llama-server.exe 2>$null) | Select-Object -First 1
        if ($OnPath) {
            $LlamaDir = Split-Path $OnPath -Parent
            Write-Host "Auto-detected llama-server.exe on PATH at $OnPath." -ForegroundColor Yellow
        }
    }
}
# Auto-detect the models dir the same way when -ModelsDir was NOT supplied and the default is missing
if (-not $ModelsDirSpecified -and -not (Test-Path $ModelsDir)) {
    foreach ($Candidate in @("D:\Strata-data\models", (Join-Path $HOME "Documents\Strata\models"), (Join-Path $HOME "Strata-data\models"))) {
        if (Test-Path $Candidate) {
            $ModelsDir = $Candidate
            Write-Host "Auto-detected models dir at $ModelsDir (pass -ModelsDir to override)." -ForegroundColor Yellow
            break
        }
    }
}
$ServerExe  = Join-Path $LlamaDir "llama-server.exe"
$ModelRepo  = "unsloth/Qwen4-35B-A3B-MTP-GGUF:UD-IQ4_XS"
# NEW: default shard derived from $ModelsDir so a -ModelsDir override follows the new folder;
# pass -ModelFile to pin an explicit GGUF regardless of layout.
if ([string]::IsNullOrEmpty($ModelFile)) {
    $ModelFile = Join-Path $ModelsDir "qwen4-35b-a3b\Qwen4-35B-A3B-UD-IQ4_XS-00001-of-00002.gguf"
}
if ([string]::IsNullOrEmpty($MmprojFile)) {
    $MmprojFile = Join-Path $ModelsDir "qwen4-35b-a3b\mmproj-BF16.gguf"
}
$ModelName  = "Qwen4-35B-A3B"
$Port       = $ListenerPort   # NEW: -ListenerPort parameter replaces the hardcoded 8080
$BaseUrl    = "http://127.0.0.1:$Port/v1"
$HealthUrl  = "http://127.0.0.1:$Port/health"
$LogFile    = Join-Path $LlamaDir "llama-server.log"

$DefaultPrompt = "Hi Squad, This is a new session so please start by loading my session state starting with .copilot/SESSION_START.md, .copilot/plan.md and .copilot/handoff.md, then review the latest checkpoint and provide me with the current list of tasks we need to work on in order of priority."

if (-not (Test-Path $ServerExe)) {
    Write-Error "Could not find $ServerExe. Update `$LlamaDir in this script."
}

# Warn if offline resume will hit Copilot CLI's fusionTier bug
if ($SessionId -or $ContinueLast) {
    $CopilotHome   = if ($env:COPILOT_HOME) { $env:COPILOT_HOME } else { Join-Path $HOME ".copilot" }
    $SettingsFile  = Join-Path $CopilotHome "settings.json"
    $HasFusionTier = $false
    if (Test-Path $SettingsFile) {
        try { $HasFusionTier = [bool](Get-Content $SettingsFile -Raw | ConvertFrom-Json).fusionTier } catch { }
    }
    if ($HasFusionTier) {
        Write-Warning ("Resuming offline will most likely fail: $SettingsFile sets fusionTier, and Copilot CLI then " +
            "rejects every resume without a GitHub account ('Auto is unavailable for this account'), even with --model. " +
            "Start a fresh offline session instead (omit -SessionId/-ContinueLast).")
    }
}

# --- Build Tuned llama-server Arguments (8GB RTX 5070 + 64GB DDR5) ---
$ModelArgs = if (Test-Path $ModelFile) { @("-m", $ModelFile) } else { @("-hf", $ModelRepo) }
$ServerArgs = $ModelArgs + @(
    "--alias", $ModelName,
    "-ngl", "all",              # rec2: modern form replaces legacy -ngl 99 (current builds accept auto/all)
    "-dev", "CUDA0",
    "-sm", "none",
    "-cmoe",                    # rec1 RISK (VRAM pressure at 512k ctx): modern dedicated replacement for the
                                # legacy "-ot .ffn_.*_exps.=CPU" workaround; keeps all MoE experts in RAM.
                                # Alternative: --moe-cache-fit (auto-sizes cache, threads, batch for free VRAM)
    "--moe-cache-mib", "1024",  # rec1 RISK: GPU cache for hot CPU-resident experts; lower if OOM at 512k ctx
    "-np", "1",                 # rec4: single user; one slot avoids multi-slot KV overhead
    "-t", "12",                 # rec3: 8P+16E CPU; extra threads help RAM-bandwidth-bound decode
    "-tb", "24",                # rec3: all 24 threads for prompt/datasheet prefill
    "-fa", "on",
    "-ctk", "q4_0",             # rec7: keep 4-bit KV for 512k in 8GB VRAM; quality-first alternative:
    "-ctv", "q4_0",             #      -ctk q8_0 at reduced -c (K cache then costs ~2x memory)
    "-c", "$ContextSize",
    "-b", "2048",
    "-ub", "1024",              # rec5 RISK (ubatch VRAM spike): larger ubatch speeds up prefill
    "--jinja",
    "--spec-type", "draft-mtp",
    "--spec-draft-n-max", "4",  # rec8 EXPERIMENTAL: more MTP draft tokens; wasted compute if acceptance is
                                # low - revert to 2 if throughput drops
    "--cache-reuse", "256",     # rec6: reuse KV chunks across requests (repeated agent system prompts)
    "--port", "$Port"
)

# Load multimodal vision projector on CPU/RAM if mmproj file is present (preserves 8GB VRAM)
if (Test-Path $MmprojFile) {
    $ServerArgs += @("--mmproj", $MmprojFile, "--no-mmproj-offload")
}

# No rope scaling: Qwen4-35B-A3B is natively 1,048,576 tokens (its GGUF says
# qwen4exp.context_length = 1048576, and Strata adds no YaRN for it either), so every -ContextSize
# up to 1M runs unscaled. The static YaRN this script used to add above 262144
# (--rope-scale ContextSize/262144) assumed a 256K-native model and compressed positions.

if ($FastMode) {
    $ServerArgs += @(
        "--temp", "0.7",
        "--top-p", "0.8",
        "--top-k", "20",
        "--presence-penalty", "1.5",
        "--min-p", "0.00",
        "--chat-template-kwargs", '"{\"enable_thinking\":false}"'
    )
} else {
    $ServerArgs += @(
        "--temp", "1.0",
        "--top-p", "0.95",
        "--top-k", "20",
        "--min-p", "0.00"
    )
}

# --- Start llama-server in Background (if not already listening on $Port) ---
$ServerProcess = $null

$HealthOk = $false
try {
    $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 1 -ErrorAction Stop
    $HealthOk = ($resp.StatusCode -eq 200)
} catch { }
if ($HealthOk) {
    # Reuse only a llama-server: a Strata server (or anything else) answering /health used to be
    # treated as llama.cpp. Decided outside the health try/catch so this throw cannot start a server.
    $ListenerPid = Get-NetTCPConnection -LocalPort $Port -State Listen -ErrorAction SilentlyContinue |
        Select-Object -First 1 -ExpandProperty OwningProcess
    $Listener = if ($ListenerPid) { Get-Process -Id $ListenerPid -ErrorAction SilentlyContinue }
    if (-not $Listener -or $Listener.ProcessName -ne 'llama-server') {
        $Who = if ($Listener) { "$($Listener.ProcessName) (PID $($Listener.Id))" } else { 'a process that could not be identified' }
        throw "Port $Port answers but is held by $Who, not llama-server. Stop that server (Strata: strata launch --stop) or pass -ListenerPort, then run this again."
    }
    Write-Host "Reusing existing llama-server on port $Port (token limits assume -ContextSize $ContextSize)..." -ForegroundColor Cyan
} else {
    Write-Host "Starting llama-server in background (Context: $ContextSize | log: $LogFile)..." -ForegroundColor Cyan
    $ServerProcess = Start-Process -FilePath $ServerExe `
        -ArgumentList $ServerArgs `
        -WorkingDirectory $LlamaDir `
        -RedirectStandardOutput $LogFile `
        -RedirectStandardError "$LogFile.err" `
        -WindowStyle Hidden `
        -PassThru

    $Ready = $false
    # NEW: attempt cap mirroring the strata script (120 polls x 2s ~ 4 min) so a wedged server
    # fails loudly instead of looping forever; the finally block still runs cleanup.
    $MaxAttempts = 120
    $Attempt = 0
    while (-not $Ready -and $Attempt -lt $MaxAttempts) {
        if ($ServerProcess.HasExited) {
            Write-Error "llama-server exited early. Check $LogFile.err for details."
        }
        try {
            $resp = Invoke-WebRequest -Uri $HealthUrl -UseBasicParsing -TimeoutSec 2 -ErrorAction Stop
            if ($resp.StatusCode -eq 200) { $Ready = $true }
        } catch {
            Write-Host "." -NoNewline -ForegroundColor DarkGray
            Start-Sleep -Seconds 2
            $Attempt++
        }
    }
    if (-not $Ready) {
        throw "Timed out waiting for llama-server to respond at $HealthUrl after $MaxAttempts attempts."
    }
    Write-Host "`nllama-server ready!" -ForegroundColor Green
}

# --- Set Session-Only Environment Variables for Copilot CLI ---
$env:COPILOT_PROVIDER_TYPE     = "openai"
$env:COPILOT_PROVIDER_BASE_URL = $BaseUrl
$env:COPILOT_PROVIDER_API_KEY  = "local"
$env:COPILOT_MODEL             = $ModelName
# Declares image-input capability for the BYOK model: the Copilot CLI treats BYOK/local
# models as text-only otherwise, so images returned by tools would never reach the model.
$env:COPILOT_PROVIDER_VISION   = "true"
$env:COPILOT_OFFLINE           = "true"
$env:SQUAD_OFFLINE             = "true"

$MaxOutputTokens = [math]::Min(32768, [int]($ContextSize / 4))
$env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS = "$MaxOutputTokens"
$env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS = "$($ContextSize - $MaxOutputTokens)"

# --- Build Copilot CLI Arguments ---
$CopilotArgs = @("--model", $ModelName)

if (-not ($ExtraCopilotArgs -contains '--yolo')) {
    $CopilotArgs += "--yolo"
}

if (-not $AgentSpecified) {
    $dir = (Get-Location).Path
    while ($dir) {
        if (Test-Path (Join-Path $dir ".github\agents\squad.agent.md")) { $Agent = "squad"; break }
        $dir = Split-Path $dir -Parent
    }
}
if ($Agent) {
    $CopilotArgs += @("--agent", $Agent)
}

if ($SessionId) {
    $CopilotArgs += "--resume=$SessionId"
} elseif ($ContinueLast) {
    $CopilotArgs += "--continue"
}

$UserSuppliedPrompt = ($ExtraCopilotArgs -contains '-i') -or ($ExtraCopilotArgs -contains '--interactive') -or
                      ($ExtraCopilotArgs -contains '-p') -or ($ExtraCopilotArgs -contains '--prompt')
if (-not $NoDefaultPrompt -and -not $SessionId -and -not $ContinueLast -and -not $UserSuppliedPrompt) {
    $CopilotArgs += @("-i", $DefaultPrompt)
}

if ($ExtraCopilotArgs.Count -gt 0) {
    $CopilotArgs += $ExtraCopilotArgs.ToArray()
}

# --- Launch Copilot CLI & Clean Up on Exit ---
try {
    copilot @CopilotArgs
} finally {
    Remove-Item Env:COPILOT_PROVIDER_TYPE, Env:COPILOT_PROVIDER_BASE_URL, Env:COPILOT_PROVIDER_API_KEY, Env:COPILOT_MODEL, Env:COPILOT_PROVIDER_VISION, Env:COPILOT_OFFLINE, Env:SQUAD_OFFLINE, Env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS, Env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS -ErrorAction SilentlyContinue

    if ($ServerProcess -and -not $KeepServerAlive) {
        Write-Host "Stopping background llama-server (freeing VRAM/RAM)..." -ForegroundColor Cyan
        Stop-Process -Id $ServerProcess.Id -Force -ErrorAction SilentlyContinue
    }

    # NEW: semi-automatic perf capture (Izzy-approved). Parses the per-request "prompt eval time"
    # / "eval time ... tokens per second" lines the server logged and appends ONE CSV
    # row to <repo>\temp\agent-launcher-perf\llama-perf.csv (git-ignored; rates are token-weighted
    # session averages: total tokens / total ms). Best-effort only: any failure becomes a warning
    # and never affects the cleanup or exit path above/below.
    # Current llama-server builds write their whole log (timings included) to stderr, i.e.
    # "$LogFile.err", and leave $LogFile empty (Get-Content -Raw then returns $null), so both are read.
    try {
        $LogFiles = @($LogFile, "$LogFile.err") | Where-Object { Test-Path $_ }
        if ($LogFiles) {
            $LogText = @($LogFiles | ForEach-Object { Get-Content $_ -Raw -ErrorAction Stop }) -join "`n"
            # .NET regex supports variable-length lookbehind, so "(?<!prompt\s)" cleanly skips the
            # "prompt eval time" lines when matching plain "eval time" (decode) lines.
            $PromptHits = [regex]::Matches($LogText, 'prompt eval time\s*=\s*([\d.]+)\s*ms\s*/\s*(\d+)\s*tokens.*?([\d.]+)\s*tokens per second')
            $EvalHits   = [regex]::Matches($LogText, '(?<!prompt\s)eval time\s*=\s*([\d.]+)\s*ms\s*/\s*(\d+)\s*tokens.*?([\d.]+)\s*tokens per second')
            if ($PromptHits.Count -gt 0 -and $EvalHits.Count -gt 0) {
                $PromptMs = 0.0; $PromptTokens = 0; $EvalMs = 0.0; $EvalTokens = 0
                foreach ($m in $PromptHits) { $PromptMs += [double]$m.Groups[1].Value; $PromptTokens += [int]$m.Groups[2].Value }
                foreach ($m in $EvalHits)   { $EvalMs     += [double]$m.Groups[1].Value; $EvalTokens   += [int]$m.Groups[2].Value }
                $RepoRoot = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
                $PerfDir  = Join-Path $RepoRoot 'temp\agent-launcher-perf'
                if (-not (Test-Path $PerfDir)) { New-Item -ItemType Directory -Path $PerfDir -Force | Out-Null }
                $PerfCsv = Join-Path $PerfDir 'llama-perf.csv'
                # Config is recorded verbatim from the live $ServerArgs (no duplicated constants to drift)
                [pscustomobject]@{
                    UtcTimestamp    = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd HH:mm:ss')
                    Engine          = 'llama.cpp'
                    Model           = $ModelName
                    ContextTokens   = $ContextSize
                    ServerConfig    = ($ServerArgs -join ' ')
                    PrefillTokS     = [math]::Round($PromptTokens / ($PromptMs / 1000.0), 2)
                    DecodeTokS      = [math]::Round($EvalTokens / ($EvalMs / 1000.0), 2)
                    PromptTokens    = $PromptTokens
                    GeneratedTokens = $EvalTokens
                    Requests        = $PromptHits.Count
                } | Export-Csv -Path $PerfCsv -NoTypeInformation -Append
                Write-Host "Perf capture: prefill $([math]::Round($PromptTokens / ($PromptMs / 1000.0), 1)) tok/s, decode $([math]::Round($EvalTokens / ($EvalMs / 1000.0), 1)) tok/s over $($PromptHits.Count) request(s) -> $PerfCsv" -ForegroundColor Green
            } else {
                Write-Warning "Perf capture: no timing lines found in $($LogFiles -join ' / ') (server produced no completed requests?); row skipped."
            }
        }
    } catch {
        Write-Warning "Perf capture failed (launcher unaffected): $_"
    }
}
