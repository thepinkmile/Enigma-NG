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
      basalt   - delegates server lifecycle to launch-basalt.ps1 (doctor check,
                 start-or-reuse, readiness, JSON handoff), same consumption path as
                 strata.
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
    Resume a session (--resume=<id>) or the most recent one (--continue). The ID is
    never persisted anywhere by these scripts. For -Provider online, passing
    -SessionId additionally swaps the startup default prompt for a variant that
    calls out reviewing offline progress since the latest checkpoint (owner
    decision 2026-12-22); local providers keep their current resume behaviour.
.PARAMETER SkipCopilotLaunch
    Debug switch: run the provider, write the providers config and env vars, print
    the copilot command line that WOULD run, then clean up without launching.
.NOTES
    Manual parsing only: every launcher option is matched by its exact name in the loop
    below; every other argument is forwarded to the provider script and, for local
    providers, returned to copilot verbatim via the handoff's extraCopilotArgs.
    There is deliberately NO param() block: with one, PowerShell binds unrecognised
    values (e.g. --prompt, --yolo) positionally to the first parameter, and an advanced
    param block ([Parameter()]) rejects unknown options and lets common parameters
    (-PipelineVariable, -InformationAction, ...) swallow Copilot flags such as -p / -i.
#>

$ErrorActionPreference = "Stop"

# --- Parser: launcher options bind here; everything else is forwarded to the provider ---
$ValidProviders   = @('online', 'llamacpp', 'strata', 'basalt')
$Provider         = $null
$ContextSize      = 524288
$KeepServerAlive  = $false
$SkipCopilotLaunch = $false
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
    if ($i -eq 0 -and $arg -in $ValidProviders) {
        # Backward compatible with the former positional form: launch-copilot.ps1 strata
        $Provider = $arg
    } elseif ($name -in '-Provider', '-ContextSize', '-SessionId', '-Agent') {
        if (-not [string]::IsNullOrEmpty($inline)) { $value = $inline }
        elseif ($i + 1 -lt $args.Count) { $i++; $value = [string]$args[$i] }
        else { throw "$name needs a value." }
        switch ($name) {
            '-Provider'  { $Provider = $value }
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
    } elseif ($name -in '-ContinueLast', '-NoDefaultPrompt', '-KeepServerAlive', '-SkipCopilotLaunch') {
        switch ($name) {
            '-ContinueLast'      { $ContinueLast = $true }
            '-NoDefaultPrompt'   { $NoDefaultPrompt = $true }
            '-KeepServerAlive'   { $KeepServerAlive = $true }
            '-SkipCopilotLaunch' { $SkipCopilotLaunch = $true }
        }
    } else {
        $ForwardedArgs.Add($arg)
    }
}

if (-not $Provider) {
    throw "-Provider is required: one of $($ValidProviders -join ', ') (e.g. launch-copilot.ps1 -Provider strata)."
}
if ($Provider -notin $ValidProviders) {
    throw "-Provider '$Provider' is not valid: use one of $($ValidProviders -join ', ')."
}
$Provider = $Provider.ToLowerInvariant()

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
# Owner decision 2026-12-22: for the ONLINE provider only, a passed -SessionId swaps the
# startup prompt for this variant (a slight change: a callout to review offline progress
# since the latest checkpoint). The session ID itself is supplied at run time and never
# persisted by these scripts.
$ResumePrompt = $DefaultPrompt + " Note: this session has been resumed with a previous session ID, so please review the offline progress recorded since the latest checkpoint before continuing with the task list."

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
                maxOutputTokens = $Handoff.maxOutputTokens
                capabilities    = [ordered]@{
                    supports = [ordered]@{ vision = [bool]$Handoff.vision }
                }
            }
        )
    }
    $Json = $Config | ConvertTo-Json -Depth 6
    [System.IO.File]::WriteAllText($ConfigPath, $Json, (New-Object System.Text.UTF8Encoding($false)))
    # Copilot selects providers-file models by the provider-qualified id "provider/id";
    # a bare model id fails with 'Model "<id>" is not available'.
    return "$ProviderName/$($Handoff.modelId)"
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
    param($ExtraArgs, $ModelId, [switch]$NoModel, [switch]$Online)
    $CopilotArgs = New-Object System.Collections.Generic.List[string]
    if (-not $NoModel) { $CopilotArgs.Add("--model"); $CopilotArgs.Add($ModelId) }
    if (-not ($ExtraArgs -contains '--yolo')) { $CopilotArgs.Add("--yolo") }
    if ($Agent) { $CopilotArgs.Add("--agent"); $CopilotArgs.Add($Agent) }
    if ($SessionId) { $CopilotArgs.Add("--resume=$SessionId") }
    elseif ($ContinueLast) { $CopilotArgs.Add("--continue") }
    $UserSuppliedPrompt = ($ExtraArgs -contains '-i') -or ($ExtraArgs -contains '--interactive') -or
                          ($ExtraArgs -contains '-p') -or ($ExtraArgs -contains '--prompt')
    if (-not $NoDefaultPrompt -and -not $UserSuppliedPrompt) {
        if (-not $SessionId -and -not $ContinueLast) {
            # Fresh session: the standard SESSION_START prompt.
            $CopilotArgs.Add("-i"); $CopilotArgs.Add($DefaultPrompt)
        } elseif ($SessionId -and $Online) {
            # Resumed ONLINE session: same prompt plus the offline-progress callout
            # (owner decision 2026-12-22). Local providers keep the old behaviour of
            # no startup prompt on resume.
            $CopilotArgs.Add("-i"); $CopilotArgs.Add($ResumePrompt)
        }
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
        $OnlineArgs = Build-CopilotArgs -ExtraArgs $ForwardedArgs.ToArray() -NoModel -Online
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

    # --- strata / basalt: delegate server lifecycle to the provider script ---
    $ProviderScriptName = if ($Provider -eq 'basalt') { 'launch-basalt.ps1' } else { 'launch-strata.ps1' }
    $ProviderScript = Join-Path $PSScriptRoot $ProviderScriptName
    & $ProviderScript -ContextSize $ContextSize -HandoffPath $HandoffPath @ForwardedArgs
    if (-not (Test-Path $HandoffPath)) { throw "Provider script finished without writing the handoff file." }

    $HandoffObj = Get-Content $HandoffPath -Raw | ConvertFrom-Json
    $SelectionId = Write-ProvidersConfig -Handoff $HandoffObj
    Write-Host "Providers config written -> $ConfigPath (model $SelectionId)" -ForegroundColor DarkGray
    Set-CopilotEnv -Handoff $HandoffObj

    # Copilot passthrough = exactly what the provider script did not recognise
    # (main's $ForwardedArgs minus the provider's own bound options, returned via the
    # handoff). Do NOT also append $ForwardedArgs here - that would double the args.
    $ExtraArgs = @($HandoffObj.extraCopilotArgs)
    $CopilotArgs = Build-CopilotArgs -ExtraArgs $ExtraArgs -ModelId $SelectionId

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
    # The provider script owns shutdown: "& stopScript @stopArgs" stops the server's whole
    # process tree (for Strata: supervisor, server, engine and picture reader), waits for it to
    # exit and force-stops survivors, so the script exits with VRAM/RAM freed.
    if ($HandoffObj -and $HandoffObj.lifecycle.startedByScript -and -not $KeepServerAlive) {
        try {
            # Splat from a variable: "@(...)" at a call site is the array operator, not splatting,
            # and would pass the whole list as ONE argument.
            $StopArgs = @($HandoffObj.lifecycle.stopArgs)
            & $HandoffObj.lifecycle.stopScript @StopArgs
        } catch {
            Write-Warning "Provider server cleanup failed: $_ (stop it manually, for Strata: strata launch --stop)"
        }
    }
}