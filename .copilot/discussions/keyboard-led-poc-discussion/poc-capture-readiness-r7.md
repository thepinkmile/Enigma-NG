# Keyboard and LED PoC - Capture Readiness, Round 7

**Author:** Morgan, Senior Electronics Engineer  
**Date:** 2026-12-01  
**Status:** Proposal data package; capture/layout not authorized  
**Scope:** Full current plan: nets, options, circuits, probes, pin budgets, parts, layout inputs and gates.

> PROPOSAL ONLY. Complete, standalone successor to `poc-capture-readiness-r6.md`, which stays
> unchanged as the record. Where r6 and r7 differ, r7 applies. Read with `options-analysis-r3.md`
> (families K1-K6, regions R-A/R-B/R-C, colour model C1-C4) and `clarifications-r7.md`. No FPGA
> pin number, production RefDes, schematic, PCB, BOM or production change is assigned here. Module
> contact numbers appear only where quoted from module R2 or R3.

Evidence: [O] owner Entries 1-22; [D] local design/library/non-MAX10 datasheet; [M] local MAX10
markdown `.copilot/discussions/max-10-fpga-details/10M04SCE144I7G-datasheet.md`; [C] calculation
with stated inputs; [P] proposal; [G] general knowledge, not from a local datasheet; [U]
unverified. G1 = concept; G2 = before capture; G3 = during layout; G4 = measured on the PoC.
Requirement, option and probe IDs are documentation identifiers, not RefDes. "Module" means the
MAX10 Encoder_Module (Entry 15). The PoC carries two identical modules: the USM module (site U)
and the HID module (site H). "Module R2" means
`.copilot/discussions/max10-encoder-module-discussion/module-pinout-proposal-r2.md` (path only).
Its Entry 21 update is accepted. r6 and r7 cite it as "module R2 (Entry 21 update)" with section
numbers: Section 16 (stack and clearance), Section 18 (mating and footprint angles), Section 20
(carrier rules CR-n) and Section 21 (PoC fit). "Module R3" means `module-pinout-proposal-r3.md` in
the same folder (accepted; its Sections 16-21 carry the R2 Entry 21 content). "Module R4" means
module Round 4, in preparation in the module folder; it applies Entry 22 items M3-1 to M3-4 and is
cited here by item only. r7 does not read or edit module files beyond R3.

**Working stance (Entry 19 general feedback):** this is a PoC test board. GRS, DR and DEC rules are
quoted as context, not as constraints; where a test needs something different, r7 says so and
recommends it. Squad decides everything it can research or calculate. Only one item needs the
owner (`clarifications-r7.md`: R7-1, the specific KO-CAP part), with a default that is used until
he names it. One owner action remains (OA-1, the caliper check, now provisional against the
owner's Cherry drawing); it is not a question. "Part chosen after test" marks parts the owner
sources once the tests show what will be built; their footprints are kept generic and flexible.

## Entry 22 applied

Location prefixes as below; CL7 = `clarifications-r7.md`; "E22" = `owner-input-log.md` Entry 22,
cited as OIL:line. "Module R4 Item M3-n" = the Entry 22 answer to module `open-questions-r3.md`
item M3-n as applied in module Round 4.

| Item | What changed in r7 | r7 section |
| :--- | :--- | :--- |
| E22 R6-1 (OIL:846, polymer tantalum) | The owner means a tantalum polymer, KEMET KO-CAP T520/T530. Facts given: construction, honest classification (a solid-electrolyte capacitor by name and standard, with no liquid electrolyte), which repo objections apply, remaining cautions. T520 preferred for a damper. ESR cannot replace the series resistor; position B keeps its series R, set to about 0.12 ohm minus the capacitor ESR [C]. Target spec given. Default: position B FITTED with the owner-named KO-CAP once named (owner M-4), DNF until then. Production use stays CD-18 | R3, R5.6, R7.2, R8.2, R9; CL7 R7-1 |
| E22 R6-2 (OIL:847) | CLOSED, APPROVED: `USB3076-30-A` (GCT). Owner supplier PNs DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB `C6007475` recorded in the PoC parts table (proposal only; production BOM untouched) | R5.7, R7.1, R7.2, R9 |
| E22 OA-1 (OIL:848, switch drawing) | The owner's `cherry-mx-exact-dimensions-with-smd.webp` (Cherry MX1A-xxNA / MX1A-xxNB, Sheet 2 of 2, Rev. 00) is transcribed. Yes, it is useful as an initial document. SMD-LED centre 5.05 +/-0.1 mm south of the switch centre, LED body 1.6 x 1.7 max, 0.6 max tall, 14 x 14 keep-out. Key-site geometry updated, "provisional, caliper check OA-1". OA-1 M1 position, M3 and M4 are provisionally answered; M1 cut-out edges, M2, the MX2A check and M5 still need calipers | R5.4, R5.5; CL7 Section 2 |
| E22 M3-1 (OIL:849, 878) | Guide posts on module J1/J4 only (module R3 Section 17; module R4 Item M3-1). Carrier: GP `QTS-025-01-L-D-A-GP-K-TR` on J1/J4, non-GP candidate `QTS-025-01-L-D-A-K-TR` on J2/J3 per module R4 Item M3-1. Carrier-side mitigation added: one locked footprint group from a single module origin, one drill program, dry-fit first article, Samtec mating confirmation at order | R7.2, R8.3 |
| E22 M3-2 (OIL:850, 853) | TDO 22 ohm series fitted at each module's own TDO pin per module R4 Item M3-2 (module R4 recommends `ERJ-2RKF22R0X`, with the owner's `ERA-2AKD220X` as the 0402 fallback; supplier PNs are module `open-questions-r4.md` Item O4-1). Answer: source-series damping belongs at the driving TDO pin, so each module damps its own hop; the carrier adds nothing. `ERA-2AKD220X` is a valid 0402 22 ohm code [D] | R2.2, R5.11 |
| E22 M3-3 (OIL:851) | Module TCK RC 68 ohm + 100 pF fitted on both modules per module R4 Item M3-3 (candidate `ERJ-2RKF68R0X`, owner approved if better). Answer: the pin never exceeds 3.3 V with either value, so there is no longevity difference; 68 ohm is closer to the line impedance [C] | R2.2, R5.11 |
| E22 M3-4 (OIL:852) | Module 10 kohm configuration pull-ups agreed. No configuration contacts (module Round 3) stays; nothing on the carrier | R2.2 |
| E22 ferrite (OIL:854) | Module VCCA ferrite fitted with a parallel 0 ohm bypass position and rework clearance (module R3 Section 10.2, module R4). No carrier change | R11.1 |
| E22 approval (OIL:860) | Applied. Outstanding list before TEMPEST: CL7 Section 3 | CL7; R9.2; R12 |

## Entry 20 and Entry 21 applied (carried from r6)

Location prefixes: R = this document; CL6 = `clarifications-r6.md` (not the K6 drive family); K1.n = section K1.n of
`clarifications-r5.md` (Round 5 fact answers, still valid unless changed here); C =
`options-analysis-r3.md`. "E19", "E20" and "E21" = `owner-input-log.md` Entries 19, 20 and 21;
in E19, "#n" = Part 1, "Item n" = Part 2, "M-n" = Part 3. Where a row below is superseded by
Entry 22, the r7 wording is in the section named and in the table above.

| Item | What changed in r6 | r6 section |
| :--- | :--- | :--- |
| E20 Item 45, R5-2 (programmer USB) | Micro-B (Micro-USB) USB 2.0 device receptacle for the FT232H. The r5 Type-C configuration-channel nets, their two pull-down resistors, their test points and BOM row are removed. A-to-A fact stated once. Candidate `USB3076-30-A` (GCT) on the stock KiCad footprint `USB_Micro-B_GCT_USB3076-30-A`: a new MPN, approved by the owner in E22 (R6-2 closed) | R2.2, R4.1, R5.7, R7.2; CL6 R6-2 |
| E20 Items 37, 42 (pull options) | Every module user I/O net the carrier brings out, on both modules, gets a pull-select header (Item 37: pulls are carrier-defined). 95 headers: 91 standard 1x3 (10 kohm up / centre / 1 kohm down) plus 4 DEV-strap variants (330 ohm); 186 resistors; about 6.7k mm^2 (4.9k mm^2 compact); 16 nets excluded with reasons; module NC pins get none; default no shunt (`DEV_OE` straps 1-2, R5.8). Item 42 fact: the "no external pulls" rule is exactly what the PoC tests | R2.1, R3, R4.2, R4.3, R8.2 |
| E20 tantalum note, R5-3 (damping leg) | No electrolytic capacitor of any kind. All-ceramic R-C damping leg at the entry hub: 8 x 47 uF X7R 2220 `CGA9N1X7R1V476M230KC` (existing MPN) plus a 0.12 ohm 2512 series resistor (part chosen after test). Simulated hot-plug peak 5.0-5.9 V against 7.9-9.3 V without the leg [C]. A polymer-tantalum 7343 position is kept for an A/B capture; the rule question R6-1 is answered in E22 (r7 R5.6: fitted once the owner names the KO-CAP part) | R3, R5.6, R7.2, R8.2; CL6 R6-1 |
| E20 R5-1 (switch) | Key site = standard MX with RGB-variant (LED cut-out) dimensions and the Kailh hot-swap socket. The owner's caliper check of the MX2A is owner action OA-1, not a question (r7: provisionally answered by the E22 Cherry drawing) | R5.4, R5.5, R12 |
| E20 M-6 (TCK termination) | JTAG termination split for the r5 star. TCK (owner's XJTAG method): 0 ohm `ERJ-2GE0R00X` in the 2 TCK branch positions and the module 68 ohm + 100 pF RC fitted on both modules (module R3 fits the RC; values per module R4 Item M3-3). TMS: 33 ohm `ERJ-2RKF33R0X` source series in the 2 TMS branch positions, always. A/B alternative: TCK branches 33 ohm with the module RC removed on both modules. Never 33 ohm + RC on TCK; never 0 ohm on TMS (first peak about 4.6-5.1 V against the 4.12 V DC maximum) [C]. Fact: the RC absorbs the reflection (clean edges, no double clocking); it neither speeds edges nor removes lag | R2.2, R3, R5.11, R8.3 |
| E20 nCONFIG (with nSTATUS, CONF_DONE) | No configuration contacts (module Round 3): the three pins leave J1 and are pulled on the module. The PoC has nothing to wire or strap for them: no carrier net, strap or test point | R2.2, R8.3 |
| E20 M-17 (datasheet) | Done: Sam's gap-fill of the local MAX10 markdown is accepted (M-17); no PoC circuit change | - |
| E20 approval | Applied. The complete list of remaining open items at r6 was CL6 Section 1 (R6-1, R6-2), plus owner action OA-1 (CL6 Section 2); r7 list: CL7 Section 3 | CL6; R9.2; R12 |
| Module R2 CR-8, CR-9 (follows Item 37) | `DEV_OE` and `DEV_CLRn` are exposed module contacts: DEV strap headers on both modules (330 ohm variant). Both are dedicated at the PoC baseline (E19 M-13), so the default fit is `DEV_OE` 1-2 (3V3, outputs enabled) and `DEV_CLRn` no shunt (module pull-up, running). The r5 "conditional" wording is removed | R2.3, R2.5, R3, R5.8 |
| Module R2 (Entry 21 update) Section 21 (r5 R6.3 fit sentence) | Fit per connector: J3 down Input 27; J4 left Input 25; J2 up Output 10 + clock option 1 + Input 12; J1 right ID0-ID2 3 + Input 10 + 4 spare. Clock option on J2 CLK0/CLK1 (positions 20-21), not J3. 2 spare is the PoC baseline because `DEV_CLRn` and `DEV_OE` are dedicated (E19 M-13) | R6.1, R6.3 |
| E21 (module orientation) | Module mounted FPGA-up with the Samtec QSS sockets on module L4, so the owner's page 4 is the carrier view. On the PoC, page 1 turned 90 deg clockwise: J1 right (power and JTAG), J2 up (Output-facing), J3 down (Input-facing), J4 left (Input overflow); pin-1 dot top-right. This swaps J2 and J3 against the pre-Entry 21 module R2 Section 21 text | R4.3, R6.1, R8.3 |
| Module R2 (Entry 21 update) Sections 16, 18 (mechanics) | 5.00 mm mated stack and 5.00 mm corner standoffs. Carrier parts under the module outline 4.4 mm tall or less: no jumpered pin headers under the module and nothing under the connector bodies (CR-13); all pull-select and strap headers sit outside the outline. Carrier QTS footprint angles: J1 and J4 at 0 deg, J2 and J3 at 270 deg, never turned 180 deg. Guide posts on J1 and J4 (J2/J3: non-GP candidate per module R4 Item M3-1, E22). Module L1 test pads stay reachable with the module fitted | R4.3, R8.2, R8.3 |

Everything else is carried from r5 unchanged, including the r5 changes since r4 (listed in
`poc-capture-readiness-r5.md`, "What changed since r4"). TEMPEST T-1 to T-9 stay deferred by the
owner (E19); no PoC change.

## 1. Requirement traceability

The owner log controls. Entries 1-19 are kept only where Entries 20, 21 and 22 did not change them.

| Entry | Working requirement ID | Requirement / disposition | Home |
| :--- | :--- | :--- | :--- |
| 1/20/22 | POC-MECH | South key LED; key site = standard MX with RGB-variant (LED cut-out) dimensions + repo `PG151101S11` Kailh hot-swap socket (E20); geometry provisional from the owner's Cherry MX1A drawing (E22), caliper check OA-1 | R5.5; R12 |
| 1 | POC-FIXTURE | Cypher JTAG bridge on a Micro-B port (E20), banana input, two 6-bit bar displays (E19), entry bank copy plus ceramic damping leg (E20) | R2, R5 |
| 2 | POC-MEASURE | Worst-case light-path capability; dim-but-legible default; intentional dimmer off allowed | R3, R4 |
| 3 | POC-OPTIONS | MAX10 `10M04SCE144I7G` on the Encoder_Module, numpad-sized regions, local LED-rail option, GRS stackup as baseline | R5-R8 |
| 3/4/5 | POC-SUPPLY | Bench banana 5 V nominal; stable local `3V3_ENIG`; USB does not power the board | R2.2 |
| 4 | POC-THEME | Four RGB triplets C1-C4; per-key pair selection; Output now shows all four (E19 Item 35) | R2.3, R5.1 |
| 4/5 | POC-RETURNS | Space/Enter to the USM (R-A only, E19 Item 34); Output case chosen by HID firmware (`OUT_SHIFT_N`) | R2.3, R2.5 |
| 5 | POC-TAPS | Two TAPs: USM module, then HID module | R2.2 |
| 6 | POC-MUX | K1 reference: explicit pair muxes and separate LED drive | R2.4 |
| 7/8 | POC-ALPHABET | Base64 symbols `+` and `/`; correction deferred to close-out | R11 |
| 9 | POC-POLARITY | Active-low for PoC-test user I/O only (Entry 17 item 3); internal weak pull-up plus per-pin bias header | R2, R4.3 |
| 9 | POC-PARTITION | O top-left, I bottom-left, U right, P/J far right, H on the O/I boundary (accepted, Entry 15) | R8 |
| 9 | POC-LOCAL | No selected-bus or driver-loop sharing between I and O; separate I2C buses | R2.4, R2.5 |
| 9 | POC-SHIFT | One logical Shift: firmware combines the two Shift pins and drives `SHIFT_SEL_N` | R2.4 |
| 9 | POC-DIMMER | MIC1555 1-99% on the PoC (Entry 17 item 5); large tuning pads; narrowing after test | R3, R5.9 |
| 9 | POC-SCOPE | Numerical ENC_DATA, encryption and FPGA internals excluded | R9 |
| 9 | POC-TESTDOC | Every boundary trace, rail and GND probed; generous test points (E19 Item 8) | R4 |
| 11 | POC-START | Dark-first versus lit-first by the per-pin bias header | R3, R4.3 |
| 12 | POC-UNIFORM | Digits, symbols, Space/Enter use the same C1/C2 -> C3/C4 mapping | R2.4 |
| 12/15 | POC-WAKE | Plain unlit tactile wake on the USM, hardware debounce, sends no ENC_DATA | R2.3 |
| 15 | POC-TIMEOUT-FW | Timeout and wake behaviour are USM firmware (enable/disable theme PWM, E19 #8) | R5.10 |
| 15 | POC-MODULE | U and H are Encoder_Modules; bypass capacitors and configuration pins on the module | R6 |
| 15 | POC-NC | Only required module contacts connected; spare user I/O go to debug pads (E19 M-3, Item 8) | R4.1, R6 |
| 16 | POC-SAMTEC | Samtec QTS/QSS module connectors | R7 |
| 16 | POC-CLOCKS | Any oscillator on the carrier, next to the clock contacts (E19 M-12); default none | R6, R8.3 |
| 16/19 | POC-ID | Three ID pins per module on J1, each strapped 3V3 or GND (E19 Item 46 (b)) | R5.8 |
| 16/19/21 | POC-ROTATE | Both modules rotated; J1 (power/JTAG) faces P/J on the right, J2 up, J3 down, J4 left (E19 Item 40, E21) | R8.3 |
| 17 | POC-CAPACITY | One input region per illumination option; Space/Enter only in R-A | R2.4 |
| 17/19/20 | POC-BIAS | 1x3 pull-select header (accepted, E19 #2) on every brought-out module user I/O net, both modules (E20 Item 37); 95 headers | R4.3 |
| 17 | POC-ACTIVE-SCOPE | Active-low limited to PoC-test user I/O; others follow their role standard | R2.1 |
| 17/19/20 | POC-STORE | Copy of the per-board entry bank plus an all-ceramic R-C damping leg (E20); no electrolytic of any kind | R5.6 |
| 17 | POC-RANGE | Full 1-99% on the PoC; expected settle about 15-70% | R3 |
| 17/19 | POC-L1 | L1 = assembled face; sockets on L1; switches, displays and THT parts by hand on L4 (E19 #6, Item 43) | R8.1 |
| 17 | POC-NOMAXII | MAX II and old Encoder_Module specs ignored | R6.1 |
| 17/19 | POC-ENC-ACTIVE | `ENC_ACTIVE_N` H -> U, active-low, firmware-defined, straight trace (E19 #8, #12, Item 12) | R2.6, R5.10 |
| 17 | POC-VCC | One VCC, `3V3_ENIG`, for all module banks | R2.2 |
| 17 | POC-TWOMODULES | Two identical modules | R6 |
| 17 | POC-MULTIDEC | Possibly several DECs at close-out | R11.2 |
| 19 | POC-RECOMMEND | Squad recommends and decides what it can; owner sees only genuinely open items | CL7 |
| 19 | POC-FW-STIMULI | All stimuli from MAX10 firmware; no stimulus header; probes can read and replay | R4.1, R5.9 |
| 19 | POC-KEYMAP | Every key output maps to a module user I/O; no hard-wired activity logic | R2.4 |
| 19 | POC-LENS | 16 lens sites (12 minimum), HID-selected from a 6-bit jumper code, all four theme colours | R5.1, R5.2 |
| 19 | POC-DISPLAYS | THT bar display at the right edge of both HID areas, fitted on L4 | R5.3 |
| 19 | POC-LEDMOUNT | Several per-key LED mounting options tested; no blocking on a part | R5.4 |
| 19/20 | POC-USB | Bench USB link from the laptop (host) to the FT232H (device) through a Micro-B receptacle (E20) | R5.7 |
| 19 | POC-STANDOFFS | Carrier mirrors module contacts and carries the 5.00 mm corner standoffs (module R2 (Entry 21 update) Section 16) | R8.3 |
| 19 | POC-NODEBUGLED | No debug LED; JTAG pulls on the module | R2.2 |
| 19 | POC-JTAG-SI | TMS not beside TDI; TDI/TDO guarded; no SI issues | R8.3 |
| 20/22 | POC-JTAG-TERM | TCK: 0 ohm branches and the module 68 ohm + 100 pF RC fitted on both modules (XJTAG; module R4 Item M3-3); TMS: 33 ohm source series per branch, always; TDO: 22 ohm series at each module's TDO pin (module R4 Item M3-2); never 33 ohm + RC on TCK, never 0 ohm on TMS (E20 M-6, E22) | R5.11 |
| 20 | POC-NOCONFIG | No configuration contacts (module Round 3): nothing to wire or strap (E20); module 10 kohm pull-ups agreed (E22 M3-4) | R2.2, R8.3 |
| 20/22 | POC-NOELECTROLYTIC | No wet (liquid-electrolyte) electrolytic capacitor anywhere on the PoC (E20). A tantalum polymer (KEMET KO-CAP) is allowed at damping position B only (E22) | R5.6 |
| 21 | POC-FPGAUP | Module FPGA-up, QSS sockets on module L4; 5.00 mm mated stack; carrier parts under the module 4.4 mm or less (module R2 (Entry 21 update) Section 16) | R8.3 |

Superseded and not implemented: POC-PINPRESERVE (Entry 17 item 7), POC-LINKBREAK (E19 Item 12),
the r4 shared key bus and region selector (E19 Item 10), the r4 three-lens O1 set with C2/C4 only
(E19 Item 35), the r4 "no ID straps" default (E19 Item 46), the r5 electrolytic damping-leg default
and the r5 Type-C programmer port (E20).

## 2. Signal and net index

### 2.1 Naming and expansion rule

Sections: P Power, J JTAG/USB, U USM site, I Input, O Output, H HID module site (on the O/I
boundary). Application assertion and PWM names end `_N`. Per Entry 17 item 3 the active-low rule
covers only user I/O allocated to PoC tests; JTAG, USB, I2C, analog, power, ID straps and
role-standard control signals follow their own standard and do not end `_N` unless that standard
does. Every set row defines individual nets: expand all members for capture. `TP-<boundary>-<net>`
is a probe ID, not a RefDes; an extra physical crossing adds `-X1`, `-X2`. Rails keep the
canonical `3V3_ENIG`; branch suffixes name measurement points, not new rails. Every module user I/O
net in R2 carries a pull-select header unless R4.3 lists it as an exclusion (E20 Item 37).

### 2.2 Power, JTAG and USB nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `BANANA_5V_RAW`, `BANANA_RETURN` | Banana jacks -> protection | 5 V nominal bench supply [O] | `TP-P-RAW`, `TP-P-RETURN` | Hot-plug scope point (R5.6) |
| `5V_PROTECTED`, `BULK_STORE_NODE` | Protection -> entry bank hub -> distribution | Supply | `TP-P-PROTECTED`, `TP-P-STORE` | Entry bank and damping leg at the hub (R5.6) |
| `STORE_DAMP_A`, `STORE_DAMP_B` | Hub -> 0.12 ohm Rd -> ceramic damping bank (A, fitted); hub -> series-R position -> 7343 polymer-tantalum position (B, fitted once the owner names the KO-CAP part, DNF until then) | Analog | `TP-P-DAMP-A`, `TP-P-DAMP-B` | OPT-STORE-DAMP; R5.6 |
| `5V_MAIN` branches to I, O | P -> I, P -> O | +5 V | `TP-PI-5V`, `TP-PO-5V` either side of the branch shunt | Per-key LEDs and lens anodes |
| `3V3_ENIG` branches to U, I, O, J, H | P -> each | +3.3 V; the single VCC for all module banks (Entry 17 item 20) | `TP-PU-3V3`, `TP-PI-3V3`, `TP-PO-3V3`, `TP-PJ-3V3`, `TP-PH-3V3` | One regulator; no parallel sources |
| `LED_RAIL_LOCAL_I`, `LED_RAIL_LOCAL_O` (option) | Local regulator -> own driver bank | Value from emitter data at fit | `TP-PI-LED-ENTRY`, `TP-PO-LED-ENTRY` | OPT-LEDRAIL |
| `SHUNT_<branch>_HI/LO` | Kelvin taps -> instrument | Differential analog | `TP-P-<branch>-SH-HI/LO` | Branch list R4.2 |
| `GND` | Continuous plane | Reference | `TP-<boundary>-GND` at every boundary and beside every TP group | No ground cuts |
| `GND_CHASSIS` (if used) | Mounting / USB shield -> chassis tie | Reference | `TP-P-CHASSIS` | G3 |
| `JTAG_TCK`, `JTAG_TMS` | J buffer -> one position per branch (TCK 0 ohm, TMS 33 ohm) -> U and H (star) | Protocol; pulls on the module (E19 #21) | `TP-JU-TCK`, `TP-JH-TCK`, `TP-JU-TMS`, `TP-JH-TMS` | TCK: module RC fitted on both modules; TMS: source series per branch (R5.11) |
| `JTAG_TDI_USM` | J -> U | Serial data | `TP-JU-TDI` | First TAP; bridge TDI 33 ohm series as Cypher R42 |
| `JTAG_USM_TDO_HID_TDI` | U -> H | Serial data | `TP-UH-TDO-TDI` | GND-guarded hop (R8.3); 22 ohm series at the U module TDO pin (module R4 Item M3-2) |
| `JTAG_HID_TDO_RETURN` | H -> J | Serial data | `TP-HJ-TDO-RETURN` | Return to the bridge; 22 ohm series at the H module TDO pin (module R4 Item M3-2) |
| `USB_DP`, `USB_DM` | Micro-B receptacle -> FT232H | USB 2.0 differential | `TP-J-USB-DP`, `TP-J-USB-DM` + GND | Low-stub pads only (R5.7) |
| `USB_VBUS_SENSE` | Micro-B VBUS -> detection divider only | Presence sense; never powers the board | `TP-J-VBUS-SENSE` | Self-powered FT232H (DEC-102) |
| `USB_GND`, `USB_SHIELD` | Micro-B GND and shell -> GND / chassis scheme | Reference | `TP-J-USB-GND`, `TP-J-USB-SHIELD` | G3; Micro-B ID pin NC |
| `BRIDGE_RESET_N`, `BRIDGE_VREGIN`, `BRIDGE_VCCD`, `BRIDGE_VCCIO`, `BRIDGE_VPLL`, `BRIDGE_VPHY` | Local network / P 3V3 -> FT232H | Native | `TP-J-<name>` | Cypher reference circuit |
| `BRIDGE_VCCA`, `BRIDGE_VCORE` | FT232H internal 1.8 V -> bypass | Internal 1.8 V; never tie to 3V3 | `TP-J-VCCA`, `TP-J-VCORE` | Cypher reference |
| `BRIDGE_OSCI`, `BRIDGE_OSCO`, `BRIDGE_REF`, `BRIDGE_TEST` | Crystal/bias network -> FT232H | Native | `TP-J-REF`, `TP-J-TEST`; no probe pad on OSCI/OSCO | 12 MHz crystal, unloaded |

No configuration contacts (module Round 3): nCONFIG, nSTATUS and CONF_DONE leave J1 and are
pulled on the module (E20; 10 kohm pull-ups agreed in E22 M3-4, module R3 Section 14.2). The PoC
has no net, strap, test point or circuit for them; this
supersedes module R2 CR-10. CONFIG_SEL, JTAGEN and the JTAG pull resistors stay module-local (Entry
17 item 18; E19 #21, M-5). No debug LED on the module or the PoC (E19 #21, M-9).

### 2.3 USM-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `THEME_C{1,2,3,4}_{R,G,B}_N` (12) | U -> I (all 12) and U -> O (all 12) | LOW = colour on (PWM); weak pull-up 7/12/34 kohm during configuration [M]; bias header at the U end | `TP-UI-Cn-x-N` (12), `TP-UO-Cn-x-N` (12) | 12 USM outputs, star fan-out to two branches; 24 boundary probes |
| `SPACE_N`, `ENTER_N` | R-A switch -> U pin; same node feeds the R-A K1 per-key mux select | LOW = pressed; released HIGH by internal pull-up | `TP-IU-SPACE-N`, `TP-IU-ENTER-N` | R-A only (E19 Item 34) |
| `WAKE_RAW` | Tactile `B3F-1070` -> RC -> U pin and conditioner | LOW = pressed; bias header | `TP-U-WAKE-RAW` | Plain, unlit; sends no ENC_DATA |
| `WAKE_N`, `WAKE_N_PIN` | Two Schmitt inversions -> OPT-WAKE-ISO -> U pin | LOW = pressed; pull-select header on `WAKE_N_PIN` | `TP-U-WAKE-N`, `TP-U-WAKE-PIN` | 0 ohm link for replay (R5.9) |
| `DIMMER_RAW_PWM`, `DIMMER_TIMING`, `RV1_WIPER` | MIC1555 network | Native / analog | `TP-U-DIM-RAW`, `TP-U-DIM-T`, `TP-U-RV1` | 1-99% (Entry 17 item 5) |
| `DIMMER_PWM_N`, `DIMMER_PWM_N_PIN` | Conditioner -> OPT-DIM-ISO -> U clock-capable pin (J2 CLK0/CLK1, R6.1) | LOW-time = brightness; pull-select header on `DIMMER_PWM_N_PIN` (defined level when the link is out) | `TP-U-DIM-N`, `TP-U-DIM-PIN` | Replaces OPT-DIM-STIM (R5.9) |
| `ENC_ACTIVE_N` | H pin -> U pin, straight trace | LOW = activity; firmware form (a) | `TP-HU-ENC-ACTIVE-N` + GND | 1x3 bias header beside the TP (R5.10) |
| `ID{0,1,2}_U`, `ID{0,1,2}_U_PIN` | 1x3 strap header -> 1 kohm -> module ID0-ID2 on J1 | Static 3V3 or GND, always strapped | `TP-U-ID-n`, `TP-U-ID-n-PIN` | R5.8 |
| `DEV_OE_U`, `DEV_CLRN_U` | 1x3 DEV strap (3V3 / centre / GND) -> 330 ohm -> module `DEV_OE` / `DEV_CLRn` contact on J1 | Dedicated at the PoC baseline (E19 M-13). Default: `DEV_OE` 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (module 10 kohm pull-up, running). Module pulls: `DEV_OE` 10 kohm down, `DEV_CLRn` 10 kohm up (module R2 (Entry 21 update) Section 20, CR-8, CR-9) | `TP-U-DEVOE`, `TP-U-DEVCLRN` | R5.8 |
| `CLK_OPT_U` | Carrier oscillator footprint -> clock contact (J2 CLK0/CLK1, R6.1) | Default not fitted; pull-select header within 10 mm of the contact, no shunt when an oscillator is fitted | `TP-U-CLK` | Next to the clock contact (E19 M-12) |
| `DBG_U{0..7}` | U spare user I/O -> debug pads | Firmware-defined (trigger, replay, status); pull-select header each | `TP-U-DBG-n` + GND | E19 Item 8, M-3 |

### 2.4 Input-side nets

Regions (3 x 4 = 12 sites each): R-A = K1 external-mux reference with K2 integrated select as
its alternative; R-B = K3 scanned matrix or K5 external driver; R-C = K4 addressable pixel (C7).

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `KEY_A_{01..08}_N`, `KEY_A_SHIFT{1,2}_N` | R-A switches -> H pins (10) | LOW = pressed; internal pull-up; pull-select header each | `TP-I-KEY-A-nn`, `TP-I-KEY-A-SHIFTn` | Raw node also drives the K1 per-key mux select |
| `KEY_B_{01..10}_N`, `KEY_B_SHIFT{1,2}_N` | R-B switches -> H pins (12) | As above | `TP-I-KEY-B-nn`, `TP-I-KEY-B-SHIFTn` | No Space/Enter in R-B |
| `KEY_C_{01..10}_N`, `KEY_C_SHIFT{1,2}_N` | R-C switches -> H pins (12) | As above | `TP-I-KEY-C-nn`, `TP-I-KEY-C-SHIFTn` | No Space/Enter in R-C |
| `SHIFT_SEL_N` | H -> R-A K1 pair-mux select and Shift-indicator mux select | LOW = shifted pair (C3/C4); bias header | `TP-I-SHIFT-SEL-N` | Firmware combines the Shift pins (one logical Shift) |
| `NORMAL_{R,G,B}_N`, `PRESSED_{R,G,B}_N`, `SHIFTIND_{R,G,B}_N` | R-A pair muxes -> per-key muxes / Shift indicators | LOW = on | `TP-I-<bus>-<x>` | Input-local only; never cross into O |
| `K1_LED_<site>_{R,G,B}` | Per-key mux -> limiting -> per-key LED | LED drive | `TP-I-LED-<site>-x` | OPT-IN-DRIVE |
| `THEME_C*_*_N` copies at H Input side (12) | U -> H via I | As 2.3 | Covered by `TP-UI-*` | K2 only; inter-module (R2.6) |
| `IN_DRV_{01..15}` | H -> Input drive group (3 rows + 4 x 3 colour columns) | Firmware; bias header each | `TP-I-DRV-nn` | K3 scan; K2 uses 9 of them; never both at once |
| `IN_PIX_DIN` | H -> R-C first pixel | Native protocol | `TP-I-PIX-DIN`, `TP-I-PIX-DOUT-nn` | K4 chain; bias header |
| `IN_SCL`, `IN_SDA` | H <-> K5 driver | I2C, 10 kohm pull-ups | `TP-I-SCL`, `TP-I-SDA` | Input bus only (POC-LOCAL) |
| `I_INHIBIT_N`, `I_READY_N` | H -> Input drive stage enable | LOW = inhibit / ready; bias header | `TP-I-INHIBIT-N`, `TP-I-READY-N` | Start-up experiments |
| `IN_DISP_{0..5}_N` | H -> Input bar display cathodes | LOW = segment lit = bit 1; pull-select header each | `TP-I-DISP-n` | Key code from firmware (R5.3) |
| `IN_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-I -> segment resistors | Supply | `TP-I-DISP-VA` | Remove the shunt for power ranking |
| `LEDM_<site>_*` | Per-key LED site pins (mount type by column) | Generic 4-pin | `TP-I-LEDM-<site>-n` on the first site of each column | R5.4 |

### 2.5 Output-side nets

| Working net / members | Source -> destination | Level / default | Probe ID | Note |
| :--- | :--- | :--- | :--- | :--- |
| `OUT_CODE_{0..5}_N` | 6x3 code header centre pin -> 1 kohm -> H pin; also Output display cathode | LOW = bit 1 (GND shunt); HIGH = bit 0 (3V3 shunt or no shunt) | `TP-O-CODE-n` | R5.2 |
| `OUT_CODE_{0..5}_N_PIN` | 1 kohm -> H pin | As above | `TP-O-CODE-n-PIN` | Series resistor protects the pin |
| `OUT_SCL`, `OUT_SDA` | H <-> lens expander | I2C, 10 kohm pull-ups to `3V3_ENIG` | `TP-O-SCL`, `TP-O-SDA` | Output bus only |
| `LENS_SEL_{01..16}_N` | Expander GPIO -> level shifter source | LOW = lens on; 10 kohm pull-up to 3V3 (POR = inputs = dark) | `TP-O-SEL-nn` | R5.1 |
| `LENS_GATE_{01..16}` | Level shifter drain -> P-FET gate | 5 V domain; 10 kohm pull-up to `5V_MAIN` | none (internal) | Probe on SEL and anode instead |
| `LENS_A_{01..16}` | P-FET drain -> lens common anode | 5 V when on | `TP-O-A-nn` | One anode per lens |
| `OUT_PRESSED_N`, `OUT_SHIFT_N` | H -> theme mux selects | HIGH/HIGH = C1; PRESSED LOW = C2; SHIFT LOW = C3; both LOW = C4; pull-select header each | `TP-O-PRESSED-N`, `TP-O-SHIFT-N` | Theme chosen by firmware |
| `OUT_{R,G,B}_N` | Theme mux outputs -> inverters | LOW = colour on (PWM) | `TP-O-RGB-x` | 74HC157 enable tied LOW |
| `OUT_GATE_{R,G,B}` | Inverters -> low-side gates | HIGH = colour on | `TP-O-GATE-x` | 3 gates of 2 inverter parts |
| `OUT_K_{R,G,B}` | Shared cathode line -> limiting resistor -> low-side FET | LED current path | `TP-O-K-x`, `TP-O-KR-x` (resistor low end) | Current = V / R |
| `OUT_DISP_VA` | `3V3_ENIG` -> OPT-DISPLAY-O -> segment resistors | Supply | `TP-O-DISP-VA` | Display cathodes are the `OUT_CODE` nodes |
| `ID{0,1,2}_H`, `DEV_OE_H`, `DEV_CLRN_H`, `CLK_OPT_H`, `DBG_H{0,1}` | As the USM rows in 2.3 | As 2.3 | `TP-H-*` | Support pins of the HID module; `DBG_H0`/`DBG_H1` are the 2 HID spares at the PoC baseline (R6.3) |

### 2.6 Inter-module nets (HID module to USM module)

| Net | Direction | Count | Boundary probe | Bias / break |
| :--- | :--- | :--- | :--- | :--- |
| `ENC_ACTIVE_N` | H -> U | 1 | `TP-HU-ENC-ACTIVE-N` + GND | Straight trace, no break (E19 Item 12); 1x3 bias header beside the TP |
| `THEME_C{1..4}_{R,G,B}_N` copies to the H Input side | U -> H via I | 12 | `TP-UI-Cn-x-N` | U-end bias headers; used by K2 only, inputs at H |
| `JTAG_USM_TDO_HID_TDI` | U -> H | 1 | `TP-UH-TDO-TDI` | OPT-JTAG-U/H bypass |

Total: 13 user-I/O inter-module nets plus 1 JTAG hop (same as r4). The 12 O-side theme copies feed
O-local muxes, not the HID module. **Dependency:** the HID per-connector fit is in module R2 (Entry
21 update) Section 21 (R6.3). Exact contact numbers per net are assigned at capture from the module
R2 connector maps; this plan gives counts, directions and sides.

## 3. Jumper and option matrix

Default = initial test setup [P]. All topology, rail, start-up and strap changes: board off, USB
disconnected, stored energy discharged. Never fit a shunt that shorts two driven outputs. RV1 is
the only live control.

| Option ID | Section | Function | Initial setup | Alternatives | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| OPT-IN-TECH | I | Drive family per region | R-A K1, R-B K3, R-C K4 | R-A K2; R-B K5; K6 optical coupon | All regions live at once; each key has its own pin |
| OPT-IN-MUX | I | Source of R-A colour triplets | External pair muxes (K1) | HID-generated (K2) on `IN_DRV` | Patch-selected; never both driving |
| OPT-IN-DRIVE | I | Per-key LED drive | Resistor-limited discrete path | Constant-current path | Cold change |
| OPT-LEDMOUNT | I | Per-key LED mounting | Column 1 reverse-mount, column 2 top-mount L4 (LED 0.6 mm max tall, body 1.6 x 1.7 mm max, Cherry drawing E22), column 3 THT | Column 3 becomes a second reverse-mount column if the MX2A shows no lead opening (OA-1) | Fixed by footprint; parts chosen after test (R5.4) |
| OPT-LENS-FIT | O | Lens sites fitted | 16 sites, at least 12 fitted | Any subset; lens part chosen after test | R5.1 |
| OPT-CODE-n (6) | O | 6-bit Output code | One shunt per row; all rows 3V3 (code 0) | Any 6-bit code | Rows of a 6x3 header (R5.2); live change allowed (no driven output involved) |
| OPT-DISPLAY-I, OPT-DISPLAY-O | I, O | Display anode supply | Fitted | Removed for power ranking | 1x2 jumper each |
| OPT-START-<I/O>-<family> | I/O | Start-up mode | Dark-compatible | Lit-compatible; passive dim start | By bias header shunt (R4.3) |
| OPT-BIAS-<net> (91) | U/H | Per-net pull select on every brought-out module user I/O net (E20 Item 37) | No shunt (module weak pull-up only, exactly Entry 9) | 1-2 = 10 kohm pull-up; 2-3 = 1 kohm pull-down | Set and exclusions in R4.3 |
| OPT-ID-<U/H>-n (6) | U/H | Module ID straps | Shunt fitted per the firmware test table | 3V3 or GND per pin | Always one shunt per header (R5.8) |
| OPT-DEV-<U/H>-<OE/CLRN> (4) | U/H | `DEV_OE`/`DEV_CLRn` strap, 330 ohm series | `DEV_OE` 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (running). Both dedicated at the PoC baseline (E19 M-13) | `DEV_OE` no shunt or 2-3: all I/O tri-stated (the production "CM5 not yet powered" state); `DEV_CLRn` 2-3: registers held clear (reset); with an image that leaves both as user I/O, no shunt on either | R5.8 |
| OPT-DIM-RANGE | U | RV1 span | Full 1-99% | Narrow by replacing large-pad passives (about 15-70%) | After test (G4) |
| OPT-DIM-TUNE | U | Timer passives | Nominal network | Seven large pads: 2 endpoint R, 2 charge/discharge R, 2 steering diodes, 1 timing C | Cold |
| OPT-DIM-ISO | U | Timer-to-USM link | 0 ohm fitted | Removed: probe replays a recorded PWM into `DIMMER_PWM_N_PIN` | Replaces OPT-DIM-STIM (R5.9) |
| OPT-WAKE-DEB | U | Wake debounce | RC plus two Schmitt inversions | No RC; dedicated debouncer patch | Cold |
| OPT-WAKE-ISO | U | Wake conditioner-to-USM link | 0 ohm fitted | Removed: probe replays a wake pulse | R5.9 |
| OPT-TIMEOUT | U | Illumination timeout | USM firmware | Any firmware image | No hardware (Entry 15, E19 Item 14) |
| OPT-REG | P | Local 3V3 source | LDO `TPS75733KTTRG3` | Buck; external bench 3V3 (mutually exclusive) | Never parallel sources |
| OPT-LEDRAIL-<I/O> | I/O | Own LED supply | Existing 5V / 3V3 branch | Local LED regulator | Never parallel rails |
| OPT-PROTECT | P | Banana input protection | Reverse-polarity and overcurrent path | Fuse/diode comparison | Bench current limit |
| OPT-STORE | P | Entry bank | 5x 10 uF X7R 1206 star per present rail (copy of GRS lines 160-164) | - | Entry 17 item 4 |
| OPT-STORE-DAMP | P | Hot-plug damping leg at the hub | Position A fitted: 8 x 47 uF X7R 2220 `CGA9N1X7R1V476M230KC` behind a 0.12 ohm 2512 Rd. Position B fitted (owner M-4) with the owner-named KEMET KO-CAP polymer tantalum (7343) behind its 1206 series R, once named (R7-1); DNF until then | A only (remove B's series R); B only (remove A's Rd); no leg (remove both, capture at 2.5 V); fewer A capacitors. Never B with a 0 ohm series link while A is fitted; no wet electrolytic | R5.6 |
| OPT-SHUNT-<branch> | P/I/O | Current measurement | Kelvin shunt or calibrated link | Ammeter insertion | No ground cut |
| OPT-JTAG-U, OPT-JTAG-H | J | TAP participation | Both included | Bypass one TAP | Cold |
| OPT-JTAG-SOURCE | J | Programming source | On-board FT232H via the Micro-B port | External JTAG header | One source at a time |
| OPT-JTAG-DAMP | J | TCK/TMS star termination | TCK: 0 ohm `ERJ-2GE0R00X` in the 2 TCK branch positions and the module TCK 68 ohm + 100 pF fitted on both modules (module R4 Item M3-3); TMS: 33 ohm `ERJ-2RKF33R0X` in the 2 TMS branch positions | TCK branches 33 ohm with the module RC removed on both modules; TMS unchanged. Never 33 ohm + RC on TCK; never 0 ohm on TMS | Cold; R5.11. TDO series is on the module (module R4 Item M3-2), not a carrier option |

Removed since r4: OPT-IN-KEYBANK (every key has its own pin), OPT-OUT-CASE (no external stimulus;
case is firmware via `OUT_SHIFT_N`), OPT-LINK-ACTIVE (E19 Item 12), OPT-DIM-STIM (E19 Item 8),
OPT-OUT-DRIVE O1 three-lens set (replaced by R5.1), OPT-DISPLAY (split into I and O),
OPT-ENABLE/OPT-POLARITY/OPT-READY rows (folded into OPT-START and the bias headers). Changed in r6:
the r5 electrolytic default in OPT-STORE-DAMP and its radial position (E20), the "conditional"
OPT-DEV rows (module R2 now exposes `DEV_OE`/`DEV_CLRn`). Changed in r7: OPT-STORE-DAMP position B
default (E22 R6-1) and the OPT-LEDMOUNT column 2 height limit (E22 Cherry drawing).

## 4. Test points and instrumentation

### 4.1 Probe scheme (Entry 9 POC-TESTDOC, E19 Item 8)

All stimuli come from firmware in the two MAX10 devices; there is no stimulus header. Test points
let a logic analyser or digital probe read any signal and, where the rules below allow, replay it.

- **Every carrier net that lands on a module contact gets a test point** (114 module user-I/O
  pins, 90 H and 24 U, on 101 distinct nets because `ENC_ACTIVE_N` and the 12 theme copies join
  both modules), plus the 10 debug pads (8 U, 2 H): 124 pins on 111 distinct nets in total [C].
  Add every boundary crossing in R2 and a GND pad within each group of 8 signal pads.
- **Replay rule:** a probe may drive a net only when its normal source cannot fight it.
  - FPGA-driven nets: firmware sets the source pin to input; no hardware needed.
  - Switch nodes (keys, wake raw): the switch is open unless pressed; drive only with the key
    released.
  - Non-FPGA push-pull sources feeding a module input (dimmer conditioner, wake conditioner): a
    fitted 0 ohm link (OPT-DIM-ISO, OPT-WAKE-ISO) with a test point on each side; remove the link
    to replay.
  - Mux, inverter and FET outputs feeding LEDs are read-only probes; replay upstream instead.
- **Debug pads:** 8 spare USM user I/O (`DBG_U0..7`) and the 2 HID spares (`DBG_H0`, `DBG_H1`) go to a
  labelled pad row with GND, for firmware scope triggers, status or replay inputs (E19 M-3, Item 8).
  `DEV_OE` and `DEV_CLRn` are dedicated at the PoC baseline (E19 M-13) and have DEV straps instead
  (R5.8, R6.3). Each debug pad also has a pull-select header (R4.3).
- **Pad type:** through-hole loops (Cypher TP1-TP12 pattern) reachable from both faces, labelled
  on the silkscreen of both faces (Item 43 (a)). USB D+/D- and crystal nets get small low-stub
  pads, not loops; no pad on OSCI/OSCO.
- Keep GND continuous; probe pads never justify a ground split.

| Probe family | Locations |
| :--- | :--- |
| `TP-UI`, `TP-UO`, `TP-IU`, `TP-UH`, `TP-HU`, `TP-JU`, `TP-JH`, `TP-HJ` | Every interface member on each section crossing |
| `TP-PU/PI/PO/PJ/PH` | Every supply crossing, both shunt sides, adjacent GND |
| `TP-U-*` | Wake, dimmer, ID, DEV straps, clock option, debug pads |
| `TP-I-*` | Every key node, `SHIFT_SEL_N`, mux buses, drive group, pixel chain, I2C, display |
| `TP-O-*` | Code nodes (both sides of each 1 kohm), I2C, every lens select and anode, theme selects, mux outputs, gates, cathode lines |
| `TP-H-*` | ID, DEV straps, clock option, debug pads |
| `TP-J-*` | Micro-B USB, bridge supplies, reset, JTAG source, branch positions and return |
| `TP-P-*` | Raw, return, protected, store, damping leg (both sides of Rd), regulator, every Kelvin pair |

### 4.2 Current and energy accounting

| Metered branch | Purpose | Inclusion / exclusion |
| :--- | :--- | :--- |
| Raw banana / protected total | Whole-board input and protection loss | Storage charge and damping leg identified separately |
| 3V3 regulator in/out | Conversion loss, ripple, ramp | Regulator overhead included |
| USM module | Timer, theme generator, wake, timeout | Excludes bridge and HID |
| HID module | Shared logic | Reported separately, not split between I and O |
| Input selection/driver logic and Input LEDs | Per region and family | Compare at matched optical output |
| Output expander, muxes, level shifters and lens current | Output cost | One lens lit |
| JTAG bridge | Programming / idle | USB attached / detached recorded |
| Displays (OPT-DISPLAY-I/O) | Debug overhead | Removed for winner ranking |
| Bias headers | 3.3 mA per driven-HIGH pin into a 1 kohm pull-down; worst case 91 x 3.3 mA = about 0.30 A, plus 10 mA per DEV strap fighting its module pull (4 x 10 mA) on `3V3_ENIG` [C] | All bias shunts removed for winner ranking |
| Store / damping leg | Inrush, hot-plug overshoot, droop, discharge; Rd absorbs about 3-4 mJ per hot-plug, no DC loss [C] | Scope `TP-P-RAW`, `TP-P-STORE` and both sides of Rd at hot-plug |

Shunt burden and power `P = I^2 x R` [C]; energy `integral(V x I dt)`; storage
`E = 0.5 x C x (V_start^2 - V_end^2)` [C], excluding ESR loss. Kelvin measurement; never lift GND.

### 4.3 Pull-select headers (OPT-BIAS-<net>) and strap headers (E20 Items 37, 42)

**What it is:** a 1x3 2.54 mm header next to one module user-I/O net, with the signal on the centre
pin (owner accepted, E19 #2). One 2-pin shunt can only join the centre to one outer pin, so pull-up
and pull-down can never both be fitted.

| Header pin | Connection | Shunt | Result |
| :--- | :--- | :--- | :--- |
| 1 | 10 kohm `ERJ-2RKF1002X` (Consolidated line 80) to `3V3_ENIG` | 1-2 | Pull-up |
| 2 (centre) | The module user-I/O net | none (or parked on one pin) | Module weak pull-up only (exactly Entry 9) |
| 3 | 1 kohm `ERJ-2RKF1001X` (line 84) to GND | 2-3 | Pull-down |

**Values [M]/[C]:** MAX10 weak pull-up 7/12/34 kohm (min/typ/max) during configuration; VIL max
0.8 V; VIH min 1.7 V. A pull-down must beat the strongest (7 kohm) pull-up: Rpd max =
0.8 x 7k / (3.3 - 0.8) = 2.24 kohm. 1 kohm gives 0.41 V. A pin driven HIGH into 1 kohm sources
3.3 mA, inside the 25 mA per-pin absolute maximum [M].

**Item 42 fact:** Entry 9 set "active-low, internal weak pull-up, no other components". That rule is
exactly what the PoC tests: with no shunt fitted, every pin behaves as Entry 9 says; a shunt adds
the external pull-up or pull-down being compared. There is nothing further to decide.

**Scope (E20 Item 37):** every module user-I/O net the carrier brings out on either module,
functional nets and debug pads alike, gets one header. Module pins left NC get none (they are not
routed). A net shared by both modules (`ENC_ACTIVE_N`, the 12 theme nets) gets one header, not two.

| Module | Net(s) | Headers |
| :--- | :--- | :--- |
| USM | `THEME_C{1..4}_{R,G,B}_N` (shared with HID) | 12 |
| USM | `SPACE_N`, `ENTER_N` | 2 |
| USM | `WAKE_RAW`, `WAKE_N_PIN` | 2 |
| USM | `DIMMER_PWM_N_PIN` | 1 |
| U/H | `ENC_ACTIVE_N` (shared; R5.10) | 1 |
| USM | `CLK_OPT_U` | 1 |
| USM | `DBG_U0..7` | 8 |
| HID | Key inputs `KEY_{A,B,C}_*_N` (R-A 10, R-B 12, R-C 12) | 34 |
| HID | `SHIFT_SEL_N` | 1 |
| HID | `IN_DRV_{01..15}` | 15 |
| HID | `IN_PIX_DIN` | 1 |
| HID | `I_INHIBIT_N`, `I_READY_N` | 2 |
| HID | `IN_DISP_{0..5}_N` | 6 |
| HID | `OUT_PRESSED_N`, `OUT_SHIFT_N` | 2 |
| HID | `CLK_OPT_H` | 1 |
| HID | `DBG_H0`, `DBG_H1` | 2 |
| **Standard total** | USM 27, HID 64 | **91** |
| U/H | `DEV_OE_{U,H}`, `DEV_CLRN_{U,H}` (DEV variant, below) | 4 |
| **All headers** | | **95** |

Exclusions (16 of the 111 brought-out nets), with the reason:

| Net(s) | Count | Reason |
| :--- | :--- | :--- |
| `ID{0,1,2}_U`, `ID{0,1,2}_H` | 6 | Already 1x3 strap headers (direct 3V3 or GND through 1 kohm); a second header would duplicate the same job |
| `OUT_CODE_{0..5}_N` | 6 | Already the 6x3 strap block (R5.2), same reason |
| `IN_SCL`, `IN_SDA`, `OUT_SCL`, `OUT_SDA` | 4 | Need their fixed 10 kohm pull-ups; a 1 kohm pull-down would hold the bus LOW |
| JTAG TCK/TMS/TDI/TDO | (not user I/O) | Pulls are on the module (CR-7, module Round 3); the carrier adds none |
| nCONFIG, nSTATUS, CONF_DONE | (not exposed) | No configuration contacts (module Round 3); not routed (R2.2) |

Check: 111 nets - 16 exclusions = 95 headers [C].

**DEV variant (4 headers):** the module fits a 10 kohm pull-down on `DEV_OE` and a 10 kohm
pull-up on `DEV_CLRn` (module R2 (Entry 21 update) Section 20, CR-8, CR-9). A standard 10 kohm
pull-up against that 10 kohm pull-down would give 1.65 V, an invalid level. So these 4 headers use
the strap layout: outer pins direct to `3V3_ENIG` and GND, and 330 ohm `ERJ-2RKF3300X` (line 140)
between the centre and the module contact. GND strap against the 10 kohm pull-up: 3.3 x 330 /
10330 = 0.105 V. 3V3 strap against the 10 kohm pull-down: 3.3 x 10000 / 10330 = 3.19 V. If
firmware drives the pin against the strap: 3.3 / 330 = 10 mA, below the 25 mA absolute maximum
[C]/[M]. Default (both pins dedicated at the PoC baseline, E19 M-13): `DEV_OE` 1-2 (3V3, outputs
enabled), because with the function enabled the module pull-down alone would tri-state every I/O;
`DEV_CLRn` no shunt (module pull-up, running).

Counts and area [C]:

| Item | Value |
| :--- | :--- |
| Headers | 95 (91 standard + 4 DEV) |
| Resistors | 91 x 10 kohm + 91 x 1 kohm + 4 x 330 ohm = 186 (0402) |
| Area, standard spacing | About 71 mm^2 per header with its two 0402 parts = 95 x 71 = about 6745 mm^2 (about 82 x 82 mm) |
| Area, compact | About 52 mm^2 per header = about 4.9k mm^2 |
| Worst-case load | About 0.30 A on `3V3_ENIG` with every standard header pulled down and every pin driven HIGH (R4.2) |
| Default fit | No shunt (the "none" position) on the 91 standard headers and the 2 `DEV_CLRn` straps; the 2 `DEV_OE` straps at 1-2 (R5.8) |

**Placement:** headers are tall (about 8.5 mm with a shunt fitted [G]), far above the 4.4 mm
under-module part height limit (module R2 (Entry 21 update) Section 16, CR-13), so none sits under
a module or under a connector body. Place them
outside the module outline, at least 3 mm clear of it, in rows along the routed module edges and
in the same order as the test-point rows. `CLK_OPT_U/H` and `DIMMER_PWM_N_PIN` headers go within
10 mm of their contact to keep stubs short; no shunt on `CLK_OPT` when an oscillator is fitted.

**Strap headers (same 1x3 layout, different job):** for nets that must always be set to a
definite level, the outer pins are tied directly to `3V3_ENIG` and GND, and a 1 kohm
`ERJ-2RKF1001X` sits between the centre pin and the module pin.

| Strap | Count | Layout | Why the 1 kohm |
| :--- | :--- | :--- | :--- |
| OPT-CODE-n (6-bit Output code) | 6 rows in one 6x3 block: column 1 `3V3_ENIG` bussed, column 2 signals, column 3 GND bussed | R5.2 | Limits pin current to 3.3 mA if firmware drives the pin against the strap |
| OPT-ID-<U/H>-n | 3 per module, 6 total | R5.8 | Same; LOW level 0.41 V with the 7 kohm pull-up [C] |

Shunt rule: removing all bias shunts restores Entry 9 exactly; strap headers always carry one
shunt per row. A misplaced vertical shunt in the 6x3 block joins two like columns (harmless).

## 5. Circuit definitions

### 5.1 Output lens drive (E19 Item 35)

**Requirement [O]:** 12 or more bare RGB "lenses"; the HID MAX10 decides which one is lit from a
6-bit input; all four theme colours C1-C4 usable on this one set.

**Recommended topology (A3) [P]:** per-lens high-side switching with shared, theme-gated R/G/B
cathode lines, the lens chosen through an I2C GPIO expander.

- **Lens sites:** 16, at least 12 fitted (OPT-LENS-FIT). Candidate `WP154A4SEJ3VBDZGW/CA`, 5 mm
  THT common-anode RGB (Consolidated line 129); part chosen after test. Generic 4-lead 5 mm RGB
  footprint, 2.54 mm lead pitch, inserted from L4 [D: THT, not reflow; 3 mm lead clearance,
  `design/Datasheets/WP154A4SEJ3VBDZGW-CA-datasheet.md` lines 50, 87].
- **High side:** one `SQ2319ADS-T1_BE3` P-FET per lens (lines 130, 198, 209), source at
  `5V_MAIN`, drain to the lens anode. RDS(on) 0.145 ohm at VGS -4.5 V; VGS(th) -1.5 to -2.5 V
  [D: `vishay-sq2319ads-datasheet.md` lines 60, 128]. Gate 10 kohm pull-up to `5V_MAIN`.
- **Level shift:** one `BSS138` per lens (lines 66, 199, 210), source-driven: gate to
  `3V3_ENIG`, source to `LENS_SEL_nn_N` (10 kohm pull-up to 3V3), drain to the P-FET gate.
  Select LOW: BSS138 on (VGS 3.3 V > VGS(th) max 1.5 V [D: `BSS138-onsemi-datasheet.md` line
  357]), P-FET gate pulled to 0 V, lens anode on. Select HIGH or high-Z: both off, lens dark.
- **Lens select source:** one `MCP23017T-E/SO` (lines 136, 184), 16 GPIO, on its own Output I2C
  bus (`OUT_SCL`/`OUT_SDA`, 2 HID pins). 3V3 supply, address pins strapped, RESET pulled up, INT
  pins unused [D: `MCP23017-Datasheet.md` lines 24-25, 38, 100]. At power-on every GPIO is an
  input (IODIR reset value 1111 1111, line 1147), so the 10 kohm pull-ups hold every lens dark
  until firmware writes the expander. The production USM BOM pairs 12 WP154 lenses with 12
  SQ2319ADS and also carries MCP23017 (lines 129-130, 136); the USM Design_Spec does not describe
  its topology, so this PoC circuit is a proposal [P], not a copy.
- **Theme selection (global, one lens lit):** all 12 theme nets come from the USM (`TP-UO-*`).
  Three `74HC157PW-Q100,118` (line 183) form a 4:1 selector per colour: level 1 picks C1/C2 and
  C3/C4 by `OUT_PRESSED_N`; level 2 picks the pair by `OUT_SHIFT_N` (9 of 12 channels used).
  Both HIGH (default, weak pull-up) = C1; PRESSED LOW = C2; SHIFT LOW = C3; both LOW = C4.
  The 74HC157 enable is tied LOW: a disabled 74HC157 forces its output LOW, which here means "on",
  so it is never used for blanking [D: `74HC_HCT157_Q100-datasheet.md`]. Blanking is by the lens
  selects.
- **Cathode lines:** each colour's mux output `OUT_x_N` (LOW = on) is inverted by
  `NL27WZ14DFT2G-Q` (line 101; 2 parts, 1 spare gate) to drive a low-side `BSS138` gate. Each
  shared cathode line has one limiting resistor on large pads.
- **Current [C]:** 5 V supply, Vf at 20 mA typ/max R 2.2/2.8 V, G 3.3/4.1 V, B 3.3/4.0 V [D: WP154
  line 68]. Starting values from existing parts: red `ERJ-2RKF3300X` 330 ohm (line 140):
  (5 - 2.2) / 330 = 8.5 mA, 24 mW; green and blue `ERJ-3EKF1500V` 150 ohm (line 131):
  (5 - 3.3) / 150 = 11.3 mA typ, about 6 mA at Vf max, 19 mW. All below the 30/25 mA
  continuous ratings (lines 63, 71). Values are tuned at fit.
- **Several lenses lit:** they share the colour's resistor, so the current divides. Safe, dimmer.
- **Sneak paths:** none. An unlit lens has a floating anode; its diodes see no reverse voltage
  above the colour-line differences (below VR 5 V, line 65).

**Pins:** HID 4 (2 I2C + 2 theme selects) plus the 6 code inputs (R5.2).

| Alternative | Pins | Why not the default |
| :--- | :--- | :--- |
| A1: 16 (or 12) direct HID select pins, no expander | 12-16 + 2 theme selects | HID total rises to 98-102 of 90 (88 - 2 I2C + 12 or 16 selects): over budget (R6.3) |
| A2: 4-to-16 active-low decoder (74HC154 class [G]) | 4 + 1 enable + 2 | Hardware one-hot, but no existing part or local datasheet; part chosen after test |
| A3: I2C expander (recommended) | 2 + 2 | Existing part, local datasheet, dark at power-on, any lens pattern from firmware |

### 5.2 Output code header (E19 Item 35)

- 6x3 2.54 mm block (OPT-CODE-0 to -5): column 1 `3V3_ENIG` bussed, column 2 `OUT_CODE_n_N`,
  column 3 GND bussed; one shunt per row.
- Shunt 2-3 (GND) = bit 1; shunt 1-2 (3V3) = bit 0; no shunt = bit 0 (HID weak pull-up).
- 1 kohm `ERJ-2RKF1001X` between each centre pin and its HID pin (`OUT_CODE_n_N_PIN`).
- Firmware reads the 6 inputs (weak pull-ups enabled), maps the 64 codes to lens and theme, and
  drives the expander and `OUT_PRESSED_N`/`OUT_SHIFT_N`. The mapping is firmware.
- Placed at the right edge of the Output area, beside the Output display, reachable from L4.

### 5.3 Six-bit bar displays (E19 Items 36, 43)

- **Two THT bar displays**, one at the right edge of the Input area and one at the right edge of
  the Output area, inserted from L4 and soldered after manufacture (Item 43 (a)).
- **Generic footprint assumption [G]:** 10-segment bar graph in a DIP-20 body, 2.54 mm pitch,
  7.62 mm row spacing, separate anode and cathode per segment. Segments 1-6 used, 7-10 NC. A
  turned-pin DIP-20 socket uses the same holes. Check the pin map of the part bought; a reversed
  part only sees 3.3 V reverse, inside a typical LED VR of 5 V [G], so turn it round.
- **Segment current:** anode through `ERJ-2RKF3300X` 330 ohm from the display supply jumper:
  (3.3 - 2.0) / 330 = 3.9 mA at an assumed 2.0 V Vf [C/G]; value set at fit.
- **Input display:** cathodes on 6 HID pins `IN_DISP_{0..5}_N`, LOW = lit = bit 1, showing the
  6-bit code firmware generates from a key press. During configuration the weak pull-up keeps it
  dark. Firmware sets a drive strength of at least 8 mA [G].
- **Output display:** cathodes wired to the code header centre nodes `OUT_CODE_{0..5}_N`. A GND
  shunt lights the segment through the shunt; 3V3 or no shunt leaves it dark. 0 HID pins, and it
  shows the jumper value even with the HID unconfigured. Alternative: HID-driven (+6 pins, 94 of
  90: over budget).
- `150060VS75000` (line 138) is no longer the display part.

### 5.4 Per-key LED mounting test (E19 Item 41)

The owner will test several mountings before choosing; parts are chosen after test. Separate key
sites are used, because a dual footprint at one site would overlap: an aperture, top-face pads and
THT holes all need the same spot under the switch's LED window.

| Column of each 3 x 4 region | Mounting | Footprint |
| :--- | :--- | :--- |
| 1 (4 keys) | Reverse-mount SMD on L1, shining through an aperture into the LED window | Aperture plus 4 pads on L1. Reference package SK6812MINI-E class, 3.2 x 2.8 x 1.78 mm [D: `Adafruit-4960_SK6812MINI-E_REV02_EN.md` line 476]; aperture size from its PDF drawing at capture |
| 2 (4 keys) | Top-mount SMD on the L4 user face inside the switch recess, hand-soldered | 4 pads on L4; LED envelope 1.6 x 1.7 mm max body, 0.6 mm max tall, centred at (0, +5.05) (owner's Cherry drawing, E22; provisional, caliper check OA-1). r6 assumed 1.0 mm; 0.6 mm replaces it. SK6812MINI-E class (1.78 mm) is reverse-mount only |
| 3 (4 keys) | THT LED through the switch's LED window, from L4 | MX RGB-variant LED cut-out (E20 R5-1 default): lead holes at (-1.27, +5.08) and (+1.27, +5.08) from the switch centre [G] suit a 2-lead LED; for a 4-lead RGB part the footprint is a 4-hole row centred on the cut-out, pitch to suit the part chosen after test. If the MX2A shows no lead opening (OA-1, M2), column 3 becomes a second reverse-mount column |

- Every site of a region is wired to that region's per-key channels, whatever its mount type.
- Generic 4-pin symbol: common anode + R, G, B for plain families; VDD, DIN, GND, DOUT for K4.
- All columns sit at the south position (Entry 1), clear of the socket on L1 (R5.5).

### 5.5 Key site (E19 #6, Item 33)

Kailh-style MX hot-swap sockets on L1 (machine-assembled); switches pushed in by hand from L4.

| Feature | Position from switch centre (mm) | Source |
| :--- | :--- | :--- |
| Centre post hole | NPTH 4.0 at (0, 0) | KiCad `SW_Cherry_MX_1.00u_PCB` lines 236-242 |
| Locating pegs | NPTH 1.7 at (-5.08, 0) and (+5.08, 0) | Same file lines 229-249 |
| Switch contact 1 | (+2.54, -5.08) | Same file lines 250-257 (footprint origin) |
| Switch contact 2 | (-3.81, -2.54) | Same file lines 258-265 |
| Socket holes | NPTH 3.0 at both contact positions | Repo `SW_PG151101S11.kicad_mod` lines 11-12, socket mirrored onto L1 |
| Socket pads | SMD 2.55 x 2.5 at socket (-6.725, -1.27) and (+6.725, +1.27); socket origin at the contact midpoint (-0.635, -3.81) | Same file lines 13-14 |
| Grid | 19.05 x 19.05 | Cherry MX2A datasheet; KiCad keycap outline |
| LED window | Centred at (0, +5.05 +/-0.1); SMD LED envelope 1.6 x 1.7 x 0.6 mm max | Owner's Cherry drawing (E22, D13-D15 below); provisional, caliper check OA-1 (M1) |
| Switch-face keep-out | 14 x 14 square centred on (0, 0), switch face (L4) only | Owner's Cherry drawing (E22, D12 below) |

Axes follow KiCad: +X right, +Y down (south), viewed from the switch side. The KiCad file origin is
contact 1; the centre post is at file (-2.54, +5.08), and the table subtracts it. KiCad path:
`%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Button_Switch_Keyboard.pretty\` (9.0
identical). No Kailh or hot-swap footprint exists in the installed KiCad library; the repo footprint
`src/Electronics/Library/SamacSys_Parts.pretty/SW_PG151101S11.kicad_mod` (`PG151101S11`) covers it.
**E20 default:** the owner states the MX2A matches standard MX; the key site uses the MX RGB-variant
(LED cut-out) geometry with the Kailh hot-swap socket above. **E22:** the owner's Cherry drawing
(below) now gives the hole pattern and the SMD-LED position; the caliper check (OA-1, R12) confirms
it on the MX2A; only a measured difference changes the footprint.
Switch `MX2A-71NB` (Cypher-Input `Design_Spec.md` line 133) is the PCB-mount, 5-pin version
(centre post, two contacts, two plastic pegs), so the peg holes are needed
[D: `design/Datasheets/Cherry-MX2A SILENT RED-datasheet.md` lines 133-134]. 45 cN, bounce < 1 ms,
rated 10 uA to 10 mA, so the MAX10 weak pull-up current suits it [D/M]. The local MX2A datasheet
gives no footprint dimensions.

#### 5.5.1 Owner's Cherry drawing (E22, OA-1)

Source: `cherry-mx-exact-dimensions-with-smd.webp` in this folder (owner, E22, OIL:848): Cherry
"MX1A-xxNA / MX1A-xxNB", Sheet 2 of 2, Rev. 00, "Schliesser 1-polig / normally open single pole",
with the SMD-LED symbol. It is an MX1A drawing, not MX2A. Mechanical and electrical data: Cherry
specification TS-M0050 (cited on the sheet; not held locally). Dimensions in mm, read from the
figure by Morgan. Drawing axes in the PCB layout view: +X right, +Y up, origin at the centre hole,
viewed in direction "A" (from the switch side, looking down onto the PCB).

| Ref | Value (mm) | View | Meaning as drawn | PoC use |
| :--- | :--- | :--- | :--- | :--- |
| D1 | 11.6 | Side view, left | Switch bottom face (PCB top) to top of housing | Context |
| D2 | 11 | Side view, right-hand dimension | PCB top to a housing level about 0.6 below the D1 line. Ambiguous: the sheet does not name the feature (probably the flat top of the upper housing beside the stem guide) | Context; ambiguous |
| D3 | 3.6 | Side view | Stem top above the D1 line; stem top about 15.2 above the PCB [C] | Keycap clearance context |
| D4 | 5 | Side view | PCB top to the plate top face | Context; the PoC plan has no plate |
| D5 | 1.5 | Side view | Plate thickness, so the plate spans 3.5-5.0 above the PCB [C] | Context |
| D6 | 3.3 +/-0.4 | Side view | Pin tips below the switch bottom face (PCB top): 2.9-3.7 [C] | OA-1 M4, provisional |
| D7 | 2.9 | Side view, right (sectioned) | Below the PCB top. Ambiguous: the sheet does not name the feature; most likely the centre-post tip [G] | Caliper check (OA-1 M4) |
| D8 | Square 15.6 | Top view | Housing outline | Leaves 3.45 between switches on the 19.05 grid [C] |
| D9 | Dia 4 +0.1/0 | PCB layout | Centre hole at (0, 0) | Matches NPTH 4.0 (R5.5) |
| D10 | Dia 1.5 +/-0.05 | PCB layout | Contact holes at (-3.81, +2.54) and (+2.54, +5.08) | Positions match R5.5; the Kailh socket's NPTH 3.0 replaces the 1.5 holes |
| D11 | Dia 1.7 +0/-0.05 | PCB layout | Pegs at (-5.08, 0) and (+5.08, 0), "Nur bei MX1A-xxNB / at only MX1A-xxNB" | Matches NPTH 1.7; needed (`MX2A-71NB` is a pegged NB type) |
| D12 | Square 14 (dash-dot) | PCB layout | "In diesem Bereich keine weiteren Bauteile / in this area no further components", centred on (0, 0) | Switch face (L4) keep-out: only the per-key LED of R5.4 inside it |
| D13 | X 0 +/-0.1, Y -5.05 +/-0.1 | PCB layout | SMD-LED centre ("Position fuer SMD-LED"), south of the centre hole, opposite the contacts | LED window (0, +5.05) in KiCad axes |
| D14 | 1.6 max (X), 1.7 max (Y) | PCB layout | SMD-LED body footprint | Column 2 envelope (R5.4) |
| D15 | 0.6 max | Detail circle | SMD-LED height above the PCB | Column 2 maximum LED height (OA-1 M3) |
| D16 | +/-0.05 | Note "Freimasstoleranz" | Tolerance unless otherwise specified | Applies to D1-D11 where no tolerance is shown |
| D17 | - | Notes | Base material FR4 (PC board), drilled; face plate (Tastenrahmen) only on MX1A-xxNA; socket natural, cover transparent | Context |

Reconciliation with r6 R5.5 (all provisional, caliper check OA-1):

- **Sign convention:** the drawing has +Y up (towards the contacts); KiCad has +Y down. Flipping Y
  gives contacts at (+2.54, -5.08) and (-3.81, -2.54) and the LED at (0, +5.05): the contacts match
  the KiCad file used in r6 exactly.
- **LED window 5.05 versus 5.08:** r6 used 5.08 [G]. The drawing gives 5.05 +/-0.1, so the 0.03 mm
  difference lies inside the tolerance. r7 centres the LED window and the column 1 and column 2 LEDs
  on (0, +5.05); the column 3 THT holes keep their r6 row at +5.08 (next bullet).
- **THT lead holes:** the drawing is the SMD-LED version and shows no THT LED holes. The r6 holes at
  (-1.27, +5.08) and (+1.27, +5.08) stay [G] until OA-1 M2.
- **Top-mount height:** column 2 is limited to 0.6 mm tall and 1.6 x 1.7 mm (D14, D15), replacing
  the r6 1.0 mm assumption. Reverse-mount (column 1) has no such limit, because its LED sits on L1.
- **Keep-out:** D12 applies to the switch face, L4 on the PoC. The Kailh `PG151101S11` socket and
  its SMD pads at about +/-6.725 sit on L1, the opposite face, so they do not violate it. Its NPTH
  3.0 holes replace the plain 1.5 contact holes. No test point, bias header or other part goes on
  L4 inside the 14 x 14 square.
- **MX1A versus MX2A:** the owner's switch is `MX2A-71NB`. The hole pattern is believed common to
  the MX family [G]; the paper fit check (OA-1 M5) confirms it.

**Is it useful as an initial document?** Yes. It gives the hole pattern with tolerances, the
SMD-LED position and envelope, and the switch-face keep-out, which is enough to draw the key site.
It does not give the LED cut-out edges in the housing, the THT lead openings or the MX2A
differences; those stay with the calipers.

### 5.6 Entry bank and damping leg (E19 #4, Item 38; E20 R5-3; E22 R6-1)

Background is in `clarifications-r5.md` K1.1. E20 withdraws the r5 default: no wet (liquid
electrolyte) electrolytic capacitor is used on the PoC. E22 (OIL:846) clarifies that the owner's
tantalum is a tantalum polymer, KEMET KO-CAP (T520 / T530), which he does not regard as an
electrolytic.

**Polymer tantalum facts (E22 R6-1).** No KEMET datasheet is held locally and no web search is
allowed, so every statement in this paragraph is general knowledge [G] unless tagged otherwise.

- **Construction [G]:** a porous sintered tantalum anode; a Ta2O5 dielectric grown on it by
  anodising; a conductive-polymer cathode (a PEDOT-type polymer) in place of the MnO2 of a
  standard solid tantalum; then carbon and silver layers, a lead frame and a moulded case. KO-CAP
  is KEMET's name for this family ("KEMET Organic Capacitor"). T520 is the standard polymer series;
  T530 is the multi-anode, ultra-low-ESR series.
- **Classification, stated honestly:** by name and by standard it is still a solid-electrolyte,
  that is electrolytic, capacitor: the conductive polymer is the "solid electrolyte" [G]. From
  memory, IEC 60384-24 covers "fixed tantalum electrolytic surface mount capacitors with conductive
  polymer solid electrolyte" [G, unverified]. The local TPS757 datasheet also names "solid tantalum
  electrolytic" as a capacitor type [D: `tps757-datasheet.md` line 1930]. It has no liquid
  electrolyte, so it has none of the wet-electrolytic dry-out, venting or leakage failure modes
  [G]. The owner's rule rests on the environments the device may be exposed to (OIL:779, 782); the
  usual environmental objections to electrolytics are exactly those liquid-electrolyte modes [G].
  So: by label it is an electrolytic; by the environmental hazard behind the owner's rule, it is not.

How the repo statements apply to polymer (context only; the PoC is not bound by them):

| Source | What it says | Applies to polymer tantalum? |
| :--- | :--- | :--- |
| DEC-030 (`design/Design_Log/DEC-030_5v-main-backup-switchover-transient-fix-r14-r30-c35.md`) lines 42-44 | MnO2 tantalum `T495X107K025ATA150` rejected: 150 mohm x 3 A = 450 mV, beyond the 312 mV budget; MnO2 short-circuit failure mode unsafe in a low-impedance supply | Mostly not. Polymer ESR is far lower (tens of mohm or less [G]), and the polymer cathode supplies no oxygen, so the MnO2 ignition mode does not occur; a polymer part usually fails short but benign, often self-clearing [G] |
| Controller DR-CTL-19, `design/Electronics/Controller/Design_Spec.md` line 77 | Controller C20: no electrolytics or tantalum; ceramic X7R only, per the certification standard | By its wording yes, polymer is a tantalum. Its scope is Controller C20 only |
| `design/Standards/Certification_Evidence.md` line 368 | Derating-table row: electrolytic capacitors "Not used in this design (all ceramic and film)" | A statement of fact, not a ban. A production use would make it untrue, so it would need updating (CD-18) |

Remaining cautions for polymer tantalum [G]:

- **Polarity:** polarised; reverse voltage destroys it. Position B sits after the OPT-PROTECT
  reverse-polarity path, so a reversed banana lead does not reach it. Mark the polarity clearly on
  the footprint silkscreen.
- **Voltage derating:** typically about 10% at 10 V rated or below and about 20% above 10 V,
  against about 50% for MnO2 [G]. The 5 V hub needs at least a 10 V part (below).
- **Moisture:** moisture sensitive, typically MSL 3; bake before reflow if the bag is open beyond
  its floor life. ESR and leakage drift at high humidity.
- **Leakage:** higher than a ceramic, typically tens of uA at rated voltage [G]; negligible on a
  bench-powered PoC.
- **Surge current:** check the datasheet surge rating; the series R on position B limits the
  hot-plug surge (below).

- **Entry bank (unchanged):** 5x 10 uF X7R 50 V 1206 `CL31B106KBK6PJE` (line 109) in a star/spoke
  at the 5 V entry hub (copy of GRS `design/Standards/Global_Routing_Spec.md` lines 160-164; Entry
  17 item 4).
- **Why a leg is needed:** the all-MLCC bank plus about 1 uH of bench lead forms a lightly damped
  LC: Z0 = sqrt(L/C) = 0.14 ohm, f0 about 22.5 kHz for 50 uF [C]. The simulated hot-plug peak with
  no leg is 7.85-9.28 V on a 5 V step (table below) [C], above the -0.3 V to 6 V absolute maximum
  of the PoC LDO `TPS75733KTTRG3` input [D: `tps757-datasheet.md` line 55]. `SMBJ18A-Q` (18 V
  standoff, line 54) does not clamp in that range.
- **Default, position A fitted: all-ceramic R-C damping leg.** Hub (`BULK_STORE_NODE`) -> Rd
  (damping resistor) -> `STORE_DAMP_A` -> capacitors to GND, all inside the P section beside the
  star.
  - C: 8 x 47 uF 35 V X7R 2220 `CGA9N1X7R1V476M230KC` (line 43; existing PM/CTL part). About
    42.3 uF each, using the 10% DC-bias loss DR-CTL-19 gives at 12 V as a conservative figure at
    5 V: 338 uF nominal, 270 uF at -20% tolerance, so at least 5.4x the bank [C].
  - Rd: 0.12 ohm, 2512, one part. The sweep shows 0.10-0.15 ohm all work and 0.12 ohm gives the
    lowest worst-case peak [C]. Part chosen after test; the BOM has no 0.10-0.15 ohm part (the
    nearest are 10 mohm, line 75, and 10 ohm, line 87).
  - Rd carries only the hot-plug transient: about 3-4 mJ per plug-in, no DC current, no DC loss
    [C].
  - 9 parts; about 340 mm^2 [C].

| Bench lead L | Lead R | No leg | Leg, nominal C | Leg, worst-case C |
| :--- | :--- | :--- | :--- | :--- |
| 0.5 uH | 20 mohm | 8.65 V | 5.50 V | 5.47 V |
| 1 uH | 20 mohm | 9.01 V | 5.46 V | 5.50 V |
| 2 uH | 20 mohm | 9.28 V | 5.72 V | 5.86 V |
| 1 uH | 50 mohm | 7.85 V | 5.00 V | 5.00 V |
| 2 uH | 50 mohm | 8.37 V | 5.00 V | 5.14 V |

Simulation [C]: ideal 5 V step, no load, 4 ns Euler step; bank 50 uF nominal (40 uF worst case);
leg 338 uF nominal (270 uF worst case) behind 0.12 ohm.

- **Sizing check [C]:** 6 capacitors give 5.69 V at 1 uH but 6.18 V at the 2 uH worst case, over
  6 V; 5 capacitors give 5.86-6.39 V. Hence 8. The margin is thin (0.14 V) only at 2 uH / 20 mohm /
  -20%: keep the bench leads to about 1 m or less (roughly 1 uH per metre of lead pair [G]). The
  ideal-step peak inrush is 28-50 A; the real bench supply and plug contact limit it.
- **Position B: polymer-tantalum leg (E22 R6-1).** EIA 7343 footprint with its own 1206 series-R
  position, hub -> series R -> `STORE_DAMP_B` -> capacitor to GND. Adds about 70 mm^2 (about
  410 mm^2 for A plus B). Default (owner M-4: fit by default, remove later; A and B are parallel
  options, not mutually exclusive): **fitted** with the owner-named KO-CAP part once he names it
  (R7-1); DNF until then. The PoC is not bound by DR-CTL-19 or DEC-030; production use stays a later
  DEC (CD-18).
  - **ESR cannot replace the series R [C].** Same simulation as the table above (1 uH and 2 uH
    leads, 20-50 mohm), B only, with the capacitor ESR as the only resistance: 10 mohm gives
    6.64-7.93 V, 45 mohm 5.58-6.86 V, 70 mohm 5.27-6.40 V, all worse than the 0.12 ohm optimum.
    Keep the 1206 series R and set it to about 0.12 ohm minus the capacitor ESR at 100 kHz.
  - **Never fit B with a 0 ohm series link while A is fitted [C].** A + B with B at 10 mohm total
    gives 5.73-6.77 V, worse than A alone (up to 5.86 V): the low-ESR leg rings against the bank and
    leg A. With B at 70 mohm total: 5.00-6.10 V; at 100 mohm: 5.00-5.91 V; at 0.12 ohm: 5.00-5.82 V,
    slightly better than A alone.
  - **B alone (330 uF behind 0.12 ohm total):** hub 5.00-5.89 V, about the same as A alone
    (5.00-5.86 V). Smaller B:
    220 uF gives 5.01-6.34 V and 150 uF 5.41-6.83 V, so a B-only capture below 330 uF needs short
    bench leads (about 1 uH or less). Capacitor B itself peaks at 5.0-5.4 V at 330 uF and up to
    6.2 V at 150 uF. Ideal-step peak current in leg B is about 16-35 A (limited in practice by the
    bench supply and the plug contact).
  - **T520 versus T530 for this use:** the leg is a damper, so its job is to absorb energy in a
    resistance near Z0. T520 (standard polymer, ESR typically about 25-70 mohm at this size [G])
    supplies part of that resistance itself, so its series R is about 0.05-0.1 ohm. T530
    (multi-anode, ESR typically 5-10 mohm [G]) needs nearly the full 0.12 ohm externally; its ultra-low
    ESR is wasted here and makes a mis-fitted 0 ohm link worse. **Prefer T520.**
  - **Target spec (for the owner's part choice; Squad checks the named part against it):**

| Parameter | Target | Reason |
| :--- | :--- | :--- |
| Family | KEMET KO-CAP polymer tantalum, T520 preferred (T530 acceptable with a larger series R) | Owner E22; damper use |
| Case | EIA 7343 (7343-31 or 7343-43; height is not critical in the P section, which is not under a module) | Matches the position B footprint |
| Capacitance | 330 uF (like-for-like with position A, 338 uF nominal) | Simulation above; below 330 uF needs short leads for a B-only capture |
| Rated voltage | 10 V minimum; 16 V preferred if offered at about 330 uF [G: may not exist at this case size] | Capacitor peak 5.0-6.2 V [C]; 10 V derated by about 10% [G] is about 9 V |
| ESR (100 kHz) | 0.12 ohm or less; preferred window about 25-100 mohm | Series R = 0.12 ohm minus ESR; total leg resistance never near 0 ohm with A fitted |
| Series R | 1206, value = 0.12 ohm minus the named part's ESR, rounded to the nearest available value; part chosen after test | Rd optimum (sweep above) |
| Moisture | MSL as stated by the datasheet; bake before reflow if required | [G] |

- **Captures (A/B):** default A + B (both fitted once B is named); A only (remove B's series R); B
  only (remove A's Rd); no leg (remove both, bench at 2.5 V).
- **Alternatives checked, not chosen:**
  - Controlled-slew entry: the existing eFuse `TPS259804ONRGER` (line 91; dVdt control and a
    16.9 V OVLO, `design/Datasheets/TPS25980-datasheet.md` lines 72, 99) would remove the hot-plug
    step, but it changes what is tested (the copied entry bank) and adds a VQFN-24 with its set-up
    parts. Kept as a production follow-up idea (R11.1).
  - Clamp: no existing part clamps below 6 V: `SMBJ18A-Q` (line 54) is 18 V, `1.5SMBJ36CA`
    (line 55) is 36 V, and the TPD parts (lines 51-53) are ESD arrays only.
  - Film: allowed by Certification_Evidence line 368, but none is in the BOM; 270 uF of film is a
    box many times the size of the ceramic leg, and it still needs Rd [G].
- **No-leg comparison capture:** remove Rd and set the bench to 2.5 V before the hot-plug; the
  peaks then stay at or below 4.64 V [C], inside the 6 V limit.
- **Probes:** `TP-P-RAW`, `TP-P-STORE`, `TP-P-DAMP-A` (capacitor side of Rd) and `TP-P-DAMP-B`,
  each with adjacent GND, for hot-plug scope captures with and without the leg.

### 5.7 Micro-B programmer port for the JTAG bridge (E19 Item 45; E20 Item 45, R5-2)

- **Decision (E20):** Micro-USB, that is a Micro-B receptacle, USB 2.0 device side, for the
  on-board FT232H JTAG bridge. The owner has the A-to-Micro-B cable. The FT232H stays self-powered
  (DEC-102). The r5 Type-C option and its configuration-channel parts are withdrawn.
- **Why not Type-A (stated once):** a Type-A receptacle on a device needs an A-to-A cable. The USB
  specification defines no A-to-A cable assembly, because a passive one ties two hosts' VBUS
  outputs together; the A-to-A leads on sale are either non-compliant passive leads or active
  bridge cables with a USB device chip inside [G]. A Micro-B device receptacle avoids this.
  `48406-0003` (line 112) stays the Controller's host-side Type-A part.
- **Production context:** the programmer is embedded on the system power domain and only D+/D-
  reach the CM5; "USB connection is entirely internal" (`design/Electronics/Cypher/Design_Spec.md`
  lines 647-650). No connector question exists there; Micro-B is a PoC-only choice.
- **Part (approved by the owner, E22 R6-2, OIL:847):** GCT `USB3076-30-A`, Micro-B receptacle with SMD contacts and
  through-hole shell tabs. Chosen because KiCad ships its stock footprint
  `USB_Micro-B_GCT_USB3076-30-A` in `%ProgramFiles%\KiCad\10.0\share\kicad\footprints\Connector_USB.pretty\`
  (description line 6, "GCT Micro USB"); the through-hole shell tabs resist cable strain on a bench
  board; and GCT already supplies `USB4135-GF-A` (line 62). It is a new MPN, now approved for the
  PoC. Owner supplier PNs: DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB
  `C6007475` (R7.2). Recorded in this proposal only; the production BOM is untouched.
- **Pinout:** 1 VBUS -> `USB_VBUS_SENSE` divider only (never powers the board); 2 D- -> `USB_DM`;
  3 D+ -> `USB_DP`; 4 ID -> NC (device side); 5 GND -> `USB_GND`; shell -> `USB_SHIELD` (G3).
- **Placement:** J section at the far right, on L1 (solid GND reference, K1.6), at the board
  edge. Short 90 ohm D+/D- pair to the FT232H [G], `TP-J-USB-DP`/`-DM` as low-stub pads, ESD from
  the existing `TPD2E2U06DRLR` (line 52) or `TPD4E05U06QDQARQ1` (line 53) at the connector.

### 5.8 ID straps and DEV straps (E19 Item 46, M-13; E20)

- **ID straps:** 3 per module ("module ID0-ID2 on J1"; module R2 (Entry 21 update) Section 21), 6
  headers. Each is a strap header (R4.3): 3V3 / signal / GND with 1 kohm in series.
- **Series resistor, recommended:** if firmware drives an ID pin as an output against the strap,
  the current is 3.3 V / 1 kohm = 3.3 mA, inside the 25 mA absolute maximum [M]. LOW level:
  3.3 x 1k / (1k + 7k) = 0.41 V, below VIL 0.8 V [C]; still 0.64 V with an extra 10 kohm module
  pull-up in parallel [C]. Always fit a shunt.
- **`DEV_OE` / `DEV_CLRn` straps (E20; module R2 CR-8, CR-9):** module R2 brings both to J1
  (module R2 (Entry 21 update) Section 21). The module fits a 10 kohm pull-down on `DEV_OE` and a
  10 kohm pull-up on `DEV_CLRn` (module R2 (Entry 21 update) Section 20, CR-8 and CR-9). Each pin is
  plain user I/O unless the Quartus image enables the function: then `DEV_OE` LOW tri-states all
  I/O and HIGH lets outputs behave as programmed, and `DEV_CLRn` LOW clears every register
  [G; the local MD does not state which functions need enabling in Quartus, lines 409-410]. The owner keeps `DEV_CLRn` as
  reset and drives `DEV_OE` from "CM5 stably powered" in production (E19 M-13, owner log line
  730); the PoC has no CM5.
- **PoC circuit:** the PoC baseline dedicates both pins on both modules (E19 M-13). On the HID they
  take 2 of the 4 J1 spares in the module R2 fit, which leaves 2 HID spares (R6.3); the USM has
  ample spares (R6.2). The carrier gives each a DEV strap
  header (R4.3 DEV variant): outer pins direct to `3V3_ENIG` and GND, 330 ohm `ERJ-2RKF3300X` from
  the centre to the contact, test point on the contact side. A standard bias header cannot be
  used: its 10 kohm pull-up against the module's 10 kohm `DEV_OE` pull-down gives 1.65 V, an
  invalid level [C].
- **Numbers [C]:** GND strap against the 10 kohm pull-up: 0.105 V; 3V3 strap against the 10 kohm
  pull-down: 3.19 V; firmware driving against a strap: 10 mA, below the 25 mA absolute maximum
  [M].
- **Default: `DEV_OE` shunt 1-2 (3V3, outputs enabled); `DEV_CLRn` no shunt (module pull-up,
  running).** With the function enabled and no shunt, the module's 10 kohm pull-down would hold
  `DEV_OE` LOW and tri-state every I/O. Removing the `DEV_OE` shunt (or fitting 2-3) reproduces the
  production "CM5 not yet powered" state, so the PoC can test it. `DEV_CLRn` 2-3 holds the
  registers clear (a manual reset). With both functions dedicated, each module has 90 user I/O
  instead of 92 [M line 507]; the PoC budget counts them as straps, not functional pins (R6).

### 5.9 Dimmer and wake replay isolation (E19 Item 8)

- The dimmer is user hardware (Entry 9 POC-DIMMER), not a test stimulus: MIC1555 `MIC1555YM5-TR`
  (line 99) with RV1 `3310P-001-503L`, full 1-99% span, seven large tuning pads.
- OPT-DIM-STIM (external PWM input) is removed: firmware supplies every test signal, and the
  RV1 sweep already covers 1-99%.
- OPT-DIM-ISO: an `ERJ-2GE0R00X` 0 ohm (line 242) on enlarged pads between `DIMMER_PWM_N` and the
  USM pin, with a test point on each side. Remove it to replay a recorded PWM from a digital probe
  with no contention. OPT-WAKE-ISO does the same for `WAKE_N`.

### 5.10 `ENC_ACTIVE_N` (E19 #8, #12, Items 9, 12)

- Straight trace from a HID user I/O to a USM user I/O. No jumper, no 0 ohm.
- Active-low. Firmware form (a): LOW while any key is held (HID firmware generates; USM firmware
  consumes, runs the timeout and wakes by enabling/disabling the theme PWM).
- `TP-HU-ENC-ACTIVE-N` with adjacent GND.
- **One 1x3 bias header, recommended:** the owner named pull-up testing as possibly the only thing
  the hardware cares about. Costs about 71 mm^2. No shunt: USM firmware pull-up holds idle HIGH.
  1-2: idle defined by 10 kohm even if both firmware pull-ups are off or the HID is unpowered.
  2-3: forces "active" whenever the HID pin is tri-stated, to test the no-timeout path. HID
  driving HIGH into the 1 kohm draws 3.3 mA (safe). During HID configuration its weak pull-up
  reads idle HIGH, so an unconfigured HID never signals activity. Since E20 it is one of the 91
  standard pull-select headers (R4.3), not a special case.

### 5.11 JTAG TCK/TMS termination (E20 M-6; E22 M3-2, M3-3)

**Context:** the on-board bridge drives TCK and TMS through the `SN74LVC2G125DCUR` buffer (line
189; about 15 ohm output, Cypher `Design_Spec.md` line 656) as a star: one branch to the USM
module and one to the HID module (R2.2). TDI and TDO are point-to-point hops (bridge -> U -> H ->
bridge). The J -> H branch is likely 100-200 mm long [P], beyond the critical length of about
75 mm for a 1 ns edge [G], so it must be terminated.

**XJTAG guidance (owner's link, E20 Squad notes):** 68 ohm + 100 pF in series to GND as close as
possible to where TCK enters the last device; 10 kohm pull-ups on TDI and TMS; on TDO a 10 kohm
pull-up plus 22 ohm in series near the pin.

**What the RC does (fact for the owner):** it is AC termination. During an edge the 100 pF looks
like a short, so the line end sees about 68 ohm, close to the trace impedance, and absorbs the
arriving edge instead of reflecting it. Without it, a reflection can add a second threshold
crossing to a TCK edge, which the TAP clocks twice (double clocking). Between edges the capacitor
blocks DC, so it neither fights the module TCK pull-down nor loads the driver. It does not speed
the edge up and does not remove delay to later devices: delay is set by trace length (about
6.7 ps per mm on FR-4 [G]), and every device on the TCK line is clocked by the same edge.

**Module side (module R3 Section 13 fits the TCK RC; values per module R4 Item M3-3):** module R3
Section 13 keeps the TCK 10 kohm pull-down and the TMS/TDI 10 kohm pull-ups, and fits the TCK RC
at the module TCK pin (75 ohm `ERJ-2RKF75R0X`, Consolidated line 141, + 100 pF
`C0402C101K3RACAUTO`, line 46; footprint marked "68 ohm per XJTAG"). E22 (OIL:851) approves 68 ohm
if better, so module R4 Item M3-3 fits 68 ohm + 100 pF on both modules (candidate
`ERJ-2RKF68R0X`, not in the BOM, OIL:871-873). The carrier adds no pulls (CR-7). The two TCK
pull-downs in parallel give 5 kohm, 0.66 mA when TCK is HIGH, well inside the buffer's 24 mA [C];
the RC capacitor blocks DC, so it does not change that figure.

**68 ohm versus 75 ohm, and longevity (E22 M3-3) [C]:** with the 2.06 V incident step of the
default fit, the first step at the module pin is 2.37 V with 68 ohm and 2.47 V with 75 ohm; tau is
6.8 ns and 7.5 ns. Both cross VIH 1.7 V once and settle to the same 3.3 V. The pin never exceeds
3.3 V with either value, so there is no difference in pin stress and none in longevity. 68 ohm is
closer to the trace impedance (about 50 ohm [P]): reflection coefficient (68 - 50) / (68 + 50) =
0.15 against (75 - 50) / (75 + 50) = 0.20. 68 ohm is therefore slightly better, as XJTAG
recommends.

**Star topology:** in a star every branch end is an end device, so the XJTAG rule puts the RC on
both modules. Each module is the end of its own TCK branch, so 0 ohm branches with the RC fitted
on both modules are XJTAG-correct; that is the TCK default. Source series termination also suits
a star: a resistor per branch at the buffer makes buffer output plus series R close to the trace
impedance, the incident step doubles at the open end to a full level, and the returning
reflection is absorbed at the source [G]. That is the Cypher reference circuit (R43/R44, 33 ohm,
source about 48 ohm; `Design_Spec.md` lines 656-657), and it is why the TCK A/B alternative
exists. XJTAG puts only a pull-up on TMS, so TMS keeps source series because the PoC star is long.

| Fit | TCK branches (2) | TMS branches (2) | Module TCK RC | First step at the module pin [C] | Result |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Default** | 0 ohm `ERJ-2GE0R00X` (line 242), fitted | 33 ohm `ERJ-2RKF33R0X` (line 174), fitted | 68 ohm + 100 pF fitted on both modules (module R4 Item M3-3; owner M-4) | TCK about 2.4 V (2.06 V incident x 1.15 at the 68 ohm end), then rises to 3.3 V; TMS about 2.9-3.4 V, then settles | Clean single crossing of VIH 1.7 V on both; XJTAG end termination on TCK |
| Alternative (A/B capture) | 33 ohm `ERJ-2RKF33R0X`, fitted | 33 ohm, unchanged | Removed on both modules | TCK about 2.9-3.4 V (1.46 V incident, doubled at the open end), then settles | Clean; source series termination |
| Never (TCK) | 33 ohm | 33 ohm | Fitted | TCK only about 1.7-1.9 V, then creeps up with tau about 12 ns | At or just above VIH: double-clock risk |
| Never (TMS) | Any | 0 ohm | Not applicable (TMS has a pull-up only) | TMS first peak about 4.6-5.1 V; falling-edge undershoot about -1.3 to -1.8 V | Above the 4.12 V DC maximum [M line 570] and above 4.57 V, the top row of the overshoot table [M lines 579-590]; undershoot near the -2.0 V limit [M lines 575-576] |

- **TMS 0 ohm numbers [C]** (assumptions: buffer about 15 ohm, Z0 about 50 ohm, H branch
  100-200 mm, U branch short, open ends loaded only by the module pull-up and pin capacitance):
  with 0 ohm both branches load the buffer in parallel (25 ohm), so the incident step is
  3.3 x 25 / 40 = 2.06 V, the figure the earlier r6 table used. Equal branches double it at the
  open ends to exactly 4.12 V, the DC maximum, with no margin. The PoC branches are unequal: a U
  branch whose round trip is shorter than the edge acts as a lumped load, so the H branch sees up
  to 3.3 x 50 / 65 = 2.54 V and doubles it to about 5.1 V; if both branches act as lossless lines,
  the U reflection crosses the junction (transmission 0.37) and adds about 1.5 V at the H end, up
  to about 5.7 V. With 1-1.5 ns edges, line loss and pin capacitance the PoC estimate is a first
  peak of about 4.6-5.1 V; the falling edge mirrors it to about -1.3 to -1.8 V (-0.8 V with equal
  branches). The ringing settles in about 10-15 ns, inside half the 40 ns TCK period at 25 MHz
  (module R2 (Entry 21 update) Section 13), so the problem is pin stress, not logic.
- Place the 4 branch positions (2 TCK, 2 TMS) within a few mm of the buffer outputs, one per
  branch: each buffer output fans straight into its two branch positions, so the shared stub ahead
  of them stays a few mm long. Probe at the module ends (`TP-JU-TCK`, `TP-JH-TCK`, `TP-JU-TMS`,
  `TP-JH-TMS`): with source series (TMS, and TCK in the alternative) mid-branch probes show a
  normal step-pause-step shape.
- Default parts: 2 x `ERJ-2GE0R00X` (TCK branches) and 3 x `ERJ-2RKF33R0X` (2 TMS branches and
  the bridge TDI). The alternative swaps the 2 TCK links for `ERJ-2RKF33R0X` (5 in total).
- TDI from the bridge keeps 33 ohm series as Cypher R42 (`Design_Spec.md` line 654). The TDO
  series resistors and the pulls are on the modules (below); the carrier adds nothing.
- OPT-JTAG-DAMP (R3) selects the TCK default or alternative; TMS stays 33 ohm in both. Both are
  cold changes.

**TDO series resistor (E22 M3-2, OIL:850, 853):** the owner asks whether the 22 ohm belongs at the
last device or near the TDI end. Source series damping belongs at the driving pin, here each
device's TDO, because it matches the driver to the line and absorbs the reflection that returns
to it [G]. On the PoC each module TDO drives exactly one point-to-point hop: U TDO -> H TDI
(`JTAG_USM_TDO_HID_TDI`) and H TDO -> the bridge (`JTAG_HID_TDO_RETURN`). Each hop is therefore
damped at its source by that module's own resistor at its TDO pin (module R3 Section 13 position,
fitted with 0 ohm in R3; module R4 Item M3-2 fits 22 ohm). The carrier adds nothing.

- **Part (module R4 Item M3-2):** module R4 recommends `ERJ-2RKF22R0X`, with the owner's
  `ERA-2AKD220X` as the 0402 fallback; neither
  is in the BOM (OIL:871-873), and the owner approves a new part if it is real (OIL:850).
- **`ERA-2AKD220X` facts [D: `design/Datasheets/Panasonic-ERA-datasheet.md`]:** "2A" is the 0402
  size, 0.063 W (line 362); "K" is +/-100 ppm/K and "D" is +/-0.5% (line 407: ERA2AKD, 10 to
  46.4 ohm, E24/E96); "220" is the three-figure value code, 22 ohm. It is a valid 0402 22 ohm part
  and fits the module 0402 TDO position. It does not fit an 0603 footprint (ERA-3A is 0603, line
  364); the 0603 CYP R50 value-code question (Consolidated line 178, OIL:853) is a production matter
  for later, carried as module `open-questions-r4.md` Item O4-2 (CL7 Section 3).

## 6. Pin budgets

### 6.1 Rules

- **Device [M]:** `10M04SCE144I7G` E144: 92 user I/O with the configuration pins on the module;
  89 if `DEV_CLRn`, `DEV_OE` and `CRC_ERROR` are all dedicated (MD line 507). The owner makes
  `CRC_ERROR` user I/O and keeps `DEV_CLRn` (reset) and `DEV_OE` (outputs enabled once the CM5 is
  stably powered) dedicated (E19 M-13, owner log line 730). So the PoC baseline is **90 user I/O
  per module**.
- **Module R2 keeps 92 user I/O on the connectors**; module R2 (Entry 21 update) Section 21 maps the
  HID demand to connectors (R6.3; module folder, path only).
- **E21 orientation:** the module mounts FPGA-up with its QSS sockets on module L4. In the carrier
  view (module page 1 turned 90 deg clockwise, pin-1 dot top-right) J1 faces right (power and
  JTAG), J2 up (Output-facing), J3 down (Input-facing) and J4 left (Input overflow). Both modules
  use this orientation (E19 Item 40).
- **E19 M-7 (c):** Input functions may use Output-facing contacts.
- Spare pins are margin, not demand. Every connected pin gets a test point (R4.1).
- Clock inputs (timer PWM, clock option) use the contacts nearest the FPGA clock pins (M-12). Module
  R2 (Entry 21 update) Sections 15 and 21 recommend J2 CLK0/CLK1 (positions 20-21; four
  clock-capable contacts, CLK0n/p and CLK1n/p) on the Output-facing edge. On the USM, the dimmer
  PWM and the clock option both use this group [P]; on the HID, the clock option does.

### 6.2 USM module

| Function | Dir | Pins |
| :--- | :--- | :--- |
| Theme C1-C4 x RGB | Out | 12 |
| Space, Enter (R-A) | In | 2 |
| Wake raw + conditioned | In | 2 |
| Dimmer PWM (clock-capable, J2 CLK0/CLK1) | In | 1 |
| `ENC_ACTIVE_N` | In | 1 |
| ID0-ID2 | In | 3 |
| Clock option (J2 CLK0/CLK1) | In | 1 |
| **Total** | | **22 of 90** (r4: 23) |
| Debug pads `DBG_U0..7` | In/out | 8 (from the spares) |
| DEV straps `DEV_OE_U`, `DEV_CLRN_U` | In | 2 (dedicated, E19 M-13; R5.8) |
| **Brought out** | | **32; the other 60 contacts NC (CR-5)** |

### 6.3 HID module

| Group | Function | Pins |
| :--- | :--- | :--- |
| Input | Keys: R-A 8 + 2 Shift, R-B 10 + 2 Shift, R-C 10 + 2 Shift | 34 |
| Input | `SHIFT_SEL_N` | 1 |
| Input | K2 theme inputs | 12 |
| Input | Drive group `IN_DRV_01..15` (3 x 4 scan; K2 uses 9) | 15 |
| Input | Pixel data | 1 |
| Input | K5 I2C | 2 |
| Input | `I_INHIBIT_N`, `I_READY_N` | 2 |
| Input | `ENC_ACTIVE_N` | 1 |
| Input | Input display | 6 |
| **Input subtotal** | | **74** |
| Output | Code inputs | 6 |
| Output | Lens expander I2C | 2 |
| Output | `OUT_PRESSED_N`, `OUT_SHIFT_N` | 2 |
| **Output subtotal** | | **10** |
| Support | ID0-ID2 | 3 |
| Support | Clock option (J2 CLK0/CLK1) | 1 |
| **Total** | | **88 of 90 (2 spare; PoC baseline)** |
| Dedicated | `DEV_OE_H`, `DEV_CLRN_H` straps (E19 M-13; R5.8) | 2 |
| Spares | `DBG_H0` (the module ID3 contact, not strapped on the PoC), `DBG_H1` | 2 |
| **Brought out** | | **92; none NC** |

Fit [C], per module R2 (Entry 21 update) Section 21, in the E21 carrier view:

| Module connector (carrier view) | User I/O | Input | Output | Support | Spare (module R2) |
| :--- | :--- | :--- | :--- | :--- | :--- |
| J3 (down, Input-facing) | 27 | 27 | 0 | 0 | 0 |
| J4 (left, Input overflow) | 25 | 25 | 0 | 0 | 0 |
| J2 (up, Output-facing) | 23 | 12 (M-7 (c)) | 10 | 1 (clock option, CLK0/CLK1, positions 20-21) | 0 |
| J1 (right, power and JTAG) | 17 | 10 | 0 | 3 (ID0-ID2) | 4 |
| **Total** | **92** | **74** | **10** | **4** | **4** |

Check: 27 + 25 + 23 + 17 = 92 = 74 + 10 + 4 + 4. The 4 module-R2 spares are on J1 and include
`DEV_OE`, `DEV_CLRn` and ID3. The PoC baseline dedicates `DEV_OE` and `DEV_CLRn` (E19 M-13, R5.8),
so 2 spare remain (`DBG_H0` on the ID3 contact, `DBG_H1`); both go to debug pads. Contact numbers
per net are assigned at capture from the module R2 connector maps.

**If over budget later, in this order:** drive group as a 4 x 3 scan, 13 pins (saves 2); pair each
region's two Shift contacts on one pin (saves 3; Entry 9 "one logical Shift"); drop the HID clock
option (saves 1). Rejected: a key matrix (needs diodes and departs from one key per pin, E19 Item
10); direct lens selects (A1, 98-102 pins); HID-driven Output display (94 pins).

## 7. Parts and BOM mapping

### 7.1 Rules

MPNs are copied verbatim from `design/Electronics/Consolidated_BOM.md` (line numbers) or the named
board document; none is altered and no BOM row is added. Murata is excluded. "Part chosen after
test" = the owner sources it once tests show what will be built; footprints stay generic. A
library's generic package label is not a proven pad map (G2 check). New MPNs in this proposal:
`USB3076-30-A` (Micro-B receptacle), approved by the owner in E22 (R6-2 closed; owner supplier PNs
in R7.2); the owner-named KO-CAP for damping position B (R7-1, not yet named); and the module R4
candidates (`ERJ-2RKF68R0X`, `ERJ-2RKF22R0X` with `ERA-2AKD220X` as fallback, and the carrier J2/J3
non-GP `QTS-025-01-L-D-A-K-TR`), decided in module R4 Items M3-1 to M3-3, with their supplier PNs
in module `open-questions-r4.md` Item O4-1. None is written into any
production BOM.

### 7.2 Mapping

| PoC function | Part (MPN as written) | Source | Status |
| :--- | :--- | :--- | :--- |
| Theme muxes (Input K1 and Output 4:1) | `74HC157PW-Q100,118` | line 183 | Existing |
| Wake conditioner, Output cathode-gate inverters | `NL27WZ14DFT2G-Q` | line 101 | Existing |
| Dimmer timer / RV1 | `MIC1555YM5-TR`; `3310P-001-503L` | line 99; USM `Design_Spec.md` line 242 | Existing |
| Dimmer steering diodes | `BAT54` | line 56 | Existing |
| Wake button | `B3F-1070` | line 135 | Existing (THT) |
| Lens LED | `WP154A4SEJ3VBDZGW/CA` | line 129 | Candidate; part chosen after test |
| Lens high-side P-FET | `SQ2319ADS-T1_BE3` | lines 130, 198, 209 | Existing |
| Level shifters, low-side switches | `BSS138`; `BSS138LT1G` | lines 66, 199, 210; 171 | Existing |
| Lens select expander | `MCP23017T-E/SO` | lines 136, 184 | Existing |
| Bias pull-up / pull-down, strap series, I2C pull-ups | `ERJ-2RKF1002X`; `ERJ-2RKF1001X` | lines 80; 84 | Existing |
| DEV strap series | `ERJ-2RKF3300X` | line 140 | Existing |
| Lens and display limiting | `ERJ-2RKF3300X`; `ERJ-3EKF1500V` | lines 140; 131 | Existing starting values |
| Replay isolation links | `ERJ-2GE0R00X` | line 242 | Existing |
| Entry bank | `CL31B106KBK6PJE` | line 109; GRS lines 160-164 | Existing |
| Damping leg capacitors (position A) | `CGA9N1X7R1V476M230KC` | line 43 | Existing; 8 per PoC (R5.6) |
| Damping leg Rd (0.12 ohm, 2512) | None in the BOM (nearest 10 mohm line 75, 10 ohm line 87) | - | Part chosen after test |
| Damping position B (7343 + 1206 series R) | Owner-named KEMET KO-CAP polymer tantalum, EIA 7343 (T520 preferred; target spec R5.6); series R value = 0.12 ohm minus its ESR | Not in the BOM; owner to name (R7-1) | Fitted once named (owner M-4); DNF until then; series R part chosen after test |
| 3V3 LDO | `TPS75733KTTRG3` | line 97 | Existing |
| Input protection | `LM74700QDBVRQ1`; `0ZRB0600FF1A`; `SMBJ18A-Q` | lines 96; 58; 54 | Existing candidates |
| Current shunt / monitor | `KRL6432T4-M-R010-F-T1`; `INA219AIDR` | lines 75; 100 | Existing |
| JTAG bridge, buffer, crystal | `FT232HL-REEL`, `SN74LVC2G125DCUR`, `435F12012IET` | lines 188-190 | Existing |
| JTAG TMS branch series (2) and bridge TDI series; TCK branches in the A/B alternative (2) | `ERJ-2RKF33R0X` | line 174 | Existing (R5.11) |
| JTAG TCK branch links (2, default) | `ERJ-2GE0R00X` | line 242 | Existing (R5.11) |
| USB ESD | `TPD2E2U06DRLR`, `TPD4E05U06QDQARQ1` | lines 52, 53 | Existing |
| Micro-B device receptacle | `USB3076-30-A` (GCT; KiCad stock footprint `USB_Micro-B_GCT_USB3076-30-A`) | Owner E22 (OIL:847); not in the production BOM | **New MPN, approved (R6-2 closed).** Supplier PNs (owner): DigiKey `2073-USB3076-30-ACT-ND`, Mouser `640-USB3076-30-A`, JLCPCB `C6007475` |
| Module connectors | Carrier J1, J4: `QTS-025-01-L-D-A-GP-K-TR` (guide posts); carrier J2, J3: non-GP `QTS-025-01-L-D-A-K-TR` per module R4 Item M3-1; module sockets `QSS-025-01-L-D-A-GP-K` | Lines 248, 164; module R3 Sections 17-18 | Existing (GP and QSS); J2/J3 candidate is a new MPN decided in module R4 (supplier PN: module `open-questions-r4.md` Item O4-1; fallback: the line 248 GP part) |
| Hot-swap socket | `PG151101S11` | Cypher-Input `Cypher_Input_26_Char_Design.md` line 89 | Existing |
| Key switch | `MX2A-71NB` | Cypher-Input `Design_Spec.md` line 133 | Existing; geometry provisional from the owner's Cherry MX1A drawing (E22, R5.5.1), caliper check OA-1 |
| Per-key LEDs (all mount types) | None (DR-CYPI-06 placeholder, Cypher-Input line 134) | - | Part chosen after test; generic footprints |
| Addressable pixel (K4) | SK6812MINI-E datasheet only | `design/Datasheets` | Part chosen after test |
| PWM controller (K5) | PCA9685 datasheet only | `design/Datasheets` | Part chosen after test |
| Bar displays | None | - | Part chosen after test; DIP-20 footprint |
| 1x3, 1x2, 6x3 headers and shunts | None (nearest 2.54 mm: `PH1-05-UA` line 128, `RS1-05-G` line 118) | - | Generic 2.54 mm; part chosen at capture |
| Banana jacks | None | - | Generic; owner stock |
| Test points | Bare copper loop pattern (Cypher TP1-TP12) | - | Pattern only |
| Six-bit display LED (r4) | `150060VS75000` | line 138 | Withdrawn from the PoC display |

## 8. Layout inputs

### 8.1 Stackup and faces

| Input | Application [D/P] |
| :--- | :--- |
| Stackup | GRS 4-layer baseline: L1 signal/components, L2 solid GND, L3 power, L4 signal; 2oz outer, 1oz inner (`design/Production/JLCPCB_Manufacturing.md` lines 52-58) |
| L1 versus L4 (Item 44, closed) | Same copper and fabrication. Two real differences: L1 is referenced to the solid GND plane L2 and L4 to the L3 power pour (GRS lines 88-91), so USB D+/D- and JTAG run on L1; machine SMT assembly is on L1 only (GRS lines 69, 95) |
| Assembly | Machine: all SMD on L1, including sockets and reverse-mount LEDs. By hand from L4: switches, THT lenses, bar displays, headers, wake button, RV1, banana jacks, THT per-key LEDs, top-mount per-key LEDs (column 2) |
| CI | 90 ohm USB pair per the fab stackup; low-stub probe pads only |
| `3V3_ENIG` | Surface trace at least 0.80 mm plus power pour; one VCC for all module banks |
| Ground | Continuous L2; no cuts for measurement |
| Decoupling | Entry bank at the hub (R5.6); per-IC bypass on the carrier; MAX10 bypass on the module |

### 8.2 Size and placement assumptions

| Parameter | Value [C/P] |
| :--- | :--- |
| Key region | 3 x 4 at 19.05 mm = 57.15 x 76.20 mm each |
| Three Input regions side by side | 171.45 x 76.20 mm before margins |
| Lens field | 16 sites in 4 x 4 at 19.05 mm = 76.2 x 76.2 mm (pitch may change to suit the lightboard) |
| Bias headers | 95 (91 pull-select + 4 DEV) x about 71 mm^2 = about 6745 mm^2 (about 82 x 82 mm); about 4.9k mm^2 compact (R4.3) |
| Strap headers | 6x3 code block about 8 x 16 mm; 6 ID 1x3 headers |
| Damping leg | Position A (8 x 2220 + 2512) about 340 mm^2; with position B (7343 + 1206) about 410 mm^2 |
| Displays | DIP-20 body about 25 x 10 mm each, at the right edge of I and O |
| Whole board | W = W_I + W_H + W_U + W_PJ + margins; H = H_I + H_O + module lane + margins (formula; outline from the module drawing) |

### 8.3 Placement and isolation rules

- Floorplan (accepted, Entry 15): O top-left, I bottom-left, U right, P/J far right, H on the O/I
  boundary.
- **Both modules rotated (E19 Item 40) and FPGA-up (E21):** each module mounts FPGA-up with its
  QSS sockets on module L4. The carrier view is module page 1 turned 90 deg clockwise, pin-1 dot
  top-right, with no mirroring. J1 (power and JTAG) faces right toward P/J, so power enters from
  the right; J2 faces up (Output-facing, toward O); J3 faces down (Input-facing, toward I); J4
  faces left (Input overflow). U uses the same orientation, or whatever routes most easily at
  layout. Module L1 test pads stay reachable with the module fitted (FPGA up; module R2 (Entry 21
  update)).
- **Footprint angles (module R2 (Entry 21 update) Section 18, CR-13):** carrier QTS footprints J1
  and J4 at 0 deg, J2 and J3 at 270 deg. Never turn a footprint 180 deg: contact n would then meet
  module contact 51-n.
- Carrier footprints mate the module per module R2 (Entry 21 update) Sections 18 and 21. Contacts
  the module defines as 3V3 or GND go straight to the planes (E19 #16-#17, M-3). No configuration
  contacts (module Round 3), so nothing for them on the carrier (R2.2). Corner standoffs on the
  carrier at the module corner holes, 5.00 mm to match the 5.00 mm mated stack (module R2 (Entry
  21 update) Section 16).
- **Under the module (Section 16, CR-13):** carrier parts inside the module outline 4.4 mm tall or
  less; no jumpered pin headers under the module and nothing under the connector bodies.
- **Guide posts (E22 M3-1, OIL:849, 878; module R3 Section 17; module R4 Item M3-1):** GP
  `QTS-025-01-L-D-A-GP-K-TR` (line 248) on carrier J1 and J4, mating the module GP sockets; J2 and
  J3 use the non-GP candidate `QTS-025-01-L-D-A-K-TR` (same pads, module R3 Section 18). Logic
  check: the owner's "top and bottom" on the unrotated module page 1 are J1 and J4, which become
  right and left in the carrier view after the 90 deg clockwise turn, so his choice and module R3
  agree. The posts of J1 and J4 (two per connector) sit near the four corners of the connector set,
  the longest baseline available, so they fix X, Y and rotation; if 3.18 mm is the post diameter,
  each post floats about 0.19 mm radially in its 3.556 mm hole (module R3 Section 17), and posts on
  J2/J3 as well would only add tolerance stack-up for no locating gain.
- **Carrier-side mitigation (G3, does not pre-empt module R4):** place all four QTS footprints as
  one locked group from a single module-origin reference; drill the alignment-pin and guide-post
  holes of all four footprints in the same drill program; only J1/J4 are tolerance-critical; dry-fit a module
  on the first bare carrier as a first-article check before assembly; confirm GP-socket to
  non-GP-terminal mating with Samtec at order (Squad, G2).
- Clock contacts: carrier oscillator footprint beside J2 CLK0/CLK1 (positions 20-21), the contacts
  nearest the FPGA clock pins (M-12; R6.1).
- **JTAG routing:** TCK and TMS from the buffer as a star, with each branch's position (TCK 0 ohm,
  TMS 33 ohm series) within a few mm of the buffer output, where the branches start, and the TCK RC
  on each module at its TCK pin (R5.11); TDO 22 ohm series on each module at its TDO pin (module R4
  Item M3-2), nothing on the carrier; TMS never routed beside TDI;
  the U -> H TDO/TDI hop and the TDO return run on L1 over solid GND with GND guard traces or
  stitched GND on both sides (E19 module-diagram note).
- `ENC_ACTIVE_N`: one short trace H -> U with its TP and bias header at the H/U boundary.
- Theme nets: star from U to I (12) and to O (12); I and O selections stay local.
- Lens field with its P-FETs and level shifters beside each lens; expander and muxes between the
  lens field and H; code header and Output display at the right edge of O; Input display at the
  right edge of I.
- Entry bank, damping leg (positions A and B beside the star; B fitted once named, polarity marked
  on the silkscreen), protection and banana jacks together
  at P with the hot-plug TPs; keep timing/wake and USB/JTAG away from LED and regulator loops.
- Micro-B receptacle at the right board edge in J, on L1 (R5.7).
- **Pull-select headers (95):** in rows outside each module outline, at least 3 mm clear of it,
  never under a module: about 8.5 mm tall with a shunt fitted [G], far above the 4.4 mm
  under-module limit (module R2 (Entry 21 update) Section 16). Rows follow the module edge that carries the net,
  in test-point order, outside keycap and lens envelopes. `CLK_OPT` and `DIMMER_PWM_N_PIN` headers
  within 10 mm of their contact.
- Per-key LED columns per R5.4, south of each switch, clear of the socket on L1.

## 9. Decision register

### 9.1 Closed

| ID | Answer applied | Source |
| :--- | :--- | :--- |
| DECISION-CAPACITY | One region per option; Space/Enter only in R-A | Entry 17 item 1; E19 Item 34 |
| DECISION-START | 1x3 pull-select header on every brought-out module user I/O net of both modules: 95 headers (91 + 4 DEV), 16 exclusions (R4.3); default no shunt (`DEV_OE` straps 1-2, R5.8) | Entry 17 item 2; E19 #2; E20 Items 37, 42 |
| DECISION-PROTOCOL | Active-low only on PoC-test user I/O | Entry 17 item 3 |
| DECISION-ENDPOINT | MIC1555 1-99% | Entry 17 item 5 |
| DECISION-ASSEMBLY | L1 = assembled face; sockets on L1; hand-fitted parts on L4 | Entry 17 item 6; E19 #6, Items 43, 44 |
| DECISION-CONFIG | No configuration contacts (module Round 3): nCONFIG, nSTATUS and CONF_DONE pulled on the module (10 kohm, agreed E22 M3-4); CONFIG_SEL, JTAGEN and JTAG pulls on the module; no debug LED | Entry 17 item 18; E19 #21; E20; E22 |
| DECISION-WAKE / TIMEOUTHW / TIMEOUTCFG | Wake on the USM; timeout and its settings are USM firmware | Entry 15; E19 Item 14 |
| DECISION-LINK / ACTIVITY | `ENC_ACTIVE_N` straight trace, form (a), every key counts (firmware) | E19 #8, #12, Items 9, 10, 12, 39 |
| DECISION-STIMULI | Firmware only; generous test points; replay links | E19 Item 8 |
| DECISION-KEYS | Every key on its own user I/O | E19 Item 10 |
| DECISION-OUTPUT | 16-site lens field, expander select, 4-colour theme mux, 6x3 code header | E19 Item 35; R5.1 |
| DECISION-DISPLAYS | Two THT bar displays on L4 at the right edges | E19 Items 36, 43 |
| DECISION-USMORIENT | Rotated; power from the right | E19 Item 40 |
| DECISION-LEDMOUNT | Mount type by column | E19 Item 41; R5.4 |
| DECISION-IDPINS | 3 ID straps per module with 1 kohm series; `DEV_OE`/`DEV_CLRn` straps with 330 ohm series, dedicated at the PoC baseline: default `DEV_OE` 1-2 (3V3), `DEV_CLRn` no shunt | E19 Item 46, M-13; E20; R5.8 |
| DECISION-DEVICE | MAX10 documents not needed | E19 Item 30 |
| DECISION-MODULES | Two identical modules, Samtec, carrier oscillators, one VCC, rotated, standoffs on carrier | Entries 15-17; E19 #16-#17 |
| DECISION-ORIENT | Modules FPGA-up, QSS sockets on module L4; J1 right, J2 up, J3 down, J4 left in the carrier view | E21 (Squad default the owner may reverse) |
| DECISION-USB | Micro-B device receptacle for the FT232H bridge, `USB3076-30-A` (approved); no Type-C parts | E20 Item 45, R5-2; E22 R6-2 (closed) |
| DECISION-NOELECTROLYTIC | No wet (liquid-electrolyte) electrolytic capacitor; ceramic R-C damping leg A fitted; polymer tantalum (KEMET KO-CAP) allowed at position B, fitted once the owner names the part | E20 R5-3, tantalum note; E22 R6-1; R5.6 |
| DECISION-JTAG-TERM | TCK: 0 ohm branches and the module 68 ohm + 100 pF RC fitted on both modules (XJTAG; module R4 Item M3-3); TMS: 33 ohm source series per branch, always; TDO: 22 ohm at each module TDO pin (module R4 Item M3-2); A/B: TCK 33 ohm with the module RC removed; never 33 ohm + RC on TCK, never 0 ohm on TMS | E20 M-6; E22 M3-2, M3-3; R5.11 |
| DECISION-SWITCH | MX RGB-variant (LED cut-out) geometry with the Kailh hot-swap socket; hole pattern and SMD-LED position from the owner's Cherry MX1A drawing, provisional | E20 R5-1; E22 OA-1; caliper check OA-1 |
| DECISION-GUIDEPOSTS | Guide posts on carrier J1/J4 (GP), non-GP candidate on J2/J3; carrier-side mitigation (R8.3) | E22 M3-1; module R4 Item M3-1 |

### 9.2 Open and deferred

| ID | Question | Default | Gate |
| :--- | :--- | :--- | :--- |
| R7-1 | Name the specific KEMET KO-CAP part for damping position B (datasheet or supplier PNs) | Position B DNF until named; then fitted (owner M-4) with its series R set from the datasheet ESR | G2 (owner) |
| OA-1 | Owner action, not a question: caliper check of what the Cherry drawing does not give (M1 cut-out edges, M2, MX2A versus MX1A, M5) | Provisional geometry from the Cherry drawing (R5.5.1) until received | G2 (owner, tomorrow) |
| DECISION-PINS | Module contact map carries USM 22 + 8 debug + 2 DEV / HID 88 + 2 debug + 2 DEV (DEV dedicated, E19 M-13) | Module R2 (Entry 21 update) Section 21 HID fit (R6.3) | G2, not an owner question |
| DECISION-VALUES | Timer, RC, limiting and shunt values | Derived at capture from local data | G2 engineering |
| DECISION-LAYOUT | Stackup, module escape, CI, shielding | 4-layer baseline | G3 engineering |
| DECISION-BRIGHTNESS / RANGE / STARTUX / TIMEOUT / WINNER | Post-test choices | Measured on the PoC | G4 |

## 10. Approval gates and handoff

| Stage | Required artifacts | Authority |
| :--- | :--- | :--- |
| G1 concept | Closed by Entries 15-22; R7-1 runs on its default (position B DNF) until the owner names the part | Izzy |
| G2 capture preparation | Module R3 (accepted) Sections 7, 13, 16-18 and 21 for carrier symbols, footprints and JTAG; module R4 Items M3-1 to M3-3 (J2/J3 connector part, TDO and TCK values); OA-1 caliper check; R7-1 part check against the R5.6 target spec; library qualification; circuit values; Samtec GP/non-GP mating confirmation | Morgan; owner supplies the caliper check and the KO-CAP part only |
| Capture authorization | Approved concept and G2 data | Separate explicit Izzy authorization for Sam |
| G3 layout | Footprints, faces, outline, rotation, JTAG/USB routing, probe atlas | Sam with Morgan review |
| Procedure preparation | Option, bias and strap tables per test; replay procedure; safe-change rules | Casey with Morgan and Sam data |
| G4 close-out | Recorded comparisons; owner decisions; candidate DECs (R11.2) | Izzy selects |

Sam handoff adds to r4: the lens drive (R5.1), code header (R5.2), displays (R5.3), mount-by-column
key sites (R5.4, R5.5), damping leg (R5.6), USB (R5.7), straps (R5.8), replay links (R5.9) and the
JTAG routing rule (R8.3). r6 adds: the all-pins pull-select set and its placement (R4.3, R8.3), the
ceramic damping leg with position B DNF (R5.6), the Micro-B port (R5.7), the DEV straps (R5.8),
the JTAG branch positions (TCK 0 ohm, TMS 33 ohm; R5.11), the removed configuration nets and the E21 orientation
(R2.2, R8.3), and the module R2 (Entry 21 update) mechanics: footprint angles, 5.00 mm standoffs and
the 4.4 mm under-module limit (R8.3). r7 adds: damping position B fitted with the owner-named
KO-CAP and its series R (R5.6), the provisional key-site geometry from the Cherry drawing
(LED window (0, +5.05), column 2 envelope, L4 keep-out; R5.4, R5.5.1), the approved Micro-B part
(R5.7, R7.2), the J2/J3 non-GP connector and the carrier mitigation (R8.3). Casey handoff adds: code and ID strap tables, replay procedure, hot-plug capture
(with the leg, and without it at 2.5 V; r7: A + B, A only, B only), display power ranking, the 95-header pull-select table per
test and the DEV strap settings.

## 11. Carry-forward and candidate DECs

### 11.1 Follow-up areas (not applied)

| Area | Possible follow-up after results |
| :--- | :--- |
| Encoder_Module | MAX10 module, 3 ID pins on J1, `DEV_CLRn`/`DEV_OE` straps (dedicated, E19 M-13), FPGA-up mounting (E21), no configuration contacts (module Round 3; 10 kohm pull-ups, E22 M3-4); module R4: TCK 68 ohm + 100 pF fitted (M3-3), TDO 22 ohm fitted (M3-2), carrier J2/J3 non-GP (M3-1), VCCA ferrite fitted with a parallel 0 ohm bypass position and rework clearance (E22, OIL:854; module R3 Section 10.2) (module folder, path only) |
| Cypher-Input | Per-key LED mounting result, drive/current, layer naming alignment (owner: confirm later) |
| Cypher-Output | Lens drive from the PoC result (expander plus shared cathode lines), lens count |
| USM | Twelve-theme PWM, dimmer, wake, firmware timeout with `ENC_ACTIVE_N` |
| Power/standards | Ceramic R-C entry damping leg (R5.6) if the hot-plug test confirms ringing; polymer-tantalum leg result (A/B capture); controlled-slew entry (`TPS259804ONRGER`, line 91) as the production alternative; capacitor-technology rule wording for polymer tantalum (CD-18: DR-CTL-19 and Certification_Evidence line 368); pull-select-header method; JTAG termination method (R5.11) |
| LDO output capacitor (found, not changed) | `tps757-datasheet.md` lines 1926-1929: the TPS757 needs at least 47 uF with ESR of at least 200 mohm (C x ESR at least 9.4e-6). An all-ceramic output has far lower ESR. `design/Electronics/Power_Module/Design_Spec.md` line 72 calls C23 the LDO minimum-stability capacitor, while lines 327 and 468 give C23 as a 1 uF timing capacitor. Check PM U7's output network before the PoC copies it; the R5.6 technique (47 uF X7R plus 0.22 ohm in series, C x ESR = 1.03e-5 [C]) meets the rule without tantalum |
| `ENC_ACTIVE_N` meaning | PoC firmware form versus the production `KBD_ENC` text (Encoder_Module `Design_Spec.md` lines 60-62), reviewed at close-out; owner: decided in logic |
| DEC-035 / base64 | `+` and `/` follow-up already tracked; DEC files append-only |
| TEMPEST (Entry 18) | Deferred by the owner until the other items are finished (E19) |

### 11.2 Candidate DEC topics at close-out (Entry 17 item 27)

None created; the next free number is DEC-110, for reference only.

| Candidate | Topic | Source |
| :--- | :--- | :--- |
| CD-01 | MAX10 `10M04SCE144I7G` replaces MAX II on the Encoder_Module | Entries 15, 16 |
| CD-02 | Samtec QTS/QSS module connectors replace DF40C | Entry 16 item 15 |
| CD-03 | Role-agnostic module with 3 ID pins on J1 | Entry 16 item 23; E19 Item 46 |
| CD-04 | Keyboard LED technology winner | G4 |
| CD-05 | Lens drive: expander-selected high side with shared theme-gated cathode lines | E19 Item 35; G4 |
| CD-06 | Twelve theme PWM lines versus production sixteen | R11.1 |
| CD-07 | USM MAX10 module and two-TAP JTAG chain | Entries 5, 15 |
| CD-08 | Timeout in USM firmware with `ENC_ACTIVE_N` (firmware-defined, straight trace) and USM wake | Entry 15; E19 #8, #12 |
| CD-09 | Space/Enter returns to the USM | Entries 4, 5 |
| CD-10 | Active-low scope and the pull-select-header method (all user I/O) | Entry 17 items 2, 3; E20 Items 37, 42 |
| CD-11 | Final dimmer range | G4 RANGE |
| CD-12 | Layer naming alignment | E19 Item 44 (later) |
| CD-13 | DEC-035 base64 `+`/`/` amendment (already tracked) | README |
| CD-14 | Entry-bank R-C damping leg (ceramic A, polymer tantalum B; no wet electrolytic), if the hot-plug test confirms it | E20 R5-3; E22 R6-1; R5.6 |
| CD-15 | Per-key LED mounting method | E19 Item 41; G4 |
| CD-16 | Module mounted FPGA-up with QSS sockets on module L4 | E21 |
| CD-17 | JTAG termination method (TCK end RC versus source series; TMS source series; TDO 22 ohm at the driver) | E20 M-6; E22 M3-2, M3-3; G4 |
| CD-18 | Project capacitor-technology rule: whether production allows polymer tantalum (would update DR-CTL-19 and Certification_Evidence line 368) | E22 R6-1; R5.6 |

## 12. Data Izzy must supply before capture

| Input | Action | Gate |
| :--- | :--- | :--- |
| Switch caliper check | OA-1: the items the Cherry drawing does not give (M1 cut-out edges, M2, MX2A versus MX1A, M5; `clarifications-r7.md` Section 2) on the MX2A on your desk; capture proceeds on the provisional Cherry-drawing geometry (R5.5.1) if the numbers have not arrived | G2 |
| KO-CAP part | R7-1: name the specific KEMET KO-CAP part (datasheet or supplier PNs) against the R5.6 target spec; position B stays DNF until then | G2 |
| Carrier J2/J3 connector supplier PN | Asked in the module discussion, not here: module `open-questions-r4.md` Item O4-1. If not confirmed, carrier J2/J3 fall back to `QTS-025-01-L-D-A-GP-K-TR` (line 248), which changes only those two footprints | G2 |

Everything else is engineering: library pad maps, timer/RC/current/shunt values, module contact
map closure against R6, start-up qualification and the probe atlas. Post-test choices (winner,
brightness, range, mounting, lens and LED parts) are not prerequisites. R6-2 is closed (E22).

No hardware or production file is changed. Only `poc-capture-readiness-r7.md` and
`clarifications-r7.md` are created; the r6 files stay unchanged as the record.
