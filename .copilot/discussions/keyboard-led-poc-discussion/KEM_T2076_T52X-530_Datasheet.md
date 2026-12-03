# KEMET KO-CAP T52X/T530 Polymer Electrolytic Capacitors

## Source

- **Source PDF:** [KEM_T2076_T52X-530_Datasheet.pdf](KEM_T2076_T52X-530_Datasheet.pdf)
- **Generated Markdown:** `KEM_T2076_T52X-530_Datasheet.md`
- **Page count:** 50
- **Conversion method:** automated local PDF text extraction with pypdf/pdfplumber

## PDF Metadata

| Field | Value |
| :--- | :--- |
| Title | Not provided in PDF metadata |
| Author | Not provided in PDF metadata |
| Subject | Not provided in PDF metadata |
| Creator | Adobe InDesign 21.6 (Windows) |
| Producer | Adobe PDF Library 18.0 |

## Gap-filled from PDF

**Last Updated:** 2026-12-02

Scope: Entry 39 candidate `T520B106M016ATE100` and Entry 40 proposed replacement
`T521B106M016ATE100`. The T520-specific sections below retain the earlier qualification as
comparison history; the Entry 40 subsection gives the current recommendation. Checked against the supplied
[PDF](KEM_T2076_T52X-530_Datasheet.pdf), revision T2076_T52X-530 (2026-10-26).
Page numbers below are PDF page numbers, also matching the printed page numbers.
The script's extracted text is retained below; this section restores column associations,
colour-dependent lifecycle information, drawing dimensions and graph values.

### Ordering code and exact rating row

PDF page 3, Ordering Information, and page 25, Table 1:

| Field | Verified interpretation |
| :--- | :--- |
| `T` / `520` | Tantalum / T520 polymer; KEMET Organic Capacitor (KO-CAP), solid conductive-polymer electrolyte, surface mount (also page 1) |
| `B` | KEMET B case; page 9 and the exact page-25 row designate EIA 3528-20 |
| `106` | 10 x 10^6 pF = 10 uF |
| `M` | +/-20% capacitance tolerance; reference capacitance measurement 120 Hz / 25 deg C (page 4) |
| `016` | 16 VDC rated voltage |
| `A` | Failure-rate/design field: N/A; not the termination or packaging code |
| `T` after `A` | 100% matte tin (Sn)-plated termination; page-25 `(3)` placeholder is resolved to this `T` |
| `E100` | ESR code E: last three digits are milliohms, therefore 100 milliohm maximum; E leakage class is 0.1 C V |
| No appended packaging C-spec | Standard 7-inch reel; optional `7280` means 13-inch reel, but is not present in the owner's MPN |

| Page-25 exact row property | Value and conditions |
| :--- | :--- |
| Printed part template | `T520B106M016A(3)E100`; do not confuse it with the adjacent T521 row |
| DC leakage | 16 uA maximum at 25 deg C / 5 minutes; 0.1 x 10 uF x 16 V = 16 uA |
| Dissipation factor | 8% maximum at 25 deg C / 120 Hz |
| ESR | 100 milliohm maximum at 25 deg C / 100 kHz |
| Maximum allowable ripple current | 1,100 mA RMS at +45 deg C / 100 kHz |
| Endurance | 2,000 hours in the specified qualification test, not a 2,000-hour useful-life claim |
| MSL / reflow classification | MSL 3, reflow temperature <=260 deg C |
| Maximum operating temperature | 105 deg C; combined with page 4, operating range is -55 to +105 deg C, not +125 deg C |
| Derating category | 4 |

**Lifecycle caveat:** the exact T520B106M016A(3)E100 row is blue in the PDF, page 25.
Its footnote identifies blue part numbers as **not recommended for new designs** and points to
the T521 series. Colour was lost in the text extraction. This is not an electrical rating failure
or permission to substitute a different MPN; retain the owner candidate and disclose NRND before ordering.

### Voltage, ripple and polarity limits

- **Derating, page 32, category 4 graph:** recommended application voltage is 80% of rated
  voltage throughout -55 to +105 deg C. For 16 V, this is 12.8 V. At the PoC's 5.5 V ceiling,
  utilization is 5.5/16 = 34.375%, below 80%; it also meets the earlier conservative 50% starting
  target because 5.5 V < 8 V. This is a voltage-derating pass, not complete circuit qualification.
- **Ripple, page 34:** the 105 deg C T520 row gives current multipliers 1.00 up to 45 deg C,
  0.70 above 45 through 85 deg C, and 0.25 above 85 through 105 deg C. Applied to the exact
  100 kHz rating these give 1.10 A, 0.770 A and 0.275 A RMS respectively. Other frequencies
  require their actual ESR/impedance and dissipation assessment, not an unchanged 1.10 A assumption.
  Positive ripple plus DC must remain within the applicable voltage limit; negative ripple must
  respect the transient reverse limit. These ratings are not established PoC load-current limits.
- **Surge, page 36:** the 16 V row gives 20.8 V surge over -55 to +105 deg C.
  Demonstration uses 1,000 cycles, charging through 33 ohm for 30 seconds and discharging through
  33 ohm. Surge is not permitted as periodic charging/discharging or application voltage.
  Page 6 separately describes a 1.32 x rated-voltage qualification test; do not replace page 36's
  20.8 V surge table value with that test multiplier, or use either as the PoC's operating ceiling.
- **Reverse voltage, page 36:** short transient limits are 15% at 25 deg C, 10% at 55 deg C,
  5% at 85 deg C and 3% at 105 deg C: respectively 2.4 V, 1.6 V, 0.8 V and 0.48 V for this part.
  No continuous reverse operation is allowed or inferred; a numerical transient-duration limit
  is not supplied in that section. The 125 deg C row is inapplicable to this 105 deg C part.
- **Polarity marking, page 44:** the marked bar denotes **positive/anode**, not negative.
  The B-case marking table gives voltage code C for 16 V and capacitance code A7 for 10 uF.

### B-case dimensions, land pattern and assembly

PDF page 9, B-case row: L = 3.5 +/-0.2 mm, W = 2.8 +/-0.2 mm,
H = 1.9 +/-0.1 mm, hence **maximum component height 2.0 mm** for this T-termination part.
Termination F = 2.2 +/-0.1 mm, S = 0.8 +/-0.3 mm; typical mass 95 mg.
The height-tolerance footnote for M/N terminations does not apply to the selected T termination.
Installed height must additionally account for the solder joint/assembly.

PDF page 37, Table 2, KEMET B row gives these manufacturer land-pattern choices:

| Density level | Pad width W (mm) | Pad length L (mm) | Inner pad gap S (mm) | Courtyard V1 x V2 (mm) |
| :--- | :--- | :--- | :--- | :--- |
| A, most protrusion | 2.35 | 2.21 | 0.92 | 6.32 x 4.00 |
| B, nominal protrusion | 2.23 | 1.80 | 1.12 | 5.22 x 3.50 |
| C, least protrusion | 2.13 | 1.42 | 1.28 | 4.36 x 3.24 |

Level B is the manufacturer's robust reflow option; actual manual-access spacing remains a layout check.
Page 37 calls this B row 3528-21 whereas pages 9/25 call the selected body 3528-20.
Use the explicit B-case dimensions and land drawing, not an inferred height from a generic library name.

PDF page 39: MSL 3 permits **168 hours** floor life at <=30 deg C / <=60% RH.
Retain moisture-barrier packaging/desiccant/HIC and apply J-STD-033 if baking is required.
For height <=2.5 mm, the Pb-free profile permits peak 260 deg C, <=30 seconds within 5 deg C
of peak, 60-150 seconds above 217 deg C, 150-200 deg C preheat for 60-120 seconds,
maximum ramp-up 3 deg C/s, ramp-down 6 deg C/s, and 8 minutes from 25 deg C to peak.
Maximum three reflow passes at the specified profile. For hand soldering, heat the pad/termination,
not the moulded case; remove the iron as soon as solder reflows. Manual access is not permission
for uncontrolled or unlimited rework.

**Remaining qualification boundary:** the exact row and drawing values above are confirmed.
The datasheet does not establish this PoC's load waveform, ripple spectrum, thermal environment
or startup/settling result. Those remain engineering/bench work; no new numerical PoC ESR/current
cutoff or hot-plug campaign is imposed by this transcription.

### Entry 40 T521 qualification and comparison

Exact proposed part: **`T521B106M016ATE100`**. Sources: PDF page 3 (ordering), page 25
(Table 1 exact row and colour/footnote), page 33 (category-5 graph), and pages 9/37/39/44
(shared B-case dimensions, lands, assembly and marking).

**Code:** `T` = tantalum; `521` = KO-CAP high-voltage polymer series; `B` = KEMET B case;
`106` = 10 uF; `M` = +/-20%; `016` = 16 VDC; `A` = N/A failure-rate/design field;
`T` = 100% matte tin termination; `E100` = 100 milliohm ESR code with 0.1 C V leakage class.
Blank packaging C-spec means standard 7-inch reel. Page 25's `(3)` termination placeholder
resolves to `T` for this exact owner MPN.

The page-25 header was independently associated with both adjacent rows using PDF table extraction:

| Property and condition | T520B106M016ATE100, Entry 39 history | T521B106M016ATE100, Entry 40 proposal |
| :--- | :--- | :--- |
| Lifecycle marking in supplied PDF | Blue; explicitly NRND by page-25 footnote | Black; **not marked NRND** in this supplied revision |
| Value / rating / case, p. 25 | 10 uF +/-20%, 16 VDC at 105 deg C, B/3528-20 | Same |
| DCL maximum, 25 deg C / 5 minutes | 16 uA | 16 uA |
| DF maximum, 25 deg C / 120 Hz | 8% | 8% |
| ESR maximum, 25 deg C / 100 kHz | 100 milliohm | 100 milliohm |
| Maximum ripple, RMS, +45 deg C / 100 kHz | 1,100 mA | 1,410 mA |
| Endurance qualification duration | 2,000 hours | 2,000 hours; not an operating-life guarantee |
| MSL / reflow classification | 3 / <=260 deg C | 3 / <=260 deg C |
| Operating range, pp. 4/25 | -55 to +105 deg C | -55 to +125 deg C |
| Derating category, p. 25 | 4 | 5 |
| Recommended application voltage, pp. 32/33 | 80% of rating through 105 deg C: 12.8 V | 90% through 105 deg C: 14.4 V; declining above 105 deg C to labelled 60% at 125 deg C: 9.6 V |
| Body, p. 9 | 3.5 +/-0.2 x 2.8 +/-0.2 x 1.9 +/-0.1 mm; 2.0 mm max height | Same B-case drawing and maximum height |
| Nominal land pattern, p. 37 | Two 1.80 x 2.23 mm pads, 1.12 mm inner gap; 5.22 x 3.50 mm courtyard | Same shared T520/T521 B-case land drawing; nominal footprint-compatible |

**Colour verification:** `pdfplumber` page-25 text `non_stroking_color` for
`T520B106M016A(3)E100` is `(0.0, 0.681, 0.938)`; the T521 equivalent is `(0.0, 0.0, 0.0)`.
The complete text of each row has the corresponding colour. Thus the T521 row does not carry the
blue NRND designation. This is a local datasheet lifecycle check, not a supplier-stock lookup
or a guarantee of future availability.

**Voltage arithmetic:** 5.5/16 = 34.375% of rated voltage. Category 5, PDF p. 33, allows
14.4 V recommended application voltage through 105 deg C and 9.6 V at its hottest 125 deg C
endpoint; 5.5 V is below both. The graph's rated/category-voltage boundary separately falls
to 67% at 125 deg C (the p. 7 table lists 10.7 V). Do not confuse that boundary with the
lower recommended-application curve, or reuse T520's category-4 rule above 105 deg C.

**Ripple temperature correction:** use p. 34's **125 deg C dedicated to T521** row, not the
105 deg C T520/T521 row. Multipliers are 1.00 up to 45 deg C, 1.00 above 45 through 85 deg C,
0.70 above 85 through 105 deg C, and 0.25 above 105 through 125 deg C.
At 100 kHz this gives 1.410 / 1.410 / 0.987 / 0.3525 A RMS respectively.
Other-frequency ripple, actual temperature and current sharing still need engineering verification.

**Assembly and polarity:** common B-case dimensions/lands above apply; the p. 9 special
T521 V-case height footnote does not affect B. Page 44 uses the positive/anode bar for both B variants.
Page 39 gives the same MSL-3 168-hour floor life at <=30 deg C/60% RH, Pb-free peak 260 deg C,
full time/ramp profile and maximum three reflow passes. Component height excludes installed solder
allowance. This confirms nominal package compatibility, **not** the uninspected downloaded CAD files.
The p. 37 B-row EIA label 3528-21 versus p. 9/25 label 3528-20 remains a drawing nomenclature
difference; use the explicit dimensions rather than inventing a changed footprint.

For completeness, p. 36 lists 20.8 V surge through 105 deg C and 13.9 V category surge at
125 deg C for the 16 V rating. Surge is not an operating allowance. The transient reverse limit
at 125 deg C is 1% of rating, 0.16 V; lower-temperature limits above remain applicable.
No continuous reverse bias is permitted.

**Recommendation / verdict:** recommend the owner's T521 as the replacement SRC-01 candidate:
**PASS** on technology, nominal value/tolerance, voltage derating and nominal package compatibility,
without the supplied T520 row's NRND marking. **CONDITIONAL overall**, pending owner confirmation of
selection and normal footprint/assembly, ripple/thermal and connected-first startup/load-step checks.
Do not silently replace the part, claim a bench result or apply TPS757 output-C/ESR criteria to this
input-star capacitor. The four outer ceramics remain unchanged.

## Extracted Technical Index

This markdown datasheet is meant to reduce the need to reopen the PDF during design work.
It preserves design-relevant extracted snippets first, followed by page-by-page text so the source content remains locally searchable.

### Part number and ordering information

- surface mount package. Unlike liquid electrolyte-based capacitors, KO-CAP has a very long operational life and high ripple / current capabilities. / The T52X/T530 provides the widest range of vo…
- • Halogen-free / • Epoxy compliant with UL94 V-0 \*1 / \*1 : Except part numbers in the T529 series, please refer to the Table 1 / K-SIM / For a detailed analysis of specific part numbers, pleas…
- \*1 : Except part numbers in the T529 series, please refer to the Table 1 / K-SIM / For a detailed analysis of specific part numbers, please visit <https://ksim.kemet.com/capacitor-simulation> t…
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Ordering Information / T52X/T530 / T 520 V 157 M 006 A T E045
- Non-magnetic terminations available for customized solutions. For availability and technical information, please contact your KEMET sales / representative. / Letter "N" in the FR position for pa…
- representative. / Letter "N" in the FR position for parts identified with ^ in the part number table denotes 2000 hrs of Endurance time / \* P termination only available on select part numbers /…
- Letter "N" in the FR position for parts identified with ^ in the part number table denotes 2000 hrs of Endurance time / \* P termination only available on select part numbers / \*\* A terminatio…
- \* P termination only available on select part numbers / \*\* A termination only available on T529 part numbers / \*\*\* H termination not available for T527/T529 part numbers / \*\*\*\* 13" ree…
- \*\* A termination only available on T529 part numbers / \*\*\* H termination not available for T527/T529 part numbers / \*\*\*\* 13" reel not available for T520A case and some other part number…
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Ordering Information cont. / TF08 / T F 08A 226 M 016 A P E200
- Performance Characteristics / Item Performance Characteristics / Operating Temperature −55°C to 85°C/105°C/125°C (refer to part number for maximum temperature rating) / Rated Capacitance Range 0…
- Capacitance Tolerance K tolerance (10%), M tolerance (20%) / Rated Voltage Range 2 – 75 V / DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number…
- Rated Voltage Range 2 – 75 V / DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number Electrical Specification Table\*\* / Leakage Current Refer t…
- DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number Electrical Specification Table\*\* / Leakage Current Refer to Part Number Electrical Specif…
- ESR (100 kHz) Refer to Part Number Electrical Specification Table\*\* / Leakage Current Refer to Part Number Electrical Specification Table / \* For parts identified with ^ symbol in the part nu…
- T52X/T530 Polymer Electrolytic Capacitors / Qualification / \*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100, T520B337M2R5ATE0…
- \*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100, T520B337M2R5ATE009, T520B337M2R5NTE009) / and for T521 parts rated 105°C / \…
- \*6 Delta cap condition of +50/ 0% is applicable to: T527T226M025APE100 / \*7 DF at 1.5 X IL is applicable to: T527T226M025APE100 / \*8 There are some PN with 1000 hrs, please refer to the part …
- T52X/T530 Polymer Electrolytic Capacitors / Qualification cont. / \*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100) / \*2 Plea…
- Qualification cont. / \*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100) / \*2 Please refer to part number specifications for i…

### Pin, pad, and connection designations

- Applications / Typical applications include DC/DC converters, audio/sound circuits (mobile phone and base stations, smart phones, MP3 / players), power supply inputs, portable electronics (noteb…
- T521 High Voltage X X X X / T523 Facedown / Terminal X X\*\* X X\*\* X / T525 High / Temperature X \* X
- voltage / 523 = Facedown / terminal / 525 = 125°C / rated
- rated / 527 = Facedown / terminal / 529 = Substrate / terminal
- terminal / 529 = Substrate / terminal / 530 = 125°C High / capacitance
- T520 / T521 / T525 / T530 / SIDE VIEWCATHODE (-) END VIEW BOTTOM VIEWANODE (+) END VIEW / Glue pad / shape/design at / KEMET's option
- difficulty in process control. If performed, care should be / taken to avoid contact of the soldering iron to the molded / case. The iron should be used to heat the solder pad, / applying solder…
- taken to avoid contact of the soldering iron to the molded / case. The iron should be used to heat the solder pad, / applying solder between the pad and the termination, until / reflow occurs. O…
- applying solder between the pad and the termination, until / reflow occurs. Once reflow occurs, the iron should be / removed immediately. “Wiping” the edges of a chip and / heating the top surfa…
- Tape & Reel Packaging Information / KEMET’s molded chip capacitor families are packaged in 8 and 12 mm plastic tape on 7" and 13" reels in accordance with / EIA Standard 481: Embossed Carrier Ta…
- (c) rotation of the component is limited to 20° maximum for 8 and 12 mm tapes (see Figure 2). / (d) lateral movement of the component is restricted to 0.5 mm maximum for 8 mm and 12 mm wide tape…

### Specifications, ratings, and operating conditions

- multilayer ceramic, the high capacitance of aluminum electrolytic, and the volumetric efficiency of tantalum into a single / surface mount package. Unlike liquid electrolyte-based capacitors, KO…
- surface mount package. Unlike liquid electrolyte-based capacitors, KO-CAP has a very long operational life and high ripple / current capabilities. / The T52X/T530 provides the widest range of vo…
- current capabilities. / The T52X/T530 provides the widest range of voltages, capacitance and case size options in the KO-CAP family and is / suitable for general purpose DC applications for up t…
- Benefits / • ESR values down to 4 mΩ / • Stable capacitance across temperature and voltage / • No aging effects / • High ripple handling
- • High frequency capacitance retention / • 100% accelerated steady state aging / • 100% surge current tested / Applications / Typical applications include DC/DC converters, audio/sound circuits …
- players), power supply inputs, portable electronics (notebook PCs, displays, SSDs, HDDs and USBs, digital cameras, GPS / navigation systems, WiFi modules), telecommunications, consumer electroni…
- navigation systems, WiFi modules), telecommunications, consumer electronics (analytical and test equipment, high speed / servers), high voltage applications such as 12 V to 48 V power input rail…
- temperature, and DC bias levels. / Series Reference Selection / Series Voltage Range Maximum Operating Temperature Special Features / < 1 V to 9 V / Applications>
- Leakage / T520 Standard X \* X\*\* X / T521 High Voltage X X X X / T523 Facedown / Terminal X X\*\* X X\*\* X
- Code (pF) / Capacitance / Tolerance / Rated / Voltage
- Tolerance / Rated / Voltage / (VDC) / Failure
- 520 = Polymer / 521 = High / voltage / 523 = Facedown / terminal
- (pF) / Capacitance / Tolerance / Rated Voltage / (VDC)
- Capacitance / Tolerance / Rated Voltage / (VDC) / Failure
- Operating Temperature −55°C to 85°C/105°C/125°C (refer to part number for maximum temperature rating) / Rated Capacitance Range 0.68 – 1,500 µF at 120 Hz/25°C \* / Capacitance Tolerance K tolera…
- Rated Capacitance Range 0.68 – 1,500 µF at 120 Hz/25°C \* / Capacitance Tolerance K tolerance (10%), M tolerance (20%) / Rated Voltage Range 2 – 75 V / DF (120 Hz) Refer to Part Number Electrica…
- Capacitance Tolerance K tolerance (10%), M tolerance (20%) / Rated Voltage Range 2 – 75 V / DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number…
- Rated Voltage Range 2 – 75 V / DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number Electrical Specification Table\*\* / Leakage Current Refer t…
- DF (120 Hz) Refer to Part Number Electrical Specification Table\* / ESR (100 kHz) Refer to Part Number Electrical Specification Table\*\* / Leakage Current Refer to Part Number Electrical Specif…
- \*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100, T520B337M2R5ATE009, T520B337M2R5NTE009) / and for T521 parts rated 105°C / \…

### Dimensions, package, and mechanical information

- of delivering very low ESR and improved capacitance retention at high frequencies. KO-CAP combines the low ESR of / multilayer ceramic, the high capacitance of aluminum electrolytic, and the vol…
- DCL Within initial limits / ESR Within initial limits or N/A \*1 / Mechanical / Shock/Vibration / MIL–STD–202, Method 213, Condition I,
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Dimensions – Millimeters (Inches) / Metric will govern / T520 / T521 / T525 / T530
- P / Case / Size Component Dimensions / KEMET EIA L W H F / ±0.1 ±(0.004)
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Dimensions – Millimeters cont. / T523 / SIDE VIEW
- S S / F / Case Size Component Dimensions Typical Weight / KEMET EIA L W H F S (mg) / I 3216-10 3.2 ±0.2 1.6 ±0.2 0.9 ±0.1 1.2 ±0.1 0.8 ±0.2 70
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Dimensions – Millimeters cont. / T529 / H
- F / SS / Case Size Component Dimensions Typical Weight / KEMET EIA L W H F S (mg) / P 2012–10 2.0±0.1 1.25±0.1 1.0 maximum 0.9±0.1 0.55±0.1 11.4
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Table 2 – Land Dimensions/Courtyard / T520/T521/T525/T530 / KEMET
- processes. / Density Level B: For products with a moderate level of component density. Provides a robust solder attachment condition for reflow solder processes. / Density Level C: For high comp…
- Density Level B: For products with a moderate level of component density. Provides a robust solder attachment condition for reflow solder processes. / Density Level C: For high component density…
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Table 2 – Land Dimensions/Courtyard cont. / T597 / KEMET Metric
- KEMET Metric / Size Code / Dimensions (mm) / Minimum – Maximum / Case EIA G Z X Y
- Time 25°C to Peak / Temperature 6 minutes maximum 8 minutes maximum / Note: All temperatures refer to the center of the package, measured on the / package body surface that is facing up during a…
- Temperature 6 minutes maximum 8 minutes maximum / Note: All temperatures refer to the center of the package, measured on the / package body surface that is facing up during assembly reflow. / \*…
- All KO-Cap are shipped in moisture barrier bags (MBBs) with desiccant and humidity indicator card (HIC). / These parts are classified as moisture sensitivity level 3 (MSL3) or moisture sensitivi…
- T52X/T530 Polymer Electrolytic Capacitors / Tape & Reel Packaging Information / KEMET’s molded chip capacitor families are packaged in 8 and 12 mm plastic tape on 7" and 13" reels in accordance …
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / Figure 1 – Embossed (Plastic) Carrier Tape Dimensions / P0 / T
- (10 pitches cumulative / tolerance on tape ±0.2 mm) / Table 4 – Embossed (Plastic) Carrier Tape Dimensions / Metric will govern / Constant Dimensions — Millimeters (Inches)
- Table 4 – Embossed (Plastic) Carrier Tape Dimensions / Metric will govern / Constant Dimensions — Millimeters (Inches) / Tape Size D0 / D1 Minimum

### Formulas, equations, and configurable calculations

- of delivering very low ESR and improved capacitance retention at high frequencies. KO-CAP combines the low ESR of / multilayer ceramic, the high capacitance of aluminum electrolytic, and the vol…
- ESR Within initial limits or N/A \*1 / Mechanical / Shock/Vibration / MIL–STD–202, Method 213, Condition I, / 100 G Peak. Δ C/C Within ±10% of initial value or initial DC/C limits \*1
- are lower than UC and TC. As a general guideline, when UA < 0.9 \* UC and TA < 85°C, the life expectancy will typically exceed / the useful lifetime of most hardware (> 10 years). / The lifetime…>
- 1 / 273+TC / TAF = acceleration factor due to temperature, unitless / where: / Ea = activation energy, 1.4 eV
- 273+TC / TAF = acceleration factor due to temperature, unitless / where: / Ea = activation energy, 1.4 eV / k = Boltzmann’s constant, 8.617E-5 eV/K
- UA / n / VAF = acceleration factor due to voltage, unitless / where: / UC = category voltage, volt
- n / VAF = acceleration factor due to voltage, unitless / where: / UC = category voltage, volt / UA = application voltage, volt
- n = exponent, 16 / AF = VAF \* TAF / AF = acceleration factor, unitless / where: / TAF = accerlation factor due to temperature, unitless
- AF = VAF \* TAF / AF = acceleration factor, unitless / where: / TAF = accerlation factor due to temperature, unitless / VAF = acceleration factor due to voltage, unitless
- where: / TAF = accerlation factor due to temperature, unitless / VAF = acceleration factor due to voltage, unitless / \* AFLifeUA ,TA / = LifeUC ,TC
- LifeUA, TA = estimated life application voltage / and temperature, years / where: / AF = acceleration factor, unitless / LifeUC, TC = guaranteed life category voltage
- and temperature, years / where: / AF = acceleration factor, unitless / LifeUC, TC = guaranteed life category voltage / and temperature, years
- and temperature, years / Terms: / Category voltage, U C : maximum recommended peak DC operating voltage for continuous operation at the category temperature, T C / Rated voltage, U R : maximum r…
- Terms: / Category voltage, U C : maximum recommended peak DC operating voltage for continuous operation at the category temperature, T C / Rated voltage, U R : maximum recommended peak DC operat…
- guidelines. While the KO-CAP can be operated at full rated voltage, most circuit designers seek a minimum level of / assurance in long term reliability, which should be demonstrated with data. A…
- The maximum power dissipation by case size can be determined using the below table. / Temperature Compensation Multipliers for Maximum Ripple Current / Max Operational Temperature (Series) −55ºC…
- Surge Voltage / Surge voltage is the maximum voltage (peak value) which may be applied to the capacitor. The surge voltage must not be / applied for periodic charging and discharging in course o…
- MSL4 specifies a floor time of 72H at 30°C maximum temperature and 60% relative humidity. Unused capacitors should be / sealed in a MBB with fresh desiccant. / Calculated shelf life in sealed ba…
- KEMET Organic Capacitor (KO-CAP®) / T52X/T530 Polymer Electrolytic Capacitors / KEMET Electronics Corporation Sales Oﬃ ces / For a complete list of our global sales offi ces, please visit <https…>
- For a complete list of our global sales offi ces, please visit <https://www.yageogroup.com/SalesResources/SalesOffi> ces / Disclaimer / YAGEO Corporation and its affi liates do not recommend the…

### Reference designs, applications, and examples

- current capabilities. / The T52X/T530 provides the widest range of voltages, capacitance and case size options in the KO-CAP family and is / suitable for general purpose DC applications for up t…
- • 100% accelerated steady state aging / • 100% surge current tested / Applications / Typical applications include DC/DC converters, audio/sound circuits (mobile phone and base stations, smart ph…
- • 100% surge current tested / Applications / Typical applications include DC/DC converters, audio/sound circuits (mobile phone and base stations, smart phones, MP3 / players), power supply input…
- players), power supply inputs, portable electronics (notebook PCs, displays, SSDs, HDDs and USBs, digital cameras, GPS / navigation systems, WiFi modules), telecommunications, consumer electroni…
- navigation systems, WiFi modules), telecommunications, consumer electronics (analytical and test equipment, high speed / servers), high voltage applications such as 12 V to 48 V power input rail…
- Series Voltage Range Maximum Operating Temperature Special Features / < 1 V to 9 V / Applications / 12 V to 48 V / Applications>
- Applications / 12 V to 48 V / Applications / 85°C / Rated
- TC. These capacitors are qualified using industry test standards at UC and TC. The minimum test time (1,000 hours or 2,000 / hours) is dependent on the product. / The actual life expectancy of K…
- are lower than UC and TC. As a general guideline, when UA < 0.9 \* UC and TA < 85°C, the life expectancy will typically exceed / the useful lifetime of most hardware (> 10 years). / The lifetime…>
- Ea = activation energy, 1.4 eV / k = Boltzmann’s constant, 8.617E-5 eV/K / TA = application temperature, °C / TC = category temperature, °C / VAF = ( )
- where: / UC = category voltage, volt / UA = application voltage, volt / n = exponent, 16 / AF = VAF \* TAF
- \* AFLifeUA ,TA / = LifeUC ,TC / LifeUA, TA = estimated life application voltage / and temperature, years / where:
- T52X/T530 Polymer Electrolytic Capacitors / Derating Guidelines / Recommended Application Voltage / KO-CAPs are solid state capacitors that demonstrate no wearout mechanism when operated within …
- guidelines. While the KO-CAP can be operated at full rated voltage, most circuit designers seek a minimum level of / assurance in long term reliability, which should be demonstrated with data. A…
- Derating category 2 / Rated Voltage / Recommended Application Voltage / 40 / 50
- Derating category 3 / Rated Voltage / Recommended Application Voltage / 40 / 50
- Derating Category 4 / Rated Voltage / Recommended Application Voltage / 33 | YAGEOGroup.com T2076\_T52X-530 (2026-10-26) / KEMET Organic Capacitor (KO-CAP®)
- Derating category 6 / Rated Voltage / Recommended Application Voltage / 40 / 50
- Derating category 5 / Rated Voltage / Recommended Application Voltage / 40 / 50
- Derating category 4a / Rated Voltage / Recommended Application / Voltage / 40

## Page-by-Page Extracted Content

### Page 1

```text
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
T2076_T52X-530 (2026-10-26)1 | YAGEOGroup.com
Overview
The KEMET Organic Capacitor (KO-CAP) is a solid electrolytic capacitor with a conductive polymer cathode capable
of delivering very low ESR and improved capacitance retention at high frequencies. KO-CAP combines the low ESR of
multilayer ceramic, the high capacitance of aluminum electrolytic, and the volumetric efficiency of tantalum into a single
surface mount package. Unlike liquid electrolyte-based capacitors, KO-CAP has a very long operational life and high ripple
current capabilities.
The T52X/T530 provides the widest range of voltages, capacitance and case size options in the KO-CAP family and is
suitable for general purpose DC applications for up to 48 VDC voltage rails.
Benefits
• ESR values down to 4 mΩ
• Stable capacitance across temperature and voltage
• No aging effects
• High ripple handling
• Volumetrically efficient
• High frequency capacitance retention
• 100% accelerated steady state aging
• 100% surge current tested
Applications
Typical applications include DC/DC converters, audio/sound circuits (mobile phone and base stations, smart phones, MP3
players), power supply inputs, portable electronics (notebook PCs, displays, SSDs, HDDs and USBs, digital cameras, GPS
navigation systems, WiFi modules), telecommunications, consumer electronics (analytical and test equipment, high speed
servers), high voltage applications such as 12 V to 48 V power input rails, densely populated circuits with space restrictions,
microprocessor decoupling, and high ripple current applications.
```

### Page 2

```text
2 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Environmental Compliance
• RoHS compliant when ordered with 100% Sn, Ni-Pd-Au or non-magnetic 100% Sn solder
• Halogen-free
• Epoxy compliant with UL94 V-0 *1
*1 : Except part numbers in the T529 series, please refer to the Table 1
K-SIM
For a detailed analysis of specific part numbers, please visit https://ksim.kemet.com/capacitor-simulation to access
KEMET's K-SIM software. KEMET K-SIM is designed to simulate behavior of components with respect to frequency, ambient
temperature, and DC bias levels.
Series Reference Selection
Series Voltage Range Maximum Operating Temperature Special Features
< 1 V to 9 V
Applications
12 V to 48 V
Applications
85°C
Rated
105°C
Rated
125°C
Rated
Miniature
Size
Low
ESL
Low DC
Leakage
T520 Standard X * X** X
T521 High Voltage X X X X
T523 Facedown
Terminal X X** X X** X
T525 High
Temperature X * X
T527 Small Size X X X X
T529 Miniature X X X X
T530 High Cap/
Low ESR X X X
TF08 Ultrathin-
Facedown X X X
* Not recommended for new design.
** Selected values.
```

### Page 3

```text
3 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Ordering Information
T52X/T530
T 520 V 157 M 006 A T E045
Capacitor
Class Series Case
Size1
Capacitance
Code (pF)
Capacitance
Tolerance
Rated
Voltage
(VDC)
Failure
Rate/
Design
Termination Finish
ESR &
DC Leakage
Code
Packaging
(C-Spec)
T =
Tantalum
520 = Polymer
521 = High
voltage
523 = Facedown
terminal
525 = 125°C
rated
527 = Facedown
terminal
529 = Substrate
terminal
530 = 125°C High
capacitance
A
B
C
D
H
I
J
K
L
M
P
Q
S
T
U
V
W
X
Y
First two
digits
represent
significant
figures.
Third digit
specifies
number of
zeros.
K = ±10%
M = ±20%
002 = 2
2R5 = 2.5
003 = 3
004 = 4
006 = 6.3
008 = 8
010 = 10
011 = 11
12R = 12.5
016 = 16
018 = 18
020 = 20
025 = 25
035 = 35
050 = 50
063 = 63
075 = 75
A =
N/A
T = 100% Matte tin
(Sn)-plated
H*** = Tin/lead
(SnPb) solder coated
(5% Pb minimum)
P* = Ni-Pd-Au-plated
A** = Ni-Au
E = ESR last three
digits specify ESR
in mΩ
(045 = 45 mΩ).
DC Leakage max
0.1 CV
K = ESR last three
digits specify ESR
in mΩ.
DC Leakage max
0.05 CV
I = ESR last three
digits specify ESR
in mΩ.
DC Leakage max
0.03 CV
Blank = 7" reel
7280**** = 13"
reel
Gold termination available upon request
Non-magnetic terminations available for customized solutions. For availability and technical information, please contact your KEMET sales
representative.
Letter "N" in the FR position for parts identified with ^ in the part number table denotes 2000 hrs of Endurance time
* P termination only available on select part numbers
** A termination only available on T529 part numbers
*** H termination not available for T527/T529 part numbers
**** 13" reel not available for T520A case and some other part numbers
```

### Page 4

```text
4 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Ordering Information cont.
TF08
T F 08A 226 M 016 A P E200
Capacitor
Class Series Case Size Capacitance Code
(pF)
Capacitance
Tolerance
Rated Voltage
(VDC)
Failure
Rate/
Design
Termination Finish ESR Code
T =
Tantalum
F= Ultrathin
polymer solution-
Facedown
construction
08A =
3216/0.8
max height
First two digits
represent
significant
figures. Third digit
specifies number
of zeros.
M = ±20% 006 = 6.3
016 = 16
A = N/A P = Ni-Pd-Au-plated E = ESR Last
three digits
specify ESR
in mΩ (200 =
200mΩ)
Performance Characteristics
Item Performance Characteristics
Operating Temperature −55°C to 85°C/105°C/125°C (refer to part number for maximum temperature rating)
Rated Capacitance Range 0.68 – 1,500 µF at 120 Hz/25°C *
Capacitance Tolerance K tolerance (10%), M tolerance (20%)
Rated Voltage Range 2 – 75 V
DF (120 Hz) Refer to Part Number Electrical Specification Table*
ESR (100 kHz) Refer to Part Number Electrical Specification Table**
Leakage Current Refer to Part Number Electrical Specification Table
* For parts identified with ^ symbol in the part numbers table, apply 1.5 V DC for measurement
** For PN T520B477M2R5ATE014 the ESR measurement should be taken at 300 to 500kHz
```

### Page 5

```text
5 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Qualification
*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100, T520B337M2R5ATE009, T520B337M2R5NTE009)
and for T521 parts rated 105°C
*2 Please refer to part number specifications for individual temperature classification.
*3 IL = Initial limit
*4 For T527/T529 > 20 V test temperature is at + 15 to +35°C, test voltage at 1.16 x V R (except T527T226M025ATE100 test temperature is +105°C)
 For T527/T529/TF , 6 V test voltage is 1.27 x rated voltage
 For TFA08226M016 and T521V336M035AT test voltage is 1.15 x rated voltage
*5 +85°C measurement is applicable to: T527T226M025ATE100
*6 Delta cap condition of +50/ 0% is applicable to: T527T226M025APE100
*7 DF at 1.5 X IL is applicable to: T527T226M025APE100
*8 There are some PN with 1000 hrs, please refer to the part numbers table
Test Condition Characteristics
Endurance
Temperature: 85°C, 105°C *2
Voltage: 1.0 Rated Voltage
Time: 2,000 Hours *8
Δ C/C Within −20%/+10% of initial value or ±20 *1
DF Within initial limits or 1.5 x initial limit *1
DCL
Within initial limit *1
Within 1.25 x initial limit
Within 1.5 x initial limit (for TF08A)
ESR Within 2.0 x initial limit or N/A *1
Endurance
Temperature: 125°C *2
Voltage: 2/3 rated voltage
 0.8 rated voltage (for parts with
 derate category 7 and 8)
Time: 2,000 hours *8
Δ C/C Within -20/+10 of initial value
DF Within initial limit
DCL Within 2.0 x initial limit
ESR Within 2.0 x initial limit
Storage Life
Temperature: 105°C, 125°C *2
Voltage: 0 Voltage
Time: 2,000 Hours
(This test is N/A for *1)
Δ C/C Within −20%/+10% of initial value
DF Within initial limits
DCL
Within 1.25 x initial limit
T521: 1.25 x IL at 105°C, 2x IL at 125°C
T525/T530: Within 2.0 x initial limit
ESR Within 2.0 x initial limit
```

### Page 6

```text
6 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Qualification cont.
*1 For case code 3528-21 and lower identified with ^ at the part number table (except the T520A, T527T226M025ATE100)
*2 Please refer to part number specifications for individual temperature classification.
*3 IL = Initial limit
*4 For T527/T529 > 20 V test temperature is at + 15 to +35°C, test voltage at 1.16 x V R (except T527T226M025ATE100 test temperature is +105°C)
 For T527/T529/TF , 6 V test voltage is 1.27 x rated voltage
 For TFA08226M016 , T521V476M035AT and T521V336M035AT test voltage is 1.15 x rated voltage
*5 +85°C measurement is applicable to: T527T226M025ATE100
*6 Delta cap condition of +50/ 0% is applicable to: T527T226M025APE100
*7 DF at 1.5 X IL is applicable to: T527T226M025APE100
Humidity
Temperature: 60°C
Voltage: No Load
Humidity: 90% RH
Time: 500 Hours, 1,000 Hours (T525, T530)
Δ C/C
Within −5%/+35% of initial value or −20%, +30% of
initial DC/C limit *1
T520B477M2R5ATE014: −20% to +50% of initial DC/C
limit
DF Within initial limits
T527/T529/TF08A: Within 1.5 x initial limits *3
DCL
Within 5.0 x initial limit
T521/T525/T529/T530: Within 3.0 x initial limit *3
T527/TF08A: Within initial limits
ESR Within 2.0 x initial limit
T525/T527/T529/T530/TF08A: N/A *3
Temperature
Stability
Extreme temperature exposure at
a succession of continuous steps
at +25°C, −55°C, +25°C, +85°C,
+105°/125°C*2, +25°C
+25°C −55°C
+85°C (N/A
T527/T529/
TF08A)*5
+105°C/+125°C *2
Δ
C/C IL*3
±20%
0% to −20% of
DC/C*1
±20%
+50% to 0% of
DC/C*6
±30%
+50% to 0% of
DC/C*1*6
DF IL IL 1.2 x IL
1.5 x IL*7 1.5 x IL
DCL IL N/A 10 x IL 10 x IL
Surge Voltage
Temperature: 105°C, 85°C *1, *2, *4
Voltage: 1.32 x Rated voltage *4
 1.0 x Rated voltage *1
Time: 1,000 cycles
Δ C/C Within −20%/+10% of initial value or ±20% *1
DF Within initial limits
DCL Within initial limits
ESR Within initial limits or N/A *1
Mechanical
Shock/Vibration
MIL–STD–202, Method 213, Condition I,
100 G Peak. Δ C/C Within ±10% of initial value or initial DC/C limits *1
MIL–STD–202, Method 204, Condition D,
10 Hz to 2,000 Hz, 20 G peak
DF Within initial limits
DCL Within initial limits
```

### Page 7

```text
7 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Reliability
KO-CAP capacitors have an average failure rate of 0.5 %/1,000 hours at category voltage, U C, and category temperature,
TC. These capacitors are qualified using industry test standards at UC and TC. The minimum test time (1,000 hours or 2,000
hours) is dependent on the product.
The actual life expectancy of KO-CAP capacitors increases when application voltage, U A, and application temperature, TA,
are lower than UC and TC. As a general guideline, when UA < 0.9 * UC and TA < 85°C, the life expectancy will typically exceed
the useful lifetime of most hardware (> 10 years).
The lifetime of a KO-CAP capacitor at a specific application voltage and temperature can be modeled using the equations
below. A failure is defined as passing enough current to blow a 1-amp fuse. The calculation is an estimation based on
empirical results and is not a guarantee.
TAF = e[ ( )]
Ea
k
1
273+TA
1
273+TC
TAF = acceleration factor due to temperature, unitless
where:
Ea = activation energy, 1.4 eV
k = Boltzmann’s constant, 8.617E-5 eV/K
TA = application temperature, °C
TC = category temperature, °C
VAF = ( )
UC
UA
n
VAF = acceleration factor due to voltage, unitless
where:
UC = category voltage, volt
UA = application voltage, volt
n = exponent, 16
AF = VAF * TAF
AF = acceleration factor, unitless
where:
TAF = accerlation factor due to temperature, unitless
VAF = acceleration factor due to voltage, unitless
* AFLifeUA ,TA
= LifeUC ,TC
LifeUA, TA = estimated life application voltage
 and temperature, years
where:
AF = acceleration factor, unitless
LifeUC, TC = guaranteed life category voltage
 and temperature, years
Terms:
Category voltage, U C : maximum recommended peak DC operating voltage for continuous operation at the category temperature, T C
Rated voltage, U R : maximum recommended peak DC operating voltage for continuous operation up to the rated temperature, T R
Category temperature, T C : maximum recommended operating temperature. Voltage derating may be required at T C
Rated temperature, T R : maximum recommended operating temperature without voltage derating. T R is equal to or lower than TC
Reliability Table 1 – Common temperature range classifications
85°C (T R) /
85°C (TC)
Rated Voltage (U R) 2.5 4.0 6.3 8.0 10.0 12.5 16.0 20.0 25.0 35.0 50.0 63.0 75.0
Category Voltage (U C) 2.5 4.0 6.3 8.0 10.0 12.5 16.0 20.0 25.0 35.0 50.0 63.0 75.0
105°C (TR) /
105°C (TC)
Rated Voltage (U R) 2.5 4.0 6.3 8.0 10.0 12.5 16.0 20.0 25.0 35.0 50.0 63.0 75.0
Category Voltage (U C) 2.5 4.0 6.3 8.0 10.0 12.5 16.0 20.0 25.0 35.0 50.0 63.0 75.0
105°C (TR) /
125°C (TC)
Rated Voltage (U R) 2.5 4.0 6.3 8.0 10.0 12.5 16.0 20.0 25.0 35.0 50.0 63.0 75.0
Category Voltage (U C) 1.7 2.7 4.2 5.4 6.7 8.4 10.7 13.4 16.8 23.5 33.5 42.2 50.3
```

### Page 8

```text
8 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
1
10
100
1000
100 1,000 10,000 100,000 1,000,000 10,000,000
Capacitance (uF)
Frequency (Hz)
T520B157M006ATE035
T520C227M006ATE025
T520V337M006ATE015
T520D337M006ATE009
1
10
100
100 1,000 10,000 100,000 1,000,000 10,000,000
T521V476M020ATE055
T521V336M025ATE060
T521V156M035ATE100
Capacitance (µF)
Frequency (Hz)
1
10
100
1,000
100 1,000 10,000 100,000 1,000,000 10,000,000
Capacitance (μF)
Frequency (Hz)
T530D227M006ATE006
T530Y337M006ATE005
T530X477M006ATE004
Capacitance vs. Frequency
Capacitance vs. Frequency
Capacitance vs. Frequency
T530 High Cap/Low ESR (2 V – 10 V)
T521 High Voltage (12 V – 75 V)
T520 Standard (2 V – 10 V)
ESR vs. Frequency
ESR vs. Frequency
ESR vs. Frequency
0.001
0.01
0.1
1
10
100
100 1,000 10,000 100,000 1,000,000 10,000,000
Impedance,ESR (Ohms)
Frequency (Hz)
T520B157M006ATE035_Imp
T520C227M006ATE025_Imp
T520V337M006ATE015_Imp
T520D337M006ATE009_Imp
T520B157M006ATE035_ESR
T520C227M006ATE025_ESR
T520V337M006ATE015_ESR
T520D337M006ATE009_ESR
0.01
0.1
1
10
100
100 1,000 10,000 100,000 1,000,000 10,000,000
Impedance, ESR (Ohms)
Frequency (Hz)
T521V476M020ATE055_Imp
T521V336M025ATE060_Imp
T521V156M035ATE100_Imp
T521V476M020ATE055_ESR
T521V336M025ATE060_ESR
T521V156M035ATE100_ESR
0.001
0.01
0.1
1
10
100 1,000 10,000 100,000 1,000,000 10,000,000
Impedance, ESR (Ohms)
Frequency (Hz)
T530D227M006ATE006_Imp
T530Y337M006ATE005_Imp
T530X477M006ATE004_Imp
T530D227M006ATE006_ESR
T530Y337M006ATE005_ESR
T530X477M006ATE004_ESR
Electrical Characteristics
```

### Page 9

```text
9 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Dimensions – Millimeters (Inches)
Metric will govern
T520 / T521 / T525 / T530
SIDE VIEWCATHODE (-) END VIEW BOTTOM VIEWANODE (+) END VIEW
Glue pad
shape/design at
KEMET's option
P
Case
Size Component Dimensions
KEMET EIA L W H F
±0.1 ±(0.004)
S
±0.3 ±(0.012)
S1 ±0.4 (0.0157)
S2 ±0.2 (0.00)
B ±0.15
(Ref) ±0.006
X
(Ref)
P
(Ref)
R
(Ref)
T
(Ref)
A
(Min)
Typical
Weight
(mg)
A 3216-
18
3.2 ±0.2
(0.126 ±0.008)
1.6 ±0.2
(0.063 ±0.008)
1.6 ±0.2
(0.063 ±0.008)
1.2
(0.047)
0.8
(0.032) N/A 0.10 ±0.10
(0.004 ±0.004)
0.4
(0.016)
0.4
(0.016)
0.13
(0.005)
1.2
(0.047) 53
B 3528-
20
3.5 ±0.2
(0.138 ±0.008)
2.8 ±0.2
(0.110 ±0.008)
1.9 ±0.1*3
(0.075 ±0.004)
2.2
(0.087)
0.8 (0.032)
S1 = 0.8 (0.032) *2
S2 = 0.8 (0.032) *2
0.4
(0.016)
0.10 ±0.10
(0.004 ±0.004)
0.5
(0.020)
1.0
(0.039)
0.13
(0.005)
1.9
(0.075) 95
C 6032-
28
6.0 ±0.3
(0.236 ±0.012)
3.2 ±0.2
(0.126 ±0.008)
2.5 ±0.3
(0.098 ±0.012)
2.2
(0.087)
1.30
(0.051)
0.5
(0.020)
0.10 ±0.10
(0.004 ±0.004)
0.9
(0.035)
1.0
(0.039)
0.13
(0.005)
2.9
(0.114) 184
D 7343-
31
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
2.8 ±0.3
(0.110 ±0.012)
2.4
(0.094)
1.30
(0.051)
0.5
(0.020)
0.10 ±0.10
(0.004 ±0.004)
0.9
(0.035)
1.0
(0.039)
0.13
(0.005)
3.8
(0.150) 435
H 7360-
20
7.3 ±0.3
(0.287 ±0.012)
6.0 ±0.3
(0.236 ±0.012)
1.9 ±0.1
(0.075 ±0.004)
4.1
(0.161)
1.3
(0.051) N/A 0.10 ±0.10
(0.004 ±0.004) N/A N/A 0.13
(0.005)
3.3
(0.130) 385
J 7360-
15
7.3 ±0.3
(0.287 ±0.012)
6.0 ±0.3
(0.236 ±0.012)
1.5 (0.059)
Maximum
4.1
(0.161)
1.3
(0.051) N/A 0.10 ±0.10
(0.004 ±0.004) N/A N/A N/A 3.3
(0.130) 263
L 6032-
19
6.0 ±0.3
(0.236 ±0.012)
3.2 ±0.2
(0.126 ±0.008)
1.8 ±0.1
(0.071 ±0.004)
2.2
(0.087)
1.3
(0.051) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
2.5
(0.098) 187
M 3528-
15
3.5 ±0.2
(0.138 ±0.008)
2.8 ±0.2
(0.110 ±0.008)
1.4 ±0.1
(0.055 ±0.004)
2.2
(0.087)
0.8
(0.031) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
1.1
(0.043) 98
Q 7343-
12
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
1.1 ±0.1
(0.043 ±0.004)
2.4
(0.094)
1.3
(0.051) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
3.8
(0.150) 170
T 3528-
12
3.5 ±0.2
(0.138 ±0.008)
2.8 ±0.2
(0.110 ±0.008)
1.1 ±0.1
(0.043 ±0.004)
2.2
(0.087)
0.8
(0.031) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
1.9
(0.075) 55
U 6032-
15
6.0 ±0.3
(0.236 ±0.012)
3.2 ±0.2
(0.126 ±0.008)
1.4 ±0.1
(0.055 ±0.004)
2.2
(0.087)
1.3
(0.051) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
2.9
(0.114) 117
V 7343-
19
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
1.8 ±0.1*1
(0.071±0.004)
2.4
(0.094)
1.3
(0.051) N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
3.8
(0.150) 274
W 7343-
15
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
1.4 ±0.1
(0.055 ±0.004)
2.4(0.094)
2.8 ±0.2
(0.110 ±0.008)*2
1.30 (0.051)
S1 = 5.0 (0.197)*2
S2 = 1.3 (0.051) *2
N/A 0.05
(0.002) N/A N/A 0.13
(0.005)
3.8
(0.150) 223
X 7343-
43
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
4.0 ±0.3
(0.157 ±0.012)
2.4
(0.094)
1.3
(0.051)
0.5
(0.020)
0.10 ±0.10
(0.004 ±0.004)
1.7
(0.067)
1.0
(0.039)
0.13
(0.005)
3.8
(0.150) 554
Y 7343-
40
7.3 ±0.3
(0.287 ±0.012)
4.3 ±0.3
(0.169 ±0.012)
3.8 ±0.2
(0.150 ±0.008)
2.4
(0.094)
1.3
(0.051)
0.5
(0.020)
0.10 ±0.10
(0.004 ±0.004)
1.7
(0.067)
1.0
(0.039)
0.13
(0.005)
3.8
(0.150) 494
*1 Height tolerance is ±0.2 for V case T521 only
*2 S1 and S2 is for T528 series only
*3 Height tolerance is ±0.2 for: T520B with M & N terminations
```

### Page 10

```text
10 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Dimensions – Millimeters cont.
T523
SIDE VIEW
L
END VIEW
 W
H
BOTTOM VIEW
(H Case)
F
S S
BOTTOM VIEW
(V/W/J Case)
F
S S
KEMET EIA L W H F ±0.1
(±0.004)
S ±0.3
(±0.012)
Typical
Weight
(mg)
W 7343-15 7.3±0.3
(0.287±0.012)
4.3±0.3
(0.169±0.012)
1.4±0.1
(0.055±0.004)
2.4
(0.094)
1.3
(0.051) 223
J 7360-15 7.3±0.3
(0.287±0.012)
6.0±0.3
(0.236±0.012)
1.4±0.1
(0.055±0.004)
4.45
(0.175)
1.6
(0.063) 263
V 7343-20 7.3±0.3
(0.287±0.012)
4.3±0.3
(0.169±0.012)
1.9±0.1
(0.075±0.004)
2.4
(0.094)
1.3
(0.051) 274
H 7360-20 7.3±0.3
(0.287±0.012)
6.0±0.3
(0.236±0.012)
1.9±0.1
(0.075±0.004)
4.45
(0.175)
1.6
(0.063) 385
T527/TF
SIDE VIEW BOTTOM VIEWEND VIEW
T527 B-Case/T-Case
SIDE VIEW BOTTOM VIEWEND VIEW
W L
H
S S
F
Case Size Component Dimensions Typical Weight
KEMET EIA L W H F S (mg)
I 3216-10 3.2 ±0.2 1.6 ±0.2 0.9 ±0.1 1.2 ±0.1 0.8 ±0.2 70
08A 3216-08 3.2 ±0.2 1.6 ±0.2 0.8 Maximum 1.2 ±0.1 0.8 ±0.2 –
K 3528-10 3.5 ±0.2 2.8 ±0.2 1.0 Maximum 2.2 ±0.1 0.7 ±0.2 70
T 3528-12 3.5 ±0.2 2.8 ±0.2 1.1 ±0.1 2.2 ±0.1 0.7 ±0.2 55
S 3216-12 3.2 ±0.2 1.6 ±0.2 1.1 ±0.1 1.2 ±0.1 0.8 ±0.2 26.2
B 3528-20 3.5 ±0.2 2.8 ±0.2 1.9 ±0.1 2.2 ±0.1 0.7 ±0.2 95
```

### Page 11

```text
11 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Dimensions – Millimeters cont.
 T529
H
SIDE VIEW BOTTOM VIEWEND VIEW
 W L
 F
SS
Case Size Component Dimensions Typical Weight
KEMET EIA L W H F S (mg)
P 2012–10 2.0±0.1 1.25±0.1 1.0 maximum 0.9±0.1 0.55±0.1 11.4
I 3216–10 3.2±0.2 1.6±0.2 1.0 maximum 1.2±0.1 0.8±0.1 70
```

### Page 12

```text
12 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
2 470 V/7343-19 T520V477M002A(3)E040 94 10 40 2,200 2,000 3 105 3
2.5 47 A/3216-18 T520A476M2R5ATE090 ^ 11.7 8 * 90 1,150 2,000 3 105 3
2.5 68 A/3216-18 T520A686M2R5ATE070 ^ 17 8 * 70 1,300 2,000 3 105 3
2.5 68 A/3216-18 T520A686M2R5ATE080 ^ 17 8 * 80 1,200 2,000 3 105 3
2.5 100 T/3528-12 T520T107M2R5A(3)E040 25 8 40 1,600 2,000 3 105 3
2.5 100 T/3528-12 T520T107M2R5A(3)E070 25 8 70 1,220 2,000 3 105 3
2.5 100 T/3528-12 T525T107M2R5A(3)E080 25 10 80 1,100 2,000 3 125 5
2.5 100 B/3528-20 T520B107M2R5A(3)E025 25 8 25 2,300 2,000 3 105 3
2.5 100 B/3528-20 T520B107M2R5A(3)E035 25 8 35 1,900 2,000 3 105 3
2.5 100 B/3528-20 T520B107M2R5A(3)E040 25 8 40 1,800 2,000 3 105 3
2.5 100 B/3528-20 T520B107M2R5A(3)E070 25 8 70 1,350 2,000 3 105 3
2.5 150 U/6032-15 T520U157M2R5A(3)E055 37.5 8 55 1,600 2,000 3 105 3
2.5 220 A/3216-18 T520A227M2R5ATE025 ^ 55 8 * 25 2,191 2,000 3 105 3
2.5 220 A/3216-18 T520A227M2R5ATE035 ^ 55 8 * 35 1,852 2,000 3 105 3
2.5 220 B/3528-20 T525B227M2R5ATE009 55 8 9 (1) 3,760 2,000 3 125 7
2.5 220 B/3528-20 T525B227M2R5ATE012 55 8 12 3,250 2,000 3 125 7
2.5 220 B/3528-20 T520B227M2R5A(3)E015 55 8 15 2,900 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E018 55 8 18 2,700 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E021 55 8 21 2,500 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E025 55 8 25 2,300 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E030 55 8 30 2,100 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E035 55 8 35 1,900 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E055 55 8 55 1,500 2,000 3 105 3
2.5 220 B/3528-20 T520B227M2R5A(3)E070 55 8 70 1,350 2,000 3 105 3
2.5 220 T/3528-12 T520T227M2R5ATE070 ^ 55 10 * 70 1,512 2,000 3 105 3
2.5 220 T/3528-12 T520T227M2R5ATE035 ^ 55 8 * 35 2,390 2,000 3 105 3
2.5 220 T/3528-12 T520T227M2R5ATE030 ^ 55 10 * 30 2,309 2,000 3 105 3
2.5 220 U/6032-15 T520U227M2R5A(3)E055 55 8 55 1,600 2,000 3 105 3
2.5 220 C/6032-28 T520C227M2R5A(3)E025 55 8 25 2,600 2,000 3 105 3
2.5 220 C/6032-28 T520C227M2R5A(3)E045 55 8 45 1,900 2,000 3 105 3
2.5 220 W/7343-15 T520W227M2R5A(3)E025 55 10 25 2,700 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E006 55 10 6 5,600 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E007 55 10 7 5,200 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E009 55 10 9 4,600 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E012 55 10 12 3,900 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E015 55 10 15 3,500 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E025 55 10 25 2,700 2,000 3 105 3
2.5 220 V/7343-19 T520V227M2R5A(3)E045 55 10 45 2,000 2,000 3 105 3
2.5 220 D/7343-31 T520D227M2R5A(3)E007 55 10 7 5,700 2,000 3 105 3
2.5 220 D/7343-31 T520D227M2R5A(3)E040 55 10 40 2,400 2,000 3 105 3
2.5 330 T/3528-12 T527T337M2R5APE020 ^ 82.5 10 20 3,162 2,000 3 105 3
2.5 330 T/3528-12 T527T337M2R5APE025 ^ 82.5 10 25 2,828 2,000 3 105 3
2.5 330 T/3528-12 T527T337M2R5APE030 ^ 82.5 10 30 2,582 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5ATE009 ^ 82.5 8 * 9(1) 4,714 1,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 13

```text
13 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
2.5 330 B/3528-20 T520B337M2R5NTE009 ^ 82.5 8 * 9(1) 4,714 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5ATE012 ^ 83 8 * 12 2,700 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5A(3)E015 82.5 8 15 2,900 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5A(3)E018 82.5 8 18 2,700 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5A(3)E035 82.5 8 35 1,900 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5A(3)E045 82.5 8 45 1,700 2,000 3 105 3
2.5 330 B/3528-20 T520B337M2R5A(3)E070 82.5 8 70 1,350 2,000 3 105 3
2.5 330 B/3528-20 T525B337M2R5ATE009 82.5 8 9 (1) 3,760 2,000 3 125 7
2.5 330 B/3528-20 T525B337M2R5ATE012 82.5 8 12 3,250 2,000 3 125 7
2.5 330 C/6032-28 T520C337M2R5A(3)E015 82.5 8 15 3,300 2,000 3 105 3
2.5 330 C/6032-28 T520C337M2R5A(3)E018 82.5 8 18 3,000 2,000 3 105 3
2.5 330 C/6032-28 T520C337M2R5A(3)E025 82.5 8 25 2,600 2,000 3 105 3
2.5 330 C/6032-28 T520C337M2R5A(3)E045 82.5 8 45 1,900 2,000 3 105 3
2.5 330 L/6032-19 T520L337M2R5A(3)E009 82.5 8 9 4,100 2,000 3 105 3
2.5 330 L/6032-19 T520L337M2R5A(3)E012 82.5 8 12 3,500 2,000 3 105 3
2.5 330 L/6032-19 T520L337M2R5A(3)E025 82.5 8 25 2,400 2,000 3 105 3
2.5 330 W/7343-15 T520W337M2R5A(3)E015 82.5 10 15 3,500 2,000 3 105 3
2.5 330 W/7343-15 T520W337M2R5A(3)E025 82.5 10 25 2,700 2,000 3 105 3
2.5 330 W/7343-15 T520W337M2R5A(3)E040 82.5 10 40 2,100 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E006 82.5 10 6 5,600 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E007 82.5 10 7 5,200 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E009 82.5 10 9 4,600 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E012 82.5 10 12 3,900 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E015 82.5 10 15 3,500 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E018 82.5 10 18 3,200 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E025 82.5 10 25 2,700 2,000 3 105 3
2.5 330 V/7343-19 T520V337M2R5A(3)E040 82.5 10 40 2,200 2,000 3 105 3
2.5 330 D/7343-31 T520D337M2R5A(3)E006 82.5 10 6 6,100 2,000 3 105 3
2.5 330 D/7343-31 T520D337M2R5A(3)E007 82.5 10 7 5,700 2,000 3 105 3
2.5 330 D/7343-31 T525D337M2R5A(3)E025 82.5 10 25 3,000 2,000 3 125 5
2.5 470 B/3528-20 T520B477M2R5ATE014 ^ 188 8 * 14(1) 3,780 1,000 3 85 1
2.5 470 B/3528-20 T520B477M2R5NTE014 ^ 188 8 * 14(1) 3,780 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E006 117.5 10 6 5,600 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E007 117.5 10 7 5,200 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E009 117.5 10 9 4,600 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E012 117.5 10 12 3,900 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E015 117.5 10 15 3,500 2,000 3 105 3
2.5 470 V/7343-19 T520V477M2R5A(3)E018 117.5 10 18 3,200 2,000 3 105 3
2.5 470 C/6032-28 T520C477M2R5A(3)E025 117.5 8 25 2,600 2,000 3 105 3
2.5 470 C/6032-28 T520C477M2R5A(3)E045 117.5 8 45 1,900 2,000 3 105 3
2.5 470 D/7343-31 T530D477M2R5A(3)E005 117.5 8 5 7,100 2,000 3 125 5
2.5 470 D/7343-31 T520D477M2R5A(3)E006 117.5 10 6 6,100 2,000 3 105 3
2.5 470 D/7343-31 T530D477M2R5A(3)E006 117.5 8 6 6,500 2,000 3 125 5
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 14

```text
14 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
2.5 470 D/7343-31 T520D477M2R5A(3)E007 117.5 10 7 5,700 2,000 3 105 3
2.5 470 D/7343-31 T520D477M2R5A(3)E009 117.5 10 9 5,000 2,000 3 105 3
2.5 470 D/7343-31 T530D477M2R5A(3)E010 117.5 8 10 5,000 2,000 3 125 5
2.5 470 D/7343-31 T525D477M2R5A(3)E025 117.5 10 25 3,000 2,000 3 125 5
2.5 560 D/7343-31 T530D567M2R5A(3)E005 140 8 5 7,100 2,000 3 125 5
2.5 680 D/7343-31 T530D687M2R5A(3)E006 170 8 6 6,500 2,000 3 125 5
2.5 680 D/7343-31 T530D687M2R5A(3)E007 170 8 7 6,000 2,000 3 125 5
2.5 680 D/7343-31 T520D687M2R5A(3)E010 170 10 10 4,700 2,000 3 105 3
2.5 680 D/7343-31 T530D687M2R5A(3)E010 170 8 10 5,000 2,000 3 125 5
2.5 680 D/7343-31 T520D687M2R5A(3)E015 170 10 15 3,900 2,000 3 105 3
2.5 680 D/7343-31 T525D687M2R5A(3)E025 170 10 25 3,000 2,000 3 125 5
2.5 680 D/7343-31 T520D687M2R5A(3)E040 170 10 40 2,400 2,000 3 105 3
2.5 680 Y/7343-40 T530Y687M2R5A(3)E005 170 8 5 7,300 2,000 3 125 5
2.5 680 Y/7343-40 T530Y687M2R5A(3)E006 170 8 6 6,600 2,000 3 125 5
2.5 680 Y/7343-40 T530Y687M2R5A(3)E007 170 8 7 6,100 2,000 3 125 5
2.5 680 Y/7343-40 T520Y687M2R5A(3)E015 170 10 15 4,000 2,000 3 105 3
2.5 680 Y/7343-40 T520Y687M2R5A(3)E025 170 10 25 3,100 2,000 3 105 3
2.5 680 X/7343-43 T530X687M2R5A(3)E006 170 8 6 6,700 2,000 3 125 5
2.5 1000 D/7343-31 T520D108M2R5A(3)E006 250 10 6 6,100 2,000 3 105 3
2.5 1000 D/7343-31 T520D108M2R5A(3)E007 250 10 7 5,700 2,000 3 105 3
2.5 1000 D/7343-31 T520D108M2R5A(3)E009 250 10 9 5,000 2,000 3 105 3
2.5 1000 D/7343-31 T520D108M2R5A(3)E010 250 10 10 4,700 2,000 3 105 3
2.5 1000 D/7343-31 T520D108M2R5A(3)E015 250 10 15 3,900 2,000 3 105 3
2.5 1000 D/7343-31 T520D108M2R5A(3)E030 250 10 30 2,700 2,000 3 105 3
2.5 1000 Y/7343-40 T530Y108M2R5A(3)E005 250 8 5 7,300 2,000 3 125 5
2.5 1000 Y/7343-40 T530Y108M2R5A(3)E006 250 8 6 6,600 2,000 3 125 5
2.5 1000 Y/7343-40 T520Y108M2R5A(3)E010 250 10 10 4,900 2,000 3 105 3
2.5 1000 Y/7343-40 T520Y108M2R5A(3)E015 250 10 15 4,000 2,000 3 105 3
2.5 1000 Y/7343-40 T520Y108M2R5A(3)E025 250 10 25 3,100 2,000 3 105 3
2.5 1000 X/7343-43 T530X108M2R5A(3)E004 250 8 4 8,200 2,000 3 125 5
2.5 1000 X/7343-43 T530X108M2R5A(3)E005 250 8 5 7,300 2,000 3 125 5
2.5 1000 X/7343-43 T530X108M2R5A(3)E006 250 8 6 6,700 2,000 3 125 5
2.5 1000 X/7343-43 T520X108M2R5A(3)E010 250 10 10 5,000 2,000 3 105 3
2.5 1500 Y/7343-40 T520Y158M2R5A(3)E015 375 10 15 4,000 2,000 3 105 3
2.5 1500 X/7343-43 T530X158M2R5A(3)E005 375 8 5 7,300 2,000 3 125 5
2.5 1500 X/7343-43 T520X158M2R5A(3)E015 375 10 15 4,100 2,000 3 105 3
3 100 B/3528-20 T525B107M003A(3)E080 30 8 80 1,300 2,000 3 125 5
3 100 B/3528-20 T520B107M003A(3)E025 30 8 25 2,300 2,000 3 105 3
3 100 B/3528-20 T520B107M003A(3)E035 30 8 35 1,900 2,000 3 105 3
3 100 B/3528-20 T520B107M003A(3)E040 30 8 40 1,800 2,000 3 105 3
3 100 B/3528-20 T520B107M003A(3)E070 30 8 70 1,350 2,000 3 105 3
3 150 B/3528-20 T520B157M003A(3)E025 45 8 25 2,300 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 15

```text
15 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
3 150 B/3528-20 T520B157M003A(3)E035 45 8 35 1,900 2,000 3 105 3
3 150 B/3528-20 T520B157M003A(3)E040 45 8 40 1,800 2,000 3 105 3
3 150 B/3528-20 T520B157M003A(3)E070 45 8 70 1,350 2,000 3 105 3
3 150 B/3528-20 T525B157M003A(3)E080 45 8 80 1,300 2,000 3 125 5
3 330 V/7343-19 T520V337M003A(3)E009 99 10 9 4,600 2,000 3 105 3
3 330 V/7343-19 T520V337M003A(3)E012 99 10 12 3,900 2,000 3 105 3
3 330 V/7343-19 T520V337M003A(3)E015 99 10 15 3,500 2,000 3 105 3
3 330 V/7343-19 T520V337M003A(3)E025 99 10 25 2,700 2,000 3 105 3
3 330 D/7343-31 T525D337M003A(3)E025 99 10 25 3,000 2,000 3 125 5
3 470 D/7343-31 T530D477M003A(3)E010 141 8 10 5,000 2,000 3 125 5
3 470 D/7343-31 T525D477M003A(3)E025 141 10 25 3,000 2,000 3 125 5
3 680 D/7343-31 T530D687M003A(3)E010 204 8 10 5,000 2,000 3 125 5
3 680 D/7343-31 T520D687M003A(3)E015 204 10 15 3,900 2,000 3 105 3
3 680 D/7343-31 T525D687M003A(3)E025 204 10 25 3,000 2,000 3 125 5
3 680 D/7343-31 T520D687M003A(3)E040 204 10 40 2,400 2,000 3 105 3
3 1000 X/7343-43 T530X108M003A(3)E010 300 8 10 5,200 2,000 3 125 5
3 1000 X/7343-43 T520X108M003A(3)E015 300 10 15 4,100 2,000 3 105 3
3 1000 X/7343-43 T520X108M003A(3)E030 300 10 30 2,900 2,000 3 105 3
3 1500 X/7343-43 T530X158M003A(3)E008 450 8 8 5,800 2,000 3 125 5
4 15 T/3528-12 T520T156M004A(3)E100 6 8 100 1,000 2,000 3 105 3
4 33 A/3216-18 T520A336M004ATE070 ^ 13.2 8 * 70 1,300 2,000 3 105 3
4 33 A/3216-18 T520A336M004ATE080 ^ 13.2 8 * 80 1,200 2,000 3 105 3
4 47 A/3216-18 T520A476M004A(3)E070 ^ 18.8 8 * 70 1,309 2,000 3 105 3
4 47 A/3216-18 T520A476M004ATE080 ^ 18.8 8 * 80 1,200 2,000 3 105 3
4 47 T/3528-12 T520T476M004A(3)E070 18.8 8 70 1,220 2,000 3 105 3
4 68 A/3216-18 T520A686M004ATE180 ^ 27 8 * 180 816 2,000 3 105 3
4 68 T/3528-12 T520T686M004A(3)E070 27.2 8 70 1,220 2,000 3 105 3
4 68 B/3528-20 T520B686M004A(3)E025 27.2 8 25 2,300 2,000 3 105 3
4 68 B/3528-20 T520B686M004A(3)E035 27.2 8 35 1,900 2,000 3 105 3
4 68 B/3528-20 T520B686M004A(3)E040 27.2 8 40 1,800 2,000 3 105 3
4 68 B/3528-20 T520B686M004A(3)E070 27.2 8 70 1,350 2,000 3 105 3
4 68 B/3528-20 T525B686M004A(3)E080 27.2 8 80 1,300 2,000 3 125 5
4 68 U/6032-15 T520U686M004A(3)E055 27.2 8 55 1,600 2,000 3 105 3
4 100 I/3216-10 T527I107M004ATE200 ^ 40 8 * 200 707 1,000 3 105 3
4 100 A/3216-18 T520A107M004ATE150 ^ 40 8 * 150 890 2,000 3 105 3
4 100 A/3216-18 T520A107M004ATE200 ^ 40 8 * 200 770 2,000 3 105 3
4 100 T/3528-12 T520T107M004A(3)E070 40 8 70 1,220 2,000 3 105 3
4 100 T/3528-12 T520T107M004A(3)E150 40 8 150 800 2,000 3 105 3
4 100 B/3528-20 T520B107M004A(3)E025 40 8 25 2,300 2,000 3 105 3
4 100 B/3528-20 T520B107M004A(3)E035 40 8 35 1,900 2,000 3 105 3
4 100 B/3528-20 T520B107M004A(3)E040 40 8 40 1,800 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 16

```text
16 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
4 100 B/3528-20 T520B107M004A(3)E070 40 8 70 1,350 2,000 3 105 3
4 100 B/3528-20 T525B107M004A(3)E080 40 8 80 1,300 2,000 3 125 5
4 100 U/6032-15 T520U107M004A(3)E055 40 8 55 1,600 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E015 60 8 15 2,900 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E018 60 8 18 2,700 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E025 60 8 25 2,300 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E030 60 8 30 2,100 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E035 60 8 35 1,900 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E040 60 8 40 1,800 2,000 3 105 3
4 150 B/3528-20 T520B157M004A(3)E070 60 8 70 1,350 2,000 3 105 3
4 150 U/6032-15 T520U157M004A(3)E055 60 8 55 1,600 2,000 3 105 3
4 150 C/6032-28 T520C157M004A(3)E015 60 8 15 3,300 2,000 3 105 3
4 150 C/6032-28 T520C157M004A(3)E025 60 8 25 2,600 2,000 3 105 3
4 150 C/6032-28 T520C157M004A(3)E045 60 8 45 1,900 2,000 3 105 3
4 150 C/6032-28 T520C157M004A(3)E100 60 8 100 1,300 2,000 3 105 3
4 150 V/7343-19 T520V157M004A(3)E007 60 10 7 5,200 2,000 3 105 3
4 150 V/7343-19 T520V157M004A(3)E009 60 10 9 4,600 2,000 3 105 3
4 150 V/7343-19 T520V157M004A(3)E012 60 10 12 3,900 2,000 3 105 3
4 150 V/7343-19 T520V157M004A(3)E015 60 10 15 3,500 2,000 3 105 3
4 150 V/7343-19 T520V157M004A(3)E025 60 10 25 2,700 2,000 3 105 3
4 150 D/7343-31 T520D157M004A(3)E007 60 10 7 5,700 2,000 3 105 3
4 220 K/3528-10 T527K227M004APE025 ^ 88 10 * 25 2,049 1,000 3 105 3
4 220 K/3528-10 T527K227M004APE030 ^ 88 10 * 30 1,871 1,000 3 105 3
4 220 T/3528-12 T520T227M004ATE025 ^ 176 10 * 25 2,530 2,000 3 105 3
4 220 T/3528-12 T520T227M004ATE030 ^ 176 10 * 30 2,309 2,000 3 105 3
4 220 T/3528-12 T520T227M004ATE035 ^ 176 10 * 35 2,138 2,000 3 105 3
4 220 B/3528-20 T520B227M004A(3)E035 88 8 35 1,900 2,000 3 105 3
4 220 B/3528-20 T520B227M004A(3)E045 88 8 45 1,700 2,000 3 105 3
4 220 B/3528-20 T520B227M004A(3)E070 88 8 70 1,350 2,000 3 105 3
4 220 C/6032-28 T520C227M004A(3)E015 88 8 15 3,300 2,000 3 105 3
4 220 C/6032-28 T520C227M004A(3)E018 88 8 18 3,000 2,000 3 105 3
4 220 C/6032-28 T520C227M004A(3)E025 88 8 25 2,600 2,000 3 105 3
4 220 C/6032-28 T520C227M004A(3)E045 88 8 45 1,900 2,000 3 105 3
4 220 C/6032-28 T520C227M004A(3)E055 88 8 55 1,700 2,000 3 105 3
4 220 L/6032-19 T520L227M004A(3)E012 88 8 12 3,500 2,000 3 105 3
4 220 L/6032-19 T520L227M004A(3)E025 88 8 25 2,400 2,000 3 105 3
4 220 W/7343-15 T520W227M004A(3)E025 88 10 25 2,700 2,000 3 105 3
4 220 W/7343-15 T520W227M004A(3)E040 88 10 40 2,100 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E006 88 10 6 5,600 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E007 88 10 7 5,200 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E009 88 10 9 4,600 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 17

```text
17 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
4 220 V/7343-19 T520V227M004A(3)E012 88 10 12 3,900 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E015 88 10 15 3,500 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E018 88 10 18 3,200 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E025 88 10 25 2,700 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E040 88 10 40 2,200 2,000 3 105 3
4 220 V/7343-19 T520V227M004A(3)E045 88 10 45 2,000 2,000 3 105 3
4 220 D/7343-31 T520D227M004A(3)E006 88 10 6 6,100 2,000 3 105 3
4 220 D/7343-31 T520D227M004A(3)E007 88 10 7 5,700 2,000 3 105 3
4 220 D/7343-31 T520D227M004A(3)E012 88 10 12 4,300 2,000 3 105 3
4 220 D/7343-31 T525D227M004A(3)E025 88 10 25 3,000 2,000 3 125 5
4 220 D/7343-31 T520D227M004A(3)E065 88 10 65 1,900 2,000 3 105 3
4 330 C/6032-28 T520C337M004A(3)E025 132 8 25 2,600 2,000 3 105 3
4 330 C/6032-28 T520C337M004A(3)E045 132 8 45 1,900 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E007 132 10 7 5,200 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E009 132 10 9 4,600 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E012 132 10 12 3,900 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E018 132 10 18 3,200 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E025 132 10 25 2,700 2,000 3 105 3
4 330 V/7343-19 T520V337M004A(3)E040 132 10 40 2,200 2,000 3 105 3
4 330 D/7343-31 T530D337M004A(3)E005 132 8 5 7,100 2,000 3 125 5
4 330 D/7343-31 T520D337M004A(3)E006 132 10 6 6,100 2,000 3 105 3
4 330 D/7343-31 T530D337M004A(3)E006 132 8 6 6,500 2,000 3 125 5
4 330 D/7343-31 T520D337M004A(3)E007 132 10 7 5,700 2,000 3 105 3
4 330 D/7343-31 T520D337M004A(3)E009 132 10 9 5,000 2,000 3 105 3
4 330 D/7343-31 T520D337M004A(3)E012 132 10 12 4,300 2,000 3 105 3
4 330 D/7343-31 T520D337M004A(3)E015 132 10 15 3,900 2,000 3 105 3
4 330 D/7343-31 T525D337M004A(3)E025 132 10 25 3,000 2,000 3 125 5
4 330 D/7343-31 T520D337M004A(3)E040 132 10 40 2,400 2,000 3 105 3
4 330 D/7343-31 T520D337M004A(3)E045 132 10 45 2,200 2,000 3 105 3
4 470 D/7343-31 T530D477M004A(3)E006 188 8 6 6,500 2,000 3 125 5
4 470 D/7343-31 T520D477M004A(3)E010 188 10 10 4,700 2,000 3 105 3
4 470 D/7343-31 T530D477M004A(3)E010 188 8 10 5,000 2,000 3 125 5
4 470 D/7343-31 T520D477M004A(3)E012 188 10 12 4,300 2,000 3 105 3
4 470 D/7343-31 T520D477M004A(3)E015 188 10 15 3,900 2,000 3 105 3
4 470 D/7343-31 T520D477M004A(3)E018 188 10 18 3,500 2,000 3 105 3
4 470 D/7343-31 T520D477M004A(3)E025 188 10 25 3,000 2,000 3 105 3
4 470 D/7343-31 T525D477M004A(3)E025 188 10 25 3,000 2,000 3 125 5
4 470 D/7343-31 T520D477M004A(3)E040 188 10 40 2,400 2,000 3 105 3
4 470 D/7343-31 T525D477M004A(3)E040 188 10 40 2,400 2,000 3 125 5
4 470 Y/7343-40 T530Y477M004A(3)E005 188 8 5 7,300 2,000 3 125 5
4 470 Y/7343-40 T530Y477M004A(3)E006 188 8 6 6,600 2,000 3 125 5
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 18

```text
18 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
4 680 D/7343-31 T520D687M004A(3)E012 272 10 12 4,300 2,000 3 105 3
4 680 D/7343-31 T520D687M004A(3)E015 272 10 15 3,900 2,000 3 105 3
4 680 D/7343-31 T520D687M004A(3)E025 272 10 25 3,000 2,000 3 105 3
4 680 Y/7343-40 T530Y687M004A(3)E005 272 8 5 7,300 2,000 3 125 5
4 680 Y/7343-40 T520Y687M004A(3)E010 272 10 10 4,900 2,000 3 105 3
4 680 Y/7343-40 T520Y687M004A(3)E015 272 10 15 4,000 2,000 3 105 3
4 680 Y/7343-40 T520Y687M004A(3)E025 272 10 25 3,100 2,000 3 105 3
4 680 X/7343-43 T530X687M004A(3)E004 272 8 4 8,200 2,000 3 125 5
4 680 X/7343-43 T530X687M004A(3)E005 272 8 5 7,300 2,000 3 125 5
4 680 X/7343-43 T530X687M004A(3)E006 272 8 6 6,700 2,000 3 125 5
4 680 X/7343-43 T520X687M004A(3)E010 272 10 10 5,000 2,000 3 105 3
4 680 X/7343-43 T530X687M004A(3)E010 272 8 10 5,200 2,000 3 125 5
4 680 X/7343-43 T520X687M004A(3)E015 272 10 15 4,100 2,000 3 105 3
4 680 X/7343-43 T520X687M004A(3)E035 272 10 35 2,700 2,000 3 105 3
4 1000 X/7343-43 T530X108M004A(3)E006 400 8 6 6,700 2,000 3 125 5
6.3 15 T/3528-12 T520T156M006A(3)E100 9.45 8 100 1,000 2,000 3 105 3
6.3 10 P/2012-10 T529P106M006AAE200 ^ 18.9 6 * 200 500 1,000 3 105 3
6.3 22 P/2012-10 T529P226M006AAE150 ^ 22 6 * 150 577 1,000 3 105 3
6.3 22 P/2012-10 T529P226M006AAE200 ^ 22 6 * 200 354 1,000 3 105 3
6.3 22 A/3216-18 T520A226M006ATE090 ^ 13.86 8 * 90 1,150 2,000 3 105 3
6.3 22 A/3216-18 T520A226M006ATE100 ^ 13.86 8 * 100 1,100 2,000 3 105 3
6.3 22 T/3528-12 T520T226M006A(3)E100 13.86 8 100 1,000 2,000 3 105 3
6.3 33 A/3216-18 T520A336M006A(3)E070 ^ 20.79 8 * 70 1,300 2,000 3 105 3
6.3 33 A/3216-18 T520A336M006A(3)E080 ^ 20.79 8 * 80 1,200 2,000 3 105 3
6.3 33 A/3216-18 T520A336M006A(3)E120 ^ 20.79 8 * 120 1,000 2,000 3 105 3
6.3 33 T/3528-12 T520T336M006A(3)E070 20.79 8 70 1,220 2,000 3 105 3
6.3 33 B/3528-20 T520B336M006A(3)E025 20.79 8 25 2,300 2,000 3 105 3
6.3 33 B/3528-20 T520B336M006A(3)E035 20.79 8 35 1,900 2,000 3 105 3
6.3 33 B/3528-20 T520B336M006A(3)E040 20.79 8 40 1,800 2,000 3 105 3
6.3 33 B/3528-20 T520B336M006A(3)E070 20.79 8 70 1,350 2,000 3 105 3
6.3 33 B/3528-20 T525B336M006A(3)E080 20.79 8 80 1,300 2,000 3 125 5
6.3 33 C/6032-28 T520C336M006A(3)E100 20.79 8 100 1,300 2,000 3 105 3
6.3 47 P/2012-10 T529P476M006AAE200 ^ 29.61 6 * 200 354 1,000 3 105 4
6.3 47 P/2012-10 T529P476M006AAE150 ^ 29.6 6 * 150 577 1,000 3 105 4
6.3 47 3216-08 TF08A476M006APE150 ^ 29.6 10 * 150 632 1,000 3 105 4
6.3 47 I/3216-10 T527I476M006ATE200 ^ 29.6 6 * 200 707 1,000 3 105 3
6.3 47 A/3216-18 T520A476M006ATE150 ^ 29.61 8 * 150 894 2,000 3 105 3
6.3 47 T/3528-12 T520T476M006A(3)E040 29.61 8 40 1,600 2,000 3 105 3
6.3 47 T/3528-12 T520T476M006A(3)E070 29.61 8 70 1,220 2,000 3 105 3
6.3 47 T/3528-12 T525T476M006A(3)E080 29.61 8 80 1,100 2,000 3 125 5
6.3 47 B/3528-20 T520B476M006A(3)E025 29.61 8 25 2,300 2,000 3 105 3
6.3 47 B/3528-20 T520B476M006A(3)E035 29.61 8 35 1,900 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 19

```text
19 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
6.3 47 B/3528-20 T520B476M006A(3)E040 29.61 8 40 1,800 2,000 3 105 3
6.3 47 B/3528-20 T520B476M006A(3)E070 29.61 8 70 1,350 2,000 3 105 3
6.3 47 B/3528-20 T525B476M006A(3)E070 29.61 8 70 1,350 2,000 3 125 5
6.3 47 B/3528-20 T525B476M006A(3)E080 29.61 8 80 1,300 2,000 3 125 5
6.3 68 A/3216-18 T520A686M006ATE150 ^ 42.84 8 * 150 894 2,000 3 105 3
6.3 68 T/3528-12 T520T686M006A(3)E070 42.84 8 70 1,220 2,000 3 105 3
6.3 68 T/3528-12 T520T686M006A(3)E150 42.84 8 150 800 2,000 3 105 3
6.3 68 B/3528-20 T520B686M006A(3)E025 42.84 8 25 2,300 2,000 3 105 3
6.3 68 B/3528-20 T520B686M006A(3)E035 42.84 8 35 1,900 2,000 3 105 3
6.3 68 B/3528-20 T520B686M006A(3)E040 42.84 8 40 1,800 2,000 3 105 3
6.3 68 B/3528-20 T520B686M006A(3)E070 42.84 8 70 1,350 2,000 3 105 3
6.3 68 B/3528-20 T525B686M006A(3)E080 42.84 8 80 1,300 2,000 3 125 5
6.3 68 U/6032-15 T520U686M006A(3)E055 42.84 8 55 1,600 2,000 3 105 3
6.3 68 U/6032-15 T520U686M006A(3)E070 42.84 8 70 1,400 2,000 3 105 3
6.3 68 C/6032-28 T520C686M006A(3)E100 42.84 8 100 1,300 2,000 3 105 3
6.3 100 I/3216-10 T527I107M006ATE200 ^ 63.0 8 * 200 707 1,000 3 105 3
6.3 100 I/3216-10 T527I107M006ATE100 ^ 63.0 8 * 100 1,000 1,000 3 105 3
6.3 100 I/3216-10 T527I107M006ATE070 ^ 63.0 8 * 70 1,195 1,000 3 105 3
6.3 100 I/3216-10 T527I107M006ATE055 ^ 63.0 8 * 55 1,044 1,000 3 105 3
6.3 100 A/3216-18 T520A107M006ATE070 ^ 63.0 8 * 70 1,035 2,000 3 105 3
6.3 100 A/3216-18 T520A107M006ATE045 ^ 63.0 8 * 45 1,633 2,000 3 105 3
6.3 100 A/3216-18 T520A107M006ATE035 ^ 63.0 8 * 35 1,852 2,000 3 105 3
6.3 100 A/3216-18 T520A107M006ATE025 ^ 63.0 8 * 25 2,191 2,000 3 105 3
6.3 100 T/3528-12 T520T107M006APE070 63.0 8 70 1,220 2,000 3 105 3
6.3 100 T/3528-12 T520T107M006APE055 63.0 8 55 1,380 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E015 63.0 8 15 2,900 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E018 63.0 8 18 2,700 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E025 63.0 8 25 2,300 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E035 63.0 8 35 1,900 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E040 63.0 8 40 1,800 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E045 63.0 8 45 1,700 2,000 3 105 3
6.3 100 B/3528-20 T520B107M006A(3)E070 63.0 8 70 1,350 2,000 3 105 3
6.3 100 U/6032-15 T520U107M006A(3)E055 63.0 8 55 1,600 2,000 3 105 3
6.3 100 W/7343-15 T520W107M006A(3)E040 63.0 10 40 2,100 2,000 3 105 3
6.3 100 V/7343-19 T520V107M006A(3)E007 63.0 10 7 5,170 2,000 3 105 3
6.3 100 V/7343-19 T520V107M006A(3)E009 63.0 10 9 4,600 2,000 3 105 3
6.3 100 V/7343-19 T520V107M006A(3)E012 63.0 10 12 3,900 2,000 3 105 3
6.3 100 V/7343-19 T520V107M006A(3)E015 63.0 10 15 3,500 2,000 3 105 3
6.3 100 V/7343-19 T520V107M006A(3)E045 63.0 10 45 2,000 2,000 3 105 3
6.3 100 C/6032-28 T520C107M006A(3)E025 63.0 8 25 2,600 2,000 3 105 3
6.3 100 C/6032-28 T520C107M006A(3)E045 63.0 8 45 1,900 2,000 3 105 3
6.3 120 B/3528-20 T520B127M006A(3)E035 75.6 8 35 1,900 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 20

```text
20 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
6.3 150 M/3528-15 T520M157M006A(3)E035 94.5 8 35 1,850 2,000 3 105 3
6.3 150 M/3528-15 T520M157M006A(3)E070 94.5 8 70 1,310 2,000 3 105 3
6.3 150 M/3528-15 T520M157M006A(3)E150 94.5 8 150 900 2,000 3 105 3
6.3 150 M/3528-15 T520M157M006A(3)E200 94.5 8 200 800 2,000 3 105 3
6.3 150 B/3528-20 T520B157M006A(3)E018 94.5 9 18 2,700 2,000 3 105 3
6.3 150 B/3528-20 T520B157M006A(3)E025 94.5 8 25 2,300 2,000 3 105 3
6.3 150 B/3528-20 T520B157M006A(3)E035 94.5 8 35 1,900 2,000 3 105 3
6.3 150 B/3528-20 T520B157M006A(3)E045 94.5 8 45 1,700 2,000 3 105 3
6.3 150 B/3528-20 T520B157M006A(3)E070 94.5 8 70 1,300 2,000 3 105 3
6.3 150 T/3528-12 T523T157M006APE030 94.5 8 30 1,870 2,000 3 105 3
6.3 150 T/3528-12 T520T157M006ATE035 ^ 94.5 8 * 35 2,138 2,000 3 105 3
6.3 150 C/6032-28 T520C157M006A(3)E015 94.5 8 15 3,300 2,000 3 105 3
6.3 150 C/6032-28 T520C157M006A(3)E025 94.5 8 25 2,600 2,000 3 105 3
6.3 150 C/6032-28 T520C157M006A(3)E045 94.5 8 45 1,900 2,000 3 105 3
6.3 150 C/6032-28 T520C157M006A(3)E055 94.5 8 55 1,700 2,000 3 105 3
6.3 150 U/6032-15 T520U157M006A(3)E045 94.5 8 45 1,700 2,000 3 105 3
6.3 150 U/6032-15 T520U157M006A(3)E055 94.5 8 55 1,600 2,000 3 105 3
6.3 150 L/6032-19 T520L157M006A(3)E012 94.5 8 12 3,500 2,000 3 105 3
6.3 150 L/6032-19 T520L157M006A(3)E025 94.5 8 25 2,400 2,000 3 105 3
6.3 150 W/7343-15 T520W157M006A(3)E025 94.5 10 25 2,700 2,000 3 105 3
6.3 150 W/7343-15 T520W157M006A(3)E040 94.5 10 40 2,100 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E006 94.5 10 6 5,600 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E007 94.5 10 7 5,200 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E009 94.5 10 9 4,600 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E012 94.5 10 12 3,900 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E015 94.5 10 15 3,500 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E018 94.5 10 18 3,200 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E025 94.5 10 25 2,700 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E040 94.5 10 40 2,200 2,000 3 105 3
6.3 150 V/7343-19 T520V157M006A(3)E045 94.5 10 45 2,000 2,000 3 105 3
6.3 150 D/7343-31 T520D157M006A(3)E006 94.5 10 6 6,100 2,000 3 105 3
6.3 150 D/7343-31 T520D157M006A(3)E007 94.5 10 7 5,700 2,000 3 105 3
6.3 150 D/7343-31 T520D157M006A(3)E015 94.5 10 15 3,900 2,000 3 105 3
6.3 150 D/7343-31 T520D157M006A(3)E025 94.5 10 25 3,000 2,000 3 105 3
6.3 150 D/7343-31 T525D157M006A(3)E025 94.5 10 25 3,000 2,000 3 125 5
6.3 150 D/7343-31 T520D157M006A(3)E055 94.5 10 55 2,000 2,000 3 105 3
6.3 220 M/3528-15 T520M227M006ATE035 ^ 138.6 10 * 35 1,852 2,000 3 105 3
6.3 220 B/3528-20 T520B227M006A(3)E025 138.6 8 25 2,300 2,000 3 105 3
6.3 220 B/3528-20 T520B227M006A(3)E035 138.6 8 35 1,900 2,000 3 105 3
6.3 220 B/3528-20 T520B227M006A(3)E045 138.6 8 45 1,700 2,000 3 105 3
6.3 220 B/3528-20 T520B227M006A(3)E070 138.6 8 70 1,300 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 21

```text
21 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
6.3 220 C/6032-28 T520C227M006A(3)E015 138.6 8 15 3,300 2,000 3 105 3
6.3 220 C/6032-28 T520C227M006A(3)E018 138.6 8 18 3,000 2,000 3 105 3
6.3 220 C/6032-28 T520C227M006A(3)E025 138.6 8 25 2,600 2,000 3 105 3
6.3 220 C/6032-28 T520C227M006A(3)E045 138.6 8 45 1,900 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E007 138.6 10 7 5,200 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E009 138.6 10 9 4,600 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E012 138.6 10 12 3,900 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E015 138.6 10 15 3,500 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E018 138.6 10 18 3,200 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E025 138.6 10 25 2,700 2,000 3 105 3
6.3 220 V/7343-19 T520V227M006A(3)E040 138.6 10 40 2,200 2,000 3 105 3
6.3 220 D/7343-31 T530D227M006A(3)E005 138.6 8 5 7,100 2,000 3 125 5
6.3 220 D/7343-31 T520D227M006A(3)E006 138.6 10 6 6,100 2,000 3 105 3
6.3 220 D/7343-31 T530D227M006A(3)E006 138.6 8 6 6,500 2,000 3 125 5
6.3 220 D/7343-31 T520D227M006A(3)E007 138.6 10 7 5,700 2,000 3 105 3
6.3 220 D/7343-31 T520D227M006A(3)E009 138.6 10 9 5,000 2,000 3 105 3
6.3 220 D/7343-31 T520D227M006A(3)E015 138.6 10 15 3,900 2,000 3 105 3
6.3 220 D/7343-31 T520D227M006A(3)E018 138.6 10 18 3,500 2,000 3 105 3
6.3 220 D/7343-31 T520D227M006A(3)E025 138.6 10 25 3,000 2,000 3 105 3
6.3 220 D/7343-31 T525D227M006A(3)E025 138.6 10 25 3,000 2,000 3 125 5
6.3 220 D/7343-31 T520D227M006A(3)E040 138.6 10 40 2,400 2,000 3 105 3
6.3 220 D/7343-31 T520D227M006A(3)E050 138.6 10 50 2,100 2,000 3 105 3
6.3 330 B/3528-20 T520B337M006A(3)E040 207.9 8 40 1,800 2,000 3 105 3
6.3 330 B/3528-20 T520B337M006ATE045 ^ 415.8 10 * 45 2,108 2,000 3 85 1
6.3 330 B/3528-20 T520B337M006A(3)E070 207.9 8 70 1,350 2,000 3 105 3
6.3 330 V/7343-19 T520V337M006A(3)E015 207.9 10 15 3,500 2,000 3 105 3
6.3 330 V/7343-19 T520V337M006A(3)E018 207.9 10 18 3,200 2,000 3 105 3
6.3 330 V/7343-19 T520V337M006A(3)E025 207.9 10 25 2,700 2,000 3 105 3
6.3 330 V/7343-19 T520V337M006A(3)E040 207.9 10 40 2,200 2,000 3 105 3
6.3 330 V/7343-19 T520V337M006A(3)E045 207.9 10 45 2,000 2,000 3 105 3
6.3 330 D/7343-31 T530D337M006A(3)E006 207.9 8 6 6,500 2,000 3 125 5
6.3 330 D/7343-31 T520D337M006A(3)E009 207.9 10 9 5,000 2,000 3 105 3
6.3 330 D/7343-31 T520D337M006A(3)E010 207.9 10 10 4,700 2,000 3 105 3
6.3 330 D/7343-31 T530D337M006A(3)E010 207.9 8 10 5,000 2,000 3 125 5
6.3 330 D/7343-31 T520D337M006A(3)E015 207.9 10 15 3,900 2,000 3 105 3
6.3 330 D/7343-31 T520D337M006A(3)E018 207.9 10 18 3,500 2,000 3 105 3
6.3 330 D/7343-31 T520D337M006A(3)E025 207.9 10 25 3,000 2,000 3 105 3
6.3 330 D/7343-31 T525D337M006A(3)E025 207.9 10 25 3,000 2,000 3 125 5
6.3 330 D/7343-31 T520D337M006A(3)E040 207.9 10 40 2,400 2,000 3 105 3
6.3 330 D/7343-31 T525D337M006A(3)E040 207.9 10 40 2,400 2,000 3 125 5
6.3 330 D/7343-31 T520D337M006A(3)E045 207.9 10 45 2,200 2,000 3 105 3
6.3 330 Y/7343-40 T530Y337M006A(3)E005 207.9 8 5 7,300 2,000 3 125 5
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 22

```text
22 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
6.3 330 Y/7343-40 T530Y337M006A(3)E006 207.9 8 6 6,600 2,000 3 125 5
6.3 330 Y/7343-40 T520Y337M006A(3)E010 207.9 10 10 4,900 2,000 3 105 3
6.3 330 Y/7343-40 T530Y337M006A(3)E010 207.9 8 10 5,100 2,000 3 125 5
6.3 330 Y/7343-40 T520Y337M006A(3)E015 207.9 10 15 4,000 2,000 3 105 3
6.3 330 Y/7343-40 T520Y337M006A(3)E025 207.9 10 25 3,100 2,000 3 105 3
6.3 330 Y/7343-40 T520Y337M006A(3)E040 207.9 10 40 2,500 2,000 3 105 3
6.3 470 W/7343-15 T520W477M006A(3)E055 296.1 10 55 1,800 2,000 3 85 1
6.3 470 W/7343-15 T520W477M006A(3)E035 296.1 9 35 2,300 2,000 3 85 1
6.3 470 V/7343-19 T520V477M006A(3)E055 296.1 10 55 1,800 2,000 3 105 3
6.3 470 V/7343-19 T520V477M006A(3)E035 296.1 10 35 2,300 2,000 3 105 3
6.3 470 Y/7343-40 T530Y477M006A(3)E005 296.1 8 5 7,300 2,000 3 125 5
6.3 470 Y/7343-40 T520Y477M006A(3)E010 296.1 10 10 4,900 2,000 3 105 3
6.3 470 Y/7343-40 T520Y477M006A(3)E015 296.1 10 15 4,000 2,000 3 105 3
6.3 470 Y/7343-40 T520Y477M006A(3)E018 296.1 10 18 3,700 2,000 3 105 3
6.3 470 Y/7343-40 T520Y477M006A(3)E025 296.1 10 25 3,100 2,000 3 105 3
6.3 470 Y/7343-40 T520Y477M006A(3)E035 296.1 10 35 2,600 2,000 3 105 3
6.3 470 Y/7343-40 T525Y477M006A(3)E035 296.1 10 35 2,600 2,000 3 125 5
6.3 470 D/7343-31 T520D477M006A(3)E015 296.1 10 15 3,900 2,000 3 105 3
6.3 470 D/7343-31 T520D477(2)006A(3)E025 296.1 10 25 3,000 2,000 3 105 3
6.3 470 D/7343-31 T520D477M006A(3)E030 296.1 10 30 2,700 2,000 3 105 3
6.3 470 X/7343-43 T530X477M006A(3)E004 296.1 8 4 8,200 2,000 3 125 5
6.3 470 X/7343-43 T530X477M006A(3)E005 296.1 8 5 7,300 2,000 3 125 5
6.3 470 X/7343-43 T530X477M006A(3)E006 296.1 8 6 6,700 2,000 3 125 5
6.3 470 X/7343-43 T520X477M006A(3)E010 296.1 10 10 5,000 2,000 3 105 3
6.3 470 X/7343-43 T530X477M006A(3)E010 296.1 8 10 5,200 2,000 3 125 5
6.3 470 X/7343-43 T520X477M006A(3)E018 296.1 10 18 3,700 2,000 3 105 3
6.3 470 X/7343-43 T520X477M006A(3)E035 296.1 10 35 2,700 2,000 3 105 3
6.3 470 X/7343-43 T520X477M006A(3)E040 296.1 10 40 2,500 2,000 3 105 3
6.3 680 V/7343-19 T520V687M006A(3)E025 428.4 10 25 2,730 2,000 3 105 3
6.3 680 V/7343-19 T520V687M006A(3)E035 428.4 10 35 2,300 2,000 3 105 3
6.3 680 Y/7343-40 T520Y687M006A(3)E018 428.4 10 18 3,700 2,000 3 105 3
6.3 680 Y/7343-40 T520Y687M006A(3)E025 428.4 10 25 3,100 2,000 3 105 3
6.3 680 X/7343-43 T530X687M006A(3)E010 428.4 8 10 5,200 2,000 3 125 5
6.3 680 X/7343-43 T530X687M006A(3)E018 428.4 8 18 3,900 2,000 3 125 5
6.3 680 X/7343-43 T520X687M006A(3)E025 428.4 10 25 3,100 2,000 3 105 3
6.3 680 X/7343-43 T520X687M006A(3)E018 428.0 10 18 3,700 2,000 3 105 3
6.3 680 J/7360-15 T523J687M006APE070 428.0 10 70 2,510 2,000 3 85 1
6.3 1000 H/7360-20 T520H108M006A(3)E055 630.0 20 55 1,800 2,000 3 85 1
6.3 1200 H/7360-20 T520H128M006A(3)E070 756.0 20 70 1,630 2,000 3 85 1
6.3 1500 H/7360-20 T520H158M006A(3)E055 945.0 20 55 1,800 2,000 3 85 1
8 22 T/3528-12 T520T226M008A(3)E070 17.6 8 70 1,220 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 23

```text
23 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
8 33 T/3528-12 T520T336M008A(3)E070 26.4 8 70 1,220 2,000 3 105 3
8 33 T/3528-12 T520T336M008A(3)E080 26.4 8 80 1,100 2,000 3 105 3
8 33 T/3528-12 T525T336M008A(3)E080 26.4 8 80 1,100 2,000 3 125 5
8 33 B/3528-20 T520B336M008A(3)E025 26.4 8 25 2,300 2,000 3 105 3
8 33 B/3528-20 T520B336M008A(3)E035 26.4 8 35 1,900 2,000 3 105 3
8 33 B/3528-20 T520B336M008A(3)E040 26.4 8 40 1,800 2,000 3 105 3
8 33 B/3528-20 T520B336M008A(3)E070 26.4 8 70 1,350 2,000 3 105 3
8 33 U/6032-15 T520U336M008A(3)E070 26.4 8 70 1,400 2,000 3 105 3
8 47 B/3528-20 T520B476M008A(3)E035 37.6 8 35 1,900 2,000 3 105 3
8 47 B/3528-20 T520B476M008A(3)E070 37.6 8 70 1,350 2,000 3 105 3
8 82 C/6032-28 T520C826M008A(3)E025 65.6 8 25 2,600 2,000 3 105 3
8 82 C/6032-28 T520C826M008A(3)E045 65.6 8 45 1,900 2,000 3 105 3
8 150 D/7343-31 T520D157M008A(3)E025 120 10 25 3,000 2,000 3 105 3
8 150 D/7343-31 T520D157M008A(3)E040 120 10 40 2,400 2,000 3 105 3
8 150 D/7343-31 T520D157M008A(3)E055 120 10 55 2,000 2,000 3 105 3
8 150 V/7343-19 T520V157M008A(3)E040 120 10 40 2,200 2,000 3 105 3
10 10 P/2012-10 T529P106M010AAE200 ^ 30 6 * 200 500 1,000 3 105 3
10 10 A/3216-18 T520A106M010A(3)E080 ^ 10 8 * 80 1,200 2,000 3 105 3
10 10 A/3216-18 T525A106M010A(3)E080 10 8 80 1,200 2,000 3 125 5
10 15 A/3216-18 T520A156M010ATE080 ^ 15 8 * 80 1,200 2,000 3 105 3
10 22 P/2012-10 T529P226M010AAE150 ^ 66 6 * 150 577 1,000 3 105 3
10 22 P/2012-10 T529P226M010AAE200 ^ 66 6 * 200 500 1,000 3 105 3
10 22 I/3216-10 T527I226M010ATE200 ^ 22 8 * 200 707 1,000 3 105 3
10 22 A/3216-18 T520A226M010A(3)E080 ^ 22 8 * 80 1,200 2,000 3 105 3
10 22 B/3528-20 T525B226M010A(3)E080 22 8 80 1,300 2,000 3 125 5
10 33 I/3216-10 T527I336M010ATE200 ^ 33 6 * 200 707 1,000 3 105 3
10 33 T/3528-12 T520T336M010A(3)E040 33 8 40 1,600 2,000 3 105 3
10 33 T/3528-12 T520T336M010A(3)E070 33 8 70 1,220 2,000 3 105 3
10 33 T/3528-12 T520T336M010A(3)E080 33 8 80 1,100 2,000 3 105 3
10 33 T/3528-12 T525T336M010A(3)E080 33 8 80 1,100 2,000 3 125 5
10 33 B/3528-20 T520B336M010A(3)E025 33 8 25 2,300 2,000 3 105 3
10 33 B/3528-20 T520B336M010A(3)E035 33 8 35 1,900 2,000 3 105 3
10 33 B/3528-20 T520B336M010A(3)E040 33 8 40 1,800 2,000 3 105 3
10 33 B/3528-20 T520B336M010A(3)E070 33 8 70 1,350 2,000 3 105 3
10 33 B/3528-20 T525B336M010A(3)E080 33 8 80 1,300 2,000 3 125 5
10 33 U/6032-15 T520U336M010A(3)E070 33 8 70 1,400 2,000 3 105 3
10 47 I/3216-10 T527I476M010ATE200 ^ 47 6 * 200 707 1,000 3 105 3
10 47 A/3216-18 T520A476M010ATE045 ^ 47 8 * 45 1,886 2,000 3 105 3
10 47 B/3528-20 T520B476M010A(3)E035 47 8 35 1,900 2,000 3 105 3
10 47 B/3528-20 T520B476M010A(3)E070 47 8 70 1,350 2,000 3 105 3
10 47 U/6032-15 T520U476M010A(3)E055 47 8 55 1,600 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 24

```text
24 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
10 47 C/6032-28 T520C476M010A(3)E100 47 8 100 1,300 2,000 3 105 3
10 68 U/6032-15 T520U686M010A(3)E055 68 8 55 1,600 2,000 3 105 3
10 68 W/7343-15 T520W686M010A(3)E025 68 10 25 2,700 2,000 3 105 3
10 68 W/7343-15 T520W686M010A(3)E040 68 10 40 2,100 2,000 3 105 3
10 68 C/6032-28 T520C686M010A(3)E045 68 8 45 1,900 2,000 3 105 3
10 68 V/7343-19 T520V686M010A(3)E025 68 10 25 2,700 2,000 3 105 3
10 68 V/7343-19 T520V686M010A(3)E040 68 10 40 2,200 2,000 3 105 3
10 68 V/7343-19 T520V686M010A(3)E045 68 10 45 2,000 2,000 3 105 3
10 68 V/7343-19 T520V686M010A(3)E060 68 10 60 1,800 2,000 3 105 3
10 68 V/7343-19 T520V686M010A(3)E100 68 10 100 1,400 2,000 3 105 3
10 68 D/7343-31 T520D686M010A(3)E100 68 10 100 1,500 2,000 3 105 3
10 100 B/3528-20 T520B107M010ATE055 100 8 55 1,520 2,000 3 125 6
10 100 B/3528-20 T520B107M010ATE070 ^ 100 8 * 70 1,300 2,000 3 105 3
10 100 B/3528-20 T525B107M010ATE055 100 8 55 1,520 2,000 3 125 6
10 100 B/3528-20 T525B107M010ATE070 100 8 70 1,350 2,000 3 125 6
10 100 C/6032-28 T520C107M010A(3)E025 100 8 25 2,600 2,000 3 105 3
10 100 C/6032-28 T520C107M010A(3)E045 100 8 45 1,900 2,000 3 105 3
10 100 L/6032-19 T520L107M010A(3)E025 100 8 25 2,400 2,000 3 105 3
10 100 W/7343-15 T520W107M010A(3)E040 100 10 40 2,100 2,000 3 105 3
10 100 V/7343-19 T520V107M010A(3)E018 100 10 18 3,200 2,000 3 105 3
10 100 V/7343-19 T520V107M010A(3)E025 100 10 25 2,700 2,000 3 105 3
10 100 V/7343-19 T520V107M010A(3)E045 100 10 45 2,000 2,000 3 105 3
10 100 V/7343-19 T520V107M010A(3)E050 100 10 50 1,900 2,000 3 105 3
10 100 V/7343-19 T520V107M010A(3)E055 100 10 55 1,800 2,000 3 105 3
10 100 D/7343-31 T520D107M010A(3)E018 100 10 18 3,500 2,000 3 105 3
10 100 D/7343-31 T525D107M010A(3)E025 100 10 25 3,000 2,000 3 125 5
10 100 D/7343-31 T520D107M010A(3)E055 100 10 55 2,000 2,000 3 105 3
10 100 D/7343-31 T525D107M010A(3)E055 100 10 55 2,000 2,000 3 125 5
10 100 D/7343-31 T520D107M010A(3)E080 100 10 80 1,700 2,000 3 105 3
10 150 C/6032-28 T520C157M010A(3)E055 150 8 55 1,700 2,000 3 105 3
10 150 V/7343-19 T520V157M010A(3)E018 150 10 18 3,200 2,000 3 105 3
10 150 V/7343-19 T520V157M010A(3)E025 150 10 25 2,700 2,000 3 105 3
10 150 V/7343-19 T520V157M010A(3)E040 150 10 40 2,200 2,000 3 105 3
10 150 D/7343-31 T530D157M010A(3)E005 150 8 5 7,100 2,000 3 125 5
10 150 D/7343-31 T530D157M010A(3)E006 150 8 6 6,500 2,000 3 125 5
10 150 D/7343-31 T530D157M010A(3)E010 150 8 10 5,000 2,000 3 125 5
10 150 D/7343-31 T520D157M010A(3)E015 150 10 15 3,900 2,000 3 105 3
10 150 D/7343-31 T520D157M010A(3)E018 150 10 18 3,500 2,000 3 105 3
10 150 D/7343-31 T520D157M010A(3)E025 150 10 25 3,000 2,000 3 105 3
10 150 D/7343-31 T525D157M010A(3)E025 150 10 25 3,000 2,000 3 125 5
10 150 D/7343-31 T520D157M010A(3)E040 150 10 40 2,400 2,000 3 105 3
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 25

```text
25 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
10 150 D/7343-31 T520D157M010A(3)E055 150 10 55 2,000 2,000 3 105 3
10 150 D/7343-31 T525D157M010A(3)E055 150 10 55 2,000 2,000 3 125 5
10 150 Y/7343-40 T520Y157M010A(3)E015 150 10 15 4,000 2,000 3 105 3
10 150 Y/7343-40 T520Y157M010A(3)E018 150 10 18 3,700 2,000 3 105 3
10 150 Y/7343-40 T520Y157M010A(3)E025 150 10 25 3,100 2,000 3 105 3
10 220 V/7343-19 T520V227M010A(3)E040 220 10 40 2,200 2,000 3 105 3
10 220 V/7343-19 T520V227M010A(3)E045 220 10 45 2,000 2,000 3 105 3
10 220 V/7343-19 T520V227M010A(3)E025 220 10 25 2,700 2,000 3 105 3
10 220 D/7343-31 T530D227M010A(3)E006 220 8 6 6,500 2,000 3 125 5
10 220 D/7343-31 T530D227M010A(3)E010 220 8 10 5,000 2,000 3 125 5
10 220 D/7343-31 T520D227M010A(3)E018 220 10 18 3,500 2,000 3 105 3
10 220 D/7343-31 T520D227M010A(3)E025 220 10 25 3,000 2,000 3 105 3
10 220 D/7343-31 T525D227M010A(3)E025 220 10 25 3,000 2,000 3 125 5
10 220 D/7343-31 T520D227M010A(3)E040 220 10 40 2,400 2,000 3 105 3
10 220 Y/7343-40 T530Y227M010A(3)E006 220 8 6 6,600 2,000 3 125 5
10 220 Y/7343-40 T520Y227M010A(3)E040 220 10 40 2,500 2,000 3 105 3
10 330 Y/7343-40 T520Y337M010A(3)E015 330 10 15 4,000 2,000 3 105 3
10 330 Y/7343-40 T520Y337M010A(3)E025 330 10 25 3,100 2,000 3 105 3
10 330 Y/7343-40 T520Y337M010A(3)E035 330 10 35 2,600 2,000 3 105 3
10 330 Y/7343-40 T525Y337M010A(3)E025 330 10 25 3,100 2,000 3 125 5
10 330 Y/7343-40 T525Y337M010A(3)E035 330 10 35 2,600 2,000 3 125 5
10 330 X/7343-43 T530X337M010A(3)E004 330 8 4 8,200 2,000 3 125 5
10 330 X/7343-43 T530X337M010A(3)E005 330 8 5 7,300 2,000 3 125 5
10 330 X/7343-43 T530X337M010A(3)E006 330 8 6 6,700 2,000 3 125 5
10 330 X/7343-43 T520X337M010A(3)E010 330 10 10 5,000 2,000 3 105 3
10 330 X/7343-43 T530X337M010A(3)E010 330 8 10 5,200 2,000 3 125 5
10 330 X/7343-43 T520X337M010A(3)E025 330 10 25 3,100 2,000 3 105 3
10 330 X/7343-43 T520X337M010A(3)E035 330 10 35 2,700 2,000 3 105 3
10 330 J/7360-15 T523J337M010APE070 330 10 70 2,510 2,000 3 85 1
10 470 X/7343-43 T530X477M010A(3)E020 470 10 20 3,670 2,000 3 125 5
10 470 J/7360-15 T523J477M010APE070 470 10 70 2,510 2,000 3 85 1
10 820 H/7360-20 T520H827M010A(3)E070 820 20 70 1,630 2,000 3 85 1
10 330 X/7343-43 T520X337M010A(3)E040 330 10 40 2,500 2,000 3 105 3
11 47 Q/7343-12 T520Q476M011A(3)E040 52 10 40 2,060 2,000 3 105 4
12.5 10 T/3528-12 T520T106M12RA(3)E080 12.5 8 80 1,100 2,000 3 105 4
12.5 10 T/3528-12 T520T106M12RA(3)E150 12.5 8 150 800 2,000 3 105 4
12.5 15 T/3528-12 T520T156M12RA(3)E080 18.75 8 80 1,100 2,000 3 105 4
12.5 47 T/3528-12 T521T476M12RA(3)E090 58.8 8 90 1,330 2,000 3 105 4
16 10 P/2012-10 T529P106M016AAE150 ^ 80 6 * 150 577 1,000 3 105 4
16 10 A/3216-18 T521A106M016ATE200 ^ 16 8 * 200 775 2,000 3 105 4
16 10 B/3528-20 T520B106M016A(3)E100 16 8 100 1,100 2,000 3 105 4
16 10 B/3528-20 T521B106M016A(3)E100 16 8 100 1,410 2,000 3 125 5
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 26

```text
26 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
16 15 B/3528-20 T521B156M016A(3)E090 24 8 90 1,490 2,000 3 105 4
16 22 3216-08 TF08A226M016APE200 ^ 70.4 10 * 200 548 1,000 4 105 4
16 22 B/3528-20 T521B226M016A(3)E090 35.2 8 90 1,490 2,000 3 105 4
16 22 C/6032-28 T520C226M016A(3)E080 35.2 8 80 1,400 2,000 3 105 4
16 33 S/3216-12 T527S336M016ATE200 ^ 54 10 * 200 707 1,000 4 105 4
16 33 T/3528-12 T521T336M016A(3)E045 52.8 8 45 1,890 2,000 3 105 4
16 33 T/3528-12 T521T336M016A(3)E050 52.8 10 50 1,790 2,000 3 105 4
16 33 B/3528-20 T521B336M016A(3)E070 52.8 8 70 1,690 2,000 3 125 8
16 33 B/3528-20 T521B336M016A(3)E090 52.8 8 90 1,490 2,000 3 125 8
16 33 B/3528-20 T525B336M016A(3)E070 52.8 8 70 1,300 2,000 3 125 6
16 33 B/3528-20 T525B336M016A(3)E090 52.8 8 90 1,200 2,000 3 125 6
16 33 Q/7343-12 T521Q336M016A(3)E040 52.8 10 40 2,500 2,000 3 105 4
16 33 W/7343-15 T520W336M016A(3)E045 52.8 10 45 2,000 2,000 3 105 4
16 33 V/7343-19 T520V336M016A(3)E045 52.8 10 45 2,000 2,000 3 105 4
16 33 V/7343-19 T520V336M016A(3)E060 52.8 10 60 1,800 2,000 3 105 4
16 33 V/7343-19 T520V336M016A(3)E070 52.8 10 70 1,600 2,000 3 105 4
16 47 T/3528-12 T523T476M016APE090 75.2 10 90 1,080 2,000 4 85 2
16 47 B/3528-20 T521B476M016A(3)E055 75.2 10 55 1,900 2,000 3 125 5
16 47 B/3528-20 T521B476M016A(3)E090 75.2 10 90 1,490 2,000 3 125 5
16 47 W/7343-15 T521W476M016A(3)E040 75.2 10 40 2,530 2,000 3 105 4
16 47 W/7343-15 T520W476M016A(3)E045 75.2 10 45 2,000 2,000 3 105 4
16 47 W/7343-15 T521W476M016A(3)E045 75.2 10 45 2,380 2,000 3 105 4
16 47 V/7343-19 T521V476M016A(3)E040 75.2 10 40 2,560 2,000 3 125 8
16 47 V/7343-19 T520V476M016A(3)E045 75.2 10 45 2,000 2,000 3 105 4
16 47 V/7343-19 T521V476M016A(3)E055 75.2 10 55 2,220 2,000 3 125 8
16 47 V/7343-19 T520V476M016A(3)E070 75.2 10 70 1,600 2,000 3 105 4
16 47 V/7343-19 T521V476M016A(3)E070 75.2 10 70 1,960 2,000 3 125 8
16 47 V/7343-19 T521V476M016A(3)E080 75.2 10 80 1,840 2,000 3 125 8
16 47 D/7343-31 T520D476M016A(3)E035 75.2 10 35 2,500 2,000 3 105 4
16 47 D/7343-31 T525D476M016A(3)E035 75.2 10 35 2,500 2,000 3 125 8
16 47 D/7343-31 T521D476M016A(3)E040 75.2 10 40 2,810 2,000 3 125 8
16 47 D/7343-31 T521D476M016A(3)E045 75.2 10 45 2,650 2,000 3 125 8
16 47 D/7343-31 T521D476M016A(3)E055 75.2 10 55 2,390 2,000 3 125 5
16 47 D/7343-31 T525D476M016A(3)E065 75.2 10 65 1,900 2,000 3 125 7
16 47 D/7343-31 T520D476M016A(3)E070 75.2 10 70 1,800 2,000 3 105 4
16 47 D/7343-31 T521D476M016A(3)E070 75.2 10 70 2,120 2,000 3 125 8
16 47 D/7343-31 T521D476M016A(3)E090 75.2 10 90 1,870 2,000 3 125 8
16 68 W/7343-15 T523W686M016APE050 108.8 10 50 2,820 2,000 3 105 4
16 68 W/7343-15 T523W686M016APE070 108.8 10 70 2,376 2,000 3 105 4
16 68 W/7343-15 T523W686M016APE100 108.8 10 100 1,988 2,000 3 105 4
16 68 V/7343-19 T521V686M016A(3)E040 108.8 10 40 2,600 2,000 3 125 8
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
```

### Page 27

```text
27 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
16 68 V/7343-19 T521V686M016A(3)E050 108.8 10 50 2,320 2,000 3 125 8
16 68 V/7343-19 T521V686M016A(3)E090 108.8 10 90 1,730 2,000 3 125 8
16 68 D/7343-31 T520D686M016A(3)E050 108.8 10 50 2,100 2,000 3 105 4
16 100 W/7343-15 T523W107M016APE050 160 10 50 2,820 2,000 3 105 4
16 100 W/7343-15 T523W107M016APE070 160 10 70 2,376 2,000 3 105 4
16 100 W/7343-15 T523W107M016APE100 160 10 100 1,988 2,000 3 105 4
16 100 V/7343-19 T521V107M016A(3)E040 160 10 40 2,600 2,000 3 125 8
16 100 V/7343-19 T521V107M016A(3)E050 160 10 50 2,320 2,000 3 125 8
16 100 V/7343-20 T521V107M016ATK050 80 10 50 2,320 2,000 3 125 5
16 100 V/7343-20 T521V107M016ATI050 48 10 50 2,320 2,000 3 125 5
16 100 D/7343-31 T521D107M016A(3)E050 160 10 50 2,510 2,000 3 105 4
16 150 W/7343-15 T523W157M016APE050 240 10 50 2,820 2,000 3 105 4
16 150 W/7343-15 T523W157M016APE070 240 10 70 2,376 2,000 3 105 4
16 150 W/7343-15 T523W157M016APE100 240 10 100 1,988 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATE040 240 10 40 2,600 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATE050 240 10 50 2,320 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATK050 120 10 50 2,320 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATE070 240 10 70 1,960 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATK070 120 10 70 1,960 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATE100 240 10 100 1,640 2,000 3 105 4
16 150 V/7343-20 T521V157M016ATK100 120 10 100 1,640 2,000 3 105 4
16 150 D/7343-31 T521D157M016A(3)E050 240 10 50 2,510 2,000 3 105 4
16 150 D/7343-31 T521D157M016A(3)E040 240 10 40 2,810 2,000 3 105 4
16 150 X/7343-43 T530X157M016A(3)E015 240 8 15 4,200 2,000 3 125 6
16 150 X/7343-43 T530X157M016A(3)E025 240 8 25 3,300 2,000 3 125 6
16 150 X/7343-43 T520X157M016A(3)E040 240 10 40 2,500 2,000 3 105 4
16 150 X/7343-43 T530X157M016A(3)E040 240 8 40 2,600 2,000 3 125 6
16 150 X/7343-43 T521X157M016A(3)E080 240 10 80 2,240 2,000 3 105 4
16 220 D/7343-31 T521D227M016A(3)E025 352 10 25 3,550 2,000 3 125 8
16 220 D/7343-31 T521D227M016A(3)E035 352 10 35 3,000 2,000 3 125 8
16 220 D/7343-31 T521D227M016A(3)E050 352 10 50 2,510 2,000 3 125 8
16 220 X/7343-43 T521X227M016A(3)E035 352 10 35 3,380 2,000 3 125 5
16 220 X/7343-43 T521X227M016A(3)E050 352 10 50 2,830 2,000 3 125 5
16 220 H/7360-20 T523H227M016APE070 352 10 70 2,510 2,000 3 85 2
16 220 J/7360-15 T523J227M016APE070 352 10 70 2,510 2,000 3 85 2
16 330 X/7343-43 T521X337M016A(3)E015 528 10 15 5,160 2,000 3 125 5
16 330 X/7343-43 T521X337M016A(3)E025 528 10 25 4,000 2,000 3 125 5
16 330 X/7343-43 T521X337M016A(3)K025 264 10 25 4,000 2,000 3 125 5
16 330 X/7343-43 T521X337M016A(3)E050 528 10 50 2,830 2,000 3 125 5
16 330 X/7343-43 T521X337M016A(3)K050 264 10 50 2,830 2,000 3 125 5
16 330 H/7360-20 T523H337M016APE070 528 10 70 2,510 2,000 3 85 2
16 470 X/7343-43 T521X477M016A(3)E020 752 10 20 4,470 2,000 3 125 5
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 28

```text
28 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
16 470 X/7343-43 T521X477M016A(3)K020 376 10 20 4,470 2,000 3 125 5
16 470 X/7343-43 T521X477M016A(3)I020 226 10 20 4,470 2,000 3 125 5
18 27 T/3528-12 T521T276M018ATE055 48.6 8 55 1,706 2,000 3 105 4
18 160 W/7343-15 T523W167M018APE050 288 10 50 2,810 2,000 3 105 4
18 160 W/7343-15 T523W167M018APE080 288 10 80 2,220 2,000 3 105 4
20 10 B/3528-20 T521B106M020A(3)E100 20 8 100 1,410 2,000 3 125 5
20 15 B/3528-20 T521B156M020A(3)E090 30 10 90 1,490 2,000 3 105 4
20 22 B/3528-20 T521B226M020A(3)E090 44 8 90 1,490 2,000 3 105 4
20 22 W/7343-15 T521W226(2)020A(3)E040 44 10 40 2,530 2,000 3 105 4
20 22 W/7343-15 T521W226(2)020A(3)E055 44 10 55 2,150 2,000 3 105 4
20 22 W/7343-15 T521W226(2)020A(3)E070 44 10 70 1,910 2,000 3 105 4
20 22 V/7343-19 T520V226M020A(3)E040 44 10 40 2,200 2,000 3 105 4
20 22 V/7343-19 T520V226M020A(3)E045 44 10 45 2,000 2,000 3 105 4
20 22 V/7343-19 T520V226M020A(3)E090 44 10 90 1,400 2,000 3 105 4
20 22 V/7343-19 T521V226M020A(3)E090 44 10 90 1,730 2,000 3 125 8
20 33 B/3528-20 T521B336M020A(3)E070 66 8 70 1,690 2,000 3 125 8
20 33 B/3528-20 T521B336M020ATE090 ^ 132 10 * 90 1,491 2,000 3 105 4
20 33 B/3528-20 T521B336M020A(3)E100 66 8 100 1,410 2,000 3 125 8
20 47 W/7343-15 T521W476M020A(3)E040 94 9 40 2,530 2,000 3 105 4
20 47 W/7343-15 T521W476K020A(3)E045 94 9 45 2,380 2,000 3 105 4
20 47 V/7343-19 T521V476M020A(3)E090 94 10 90 1,730 2,000 3 125 5
20 47 V/7343-19 T521V476M020A(3)E080 94 10 80 1,840 2,000 3 125 5
20 47 V/7343-19 T521V476M020A(3)E055 94 10 55 2,220 2,000 3 125 5
20 47 D/7343-31 T521D476M020A(3)E055 94 10 55 2,390 2,000 3 125 5
20 47 D/7343-31 T521D476M020A(3)E040 94 10 40 2,810 2,000 3 125 5
20 68 V/7343-19 T521V686M020A(3)E050 136 10 50 2,320 2,000 3 105 4
20 68 V/7343-20 T523V686M020APE100 136 10 100 2,060 2,000 3 105 4
20 100 W/7343-15 T523W107M020APE050 200 10 50 2,820 2,000 3 105 4
20 100 W/7343-15 T523W107M020APE070 200 10 70 2,376 2,000 3 105 4
20 100 W/7343-15 T523W107M020APE100 200 10 100 1,988 2,000 3 105 4
20 100 V/7343-19 T521V107M020A(3)E055 200 10 55 2,220 2,000 3 125 8
20 100 D/7343-31 T521D107(2)020A(3)E055 200 10 55 2,390 2,000 3 125 7
20 150 V/7343-20 T523V157M020APE050 300 10 50 2,870 2,000 3 105 4
20 150 V/7343-20 T523V157M020APE070 300 10 70 2,420 2,000 3 105 4
20 150 V/7343-20 T523V157M020APE100 300 10 100 2,030 2,000 3 105 4
20 150 D/7343-31 T521D157M020A(3)E065 300 10 65 2,200 2,000 3 105 4
20 150 D/7343-31 T521D157M020A(3)E050 300 10 50 2,510 2,000 3 105 4
25 4.7 P/2012-10 T529P475M025AAE300 ^ 35.3 10 * 300 408 1,000 3 105 4
25 6.8 T/3528-12 T521T685M025ATE100 ^ 34 8 * 100 1,265 2,000 3 105 4
25 10 S/3216-12 T527S106M025ATE150 ^ 50 10 * 150 816 1,000 3 105 4
25 10 A/3216-18 T521A106M025ATE150 ^ 25 6 * 150 894 2,000 3 105 4a
25 10 M/3528-15 T521M106M025ATE100 ^ 50 10 * 100 1,095 2,000 3 105 4
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 29

```text
29 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
25 10 B/3528-20 T521B106M025A(3)E100 25 8 100 1,410 2,000 3 125 5
25 10 T/3528-12 T521T106M025A(3)E100 25 8 100 1,270 2,000 3 125 5
25 10 T/3528-12 T521T106M025A(3)E060 25 8 60 1,630 2,000 3 125 5
25 15 B/3528-20 T521B156M025ATE090 ^ 112.5 10 * 90 1,491 2,000 3 125 8
25 15 B/3528-20 T521B156M025A(3)E100 37.5 8 100 1,410 2,000 3 125 7
25 15 T/3528-12 T527T156M025ATE100 ^ 112.5 10 * 100 1,025 2,000 3 105 4
25 15 K/3528-10 T527K156M025ATE150 ^ 75.0 10 * 150 837 2,000 3 105 4
25 15 V/7343-19 T520V156M025A(3)E090 37.5 10 90 1,400 2,000 3 105 4
25 15 V/7343-19 T521V156M025A(3)E090 37.5 10 90 1,730 2,000 3 105 4
25 15 V/7343-19 T521V156M025A(3)E040 37.5 10 40 2,560 2,000 3 105 4
25 15 D/7343-31 T520D156M025A(3)E060 37.5 10 60 1,900 2,000 3 105 4
25 15 D/7343-31 T520D156M025A(3)E080 37.5 10 80 1,700 2,000 3 105 4
25 22 T/3528-12 T527T226M025ATE090 ^ 110 10 * 90 1,080 2,000 3 125 6
25 22 T/3528-12 T527T226M025ATE100 ^ 165 10 * 100 1,025 2,000 3 105 4
25 22 B/3528-20 T521B226M025A(3)E100 55 8 100 1,410 2,000 3 125 8
25 22 W/7343-15 T521W226M025A(3)E040 55 10 40 2,530 2,000 3 105 4
25 22 W/7343-15 T521W226M025A(3)E070 55 10 70 1,910 2,000 3 105 4
25 22 V/7343-19 T521V226M025A(3)E040 55 10 40 2,560 2,000 3 125 7
25 22 V/7343-19 T521V226M025A(3)E045 55 10 45 2,450 2,000 3 125 7
25 22 V/7343-19 T521V226M025A(3)E060 55 10 60 2,120 2,000 3 125 7
25 22 V/7343-19 T521V226M025A(3)E090 55 10 90 1,730 2,000 3 125 7
25 33 B/3528-20 T527B336M025ATE100^ 82.5 10* 100 922 2,000 3 105 4
25 33 W/7343-15 T523W336M025APE100 82.5 10 100 1,988 2,000 4 105 4
25 33 V/7343-19 T521V336M025A(3)E025 82.5 10 25 3,290 2,000 3 125 7
25 33 V/7343-19 T521V336M025A(3)E060 82.5 10 60 2,120 2,000 3 125 7
25 33 V/7343-19 T521V336M025A(3)E040 82.5 10 40 2,560 2,000 3 125 7
25 33 D/7343-31 T521D336M025A(3)E040 82.5 10 40 2,810 2,000 3 125 8
25 33 D/7343-31 T521D336M025A(3)E060 82.5 10 60 2,290 2,000 3 125 8
25 47 V/7343-20 T523V476M025APE100 117.5 10 100 2,060 2,000 3 105 4
25 47 V/7343-20 T521V476M025ATE040 117.5 10 40 2,560 2,000 3 125 7
25 47 V/7343-20 T521V476M025ATE060 117.5 10 60 2,120 2,000 3 125 7
25 47 D/7343-31 T521D476M025A(3)E065 117.5 10 65 2,200 2,000 3 125 8
25 47 W/7343-15 T523W476M025APE050 117.5 10 50 2,820 2,000 3 105 4
25 47 W/7343-15 T523W476M025APE070 117.5 10 70 2,376 2,000 3 105 4
25 47 W/7343-15 T523W476M025APE100 117.5 10 100 1,988 2,000 3 105 4
25 68 W/7343-15 T523W686M025APE050 170 10 50 2,820 2,000 3 105 4
25 68 W/7343-15 T523W686M025APE070 170 10 70 2,376 2,000 3 105 4
25 68 W/7343-15 T523W686M025APE100 170 10 100 1,988 2,000 3 105 4
25 68 V/7343-20 T521V686M025ATE050 170 10 50 2,320 2,000 3 125 7
25 68 V/7343-20 T521V686M025ATE100 170 10 100 1,640 2,000 3 125 7
25 68 D/7343-31 T521D686M025A(3)E070 170 10 70 2,120 2,000 3 125 8
25 100 D/7343-31 T521D107M025A(3)E040 250 10 40 2,810 2,000 3 125 8
25 100 D/7343-31 T521D107M025A(3)E050 250 10 50 2,510 2,000 3 125 8
25 100 D/7343-31 T521D107M025A(3)E060 250 10 60 2,290 2,000 3 125 8
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 30

```text
30 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
25 100 X/7343-43 T521X107M025A(3)E030 250 10 30 3,650 2,000 3 125 7
25 100 X/7343-43 T521X107M025A(3)E060 250 10 60 2,580 2,000 3 125 7
25 150 D/7343-31 T521D157M025ATE040 375 10 40 2,810 2,000 3 125 7
25 150 D/7343-31 T521D157M025ATE050 375 10 50 2,510 2,000 3 125 7
35 3.3 B/3528-20 T521B335M035A(3)E150 11.6 8 150 1,160 2,000 3 105 4
35 3.3 B/3528-20 T521B335M035A(3)E200 11.6 8 200 1,000 2,000 3 105 4
35 4.7 B/3528-20 T521B475M035A(3)E150 16.5 8 150 1,160 2,000 3 105 4
35 4.7 B/3528-20 T521B475M035A(3)E200 16.5 8 200 1,000 2,000 3 105 4
35 6.8 T/3528-12 T521T685M035APE090 23.8 10 90 1,330 2,000 3 125 7
35 6.8 B/3528-20 T521B685M035A(3)E150 23.8 8 150 1,160 2,000 3 105 4
35 6.8 B/3528-20 T521B685M035A(3)E200 23.8 8 200 1,000 2,000 3 105 4
35 10 T/3528-12 T521T106M035APE100 35 8 100 1,270 2,000 4 125 7
35 10 B/3528-20 T521B106M035ATE100 35 8 100 1,410 2,000 3 125 7
35 10 B/3528-20 T521B106M035A(3)E150 35 8 150 1,160 2,000 3 105 4
35 10 B/3528-20 T521B106M035A(3)E200 35 8 200 1,000 2,000 3 105 4
35 10 V/7343-19 T521V106M035A(3)E120 35 10 120 1,500 2,000 3 125 5
35 15 B/3528-20 T521B156M035ATE100 52.5 8 100 1,410 2,000 3 125 6
35 15 B/3528-20 T521B156M035ATE150 52.5 8 150 1,160 2,000 3 125 6
35 15 B/3528-20 T521B156M035ATE200 52.5 8 200 1,000 2,000 3 125 6
35 15 V/7343-19 T521V156M035A(3)E100 52.5 10 100 1,640 2,000 3 125 5
35 15 V/7343-19 T521V156M035A(3)E125 52.5 10 125 1,470 2,000 3 125 5
35 22 W/7343-15 T523W226M035APE100 77 10 100 1,988 2,000 3 105 4
35 22 V/7343-20 T521V226M035ATE065 77 10 65 2,040 2,000 3 105 4
35 22 V/7343-20 T521V226M035ATE100 77 10 100 1,640 2,000 3 105 4
35 22 D/7343-31 T521D226M035A(3)E040 77 10 40 2,810 2,000 3 125 5
35 22 D/7343-31 T521D226M035A(3)E060 77 10 60 2,290 2,000 3 125 5
35 33 V/7343-20 T521V336M035ATE065 115.5 10 65 2,040 2,000 3 105 4
35 33 V/7343-20 T521V336M035ATE100 115.5 10 100 1,640 2,000 3 105 4
35 33 V/7343-20 T523V336M035APE100 115.5 10 100 2,060 2,000 3 105 4
35 33 D/7343-31 T521D336M035A(3)E065 115.5 10 65 2,200 2,000 3 125 5
35 47 V/7343-20 T521V476M035ATE100 164.5 10 100 1,640 2,000 3 105 4
35 47 V/7343-20 T523V476M035APE100 164.5 10 100 2,060 2,000 3 105 4
35 47 D/7343-31 T521D476M035ATE060 164.5 10 60 2,290 2,000 3 125 5
35 47 D/7343-31 T521D476M035ATE070 164.5 10 70 2,120 2,000 3 125 5
35 47 X/7343-43 T521X476M035A(3)E030 164.5 10 30 3,650 2,000 3 125 5
35 47 X/7343-43 T521X476M035A(3)E070 164.5 10 70 2,390 2,000 3 125 5
35 47 W/7343-15 T523W476M035APE090 164.5 10 90 2,100 2,000 3 105 4
35 47 W/7343-15 T523W476M035APE100 164.5 10 100 1,988 2,000 3 105 4
35 56 W/7343-15 T523W566M035APE070 196 10 70 2,376 2,000 3 105 4
35 56 W/7343-15 T523W566M035APE100 196 10 100 1,988 2,000 3 105 4
35 68 X/7343-43 T521X686M035A(3)E050 238 10 50 2,830 2,000 3 125 5
35 100 X/7343-43 T521X107M035A(3)E030 350 10 30 3,650 2,000 3 125 7
35 100 X/7343-43 T521X107M035A(3)E050 350 10 50 2,830 2,000 3 125 7
35 100 X/7343-43 T521X107M035A(3)E100 350 10 100 2,000 2,000 3 125 7
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 31

```text
31 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 1 – Ratings & Part Number Reference cont.
(2) To complete KEMET part number, insert M for ±20% or K for ±10%. Designates Capacitance tolerance.
(3) To complete KEMET part number, insert T = 100% Matte Tin (Sn)-plated or H = Standard Solder coated (SnPb 5% Pb minimum). Refer to Ordering
Information for additional detail.
Higher voltage ratings and tighter ESR may be substituted within the same size at KEMET's option. Voltage substitutions will be marked with the higher
voltage rating. Substitutions can include better than series.
Part numbers marked in blue font are not recommended for new designs. Please use the T521 series instead.
^ Denotes the large reel (13") is not available.
* DF measurement condition is 120 Hz/0.5 V rms/1.5 V DC Bias
(1) ESR frecuency condition is 300 - 500 kHz
Refer to Ordering Information for additional detail.
Rated
Voltage
VDC at
105°C
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temperature
Derating
Category
Not all
 parts are
105°C rated
µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
(rms)
mA at +45°C
100 kHz
(Hours)
Reflow
Temp
≤ 260°C
°C
40 33 D/7343-31 T521D336M040ATE090 132 10 90 1,870 2,000 3 105 3
50 0.68 B/3528-20 T521B684M050A(3)E200 3.4 8 200 1,000 2,000 3 105 4
50 1 B/3528-20 T521B105M050A(3)E200 5 8 200 1,000 2,000 3 105 4
50 1.5 B/3528-20 T521B155M050A(3)E200 7.5 8 200 1,000 2,000 3 105 4
50 2.2 B/3528-20 T521B225M050A(3)E200 11 8 200 1,000 2,000 3 105 4
50 3.3 B/3528-20 T521B335M050A(3)E200 16.5 8 200 1,000 2,000 3 105 4
50 5.6 D/7343-31 T521D565M050A(3)E070 28 10 70 2,120 2,000 3 125 5
50 5.6 D/7343-31 T521D565M050A(3)E090 28 10 90 1,870 2,000 3 125 5
50 5.6 V/7343-19 T521V565M050A(3)E070 28 10 70 1,960 2,000 3 125 5
50 5.6 V/7343-19 T521V565M050A(3)E090 28 10 90 1,730 2,000 3 125 5
50 6.8 D/7343-31 T521D685M050A(3)E070 34 10 70 2,120 2,000 3 125 5
50 6.8 D/7343-31 T521D685M050A(3)E090 34 10 90 1,870 2,000 3 125 5
50 6.8 V/7343-19 T521V685M050A(3)E070 34 10 70 1,960 2,000 3 125 5
50 6.8 V/7343-19 T521V685M050A(3)E090 34 10 90 1,730 2,000 3 125 5
50 10 D/7343-31 T521D106M050A(3)E090 50 10 90 1,870 2,000 3 125 5
50 10 D/7343-31 T521D106M050A(3)E120 50 10 120 1,620 2,000 3 125 5
50 10 V/7343-19 T521V106M050A(3)E090 50 10 90 1,730 2,000 3 125 5
50 18 D/7343-31 T521D186M050A(3)E090 90 10 90 1,870 2,000 3 125 5
50 18 X/7343-43 T521X186M050A(3)E070 90 10 70 2,390 2,000 3 125 5
50 18 X/7343-43 T521X186M050A(3)E050 90 10 50 2,830 2,000 3 125 5
50 18 X/7343-43 T521X186M050A(3)E035 90 10 35 3,380 2,000 3 125 5
50 22 D/7343-31 T521D226M050A(3)E090 110 10 90 1,870 2,000 3 125 5
50 22 X/7343-43 T521X226M050A(3)E075 110 10 75 2,310 2,000 3 125 5
50 22 X/7343-43 T521X226M050A(3)E050 110 10 50 2,830 2,000 3 125 5
50 33 X/7343-43 T521X336M050A(3)E075 165 10 75 2,310 2,000 3 125 5
50 33 X/7343-43 T521X336M050A(3)E050 165 10 50 2,830 2,000 3 125 5
63 0.68 B/3528-20 T521B684M063A(3)E200 4.3 8 200 1,000 2,000 3 105 4
63 1 B/3528-20 T521B105M063A(3)E200 6.3 8 200 1,000 2,000 3 105 4
63 1.5 B/3528-20 T521B155M063A(3)E200 9.5 8 200 1,000 2,000 3 105 4
63 4.7 C/6032-28 T521C475M063A(3)E200 29.6 6 200 1,050 2,000 3 105 4
63 4.7 D/7343-31 T521D475M063A(3)E300 29.61 10 300 1,030 2,000 3 125 5
63 4.7 D/7343-31 T521D475M063A(3)E075 29.6 10 75 2,050 2,000 3 125 5
63 6.8 D/7343-31 T521D685M063A(3)E075 42.8 10 75 2,050 2,000 3 125 5
63 10 X/7343-43 T521X106M063A(3)E050 63 10 50 2,830 2,000 3 125 5
63 15 X/7343-43 T521X156M063A(3)E035 94.5 10 35 3,380 2,000 3 125 5
63 15 X/7343-43 T521X156M063A(3)E150 94.5 10 150 1,630 2,000 3 125 5
63 18 X/7343-43 T521X186M063A(3)E100 113.4 10 100 2,000 2,000 3 125 6
63 22 X/7343-43 T521X226M063A(3)E075 138.6 10 75 2,310 2,000 3 125 5
75 4.7 D/7343-31 T521D475M075A(3)E075 35.3 10 75 2,050 2,000 3 125 5
75 10 X/7343-43 T521X106M075A(3)E050 75 10 50 2,830 2,000 3 125 5
75 15 X/7343-43 T521X156M075A(3)E035 112.5 10 35 3,380 2,000 3 125 5
75 18 X/7343-43 T521X186M075A(3)E100 135.0 10 100 2,000 2,000 3 125 6
75 22 X/7343-43 T521X226M075A(3)E075 165.0 10 75 2,310 2,000 3 125 6
75 22 X/7343-43 T521X226M075A(3)E100 165.0 10 100 2,000 2,000 3 125 6
VDC at
105°C µF KEMET/EIA (See below for
part options)
µA at 25°C
Maximum/
5 Minutes
% at 25°C
120 Hz
Maximum
mΩ at 25°C
100 kHz
Maximum
mA at +45°C
100 kHz (Hours)
Reflow
Temp
≤ 260°C
°C
Rated
Voltage
Rated
Capacitance
Case
Code/
Case
Size
KEMET Part Number DC
Leakage DF ESR
Maximum
Allowable
Ripple
Current
Endurance MSL
Maximum
Operating
Temp
Derating
Category
```

### Page 32

```text
32 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Derating Guidelines
Recommended Application Voltage
KO-CAPs are solid state capacitors that demonstrate no wearout mechanism when operated within their recommended
guidelines. While the KO-CAP can be operated at full rated voltage, most circuit designers seek a minimum level of
assurance in long term reliability, which should be demonstrated with data. A voltage derating can provide the desired level
of demonstrated reliability based on industry accepted acceleration models. Since most applications do require long term
reliability, KEMET recommends that designers consider a voltage derating, according to the graphic above, for the maximum
steady state voltage.
40
50
60
70
80
90
100
-55 25 85
% Rated voltage
Temperature °C
Derating category 1
Rated Voltage
40
50
60
70
80
90
100
-55 25 85
% Rated voltage
Temperature °C
Derating category 2
Rated Voltage
Recommended Application Voltage
40
50
60
70
80
90
100
-55 25 85 105
% Rated voltage
Temperature °C
Derating category 3
Rated Voltage
Recommended Application Voltage
40
50
60
70
80
90
100
-55 25 85 105
% Rated voltage
Temperature °C
Derating Category 4
Rated Voltage
Recommended Application Voltage
```

### Page 33

```text
33 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Derating Guidelines cont.
40
50
60
70
80
90
100
-55 25 85 105 125
% Rated voltage
Temperature °C
Derating category 6
Rated Voltage
Recommended Application Voltage
40
50
60
70
80
90
100
-55 25 85 105 125
% Rated voltage
Temperature °C
Derating category 5
Rated Voltage
Recommended Application Voltage
40
50
60
70
80
90
100
-55 25 85 105
% Rated voltage
Temperature °C
Derating category 4a
Rated Voltage
Recommended Application
Voltage
40
50
60
70
80
90
100
-55 25 85 105 125
% Rated voltage
Temperature °C
Derating category 7
Rated Voltage
Recommended
Application Voltage
40
50
60
70
80
90
100
-55 25 85 105 125
% Rated voltage
Temperature °C
Derating category 8
Rated Voltage
Recommended Application
Voltage
80%
67% 67%
60%
67%
54%
80%
64%
80%
72%
```

### Page 34

```text
34 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Ripple Current/Ripple Voltage
Permissible AC ripple voltage and current are related to equivalent series resistance (ESR) and the power dissipation
capabilities of the device.
Permissible AC ripple voltage which may be applied is limited by two criteria:
a. The positive peak AC voltage plus the DC bias voltage, if any, must not exceed the DC voltage rating of the capacitor.
b. The negative peak AC voltage, in combination with bias voltage, if any, must not exceed the allowable limits specified for
reverse voltage.
The maximum power dissipation by case size can be determined using the below table.
Temperature Compensation Multipliers for Maximum Ripple Current
Max Operational Temperature (Series) −55ºC < T ≤ 45ºC 45ºC < T ≤ 85ºC 85ºC < T ≤ 105ºC 105ºC < T ≤ 125ºC
 85ºC (T520, T523 ) 1.00 0.7
105ºC (T520, T521, T523) 1.00 0.7 0.25
105ºC /125°C (T527, T529 , TF) 1.00 1.0 0.70 0.70
125ºC (T525, T530 ) 1.00 0.7 0.25 0.25
125ºC dedicated to T521 1.00 1.00 0.70 0.25
T= Environmental Temperature
Using the P max of the device, the maximum allowable rms ripple current or voltage may be determined.
I(max) = √P max/R
E(max) = Z √P max/R
I = RMS ripple current (amperes)
E = RMS ripple voltage (volts)
Pmax = maximum power dissipation (watts)
R = ESR at specified frequency (ohms)
Z = Impedance at specified frequency (ohms)
Refer to part number listings for permittable Arms limits.
```

### Page 35

```text
35 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Ripple Current/Ripple Voltage cont.
Maximum Power Dissipation (Pmax) mWatts at 45°C with +30°C Rise
Case Code EIA Case Code T520/T525 T521 T523 T527/T529 T530 TF
P 2012 25 50
08A 3216-08 85
I / S 3216 60 100
A 3216-18 112 120 120
K 3528-10 105
T 3528-12 105 160 105 75 105
M 3528-15 120 120
B 3528-21 127 200
U 6032-15 135
L 6032-19 150
C 6032-28 165 220
W 7343-15 180 255 395
V 7343-20 187 270 423
D 7343-31 225 315 255
Q 7343-12 170 245
Y 7343-40 241 263
X 7343-43 247 400 270
J 7360-15 440
H 7360-20 187 440
```

### Page 36

```text
36 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Surge Voltage
Surge voltage is the maximum voltage (peak value) which may be applied to the capacitor. The surge voltage must not be
applied for periodic charging and discharging in course of normal operation and cannot be part of the application voltage.
Surge voltage capability is demonstrated by application of 1,000 cycles at operating temperature. The parts are charged
through a 33 Ohm resistor for 30 seconds and then discharged though a 33 Ohm resistor for each cycle.
Rated Voltage (V) Surge Voltage (V) Category Voltage (V) Category Surge Voltage (V)
–55°C to 105°C Up to 125°C
2 2.6 –
2.5 3.3 1.7 2.2
3 3.9 2.0 2.7
4 5.2 2.7 3.5
6.3 8.2 4.2 5.5
8 10.4 5.4 7.1
10 13 6.7 8.7
12.5 16.25 –
16 20.8 10.7 13.9
18 23.4 ---
20 26 13.4 17.4
25 32.5 16.8 21.8
35 45.5 23.5 30.5
50 65 33.5 43.6
63 81.9 42.2 54.9
75 97.5 50.3 65.3
Reverse Voltage
Polymer electrolytic capacitors are polar devices and may be permanently damaged or destroyed if connected in the wrong
polarity. These devices will withstand a small degree of transient voltage reversal for short periods as shown in the below
table.
Temperature Permissible Transient Reverse Voltage
25°C 15% of Rated Voltage
55°C 10% of Rated Voltage
85°C 5% of Rated Voltage
105°C 3% of Rated Voltage
125°C* 1% of Rated Voltage
*For series rated to 125°C
```

### Page 37

```text
37 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 2 – Land Dimensions/Courtyard
T520/T521/T525/T530
KEMET
Metric
Size
Code
Density Level A:
Maximum (Most) Land
Protrusion (mm)
Density Level B:
Median (Nominal) Land
Protrusion (mm)
Density Level C:
Minimum (Least) Land
Protrusion (mm)
Case EIA W L S V1 V2 W L S V1 V2 W L S V1 V2
A 3216–18 1.35 2.20 0.62 6.02 2.80 1.23 1.80 0.82 4.92 2.30 1.13 1.42 0.98 4.06 2.04
B 3528–21 2.35 2.21 0.92 6.32 4.00 2.23 1.80 1.12 5.22 3.50 2.13 1.42 1.28 4.36 3.24
C 6032–28 2.35 2.77 2.37 8.92 4.50 2.23 2.37 2.57 7.82 4.00 2.13 1.99 2.73 6.96 3.74
D 7343–31 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
H 7360-20 4.25 2.77 3.67 10.22 7.30 4.13 2.37 3.87 9.12 6.80 4.03 1.99 4.03 8.26 6.54
L 6032-19 2.35 2.77 2.37 8.92 4.50 2.23 2.37 2.57 7.82 4.00 2.13 1.99 2.73 6.96 3.74
M 3528-15 2.35 2.20 0.92 6.32 4.00 2.23 1.80 1.12 5.22 3.50 2.13 1.42 1.28 4.36 3.24
Q 7343-12 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
T 3528–12 2.35 2.20 0.92 6.32 4.00 2.23 1.80 1.12 5.22 3.50 2.13 1.42 1.28 4.36 3.24
U 6032–15 2.35 2.77 2.37 8.92 4.50 2.23 2.37 2.57 7.82 4.00 2.13 1.99 2.73 6.96 3.74
V 7343–21 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
W 7343–15 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
X1 7343–43 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
Y1 7343–40 2.55 2.77 3.67 10.22 5.60 2.43 2.37 3.87 9.12 5.10 2.33 1.99 4.03 8.26 4.84
Density Level A: For low-density product applications. Recommended for wave solder applications and provides a wider process window for reflow solder
processes.
Density Level B: For products with a moderate level of component density. Provides a robust solder attachment condition for reflow solder processes.
Density Level C: For high component density product applications. Before adapting the minimum land pattern variations the user should perform
qualification testing based on the conditions outlined in IPC standard 7351 (IPC–7351).
¹ Height of these chips may create problems in wave soldering.
L
S
W W
L
V1
V2
Grid Placement Courtyard
```

### Page 38

```text
38 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Table 2 – Land Dimensions/Courtyard cont.
T597
KEMET Metric
Size Code
Dimensions (mm)
Minimum – Maximum
Case EIA G Z X Y
S 3216-12 1.00 – 1.65 3.25 – 3.80 1.1 – 1.30 0.8 – 1.40
(JEITA RC-2371 is recommended for reference)
X
Y
X
Y
Z
G
T527 / T529 / TF08
KEMET Metric
Size Code
Dimensions (mm)
Minimum – Maximum
Case EIA G Z X Y
A08 3216-08 1.00 – 1.65 3.25 – 3.80 1.1 – 1.30 0.8 – 1.40
I 3216–10 1.00 – 1.65 3.25 – 3.80 1.1 – 1.30 0.8 – 1.40
S 3216-12 1.00 – 1.65 3.25 – 3.80 1.1 – 1.30 0.8 – 1.40
P 2012–10 0.40 – 1.05 2.05 – 2.60 0.80 – 1.00 0.5 – 1.1
K 3528-10 0.92 - 1.28 4.36 - 6.32 2.13 -2.35 1.42 -2.20
T 3528-12 0.92 - 1.28 4.36 - 6.32 2.13 -2.35 1.42 -2.20
B 3528-21 0.92 - 1.28 4.36 - 6.32 2.13 -2.35 1.42 -2.20
(JEITA RC-2371 is recommended for reference)
X
Y
X
Y
Z
G
```

### Page 39

```text
39 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Soldering Process
The KEMET families of surface mount capacitors are
compatible with wave (single or dual), convection, IR,
or vapor phase reflow techniques. Preheating of these
components is recommended to avoid extreme thermal
stress. KEMET's recommended profile conditions for
convection and IR reflow reflect the profile conditions of the
IPC/J–STD–020D standard for moisture sensitivity testing.
The devices can safely withstand a maximum of three reflow
passes at these conditions.
Please note that although the X/7343–43 case size can
withstand wave soldering, the tall profile (4.3 mm maximum)
dictates care in wave process development.
Hand soldering should be performed with care due to the
difficulty in process control. If performed, care should be
taken to avoid contact of the soldering iron to the molded
case. The iron should be used to heat the solder pad,
applying solder between the pad and the termination, until
reflow occurs. Once reflow occurs, the iron should be
removed immediately. “Wiping” the edges of a chip and
heating the top surface is not recommended.
Profile Feature SnPb Assembly Pb-Free Assembly
Preheat/Soak
Temperature Minimum (T Smin) 100°C 150°C
Temperature Maximum (T Smax) 150°C 200°C
Time (ts) from Tsmin to Tsmax) 60 – 120 seconds 60 – 120 seconds
Ramp-up Rate (T L to TP) 3°C/seconds maximum 3°C/seconds maximum
Liquidous Temperature (T L) 183°C 217°C
Time Above Liquidous (t L) 60 – 150 seconds 60 – 150 seconds
Peak Temperature (T P) 220°C*
235°C**
250°C*
260°C**
Time within 5°C of Maximum
Peak Temperature (t P) 20 seconds maximum 30 seconds maximum
Ramp-down Rate (T P to TL) 6°C/seconds maximum 6°C/seconds maximum
Time 25°C to Peak
Temperature 6 minutes maximum 8 minutes maximum
Note: All temperatures refer to the center of the package, measured on the
package body surface that is facing up during assembly reflow.
* For Case Size height > 2.5 mm
** For Case Size height ≤ 2.5 mm
Storage
All KO-Cap are shipped in moisture barrier bags (MBBs) with desiccant and humidity indicator card (HIC).
These parts are classified as moisture sensitivity level 3 (MSL3) or moisture sensitivity level 4 (MSL4) per IPC/JEDEC
J-STD-020 and packaged per IPC/JEDEC J-STD-033. Refer to Table 1 for part type specification.
MSL3 specifies a floor time of 168H at 30°C maximum temperature and 60% relative humidity.
MSL4 specifies a floor time of 72H at 30°C maximum temperature and 60% relative humidity. Unused capacitors should be
sealed in a MBB with fresh desiccant.
Calculated shelf life in sealed bag:
'- 12 months from bag seal date in a storage environment of < 40°C and humidity < 90% RH
'- 24 months from bag seal date in a storage environment of < 30°C and humidity < 70% RH
If baking is required, refer to IPC/JEDEC J-STD-033 for bake procedure
Time
Temperature
Tsmin
25
Tsmax
TL
TP
Maximum Ramp-up Rate = 3°C/second
Maximum Ramp-down Rate = 6°C/second
tP
tL
ts
25°C to Peak
```

### Page 40

```text
40 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Construction
T52X/T530
Leadframe
(− Cathode)
Leadframe
(+ Anode)
Wire
Molded Epoxy
Case
Molded Epoxy
Case
Weld
(to attach wire)
Silver Adhesive
Polarity Stripe (+)
Polarity
Bevel (+)
Detailed Cross Section
Wire
Tantalum
Ta2O5 Dielectric
(First Layer)
Carbon
(Third Layer)
Silver Paint
(Fourth Layer)
Polymer
(Second Layer)
T520/T521/T525
Leadframe
(− Cathode)
Leadframe
(+ Anode)
Wire
Molded Epoxy
Case
Molded Epoxy
Case
Weld
(to attach wire)
Silver Adhesive
Polarity Stripe (+)
Polarity
Bevel (+)
Detailed Cross Section
Wire
Tantalum
Ta2O5 Dielectric
(First Layer)
Carbon
(Third Layer)
Silver Paint
(Fourth Layer)
Polymer
(Second Layer)
```

### Page 41

```text
41 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Construction cont.
T523
Leadframe
(- Cathode)
Leadframe
(+ Anode)
Tantalum Wire
Weld
(to attach wire)
Detailed Cross Section
Tantalum
WireTantalum
Polymer
(Second Layer)
Carbon
(Third Layer) Silver Paint
(Fourth Layer)
Polarity Stripe (+)
Molded Epoxy
Case
Ta2O5 Dielectric
(First Layer)
Spacer
T527
Leadframe
(− Cathode)
Leadframe
(+ Anode)
Wire
Weld
(to attach wire)
Detailed Cross Section
Wire
Tantalum
Polymer
(Second Layer)
Carbon
(Third Layer) Silver Paint
(Fourth Layer)
Polarity Stripe (+)
Molded Epoxy
Case
Ta2O5 Dielectric
(First Layer)
Spacer
Silver
Adhesive
```

### Page 42

```text
42 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Construction cont.
T529
(− Cathode)
(+ Anode)
Wire
Weld
(to attach wire)
Detailed Cross Section
Wire
Tantalum
Polymer
(Second Layer)
Carbon
(Third Layer) Silver Paint
(Fourth Layer)
Polarity Stripe (+)
Molded Epoxy
Case
Ta2O5 Dielectric
(First Layer)
Spacer
Silver AdhesiveSubstrate
```

### Page 43

```text
43 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Capacitor Marking
T520/T521/T523/T525/T530
Polarity
Indicator (+)
Rated
Voltage
Picofarad Code
KEMET ID
Date Code*
1st digit : last number of year
2nd & 3rd digits: week of year
T520A/T521A/T527I/T527S/TF08A/T527T/T527K/T527B
Polarity
Indicator (+)
Date
Code
Voltage and
Capacitance
Code
T520A, T521A, T527I, T527S & TF08A
Date Code
ID Code:
NH Code for
125°C
parts
Polarity
Indicator (+)
Voltage and
Capacitance
Code
T527T, T527K, T527B
Date Code*
Year Jan Feb Mar Apr May Jun Jul Aug Sep Oct Nov Dec
2022 N P Q R S T U V W X Y Z
2023 a b c d e f g h j k l m
2024 n p q r s t u v w x y z
2025 A B C D E F G H J K L M
2026 N P Q R S T U V W X Y Z
Code e g j A C E
Rated Voltage 2.5 V 4 V 6.3 V 10 V 16 V 25 V
Code W7 A8 J8 N8
Capacitance 68 100 220 330
Code A7 E7 J7 N7 S7
Capacitance 10 15 22 33 47
```

### Page 44

```text
44 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Capacitor Marking cont.
T520B/T521B/T520T/T520M
Polarity
Indicator (+)
Voltage and
Capacitance
Code
Date Code
ID Code
T529
Polarity
Indicator (+)
Date
Code
Voltage and
Capacitance
Code
Code J A C E
Rated Voltage 6.3 V 10 V 16 V 25 V
Code S a j s
Capacitance (µF) 4.7 10 22 47
Code e g J A C D E
Rated Voltage 2.5 V 4 V 6.3 V 10 V 16 V 20 V 25 V
Code N8 S8
Capacitance 330 470
Code N7 A8 E8 J8
Capacitance 33 100 150 220
Code W6 A7 E7 J7
Capacitance 6.8 10 15 22
```

### Page 45

```text
45 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Tape & Reel Packaging Information
KEMET’s molded chip capacitor families are packaged in 8 and 12 mm plastic tape on 7" and 13" reels in accordance with
EIA Standard 481: Embossed Carrier Taping of Surface Mount Components for Automatic Handling. This packaging system
is compatible with all tape-fed automatic pick-and-place systems.

Embossment
8 mm (0.315”) or
12 mm (0.472”)
Embossed carrier
Right hand
orientation
only
(+) (−)
Top tape thickness
0.10 mm (0.004”)
 maximum thickness
180 mm (7.0”) or
330 mm (13.”)
Table 3 – Packaging Quantity
Case Code Tape Width
(mm) 7" Reel* 13" Reel*
KEMET EIA
P 2012-10 8 3,000 N/A
R 2012-12 8 2,500 10,000
08A 3216-08 8 3,000 N/A
I 3216-10 8 3,000 N/A
S 3216-12 8 3,000 N/A
A 3216-18 8 2,000 N/A
K 3528-10 8 3,000 N/A
T 3528-12 8 3,000 10,000
M 3528-15 8 2,500 8,000
B 3528-21 8 2,000 8,000
U 6032-15 12 1,000 5,000
L 6032-19 12 1,000 3,000
C 6032-28 12 500 3,000
Q 7343-12 12 1,000 3,000
W 7343-15 12 1,000 3,000
Z 7343-17 12 1,000 3,000
V 7343-19 12 1,000 3,000
D 7343-31 12 500 2,500
Y 7343-40 12 500 2,000
X 7343-43 12 500 2,000
J 7360-15 12 1,000 3,000
H 7360-20 12 1,000 3,000
O 7360-43 12 250 1,000
* No C-Spec required for 7" reel packaging. C-7280 required for 13" reel packaging.
```

### Page 46

```text
46 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Figure 1 – Embossed (Plastic) Carrier Tape Dimensions
P0
T
F
W
Center Lines of Cavity
A0
B0
User Direction of Unreeling
Cover Tape
K0
B1 is for tape feeder reference only,
including draft concentric about B0.
T2
ØD1
ØD0
B1
S1
T1
E1
E2
P1
P2
Embossment
For cavity size,
see Note 1, Table 4
(10 pitches cumulative
tolerance on tape ±0.2 mm)
Table 4 – Embossed (Plastic) Carrier Tape Dimensions
Metric will govern
Constant Dimensions — Millimeters (Inches)
Tape Size D0
D1 Minimum
Note 1 E1 P0 P2
R Reference
Note 2
S1 Minimum
Note 3 T Maximum T1
Maximum
8 mm
1.5 +0.10/−0.0
(0.059 +0.004/−0.0)
1.0
(0.039) 1.75 ±0.10
(0.069 ±0.004)
4.0 ±0.10
(0.157 ±0.004)
2.0 ±0.05
(0.079 ±0.002)
25.0
(0.984) 0.600
(0.024)
0.600
(0.024)
0.100
(0.004)
12 mm 1.5
(0.059)
30
(1.181)
Variable Dimensions — Millimeters (Inches)
Tape Size Pitch B1 Maximum
Note 4 E2 Minimum F P1 T2 Maximum W Maximum A0, B0 & K0
8 mm Single (4 mm) 4.35
(0.171)
6.25
(0.246)
3.5 ±0.05
(0.138 ±0.002)
4.0 ±0.10
(0.157 ±0.004)
2.5
(0.098)
8.3
(0.327)
Note 5
12 mm
Single (4 mm)
and Double
(8 mm)
8.2
(0.323)
10.25
(0.404)
5.5 ±0.05
(0.217 ±0.002)
8.0 ±0.10
(0.315 ±0.004)
4.6
(0.181)
12.3
(0.484)
1. The embossment hole location shall be measured from the sprocket hole controlling the location of the embossment. Dimensions of embossment
location and hole location shall be applied independent of each other.
2. The tape, with or without components, shall pass around R without damage (see Figure 4).
3. If S1 < 1.0 mm, there may not be enough area for cover tape to be properly applied (see EIA Standard 481–D, paragraph 4.3, section b).
4. B1 dimension is a reference dimension for tape feeder clearance only.
5. The cavity defi ned by A0, B0 and K0 shall surround the component with suﬃ cient clearance that:
 (a) the component does not protrude above the top surface of the carrier tape.
 (b) the component can be removed from the cavity in a vertical direction without mechanical restriction, after the top cover tape has been removed.
 (c) rotation of the component is limited to 20° maximum for 8 and 12 mm tapes (see Figure 2).
 (d) lateral movement of the component is restricted to 0.5 mm maximum for 8 mm and 12 mm wide tape (see Figure 3).
 (e) see Addendum in EIA Standard 481–D for standards relating to more precise taping requirements.
```

### Page 47

```text
47 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Packaging Information Performance Notes
1. Cover Tape Break Force: 1.0 Kg minimum.
2. Cover Tape Peel Strength: The total peel strength of the cover tape from the carrier tape shall be:
Tape Width Peel Strength
8 mm 0.1 to 1.0 Newton (10 to 100 gf)
12 mm 0.1 to 1.3 Newton (10 to 130 gf)
The direction of the pull shall be opposite the direction of the carrier tape travel. The pull angle of the carrier tape shall be
165° to 180° from the plane of the carrier tape. During peeling, the carrier and/or cover tape shall be pulled at a velocity of
300 ±10 mm/minute.
3. Labeling: Bar code labeling (standard or custom) shall be on the side of the reel opposite the sprocket holes. Refer to EIA
Standards 556 and 624.
Figure 2 – Maximum Component Rotation
Ao
Bo
°
T
°
s
Maximum Component Rotation
Top View
Maximum Component Rotation
Side View
Tape
Width (mm)
Maximum
Rotation ( °
T )
8, 12 20 Tape
Width (mm)
Maximum
Rotation (
8, 12 20
°
S )
Typical Pocket Centerline
Typical Component Centerline
Figure 3 – Maximum Lateral Movement
0.5 mm maximum
0.5 mm maximum
8 mm & 12 mm Tape
Figure 4 – Bending Radius
R RBending
Radius
Embossed
Carrier
Punched
Carrier
```

### Page 48

```text
48 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Figure 5 – Reel Dimensions
A D (See Note)
Full Radius,
See Note
B (see Note)
Access Hole at
Slot Location
(Ø 40 mm minimum)
If present,
tape slot in core
for tape start:
2.5 mm minimum width x
10.0 mm minimum depth
W3 (Includes
 flange distortion
 at outer edge)
W2 (Measured at hub)
W1 (Measured at hub)
C
(Arbor hole
diameter)
Note: Drive spokes optional; if used, dimensions B and D shall apply.
N
Table 5 – Reel Dimensions
Metric will govern
Constant Dimensions — Millimeters (Inches)
Tape Size A B Minimum C D Minimum
8 mm 178 ±0.20
(7.008 ±0.008)
or
330 ±0.20
(13.000 ±0.008)
1.5
(0.059)
13.0 +0.5/−0.2
(0.521 +0.02/−0.008)
20.2
(0.795)12 mm
Variable Dimensions — Millimeters (Inches)
Tape Size N Minimum W1 W2 Maximum W3
8 mm 50
(1.969)
8.4 +1.5/−0.0
(0.331 +0.059/−0.0)
14.4
(0.567) Shall accommodate tape
width without interference12 mm 12.4 +2.0/−0.0
(0.488 +0.078/−0.0)
18.4
(0.724)
```

### Page 49

```text
49 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
Figure 6 – Tape Leader & Trailer Dimensions
Trailer
160 mm minimum
Carrier Tape
END STARTRound Sprocket Holes
Elongated Sprocket Holes
(32 mm tape and wider)
Top Cover Tape
Top Cover Tape
Punched Carrier
8 mm & 12 mm only
Embossed Carrier
Components
100 mm
minimum Leader
400 mm minimum
Figure 7 – Maximum Camber
Carrier Tape
Round Sprocket Holes
1 mm maximum, either direction
Straight Edge
250 mm
Elongated Sprocket Holes
(32 mm & wider tapes)
```

### Page 50

```text
50 | YAGEOGroup.com T2076_T52X-530 (2026-10-26)
KEMET Organic Capacitor (KO-CAP®)
T52X/T530 Polymer Electrolytic Capacitors
KEMET Electronics Corporation Sales Oﬃ ces
For a complete list of our global sales offi ces, please visit https://www.yageogroup.com/SalesResources/SalesOffi ces
Disclaimer
YAGEO Corporation and its affi liates do not recommend the use of commercial or automotive grade products for high reliability applications or manned space fl ight.
All product specifi cations, statements, information and data (collectively, the “Information”) in this datasheet are subject to change. The customer is responsible for
checking and verifying the extent to which the Information contained in this publication is applicable to an order at the time the order is placed. All Information given
herein is believed to be accurate and reliable, but it is presented without guarantee, warranty, or responsibility of any kind, expressed or implied.
Statements of suitability for certain applications are based on KEMET Electronics Corporation’s (“KEMET”) knowledge of typical operating conditions for such
applications, but are not intended to constitute – and KEMET specifi cally disclaims – any warranty concerning suitability for a specifi c customer application or use.
The Information is intended for use only by customers who have the requisite experience and capability to determine the correct products for their application. Any
technical advice inferred from this Information or otherwise provided by KEMET with reference to the use of KEMET’s products is given gratis, and KEMET assumes
no obligation or liability for the advice given or results obtained.
Although KEMET designs and manufactures its products to the most stringent quality and safety standards, given the current state of the art, isolated component
failures may still occur. Accordingly, customer applications which require a high degree of reliability or safety should employ suitable designs or other safeguards
(such as installation of protective circuitry or redundancies) in order to ensure that the failure of an electrical component does not result in a risk of personal injury
or property damage.
Although all product–related warnings, cautions and notes must be observed, the customer should not assume that all safety measures are indicated or that other
measures may not be required.
 KEMET is a registered trademark of KEMET Electronics Corporation.
```
