# Wireframe Fidelity Audit

| Field | Value |
| ----- | ----- |
| Status | Audit snapshot — read-only analysis, no code changed |
| Project | Enigmatic (Enigma-NG) Avalonia desktop app |
| Author | Alex (Systems Integration Engineer / Lead) |
| Audited against | `design\Software\GUI_App\Wireframes\` (drawio sources + `renders\` PNGs) |
| Implementation state | Committed `feature/ai-app-gen` @ `4117d9e` (includes today's `df2b0a4` map, `254ef5b` readability/rail-flyouts, `a6ac6ac` hardware-api). Uncommitted worktree changes are other agents' WIP and are excluded. |
| Date | 2026-12-23 |

Standing owner directive: *"everything matches the wireframes as closely as
possible"* — the 3D model in Live Model is exempt (ported separately; owner
exemption recorded in checkpoint 218).

Method: each wireframe's element inventory was extracted from the drawio XML
(labels + geometry) and compared against the committed XAML/ViewModel of each
slice. Status values: **yes** (faithful), **partial** (present but deviates),
**no** (missing), **n/a** (out of scope).

---

## 0. App Shell & Navigation (wireframes 00-app-shell, 00-app-navigation-flow)

| Wireframe element | Implemented? | Evidence (file @ HEAD) | Gap / suggested fix |
| --- | --- | --- | --- |
| Collapsible nav rail (☰ Collapse), 72px collapsed / 240px expanded | yes | `Shell\MainWindow.axaml` `railToggle` + `ShellViewModel.IsRailExpanded` | — |
| Collapsed-rail hover flyout submenus | yes | `MainWindow.axaml` `HardwareFlyout*` / `EducationalFlyout*` (`254ef5b`) | — |
| Dashboard / Hardware / Educational / Settings rail items, Settings bottom | yes | `MainWindow.axaml` rail buttons | — |
| **History and Live Model grouped under HARDWARE** (wireframe 02 tab row: History \| Configuration \| Live Model; nav-flow: HARDWARE → History, Configuration, Live Model) | no | `MainWindow.axaml`: History and Live Model live under **Educational**; Hardware exposes only Configuration/Custom | Structural nav-grouping deviation. Confirm intent with owner, then either move the two items (rail + `ShellViewModel.SliceId` order) or update the wireframe via a DEC entry. Highest-visibility structural gap. |
| Expanded Hardware rail shows **saved-config list inline** (Custom…, Enigma I, M4, TypeX, SIGABA, scroll) | no | `MainWindow.axaml` expanded sub-nav has only Configuration/Custom buttons | Populate expanded Hardware rail with the saved-configurations list from `ConfigurationsViewModel`/profiles data. |
| Header title + tagline per screen | yes | `HeaderTitle` / `HeaderTagline` bindings | — |
| Status bar: clock \| network \| Active Config \| ready/progress | yes | `MainWindow.axaml` status grid (`StatusClock`, `StatusNetwork`, `ActiveConfiguration`, `ProgrammingLabel`) | Wireframe's right-hand "Ready \| idle" pair is collapsed into `ProgrammingLabel`; acceptable. |
| Logo + version block bottom of rail | partial | `ENIGMATIC` + `VersionText` | Wireframe also shows `git: <hash>`; add commit-hash line (Velopack/source-info). |
| Splash / hardware-detection flow | yes | `MainWindow.axaml` `IsSplashVisible` overlay; `ShellViewModel` no-hardware fallback | — |

## 1. Dashboard (wireframe 01-main-dashboard)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Power Sources: PoE+ / USB-C / Battery cards with live values + status | partial | `Slices\Dashboard\DashboardView.axaml` 3-card `UniformGrid` | Wireframe shows dynamic `48V / 0.8A = 38.4W`-style readouts and ●/○ state dots; app shows static descriptors + state text. Add V/A/W readouts and colored status dots. |
| Live Telemetry: two large readouts (5.98W, 78%) with INA219 @ 0x45 / @ 0x40 labels | yes | `RingGauge` dials + `INA219 @ 0x45` / `@ 0x40` captions | — |
| Signal Encoder panel: "All Systems Nominal" badge, CPLD row, Last encode, KBD→CPLD→30 Rotors→LAMP flow | yes | `DashboardView.axaml` Signal Encoder panel; `EncoderBadge` | — |
| Signal Encoder: **JTAG Devices — 37 connected** row + "JTAG scan: 37 devices ← Link-Beta" line | no | Not in `DashboardView.axaml` (JTAG only appears in badge fallback text and demo feed) | Add a JTAG device-count row bound to hardware status; honest placeholder ("—") in educational mode. |
| Thermal Monitor panel with ⚠ status chip (WARM — Monitor temperatures) | partial | Panel titled **"System Health"**; `ThermalSummary` text at right | Rename/retitle to "Thermal Monitor" (or add wireframe chip styling); CPU+eFuse line graph and legend present via `ThermalGraph`. CPU/RAM ring gauges are extras (fine). |
| Recent Activity: **two-column** timestamped list, warning rows tinted | partial | Single-column `ItemsControl` over `ActivityEntries` | Split into two columns and style warning entries (wireframe shows a ⚠ row). |

## 2. Hardware History (wireframe 02-hardware-history)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Machine dossier left + machine list rail right | yes | `Slices\History\HistoryView.axaml` (`* , 300` grid; rail `7236dfd`) | — |
| Title + subtitle + period photograph with caption/attribution | yes | Dossier header + image border | — |
| DESCRIPTION and REFERENCES & FURTHER READING sections | yes | `Description` / `References` ItemsControls | — |
| ROTOR SPECIFICATIONS table: rotor \| wiring \| turnover \| **NOTES** | partial | `RotorSpecRow` grid has 3 columns (no NOTES) | Add the NOTES column (wireframe rows carry "Standard rotor…", "Introduced 1938…" notes); data exists in `src\Data` docs. |
| **TECHNICAL DIAGRAMS & MATHEMATICAL NOTATION** (permutation chain E(x)=P·R… and key-space calculation) | no | Section absent from `HistoryView.axaml` | Add the two formula blocks (static text per machine family; `EnigmaNG.Models` already computes key space in Hardware Configuration — reuse). |

## 3. Hardware Configuration (wireframe 03-hardware-configuration)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Apply to Machine button (top-right), Historical lock notice, Custom mode + Save | yes | `Slices\Configuration\ConfigurationView.axaml` | — |
| Rotor cards: ring setting, start position, turnover note per slot | yes | BLATT I/II/III cards with Ring Setting / Start Pos. | — |
| **Card order + SLOW/FAST labelling**: wireframe is REFLECTOR → SLOT 3 SLOW (Rotor III) → SLOT 2 MIDDLE (II) → SLOT 1 FAST (I) | partial | `ConfigurationView.axaml` renders **BLATT I — SLOW, BLATT II — MIDDLE, BLATT III — FAST**, then UKW | **Corrected 2026-12-23 — see the Correction section below**: not a historical bug. The app uses the III-fast convention consistently (matching the oracle-verified golden vector); the wireframe uses the opposite, equally arbitrary convention. Remaining true delta: reflector card position (trailing vs leading) only. |
| Plugboard Steckerbrett visual (pair letters, cable view) | yes | `PLUGBOARD CONFIGURATION — STECKERBRETT` panel, socket palette | — |
| Saved Components drawer | yes | Right-rail 280px `SAVED COMPONENTS` panel | — |
| Key-space calculation | yes (extra) | `KEY SPACE CALCULATION` panel | Wireframe places this in History's technical section; both placements acceptable. |

## 4. Live Model (wireframe 04-hardware-live-model) — 3D exempt

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Toolbar: EXPLODED VIEW + SIGNAL TRACE toggles, key-press hint | yes | `Slices\LiveModel\LiveModelView.axaml` toolbar | — |
| Toolbar: ● LIVE badge, SCHEMATIC/3D MODEL switch, ZOOM − / 100% / +, Reset View | partial | Not present (3D camera controls are drag/scroll inside the viewport) | Low priority given the 3D exemption; if the ported 3D component exposes zoom, surface wireframe-style controls. |
| Signal path panel (LAMP LIT, ROTOR POSITIONS, CONFIGURATION) | yes | Right panel `SignalPathVisual` + readouts | — |
| Keyboard row, plaintext/ciphertext log, CLEAR | yes | Keyboard `ItemsControl`, PLAINTEXT/CIPHERTEXT panels | — |
| Plugboard/rotor/wiring-contact labels | n/a | Inside the 3D viewport (exempt; exploded view shipped `e6d44a1`) | — |

## 5. Educational Timeline (wireframe 05-educational-timeline)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| **Three horizontal rulers: top GERMAN, middle ASIAN/PACIFIC, bottom ALLIED** (owner's explicit requirement) | yes | `Slices\Timeline\TimelineView.axaml` rows 1–3 with `GERMAN` / `ASIAN / PACIFIC` / `ALLIED` track labels | Owner complaint resolved — verify visually and close. |
| Year ruler with tick years | yes | `RulerCanvas`, `RulerTick` | — |
| Filter checkboxes: **All**, German, Asian/Pacific, Allied, **Other** | partial | `ShowGerman`/`ShowAsiaPacific`/`ShowAllied` checkboxes only | Add an "All" toggle and decide the "Other" theatre (or amend the wireframe). Chip styling (✓ chips) instead of plain CheckBoxes would raise fidelity further. |
| Zoom − / level dots ●●●●○○○ / + | partial | `−` / `+` / `Full range` buttons, wheel zoom | Add the 7-dot level indicator; wireframe range is 1918–1952 while app extends to post-war legacy events (intentional per checkpoint 218 — confirm). |
| ◀ ▶ track scroll arrows | no | Scrollbars only | Optional: add arrow buttons mirroring wireframe. |
| Event markers become cards with year/title/description (+ inline image) as zoom increases | partial | Marker titles appear ≥60 px/yr (`ffd7260`); full card lives in the **bottom** detail pane | Wireframe shows cards *on* the rulers and a **right-side resizable detail pane** (nav-flow concurs). Moving the detail pane right would close the largest remaining Timeline gap. |

## 6. Educational Map (wireframe 06-educational-map)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Map surface with real geography; pins on real coordinates | yes | `df2b0a4`: Natural Earth 110m vector layer (`Controls\WorldMapData.cs`, `WorldMapLayer.cs`) + shared projection | Owner complaint resolved. |
| Wheel zoom-to-cursor + drag pan | yes | `Slices\Map\MapView.axaml.cs` camera | — |
| Pin labels (city, N events) + selection glow + recentring | yes | `BuildPins` / `CentreOnSelected` | — |
| Filter chips **All / German / Asian-Pacific / Allied / Other** | partial | `AllianceFilter` = All / Allied / **Axis** (2-alliance data model, deliberate per checkpoint 217) | Data-model deviation: wireframe's five categories need a `Category` field on `MachineLocation` + Asia/Other locations (e.g. Tokyo, Midway, Bletchley-analogues) before chips can match. Dispatch as a content+model round. |
| ZOOM − / dots / + control | no | Wheel-only zoom | Add the wireframe zoom cluster bound to the existing camera. |
| Legend with 5 entries (German Occupation, Allied Operations, Asia/Pacific, Other/Neutral, Selected) | partial | 2-entry legend (Allied / Axis) | Follows the alliance data model; updates with the category work above. |
| "Showing: European Theater \| 28°N–67°N…" + location count | yes | Footer text + VM constants | Wireframe also shows "N locations" count; app shows attribution instead — add count. |
| Right rail: location detail (title, alliance • years, EVENTS AT THIS LOCATION) | yes | Detail pane with `Selected.Events` cross-refs | — |
| North arrow + scale bar | no | Absent | Optional decoration; low priority. |

## 7. Educational Profiles (wireframe 07-educational-profiles)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Detail left + alphabetical list rail right | yes | `Slices\Profiles\ProfilesView.axaml` (`* , 340`, `e8849d8`) | — |
| Rail header "PROFILES — N people" | no | No count header (search box added instead) | Add a count header row; search box is a fine extra. |
| Rail rows: "Surname, Firstname" | partial | `Name` + role subtitle, portrait thumb | Wireframe uses `Surname, Firstname` ordering; cosmetic — restyle or amend wireframe. |
| Detail: portrait, name, role subtitle | yes | Panel with image + `Name`/`Role` | — |
| Detail: **Born/Died line** and **alliance chip (ALLIED)** | no | `profiles.json` carries `when`/`where` but `CipherProfile`/view don't surface them; no alliance chip | Surface `when`/`where` under the role and add a category chip once a categories field exists (pairs with Map's category work). |
| BIOGRAPHY / KEY EVENTS / LATER LIFE & LEGACY sections | yes | Heading-driven `Bio` items from `profiles.json` | — |

## 8. Educational Configurations (wireframe 08-educational-configurations)

| Wireframe element | Implemented? | Evidence | Gap / suggested fix |
| --- | --- | --- | --- |
| Detail left + variant list rail right | yes | `Slices\Configurations\ConfigurationsView.axaml` (`573207c`) | — |
| Rail header "CONFIGURATIONS — N variants" | no | No count header | Add count header row. |
| Rail rows: year + name (e.g. "1923 Enigma A") | partial | Name + era + rotor-count chip | Wireframe leads with the year; reorder columns or accept the chip variant. |
| Filter bar (README: status chips + filter bar) | no | Absent | Add era/family filter chips (Enigma / Allied / Custom). |
| Detail: photo, description, rotor specs **with NOTES** | yes | Photo border + `RotorSpecRow` 4-column grid incl. Notes | — |
| Detail: SETUP pipeline + COMPONENT PIPELINE | yes (extra) | `StageChain` + stage list | Enrichment beyond wireframe; keep. |

## 9. Settings

No dedicated wireframe exists (the nav-flow shows Settings as a leaf screen
only). Committed `SettingsView.axaml` provides Hardware Connection / Display /
About panels with honest static Theme display (checkpoint 218). **n/a — no
fidelity baseline**; optionally commission a wireframe 09 for the record.

---

## Ranked backlog of remaining fidelity gaps

Highest owner-visibility first. (Resolved-today items — timeline 3-ruler
structure, map geography alignment, dark-theme readability, collapsed-rail
flyouts — are excluded; they shipped in `ffd7260`/`df2b0a4`/`254ef5b`.)

1. ~~**Hardware Configuration rotor card order + SLOW/FAST labels inverted**~~
   **WITHDRAWN 2026-12-23 after verification — see the Correction section
   below.** No code change. Residual cosmetic delta (reflector card trailing
   vs leading) may be reordered in a later round if the owner wants strict
   visual parity with wireframe 03; a DEC entry should record the app's
   III-fast convention before any wireframe amendment.
2. **Timeline detail pane to the right + chip filters (All/Other) + zoom-level
   dots** — the owner's timeline complaint is structurally resolved, but the
   wireframe's right-side pane and chip row are the next-most-visible deltas.
3. **Map category model (German / Asian-Pacific / Allied / Other)** — needs a
   `MachineLocation` category field + new Asia-Pacific/neutral locations, then
   5-category chips + legend; unblocks wireframe-faithful filters on both Map
   and (via shared data) Timeline "Other".
4. **Shell nav grouping: History & Live Model under Hardware** + saved-config
   list in the expanded Hardware rail — confirm intent with owner (may warrant
   a DEC entry if the current grouping is preferred), then one rail refactor.
5. **Dashboard**: JTAG device-count + scan rows, two-column Recent Activity,
   Thermal Monitor title/chip, dynamic PoE+ V/A/W readouts.
6. **Profiles**: Born/Died + alliance/category chip in detail; "N people" rail
   header; surname-first rail ordering.
7. **History**: TECHNICAL DIAGRAMS & MATHEMATICAL NOTATION section + NOTES
   column in rotor specs.
8. **Configurations**: "N variants" header, year-led rail rows, filter chips.
9. Minor/decoration: rail git-hash line, map zoom cluster + north arrow/scale,
   timeline ◀▶ arrows, Live Model toolbar zoom cluster (post-3D-port).

## Cross-cutting notes

- Several "partial" rows are deliberate enrichments (search box, key-space
  panel, rotor-count chips). Where the app is *better* than the wireframe, the
  recommendation is to amend the wireframe via a DEC entry rather than regress
  the UI — but the owner's directive defaults to wireframe-first.
- The wireframe README describes History as "session history list, encryption
  log table, export controls", while the drawio itself renders the machine
  dossier; this audit treats the **drawio renders** as authoritative (they
  match the implemented dossier pattern). The README table should be corrected
  in a docs round.
- Uncommitted worktree state at audit time included other agents' WIP
  (rail-flyout follow-ups, dashboard/hardware-api edits); none of it is
  reflected here.

---

## Correction — backlog gap #1 (rotor card SLOW/FAST), verified 2026-12-23

The original audit ranked "Hardware Configuration rotor cards inverted
(BLATT I labelled SLOW)" as the top fidelity gap, asserting *"Rotor I is
historically the FAST rotor; wireframe agrees."* That historical claim was
**wrong**, and no UI change was made. Verification trail:

1. **Engine physics is correct.** German Wikipedia (*Enigma
   Maschine* → Funktion): the current enters the **right-hand** rotor first,
   traverses right→middle→left, reflects, and returns — matching
   `MachinePipeline`'s documented contract ("slot 0 = fastest, first rotor
   the signal meets").
2. **There is no historically fixed rotor arrangement.** The daily key sheet's
   *Walzenlage* chose the rotor order each day; "I = fast" vs "III = fast" is
   a teaching convention, not a fact. The wireframe's "SLOT 1 — FAST = ROTOR I"
   and the app's "BLATT III — FAST" are opposite conventions of equal
   historical standing.
3. **The app's convention is the internally consistent, oracle-verified one.**
   `ConfigurationCatalog`'s Enigma I definition (signal order III→II→I, i.e.
   III fast), the `ConfigurationViewModel` defaults (`FastRotor = "III"`),
   `SteppingEngineTests.Middle_Rotor_Anomaly_Matches_Oracle_Trace`
   (CodeBreakers `CreateModelI("I II III","ADU",…)` ⇒ III rightmost/fast), and
   `VariantCatalogTests.EnigmaI_Definition_Loads_To_The_Golden_Vector`
   (`AAAAA → BDZGO`) all encode III-fast consistently.
4. **Independent cross-check.** The PyEnigma reference library and a throwaway
   probe against `EnigmaNG.Models` agree exactly on both arrangements:
   fast rotor = I → `FTZMG`; fast rotor = III → `BDZGO`. The canonical
   `BDZGO` test vector therefore corresponds to **III in the fast (right)
   slot**, confirming the app's convention reproduces the oracle-verified
   output — flipping the UI to the wireframe's convention would break the
   golden-vector alignment and desynchronise the editor defaults from the
   catalog definition.

**Disposition:** gap withdrawn. Recommended follow-ups (separate rounds,
owner-gated): (a) record the III-fast convention in a `DEC-NNN` entry —
**done 2026-12-23**: proposal in `.squad\decisions\inbox\
alex-rotor-speed-convention.md` for the Scribe to merge; (b) optionally amend
wireframe 03's SLOT labels to match — **folded back below** (Amendments
table, row 9); (c) if strict visual parity is wanted, move the UKW reflector
card to the leading position in `ConfigurationView.axaml` — cosmetic only, no
semantics change, still optional.

---

## Wireframe Amendments (app enrichments folded back, 2026-12-24)

The wireframe renders predate several deliberate app enrichments. Editing the
drawio XML without re-rendering the PNGs (no draw.io CLI in this environment)
would desynchronise source from renders, so these amendments are recorded
here instead — **this section is authoritative for the listed elements, and
the wireframe renders are SUPERSEDED for them** in future fidelity rounds.
The wireframe README carries a pointer to this section.

| # | Element (folded back into the target) | Wireframe file | Implemented in | Notes |
| - | ------------------------------------- | -------------- | -------------- | ----- |
| 1 | Profiles search filter (name/role) above the list rail | `07-educational-profiles` | `4c0a15e` | Render shows a bare list; app adds a search box — keep. |
| 2 | Key-space calculation panel (Hardware Configuration) | `03-hardware-configuration` | `79df928` | Render places key space only in wireframe 02's technical section; the app's dedicated panel stays. |
| 3 | Interactive Steckerbrett socket grid (click-to-cable plugboard editing) | `03-hardware-configuration` | `34cd73f`, `79df928` | Render's plugboard is a static pair table; app's grid is interactive. |
| 4 | Dashboard Active-Configuration strip | `01-main-dashboard` | `0b34f73` | Adds the wireframe-shell status concept into the dashboard panel row. |
| 5 | Dashboard CPU/RAM ring gauges under the thermal graph | `01-main-dashboard` | `95237ce` (gauge system: `a920c97`) | Enrichment beyond the render's thermal chart. |
| 6 | Timeline right-side detail pane, chip filters (All + theatres), zoom-level dots | `05-educational-timeline` | `45892bb` | Brings the app in line with the nav-flow's "resizable right pane"; renders keep the bottom-pane layout. |
| 7 | Map theatre-category chips (All / German / Asian-Pacific / Allied / Other) + 5-entry legend + "N locations shown" footer count | `06-educational-map` | `bda5736` (basemap: `df2b0a4`) | Also supersedes the render's map-tile placeholder: the app draws the embedded Natural Earth vector coastline layer. |
| 8 | Collapsed-rail submenu flyouts + dark-theme readability pass | `00-app-shell` | `254ef5b` | Render shows the expanded-rail inline list only; collapsed hover flyouts are now the target. |
| 9 | **Rotor fast/slow labelling is convention-dependent** — wireframe 03's "SLOT 1 — FAST = ROTOR I" vs the app's "BLATT III — FAST" | `03-hardware-configuration` | n/a (convention decision, see Correction section above + `.squad\decisions\inbox\alex-rotor-speed-convention.md`) | Neither labelling is "historically correct" (the daily *Walzenlage* decided); the app standardises III-fast to keep the oracle-verified golden vector `BDZGO`. Future audits must treat the render's SLOT labels as convention text, not as a fidelity requirement. |
| 10 | Hardware fault/health surfaces (config-apply endpoint, component identification, simulated failure profiles) — API-side, feeding future shell/dashboard fault UI | n/a (no wireframe; API contract) | `a6ac6ac` (event feed: `17a2aee`) | When a fault UI lands, wireframe 01/00 should be extended rather than the app conforming to the renders. |

Also noted for the record: the **History dossier pattern** (`7236dfd`) and the
**Configurations set-as-current handoff + stage pipeline** (`2979fbd`,
`573207c`) already matched or enriched their wireframes; the wireframe README's
History description was corrected on 2026-12-24 to describe the dossier (the
drawio renders were always authoritative).
