# MAX10 Encoder_Module - Pinout Proposal R5

**Status:** Coordinator consistency checks complete; ready for owner review. No capture, layout or manufacture authorized.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-16
**Authorization:** Owner Entry 29, 2026-12-02T11:17:49.438+00:00.
**Device:** `10M04SCE144I7G`, MAX 10 SC, E144.

This complete module proposal accompanies [PoC Round 8](../keyboard-led-poc-discussion/poc-capture-readiness-r8.md).
Entries 23-29 supplement the preserved Entries 15-22 intent. R4 and its drawing remain historical sources,
not active alternatives. The 200 numbered connector contacts and all 144 package-pin dispositions are unchanged.
No production MPN, supplier PN, BOM, library or design log is edited.

## 1. Owner-input traceability

| Entry | Requirement applied | R5 location |
| --- | --- | --- |
| 23 | TDO fitted; sourcing requirements visible; production corrections deferred | Sections 13, 24, 25; README |
| 24 | Confirmed 22 ohm 0402 supplier codes; smallest fit-for-purpose parts except manual-change access | Sections 10.2, 13.1, 25 |
| 25 | Completed individual-switch measurements | Carrier-only; PoC R8 Sections 5.4-5.5; no module pin change |
| 26 | Confirmed 68 ohm supplier codes; correct 50-contact interpretation; ordinary lab-power scope | Sections 5, 13.2, 20, 25; PoC R8 Section 5.6 |
| 27 | Retain -A everywhere; all four module QSS retain -GP; one guided carrier J1; parallel contacts and one-input selector | Sections 17, 18, 20, 21; drawing; PoC R8 Sections 5.5.2, 5.12-5.13 |
| 28 | XVX product information does not supply keycap socket geometry | Carrier-only pending physical data; PoC R8 Section 5.5.2 |
| 29 | Create discussion R5/R8, preserve history; defer keycap measurements and later keyboard-tool file | This package; open-questions-r5.md; both READMEs |

## 2. Closed decisions and proposal boundaries

- TDO `ERJ-2RKF22R0X` and TCK `ERJ-2RKF68R0X` supplier confirmations are closed, not owner questions.
- All four module sockets remain `QSS-025-01-L-D-A-GP-K`; no packing-code substitution.
- Carrier proposal: guided J1 only; J2/J3/J4 retain -A but omit -GP. J1 stays J1 after rotation.
- VCCA ferrite fitted, its parallel 0 ohm bypass DNF; fit only one path for the comparison.
- Contact maps, clocks, power/GND pattern, JTAG pulls/termination, ID-capable pins and FPGA-up orientation remain.
- Multiple contacts under a cap and raw/debounced selection consume no extra module inputs.
- Four-connector fit and mixed-option mating are engineering/vendor checks, not proven by a nominal model.
- TEMPEST T-1 through T-9 remain informational/deferred. Part sourcing and capture qualification are not complete.
- Open-only items and deferred work are in [open-questions-r5.md](open-questions-r5.md).

Citations use the aliases below. Source calculations are distinguished from measured hardware; no hardware has been tested.
Sections 8-9 retain R4's source-verification ledger unchanged. R5 checks preserved maps, counts and
cross-references; it does not claim a new xlsx-source comparison or physical mating qualification.

## 3. Sources

| Alias | File | Used for |
| --- | --- | --- |
| OIL | `.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md` | Entries 15-29, later entries controlling |
| R5 | `.copilot/discussions/keyboard-led-poc-discussion/poc-capture-readiness-r5.md` | LED PoC Round 5 pin demand (Section 6) |
| R6 | `.copilot/discussions/keyboard-led-poc-discussion/poc-capture-readiness-r6.md` | Historical calculation assumptions only; current carrier is R8 |
| R8 | `.copilot/discussions/keyboard-led-poc-discussion/poc-capture-readiness-r8.md` | Current carrier proposal, Sections 5.6, 5.11-5.13, 6 and 8.3 |
| DSM | `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md` | Every pin number, bank, side and function; every MAX 10 electrical value |
| TR | `.copilot/discussions/max10-encoder-module-discussion/tempest-readiness-r1.md` | Quinn's TEMPEST options (power/GND contacts, groups, clocks) |
| BOM | `design/Electronics/Consolidated_BOM.md` | Existing MPNs named below (no new rows; candidates in Section 25) |
| JTI | `design/Electronics/Cypher/JTAG_Integrity.md` | Repo precedent: 75 ohm TCK series at the Stator (449, 473), 75 ohm TDO series (476); 33 ohm on 50 ohm PCB (399, 436); 22 ohm rotor-stack end of chain (90-94, 437, 452, 477); series resistors within 2 mm of the driving pin (441-443) |
| CDS | `design/Electronics/Cypher/Design_Spec.md` | Cypher R50: FR-REF-04 (58), DR-REF-04 (92), TTD_RETURN path (556, 593-594); JTAG traces 50 ohm (583) |
| ERJD | `design/Datasheets/Panasonic-ERJ-datasheet.md` | Panasonic ERJ part-number value code for the 2RK and 3EK series (205, 280-285); 2RK rating (420-427, extraction partly garbled); ESD caution (734) |
| ERA | `design/Datasheets/Panasonic-ERA-datasheet.md` | Panasonic ERA thin-film part code (53-57), ERA-2A ratings and range (407, 468), size (604), cautions (66, 118, 778, 800-804) |
| QSPEC | `design/Datasheets/Samtec-qss-qts-product-specification.md` | Pitch (126), current rating (138), mating misalignment (275-296; the values are images, read from `Samtec-qss-qts-product-specification.pdf` pages 5-6), multiple connectors (298-299), stack heights and standoffs (385-397) |
| QTSD | `design/Datasheets/Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md` | QTS lead style (131), -A alignment pins (176), -GP option (178-179, 295, 313-316), ordering code (180) |
| QSSD | `design/Datasheets/Samtec-qss-xxx-xx-xxx-d-xxx-x-xx-mkt-datasheet.md` | QSS lead style (114), -A alignment pins (117-118), -GP option (123-125, 157-158, 330, 337-340) |
| HSC | `design/Datasheets/Samtec-hsc-report_qts-qss-05mm.md` | GSG and GSSG patterns with the blade grounded (501-545) |
| CAP | `design/Datasheets/Samsung-CL31B106KBK6PJ-datasheet.md` | 10 uF 1206 height (39, 66) |
| FB | `design/Datasheets/TE-DS_1773178-3_A3-datasheet.md` | BMC-Q2AY0600M ratings (23-25) and height (34) |
| SOUT | `design/Electronics/Stack-Output/Design_Spec.md` | Repo JTAG pull convention, DR-SOUT-05 (60) |
| JLC | `design/Production/JLCPCB_Manufacturing.md` | 1.6 mm nominal board thickness (20-21); minimum NPTH and PTH drill 0.2 mm (158), no hole-position tolerance |
| LIB | `src/Electronics/Library/SamacSys_Parts.pretty/` | Footprints `SAMTEC_QSS-025-01-L-D-A-GP`, `SAMTEC_QSS-025-X-X-D-A`, `SAMTEC_QTS-025-01-X-D-A-GP`, `SAMTEC_QTS-025-01-L-D-A`, including their alignment-pin and guide-post holes |
| - | `design/Electronics/Cypher/Board_Layout.md`, `design/Electronics/Cypher-Input/Design_Spec.md` | HID board ID straps (`BOARD_ROLE_ID`) |
| GRS | `design/Standards/Global_Routing_Spec.md` | Context only: stack-up (81-96), single-sided assembly (95), Pattern A holes (265-276), pin-1 marker on both mating footprints (351-368) |

## 4. Summary of the Proposal

| Topic | Proposal |
| --- | --- |
| Connector family | Samtec Q Strip, 0.635 mm pitch (QSPEC:126), centre GND blade |
| Connectors | 4 x 50 contacts (25 positions per row): J1 TOP, J2 SIDE-A, J3 SIDE-B, J4 BOTTOM |
| Connector parts | Module: 4 x `QSS-025-01-L-D-A-GP-K` (BOM:164). Carrier J1 only: `QTS-025-01-L-D-A-GP-K-TR` (BOM:248). Carrier J2/J3/J4: `QTS-025-01-L-D-A-K-TR` (supplier confirmation pending). All retain -A; nominal stack **5.00 mm ±0.05 mm** (measured 5.05 mm, Section 16) |
| GND pattern | GND at positions 1, 4, 7, ..., 25 in both rows (18 per connector) plus the blade; at most 2 non-GND contacts between GND contacts in every row |
| **User I/O exposed** | **92** (12 clock-capable), plus 4 JTAG contacts: 96 of the 101 FPGA signal pins. 90 stay general-purpose when the DEV_CLRn and DEV_OE functions are used (the PoC baseline, Section 21) |
| Not exposed | JTAGEN (15) and CONFIG_SEL (126): fixed by resistors. nCONFIG (129), nSTATUS (136) and CONF_DONE (138): 10 kohm pull-ups and L1 test pads only (Entry 20) |
| Power and GND contacts | 16 x 3V3_ENIG (on all four connectors) and 88 GND contacts; 0 RSVD |
| J1 TOP | JTAG (each G-S-G), 6 x 3V3_ENIG, 17 user I/O including ID0-ID3 and SCL-/SDA-capable labels; no configuration contacts |
| Clocks | J2 positions 20-24 (CLK0, CLK1, PLL_L_CLKOUT) and J3 positions 8-9 and 14-15 (DPCLK2/3, CLK2, CLK3), next to the package clock pins |
| Module passives | JTAG pulls and termination (TDO 22 ohm series at the pin and 10 kohm pull-up; TCK 10 kohm pull-down and 68 ohm + 100 pF), configuration pull-ups, VCCA ferrite (fitted, mutually exclusive parallel 0 ohm bypass DNF), local bypass capacitors (29 x 100 nF, 6 x 10 uF — count for verification in next revision). 10 MHz oscillator: `SIT1602AI-22-33E-10.000000D` confirmed by owner (Section 25) — no existing KiCad symbol, footprint or 3D model; will need to be created from datasheet (see note below). All components on L4 ("bottom"/inside) unless they exceed the 5 mm connector stacking gap. Test point pads on L1 ("top"/external face) for probe accessibility. |
| Outline | About 55 x 55 mm, 4 x M3 corner holes. L4 ("bottom"/inside): J1-J4 connectors, all components (FPGA, passives, oscillator) that fit within the 5 mm mating gap (MAX10 E144 body ~1.6 mm, well within limit). L1 ("top"/external face): test point pads (probe accessible). Single-sided assembly by JLCPCB on L4. J1-J4 connectors on L4 (Section 6.1); the carrier holds the standoffs |
| Checks | 144 of 144 pins accounted for; GND-pattern, JTAG, clock and numbered-pad mapping checks retained (Section 8). Mechanical mating/tolerance qualification remains open |

## 5. Connector Family, Blade and Gender

- Samtec QSS/QTS, 0.635 mm pitch (QSPEC:126), 1.3 A per contact (QSPEC:138). A -025 part has 25 positions per row and 50
  contacts: position n has odd contact 2n-1 in one row and even contact 2n in the other.
- The blade has four separate PCB terminations G1-G4, not four extra numbered signal contacts.
- The centre GND blade is soldered through its own footprint tabs and is tied to GND on both boards. Contacts 25 and 26
  (position 13) are GND, as in the existing repo maps (M-16 closed, OIL:733).
- Pattern: positions 1, 4, 7, 10, 13, 16, 19, 22 and 25 are GND in both rows. Each row then reads G S S G S S G ... G, the
  GSSG pattern Samtec characterised with the blade grounded (HSC:501-545). Single signals that need shielding (JTAG, odd
  clocks, unpaired I/O) get an added GND in their segment (G S G).
- **Gender (M-11):** the owner wants posts on the carrier and receiving holes in the module.
  QTS -GP supplies posts (QTSD:178-179, 313-316); QSS -GP supplies receiving holes
  (QSSD:123-125, 330-340). The module carries four identical GP QSS sockets; the carrier
  uses the GP/non-GP QTS pattern in Section 17. GP QSS and GP QTS are existing BOM parts;
  supplier codes for the proposed non-GP QTS remain open.

## 6. Views, Orientation and Naming

- **View:** all maps use the module top view, looking down on L1 (FPGA side). The module mounts FPGA side up (Section 6.1):
  the four QSS sockets are on L4, facing the carrier, and are drawn as seen from L1 through the board, which is the mirror
  of their L4-side view. The carrier QTS terminals sit directly under this view, so no drawing is mirrored.
- **Package orientation (M-14 (a)):** sides inferred from the pair names (DSM:539-542): L = pins 1-36, B = 37-72,
  R = 73-108, T = 109-144, counter-clockwise from pin 1 at the top of side L. Side L faces J2, B faces J4, R faces J3 and
  T faces J1, so pin 1 is at the J1/J2 corner.
- **Page 4 pin-1 dot (Entry 21, OIL:820-821):** panel A is page 1 unchanged, so the dot is top-left at the J1/J2 corner.
  Panel B is the same image turned 90 deg clockwise, which carries that corner to the top-right.

| View | J1 | J2 | J3 | J4 | Pin-1 dot |
| --- | --- | --- | --- | --- | --- |
| Module top view (page 1) | Top | Left | Right | Bottom | Top-left |
| Page 4, panel A (same as page 1) | Top | Left | Right | Bottom | Top-left |
| Page 4, panel B: as fitted to the PoC shared HID, turned 90 deg clockwise | Right | Top | Bottom | Left | **Top-right** |

- R1 drew the dot top-left in both page 4 panels. The first R2 issue misread Entry 19 (OIL:685) and drew it top-right in
  panel A and bottom-right in panel B. Entry 21 confirms the owner meant top-right only after the 90 deg turn.
- **Connector names:** J1 TOP, J2 SIDE-A, J3 SIDE-B, J4 BOTTOM. Position 1 of J1 and J4 is at the left end and position 1
  of J2 and J3 at the top end (top view). The odd row is on the outer side of J1 and J3 and on the inner side of J2 and J4;
  this follows from the L4 footprint placement needed for contact n to meet contact n with position 1 at those ends
  (Section 18).
- **Side-true allocation:** each connector carries the pins of the package side that faces it, with 7 exceptions: the JTAG
  pins 16, 18, 19 and 20 (side L) go to J1 as the owner asked, and bank 8 pins 135, 140 and 141 (side T, at the J1/J2
  corner) go to J2 because J1 is full.
- **Net names (role-agnostic):** user I/O `IO_B<bank>_<pin>` (for example `IO_B2_26`); `JTAG_TCK`, `JTAG_TMS`, `JTAG_TDI`,
  `JTAG_TDO`; `3V3_ENIG`; `GND`. `VCCA_FILT`, `CFG_nCONFIG`, `CFG_nSTATUS` and `CFG_CONF_DONE` are internal to the module
  (no connector contact, Entry 20). ID0-ID3
  and SCL-/SDA-capable are labels on the drawing and in the maps only; the nets keep their `IO_B7_<pin>` and `IO_B8_<pin>`
  names.

### 6.1 Mounting Orientation

- **Default: FPGA side up** (Entry 21): page 4 is page 1 turned 90 deg clockwise (OIL:820-821), which is the physical view
  only if the FPGA faces up (OIL:828-830). The owner may reverse it. R1 used parts-side down (clarifications-r3 item 22 (a)).
- **Alternative:** parts-side down (FPGA, passives and sockets all on L1, facing the carrier), with page 4 drawn mirrored.
- **Assembly:** FPGA-up is two-sided (QSS on L4) and needs a via per connector signal; parts-side down is single-sided (GRS:95).
- **FPGA:** FPGA-up has the E144 in open air with its marking visible; parts-side down puts it in the gap, facing the carrier.
- **Probing:** L1 (top/external face) keeps the test pads and the FPGA leads reachable with the module fitted.
- **Stack:** 5.00 mm either way; carrier parts under the module 4.4 mm max (2.5 mm parts-side down); tallest module part
  8.50 mm above the carrier (module top 6.60 mm parts-side down) (Section 16).

## 7. Connector Maps

Function columns show the label or optional function, then the pair name from the datasheet pin table. "GND position" is a
GND contact of the pattern; "GND (...)" is an added GND with its reason.

### 7.1 J1 TOP

JTAG at the left end, 3V3_ENIG between the two JTAG pairs (positions 5-6) and at contacts 21 and 23, then 17 user I/O from
banks 8 and 7 with the ID and I2C-capable labels at the right end. J1 has no configuration contacts (Entry 20, OIL:777,
804-805).

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | JTAG_TCK | 18 | TCK; DIFFIO_RX_L11p | 4 | GND | - | GND (JTAG shield) |
| 3 | 5 | GND | - | GND (JTAG shield) | 6 | JTAG_TMS | 16 | TMS; DIFFIO_RX_L11n |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | 3V3_ENIG | - | Supply | 10 | 3V3_ENIG | - | Supply |
| 6 | 11 | 3V3_ENIG | - | Supply | 12 | 3V3_ENIG | - | Supply |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | JTAG_TDI | 19 | TDI; DIFFIO_RX_L12n | 16 | GND | - | GND (JTAG shield) |
| 9 | 17 | GND | - | GND (JTAG shield) | 18 | JTAG_TDO | 20 | TDO; DIFFIO_RX_L12p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | 3V3_ENIG | - | Supply | 22 | IO_B8_134 | 134 | CRC_ERROR; DIFFIO_RX_T22n |
| 12 | 23 | 3V3_ENIG | - | Supply | 24 | IO_B8_132 | 132 | DIFFIO_RX_T22p |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | GND | - | GND (I/O flank) | 28 | IO_B8_131 | 131 | DIFFIO_RX_T20n |
| 15 | 29 | IO_B8_122 | 122 | DEV_OE | 30 | IO_B8_130 | 130 | DIFFIO_RX_T20p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B8_127 | 127 | DIFFIO_RX_T19n | 34 | IO_B8_121 | 121 | DEV_CLRn; DIFFIO_RX_T16n |
| 18 | 35 | IO_B8_124 | 124 | DIFFIO_RX_T19p | 36 | IO_B8_120 | 120 | DIFFIO_RX_T16p |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B7_119 | 119 | DIFFIO_RX_T10n | 40 | IO_B8_123 | 123 | **Label ID3**; VREFB8N0 |
| 21 | 41 | IO_B7_118 | 118 | DIFFIO_RX_T10p | 42 | IO_B7_114 | 114 | **Label ID2**; - |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B7_111 | 111 | **Label SCL-capable**; DIFFIO_RX_T1n | 46 | IO_B7_113 | 113 | **Label ID1**; - |
| 24 | 47 | IO_B7_110 | 110 | **Label SDA-capable**; DIFFIO_RX_T1p | 48 | IO_B7_112 | 112 | **Label ID0**; VREFB7N0 |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

| Group | Contacts |
| --- | --- |
| JTAG | TCK J1-3, TMS J1-6, TDI J1-15, TDO J1-18 |
| 3V3_ENIG | J1-9, J1-10, J1-11, J1-12, J1-21, J1-23 |
| ID labels | ID0 J1-48 (pin 112), ID1 J1-46 (113), ID2 J1-42 (114), ID3 J1-40 (123) |
| I2C-capable labels | SCL-capable J1-45 (pin 111), SDA-capable J1-47 (pin 110) |
| Configuration pins | Not exposed: nCONFIG (129), nSTATUS (136) and CONF_DONE (138) each have a 10 kohm pull-up and an L1 test pad on the module |
| Optional functions on user I/O | DEV_CLRn J1-34, DEV_OE J1-29, CRC_ERROR J1-22 |
| GND | 23 contacts: positions 1, 4, ..., 25 in both rows plus 5 added: J1-4 (JTAG shield), J1-5 (JTAG shield), J1-16 (JTAG shield), J1-17 (JTAG shield), J1-27 (I/O flank) |

JTAG shielding check (Entry 19: TMS not next to TDI; TDI and TDO shielded; TCK and TMS kept away from TDI and TDO):

| Signal | FPGA pin | Contact | Row neighbours (contacts) | Across the blade (contact) | Shielded |
| --- | --- | --- | --- | --- | --- |
| TCK | 18 | J1-3 | GND (1), GND (5) | GND (4) | Yes |
| TMS | 16 | J1-6 | GND (4), GND (8) | GND (5) | Yes |
| TDI | 19 | J1-15 | GND (13), GND (17) | GND (16) | Yes |
| TDO | 20 | J1-18 | GND (16), GND (20) | GND (17) | Yes |

- Centre-to-centre spacing: TCK-TDI 3.81 mm, TMS-TDO 3.81 mm, TMS-TDI 6.55 mm, TCK-TDO 7.25 mm. No JTAG contact is next
  to another JTAG contact, in its row or across the blade.
- The 3V3_ENIG block (positions 5-6) sits between the TCK/TMS and TDI/TDO groups with GND positions on both sides, so the
  supply contacts are interleaved with GND (TR:75).
- **Freed contacts (Entry 20):** the three configuration contacts are reassigned to power, keeping every other contact.
  - J1-21 and J1-23 (odd row, positions 11 and 12) become 3V3_ENIG. They sit between GND positions 10 (J1-19) and
    13 (J1-25), so they form a supply pair with GND on both sides, like the J2 3V3_ENIG pair at positions 11-12.
  - J1-27 becomes GND. DEV_OE (J1-29) is the global output enable (M-13, OIL:730): a glitch on it would tri-state every
    output, so it now has GND on both sides in its row (J1-27 and J1-31).
  - Why power and not GND for 21 and 23: owner M-3 (OIL:720) prefers power on several edges, and J1 is the PoC power-in
    edge (Entry 21). J1 now has 6 x 3V3_ENIG (6 x 1.3 A = 7.8 A, QSPEC:138).
  - The JTAG G-S-G shielding is unchanged: TCK J1-3, TMS J1-6, TDI J1-15 and TDO J1-18 keep the same neighbours.
- **ID labels:** the HID boards use four role-ID strap bits, `BOARD_ROLE_ID[3:0]` (`design/Electronics/Cypher-Input/Design_Spec.md:24`,
  `:31`; `design/Electronics/Cypher/Board_Layout.md:147`, `:169-177`). The module therefore labels four pins ID0-ID3 in the
  same bit order (ID0 = bit 0). The owner's firmware test uses 3 pins (Item 46 (b), OIL:709): on the PoC carrier ID0-ID2
  are each strapped to 3V3 or GND by a header; ID3 is the carrier's choice.
- **Why these pins:** 112, 113, 114 and 123 have no differential function (DSM:496), so using them as single straps
  breaks no pair. Pins 112 and 123 are VREF pins; that does not matter for a static strap.
- **SCL-/SDA-capable:** pins 111 and 110 are the pair the third-party 10M04SA board uses for I2C (DSM:885). The SC device has
  no dedicated I2C pins, so I2C is built in the FPGA logic (general knowledge, not from a local datasheet). Pull-ups belong
  on the carrier.
- DEV_CLRn (121, J1-34), DEV_OE (122, J1-29) and CRC_ERROR (134, J1-22) are user I/O; their bias is in Section 14.4.

### 7.2 J2 SIDE-A

Package side L (banks 1A, 1B and 2) plus bank 8 pins 135, 140 and 141 at the J1/J2 corner. 3V3_ENIG at positions 11-12.
Clock group at positions 20-24, next to package pins 26-33.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B8_141 | 141 | DIFFIO_RX_T26n | 4 | IO_B8_135 | 135 | - |
| 3 | 5 | IO_B8_140 | 140 | DIFFIO_RX_T26p | 6 | GND | - | GND (I/O flank) |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B1A_6 | 6 | DIFFIO_RX_L1n | 10 | IO_B1A_8 | 8 | DIFFIO_RX_L3n |
| 6 | 11 | IO_B1A_7 | 7 | DIFFIO_RX_L1p | 12 | IO_B1A_10 | 10 | DIFFIO_RX_L3p |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | IO_B1A_11 | 11 | DIFFIO_RX_L5n | 16 | IO_B1A_13 | 13 | DIFFIO_RX_L7n |
| 9 | 17 | IO_B1A_12 | 12 | DIFFIO_RX_L5p | 18 | IO_B1A_14 | 14 | DIFFIO_RX_L7p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | 3V3_ENIG | - | Supply | 22 | 3V3_ENIG | - | Supply |
| 12 | 23 | 3V3_ENIG | - | Supply | 24 | 3V3_ENIG | - | Supply |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B1B_17 | 17 | VREFB1N0 | 28 | IO_B1B_21 | 21 | DIFFIO_RX_L14n |
| 15 | 29 | GND | - | GND (I/O flank) | 30 | IO_B1B_22 | 22 | DIFFIO_RX_L14p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B1B_24 | 24 | DIFFIO_RX_L16n | 34 | IO_B2_30 | 30 | VREFB2N0 |
| 18 | 35 | IO_B1B_25 | 25 | DIFFIO_RX_L16p | 36 | GND | - | GND (I/O flank) |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B2_26 | 26 | CLK0n; DIFFIO_RX_L18n | 40 | IO_B2_28 | 28 | CLK1n; DIFFIO_RX_L20n |
| 21 | 41 | IO_B2_27 | 27 | CLK0p; DIFFIO_RX_L18p | 42 | IO_B2_29 | 29 | CLK1p; DIFFIO_RX_L20p |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B2_32 | 32 | PLL_L_CLKOUTn; DIFFIO_RX_L27n | 46 | GND | - | GND (clock flank) |
| 24 | 47 | IO_B2_33 | 33 | PLL_L_CLKOUTp; DIFFIO_RX_L27p | 48 | GND | - | GND (clock flank) |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

### 7.3 J3 SIDE-B

Package side R (banks 6 and 5). 3V3_ENIG at contacts 4 and 6. DPCLK2/3 at positions 8-9 and CLK2/CLK3 at positions 14-15,
next to package pins 88-98.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B6_106 | 106 | DIFFIO_RX_R33n | 4 | 3V3_ENIG | - | Supply |
| 3 | 5 | IO_B6_105 | 105 | DIFFIO_RX_R33p | 6 | 3V3_ENIG | - | Supply |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B6_102 | 102 | DIFFIO_RX_R28n | 10 | IO_B6_101 | 101 | DIFFIO_RX_R27n |
| 6 | 11 | IO_B6_100 | 100 | DIFFIO_RX_R28p | 12 | IO_B6_99 | 99 | DIFFIO_RX_R27p |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | GND | - | GND (clock flank) | 16 | IO_B6_98 | 98 | DPCLK2; DIFFIO_RX_R26n |
| 9 | 17 | GND | - | GND (clock flank) | 18 | IO_B6_96 | 96 | DPCLK3; DIFFIO_RX_R26p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B6_93 | 93 | DIFFIO_RX_R18n | 22 | IO_B6_97 | 97 | VREFB6N0 |
| 12 | 23 | IO_B6_92 | 92 | DIFFIO_RX_R18p | 24 | GND | - | GND (I/O flank) |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B6_89 | 89 | CLK2n; DIFFIO_RX_R14n | 28 | IO_B6_91 | 91 | CLK3n; DIFFIO_RX_R16n |
| 15 | 29 | IO_B6_88 | 88 | CLK2p; DIFFIO_RX_R14p | 30 | IO_B6_90 | 90 | CLK3p; DIFFIO_RX_R16p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B5_87 | 87 | DIFFIO_RX_R10n | 34 | IO_B5_86 | 86 | DIFFIO_RX_R11n |
| 18 | 35 | IO_B5_85 | 85 | DIFFIO_RX_R10p | 36 | IO_B5_84 | 84 | DIFFIO_RX_R11p |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B5_81 | 81 | DIFFIO_RX_R7n | 40 | IO_B5_80 | 80 | VREFB5N0 |
| 21 | 41 | IO_B5_79 | 79 | DIFFIO_RX_R7p | 42 | IO_B5_78 | 78 | - |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B5_77 | 77 | DIFFIO_RX_R1n | 46 | IO_B5_76 | 76 | DIFFIO_RX_R2n |
| 24 | 47 | IO_B5_75 | 75 | DIFFIO_RX_R1p | 48 | IO_B5_74 | 74 | DIFFIO_RX_R2p |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

### 7.4 J4 BOTTOM

Package side B (banks 3 and 4). No clock pins exist on side B. 3V3_ENIG at contacts 34, 36, 46 and 48.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B3_38 | 38 | DIFFIO_TX_RX_B1n | 4 | IO_B3_41 | 41 | DIFFIO_TX_RX_B3n |
| 3 | 5 | IO_B3_39 | 39 | DIFFIO_TX_RX_B1p | 6 | IO_B3_43 | 43 | DIFFIO_TX_RX_B3p |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B3_44 | 44 | DIFFIO_TX_RX_B5n | 10 | IO_B3_46 | 46 | DIFFIO_TX_RX_B7n |
| 6 | 11 | IO_B3_45 | 45 | DIFFIO_TX_RX_B5p | 12 | IO_B3_47 | 47 | DIFFIO_TX_RX_B7p |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | IO_B3_50 | 50 | DIFFIO_TX_RX_B9n | 16 | IO_B3_48 | 48 | VREFB3N0 |
| 9 | 17 | IO_B3_52 | 52 | DIFFIO_TX_RX_B9p | 18 | GND | - | GND (I/O flank) |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B3_55 | 55 | DIFFIO_TX_RX_B12n | 22 | IO_B3_54 | 54 | - |
| 12 | 23 | IO_B3_56 | 56 | DIFFIO_TX_RX_B12p | 24 | GND | - | GND (I/O flank) |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B3_57 | 57 | DIFFIO_TX_RX_B14n | 28 | IO_B3_59 | 59 | DIFFIO_TX_RX_B16n |
| 15 | 29 | IO_B3_58 | 58 | DIFFIO_TX_RX_B14p | 30 | IO_B3_60 | 60 | DIFFIO_TX_RX_B16p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B4_61 | 61 | VREFB4N0 | 34 | 3V3_ENIG | - | Supply |
| 18 | 35 | IO_B4_62 | 62 | - | 36 | 3V3_ENIG | - | Supply |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B4_64 | 64 | DIFFIO_TX_RX_B23n | 40 | IO_B4_66 | 66 | - |
| 21 | 41 | IO_B4_65 | 65 | DIFFIO_TX_RX_B23p | 42 | GND | - | GND (I/O flank) |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B4_69 | 69 | DIFFIO_TX_RX_B27n | 46 | 3V3_ENIG | - | Supply |
| 24 | 47 | IO_B4_70 | 70 | DIFFIO_TX_RX_B27p | 48 | 3V3_ENIG | - | Supply |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

## 8. Counts and Verification

| Connector | GND (pattern) | GND (added) | 3V3_ENIG | JTAG | User I/O | Of which clock-capable | RSVD | Total |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| J1 TOP | 18 | 5 | 6 | 4 | 17 | 0 | 0 | 50 |
| J2 SIDE-A | 18 | 5 | 4 | 0 | 23 | 6 | 0 | 50 |
| J3 SIDE-B | 18 | 3 | 2 | 0 | 27 | 6 | 0 | 50 |
| J4 BOTTOM | 18 | 3 | 4 | 0 | 25 | 0 | 0 | 50 |
| Total | 72 | 16 | 16 | 4 | **92** | 12 | 0 | 200 |

The checks below were run programmatically against the datasheet pin table (re-parsed and compared with the xlsx extract)
for every row of contacts on all four connectors.

| Check | Scope | Result |
| --- | --- | --- |
| Datasheet pin table rows | 144 rows, pins 1-144 | 144 rows; 0 mismatches against the xlsx extract |
| Every package pin accounted for once | 144 pins | 144 pins; 0 unaccounted; Pass |
| FPGA pins on connectors | No pin on two contacts | 96 pins, each on one contact; Pass |
| GND at positions 1, 4, 7, ..., 25 (contacts 1, 2, 25, 26, 49, 50 included) | Both rows, all 4 connectors | Pass |
| At most 2 non-GND contacts in a row between GND | 8 rows of 25 | Max run 2; Pass |
| JTAG: each signal G-S-G in its row and GND across the blade | TCK, TMS, TDI, TDO | Pass |
| TMS not next to TDI (same row or across the blade) | J1 | Pass |
| TCK and TMS not next to TDI or TDO | J1 | 0 adjacencies; Pass |
| Clock contacts flanked by GND or another clock contact, in the row and across the blade | 12 clock-capable contacts | Pass |
| Clock contacts share no segment with user I/O | 7 clock row-segments | Pass |
| Differential pairs kept in one row-segment | 38 pairs with both members user I/O | 38 of 38; Pass |
| All VCCIO pins on 3V3_ENIG | 12 VCCIO pins, banks 1A, 1B, 2, 3, 4, 5, 6, 7, 8 | Pass |
| ID0-ID3 and SCL/SDA-capable labels on J1 | 6 pins | Pass |
| User I/O total | 92 expected | 92; Pass |
| J1 user I/O | 17 expected | 17; Pass |
| nCONFIG, nSTATUS and CONF_DONE on no connector | Pins 129, 136, 138 | 3 of 3 not exposed; Pass |
| RSVD contacts | 0 expected | 0; Pass |
| Module QSS contact n over carrier QTS contact n | 4 connectors x 50 contacts | 200 of 200; Pass |
| GP and non-GP footprints share the numbered pad positions | QSS and QTS | Pass |
| Pins taken from the package side facing their connector | All exposed pins | 7 exceptions: 16 (L side) on J1, 18 (L side) on J1, 19 (L side) on J1, 20 (L side) on J1, 135 (T side) on J2, 140 (T side) on J2, 141 (T side) on J2 |

- **User I/O total: 92**, the same as R1 and R2, so the PoC Round 5 budget (92) still holds. 90 remain general-purpose when
  the DEV_CLRn and DEV_OE functions are enabled, which is the PoC baseline (Section 21); CRC_ERROR stays user I/O (Section 14.4).
- The 92 excludes the JTAG pins, JTAGEN, nCONFIG, nSTATUS, CONF_DONE and CONFIG_SEL, matching the conservative planning
  figure (DSM:501-514).
- The 3 pairs that include a JTAG or configuration pin (TMS/TCK, TDI/TDO, nSTATUS/CONF_DONE) are not user I/O pairs; the
  last one is not exposed at all. The other 38 pairs each sit in one 2-contact segment.
- The 7 side exceptions are listed in Section 6 and in Section 22 (TEMPEST note).

## 9. Disposition of All 144 Package Pins

| Disposition | Pins |
| --- | --- |
| Exposed user I/O | 80 |
| Exposed user I/O (clock-capable) | 12 |
| Exposed JTAG | 4 |
| Local pull-up, not exposed | 3 |
| Local strap, not exposed | 2 |
| Power | 22 |
| Power (filtered) | 7 |
| Ground | 14 |
| Total | 144 |

The exposed pad is not a numbered pin. It is GND (DSM:262-268) and connects to the module GND plane through a via array.

| Pin | Pin name | Bank | Side | Function(s) | Disposition | Module net | Connector contact |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | VCC_ONE | - | L | - | Power | 3V3_ENIG | - |
| 2 | VCCA6 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 3 | GND | - | L | - | Ground | GND | - |
| 4 | GND | - | L | - | Ground | GND | - |
| 5 | VCCA3 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 6 | IO | 1A | L | DIFFIO_RX_L1n | Exposed user I/O | IO_B1A_6 | J2-9 |
| 7 | IO | 1A | L | DIFFIO_RX_L1p | Exposed user I/O | IO_B1A_7 | J2-11 |
| 8 | IO | 1A | L | DIFFIO_RX_L3n | Exposed user I/O | IO_B1A_8 | J2-10 |
| 9 | VCCIO1A | - | L | - | Power | 3V3_ENIG | - |
| 10 | IO | 1A | L | DIFFIO_RX_L3p | Exposed user I/O | IO_B1A_10 | J2-12 |
| 11 | IO | 1A | L | DIFFIO_RX_L5n | Exposed user I/O | IO_B1A_11 | J2-15 |
| 12 | IO | 1A | L | DIFFIO_RX_L5p | Exposed user I/O | IO_B1A_12 | J2-17 |
| 13 | IO | 1A | L | DIFFIO_RX_L7n | Exposed user I/O | IO_B1A_13 | J2-16 |
| 14 | IO | 1A | L | DIFFIO_RX_L7p | Exposed user I/O | IO_B1A_14 | J2-18 |
| 15 | IO | 1B | L | JTAGEN | Local strap, not exposed | JTAGEN (local strap) | - |
| 16 | IO | 1B | L | TMS; DIFFIO_RX_L11n | Exposed JTAG | JTAG_TMS | J1-6 |
| 17 | IO | 1B | L | VREFB1N0 | Exposed user I/O | IO_B1B_17 | J2-27 |
| 18 | IO | 1B | L | TCK; DIFFIO_RX_L11p | Exposed JTAG | JTAG_TCK | J1-3 |
| 19 | IO | 1B | L | TDI; DIFFIO_RX_L12n | Exposed JTAG | JTAG_TDI | J1-15 |
| 20 | IO | 1B | L | TDO; DIFFIO_RX_L12p | Exposed JTAG | JTAG_TDO | J1-18 |
| 21 | IO | 1B | L | DIFFIO_RX_L14n | Exposed user I/O | IO_B1B_21 | J2-28 |
| 22 | IO | 1B | L | DIFFIO_RX_L14p | Exposed user I/O | IO_B1B_22 | J2-30 |
| 23 | VCCIO1B | - | L | - | Power | 3V3_ENIG | - |
| 24 | IO | 1B | L | DIFFIO_RX_L16n | Exposed user I/O | IO_B1B_24 | J2-33 |
| 25 | IO | 1B | L | DIFFIO_RX_L16p | Exposed user I/O | IO_B1B_25 | J2-35 |
| 26 | IO | 2 | L | CLK0n; DIFFIO_RX_L18n | Exposed user I/O (clock-capable) | IO_B2_26 | J2-39 |
| 27 | IO | 2 | L | CLK0p; DIFFIO_RX_L18p | Exposed user I/O (clock-capable) | IO_B2_27 | J2-41 |
| 28 | IO | 2 | L | CLK1n; DIFFIO_RX_L20n | Exposed user I/O (clock-capable) | IO_B2_28 | J2-40 |
| 29 | IO | 2 | L | CLK1p; DIFFIO_RX_L20p | Exposed user I/O (clock-capable) | IO_B2_29 | J2-42 |
| 30 | IO | 2 | L | VREFB2N0 | Exposed user I/O | IO_B2_30 | J2-34 |
| 31 | VCCIO2 | - | L | - | Power | 3V3_ENIG | - |
| 32 | IO | 2 | L | PLL_L_CLKOUTn; DIFFIO_RX_L27n | Exposed user I/O (clock-capable) | IO_B2_32 | J2-45 |
| 33 | IO | 2 | L | PLL_L_CLKOUTp; DIFFIO_RX_L27p | Exposed user I/O (clock-capable) | IO_B2_33 | J2-47 |
| 34 | VCCA2 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 35 | VCCA1 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 36 | VCC_ONE | - | L | - | Power | 3V3_ENIG | - |
| 37 | VCC_ONE | - | B | - | Power | 3V3_ENIG | - |
| 38 | IO | 3 | B | DIFFIO_TX_RX_B1n | Exposed user I/O | IO_B3_38 | J4-3 |
| 39 | IO | 3 | B | DIFFIO_TX_RX_B1p | Exposed user I/O | IO_B3_39 | J4-5 |
| 40 | VCCIO3 | - | B | - | Power | 3V3_ENIG | - |
| 41 | IO | 3 | B | DIFFIO_TX_RX_B3n | Exposed user I/O | IO_B3_41 | J4-4 |
| 42 | GND | - | B | - | Ground | GND | - |
| 43 | IO | 3 | B | DIFFIO_TX_RX_B3p | Exposed user I/O | IO_B3_43 | J4-6 |
| 44 | IO | 3 | B | DIFFIO_TX_RX_B5n | Exposed user I/O | IO_B3_44 | J4-9 |
| 45 | IO | 3 | B | DIFFIO_TX_RX_B5p | Exposed user I/O | IO_B3_45 | J4-11 |
| 46 | IO | 3 | B | DIFFIO_TX_RX_B7n | Exposed user I/O | IO_B3_46 | J4-10 |
| 47 | IO | 3 | B | DIFFIO_TX_RX_B7p | Exposed user I/O | IO_B3_47 | J4-12 |
| 48 | IO | 3 | B | VREFB3N0 | Exposed user I/O | IO_B3_48 | J4-16 |
| 49 | VCCIO3 | - | B | - | Power | 3V3_ENIG | - |
| 50 | IO | 3 | B | DIFFIO_TX_RX_B9n | Exposed user I/O | IO_B3_50 | J4-15 |
| 51 | VCC_ONE | - | B | - | Power | 3V3_ENIG | - |
| 52 | IO | 3 | B | DIFFIO_TX_RX_B9p | Exposed user I/O | IO_B3_52 | J4-17 |
| 53 | GND | - | B | - | Ground | GND | - |
| 54 | IO | 3 | B | - | Exposed user I/O | IO_B3_54 | J4-22 |
| 55 | IO | 3 | B | DIFFIO_TX_RX_B12n | Exposed user I/O | IO_B3_55 | J4-21 |
| 56 | IO | 3 | B | DIFFIO_TX_RX_B12p | Exposed user I/O | IO_B3_56 | J4-23 |
| 57 | IO | 3 | B | DIFFIO_TX_RX_B14n | Exposed user I/O | IO_B3_57 | J4-27 |
| 58 | IO | 3 | B | DIFFIO_TX_RX_B14p | Exposed user I/O | IO_B3_58 | J4-29 |
| 59 | IO | 3 | B | DIFFIO_TX_RX_B16n | Exposed user I/O | IO_B3_59 | J4-28 |
| 60 | IO | 3 | B | DIFFIO_TX_RX_B16p | Exposed user I/O | IO_B3_60 | J4-30 |
| 61 | IO | 4 | B | VREFB4N0 | Exposed user I/O | IO_B4_61 | J4-33 |
| 62 | IO | 4 | B | - | Exposed user I/O | IO_B4_62 | J4-35 |
| 63 | GND | - | B | - | Ground | GND | - |
| 64 | IO | 4 | B | DIFFIO_TX_RX_B23n | Exposed user I/O | IO_B4_64 | J4-39 |
| 65 | IO | 4 | B | DIFFIO_TX_RX_B23p | Exposed user I/O | IO_B4_65 | J4-41 |
| 66 | IO | 4 | B | - | Exposed user I/O | IO_B4_66 | J4-40 |
| 67 | VCCIO4 | - | B | - | Power | 3V3_ENIG | - |
| 68 | GND | - | B | - | Ground | GND | - |
| 69 | IO | 4 | B | DIFFIO_TX_RX_B27n | Exposed user I/O | IO_B4_69 | J4-45 |
| 70 | IO | 4 | B | DIFFIO_TX_RX_B27p | Exposed user I/O | IO_B4_70 | J4-47 |
| 71 | VCCA5 | - | B | - | Power (filtered) | VCCA_FILT | - |
| 72 | VCC_ONE | - | B | - | Power | 3V3_ENIG | - |
| 73 | VCC_ONE | - | R | - | Power | 3V3_ENIG | - |
| 74 | IO | 5 | R | DIFFIO_RX_R2p | Exposed user I/O | IO_B5_74 | J3-48 |
| 75 | IO | 5 | R | DIFFIO_RX_R1p | Exposed user I/O | IO_B5_75 | J3-47 |
| 76 | IO | 5 | R | DIFFIO_RX_R2n | Exposed user I/O | IO_B5_76 | J3-46 |
| 77 | IO | 5 | R | DIFFIO_RX_R1n | Exposed user I/O | IO_B5_77 | J3-45 |
| 78 | IO | 5 | R | - | Exposed user I/O | IO_B5_78 | J3-42 |
| 79 | IO | 5 | R | DIFFIO_RX_R7p | Exposed user I/O | IO_B5_79 | J3-41 |
| 80 | IO | 5 | R | VREFB5N0 | Exposed user I/O | IO_B5_80 | J3-40 |
| 81 | IO | 5 | R | DIFFIO_RX_R7n | Exposed user I/O | IO_B5_81 | J3-39 |
| 82 | VCCIO5 | - | R | - | Power | 3V3_ENIG | - |
| 83 | GND | - | R | - | Ground | GND | - |
| 84 | IO | 5 | R | DIFFIO_RX_R11p | Exposed user I/O | IO_B5_84 | J3-36 |
| 85 | IO | 5 | R | DIFFIO_RX_R10p | Exposed user I/O | IO_B5_85 | J3-35 |
| 86 | IO | 5 | R | DIFFIO_RX_R11n | Exposed user I/O | IO_B5_86 | J3-34 |
| 87 | IO | 5 | R | DIFFIO_RX_R10n | Exposed user I/O | IO_B5_87 | J3-33 |
| 88 | IO | 6 | R | CLK2p; DIFFIO_RX_R14p | Exposed user I/O (clock-capable) | IO_B6_88 | J3-29 |
| 89 | IO | 6 | R | CLK2n; DIFFIO_RX_R14n | Exposed user I/O (clock-capable) | IO_B6_89 | J3-27 |
| 90 | IO | 6 | R | CLK3p; DIFFIO_RX_R16p | Exposed user I/O (clock-capable) | IO_B6_90 | J3-30 |
| 91 | IO | 6 | R | CLK3n; DIFFIO_RX_R16n | Exposed user I/O (clock-capable) | IO_B6_91 | J3-28 |
| 92 | IO | 6 | R | DIFFIO_RX_R18p | Exposed user I/O | IO_B6_92 | J3-23 |
| 93 | IO | 6 | R | DIFFIO_RX_R18n | Exposed user I/O | IO_B6_93 | J3-21 |
| 94 | VCCIO6 | - | R | - | Power | 3V3_ENIG | - |
| 95 | GND | - | R | - | Ground | GND | - |
| 96 | IO | 6 | R | DPCLK3; DIFFIO_RX_R26p | Exposed user I/O (clock-capable) | IO_B6_96 | J3-18 |
| 97 | IO | 6 | R | VREFB6N0 | Exposed user I/O | IO_B6_97 | J3-22 |
| 98 | IO | 6 | R | DPCLK2; DIFFIO_RX_R26n | Exposed user I/O (clock-capable) | IO_B6_98 | J3-16 |
| 99 | IO | 6 | R | DIFFIO_RX_R27p | Exposed user I/O | IO_B6_99 | J3-12 |
| 100 | IO | 6 | R | DIFFIO_RX_R28p | Exposed user I/O | IO_B6_100 | J3-11 |
| 101 | IO | 6 | R | DIFFIO_RX_R27n | Exposed user I/O | IO_B6_101 | J3-10 |
| 102 | IO | 6 | R | DIFFIO_RX_R28n | Exposed user I/O | IO_B6_102 | J3-9 |
| 103 | VCCIO6 | - | R | - | Power | 3V3_ENIG | - |
| 104 | GND | - | R | - | Ground | GND | - |
| 105 | IO | 6 | R | DIFFIO_RX_R33p | Exposed user I/O | IO_B6_105 | J3-5 |
| 106 | IO | 6 | R | DIFFIO_RX_R33n | Exposed user I/O | IO_B6_106 | J3-3 |
| 107 | VCCA3 | - | R | - | Power (filtered) | VCCA_FILT | - |
| 108 | VCC_ONE | - | R | - | Power | 3V3_ENIG | - |
| 109 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |
| 110 | IO | 7 | T | DIFFIO_RX_T1p | Exposed user I/O | IO_B7_110 (label SDA-capable) | J1-47 |
| 111 | IO | 7 | T | DIFFIO_RX_T1n | Exposed user I/O | IO_B7_111 (label SCL-capable) | J1-45 |
| 112 | IO | 7 | T | VREFB7N0 | Exposed user I/O | IO_B7_112 (label ID0) | J1-48 |
| 113 | IO | 7 | T | - | Exposed user I/O | IO_B7_113 (label ID1) | J1-46 |
| 114 | IO | 7 | T | - | Exposed user I/O | IO_B7_114 (label ID2) | J1-42 |
| 115 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |
| 116 | GND | - | T | - | Ground | GND | - |
| 117 | VCCIO7 | - | T | - | Power | 3V3_ENIG | - |
| 118 | IO | 7 | T | DIFFIO_RX_T10p | Exposed user I/O | IO_B7_118 | J1-41 |
| 119 | IO | 7 | T | DIFFIO_RX_T10n | Exposed user I/O | IO_B7_119 | J1-39 |
| 120 | IO | 8 | T | DIFFIO_RX_T16p | Exposed user I/O | IO_B8_120 | J1-36 |
| 121 | IO | 8 | T | DEV_CLRn; DIFFIO_RX_T16n | Exposed user I/O | IO_B8_121 | J1-34 |
| 122 | IO | 8 | T | DEV_OE | Exposed user I/O | IO_B8_122 | J1-29 |
| 123 | IO | 8 | T | VREFB8N0 | Exposed user I/O | IO_B8_123 (label ID3) | J1-40 |
| 124 | IO | 8 | T | DIFFIO_RX_T19p | Exposed user I/O | IO_B8_124 | J1-35 |
| 125 | GND | - | T | - | Ground | GND | - |
| 126 | IO | 8 | T | CONFIG_SEL | Local strap, not exposed | CONFIG_SEL (local strap) | - |
| 127 | IO | 8 | T | DIFFIO_RX_T19n | Exposed user I/O | IO_B8_127 | J1-33 |
| 128 | VCCIO8 | - | T | - | Power | 3V3_ENIG | - |
| 129 | Input_only | 8 | T | nCONFIG | Local pull-up, not exposed | CFG_nCONFIG (local pull-up) | - |
| 130 | IO | 8 | T | DIFFIO_RX_T20p | Exposed user I/O | IO_B8_130 | J1-30 |
| 131 | IO | 8 | T | DIFFIO_RX_T20n | Exposed user I/O | IO_B8_131 | J1-28 |
| 132 | IO | 8 | T | DIFFIO_RX_T22p | Exposed user I/O | IO_B8_132 | J1-24 |
| 133 | GND | - | T | - | Ground | GND | - |
| 134 | IO | 8 | T | CRC_ERROR; DIFFIO_RX_T22n | Exposed user I/O | IO_B8_134 | J1-22 |
| 135 | IO | 8 | T | - | Exposed user I/O | IO_B8_135 | J2-4 |
| 136 | IO | 8 | T | nSTATUS; DIFFIO_RX_T24p | Local pull-up, not exposed | CFG_nSTATUS (local pull-up) | - |
| 137 | GND | - | T | - | Ground | GND | - |
| 138 | IO | 8 | T | CONF_DONE; DIFFIO_RX_T24n | Local pull-up, not exposed | CFG_CONF_DONE (local pull-up) | - |
| 139 | VCCIO8 | - | T | - | Power | 3V3_ENIG | - |
| 140 | IO | 8 | T | DIFFIO_RX_T26p | Exposed user I/O | IO_B8_140 | J2-5 |
| 141 | IO | 8 | T | DIFFIO_RX_T26n | Exposed user I/O | IO_B8_141 | J2-3 |
| 142 | GND | - | T | - | Ground | GND | - |
| 143 | VCCA4 | - | T | - | Power (filtered) | VCCA_FILT | - |
| 144 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |

## 10. Power, VCCA and Bypass

### 10.1 Supply and Contacts

| Connector | 3V3_ENIG contacts | Added GND contacts |
| --- | --- | --- |
| J1 TOP | 9, 10, 11, 12, 21, 23 | 4 (JTAG shield), 5 (JTAG shield), 16 (JTAG shield), 17 (JTAG shield), 27 (I/O flank) |
| J2 SIDE-A | 21, 22, 23, 24 | 6 (I/O flank), 29 (I/O flank), 36 (I/O flank), 46 (clock flank), 48 (clock flank) |
| J3 SIDE-B | 4, 6 | 15 (clock flank), 17 (clock flank), 24 (I/O flank) |
| J4 BOTTOM | 34, 36, 46, 48 | 18 (I/O flank), 24 (I/O flank), 42 (I/O flank) |

- One input: 3V3_ENIG at 3.135 to 3.465 V for VCC_ONE, VCCA and VCCIO (DSM:597-600). All 12 VCCIO pins (banks 1A, 1B, 2,
  3, 4, 5, 6, 7 and 8) and all 10 VCC_ONE pins connect straight to 3V3_ENIG (Entry 17 item 20).
- Single rail, so all supplies ramp together. The ramp must be monotonic with no plateaus, 10 ms max (DSM:625-626).
- 16 contacts x 1.3 A (QSPEC:138) = 20.8 A rating, far above the module's need. The extra contacts lower the supply
  inductance and feed every package side from its own edge (Section 11).

### 10.2 VCCA Filter and Manual Bypass

The existing `BMC-Q2AY0600M` (BOM:59; 0805, 600 ohm at 100 MHz, 0.100 ohm maximum DCR,
2 A; FB:23-25) feeds all seven VCCA pins through `VCCA_FILT`. It is fitted initially.
The local MAX10 source says VCCA must connect to VCC_ONE through a filter (DSM:347, 616).
The shared filtered-net topology follows the third-party example (DSM:364, 375-376);
Intel's exact filter value/tie guidance and VCCA current remain unverified (DSM:899, 917-919).
Do not treat the third-party example or the unrelated dual-supply revision note as exact-device guidance.

The parallel `ERJ-2GE0R00X` 0402 bypass position (BOM:242) remains **DNF**.
These paths are **mutually exclusive** in this proposal: power off, discharge, remove the ferrite,
then fit the bypass for the without-filter comparison. Restore the opposite fit to restore filtering.
Do not populate both paths. No new resistor MPN or module footprint count is introduced.

Manual-change access is intentional, unlike fixed 0402 JTAG resistors. Keep the two existing footprints
non-overlapping with room for tweezers/nozzle access; enlarged working pads must still retain the actual
0402 land requirements. Starting layout allowances [G]: 2 mm to adjacent courtyards, 3 mm to tall bulk
capacitors/FPGA leads, no socket body underneath, no vias in rework pads. These are access targets,
not manufacturer-mandated dimensions; check thermal and VCCA routing consequences at layout.
Do not choose a larger replacement MPN solely to match an old footprint: no board exists.

Retain the existing test pads on L1 (top/external face), `3V3_ENIG` and `VCCA_FILT`, with nearby GND.
Keep the seven 100 nF pin bypass capacitors and the 10 uF reservoir after the filter.

### 10.3 Bypass and Bulk

| Item | Proposal | Basis |
| --- | --- | --- |
| Pin bypass, 3V3_ENIG | 22 x 100 nF 0402 `CL05B104KB5NNNC` (BOM:45), one at each VCC_ONE and VCCIO pin | Third-party board: 22 x 0.1 uF on 3V3 (DSM:881) |
| Pin bypass, VCCA_FILT | 7 x 100 nF 0402, one at each VCCA pin, plus 1 x 10 uF 1206 after the ferrite | Third-party board: 6 x 0.1 uF on its 6 VCCA pins (DSM:881); the SC has 7 VCCA pins (DSM:346) |
| Bulk | 5 x 10 uF X7R 1206 `CL31B106KBK6PJE` (BOM:109): 2 at J1 and 1 at each of J2, J3 and J4 | Every edge now feeds 3V3_ENIG, so each feed gets its own reservoir |
| Exposed pad | GND, via array to L2 | DSM:262-268 |

- The carrier's five-position 5 V entry star is defined in PoC R8 Section 5.6: all 10 uF,
  only its centre KO-CAP. This does not replace the module's distributed local bypass capacitors.

## 11. Spare Contacts (M-3, M-8)

R1 left 24 RSVD contacts. The owner dislikes unused pins and, as a last resort, prefers 3V3 or GND, possibly 3V3 for power
along several edges (OIL:720); he is happy with 4 x 3V3 but asked for options informed by Quinn's report (OIL:725).

| Option | Facts | For | Against |
| --- | --- | --- | --- |
| (A) All GND | Samtec characterised GSG and GSSG with the blade grounded (HSC:501-545) | Best return paths and isolation | Power stays on J1 only, one edge |
| (B) All 3V3_ENIG | 1.3 A per contact (QSPEC:138); 4 contacts already give 5.2 A | Power on every edge | Single signals lose their GND flanks; little gain beyond a few contacts per edge |
| (C) Mix | GND where it flanks JTAG, clocks or a single I/O; 3V3_ENIG in otherwise empty segments, always between GND positions | Power on every edge (owner preference); one feed per package side (TR:97); 3V3 interleaved with GND (TR:75); every lone signal shielded | None found |
| (D) Rail sense or test contact | For example VCCA_FILT on a connector | Carrier can monitor | Exposes an internal analog node to carrier noise; L1 test pads do the job (Section 12) |
| (E) Keep RSVD for a future FPGA | The E144 has 101 signal pins and 96 are exposed; the other 5 are fixed on the module (Section 14) | - | Gains nothing; a different FPGA needs its own map anyway |

**Applied: (C).** 16 added GND contacts and 16 x 3V3_ENIG (6 on J1, 4 on J2, 2 on J3, 4 on J4), 0 RSVD. R3 adds J1-27 (GND)
and J1-21 and J1-23 (3V3_ENIG), the contacts freed by Entry 20 (Section 7.1). Every added contact has a stated reason in the
POWER table (Section 10.1).

## 12. On-Module Additions

The owner asked whether anything else useful could go on the module (OIL:685). The module must stay role-agnostic and
passives-only, and oscillators stay on the carrier (Entry 16 item 19).

| Addition | Decision | For | Against |
| --- | --- | --- | --- |
| L1 test pads (top/external face): 3V3_ENIG, VCCA_FILT, 2 x GND, TCK, TMS, TDI, TDO, nCONFIG, nSTATUS, CONF_DONE, DEV_CLRn, DEV_OE, CRC_ERROR | **Apply** | L1 is the external face of the module when fitted (top side), so probes reach them without removing the module from the carrier. The nCONFIG, nSTATUS and CONF_DONE pads are the only access to those pins (Entry 20). The 3V3_ENIG and VCCA_FILT pads sit either side of the VCCA ferrite (Section 10.2) | Board area only |
| Bulk capacitors at every connector | **Apply** (Section 10.3) | Supports power on every edge | None |
| VCCA ferrite with a parallel 0 ohm bypass position | **Apply** (Section 10.2) | Datasheet requirement; testable on one board | None |
| JTAG termination: TDO 22 ohm series and 10 kohm pull-up, TCK 68 ohm + 100 pF | **Apply** (Section 13) | Owner M-6 (OIL:778), M3-2 and M3-3 (OIL:850-851); XJTAG guidance (OIL:792-795) | Four 0402 positions |
| Serial or ID EEPROM `M24512-RDW6TP` (BOM:105) on the SCL/SDA-capable pins | Reject | A module serial number | Commits two pins to I2C (against role-agnostic reuse); possible address clash with carrier devices (general knowledge, not from a local datasheet); the FPGA's user flash memory can hold an ID (DSM:98) |
| Temperature sensor | Reject | Board temperature | No ADC on the SC (DSM:86, 96), so it would need an I2C part, not in the BOM, with the same I2C drawbacks |
| Oscillator | Reject | - | On the carrier (Entry 16 item 19) |
| I2C pull-ups and ID straps | Carrier | - | Their values depend on the carrier's use (Entry 16; Item 46) |
| Series resistors on every I/O (TR:83-87) | Deferred with TEMPEST | EMC and TEMPEST | About 92 extra parts; owner deferred TEMPEST (OIL:735) |
| Status indicator | Test point pads (two NPTH) | Two NPTH pads on L1 (top/external face) at LED net origin (J1-30) and former LED_RTN (J1-29). No active LED; User IO pad 130 / J1-30 is general-purpose user I/O. Carrier design free to add any indicator. | Decision R9-LED (2026-12-16) |
| Shield can (TR:125-128) | Deferred with TEMPEST | Radiated emission | One more part and extra height above L1; with the FPGA up it needs no stack change (Section 16) |

## 13. JTAG Pulls and Termination (M-6, #21)

The owner asked for the JTAG default for TCK, believing it may be a pull-up (OIL:723), and placed the JTAG pulls on the
module (OIL:680). In Entry 20 he asked for the XJTAG TCK termination (M-6, OIL:778); the XJTAG guidance is recorded in the
Entry 20 Squad notes (OIL:792-795). In Entry 22 he approved the XJTAG values (OIL:850-851).

- **IEEE 1149.1:** TMS and TDI (and TRST* where present) must read as logic 1 when undriven, so they take pull-ups. With TMS
  high, five TCK edges return the TAP to Test-Logic-Reset, so an idle chain is harmless. The standard does not mandate a
  resistor on TCK. (General knowledge, not from a local datasheet.)
- **Common vendor practice (general knowledge, not from a local datasheet):** a TCK pull-down, so TCK idles low and noise
  cannot clock the TAP. R2 attributed this to Intel/Altera; that is withdrawn. Sam found no Intel JTAG resistor value,
  direction or TCK termination in the retrievable Intel sources (DSM:818-821, 827-830, 893), and the family datasheet
  prescribes no termination resistor or maximum trace length (DSM:814-817).
- **Local MAX 10 facts:** JTAG and configuration pins have no programmable weak pull-up in user mode (DSM:658, 797), so
  external pulls are needed where a defined idle state is wanted (DSM:822-823). The third-party project's `.pin` report
  lists TMS and TDI as reserved inputs with weak pull-up and TCK without one (DSM:869-871).
- **XJTAG guidance (OIL:792-795):** 68 ohm and 100 pF in series to GND as close as possible to where TCK enters the last
  device; 10 kohm pull-ups on TDI and TMS; on TDO a 10 kohm pull-up plus 22 ohm in series close to the pin.
- **Repo convention:** 10 kohm TCK pull-down to GND and 10 kohm TMS pull-up (SOUT:60, DR-SOUT-05; BOM:240, 249).
- **Where the pull-up memory probably comes from:** the third-party MaxProLogic 10M04SA board pulls up all four JTAG pins,
  TCK included, with 10 kohm (DSM:818-821, 864-865). That is board practice, not an Intel requirement (DSM:819-821), so this
  proposal does not copy it for TCK.

**Decision:** TCK keeps its 10 kohm pull-down and gains the XJTAG AC termination, 68 ohm + 100 pF; TMS and TDI keep 10 kohm
pull-ups; TDO gains a 10 kohm pull-up and a 22 ohm series resistor at the pin.

| Pin | Contact | Module parts | Fit |
| --- | --- | --- | --- |
| TCK (18) | J1-3 | 10 kohm `ERJ-2RKF1002X` (BOM:80) to GND | Fitted |
| TCK (18) | J1-3 | 68 ohm `ERJ-2RKF68R0X` (owner-confirmed; Section 25) and 100 pF `C0402C101K3RACAUTO` (BOM:46) in series to GND at the pin | Both fitted |
| TMS (16) | J1-6 | 10 kohm to 3V3_ENIG | Fitted |
| TDI (19) | J1-15 | 10 kohm to 3V3_ENIG | Fitted |
| TDO (20) | J1-18 | 22 ohm `ERJ-2RKF22R0X` (owner-confirmed; Section 25) in series, within 2 mm of the FPGA pin | Fitted |
| TDO (20) | J1-18 | 10 kohm `ERJ-2RKF1002X` to 3V3_ENIG, on the J1 side of the series position | Fitted |

- 10 kohm follows the repo convention. If bench tests want a lower TCK pull-down value, only the fitted value changes; the
  layout does not.
- JTAG runs at the bank 1B VCCIO, 3.3 V (DSM:814-815). TCK max 25 MHz in normal operation and 20 MHz for BST and CONFIG_IO
  operation, derived from tJCP 40 ns and 50 ns (DSM:757, 768, 827-829).

### 13.1 TDO Series Resistor and Pull-Up (M3-2)

**Owner question (OIL:850):** does the TDO series resistor go at the last device in the chain, or near the TDI pin that
receives TDO? **Answer: at the pin that drives TDO, on every module.** It is a source termination, so it belongs at the
driver, not at the receiver.

- **Why at the driver:** the resistor adds to the driver's output impedance so that the sum is close to the trace
  impedance. The edge leaves at about half amplitude, doubles to a full level at the high-impedance receiver, and the
  reflection that comes back is absorbed at the source instead of bouncing again (general knowledge, not from a local
  datasheet; the same explanation is in R6:743-747). That works only with the resistor at the driving pin, before any
  trace length: XJTAG says "22 ohm series resistor close to the pin" (OIL:792-795), and the repo JTAG rule says series
  resistors "must be placed within 2 mm of the driving pin" (JTI:441-443).
- **At the receiving end** a series resistor does not stop the reflection on the trace; it only forms a small RC low-pass
  with the receiver's input capacitance and limits the current into the receiver's clamp diodes (general knowledge, not
  from a local datasheet). It is the fallback where the driver cannot be reached.
- **Role-agnostic modules in a chain:** every module carries its own 22 ohm at its own TDO pin, so each TDO hop is
  source-terminated whatever position the module takes. TDO of one module drives TDI of the next through that resistor,
  and the last module's TDO drives the programmer's TDO input through the same resistor. The carrier adds no TDO series
  resistor (CR-7).
- **Value:** the repo routes JTAG on 50 ohm traces (CDS:583) and sizes series resistors so that driver plus resistor is
  about 50 ohm (33 ohm with a buffer of about 15 ohm, JTI:399, 436). The MAX 10 TDO output impedance is not in local
  sources; 22 ohm follows XJTAG and the repo's 22 ohm end-of-chain value (JTI:437).
- **Part: `ERJ-2RKF22R0X`, 22 ohm 1% 0402, owner-confirmed (Entries 23-24).**
  DigiKey `P22.0LCT-ND`, Mouser `667-ERJ-2RKF22R0X`, JLCPCB `C413049`.
  These are owner confirmations, not independent stock validation. No fallback is required.
  Keep the source-series resistor fitted within 2 mm of the FPGA TDO pin.

- **Pull-up:** TDO drives only while the TAP shifts data (Shift-DR or Shift-IR) and is high impedance otherwise (general
  knowledge, not from a local datasheet), so between shifts the TDO net floats unless something holds it. The 10 kohm
  pull-up holds it high, so the next device's TDI or the programmer sees a defined level. It sits on the J1 side of the
  series resistor, so it still holds the net if the series part is removed. Both parts are fitted (M-4, OIL:721). The TDO
  pull-up is in parallel with the pull-up on the next device's TDI; two 10 kohm parts give 5 kohm, 0.66 mA at 3.3 V (CR-7).
- **The Cypher R50 (BOM:178) is a different resistor on a different net, so the two are not redundant.** R50 sits on the
  production Cypher, on TTD_RETURN from the rotor-stack connector J4 to the FT232H TDO input U17 (CDS:556, 593-594;
  FR-REF-04 and DR-REF-04, CDS:58, 92); JTI gives the same end-of-chain damping as 22 ohm (JTI:90-94, 437, 477). The
  rotor-stack TDO passes board to board unbuffered with no resistor at its source (JTI:90-92), and the driving pin is a
  rotor CPLD in a stack of up to 30 boards (CDS:556), so R50 is the only damping on that net and must stay. On a carrier
  built with these modules, the module's 22 ohm is the source termination of the return hop, so the carrier needs no
  R50-style resistor at the programmer input; one fitted as well would only add a little RC filtering. (Merge note: where a
  TDO drives a ribbon cable the repo uses 75 ohm, JTI:91, 476; that is reviewed with the guided merge, OIL:741.)

### 13.2 TCK AC Termination (68 ohm + 100 pF, M3-3)

- **What it does:** it is AC termination at the end of the TCK line. During an edge the 100 pF looks like a short, so the
  line end sees about 68 ohm, close to the trace impedance, and absorbs most of the arriving edge instead of reflecting
  it. Without it, a reflection can add a second threshold crossing to one TCK edge, which the TAP counts as two clocks
  (double clocking). Between edges the capacitor blocks DC, so the network does not fight the 10 kohm pull-down or load
  the driver. (General knowledge, not from a local datasheet; the same explanation is in R6:727-733.)
- **What it does not do (owner question, OIL:778):** it does not compensate for lag and does not speed the edge up. The
  delay to each device is set by trace length, and every device on the bussed TCK line is clocked by the same edge.
- **Placement:** the resistor at FPGA pin 18, the 100 pF from its far end to GND, with its own GND via to L2. The module is
  the last device on its TCK net, so the network belongs on the module (OIL:778, 792-795).
- **Parts:** 68 ohm 1% 0402 `ERJ-2RKF68R0X` (owner confirmed, Entries 23, 26),
  and 100 pF X7R 0402 `C0402C101K3RACAUTO` (BOM:46). DigiKey `P68.0LCT-ND`,
  Mouser `667-ERJ-2RKF68R0X`, JLCPCB `C413060`. Supplier sourcing is closed.

- **Fit default:** both fitted (M-4, OIL:721). The resistor alone switches the network: with it removed, the 100 pF hangs
  from an open pad and has no effect.

**Owner question (OIL:851): is the lower voltage a good thing? Yes, slightly, and neither value has a longevity issue.**

- **What the voltage is:** only the first step of each rising edge at the module pin, the level that arrives before the
  100 pF has charged. The capacitor then charges through the resistor, and the pin settles at the full 3.3 V with either
  value. The DC high level between edges is the same for 68 ohm and 75 ohm.
- **Numbers:** with Round 6's assumptions (2.06 V incident step on a 0 ohm branch, R6:752, 757-760) the first step is
  2.06 x (1 + rho), where rho = (R - Z0) / (R + Z0) is the reflection coefficient at the line end:

| Resistor | rho at Z0 = 50 ohm | First step | Margin over VIH min 1.7 V (DSM:699) | Time constant R x 100 pF |
| --- | --- | --- | --- | --- |
| 68 ohm (R4) | 0.153 | 2.37 V | 0.67 V | 6.8 ns |
| 75 ohm (R3) | 0.200 | 2.47 V | 0.77 V | 7.5 ns |
| 50 ohm (exact match, for comparison) | 0 | 2.06 V | 0.36 V | 5.0 ns |

- **Why Z0 = 50 ohm:** the repo routes JTAG traces at 50 ohm (CDS:583) and sizes its series resistors to match 50 ohm
  (JTI:399). The actual trace impedance is fixed at layout; anywhere from 40 to 60 ohm, 68 ohm stays the closer match.
- **Why lower is better:** an end termination is ideal when R equals Z0, because then nothing is reflected. 68 ohm is
  closer to 50 ohm, so it reflects 15 % of the edge instead of 20 % and leaves less energy to ring on the line. The first
  step still crosses VIH min 1.7 V once and cleanly, with 0.67 V to spare, under those assumed values; actual routed waveforms remain to be checked. Going lower
  still would cut that margin (2.06 V at an exact 50 ohm match), which is why XJTAG's 68 ohm is a sensible balance.
- **Stress and longevity:** the terminated edge rises to 3.3 V with only a small ring, below the 4.12 V input maximum
  (DSM:570). Intel rates overshoot by the share of high time it lasts over an 11.4-year life, and 4.12 V is allowed 100 % of
  the time (DSM:575-581), so less ringing is the safer side; 68 ohm rings slightly less. An RC termination draws no DC
  current: the capacitor blocks it, so the resistor only carries the charging current of each edge. The power is about
  C x V^2 x f = 100 pF x 3.3 V^2 x 25 MHz = 27 mW at the maximum TCK rate, shared between the driver and the resistor, and
  none while TCK idles (general knowledge, not from a local datasheet), well inside the ERJ-2RK 0402 rating of about 0.1 W
  (ERJD:420-427, extraction partly garbled).
- **Settling:** 6.8 ns against 7.5 ns, so 68 ohm charges the capacitor about 10 % faster. The logic level is already set by
  the first step, so the remaining rise does not affect clocking at 25 MHz (40 ns period; DSM:757, 768).
- **Verdict:** 68 ohm is slightly better (less reflection, faster settling) and matches XJTAG, so it is applied. The
  difference from 75 ohm is small; the simple calculation is not a hardware reliability qualification.
- **Carrier rule (CR-7):** TCK is bussed, so in a multi-device chain only the device at the far end of the TCK trace
  keeps the termination resistor fitted; every other module on that TCK net has it removed. In a star each branch ends
  at one module, so every module is a far end and keeps it: that is the LED PoC Round 6 default, 0 ohm TCK branches with
  the network fitted on both modules (R6:741-752). A carrier that source-terminates each TCK branch instead (the Round 6
  alternative, 33 ohm per branch) removes the resistor on every module: with both, the first step at the module pin is
  only about 1.7-1.9 V, at VIH, a double-clock risk (R6:753-754).
- **LED PoC R8 Section 5.11:** 0 ohm TCK branches and 68 ohm + 100 pF at both modules.
  The alternative source-series fit removes the module termination resistor at both endpoints.

- The TCK 10 kohm pull-down stays: it sets the DC idle level, which the capacitor cannot.

## 14. Configuration Pins

### 14.1 What They Do (#18)

The owner thought `nCONFIG` was the design reset but that reset was mapped to `DEV_CLRn`, and programs only through JTAG
(OIL:684). The second thought is right: DEV_CLRn is the reset.

| Pin | What it does | Use on this module |
| --- | --- | --- |
| nCONFIG (129, input only, DSM:403) | Low starts a full reconfiguration: the configuration memory is cleared, all user I/O go high-impedance with the weak pull-up, and the design is reloaded from the internal flash (general knowledge, not from a local datasheet). Reload takes 0.6-2.7 ms uncompressed (DSM:778) plus 182.8-385.5 us to user mode (DSM:781) | Reload, not reset |
| nSTATUS (136) | Device status: held low while the device is not ready or on a configuration error (general knowledge, not from a local datasheet) | Monitor only |
| CONF_DONE (138) | Goes high when configuration is complete; user mode follows after tCD2UM (DSM:781, 783) | Monitor only |
| DEV_CLRn (121) | Optional function: when enabled in Quartus, low clears every register without reconfiguring; I/O stay configured (general knowledge, not from a local datasheet) | **The design reset** |

- JTAG programming needs none of nCONFIG, nSTATUS or CONF_DONE: the programmer writes the internal flash and starts the
  reload through TCK, TMS, TDI and TDO alone (general knowledge, not from a local datasheet).
- A reload (nCONFIG) leaves every output floating high for up to about 3 ms (R_PU 7-34 kohm, DSM:659-668), so on a PoC the
  LEDs and outputs would glitch. A DEV_CLRn reset keeps the outputs driven.
- Entry 20 settles the exposure: nCONFIG, nSTATUS and CONF_DONE are not exposed (OIL:777, 804-805); DEV_CLRn is the reset
  the carrier uses (Section 14.4). A reload, when wanted, comes through JTAG or a power cycle (CR-10).

### 14.2 nCONFIG, nSTATUS and CONF_DONE: Pulled Up, Not Exposed

- **Not on any connector** (Entry 20): the owner made nCONFIG not exposed, only tied so it cannot affect anything
  (OIL:777), and Squad applies the same to nSTATUS and CONF_DONE (OIL:804-805). The three R2 0 ohm links to J1 are deleted
  and their contacts reassigned (Section 7.1).
- Each has a 10 kohm `ERJ-2RKF1002X` (BOM:80) pull-up to 3V3_ENIG, fitted, so the module configures with only power and
  JTAG connected. nCONFIG is active-low, so the pull-up holds it inactive, as the owner assumed (OIL:777). The pull-ups are
  needed because these pins have no programmable weak pull-up (DSM:658, 822-823, 843-844).
- Each keeps its L1 test pad, now the only access to the pin (Section 12).
- **Pull value:** the Intel value is not in local sources (DSM:844-846, 894). The third-party MaxProLogic board uses
  2.7 kohm on all three, and on DEV_CLRn (DSM:840-843, 873); that is board practice, not an Intel requirement.
- **Decision: 10 kohm (Item M3-4 closed; the owner agreed, OIL:852).**
  - Leakage: input leakage is 10 uA max (DSM:639), so 10 kohm drops at most 0.1 V and the pin sits at 3.0 V or more
    (3.135 V supply minimum, DSM:597-600), far above VIH min 1.7 V (DSM:699).
  - Speed: with about 10 pF of pin and trace capacitance (an assumption, general knowledge), 10 kohm gives a time constant
    of about 0.1 us. The rise after power-up or after the device releases nSTATUS or CONF_DONE is far shorter than the
    182.8 us minimum from CONF_DONE high to user mode (DSM:781).
  - Parts: 10 kohm is an existing BOM part (BOM:80); no 2.7 kohm part is in the BOM.
  - The Intel recommended value stays an open vendor fact (open-questions-r5.md); it needs no owner action. If Intel
    data later gives a different value, only the fitted value changes.
- Whether nSTATUS and CONF_DONE are open-drain is not in local sources (DSM:806). The pull-ups suit either case.
- Whether nSTATUS and CONF_DONE can be released as user I/O by a Quartus option is still open (DSM:834-838, 896). The module
  does not depend on it: none of the three is counted as user I/O or reaches a connector.

### 14.3 JTAGEN and CONFIG_SEL (M-5)

Fixed on the module and not exposed, as the owner asked (OIL:722).

| Pin | What it does | Module parts |
| --- | --- | --- |
| JTAGEN (15) | Only used if JTAG pin sharing is enabled in Quartus: high keeps pins 16, 18, 19 and 20 as JTAG; low frees them as user I/O (general knowledge, not from a local datasheet; DSM:805 and 824-826 record the level as still open) | 10 kohm pull-up fitted; pull-down footprint not fitted. JTAG therefore always works, which suits JTAG-only programming (OIL:684) |
| CONFIG_SEL (126) | Selects which internal configuration image loads at power-up or reload: low = image 0 (general knowledge, not from a local datasheet; DSM:807 records it as not in local sources) | 10 kohm pull-down fitted; pull-up footprint not fitted. Swap the fit to boot image 1 |

### 14.4 DEV_CLRn, DEV_OE and CRC_ERROR (M-13)

| Pin | Contact | Owner use (OIL:730) | Module parts |
| --- | --- | --- | --- |
| DEV_CLRn (121) | J1-34, `IO_B8_121` | The reset pin | 10 kohm pull-up fitted (inactive when the carrier leaves it open). The carrier pulls it low to reset |
| DEV_OE (122) | J1-29, `IO_B8_122` | Output enable, driven when the CM5 is stably powered | 10 kohm pull-down fitted, pull-up footprint not fitted. When the function is enabled, low puts all user outputs in high impedance (general knowledge, not from a local datasheet), so outputs stay off until the carrier drives it high |
| CRC_ERROR (134) | J1-22, `IO_B8_134` | User I/O unless convinced otherwise | None |

- DEV_OE covers the time after configuration: before and during configuration the I/O already float with the weak pull-up
  (DSM:673-674).
- Whether DEV_CLRn, DEV_OE and CRC_ERROR need Quartus settings to act as user I/O or as their device-wide functions is still
  open (DSM:897). The connector map is the same either way; only the Quartus project changes.
- **CRC_ERROR explained:** when error detection is enabled in Quartus, the device keeps checking its configuration memory
  against a stored CRC in the background. CRC_ERROR is an optional output that goes active if a bit has changed, for example
  through a radiation-induced single-event upset (SEU) (general knowledge, not from a local datasheet). It is a Quartus
  option; the third-party project sets `CRC_ERROR_OPEN_DRAIN OFF` (DSM:862).
- **Recommendation: keep CRC_ERROR as user I/O.** Upsets are rare at ground level for a device this small (general
  knowledge, not from a local datasheet), and the pin is already on J1 with no bias, so a future carrier can enable the
  function with no module change.

### 14.5 Bias Summary and Mutually Exclusive Pairs

| Function | Fitted | Not fitted | Mutually exclusive? |
| --- | --- | --- | --- |
| TCK | 10 kohm to GND; 68 ohm `ERJ-2RKF68R0X` in series with 100 pF to GND (termination, M3-3) | - | - |
| TMS, TDI | 10 kohm to 3V3_ENIG each | - | - |
| TDO | 22 ohm `ERJ-2RKF22R0X` in series at the pin (M3-2); 10 kohm to 3V3_ENIG | - | - |
| nCONFIG, nSTATUS, CONF_DONE | 10 kohm to 3V3_ENIG each (not exposed) | - | - |
| JTAGEN | 10 kohm to 3V3_ENIG | 10 kohm to GND | **Yes**: fit only one |
| CONFIG_SEL | 10 kohm to GND | 10 kohm to 3V3_ENIG | **Yes**: fit only one |
| DEV_CLRn | 10 kohm to 3V3_ENIG | - | - |
| DEV_OE | 10 kohm to GND | 10 kohm to 3V3_ENIG | **Yes**: fit only one |
| VCCA | Ferrite `BMC-Q2AY0600M` | 0 ohm `ERJ-2GE0R00X` in parallel | **Yes**: fit only one path; Section 10.2 |

R5 resistor-footprint count (unchanged):

| Group | Fitted | Not fitted | Total |
| --- | --- | --- | --- |
| JTAG: TCK pull-down, TMS and TDI pull-ups, TDO series (22 ohm), TDO pull-up | 5 | - | 5 |
| TCK termination resistor (68 ohm) | 1 | - | 1 |
| nCONFIG, nSTATUS, CONF_DONE pull-ups | 3 | - | 3 |
| JTAGEN, CONFIG_SEL, DEV_OE pairs | 3 | 3 | 6 |
| DEV_CLRn pull-up | 1 | - | 1 |
| VCCA bypass 0 ohm | - | 1 | 1 |
| **Total** | **13** | **4** | **17** |

- Arithmetic: 5 + 1 + 3 + 6 + 1 + 1 = 17 resistor footprints, 13 fitted and 4 DNF.
  Manual VCCA swapping does not add a position.

- Other bias and filter positions: 1 x 100 pF (fitted) and 1 ferrite (fitted).
- Every position is fitted by default (M-4 (a), OIL:721) except the second halves of the JTAGEN, CONFIG_SEL and DEV_OE pairs
  and the VCCA bypass 0 ohm, which the owner fits only for the test without the filter (OIL:854).

## 15. Clocks (M-12)

The owner asked for the clock contacts to be as close to the FPGA clock pins as possible (OIL:729). Each clock contact is
placed at the position along its connector nearest its package pin, and flanked by GND or another clock contact, in its
row and across the blade.

| Clock pin | Function | Contact | Package pin position along the connector axis (mm) | Contact position (mm) | Offset (mm) |
| --- | --- | --- | --- | --- | --- |
| 26 | CLK0n | J2-39 | -3.75 | -4.44 | 0.69 |
| 27 | CLK0p | J2-41 | -4.25 | -5.08 | 0.83 |
| 28 | CLK1n | J2-40 | -4.75 | -4.44 | 0.31 |
| 29 | CLK1p | J2-42 | -5.25 | -5.08 | 0.17 |
| 32 | PLL_L_CLKOUTn | J2-45 | -6.75 | -6.35 | 0.40 |
| 33 | PLL_L_CLKOUTp | J2-47 | -7.25 | -6.99 | 0.26 |
| 88 | CLK2p | J3-29 | -1.25 | -1.27 | 0.02 |
| 89 | CLK2n | J3-27 | -0.75 | -0.64 | 0.11 |
| 90 | CLK3p | J3-30 | -0.25 | -1.27 | 1.02 |
| 91 | CLK3n | J3-28 | +0.25 | -0.64 | 0.89 |
| 96 | DPCLK3 | J3-18 | +2.75 | +2.54 | 0.21 |
| 98 | DPCLK2 | J3-16 | +3.75 | +3.17 | 0.58 |

Pair placement (each pair checked against every possible segment of its connector):

| Pair (FPGA pins) | Connector | Segment used (positions) | Summed offset (mm) | Best segment for this pair alone | Summed offset there (mm) |
| --- | --- | --- | --- | --- | --- |
| CLK0n / CLK0p (26 / 27) | J2 SIDE-A | 20-21 | 1.52 | 20-21 | 1.52 |
| CLK1n / CLK1p (28 / 29) | J2 SIDE-A | 20-21 | 0.48 | 20-21 | 0.48 |
| PLL_L_CLKOUTn / PLL_L_CLKOUTp (32 / 33) | J2 SIDE-A | 23-24 | 0.66 | 23-24 | 0.66 |
| CLK2p / CLK2n (88 / 89) | J3 SIDE-B | 14-15 | 0.13 | 14-15 | 0.13 |
| CLK3p / CLK3n (90 / 91) | J3 SIDE-B | 14-15 | 1.91 | 14-15 | 1.91 |
| DPCLK3 / DPCLK2 (96 / 98) | J3 SIDE-B | 8-9 | 0.79 | 8-9 | 0.79 |

- Largest offset 1.02 mm (CLK3p); every pair sits in its best segment.
- J2: CLK0 (odd row) and CLK1 (even row) share positions 20-21 across the blade; PLL_L_CLKOUT is at positions 23-24 with
  added GND across the blade. J3: DPCLK2/3 at positions 8-9 and CLK2/CLK3 at positions 14-15, each with GND positions on
  both sides.
- Clock input capacitance 6 pF max (DSM:436). The third-party board feeds its 50 MHz oscillator to CLK0n, pin 26 (DSM:876-878).
- Oscillators stay on the carrier (Entry 16 item 19). Quinn's clock-input termination position (TR:121) is deferred with
  TEMPEST.

## 16. Stack Height and Clearance (M-10)

The owner noted that the height depends on both connector halves (OIL:727). Samtec tabulates the mated board-to-board height
for each pair of lead styles: QSS -01 with QTS -01 gives **5.00 mm** nominal (QSPEC:388-392). The per-part -01 dimensions
(QTS 4.267 mm, QTSD:131; QSS 3.632 mm, QSSD:114) overlap when mated, so they do not add up.

**Owner measurement (2026-12-16):** Both connectors mated, stable height measured at **5.05 mm** across the full length of the connectors. Internal pin contact height (plastic housing top to plastic housing base) measured at approximately **4.70 mm**.

- **Mated height: 5.00 mm nominal (-01 with -01), the existing BOM parts (BOM:164, 248); measured 5.05 mm. Specified as 5.00 mm ±0.05 mm for SMD mounting.** It is the lowest stack Samtec lists
  (QSPEC:392-397), and the QTS guide post is "AVAILABLE ON STYLE -01 ONLY" (QTSD:179, 316), so it is also the only stack
  that keeps the guide posts (Section 17).
- **FPGA-up (Section 6.1):** L4 is the "bottom"/inside (facing the carrier). All components — including the MAX10 E144 FPGA (~1.6 mm body height, well within the 5 mm gap) — are specified for L4 unless they exceed the 5 mm mating gap. Test point pads are on L1 (top/external face) for probe accessibility. The 5.00 mm nominal gap (5.05 mm measured) between module L4 and the carrier top surface
  holds the four connector bodies; passive components on L4 sit on the same side as the connectors.

| Level above the carrier top surface | Height | Basis |
| --- | --- | --- |
| Module L4 (bottom of the module) | 5.00 mm | Mated stack (QSPEC:392) |
| Module L1 | 6.60 mm | Plus 1.6 mm nominal board (JLC:20-21; the Encoder Module stack-up is JLC041621, GRS:81-84) |
| Top of the FPGA, E144 | 8.20 mm | Plus 1.60 mm body max (general knowledge, not from a local datasheet; the E144 package drawing is still open, DSM:907) |
| Top of the tallest module part, 10 uF 1206 `CL31B106KBK6PJE` | **8.50 mm** | Plus 1.90 mm (1.60 +0.30; CAP:39, 66) |

- The ferrite (1.10 mm max, FB:34) and the 0402 parts (about 0.55 mm, general knowledge, not from a local datasheet) are
  lower than the 10 uF part and set no limit.
- **Carrier keep-out (rule CR-13):** parts on the carrier under the module outline must be 4.4 mm tall or less: the 5.00 mm
  gap less 0.6 mm for connector and board tolerances (Samtec's stack tolerance is not legible locally; 0.6 mm covers typical
  values; general knowledge, not from a local datasheet). In practice: 0402 to 1206 passives, SOT, SOIC, TSSOP and QFN parts
  are fine; pin headers with jumpers and any part over 4.4 mm are not. Nothing goes under the connector bodies.
- The guide posts and the module's M3 holes need their own clear zones on both boards (Section 17).
- The carrier carries the 4 corner standoffs (OIL:684), 5.00 mm to match the stack; Samtec lists the `XXXX-0515` family for
  -01 with -01 (QSPEC:392). The standoff part is picked with the carrier.
- A TEMPEST shield can (TR:125-128) would sit over the FPGA on L1, above the module, so it needs no taller stack and the
  guide posts stay. (A taller stack, QTS -02 at 8.00 mm, QSPEC:393, would lose the posts, QTSD:179.) Deferred with TEMPEST.

## 17. Alignment Pins, Guide Posts and Connector Tolerances

### 17.1 Current Pairing and Meaning

| Position | Module socket (all retain receiving holes) | Carrier terminal | Guide posts |
| --- | --- | --- | --- |
| J1 TOP | `QSS-025-01-L-D-A-GP-K` | `QTS-025-01-L-D-A-GP-K-TR` | One connector, two posts |
| J2 SIDE-A | `QSS-025-01-L-D-A-GP-K` | `QTS-025-01-L-D-A-K-TR` | None |
| J3 SIDE-B | `QSS-025-01-L-D-A-GP-K` | `QTS-025-01-L-D-A-K-TR` | None |
| J4 BOTTOM | `QSS-025-01-L-D-A-GP-K` | `QTS-025-01-L-D-A-K-TR` | None |

All eight parts retain -A alignment pins, registering each connector to its own PCB.
QTSD:176-179 independently identifies QTS -A alignment pins and -GP guide posts.
QSSD:117-125 and sheet 3 Figure 4 (330-340) independently identifies QSS -A and the -GP receiving-hole
feature. Ordinary non-GP QSS does not include that guide feature. The module therefore retains its
existing full MPN above, not the non-GP QSS alternative. The -TR suffix is packaging only
(QTSD:161-168; QSSD:151-158), not a different interface; the module's existing code is not changed.
Both GP options are documented catalogue options, which says nothing about stock or special ordering.

The library has 1.016 mm -A NPTHs on both halves; the QSS-GP footprint additionally has two
3.683 mm PCB guide-clearance holes. These PCB holes are not the molded receiving-hole dimensions.
Keep their L1 clearance with sockets on module L4; preserve the all-four-socket mechanical envelope.
The centre ground blade and G1-G4 pads are separate from the 50 numbered contacts per connector.

### 17.2 One Guided Connector: Rationale and Unresolved Fit

Entry 27's next-proposal default is J1 only. Its two separated posts assist translation and orientation;
removing the second guided pair reduces redundant guide constraints across the board. The tradeoff
is less far-edge insertion guidance. J1 is a repeatable named datum, not a power-first sequencing feature.
J1 remains TOP in module coordinates and is the right edge in the 90-degree PoC carrier orientation.

Neither guide posts nor -A pins prove all four interfaces will fit. All four contact pairs remain
tolerance-critical. R4's numerical claim that one guide pair was inadequate used an unvalidated
clearance assumption; it is not evidence in R5. No new numerical clearance guarantee replaces it.
QSPEC:298-299 cautions about multiple connectors on one daughtercard; this is a specific accumulated
tolerance/assembly check, not an automatic veto of the PoC arrangement.

The GP figure notes on both halves state otherwise same as Figure 1 (QTSD:315; QSSD:339).
That supports mixed non-GP QTS / GP QSS mating as an inference, not explicit qualification of the
exact pair. Morgan/Samtec must verify that pair and the single-guided four-connector arrangement,
including applicable initial/final alignment limits, before hardware release. No owner calculation is requested.

### 17.3 Assembly Mitigations

1. Use one common CAD datum and coordinate block for all four pairs, preserving Section 18 orientation.
2. Retain all -A holes. Budget peg/hole clearance, connector/contact location, board fabrication,
   placement/reflow and standoff/coplanarity tolerances together; drill registration alone is insufficient.
3. Mate parallel, unpowered, supporting both boards. Do not pivot distant contacts into engagement.
4. Seat all connectors before tightening clearance-fit mounting screws; screws clamp, never force mating.
5. Check first-article seating and accumulated fit when hardware exists. A shared datum and nominal
   5.00 mm stack are layout inputs, not evidence that manufactured assemblies already pass.

No supplier fallback silently restores guides on J2/J3/J4. Sourcing status is in Section 25.

## 18. Contact Mating Check (M-15)

Pad positions were taken from the library footprints (LIB). The module QSS sockets sit on L4 (Section 6.1), so seen from
L1 each socket footprint is the mirror of its L4-side view; the carrier QTS terminals sit on the carrier top, directly under
the module, and are seen as drawn. Every module QSS pad was compared with the carrier QTS pad below it in that same top view.

| Connector | Module QSS on L4, seen from L1 | Odd row on module | Carrier QTS footprint angle (carrier top view) | Contacts n over n | Carrier footprint turned 180 deg instead |
| --- | --- | --- | --- | --- | --- |
| J1 TOP | Mirrored, then turned 180 deg | outer | 0 deg | 50 of 50 | contact n meets contact 51-n (50 of 50) |
| J2 SIDE-A | Mirrored, then turned 90 deg | inner | 270 deg | 50 of 50 | contact n meets contact 51-n (50 of 50) |
| J3 SIDE-B | Mirrored, then turned 90 deg | outer | 270 deg | 50 of 50 | contact n meets contact 51-n (50 of 50) |
| J4 BOTTOM | Mirrored, then turned 180 deg | inner | 0 deg | 50 of 50 | contact n meets contact 51-n (50 of 50) |

- **Result: contact n meets contact n for 200 of 200 contacts**, with the footprint angles above.
- The GP and non-GP footprints have the same numbered pad positions, so the result also holds for carrier J2/J3/J4 (non-GP).
- **The trap:** turning a carrier footprint by 180 deg still fits physically but makes contact n meet contact 51-n. The
  carrier angles in the table are therefore a carrier rule (CR-13).
- Net names and contact numbers on the carrier QTS symbols are the same as on the module QSS symbols (M-15 (a)).
- The owner's rule still holds (OIL:684): the carrier mating footprint is the mirror of module L4 as seen from L4. In the
  module layout the sockets are placed on the bottom layer (flipped); the angles above already include that flip.

## 19. Outline, Mounting and Keying

| Quantity | Value | Basis |
| --- | --- | --- |
| Module outline | 55 x 55 mm | Estimate from the model below |
| Connector envelope used | 33.65 x 8.50 mm | Larger of the QSS-025-GP (31.40 x 8.50) and QTS-025-GP (33.65 x 8.12) library courtyards |
| Courtyard to board edge | 1.0 mm | Assumption |
| J4 inset (keying) | 3.0 mm | Proposal |
| Mounting holes | 4 x M3 at 7.0 mm from each edge (centres at +/-20.5 mm) | GRS Pattern A |
| Hole keep-out radius | 3.25 mm | Assumption |
| FPGA over leads | 22 x 22 mm | Assumption; package drawing not in local sources |
| Smallest courtyard-to-courtyard gap | 1.18 mm | Model result |
| Smallest hole keep-out to courtyard gap | 0.43 mm | Model result |
| FPGA leads to connector courtyard (J1/J2/J3/J4) | 7.0 / 7.0 / 7.0 / 4.0 mm | Model result (fan-out and bypass space) |

- Module stack-up, 4 layers (GRS:81-96 for context): L1 test point pads only (top/external face, probe accessible); L2 GND; L3 3V3_ENIG; L4 QSS
  sockets J1-J4, all components (FPGA ~1.6 mm body, passives, oscillator), signals and GND pour. L4 is the "bottom"/inside (facing the carrier). The MAX10 E144 body height (~1.6 mm) is well within the 5 mm mating gap, so the FPGA and all other components fit on L4 for single-sided assembly by JLCPCB. L4 faces the carrier when the module is fitted (FPGA up, Section 6.1).
- 4 x M3 holes near the corners (GRS:265-276 for context); the carrier holds the standoffs (OIL:684).
- **Keying (M-2 (a)):** J4 is moved 3 mm towards the centre, so the connector set fits in only one rotation even if the
  connector bodies have no polarization:

| J4 inset | Body polarization assumed | Rotations (90/180/270 deg) that map the connector set onto itself | Mis-mate by rotation possible? |
| --- | --- | --- | --- |
| 0 mm | Yes (unconfirmed locally) | None | No |
| 0 mm | No (worst case) | 90, 180, 270 | Yes |
| 3 mm | Yes (unconfirmed locally) | None | No |
| 3 mm | No (worst case) | None | No |

## 20. Carrier Rules

These apply to every carrier that uses the module.

- **CR-1 Supply:** 3V3_ENIG at 3.135 to 3.465 V at the module contacts, monotonic ramp, 10 ms max (DSM:597-600, 625-626).
  Connect all 16 3V3_ENIG contacts.
- **CR-2 GND:** connect every GND contact and the blade tabs of every carrier QTS footprint to the carrier GND plane.
- **CR-3 Levels:** module I/O are 3.3 V LVTTL/LVCMOS (VIL max 0.8 V, VIH min 1.7 V, VIH max 3.6 V; DSM:699-700). DC
  current per pin within 25 mA (absolute maximum, DSM:706).
- **CR-4 Power-up state:** until user mode, every user I/O is weakly pulled up (R_PU 7-34 kohm, DSM:659-674). Carrier
  circuits must be safe with a weak high on every module I/O at power-up.
- **CR-5 Unused pins:** leave unused module contacts NC unless the carrier circuit needs them not to float (Entry 15).
- **CR-6 Clocks:** oscillators are on the carrier and feed a clock contact on J2 or J3 (Entry 16 item 19).
- **CR-7 JTAG:** the carrier owns the JTAG header and the chain order (TDO of one module to TDI of the next). The module
  already has the JTAG pulls, the TDO 22 ohm source termination at its pin and the TCK 68 ohm + 100 pF termination, so the
  carrier adds no pulls and no TDO series resistor (Section 13.1). Two modules
  in one chain put two pulls in parallel (5 kohm, 0.66 mA at 3.3 V), which is fine; that includes one module's TDO
  pull-up with the next module's TDI pull-up. TCK termination: on a bussed TCK only the module at the far end of the TCK
  trace keeps its TCK termination resistor fitted; in a star every module keeps it unless the carrier source-terminates
  each branch (Section 13.2).
- **CR-8 DEV_OE:** if the FPGA design enables DEV_OE, the carrier drives J1-29 high when outputs may be enabled (production:
  when the CM5 is stably powered, OIL:730). If the design does not enable it, J1-29 is a user I/O with a 10 kohm pull-down
  on the module.
- **CR-9 DEV_CLRn:** the carrier pulls J1-34 low to reset; the module pull-up holds it inactive.
- **CR-10 Configuration pins:** nCONFIG, nSTATUS and CONF_DONE are not on the connectors (Entry 20, OIL:777, 804-805); they
  are pulled up on the module and reached only by L1 test pads. The carrier has no access to them: it reloads the FPGA
  through JTAG or a power cycle and resets the design with DEV_CLRn (CR-9). J1-21 and J1-23 are 3V3_ENIG and J1-27 is GND.
- **CR-11 ID and I2C:** the carrier straps the ID pins and fits any I2C pull-ups (Entry 16; Item 46).
- **CR-12 Mating:** fit or remove the module only with the carrier unpowered (no hot-plug data is local).
- **CR-13 Mechanics:** retain -A on every connector. The PoC/default carrier uses
  `QTS-025-01-L-D-A-GP-K-TR` on J1 only and `QTS-025-01-L-D-A-K-TR` on J2/J3/J4.
  Other carriers may choose guided positions because all module sockets retain -GP, subject to
  exact mating and multi-connector qualification. Preserve Section 18 angles and the common datum.
  Mate parallel and unpowered; screws must not force engagement. Four nominal 5.00 mm corner
  standoffs; the provisional 4.4 mm under-module component envelope still needs tolerance closure.

## 21. Use on the LED PoC Carrier

The current demand is PoC R8 Section 6: 22 USM and 88 HID functional user I/O, from 90 per module
with DEV_CLRn and DEV_OE dedicated. Parallel contacts under each key share one input; the raw/conditioned
selector also uses that same input. Probes consume no GPIO, so the existing allocation is preserved.
The historical R5/R6 references in the allocation arithmetic below are its provenance, not additional demands.

- **Baseline (M-13, OIL:730):** DEV_CLRn (J1-34) and DEV_OE (J1-29) are wired on the PoC, per CR-9 and CR-8, so they are
  not spare. The PoC baseline is therefore 90 general-purpose user I/O per module (R5:572-574; R6:786-790).
- **USM stand-in:** 22 user I/O are used (R5:591; R6:815), plus DEV_CLRn and DEV_OE (R6:817), and 8 debug pads come from
  the spares (R5:592). The rest are NC (CR-5).
- **Shared HID:** the page 1 view turned 90 deg clockwise (Entry 16 item 26; Entry 21, OIL:821, 831-832): J1 faces right
  towards the power and JTAG strip and the board power input, J2 faces up (Output-facing), J3 faces down (Input-facing) and
  J4 faces left (Input overflow). Drawing page 4, panel B.

| HID group | Demand (Round 5) | Source |
| --- | --- | --- |
| Input | 74 | R5:598-607 |
| Output | 10 (the lens expander I2C replaces direct lens selects) | R5:608-611 |
| Support | 4: ID0-ID2 (3) and the clock option (1) | R5:612-613 |
| DEV_CLRn and DEV_OE | 2, wired per CR-8 and CR-9 | M-13 (OIL:730) |
| Total | 90 of 92: 2 spare (the baseline) | R5:614 ("2 spare if 90"); R6:840-842 |

| Module connector (HID view) | User I/O | Input | Output | Support | DEV_CLRn, DEV_OE | Spare |
| --- | --- | --- | --- | --- | --- | --- |
| J3 SIDE-B (down, Input-facing) | 27 | 27 | 0 | 0 | 0 | 0 |
| J4 BOTTOM (left, Input overflow) | 25 | 25 | 0 | 0 | 0 | 0 |
| J2 SIDE-A (up, Output-facing) | 23 | 12 | 10 | 1 (clock option) | 0 | 0 |
| J1 TOP (right, power and JTAG side) | 17 | 10 | 0 | 3 (ID0-ID2) | 2 (J1-29, J1-34) | 2 |
| **Total** | **92** | **74** | **10** | **4** | **2** | **2** |

- Demand: Input 74 + Output 10 + Support 4 = 88 (R5:614). Add DEV_CLRn and DEV_OE: 88 + 2 = 90. Spare: 92 - 90 = 2.
- Supply: 27 + 25 + 23 + 17 = 92 user I/O.
- J2: 23 - Output 10 - clock option 1 = 12 contacts left for Input. Input 74 = J3 27 + J4 25 + 22 overflow, and the
  overflow is those 12 Output-facing J2 contacts (M-7 (c), OIL:724) plus 10 J1 contacts. J1: 17 - Input 10 - ID0-ID2 3 -
  DEV_CLRn and DEV_OE 2 = 2 spare. R5:616-617 names only the bottom and Output-facing connectors, but J1 is the only other
  source of user I/O, so the 10 are needed for the 74 to fit.
- **The 2 spares are on J1.** Recommended: J1-40 (ID3, not strapped on the PoC; the Round 6 `DBG_H0`, R6:842) and J1-22
  (CRC_ERROR), so the error-detection output can reach a debug pad if a later build enables it. The spares go to debug pads
  (R5:617).
- **Clock option:** clock inputs use the contacts nearest the FPGA clock pins (R5:578, M-12), that is, a clock-capable contact
  (Section 15). Recommended: J2 CLK0 or CLK1 (positions 20-21), on the Output-facing edge, so J3 keeps all 27 contacts for
  Input. Using J3 CLK2 or CLK3 instead gives J2 Input 13 and J3 Input 26; the totals and the J1 column do not change.
- ID0-ID2 are each strapped to 3V3 or GND by a header (Item 46 (b), OIL:709).
- `ENC_ACTIVE_N` and every other PoC signal are carrier net names mapped to module user I/O on the carrier; the module stays
  role-agnostic.
- The PoC has nothing to wire for the configuration pins: there are no configuration contacts (CR-10).
- **PoC Round 8:** TCK 68 ohm + 100 pF and TDO 22 ohm fitted on both modules; VCCA ferrite
  fitted and mutually exclusive bypass DNF; guided carrier J1 only, J2/J3/J4 non-GP.
  These changes do not alter any contact map or consume either HID spare.

## 22. TEMPEST

TEMPEST review pending (Quinn). The owner deferred T-1 to T-9 until the other items are finished (OIL:735). Facts to carry
forward:

- Retained in R5: GND blade and GND pattern on every connector; 3V3_ENIG interleaved with GND (TR:75); a 3V3_ENIG feed on
  every package side (TR:97); the VCCA filter (TR:63-65); every clock contact GND-flanked; no clock generated on the module.
- **Departure from Quinn's grouping (TR:88-98):** Quinn proposed one group per package side, the top connector for power
  and management only (TR:92), and no two groups on one connector (TR:95). This proposal exposes all usable pins (owner item 24), so
  J1 carries 17 side-T user I/O plus the side-L JTAG pins, and J2 carries 3 side-T pins (135, 140, 141) beside side-L
  pins. Making those 3 contacts GND would cost 3 user I/O (92 to 89). To be revisited with TEMPEST.
- Not implemented in R5: series resistor positions on every I/O (TR:83-87), the Tier 1 series position at the power entry (TR:67-70)
  and the shield can (TR:125-128). With the FPGA up, the can sits over the FPGA on L1 and needs no stack change, so the
  guide posts stay (Section 16).

## 23. Drawing

| File | Content |
| --- | --- |
| `module-pinout-r5.drawio` | Source drawing, 4 pages, cloned from R4; module geometry/contact maps unchanged, current round/carrier/VCCA annotations updated |
| `module-pinout-r5-p1.png` | Page 1: module top view (FPGA side, L1; J1-J4 on L4, contact-1 markers as seen from the top), connector summaries, legend and notes |
| `module-pinout-r5-p2.png` | Page 2: J1 TOP and J2 SIDE-A contact maps (J1 without configuration contacts) |
| `module-pinout-r5-p3.png` | Page 3: J3 SIDE-B and J4 BOTTOM contact maps |
| `module-pinout-r5-p4.png` | Page 4: panel A = the page 1 module top view (pin-1 dot top-left); panel B = the same view turned 90 deg clockwise, as fitted to the PoC shared HID (pin-1 dot top-right) |

## 24. Deferred Production Fold-In

No production changes are made. The PoC README close-out register retains:

- Cypher R50's 22-versus-220-ohm value/description discrepancy (BOM:178, CDS:58, 92, 556, 593-594).
  Its production net is not the module's TDO hop. Do not select a larger replacement because an old
  drawing used 0603: no PoC board exists. The confirmed 22 ohm 0402 source in Section 25 is available
  for later engineering consideration, not an automatic production substitution.
- BOM:175's ERJ thick-film description correction; all owner supplier PNs remain intentional.
- Power_Module C23 timing-versus-LDO-capacitor role conflict, reported in owner Entry 23.
- RFC 4648 + and / correction, separate later DEC; existing DEC records remain untouched.

The forthcoming keyboard-tool file is a later production layout input, not a module dependency.

## 25. Sourcing Status (Requirements Register, Not a BOM)

| Part / requirement | Status | Owner-confirmed supplier codes / next action |
| --- | --- | --- |
| `SIT1602AI-22-33E-10.000000D`, 10 MHz MEMS XO | Confirmed by owner, Entry 51; 3.2 x 2.5 x 0.75 mm, OE, 3.3 V, +/-25 ppm | DigiKey `1473-SIT1602AI-22-33E-10.000000-ND`; Mouser `listed by MPN`; JLCPCB `C1180334`. **No existing KiCad symbol, footprint or 3D model** — custom library entry required from datasheet. See engineering work note below. |
| `ERJ-2RKF22R0X`, 22 ohm 1% 0402 TDO | Confirmed, Entry 24; fitted on module | DigiKey `P22.0LCT-ND`; Mouser `667-ERJ-2RKF22R0X`; JLCPCB `C413049` |
| `ERJ-2RKF68R0X`, 68 ohm 1% 0402 TCK | Confirmed, Entry 26; fitted on module | DigiKey `P68.0LCT-ND`; Mouser `667-ERJ-2RKF68R0X`; JLCPCB `C413060` |
| `QSS-025-01-L-D-A-GP-K`, four/module | Existing BOM:164; retained exactly | No new owner sourcing question |
| `QTS-025-01-L-D-A-GP-K-TR`, one/carrier module site at J1 | Existing BOM:248; retained exactly | No new owner sourcing question |
| `QTS-025-01-L-D-A-K-TR`, three/carrier module site | Owner-proposed non-GP code; supplier confirmation pending | O5-1: 0.635 mm, 25 positions/row, double row, -01, -L, -A, -K, -TR; exact mixed-option mating pending verification by Morgan/Samtec |
| Nominal 5.00 mm standoffs / M3 fixing set | Unchosen; carrier mechanical hardware | Shared sourcing register SRC-10; thread/length/tolerance and clearances derived before purchase |

Smallest fit-for-purpose new parts; larger working access only for parts intentionally hand-swapped.
Existing owner-controlled MPNs are not substituted by a size sweep. Supplier confirmations above are
accepted owner data, not independently checked listings.

The complete cross-package sourcing requirements are maintained in
[PoC README](../keyboard-led-poc-discussion/README.md#sourcing-requirements-not-a-bom).
It separates required selections, optional technologies, confirmed parts and engineering/vendor checks.
