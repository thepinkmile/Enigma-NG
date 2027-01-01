<#
.SYNOPSIS
  COV-1 per-test-type coverage reporting for the Enigma-NG GUI app.

.DESCRIPTION
  Runs each test project (UnitTest / IntegrationTest / UITest, defined in coverlet.json)
  with coverlet.collector coverage into artifacts/coverage/<TestType>/raw, then uses
  ReportGenerator (src/Software/GUI_App/.config/dotnet-tools.json) to merge the Cobertura
  files into:
    artifacts/coverage/<TestType>/html/            per-test-type HTML report
    artifacts/coverage/<TestType>/CoverageSummary.md
    artifacts/coverage/AllTests/html/              merged report across all suites
    artifacts/coverage/AllTests/CoverageSummary.md
  The applied coverlet exclusion list is recorded at the top of every CoverageSummary.md.

  Per-test-type coverage means each suite's own report over shared assemblies: Models for
  example appears in all three reports (different suites cover different branches of the
  same code). EnigmaNG.App is instrumented by the UI suite only today.

.EXAMPLE
  .\Tests\run-coverage.ps1                 # full run, Debug
  .\Tests\run-coverage.ps1 -NoBuild        # skip restore/build (already built)
#>
[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug',
    [switch]$NoBuild
)

$ErrorActionPreference = 'Stop'

$testsDir = $PSScriptRoot
$appDir = Split-Path $testsDir -Parent
$outRoot = Join-Path $appDir 'artifacts\coverage'

$config = Get-Content (Join-Path $testsDir 'coverlet.json') -Raw | ConvertFrom-Json
$common = $config.common

# Ensure ReportGenerator is restored (manifest lives at src/Software/GUI_App/.config).
Push-Location $appDir
try {
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'dotnet tool restore failed.' }

    if (-not $NoBuild) {
        dotnet build (Join-Path $appDir 'Enigmatic.slnx') -c $Configuration
        if ($LASTEXITCODE -ne 0) { throw 'Solution build failed; coverage run aborted.' }
    }

    foreach ($testType in $config.testTypes.PSObject.Properties) {
        $name = $testType.Name
        $spec = $testType.Value
        $project = Join-Path $testsDir $spec.project
        $rawDir = Join-Path $outRoot "$name\raw"
        $rsDir = Join-Path $outRoot "_runsettings"
        New-Item -ItemType Directory -Force -Path $rawDir, $rsDir | Out-Null
        if (Test-Path $rawDir) { Remove-Item "$rawDir\*" -Recurse -Force -ErrorAction SilentlyContinue }

        $exclude = $common.excludeAssemblyFilters
        $include = $spec.includeAssemblyFilters
        $excludeByFile = ($common.excludeByFile -join ',')
        $excludeByAttribute = ($common.excludeByAttribute -join ',')

        $runsettings = Join-Path $rsDir "$name.runsettings"
        @"
<?xml version="1.0" encoding="utf-8"?>
<RunSettings>
  <DataCollectionRunSettings>
    <DataCollectors>
      <DataCollector friendlyName="XPlat code coverage">
        <Configuration>
          <Format>cobertura</Format>
          <Exclude>$exclude</Exclude>
          <Include>$include</Include>
          <ExcludeByFile>$excludeByFile</ExcludeByFile>
          <ExcludeByAttribute>$excludeByAttribute</ExcludeByAttribute>
        </Configuration>
      </DataCollector>
    </DataCollectors>
  </DataCollectionRunSettings>
</RunSettings>
"@ | Set-Content -Path $runsettings -Encoding UTF8

        $testArgs = @('test', $project, '-c', $Configuration)
        if ($NoBuild) { $testArgs += '--no-build' }
        $testArgs += @('--settings', $runsettings, '--results-directory', $rawDir)

        Write-Host "=== Running $name suite: $project ===" -ForegroundColor Cyan
        dotnet @testArgs
        if ($LASTEXITCODE -ne 0) { throw "$name suite failed; coverage run aborted." }

        $coverageFiles = Get-ChildItem -Recurse -Filter 'coverage.cobertura.xml' $rawDir
        if (-not $coverageFiles) { throw "No coverage.cobertura.xml produced by $name suite." }

        Write-Host "=== Generating $name report ===" -ForegroundColor Cyan
        dotnet reportgenerator `
            "-reports:$rawDir\**\coverage.cobertura.xml" `
            "-targetdir:$(Join-Path $outRoot "$name\html")" `
            '-reporttypes:Html;MarkdownSummaryGithub'
        if ($LASTEXITCODE -ne 0) { throw "ReportGenerator failed for $name." }
        # MarkdownSummaryGithub writes SummaryGithub.md into the html dir; promote it to
        # <TestType>\CoverageSummary.md as the stable, human-readable baseline file.
        $gen = Join-Path $outRoot "$name\html\SummaryGithub.md"
        if (Test-Path $gen) { Move-Item $gen (Join-Path $outRoot "$name\CoverageSummary.md") -Force }
    }

    # Merged AllTests report across all suites (overlapping assemblies merge by file).
    Write-Host '=== Generating merged AllTests report ===' -ForegroundColor Cyan
    dotnet reportgenerator `
        "-reports:$outRoot\**\coverage.cobertura.xml" `
        "-targetdir:$(Join-Path $outRoot 'AllTests\html')" `
        '-reporttypes:Html;MarkdownSummaryGithub'
    if ($LASTEXITCODE -ne 0) { throw 'ReportGenerator failed for the merged AllTests report.' }
    $gen = Join-Path $outRoot 'AllTests\html\SummaryGithub.md'
    if (Test-Path $gen) { Move-Item $gen (Join-Path $outRoot 'AllTests\CoverageSummary.md') -Force }
}
finally {
    Pop-Location
}

# Record the applied exclusion list at the top of every CoverageSummary.md (no gaming:
# the target maths must always show what was excluded and why).
$exclusionBlock = @"
> **Applied coverlet exclusions (Tests/coverlet.json):**
> - Excluded assemblies: ``$($common.excludeAssemblyFilters)`` (thin per-OS heads)
> - Excluded source files: ``$($common.excludeByFile -join ', ')`` (generated code)
> - Excluded attributes: ``$($common.excludeByAttribute -join ', ')``
> - Per-type Include filters: ``UnitTest=[EnigmaNG.Models]* · IntegrationTest=HardwareApi+Contracts+Models · UITest=App+Models+HardwareApi+Contracts``

"@
foreach ($summary in Get-ChildItem -Recurse -Filter 'CoverageSummary.md' $outRoot) {
    $content = $exclusionBlock + (Get-Content $summary.FullName -Raw)
    Set-Content -Path $summary.FullName -Value $content -Encoding UTF8
}

Write-Host "`nCoverage artefacts written to $outRoot" -ForegroundColor Green