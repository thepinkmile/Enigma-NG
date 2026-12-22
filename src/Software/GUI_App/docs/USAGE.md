# Enigma-NG GUI App — Usage Guide

> **Status:** living document for the `feature/ai-app-gen` rebuild.
> **Scope:** how to build, run and use the Enigma-NG desktop application.
> Screenshots are marked `<!-- SCREENSHOT: ... -->`; capture them from a running build
> (see *Capturing screenshots* below) and drop them beside this file.

---

## 1. What this app is

The Enigma-NG GUI is an Avalonia / .NET desktop application for the owner's Enigma-NG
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

# Run the desktop app
dotnet run --project .\src\Software\GUI_App\GUI_App\GUI_App.csproj

# Publish a desktop build (Windows / Linux / macOS profiles under
# GUI_App\Properties\PublishProfiles: win-x64, win-arm64, linux-x64,
# linux-arm64, osx-x64, osx-arm64) — e.g. the CM5-targeted Linux build:
dotnet publish .\src\Software\GUI_App\GUI_App\GUI_App.csproj /p:PublishProfile=Properties\PublishProfiles\linux-arm64.pubxml
```

Tests (three projects, two runner styles):

```powershell
# Models tests (xunit.v3 / Microsoft.Testing.Platform) — run the built exe directly:
.\src\Software\GUI_App\Tests\EnigmaNG.Models.Tests\bin\Debug\net11.0\EnigmaNG.Models.Tests.exe

# Integration (Reqnroll BDD) and UI (Avalonia headless) tests:
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Integration.Tests\EnigmaNG.Integration.Tests.csproj
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.UI.Tests\EnigmaNG.UI.Tests.csproj
```

<!-- SCREENSHOT: splash screen during hardware detection -->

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

<!-- SCREENSHOT: dashboard in hardware mode -->
<!-- SCREENSHOT: dashboard in no-hardware (educational) mode -->

---

## 4. Navigation

The left **nav rail** collapses to icons (72 px) or expands with labels (240 px) via the
hamburger toggle.

- **Dashboard** — always available.
- **Hardware** section (locked in No-Hardware mode): **History**, **Configuration**.
- **Educational** section: **Timeline**, **Map**, **Profiles**, **Configurations**,
  **Live Model**.
- **Settings** — always available (bottom of the rail).

The header shows the current screen's title and tagline; the status bar shows a live clock
and the network/hardware state.

<!-- SCREENSHOT: expanded nav rail -->

---

## 5. Screen guide

### 5.1 Dashboard

The at-a-glance hardware state (wireframe 01):

- **Power Sources** — PoE+, USB-C and battery cards with their live state.
- **Live Telemetry** — two circular **ring gauges**: *Rotor Stack Power* (amber, INA219
  @ 0x45) and *Power Module* load (teal, INA219 @ 0x40). The arcs sweep with the live
  reading; the centre shows the value.
- **Signal Encoder** — the KBD → CPLD → 30 Rotors → LAMP flow and encoder status.
- **System Health** — a **thermal history line graph** (CPU and eFuse temperatures over the
  last ~5 minutes, 35–85 °C) plus CPU and RAM usage gauges.
- **Recent Activity** — the device event feed.

Telemetry refreshes every second while the screen is visible.

<!-- SCREENSHOT: dashboard gauges + thermal graph close-up -->

### 5.2 History

The historical dossier for a machine (wireframe 02): title, period photograph (with licence
attribution), description, references, and a **rotor/reflector specification table**
generated from the variant model (real wirings + turnovers).

<!-- SCREENSHOT: history dossier with rotor spec table -->

### 5.3 Configuration

Configure the physical machine (wireframe 03): Historical/Custom mode toggle, per-rotor
type + ring + start position, reflector selector, plugboard pair list, and a Saved
Components drawer. **Apply to Machine** / **Save Config** build a `MachineDefinition` and
send it to the device over the REST API.

<!-- SCREENSHOT: configuration screen -->

### 5.4 Live Model

The interactive Enigma simulator (wireframe 04) — the centrepiece visualisation:

- Press any key on the **on-screen keyboard** (or use the machine) to encode. A glowing
  **pulse animates along the signal path** — keyboard → plugboard → rotors → reflector →
  and back out to the lampboard — highlighting each stage in flight.
- **EXPLODED VIEW** separates the component chain into a staggered exploded diagram.
- The **lit lamp**, **rotor positions**, **active configuration**, and the plaintext /
  ciphertext logs update with every stroke.
- In No-Hardware mode this runs the pure software model; with hardware connected it mirrors
  the physical machine.

<!-- SCREENSHOT: live model with signal pulse mid-trace -->
<!-- SCREENSHOT: live model exploded view -->

### 5.5 Timeline

Three horizontal, left-to-right **ruler-style timelines** over a shared 1918–1952 axis
(wireframe 05): **German** (red), **Asian / Pacific** (orange) and **Allied** (blue). Toggle
theatre filters, scroll horizontally, and click any year-proportional marker to read the
event detail.

<!-- SCREENSHOT: timeline three-track view -->

### 5.6 Map

An equirectangular **European-theatre map** (28°N–67°N, 15°W–45°E) with diamond pins
projected from each location's lat/long (wireframe 06). Pins are colour-coded by alliance
(blue = Allied, red = Axis) and the selected pin glows amber. The detail pane shows the
location's history and a place photo where available.

<!-- SCREENSHOT: map with pins -->

### 5.7 Profiles

The people behind the machines (wireframe 07) — portrait, role and biography for each
figure, with licence attribution where required.

<!-- SCREENSHOT: profiles screen with portrait -->

### 5.8 Configurations

Pre-canned machine configurations (wireframe 08): the historical **Enigma I** replica plus
**10 custom Base64-64 configurations** spanning 3–30 rotors (including a dual-plugboard
variant). Select one to see its rotor count, owning variant and component pipeline, then
**Load into Live Model** to run it in the simulator.

<!-- SCREENSHOT: configurations list + pipeline -->

### 5.9 Settings

Application, display and hardware connection settings, and the about page.

<!-- SCREENSHOT: settings screen -->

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

Screenshots for this guide should be captured from a running build:

1. `dotnet run --project .\src\Software\GUI_App\GUI_App\GUI_App.csproj`
2. Navigate to the screen (use No-Hardware mode for the educational screens).
3. Capture the window and save under `docs\images\` using the filename hinted at each
   `<!-- SCREENSHOT: ... -->` marker, then replace the marker with
   `![caption](images/<file>.png)`.

> Note: automated headless screenshot capture is not yet wired up; captures are manual for
> now. (A headless render harness is a candidate follow-up.)

---

## 9. Known limitations / follow-ups

- **Doxygen code documentation** — a `Doxyfile` is provided at the solution root; Doxygen is
  not installed in the build environment, so run `doxygen Doxyfile` locally to generate the
  HTML API docs into `docs\api\`.
- **Installer** — the Velopack win-x64 installer packaging is a follow-up (tooling not
  installed in the build environment).
- **Stryker mutation testing** — mutation testing is configured but the Stryker global tool
  is not installed in the build environment; run `dotnet tool install -g dotnet-stryker`
  locally, then `stryker run`.
