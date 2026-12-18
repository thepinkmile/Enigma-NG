# MAX10 Encoder_Module Discussion

**Status:** Module Round 5 discussion proposal **ready for owner review**; coordinator consistency checks complete.
Coordinated with PoC Round 8. No capture, layout or manufacture approved.
**Last Updated:** 2026-12-16

**Tracking todo:** none assigned yet. Related pending todos: `cpld-production-replacement` and
`encoder-module-pin-agnostic-redesign-review` (linking them is a coordinator decision).

**Started:** 2026-11-30

This discussion tracks the reusable MAX10 Encoder_Module: a role-agnostic "Programmable Logic IC" module carrying one
`10M04SCE144I7G` (MAX 10, E144) FPGA plus passives only, on Samtec QTS/QSS connectors. The owner asked for it to be
tracked separately from the keyboard LED PoC, which builds two identical modules (USM stand-in and shared HID). If the PoC
modules work, this becomes the design going forward (owner-input-log Entry 17 items 7, 25 and 29).

## Files

| File | Content |
| :--- | :--- |
| `README.md` | Status, scope, links and decision log (this file) |
| [module-pinout-proposal-r5.md](module-pinout-proposal-r5.md) | **Current:** Entries 23-29 applied; unchanged 200-contact/144-pin maps, one guided carrier J1, confirmed JTAG parts, mutually exclusive VCCA bypass |
| [open-questions-r5.md](open-questions-r5.md) | **Current:** O5-1 answered (Entry 40 codes); O5-2 **CONFIRMED by owner** (SIT1602AI-22-33E-10.000000D — PASS against requirements); O5-3 closed (LED removed, replaced with test point pads — not components, just KiCad footprints). No undefined parts remain. Engineering work and deferred production work; closed resistor sourcing not reopened |
| [part-requirements-r5.md](part-requirements-r5.md) | **Current:** sourcing requirements (not a BOM) for the 10 MHz oscillator only (the single remaining component to source); status test point pads are KiCad footprints with no MPN; I/O bank current closed |
| [module-pinout-r5.drawio](module-pinout-r5.drawio) | Current four-page source; approved R4 module geometry preserved |
| [module-pinout-r5-p1.png](module-pinout-r5-p1.png) | Page 1 module overview, FPGA-up / pin-1 dot top-left |
| [module-pinout-r5-p2.png](module-pinout-r5-p2.png) | Page 2 J1/J2 contact maps |
| [module-pinout-r5-p3.png](module-pinout-r5-p3.png) | Page 3 J3/J4 contact maps |
| [module-pinout-r5-p4.png](module-pinout-r5-p4.png) | Page 4 left matches page 1; right rotated 90 degrees clockwise, dot top-right |
| `module-pinout-proposal-r4.md` | **Historical; superseded by R5.** Round 4 proposal (Morgan): Entry 22 applied. Guide posts verified (Section 17: J1/J4 GP, J2/J3 non-GP candidate `QTS-025-01-L-D-A-K-TR`; ranked tolerance mitigations); TDO 22 ohm `ERJ-2RKF22R0X` (candidate) fitted within 2 mm of the FPGA pin as source termination (Section 13.1); TCK 68 ohm `ERJ-2RKF68R0X` (candidate) + 100 pF fitted (Section 13.2); config pull-ups stay 10 kohm; VCCA ferrite fitted with a parallel 0402 0 ohm bypass and rework spacing (Section 10.2); BOM:178 answer (Section 24.1); still 17 resistor footprints (13 fitted, 4 not fitted) |
| `open-questions-r4.md` | **Historical; superseded by R5.** Two owner items O4-1 (supplier PNs for the three candidate MPNs) and O4-2 (BOM:178 correction at the next lock-in) with defaults, open vendor facts (no owner action) and the decisions applied without a question |
| `module-pinout-r4.drawio` | Source drawing of Round 4, 4 pages (same layout as Round 3) |
| `module-pinout-r4-p1.png` | Page 1: module overview in the L1 (FPGA-side) view, pin 1 top-left at the J1/J2 corner |
| `module-pinout-r4-p2.png` | Page 2: J1 TOP and J2 SIDE-A contact maps |
| `module-pinout-r4-p3.png` | Page 3: J3 SIDE-B and J4 BOTTOM contact maps |
| `module-pinout-r4-p4.png` | Page 4: panel A = page 1 (pin 1 top-left); panel B = the same view turned 90 deg clockwise as fitted to the PoC shared HID (pin 1 top-right; J1 right, J2 up, J3 down, J4 left) |
| `module-pinout-proposal-r3.md` | Superseded by Round 4. Round 3 proposal (Entry 20 applied) |
| `open-questions-r3.md` | Superseded by `open-questions-r4.md` (M3-1 to M3-4 answered by Entry 22) |
| `module-pinout-r3.drawio`, `module-pinout-r3-p1.png` to `-p4.png` | Superseded by Round 4 drawing |
| `module-pinout-proposal-r2.md` | Superseded by Round 3. Round 2 proposal, updated in place for Entry 21 (FPGA-up mounting, PoC HID fit) |
| `open-questions-r2.md` | Superseded by `open-questions-r3.md` (M2-1 carried as M3-1) |
| `module-pinout-r2.drawio`, `module-pinout-r2-p1.png` to `-p4.png` | Superseded by Round 3 drawing |
| `module-pinout-proposal-r1.md` | Superseded by Round 2. Round 1 proposal (Morgan, 2026-11-30) |
| `open-questions-r1.md` | Answered by Entry 19. Round 1 elaborations (R3-16 to R3-31) and module questions M-1 to M-17 |
| `module-pinout-r1.drawio`, `module-pinout-r1-p1.png` to `-p4.png` | Superseded by Round 2 drawing |
| `tempest-readiness-r1.md` | Quinn's TEMPEST-readiness briefing (informational, Entry 18): tiered provisions and Decisions T-1 to T-9, plus Quinn's first-pass reply (Appendix A) and coordinator notes |

## Scope

- In scope: the module connector pinout, the disposition of every FPGA pin, module passives (bypass, VCCA filter, JTAG and
  configuration bias), module outline, mounting and keying, and the rules every carrier must follow.
- Out of scope here: the LED PoC carrier design (see the LED PoC discussion), KiCad capture and layout, DEC entries, BOM
  rows and any production document. The production `design/Electronics/Encoder_Module/` documents (MAX II, Hirose) are
  ignored for this work (Entry 17 item 7) and are not edited.
- No schematic capture or PCB layout until the owner approves the proposal.

## Reference Material

| Link | Use |
| :--- | :--- |
| [Keyboard LED PoC discussion](../keyboard-led-poc-discussion/README.md) | The PoC that uses two of these modules |
| [owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) | Entries 15-29 contain the controlling module/carrier input; Entry 18 is informational TEMPEST input |
| [clarifications-r3.md](../keyboard-led-poc-discussion/clarifications-r3.md) | Items 15-33: the module questions those entries answer |
| [10M04SCE144I7G-datasheet.md](../max-10-fpga-details/10M04SCE144I7G-datasheet.md) | Hand-written local datasheet: the pin source for this proposal (144-row E144 pin table) and the electrical values. Gap-filled for M-17 (Entry 20, Sam, 2026-12-01): VCCA filter requirement, JTAG timing, config-pin pulls; Intel PDF routes returned HTTP 403, so the remaining gaps are listed in its Section 8 |

## Key Points of Round 5

- Four module sockets retain exact `QSS-025-01-L-D-A-GP-K`. Every half retains -A PCB alignment pins.
- Carrier J1 only: `QTS-025-01-L-D-A-GP-K-TR`, two mating guide posts. Carrier J2/J3/J4:
  `QTS-025-01-L-D-A-K-TR`. J1 is physically right after the PoC's 90-degree clockwise rotation.
- 025 positions per row x two rows = 50 numbered contacts; G1-G4 ground-blade pads are separate.
  Four connectors = 200 contacts: 88 GND + 16 power + 4 JTAG + 92 user I/O. DEV allocation leaves 90.
- One guided connector is the next-proposal default, not proven four-way fit. Keep common CAD datum,
  accumulated tolerances, parallel mating and no screw-forcing. The owner confirms the non-GP QTS mates the GP QSS
  and is checking it with ordered samples (Entry 51).
- All contact maps, FPGA pin dispositions, role-agnostic ID/clock/power/pulls and geometry remain.
- TDO 22 ohm and TCK 68 ohm parts and supplier codes are confirmed. Both are fixed 0402 parts;
  no old-board rework argument applies. VCCA ferrite fitted, parallel bypass DNF, mutually exclusive;
  retain access for intentional manual changes.
- Nominal 5.00 mm stack; FPGA up and QSS on module L4. Provisional 4.4 mm carrier clearance;
  stacking/clearance confirmation is owner-held with the ordered samples (Entry 51).
- Parallel contacts and the PoC R-B raw/conditioned selectors add no GPIO.
- TEMPEST T-1 through T-9 remains informational/deferred, not automatically the next implementation task.

## Sourcing Status

| Item | Status |
| :--- | :--- |
| 22 ohm `ERJ-2RKF22R0X` | Confirmed: DigiKey `P22.0LCT-ND`, Mouser `667-ERJ-2RKF22R0X`, JLCPCB `C413049` |
| 68 ohm `ERJ-2RKF68R0X` | Confirmed: DigiKey `P68.0LCT-ND`, Mouser `667-ERJ-2RKF68R0X`, JLCPCB `C413060` |
| Non-GP `QTS-025-01-L-D-A-K-TR` | Answered (Entry 40, O5-1 / SRC-05): DigiKey `SAM14279CT-ND`, Mouser `200-QTS02501LDAKTR`, JLCPCB `C7330986`; six on the two-module PoC |
| GP QTS and all GP QSS | Existing exact BOM parts retained; no packing-code change |
| Mounting hardware | Unchosen nominal 5.00 mm / M3 set, SRC-10; owner sample check sets stack tolerances (Entry 51) |

This is a sourcing-status register, not a BOM. Owner confirmations are accepted, not independently
validated supplier listings. The complete requirements table is in the
[PoC README](../keyboard-led-poc-discussion/README.md#sourcing-requirements-not-a-bom).
Production R50 and ERJ wording corrections are deferred there with C23 and RFC 4648.

## Decision Log

| Date | Decision | By |
| :--- | :--- | :--- |
| - | None yet. Everything in this folder is a proposal. | - |

## Next Steps

1. Owner reviews the coordinated R5/R8 discussion package; this is not hardware qualification.
2. Owner locates the 10 MHz oscillator against
   [part-requirements-r5.md](part-requirements-r5.md) (O5-2, O5-3); closed confirmations are not reopened.
3. Squad completes capture-time library work (E144 symbol; import of the owner-downloaded files on the owner's
   go-ahead) and carrier electrical checks. Samtec sample mating and fab stack-up/impedance are owner-held (Entry 51).
4. Capture/layout needs separate owner authorization. Fold-in to design files happens only after the PoC is designed,
   built and tested. No production document, BOM, DEC or Git state is changed by this revision.
