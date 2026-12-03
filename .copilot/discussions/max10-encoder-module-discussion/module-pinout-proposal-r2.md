# MAX10 Encoder_Module - Pinout Proposal R2

**Status:** Proposal only, nothing approved. Round 2, for owner review.

**Device:** `10M04SCE144I7G` (MAX 10, 10M04 SC, E144 package).

**Pin source:** [10M04SCE144I7G datasheet](../max-10-fpga-details/10M04SCE144I7G-datasheet.md) (144-row pin table, 0 mismatches
between the xlsx and the pin PDF).

**Owner input applied:** [owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entry 19 (lines 652-761), on
top of Entries 15-17. Entry 21 (lines 810-834: drawing page 4 and FPGA-up mounting) is applied in place in this file and
the drawing. The R1 files (`module-pinout-proposal-r1.md`, `open-questions-r1.md`, `module-pinout-r1.drawio` and its
PNG pages) are unchanged and stay as the record.

**How to read this round:** every point below is a decision with its reasons, and it will be used unless the owner objects.
Only one choice is still open; it is in [open-questions-r2.md](open-questions-r2.md) with a recommended default.

**Citations:** `alias:line` for repository files (aliases in Section 3). "(general knowledge, not from a local datasheet)"
marks facts that have no local source.

## 1. Changes Since R1

| Topic | R1 | R2 | Owner input (OIL line) |
| --- | --- | --- | --- |
| Connector gender | Module QTS terminals, carrier QSS sockets | Module: 4 x QSS sockets with guide-post holes. Carrier: QTS terminals, posts on J1 and J4 | M-11 (728) |
| JTAG on J1 | TCK isolated; TMS, TDI and TDO next to each other | TCK J1-3, TMS J1-6, TDI J1-15, TDO J1-18: each G-S-G in its row with GND across the blade; TMS not next to TDI; TCK/TMS 3.81 mm or more from TDI/TDO | Module diagrams (685) |
| ID pins | Suggested in the text only | ID0-ID3 labelled on J1-48, 46, 42, 40, beside SCL-capable J1-45 and SDA-capable J1-47 | Module diagrams (685), Item 46 (709) |
| Spare contacts | 24 RSVD | 0 RSVD: 15 added GND and 14 x 3V3_ENIG spread over all four connectors | M-3 (720), M-8 (725) |
| Clocks | Topmost positions of J2 and J3 | The contacts nearest the package clock pins (largest offset 1.02 mm), each GND-flanked | M-12 (729) |
| JTAG pulls | TCK direction open | TMS and TDI 10 kohm pull-up, TCK 10 kohm pull-down, TDO no pull plus a series 0 ohm | #21 (680), M-6 (723) |
| Configuration pins | Pull-ups; link fit open | 10 kohm pull-ups, L1 test pads, 0 ohm links to J1 fitted | #18 (684), M-4 (721) |
| JTAGEN, CONFIG_SEL | Strap footprints, level open | JTAGEN pulled up, CONFIG_SEL pulled down, both fixed on the module | M-5 (722) |
| DEV_CLRn, DEV_OE, CRC_ERROR | Plain user I/O | DEV_CLRn 10 kohm pull-up (reset); DEV_OE 10 kohm pull-down (carrier drives it high); CRC_ERROR stays plain user I/O | M-13 (730) |
| VCCA | Ferrite | Ferrite fitted, with a parallel 0 ohm footprint (not fitted) so direct connection can be tested | M-17 (734) |
| LED | Optional CONF_DONE LED | None | M-9 (726), #21 (680) |
| Bulk capacitors | 5 x 10 uF at J1 | 5 x 10 uF: 2 at J1 and 1 at each of J2, J3 and J4 | M-8 (725) |
| Test pads | None | L1 test pads for supplies, JTAG and configuration, reachable with the module fitted | Module diagrams (685) |
| Mounting face | Parts-side down (clarifications-r3 item 22 (a)) | FPGA side up: FPGA and passives on L1, QSS sockets on L4 facing the carrier (Section 6.1) | Entry 21 (820-822, 828-830) |
| Stack height | Asked | Calculated: 5.00 mm with only the connector bodies in the gap; carrier parts under the module 4.4 mm max; tallest module part 8.50 mm above the carrier | M-10 (727) |
| Page 4 pin-1 dot | Drawn top-left in both panels | Panel A is page 1 unchanged: dot top-left. Panel B is panel A turned 90 deg clockwise: dot top-right. No mirror (FPGA-up) | Entry 21 (820-821) |
| User I/O | 92 | **92 (unchanged)** | - |

## 2. Closures

| Item | Owner answer | Closed as |
| --- | --- | --- |
| R3-28 Other packages | OIL:717 | Closed. Only the 10M04SC E144 is designed for; no other package data is requested |
| R3-30 MAX10 documents (Item 30) | OIL:711 | Closed. No further documents are requested; "OBL" has no meaning. Facts without a local source are labelled general knowledge |
| M-1 Connector count | OIL:718 | Closed. Four connectors; guide posts on two parallel connectors set the tolerances (Section 17) |
| M-2 Keying | (a), OIL:719 | Closed. J4 inset 3 mm (Section 19) |
| M-4 Configuration links | (a), OIL:721 | Closed. Links fitted; the mutually exclusive pairs are listed in Section 14.5 |
| M-5 JTAGEN and CONFIG_SEL | OIL:722 | Closed. Fixed on the module, not exposed (Section 14.3) |
| M-7 HID shortfall | (c), OIL:724 | Closed. Output-facing pins may be used on the PoC (Section 21) |
| M-9 LED | (a), OIL:726 | Closed. No LED on the module |
| M-14 Package pin-1 corner | (a), OIL:731 | Closed. Inferred package sides used (DSM:483-486) |
| M-15 Contact mapping | (a), OIL:732 | Closed after the re-check: contact n over contact n for 200 of 200 contacts (Section 18) |
| M-16 GND-bar wording | OIL:733 | Closed as directed. Contacts 25 and 26 are GND, as in the existing repo maps |
| #21 Bias parts | OIL:680 | Closed. JTAG pulls on the module (Section 13); no LED |
| Page 4 pin-1 dot (Entry 21) | OIL:820-821 | Closed. Panel A matches page 1 (dot top-left); panel B is panel A turned 90 deg clockwise (dot top-right); FPGA-up mounting, no mirror (Section 6) |

Resolved with facts in this file (not asked again): M-3 and M-8 (Section 11), M-6 (Section 13), M-10 (Section 16), M-11
(Section 17), M-12 (Section 15), M-13 and #18 (Section 14), M-17 (Section 10), and the diagram notes (Sections 6 and 7).
TEMPEST items T-1 to T-9 are deferred by the owner (OIL:735; Section 22).

## 3. Sources

| Alias | File | Used for |
| --- | --- | --- |
| OIL | `.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md` | Owner requirements (Entry 19: lines 652-761; Entry 21: lines 810-834) |
| DSM | `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md` | Every pin number, bank, side and function; every MAX 10 electrical value |
| TR | `.copilot/discussions/max10-encoder-module-discussion/tempest-readiness-r1.md` | Quinn's TEMPEST options (power/GND contacts, groups, clocks) |
| BOM | `design/Electronics/Consolidated_BOM.md` | Existing MPNs named below (no new rows) |
| QSPEC | `design/Datasheets/Samtec-qss-qts-product-specification.md` | Pitch (126), current rating (138), multiple connectors (298-299), stack heights and standoffs (385-397) |
| QTSD | `design/Datasheets/Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md` | QTS lead style (131), -GP option (178-179, 295, 313-316) |
| QSSD | `design/Datasheets/Samtec-qss-xxx-xx-xxx-d-xxx-x-xx-mkt-datasheet.md` | QSS lead style (114), -GP option (123-125, 157-158, 330, 337-340) |
| HSC | `design/Datasheets/Samtec-hsc-report_qts-qss-05mm.md` | GSG and GSSG patterns with the blade grounded (501-545) |
| CAP | `design/Datasheets/Samsung-CL31B106KBK6PJ-datasheet.md` | 10 uF 1206 height (39, 66) |
| FB | `design/Datasheets/TE-DS_1773178-3_A3-datasheet.md` | BMC-Q2AY0600M ratings (23-25) and height (34) |
| SOUT | `design/Electronics/Stack-Output/Design_Spec.md` | Repo JTAG pull convention, DR-SOUT-05 (60) |
| JLC | `design/Production/JLCPCB_Manufacturing.md` | 1.6 mm nominal board thickness (20-21) |
| LIB | `src/Electronics/Library/SamacSys_Parts.pretty/` | Footprints `SAMTEC_QSS-025-01-L-D-A-GP`, `SAMTEC_QSS-025-X-X-D-A`, `SAMTEC_QTS-025-01-X-D-A-GP`, `SAMTEC_QTS-025-01-L-D-A` |
| - | `design/Electronics/Cypher/Board_Layout.md`, `design/Electronics/Cypher-Input/Design_Spec.md` | HID board ID straps (`BOARD_ROLE_ID`) |
| GRS | `design/Standards/Global_Routing_Spec.md` | Context only: stack-up (81-96), single-sided assembly (95), Pattern A holes (265-276) |

## 4. Summary of the Proposal

| Topic | Proposal |
| --- | --- |
| Connector family | Samtec Q Strip, 0.635 mm pitch (QSPEC:126), centre GND blade |
| Connectors | 4 x 50 contacts (25 positions per row): J1 TOP, J2 SIDE-A, J3 SIDE-B, J4 BOTTOM |
| Parts (existing BOM) | Module: 4 x `QSS-025-01-L-D-A-GP-K` (BOM:164), guide-post holes. Carrier J1 and J4: `QTS-025-01-L-D-A-GP-K-TR` (BOM:248), guide posts. Carrier J2 and J3: Item M2-1. Stack height 5.00 mm |
| GND pattern | GND at positions 1, 4, 7, ..., 25 in both rows (18 per connector) plus the blade; at most 2 non-GND contacts between GND contacts in every row |
| **User I/O exposed** | **92** (12 clock-capable), plus 4 JTAG and 3 configuration contacts: 99 of the 101 FPGA signal pins. 90 stay general-purpose when the DEV_CLRn and DEV_OE functions are used |
| Not exposed | JTAGEN (15) and CONFIG_SEL (126): fixed by resistors on the module |
| Power and GND contacts | 14 x 3V3_ENIG (on all four connectors) and 87 GND contacts; 0 RSVD |
| J1 TOP | JTAG (each G-S-G), 4 x 3V3_ENIG, nCONFIG / nSTATUS / CONF_DONE through fitted 0 ohm links, 17 user I/O including ID0-ID3 and SCL-/SDA-capable labels |
| Clocks | J2 positions 20-24 (CLK0, CLK1, PLL_L_CLKOUT) and J3 positions 8-9 and 14-15 (DPCLK2/3, CLK2, CLK3), next to the package clock pins |
| Module passives | JTAG and configuration pulls, VCCA ferrite (0 ohm alternative), 29 x 100 nF, 6 x 10 uF, L1 test pads; nothing else |
| Outline | About 55 x 55 mm, 4 x M3 corner holes; mounted FPGA side up with J1-J4 on L4 (Section 6.1); the carrier holds the standoffs |
| Checks | 144 of 144 pins accounted for; all GND-pattern, JTAG, clock and mating checks pass (Section 8) |

## 5. Connector Family, Blade and Gender

- Samtec QSS/QTS, 0.635 mm pitch (QSPEC:126), 1.3 A per contact (QSPEC:138). A -025 part has 25 positions per row and 50
  contacts: position n has odd contact 2n-1 in one row and even contact 2n in the other.
- The centre GND blade is soldered through its own footprint tabs and is tied to GND on both boards. Contacts 25 and 26
  (position 13) are GND, as in the existing repo maps (M-16 closed, OIL:733).
- Pattern: positions 1, 4, 7, 10, 13, 16, 19, 22 and 25 are GND in both rows. Each row then reads G S S G S S G ... G, the
  GSSG pattern Samtec characterised with the blade grounded (HSC:501-545). Single signals that need shielding (JTAG, odd
  clocks, unpaired I/O) get an added GND in their segment (G S G).
- **Gender (M-11):** the owner wants posts on the carrier and holes in the module (OIL:728). In Samtec's -GP option the QTS
  terminal carries the posts (QTSD:178-179, 313-316) and the QSS socket has the matching 3.556 mm through-holes
  (QSSD:123-125, 330). R2 therefore swaps R1's genders: the module carries 4 identical QSS sockets and the carrier
  carries QTS terminals (Section 17). Both MPNs already exist in the BOM; no MPN changes.

## 6. Views, Orientation and Naming

- **View:** all maps use the module top view, looking down on L1 (FPGA side). The module mounts FPGA side up (Section 6.1):
  the four QSS sockets are on L4, facing the carrier, and are drawn as seen from L1 through the board, which is the mirror
  of their L4-side view. The carrier QTS terminals sit directly under this view, so no drawing is mirrored.
- **Package orientation (M-14 (a)):** sides inferred from the pair names (DSM:483-486): L = pins 1-36, B = 37-72,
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
  `JTAG_TDO`; `CFG_nCONFIG`, `CFG_nSTATUS`, `CFG_CONF_DONE`; `3V3_ENIG`; `GND`. `VCCA_FILT` is internal to the module. ID0-ID3
  and SCL-/SDA-capable are labels on the drawing and in the maps only; the nets keep their `IO_B7_<pin>` and `IO_B8_<pin>`
  names.

### 6.1 Mounting Orientation

- **Default: FPGA side up** (Entry 21): page 4 is page 1 turned 90 deg clockwise (OIL:820-821), which is the physical view
  only if the FPGA faces up (OIL:828-830). The owner may reverse it. R1 used parts-side down (clarifications-r3 item 22 (a)).
- **Alternative:** parts-side down (FPGA, passives and sockets all on L1, facing the carrier), with page 4 drawn mirrored.
- **Assembly:** FPGA-up is two-sided (QSS on L4) and needs a via per connector signal; parts-side down is single-sided (GRS:95).
- **FPGA:** FPGA-up has the E144 in open air with its marking visible; parts-side down puts it in the gap, facing the carrier.
- **Probing:** FPGA-up keeps the L1 test pads and the FPGA leads reachable with the module fitted.
- **Stack:** 5.00 mm either way; carrier parts under the module 4.4 mm max (2.5 mm parts-side down); tallest module part
  8.50 mm above the carrier (module top 6.60 mm parts-side down) (Section 16).

## 7. Connector Maps

Function columns show the label or optional function, then the pair name from the datasheet pin table. "GND position" is a
GND contact of the pattern; "GND (...)" is an added GND with its reason.

### 7.1 J1 TOP

JTAG at the left end, 3V3_ENIG between the two JTAG pairs, configuration in the middle, then 17 user I/O from banks 8 and 7
with the ID and I2C-capable labels at the right end.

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
| 11 | 21 | CFG_nSTATUS | 136 | nSTATUS; DIFFIO_RX_T24p | 22 | IO_B8_134 | 134 | CRC_ERROR; DIFFIO_RX_T22n |
| 12 | 23 | CFG_CONF_DONE | 138 | CONF_DONE; DIFFIO_RX_T24n | 24 | IO_B8_132 | 132 | DIFFIO_RX_T22p |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | CFG_nCONFIG | 129 | nCONFIG | 28 | IO_B8_131 | 131 | DIFFIO_RX_T20n |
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
| 3V3_ENIG | J1-9, J1-10, J1-11, J1-12 |
| ID labels | ID0 J1-48 (pin 112), ID1 J1-46 (113), ID2 J1-42 (114), ID3 J1-40 (123) |
| I2C-capable labels | SCL-capable J1-45 (pin 111), SDA-capable J1-47 (pin 110) |
| Configuration (fitted 0 ohm links) | nCONFIG J1-27, nSTATUS J1-21, CONF_DONE J1-23 |
| Optional functions on user I/O | DEV_CLRn J1-34, DEV_OE J1-29, CRC_ERROR J1-22 |
| GND | 22 contacts: positions 1, 4, ..., 25 in both rows plus 4 added JTAG shields |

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
- **ID labels:** the HID boards use four role-ID strap bits, `BOARD_ROLE_ID[3:0]` (`design/Electronics/Cypher-Input/Design_Spec.md:24`,
  `:31`; `design/Electronics/Cypher/Board_Layout.md:147`, `:169-177`). The module therefore labels four pins ID0-ID3 in the
  same bit order (ID0 = bit 0). The owner's firmware test uses 3 pins (Item 46 (b), OIL:709): on the PoC carrier ID0-ID2
  are each strapped to 3V3 or GND by a header; ID3 is the carrier's choice.
- **Why these pins:** 112, 113, 114 and 123 have no differential function (DSM:440), so using them as single straps
  breaks no pair. Pins 112 and 123 are VREF pins; that does not matter for a static strap.
- **SCL-/SDA-capable:** pins 111 and 110 are the pair the 10M04SA reference board uses for I2C (DSM:793). The SC device has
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

| Connector | GND (pattern) | GND (added) | 3V3_ENIG | JTAG | Configuration | User I/O | Of which clock-capable | RSVD | Total |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| J1 TOP | 18 | 4 | 4 | 4 | 3 | 17 | 0 | 0 | 50 |
| J2 SIDE-A | 18 | 5 | 4 | 0 | 0 | 23 | 6 | 0 | 50 |
| J3 SIDE-B | 18 | 3 | 2 | 0 | 0 | 27 | 6 | 0 | 50 |
| J4 BOTTOM | 18 | 3 | 4 | 0 | 0 | 25 | 0 | 0 | 50 |
| Total | 72 | 15 | 14 | 4 | 3 | **92** | 12 | 0 | 200 |

The checks below were run programmatically against the datasheet pin table (re-parsed and compared with the xlsx extract)
for every row of contacts on all four connectors.

| Check | Scope | Result |
| --- | --- | --- |
| Datasheet pin table rows | 144 rows, pins 1-144 | 144 rows; 0 mismatches against the xlsx extract |
| Every package pin accounted for once | 144 pins | 144 pins; 0 unaccounted; Pass |
| FPGA pins on connectors | No pin on two contacts | 99 pins, each on one contact; Pass |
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
| RSVD contacts | 0 expected | 0; Pass |
| Module QSS contact n over carrier QTS contact n | 4 connectors x 50 contacts | 200 of 200; Pass |
| GP and non-GP footprints share the numbered pad positions | QSS and QTS | Pass |
| Pins taken from the package side facing their connector | All exposed pins | 7 exceptions: 16 (L side) on J1, 18 (L side) on J1, 19 (L side) on J1, 20 (L side) on J1, 135 (T side) on J2, 140 (T side) on J2, 141 (T side) on J2 |

- **User I/O total: 92**, the same as R1, so the PoC Round 5 budget (92) still holds. 90 remain general-purpose when the
  DEV_CLRn and DEV_OE functions are enabled; CRC_ERROR stays user I/O (Section 14.4).
- The 92 excludes the JTAG pins, JTAGEN, nCONFIG, nSTATUS, CONF_DONE and CONFIG_SEL, matching the conservative planning
  figure (DSM:445-458).
- The 3 pairs that include a JTAG or configuration pin (TMS/TCK, TDI/TDO, nSTATUS/CONF_DONE) are not user I/O pairs. The
  other 38 pairs each sit in one 2-contact segment.
- The 7 side exceptions are listed in Section 6 and in Section 22 (TEMPEST note).

## 9. Disposition of All 144 Package Pins

| Disposition | Pins |
| --- | --- |
| Exposed user I/O | 80 |
| Exposed user I/O (clock-capable) | 12 |
| Exposed JTAG | 4 |
| Exposed via fitted 0 ohm link (configuration) | 3 |
| Local strap, not exposed | 2 |
| Power | 22 |
| Power (filtered) | 7 |
| Ground | 14 |
| Total | 144 |

The exposed pad is not a numbered pin. It is GND (DSM:230-236) and connects to the module GND plane through a via array.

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
| 129 | Input_only | 8 | T | nCONFIG | Exposed via fitted 0 ohm link (configuration) | CFG_nCONFIG | J1-27 |
| 130 | IO | 8 | T | DIFFIO_RX_T20p | Exposed user I/O | IO_B8_130 | J1-30 |
| 131 | IO | 8 | T | DIFFIO_RX_T20n | Exposed user I/O | IO_B8_131 | J1-28 |
| 132 | IO | 8 | T | DIFFIO_RX_T22p | Exposed user I/O | IO_B8_132 | J1-24 |
| 133 | GND | - | T | - | Ground | GND | - |
| 134 | IO | 8 | T | CRC_ERROR; DIFFIO_RX_T22n | Exposed user I/O | IO_B8_134 | J1-22 |
| 135 | IO | 8 | T | - | Exposed user I/O | IO_B8_135 | J2-4 |
| 136 | IO | 8 | T | nSTATUS; DIFFIO_RX_T24p | Exposed via fitted 0 ohm link (configuration) | CFG_nSTATUS | J1-21 |
| 137 | GND | - | T | - | Ground | GND | - |
| 138 | IO | 8 | T | CONF_DONE; DIFFIO_RX_T24n | Exposed via fitted 0 ohm link (configuration) | CFG_CONF_DONE | J1-23 |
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
| J1 TOP | 9, 10, 11, 12 | 4 (JTAG shield), 5 (JTAG shield), 16 (JTAG shield), 17 (JTAG shield) |
| J2 SIDE-A | 21, 22, 23, 24 | 6 (I/O flank), 29 (I/O flank), 36 (I/O flank), 46 (clock flank), 48 (clock flank) |
| J3 SIDE-B | 4, 6 | 15 (clock flank), 17 (clock flank), 24 (I/O flank) |
| J4 BOTTOM | 34, 36, 46, 48 | 18 (I/O flank), 24 (I/O flank), 42 (I/O flank) |

- One input: 3V3_ENIG at 3.135 to 3.465 V for VCC_ONE, VCCA and VCCIO (DSM:541-544). All 12 VCCIO pins (banks 1A, 1B, 2,
  3, 4, 5, 6, 7 and 8) and all 10 VCC_ONE pins connect straight to 3V3_ENIG (Entry 17 item 20).
- Single rail, so all supplies ramp together. The ramp must be monotonic with no plateaus, 10 ms max (DSM:569-570).
- 14 contacts x 1.3 A (QSPEC:138) = 18.2 A rating, far above the module's need. The extra contacts lower the supply
  inductance and feed every package side from its own edge (Section 11).

### 10.2 Where the VCCA Filter Comes From (M-17)

The owner asked which guidelines, and what is being attempted (OIL:734).

- The requirement is in the Intel family datasheet itself: "VCCA must be connected to VCC_ONE through a filter."
  (DSM:316; family datasheet p. 6-7, Table 6 note 1).
- VCCA supplies the PLL regulator and the ADC block (DSM:513). The 10M04SC has no ADC (DSM:54, 64), so on this part the
  filter keeps switching noise from the shared 3.3 V rail out of the PLLs.
- R1's "guidelines" meant the Intel MAX 10 Pin Connection Guidelines, which give recommended filter values. They are not in
  the repo, and the owner has said no further documents are needed (OIL:711), so the values below come from the reference
  board and the BOM.
- The 10M04SA reference board uses a 600 ohm / 0.5 A ferrite and 6 x 0.1 uF on VCCA (DSM:787-789). Quinn lists the same
  filter as required (TR:63-65).
- It is a ferrite bead and capacitors, not a new circuit: everything else on the module is bulk and bypass capacitors, as
  the owner expects.

| Option | Parts | For | Against |
| --- | --- | --- | --- |
| (a) Ferrite filter | `BMC-Q2AY0600M` (BOM:59; 600 ohm at 100 MHz, 0.100 ohm DCR max, 2 A, 0805; FB:23-25) or `HI1206P121R-10` (BOM:170; 120 ohm at 100 MHz, 4.0 A, 1206); 7 x 100 nF plus 1 x 10 uF after it | Meets the datasheet note; matches the reference board | One part more than (c) |
| (b) Ferrite or 0 ohm | Footprints for both, only one fitted | As (a), and direct connection can be tested on the same board | One extra 0402 footprint |
| (c) Direct connection | VCCA on 3V3_ENIG with bypass capacitors only | Simplest; what the owner expected | Ignores the datasheet note; PLL jitter risk if the PLLs are used (general knowledge, not from a local datasheet) |

**Decision: (b), ferrite fitted.** The BOM has no 0805 0 ohm part (the only 0 ohm part is the 0402 `ERJ-2GE0R00X`,
BOM:242), so (b) is built as two parallel footprints across the same two nets: the 0805 ferrite `BMC-Q2AY0600M` (fitted)
and a 0402 `ERJ-2GE0R00X` (not fitted). Fit exactly one; they are a mutually exclusive pair. The 600 ohm part is chosen over
the 120 ohm part for its higher impedance; its 2 A rating and 0.1 ohm DCR are far beyond VCCA's small load (VCCA current is
not in local sources).

### 10.3 Bypass and Bulk

| Item | Proposal | Basis |
| --- | --- | --- |
| Pin bypass, 3V3_ENIG | 22 x 100 nF 0402 `CL05B104KB5NNNC` (BOM:45), one at each VCC_ONE and VCCIO pin | Reference board: 22 x 0.1 uF on 3V3 (DSM:789) |
| Pin bypass, VCCA_FILT | 7 x 100 nF 0402, one at each VCCA pin, plus 1 x 10 uF 1206 after the ferrite | Reference board: 6 x 0.1 uF on its 6 VCCA pins (DSM:789); the SC has 7 VCCA pins (DSM:315) |
| Bulk | 5 x 10 uF X7R 1206 `CL31B106KBK6PJE` (BOM:109): 2 at J1 and 1 at each of J2, J3 and J4 | Every edge now feeds 3V3_ENIG, so each feed gets its own reservoir |
| Exposed pad | GND, via array to L2 | DSM:230-236 |

- Bulk damping (#4, OIL:682, tantalum) is answered in PoC Round 5 at the carrier power entry, where the long supply path
  is. The module keeps ceramics only: its rail is short and fed from the carrier.

## 11. Spare Contacts (M-3, M-8)

R1 left 24 RSVD contacts. The owner dislikes unused pins and, as a last resort, prefers 3V3 or GND, possibly 3V3 for power
along several edges (OIL:720); he is happy with 4 x 3V3 but asked for options informed by Quinn's report (OIL:725).

| Option | Facts | For | Against |
| --- | --- | --- | --- |
| (A) All GND | Samtec characterised GSG and GSSG with the blade grounded (HSC:501-545) | Best return paths and isolation | Power stays on J1 only, one edge |
| (B) All 3V3_ENIG | 1.3 A per contact (QSPEC:138); 4 contacts already give 5.2 A | Power on every edge | Single signals lose their GND flanks; little gain beyond a few contacts per edge |
| (C) Mix | GND where it flanks JTAG, clocks or a single I/O; 3V3_ENIG in otherwise empty segments, always between GND positions | Power on every edge (owner preference); one feed per package side (TR:97); 3V3 interleaved with GND (TR:75); every lone signal shielded | None found |
| (D) Rail sense or test contact | For example VCCA_FILT on a connector | Carrier can monitor | Exposes an internal analog node to carrier noise; L1 test pads do the job (Section 12) |
| (E) Keep RSVD for a future FPGA | The E144 has 101 signal pins and 99 are already exposed; the other 2 are straps | - | Gains nothing; a different FPGA needs its own map anyway |

**Applied: (C).** 15 added GND contacts and 14 x 3V3_ENIG (4 on J1, 4 on J2, 2 on J3, 4 on J4), 0 RSVD. Every added contact
has a stated reason in the POWER table (Section 10.1).

## 12. On-Module Additions

The owner asked whether anything else useful could go on the module (OIL:685). The module must stay role-agnostic and
passives-only, and oscillators stay on the carrier (Entry 16 item 19).

| Addition | Decision | For | Against |
| --- | --- | --- | --- |
| L1 test pads: 3V3_ENIG, VCCA_FILT, 2 x GND, TCK, TMS, TDI, TDO, nCONFIG, nSTATUS, CONF_DONE, DEV_CLRn, DEV_OE, CRC_ERROR | **Apply** | L1 faces up when the module is fitted (FPGA-up, Section 6.1), so probes reach them with the module in place; no role implied. None needs L4 | Board area only |
| Bulk capacitors at every connector | **Apply** (Section 10.3) | Supports power on every edge | None |
| VCCA ferrite or 0 ohm | **Apply** (Section 10.2) | Datasheet requirement; testable | None |
| Serial or ID EEPROM `M24512-RDW6TP` (BOM:105) on the SCL/SDA-capable pins | Reject | A module serial number | Commits two pins to I2C (against role-agnostic reuse); possible address clash with carrier devices (general knowledge, not from a local datasheet); the FPGA's user flash memory can hold an ID (DSM:66) |
| Temperature sensor | Reject | Board temperature | No ADC on the SC (DSM:54, 64), so it would need an I2C part, not in the BOM, with the same I2C drawbacks |
| Oscillator | Reject | - | On the carrier (Entry 16 item 19) |
| I2C pull-ups and ID straps | Carrier | - | Their values depend on the carrier's use (Entry 16; Item 46) |
| Series resistors on every I/O (TR:83-87) | Deferred with TEMPEST | EMC and TEMPEST | About 92 extra parts; owner deferred TEMPEST (OIL:735) |
| Status LED | Reject | - | Owner M-9 (a) and #21 |
| Shield can (TR:125-128) | Deferred with TEMPEST | Radiated emission | One more part and extra height above L1; with the FPGA up it needs no stack change (Section 16) |

## 13. JTAG Pulls (M-6, #21)

The owner asked for the JTAG default for TCK, believing it may be a pull-up (OIL:723), and placed the JTAG pulls on the
module (OIL:680).

- **IEEE 1149.1:** TMS and TDI (and TRST* where present) must read as logic 1 when undriven, so they take pull-ups. With TMS
  high, five TCK edges return the TAP to Test-Logic-Reset, so an idle chain is harmless. The standard does not mandate a
  resistor on TCK. (General knowledge, not from a local datasheet.)
- **Vendor practice:** Intel/Altera, like most vendors, recommends a TCK pull-down so TCK idles low and noise cannot clock
  the TAP; their guidelines often quote 1 kohm. TDO is a driven output and gets no pull. (General knowledge, not from a local
  datasheet.)
- **Local MAX 10 facts:** JTAG and configuration pins have no programmable weak pull-up (DSM:602). The reference project's
  `.pin` report lists TMS and TDI as reserved inputs with weak pull-up and TCK without one (DSM:777-779).
- **Repo convention:** 10 kohm TCK pull-down to GND and 10 kohm TMS pull-up (SOUT:60, DR-SOUT-05; BOM:240, 249).
- **Where the pull-up memory probably comes from:** the 10M04SA reference board pulls up all four JTAG pins, TCK included,
  with 10 kohm (DSM:772). That board differs from the standard practice above, so this proposal does not copy it.

**Decision (a polite correction):** TCK takes a pull-down, not a pull-up.

| Pin | Contact | Module parts |
| --- | --- | --- |
| TCK (18) | J1-3 | 10 kohm `ERJ-2RKF1002X` (BOM:80) to GND, fitted |
| TMS (16) | J1-6 | 10 kohm to 3V3_ENIG, fitted |
| TDI (19) | J1-15 | 10 kohm to 3V3_ENIG, fitted |
| TDO (20) | J1-18 | No pull. Series 0 ohm `ERJ-2GE0R00X` (BOM:242) next to the FPGA, fitted, so a series resistor can be fitted later |

- 10 kohm follows the repo convention. If bench tests want Intel's lower TCK value, only the fitted value changes; the
  layout does not.
- JTAG runs at the bank 1B VCCIO, 3.3 V. TCK max 25 MHz, derived from tJCP 40 ns (DSM:701, 712).

## 14. Configuration Pins

### 14.1 What They Do (#18)

The owner thought `nCONFIG` was the design reset but that reset was mapped to `DEV_CLRn`, and programs only through JTAG
(OIL:684). The second thought is right: DEV_CLRn is the reset.

| Pin | What it does | Use on this module |
| --- | --- | --- |
| nCONFIG (129, input only, DSM:347) | Low starts a full reconfiguration: the configuration memory is cleared, all user I/O go high-impedance with the weak pull-up, and the design is reloaded from the internal flash (general knowledge, not from a local datasheet). Reload takes 0.6-2.7 ms uncompressed (DSM:722) plus 182.8-385.5 us to user mode (DSM:725) | Reload, not reset |
| nSTATUS (136) | Device status: held low while the device is not ready or on a configuration error (general knowledge, not from a local datasheet) | Monitor only |
| CONF_DONE (138) | Goes high when configuration is complete; user mode follows after tCD2UM (DSM:725, 727) | Monitor only |
| DEV_CLRn (121) | Optional function: when enabled in Quartus, low clears every register without reconfiguring; I/O stay configured (general knowledge, not from a local datasheet) | **The design reset** |

- JTAG programming needs none of nCONFIG, nSTATUS or CONF_DONE: the programmer writes the internal flash and starts the
  reload through TCK, TMS, TDI and TDO alone (general knowledge, not from a local datasheet).
- A reload (nCONFIG) leaves every output floating high for up to about 3 ms (R_PU 7-34 kohm, DSM:603-612), so on a PoC the
  LEDs and outputs would glitch. A DEV_CLRn reset keeps the outputs driven.

### 14.2 nCONFIG, nSTATUS and CONF_DONE on the Module

- Each has a 10 kohm `ERJ-2RKF1002X` pull-up to 3V3_ENIG (fitted), so the module configures with only power and JTAG
  connected.
- Each has an L1 test pad.
- Each reaches J1 (nCONFIG J1-27, nSTATUS J1-21, CONF_DONE J1-23) through a fitted 0402 0 ohm `ERJ-2GE0R00X` (M-4 (a)).
  Removing a link isolates the pin with no layout change.
- Why expose them at all: they cost 0 user I/O (they are reserved for configuration anyway, DSM:450, 457), and a carrier
  can then reload the FPGA or watch CONF_DONE without probing. A carrier that does not need them leaves them NC (CR-10).

### 14.3 JTAGEN and CONFIG_SEL (M-5)

Fixed on the module and not exposed, as the owner asked (OIL:722).

| Pin | What it does | Module parts |
| --- | --- | --- |
| JTAGEN (15) | Only used if JTAG pin sharing is enabled in Quartus: high keeps pins 16, 18, 19 and 20 as JTAG; low frees them as user I/O (general knowledge, not from a local datasheet; DSM:749 records it as not in local sources) | 10 kohm pull-up fitted; pull-down footprint not fitted. JTAG therefore always works, which suits JTAG-only programming (OIL:684) |
| CONFIG_SEL (126) | Selects which internal configuration image loads at power-up or reload: low = image 0 (general knowledge, not from a local datasheet; DSM:751 records it as not in local sources) | 10 kohm pull-down fitted; pull-up footprint not fitted. Swap the fit to boot image 1 |

### 14.4 DEV_CLRn, DEV_OE and CRC_ERROR (M-13)

| Pin | Contact | Owner use (OIL:730) | Module parts |
| --- | --- | --- | --- |
| DEV_CLRn (121) | J1-34, `IO_B8_121` | The reset pin | 10 kohm pull-up fitted (inactive when the carrier leaves it open). The carrier pulls it low to reset |
| DEV_OE (122) | J1-29, `IO_B8_122` | Output enable, driven when the CM5 is stably powered | 10 kohm pull-down fitted, pull-up footprint not fitted. When the function is enabled, low puts all user outputs in high impedance (general knowledge, not from a local datasheet), so outputs stay off until the carrier drives it high |
| CRC_ERROR (134) | J1-22, `IO_B8_134` | User I/O unless convinced otherwise | None |

- DEV_OE covers the time after configuration: before and during configuration the I/O already float with the weak pull-up
  (DSM:617-618).
- **CRC_ERROR explained:** when error detection is enabled in Quartus, the device keeps checking its configuration memory
  against a stored CRC in the background. CRC_ERROR is an optional output that goes active if a bit has changed, for example
  through a radiation-induced single-event upset (SEU) (general knowledge, not from a local datasheet). It is a Quartus
  option; the reference project sets `CRC_ERROR_OPEN_DRAIN OFF` (DSM:770).
- **Recommendation: keep CRC_ERROR as user I/O.** Upsets are rare at ground level for a device this small (general
  knowledge, not from a local datasheet), and the pin is already on J1 with no bias, so a future carrier can enable the
  function with no module change.

### 14.5 Bias Summary and Mutually Exclusive Pairs

| Function | Fitted | Not fitted | Mutually exclusive? |
| --- | --- | --- | --- |
| TCK | 10 kohm to GND | - | - |
| TMS, TDI | 10 kohm to 3V3_ENIG each | - | - |
| TDO | Series 0 ohm | - | - |
| nCONFIG, nSTATUS, CONF_DONE | 10 kohm to 3V3_ENIG each; 0 ohm link to J1 each | - | - |
| JTAGEN | 10 kohm to 3V3_ENIG | 10 kohm to GND | **Yes**: fit only one |
| CONFIG_SEL | 10 kohm to GND | 10 kohm to 3V3_ENIG | **Yes**: fit only one |
| DEV_CLRn | 10 kohm to 3V3_ENIG | - | - |
| DEV_OE | 10 kohm to GND | 10 kohm to 3V3_ENIG | **Yes**: fit only one |
| VCCA | Ferrite `BMC-Q2AY0600M` | 0 ohm `ERJ-2GE0R00X` in parallel | **Yes**: fit only one |

- Totals: 19 resistor footprints (15 fitted, 4 not fitted) and 1 ferrite. Every link not in a mutually exclusive pair is
  fitted (M-4 (a), OIL:721).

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
- Clock input capacitance 6 pF max (DSM:380). The reference board feeds its 50 MHz oscillator to CLK0n, pin 26 (DSM:784-786).
- Oscillators stay on the carrier (Entry 16 item 19). Quinn's clock-input termination position (TR:121) is deferred with
  TEMPEST.

## 16. Stack Height and Clearance (M-10)

The owner noted that the height depends on both connector halves (OIL:727). Samtec tabulates the mated board-to-board height
for each pair of lead styles: QSS -01 with QTS -01 gives **5.00 mm** nominal (QSPEC:388-392). The per-part -01 dimensions
(QTS 4.267 mm, QTSD:131; QSS 3.632 mm, QSSD:114) overlap when mated, so they do not add up.

- **Mated height: 5.00 mm (-01 with -01), the existing BOM parts (BOM:164, 248).** It is the lowest stack Samtec lists
  (QSPEC:392-397), and the QTS guide post is "AVAILABLE ON STYLE -01 ONLY" (QTSD:179, 316), so it is also the only stack
  that keeps the guide posts (Section 17).
- **FPGA-up (Section 6.1):** every module part is on L1, so the 5.00 mm gap between module L4 and the carrier top surface
  holds only the four connector bodies.

| Level above the carrier top surface | Height | Basis |
| --- | --- | --- |
| Module L4 (bottom of the module) | 5.00 mm | Mated stack (QSPEC:392) |
| Module L1 | 6.60 mm | Plus 1.6 mm nominal board (JLC:20-21; the Encoder Module stack-up is JLC041621, GRS:81-84) |
| Top of the FPGA, E144 | 8.20 mm | Plus 1.60 mm body max (general knowledge, not from a local datasheet; package drawing not local) |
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

## 17. Guide Posts (M-11)

- **What "-GP" means:** guide post option. On the QTS terminal it adds guide posts, "AVAILABLE ON STYLE -01 ONLY"
  (QTSD:178-179, 313-316); the post drawing carries a .125 in [3.18 mm] reference dimension (QTSD:295). On the QSS socket
  the matching -GP option (QSSD:123-125) shows a .140 in [3.556 mm] through-hole (QSSD:330). Tape and reel is offered up to
  50 positions for -GP (QSSD:156-158, 340), which covers the -025 size. The other suffixes of the BOM parts: -A alignment
  pins (QSSD:117-118), -K polyimide pick-and-place pad (QSSD:159), -TR tape and reel (QSSD:153).
- **The owner's belief is correct:** posts on the terminal (QTS), holes on the socket (QSS). With R1's genders the posts
  would have been on the module, so R2 swaps them: module = 4 x `QSS-025-01-L-D-A-GP-K` (BOM:164), carrier =
  `QTS-025-01-L-D-A-GP-K-TR` (BOM:248) on J1 and J4. Both parts already exist; no MPN is changed.
- **Posts on J1 and J4 only (the owner's choice, OIL:728):** the four posts sit near the four corners of the connector
  set, so they locate the module in X, Y and rotation better than the posts of one connector alone. If 3.18 mm is the post
  diameter, each post has about 0.19 mm radial float in its 3.556 mm hole (the figure text is not fully legible locally),
  so the carrier must place J1 and J4 within that of each other. Posts on J2 and J3 as well would add four more posts that
  must line up, adding tolerance risk for no locating gain (general knowledge, not from a local datasheet). Samtec does not
  recommend several connectors on one daughtercard (QSPEC:298-299); the owner accepts this with defined tolerances
  (OIL:718). J2 and J3 on the carrier: Item M2-1.
- **Footprint holes:** the module QSS-GP footprint has two 3.683 mm holes per connector at +/-12.86 mm from its centre
  (LIB `SAMTEC_QSS-025-01-L-D-A-GP`). With the sockets on L4 (Section 6.1), the posts enter these holes from below. The
  post length is not legible locally, so keep L1 of the module clear of parts and copper around the holes in case a post
  comes through the board.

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
- The GP and non-GP footprints have the same numbered pad positions, so the result also holds for Item M2-1 (b).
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

- Module stack-up, 4 layers (GRS:81-96 for context): L1 FPGA, passives, signals and test pads; L2 GND; L3 3V3_ENIG; L4 QSS
  sockets J1-J4, signals and GND pour. L4 faces the carrier when the module is fitted (FPGA up, Section 6.1), so every
  connector signal needs a via from L1 to L4.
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

- **CR-1 Supply:** 3V3_ENIG at 3.135 to 3.465 V at the module contacts, monotonic ramp, 10 ms max (DSM:541-544, 569-570).
  Connect all 14 3V3_ENIG contacts.
- **CR-2 GND:** connect every GND contact and the blade tabs of every carrier QTS footprint to the carrier GND plane.
- **CR-3 Levels:** module I/O are 3.3 V LVTTL/LVCMOS (VIL max 0.8 V, VIH min 1.7 V, VIH max 3.6 V; DSM:643-644). DC
  current per pin within 25 mA (absolute maximum, DSM:650).
- **CR-4 Power-up state:** until user mode, every user I/O is weakly pulled up (R_PU 7-34 kohm, DSM:603-618). Carrier
  circuits must be safe with a weak high on every module I/O at power-up.
- **CR-5 Unused pins:** leave unused module contacts NC unless the carrier circuit needs them not to float (Entry 15).
- **CR-6 Clocks:** oscillators are on the carrier and feed a clock contact on J2 or J3 (Entry 16 item 19).
- **CR-7 JTAG:** the carrier owns the JTAG header and the chain order (TDO of one module to TDI of the next). The module
  already has the JTAG pulls, so the carrier adds none. Two modules in one chain put two pulls in parallel (5 kohm), which
  is fine.
- **CR-8 DEV_OE:** if the FPGA design enables DEV_OE, the carrier drives J1-29 high when outputs may be enabled (production:
  when the CM5 is stably powered, OIL:730). If the design does not enable it, J1-29 is a user I/O with a 10 kohm pull-down
  on the module.
- **CR-9 DEV_CLRn:** the carrier pulls J1-34 low to reset; the module pull-up holds it inactive.
- **CR-10 Configuration contacts:** nCONFIG (J1-27), nSTATUS (J1-21) and CONF_DONE (J1-23) are optional. Leave them NC, or
  pull nCONFIG low with an open-drain output to reload. Never drive nSTATUS or CONF_DONE.
- **CR-11 ID and I2C:** the carrier straps the ID pins and fits any I2C pull-ups (Entry 16; Item 46).
- **CR-12 Mating:** fit or remove the module only with the carrier unpowered (no hot-plug data is local).
- **CR-13 Mechanics:** carrier QTS footprints at the angles in Section 18, never turned 180 deg; guide posts on J1 and J4;
  4 corner standoffs of 5.00 mm; carrier parts under the module outline 4.4 mm tall or less (Section 16).

## 21. Use on the LED PoC Carrier

The demand figures come from LED PoC Round 5,
[poc-capture-readiness-r5.md](../keyboard-led-poc-discussion/poc-capture-readiness-r5.md) Section 6 (R5:568-622). They are
checked against the R2 user I/O per connector (Section 8: J1 17, J2 23, J3 27, J4 25; 92 in total).

- **USM stand-in:** 22 of 92 user I/O are used (R5:591), and 8 debug pads come from the spares (R5:592). The rest are NC
  (CR-5).
- **Shared HID:** the page 1 view turned 90 deg clockwise (Entry 16 item 26; Entry 21, OIL:821, 831-832): J1 faces right
  towards the power and JTAG strip and the board power input, J2 faces up (Output-facing), J3 faces down (Input-facing) and
  J4 faces left (Input overflow). Drawing page 4, panel B.

| HID group | Demand (Round 5) | Source |
| --- | --- | --- |
| Input | 74 | R5:598-607 |
| Output | 10 (the lens expander I2C replaces direct lens selects) | R5:608-611 |
| Support | 4: ID0-ID2 (3) and the clock option (1) | R5:612-613 |
| Total | 88 of 92: 4 spare, or 2 spare if DEV_CLRn and DEV_OE are dedicated | R5:614 |

| Module connector (HID view) | User I/O | Input | Output | Support | Spare |
| --- | --- | --- | --- | --- | --- |
| J3 SIDE-B (down, Input-facing) | 27 | 27 | 0 | 0 | 0 |
| J4 BOTTOM (left, Input overflow) | 25 | 25 | 0 | 0 | 0 |
| J2 SIDE-A (up, Output-facing) | 23 | 12 | 10 | 1 (clock option) | 0 |
| J1 TOP (right, power and JTAG side) | 17 | 10 | 0 | 3 (ID0-ID2) | 4 |
| **Total** | **92** | **74** | **10** | **4** | **4** |

- J2: 23 - Output 10 - clock option 1 = 12 contacts left for Input. Input 74 = J3 27 + J4 25 + 22 overflow, and the
  overflow is those 12 Output-facing J2 contacts (M-7 (c), OIL:724) plus 10 J1 contacts. J1: 17 - ID0-ID2 3 - Input 10 = 4
  spare. Check: 27 + 25 + 23 + 17 = 92 = 74 + 10 + 4 + 4. R5:616-617 names only the bottom and Output-facing connectors,
  but J1 is the only other source of user I/O, so the 10 are needed for the 74 to fit.
- The 4 spares are on J1. Recommended: include J1-29 (DEV_OE), J1-34 (DEV_CLRn) and J1-40 (ID3, not strapped on the PoC).
  If DEV_CLRn and DEV_OE are dedicated (R5:572-574, R5:537-543), 2 spare remain. The spares go to debug pads (R5:617).
- **Clock option:** clock inputs use the contacts nearest the FPGA clock pins (R5:578, M-12), that is, a clock-capable contact
  (Section 15). Recommended: J2 CLK0 or CLK1 (positions 20-21), on the Output-facing edge, so J3 keeps all 27 contacts for
  Input. Using J3 CLK2 or CLK3 instead gives J2 Input 13 and J3 Input 26; the totals and the J1 column do not change.
- ID0-ID2 are each strapped to 3V3 or GND by a header (Item 46 (b), OIL:709).
- `ENC_ACTIVE_N` and every other PoC signal are carrier net names mapped to module user I/O on the carrier; the module stays
  role-agnostic.

## 22. TEMPEST

TEMPEST review pending (Quinn). The owner deferred T-1 to T-9 until the other items are finished (OIL:735). Facts to carry
forward:

- Already in R2: GND blade and GND pattern on every connector; 3V3_ENIG interleaved with GND (TR:75); a 3V3_ENIG feed on
  every package side (TR:97); the VCCA filter (TR:63-65); every clock contact GND-flanked; no clock generated on the module.
- **Departure from Quinn's grouping (TR:88-98):** Quinn proposed one group per package side, the top connector for power
  and management only (TR:92), and no two groups on one connector (TR:95). R2 exposes all usable pins (owner item 24), so
  J1 carries 17 side-T user I/O plus the side-L JTAG pins, and J2 carries 3 side-T pins (135, 140, 141) beside side-L
  pins. Making those 3 contacts GND would cost 3 user I/O (92 to 89). To be revisited with TEMPEST.
- Not in R2: series resistor positions on every I/O (TR:83-87), the Tier 1 series position at the power entry (TR:67-70)
  and the shield can (TR:125-128). With the FPGA up, the can sits over the FPGA on L1 and needs no stack change, so the
  guide posts stay (Section 16).

## 23. Drawing

| File | Content |
| --- | --- |
| `module-pinout-r2.drawio` | Source drawing, 4 pages, built from the R1 drawing structure |
| `module-pinout-r2-p1.png` | Page 1: module top view (FPGA side, L1; J1-J4 on L4 seen through the board), connector summaries, legend and notes |
| `module-pinout-r2-p2.png` | Page 2: J1 TOP and J2 SIDE-A contact maps |
| `module-pinout-r2-p3.png` | Page 3: J3 SIDE-B and J4 BOTTOM contact maps |
| `module-pinout-r2-p4.png` | Page 4: panel A = the page 1 module top view (pin-1 dot top-left); panel B = the same view turned 90 deg clockwise, as fitted to the PoC shared HID (pin-1 dot top-right) |

## 24. Repository Files Noted (Not Edited)

| File | Note |
| --- | --- |
| `design/Electronics/Encoder_Module/Design_Spec.md`, `Board_Layout.md` | Production MAX II and Hirose design; ignored as instructed (Entry 17 item 7); replaced only through the guided merge after the PoC (OIL:741) |
| `design/Standards/Global_Routing_Spec.md` | Its CPLD decoupling rule covers MAX II only; a MAX 10 rule would come with the merge |
| `src/Electronics/Library/` | No MAX 10 E144 symbol, footprint or 3D model yet; the Samtec QTS/QSS-025 footprints and models used here exist (LIB) |
