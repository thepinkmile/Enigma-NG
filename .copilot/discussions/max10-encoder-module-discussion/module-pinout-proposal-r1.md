# MAX10 Encoder_Module - Pinout Proposal R1

**Status:** Proposal only, nothing approved. Round 1, for owner review.

**Device:** `10M04SCE144I7G` (MAX 10, 10M04 SC, E144 package).

**Pin source:** [10M04SCE144I7G datasheet](../max-10-fpga-details/10M04SCE144I7G-datasheet.md) (hand-written from the
local Altera/Intel files; 144-row pin table, 0 mismatches between the xlsx and the pin PDF).

**Owner input applied:** [owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entries 15, 16 and 17
(Entry 18 is informational TEMPEST input). Open points are in [open-questions-r1.md](open-questions-r1.md).

## 1. Purpose and Scope

This file proposes the connector pinout for a reusable, role-agnostic "Programmable Logic IC" module: one MAX 10 E144 FPGA
plus passives only, including all bypass capacitors (Entry 15). The LED PoC builds two identical modules (USM stand-in and
shared HID; clarifications-r3 item 25, Entry 17), and if they work this is the design going forward (Entry 17 item 7).

In scope: connector family, count and size; the contact-by-contact map; the disposition of all 144 package pins; the
power, bypass, JTAG and configuration-bias plan; the module outline, mounting and keying; carrier rules.

Out of scope: the KiCad schematic and layout, any DEC, any BOM row, and any production document. The production
`design/Electronics/Encoder_Module/` documents (MAX II, Hirose DF40C) are ignored as instructed (Entry 17 item 7) and are
not edited.

Rules applied from the owner input:

- All connectors are the same Samtec family with a centre GND bar; only their positions key the module (Entry 17 item 16).
- Top connector: 3V3 power and GND, JTAG, 2 I/O that could be used for I2C, and about 3 I/O for "address selection" (ID)
  pins; extra positions may carry other pins (Entry 17 items 17 and 18).
- Clock pins on the topmost positions of the side connectors (Entry 15), separated from I/O by at least one GND row.
- In each line of contacts, at most 2 user I/O between GND contacts (G S S G or G S G), mapped as if they were differential
  pairs (Entry 15; Entry 17 item 16).
- Expose all usable pins so any future carrier can use any or all of them (Entry 17 item 24, owner #23).
- One supply from the carrier, which here is only ever 3V3_ENIG (Entry 17 item 20). No oscillator on the module (Entry 16
  item 19).
- JTAGEN local to the module with a 0 ohm option (Entry 17 item 18). Links on the module are 0 ohm parts; links on carriers
  are jumpers (Entry 17 item 12).
- Unused module pins on a carrier are NC unless they must not float (Entry 15). The carrier chooses any ID pins (Entry 16).
- On the PoC carrier the HID module is turned 90 degrees so the power connector faces the board power input and there is a
  clear input side and output side (Entry 16 item 26).

## 2. Sources

| Source | Used for |
| --- | --- |
| `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md` | Every pin number, bank, side, pair and function; every electrical value (cited there by family datasheet page as "DS p. N") |
| `.copilot/discussions/keyboard-led-poc-discussion/owner-input-log.md` Entries 15-18 | Owner requirements |
| `.copilot/discussions/keyboard-led-poc-discussion/clarifications-r3.md` items 15-33 | The questions those entries answer |
| `design/Datasheets/Samtec-qss-qts-product-specification.md` | Pitch (line 126), current rating (line 138), multiple-connector warning (line 298), standoffs and stack heights (lines 384-397) |
| `design/Datasheets/Samtec-hsc-report_qts-qss-05mm.md` | Characterised GSG and GSSG pin patterns with the blade grounded (lines 501-545) |
| `design/Datasheets/Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md` | Positions per row (lines 121-122) |
| `src/Electronics/Library/SamacSys_Parts.pretty/` | QTS-025 and QSS-025 footprints: pad positions, blade tabs, guide-post and alignment holes, courtyard |
| `design/Standards/Global_Routing_Spec.md` | 4-layer stack-up (lines 81-96), bulk entry bank (lines 160-163), Pattern A holes (lines 265-276), daughterboard GND_CHASSIS rule (lines 330-331) |
| `design/Electronics/Consolidated_BOM.md` | Existing MPNs named below as candidates only |
| `design/Electronics/Controller/Board_Layout.md` (lines 87-92), `design/Electronics/Stack-Output/Board_Layout.md` (line 46) | Existing repo QTS/QSS maps (read-only check of the "pin 25 = GND bar" reading) |

## 3. Summary of the Proposal

| Topic | Proposal |
| --- | --- |
| Connector family | Samtec Q Strip, 0.635 mm pitch, centre ground blade: QTS terminal on the module, QSS socket on the carrier |
| Connector count and size | 4 x 50-contact (25 positions per row): J1 TOP, J2 SIDE-A, J3 SIDE-B, J4 BOTTOM |
| Candidate parts (existing BOM) | Module: `QTS-025-01-L-D-A-GP-K-TR` (Consolidated_BOM line 248). Carrier: `QSS-025-01-L-D-A-GP-K` (line 164). Lead style -01 = 5 mm stack height |
| GND pattern | GND at positions 1, 4, 7, ..., 25 in both rows (18 GND contacts per connector) plus the blade; every signal segment is 2 contacts long (G S S G) |
| J1 TOP | 4 x 3V3_ENIG, 4 x JTAG, nCONFIG / nSTATUS / CONF_DONE through 0 ohm links, 20 user I/O from banks 8 and 7 (suggested I2C on pins 111/110 and ID on pins 112-114; the carrier decides) |
| Clocks | Topmost signal positions of the side connectors: CLK0/CLK1 and PLL_L_CLKOUT on J2; CLK2/CLK3 and DPCLK2/DPCLK3 on J3; then a GND position before the I/O |
| User I/O exposed | 92 (of which 12 are clock-capable), plus 4 JTAG and 3 configuration contacts: 99 of the 101 FPGA signal pins reach a connector |
| Not exposed | JTAGEN (15) and CONFIG_SEL (126): local strap footprints on the module |
| RSVD contacts | 24 spare signal contacts, NC on the module and on carriers (spare capacity for a future FPGA) |
| Power | One input, 3V3_ENIG, on 4 contacts; VCC_ONE and all VCCIO direct; VCCA through a ferrite filter to a local VCCA_FILT net |
| Outline | About 55 x 55 mm, 4 x M3 holes in GRS Pattern A; mounted parts-side down; J4 inset 3 mm for keying |
| Checks | 144 of 144 pins accounted for; all separation rules pass in all 8 contact rows (Section 7) |

The drawing `module-pinout-r1.drawio` shows the same proposal on 4 pages (Section 16).

## 4. Connector Family and the GND Blade

The repository already uses Samtec QTS/QSS, and it is the only repo family with a ground bar (clarifications-r3 item 15).
The owner chose Samtec over Hirose for signal integrity (Entry 16 item 15) and asked for all connectors to be the same
family (Entry 17 item 16).

- Pitch 0.635 mm (`Samtec-qss-qts-product-specification.md:126`); current rating 1.3 A per contact (line 138).
- A -025 part has 25 positions per row, 50 contacts. Contact numbering: position n has odd contact 2n-1 in one row and even
  contact 2n in the other. The repo calls a position "column Cn" (`Controller/Board_Layout.md:90`); this file says
  "position" for one contact pair across the blade and "row" for one long line of 25 contacts.
- The centre GND bar is a separate metal blade between the two rows. In the library footprints it is soldered through its
  own tabs (G1-G4 on the -025, G1-G8 on the -050); it is not a numbered contact. Contacts 25 and 26 are ordinary signal pads
  at the middle position. The repo "GND bar at pins 25/26" wording is therefore a pin-assignment convention, not the blade.
  This proposal keeps that convention: position 13 (contacts 25/26) is GND, and the blade tabs connect to GND. Detail and the
  check of the owner's "pin 25" reading: open-questions-r1.md Item R3-16.
- Pattern: positions 1, 4, 7, 10, 13, 16, 19, 22 and 25 are GND in both rows. The 16 positions between them form 8 segments
  of 2 positions, so each row reads G S S G S S G ... G. That is the GSSG pattern Samtec characterised for differential pairs,
  with the blade grounded (`Samtec-hsc-report_qts-qss-05mm.md:501-545`). Result: 32 signal contacts and 18 GND contacts per
  connector.
- "At least one row of GND" between clocks and I/O is read as one full GND position (both rows) along the connector.
- Pairs are kept along a row (both members in one 2-contact segment). Signals in the opposite row are shielded by the blade
  (`Controller/Board_Layout.md:90-92`).

## 5. Views, Orientation and Naming

- **View:** all maps use the module L1 (parts-side) view. The owner's item 6 answer applies: the side the parts are on is L1,
  whatever the orientation in use. The module is mounted parts-side down, so the carrier sees the mirror image (drawing page
  4 and Section 12).
- **Package orientation:** the datasheet infers the package sides from the pair names: L = pins 1-36, B = 37-72,
  R = 73-108, T = 109-144, counting counter-clockwise from pin 1 at the top of side L (datasheet section 4). The package
  drawing is not local, so this is unverified (open-questions-r1.md Item M-14). The proposal places the package unrotated, so
  side L faces J2, side B faces J4, side R faces J3 and side T faces J1.
- **Connector names:** J1 TOP, J2 SIDE-A, J3 SIDE-B, J4 BOTTOM. "SIDE-A/SIDE-B" is used instead of left/right because the
  carrier sees them swapped. Position 1 of J1 and J4 is at the left end (L1 view); position 1 of J2 and J3 is at the top end.
- **Side-true allocation:** every connector carries the pins of the package side that faces it. The only exception is the
  JTAG group (pins 16, 18, 19 and 20 on side L), which goes to J1 as the owner asked.
- **Net names (role-agnostic):** user I/O `IO_B<bank>_<pin>` (for example `IO_B2_26` is bank 2, FPGA pin 26); `JTAG_TCK`,
  `JTAG_TMS`, `JTAG_TDI`, `JTAG_TDO`; `CFG_nCONFIG`, `CFG_nSTATUS`, `CFG_CONF_DONE`; `3V3_ENIG`; `GND`; `RSVD`. `VCCA_FILT`
  is internal to the module. No system signal name appears on the module. A future FPGA keeps the contact map and changes only
  the pin numbers behind each net.

## 6. Connector Maps

Function columns show the optional function, configuration function and pair name from the datasheet pin table. "GND
position" is a contact assigned to GND by the pattern; "GND (TCK isolation)" is an extra GND contact next to TCK.

### 6.1 J1 TOP

Power, JTAG and configuration at the left end (positions 2-9), then 20 user I/O from banks 8 and 7 (package side T).

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | 3V3_ENIG | - | Supply | 4 | 3V3_ENIG | - | Supply |
| 3 | 5 | 3V3_ENIG | - | Supply | 6 | 3V3_ENIG | - | Supply |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | JTAG_TCK | 18 | TCK; DIFFIO_RX_L11p | 10 | JTAG_TMS | 16 | TMS; DIFFIO_RX_L11n |
| 6 | 11 | GND | - | GND (TCK isolation) | 12 | JTAG_TDI | 19 | TDI; DIFFIO_RX_L12n |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | JTAG_TDO | 20 | TDO; DIFFIO_RX_L12p | 16 | CFG_nSTATUS | 136 | nSTATUS; DIFFIO_RX_T24p |
| 9 | 17 | CFG_nCONFIG | 129 | nCONFIG | 18 | CFG_CONF_DONE | 138 | CONF_DONE; DIFFIO_RX_T24n |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B8_141 | 141 | DIFFIO_RX_T26n | 22 | IO_B8_134 | 134 | CRC_ERROR; DIFFIO_RX_T22n |
| 12 | 23 | IO_B8_140 | 140 | DIFFIO_RX_T26p | 24 | IO_B8_132 | 132 | DIFFIO_RX_T22p |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B8_131 | 131 | DIFFIO_RX_T20n | 28 | IO_B8_135 | 135 | - |
| 15 | 29 | IO_B8_130 | 130 | DIFFIO_RX_T20p | 30 | IO_B8_123 | 123 | VREFB8N0 |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B8_127 | 127 | DIFFIO_RX_T19n | 34 | IO_B8_121 | 121 | DEV_CLRn; DIFFIO_RX_T16n |
| 18 | 35 | IO_B8_124 | 124 | DIFFIO_RX_T19p | 36 | IO_B8_120 | 120 | DIFFIO_RX_T16p |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B7_119 | 119 | DIFFIO_RX_T10n | 40 | IO_B8_122 | 122 | DEV_OE |
| 21 | 41 | IO_B7_118 | 118 | DIFFIO_RX_T10p | 42 | IO_B7_114 | 114 | - |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B7_111 | 111 | DIFFIO_RX_T1n | 46 | IO_B7_113 | 113 | - |
| 24 | 47 | IO_B7_110 | 110 | DIFFIO_RX_T1p | 48 | IO_B7_112 | 112 | VREFB7N0 |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

- 3V3_ENIG has its own segment (positions 2-3, 4 contacts), with GND positions 1 and 4 on either side.
- TCK (contact 9) shares its segment only with a GND contact (11), so it is treated like a clock. TMS and TDI sit across the
  blade from it.
- Suggested I2C pins: 111 and 110 (contacts 45 and 47), as on the 10M04SA reference board (datasheet section 7,
  non-authoritative). The SC pin-out has no dedicated I2C function, so any user I/O pair can be used.
- Suggested ID pins: 112, 113 and 114 (contacts 48, 46 and 42). Pin 112 is the bank 7 VREF pin (up to 48 pF, datasheet
  section 5.5), which does not matter for a static ID strap. The carrier decides how ID pins are used and biased (Entry 16).
- DEV_CLRn (121), DEV_OE (122) and CRC_ERROR (134) are exposed as ordinary user I/O. Their optional functions exist only if
  a design enables them (open-questions-r1.md Item M-13).

### 6.2 J2 SIDE-A

Package side L (banks 1A, 1B and 2). Clock group at the top, then 14 user I/O. Side L has only 20 user I/O after JTAG and
JTAGEN, so the even contacts of positions 5-6 (clock guard), position 15 odd, position 18 even and both rows of positions
20, 21, 23 and 24 are RSVD.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B2_26 | 26 | CLK0n; DIFFIO_RX_L18n | 4 | IO_B2_28 | 28 | CLK1n; DIFFIO_RX_L20n |
| 3 | 5 | IO_B2_27 | 27 | CLK0p; DIFFIO_RX_L18p | 6 | IO_B2_29 | 29 | CLK1p; DIFFIO_RX_L20p |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B2_32 | 32 | PLL_L_CLKOUTn; DIFFIO_RX_L27n | 10 | RSVD | - | Reserved, NC both sides |
| 6 | 11 | IO_B2_33 | 33 | PLL_L_CLKOUTp; DIFFIO_RX_L27p | 12 | RSVD | - | Reserved, NC both sides |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | IO_B1A_6 | 6 | DIFFIO_RX_L1n | 16 | IO_B1A_8 | 8 | DIFFIO_RX_L3n |
| 9 | 17 | IO_B1A_7 | 7 | DIFFIO_RX_L1p | 18 | IO_B1A_10 | 10 | DIFFIO_RX_L3p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B1A_11 | 11 | DIFFIO_RX_L5n | 22 | IO_B1A_13 | 13 | DIFFIO_RX_L7n |
| 12 | 23 | IO_B1A_12 | 12 | DIFFIO_RX_L5p | 24 | IO_B1A_14 | 14 | DIFFIO_RX_L7p |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B1B_17 | 17 | VREFB1N0 | 28 | IO_B1B_21 | 21 | DIFFIO_RX_L14n |
| 15 | 29 | RSVD | - | Reserved, NC both sides | 30 | IO_B1B_22 | 22 | DIFFIO_RX_L14p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B1B_24 | 24 | DIFFIO_RX_L16n | 34 | IO_B2_30 | 30 | VREFB2N0 |
| 18 | 35 | IO_B1B_25 | 25 | DIFFIO_RX_L16p | 36 | RSVD | - | Reserved, NC both sides |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | RSVD | - | Reserved, NC both sides | 40 | RSVD | - | Reserved, NC both sides |
| 21 | 41 | RSVD | - | Reserved, NC both sides | 42 | RSVD | - | Reserved, NC both sides |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | RSVD | - | Reserved, NC both sides | 46 | RSVD | - | Reserved, NC both sides |
| 24 | 47 | RSVD | - | Reserved, NC both sides | 48 | RSVD | - | Reserved, NC both sides |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

### 6.3 J3 SIDE-B

Package side R (banks 5 and 6). Clock group at the top, then 21 user I/O.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B6_89 | 89 | CLK2n; DIFFIO_RX_R14n | 4 | IO_B6_91 | 91 | CLK3n; DIFFIO_RX_R16n |
| 3 | 5 | IO_B6_88 | 88 | CLK2p; DIFFIO_RX_R14p | 6 | IO_B6_90 | 90 | CLK3p; DIFFIO_RX_R16p |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B6_98 | 98 | DPCLK2; DIFFIO_RX_R26n | 10 | RSVD | - | Reserved, NC both sides |
| 6 | 11 | IO_B6_96 | 96 | DPCLK3; DIFFIO_RX_R26p | 12 | RSVD | - | Reserved, NC both sides |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | IO_B6_106 | 106 | DIFFIO_RX_R33n | 16 | IO_B6_102 | 102 | DIFFIO_RX_R28n |
| 9 | 17 | IO_B6_105 | 105 | DIFFIO_RX_R33p | 18 | IO_B6_100 | 100 | DIFFIO_RX_R28p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B6_101 | 101 | DIFFIO_RX_R27n | 22 | IO_B6_97 | 97 | VREFB6N0 |
| 12 | 23 | IO_B6_99 | 99 | DIFFIO_RX_R27p | 24 | RSVD | - | Reserved, NC both sides |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B6_93 | 93 | DIFFIO_RX_R18n | 28 | IO_B5_87 | 87 | DIFFIO_RX_R10n |
| 15 | 29 | IO_B6_92 | 92 | DIFFIO_RX_R18p | 30 | IO_B5_85 | 85 | DIFFIO_RX_R10p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B5_86 | 86 | DIFFIO_RX_R11n | 34 | IO_B5_81 | 81 | DIFFIO_RX_R7n |
| 18 | 35 | IO_B5_84 | 84 | DIFFIO_RX_R11p | 36 | IO_B5_79 | 79 | DIFFIO_RX_R7p |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B5_80 | 80 | VREFB5N0 | 40 | IO_B5_78 | 78 | - |
| 21 | 41 | RSVD | - | Reserved, NC both sides | 42 | RSVD | - | Reserved, NC both sides |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B5_77 | 77 | DIFFIO_RX_R1n | 46 | IO_B5_76 | 76 | DIFFIO_RX_R2n |
| 24 | 47 | IO_B5_75 | 75 | DIFFIO_RX_R1p | 48 | IO_B5_74 | 74 | DIFFIO_RX_R2p |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

### 6.4 J4 BOTTOM

Package side B (banks 3 and 4, the only banks with true LVDS transmitters; datasheet section 3.7). No clock pins exist on
side B.

| Pos | Odd contact | Odd net | Odd FPGA pin | Odd function | Even contact | Even net | Even FPGA pin | Even function |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | 1 | GND | - | GND position | 2 | GND | - | GND position |
| 2 | 3 | IO_B3_38 | 38 | DIFFIO_TX_RX_B1n | 4 | IO_B3_41 | 41 | DIFFIO_TX_RX_B3n |
| 3 | 5 | IO_B3_39 | 39 | DIFFIO_TX_RX_B1p | 6 | IO_B3_43 | 43 | DIFFIO_TX_RX_B3p |
| 4 | 7 | GND | - | GND position | 8 | GND | - | GND position |
| 5 | 9 | IO_B3_44 | 44 | DIFFIO_TX_RX_B5n | 10 | IO_B3_46 | 46 | DIFFIO_TX_RX_B7n |
| 6 | 11 | IO_B3_45 | 45 | DIFFIO_TX_RX_B5p | 12 | IO_B3_47 | 47 | DIFFIO_TX_RX_B7p |
| 7 | 13 | GND | - | GND position | 14 | GND | - | GND position |
| 8 | 15 | IO_B3_48 | 48 | VREFB3N0 | 16 | IO_B3_50 | 50 | DIFFIO_TX_RX_B9n |
| 9 | 17 | RSVD | - | Reserved, NC both sides | 18 | IO_B3_52 | 52 | DIFFIO_TX_RX_B9p |
| 10 | 19 | GND | - | GND position | 20 | GND | - | GND position |
| 11 | 21 | IO_B3_54 | 54 | - | 22 | IO_B3_55 | 55 | DIFFIO_TX_RX_B12n |
| 12 | 23 | RSVD | - | Reserved, NC both sides | 24 | IO_B3_56 | 56 | DIFFIO_TX_RX_B12p |
| 13 | 25 | GND | - | GND position | 26 | GND | - | GND position |
| 14 | 27 | IO_B3_57 | 57 | DIFFIO_TX_RX_B14n | 28 | IO_B3_59 | 59 | DIFFIO_TX_RX_B16n |
| 15 | 29 | IO_B3_58 | 58 | DIFFIO_TX_RX_B14p | 30 | IO_B3_60 | 60 | DIFFIO_TX_RX_B16p |
| 16 | 31 | GND | - | GND position | 32 | GND | - | GND position |
| 17 | 33 | IO_B4_61 | 61 | VREFB4N0 | 34 | IO_B4_62 | 62 | - |
| 18 | 35 | RSVD | - | Reserved, NC both sides | 36 | RSVD | - | Reserved, NC both sides |
| 19 | 37 | GND | - | GND position | 38 | GND | - | GND position |
| 20 | 39 | IO_B4_64 | 64 | DIFFIO_TX_RX_B23n | 40 | IO_B4_66 | 66 | - |
| 21 | 41 | IO_B4_65 | 65 | DIFFIO_TX_RX_B23p | 42 | RSVD | - | Reserved, NC both sides |
| 22 | 43 | GND | - | GND position | 44 | GND | - | GND position |
| 23 | 45 | IO_B4_69 | 69 | DIFFIO_TX_RX_B27n | 46 | RSVD | - | Reserved, NC both sides |
| 24 | 47 | IO_B4_70 | 70 | DIFFIO_TX_RX_B27p | 48 | RSVD | - | Reserved, NC both sides |
| 25 | 49 | GND | - | GND position | 50 | GND | - | GND position |

## 7. Counts and Verification

| Connector | GND contacts | 3V3_ENIG contacts | JTAG | Configuration | User I/O | Of which clock-capable | RSVD | Total |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| J1 TOP | 19 | 4 | 4 | 3 | 20 | 0 | 0 | 50 |
| J2 SIDE-A | 18 | 0 | 0 | 0 | 20 | 6 | 12 | 50 |
| J3 SIDE-B | 18 | 0 | 0 | 0 | 27 | 6 | 5 | 50 |
| J4 BOTTOM | 18 | 0 | 0 | 0 | 25 | 0 | 7 | 50 |
| Total | 73 | 4 | 4 | 3 | 92 | 12 | 24 | 200 |

The checks below were run programmatically against the datasheet pin table (re-parsed and compared with the xlsx extract)
for every row of contacts on all four connectors.

| Check | Scope | Result |
| --- | --- | --- |
| Datasheet pin table rows | 144 rows, pins 1-144 | 144 rows; 0 mismatches against the xlsx extract |
| Every package pin accounted for once | 144 pins | 144 pins; 0 unaccounted; Pass |
| FPGA pins on connectors | No pin on two contacts | 99 pins, each on one contact; Pass |
| End positions 1 and 25 are GND | Both rows, all 4 connectors | Pass |
| GND every third position (1, 4, ..., 25) | Both rows, all 4 connectors | Pass |
| At most 2 non-GND contacts in a row between GND | 8 rows (RSVD counted as signal) | Max run 2; Pass |
| Clock contacts share no segment with user I/O | 7 clock row-segments | Pass |
| 3V3_ENIG segments contain only 3V3_ENIG | J1 positions 2-3 | Pass |
| Differential pairs kept in one row-segment | 38 pairs with both members user I/O | 38 of 38; Pass |
| Pins taken from the package side facing their connector | All exposed pins | 4 exceptions: JTAG pins 16, 18, 19, 20 (L side) on J1 |

- RSVD contacts were counted as signals in the run-length check, so the rule holds even if a future FPGA uses them.
- Of the 41 differential pairs in the pin-out, the 3 pairs that include a JTAG or configuration pin (TMS/TCK, TDI/TDO and
  nSTATUS/CONF_DONE) are not counted as user I/O pairs. The other 38 pairs each sit in one 2-contact segment.
- User I/O count: 92 matches the conservative planning figure in datasheet section 3.8 (JTAG, JTAGEN, nCONFIG, nSTATUS,
  CONF_DONE and CONFIG_SEL not counted as user I/O).

## 8. Disposition of All 144 Package Pins

| Disposition | Pins |
| --- | --- |
| Exposed user I/O | 80 |
| Exposed user I/O (clock-capable) | 12 |
| Exposed JTAG | 4 |
| Exposed via 0 ohm link (configuration) | 3 |
| Local strap, not exposed | 2 |
| Power | 22 |
| Power (filtered) | 7 |
| Ground | 14 |
| Total | 144 |

The exposed pad is not a numbered pin. It is GND (datasheet section 2.1) and connects to the module GND plane through a via
array.

| Pin | Pin name | Bank | Side | Function(s) | Disposition | Module net | Connector contact |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | VCC_ONE | - | L | - | Power | 3V3_ENIG | - |
| 2 | VCCA6 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 3 | GND | - | L | - | Ground | GND | - |
| 4 | GND | - | L | - | Ground | GND | - |
| 5 | VCCA3 | - | L | - | Power (filtered) | VCCA_FILT | - |
| 6 | IO | 1A | L | DIFFIO_RX_L1n | Exposed user I/O | IO_B1A_6 | J2-15 |
| 7 | IO | 1A | L | DIFFIO_RX_L1p | Exposed user I/O | IO_B1A_7 | J2-17 |
| 8 | IO | 1A | L | DIFFIO_RX_L3n | Exposed user I/O | IO_B1A_8 | J2-16 |
| 9 | VCCIO1A | - | L | - | Power | 3V3_ENIG | - |
| 10 | IO | 1A | L | DIFFIO_RX_L3p | Exposed user I/O | IO_B1A_10 | J2-18 |
| 11 | IO | 1A | L | DIFFIO_RX_L5n | Exposed user I/O | IO_B1A_11 | J2-21 |
| 12 | IO | 1A | L | DIFFIO_RX_L5p | Exposed user I/O | IO_B1A_12 | J2-23 |
| 13 | IO | 1A | L | DIFFIO_RX_L7n | Exposed user I/O | IO_B1A_13 | J2-22 |
| 14 | IO | 1A | L | DIFFIO_RX_L7p | Exposed user I/O | IO_B1A_14 | J2-24 |
| 15 | IO | 1B | L | JTAGEN | Local strap, not exposed | JTAGEN (local strap) | - |
| 16 | IO | 1B | L | TMS; DIFFIO_RX_L11n | Exposed JTAG | JTAG_TMS | J1-10 |
| 17 | IO | 1B | L | VREFB1N0 | Exposed user I/O | IO_B1B_17 | J2-27 |
| 18 | IO | 1B | L | TCK; DIFFIO_RX_L11p | Exposed JTAG | JTAG_TCK | J1-9 |
| 19 | IO | 1B | L | TDI; DIFFIO_RX_L12n | Exposed JTAG | JTAG_TDI | J1-12 |
| 20 | IO | 1B | L | TDO; DIFFIO_RX_L12p | Exposed JTAG | JTAG_TDO | J1-15 |
| 21 | IO | 1B | L | DIFFIO_RX_L14n | Exposed user I/O | IO_B1B_21 | J2-28 |
| 22 | IO | 1B | L | DIFFIO_RX_L14p | Exposed user I/O | IO_B1B_22 | J2-30 |
| 23 | VCCIO1B | - | L | - | Power | 3V3_ENIG | - |
| 24 | IO | 1B | L | DIFFIO_RX_L16n | Exposed user I/O | IO_B1B_24 | J2-33 |
| 25 | IO | 1B | L | DIFFIO_RX_L16p | Exposed user I/O | IO_B1B_25 | J2-35 |
| 26 | IO | 2 | L | CLK0n; DIFFIO_RX_L18n | Exposed user I/O (clock-capable) | IO_B2_26 | J2-3 |
| 27 | IO | 2 | L | CLK0p; DIFFIO_RX_L18p | Exposed user I/O (clock-capable) | IO_B2_27 | J2-5 |
| 28 | IO | 2 | L | CLK1n; DIFFIO_RX_L20n | Exposed user I/O (clock-capable) | IO_B2_28 | J2-4 |
| 29 | IO | 2 | L | CLK1p; DIFFIO_RX_L20p | Exposed user I/O (clock-capable) | IO_B2_29 | J2-6 |
| 30 | IO | 2 | L | VREFB2N0 | Exposed user I/O | IO_B2_30 | J2-34 |
| 31 | VCCIO2 | - | L | - | Power | 3V3_ENIG | - |
| 32 | IO | 2 | L | PLL_L_CLKOUTn; DIFFIO_RX_L27n | Exposed user I/O (clock-capable) | IO_B2_32 | J2-9 |
| 33 | IO | 2 | L | PLL_L_CLKOUTp; DIFFIO_RX_L27p | Exposed user I/O (clock-capable) | IO_B2_33 | J2-11 |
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
| 48 | IO | 3 | B | VREFB3N0 | Exposed user I/O | IO_B3_48 | J4-15 |
| 49 | VCCIO3 | - | B | - | Power | 3V3_ENIG | - |
| 50 | IO | 3 | B | DIFFIO_TX_RX_B9n | Exposed user I/O | IO_B3_50 | J4-16 |
| 51 | VCC_ONE | - | B | - | Power | 3V3_ENIG | - |
| 52 | IO | 3 | B | DIFFIO_TX_RX_B9p | Exposed user I/O | IO_B3_52 | J4-18 |
| 53 | GND | - | B | - | Ground | GND | - |
| 54 | IO | 3 | B | - | Exposed user I/O | IO_B3_54 | J4-21 |
| 55 | IO | 3 | B | DIFFIO_TX_RX_B12n | Exposed user I/O | IO_B3_55 | J4-22 |
| 56 | IO | 3 | B | DIFFIO_TX_RX_B12p | Exposed user I/O | IO_B3_56 | J4-24 |
| 57 | IO | 3 | B | DIFFIO_TX_RX_B14n | Exposed user I/O | IO_B3_57 | J4-27 |
| 58 | IO | 3 | B | DIFFIO_TX_RX_B14p | Exposed user I/O | IO_B3_58 | J4-29 |
| 59 | IO | 3 | B | DIFFIO_TX_RX_B16n | Exposed user I/O | IO_B3_59 | J4-28 |
| 60 | IO | 3 | B | DIFFIO_TX_RX_B16p | Exposed user I/O | IO_B3_60 | J4-30 |
| 61 | IO | 4 | B | VREFB4N0 | Exposed user I/O | IO_B4_61 | J4-33 |
| 62 | IO | 4 | B | - | Exposed user I/O | IO_B4_62 | J4-34 |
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
| 78 | IO | 5 | R | - | Exposed user I/O | IO_B5_78 | J3-40 |
| 79 | IO | 5 | R | DIFFIO_RX_R7p | Exposed user I/O | IO_B5_79 | J3-36 |
| 80 | IO | 5 | R | VREFB5N0 | Exposed user I/O | IO_B5_80 | J3-39 |
| 81 | IO | 5 | R | DIFFIO_RX_R7n | Exposed user I/O | IO_B5_81 | J3-34 |
| 82 | VCCIO5 | - | R | - | Power | 3V3_ENIG | - |
| 83 | GND | - | R | - | Ground | GND | - |
| 84 | IO | 5 | R | DIFFIO_RX_R11p | Exposed user I/O | IO_B5_84 | J3-35 |
| 85 | IO | 5 | R | DIFFIO_RX_R10p | Exposed user I/O | IO_B5_85 | J3-30 |
| 86 | IO | 5 | R | DIFFIO_RX_R11n | Exposed user I/O | IO_B5_86 | J3-33 |
| 87 | IO | 5 | R | DIFFIO_RX_R10n | Exposed user I/O | IO_B5_87 | J3-28 |
| 88 | IO | 6 | R | CLK2p; DIFFIO_RX_R14p | Exposed user I/O (clock-capable) | IO_B6_88 | J3-5 |
| 89 | IO | 6 | R | CLK2n; DIFFIO_RX_R14n | Exposed user I/O (clock-capable) | IO_B6_89 | J3-3 |
| 90 | IO | 6 | R | CLK3p; DIFFIO_RX_R16p | Exposed user I/O (clock-capable) | IO_B6_90 | J3-6 |
| 91 | IO | 6 | R | CLK3n; DIFFIO_RX_R16n | Exposed user I/O (clock-capable) | IO_B6_91 | J3-4 |
| 92 | IO | 6 | R | DIFFIO_RX_R18p | Exposed user I/O | IO_B6_92 | J3-29 |
| 93 | IO | 6 | R | DIFFIO_RX_R18n | Exposed user I/O | IO_B6_93 | J3-27 |
| 94 | VCCIO6 | - | R | - | Power | 3V3_ENIG | - |
| 95 | GND | - | R | - | Ground | GND | - |
| 96 | IO | 6 | R | DPCLK3; DIFFIO_RX_R26p | Exposed user I/O (clock-capable) | IO_B6_96 | J3-11 |
| 97 | IO | 6 | R | VREFB6N0 | Exposed user I/O | IO_B6_97 | J3-22 |
| 98 | IO | 6 | R | DPCLK2; DIFFIO_RX_R26n | Exposed user I/O (clock-capable) | IO_B6_98 | J3-9 |
| 99 | IO | 6 | R | DIFFIO_RX_R27p | Exposed user I/O | IO_B6_99 | J3-23 |
| 100 | IO | 6 | R | DIFFIO_RX_R28p | Exposed user I/O | IO_B6_100 | J3-18 |
| 101 | IO | 6 | R | DIFFIO_RX_R27n | Exposed user I/O | IO_B6_101 | J3-21 |
| 102 | IO | 6 | R | DIFFIO_RX_R28n | Exposed user I/O | IO_B6_102 | J3-16 |
| 103 | VCCIO6 | - | R | - | Power | 3V3_ENIG | - |
| 104 | GND | - | R | - | Ground | GND | - |
| 105 | IO | 6 | R | DIFFIO_RX_R33p | Exposed user I/O | IO_B6_105 | J3-17 |
| 106 | IO | 6 | R | DIFFIO_RX_R33n | Exposed user I/O | IO_B6_106 | J3-15 |
| 107 | VCCA3 | - | R | - | Power (filtered) | VCCA_FILT | - |
| 108 | VCC_ONE | - | R | - | Power | 3V3_ENIG | - |
| 109 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |
| 110 | IO | 7 | T | DIFFIO_RX_T1p | Exposed user I/O | IO_B7_110 | J1-47 |
| 111 | IO | 7 | T | DIFFIO_RX_T1n | Exposed user I/O | IO_B7_111 | J1-45 |
| 112 | IO | 7 | T | VREFB7N0 | Exposed user I/O | IO_B7_112 | J1-48 |
| 113 | IO | 7 | T | - | Exposed user I/O | IO_B7_113 | J1-46 |
| 114 | IO | 7 | T | - | Exposed user I/O | IO_B7_114 | J1-42 |
| 115 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |
| 116 | GND | - | T | - | Ground | GND | - |
| 117 | VCCIO7 | - | T | - | Power | 3V3_ENIG | - |
| 118 | IO | 7 | T | DIFFIO_RX_T10p | Exposed user I/O | IO_B7_118 | J1-41 |
| 119 | IO | 7 | T | DIFFIO_RX_T10n | Exposed user I/O | IO_B7_119 | J1-39 |
| 120 | IO | 8 | T | DIFFIO_RX_T16p | Exposed user I/O | IO_B8_120 | J1-36 |
| 121 | IO | 8 | T | DEV_CLRn; DIFFIO_RX_T16n | Exposed user I/O | IO_B8_121 | J1-34 |
| 122 | IO | 8 | T | DEV_OE | Exposed user I/O | IO_B8_122 | J1-40 |
| 123 | IO | 8 | T | VREFB8N0 | Exposed user I/O | IO_B8_123 | J1-30 |
| 124 | IO | 8 | T | DIFFIO_RX_T19p | Exposed user I/O | IO_B8_124 | J1-35 |
| 125 | GND | - | T | - | Ground | GND | - |
| 126 | IO | 8 | T | CONFIG_SEL | Local strap, not exposed | CONFIG_SEL (local strap) | - |
| 127 | IO | 8 | T | DIFFIO_RX_T19n | Exposed user I/O | IO_B8_127 | J1-33 |
| 128 | VCCIO8 | - | T | - | Power | 3V3_ENIG | - |
| 129 | Input_only | 8 | T | nCONFIG | Exposed via 0 ohm link (configuration) | CFG_nCONFIG | J1-17 |
| 130 | IO | 8 | T | DIFFIO_RX_T20p | Exposed user I/O | IO_B8_130 | J1-29 |
| 131 | IO | 8 | T | DIFFIO_RX_T20n | Exposed user I/O | IO_B8_131 | J1-27 |
| 132 | IO | 8 | T | DIFFIO_RX_T22p | Exposed user I/O | IO_B8_132 | J1-24 |
| 133 | GND | - | T | - | Ground | GND | - |
| 134 | IO | 8 | T | CRC_ERROR; DIFFIO_RX_T22n | Exposed user I/O | IO_B8_134 | J1-22 |
| 135 | IO | 8 | T | - | Exposed user I/O | IO_B8_135 | J1-28 |
| 136 | IO | 8 | T | nSTATUS; DIFFIO_RX_T24p | Exposed via 0 ohm link (configuration) | CFG_nSTATUS | J1-16 |
| 137 | GND | - | T | - | Ground | GND | - |
| 138 | IO | 8 | T | CONF_DONE; DIFFIO_RX_T24n | Exposed via 0 ohm link (configuration) | CFG_CONF_DONE | J1-18 |
| 139 | VCCIO8 | - | T | - | Power | 3V3_ENIG | - |
| 140 | IO | 8 | T | DIFFIO_RX_T26p | Exposed user I/O | IO_B8_140 | J1-23 |
| 141 | IO | 8 | T | DIFFIO_RX_T26n | Exposed user I/O | IO_B8_141 | J1-21 |
| 142 | GND | - | T | - | Ground | GND | - |
| 143 | VCCA4 | - | T | - | Power (filtered) | VCCA_FILT | - |
| 144 | VCC_ONE | - | T | - | Power | 3V3_ENIG | - |

## 9. Power, VCCA Filter and Bypass Plan

Values are from the datasheet where cited. Capacitor counts and filter parts are proposals; the Intel Pin Connection
Guidelines and PDN guidance are not local (datasheet section 8), so they are marked as assumptions.

| Item | Proposal | Basis |
| --- | --- | --- |
| Supply input | 3V3_ENIG on J1 contacts 3, 4, 5 and 6 (4 x 1.3 A rating) | Entry 17 item 20; Samtec spec line 138 |
| Operating range at the module | 3.135 to 3.465 V for VCC_ONE, VCCA and VCCIO | DS p. 6-7 Table 6 (datasheet section 5.3) |
| VCC_ONE (10 pins) and VCCIO (12 pins) | Direct to 3V3_ENIG (L3 plane) | All banks on one supply (Entry 17 item 20); VCCIO of all banks must be powered in user mode (DS p. 6-7) |
| VCCA (7 pins) | Tied together on local net VCCA_FILT, fed from 3V3_ENIG through a ferrite | "VCCA must be connected to VCC_ONE through a filter" (DS p. 6-7 Table 6 note 1). Tying all VCCA pins together is an assumption (datasheet section 3.3) |
| VCCA ferrite | Candidate `BMC-Q2AY0600M` (600 ohm at 100 MHz, 0805; Consolidated_BOM line 59). Alternative `HI1206P121R-10` (120 ohm, 4.0 A, 1206; line 170) | The SA reference board uses a 600R ferrite (non-authoritative). VCCA current is not local (needs the EPE), so the rating is unchecked |
| Pin bypass, 3V3_ENIG | 22 x 100 nF 0402, one at each VCC_ONE and VCCIO pin. Candidate `CL05B104KB5NNNC` (line 45) | Assumption; matches the SA reference board (22 x 0.1 uF; non-authoritative) |
| Pin bypass, VCCA_FILT | 7 x 100 nF 0402, one at each VCCA pin, plus 1 x 10 uF after the ferrite | Assumption; the SA board uses 6 x 0.1 uF on its 6 VCCA pins |
| Bulk entry bank | 5 x 10 uF X7R 50 V 1206 near J1 in the GRS star pattern. Candidate `CL31B106KBK6PJE` (line 191) | GRS lines 160-163 |
| Exposed pad | GND, via array to L2 | xlsx r148-r150 (datasheet section 2.1); via count needs the package drawing |
| Power-up | Single rail, so VCC_ONE, VCCA and VCCIO ramp together. The ramp must be monotonic without plateaus, 10 ms max (characterised minimum 200 us) | DS p. 6 and p. 8 Table 8 (datasheet section 5.4). Sequencing rules between rails are not local; with one rail they do not arise |

- The GRS CPLD decoupling rule (line 159) covers only MAX II CPLDs. It has no MAX 10 rule yet (Section 17).
- Open points: Items M-8 (3V3 contact count) and M-17 (filter and bypass values) in open-questions-r1.md.

## 10. JTAG and Configuration Bias Plan

The module carries only footprints and passives. "Assumed" means not stated in the local sources and to be confirmed from
the Intel MAX 10 Pin Connection Guidelines and Configuration User Guide (not local; datasheet section 6.2). What the local
SC sources do say: configuration, test and JTAG pins have no programmable weak pull-up in user mode (DS p. 14), and before
and during configuration the I/O pins are pulled up through R_PU, 7 to 34 kohm at 3.3 V (DS p. 15 Table 17).

| Pin | Net and contact | Module parts (proposal) | Basis |
| --- | --- | --- | --- |
| TMS (16) | JTAG_TMS, J1-10 | Pull-up to 3V3_ENIG, candidate 10 kohm `ERJ-2RKF1002X` (line 80), fitted | Assumed. SA board: 10 kohm pull-up (non-authoritative) |
| TDI (19) | JTAG_TDI, J1-12 | Pull-up to 3V3_ENIG, 10 kohm, fitted | Assumed. SA board: 10 kohm pull-up |
| TCK (18) | JTAG_TCK, J1-9 | One pull-up and one pull-down footprint; one fitted (Item M-6) | Assumed. SA board: 10 kohm pull-up; a pull-down is common Intel practice (not in local sources) |
| TDO (20) | JTAG_TDO, J1-15 | Series 0 ohm footprint near the FPGA (`ERJ-2GE0R00X`, line 242), so a series resistor can be fitted later; pull-up footprint DNP | Assumed. SA board: 10 kohm pull-up |
| JTAGEN (15) | Not exposed | Strap footprints to 3V3_ENIG and to GND (0 ohm or resistor), one fitted (Item M-5) | Owner: local with a 0 ohm option (Entry 17 item 18). Function and level assumed |
| nCONFIG (129) | CFG_nCONFIG, J1-17 through a 0 ohm link | Local pull-up to 3V3_ENIG, candidate 10 kohm, fitted; 0 ohm link to J1 (Item M-4) | Assumed. SA board: 2.7 kohm pull-up |
| nSTATUS (136) | CFG_nSTATUS, J1-16 through a 0 ohm link | Local pull-up, candidate 10 kohm, fitted; 0 ohm link to J1 | Assumed. SA board: 2.7 kohm pull-up |
| CONF_DONE (138) | CFG_CONF_DONE, J1-18 through a 0 ohm link | Local pull-up, candidate 10 kohm, fitted; 0 ohm link to J1. No LED on the module (Item M-9) | Assumed. SA board: 2.7 kohm pull-up and an LED through a FET |
| CONFIG_SEL (126) | Not exposed | Strap footprints to 3V3_ENIG and to GND, both DNP until the guidelines are available (Item M-5) | Assumed. SA board: no connection |
| DEV_CLRn (121), DEV_OE (122), CRC_ERROR (134) | IO_B8_121 J1-34, IO_B8_122 J1-40, IO_B8_134 J1-22 | None on the module; the carrier biases them if a design enables those functions (Item M-13) | Assumed. SA board: 2.7 kohm pull-up on DEV_CLRn only |

- The local pull-ups mean the module configures and runs with only J1 power and JTAG connected; a carrier may leave the
  configuration contacts NC.
- JTAG signals use bank 1B, which runs at 3V3_ENIG, so the JTAG interface is 3.3 V. TCK max 25 MHz, derived from tJCP
  40 ns (DS p. 60 Table 51; datasheet section 5.9).
- All values in this table are proposals for owner approval. 2.7 kohm is not in the Consolidated BOM (candidate, owner
  approval needed); 10 kohm and 4.7 kohm already are.

## 11. Clock Placement and Routing

- **Choice:** clocks at the top of the side connectors (Entry 15), not on J1. Reasons:
  - The clock inputs are on package sides L (pins 26-29) and R (pins 88-91), which face J2 and J3. J1 faces side T, which
    has no clock pins (datasheet section 3.6).
  - J1 is already full: 3V3, JTAG, configuration and 20 bank 7/8 I/O use all 32 signal contacts.
  - Each side connector then has its own clocks, so a carrier that uses only one side still gets two clock pairs.
- **Group contents:** J2 positions 2-3 carry CLK0n/p and CLK1n/p (pins 26-29) as two pairs; position 5-6 odd carries
  PLL_L_CLKOUTn/p (32/33). J3 positions 2-3 carry CLK2n/p and CLK3n/p (89/88, 91/90); position 5-6 odd carries
  DPCLK2/DPCLK3 (98/96). The even contacts beside the PLL and DPCLK pairs are RSVD, so no clock segment holds a user I/O.
  GND positions 4 and 7 (both rows) separate the clock group from the I/O.
- **Single-ended use:** the pin-out lists both members of each pair as clock inputs (CLKn and CLKp). Which pin feeds which
  PLL or global clock is not in local sources (Clocking and PLL User Guide). The 10M04SA reference board feeds its 50 MHz
  oscillator to CLK0n, pin 26 (datasheet section 7, non-authoritative). Clock pin capacitance is 6 pF max (DS p. 14
  Table 16). PLL input 5 to 472.5 MHz, duty cycle 40-60% (DS p. 26-27 Table 27).
- **Routing cost:** the clock pins sit in the lower part of side L and the middle of side R, while the clock contacts are at
  the top ends of J2 and J3, so the clock traces cross the fan-out of the other side-L and side-R pins. Proposal: keep the
  clocks on L1 over the L2 GND plane and move the crossing I/O (low-speed banks 1A/1B on J2) to L4 with vias. JTAG to J1
  also crosses the side-L fan-out and can use L4 (25 MHz max). Alternatives: Item M-12.
- Oscillators stay on the carrier (Entry 16 item 19).

## 12. Outline, Mounting, Stack-Up and Keying

Mechanical model used for the drawing and the checks (estimates; the FPGA package drawing is not local):

| Quantity | Value | Basis |
| --- | --- | --- |
| Module outline | 55 x 55 mm | Estimate from the model below |
| Connector courtyard (QTS-025 -A-GP) | 33.65 x 8.12 mm | Library footprint courtyard |
| Courtyard to board edge | 1.0 mm | Assumption |
| J4 inset (keying) | 3.0 mm | Proposal |
| Mounting holes | 4 x M3 at 7.0 mm from each edge (centres at +/-20.5 mm) | GRS Pattern A |
| Hole keep-out radius | 3.25 mm | Assumption |
| FPGA over leads | 22 x 22 mm | Assumption; package drawing not in local sources |
| Smallest courtyard-to-courtyard gap | 1.56 mm | Model result |
| Smallest hole keep-out to courtyard gap | 0.43 mm | Model result |
| FPGA leads to connector courtyard (J1/J2/J3/J4) | 7.4 / 7.4 / 7.4 / 4.4 mm | Model result (fan-out and bypass space) |

- **Stack-up:** GRS standard 4-layer `JLC041621-3313` (GRS lines 81-96; the Encoder Module is listed there): L1 signal and all
  parts, L2 GND, L3 3V3_ENIG, L4 signal plus GND pour. The module is a non-chassis-connected daughterboard, so it has no
  GND_CHASSIS net (GRS lines 330-331).
- **Mounting:** 4 x M3 in GRS Pattern A, 7 mm from both nearest edges (GRS lines 265-276; Pattern A applies to ENC). The hole
  pads stay unconnected, so no extra GND to GND_CHASSIS bond is made (clarifications-r3 item 22). Samtec recommends
  board-to-board standoffs; for the -01 (5 mm) lead style the listed standoff is `XXXX-0515` (Samtec spec lines 384-392).
- **Mounting face:** parts-side down (clarifications-r3 item 22 option (a), which the owner mostly agreed with). The 5 mm stack
  height must clear the tallest module part; the FPGA package height is not local (Item M-10).
- **Carrier view:** the carrier sees the module mirrored left to right, so J2 SIDE-A is on the carrier's right and J3
  SIDE-B on its left (drawing page 4). Carrier QSS footprints must be placed from this mirrored view (Item M-15).
- **Keying:** the owner wants only the connector positions to key the module (Entry 17 item 16). Four identical connectors
  on a square are symmetric under 90-degree turns, so J4 is moved 3 mm towards the centre. The table shows the rotation check
  for the connector set, with and without the inset, and with and without body polarization (the Samtec polarizing section
  is empty in the local spec text, so polarization is unconfirmed):

| J4 inset | Body polarization assumed | Rotations (90/180/270 deg) that map the connector set onto itself | Mis-mate by rotation possible? |
| --- | --- | --- | --- |
| 0 mm | Yes (unconfirmed locally) | None | No |
| 0 mm | No (worst case) | 90, 180, 270 | Yes |
| 3 mm | Yes (unconfirmed locally) | None | No |
| 3 mm | No (worst case) | None | No |

- Samtec warning: "Not recommended for applications in which multiple connectors are mated to a single daughtercard. For
  more information, please contact `IPG@samtec.com`." (`Samtec-qss-qts-product-specification.md:298`). Four connectors per
  module conflict with this note. See Item M-1.

## 13. Carrier Rules

These rules apply to every carrier that uses the module. They are proposals.

- **CR-1 Supply:** supply 3V3_ENIG at 3.135 to 3.465 V at the module contacts, with a monotonic ramp of 10 ms max
  (DS p. 6-8). Connect all four 3V3_ENIG contacts.
- **CR-2 GND:** connect every GND contact and the blade tabs of every QSS footprint to the carrier GND plane.
- **CR-3 Levels:** module I/O are 3.3 V LVTTL/LVCMOS (VIL max 0.8 V, VIH min 1.7 V; DS p. 19 Table 20). Do not drive a module
  pin above 3.6 V DC (recommended VI max, DS p. 8 Table 8). DC output current per pin must stay within 25 mA (absolute
  maximum, DS p. 5 Table 4).
- **CR-4 Power-up state:** from power-up until user mode, every user I/O is pulled up to 3V3 through R_PU (7 to 34 kohm;
  DS p. 15 Table 17). Carrier circuits must be safe with a weak high on every module I/O at power-up.
- **CR-5 Unused pins:** leave unused module contacts NC unless the carrier circuit needs them not to float (Entry 15). RSVD
  contacts are always NC.
- **CR-6 Clocks:** any oscillator is on the carrier and goes to a CLK pin on J2 or J3 (Entry 16 item 19).
- **CR-7 JTAG chain:** the carrier owns the JTAG header and the chain order (TDO of one module to TDI of the next).
- **CR-8 Optional functions:** if a design enables DEV_CLRn, DEV_OE or CRC_ERROR, the carrier provides any bias they need.
- **CR-9 ID pins:** the carrier chooses and biases any ID pins (Entry 16).
- **CR-10 Mating:** mate and unmate the module only with the carrier unpowered (assumption; no hot-plug data for the
  connector set is local).
- **CR-11 Keep-out:** keep the carrier area under the module free of parts taller than the stack height allows.

## 14. Use on the LED PoC Carrier

- **USM stand-in:** about 23 module pins are used (clarifications-r3 item 25); the rest are NC (CR-5).
- **Shared HID:** turned 90 degrees clockwise in the carrier view (Entry 16 item 26). J1 then faces right towards the U/P/J
  power and JTAG strip and the board power input, J3 SIDE-B faces up (Output), J2 SIDE-A faces down (Input) and J4 BOTTOM
  faces the left edge (Input overflow). Drawing page 4 shows this.
- **HID capacity (provisional demand from r3):**

| Function | Module contacts facing it | User I/O available | Demand (provisional) | Result |
| --- | --- | --- | --- | --- |
| Output | J3 SIDE-B | 27 | 24 | Fits, 3 spare |
| Input | J2 SIDE-A + J4 BOTTOM | 20 + 25 = 45 | 48 | 3 short |
| Not Output-facing, available | J1 TOP | 20 | - | Can take the 3 Input functions (Item M-7) |

- The rule "do not move Input functions to Output-facing pins" (clarifications-r3 item 24) still holds: J1 faces neither
  side, so the shortfall can be met from J1 without breaking it.
- The HID-to-USM activity link (`ENC_ACTIVE_N`, Entry 17 item 11) and any other PoC signal are carrier net names mapped to
  module user I/O on the carrier; the module itself stays role-agnostic.

## 15. TEMPEST

TEMPEST review pending (Quinn). Entry 18 records that TEMPEST is informational input, not a requirement. The proposal
already has some features that usually help emissions and coupling: a solid L2 GND plane, a grounded blade in every
connector, GND at every third position, and no clocks generated on the module. Quinn's briefing will say what else could be
provided; nothing here depends on it yet.

## 16. Drawing

| File | Content |
| --- | --- |
| `module-pinout-r1.drawio` | Source drawing, 4 pages |
| `module-pinout-r1-p1.png` | Page 1: module overview in the L1 view, with connector summaries and legend |
| `module-pinout-r1-p2.png` | Page 2: J1 TOP and J2 SIDE-A contact maps |
| `module-pinout-r1-p3.png` | Page 3: J3 SIDE-B and J4 BOTTOM contact maps |
| `module-pinout-r1-p4.png` | Page 4: carrier view (mirrored) and the PoC shared-HID 90-degree rotation |

## 17. Repository Files Flagged (Not Edited)

| File | Why it may need a later change |
| --- | --- |
| `design/Electronics/Controller/Board_Layout.md:89` | "2 center-GND-bar (1/row)" counts contacts 25/26 as the bar; the bar is the blade (Item M-16) |
| `design/Electronics/Stack-Output/Board_Layout.md:46` | "center GND bar at column 13 (pins 25/26)": same wording (Item M-16) |
| `design/Electronics/Encoder_Module/Design_Spec.md`, `Board_Layout.md` | Production MAX II and Hirose design; replaced only at PoC close-out with DECs (clarifications-r3 item 27; Entry 17) |
| `design/Standards/Global_Routing_Spec.md:159` | Decoupling rule covers MAX II only; a MAX 10 rule would be added at close-out |
| `src/Electronics/Library/` | No MAX 10 E144 symbol, footprint or 3D model yet (open-questions-r1.md Item R3-31) |
