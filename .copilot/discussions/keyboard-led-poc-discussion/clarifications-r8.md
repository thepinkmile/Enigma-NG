# Keyboard and LED PoC - Clarifications R8

**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-02
**Status:** Coordinator consistency checks complete; ready for owner review. Hardware qualification remains open.

Read [the current R8 proposal](poc-capture-readiness-r8.md) and
[module R5](../max10-encoder-module-discussion/module-pinout-proposal-r5.md).
This separates closed facts from genuinely unavailable inputs; no new design round or capture approval is implied.

## 1. Closed Facts (Not Questions)

- OA-1 is complete, Entry 25: opening about 2.4 x 2.0 mm, centre about 4.925/4.95 mm south,
  post diameter 3.85 mm, recess 4.2 mm through travel, projection/contact 3.2/3.4 mm.
  These are approximate measurements, not guaranteed clearance limits.
- No separate LED lead holes; column 3 now uses the reverse-mount fallback.
- Samples are no-peg; the owner deliberately retains optional peg holes for 3/5-pin compatibility.
- All five star capacitors nominal 10 uF; centre only KO-CAP; no extra damping leg/hot-plug campaign.
- 22 ohm, 68 ohm and Micro-B supplier codes are confirmed, not outstanding sourcing.
- All connector halves retain -A; all module sockets retain exact `QSS-025-01-L-D-A-GP-K`.
  Proposed carrier J1 only guided; J2/J3/J4 `QTS-025-01-L-D-A-K-TR`.
- Physical contacts under each key are parallel into one input; R-B raw OR conditioned uses that same input.
  Space/Enter remain R-A only. No extra contact/observation GPIO.
- Owner authors firmware; TEMPEST remains deferred.

## 2. Deferred Owner Physical Inputs

| ID | Still unavailable | Why needed / when |
| :--- | :--- | :--- |
| PH-1 | Selected Space/Enter/Shift variants and actual underside socket X/Y offsets | Place additional active switches or stabilizers only from real cap geometry; after the meeting |
| PH-2 | Cap outline/orientation and underside/housing/travel/LED clearances | Confirm multi-switch fit, return force and region envelope; preserve centre sites meanwhile |

XVX Seaweed 136-key OEM PBT and nominal Shift U sizes do not establish mounting coordinates.
No further individual-switch caliper data is requested. The future keyboard-tool file is a later
production input, not PH-1/PH-2 closure and not required to review R8.

## 3. Sourcing, Without Reopening Confirmations

The complete cross-package [README sourcing register](README.md#sourcing-requirements-not-a-bom)
distinguishes required selections from conditional/after-test alternatives and engineering work.
Primary outstanding items include the 10 uF centre KO-CAP and non-GP carrier QTS supplier codes.
Generic LEDs, displays, headers, mechanics and tuning parts need actual source/fit data before capture.
There is no old 330 uF/series-resistor sourcing request or automatically approved substitute.

## 4. Engineering and Vendor Work (Not Owner Questions)

- Samtec: exact mixed GP/non-GP pair and four-connector tolerance/application confirmation.
- Module: local MAX10 evidence gaps in module `open-questions-r5.md`; pin maps preserved.
- Power: complete TPS757 output-C/ESR stability and input-protection path, separately from the input star.
  Recommended VIN max 5.5 V is the operating limit, not the 6 V absolute maximum.
- Mechanics/LEDs: actual package footprints/apertures and clearance margins; the measured opening
  is not a maximum package envelope. Distinguish active switch sockets from stabilizer sockets.
- Debounce: R8 Section 5.12's coherent two-Schmitt RC/three-selector proposal, timing tolerances,
  bias/current/power-on qualification. One set of 12 keys; no additional inputs.
- Manual comparison: Casey's full plan is integrated in R8 Section 5.13; no tests executed.
  Accepted-event observation depends on owner-provided firmware/debug visibility, not an extra pin.

## 5. Open-Only Owner Answer Sheet

| Item | Response when available |
| :--- | :--- |
| PH-1/PH-2 keycap measurements and chosen variants | |
| SRC-01 centre 10 uF KO-CAP candidate/local datasheet and source codes against the stated target | |
| SRC-05 non-GP QTS source codes (also module O5-1) | |
| Other currently needed/selected items in the README sourcing register | |

## 6. Later Production Fold-In

Keyboard-tool file (unknown format), tested design choices, production R50, ERJ thick-film label,
Power_Module C23 role conflict and RFC 4648 +/ correction remain deferred. No sealed DEC is edited.
Missing physical/source data does not block this discussion revision and does not masquerade as
completed capture/manufacturing readiness.
