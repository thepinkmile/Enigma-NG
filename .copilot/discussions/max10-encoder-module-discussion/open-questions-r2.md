# MAX10 Encoder_Module - Open Questions R2

**Status:** Proposal only, nothing approved. Round 2, for owner review.

**Goes with:** [module-pinout-proposal-r2.md](module-pinout-proposal-r2.md) and the drawing `module-pinout-r2.drawio`
(PNG pages `module-pinout-r2-p1.png` to `module-pinout-r2-p4.png`).

**How to answer:** reply by item label (for example "M2-1: (a)"). Labels are fixed text and are never renumbered. Each
item has a recommended default, and **the default will be used unless the owner objects**.

**Scope:** this file lists only the choices that are still genuinely open after
[owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entry 19 (OIL lines 652-761). Everything else
from Entry 19 is applied or closed: see proposal Section 1 (changes since R1) and Section 2 (closure table). Citations use
the aliases of proposal Section 3 (`alias:line`).

## Open Items

### Item M2-1 - Carrier J2 and J3: QTS with or without guide posts

**Context:**

- The owner wants guide posts on the carrier and holes in the module, on the top and bottom connectors if two are used
  (M-11, OIL:728). R2 applies this (proposal Section 17):
  - Module: 4 identical `QSS-025-01-L-D-A-GP-K` sockets (BOM:164), each with two guide-post holes.
  - Carrier J1 and J4: `QTS-025-01-L-D-A-GP-K-TR` terminals (BOM:248), each with two guide posts.
- Carrier J2 and J3 also need a vertical QTS-025 terminal. The repo BOM has only one vertical QTS-025, the -GP part
  (BOM:248). The other QTS-025 in the BOM, `QTS-025-01-L-D-RA-P` (BOM:161), is right-angle and cannot be used for a
  parallel-board stack.
- So J2 and J3 either reuse the -GP part (more posts than the owner asked for) or need a non-GP part, which would be a new
  MPN and needs owner approval.

**Facts:**

- QTS ordering code `QTS-XXX-XX-XXX-D-XX-X-XX` (QTSD:180): -A alignment pins (QTSD:176-177); -GP guide post, "AVAILABLE ON
  STYLE -01 ONLY" (QTSD:178-179); -K polyimide pick-and-place pad (QTSD:170-172); -TR tape and reel (QTSD:163).
- From that code, the non-GP equivalent of the BOM:248 part is `QTS-025-01-L-D-A-K-TR`. **Candidate, owner approval
  needed.** The code is built from the local ordering table only; its stock and price were not checked (no web access).
- The library already has a non-GP footprint, `SAMTEC_QTS-025-01-L-D-A` (LIB), with the same numbered pad positions as
  the GP footprint. The module maps and the contact n over contact n check (proposal Section 18) therefore hold for either
  option.
- The -GP drawings say "DIFFERENT AS SHOWN, OTHERWISE SAME AS FIG 1" for both halves (QTSD:315, QSSD:339): only the posts
  and holes differ. A non-GP terminal should therefore mate with a GP socket and simply leave its holes empty. This is an
  inference from the drawings: confirm it with Samtec when ordering.
- Posts on J1 and J4 already locate the module (proposal Section 17). If 3.18 mm (QTSD:295) is the post diameter, each
  post floats about 0.19 mm in its 3.556 mm hole (QSSD:330). Every connector that carries posts must be placed on the
  carrier within that float of the others.

**Options:**

| Option | Carrier J2 and J3 | For | Against |
| --- | --- | --- | --- |
| (a) GP on all four | `QTS-025-01-L-D-A-GP-K-TR` (BOM:248), same as J1 and J4 | One carrier connector part; no new MPN | 8 posts in 8 holes: all four connectors must be placed within the post float of each other, which adds tolerance risk for no locating gain; more posts than the owner asked for (OIL:728) |
| (b) Non-GP on J2 and J3 | Candidate `QTS-025-01-L-D-A-K-TR` (new MPN, owner approval needed) | Exactly the owner's arrangement (posts top and bottom only); only J1 and J4 are tolerance-critical | One new carrier MPN; GP socket to non-GP terminal mating to be confirmed with Samtec at order |

**Recommended default: (b).** It matches the owner's M-11 answer and keeps the tolerance chain to two connectors. If the
owner prefers not to add an MPN, (a) also works: it uses only existing parts but needs tighter placement of J2 and J3 on
the carrier. The module design is the same in both cases.

## Decisions Applied Without a Question

These are applied in R2 because the facts support them. They are listed so the owner can object; no answer is needed.

| Decision | Where | Reason in one line |
| --- | --- | --- |
| TCK 10 kohm pull-down (not pull-up); TMS and TDI 10 kohm pull-up; TDO no pull with series 0 ohm | Proposal Section 13 | IEEE 1149.1 and vendor practice; repo convention DR-SOUT-05 (SOUT:60). The pull-up memory matches the 10M04SA reference board (DSM:772) |
| nCONFIG, nSTATUS, CONF_DONE: 10 kohm pull-ups, test pads, fitted 0 ohm links to J1 | Proposal Section 14.2 | JTAG-only programming needs none of them; exposing them costs 0 user I/O; removing a link isolates a pin |
| DEV_CLRn pull-up (reset), DEV_OE pull-down (carrier drives it high), CRC_ERROR plain user I/O | Proposal Section 14.4 | Owner M-13 (OIL:730) |
| VCCA: ferrite fitted, 0 ohm footprint in parallel (not fitted) | Proposal Section 10.2 | Datasheet note (DSM:316); both options testable on one board |
| Spare contacts: 15 added GND and 14 x 3V3_ENIG on all four connectors; 0 RSVD | Proposal Sections 10.1 and 11 | Owner M-3 and M-8 (OIL:720, 725); Quinn's power/GND points (TR:75, 97) |
| Four ID labels (ID0-ID3) on J1, the PoC straps ID0-ID2 | Proposal Section 7.1 | HID boards use `BOARD_ROLE_ID[3:0]`; Item 46 (b) (OIL:709) |
| Carrier parts under the module 4.4 mm tall or less | Proposal Section 16 | FPGA-up (Entry 21 update): the 5.00 mm gap (QSPEC:392) holds only the connector bodies, less 0.6 mm for connector and board tolerances |
| No EEPROM, temperature sensor or LED on the module | Proposal Section 12 | Role-agnostic reuse; no ADC on the SC device (DSM:54, 64); owner M-9 |

## Not Asked Here

- **TEMPEST items T-1 to T-9:** deferred by the owner until the other items are finished (OIL:735). TEMPEST review
  pending (Quinn); R2's departures from Quinn's grouping are listed in proposal Section 22.
- **HID oscillator clock pin and bulk damping (#4, tantalum):** carrier matters, answered in LED PoC Round 5 (proposal
  Sections 10.3 and 21).

## Answer Sheet

| Item | Recommended default | Owner answer |
| --- | --- | --- |
| M2-1 Carrier J2 and J3 guide posts | (b) non-GP QTS on J2 and J3 (candidate MPN) | |
