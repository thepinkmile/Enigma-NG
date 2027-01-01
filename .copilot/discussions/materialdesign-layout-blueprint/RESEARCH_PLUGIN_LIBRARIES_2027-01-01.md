# Plugin Architecture Research Report — Enigma-NG (research agent, 2027-01-01)

## Summary

`natemcmaster/DotNetCorePlugins` (NuGet: `McMaster.NETCore.Plugins`, v2.0.0) remains the strongest
general-purpose ALC-based plugin host on .NET and directly matches the owner's requirements:
per-plugin `AssemblyLoadContext` isolation, `plugins/` folder discovery, empty-ctor materialisation
via reflection, and shared-type contracts. It targets **net8.0 only** and is officially in
**maintenance mode**, but it runs fine on newer runtimes and nothing reports breakage on .NET 10+.
The critical caveat is **not** the loader — it's Avalonia: loading plugin UI from a separate ALC
works, but **unload/reload of Avalonia content is still an open Avalonia issue (#17129)**.
Recommendation: use McMaster.NETCore.Plugins as the isolation substrate + a thin custom registration
layer + **wieslawsoltes/Dock** for docking; design for load-at-startup, unload-at-exit only.

## 1. natemcmaster/DotNetCorePlugins today

- Status: not archived; 1,835★/241 forks; last push 2026-09-07; latest release **v2.0.0
  (2025-01-05)**; issue #117 "Project status: maintenance mode" (no new features, PRs accepted).
- Provides: `PluginLoader.CreateFromAssemblyFile(dll, sharedTypes, isUnloadable)` — collecting
  `ManagedLoadContext` honouring the plugin's own deps.json/runtimeconfig.json (true dependency
  isolation); shared types resolve to the host's copy; **empty-ctor materialisation is the
  documented pattern**; collectible ALCs; hot-reload sample; contextual reflection.
- Discovery is DIY (enumerate `plugins/*/*.dll` — trivial, README shows it).
- Only UI-framework integration is ASP.NET Core MVC/Razor; **no Avalonia/WPF samples or known
  Avalonia-specific issues** (zero search results).
- .NET 8/9/10/11: targets net8.0; open issue #307 "Support for .NET10" (no maintainer commitment,
  no reported breakage). A net8.0 library loads fine on newer runtimes — **verify on .NET 11 early
  as a spike**.

## 2. ALC isolation realities for a UI app

- Unload is best-effort: an ALC only collects when nothing from it is rooted (statics, handlers,
  timers, observables).
- Avalonia: issue #13935 fixed by PR #13974 (cleanup hooks for ALC Unloading:
  `AvaloniaPropertyRegistry.UnregisterByModule`, style refs, `AssetLoader.InvalidateAssemblyCache`).
  **But not solved**: open #17129 — observables/animations stay rooted; RELOADING a module fails
  (internal `AssemblyDescriptorResolver` returns the half-unloaded assembly for `avares://` lookups).
- Practical pattern: loading plugin UserControls/AXAML from a plugin ALC at startup works; design
  so plugins don't need mid-session unload; treat unload as exit-time cleanup.
- Must stay in default context (sharedTypes): plugin-contract assembly, Avalonia assemblies, MS
  DI abstractions, the docking library, content-API client contracts. Plugin private deps isolate.

## 3. Alternatives survey

| Option | Maturity | ALC isolation | Avalonia fit | Maintenance | Verdict |
|---|---|---|---|---|---|
| McMaster.NETCore.Plugins 2.0 | Good (1.8k★) | ✅ deps.json-aware | ⚠️ no UI samples; unload caveats | Maintenance mode; net8.0 | **Best substrate** |
| Hand-rolled ALC + MS DI | DIY | ✅ full control | ✅ | n/a | Viable fallback (~same effort; lib is ~1.5k LOC glue) |
| Asv.Avalonia.Plugins (asv-soft) | Young, production-proven in asv-drones | ✅ per-plugin ALC | ✅✅ Avalonia-native (plugins folder, contract API, registration classes) | Small/single-vendor | **Closest prior art — study/copy patterns** |
| Prism.Avalonia (AvaloniaCommunity, active) | Mature | ❌ default-context loading | ✅ regions/composites | Active | **Fails ALC requirement — poor fit** |
| Docking: wieslawsoltes/Dock (1,512★, active) | Mature | n/a | ✅ Dock.Avalonia | Active | **Pick for VS-style docking** (Avalonia.UpDock weaker; UniDock stale; AvaloniaDockApplication ARCHIVED) |

## 4. Recommendation

**Basis: McMaster.NETCore.Plugins 2.0.0** for ALC isolation + discovery, thin Enigma-owned
registration layer on top, **Dock (wieslawsoltes)** for docking. It is the only option giving real
per-plugin dependency isolation via deps.json, it already documents the empty-ctor materialisation
the blueprint demands, it is Apache-2.0 and small enough to fork if maintenance stalls, and docking
stays orthogonal.

Proposed contract shape (shared `Enigma.Plugin.Abstractions` in sharedTypes):

```csharp
public interface IEnigmaPlugin
{
    PluginIdentity Identity { get; }            // name, version, author, license text/URL
    void ConfigureServices(IServiceCollection services);
    void RegisterViews(IViewTemplateRegistry views);      // page tools & property drawers
    void RegisterMenuItems(IMenuExtensionPoint menus);   // keyed to existing top-level menus
    Task MigrateContentAsync(IContentMigrationContext ctx, CancellationToken ct);
}
```

Host flow: enumerate `plugins/<name>/<name>.dll` → `PluginLoader.CreateFromAssemblyFile(dll,
isUnloadable: true, sharedTypes: [IEnigmaPlugin, IServiceCollection, ...Avalonia types...])` →
scan for `IEnigmaPlugin` → `Activator.CreateInstance` → call registration methods in order →
register views as Dock content.

**Risks:** (1) net8.0-only target — spike on .NET 11 week 1; fallback = hand-roll (~1.5k LOC).
(2) No runtime unload/reload for Avalonia plugins (#17129) — commit to load-at-startup/unload-at-exit
(already the owner's ruling). (3) Maintenance mode — keep a vendored copy ready. (4) `avares`
resource pitfalls — compile plugin AXAML resources into the plugin assembly; test asset resolution
from non-default ALC early.

**Gaps:** "ManagedSteamPlugins/PluginFramework" — no credible repos found; if the owner meant
something specific, ask. Metadata verified live; no .NET 11 build run.