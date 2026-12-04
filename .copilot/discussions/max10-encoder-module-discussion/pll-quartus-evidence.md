# MAX10 PLL - Owner-reported Quartus evidence

**Status:** Discussion evidence only; software-fit results, not hardware measurements.
**Author:** Morgan, Senior Electronics Engineer
**Last Updated:** 2026-12-04
**Basis:** Owner-reported Quartus results and supplied PIN_88 message log for 10M04SCE144I7G; no implementation changes.

**[OR]** Tables below transcribe the owner's results. **[RR]** identifies checked local DSM limits;
**[GP]** identifies engineering interpretation; **[QR]** identifies calculations/conclusions.

## 1. Setup

| Item [OR] | Reported setup |
| :--- | :--- |
| Tool | Quartus Prime Lite 25.1std |
| Project device | 10M04SCE144I7G |
| PIN_88 project | `encoderModuleTest` |
| IP | ALTPLL; variant name `ATLPLL_ENC` |
| Mode / ports | Normal mode, with `areset` and `locked` |
| Top level | `pll_test`; counters driven from c0-c4 |
| Reference | inclk0 = 10 MHz |
| Constraints | SDC `create_clock`, 100 ns period; `derive_pll_clocks`; `derive_clock_uncertainty` |
| Input runs | PIN_27 (CLK0p), PIN_26 (CLK0n), PIN_88 (CLK2p) |

## 2. Reported PLL Summary

**[OR]** These results were identical for all three input runs, except the signal type in Section 3.

| Parameter | Reported result |
| :--- | :--- |
| PLL mode | Normal |
| Compensate | clock0 |
| PFD | 10.0 MHz |
| VCO | 1200.0 MHz |
| M | 120 |
| N | 1 |
| Freq min lock | 5.6 MHz |
| Freq max lock | 10.84 MHz |
| Bandwidth | 450-560 kHz (Medium) |
| VCO phase step | 104 ps |
| PLL location | PLL_1 |

## 3. Reported input routing

| Input [OR] | Inclk0 signal type | PLL location |
| :--- | :--- | :--- |
| PIN_27 (CLK0p) | Dedicated Pin | PLL_1 |
| PIN_26 (CLK0n) | Dedicated Pin | PLL_1 |
| PIN_88 (CLK2p) | Global Clock | PLL_1 |

## 4. Reported PLL Usage - PIN_27 run

**[OR]** All outputs were reported as duty 50/50, phase 0. Counter assignments and high/low values are retained as reported.

| Output | Mult | Div | Frequency | Counter | Value | High/low |
| :--- | ---: | ---: | :--- | :--- | ---: | :--- |
| clk[0] | 10 | 1 | 100.0 MHz | C0 | 12 | 6/6 Even |
| clk[1] | 5 | 1 | 50.0 MHz | C1 | 24 | 12/12 Even |
| clk[2] | 24 | 5 | 48.0 MHz | C4 | 25 | 13/12 Odd |
| clk[3] | 6 | 5 | 12.0 MHz | C3 | 100 | 50/50 Even |
| clk[4] | 6 | 5 | 12.0 MHz | C2 | 100 | 50/50 Even |

**[QR]** The reported tuple is consistent with `10 * 120 / 1 = 1200 MHz` and
`1200 / {12,24,25,100,100} = {100,50,48,12,12} MHz`. This is a consistency check, not a bench measurement.

## 5. PIN_88 message-log evidence

**[OR]** The owner supplied the full PIN_88 run log for project `encoderModuleTest`, top level `pll_test`,
device `10M04SCE144I7G`. Analysis & Synthesis, Fitter, Assembler, Power Analyzer and Timing Analyzer
each succeeded with 0 errors.

PLL-relevant Fitter excerpt, log lines 350-352, quoted exactly:

```text
Warning (15055): PLL "ATLPLL_ENC:u_pll|altpll:altpll_component|ATLPLL_ENC_altpll:auto_generated|pll1" input clock inclk[0] is not fully compensated and may have reduced jitter performance because it is fed by a non-dedicated input
Info (15024): Input port INCLK[0] of node "ATLPLL_ENC:u_pll|altpll:altpll_component|ATLPLL_ENC_altpll:auto_generated|pll1" is driven by clk10~inputclkctrl which is OUTCLK output port of Clock control block type node clk10~inputclkctrl
```

I/O advisory and pin standard, log lines 376-377, quoted exactly:

```text
Warning (169177): 1 pins must meet Intel FPGA requirements for 3.3-, 3.0-, and 2.5-V interfaces. For more information, refer to AN 447: Interfacing MAX 10 Devices with 3.3/3.0/2.5-V LVTTL/LVCMOS I/O Systems.
Info (169178): Pin clk10 uses I/O standard 3.3-V LVCMOS at 88
```

**[OR/QR]** Warning 169177 is Quartus's standard advisory for a 3.3 V LVCMOS pin. Retain it only as a pointer
to AN 447 overshoot limits, not a new issue. No AN 447 content or numerical limits are asserted here.

**[OR]** Timing Analyzer results were positive in all three timing models:

| Metric | Slow 1200mV 100C (ns) | Slow 1200mV -40C (ns) | Fast 1200mV -40C (ns) |
| :--- | ---: | ---: | ---: |
| Setup slack | 6.803 | 7.293 | 8.788 |
| Hold slack | 0.360 | 0.312 | 0.147 |
| Minimum pulse width slack | 4.735 | 4.736 | 4.782 |

**[OR/QR]** Worst-case setup is **6.803 ns (Slow 100C)** and hold is **0.147 ns (Fast -40C)**. All slacks are positive.

These are test-project timing results; positive slack does not negate the PLL compensation warning.

**[OR]** Other warnings are test-project/tool artefacts, not design-relevant:

| Warning IDs | Classification |
| :--- | :--- |
| 18236 | NUM_PARALLEL_PROCESSORS |
| 16562 | Power-analyzer review reminder |
| 169085, 15714 | 7 of 8 test pins unassigned |
| 222013 | Toggle rates |
| 292013 | LogicLock licence |

## 6. Comparison with local DSM limits

**[RR DSM:714-717]** Compare the nominal operating point, not the configuration-specific lock window, with the device limits:

| Parameter | DSM limit | Owner-reported value | Comparison |
| :--- | :--- | :--- | :--- |
| fIN | 5-472.5 MHz | 10 MHz | Within range |
| fINPFD | 5-325 MHz | 10.0 MHz | Within range |
| fVCO | 600-1300 MHz | 1200.0 MHz | Within range |
| fINDUTY | 40-60% input duty | Output duties 50/50; input duty not reported | Retain R5's source-duty requirement; output duty does not measure input duty |

**[QR]** The reported 5.6-10.84 MHz lock window contains the 10 MHz reference and belongs to this PLL configuration;
it does not replace the DSM's device-wide fIN limits. Physical source jitter, duty and startup qualification remain
separate from the software fit, as already required by R5.

### 6.1 Pin Planner and device capacity

**[OR]** Owner statement, verbatim:

```text
Lokking at the pin mapper the only PLL input pins are PIN_26-PIN_29
```

**[RR FIT:76,82,86]** Quoted fit-report fields and values, with report padding/delimiters omitted:

| Field (quoted) | Value (quoted) |
| :--- | :--- |
| `Device` | `10M04SCE144I7G` |
| `Total pins` | `8 / 101 ( 8 % )` |
| `Total PLLs` | `1 / 1 ( 100 % )` |

**[RR DSM:142-149,204-207,301,305,437] [OR/QR]** DSM pad functions, Pin Planner PLL roles and proposed M5 exposure:

| Pads | Bank / side | DSM functions, in pad order | Role / evidence | Exposed pins (M5 proposal) |
| :--- | :--- | :--- | :--- | :--- |
| 26/27/28/29 | 2 / L | CLK0n / CLK0p / CLK1n / CLK1p | Only dedicated PLL inputs; all feed PLL_1. Pads 26/27 fit-tested; 28/29 identified by Pin Planner and DSM, not fit-tested | J2-39 / J2-41 / J2-40 / J2-42 (M5:411-414) |
| 88/89/90/91 | 6 / R | CLK2p / CLK2n / CLK3p / CLK3n | Dedicated global-clock inputs, not PLL inputs | - |
| 32/33 | 2 / L | PLL_L_CLKOUTn / PLL_L_CLKOUTp | Only dedicated PLL output pins | J2-45 / J2-47 (M5:417-418) |

## 7. Conclusion and evidence boundary

**[OR; RR FIT:76,86] [QR]** This **10M04SCE144I7G has one PLL, PLL_1**; its only dedicated PLL input pads are **26-29**.
Pads **26/CLK0n and 27/CLK0p were fit-tested**; pads 28/29 are identified by Pin Planner and DSM, not fit-tested.
This closes the tested PLL/input-routing gap for pads 26/27 and the reported simultaneous output set. Pad 26 maps to
**J2-39** (M5:411), confirming [R5's on-module oscillator choice](tempest-readiness-r5.md); pad 27 maps to J2-41 (M5:412).

**[OR]** Pad **88/CLK2p reaches PLL_1 through the global clock network in this fit**, not a dedicated PLL_1 input.
Info 15024 identifies the `clk10~inputclkctrl` clock control block; Warning 15055 confirms the input is not fully
compensated and may have reduced jitter performance. This is now reported log evidence, not an inferred warning.
**[GP]** That pre-PLL network introduces input-routing delay outside Normal mode's internal-feedback compensation;
PLL lock does not establish phase alignment to the external pin. The log does not quantify actual jitter degradation.
**[QR]** This confirms pad 88 is **not a fallback for the on-module oscillator**; pads 26/27 remain the dedicated
PLL_1 inputs established by their reported fits.

Evidence status:

- **[OR/QR] 25 MHz was not run:** the owner configured two outputs at 12 MHz. `1200/48 = 25 MHz` is derived arithmetic
  only, not a tested Quartus output configuration or a measured frequency.
- **[OR] PIN_26/PIN_27 PLL warnings: not reported**, not known absent. PIN_88 log evidence is recorded in Section 5.
- **[RR FIT:76,86; DSM:101] Closed - PLL count:** Quartus reports **1 / 1** for 10M04SCE144I7G, superseding the
  two-PLL SA reference for this device. **[QR]** Every PLL-derived clock originates from **PLL_1's five output counters
  (C0-C4)**; this test fit used all five.

## Sources

| Alias | Repo-relative file |
| :--- | :--- |
| DSM | `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` |
| FIT | `.copilot\discussions\max10-encoder-module-discussion\quartus-project\output_files\encoderModuleTest.fit.rpt` |
| M5 | `.copilot\discussions\max10-encoder-module-discussion\module-pinout-proposal-r5.md` |
| R5 | `.copilot\discussions\max10-encoder-module-discussion\tempest-readiness-r5.md` |

FIT is a generated compile report and is git-ignored with the other Quartus outputs, because it embeds local absolute
paths. Compile the committed `quartus-project` to regenerate it; the FIT values used here are quoted in this record.

No Git, design, BOM, DEC, standards, library, capture, layout or procurement changes are part of this evidence record.
