# Enigmatic — Usage Guide

> **Status:** living document for the `feature/ai-app-gen` rebuild.
> **Scope:** how to build, run and use the Enigmatic desktop application.
> Screenshots were captured from a running build with the PrintWindow harness
> (see *Capturing screenshots* below).

---

## 1. What this app is

The Enigmatic GUI is an Avalonia / .NET desktop application for the owner's Enigma-NG
machine: a configurable electromechanical cipher machine built around a Compute Module 5
controller, a rotor stator (up to 30 rotor boards), a power module and optional reflector /
plugboard extensions.

The app has two halves:

- **Hardware** screens — talk to the machine (or its stand-in REST API): live telemetry,
  rotor/reflector configuration and programming, and a real-time **Live Model**.
- **Educational** screens — the history of cipher machines: Timeline, Map, Profiles,
  Configurations and the machine History dossier. These need no hardware.

All wiring data (rotor/reflector mappings) is **variant-owned** — it lives in the machine
variant plugins in `EnigmaNG.Models`, never in the REST API or configuration documents.

---

## 2. Building and running

From the repository root:

```powershell
# Build the solution (modern .slnx format)
dotnet build .\src\Software\GUI_App\Enigmatic.slnx

# Run the Windows desktop app
dotnet run --project .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj

# Publish per platform — one head project per OS (TASK_LOG\PER_OS_BUILD_PLAN.md §7):
#   Windows : EnigmaNG.Desktop  (profiles win-x64, win-arm64)
#   Linux   : EnigmaNG.Linux    (profiles linux-x64, linux-arm64)
#   macOS   : EnigmaNG.Mac      (profiles osx-x64, osx-arm64)
# e.g. the CM5-targeted Linux build:
dotnet publish .\src\Software\GUI_App\EnigmaNG.Linux\EnigmaNG.Linux.csproj /p:PublishProfile=Properties\PublishProfiles\linux-arm64.pubxml
# e.g. an Apple Silicon Mac build:
dotnet publish .\src\Software\GUI_App\EnigmaNG.Mac\EnigmaNG.Mac.csproj /p:PublishProfile=Properties\PublishProfiles\osx-arm64.pubxml
```

The solution is split per-OS (`TASK_LOG\PER_OS_BUILD_PLAN.md`): **`EnigmaNG.App`** is the
platform-agnostic core (App shell, slices, controls, visualization, embedded content, shared
head plumbing like `HardwareApiLauncher`), and each platform has a thin head that carries the
TinyFFR native libraries into its RIDs' publish output: **`EnigmaNG.Desktop`** (Windows —
entry point, Avalonia.Desktop, app.manifest, icon, Velopack auto-update), **`EnigmaNG.Linux`**
(Linux, X11 backend; no Velopack yet) and **`EnigmaNG.Mac`** (macOS, Avalonia.Native backend;
no Velopack yet — macOS signing needs a macOS host). All three publish as `Enigmatic`
(`AssemblyName` is shared). TinyFFR 3D natives ship for **win-x64, linux-x64 and osx-arm64
only**; win-arm64, linux-arm64 and osx-x64 builds publish fine and the Live Model slice falls
back to the 2D view with an on-screen notice.

Tests (three projects, two runner styles):

```powershell
# Models tests (xunit.v3 / Microsoft.Testing.Platform) — run the built exe directly:
.\src\Software\GUI_App\Tests\EnigmaNG.Models.Tests\bin\Debug\net11.0\EnigmaNG.Models.Tests.exe

# Integration (Reqnroll BDD) and UI (Avalonia headless) tests:
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Integration.Tests\EnigmaNG.Integration.Tests.csproj
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.UI.Tests\EnigmaNG.UI.Tests.csproj
```

### Coverage reporting (manual)

> The `Tests/run-coverage.ps1` wrapper was **retired 2027-01-01** (owner-approved; now in
> `.recycle-bin/`). The raw commands below replace it. The shared exclusion lists live in
> **`Tests/coverlet.json`** — coverlet.collector 6.0.4 has no native reader for it, so its
> `common` and per-`testTypes` entries are copied by hand into the runsettings shown next.
> It remains the authority for what is included/excluded and will feed the CI workflow.

**1. Per-suite coverage collection** — one run per test project (the three `testTypes`
entries in `coverlet.json`), writing raw Cobertura files into a per-suite folder:

```powershell
# from src\Software\GUI_App; repeat per suite, swapping project/Include/results dir:
dotnet test .\Tests\EnigmaNG.Models.Tests\EnigmaNG.Models.Tests.csproj -c Debug `
  --collect:"XPlat Code Coverage" --settings <runsettings>.xml `
  --results-directory .\artifacts\coverage\UnitTest\raw
```

The runsettings file the old script generated (substitute the `Include` filter from the
matching `testTypes` entry — `UnitTest` = `[EnigmaNG.Models]*`, `IntegrationTest` =
`[EnigmaNG.HardwareApi]*,[EnigmaNG.HardwareContracts]*,[EnigmaNG.Models]*`, `UITest` =
`[EnigmaNG.App]*,[EnigmaNG.Models]*,[EnigmaNG.HardwareApi]*,[EnigmaNG.HardwareContracts]*`):

```xml
<RunSettings>
  <DataCollectionRunSettings>
    <DataCollectors>
      <DataCollector friendlyName="XPlat code coverage">
        <Configuration>
          <Format>cobertura</Format>
          <Exclude>[EnigmaNG.Desktop]*,[EnigmaNG.Mac]*,[EnigmaNG.Linux]*</Exclude>
          <Include>[EnigmaNG.Models]*</Include>
          <ExcludeByFile>**/*.feature.cs</ExcludeByFile>
          <ExcludeByAttribute>GeneratedCodeAttribute,CompilerGeneratedAttribute</ExcludeByAttribute>
        </Configuration>
      </DataCollector>
    </DataCollectors>
  </DataCollectionRunSettings>
</RunSettings>
```

**2. Per-suite report generation** — ReportGenerator 5.6.5 from `.config/dotnet-tools.json`
(run `dotnet tool restore` from `src\Software\GUI_App` once per session):

```powershell
dotnet reportgenerator "-reports:.\artifacts\coverage\UnitTest\raw\**\coverage.cobertura.xml" `
  -targetdir:.\artifacts\coverage\UnitTest\html -reporttypes:Html;MarkdownSummaryGithub
```

`MarkdownSummaryGithub` writes `SummaryGithub.md` into the html dir — promote it to
`<suite>\CoverageSummary.md`, and record the applied `coverlet.json` exclusion list at the
top of it (the no-gaming rule: target maths must always show what was excluded).

**3. Merged AllTests report** — Cobertura files from all suites merge by file:

```powershell
dotnet reportgenerator "-reports:.\artifacts\coverage\**\coverage.cobertura.xml" `
  -targetdir:.\artifacts\coverage\AllTests\html -reporttypes:Html;MarkdownSummaryGithub
```

> **CI note:** the GitHub Actions coverage workflow (owner + Kevin Bost — deferred) will be
> the permanent trigger; it will run these same commands and consume the HTML/Markdown
> outputs for PR comments. Until then, coverage runs are manual as documented above.

---

## 3. Startup and the two modes

On launch the app shows a **splash**, probes the hardware REST API, then routes to the
**Dashboard**:

- **Hardware mode** — the API reports a machine (real or the bundled stand-in). All nine
  screens are available; the nav rail shows a **Hardware** section.
- **No-Hardware (educational) mode** — no API reachable. The app falls back to an
  educational-only mode: the Hardware section is locked, and the educational screens plus
  the **Live Model** (which runs as a pure software simulator) remain available.

The stand-in REST API (`EnigmaNG.HardwareApi`) simulates a connected machine entirely in
memory, so the full UI can be exercised before physical hardware exists.

![Dashboard in educational (no-hardware) mode](images/dashboard.png)
![Dashboard in no-hardware (educational) mode](images/dashboard-no-hardware.png)
![Dashboard with demo telemetry (gauges animated)](images/dashboard-demo.png)

---

## 4. Navigation

The left **nav rail** collapses to icons (72 px) or expands with labels (240 px) via the
hamburger toggle.

- **Dashboard** — always available.
- **Hardware** section (locked in No-Hardware mode): **Configuration**.
- **Educational** section: **History**, **Timeline**, **Map**, **Profiles**,
  **Configurations**, **Live Model**.
- **Settings** — always available (bottom of the rail).

The header shows the current screen's title and tagline; the status bar shows a live clock
and the network/hardware state.

---

## 5. Screen guide

### 5.1 Dashboard

The at-a-glance hardware state (wireframe 01):

- **Power Sources** — PoE+, USB-C and battery cards with their live state.
- **Live Telemetry** — two circular **ring gauges**: *Rotor Stack Power* (amber, INA219
  @ 0x45) and *Power Module* load (teal, INA219 @ 0x40). The arcs sweep with the live
  reading; the centre shows the value.
- **Signal Encoder** — the KBD → CPLD → 30 Rotors → LAMP flow, CPLD state, encoded-message
  count and last-encode latency, live from the device `/api/encoder` endpoint in hardware
  mode (demo-labelled while Demo telemetry is on; placeholders in educational mode).
- **System Health** — a **thermal history line graph** (CPU and eFuse temperatures over the
  last ~5 minutes, 35–85 °C) plus CPU and RAM usage gauges.
- **Recent Activity** — the device event feed from `/api/events` in hardware mode; with
  Demo telemetry on it fills with timestamped synthetic entries (rotor tilt, CPLD
  heartbeat, key-event traces).

Telemetry refreshes every second while the screen is visible.

![Dashboard in hardware (stand-in API) mode](images/dashboard-hardware.png)

### 5.2 History

The historical dossier for a machine (wireframe 02): **machine list rail** on the right,
and on the left the dossier itself — title, period photograph (with licence attribution),
description, references, and a **rotor/reflector specification table** generated from the
variant model (real wirings + turnovers).

![History dossier](images/history.png)

### 5.3 Configuration

Configure the physical machine (wireframe 03): **Based on configuration** catalogue
selector (any historical or custom definition — the pipeline prefills and rotor types
lock to the variant), Historical/Custom mode toggle, per-rotor type + ring + start
position, reflector selector, plugboard pair list, and a Saved Components drawer.
**Apply to Machine** / **Save Config** build a `MachineDefinition` and send it to the
device over the REST API.

![Configuration screen](images/configuration.png)

### 5.4 Live Model

The interactive Enigma simulator (wireframe 04) — the centrepiece visualisation:

- The **3D Enigma viewport** (left) renders a low-poly machine — body, rotor windows,
  plugboard, QWERTZ keyboard and hinged lampboard lid — with a pure software 3D renderer.
  **Drag to rotate, scroll to zoom, tap a 3D key to type.** Pressing a key (on-screen,
  physical keyboard or tapped in 3D) depresses its 3D key and lights the matching 3D lamp;
  CLEAR extinguishes the lampboard. The **EXPLODED VIEW** toggle floats the rotor drums
  above the deck and opens the lid wider.
- Press any key on the **on-screen keyboard** (or use the machine) to encode. A glowing
  **pulse animates along the signal path** (right) — keyboard → plugboard → rotors →
  reflector → and back out to the lampboard — highlighting each stage in flight.
- **EXPLODED VIEW** separates the component chain into a staggered exploded diagram.
- The **lit lamp**, **rotor positions**, **active configuration**, and the plaintext /
  ciphertext logs update with every stroke.
- In No-Hardware mode this runs the pure software model; with hardware connected it mirrors
  the physical machine.

![Live Model with 3D viewport and signal path](images/live_model.png)

### 5.5 Timeline

Three horizontal, left-to-right **ruler-style timelines** over a shared 1918–2025 axis
(wireframe 05): **German** (red), **Asian / Pacific** (orange) and **Allied** (blue). Toggle
theatre filters, **scroll horizontally, zoom with the mouse wheel** (12–120 px/year) and
click any year-proportional marker to read the event detail.

![Timeline three-track view](images/timeline.png)

### 5.6 Map

An equirectangular **vector world map** built from the public-domain Natural Earth 110m
coastline dataset (embedded in `Controls\WorldMapData.cs`, drawn by `Controls\WorldMapLayer.cs`
with a faint 15° graticule) under a scale+translate camera: **scroll wheel zooms around the
cursor, press-drag pans**, like a web map. Diamond pins project from each location's lat/long
through the *same* projection as the coastlines, so pins land exactly on the geography they
represent; pins are colour-coded by theatre (red = German / Axis heartland, blue = Allied,
amber-orange = Asia / Pacific, grey = other / neutral) and the selected pin glows amber.
Pins live in a screen-space overlay so they stay constant size at any zoom.
Theatre **filter chips** (All / German / Asian / Pacific / Allied / Other) above the map
narrow both the pins and the location list, and an on-map **legend** explains the pin
colours. The detail pane shows the location's history and a place photo where available.

![Map with pins](images/map.png)

### 5.7 Profiles

The people behind the machines (wireframe 07) — portrait, role and **full biography** for
each figure (parsed from the content library), with licence attribution where required.
A **search box** above the list rail filters profiles live by name or role.

![Profiles screen with portrait](images/profiles.png)

### 5.8 Configurations

Pre-canned **historical machine configurations** (wireframe 08): the five fully-pipelined
machines the content library documents — **Enigma I**, **Enigma M4 (Shark)**, **Enigma G
(Abwehr)**, **Zählwerk A28** and **Railway K** — plus the remaining library-documented
historical machines (A/B, Funkschlüssel C, D, K, Swiss-K, KD, M3, T "Tirpitz", Z
numbers-machine, printing series, CCM) and descriptive entries for TypeX, SIGABA and NEMA
pending published wirings. Each entry shows a period photograph where the library has one,
a colour-coded **SETUP** chain, the component pipeline and a rotor-specification table
(wiring / turnover / notes resolved from the variant models). Select a pipelined machine and
press **SET AS CURRENT CONFIGURATION** to hand it to the hardware **Configuration** screen,
prefilled and ready to apply (edits you make there layer on top of the historical base).

![Configurations list](images/configurations.png)

### 5.9 Settings

Application, display and hardware connection settings, and the about page. The **Demo
telemetry** option synthesises plausible power / thermal / CPU / RAM samples in
No-Hardware mode so the dashboard gauges and thermal graph can be shown for visual
demos; every demo value is labelled `(demo)` in the UI.

![Settings screen](images/settings.png)

---

## 6. Configurations and the variant model

Configurations are serialisable `MachineDefinition` documents: an ordered signal pipeline
that references variant-owned wiring **by id** (never embedding it). The
`ConfigurationCatalog` ships the historical replica and the custom Base64-64 set; the
`ConfigurationLoader` turns any definition into a running `MachineSimulator`.

The owner's custom machine uses **64-position rotors** (`Base64-64` variant). Its rotor
catalogue is a curated, top-scored slice of the rotor-configuration database; reflectors are
constructed fixed-point-free involutions. The machine also supports **multi-bidirectional
stepping** and **two plugboard passes** placed anywhere between keyboard and lampboard.

---

## 7. Keyboard and controls

- **A–Z** — encode a letter (Live Model on-screen keyboard).
- **CLEAR** — reset the Live Model logs and rotor positions.
- **EXPLODED VIEW** / **SIGNAL TRACE** — Live Model toggles.
- **Nav rail hamburger** — collapse/expand the rail.

---

## 8. Capturing screenshots

Screenshots for this guide are captured from a running build with the built-in
PrintWindow harness (no extra tooling needed):

1. Start the stand-in API:
   `.\src\Software\GUI_App\EnigmaNG.HardwareApi\bin\Debug\net11.0\EnigmaNG.HardwareApi.exe`
2. The app accepts a startup deep-link — `Enigmatic.exe --slice <SliceId>`
   (`Dashboard`, `History`, `Configuration`, `LiveModel`, `Timeline`, `Map`, `Profiles`,
   `Configurations`, `Topics`, `Settings`) — which opens that screen after hardware detection.
   `--demo-telemetry` additionally enables synthetic dashboard telemetry for visual demos.
   `Enigmatic.exe --help` prints the full option list.
3. Capture the window with `PrintWindow` (`PW_RENDERFULLCONTENT`), sizing the bitmap from
   `GetWindowRect` (not `GetClientRect` — the client rect crops the bottom status bar),
   and save the PNG under `docs\images\` with the filename used by the matching
   `![...](images/...)` reference.
   **Configuration** is hardware-gated: start `EnigmaNG.HardwareApi.exe` first, otherwise the
   deep-link falls back to the No-Hardware dashboard.
   The harness script used for the current captures is kept at
   `%TEMP%\enigmatic-capture.ps1` (PowerShell; loops the nine screens, ~7 s each).

> New screens added later: add a `![caption](images/<file>.png)` reference in the screen
> guide above and capture it with the same flow.

---

## 9. Known limitations / follow-ups

- **Doxygen code documentation** — generated and committed under `docs\api\html\`
  (open `index.html`). Regenerate with a portable Doxygen run from `src\Software\GUI_App`:
  `doxygen.exe Doxyfile`.
- **Installer** — Velopack packaging is wired up: the app calls `VelopackApp.Build().Run()`
  in `Program.Main` (Velopack NuGet, owner-waived). To build a release, publish
  self-contained and pack with the portable `vpk` CLI (installed to `%TEMP%\vpk`):

  ```powershell
  dotnet publish .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj -c Release -r win-x64 `
    --self-contained true -o $env:TEMP\enigmatic-publish
  vpk pack --packId Enigmatic --packVersion 1.0.0 --packDir $env:TEMP\enigmatic-publish `
    --mainExe Enigmatic.exe --packTitle Enigmatic --packAuthors ThePinkMile `
    --runtime win-x64 --outputDir $env:TEMP\enigmatic-releases
  ```

  This produces `Enigmatic-win-Setup.exe` (installer), `Enigmatic-win-Portable.zip` and
  `Enigmatic-<version>-full.nupkg` (unsigned — add a signing cert for distribution).
  The current 1.0.0 win-x64 release is in `%TEMP%\enigmatic-releases`.
- **Stryker mutation testing** — baseline recorded in `TASK_LOG\MUTATION_TESTING.md`:
  config + VSTest-compatible Models runner are in place, but the 5.2.0 run reports an
  implausible 0% (all mutants "survive") pending a net11.0/xunit.v3 harness fix.
