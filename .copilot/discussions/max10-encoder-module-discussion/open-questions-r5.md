# MAX10 Encoder_Module - Open Items R5

**Status:** Updated for Entry 51: O5-1 answered; oscillator requirements published; O5-3 LED replaced with test point pads (Decision R9-LED, 2026-12-16); settled checks removed.
No fold-in before the PoC is designed, built and tested.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-07

Read with [module-pinout-proposal-r5.md](module-pinout-proposal-r5.md) and [part-requirements-r5.md](part-requirements-r5.md).
Entries 23-29 control; Entry 51 closes O5-1 and the settled checks. This is an open-only register, not permission to
change production parts. No default silently changes the current pairing when sourcing is incomplete.

## 1. Owner Sourcing

| ID | Item | Complete requirement / recommendation |
| --- | --- | --- |
| O5-1 | **ANSWERED (Entry 40):** supplier codes for `QTS-025-01-L-D-A-K-TR`: DigiKey `SAM14279CT-ND`, Mouser `200-QTS02501LDAKTR`, JLCPCB `C7330986` (also PoC README SRC-05) | Three per module carrier site, six on this two-module PoC. Vertical SMT, 0.635 mm pitch, 25 positions per row / 50 numbered contacts plus ground blade, -01 lead style, -L plating, -A PCB alignment pins, no -GP, -K pick pad, -TR tape/reel. Retain this code as proposed; do not substitute a GP or no-A variant. The owner confirms the non-GP QTS mates the GP QSS (only the guide-post ears differ) and is checking mating with ordered samples (Entry 51). |
| O5-2 | **CONFIRMED by owner:** `SIT1602AI-22-33E-10.000000D` (SiTime SiT1602, MEMS XO, 10 MHz, 3.3 V, +/-25 ppm, OE, 3.2 x 2.5 x 0.75 mm, tape/reel) — **PASS** against all requirements. Full spec, rejects, KiCad 10 matches and search terms: [part-requirements-r5.md Section 1](part-requirements-r5.md#1-10-mhz-oscillator). Supplier codes: DigiKey `1473-SIT1602AI-22-33E-10.000000-ND`, Mouser `listed by MPN`, JLCPCB `C1180334`. No undefined parts remain. |
| O5-3 | **CLOSED (Decision R9-LED, 2026-12-16):** LED removed; replaced with passive test point pads. User IO pad 130 / J1-30 freed for general-purpose use. Two NPTH pads (1.0 mm diameter, 0.8 mm drill) at former LED net origin (J1-30) and former LED_RTN (J1-29). Full specification: [part-requirements-r5.md Section 2](part-requirements-r5.md#2-status-test-point-pads-replaced-led). |

Mechanical hardware is shared with the carrier; its unchosen sourcing target is SRC-10 in the
[PoC sourcing register](../keyboard-led-poc-discussion/README.md#sourcing-requirements-not-a-bom).
The 22 ohm and 68 ohm resistor supplier confirmations are closed (proposal Section 25), not asked again.

## 2. Engineering Work (No Owner Questionnaire)

| Check | Responsible work / scope |
| --- | --- |
| TDO source model | MAX10 output impedance not established locally; retain approved 22 ohm and qualify actual routing rather than changing the approved value by assumption. |
| Capture-time library work (KiCad 10) | Create the MAX10 `10M04SCE144I7G` E144 symbol from the local datasheet pin table: pins 1-144 plus exposed pad 145 = GND (local MAX10 markdown Sections 2 and 2.1), matching the owner-downloaded footprint `QFP50P2200X2200X165-145N` and STEP. Import the owner-downloaded QTS/QSS/T521 and MAX10 footprint/STEP files once the owner gives the go-ahead, with the `LIBRARY_NOTES.md` update; the project library should hold both old- and new-style formats. Preserve all 200 contact assignments and Section 18 orientation. |
| SIT1602 oscillator library entry (KiCad 10) | Create a custom symbol and footprint for `SIT1602AI-22-33E-10.000000D` (SiT1602, 3.2 x 2.5 x 0.75 mm, 4 pads: VDD, GND, OUT, OE). **No existing KiCad symbol, footprint or 3D model is available.** Footprint must be created from the SiT1602 datasheet land pattern dimensions. Symbol uses `Oscillator` family from KiCad built-in libraries. 3D model: SiTime does not publish STEP files publicly; need owner to obtain from distributor (DigiKey/Mouser 3D model section) or request from SiTime support. If no 3D model available, proceed without — will show as wireframe. |

These are squad tasks, not owner questions.
Sources: proposal Section 3; local MAX10 markdown Sections 2 and 2.1; owner-input-log Entries 40 and 51.

## 3. Deferred Physical Data and Production Fold-In

- Production fold-in happens only after the PoC is designed, built and tested (Entry 51).
- Owner-held, not squad gaps: Samtec sample mating/stacking check; fab stack-up and impedance with PCBWay's
  calculator after schematic capture, before layout (Entry 51).
- Keycap dimensions remain carrier-specific pending owner measurements; no module input increase.
- The keyboard-design-tool file is promised for later final-design fold-in, format unknown.
- Production R50, ERJ thick-film wording, C23 role conflict and RFC 4648 correction remain in the
  PoC README close-out register; no production edit or DEC is authorized.
- TEMPEST T-1 through T-9 remains informational/deferred, not implemented.

## 4. Open-Only Answer Sheet

O5-1 is answered (Entry 40) and is not asked again.

| Item | Owner response when available |
| --- | --- |
| O5-2 10 MHz oscillator | **CONFIRMED** — `SIT1602AI-22-33E-10.000000D` (owner verified) |
| O5-3 Two-lead bicolour LED: **CLOSED** — replaced with passive test point pads (Decision R9-LED, 2026-12-16) | Closed |

Part confirmation and outstanding evidence do not prevent review of this proposal.
They must not be mistaken for completed capture or manufacturing qualification.
