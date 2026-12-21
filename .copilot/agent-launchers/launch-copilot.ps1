<#
.SYNOPSIS
    Consolidated Copilot CLI launcher (phase 1 of the provider consolidation).

    One consistent copilot invocation path for every provider:
      online   - GitHub-hosted Copilot. No server, no providers config, no provider
                 env vars; launches copilot with defaults (and explicitly unsets any
                 lingering COPILOT_PROVIDERS_CONFIG so a stale file cannot shadow it).
      strata   - delegates server lifecycle to launch-strata.ps1 (start-or-reuse,
                 readiness, perf capture), consumes its JSON handoff, writes a per-PID
                 providers config file, and launches copilot.
      llamacpp - PLANNED (phase 2): not implemented yet; use start-qwen-llama.ps1.

    The tuned start-qwen-*.ps1 scripts remain the working launchers until this path
    is proven with full sessions (owner-approved migration order, 2026-12-21).

.PARAMETER Provider
    online | strata | llamacpp.
.PARAMETER ContextSize
    Context window in tokens (default 524288); forwarded to the provider script and
    used for the token-limit env vars.
.PARAMETER KeepServerAlive
    Leave the provider server running after copilot exits (only honoured when the
    provider reports it started the server itself).
.PARAMETER NoDefaultPrompt
    Skip the automatic SESSION_START.md startup prompt.
.PARAMETER Agent
    Agent to run (default "squad"; pass '' for none).
.PARAMETER SessionId / -ContinueLast
    Resume a session (--resume=<id>) or the most recent one (--continue).
.PARAMETER SkipCopilotLaunch
    Debug switch: run the provider, write the providers config and env vars, print
    the copilot command line that WOULD run, then clean up without launching.
.NOTES
    Hybrid parsing: provider/context/lifecycle options bind here or in the provider
    script; every other argument is forwarded to the provider script and, for local
    providers, returned to copilot verbatim via the handoff's extraCopilotArgs.
#>
param(
    [Parameter(Mandatory)]
    [ValidateSet('online', 'llamacpp', 'strata')]
    [string]$Provider,
    [int]$ContextSize      = 524288,
    [switch]$KeepServerAlive,
    [switch]$SkipCopilotLaunch
)

$ErrorActionPreference = "Stop"

# --- Parser: shared options bind here; everything else is forwarded to the provider ---
$SessionId        = $null
$ContinueLast     = $false
$NoDefaultPrompt  = $false
$Agent            = "squad"
$ForwardedArgs    = New-Object System.Collections.Generic.List[string]

for ($i = 0; $i -lt $args.Count; $i++) {
    $arg = [string]$args[$i]
    $name = $arg
    $inline = $null
    if ($arg -match '^--?([A-Za-z]+):(.*)$') {
        $name = "-$($Matches[1])"
        $inline = $Matches[2]
    }
    if ($name -in '-SessionId', '-Agent') {
        if (-not [string]::IsNullOrEmpty($inline)) { $value = $inline }
        elseif ($i + 1 -lt $args.Count) { $i++; $value = [string]$args[$i] }
        else { throw "$name needs a value." }
        switch ($name) {
            '-SessionId' { $SessionId = $value }
            '-Agent'     { $Agent = $value }
        }
    } elseif ($name -in '-ContinueLast', '-NoDefaultPrompt') {
        switch ($name) {
            '-ContinueLast'   { $ContinueLast = $true }
            '-NoDefaultPrompt' { $NoDefaultPrompt = $true }
        }
    } else {
        $ForwardedArgs.Add($arg)
    }
}

# --- Paths ---
$RepoRoot   = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
$WorkDir    = Join-Path $RepoRoot 'temp\agent-launcher-perf'
if (-not (Test-Path $WorkDir)) { New-Item -ItemType Directory -Path $WorkDir -Force | Out-Null }
$HandoffPath = Join-Path $WorkDir "handoff-$PID.json"
$ConfigPath  = Join-Path $WorkDir "providers-$PID.json"

# --- Stale temp sweep: per-PID scratch files older than 1 day are throwaway
#     (temp/ is git-ignored scratch; this closes the crash-orphan gap a finally block cannot) ---
Get-ChildItem $WorkDir -Filter '*.json' -ErrorAction SilentlyContinue |
    Where-Object { ($_.Name -like 'handoff-*.json' -or $_.Name -like 'providers-*.json') -and
                   ($_.LastWriteTime -lt (Get-Date).AddDays(-1)) } |
    Remove-Item -Force -ErrorAction SilentlyContinue

$DefaultPrompt = "Hi Squad, This is a new session so please start by loading my session state starting with .copilot/SESSION_START.md, .copilot/plan.md and .copilot/handoff.md, then review the latest checkpoint and provide me with the current list of tasks we need to work on in order of priority."

function Write-ProvidersConfig {
    param($Handoff)
    $ProviderName = "$($Handoff.providerName)-local"
    $Config = [ordered]@{
        providers = @(
            [ordered]@{
                name    = $ProviderName
                type    = $Handoff.providerType
                baseUrl = $Handoff.baseUrl
                apiKey  = $Handoff.auth.apiKey
            }
        )
        models = @(
            [ordered]@{
                id              = $Handoff.modelId
                provider        = $ProviderName
                maxPromptTokens = $Handoff.maxPromptTokens
                capabilities    = [ordered]@{
                    supports = [ordered]@{ vision = [bool]$Handoff.vision }
                }
            }
        )
    }
    $Json = $Config | ConvertTo-Json -Depth 6
    [System.IO.File]::WriteAllText($ConfigPath, $Json, (New-Object System.Text.UTF8Encoding($false)))
    return $ProviderName
}

function Set-CopilotEnv {
    param($Handoff)
    # Providers config file (wins over COPILOT_PROVIDER_* vars per the docs) PLUS the
    # legacy env vars as a belt-and-braces fallback while the file schema is being
    # proven in phase 1. Token caps live in env vars (the documented resolution order
    # is manual env vars -> catalog -> defaults).
    $env:COPILOT_PROVIDER_TYPE     = $Handoff.providerType
    $env:COPILOT_PROVIDER_BASE_URL = $Handoff.baseUrl
    $env:COPILOT_PROVIDER_API_KEY  = $Handoff.auth.apiKey
    $env:COPILOT_MODEL             = $Handoff.modelId
    $env:COPILOT_PROVIDER_VISION   = if ($Handoff.vision) { "true" } else { "false" }
    $env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS = "$($Handoff.maxOutputTokens)"
    $env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS = "$($Handoff.maxPromptTokens)"
    $env:COPILOT_OFFLINE           = "true"
    $env:SQUAD_OFFLINE             = "true"
    $env:COPILOT_PROVIDERS_CONFIG  = $ConfigPath
}

function Build-CopilotArgs {
    param($ExtraArgs, $ModelId, [switch]$NoModel)
    $CopilotArgs = New-Object System.Collections.Generic.List[string]
    if (-not $NoModel) { $CopilotArgs.Add("--model"); $CopilotArgs.Add($ModelId) }
    if (-not ($ExtraArgs -contains '--yolo')) { $CopilotArgs.Add("--yolo") }
    if ($Agent) { $CopilotArgs.Add("--agent"); $CopilotArgs.Add($Agent) }
    if ($SessionId) { $CopilotArgs.Add("--resume=$SessionId") }
    elseif ($ContinueLast) { $CopilotArgs.Add("--continue") }
    $UserSuppliedPrompt = ($ExtraArgs -contains '-i') -or ($ExtraArgs -contains '--interactive') -or
                          ($ExtraArgs -contains '-p') -or ($ExtraArgs -contains '--prompt')
    if (-not $NoDefaultPrompt -and -not $SessionId -and -not $ContinueLast -and -not $UserSuppliedPrompt) {
        $CopilotArgs.Add("-i"); $CopilotArgs.Add($DefaultPrompt)
    }
    foreach ($a in $ExtraArgs) { $CopilotArgs.Add($a) }
    return $CopilotArgs
}

# --- Warn if offline resume will hit Copilot's fusionTier bug (local providers only) ---
if (($Provider -ne 'online') -and ($SessionId -or $ContinueLast)) {
    $CopilotHome = if ($env:COPILOT_HOME) { $env:COPILOT_HOME } else { Join-Path $HOME ".copilot" }
    $SettingsFile = Join-Path $CopilotHome "settings.json"
    try {
        if ([bool](Get-Content $SettingsFile -Raw | ConvertFrom-Json).fusionTier) {
            Write-Warning ("Resuming offline will most likely fail: $SettingsFile sets fusionTier. Start a fresh session instead.")
        }
    } catch {}
}

$HandoffObj = $null
try {
    if ($Provider -eq 'online') {
        # GitHub-hosted Copilot: no server, no config file, no provider env vars.
        # Explicitly unset any lingering providers-config pointer so a stale per-PID
        # file from another tab cannot shadow this session.
        Remove-Item Env:COPILOT_PROVIDERS_CONFIG -ErrorAction SilentlyContinue
        $OnlineArgs = Build-CopilotArgs -ExtraArgs $ForwardedArgs.ToArray() -NoModel
        if ($SkipCopilotLaunch) {
            Write-Host "WOULD RUN: copilot $($OnlineArgs -join ' ')" -ForegroundColor Yellow
            return
        }
        copilot @OnlineArgs
        return
    }

    if ($Provider -eq 'llamacpp') {
        throw "Provider 'llamacpp' is not implemented yet (consolidation phase 2). Use .copilot\agent-launchers\start-qwen-llama.ps1 for now."
    }

    # --- strata: delegate server lifecycle to the provider script ---
    $ProviderScript = Join-Path $PSScriptRoot 'launch-strata.ps1'
    & $ProviderScript -ContextSize $ContextSize -HandoffPath $HandoffPath @ForwardedArgs
    if (-not (Test-Path $HandoffPath)) { throw "Provider script finished without writing the handoff file." }

    $HandoffObj = Get-Content $HandoffPath -Raw | ConvertFrom-Json
    Write-ProvidersConfig -Handoff $HandoffObj | Out-Null
    Write-Host "Providers config written -> $ConfigPath" -ForegroundColor DarkGray
    Set-CopilotEnv -Handoff $HandoffObj

    # Copilot passthrough = exactly what the provider script did not recognise
    # (main's $ForwardedArgs minus the provider's own bound options, returned via the
    # handoff). Do NOT also append $ForwardedArgs here - that would double the args.
    $ExtraArgs = @($HandoffObj.extraCopilotArgs)
    $CopilotArgs = Build-CopilotArgs -ExtraArgs $ExtraArgs -ModelId $HandoffObj.modelId

    if ($SkipCopilotLaunch) {
        Write-Host "WOULD RUN: copilot $($CopilotArgs -join ' ')" -ForegroundColor Yellow
        Write-Host "Providers config:" -ForegroundColor Yellow
        Get-Content $ConfigPath | Write-Host
        return
    }
    copilot @CopilotArgs
} finally {
    # Session-scoped env cleanup (all mechanisms this script may have set)
    Remove-Item Env:COPILOT_PROVIDER_TYPE, Env:COPILOT_PROVIDER_BASE_URL, Env:COPILOT_PROVIDER_API_KEY, Env:COPILOT_MODEL, Env:COPILOT_PROVIDER_VISION, Env:COPILOT_OFFLINE, Env:SQUAD_OFFLINE, Env:COPILOT_PROVIDER_MAX_OUTPUT_TOKENS, Env:COPILOT_PROVIDER_MAX_PROMPT_TOKENS, Env:COPILOT_PROVIDERS_CONFIG -ErrorAction SilentlyContinue

    # Removing the handoff signals the detached perf poller to exit on its next tick.
    Remove-Item $HandoffPath -Force -ErrorAction SilentlyContinue
    Remove-Item $ConfigPath -Force -ErrorAction SilentlyContinue

    # Stop the server only if THIS session's provider started it (never a reused one).
    if ($HandoffObj -and $HandoffObj.lifecycle.startedByScript -and -not $KeepServerAlive) {
        try {
            Write-Host "`nStopping provider server (freeing VRAM/RAM)..." -ForegroundColor Cyan
            & $HandoffObj.lifecycle.engineCmd @($HandoffObj.lifecycle.stopCommand | Select-Object -Skip 1) 2>$null
        } catch {}
        # Identity-checked port sweep (same rule as the tuned scripts): only processes
        # matching the provider's name pattern are stopped.
        try {
            $PortOwners = Get-NetTCPConnection -LocalPort $HandoffObj.lifecycle.port -State Listen -ErrorAction SilentlyContinue |
                Select-Object -ExpandProperty OwningProcess -Unique
            foreach ($PidToKill in $PortOwners) {
                if (-not $PidToKill -or $PidToKill -le 0) { continue }
                $Proc = Get-Process -Id $PidToKill -ErrorAction SilentlyContinue
                if (-not $Proc) { continue }
                if ($Proc.ProcessName -like $HandoffObj.lifecycle.portKillNamePattern) {
                    Stop-Process -Id $PidToKill -Force -ErrorAction SilentlyContinue
                } else {
                    Write-Warning ("Port $($HandoffObj.lifecycle.port) is held by PID $PidToKill ($($Proc.ProcessName)) which does not match the provider pattern; leaving it running.")
                }
            }
        } catch {}
    }
}