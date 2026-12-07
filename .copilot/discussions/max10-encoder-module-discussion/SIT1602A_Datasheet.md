#  Excellent total frequency stability as low as ±20 PPM  Ideal for high-speed serial protocols such as: USB, SATA, SAS

## Source

- **Source PDF:** [SIT1602A_Datasheet.pdf](SIT1602A_Datasheet.pdf)
- **Generated Markdown:** `SIT1602A_Datasheet.md`
- **Page count:** 16
- **Conversion method:** automated local PDF text extraction with pypdf/pdfplumber

## PDF Metadata

| Field | Value |
| :--- | :--- |
| Title | SiT1602-rev1.2_032615.fm |
| Author | Mina G |
| Subject |  |
| Creator | FrameMaker 10.0.2 |
| Producer | Acrobat Elements 10.0.0 (Windows) |

## Extracted Technical Index

This markdown datasheet is meant to reduce the need to reopen the PDF during design work.
It preserves design-relevant extracted snippets first, followed by page-by-page text so the source content remains locally searchable.

### Part number and ordering information

- 3. Under the capacitive load column, select the desired / rise/fall times. / 4. The left-most column represents the part number code for / the corresponding drive strength. / 5. Add the drive st…
- 4. The left-most column represents the part number code for / the corresponding drive strength. / 5. Add the drive strength code to the part number for ordering / purposes. / Calculating Maximum…
- • Vdd = 1.8V (Table 1) / • Capacitive Load: 30 pF / • Desired Tr/f time = 3 ns (rise/fall time part number code = E) / Part number for the above example: / SiT1602AIE12-18E-66.666660
- • Capacitive Load: 30 pF / • Desired Tr/f time = 3 ns (rise/fall time part number code = E) / Part number for the above example: / SiT1602AIE12-18E-66.666660 / Drive strength code is inserted he…
- • 51 standard frequencies between 3.75 MHz and 77.76MHz / (Refer to the frequency list page 10) / • Three frequency stability options, ±20 PPM, ±25 PPM, ±50 / PPM / • Two operating temperatures,…
- PPM / • Two operating temperatures, -20 to 70°C or -40 to 85°C / • Five supply voltage options, 1 .8V, 2.5V, 2.8V, 3.0V, 3.3V / and 2.25 to 3.65V continuous / • Output drive strength
- <http://www.sitime.com/fp-devices.> / SiT1602 is typically factory-programmed per customer / ordering codes for volume delivery. / The Smart Timing ChoiceThe Smart Timing Choice / SiT1602
- Rev. 1.2 Page 8 of 11 <www.sitime.com> / Notes: / 8. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location …
- Rev. 1.2 Page 9 of 11 <www.sitime.com> / Notes: / 10. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location…
- Low Power, Standard Frequency Oscillator / Rev. 1.2 Page 10 of 11 <www.sitime.com> / Ordering Information / The Part No. Guide is for reference only. To customize and buil d an exact part number…
- Rev. 1.2 Page 10 of 11 <www.sitime.com> / Ordering Information / The Part No. Guide is for reference only. To customize and buil d an exact part number, use the SiTime Part Number / Generator. /…
- 60 MHz 62.5 MHz 65 MHz 66 MHz 66.6 MHz 66.66 MHz 66.666 MHz 66.6666 MHz 66.66666 MHz / 72 MHz 74.175824 MHz 74.176 MHz 74.25 MHz 75 MHz 77.76 MHz / Ordering Codes for Supported Tape & Reel Packi…

### Pin, pad, and connection designations

- Features Applications /  51 standard frequencies between 3.75 MHz and 77.76 MHz  Ideal for DSC, DVC, DVR, IP CAM, Tablets, e-Books, SSD, / GPON, EPON, etc 100% pin-to-pin drop-in replacement …
- -40 – +85 °C Industrial / Supply Voltage and Current Consumption / Supply Voltage Vdd 1.62 1.8 1.98 V Contact SiTime for 1.5V support / 2.25 2.5 2.75 V / 2.52 2.8 3.08 V
- IOL = 2 mA (Vdd = 1.8V) / Input Characteristics / Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST / Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 …
- Input Characteristics / Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST / Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 k  Pin 1, OE logic high o…
- Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST / Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 k  Pin 1, OE logic high or logic low, or ST logic…
- Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 k  Pin 1, OE logic high or logic low, or ST logic high / 2–– M  Pin 1, ST logic low / The Smart Timin…
- Rev. 1.2 Page 2 of 11 <www.sitime.com> / Notes: / 2. A pull-up resistor of <10 k between OE/ ST pin and Vdd is recommended in high noise environment. / 3. A capacitor value of 0.1 µF between Vd…>
- Startup Time T\_start – – 5 ms Measured from the time Vdd reaches its rated minimu m value / Enable/Disable Time T\_oe – – 130 ns f = 110 MHz. For other frequencies, T\_oe = 100 ns + 3 \* cycles…
- Notes: / 1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated. / Pin Description / Pin Symbol Functionality / 1
- 1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated. / Pin Description / Pin Symbol Functionality / 1 / 22
- Rev. 1.2 Page 3 of 11 <www.sitime.com> / Notes: / 5. SiT1602 supports “no runt” pulses and “no glitch” output during startup or resume. / 6. SiT1602 supports gated output which is accurate withi…
- Notes: / 5. SiT1602 supports “no runt” pulses and “no glitch” output during startup or resume. / 6. SiT1602 supports gated output which is accurate within rated frequency stability from the firs…
- (TL) / 90% Vdd, 2.5/2,8/3.3V devices / 95% Vdd, 1.8V devices Vdd Pin 4 Voltage / CLK Output / T\_start
- For more detailed information about rise/fall time control and / drive strength selection, see the SiTime Applications Note / section; <http://www.sitime.com/support/application-notes.> / EMI Re…
- times are increased (slowed down). The rise/fall times are / expressed as a ratio of the clock period. For the ratio of 0.05, / the signal is very close to a square wave. For the ratio of 0.45, …
- choose to speed up the rise/fall time to 1.68ns by then / increasing the drive strength setting on the SiT1602. / The SiT1602 can support up to 60 pF or higher in maximum / capacitive loads with…
- Instant Samples with Time Machine and / Field Programmable Oscillators / SiTime supports a field programmable version of the SiT1602 / low power oscillator for fast prototyping and real time cus…
- Field Programmable Oscillators / SiTime supports a field programmable version of the SiT1602 / low power oscillator for fast prototyping and real time custom- / ization of features. The field pr…
- The Part No. Guide is for reference only. To customize and buil d an exact part number, use the SiTime Part Number / Generator. / Supported Frequencies[12] / Note: / 12. Contact SiTime for frequ…
- 60 MHz 62.5 MHz 65 MHz 66 MHz 66.6 MHz 66.66 MHz 66.666 MHz 66.6666 MHz 66.66666 MHz / 72 MHz 74.175824 MHz 74.176 MHz 74.25 MHz 75 MHz 77.76 MHz / Ordering Codes for Supported Tape & Reel Packi…

### Specifications, ratings, and operating conditions

- The Smart Timing ChoiceThe Smart Timing Choice / SiTime Corporation 990 Almanor Avenue Sunnyvale, CA 94085 (408) 32 8-4400 <www.sitime.com> / Rev. 1.2 Revised March 26, 2015
- Low Power, Standard Frequency Oscillator / Note: / 1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated. / Features…
- oscillators /  Pb-free, RoHS and REACH compliant / Electrical Characteristics[1] / Parameter and Conditions Symbol Min. Typ. Max. Unit Condition / Frequency Range
- Output Frequency Range f( Refer to the frequency list page 10) MHz 51 standard frequencies between 3.75 MHz and 77.76 MHz / Frequency Stability and Aging / Frequency Stability F\_stab -20 – +20 …
- Frequency Stability F\_stab -20 – +20 PPM Inclusive of Initial tolerance at 25°C, 1st yea r aging at 25°C, and / variations over operating temperature, rated power supply / voltage and load.-25 …
- Operating Temperature Range T\_use -20 – +70 °C Extended Commercial / -40 – +85 °C Industrial / Supply Voltage and Current Consumption / Supply Voltage Vdd 1.62 1.8 1.98 V Contact SiTime for 1.5…
- -40 – +85 °C Industrial / Supply Voltage and Current Consumption / Supply Voltage Vdd 1.62 1.8 1.98 V Contact SiTime for 1.5V support / 2.25 2.5 2.75 V / 2.52 2.8 3.08 V
- 2.97 3.3 3.63 V / 2.25 – 3.63 V / Current Consumption Idd – 3.8 4.5 mA No load condition, f = 20 MHz, Vdd = 2.8V to 3.3V / – 3.6 4.2 mA No load condition, f = 20 MHz, Vdd = 2.5V / – 3.4 3.9 mA N…
- – 3.6 4.2 mA No load condition, f = 20 MHz, Vdd = 2.5V / – 3.4 3.9 mA No load condition, f = 20 MHz, Vdd = 1.8V / OE Disable Current I\_OD – – 4 mA Vdd = 2.5V to 3.3V, OE = GND, output is Weakly…
- OE Disable Current I\_OD – – 4 mA Vdd = 2.5V to 3.3V, OE = GND, output is Weakly Pulled Down / – – 3.8 mA Vdd = 1.8 V. OE = GND, output is Weakly Pulled Down / Standby Current I\_std – 2.6 4.3 …
- – 1.3 2.5 ns Vdd =1.8V, 20% - 80% / – – 2 ns Vdd = 2.25V - 3.63V, 20% - 80% / Output High Voltage VOH 90% – – Vdd IOH = -4 mA (Vdd = 3.0V or 3.3V) / IOH = -3 mA (Vdd = 2.8V and Vdd = 2.5V) / IOH…
- IOH = -3 mA (Vdd = 2.8V and Vdd = 2.5V) / IOH = -2 mA (Vdd = 1.8V) / Output Low Voltage VOL – – 10% Vdd IOL = 4 mA (Vdd = 3.0V or 3.3V) / IOL = 3 mA (Vdd = 2.8V and Vdd = 2.5V) / IOL = 2 mA (Vdd…
- IOL = 2 mA (Vdd = 1.8V) / Input Characteristics / Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST / Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 …
- Input Characteristics / Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST / Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST / Input Pull-up Impedence Z\_in – 87 100 k  Pin 1, OE logic high o…
- Input Pull-up Impedence Z\_in – 87 100 k  Pin 1, OE logic high or logic low, or ST logic high / 2–– M  Pin 1, ST logic low / The Smart Timing ChoiceThe Smart Timing Choice / SiT1602 / Low Po…
- 2. A pull-up resistor of <10 k between OE/ ST pin and Vdd is recommended in high noise environment. / 3. A capacitor value of 0.1 µF between Vdd and GND is required. / Electrical Characteristic…>
- Electrical Characteristics[1] (continued) / Parameter and Conditions Symbol Min. Typ. Max. Unit Condition / Startup and Resume Timing / Startup Time T\_start – – 5 ms Measured from the time Vdd …
- – 1.3 2 ps f = 75 MHz, Integration bandwidth = 12 kHz to 20 MHz / Notes: / 1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless othe…
- H or Open[2]: specified frequency output / L: output is low (weak pull down). Device goes to sleep mode. Supply / current reduces to I\_std. / 2 GND Power Electrical ground [3] / 3 OUT Output Os…
- 2 GND Power Electrical ground [3] / 3 OUT Output Oscillator output / 4 VDD Power Power supply voltage / [3] / Absolute Maximum

### Dimensions, package, and mechanical information

-  Fast startup time of 5 ms /  LVCMOS/HCMOS compatible output /  Industry-standard packages: 2.0 x 1.6, 2.5 x 2.0, 3.2 x 2.5, 5.0 x 3.2, / 7.0 x 5.0 mm x mm /  Instant samples with Time Machi…
- Junction Temperature –1 5 0 ° C / Thermal Consideration / Package / JA, 4 Layer Board / (°C/W)
- Environmental Compliance / Parameter Condition/Test Method / Mechanical Shock MIL-STD-883F, Method 2002 / Mechanical Vibration MIL-STD-883F, Method 2007 / Temperature Cycle JESD22, Method A104
- Parameter Condition/Test Method / Mechanical Shock MIL-STD-883F, Method 2002 / Mechanical Vibration MIL-STD-883F, Method 2007 / Temperature Cycle JESD22, Method A104 / Solderability MIL-STD-883F…
- low power oscillator for fast prototyping and real time custom- / ization of features. The field programmable devices ( F P / devices) are available for all five standard SiT1602 package / sizes…
- 8. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location of the device. / 9. A capacitor of value 0.1 µF be…
- 9. A capacitor of value 0.1 µF between Vdd and GND is required. / Dimensions and Patterns / Package Size – Dimensions (Unit: mm)[8] Recommended Land Pattern (Unit: mm)[9] / 2.0 x 1.6 x 0.75 mm /…
- 10. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location of the device. / 11. A capacitor of value 0.1 µF …
- 11. A capacitor of value 0.1 µF between Vdd and GND is required. / Dimensions and Patterns / Package Size – Dimensions (Unit: mm)[10] Recommended Land Pattern (Unit: mm)[11] / 7.0 x 5.0 x 0.90 m…
- “1” for ±20 PPM / “2” for ±25 PPM / Package Size / “1” 2.5 x 2.0 mm / “2” 3.2 x 2.5 mm
- Time Machine II / <http://www.sitime.com/products/field-programmable-oscillators> / Manufacturing Notes Tape & Reel dimension, reflow profile and other manufacturing / related info / <http://www…>
- Figure 2. Aging Comparison[2] / Best Electro Magnetic Susceptibility (EMS) / SiTime’s oscillators in plastic packages are up to 54 times / more immune to external electromagnetic fields than qua…

### Formulas, equations, and configurable calculations

- The Smart Timing ChoiceThe Smart Timing Choice / SiTime Corporation 990 Almanor Avenue Sunnyvale, CA 94085 (408) 32 8-4400 <www.sitime.com> / Rev. 1.2 Revised March 26, 2015 / SiT1602
- RMS Period Jitter T\_jitt – 1.76 3 ps f = 75 MHz, Vdd = 2.5V, 2.8V, 3.0V or 3.3V / – 1.78 3 ps f = 75 MHz, Vdd = 1.8V / RMS Phase Jitter (random) T\_phj – 0.5 0.9 ps f = 75 MHz, Integration band…
- – 1.78 3 ps f = 75 MHz, Vdd = 1.8V / RMS Phase Jitter (random) T\_phj – 0.5 0.9 ps f = 75 MHz, Integration bandwidth = 900 kHz to 7.5 MHz / – 1.3 2 ps f = 75 MHz, Integration bandwidth = 12 kHz …
- [3] / Absolute Maximum / Attempted operation outside the absolute maximum ratings of the part may cause permanent damage to the part. Actual perfor- / mance of the IC is only guaranteed within t…
- Absolute Maximum / Attempted operation outside the absolute maximum ratings of the part may cause permanent damage to the part. Actual perfor- / mance of the IC is only guaranteed within the ope…
- Soldering Temperature (follow standard Pb free soldering guidelines) –2 6 0 ° C / Junction Temperature –1 5 0 ° C / Thermal Consideration / Package / JA, 4 Layer Board
- Parameter Condition/Test Method / Mechanical Shock MIL-STD-883F, Method 2002 / Mechanical Vibration MIL-STD-883F, Method 2007 / Temperature Cycle JESD22, Method A104 / Solderability MIL-STD-883F…
- Figure 1. Test Circuit / Note: / 4. Duty Cycle is computed as Duty Cycle = TH/Period. / Figure 2. Waveform / Timing Diagram
- Figure 7. IDD vs Frequency Figure 8. RMS Period Jitter vs Freque ncy / Figure 9. RMS Phase Jitter vs Frequency / (12 kHz to 20 MHz Integration Bandwidth) / Figure 10. RMS Phase Jitter vs Frequen…
- (12 kHz to 20 MHz Integration Bandwidth) / Figure 10. RMS Phase Jitter vs Frequency / (900 kHz to 20 MHz Integration Bandwidth) / Figure 11. Duty Cycle vs Frequency Figure 12. Rise Time vs Tempe…
- Figure 13 shows the harmonic power reduction as the rise/fall / times are increased (slowed down). The rise/fall times are / expressed as a ratio of the clock period. For the ratio of 0.05, / th…
- times are increased (slowed down). The rise/fall times are / expressed as a ratio of the clock period. For the ratio of 0.05, / the signal is very close to a square wave. For the ratio of 0.45, …
- Example 1 / Calculate fMAX for the following condition: / • Vdd = 1.8V (Table 1) / • Capacitive Load: 30 pF
- “F” / Rev. 1.2 Page 11 of 11 <www.sitime.com> / © SiTime Corporation 2015. The information contained herein is subject to change at any time without notice. SiTime assumes no responsibility or l…
- installation, storage, handling, warehousing or transportation, or (v) being subjected to unusual physical, thermal, or electrical stress. / Disclaimer: SiTime makes no warranty of any kind, exp…
- 1.2 3/26/15 • Added 20 MHz to frequency selection / The Smart Timing ChoiceThe Smart Timing Choice / SiTime Corporation 990 Almanor Avenue, S unnyvale, CA 94085 (408) 328-4400 <www.sitime.com>…
- The Supplemental Information section is not part of the datasheet and is for informational purposes only. / The Smart Timing ChoiceThe Smart Timing Choice / SiTime Corporation 990 Almanor Aven…
- Figure 3. Electro Magnetic Susceptibility (EMS)[3] / Best Power Supply Noise Rejection / SiTime’s MEMS oscillators are more resilient against noise on / the power supply. A comparison is shown i…
- Silicon MEMS Outperforms Quartz / Silicon MEMS Outperforms Quartz Rev. 1.1 <www.sitime.com> / Best Vibration Robustness / High-vibration environments are all around us. All electronics, / from h…
- Silicon MEMS Outperforms Quartz Rev. 1.1 <www.sitime.com> / Best Vibration Robustness / High-vibration environments are all around us. All electronics, / from handheld devices to enterprise serv…

### Reference designs, applications, and examples

- Note: / 1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated. / Features Applications /  51 standard frequencies b…
- The SiT1602 includes a programmable drive strength feature / to provide a simple, flexible tool to optimize the clock rise/f all / time for specific applications. Benefits from the programmable …
- swing with sharp edge rates. / For more detailed information about rise/fall time control and / drive strength selection, see the SiTime Applications Note / section; <http://www.sitime.com/suppo…>
- For more detailed information about rise/fall time control and / drive strength selection, see the SiTime Applications Note / section; <http://www.sitime.com/support/application-notes.> / EMI Re…
- the signal is very close to a square wave. For the ratio of 0.45, / the rise/fall times are very close to near-triangular waveform. / These results, for example, show that the 11th clock harmoni…
- actual capacitive load the clo ck drives. At any given drive / strength, the rise/fall time becomes slower as the output load / increases. As an example, for a 3.3V SiT1602 device with / default…
- Where Trf\_20/80 is the typical rise/fall time at 20% to 80% / Vdd / Example 1 / Calculate fMAX for the following condition:
- • Capacitive Load: 30 pF / • Desired Tr/f time = 3 ns (rise/fall time part number code = E) / Part number for the above example: / SiT1602AIE12-18E-66.666660 / Drive strength code is inserted he…
- operation of law, statutory or otherwise, including the implied warranties of merchantability and fitness for use or a particular purpose, and any implied warranty arising from course of dealing…
- or at stake. All sales are made conditioned upon compliance with the critical uses policy set forth below. / CRITICAL USE EXCLUSION POLICY / BUYER AGREES NOT TO USE SITIME'S PRODUCTS FOR ANY APP…
- CRITICAL USE EXCLUSION POLICY / BUYER AGREES NOT TO USE SITIME'S PRODUCTS FOR ANY APPLICATION OR IN ANY COMPONENTS USED IN LIFE SUPPORT DEVICES OR TO OPERATE NUCLEAR FACILITIES / OR FOR USE IN O…
- consumption and jitter for selected frequencies / <http://www.sitime.com/support/performance-measurement-report> / Termination Techniques Termination design recommendations <http://www.sitime.co…>
- <http://www.sitime.com/support/performance-measurement-report> / Termination Techniques Termination design recommendations <http://www.sitime.com/support/application-notes> / Layout Techniques L…
- If “No,” please suggest improvements that we can make: / \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\…
- City / State or Province / Postal Code / Country \_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_\_ / Telephone \_\_\_\_\_\_\_…

## Page-by-Page Extracted Content

### Page 1

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiTime Corporation 990 Almanor Avenue Sunnyvale, CA 94085 (408) 32 8-4400 www.sitime.com
Rev. 1.2 Revised March 26, 2015
SiT1602
Low Power, Standard Frequency Oscillator
Note:
1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated.
Features Applications
 51 standard frequencies between 3.75 MHz and 77.76 MHz  Ideal for DSC, DVC, DVR, IP CAM, Tablets, e-Books, SSD,
GPON, EPON, etc 100% pin-to-pin drop-in replacement to quartz-based XO
 Excellent total frequency stability as low as ±20 PPM  Ideal for high-speed serial protocols such as: USB, SATA, SAS,
Firewire, 100M / 1G / 10G Ethernet, etc. Low power consumption of 3.6 mA typical
 Standby mode for longer battery life
 Fast startup time of 5 ms
 LVCMOS/HCMOS compatible output
 Industry-standard packages: 2.0 x 1.6, 2.5 x 2.0, 3.2 x 2.5, 5.0 x 3.2,
7.0 x 5.0 mm x mm
 Instant samples with Time Machine II and field programmable
oscillators
 Pb-free, RoHS and REACH compliant
Electrical Characteristics[1]
Parameter and Conditions Symbol Min. Typ. Max. Unit Condition
Frequency Range
Output Frequency Range f( Refer to the frequency list page 10) MHz 51 standard frequencies between 3.75 MHz and 77.76 MHz
Frequency Stability and Aging
Frequency Stability F_stab -20 – +20 PPM Inclusive of Initial tolerance at 25°C, 1st yea r aging at 25°C, and
variations over operating temperature, rated power supply
voltage and load.-25 – +25 PPM
-50 – +50 PPM
Operating Temperature Range
Operating Temperature Range T_use -20 – +70 °C Extended Commercial
-40 – +85 °C Industrial
Supply Voltage and Current Consumption
Supply Voltage Vdd 1.62 1.8 1.98 V Contact SiTime for 1.5V support
2.25 2.5 2.75 V
2.52 2.8 3.08 V
2.7 3.0 3.3 V
2.97 3.3 3.63 V
2.25 – 3.63 V
Current Consumption Idd – 3.8 4.5 mA No load condition, f = 20 MHz, Vdd = 2.8V to 3.3V
– 3.6 4.2 mA No load condition, f = 20 MHz, Vdd = 2.5V
– 3.4 3.9 mA No load condition, f = 20 MHz, Vdd = 1.8V
OE Disable Current I_OD – – 4 mA Vdd = 2.5V to 3.3V, OE = GND, output is Weakly Pulled Down
– – 3.8 mA Vdd = 1.8 V. OE = GND, output is Weakly Pulled Down
Standby Current I_std – 2.6 4.3 AS T
 = GND, Vdd = 2.8V to 3.3V, Output is Weakly Pulled Down
–1 . 4 2 . 5 AS T = GND, Vdd = 2.5V, Output is Weakly Pulled Down
–0 . 6 1 . 3 AS T = GND, Vdd = 1.8V, Output is Weakly Pulled Down
LVCMOS Output Characteristics
Duty Cycle DC 45 – 55 % All Vdds
Rise/Fall Time Tr, Tf – 1 2 ns Vdd = 2.5V, 2.8V, 3.0V or 3.3V, 20% - 80%
– 1.3 2.5 ns Vdd =1.8V, 20% - 80%
– – 2 ns Vdd = 2.25V - 3.63V, 20% - 80%
Output High Voltage VOH 90% – – Vdd IOH = -4 mA (Vdd = 3.0V or 3.3V)
IOH = -3 mA (Vdd = 2.8V and Vdd = 2.5V)
IOH = -2 mA (Vdd = 1.8V)
Output Low Voltage VOL – – 10% Vdd IOL = 4 mA (Vdd = 3.0V or 3.3V)
IOL = 3 mA (Vdd = 2.8V and Vdd = 2.5V)
IOL = 2 mA (Vdd = 1.8V)
Input Characteristics
Input High Voltage VIH 70% – – Vdd Pin 1, OE or ST
Input Low Voltage VIL – – 30% Vdd Pin 1, OE or ST
Input Pull-up Impedence Z_in – 87 100 k  Pin 1, OE logic high or logic low, or ST logic high
2–– M  Pin 1, ST logic low
```

### Page 2

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 2 of 11 www.sitime.com
Notes:
2. A pull-up resistor of <10 k between OE/ ST pin and Vdd is recommended in high noise environment.
3. A capacitor value of 0.1 µF between Vdd and GND is required.
Electrical Characteristics[1] (continued)
Parameter and Conditions Symbol Min. Typ. Max. Unit Condition
Startup and Resume Timing
Startup Time T_start – – 5 ms Measured from the time Vdd reaches its rated minimu m value
Enable/Disable Time T_oe – – 130 ns f = 110 MHz. For other frequencies, T_oe = 100 ns + 3 * cycles
Resume Time T_resume – – 5 ms Measured from the time ST pin crosses 50% threshol d
Startup Time T_start – – 5 ms Measured from the time Vdd reaches its rated minimu m value
Jitter
RMS Period Jitter T_jitt – 1.76 3 ps f = 75 MHz, Vdd = 2.5V, 2.8V, 3.0V or 3.3V
– 1.78 3 ps f = 75 MHz, Vdd = 1.8V
RMS Phase Jitter (random) T_phj – 0.5 0.9 ps f = 75 MHz, Integration bandwidth = 900 kHz to 7.5 MHz
– 1.3 2 ps f = 75 MHz, Integration bandwidth = 12 kHz to 20 MHz
Notes:
1. All electrical specifications in the above table are specified with 15 pF output load and for all Vdd(s) unless otherwise stated.
Pin Description
Pin Symbol Functionality
1
22
OE/ ST Output
Enable
H or Open[2]: specified frequency output
L: output is high impedance. Only output driver is disabled.
Standby
H or Open[2]: specified frequency output
L: output is low (weak pull down). Device goes to sleep mode. Supply
current reduces to I_std.
2 GND Power Electrical ground [3]
3 OUT Output Oscillator output
4 VDD Power Power supply voltage
[3]
Absolute Maximum
Attempted operation outside the absolute maximum ratings of the part may cause permanent damage to the part. Actual perfor-
mance of the IC is only guaranteed within the operational specifications, not at absolute maximum ratings.
Parameter Min. Max. Unit
Storage Temperature -65 150 °C
VDD -0.5 4 V
Electrostatic Discharge – 2000 V
Soldering Temperature (follow standard Pb free soldering guidelines) –2 6 0 ° C
Junction Temperature –1 5 0 ° C
Thermal Consideration
Package
JA, 4 Layer Board
(°C/W)
JA, 2 Layer Board
(°C/W)
JC, Bottom
(°C/W)
7050 191 263 30
5032 97 199 24
3225 109 212 27
2520 117 222 26
2016 124 227 26
Environmental Compliance
Parameter Condition/Test Method
Mechanical Shock MIL-STD-883F, Method 2002
Mechanical Vibration MIL-STD-883F, Method 2007
Temperature Cycle JESD22, Method A104
Solderability MIL-STD-883F, Method 2003
Moisture Sensitivity Level MSL1 @ 260°C
1 4OE/ST VDD
32GND OUT
Top View
```

### Page 3

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 3 of 11 www.sitime.com
Notes:
5. SiT1602 supports “no runt” pulses and “no glitch” output during startup or resume.
6. SiT1602 supports gated output which is accurate within rated frequency stability from the first cycle.
Test Circuit and Waveform[4]
Figure 1. Test Circuit
Note:
4. Duty Cycle is computed as Duty Cycle = TH/Period.
Figure 2. Waveform
Timing Diagram
Figure 3. Startup Timing (OE/ST Mode) Figure 4. Standby Resume Timing (ST Mode Only)
u
Figure 5. OE Enable Timing (OE Mode Only) Figure 5. OE Disable T iming (OE Mode Only)
4
1
3
20.1µF
Power
Supply
OE/ST Function
Test
Point
15pF
(including probe
and fixture
capacitance)
Vdd Vout
Vdd
1k
80% Vdd
High Pulse
(TH)
50%
20% Vdd
Period
tftr
Low Pulse
(TL)
90% Vdd, 2.5/2,8/3.3V devices
95% Vdd, 1.8V devices Vdd Pin 4 Voltage
CLK Output
T_start
T_start: Time to start from power-off
NO Glitch first cycle
50% Vdd
Vdd ST Voltage
CLK Output
T_resume
T_resume: Time to resume from ST
50% Vdd
Vdd OE Voltage
CLK Output
T_OE
T_OE: Time to re-enable the clock output
50% Vdd
Vdd OE Voltage
CLK Output
T_OE: Time to put the output drive in High Z mode
HZ
T_OE
```

### Page 4

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 4 of 11 www.sitime.com
Performance Plots
Figure 7. IDD vs Frequency Figure 8. RMS Period Jitter vs Freque ncy
Figure 9. RMS Phase Jitter vs Frequency
(12 kHz to 20 MHz Integration Bandwidth)
Figure 10. RMS Phase Jitter vs Frequency
(900 kHz to 20 MHz Integration Bandwidth)
Figure 11. Duty Cycle vs Frequency Figure 12. Rise Time vs Tempe rature, 20 MHz Output
Note:
7. All plots are measured with 15 pF load at room temperature, unless otherwise stated.
3.0
3.2
3.4
3.6
3.8
4.0
4.2
4.4
4.6
4.8
5.0
0 1 02 03 04 05 06 07 08 0
1.8 2.5 2.8 3 3.3
Frequency (MHz)
IDD (mA)
Frequency (MHz)
RMS period jitter (ps)
0.0
0.5
1.0
1.5
2.0
2.5
3.0
3.5
4.0
0 1 02 03 04 05 06 07 08 0
1.8 V 2.5 V 2.8 V 3.0 V 3.3 V
Frequency (MHz)
IPJ (ps)
1.0
1.2
1.4
1.6
1.8
2.0
10 20 30 40 50 60 70 80
1.8 V 2.5 V 2.8 V 3.0 V 3.3 V
Frequency (MHz)
IPJ (ps)
0.4
0.5
0.6
0.7
0.8
0.9
10 20 30 40 50 60 70 80
1.8 V 2.5 V 2.8 V 3.0 V 3.3 V
45
46
47
48
49
50
51
52
53
54
55
0 1 02 03 04 05 06 07 08 0
1.8 V 2.5 V 2.8 V 3.0 V 3.3 V
Frequency (MHz)
Duty Cycle (%)
1.0
Temperature (°C)
Rise Time (ns)
0.0
0.5
1.5
2.0
2.5
-40 -15 10 35 60 85
1.8 V 2.5 V 2.8 V 3.0 V 3.3 V
```

### Page 5

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 5 of 11 www.sitime.com
Programmable Drive Strength
The SiT1602 includes a programmable drive strength feature
to provide a simple, flexible tool to optimize the clock rise/f all
time for specific applications. Benefits from the programmable
drive strength feature are:
• Improves system radiated electromagnetic interference
(EMI) by slowing down the clock rise/fall time
• Improves the downstream clock receiver’s (RX) jitter by de-
creasing (speeding up) the clock rise/fall time.
• Ability to drive large capacitive loads while maintaining full
swing with sharp edge rates.
For more detailed information about rise/fall time control and
drive strength selection, see the SiTime Applications Note
section; http://www.sitime.com/support/application-notes.
EMI Reduction by Slowing Rise/Fall Time
Figure 13 shows the harmonic power reduction as the rise/fall
times are increased (slowed down). The rise/fall times are
expressed as a ratio of the clock period. For the ratio of 0.05,
the signal is very close to a square wave. For the ratio of 0.45,
the rise/fall times are very close to near-triangular waveform.
These results, for example, show that the 11th clock harmonic
can be reduced by 35 dB if the rise/fall edge is increased from
5% of the period to 45% of the period.
Figure 13. Harmonic EMI reduction as a Function of
Slower Rise/Fall Time
Jitter Reduction with Faster Rise/Fall Time
Power supply noise can be a source of jitter for the
downstream chipset. One way to reduce this jitter is to
increase rise/fall time (edge rate) of the input clock. Some
chipsets would require faster rise/fall time in order to reduce
their sensitivity to this type of jitter. The SiT1602 provides up
to 3 additional high drive strength settings for very fast rise/fall
time. Refer to the Rise/Fall Time Tables to determine the
proper drive strength.
High Output Load Capability
The rise/fall time of the input clock varies as a function of t he
actual capacitive load the clo ck drives. At any given drive
strength, the rise/fall time becomes slower as the output load
increases. As an example, for a 3.3V SiT1602 device with
default drive strength setting, the typical rise/fall time is 1ns for
15 pF output load. The typical rise/fall time slows down to
2.6ns when the output load increases to 45 pF. One can
choose to speed up the rise/fall time to 1.68ns by then
increasing the drive strength setting on the SiT1602.
The SiT1602 can support up to 60 pF or higher in maximum
capacitive loads with up to 3 additional drive strength settings.
Refer to the Rise/Tall Time Tables to determine the proper
drive strength for the desired combination of output load vs.
rise/fall time
SiT1602 Drive Strength Selection
Tables 1 through 5 define the rise/fall time for a given capac-
itive load and supply voltage.
1. Select the table that matches the SiT1602 nominal supply
voltage (1.8V, 2.5V, 2.8V, 3.0V, 3.3V).
2. Select the capacitive load column that matches the appli-
cation requirement (5 pF to 60 pF)
3. Under the capacitive load column, select the desired
rise/fall times.
4. The left-most column represents the part number code for
the corresponding drive strength.
5. Add the drive strength code to the part number for ordering
purposes.
Calculating Maximum Frequency
Based on the rise and fall time data given in Tables 1 through
4, the maximum frequency the oscillator can operate with
guaranteed full swing of the output voltage over temperature
as follows:
Where Trf_20/80 is the typical rise/fall time at 20% to 80%
Vdd
Example 1

Calculate fMAX for the following condition:
• Vdd = 1.8V (Table 1)
• Capacitive Load: 30 pF
• Desired Tr/f time = 3 ns (rise/fall time part number code = E)
Part number for the above example:
SiT1602AIE12-18E-66.666660
Drive strength code is inserted here. Default setting is “-”

1 3579 1 1-80
-70
-60
-50
-40
-30
-20
-10
0
10
Harmonic number
Harmonic amplitude (dB)
trise=0.05
trise=0.1
trise=0.15
trise=0.2
trise=0.25
trise=0.3
trise=0.35
trise=0.4
trise=0.45 =
1
5 x Trf_20/80
Max Frequency
```

### Page 6

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 6 of 11 www.sitime.com
Rise/Fall Time (20% to 80%) vs CLOAD Tables
Table 1. Vdd = 1.8V Rise/Fall Times for Specific CLOAD Table 2. Vdd = 2.5V Rise/Fall Times for Specific CLOAD
Table 3. Vdd = 2.8V Rise/Fall Times for Specific CLOAD Table 4. Vdd = 3.0V Rise/Fall Times for Specific CLOAD
Table 5. Vdd = 3.3V Rise/Fall Times for Specific CLOAD
Drive Strength \ CLOAD 5 pF 15 pF 30 pF 45 pF 60 pF
L 6.16 11.61 22.00 31.27 39.91
A 3.19 6.35 11.00 16.01 21.52
R 2.11 4.31 7.65 10.77 14.47
B 1.65 3.23 5.79 8.18 11.08
T 0.93 1.91 3.32 4.66 6.48
E 0.78 1.66 2.94 4.09 5.74
U 0.70 1.48 2.64 3.68 5.09
F or "‐": default 0.65 1.30 2.40 3.35 4.56
Rise/Fall Time Typ (ns)
Drive Strength \ CLOAD 5 pF 15 pF 30 pF 45 pF 60 pF
L 4.13 8.25 12.82 21.45 27.79
A 2.11 4.27 7.64 11.20 14.49
R 1.45 2.81 5.16 7.65 9.88
B 1.09 2.20 3.88 5.86 7.57
T 0.62 1.28 2.27 3.51 4.45
E or "‐": default 0.54 1.00 2.01 3.10 4.01
U 0.43 0.96 1.81 2.79 3.65
F 0.34 0.88 1.64 2.54 3.32
Rise/Fall Time Typ (ns)
Drive Strength \ CLOAD 5 pF 15 pF 30 pF 45 pF 60 pF
L 3.77 7.54 12.28 19.57 25.27
A 1.94 3.90 7.03 10.24 13.34
R 1.29 2.57 4.72 7.01 9.06
B 0.97 2.00 3.54 5.43 6.93
T 0.55 1.12 2.08 3.22 4.08
E or "‐": default 0.44 1.00 1.83 2.82 3.67
U 0.34 0.88 1.64 2.52 3.30
F 0.29 0.81 1.48 2.29 2.99
Rise/Fall Time Typ (ns)
Drive Strength \ CLOAD 5 pF 15 pF 30 pF 45 pF 60 pF
L 3.60 7.21 11.97 18.74 24.30
A 1.84 3.71 6.72 9.86 12.68
R 1.22 2.46 4.54 6.76 8.62
B 0.89 1.92 3.39 5.20 6.64
T or "‐": default 0.51 1.00 1.97 3.07 3.90
E 0.38 0.92 1.72 2.71 3.51
U 0.30 0.83 1.55 2.40 3.13
F 0.27 0.76 1.39 2.16 2.85
Rise/Fall Time Typ (ns)
Drive Strength \ CLOAD 5 pF 15 pF 30 pF 45 pF 60 pF
L 3.39 6.88 11.63 17.56 23.59
A 1.74 3.50 6.38 8.98 12.19
R 1.16 2.33 4.29 6.04 8.34
B 0.81 1.82 3.22 4.52 6.33
T or "‐": default 0.46 1.00 1.86 2.60 3.84
E 0.33 0.87 1.64 2.30 3.35
U 0.28 0.79 1.46 2.05 2.93
F 0.25 0.72 1.31 1.83 2.61
Rise/Fall Time Typ (ns)
```

### Page 7

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 7 of 11 www.sitime.com
Instant Samples with Time Machine and
Field Programmable Oscillators
SiTime supports a field programmable version of the SiT1602
low power oscillator for fast prototyping and real time custom-
ization of features. The field programmable devices ( F P
devices) are available for all five standard SiT1602 package
sizes and can be configured to one’s exact specification using
the Time Machine II , an USB powered MEMS oscillator
programmer.
Customizable Features of the SiT1602 FP Devices Include
• 51 standard frequencies between 3.75 MHz and 77.76MHz
(Refer to the frequency list page 10)
• Three frequency stability options, ±20 PPM, ±25 PPM, ±50
PPM
• Two operating temperatures, -20 to 70°C or -40 to 85°C
• Five supply voltage options, 1 .8V, 2.5V, 2.8V, 3.0V, 3.3V
and 2.25 to 3.65V continuous
• Output drive strength
For more information regarding SiTime’s field programmable
solutions, visit http://www.sitime.com/time-machine a n d
http://www.sitime.com/fp-devices.
SiT1602 is typically factory-programmed per customer
ordering codes for volume delivery.
```

### Page 8

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 8 of 11 www.sitime.com
Notes:
8. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location of the device.
9. A capacitor of value 0.1 µF between Vdd and GND is required.
Dimensions and Patterns
Package Size – Dimensions (Unit: mm)[8] Recommended Land Pattern (Unit: mm)[9]
2.0 x 1.6 x 0.75 mm
2.5 x 2.0 x 0.75 mm
3.2 x 2.5 x 0.75 mm
5.0 x 3.2 x 0.75 mm
YXXXX
#3#4
#2#1
2.0±0.05
1.6±0.05
0.65
#3 #4
#2 #1
0.68
0.93
0.75±0.05
0.48
1.5
0.8
1.2
0.9
2.5 ± 0.05
2.0 ± 0.05
1.1
1.00
0.75
0.5
0.75 ± 0.05
YXXXX
#1#2
#4#3
#2#1
#3#4
1.9
1.1
1.0
1.5
3.2 ± 0.05
2.5 ± 0.05
2.1
0.9
0.7
0.9
0.75 ± 0.05
#1#2
#4#3
#2#1
#3#4
YXXXX
2.2
1.9
1.4
1.2
5.0 ± 0.05
3.2 ± 0.05
2.39
0.8
1.15
1.1
0.75 ± 0.05
#1#2
#4#3
#2#1
#3#4
YXXXX
2.54
1.5
1.6
2.2
```

### Page 9

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 9 of 11 www.sitime.com
Notes:
10. Top marking: Y denotes manufacturing origin and XXXX denotes manufacturing lot number. The value of “Y” will depend on the assembly location of the device.
11. A capacitor of value 0.1 µF between Vdd and GND is required.
Dimensions and Patterns
Package Size – Dimensions (Unit: mm)[10] Recommended Land Pattern (Unit: mm)[11]
7.0 x 5.0 x 0.90 mm
5.0 ± 0.05
1.4
1.1
5.087.0 ± 0.05
2.6
0.90 ± 0.10
YXXXX
5.08
3.81
2.2
2.0
```

### Page 10

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiT1602
Low Power, Standard Frequency Oscillator
Rev. 1.2 Page 10 of 11 www.sitime.com
Ordering Information
The Part No. Guide is for reference only. To customize and buil d an exact part number, use the SiTime Part Number
Generator.
Supported Frequencies[12]
Note:
 12. Contact SiTime for frequencies that are not listed in the above table.
Note:
13. For “–”, contact SiTime for availability.
3.57 MHz 4 MHz 4.096 MHz 6 MHz 7.3728 MHz 8.192 MHz 10 MHz 12 MHz 14 MH z
18.432 MHz 19.2 MHz 20 MHz 24 MHz 24.576 MHz 25 MHz 25.000625 MHz 26 M Hz 27 MHz
28.6363 MHz 30 MHz 31.25 MHz 32.768 MHz 33 MHz 33.3 MHz 33.33 MHz 33.3 33 MHz 33.3333 MHz
33.33333 MHz 37.5 MHz 38 MHz 38.4 MHz 40 MHz 40.5 MHz 48 MHz 50 MHz 54 MHz
60 MHz 62.5 MHz 65 MHz 66 MHz 66.6 MHz 66.66 MHz 66.666 MHz 66.6666 MHz 66.66666 MHz
72 MHz 74.175824 MHz 74.176 MHz 74.25 MHz 75 MHz 77.76 MHz
Ordering Codes for Supported Tape & Reel Packing Method[13]
Device Size 8 mm T&R (3ku) 8 mm T&R (1ku) 12 mm T&R (3ku) 12 mm T&R (1ku) 16 mm T&R (3ku) 16 mm T&R (1ku)
2 . 0 x 1 . 6 m m D E––––
2 . 5 x 2 . 0 m m D E––––
3 . 2 x 2 . 5 m m D E––––
5.0 x 3.2 mm – – T Y – –
7 . 0 x 5 . 0 m m ––––TY
Frequency
Refer to frequency list below
Part Family
“SiT1602”
Revision Letter
“A” is the revision
Temperature Range
“I” Industrial, -40 to 85ºC
Supply Voltage
“18” for 1.8V ±10%
“25” for 2.5V ±10%
“28” for 2.8V ±10%
“33” for 3.3V ±10%
Packaging
Blank for Bulk
Feature Pin
“E” for Output Enable
“S” for Standby
“C” Commercial, -20 to 70ºC
Frequency Stability
“1” for ±20 PPM
“2” for ±25 PPM
Package Size
“1” 2.5 x 2.0 mm
“2” 3.2 x 2.5 mm
“3” 5.0 x 3.2 mm
“T”: 12/16 mm Tape & Reel, 3ku reel
“Y”: 12/16 mm Tape & Reel, 1ku reel
“8” 7.0 x 5.0 mm
SiT1602AC -12-18E -66. 666660T
“3” for ±50 PPM
“7” 2.0 x 1.6 mm
“30” for 3.0V ±10%
“D”: 8 mm Tape & Reel, 3ku reel
“E”: 8 mm Tape & Reel, 1ku reel
“XX” for 2.25V to 3.63V
Output Drive Strength
“–” Default (datasheet limits)
See Tables 1 to 5 for rise/fall
times
“L”
“A”
“R”
“B”
“T”
“E”
“U”
“F”
```

### Page 11

```text
Rev. 1.2 Page 11 of 11 www.sitime.com
© SiTime Corporation 2015. The information contained herein is subject to change at any time without notice. SiTime assumes no responsibility or liability for any loss, damage or defect of a
Product which is caused in whole or in part by (i) use of any c ircuitry other than circuitry embodied in a SiTime product, (ii) misuse or abuse including static discharge, neglect or accident, (iii)
unauthorized modification or repairs which have been soldered o r altered during assembly and are not capable of being tested b y SiTime under its normal test conditions, or (iv) improper
installation, storage, handling, warehousing or transportation, or (v) being subjected to unusual physical, thermal, or electrical stress.
Disclaimer: SiTime makes no warranty of any kind, express or implied, wit h regard to this material, and specifically disclaims any and a ll express or implied warranties, either in fact or by
operation of law, statutory or otherwise, including the implied warranties of merchantability and fitness for use or a particular purpose, and any implied warranty arising from course of dealing or
usage of trade, as well as any common-law duties relating to accuracy or lack of negligence, with respect to this material, any SiTime product and any product documentation. Products sold by
SiTime are not suitable or intended to be used in a life support application or component, to operate nuclear facilities, or in other mission critical applications where human life may be involved
or at stake. All sales are made conditioned upon compliance with the critical uses policy set forth below.
CRITICAL USE EXCLUSION POLICY
BUYER AGREES NOT TO USE SITIME'S PRODUCTS FOR ANY APPLICATION OR IN ANY COMPONENTS USED IN LIFE SUPPORT DEVICES OR TO OPERATE NUCLEAR FACILITIES
OR FOR USE IN OTHER MISSION-CRITICAL APPLICATIONS OR COMPONENTS WHERE HUMAN LIFE OR PROPERTY MAY BE AT STAKE.
SiTime owns all rights, title and interest to the intellectual property related to SiTime's products, including any software, firmware, copyright, patent, or trademark. The sale of SiTime p roducts
does not convey or imply any license under patent or other rights. SiTime retains the copyright and trademark rights in all documents, catalogs and plans supplied pursuant to or ancillary to the
sale of products or services by SiTime. Unless otherwise agreed to in writing by SiTime, any reproduction, modification, translation, compilation, or representation of this material shall be strictly
prohibited.
The Smart Timing ChoiceThe Smart Timing Choice
Low Power, Standard Frequency Oscillator
SiT1602
Additional Information
Document Description Download Link
Time Machine II MEMS oscillator programmer http://www.sitime.com/support/time-machine-oscillator-programmer
Field Programmable
Oscillators
Devices that can be programmable in the field by
Time Machine II
http://www.sitime.com/products/field-programmable-oscillators
Manufacturing Notes Tape & Reel dimension, reflow profile and other manufacturing
related info
http://www.sitime.com/component/docman/doc_download/85-manu
facturing-notes-for-sitime-oscillators
Qualification Reports RoHS report, reliability reports, composition reports http://www.sitime.com/support/quality-and-reliability
Performance Reports Additional performance data such as phase noise, current
consumption and jitter for selected frequencies
http://www.sitime.com/support/performance-measurement-report
Termination Techniques Termination design recommendations http://www.sitime.com/support/application-notes
Layout Techniques Layout recommendations http://www.sitime.com/support/application-notes
Revision History
Version Release Date Change Summary
1.0 2/8/13 Preliminary Information
1.1 7/24/13 • Added programmable drive strength
• Added the Time Machine and FP device info
• Added performance plots
• Removed all footnotes related to softedge
1.2 3/26/15 • Added 20 MHz to frequency selection
```

### Page 12

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiTime Corporation 990 Almanor Avenue, S unnyvale, CA 94085 (408) 328-4400 www.sitime.com
Supplemental Information
The Supplemental Information section is not part of the datasheet and is for informational purposes only.
```

### Page 13

```text
The Smart Timing ChoiceThe Smart Timing Choice
SiTime Corporation 990 Almanor Avenue, Sunnyvale, CA 94085 (408) 328-4400 www.sitime.com
Silicon MEMS Outperforms Quartz Rev. 1.1 Revised October 5, 2013
Silicon MEMS Outperforms Quartz
```

### Page 14

```text
The Smart Timing ChoiceThe Smart Timing Choice
Silicon MEMS Outperforms Quartz
Silicon MEMS Outperforms Quartz Rev. 1.1 www.sitime.com
Best Reliability
Silicon is inherently more reliable than quartz. Unlike quartz
suppliers, SiTime has in-house MEMS and analog CMOS
expertise, which allows SiTime to develop the most reliable
products. Figure 1 shows a comparison with quartz
technology.
Why is SiTime Best in Class:
• SiTime’s MEMS resonators are vacuum sealed using an
advanced EpiSeal™ process, which eliminates foreign par-
ticles and improves long term aging and reliability
• World-class MEMS and CMOS design expertise
Figure 1. Reliability Comparison
[1]
Best Aging
Unlike quartz, MEMS oscillators have excellent long term
aging performance which is why every new SiTime product
specifies 10-year aging. A comparison is shown in Figure 2.
Why is SiTime Best in Class:
• SiTime’s MEMS resonators are vacuum sealed using an
advanced EpiSeal process, which eliminates foreign parti-
cles and improves long term aging and reliability
• Inherently better immunity of electrostatically driven
MEMS resonator
Figure 2. Aging Comparison[2]
Best Electro Magnetic Susceptibility (EMS)
SiTime’s oscillators in plastic packages are up to 54 times
more immune to external electromagnetic fields than quartz
oscillators as shown in Figure 3.
Why is SiTime Best in Class:
• Internal differential architecture for best common mode
noise rejection
• Electrostatically driven MEMS resonator is more immune
to EMS
Figure 3. Electro Magnetic Susceptibility (EMS)[3]
Best Power Supply Noise Rejection
SiTime’s MEMS oscillators are more resilient against noise on
the power supply. A comparison is shown in Figure 4.
Why is SiTime Best in Class:
• On-chip regulators and internal differential architecture for
common mode noise rejection
• Best analog CMOS design expertise
Figure 4. Power Supply Noise Rejection[4]
Mean Time Between Failure (Million Hours)
14
16
28
38
500
0 200 400 600
Pericom
TXC
Epson
IDT (Fox)
SiTime
SiTime
20X Better
1.5
3.53.0
8.0
0
2
4
6
8
10
1-Year 10-Year
SiTime MEMS vs. Quartz Aging
SiTime MEMS Oscillator
 Quartz Oscillator
Aging (±PPM)
SiTime
2X Better
- 39 - 40 - 42 - 43 - 45
- 73
- 90
- 80
- 70
- 60
- 50
- 40
- 30
Kyocera Epson TXC CW SiLabs SiTime
SiTime vs Quartz
Electro Magnetic Susceptibility (EMS)
Average Spurs (dB)
SiTime
54X Better
0.0
1.0
2.0
3.0
4.0
5.0
10 100 1,000 10,000
Additive Integrated Phase Jitter per m
Vp-p
Injected Noise (ps/m
v)

Power Supply Noise Frequency (kHz)
Power Supply Noise Rejection
SiTIme NDK Epson Kyocera
SiTime
SiTime
3X Better
```

### Page 15

```text
The Smart Timing ChoiceThe Smart Timing Choice
Silicon MEMS Outperforms Quartz
Silicon MEMS Outperforms Quartz Rev. 1.1 www.sitime.com
Best Vibration Robustness
High-vibration environments are all around us. All electronics,
from handheld devices to enterprise servers and storage
systems are subject to vibration. Figure 5 shows a comparison
of vibration robustness.
Why is SiTime Best in Class:
• The moving mass of SiTime’s MEMS resonators is up to
3000 times smaller than quartz
• Center-anchored MEMS resonator is the most robust
design
Figure 5. Vibration Robustness
[5]
Best Shock Robustness
SiTime’s oscillators can withstand at least 50,000 g shock.
They all maintain their electrical performance in operation
during shock events. A comparison with quartz devices is
shown in Figure 6.
Why is SiTime Best in Class:
• The moving mass of SiTime’s MEMS resonators is up to
3000 times smaller than quartz
• Center-anchored MEMS resonator is the most robust
design
Figure 6. Shock Robustness[6]
Vibration Sensitivity (ppb/g)0.10
1.00
10.00
100.00
10 100 1000
Vibration Frequency (Hz)
Vibration Sensitivity vs. Frequency
SiTime TXC Epson Connor Winfield Kyocera SiLabs
SiTime
Up to 30x
Better
14.3
12.6
3.9
2.9 2.5
0.6
0
2
4
6
8
10
12
14
16
Kyocera Epson TXC CW SiLab s SiTime
Differential XO Shock Robustness - 500 g
SiTime
Up to 25x
Better
Peak Frequency Deviation (PPM)
Notes:
1. Data Source: Reliability documents of named companies.
2. Data source: SiTime and quartz oscillator devices datasheets.
3. Test conditions for Electro Magnetic Susceptibility (EMS):
• According to IEC EN61000-4.3 (Electromagnetic compatibility standard)
• Field strength: 3V/m
• Radiated signal modulation: AM 1 kHz at 80% depth
• Carrier frequency scan: 80 MHz – 1 GHz in 1% steps
• Antenna polarization: Vertical
• DUT position: Center aligned to antenna
Devices used in this test:
SiTime, SiT9120AC-1D2-33E156.250000 - MEMS based - 156.25 MHz
Epson, EG-2102CA 156.2500M-PHPAL3 - SAW based - 156.25 MHz
TXC, BB-156.250MBE-T - 3rd Overtone quartz based - 156.25 MHz
Kyocera, KC7050T156.250P30E00 - SAW based - 156.25 MHz
Connor Winfield (CW), P123-156.25M - 3rd overtone quartz based - 156.25 MHz
SiLabs, Si590AB-BDG - 3rd overtone quartz based - 156.25 MHz
4. 50 mV pk-pk Sinusoidal voltage.
Devices used in this test:
SiTime, SiT8208AI-33-33E-25.000000, MEMS based - 25 MHz
NDK, NZ2523SB-25.6M - quartz based - 25.6 MHz
Kyocera, KC2016B25M0C1GE00 - quartz based - 25 MHz
Epson, SG-310SCF-25M0-MB3 - quartz based - 25 MHz
5.
Devices used in this test: same as EMS test stated in Note 3.
6. Test conditions for shock test:
• MIL-STD-883F Method 2002
• Condition A: half sine wave shock pulse, 500-g, 1ms
• Continuous frequency measurement in 100 μs gate time for 10 seconds
Devices used in this test: same as EMS test stated in Note 3
7. Additional data, including setup and detailed results, is available upon request to qualified customers. Please contact productsupport@sitime.com.
```

### Page 16

```text
The Smart Timing ChoiceThe Smart Timing Choice
Document Feedback Form
Feedback Form Rev. 1.0 www.sitime.com
SiTime values your input in improving our documentation. Click here for our online feedback form or fill out and email the form
below to productsupport@sitime.com.
1. Does the Electrical Characteristics table provide complete information? Yes No
If No, what parameters are missing?
_________________________________________________________________________________________________
2. Is the organization of this document easy to follow? Yes No
If “No,” please suggest improvements that we can make:
_________________________________________________________________________________________________
3. Is there any application specific information that you would like to see in this document? (Check all that apply)
EMI Termination recommendations Sho ck and vibration performance Other
If “Other,” please specify:
_________________________________________________________________________________________________
4. Are there any errors in this document? Yes No
If “Yes”, please specify (what and where):
_________________________________________________________________________________________________
5. Do you have additional recommendations for this document?
_________________________________________________________________________________________________
Name ________________________________________________________________________________
Title ________________________________________________________________________________
Company _________________________________________________________________________________________
Address _________________________________________________________________________________________
City / State or Province / Postal Code / Country ___________________________________________________________
Telephone __________________________________
Application ________________________________________________________________________________________
Would you like a reply? Yes No
Thank you for your feedback. Please click the email icon in your Adobe Reader tool bar and send to productsupport@sitime.com
.
Or you may use our online feedback form.
```
