# Keyboard and LED PoC - Clarifications R9

**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-02
**Status:** Focused R9 discussion proposal ready for owner review; engineering and hardware qualification remain open.

Read [the current R9 proposal](poc-capture-readiness-r9.md) and unchanged
[module R5](../max10-encoder-module-discussion/module-pinout-proposal-r5.md).
The owner's instruction to apply the accumulated discussion feedback authorizes this R9 update,
not capture/layout/manufacture. R8 remains historical; no production files or KLE sources change.

## 1. Closed Facts (Not Questions)

- OA-1 is complete, Entry 25: opening about 2.4 x 2.0 mm, centre about 4.925/4.95 mm south,
  post diameter 3.85 mm, recess 4.2 mm through travel, projection/contact 3.2/3.4 mm.
  These are approximate measurements, not guaranteed clearance limits.
- No separate LED lead holes; column 3 uses the reverse-mount fallback.
- Samples are no-peg; optional peg holes remain for 3/5-pin compatibility.
- All five star capacitors nominal 10 uF; centre only KO-CAP; no extra damping leg/hot-plug campaign.
- 22 ohm, 68 ohm and Micro-B supplier codes are confirmed, not outstanding sourcing.
- All connector halves retain -A; all module sockets retain exact `QSS-025-01-L-D-A-GP-K`.
  Proposed carrier J1 only guided; J2/J3/J4 `QTS-025-01-L-D-A-K-TR`.
- Physical contacts under each key are parallel into one input; R-B raw OR conditioned uses that
  same input. Space/Enter remain R-A only. No extra contact/observation GPIO.
- PH-1 is answered by Entry 36: left Shift 23.0 mm wide, right Shift 32.5 mm wide, ONE centred
  socket each; one switch and existing single logical input per Shift. Depth remains nominal 18.25 mm.
- Owner authors firmware; TEMPEST remains informational/deferred, with no added requirements.

## 2. Entries 30-36 Applied: Keycaps and Layout Basis

| Entry | Applied fact | Qualification boundary |
| :--- | :--- | :--- |
| 30 | Space width 117.9-118.0 mm, depth 18.32 mm; middle stem centred; outer stems about 100 mm apart, about 50 mm either side | Approximate sample geometry, not manufacturing tolerances or a mandatory three-switch population |
| 30 | Current available caps only for PoC and initial Enigma-NG; stabilizer-based variants future expansion | No stabilizer hardware/footprint/sourcing added now |
| 31/33 | Selected wide rectangular Enter 42.0 x 18.2 mm; sockets on depth centreline at -11.9, 0, +11.9 mm; TWO active outer switches, centre unused | Choice is closed; actual assembly/travel/return fit remains untested |
| 31 | Common cap height 10.65 mm is reference only | Irrelevant to 2-D spacing; no repeated per-key height requests |
| 31/32 | KLE JSON/PNG received; normal letter key = 1 x 1; rough left Shift 1.25U/right Shift 2U | Preserve source files; units/presets are not measured socket geometry or approved hardware |
| 34/35 | Nominal 1U = 18.25 x 18.25 mm, centred socket; 0.05 mm raw discrepancy attributed to tapered-side measurement inaccuracy | Keep raw measurements in owner log and measured Space/Enter values in R9; do not silently replace wide-cap widths |
| 35 | Dimensions and initial coordinates use 18.25 mm per unit; common 18.25 mm nominal depth for 1U-deep keys | Keep explicit multi-unit sizes, including 2U-tall + at 36.5 mm nominal depth |
| 32/35 | >=1 mm physical edge-to-edge between neighbouring caps, separately applied | Adjacent normal caps need >=19.25 mm nominal centres both ways before tolerance allowance; not final pitch |
| 36 | Left Shift measured 23.0 mm, right Shift measured 32.5 mm; ONE centred switch socket each; PH-1 answered | Nominal 18.25 mm depth retained; original KLE 1.25U/2U unchanged, separate preview uses measured widths; physical fit not qualified |

R9 Section 8.2.2 gives the source-unit and millimetre table: nominal Space width 114.0625 mm
and Enter width 45.625 mm remain rough estimates, distinct from measured 117.9-118.0/42.0 mm.
Original-source left/right Shift estimates are 22.8125/36.5 mm, distinct from Entry 36's
measured 23.0/32.5 mm. The separate KLE preview now uses those measured widths at unchanged
top-left positions; each Shift socket is centred, not inferred from the old source-cell size.
Pure KLE scaling provides no inter-key gap. Engineering adjusts derived positions and verifies
actual envelopes plus tolerances using R9 Section 5.5.3; the original JSON/PNG remain unchanged.

The Entry 31 bounded housing check excludes three full-size switches at 11.9 mm adjacent centres.
Entry 33 closes Enter to two outer active switches at 23.8 mm centres. Both normally-open
contacts are parallel to existing `ENTER_N`; either closure asserts it, both must open to release.
No centre switch, stabilizers, new GPIO or new firmware interface. Selected does not mean tested.

## 3. Remaining Owner Questions

Only the current capacitor-selection confirmation remains owner-held, not engineering calculations
or routine tests. It is not a prerequisite to discussing TEMPEST.
PH-1 is answered; no further Shift geometry, Space/Enter dimensions, depth/height measurements
or Enter switch-count decision are needed.

| ID | Exact owner question | Response |
| :--- | :--- | :--- |
| SRC-01 selection | Confirm the recommended `T521B106M016ATE100` replacement for the Entry 39 T520 candidate? Recommendation pending owner confirmation, not an already-approved substitution. | **CLOSED 2026-12-20.** Owner confirmed `T521B106M016ATE100` as the SRC-01 selection. Morgan's datasheet pre-verification (KEMET T2076_T52X-530, 11 requirement rows: value/tolerance, 16 V with category-5 derating at 34.375% utilization, ESR context, ripple, DCL, temperature, B-case footprint/height, MSL, non-NRND row, termination) returned PASS with no FAILs. Eight non-datasheet items (startup/settling, ripple spectrum, thermal, effective capacitance under bias, layout clearance, order-time stock, CAD-asset inspection, lifetime interpretation) are deferred to the bulk-caps PoC board per owner direction. Decision recorded in `.squad/decisions.md`. |

**Source data answered:** Entry 39 supplied initial SRC-01 `T520B106M016ATE100` and SRC-09
`FCR7350B` / `FCR7350R`, with local PDFs, gap-filled Markdown and owner-confirmed codes.
Entry 40 supplies proposed `T521B106M016ATE100` codes and closes SRC-05
`QTS-025-01-L-D-A-K-TR` source codes. All are preserved in README; the NRND T520 is retained as
superseded-by-recommendation history, not silently deleted. Both jacks will be hand-fitted
after delivery, excluded from fabricator assembly; Mouser Not Available and both JLCPCB codes pre-order.
No current owner-held sourcing-code/data question remains.

**Recommend T521; qualification is separate from source closure.** Technology/value/voltage and
nominal B-case footprint compatibility pass. Its black PDF row is not marked NRND; ESR and DCL
remain 100 milliohm / 16 uA at the specified reference conditions, while ripple rises to 1.410 A RMS
at 45 deg C/100 kHz and maximum temperature to 125 deg C. Category 5 recommends 14.4 V through
105 deg C, declining to 9.6 V at 125 deg C; 5.5/16 = 34.375%, safely below both endpoints.
Owner selection confirmation plus ripple/startup/thermal and assembly checks remain open.
See [R9 Section 5.6.1](poc-capture-readiness-r9.md#561-current-circuit) and
[T521 comparison](KEM_T2076_T52X-530_Datasheet.md#entry-40-t521-qualification-and-comparison),
PDF pp. 25/33.

Owner reports symbol/footprint/3D downloads for both T521 and QTS, location unstated and **not
searched for or inspected**. Future authorized import needs datasheet/geometry review and NONARY
library-sync checks. SRC-05 source closure does not close mixed QTS/QSS mating or four-connector
tolerances; no connector allocation or module R5 change.

The CLIFF sockets pass voltage/interface screening (4 mm shrouded PCB THT, 24 A / 1 kV CAT III).
R9 has no numerical chosen bench-current/protection limit, so current-budget and actual fit/support
checks remain engineering work; contact resistance, maximum board/panel thickness and torque are
not specified. See [R9 Section 5.6.4](poc-capture-readiness-r9.md#564-entry-39-banana-socket-qualification-and-hand-fit-population)
and [CLIFF gap fill](S16NPC-datasheet_FCR7350.md#gap-filled-from-pdf), PDF p. 1.
Both are **conditional candidates**, not claims of tested hardware or complete manufacturing readiness.

The existing [sourcing register](README.md#sourcing-requirements-not-a-bom) remains authoritative
for pending test-part/source work. Rows requiring engineering targets first are not additional
open-ended owner questions. Exact part approvals will be requested against qualified proposals;
conditional alternatives and final post-test winners are not decisions required before TEMPEST.

## 4. Engineering and Verification Gates (Not Owner Questions)

- **Key mechanics:** dry-fit actual Enter on its two supported, level outer switches at 23.8 mm
  centres. Confirm seating without force/spreading, then centre/end/corner travel and reliable
  release; check combined spring force, rocking, unused centre socket, ribs/underside and LED
  clearance. Check actual Space support/travel at its measured offsets and each measured Shift
  on its single centred switch, including rocking, travel/return and LED clearance. No physical
  qualification is claimed.
- **Derived layout:** retain explicit KLE sizes/offsets and measured wide-cap envelopes; adjust
  derived positions to keep >=1 mm worst-case physical edge gaps after measurement, part,
  placement and motion allowances. No final pitch or tolerance budget is qualified yet.
- **Sourcing/interfaces:** engineering completes outstanding targets and actual test-device
  selection/qualification before capture. Check package/pad maps, LED aperture/full-travel fit,
  pixel logic levels/off-state powering, current/thermal sizing and mechanical support.
  Existing supplier confirmations are not reopened; final optical/lighting winners follow tests.
- **Samtec/module:** exact mixed GP/non-GP mating and four-connector tolerance/application
  confirmation; local MAX10 evidence gaps in module `open-questions-r5.md`. Module R5 is unchanged.
- **Power:** complete TPS757 output-C/ESR stability and input-protection path separately from
  the input star. Recommended VIN max 5.5 V is the operating limit, not the 6 V absolute maximum.
  Normal connected-first startup/ripple/load-step checks only; no dedicated hot-plug campaign.
- **Debounce/manual tests:** R9 Sections 5.12-5.13 retain the same 12-key R-B selector proposal,
  timing/bias/power-on qualification and Casey's manual comparison plan. No tests executed;
  accepted-event observation uses available owner firmware/debug visibility, not another input.
- **Authorization:** schematic capture, PCB layout and production changes require a separate
  explicit instruction. Completing this discussion revision grants none of those.

## 5. Later Production Fold-In

Use the already received KLE JSON/PNG, actual cap geometry and qualified derived positions,
not a missing/unknown-format keyboard-tool file. Tested design choices, production R50,
ERJ thick-film label, Power_Module C23 role conflict and RFC 4648 +/ correction remain deferred.
No sealed DEC is edited. Missing source/qualification data do not block discussion of TEMPEST
or masquerade as completed capture/manufacturing readiness.
