# 10M04SCE144I7G - Intel MAX 10 FPGA, 10M04 SC, E144

## Source Reference

- Pin-out workbook (authoritative for every pin number and pin function in this file):
  `.copilot\discussions\max-10-fpga-details\10m04sc_with_OBL\10m04sc.xlsx`, sheet `10M04SC_E144`.
  Row 1 reads "Pin Information for MAX 10 10M04SC Device / Version: 2025-02-18 / E144 Status: Final". Row 2 is the column header,
  rows 3-146 hold the 144 pins and rows 148-150 hold the package note. Sheets `Revision History` and `Reference` were also read.
  The workbook was read with the Python standard library (`zipfile` and `xml.etree.ElementTree`).
- Pin-out PDF (cross-check only): `.copilot\discussions\max-10-fpga-details\10m04sc_with_OBL\10m04sc.pdf`, 25 pages with a text layer.
  The E144 table is on pages 1-4 with the same title, version and status line. Every E144 cell was compared with the workbook (Section 2).
- Archive: `.copilot\discussions\max-10-fpga-details\10m04sc_with_OBL.zip` holds `10m04sc.pdf` and `10m04sc.xlsx`, byte-identical
  (SHA-256) to the extracted copies above; not used separately.
- Family datasheet (authoritative for electrical values):
  `.copilot\discussions\max-10-fpga-details\Intel-Altera_MAX_10_FPGA_Device_Datasheet.pdf`, "Intel MAX 10 FPGA Device Datasheet",
  document 683794, version 2022.10.31, 75 pages, image-only (no text layer). Pages 3-10, 14-16, 18-19, 26-28, 30, 46, 54, 60-64,
  70 and 74 were rendered and transcribed by hand. The PDF page number equals the printed page number.
- Reference-board sources for a third-party MaxProLogic board that uses the 10M04SA device. These are NOT authoritative for this
  SC part and are used only in Section 7:
  - `.copilot\discussions\max-10-fpga-details\EPT_10m04_AF_S2_V4_Schematic.pdf` (page 3: FPGA power, bypass, JTAG, configuration pins, clock)
  - `.copilot\discussions\max-10-fpga-details\MAX_STDAN_FPGA_DEV_SYS_UM_V49.pdf` (pages 8-9: 10M04SA parameter table)
  - `.copilot\discussions\max-10-fpga-details\MAX_FPGA_DEV_SYS_DS_V44.pdf` (board datasheet; similar content, not cited separately)
  - `.copilot\discussions\max-10-fpga-details\MAXPROLOGIC_FPGA_PROJECT_2.7_DVD.zip` and the extracted folder beside it. Files used:
    `MAXPROLOGIC_FPGA_PROJECT_2.7_DVD\Projects_HDL\EPT_10M04_AF_Blinky\EPT_10M04_AF_S2_Top\EPT_10M04_AF_S2_Top.qsf` and
    `MAXPROLOGIC_FPGA_PROJECT_2.7_DVD\Projects_HDL\EPT_10M04_AF_Blinky\EPT_10M04_AF_S2_Top\output_files\EPT_10M04_AF_S2_Top.pin`
- Discussion context (read-only): `.copilot\discussions\keyboard-led-poc-discussion\clarifications-r3.md` (items 15-24 and 30) and
  `.copilot\discussions\keyboard-led-poc-discussion\owner-input-log.md` (Entries 15 and 16).
- Intel MAX 10 FPGA Configuration User Guide, document 683865, current web edition, sections on
  configuration pins, JTAG, and dual-purpose pins:
  `https://www.intel.com/content/www/us/en/docs/programmable/683865/current/max-10-fpga-configuration-user-guide.html`
  (revision/date not exposed by the web shell; accessed 2026-12-01). The Intel page currently redirects to the Altera Documentation and Resources Center.
- Intel MAX 10 FPGA Device Overview, document 683658, current web edition, device ordering information and resources:
  `https://www.intel.com/content/www/us/en/docs/programmable/683658/current/max-10-fpga-device-overview.html`
  (revision/date not exposed by the web shell; accessed 2026-12-01). The Intel page currently redirects to the Altera Documentation and Resources Center.
- Intel MAX 10 FPGA Device Family Pin Connection Guidelines, official Intel/Altera documentation search entry:
  `https://www.intel.com/content/www/us/en/search.html#q=MAX%2010%20Pin%20Connection%20Guidelines`
  document ID PCG-01018, revision/date not exposed (accessed 2026-12-01). The title is confirmed by the local workbook Reference sheet; the document body was not
  retrievable in this session.
- Intel MAX 10 FPGA General Purpose I/O User Guide, official Intel/Altera documentation search entry:
  `https://www.intel.com/content/www/us/en/search.html#q=MAX%2010%20General%20Purpose%20I%2FO%20User%20Guide`
  document ID and revision/date not exposed (accessed 2026-12-01). The document body was not retrievable in this session.
- Intel MAX 10 FPGA Clocking and PLL User Guide, official Intel/Altera documentation search entry:
  `https://www.intel.com/content/www/us/en/search.html#q=MAX%2010%20Clocking%20PLL%20User%20Guide`
  document ID and revision/date not exposed (accessed 2026-12-01). The document body was not retrievable in this session.
- Intel MAX 10 FPGA Power Management User Guide, official Intel/Altera documentation search entry:
  `https://www.intel.com/content/www/us/en/search.html#q=MAX%2010%20Power%20Management%20User%20Guide`
  document ID and revision/date not exposed (accessed 2026-12-01). The document body was not retrievable in this session.
- Intel MAX 10 package and reliability documentation landing page:
  `https://www.intel.com/content/www/us/en/programmable/support/literature/lit-max-10.html`
  document ID and revision/date not exposed (accessed 2026-12-01). The E144 package drawing was not retrievable in this session.
- Official PDF retrieval attempts on 2026-12-01, all attempted and not retrievable (HTTP 403):
  `https://www.intel.com/programmable/technical-pdfs/683865.pdf`,
  `https://www.intel.com/content/dam/www/programmable/us/en/pdfs/literature/hb/max-10/ug_m10_config.pdf`,
  `https://www.intel.com/content/dam/www/programmable/us/en/pdfs/literature/dp/max-10/pcg-01018.pdf`,
  `https://www.intel.com/programmable/technical-pdfs/683658.pdf`,
  `https://www.intel.com/programmable/technical-pdfs/683794.pdf`,
  `https://cdrdv2.intel.com/v1/dl/getContent/683865`,
  `https://cdrdv2.intel.com/v1/dl/getContent/683658`, and
  `https://cdrdv2.intel.com/v1/dl/getContent/683794`.

Status: Hand-written from local Altera/Intel sources plus extracts from Intel online documentation for the keyboard LED PoC and MAX10 Encoder_Module discussion; not yet a production datasheet.

Scope: device 10M04SC in the E144 package only. The other 10M04SC packages in the same workbook (M153, U169, U324) are out of scope.

## Conventions Used in This File

- `xlsx rN` = row N of workbook sheet `10M04SC_E144`.
- `pin PDF p. N` = page N of `10m04sc.pdf`.
- `DS p. N` = page N of the family datasheet (document 683794, version 2022.10.31). Table and note numbers are the datasheet's own.
- `SA ref` = 10M04SA reference-board material. It is never used for SC pin numbers or SC electrical values.
- "Inferred" marks a conclusion drawn by this file that the sources do not state directly.
- "Not in local sources" marks information that has to come from a document that is not yet in the repository (Section 8).
- Units are written in ASCII: ohm, kohm, uA, us, degC.

## 1. Part Number and Device Options

### 1.1 Part Number Decode

The local sources contain no ordering-code table. The family datasheet refers to "Device Ordering Information" in the
Intel MAX 10 FPGA Device Overview, which is not local (DS p. 3). The decode below goes only as far as the sources support.

| Field | Meaning | Basis |
| --- | --- | --- |
| `10M04` | MAX 10 device 10M04 | Workbook title "Pin Information for MAX 10 10M04SC Device" (xlsx r1) |
| `S` | Not decoded in local sources. Inferred: single supply device. | The E144 pin-out is supplied only through `VCC_ONE`, `VCCA1`-`VCCA6` and `VCCIOx` pins (Section 3.3). `VCC_ONE` is the core supply name used for single supply devices (DS p. 4 Table 2; DS p. 6 Table 6); dual supply devices use `VCC`, `VCCD_PLL`, `VCCA_ADC` and `VCCINT` instead (DS p. 4-5 Table 3). |
| `C` | Not decoded in local sources. Inferred: no ADC on this option. | The SC E144 pin-out lists no ADC pin function. In the 10M04SA reference `.pin` file, pins 3, 4 and 5 are `ANAIN1`, `REFGND` and `ADC_VREF`; in the SC workbook they are `GND`, `GND` and `VCCA3` (xlsx r104, r105, r132). |
| `E144` | 144-pin package code | Sheet `10M04SC_E144`, column header `E144` (xlsx r2). The package has an exposed ground pad (xlsx r148-r150). Package type name, outline and land pattern are not in local authoritative sources (SA ref user manual p. 8 calls the 10M04SAE144C8G "an EQFP 144 pin package"). |
| `I7` | Industrial temperature grade, speed grade 7 | DS p. 3 Table 1 lists -I6, -I7 and -I8 as the industrial grades. Industrial junction temperature range: -40 to 100 degC (DS p. 8 Table 8). |
| `G` | Not in local sources | - |

### 1.2 Device Option Summary

| Item | 10M04SC E144 value | Source |
| --- | --- | --- |
| Signal pins (user I/O upper bound) | 101 (100 `IO` and 1 `Input_only`) | xlsx; counted in Section 3.1 |
| ADC | No ADC pin function in the pin-out. Inferred: not available on this option. The family datasheet lists 10M04 among the "ADC IP core devices" without distinguishing the SC option. | xlsx; DS p. 9 |
| Internal oscillator | 55 min / 82 typ / 116 max MHz; duty cycle approximately 45% to 55% | DS p. 30 Table 32 |
| User flash memory (UFM) | Size: not in local authoritative sources. UFM clock for 10M04: parallel interface 5 to 116 MHz; serial interface 3.43 to 7.25 MHz | DS p. 30 Table 33 |
| Configuration flash (CFM) | Uncompressed `.rbf` CFM data size for 10M04: 1,540,000 bits without memory initialization; 1,880,000 bits with memory initialization. Number of configuration images: not in local authoritative sources. | DS p. 61 Table 54 |
| Flash endurance | 10,000 erase/program cycles with 20 years data retention at 85 degC, or 10,000 cycles with 10 years retention at 100 degC | DS p. 8 Table 9 |
| Logic elements, block memory, multipliers, PLL count | Not in local authoritative sources | SA ref user manual p. 8-9 gives, for the 10M04SA only: 4,000 LEs, 189 Kb block memory, 16-156 KB user flash, 20 18x18 multipliers, 2 PLLs, dual internal configuration, 8-channel 1 MSa/s ADC, 101 I/O |
| Grade | -I7: industrial temperature grade, speed grade 7 | DS p. 3 Table 1 |

## 2. E144 Pin Table

One row per package pin, sorted by pin number (the workbook lists the pins in bank order, not pin order). All cells are copied
verbatim from sheet `10M04SC_E144`; an empty workbook cell is shown as `-`. `Side (inferred)` is added by this file (Section 4).
`xlsx row` is the workbook row and `PDF p.` is the page of `10m04sc.pdf` that holds the same pin.

Programmatic check: the table below has 144 data rows and each pin number 1-144 appears exactly once. For every pin, all
eight data columns (Bank Number, VREF, Pin Name/Function, Optional Function(s), Configuration Function, Dedicated Tx/Rx Channel,
Emulated LVDS Output Channel, IO Performance) were compared between the workbook and the E144 table on pin PDF pages 1-4
(38, 38, 38 and 30 pins per page): 0 mismatches.

| Pin | Pin Name/Function | Bank Number | VREF | Optional Function(s) | Configuration Function | Dedicated Tx/Rx Channel | Emulated LVDS Output Channel | IO Performance | Side (inferred) | xlsx row | PDF p. |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | VCC_ONE | - | - | - | - | - | - | - | L | 146 | 4 |
| 2 | VCCA6 | - | - | - | - | - | - | - | L | 136 | 4 |
| 3 | GND | - | - | - | - | - | - | - | L | 104 | 3 |
| 4 | GND | - | - | - | - | - | - | - | L | 105 | 3 |
| 5 | VCCA3 | - | - | - | - | - | - | - | L | 132 | 4 |
| 6 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L1n | DIFFOUT_L1n | Low_Speed | L | 3 | 1 |
| 7 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L1p | DIFFOUT_L1p | Low_Speed | L | 4 | 1 |
| 8 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L3n | DIFFOUT_L3n | Low_Speed | L | 5 | 1 |
| 9 | VCCIO1A | - | - | - | - | - | - | - | L | 118 | 4 |
| 10 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L3p | DIFFOUT_L3p | Low_Speed | L | 6 | 1 |
| 11 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L5n | DIFFOUT_L5n | Low_Speed | L | 7 | 1 |
| 12 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L5p | DIFFOUT_L5p | Low_Speed | L | 8 | 1 |
| 13 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L7n | DIFFOUT_L7n | Low_Speed | L | 9 | 1 |
| 14 | IO | 1A | VREFB1N0 | - | - | DIFFIO_RX_L7p | DIFFOUT_L7p | Low_Speed | L | 10 | 1 |
| 15 | IO | 1B | VREFB1N0 | - | JTAGEN | - | - | Low_Speed | L | 11 | 1 |
| 16 | IO | 1B | VREFB1N0 | - | TMS | DIFFIO_RX_L11n | DIFFOUT_L11n | Low_Speed | L | 12 | 1 |
| 17 | IO | 1B | VREFB1N0 | VREFB1N0 | - | - | - | Low_Speed | L | 13 | 1 |
| 18 | IO | 1B | VREFB1N0 | - | TCK | DIFFIO_RX_L11p | DIFFOUT_L11p | Low_Speed | L | 14 | 1 |
| 19 | IO | 1B | VREFB1N0 | - | TDI | DIFFIO_RX_L12n | DIFFOUT_L12n | Low_Speed | L | 15 | 1 |
| 20 | IO | 1B | VREFB1N0 | - | TDO | DIFFIO_RX_L12p | DIFFOUT_L12p | Low_Speed | L | 16 | 1 |
| 21 | IO | 1B | VREFB1N0 | - | - | DIFFIO_RX_L14n | DIFFOUT_L14n | Low_Speed | L | 17 | 1 |
| 22 | IO | 1B | VREFB1N0 | - | - | DIFFIO_RX_L14p | DIFFOUT_L14p | Low_Speed | L | 18 | 1 |
| 23 | VCCIO1B | - | - | - | - | - | - | - | L | 119 | 4 |
| 24 | IO | 1B | VREFB1N0 | - | - | DIFFIO_RX_L16n | DIFFOUT_L16n | Low_Speed | L | 19 | 1 |
| 25 | IO | 1B | VREFB1N0 | - | - | DIFFIO_RX_L16p | DIFFOUT_L16p | Low_Speed | L | 20 | 1 |
| 26 | IO | 2 | VREFB2N0 | CLK0n | - | DIFFIO_RX_L18n | DIFFOUT_L18n | High_Speed | L | 21 | 1 |
| 27 | IO | 2 | VREFB2N0 | CLK0p | - | DIFFIO_RX_L18p | DIFFOUT_L18p | High_Speed | L | 22 | 1 |
| 28 | IO | 2 | VREFB2N0 | CLK1n | - | DIFFIO_RX_L20n | DIFFOUT_L20n | High_Speed | L | 23 | 1 |
| 29 | IO | 2 | VREFB2N0 | CLK1p | - | DIFFIO_RX_L20p | DIFFOUT_L20p | High_Speed | L | 24 | 1 |
| 30 | IO | 2 | VREFB2N0 | VREFB2N0 | - | - | - | High_Speed | L | 25 | 1 |
| 31 | VCCIO2 | - | - | - | - | - | - | - | L | 120 | 4 |
| 32 | IO | 2 | VREFB2N0 | PLL_L_CLKOUTn | - | DIFFIO_RX_L27n | DIFFOUT_L27n | High_Speed | L | 26 | 1 |
| 33 | IO | 2 | VREFB2N0 | PLL_L_CLKOUTp | - | DIFFIO_RX_L27p | DIFFOUT_L27p | High_Speed | L | 27 | 1 |
| 34 | VCCA2 | - | - | - | - | - | - | - | L | 131 | 4 |
| 35 | VCCA1 | - | - | - | - | - | - | - | L | 130 | 4 |
| 36 | VCC_ONE | - | - | - | - | - | - | - | L | 141 | 4 |
| 37 | VCC_ONE | - | - | - | - | - | - | - | B | 140 | 4 |
| 38 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B1n | DIFFOUT_B1n | High_Speed | B | 28 | 1 |
| 39 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B1p | DIFFOUT_B1p | High_Speed | B | 29 | 1 |
| 40 | VCCIO3 | - | - | - | - | - | - | - | B | 122 | 4 |
| 41 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B3n | DIFFOUT_B3n | High_Speed | B | 30 | 1 |
| 42 | GND | - | - | - | - | - | - | - | B | 111 | 3 |
| 43 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B3p | DIFFOUT_B3p | High_Speed | B | 31 | 1 |
| 44 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B5n | DIFFOUT_B5n | High_Speed | B | 32 | 1 |
| 45 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B5p | DIFFOUT_B5p | High_Speed | B | 33 | 1 |
| 46 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B7n | DIFFOUT_B7n | High_Speed | B | 34 | 1 |
| 47 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B7p | DIFFOUT_B7p | High_Speed | B | 35 | 1 |
| 48 | IO | 3 | VREFB3N0 | VREFB3N0 | - | - | - | High_Speed | B | 37 | 1 |
| 49 | VCCIO3 | - | - | - | - | - | - | - | B | 121 | 4 |
| 50 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B9n | DIFFOUT_B9n | High_Speed | B | 36 | 1 |
| 51 | VCC_ONE | - | - | - | - | - | - | - | B | 139 | 4 |
| 52 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B9p | DIFFOUT_B9p | High_Speed | B | 38 | 1 |
| 53 | GND | - | - | - | - | - | - | - | B | 110 | 3 |
| 54 | IO | 3 | VREFB3N0 | - | - | - | - | High_Speed | B | 39 | 1 |
| 55 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B12n | DIFFOUT_B12n | High_Speed | B | 40 | 1 |
| 56 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B12p | DIFFOUT_B12p | High_Speed | B | 41 | 2 |
| 57 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B14n | DIFFOUT_B14n | High_Speed | B | 42 | 2 |
| 58 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B14p | DIFFOUT_B14p | High_Speed | B | 43 | 2 |
| 59 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B16n | DIFFOUT_B16n | High_Speed | B | 44 | 2 |
| 60 | IO | 3 | VREFB3N0 | - | - | DIFFIO_TX_RX_B16p | DIFFOUT_B16p | High_Speed | B | 45 | 2 |
| 61 | IO | 4 | VREFB4N0 | VREFB4N0 | - | - | - | High_Speed | B | 46 | 2 |
| 62 | IO | 4 | VREFB4N0 | - | - | - | - | High_Speed | B | 47 | 2 |
| 63 | GND | - | - | - | - | - | - | - | B | 109 | 3 |
| 64 | IO | 4 | VREFB4N0 | - | - | DIFFIO_TX_RX_B23n | DIFFOUT_B23n | High_Speed | B | 48 | 2 |
| 65 | IO | 4 | VREFB4N0 | - | - | DIFFIO_TX_RX_B23p | DIFFOUT_B23p | High_Speed | B | 49 | 2 |
| 66 | IO | 4 | VREFB4N0 | - | - | - | - | High_Speed | B | 50 | 2 |
| 67 | VCCIO4 | - | - | - | - | - | - | - | B | 123 | 4 |
| 68 | GND | - | - | - | - | - | - | - | B | 108 | 3 |
| 69 | IO | 4 | VREFB4N0 | - | - | DIFFIO_TX_RX_B27n | DIFFOUT_B27n | High_Speed | B | 51 | 2 |
| 70 | IO | 4 | VREFB4N0 | - | - | DIFFIO_TX_RX_B27p | DIFFOUT_B27p | High_Speed | B | 52 | 2 |
| 71 | VCCA5 | - | - | - | - | - | - | - | B | 135 | 4 |
| 72 | VCC_ONE | - | - | - | - | - | - | - | B | 138 | 4 |
| 73 | VCC_ONE | - | - | - | - | - | - | - | R | 137 | 4 |
| 74 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R2p | DIFFOUT_R2p | High_Speed | R | 54 | 2 |
| 75 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R1p | DIFFOUT_R1p | High_Speed | R | 53 | 2 |
| 76 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R2n | DIFFOUT_R2n | High_Speed | R | 56 | 2 |
| 77 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R1n | DIFFOUT_R1n | High_Speed | R | 55 | 2 |
| 78 | IO | 5 | VREFB5N0 | - | - | - | - | High_Speed | R | 58 | 2 |
| 79 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R7p | DIFFOUT_R7p | High_Speed | R | 57 | 2 |
| 80 | IO | 5 | VREFB5N0 | VREFB5N0 | - | - | - | High_Speed | R | 60 | 2 |
| 81 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R7n | DIFFOUT_R7n | High_Speed | R | 59 | 2 |
| 82 | VCCIO5 | - | - | - | - | - | - | - | R | 124 | 4 |
| 83 | GND | - | - | - | - | - | - | - | R | 107 | 3 |
| 84 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R11p | DIFFOUT_R11p | High_Speed | R | 62 | 2 |
| 85 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R10p | DIFFOUT_R10p | High_Speed | R | 61 | 2 |
| 86 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R11n | DIFFOUT_R11n | High_Speed | R | 64 | 2 |
| 87 | IO | 5 | VREFB5N0 | - | - | DIFFIO_RX_R10n | DIFFOUT_R10n | High_Speed | R | 63 | 2 |
| 88 | IO | 6 | VREFB6N0 | CLK2p | - | DIFFIO_RX_R14p | DIFFOUT_R14p | High_Speed | R | 65 | 2 |
| 89 | IO | 6 | VREFB6N0 | CLK2n | - | DIFFIO_RX_R14n | DIFFOUT_R14n | High_Speed | R | 66 | 2 |
| 90 | IO | 6 | VREFB6N0 | CLK3p | - | DIFFIO_RX_R16p | DIFFOUT_R16p | High_Speed | R | 67 | 2 |
| 91 | IO | 6 | VREFB6N0 | CLK3n | - | DIFFIO_RX_R16n | DIFFOUT_R16n | High_Speed | R | 68 | 2 |
| 92 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R18p | DIFFOUT_R18p | High_Speed | R | 69 | 2 |
| 93 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R18n | DIFFOUT_R18n | High_Speed | R | 70 | 2 |
| 94 | VCCIO6 | - | - | - | - | - | - | - | R | 125 | 4 |
| 95 | GND | - | - | - | - | - | - | - | R | 106 | 3 |
| 96 | IO | 6 | VREFB6N0 | DPCLK3 | - | DIFFIO_RX_R26p | DIFFOUT_R26p | High_Speed | R | 71 | 2 |
| 97 | IO | 6 | VREFB6N0 | VREFB6N0 | - | - | - | High_Speed | R | 72 | 2 |
| 98 | IO | 6 | VREFB6N0 | DPCLK2 | - | DIFFIO_RX_R26n | DIFFOUT_R26n | High_Speed | R | 73 | 2 |
| 99 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R27p | DIFFOUT_R27p | High_Speed | R | 74 | 2 |
| 100 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R28p | DIFFOUT_R28p | High_Speed | R | 75 | 2 |
| 101 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R27n | DIFFOUT_R27n | High_Speed | R | 76 | 2 |
| 102 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R28n | DIFFOUT_R28n | High_Speed | R | 77 | 2 |
| 103 | VCCIO6 | - | - | - | - | - | - | - | R | 126 | 4 |
| 104 | GND | - | - | - | - | - | - | - | R | 117 | 4 |
| 105 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R33p | DIFFOUT_R33p | High_Speed | R | 78 | 2 |
| 106 | IO | 6 | VREFB6N0 | - | - | DIFFIO_RX_R33n | DIFFOUT_R33n | High_Speed | R | 79 | 3 |
| 107 | VCCA3 | - | - | - | - | - | - | - | R | 133 | 4 |
| 108 | VCC_ONE | - | - | - | - | - | - | - | R | 145 | 4 |
| 109 | VCC_ONE | - | - | - | - | - | - | - | T | 144 | 4 |
| 110 | IO | 7 | VREFB7N0 | - | - | DIFFIO_RX_T1p | DIFFOUT_T1p | High_Speed | T | 80 | 3 |
| 111 | IO | 7 | VREFB7N0 | - | - | DIFFIO_RX_T1n | DIFFOUT_T1n | High_Speed | T | 81 | 3 |
| 112 | IO | 7 | VREFB7N0 | VREFB7N0 | - | - | - | High_Speed | T | 82 | 3 |
| 113 | IO | 7 | VREFB7N0 | - | - | - | - | High_Speed | T | 83 | 3 |
| 114 | IO | 7 | VREFB7N0 | - | - | - | - | High_Speed | T | 84 | 3 |
| 115 | VCC_ONE | - | - | - | - | - | - | - | T | 143 | 4 |
| 116 | GND | - | - | - | - | - | - | - | T | 116 | 3 |
| 117 | VCCIO7 | - | - | - | - | - | - | - | T | 127 | 4 |
| 118 | IO | 7 | VREFB7N0 | - | - | DIFFIO_RX_T10p | DIFFOUT_T10p | High_Speed | T | 85 | 3 |
| 119 | IO | 7 | VREFB7N0 | - | - | DIFFIO_RX_T10n | DIFFOUT_T10n | High_Speed | T | 86 | 3 |
| 120 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T16p | DIFFOUT_T16p | Low_Speed | T | 87 | 3 |
| 121 | IO | 8 | VREFB8N0 | - | DEV_CLRn | DIFFIO_RX_T16n | DIFFOUT_T16n | Low_Speed | T | 88 | 3 |
| 122 | IO | 8 | VREFB8N0 | - | DEV_OE | - | - | Low_Speed | T | 89 | 3 |
| 123 | IO | 8 | VREFB8N0 | VREFB8N0 | - | - | - | Low_Speed | T | 90 | 3 |
| 124 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T19p | DIFFOUT_T19p | Low_Speed | T | 92 | 3 |
| 125 | GND | - | - | - | - | - | - | - | T | 115 | 3 |
| 126 | IO | 8 | VREFB8N0 | - | CONFIG_SEL | - | - | Low_Speed | T | 91 | 3 |
| 127 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T19n | DIFFOUT_T19n | Low_Speed | T | 94 | 3 |
| 128 | VCCIO8 | - | - | - | - | - | - | - | T | 129 | 4 |
| 129 | Input_only | 8 | VREFB8N0 | - | nCONFIG | - | - | Low_Speed | T | 93 | 3 |
| 130 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T20p | DIFFOUT_T20p | Low_Speed | T | 95 | 3 |
| 131 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T20n | DIFFOUT_T20n | Low_Speed | T | 96 | 3 |
| 132 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T22p | DIFFOUT_T22p | Low_Speed | T | 97 | 3 |
| 133 | GND | - | - | - | - | - | - | - | T | 114 | 3 |
| 134 | IO | 8 | VREFB8N0 | - | CRC_ERROR | DIFFIO_RX_T22n | DIFFOUT_T22n | Low_Speed | T | 98 | 3 |
| 135 | IO | 8 | VREFB8N0 | - | - | - | - | Low_Speed | T | 99 | 3 |
| 136 | IO | 8 | VREFB8N0 | - | nSTATUS | DIFFIO_RX_T24p | DIFFOUT_T24p | Low_Speed | T | 100 | 3 |
| 137 | GND | - | - | - | - | - | - | - | T | 113 | 3 |
| 138 | IO | 8 | VREFB8N0 | - | CONF_DONE | DIFFIO_RX_T24n | DIFFOUT_T24n | Low_Speed | T | 101 | 3 |
| 139 | VCCIO8 | - | - | - | - | - | - | - | T | 128 | 4 |
| 140 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T26p | DIFFOUT_T26p | Low_Speed | T | 102 | 3 |
| 141 | IO | 8 | VREFB8N0 | - | - | DIFFIO_RX_T26n | DIFFOUT_T26n | Low_Speed | T | 103 | 3 |
| 142 | GND | - | - | - | - | - | - | - | T | 112 | 3 |
| 143 | VCCA4 | - | - | - | - | - | - | - | T | 134 | 4 |
| 144 | VCC_ONE | - | - | - | - | - | - | - | T | 142 | 4 |

### 2.1 Exposed Pad

The exposed pad is not a numbered pin in the workbook. It is described only by the package note:

| Pad | Function | Source |
| --- | --- | --- |
| Exposed pad (bottom of package) | Ground. "The E144-pin package has an exposed ground pad at the bottom of the package. The exposed ground pad is used for electrical connectivity and not for thermal purposes. You must connect the exposed ground pad to the ground plane of the PCB." | xlsx r148-r150; pin PDF p. 4 |

### 2.2 Pin-Out Revision Notes

The workbook `Revision History` sheet records these E144-relevant changes: 2014-09-22 initial release; 2014-12-15 `BOOT_SEL` renamed
to `CONFIG_SEL` and differential pair names removed from pins for non-differential function support; 2015-05-08 note added to the E144
pin list; 2016-12-23 I/O performance removed for single-ended pins; 2017-02-21 rebranded as Intel; 2025-02-18 I/O performance updated
for single-ended I/O. The `Reference` sheet points to the "MAX 10 FPGA Device Family Pin Connection Guidelines" (not local).

## 3. Derived Summaries

All tables in this section were generated from the pin table in Section 2 and checked against it programmatically.

### 3.1 Pin Type Totals

| Pin type | Count | Pins |
| --- | --- | --- |
| `IO` | 100 | 6-8, 10-22, 24-30, 32, 33, 38, 39, 41, 43-48, 50, 52, 54-62, 64-66, 69, 70, 74-81, 84-93, 96-102, 105, 106, 110-114, 118-124, 126, 127, 130-132, 134-136, 138, 140, 141 |
| `Input_only` | 1 | 129 |
| `VCC_ONE` | 10 | 1, 36, 37, 51, 72, 73, 108, 109, 115, 144 |
| VCCA (VCCA1-VCCA6) | 7 | 2, 5, 34, 35, 71, 107, 143 |
| VCCIO (VCCIO1A-VCCIO8) | 12 | 9, 23, 31, 40, 49, 67, 82, 94, 103, 117, 128, 139 |
| `GND` | 14 | 3, 4, 42, 53, 63, 68, 83, 95, 104, 116, 125, 133, 137, 142 |
| Total | 144 | 1-144 |

Signal pins (`IO` and `Input_only`): 101. Supply and ground pins: 43. Exposed pad: ground (Section 2.1).

### 3.2 I/O Banks

| Bank | Side (inferred) | Signal pin span | Signal pins | VCCIO pins | VREF group | VREF pin | IO Performance | Clock/PLL/DPCLK pins | JTAG/config pins |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1A | L | 6-14 | 8 | 9 | VREFB1N0 | 17 (in bank 1B) | Low_Speed | - | - |
| 1B | L | 15-25 | 10 | 23 | VREFB1N0 | 17 | Low_Speed | - | 15 JTAGEN; 16 TMS; 18 TCK; 19 TDI; 20 TDO |
| 2 | L | 26-33 | 7 | 31 | VREFB2N0 | 30 | High_Speed | 26 CLK0n; 27 CLK0p; 28 CLK1n; 29 CLK1p; 32 PLL_L_CLKOUTn; 33 PLL_L_CLKOUTp | - |
| 3 | B | 38-60 | 18 | 40, 49 | VREFB3N0 | 48 | High_Speed | - | - |
| 4 | B | 61-70 | 7 | 67 | VREFB4N0 | 61 | High_Speed | - | - |
| 5 | R | 74-87 | 12 | 82 | VREFB5N0 | 80 | High_Speed | - | - |
| 6 | R | 88-106 | 15 | 94, 103 | VREFB6N0 | 97 | High_Speed | 88 CLK2p; 89 CLK2n; 90 CLK3p; 91 CLK3n; 96 DPCLK3; 98 DPCLK2 | - |
| 7 | T | 110-119 | 7 | 117 | VREFB7N0 | 112 | High_Speed | - | - |
| 8 | T | 120-141 | 17 | 128, 139 | VREFB8N0 | 123 | Low_Speed | - | 121 DEV_CLRn; 122 DEV_OE; 126 CONFIG_SEL; 129 nCONFIG; 134 CRC_ERROR; 136 nSTATUS; 138 CONF_DONE |

`Signal pin span` is the lowest and highest signal pin number in the bank; supply and ground pins are interleaved within it.

Notes:

- `IO Performance` is `Low_Speed` for banks 1A, 1B and 8 and `High_Speed` for all other banks (xlsx column I). The family datasheet
  gives separate LVDS receiver limits for "high-speed I/O performance pin" and "low-speed I/O performance pin" (DS p. 54 Table 46).
- VCCIO pins carry no bank number in the workbook; the bank is taken from the pin name (`VCCIO1A`, `VCCIO1B`, `VCCIO2` ... `VCCIO8`).
  Banks 1A and 1B have separate VCCIO pins. Supported VCCIO levels are in Section 5.3. Per-bank I/O standard restrictions are not in local sources.
- There are eight VREF groups (`VREFB1N0` to `VREFB8N0`, xlsx column C). Banks 1A and 1B share group `VREFB1N0`, whose VREF pin
  (17) is in bank 1B; every other bank has its own group. Each VREF pin is an ordinary `IO` pin with `VREFBxN0` as optional function.
  When a VREF pin is used as a regular I/O, its Fmax is reduced because of the higher pin capacitance: 48 pF left/right/top, 50 pF
  bottom (DS p. 14 Table 16 and note 11).

### 3.3 Power and Ground Pins

| Net (pin name) | Bank | Pins | Count | Sides (inferred) |
| --- | --- | --- | --- | --- |
| `VCC_ONE` | - | 1, 36, 37, 51, 72, 73, 108, 109, 115, 144 | 10 | L, B, R, T |
| `VCCA1` | - | 35 | 1 | L |
| `VCCA2` | - | 34 | 1 | L |
| `VCCA3` | - | 5, 107 | 2 | L, R |
| `VCCA4` | - | 143 | 1 | T |
| `VCCA5` | - | 71 | 1 | B |
| `VCCA6` | - | 2 | 1 | L |
| `VCCIO1A` | 1A | 9 | 1 | L |
| `VCCIO1B` | 1B | 23 | 1 | L |
| `VCCIO2` | 2 | 31 | 1 | L |
| `VCCIO3` | 3 | 40, 49 | 2 | B |
| `VCCIO4` | 4 | 67 | 1 | B |
| `VCCIO5` | 5 | 82 | 1 | R |
| `VCCIO6` | 6 | 94, 103 | 2 | R |
| `VCCIO7` | 7 | 117 | 1 | T |
| `VCCIO8` | 8 | 128, 139 | 2 | T |
| `GND` | - | 3, 4, 42, 53, 63, 68, 83, 95, 104, 116, 125, 133, 137, 142 | 14 | L, B, R, T |

Notes:

- `VCCA3` appears on two pins (5 and 107), so there are seven VCCA pins with six names.
- "VCCA must be connected to VCC_ONE through a filter." (DS p. 6-7, Table 6 note 1). Filter values are not in local sources.
- "VCCIO for all I/O banks must be powered up during user mode because VCCIO I/O banks are used for the ADC and I/O functionalities."
  (DS p. 6-7, Table 6 note 2).
- Whether all VCCA pins must be tied together on this single supply E144 device is not stated in local sources. The only related text
  is a revision-history entry for the dual supply table: "This note is not valid: All VCCA pins must be connected together for EQFP
  package." (DS p. 74, version 2015.01.23).
- The exposed pad is ground (Section 2.1).

### 3.3.1 Vendor connection guidance for this SC device

The following is the usable connection guidance for the Encoder_Module and LED PoC. It keeps the
local family-datasheet requirement separate from conclusions that require the unavailable Pin
Connection Guidelines.

| Topic | Connection guidance | Source |
| --- | --- | --- |
| VCC_ONE | Tie all ten VCC_ONE pins to the regulated 3.3 V rail. No Intel decoupling source was retrieved. Third-party board practice (Section 7) is 22 x 0.1 uF plus 2 x 10 uF on 3V3. | SC pin workbook xlsx r3-r146; third-party schematic Section 7 |
| VCCA1-VCCA6 | The seven VCCA pins are shown in the SC pinout, but Intel's local sources do not state whether all must be tied together on this SC E144 device. The family datasheet states: "VCCA must be connected to VCC_ONE through a filter." Tying all VCCA pins on one filtered net is third-party board practice: ferrite FB2 rated 600R/0.5A from 3V3 and 6 x 0.1 uF. | DS p. 6-7 Table 6 note 1 and p. 74 revision history; SC pin workbook xlsx r3-r146; third-party schematic Section 7 |
| VCCIO | Power every VCCIO bank in user mode. For 3.3 V LVCMOS/LVTTL, use 3.3 V VCCIO within 3.135 V to 3.465 V. | DS p. 6-8 Table 6 |
| Exposed pad | Connect the exposed ground pad to the PCB ground plane. It is an electrical ground connection, not a thermal pad requirement. | SC pin workbook xlsx r148-r150; pin PDF p. 4 |
| VREF pins | A VREF pin is an ordinary I/O when not assigned as a VREF input. If a bank uses a VREF-requiring standard, connect that bank's VREF pin to the required reference voltage and do not also use it as user I/O. If no VREF standard is used, leave the pin available as I/O or reserve it according to the Quartus unused-pin policy. | SC pin workbook xlsx column C; DS p. 14 Table 16 note 11; General Purpose I/O User Guide search entry |
| Unused user I/O | Set unused pins with the Quartus unused-pin assignment. The family datasheet documents the programmable weak pull-up only for ordinary I/O, not configuration, test, or JTAG pins. | DS p. 14-15; General Purpose I/O User Guide search entry |
| Decoupling | No Intel source retrieved. Third-party board practice (Section 7) is 22 x 0.1 uF plus 2 x 10 uF on 3V3 and 6 x 0.1 uF on VCCA. Do not treat these quantities as an Intel requirement. | Third-party schematic Section 7; Intel Pin Connection Guidelines PDF attempted, not retrievable |

The family datasheet states: "VCCA must be connected to VCC_ONE through a filter." (DS p. 6-7,
Table 6 note 1.) Intel's local sources do not state whether all VCCA pins must be tied together
on this SC E144 device. The only related text is the withdrawn dual-supply note: "This note is
not valid: All VCCA pins must be connected together for EQFP package." (DS p. 74, revision
history, version 2015.01.23.) Tying all VCCA pins on one filtered net, using ferrite FB2 rated
600R/0.5A from 3V3 and 6 x 0.1 uF, is third-party board practice only.
Owner question (PoC Part 3 Item 17): the family datasheet requires a filter between VCC_ONE and
VCCA; the value is not in the datasheet.

### 3.4 JTAG Pins

| Pin | Configuration Function | Pin Name/Function | Bank Number | Side (inferred) | Dedicated Tx/Rx Channel | xlsx row |
| --- | --- | --- | --- | --- | --- | --- |
| 15 | JTAGEN | IO | 1B | L | - | 11 |
| 16 | TMS | IO | 1B | L | DIFFIO_RX_L11n | 12 |
| 18 | TCK | IO | 1B | L | DIFFIO_RX_L11p | 14 |
| 19 | TDI | IO | 1B | L | DIFFIO_RX_L12n | 15 |
| 20 | TDO | IO | 1B | L | DIFFIO_RX_L12p | 16 |

- JTAGEN and the four JTAG pins sit in bank 1B (`Low_Speed`) on side L (inferred), pins 15-20. Pin 17 between them is the bank 1B
  VREF pin (`VREFB1N0`, user I/O).
- TMS and TCK are the n and p members of pair `DIFFIO_RX_L11`; TDI and TDO are the n and p members of `DIFFIO_RX_L12`. JTAGEN has no
  differential function.
- JTAGEN behaviour, required external pull resistors and the JTAG signalling level rule are not in local sources (Section 6.2; see Section 6.3 for the online findings).

### 3.5 Configuration and Status Pins

| Pin | Configuration Function | Pin Name/Function | Bank Number | Side (inferred) | Dedicated Tx/Rx Channel | xlsx row |
| --- | --- | --- | --- | --- | --- | --- |
| 121 | DEV_CLRn | IO | 8 | T | DIFFIO_RX_T16n | 88 |
| 122 | DEV_OE | IO | 8 | T | - | 89 |
| 126 | CONFIG_SEL | IO | 8 | T | - | 91 |
| 129 | nCONFIG | Input_only | 8 | T | - | 93 |
| 134 | CRC_ERROR | IO | 8 | T | DIFFIO_RX_T22n | 98 |
| 136 | nSTATUS | IO | 8 | T | DIFFIO_RX_T24p | 100 |
| 138 | CONF_DONE | IO | 8 | T | DIFFIO_RX_T24n | 101 |

- All seven sit in bank 8 (`Low_Speed`) on side T (inferred), pins 121-138.
- Each is listed with pin name `IO` (nCONFIG: `Input_only`) plus a configuration function. Whether each may be used as user I/O in user
  mode, and which functions only exist when enabled in Quartus, is not stated in local sources.
- nSTATUS (136) and CONF_DONE (138) are the p and n members of `DIFFIO_RX_T24`; DEV_CLRn (121) is the n member of `DIFFIO_RX_T16`;
  CRC_ERROR (134) is the n member of `DIFFIO_RX_T22`.

### 3.6 Clock and PLL Pins

| Pin | Optional Function(s) | Pin Name/Function | Bank Number | Side (inferred) | Dedicated Tx/Rx Channel | IO Performance | xlsx row |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 26 | CLK0n | IO | 2 | L | DIFFIO_RX_L18n | High_Speed | 21 |
| 27 | CLK0p | IO | 2 | L | DIFFIO_RX_L18p | High_Speed | 22 |
| 28 | CLK1n | IO | 2 | L | DIFFIO_RX_L20n | High_Speed | 23 |
| 29 | CLK1p | IO | 2 | L | DIFFIO_RX_L20p | High_Speed | 24 |
| 32 | PLL_L_CLKOUTn | IO | 2 | L | DIFFIO_RX_L27n | High_Speed | 26 |
| 33 | PLL_L_CLKOUTp | IO | 2 | L | DIFFIO_RX_L27p | High_Speed | 27 |
| 88 | CLK2p | IO | 6 | R | DIFFIO_RX_R14p | High_Speed | 65 |
| 89 | CLK2n | IO | 6 | R | DIFFIO_RX_R14n | High_Speed | 66 |
| 90 | CLK3p | IO | 6 | R | DIFFIO_RX_R16p | High_Speed | 67 |
| 91 | CLK3n | IO | 6 | R | DIFFIO_RX_R16n | High_Speed | 68 |
| 96 | DPCLK3 | IO | 6 | R | DIFFIO_RX_R26p | High_Speed | 71 |
| 98 | DPCLK2 | IO | 6 | R | DIFFIO_RX_R26n | High_Speed | 73 |

- Dedicated clock inputs exist only in bank 2 (`CLK0`, `CLK1`; side L, inferred) and bank 6 (`CLK2`, `CLK3`; side R, inferred).
  Sides B and T have no clock input pins. The family datasheet notes that 10M40 and 10M50 have dual-purpose clock input pins in the
  top and bottom banks (DS p. 14 Table 16 note 12); the 10M04SC E144 pin-out has none there.
- The pin order inside a clock pair differs by side. On side L the n pin has the lower number (26 = `CLK0n`, 27 = `CLK0p`); on side R
  the p pin has the lower number (88 = `CLK2p`, 89 = `CLK2n`).
- Clock input pin capacitance: 6 pF max (`CCLKLRT`, left/right/top dual-purpose clock input pins; DS p. 14 Table 16).
- `PLL_L_CLKOUTp` (33) and `PLL_L_CLKOUTn` (32) are the only PLL output pins in the E144 pin-out. `DPCLK3` (96) and `DPCLK2` (98) are on
  side R. The `DPCLK` function is not defined in local sources.
- Single-ended clock input levels follow the bank I/O standard (Section 5.6). PLL input limits are in Section 5.7.

### 3.7 Differential Pairs

| Pair | Side letter | Bank Number | p pin | n pin | Pin gap | IO Performance | Optional/configuration functions on the pair |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DIFFIO_RX_L1 | L | 1A | 7 | 6 | 1 | Low_Speed | - |
| DIFFIO_RX_L3 | L | 1A | 10 | 8 | 2 | Low_Speed | - |
| DIFFIO_RX_L5 | L | 1A | 12 | 11 | 1 | Low_Speed | - |
| DIFFIO_RX_L7 | L | 1A | 14 | 13 | 1 | Low_Speed | - |
| DIFFIO_RX_L11 | L | 1B | 18 | 16 | 2 | Low_Speed | 18 TCK; 16 TMS |
| DIFFIO_RX_L12 | L | 1B | 20 | 19 | 1 | Low_Speed | 20 TDO; 19 TDI |
| DIFFIO_RX_L14 | L | 1B | 22 | 21 | 1 | Low_Speed | - |
| DIFFIO_RX_L16 | L | 1B | 25 | 24 | 1 | Low_Speed | - |
| DIFFIO_RX_L18 | L | 2 | 27 | 26 | 1 | High_Speed | 27 CLK0p; 26 CLK0n |
| DIFFIO_RX_L20 | L | 2 | 29 | 28 | 1 | High_Speed | 29 CLK1p; 28 CLK1n |
| DIFFIO_RX_L27 | L | 2 | 33 | 32 | 1 | High_Speed | 33 PLL_L_CLKOUTp; 32 PLL_L_CLKOUTn |
| DIFFIO_TX_RX_B1 | B | 3 | 39 | 38 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B3 | B | 3 | 43 | 41 | 2 | High_Speed | - |
| DIFFIO_TX_RX_B5 | B | 3 | 45 | 44 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B7 | B | 3 | 47 | 46 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B9 | B | 3 | 52 | 50 | 2 | High_Speed | - |
| DIFFIO_TX_RX_B12 | B | 3 | 56 | 55 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B14 | B | 3 | 58 | 57 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B16 | B | 3 | 60 | 59 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B23 | B | 4 | 65 | 64 | 1 | High_Speed | - |
| DIFFIO_TX_RX_B27 | B | 4 | 70 | 69 | 1 | High_Speed | - |
| DIFFIO_RX_R2 | R | 5 | 74 | 76 | 2 | High_Speed | - |
| DIFFIO_RX_R1 | R | 5 | 75 | 77 | 2 | High_Speed | - |
| DIFFIO_RX_R7 | R | 5 | 79 | 81 | 2 | High_Speed | - |
| DIFFIO_RX_R11 | R | 5 | 84 | 86 | 2 | High_Speed | - |
| DIFFIO_RX_R10 | R | 5 | 85 | 87 | 2 | High_Speed | - |
| DIFFIO_RX_R14 | R | 6 | 88 | 89 | 1 | High_Speed | 88 CLK2p; 89 CLK2n |
| DIFFIO_RX_R16 | R | 6 | 90 | 91 | 1 | High_Speed | 90 CLK3p; 91 CLK3n |
| DIFFIO_RX_R18 | R | 6 | 92 | 93 | 1 | High_Speed | - |
| DIFFIO_RX_R26 | R | 6 | 96 | 98 | 2 | High_Speed | 96 DPCLK3; 98 DPCLK2 |
| DIFFIO_RX_R27 | R | 6 | 99 | 101 | 2 | High_Speed | - |
| DIFFIO_RX_R28 | R | 6 | 100 | 102 | 2 | High_Speed | - |
| DIFFIO_RX_R33 | R | 6 | 105 | 106 | 1 | High_Speed | - |
| DIFFIO_RX_T1 | T | 7 | 110 | 111 | 1 | High_Speed | - |
| DIFFIO_RX_T10 | T | 7 | 118 | 119 | 1 | High_Speed | - |
| DIFFIO_RX_T16 | T | 8 | 120 | 121 | 1 | Low_Speed | 121 DEV_CLRn |
| DIFFIO_RX_T19 | T | 8 | 124 | 127 | 3 | Low_Speed | - |
| DIFFIO_RX_T20 | T | 8 | 130 | 131 | 1 | Low_Speed | - |
| DIFFIO_RX_T22 | T | 8 | 132 | 134 | 2 | Low_Speed | 134 CRC_ERROR |
| DIFFIO_RX_T24 | T | 8 | 136 | 138 | 2 | Low_Speed | 136 nSTATUS; 138 CONF_DONE |
| DIFFIO_RX_T26 | T | 8 | 140 | 141 | 1 | Low_Speed | - |

Pairs per side letter: L 11, B 10, R 12, T 8; total 41 pairs on 82 pins.

- Pair names come from the `Dedicated Tx/Rx Channel` column. Every pair has exactly one p and one n pin, and the
  `Emulated LVDS Output Channel` column carries the same pair name (`DIFFOUT_...`) on the same pins (checked programmatically).
- Only the `DIFFIO_TX_RX_B...` pairs (banks 3 and 4) include a transmitter in the name. "True LVDS transmitter is only supported at the
  bottom I/O banks." (DS p. 46 Table 41). "LVDS receivers are supported at all banks." (DS p. 54 Table 46). The column names themselves
  are not defined in local sources.
- `Pin gap` is the difference between the p and n pin numbers; several pairs are not on adjacent pins.

Signal pins with no differential function (19): 15, 17, 30, 48, 54, 61, 62, 66, 78, 80, 97, 112, 113, 114, 122, 123, 126, 129, 135.
These include JTAGEN (15), all eight VREF pins, DEV_OE (122), CONFIG_SEL (126) and nCONFIG (129).

### 3.8 General-Purpose User I/O Count

| Scenario | Pins removed | User I/O left |
| --- | --- | --- |
| Upper bound: all signal pins (`IO` and `Input_only`) | - | 101 |
| JTAG kept for JTAG: TMS 16, TCK 18, TDI 19, TDO 20 | 4 | 97 |
| As above, and JTAGEN (15) reserved | 1 | 96 |
| As above, and nCONFIG (129), nSTATUS (136), CONF_DONE (138), CONFIG_SEL (126) reserved | 4 | 92 |
| As above, and DEV_CLRn (121), DEV_OE (122), CRC_ERROR (134) reserved | 3 | 89 |

Assumptions:

- The Encoder_Module brings JTAG out on its top connector (owner-input-log Entry 15), so the four JTAG pins are not counted as user I/O.
- JTAGEN behaviour is not in local sources, so pin 15 is treated as reserved until the Pin Connection Guidelines are available.
- nCONFIG, nSTATUS, CONF_DONE and CONFIG_SEL are treated as reserved because their user-mode reuse is not in local sources.
  A conservative planning figure is therefore 92 user I/O, or 89 if the optional DEV_CLRn, DEV_OE and CRC_ERROR functions are enabled.
- The 8 VREF pins, 8 clock input pins, 2 PLL output pins and 2 DPCLK pins are counted as user I/O in every scenario.

## 4. Package Edge Mapping (E144)

The local sources contain no package outline drawing, no pin-1 marker position and no statement of the pin counting direction.
The side assignment below is inferred and must be confirmed against the Intel package outline drawing before a KiCad symbol or
footprint is drawn.

Evidence for the inference:

1. A quad package with 144 pins has 36 pins per side.
2. The side letter in each `Dedicated Tx/Rx Channel` name (`L`, `B`, `R`, `T`) changes only at the 36-pin boundaries. All 82
   differential pins agree with 1-36 = L, 37-72 = B, 73-108 = R and 109-144 = T (0 conflicts, checked programmatically).
3. Only the `B` pairs (banks 3 and 4) are `DIFFIO_TX_RX`, and the family datasheet places true LVDS transmitters only in the bottom
   I/O banks (DS p. 46 Table 41; DS p. 14 Table 16 note 9). So `B` is bottom, and by extension `L`, `R` and `T` are Intel's left,
   right and top.
4. The pins on either side of each 36-pin boundary (1, 36, 37, 72, 73, 108, 109 and 144) are all `VCC_ONE`, a symmetric pattern
   that fits 36-pin sides.

If Intel's left, bottom, right and top are the package sides seen from the top (marking side), the pins run counter-clockwise from
pin 1 at the top end of the left side, which is the usual quad flat package convention. That last step is an assumption.

| Side (inferred) | Pins | Banks | Signal pins | Clock inputs | PLL out / DPCLK | JTAG/config | VREF pins | VCC_ONE | VCCA | VCCIO | GND |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| L | 1-36 | 1A, 1B, 2 | 25 | 26 CLK0n; 27 CLK0p; 28 CLK1n; 29 CLK1p | 32 PLL_L_CLKOUTn; 33 PLL_L_CLKOUTp | 15 JTAGEN; 16 TMS; 18 TCK; 19 TDI; 20 TDO | 17, 30 | 1, 36 | 2, 5, 34, 35 | 9, 23, 31 | 3, 4 |
| B | 37-72 | 3, 4 | 25 | - | - | - | 48, 61 | 37, 51, 72 | 71 | 40, 49, 67 | 42, 53, 63, 68 |
| R | 73-108 | 5, 6 | 27 | 88 CLK2p; 89 CLK2n; 90 CLK3p; 91 CLK3n | 96 DPCLK3; 98 DPCLK2 | - | 80, 97 | 73, 108 | 107 | 82, 94, 103 | 83, 95, 104 |
| T | 109-144 | 7, 8 | 24 | - | - | 121 DEV_CLRn; 122 DEV_OE; 126 CONFIG_SEL; 129 nCONFIG; 134 CRC_ERROR; 136 nSTATUS; 138 CONF_DONE | 112, 123 | 109, 115, 144 | 143 | 117, 128, 139 | 116, 125, 133, 137, 142 |

Observations for Encoder_Module connector planning (inferred sides; these are not design decisions):

- The dedicated clock inputs sit on two opposite sides: L (pins 26-29) and R (pins 88-91). Sides B and T carry no clock inputs.
- JTAGEN and the JTAG pins are grouped on side L (pins 15-20). nCONFIG, nSTATUS, CONF_DONE and the other configuration functions
  are on side T (pins 121-138).
- Every side carries VCC_ONE, VCCA, VCCIO and GND pins.
- Banks 1A, 1B and 8 (`Low_Speed`) occupy most of sides L and T; banks 3 and 4 on side B are the only ones with true LVDS transmitters.

## 5. Electrical Characteristics (Family Datasheet)

All values in this section are transcribed by hand from the image-only family datasheet and re-checked against the rendered page.
No digit was illegible on the pages used. Only the rows relevant to a single supply 10M04 at 3.3 V (and the other single-ended VCCIO
levels) are reproduced.

### 5.1 Speed and Temperature Grades

DS p. 3 Table 1 lists the commercial grades -C7 and -C8, the industrial grades -I6, -I7 and -I8, and the automotive grades -A6 and -A7.
-C8 is the slowest and -I6 the fastest. The -I8 grade applies only to 10M04, 10M08 and 10M16. This part is -I7.

### 5.2 Absolute Maximum Ratings

| Symbol | Parameter | Min | Max | Unit | Source |
| --- | --- | --- | --- | --- | --- |
| VCC_ONE | Supply voltage for core and periphery through on-die voltage regulator | -0.5 | 3.9 | V | DS p. 4 Table 2 |
| VCCIO | Supply voltage for input and output buffers | -0.5 | 3.9 | V | DS p. 4 Table 2 |
| VCCA | Supply voltage for phase-locked loop (PLL) regulator and analog-to-digital converter (ADC) block (analog) | -0.5 | 3.9 | V | DS p. 4 Table 2 |
| VI | DC input voltage | -0.5 | 4.12 | V | DS p. 5 Table 4 |
| IOUT | DC output current per pin | -25 | 25 | mA | DS p. 5 Table 4 |
| TSTG | Storage temperature | -65 | 150 | degC | DS p. 5 Table 4 |
| TJ | Operating junction temperature | -40 | 125 | degC | DS p. 5 Table 4 |

"During transitions, input signals may overshoot to the voltage listed in the following table and undershoot to -2.0 V for input
currents less than 100 mA and periods shorter than 20 ns." The overshoot duration is a percentage of high time over the lifetime of
the device; a DC signal is equivalent to 100% duty cycle (DS p. 5).

| Overshoot condition (V) | Overshoot duration as % of high time (11.4-year time frame) | Source |
| --- | --- | --- |
| 4.12 | 100.0 | DS p. 5 Table 5 |
| 4.17 | 11.7 | DS p. 5 Table 5 |
| 4.22 | 7.1 | DS p. 5 Table 5 |
| 4.27 | 4.3 | DS p. 5 Table 5 |
| 4.32 | 2.6 | DS p. 6 Table 5 (continued) |
| 4.37 | 1.6 | DS p. 6 Table 5 (continued) |
| 4.42 | 1.0 | DS p. 6 Table 5 (continued) |
| 4.47 | 0.6 | DS p. 6 Table 5 (continued) |
| 4.52 | 0.3 | DS p. 6 Table 5 (continued) |
| 4.57 | 0.2 | DS p. 6 Table 5 (continued) |

### 5.3 Recommended Operating Conditions (Single Supply Devices)

| Symbol | Condition | Min | Typ | Max | Unit | Source |
| --- | --- | --- | --- | --- | --- | --- |
| VCC_ONE | 3.0 V supply | 2.85 | 3.0 | 3.15 | V | DS p. 6 Table 6 |
| VCC_ONE | 3.3 V supply | 3.135 | 3.3 | 3.465 | V | DS p. 6 Table 6 |
| VCCA | 3.0 V supply | 2.85 | 3.0 | 3.15 | V | DS p. 7 Table 6 |
| VCCA | 3.3 V supply | 3.135 | 3.3 | 3.465 | V | DS p. 7 Table 6 |
| VCCIO | 3.3 V | 3.135 | 3.3 | 3.465 | V | DS p. 6 Table 6 |
| VCCIO | 3.0 V | 2.85 | 3 | 3.15 | V | DS p. 6 Table 6 |
| VCCIO | 2.5 V | 2.375 | 2.5 | 2.625 | V | DS p. 6 Table 6 |
| VCCIO | 1.8 V | 1.71 | 1.8 | 1.89 | V | DS p. 6 Table 6 |
| VCCIO | 1.5 V | 1.425 | 1.5 | 1.575 | V | DS p. 6 Table 6 |
| VCCIO | 1.35 V | 1.2825 | 1.35 | 1.4175 | V | DS p. 6 Table 6 |
| VCCIO | 1.2 V | 1.14 | 1.2 | 1.26 | V | DS p. 7 Table 6 |
| VCCIO | 1.0 V | 0.95 | 1.0 | 1.05 | V | DS p. 7 Table 6 |
| VI | DC input voltage | -0.5 | - | 3.6 | V | DS p. 8 Table 8 |
| VO | Output voltage for I/O pins | 0 | - | VCCIO | V | DS p. 8 Table 8 |
| TJ | Commercial | 0 | - | 85 | degC | DS p. 8 Table 8 |
| TJ | Industrial (this part) | -40 (note 6) | - | 100 | degC | DS p. 8 Table 8 |
| TJ | Automotive | -40 (note 6) | - | 125 | degC | DS p. 8 Table 8 |
| tRAMP | Power supply ramp time | See note 7 | - | 10 | ms | DS p. 8 Table 8 |
| IDiode | Magnitude of DC current across PCI clamp diode when enabled | - | - | 10 | mA | DS p. 8 Table 8 |

- Table 6 note 1: "VCCA must be connected to VCC_ONE through a filter." Note 2: VCCIO for all I/O banks must be powered up during
  user mode (DS p. 6-7).
- Table 8 note 6: -40 degC applies only to Start of Test, when the device is powered on; the device does not stay at the minimum
  junction temperature for a long time (DS p. 8).
- Table 8 note 7: there is no absolute minimum ramp time; Intel characterized the minimum ramp time at 200 us (DS p. 8).
- 1.0 V LVCMOS is supported only in specific devices (DS p. 19 Table 20 note 14, which refers to the GPIO User Guide, not local).

### 5.4 Power-Up, Ramp and Power-On Reset

- "Power supply ramps must all be strictly monotonic, without plateaus." (DS p. 6).
- Ramp time: 10 ms max; no absolute minimum, characterized minimum 200 us (DS p. 8 Table 8 and note 7).
- POR delay: not in this datasheet version. The revision history for version 2016.05.02 records "Removed standard POR and fast POR
  specifications", the change of the tRAMP maximum from 3 ms to 10 ms, and "Removed POR Delay Specifications for Intel MAX 10 Devices
  table" (DS p. 70).
- Power-up sequencing between VCC_ONE, VCCA and VCCIO: not in local sources.
- Hot socketing, per I/O pin: DC current 300 uA max; AC current 8 mA max (DS p. 15 Table 18). The AC value assumes an I/O ramp rate
  of 10 ns or more; for faster ramps, the pin current is C dv/dt, where C is the I/O pin capacitance (DS p. 15 note 13).
- Supply currents: not given. Power is estimated with the Early Power Estimator (EPE) or the Quartus Power Analyzer (DS p. 9).

### 5.5 I/O Leakage, Bus Hold, Pull-Up and Capacitance

| Symbol | Parameter | Condition | Min | Max | Unit | Source |
| --- | --- | --- | --- | --- | --- | --- |
| II | Input pin leakage current | VI = 0 V to VCCIOMAX | -10 | 10 | uA | DS p. 9 Table 10 |
| IOZ | Tristated I/O pin leakage current | VO = 0 V to VCCIOMAX | -10 | 10 | uA | DS p. 9 Table 10 |

The 10 uA leakage limit applies when the internal clamping diode is off; a higher current can be observed when the diode is on (DS p. 9).
DS p. 9 also gives an ADC I/O hot-socket leakage of up to 1.8 mA for ADC devices (ADC I/O pins in bank 1A); the SC pin-out has no ADC pins.

Bus hold: "Each I/O pin has an option to enable bus hold in user mode. Bus hold is always disabled in configuration mode." (DS p. 10).

| VCCIO | Bus-hold low sustaining current min (uA) | Bus-hold high sustaining current min (uA) | Bus-hold low overdrive current max (uA) | Bus-hold high overdrive current max (uA) | Trip point (V) | Source |
| --- | --- | --- | --- | --- | --- | --- |
| 3.3 V | 70 | -70 | 500 | -500 | 0.8 to 2 | DS p. 10 Table 12 |
| 3.0 V | 70 | -70 | 500 | -500 | 0.8 to 2 | DS p. 10 Table 12 |
| 2.5 V | 50 | -50 | 300 | -300 | 0.7 to 1.7 | DS p. 10 Table 12 |
| 1.8 V | 30 | -30 | 200 | -200 | 0.68 to 1.07 | DS p. 10 Table 12 |
| 1.5 V | 12 | -12 | 175 | -175 | 0.375 to 1.125 | DS p. 10 Table 12 |
| 1.2 V | 8 | -8 | 125 | -125 | 0.3 to 0.9 | DS p. 10 Table 12 |

Sustaining current is specified with VIN beyond the VIL max / VIH min threshold; overdrive current with 0 V < VIN < VCCIO (DS p. 10 Table 12).

Weak pull-up: "All I/O pins, except configuration, test, and JTAG pins, have an option to enable weak pull-up." (DS p. 14).
Table 17 defines R_PU as the "Value of I/O pin (dedicated and dual-purpose) pull-up resistor before and during configuration, as well
as user mode if the programmable pull-up resistor option is enabled." (DS p. 15).

| VCCIO (+/-5%) | R_PU min (kohm) | R_PU typ (kohm) | R_PU max (kohm) | Source |
| --- | --- | --- | --- | --- |
| 3.3 V | 7 | 12 | 34 | DS p. 15 Table 17 |
| 3.0 V | 8 | 13 | 37 | DS p. 15 Table 17 |
| 2.5 V | 10 | 15 | 46 | DS p. 15 Table 17 |
| 1.8 V | 16 | 25 | 75 | DS p. 15 Table 17 |
| 1.5 V | 20 | 36 | 106 | DS p. 15 Table 17 |
| 1.2 V | 33 | 82 | 179 | DS p. 15 Table 17 |

Pull-up values may be lower if an external source drives the pin higher than VCCIO (DS p. 15 Table 17 note).

Default state of user I/O (from the two statements above): before and during configuration the I/O pins are pulled up to VCCIO through
R_PU, and bus hold is disabled. In user mode, the weak pull-up and bus hold are per-pin options. The state of unused pins in user mode is
a Quartus setting and is not specified in local authoritative sources.

| Symbol | Pin type | Max (pF) | Source |
| --- | --- | --- | --- |
| CIOB | Input capacitance on bottom I/O pins | 8 | DS p. 14 Table 16 |
| CIOLRT | Input capacitance on left/right/top I/O pins | 7 | DS p. 14 Table 16 |
| CLVDSB | Bottom I/O pins with dedicated LVDS output (note 9) | 8 | DS p. 14 Table 16 |
| CADCL | Left I/O pins with ADC input (note 10); no ADC pins on SC | 9 | DS p. 14 Table 16 |
| CVREFLRT | Left/right/top dual-purpose VREF pin, used as VREF or user I/O (note 11) | 48 | DS p. 14 Table 16 |
| CVREFB | Bottom dual-purpose VREF pin, used as VREF or user I/O (note 11) | 50 | DS p. 14 Table 16 |
| CCLKB | Bottom dual-purpose clock input pins (note 12) | 7 | DS p. 14 Table 16 |
| CCLKLRT | Left/right/top dual-purpose clock input pins (note 12) | 6 | DS p. 14 Table 16 |

Schmitt trigger input is supported on all I/O pins (DS p. 15). Hysteresis VHYS min: 180 mV at VCCIO 3.3 V, 150 mV at 2.5 V,
120 mV at 1.8 V, 110 mV at 1.5 V (DS p. 16 Table 19).

### 5.6 Single-Ended I/O DC Levels

For minimum voltage values use the minimum VCCIO values; for maximum voltage values use the maximum VCCIO values. Timing closure
analysis is required to find the maximum achievable frequency of general purpose I/O standards (DS p. 18). The current strength
setting must meet the IOL and IOH values listed; a lower setting may not meet the specification (DS p. 19).

| I/O standard | VCCIO min/typ/max (V) | VIL min/max (V) | VIH min/max (V) | VOL max (V) | VOH min (V) | IOL (mA) | IOH (mA) | Source |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 3.3 V LVTTL | 3.135 / 3.3 / 3.465 | -0.3 / 0.8 | 1.7 / 3.6 | 0.45 | 2.4 | 4 | -4 | DS p. 19 Table 20 |
| 3.3 V LVCMOS | 3.135 / 3.3 / 3.465 | -0.3 / 0.8 | 1.7 / 3.6 | 0.2 | VCCIO - 0.2 | 2 | -2 | DS p. 19 Table 20 |
| 3.0 V LVTTL | 2.85 / 3 / 3.15 | -0.3 / 0.8 | 1.7 / VCCIO + 0.3 | 0.45 | 2.4 | 4 | -4 | DS p. 19 Table 20 |
| 3.0 V LVCMOS | 2.85 / 3 / 3.15 | -0.3 / 0.8 | 1.7 / VCCIO + 0.3 | 0.2 | VCCIO - 0.2 | 0.1 | -0.1 | DS p. 19 Table 20 |
| 2.5 V LVTTL and LVCMOS | 2.375 / 2.5 / 2.625 | -0.3 / 0.7 | 1.7 / VCCIO + 0.3 | 0.4 | 2 | 1 | -1 | DS p. 19 Table 20 |
| 3.3 V Schmitt Trigger | 3.135 / 3.3 / 3.465 | -0.3 / 0.8 | 1.7 / VCCIO + 0.3 | - | - | - | - | DS p. 19 Table 20 |

Per-pin DC output current absolute maximum is +/-25 mA (DS p. 5 Table 4). Per-bank or per-package current limits are not in local sources.

### 5.7 Clock Tree, PLL and Clock Inputs

Clock tree performance for 10M04 (DS p. 26 Table 26): -I6 450 MHz; -A6 and -C7 416 MHz; -I7 416 MHz; -A7 382 MHz; -C8 and -I8 402 MHz.

| Symbol | Parameter | Min | Typ | Max | Unit | Source |
| --- | --- | --- | --- | --- | --- | --- |
| fIN | Input clock frequency (note 30) | 5 | - | 472.5 | MHz | DS p. 26 Table 27 |
| fINPFD | Phase frequency detector (PFD) input frequency | 5 | - | 325 | MHz | DS p. 26 Table 27 |
| fVCO | PLL internal voltage-controlled oscillator (VCO) operating range | 600 | - | 1300 | MHz | DS p. 27 Table 27 |
| fINDUTY | Input clock duty cycle | 40 | - | 60 | % | DS p. 27 Table 27 |
| tINJITTER_CCJ | Input clock cycle-to-cycle jitter, FINPFD >= 100 MHz (note 32) | - | - | 0.15 | UI | DS p. 27 Table 27 |
| tINJITTER_CCJ | Input clock cycle-to-cycle jitter, FINPFD < 100 MHz (note 32) | - | - | +/-750 | ps | DS p. 27 Table 27 |
| fOUT_EXT | PLL output frequency for external clock output | - | - | 472.5 | MHz | DS p. 27 Table 27 |
| fOUT | PLL output frequency to global clock, -7 speed grade | - | - | 450 | MHz | DS p. 27 Table 27 |
| tOUTDUTY | Duty cycle for external clock output, duty cycle set to 50% | 45 | 50 | 55 | % | DS p. 27 Table 27 |
| tLOCK | Time required to lock from end of device configuration | - | - | 1 | ms | DS p. 27 Table 27 |
| tDLOCK | Time required to lock dynamically (after switchover, reconfiguring any non-post-scale counters or delays, or when areset is deasserted) | - | - | 1 | ms | DS p. 27 Table 27 |
| tOUTJITTER_PERIOD_IO | Regular I/O period jitter, FOUT >= 100 MHz / FOUT < 100 MHz | - | - | 650 ps / 75 mUI | - | DS p. 27 Table 27 |
| tOUTJITTER_CCJ_IO | Regular I/O cycle-to-cycle jitter, FOUT >= 100 MHz / FOUT < 100 MHz | - | - | 650 ps / 75 mUI | - | DS p. 27 Table 27 |
| tARESET | Minimum pulse width on areset signal | 10 | - | - | ns | DS p. 28 Table 27 |
| fSCANCLK | scanclk frequency | - | - | 100 | MHz | DS p. 28 Table 27 |
| tOUTJITTER_PERIOD_DEDCLK | Dedicated clock output period jitter (single supply), FOUT >= 100 MHz / FOUT < 100 MHz | - | - | 660 ps / 66 mUI | - | DS p. 28 Table 28 |
| tOUTJITTER_CCJ_DEDCLK | Dedicated clock output cycle-to-cycle jitter (single supply), FOUT >= 100 MHz / FOUT < 100 MHz | - | - | 660 ps / 66 mUI | - | DS p. 28 Table 28 |

- Table 27 note 30: "This parameter is limited in the Intel Quartus Prime software by the I/O maximum frequency. The maximum I/O
  frequency is different for each I/O standard." (DS p. 26).
- Table 27 note 32: "A high input jitter directly affects the PLL output jitter. To have low PLL output clock jitter, you must provide
  a clean clock source, which is less than 200 ps." (DS p. 27).
- Clock input pins use the single-ended DC levels of Section 5.6 when used single-ended. Pin capacitance is in Section 5.5.
- LVDS rates for -C7/-I7 single supply devices: true LVDS transmitter (bottom banks only) up to 290 Mbps (x1 mode, input clock up to
  290 MHz; DS p. 46 Table 41). LVDS receiver on a high-speed I/O performance pin up to 290 Mbps; on a low-speed I/O performance pin
  up to 200 Mbps (DS p. 54 Table 46).

### 5.8 Internal Oscillator, UFM and Watchdog

| Item (10M04) | Min | Typ | Max | Unit | Source |
| --- | --- | --- | --- | --- | --- |
| Internal oscillator frequency (duty cycle approximately 45% to 55%) | 55 | 82 | 116 | MHz | DS p. 30 Table 32 |
| UFM parallel interface clock (derived from a user clock, note 35) | 5 | - | 116 | MHz | DS p. 30 Table 33 |
| UFM serial interface clock (1/16 of the internal oscillator, note 36) | 3.43 | - | 7.25 | MHz | DS p. 30 Table 33 |
| User watchdog internal oscillator frequency | 3.4 | 5.1 | 7.3 | MHz | DS p. 61 Table 53 |

### 5.9 JTAG Timing

"The values are based on CL = 10 pF of TDO." "The affected Boundary Scan Test (BST) instructions are SAMPLE/PRELOAD, EXTEST, INTEST,
and CHECK_STATUS." (DS p. 60 Table 51).

| Symbol | Parameter | Non-BST and non-CONFIG_IO (ns) | BST and CONFIG_IO (ns) | Source |
| --- | --- | --- | --- | --- |
| tJCP | TCK clock period, min | 40 | 50 | DS p. 60 Table 51 |
| tJCH | TCK clock high time, min | 20 | 25 | DS p. 60 Table 51 |
| tJCL | TCK clock low time, min | 20 | 25 | DS p. 60 Table 51 |
| tJPSU_TDI | JTAG port setup time (TDI), min | 2 | 2 | DS p. 60 Table 51 |
| tJPSU_TMS | JTAG port setup time (TMS), min | 3 | 3 | DS p. 60 Table 51 |
| tJPH | JTAG port hold time, min | 10 | 10 | DS p. 60 Table 51 |
| tJPCO | JTAG port clock to output, max, VCCIO 3.3/3.0/2.5 V | 15 | 18 | DS p. 60 Table 51 |
| tJPCO | JTAG port clock to output, max, VCCIO 1.8/1.5 V | 17 | 20 | DS p. 60 Table 51 |
| tJPZX | JTAG port high impedance to valid output, max, VCCIO 3.3/3.0/2.5 V and 1.8/1.5 V | 15 / 17 | 15 / 17 | DS p. 60 Table 51 |
| tJPXZ | JTAG port valid output to high impedance, max, VCCIO 3.3/3.0/2.5 V and 1.8/1.5 V | 15 / 17 | 15 / 17 | DS p. 60 Table 51 |

Derived (not stated in the datasheet): maximum TCK frequency = 1 / tJCP = 25 MHz for normal operation and 20 MHz for BST and CONFIG_IO operation.

### 5.10 Configuration Timing

| Item (10M04) | Value | Source |
| --- | --- | --- |
| Remote system upgrade: tMAX_RU_CLK (max) | 40 MHz | DS p. 61 Table 52 |
| Remote system upgrade: tRU_nCONFIG (min) | 250 ns | DS p. 61 Table 52 |
| Remote system upgrade: tRU_nRSTIMER (min) | 300 ns | DS p. 61 Table 52 |
| Uncompressed `.rbf` CFM data size | 1,540,000 bits without memory initialization; 1,880,000 bits with | DS p. 61 Table 54 |
| Internal configuration time, uncompressed, unencrypted | 0.6 to 2.7 ms without memory initialization; 1.0 to 3.4 ms with | DS p. 62 Table 55 |
| Internal configuration time, uncompressed, encrypted | 5.0 to 15.0 ms without memory initialization; 6.8 to 19.6 ms with | DS p. 62 Table 55 |
| Internal configuration time, compressed (unencrypted or encrypted) | 0.6 to 10.7 ms without memory initialization; 1.0 to 13.9 ms with | DS p. 63 Table 56 |
| tCD2UM: CONF_DONE high to user mode | 182.8 to 385.5 us | DS p. 63 Table 57 |

- The internal configuration time is measured from the rising edge of nSTATUS to the rising edge of CONF_DONE (DS p. 62 Table 55).
- Compression ratio used for Table 56: best case 25% of the original size, typical maximum 70% (DS p. 63).
- Table 52 gives no description of tRU_nCONFIG or tRU_nRSTIMER; this file does not treat tRU_nCONFIG as the nCONFIG pin pulse width.
- PLL lock time is 1 ms max from the end of device configuration (DS p. 27 Table 27).
- Not in local sources: POR delay, nCONFIG pin minimum low pulse width, nCONFIG-to-nSTATUS timing.

## 6. Configuration and JTAG Summary

### 6.1 Facts From the Authoritative SC Sources

- JTAG pins: TMS 16, TCK 18, TDI 19, TDO 20; JTAGEN 15; all in bank 1B (xlsx, Section 3.4).
- Configuration pins: DEV_CLRn 121, DEV_OE 122, CONFIG_SEL 126, nCONFIG 129 (the only `Input_only` pin), CRC_ERROR 134,
  nSTATUS 136, CONF_DONE 138; all in bank 8 (xlsx, Section 3.5).
- JTAG timing: Section 5.9. TCK max 25 MHz (derived from tJCP).
- The programmable weak pull-up is not available on configuration, test and JTAG pins in user mode (DS p. 14).
- Before and during configuration, I/O pins (dedicated and dual-purpose) have the R_PU pull-up (DS p. 15 Table 17); bus hold is
  disabled in configuration mode (DS p. 10).
- Configuration time is counted from nSTATUS rising to CONF_DONE rising, then tCD2UM to user mode (Section 5.10).

### 6.2 Not in Local Sources

- Required external pull-up or pull-down on TCK, TMS, TDI and TDO, and the JTAG header pinout.
- JTAGEN function, the level it needs, and whether JTAG pin sharing is possible.
- Required external pull-ups on nCONFIG, nSTATUS and CONF_DONE, and whether nSTATUS and CONF_DONE are open-drain.
- CONFIG_SEL function and required level; dual-image behaviour.
- How DEV_CLRn, DEV_OE and CRC_ERROR are enabled, and whether they and the other configuration pins can be user I/O in user mode.
- nCONFIG minimum low pulse width and POR delay.
- Which VCCIO sets the JTAG signalling level (the JTAG pins are in bank 1B, and Table 51 specifies tJPCO by VCCIO level).

### 6.3 Vendor guidance available for the module

- TCK, TMS, TDI and TDO are in bank 1B. Their electrical level is therefore controlled by
  VCCIO1B when they are operated as ordinary I/O. The JTAG timing table is specified by VCCIO
  level, but the family datasheet does not prescribe a termination resistor or a maximum trace
  length.
- The third-party MaxProLogic 10M04SA board uses 10 kohm pull-ups on all four JTAG signals. This is
  third-party board practice, not an Intel SC requirement. No Intel resistor value or TCK
  termination recommendation was retrievable, so any 10 kohm JTAG pull-up is an implementation
  choice, not a vendor-mandated value.
- The family datasheet says the programmable weak pull-up is unavailable on JTAG and configuration
  pins in user mode. External pulls are therefore required when a defined idle state is needed.
- JTAGEN is listed as the configuration function for pin 15 in the SC workbook. Its active level,
  pin-sharing behavior, and Quartus assignment name were not retrievable from the official web
  body in this session and remain open.
- The family datasheet gives a 40 ns minimum TCK period for non-BST/non-CONFIG_IO
  operation and 50 ns for BST/CONFIG_IO operation. This corresponds to 25 MHz and 20 MHz
  maximums respectively. No Intel recommendation equivalent to the XJTAG 68 ohm plus 100 pF
  network, or a 22 ohm TDO series resistor, was found.

### 6.4 Configuration-pin reuse and external pulls

The configuration/status pins are dual-purpose pins in the SC pin table, except that nCONFIG is
listed as `Input_only`. Whether nSTATUS, CONF_DONE, DEV_CLRn, DEV_OE, CONFIG_SEL and CRC_ERROR
may be released for user I/O by Quartus options is unverified here because the official guide
body was not retrievable. nCONFIG remains the configuration input and is not counted as ordinary
user I/O here.

For a JTAG-only module that does not expose the configuration pins, use external pull-ups to the
appropriate 3.3 V bank rail so the pins cannot float during power-up: nCONFIG, nSTATUS and
CONF_DONE are each 2.7 kohm pull-up candidates based on the third-party MaxProLogic board
implementation. Do not rely on the programmable weak pull-up for these pins because the family
datasheet excludes configuration pins from that option. The vendor resistor value and the exact
Quartus assignment spellings for this device revision remain open pending access to the Pin
Connection Guidelines and Configuration User Guide body.

### 6.5 Reference-Board Practice

The 10M04SA reference board's handling of these pins is in Section 7. It shows one working implementation but does not replace the
Pin Connection Guidelines.

## 7. Reference Implementation Notes (10M04SA Board, NOT Authoritative for SC)

Everything in this section describes the third-party MaxProLogic board, which uses a 10M04SA (analog option) device in the E144
package. It is not a specification for the 10M04SC and must not be used as the source of any SC pin number or electrical value.

- Identity: schematic page 3 is sheet 4 of 6, document "ETP-10M04-AF-S2-V3", revision 4, dated Friday, January 14, 2022
  (SA ref schematic p. 3). The FPGA symbol pages are labelled "MAX10 10M04SAE144, VERSION 1.0, DATE OCT 2014" and still use the old
  name `BOOT_SEL` for pin 126.
- Device in the Quartus project: `10M04SAE144C8G` (Blinky `.qsf`), Quartus 16.0.0, last saved with 17.1.0 Lite; junction temperature
  range 0 to 85 degC; `CRC_ERROR_OPEN_DRAIN OFF`; `ENABLE_OCT_DONE OFF`; a `STRATIXV_CONFIGURATION_SCHEME "PASSIVE SERIAL"` assignment
  is also present (its meaning for MAX 10 is not stated in local sources).
- JTAG: 10 kohm pull-ups to 3V3 on all four JTAG pins: R30 on TMS (16), R31 on TCK (18), R29 on TDI (19), R28 on TDO (20).
  TCK is pulled up, not down, on this board. Header J13 (2x5): pin 1 TCK, pin 3 TDO, pin 5 TMS, pin 9 TDI, pin 4 to 3V3, pin 10 to GND;
  pins 2, 6, 7 and 8 are marked no-connect (SA ref schematic p. 3).
- JTAGEN (15) is wired to net `SD_CLK` on the schematic, while the Blinky `.pin` report lists pin 15 as
  `RESERVED_INPUT_WITH_WEAK_PULLUP` (unused in that project).
- Quartus `.pin` report (Quartus 17.1): TMS (16) and TDI (19) appear as `~ALTERA_TMS~` and `~ALTERA_TDI~`, reserved inputs with weak
  pull-up, 3.3 V Schmitt Trigger; TCK (18) as a reserved input, 3.3 V Schmitt Trigger; TDO (20) as an output, 3.3-V LVTTL. Pins 121,
  122 and 134 are `RESERVED_INPUT_WITH_WEAK_PULLUP` (unused). CONFIG_SEL (126), nCONFIG (129), nSTATUS (136) and CONF_DONE (138) appear
  as `~ALTERA_...~` reserved pins.
- Configuration pins: 2.7 kohm pull-ups to 3V3 on DEV_CLRn (121, R32), nSTATUS (136, R24), nCONFIG (129, R33) and CONF_DONE (138,
  R34). CONF_DONE also drives the gate of Q1 (DMN65D8L), which switches green LED D11 through R25 (200 ohm) from 3V3. DEV_OE (122),
  BOOT_SEL/CONFIG_SEL (126) and CRC_ERROR (134) are marked no-connect (SA ref schematic p. 3).
- Clock: 50 MHz oscillator U9 (ASDMB-50MHz) with its enable pulled up by R10 (10K) and decoupling C17, C18 (0.1 uF). Its output
  `50MHZ_CLK` goes through R26 (27 ohm) to pin 26 (`CLK0n`). The `.pin` report lists `CLK_50MHZ` on pin 26 as 3.3-V LVTTL. Pin 27
  (`CLK0p`) carries a push-button input (`PB_SWITCH_1`).
- Power: all 12 VCCIO pins and all 10 VCC_ONE pins on 3V3. The VCCA pins (35, 34, 107, 143, 71, 2) are tied together on net `VCCA`, fed
  from 3V3 through ferrite FB2 (600R/0.5A). On the SA device pin 5 is `ADC_VREF`, not a VCCA pin (SA ref schematic p. 3).
- Bypass ("Bypass Capacitors for U2-1"): on 3V3, C19-C40 (22 x 0.1 uF) plus C76 and C77 (10 uF each); on VCCA, C51-C56 (6 x 0.1 uF).
  The ground symbol includes `REFGND` pin 4 and the exposed pad as pin 145 (SA ref schematic p. 3).
- SA versus SC pin differences found in the SA `.pin` report: pin 3 is `ANAIN1` on SA and `GND` on SC; pin 4 is `REFGND` on SA and
  `GND` on SC; pin 5 is `ADC_VREF` on SA and `VCCA3` on SC.
- I2C example: the user manual shows I2C on pins 111 and 110 with 2.7K pull-ups (SA ref user manual p. 26).

## 8. Gaps and Open Questions

| Gap | Status (Filled - Section N / Still open - reason / Tool output) | Source |
| --- | --- | --- |
| JTAG TCK/TMS/TDI/TDO pull direction and value | Filled - Section 6.3: external pull-ups are needed for a defined idle state because the programmable weak pull-up is not available; 10 kohm is reference-board practice, not an Intel requirement. | DS p. 14-15; Section 7; Intel Configuration User Guide document 683865, current URL listed in Source Reference |
| JTAGEN level and JTAG pin sharing | Still open - the official guide page was reachable only as a JavaScript documentation shell, so the active level and exact Quartus assignment could not be verified. | Intel Configuration User Guide 683865 URL and Pin Connection Guidelines search URL in Source Reference |
| TCK signal integrity and termination | Filled - Section 6.3: Intel timing limits were found, but no Intel resistor/capacitor termination network was found. | DS p. 60 Table 51; Intel Configuration User Guide 683865 URL |
| nCONFIG, nSTATUS and CONF_DONE external pulls | Partly filled - Section 6.4: vendor value open; third-party board uses 2.7 kohm pull-ups. | DS p. 14-15; third-party schematic Section 7; Intel Configuration User Guide 683865 PDF attempted, not retrievable |
| VCC_ONE connection and decoupling | Partly filled - Section 3.3.1: pin tie is from the SC pinout; no Intel decoupling source was retrieved; third-party practice is 22 x 0.1 uF plus 2 x 10 uF on 3V3. | SC workbook xlsx; third-party schematic Section 7; Pin Connection Guidelines PDF attempted, not retrievable |
| Configuration-pin reuse and Quartus control | Still open - user-I/O reuse and exact assignment spellings are unverified because the official guide body was not retrievable. | SC workbook xlsx; Intel Configuration User Guide 683865 PDF attempted, not retrievable |
| DEV_CLRn, DEV_OE, CONFIG_SEL and CRC_ERROR | Still open - the SC pin functions are identified, but release to user I/O and required Quartus settings are unverified. | SC workbook xlsx; Intel Configuration User Guide 683865 PDF attempted, not retrievable |
| Unused I/O and VREF pins | Filled - Section 3.3.1: use Quartus unused-pin policy; VREF pins are ordinary I/O only when not assigned as VREF. | DS p. 14-15; SC workbook xlsx; General Purpose I/O User Guide search URL |
| VCCA ties and filter | Partly filled - filter required (Table 6 note 1); tie topology and filter value open; third-party practice is one VCCA net with ferrite FB2 600R/0.5A from 3V3 and 6 x 0.1 uF. The related p. 74 text is withdrawn: "This note is not valid: All VCCA pins must be connected together for EQFP package." | DS p. 6-7 Table 6 note 1 and p. 74 revision history; third-party schematic Section 7; Pin Connection Guidelines PDF attempted, not retrievable |
| Exposed pad | Filled - Section 2.1: connect to the PCB ground plane; electrical connectivity, not thermal purpose. | SC workbook xlsx r148-r150; pin PDF p. 4 |
| Decoupling and bypass | Partly filled - no Intel source retrieved; third-party practice is 22 x 0.1 uF plus 2 x 10 uF on 3V3 and 6 x 0.1 uF on VCCA. Treat as board practice, not requirement. | Third-party schematic Section 7; Pin Connection Guidelines PDF attempted, not retrievable |
| Ordering-code decode (`S`, `C`, `G`) | Partly filled - Section 1.1 identifies `S` as the single-supply family designation by supply pins and `C` as the SC no-ADC pin option by pinout comparison; `G` remains open. | SC workbook; DS p. 4-7; Device Overview document 683658 URL |
| Logic elements, block memory, UFM size, PLL count, ADC option | Still open - local SA reference numbers are not authoritative for SC, and the Device Overview body was not retrievable. | Section 1.2; Device Overview document 683658 URL |
| POR delay, POR levels and power-up sequencing | Still open - POR tables were removed from the local datasheet revision and the official Power Management/Configuration guide bodies were not retrievable. | DS p. 70; Intel Configuration User Guide 683865 URL; Intel Power Management User Guide search URL |
| 3.3 V LVTTL/LVCMOS support and current-strength settings | Filled - Section 5.6 contains the 3.3 V DC values and required IOL/IOH; per-bank restrictions remain open. | DS p. 18-19 Table 20; General Purpose I/O User Guide search URL |
| Clock pin to PLL mapping | Partly filled - Section 3.6 lists all E144 clock and PLL output pins; exact PLL-resource mapping remains open. | SC workbook; Clocking and PLL User Guide search URL |
| E144 outline, pin-1 marker, counting direction, land pattern and exposed pad size | Still open - the official package landing page was reachable only as a landing page; no package drawing was retrievable. Exposed-pad electrical function is filled in Section 2.1. | SC workbook xlsx r148-r150; Intel package landing page in Source Reference |
| MSL, reflow, thermal resistance and ESD rating | Still open - no official package reliability table was retrievable in this session. | Intel package landing page in Source Reference |
| I/O timing for this exact device/package/grade | Tool output - not a document gap; obtain from Quartus timing analysis. | DS p. 18 and p. 64; Quartus timing analysis |
| Supply current and power estimate | Tool output - not a document gap; obtain from EPE or Quartus Power Analyzer. | DS p. 9; EPE or Quartus Power Analyzer |

Open questions for the owner:

- Confirm whether the module should implement 10 kohm pull-ups on the four JTAG pins and 2.7 kohm
  pull-ups on nCONFIG, nSTATUS and CONF_DONE, matching third-party board practice. The vendor
  resistor values were not retrievable.
- Confirm the intended VCCA filter implementation after Intel's Pin Connection Guidelines can be
  retrieved. The family datasheet explicitly requires a filter, so an unfiltered direct tie is not
  vendor-supported by the local source.
- Obtain the official E144 package drawing before creating the KiCad footprint. Section 4 side
  mapping remains an inference from the pin-order pattern, although the pin-number table itself
  is authoritative.
