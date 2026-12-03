# MAX10 Encoder_Module - Open Items R5

**Status:** Coordinator consistency checks complete; ready for owner review. Hardware qualification remains open.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-02

Read with [module-pinout-proposal-r5.md](module-pinout-proposal-r5.md).
Entries 23-29 control. This is an open-only register, not permission to change production parts.
No default silently changes the current pairing when sourcing is incomplete.

## 1. Owner Sourcing

| ID | Still needed | Complete requirement / recommendation |
| --- | --- | --- |
| O5-1 | Supplier codes for `QTS-025-01-L-D-A-K-TR` | Three per module carrier site, six on this two-module PoC. Vertical SMT, 0.635 mm pitch, 25 positions per row / 50 numbered contacts plus ground blade, -01 lead style, -L plating, -A PCB alignment pins, no -GP, -K pick pad, -TR tape/reel. Retain this code as proposed; do not substitute a GP or no-A variant. Morgan verifies mixed mating with Samtec. |

Mechanical hardware is shared with the carrier; its unchosen sourcing target is SRC-10 in the
[PoC sourcing register](../keyboard-led-poc-discussion/README.md#sourcing-requirements-not-a-bom).
The 22 ohm and 68 ohm resistor supplier confirmations are closed (proposal Section 25), not asked again.

## 2. Engineering / Vendor Checks (No Owner Questionnaire)

| Check | Responsible work / scope |
| --- | --- |
| Mixed-option mating | Morgan/Samtec: exact non-GP QTS with `QSS-025-01-L-D-A-GP-K`, and four simultaneous connectors with J1 guided only. Drawing similarity is not explicit application qualification. |
| Accumulated assembly tolerance | Morgan/fabricator: connector limits, peg-hole clearance, feature placement, reflow, board and standoff tolerances. No R4 guide-clearance calculation is accepted as proof. |
| E144 package and assembly data | Obtain exact outline, exposed pad/land pattern, MSL/reflow/thermal/ESD data; local MAX10 markdown Section 8 identifies gaps. Geometry remains an estimate until qualified. |
| JTAGEN / CONFIG_SEL | Verify active levels and sharing against exact-device configuration guidance; existing alternative resistor fits remain. |
| Configuration and dual-purpose pins | Verify pull recommendations, output types, Quartus release of configuration/DEV/CRC functions; no configuration contacts added. |
| VCCA guidance | Confirm filter value, current and common filtered-net practice; initial ferrite retained with mutually exclusive bypass DNF. |
| TDO source model | MAX10 output impedance not established locally; retain approved 22 ohm and qualify actual routing rather than changing the approved value by assumption. |
| Library and mating audit | Preserve all 200 contact assignments and Section 18 orientation; qualify actual symbols/footprints/models at capture, not in this revision. |

These are engineering evidence tasks, not owner decisions about computable dimensions.
Sources: proposal Section 3; local MAX10 markdown Section 8; Samtec product specification Section 7.3.

## 3. Deferred Physical Data and Production Fold-In

- Keycap dimensions remain carrier-specific pending owner measurements; no module input increase.
- The keyboard-design-tool file is promised for later final-design fold-in, format unknown.
- Production R50, ERJ thick-film wording, C23 role conflict and RFC 4648 correction remain in the
  PoC README close-out register; no production edit or DEC is authorized.
- TEMPEST T-1 through T-9 remains informational/deferred, not implemented.

## 4. Open-Only Answer Sheet

| Item | Owner response when available |
| --- | --- |
| O5-1 exact non-GP QTS supplier codes | |

Part confirmation and outstanding evidence do not prevent review of this proposal.
They must not be mistaken for completed capture or manufacturing qualification.
