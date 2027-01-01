# Current-State Page-Structure Catalog — Enigmatic (Rowan, read-only, 2026-12-31)

Avalonia 12 + Material.Avalonia 3.22.1 (toolkit styles only).

## 0. Shell
`MainWindow.axaml` + `ShellViewModel`: 3×2 grid — collapsible nav rail (72/240px), 64px header
(`HeaderTitle` + `HeaderTagline` set by a `switch` in `Navigate()`), `ContentControl` host, 40px
status bar, splash overlay. Rail nav = hard-coded buttons + Click handlers. Accordion sections;
No-Hardware mode gates Configuration.

## 1. Per-slice structure (summary)
| Slice | Root | In-page title | Conventions | State surfaces | One-offs |
|---|---|---|---|---|---|
| Dashboard | ScrollViewer→Stack, 2×2 panel grid + full-width | none | `Border.panel` cards; RingGauge×4, ThermalGraph | chips "HEALTHY/WARM"; encoder badge; demo fault btn | two-column activity feed |
| LiveModel | ScrollViewer→6-row Grid | none | mdToggle toolbar; TinyFFR 3D + 420px side panel | SceneFallback panel; ActiveTrace line | SignalPathChain; keyboard code-behind |
| Timeline | Grid `*,Auto` canvas + 340px pane | none | custom Canvas rulers/tracks; chips; −/+/dot zoom; 112px events list | theatreChip filters | code-behind wheel/pinch zoom |
| Map | Grid `*,Auto` map + 380px pane | none | custom Canvas + legend; chips; zoom row; 112px locations list | theatreChip (re-declared); globe toggle | legend/scrim; related-events text |
| History | Grid `*,300` detail + list rail | **yes** 22px | photo+Scrim; sectionTitle; rotor-spec table | Scrim captions | only unpanneled detail; only in-pane title |
| Configurations | Grid `*,340` detail + list rail | **yes** 20px | photo GridSplitter; StageChain; rotor rows | "{0}R" badge | two-way PhotoTrackHeight |
| Profiles | Grid `*,340` detail + list rail + search | **yes** 20px | bio ItemsControl; search (only slice with one) | portrait collapses | two-way PhotoTrackWidth |
| Configuration (HW) | Grid `Auto,*,Auto` | none | toolbar; rotor cards ×4 copy-paste; socket grid; 280px drawer | status line; empty-plugboard text | amber Apply; socket Button template |
| Topics | Grid `*,360` card + list rail | **yes** 20px | linkChip deep-links; fieldLabel rows; sources HyperlinkButton | unresolvable-chip disabled | only cross-slice deep-link chips |
| Settings | ScrollViewer→Stack MaxWidth 720 | none | 180px-label settings rows; license list | none | only non-list/detail slice |

## 2. Inconsistency inventory (key items)
- `Border.panel` style: byte-identical copy-paste in **8 view files**; History lacks it; Map wraps
  panel outside ScrollViewer, others inside.
- `sectionTitle`: duplicated 7× with differing margins; some headings bypass the style (FontSize 9 vs 11).
- Detail/list pane widths: **six values** (280/300/340/360/380/420), no token.
- List selector: right-rail ListBox (4 slices, widths differ) vs under-canvas ListBox (2 slices,
  re-implemented); search only in Profiles.
- Chips: **four hand-rolled families** (theatreChip ×2 verbatim, mdToggle, linkChip, chip+badges).
- Titles: shell header on every page **plus** in-pane titles on 4 list slices → double titling.
- Empty/degraded states: four different approaches, no shared block.
- Zoom cluster (−/+/7-dots) duplicated Timeline+Map; photo+Scrim caption triplicated; rotor-spec
  tables near-duplicated.

## 3. MaterialDesign usage map
- Material.Avalonia 3.22.1 + Material.Icons.Avalonia 3.0.2 installed; **only MaterialToolKit.xaml
  included; ZERO Material controls used in views** (no Card/Dialog/Snackbar/NavigationRail/Chip).
  Material.Icons appears unused — all icons are Unicode glyphs.
- App.axaml carries large theme-patch styles (form controls broken under dark theme) — toolkit
  integration is currently style-only.
- Legitimately custom (rendering, not theming): RingGauge, ThermalGraph, StageChain,
  SignalPathChain, WorldMapLayer/GlobeLayer, ~12 converters.

## 4. Shared-building-block candidates (Rowan's professional read)
1. Page chrome / slice scaffold  2. Card/panel (collapse 8× duplicate)  3. Section title/header bar
4. Status chip (one control for all four families)  5. List+detail selector (width token, search,
collapse behaviour)  6. Zoom control cluster  7. Photo card w/ Scrim caption  8. Empty/degraded
state block  9. Settings row  10. Toolbar row.

## 5. Plugin / vertical-slice facts
- `SliceId` enum (10 values) in ShellViewModel; `--slice <id>` deep-link parses it.
- DI: one `AddSingleton<TViewModel>()` per slice; **ShellViewModel takes all 10 VMs as constructor
  params** — no ISlice interface, no scanning, no registration abstraction.
- MainWindow hard-codes rail buttons + Click handlers, 10 DataTemplates, section membership.
- Header title via `switch`; History/LiveModel headers update via shell→slice PropertyChanged
  coupling; cross-slice wiring (SetCurrentAction, RelatedLinkActivation, SavedConfigurations) lives
  in the shell.
- Shell also owns hardware detection, status-bar polling, text-scale plumbing.
- Views are plain UserControls per slice folder; shared code in `Controls\` and `Content\`
  (content-plugin precedent exists for data).