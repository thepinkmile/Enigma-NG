# Per-OS Build Restructure Plan — Enigmatic Core Library + EnigmaNG.Desktop Head

| | |
| --- | --- |
| **Status** | **Implemented** (core/head migration 2026-12-24, commit `750c908`; per-platform heads 2026-12-31) |
| **Project** | Enigma-NG desktop app (`src\Software\GUI_App`) |
| **Author** | Taylor (Firmware Engineer), Enigma-NG Squad |
| **Version** | 1.2 |
| **Last Updated** | 2026-12-31 |
| **Modelled on** | `src\Software\APP-CodeBreakers` (core/head split with TinyFFR + Velopack) |

Goal: specific Linux and macOS desktop builds (x64 + arm64, plus Windows x64/arm64)
produced from a thin per-platform head project, mirroring how APP-CodeBreakers separates
a platform-agnostic core class library from thin platform head projects.

## Implementation outcome (2026-12-24)

Executed as planned with these deviations/additions:

- **Core library** created as `EnigmaNG.App\EnigmaNG.App.csproj` (assembly `EnigmaNG.App`,
  `RootNamespace ThePinkMile.Enigmatic` — zero source churn). The four hardcoded
  `avares://Enigmatic/...` strings were re-pointed to `avares://EnigmaNG.App/...`
  (MainWindow icon, `EmbeddedImageConverter`, `ProfileLibrary`, `TopicLibrary`).
- **Head** now lives at `EnigmaNG.Desktop\EnigmaNG.Desktop.csproj` — the deferred
  *folder* rename (`GUI_App\GUI_App` → `EnigmaNG.Desktop`) was folded in on 2026-12-30
  (fast-follow; done via file-level `git mv` because the directory rename was denied by
  external file handles). Only `.slnx`, docs and `.gitignore` reference the path.
- **UI tests** reference `EnigmaNG.App` and additionally reference
  `Egodystonic.TinyFFR.Avalonia` **without** the native exclusion, because the
  `MachineScene` smoke test constructs a real TinyFFR scene and needs the native library
  in the test output (the core excludes natives by design).
- **Graceful 2D fallback** (§6.4) was already implemented in `LiveModelView`
  (TinyFFR port commit `03fc336`): native-load failures latch `_capabilityUnavailable`,
  hide the 3D view and show the on-screen-keyboard fallback message.
- **Verification** (2026-12-24, Windows host): solution builds 0 warnings; Models 70/70,
  Integration 22/22, UI 88/88; six-RID publish smoke via the existing profiles —
  `win-x64`, `linux-x64`, `osx-arm64` publishes carry `TinyFFR.Native.*`;
  `linux-arm64`, `win-arm64`, `osx-x64` publish cleanly without natives (fallback applies);
  all 13 OBJ meshes flow into every RID's publish output via the core's `None` items.
- Velopack `vpk` repack flags were already documented in `docs\USAGE.md` §9 (portable
  `vpk` CLI); the `.config\dotnet-tools.json` proposal remains optional.

## Per-platform heads (2026-12-31, owner follow-up — IMPLEMENTED)

The owner asked for **separate head projects per platform**, mirroring the APP-CodeBreakers
example (which itself splits per-platform heads: `CodeBreakers.Desktop`, `.Android`, `.iOS`).
The single six-RID head was replaced by three thin heads, one per OS:

| Head project | Platform | RIDs (profiles) | Platform extras |
| --- | --- | --- | --- |
| `EnigmaNG.Desktop` | **Windows** | `win-x64`, `win-arm64` | `app.manifest`, `enigmatic.ico`, `WinExe`, **Velopack auto-update** |
| `EnigmaNG.Linux` | Linux (X11 via `Avalonia.Desktop`) | `linux-x64`, `linux-arm64` (CM5) | no Velopack yet |
| `EnigmaNG.Mac` | macOS (`Avalonia.Native` via `Avalonia.Desktop`) | `osx-x64`, `osx-arm64` | no Velopack yet; unsigned until a macOS host signs/notarizes (§2.3) |

Mechanics (all CodeBreakers patterns preserved):

- Every head: `OutputType=Exe` (`WinExe` for the Windows head), `AssemblyName=Enigmatic`,
  `RootNamespace ThePinkMile.Enigmatic`, `Avalonia.Desktop` + `Egodystonic.TinyFFR.Avalonia`
  **without** `ExcludeAssets` (the native rider), and a single ProjectReference to
  `EnigmaNG.App`. Each carries only its own platform's publish profiles
  (`Properties\PublishProfiles\*.pubxml`, self-contained, moved with `git mv`).
- `EnigmaNG.Desktop` narrowed `RuntimeIdentifiers` to `win-x64;win-arm64` so a profile-less
  publish can never emit a non-Windows build from the Windows head.
- `HardwareApiLauncher.cs` moved from the Windows head into `EnigmaNG.App` — it is
  platform-agnostic shared head plumbing used identically by all three heads; each head keeps
  its own thin `Program.cs` (help text + launcher + `BuildAvaloniaApp`), with Velopack only in
  the Windows head.
- Native coverage is unchanged (§2.2): natives ship for win-x64 / linux-x64 / osx-arm64 only;
  win-arm64, linux-arm64 and osx-x64 publish cleanly and the LiveModel slice falls back to
  the 2D view at runtime (§6).
- `Enigmatic.slnx` lists all three heads; `.gitignore` negations extended to the new
  `Properties\PublishProfiles` directories.

**Verification (2026-12-31, Windows host):** solution build 0 warnings / 0 errors; Models 70,
Integration 22, UI 187 tests green; self-contained publish smokes via the new per-head profiles
— `linux-x64` (ELF apphost + `libTinyFFR.Native.so`), `osx-arm64` (Mach-O apphost +
`libTinyFFR.Native.dylib` + `libAvaloniaNative.dylib`) and `win-x64` (`TinyFFR.Native.dll`)
all verified; Linux/macOS binaries cannot be executed on Windows, so only output structure was
checked.

---

## 0. What APP-CodeBreakers does today (reference anatomy)

Studied from `src\Software\APP-CodeBreakers\src`:

| Piece | File | Role |
| --- | --- | --- |
| Core library | `CodeBreakers\CodeBreakers.csproj` | Plain SDK class library (no `OutputType`): App, views, view-models, assets. References `Avalonia`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`, `CommunityToolkit.Mvvm`, DI, `System.Reactive`. References TinyFFR **with `ExcludeAssets="native"`** so the core never carries platform binaries. Copies `Assets\Models\*.obj` with `CopyToOutputDirectory` + `CopyToPublishDirectory` (flows transitively to the head's output). |
| Desktop head | `CodeBreakers.Desktop\CodeBreakers.Desktop.csproj` | `OutputType=WinExe`, `ApplicationManifest=app.manifest`; references `Avalonia.Desktop`, **`Egodystonic.TinyFFR.Avalonia` without `ExcludeAssets`** (this is what pulls the native runtimes in), `Velopack`; project-references the core. `Program.cs` only: `VelopackApp.Build().Run()`, auto-update check, `BuildAvaloniaApp().StartWithClassicDesktopLifetime(args)`. |
| Other heads | `CodeBreakers.Android`, `CodeBreakers.iOS` | Same pattern per mobile platform (out of scope here, but the pattern scales). |
| Central versioning | `Directory.Build.props`, `Directory.Packages.props` | Shared TFM (`net11.0`), nullable/implicit-usings, and **Central Package Management** (`ManagePackageVersionsCentrally`, `CentralPackageTransitivePinningEnabled`) with `AvaloniaVersion=12.1.4`, `Egodystonic.TinyFFR.Avalonia 1.0.0`, `Velopack 1.2.161`. |
| Tooling | `.config\dotnet-tools.json` | Manifest with `dotnet-stryker` **and `vpk` 1.2.161** (Velopack packer CLI) — so `dotnet tool restore` in the solution root gives you `vpk` for repack steps. |

Key mechanic to copy: the core declares TinyFFR with `ExcludeAssets="native"`; the head
re-references the same package **without** the exclusion, so native `runtimes/<rid>/native`
assets land only in the head's (published) output.

---

## 1. Target layout (post-Jordan rename)

Assumption: Jordan's rename lands first, leaving a `GUI_App\` (or `EnigmaNG.Desktop\`)
folder containing the renamed app csproj. This plan assumes the final names below; adjust
paths mechanically if Jordan chose different folder names.

```text
src\Software\GUI_App\
  EnigmaNG.App\                       ← NEW core class library ("Enigmatic core")
    EnigmaNG.App.csproj                (no OutputType; RootNamespace ThePinkMile.Enigmatic)
    App.axaml / App.axaml.cs
    Program-free: no Main entry point
    MotionPreference.cs
    Shell\        (MainWindow.axaml(.cs), ShellViewModel.cs, Converters.cs)
    Slices\       (all slice views + view-models, incl. Hardware\ client + DemoTelemetry)
    Controls\     (RingGauge, StageChain, ThermalGraph, WorldMap*, etc.)
    Visualization\ (MachineScene, LabMachine, EnigmaKeyboard, MachineLettering, ...)
    Assets\       (icon-256.png, icon .ico NOT here — icon stays with head;
                   Models\*.obj via None/copy items)
    Content\      (profiles.json as AvaloniaResource)
  EnigmaNG.Desktop\                   ← renamed head (Jordan's project), slimmed down
    EnigmaNG.Desktop.csproj            (WinExe, AssemblyName Enigmatic, app.manifest)
    Program.cs                         (entry point: --help, --slice, --demo-telemetry,
                                        VelopackApp.Build().Run(), BuildAvaloniaApp)
    app.manifest                       (NEW: Windows DPI awareness; harmless elsewhere)
    Properties\PublishProfiles\*.pubxml (the six existing RID profiles move here)
  EnigmaNG.Models\                    (unchanged)
  EnigmaNG.HardwareContracts\         (unchanged)
  EnigmaNG.HardwareApi\               (unchanged)
  Tests\EnigmaNG.{Models,UI,Integration}.Tests\   (UI.Tests re-points at EnigmaNG.App)
  Enigmatic.slnx                      (updated: EnigmaNG.App + EnigmaNG.Desktop)
  .config\dotnet-tools.json           (NEW: vpk 1.2.161, dotnet-stryker 4.8.1)
```

### 1.1 Project split details

**`EnigmaNG.App` (core, class library):**

- `Sdk="Microsoft.NET.Sdk"`; `TargetFramework net11.0`; `RootNamespace ThePinkMile.Enigmatic`
  (**all namespaces stay `ThePinkMile.Enigmatic.*` — zero source namespace churn**; only the
  `.csproj` path changes).
- `AssemblyName` left default (`EnigmaNG.App.dll`) to avoid clashing with the head's
  branded `Enigmatic.exe` in shared output folders. (Naming alternative if the owner prefers
  product-name parity with CodeBreakers: folder/project `Enigmatic\Enigmatic.csproj` —
  acceptable, since core `.dll` and head `.exe` may share a base name, but the prefixed name
  keeps the solution consistent.)
- `AvaloniaUseCompiledBindingsByDefault=true` (moved from the app csproj).
- Packages: `Avalonia`, `Avalonia.Themes.Fluent`, `Avalonia.Fonts.Inter`, `Material.Avalonia`,
  `Material.Icons.Avalonia`, `CommunityToolkit.Mvvm`, `Microsoft.Extensions.DependencyInjection`,
  and **`Egodystonic.TinyFFR.Avalonia` with `ExcludeAssets="native"`**.
- Resources: `AvaloniaResource` items for `Assets\**` (icon-256), linked `..\..\..\Data\images\*.{jpg,png}`,
  `Content\profiles.json`.
- `None Include="Assets\Models\*.obj"` with `CopyToOutputDirectory=PreserveNewest` +
  `CopyToPublishDirectory=PreserveNewest` (transitive flow to head output, as in CodeBreakers).
- ProjectReferences: `EnigmaNG.Models`, `EnigmaNG.HardwareContracts`.
- `NoWarn` carries over: `AVLN3001;AVA2002` (and any analyzer suppressions the app csproj had).
- No `RuntimeIdentifiers`, no `ApplicationIcon`, no `OutputType` — none belong in a library.

**`EnigmaNG.Desktop` (head, executable):**

- `OutputType=WinExe` (suppresses console on all platforms under Avalonia — same note the
  current csproj documents), `BuiltInComInteropSupport=true`, `AssemblyName=Enigmatic`,
  `RootNamespace ThePinkMile.Enigmatic`, `ApplicationIcon Assets\enigmatic.ico` (or head-local copy).
- `ApplicationManifest=app.manifest` (new file — copy the CodeBreakers.Desktop manifest for
  PerMonitorV2 DPI awareness).
- Packages: **`Avalonia.Desktop`**, **`Egodystonic.TinyFFR.Avalonia` (NO exclusion — native
  rider)**, `Velopack`.
- `RuntimeIdentifiers=win-x64;win-arm64;linux-x64;linux-arm64;osx-x64;osx-arm64` (moved from
  the current app csproj so profile-less `dotnet publish -r <rid>` still works).
- `Program.cs` stays in the head exactly as today (it already runs `VelopackApp.Build().Run()`
  and handles `--help`/`--slice`/`--demo-telemetry`); it references `App` from the core.
- ProjectReference: `EnigmaNG.App` only (Models/HardwareContracts flow transitively).

### 1.2 Namespace impact

**None.** Root namespaces are explicit (`ThePinkMile.Enigmatic`,
`ThePinkMile.Enigmatic.Slices.*`, etc.) and travel with the files. Only project metadata
(`RootNamespace` for new files, `.slnx` entries, project references, and the `docs/api` Doxyfile
if it names GUI_App paths) needs updating. UI tests already import
`ThePinkMile.Enigmatic.*` namespaces and are unaffected beyond the csproj reference swap.

---

## 2. Per-OS build production

### 2.1 Publish profiles (all six already exist)

`Properties\PublishProfiles\{win-x64,win-arm64,linux-x64,linux-arm64,osx-x64,osx-arm64}.pubxml`
each set `Configuration=Release`, `Platform=AnyCPU`, the `RuntimeIdentifier`, and
`SelfContained=true`. They move with the head project folder; content needs no change beyond
the comment header (project name). Usage from the solution root:

```powershell
dotnet publish .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj `
  /p:PublishProfile=Properties\PublishProfiles\linux-arm64.pubxml
```

### 2.2 RID matrix and who carries natives

| RID | TinyFFR native in 1.0.0? | Build from Windows? | Notes |
| --- | --- | --- | --- |
| `win-x64` | ✅ `TinyFFR.Native.dll` + assimp + SDL2 | ✅ | Primary dev/CI target |
| `win-arm64` | ❌ **missing** | ✅ publish; ⚠️ runtime | See Risks |
| `linux-x64` | ✅ `libTinyFFR.Native.so` + libassimp/libSDL2/libc++/libunwind | ✅ | CM5 is arm64 — this is desktop Linux |
| `linux-arm64` | ❌ **missing** | ✅ publish; ⚠️ runtime | **CM5 target** — highest-impact gap |
| `osx-x64` | ❌ **missing** | ✅ publish; ⚠️ runtime | Intel Macs |
| `osx-arm64` | ✅ `libTinyFFR.Native.dylib` + libassimp/libSDL2 | ✅ | Apple Silicon Macs |

Verified from the local NuGet cache (`%USERPROFILE%\.nuget\packages\egodystonic.tinyffr\1.0.0\runtimes\`)
and the `Egodystonic.TinyFFR.Avalonia` nuspec dependency graph
(`Egodystonic.TinyFFR 1.0.0`, `[exclude: Build,Analyzers]`).

**Native-asset flow (the CodeBreakers mechanic):** core declares
`Egodystonic.TinyFFR.Avalonia` with `ExcludeAssets="native"`; the head references the same
package with no exclusion, so `runtimes/<rid>/native/*` is selected only for the head's RID
during publish. For RIDs with no native folder, publish still succeeds but the native library
is absent → the TinyFFR 3D scene must degrade gracefully (see Risks/mitigations).

### 2.3 Velopack wiring

- `Velopack` package + `VelopackApp.Build().Run()` + auto-update `UpdateManager` flow already
  exist in the current `Program.cs` (head keeps them).
- Add `.config\dotnet-tools.json` at `src\Software\GUI_App\` with `vpk` 1.2.161 (and
  `dotnet-stryker` 4.8.1 to match `stryker-config.json` usage), mirroring
  `APP-CodeBreakers\src\.config\dotnet-tools.json`. Then `dotnet tool restore` provides `vpk`.
- Per-platform repack (run from the solution root after each publish; `vpk` can produce all
  platform packs from a Windows host):

```powershell
# Windows
dotnet publish ... /p:PublishProfile=Properties\PublishProfiles\win-x64.pubxml
vpk pack -p .\artifacts\win-x64\publish -r win-x64 -u <VELOPACK_FEED_URL> -g Enigmatic
# Linux
dotnet publish ... /p:PublishProfile=Properties\PublishProfiles\linux-x64.pubxml
vpk pack -p .\artifacts\linux-x64\publish -r linux-x64 -u <VELOPACK_FEED_URL> -g Enigmatic
# (repeat for win-arm64 / linux-arm64 / osx-x64 / osx-arm64 with the matching profile)
```

  `-u` accepts a velopack flow source (matching the app's `VelopackFlowSource`) or any
  Velopack-compatible feed; `-g` sets the release channel/product name. Exact flags to be
  confirmed against `vpk pack --help` at implementation time (the CodeBreakers repo pins the
  tool but contains no repack script, so flag spelling is not yet nailed down in-repo).

- **macOS caveat:** Velopack *packing* works from Windows, but code signing and notarization
  of `.app`/dylibs require a macOS host (or Azure Trusted Signing). Until then, macOS builds
  are unsigned — Gatekeeper will require right-click→Open. Flag to the owner as a follow-up,
  not a blocker for the restructure.

---

## 3. Test project impacts

| Project | Reference today | After split |
| --- | --- | --- |
| `Tests\EnigmaNG.UI.Tests` | `..\..\GUI_App\EnigmaNG.Desktop.csproj` | `..\..\EnigmaNG.App\EnigmaNG.App.csproj` (the ONLY test change). `UiTestBootstrap` uses `App`, `ShellViewModel`, and slice view-models — all core. Headless tests never needed `Avalonia.Desktop`, `Velopack`, or TinyFFR natives; dropping the head reference also *removes* TinyFFR native assets from the test output (faster, cleaner). `Avalonia.Headless.XUnit` package reference is unchanged. |
| `Tests\EnigmaNG.Integration.Tests` | `EnigmaNG.HardwareApi`, `EnigmaNG.Models` | **Unchanged** — `WebApplicationFactory<Program>` binds the HardwareApi `Program`, not the GUI one. |
| `Tests\EnigmaNG.Models.Tests` | `EnigmaNG.Models` | **Unchanged.** |

`Enigmatic.slnx`: replace the single `GUI_App/EnigmaNG.Desktop.csproj` entry with
`EnigmaNG.App/EnigmaNG.App.csproj` + `EnigmaNG.Desktop/EnigmaNG.Desktop.csproj`.
Housekeeping: `docs\api` (Doxyfile) and `docs\USAGE.md` mention build commands — update paths
in the same PR that does the migration (doc-only).

---

## 4. Step-by-step migration sequence

All steps executable on Windows; Linux/macOS output via cross-publish only. Each step ends
with the verification commands to run before proceeding. (Rebase this sequence onto whatever
Jordan's rename actually produces — step 0 absorbs his outcome.)

**Step 0 — Confirm rename landed.**

```powershell
git pull; git log --oneline -5   # Jordan's EnigmaNG.Desktop rename commit present?
dotnet build .\src\Software\GUI_App\Enigmatic.slnx
```

**Step 1 — Scaffold `EnigmaNG.App` core project (no moves yet).**
Create `EnigmaNG.App\EnigmaNG.App.csproj` (section 1.1 metadata/packages) as an empty
library wired into `Enigmatic.slnx`.

```powershell
dotnet build .\src\Software\GUI_App\EnigmaNG.App\EnigmaNG.App.csproj
```

**Step 2 — Move platform-agnostic sources from the app project into `EnigmaNG.App`.**
Move `App.axaml*`, `MotionPreference.cs`, `Shell\`, `Slices\`, `Controls\`, `Visualization\`,
`Assets\` (except the `.ico`), `Content\`; keep `Program.cs` in the head. Use
`git mv` per file/folder to preserve history; coordinate with other agents so no one else is
mid-edit in those folders (this is the one step that touches owned files).
Verify:

```powershell
dotnet build .\src\Software\GUI_App\Enigmatic.slnx
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Models.Tests
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Integration.Tests
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.UI.Tests
```

**Step 3 — Slim the head.**
Remove from the head csproj everything that moved to the core (Avalonia base packages,
Material.*, Mvvm, DI, Models/HardwareContracts refs, AvaloniaResource/None items,
`AvaloniaUseCompiledBindingsByDefault`); keep/add `Avalonia.Desktop`, `Velopack`,
TinyFFR **without** exclusion, `RuntimeIdentifiers`, icon, new `app.manifest`. Update
`EnigmaNG.UI.Tests` ProjectReference to `EnigmaNG.App`. Verify: same four commands as
Step 2, plus confirm native flow:

```powershell
dotnet publish .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj -r win-x64 -c Release -o .\artifacts\smoke\win-x64
Get-ChildItem .\artifacts\smoke\win-x64 -Filter "*TinyFFR*"   # expect TinyFFR.Native.dll + SDL2.dll + assimp-vc143-mt.dll
```

**Step 4 — Publish smoke per RID (cross-publish from Windows).**

```powershell
foreach ($rid in 'win-x64','win-arm64','linux-x64','linux-arm64','osx-x64','osx-arm64') {
  dotnet publish .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj -r $rid -c Release -o ".\artifacts\smoke\$rid"
}
```

Expected: all six succeed; TinyFFR natives present for win-x64/linux-x64/osx-arm64 only
(the other three publish cleanly but without natives — tracked under Risks). Spot-check
`artifacts\smoke\linux-arm64` contains `Enigmatic` (ELF aarch64) and `artifacts\smoke\osx-x64`
contains `Enigmatic` (Mach-O x86-64) via `file`-equivalent tooling or `dotnet` publish logs.

**Step 5 — Velopack tooling + repack dry run.**
Add `.config\dotnet-tools.json` (vpk 1.2.161, dotnet-stryker 4.8.1); `dotnet tool restore`;
`vpk pack` for win-x64 against a local/test feed URL; verify the generated
`Releases.json`/`RELEASES*` assets. Repeat for one Linux and one macOS RID.

**Step 6 — Docs + cleanup.**
Update `docs\USAGE.md` (build/publish commands), Doxyfile paths if needed, this plan's
status header → Implemented. Final full verification:

```powershell
dotnet build .\src\Software\GUI_App\Enigmatic.slnx
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Models.Tests
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.UI.Tests
dotnet test .\src\Software\GUI_App\Tests\EnigmaNG.Integration.Tests
```

---

## 5. Risks and open questions

1. **TinyFFR native coverage is the dominant risk.** *(Resolution in §6 — 1.1.0/1.2.0 do NOT
   widen coverage; graceful degradation is required.)* `Egodystonic.TinyFFR 1.0.0` ships native
   assets for **win-x64, linux-x64, osx-arm64 only** (verified in the local package cache).
   `win-arm64`, `linux-arm64`, and `osx-x64` publishes succeed but contain no
   `TinyFFR.Native` library → `MachineScene` construction will throw
   `DllNotFoundException`/`EntryPointNotFoundException` at runtime on those platforms.
   **linux-arm64 matters most — it is the CM5 target.** Mitigations, in order:
   - **Upgrade the package:** NuGet lists `1.1.0` and `1.2.0` (the 1.2.0 nupkg is ~220 MB,
     consistent with broader native coverage, but **this is unverified**). Verify before
     committing: download the nupkg (`Invoke-WebRequest
     https://api.nuget.org/v3-flatcontainer/egodystonic.tinyffr/1.2.0/egodystonic.tinyffr.1.2.0.nupkg`)
     or check the Egodystonic/TinyFFR GitHub releases/README for the `runtimes/` matrix; then
     inspect `runtimes\` for `linux-arm64`, `osx-x64`, `win-arm64`. If present, bump
     `Egodystonic.TinyFFR.Avalonia` in both projects and re-run Step 4.
   - **Graceful degradation regardless:** wrap TinyFFR scene initialisation
     (`Visualization\MachineScene` / LabMachine wiring) in a capability probe
     (try-load native, else fall back to the existing 2D/educational rendering with a visible
     "3D unavailable on this platform" note). This is required even with full native coverage
     so a bad package day never bricks the app.
   - **Last resort:** build TinyFFR natives for the missing RIDs (upstream work) or drop the
     3D scene from those builds.
2. **Central Package Management adoption is optional but recommended.** CodeBreakers uses
   `Directory.Packages.props`; the Enigma-NG solution currently pins versions inline and has a
   version skew (app on Avalonia 12.2.0 vs CodeBreakers 12.1.4; TinyFFR.Avalonia requires
   Avalonia `[12.0.0,13.0.0)` — compatible). Adopting CPM is a separate, low-risk cleanup;
   not a prerequisite for the split.
3. **Concurrent ownership.** Step 2 moves files other agents are actively editing
   (Slices/, Visualization/, Shell/). Schedule it when those agents are idle; it is the only
   step with merge-conflict exposure.
4. **Velopack specifics.** The repo pins `vpk` but has no in-repo repack script; exact
   `vpk pack` flags (feed URL form, `-g` channel, per-RID output layout) must be confirmed
   against `vpk pack --help` during Step 5. macOS signing/notarization needs a Mac (or
   Trusted Signing) — unsigned macOS builds until then.
5. **`WinExe` on non-Windows** is intentional and safe under Avalonia (console-window
   suppression is a Windows-only effect); CodeBreakers.Desktop does the same.
6. **Self-contained payload size.** All six profiles are `SelfContained=true`; expect
   ~70–150 MB per RID publish (framework + TinyFFR natives). Fine for museum kiosk
   deployments; consider framework-dependent + Velopack runtime packs later if size matters.

---

## 6. Native coverage verification (resolved 2026-12-23)

Risk #1 from §5 was verified directly by downloading the candidate nupkgs from NuGet.org
(`api.nuget.org/v3-flatcontainer/...`) into the git-ignored `temp\tinyffr-probe\` folder and
inspecting the zip layout (script kept at `temp\tinyffr-probe\inspect.ps1`; large nupkgs
deleted afterwards — all commands below are reproducible).

### 6.1 Findings — per-version native RID matrix

| Package version | Package size | `runtimes/` RIDs | Missing gaps | Managed TFM |
| --- | --- | --- | --- | --- |
| `Egodystonic.TinyFFR` 1.0.0 | ~209 MB (local cache) | win-x64, linux-x64, osx-arm64 | win-arm64, linux-arm64, osx-x64 | net9.0 |
| `Egodystonic.TinyFFR` 1.1.0 | 219,214,759 B (~209 MB) | win-x64, linux-x64, osx-arm64 | **identical gaps** | (core lib) |
| `Egodystonic.TinyFFR` 1.2.0 | 220,161,989 B (~210 MB) | win-x64, linux-x64, osx-arm64 | **identical gaps** | net10.0 |
| `Egodystonic.TinyFFR.Avalonia` 1.0.0 / 1.1.0 / 1.2.0 | ~93–94 KB each | *(no `runtimes/` at all — pure managed wrapper)* | n/a | net9.0 → net10.0 (1.1.0+) |

Native file sets (identical in 1.0.0 → 1.2.0):

- `win-x64`: `TinyFFR.Native.dll`, `SDL2.dll`, `assimp-vc143-mt.dll`
- `linux-x64`: `libTinyFFR.Native.so`, `libSDL2-2.0.so.0`, `libassimp.so.6`, `libc++.so.1`, `libc++abi.so.1`, `libunwind.so.1`
- `osx-arm64`: `libTinyFFR.Native.dylib`, `libSDL2-2.0.0.dylib`, `libassimp.6.dylib`

**Conclusion: upgrading to 1.1.0 or 1.2.0 does NOT add linux-arm64, win-arm64, or osx-x64
natives.** The coverage is unchanged across all three versions.

### 6.2 Dependency chain

- `Egodystonic.TinyFFR.Avalonia {v}` → `Avalonia [12.0.0, 13.0.0)` (compatible with the app's
  12.2.0) + `Egodystonic.TinyFFR {v}` (exact pin), both `exclude="Build,Analyzers"`.
- `Egodystonic.TinyFFR 1.2.0` → `Microsoft.Extensions.Logging.Abstractions 10.0.0`; targets
  `net10.0` (fine for our `net11.0` app; 1.0.0 targeted net9.0).
- All natives ride transitively through the core package's `runtimes/` — the head-project
  `ExcludeAssets` dance in §2.2 remains the correct flow regardless of version.

### 6.3 Upstream intent

The 1.2.0 `PACKAGE_README.md` states support for *"Windows, MacOS (Apple Silicon only),
Linux (Debian/Ubuntu)"* — matching the shipped RIDs exactly. The gaps are **upstream design
scope, not a packaging accident**, so no near-term release is expected to fill
linux-arm64 / win-arm64 / osx-x64. (Source: github.com/Egodystonic/TinyFFR, commit
`945a7ef` per the nuspec.)

### 6.4 Recommendation

1. **Stay on `Egodystonic.TinyFFR.Avalonia 1.0.0`** for the migration (no coverage benefit
   from upgrading; 1.2.0's net10.0 target and API drift are unneeded risk). Revisit upgrades
   only for features/fixes, verified against the RID matrix above each time.
2. **Graceful degradation is mandatory, not optional**, for `win-arm64`, `linux-arm64`, and
   `osx-x64` builds. Design:
   - Add a 3D-capability probe next to `Visualization\MachineScene` usage: attempt TinyFFR
     scene/native initialisation inside try/catch (`DllNotFoundException`,
     `EntryPointNotFoundException`, TinyFFR's own native-load exception), OR pre-check
     `RuntimeInformation.RuntimeIdentifier` against the supported set
     `{win-x64, linux-x64, osx-arm64}` — prefer the try/catch probe as it also survives
     future package matrix changes; cache the result once per process.
   - When unavailable: keep the app fully functional on the existing 2D/educational
     visualisations (LabMachine, keyboard/lampboard controls) and surface a visible,
     non-modal notice ("3D machine view unavailable on this platform — using 2D view")
     instead of throwing at startup. The No-Hardware/demo modes already prove the app can
     run without the 3D path.
   - Publish smoke (Step 4, §4) must additionally assert that the three supported RIDs'
     outputs contain `TinyFFR.Native.*` and that the unsupported three publish cleanly with
     a documented runtime notice.
3. **CM5 / linux-arm64 long-term option (owner decision, out of migration scope):** build
   `libTinyFFR.Native.so` for aarch64 Linux from the upstream source (CMake/C++, repo pinned
   in the nuspec) or request the RID via a GitHub issue / Discord
   (discord.gg/5vMDq7znwj). Until then, CM5-hosted Enigmatic runs with the 2D fallback, or a
   linux-x64 dev machine is used for 3D.
4. **osx-x64 (Intel Macs):** upstream explicitly targets Apple Silicon only for macOS. If
   Intel-Mac support is required by the owner, the same fallback notice applies; the osx-x64
   RID profile can still be kept for build-completeness.

---

*Prepared by Taylor (Firmware Engineer) per owner request for "specific Linux and Mac desktop
builds" modelled on `src\Software\APP-CodeBreakers`. Migration dispatch follows Jordan's
`EnigmaNG.Desktop` rename.*
