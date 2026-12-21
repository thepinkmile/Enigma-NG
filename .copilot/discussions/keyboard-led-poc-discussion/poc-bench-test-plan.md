# PoC Bench Test Plan - SRC-01 Input Star (T521B106M016ATE100)

| Field | Value |
| :--- | :--- |
| Status | Active - awaiting bench execution |
| Project | Keyboard LED PoC - keyboard-led-poc-discussion |
| Author | Morgan (Senior Electronics Engineer, Enigma-NG Squad) |
| Version | 1.1 |
| Last Updated | 2026-12-20 |

> **Header notes:**
>
> - Datasheet pre-verification verdict: **PASS with deferred bench items** (Morgan, 2026-12-20;
>   session report, not committed as a file - see References). This plan covers exactly the
>   deferred bench items plus related input-star / power checks.
> - The DEC entry is created **at test conclusion** per TERTIARY rules: a new
>   `design/Design_Log/DEC-NNN_*.md` file plus an `index.md` row; existing DEC files are never
>   modified (append-only log).
> - Component under test: centre input-star capacitor `T521B106M016ATE100` (10 uF +/-20%, 16 V,
>   B case, KO-CAP polymer tantalum) with the four unchanged `CL31B106KBK6PJE` ceramics.

## 1. Scope

### 1.1 In scope

This plan covers everything needed to close the SRC-01 input-star decision with bench evidence:

1. Pre-power physical inspection: polarity, fit, layout clearance, courtyard, polarity-mark access.
2. Connected-first startup: peak, overshoot and settling at the star hub and at the actual
   TPS757 VIN pin (R9 Sec. 5.6.2/Sec. 5.6.3).
3. Steady-state ripple: spectrum at the hub and current sharing between the KO-CAP and the four
   ceramics.
4. Load-step response: droop and recovery at the hub and VIN.
5. Board-level thermal: KO-CAP body temperature rise at steady-state load.
6. Effective capacitance under 5.5 V DC bias and at temperature.
7. ESR cross-check against the 100 milliohm datasheet maximum.
8. Input setting compliance: measured VIN versus the 5.5 V recommended ceiling / 6 V absolute max.

Closely related tests that the bulk-caps PoC board enables are included in a clearly separated
section (Sec. 2.9: PST-09 and PST-10 power-record tests, plus PST-11 firmware/JTAG exercise added
at owner request, 2026-12-20).

### 1.2 Out of scope (pointers only)

Do not fold these into this plan or its DEC:

- Key mechanics, switch geometry, debounce (Entries 31-36; clarifications-r9 Sec. 2).
- LED optics measurement and the addressable-LED (SK6812MINI-E) discussion. PST-11 exercises theme
  firmware functionally (themes render); it does not measure optics.
- Banana-socket (SRC-09) fit and population - R9 Sec. 5.6.4, separate qualification.
- TPS757 3V3 **output-network** qualification (SRC-13/SRC-14) - separate gate; PST-09 only
  records observed 3V3 values, it does not qualify the output network.
- TEMPEST-readiness work (max10-encoder-module-discussion).

## 2. Test definitions

Common bench configuration for all electrical tests, updated against the owner's confirmed
inventory (Sec. 3.1, 2026-12-20):

- **Pi scope rule (owner, 2026-12-21):** the Raspberry Pi Test Controller is attached ONLY for
  PST-11 and the owner's firmware/software work on the test board. ALL OTHER TESTS assume NO Pi is
  attached, so nothing external interferes with the readings being tested and logged.

- Scope: 4-channel, up to 100 MHz, FFT-capable (owner-confirmed; confirm FFT on the unit at first
  use). Four 10x passive probes available, compensated.
- Bandwidth limit: **20 MHz** enabled for all ripple and settling measurements (record when a
  full-bandwidth capture is intentionally taken).
- Coupling: DC for startup/level, AC for ripple.
- Bench PSUs: 2x adjustable supplies, up to 30 A each, both with current limiting; short leads as
  close as practical to the entry hub (R9 Sec. 5.6.2 practical-precaution posture). One supply
  powers the board; the second is spare or for a second rail if needed.
- Digital loads: 2x digital loads - the primary controlled load for PST-04 (dynamic load-step
  transient mode) and PST-05 (constant-current soak). Programmed levels and slew rates are recorded
  per run.
- Ambient: record ambient temperature and relative humidity at start and end of every test; nominal
  PoC bench conditions 20-25 deg C, <=60% RH, no draught on the board.
- DMMs: 3x available for slow DC readings (rail level, ambient verification, load verification).
- Thermal: IR thermal camera (owner-confirmed, resolves A-3); Type-K thermocouple optional as a
  cross-check on the KO-CAP case.
- Branch current for PST-03: current clamp probe is **not yet owned** (owner inventory check
  pending, Sec. 3.2) - use the documented fallback methods (Sec. 2.3) unless/until a clamp exists.
- LCR/ESR measurement for PST-06/PST-07: **unconfirmed** - an owned DMM may already cover it;
  owner to check (Sec. 3.2); fallback/deferral marking rules apply until confirmed.

Every test below lists its own tools, settings, criteria, and the result-sheet table to fill.
Result-sheet location and process: Sec. 4 and Sec. 5.

### 2.1 PST-01 - Pre-power inspection: polarity, fit, clearance, access

- **Purpose:** Confirm physical and layout correctness before any power is applied (deferred item 5
  of the pre-verification).
- **Procedure:**
  1. Visual check that the KO-CAP is oriented with the bar marking (positive/anode, datasheet
     p.44) facing the way the schematic intends; photograph the assembled board.
  2. Measure edge-to-edge gaps between the KO-CAP body and every neighbouring part on the assembled
     board; worst case must stay >= 1 mm (R9 Sec. 5.5 clearance rule).
  3. Check the placed courtyard against the datasheet nominal 5.22 x 3.50 mm (p.37, density B) and
     confirm no overlap with adjacent footprints' courtyards.
  4. Confirm the polarity mark is visually accessible for intentional hand changes (R9 Sec. 5.6.1).
  5. Confirm installed height: body max 2.0 mm plus solder-joint allowance fits any stack-up
     constraint for the position.
  6. **MANDATORY polarity check (board unpowered):** DMM across the banana jacks with the leads
     connected - red lead to the red (positive) jack, black to black - and confirm polarity at the
     jack terminals before any power-up. This check is mandatory because the PoC board carries NO
     input-protection components (chain rejected, R9 Section 5.6.4); the lab-supply limit and this
     check are the only protections.
- **Required tools:** Calipers (0.1 mm resolution); camera or phone for photos; DMM; this plan open
  to the land-pattern table.
- **Settings/configuration:** Board unpowered. Record board serial and assembly date. Room light
  sufficient for legible photo.
- **PASS/FAIL criteria:**
  - PASS: polarity correct per p.44; all neighbour gaps >= 1 mm; courtyard clear; mark accessible;
    height fits; jack polarity check (step 6) confirmed.
  - FAIL: any polarity ambiguity, gap < 1 mm, courtyard overlap, inaccessible mark, or failed jack
    polarity check. Fix layout or rework, then re-run PST-01.
- **Result sheet:** RS-PST-01 (Sec. 5).

### 2.2 PST-02 - Connected-first startup at star hub and TPS757 VIN

- **Purpose:** Measure startup peak, overshoot and settling with leads/modules installed and power
  off, then ramping the lab supply (the intended PoC scope, R9 Sec. 5.6.2; deferred item 1).
- **Procedure:**
  1. CH1 probe at the star hub, CH2 probe at the actual TPS757 VIN pin (or its dedicated test
     point). Both on 10x probes, DC coupling, 20 MHz limit.
  2. Scope in single-sequence capture, 5 ms/div across the full enable transient plus settling;
     trigger on VIN crossing 1.0 V rising.
  3. PSU preset: 5.00 V, current limit set to a conservative value for first power-up (start 0.5 A,
     raise only after a clean run; record the value used). Note: the PoC board carries NO
     input-protection components (chain rejected, R9 Section 5.6.4) - the lab-supply current limit
     is the sole overcurrent defence, set to 2.0 A after the first clean run; complete the
     mandatory PST-01 polarity check before this step.
  4. With everything connected and unpowered, enable the supply. Capture one waveform per run.
  5. Repeat for 3 runs. Then repeat once with the maximum expected load connected (modules, or a
     digital load in constant-current mode as a stand-in at the recorded expected current).
- **Required tools:** Scope (4 channels), 2x-3x 10x probes (hub + VIN + optional 3V3 in one pass),
  bench PSU with current limit, DMM to verify the PSU setting at the hub.
- **Settings/configuration:** 20 MHz BW limit; DC coupling; hub and VIN captured simultaneously on
  the 4-channel scope (no two-pass workaround needed); ambient recorded; PSU limit recorded per run.
- **PASS/FAIL criteria** (tied to TPS757 limits in R9 Sec. 5.6.3 and design/Datasheets/tps757):
  - PASS: measured VIN peak at or below **5.5 V** (recommended ceiling) including overshoot, no
    sustained ringing or oscillation after settling.
  - CONDITIONAL: peak above 5.5 V but at or below 6.0 V absolute max - record and escalate to
    owner; 6 V is never a normal target (R9 Sec. 5.6.3).
  - FAIL: peak above 6.0 V, or sustained oscillation. Do not add a network automatically; address
    supply setting/leads/setup first per R9 Sec. 5.6.3.
- **Result sheet:** RS-PST-02 (Sec. 5).

### 2.3 PST-03 - Steady-state ripple spectrum and branch current sharing

- **Purpose:** Characterise the ripple spectrum at the hub and how ripple current shares between
  the central KO-CAP and the four ceramics (deferred item 2).
- **Procedure:**
  1. Board at steady state with representative LED/logic load, supply at 5.00 V.
  2. Measure hub ripple: AC coupling, 20 MHz limit, 10x probe, 50 mV/div class setting; capture at
     1 us/div and at a slow timebase; record the scope FFT (owner scope is FFT-capable per Sec. 3.1;
     confirm on the unit) for peak frequencies.
  3. Branch current sharing, interim primary method (no clamp probe owned - Sec. 3.2 item 3):
     measure ripple voltage across a known small series sense resistor temporarily added in the
     KO-CAP feed and in one ceramic feed, and cross-check the total against the supply's own
     current readout at the same load setting; convert to current using the known sense value.
     Mark the result SENSE-METHOD in the notes column.
  4. If a current clamp probe is acquired per Sec. 3.2, prefer it: clamp on the hub feed total,
     then on the KO-CAP branch feed; RMS-read each; mark CLAMP. Estimate-from-impedance remains the
     last-resort method, marked ESTIMATE.
  5. Record ambient at the board during measurement.
- **Required tools:** Scope with FFT, AC-coupled 10x probes, sense-resistor kit (interim) or current
  clamp probe (preferred once acquired), DMM for ambient, DMM/supply readout for total-current
  cross-check.
- **Settings/configuration:** 20 MHz limit for amplitude; full bandwidth acceptable for the FFT
  capture if recorded as such; steady state >= 5 min before capture; ambient recorded.
- **PASS/FAIL criteria** (tied to datasheet p.25/p.34):
  - PASS: measured KO-CAP ripple current RMS is at or below its temperature-derated rating at the
    measured body ambient: 1.410 A RMS at <=45 deg C; 1.410 A up to 85 deg C; 0.987 A above 85 to
    105 deg C; 0.3525 A above 105 to 125 deg C (p.34 T521-dedicated multipliers, at 100 kHz).
    Ripple frequency content within the 100 kHz reference band; no resonant peak indicating
    instability.
  - CONDITIONAL: ripple near the derated limit (>80% of it) - record, cross-check with PST-05.
  - FAIL: ripple above the derated rating, or a resonant/instability peak.
  - Note: R9 Sec. 5.6.1 sets no numerical hub ripple-amplitude budget; hub ripple voltage is recorded
    for evidence, not judged against an invented cutoff.
- **Result sheet:** RS-PST-03 (Sec. 5).

### 2.4 PST-04 - Load-step droop and recovery

- **Purpose:** Observe hub/VIN droop and recovery under representative load changes (R9 Sec. 5.6.3).
- **Procedure:**
  1. Board at steady state; CH1 hub, CH2 VIN (or two passes), DC coupling, 20 MHz limit,
     500 mV/div, 1 ms/div.
  2. Apply load steps with a digital load (owner-owned, Sec. 3.1) in transient/dynamic mode:
     program a low level at about 10% and a high level at about 90% of the expected PoC input
     current, with the fastest transient slew the load supports (record programmed levels and slew
     setting). The digital load replaces manual branch switching.
  3. Capture the droop minimum and the settling recovery; record peak/minimum, settling time, and
     the step size actually used (digital load setpoints plus a DMM cross-check).
  4. Repeat 3 times. Optionally vary the step window (e.g. 10 Hz and 1 kHz square-wave dynamic
     mode) to see the input network's response at different repetition rates; record the rate.
- **Required tools:** Scope (4 channels), 10x probes, digital load in transient mode, DMM.
- **Settings/configuration:** 20 MHz limit; ambient recorded; PSU current limit set above expected
  peak so the PSU never current-limits during the step (record limit); digital load programmed
  low/high levels, slew and repetition rate recorded.
- **PASS/FAIL criteria:**
  - PASS: VIN never exceeds 5.5 V during or after the step; no sustained oscillation; droop recorded
    with settling observable within the capture window.
  - CONDITIONAL: VIN 5.5-6.0 V transient during step - record and escalate.
  - FAIL: VIN above 6.0 V or sustained oscillation.
- **Result sheet:** RS-PST-04 (Sec. 5).

### 2.5 PST-05 - Board-level thermal: touchable surfaces (primary) and component body (secondary)

- **Purpose:** Two-tier thermal check (owner direction 2026-12-21, criteria revised same day).
  This is a desk-used device with human interaction (short key presses, 1-10 s), so the PRIMARY
  activity is LOGGING normal operational touchable-surface temperatures against an expectation
  band. The COMPONENT-BODY check is secondary: the 85 deg C figure originates from the owner's
  choice of industrial-range parts for certification headroom (UKCA/CE), not from a touch-safety
  limit. Confirms the thermal environment is also consistent with the ripple rating used in
  PST-03.
- **Procedure:**
  1. Board at representative maximum steady load for >= 30 min soak (or thermal equilibrium:
     temperature change < 1 deg C over 5 min). Load is a digital load (owner-owned, Sec. 3.1) in
     constant-current mode set to the expected maximum PoC input current; record the programmed
     current.
  2. Touchable-surface sweep (primary): IR camera over every surface a user can reach on the
     assembled PoC setup - keycaps, any exposed plastic, connector bodies, standoffs and board
     edges reachable from the desk. Record the hottest reachable surface and its location.
     Cross-check the hottest spot with a Type-K thermocouple if the IR reading is ambiguous
     (shiny surfaces read low).
  3. Component-body check (secondary): IR close-up of the KO-CAP plus the other hot parts
     (TPS757, ceramics); optionally a thermocouple on the KO-CAP case with kapton.
  4. Record: hottest touchable surface temperature, KO-CAP body temperature, ambient at board.
  5. Repeat once after a load-step stress cycle (PST-04) to catch transient heating.
- **Required tools:** IR thermal camera (primary); Type-K thermocouple optional cross-check;
  digital load in constant-current mode; DMM for ambient; camera.
- **Settings/configuration:** Emissivity set per surface finish (matte tape on shiny metal for the
  thermocouple cross-check); digital-load current and soak duration recorded; ambient and soak time
  recorded; note the human-reachable definition used (anything touchable in normal desk use).
- **PASS/FAIL criteria:**
  - PRIMARY (touchable surfaces - LOGGING, expectation band): record the operational surface
    temperatures at normal use. **Expectation band ~20-30 deg C**: a desk device used as a
    keyboard does not run warm, and anything noticeably above this band is itself the flag worth
    investigating. PASS = logged surfaces inside the band at normal operation; the band is an
    expectation, not a safety limit.
  - ABSOLUTE MAX bounds (owner-provided assumed public details, 2026-12-21 - IEC 62368-1 is a
    paid standard the owner will not purchase; these figures are recorded as owner-cited
    (via Gemini) assumed public details PENDING verification against any accessible public summary
    of the standard, and no further standard citation is fabricated here): plastic touchable
    surfaces with short contact during use (1-10 s): TS1 = 77 deg C; aluminium enclosure general
    housing, brief touches (<1-10 s): 60-70 deg C depending on touch likelihood; all TS2 limits =
    the same figures +10 K. The owner considers all of these TOO WARM for the use case - they are
    hard-max bounds only, never targets.
  - SECONDARY (component body): KO-CAP body at or below 85 deg C and the PST-03 derated ripple
    rating at the measured body temperature still exceeds the measured ripple current
    (self-consistent per datasheet p.34 multipliers). The 85 deg C gate is the certification-
    headroom figure from the industrial parts selection (owner statement 2026-12-21), with large
    margin to the 125 deg C part maximum (datasheet pp.4/25).
  - Verdict mapping: PASS = surfaces within the 20-30 deg C expectation band and component checks
    pass. CONDITIONAL = surfaces above the band but below the owner-provided absolute-max bounds -
    record, investigate the cause, owner decision. FAIL = any logged surface at or above the
    applicable owner-provided absolute-max bound, or component rating self-consistency broken.
- **Result sheet:** RS-PST-05 (Sec. 5).

### 2.6 PST-06 - Effective capacitance under bias and temperature

- **Purpose:** Confirm effective capacitance at the operating point, not just the 120 Hz/25 deg C
  nominal (deferred item 4; KO-CAP is stated bias-stable, datasheet p.1 benefits list).
- **Procedure:**
  1. Preferred (bench sample, off-board): measure with LCR/impedance meter at 120 Hz reference
     (datasheet measurement condition) and at 100 kHz; first at 0 V bias, then with 5.5 V DC bias via
     bias fixture/tee.
  2. Repeat at a raised temperature (~60-70 deg C hot plate or chamber, part socketed/handled per
     ESD and heat safety) if the bias fixture and thermal setup allow.
  3. If no bias-capable meter is available: record the 0 V measurement and mark the bias portion
     DEFERRED with the reason (do not silently skip).
- **Instrument status:** LCR/ESR capability unconfirmed - owner to check whether an owned DMM
  already covers it, else order per Sec. 3.2 (items 1-2). Until confirmed, the whole test is
  DEFERRED, not skipped silently.
- **Required tools:** LCR/impedance meter (100 kHz and 120 Hz modes; Sec. 3.2 item 1, or a
  DMM with equivalent function), DC-bias fixture or bias tee if the meter supports bias
  (Sec. 3.2 item 2 / assumption A-2),
  thermometer for part temperature, ESD-safe handling (mat, wrist strap).
- **Settings/configuration:** Part at 25 deg C +/-3 deg C for the baseline; bias 5.5 V +/-0.1 V;
  record fixture and lead compensation method (open/short compensation at the probe tips).
- **PASS/FAIL criteria** (datasheet p.3/p.25: 10 uF +/-20% at 120 Hz/25 deg C):
  - PASS: measured capacitance within 8.0-12.0 uF at the 5.5 V bias operating point.
  - CONDITIONAL: within band at 0 V but out of band under bias - record; polymer parts are not
    expected to drift, so an out-of-band bias result is a red flag worth analysis.
  - FAIL: outside 8.0-12.0 uF under the stated bias condition.
- **Result sheet:** RS-PST-06 (Sec. 5).

### 2.7 PST-07 - ESR cross-check at 100 kHz

- **Purpose:** Independently confirm the as-received part meets the 100 milliohm maximum
  (datasheet p.25); supports PST-03 interpretation.
- **Procedure:**
  1. Preferred: one as-received sample off-board, LCR meter ESR mode at 100 kHz, 25 deg C, 0 V bias,
     open/short compensation at the fixture.
  2. If measuring in-circuit: note that parallel ceramics and the network distort the reading; mark
     the result IN-CIRCUIT-APPROX and use it only as an upper sanity bound.
  3. Repeat on 3 samples if available; record each.
- **Instrument status:** LCR/ESR capability unconfirmed - owner to check whether an owned DMM
  already covers it, else order per Sec. 3.2 (items 1-2). Until confirmed, the whole test is
  DEFERRED, not skipped silently.
- **Required tools:** LCR/impedance meter with 100 kHz ESR mode (or a standalone ESR meter, or a
  DMM with equivalent function - Sec. 3.2 items 1-2); compensation kit; ESD mat.
- **Settings/configuration:** 100 kHz, 25 deg C +/-3 deg C, 0 V bias; part temperature equalised
  with the lab before measurement.
- **PASS/FAIL criteria** (datasheet p.25):
  - PASS: off-board measurement <= 100 milliohm at 25 deg C/100 kHz.
  - CONDITIONAL: in-circuit approximation only - record and mark.
  - FAIL: off-board measurement above 100 milliohm (indicates a defective or mislabelled part).
- **Result sheet:** RS-PST-07 (Sec. 5).

### 2.8 PST-08 - Input setting and VIN ceiling compliance

- **Purpose:** Verify the actual measured input across settings and loads stays within the TPS757
  recommended 5.5 V ceiling; the 6 V absolute max is a hard limit, not a target (R9 Sec. 5.6.3).
- **Procedure:**
  1. DMM (slow, accurate) plus scope (fast, peak-catching) at the hub and at VIN.
  2. Sweep the PSU setting from 5.00 V to the maximum intended operating setting in 0.1 V steps; at
     each step record hub DC level, VIN DC level, and scope-caught peak over 10 s at light and heavy
     load.
  3. Note the PSU sense point (remote vs local) and lead length used.
- **Required tools:** Bench PSU, DMM (2), scope, short leads per R9 Sec. 5.6.2.
- **Settings/configuration:** >= 60 s settle per step; ambient recorded; lead length recorded.
- **PASS/FAIL criteria:**
  - PASS: measured VIN at or below 5.5 V at all intended operating settings including peaks.
  - CONDITIONAL: 5.5-6.0 V at any intended setting - record; per R9 Sec. 5.6.3 fix the supply
    setting/lead/setup before considering any network change.
  - FAIL: above 6.0 V at any intended setting.
- **Result sheet:** RS-PST-08 (Sec. 5).

### 2.9 Related tests enabled by the bulk-caps PoC board

These are not SRC-01 acceptance tests; they collect evidence the bulk-caps setup naturally enables
or exercises the board as a system. Keep their results visually separate in the DEC package.

#### 2.9.1 PST-09 - 3V3 observed values at regulator and module contacts (record-only)

- **Purpose:** Record observed 3V3 at the regulator output and at module contacts during the runs
  above, as context evidence. Module window R5 CR-1: 3.135-3.465 V; ramp requirement per R5
  (poc-capture-readiness-r9.md Sec. 5.6.3). This does **not** qualify the TPS757 output network
  (SRC-13/SRC-14 remain the separate gate).
- **Procedure:** During PST-02/03/04, add a CH on 3V3 at the regulator output and, where
  accessible, at a module contact; capture startup ramp and steady values; record min/max and ramp
  time.
- **Required tools:** Scope, 10x probe, DMM.
- **Settings/configuration:** Same as the parent test; DC coupling.
- **PASS/FAIL criteria:** PASS if 3V3 observed within 3.135-3.465 V in steady state; out-of-window
  results are recorded and routed to the SRC-13/SRC-14 output-network work, not to this DEC.
- **Result sheet:** RS-PST-09 (Sec. 5).

#### 2.9.2 PST-10 - Supply lead-length sensitivity comparison (record-only)

- **Purpose:** Quantify the practical "short leads" precaution (R9 Sec. 5.6.2): compare startup and
  ripple with the intended short leads versus one longer-lead run, to size the margin.
- **Procedure:** Repeat the PST-02 startup capture and the PST-03 hub ripple capture with (a) the
  intended short leads and (b) leads about 1 m total length. Record the delta in peak, settling and
  ripple. Two runs each.
- **Required tools:** As PST-02/PST-03 plus one long lead set.
- **Settings/configuration:** Same settings as parent tests; lead lengths measured and recorded.
- **PASS/FAIL criteria:** Record-only. Informal expectation: short-lead run is the baseline PASS
  configuration; any large delta is noted for the DEC as evidence supporting the short-lead rule.
- **Result sheet:** RS-PST-10 (Sec. 5).

#### 2.9.3 PST-11 - Firmware exercise over JTAG: themes and I2C (added at owner request)

- **Pi note:** PST-11 is the ONLY test in this plan run with the Raspberry Pi Test Controller
  attached (plus the owner's general firmware/software work) - per the Sec. 2 Pi scope rule, every
  other test assumes no Pi is attached.
- **Purpose:** Exercise PoC firmware on the board through the exposed JTAG connection using the
  owner's Altera USB-Blaster: swap firmware images, verify the colour-theme builds render their
  intended colours, and verify I2C transactions on the encoder-module user pins.
- **Preconditions (board-design requirements, feed into `poc-board-design`):**
  1. The PoC board must expose the frozen USB-Blaster JTAG entry header (R9 Section 5.7.1, frozen
     2026-12-21 from the local Blaster user guide): 2.54 mm 2x5, pin 1 top-left = TCK, pin 2 GND,
     pin 3 TDO, pin 4 VCC(TRGT) from 3V3_ENIG via a 0-ohm link, pin 5 TMS, pins 6/7/8 NC,
     pin 9 TDI, pin 10 GND; header GND pins connect directly to the GND pours. The header sits in
     line at the break line of the on-board JTAG break-off tab: on a tab-intact board the default
     source A (on-board FT232H via the USB connector) is used and the Blaster header is left
     unconnected; on a broken-tab board the Blaster is the only JTAG source (source B). Record
     each board's tab state on the result sheet.
  2. The I2C connection must be exposed so transactions can be probed without probing module
     contacts. Assigned 2026-12-20/21 (R9 Sections 2.3/5.7.1/6.2): USM I2C SDA = module J1-47
     (FPGA pin 110, SDA-capable), SCL = module J1-45 (FPGA pin 111, SCL-capable), on a 2x6 IDC
     box header near the USM site with fixed 10 kohm pull-ups to 3V3_ENIG and boundary test points
     `TP-U-USM-SCL`/`-SDA`; 12-way IDC ribbon to an adapter on the Pi GPIO header (Pi side SDA =
     GPIO2, SCL = GPIO3). The ribbon GND pins common the board and Pi grounds; the `PI_5V_FEED`
     0-ohm positions are DNP by default until the Pi's actual draw is measured (R9 Section 2.3
     budget note). I2C roles: the FPGA/PoC board is always the SLAVE; the Raspberry Pi Test
     Controller is the MASTER; the control mechanism itself is a future owner discussion - this
     test only proves the physical link and slave-side transactions.
  3. PoC firmware builds must exist (theme variants and an I2C test build). **This test is
     CONDITIONAL on the firmware builds existing**; if they do not, mark the run DEFERRED with the
     reason - do not treat as FAIL.
- **Procedure:**
  1. Install the USB-Blaster driver on the Quartus host. On a broken-tab board (source B), connect
     the Blaster to the in-line JTAG header, observing pin-1 orientation (top-left); on a
     tab-intact board (source A), use the on-board USB connector instead and leave the Blaster
     header unconnected. Power the board.
  2. In Quartus Prime Programmer, scan the JTAG chain and confirm the target device is detected;
     record the detected device and cable USB ID.
  3. Program the baseline firmware image (.sof for SRAM work, or .jic for a flash configuration);
     record the image filename and programmer result.
  4. Theme exercise: load each colour-theme build in turn; for each theme, set a representative key
     state and photograph the LED rendering; compare against the theme definition (expected colours
     per position).
  5. I2C exercise: load the I2C test firmware; observe the exposed header pins with a scope or a
     logic analyzer; capture at least one full transaction (START, address, data, ACK/stop); verify
     the observed address/data bytes match the firmware's expected transaction.
  6. Record any bus-stuck, missing-ACK or malformed-transaction conditions verbatim.
- **Required tools:** Altera USB-Blaster (owner-owned); host PC with Quartus Prime (programmer and
  build toolchain); PoC firmware images. Logic analyzer: owned by the owner (8 channels, may be 12;
  channel count TBC) and sufficient for I2C decode - keep the optional-but-recommended framing: use
  it for the transaction capture, or a 2-channel scope with manual I2C decode if the analyzer is
  not set up for the run (slower, mark SCOPE-DECODE).
- **Settings/configuration:** Board powered from the bench PSU at the intended operating setting
  (5.00 V per PST-08 baseline); logic-analyzer thresholds at the module I2C bus voltage level;
  capture depth/sample rate recorded; theme photographs taken under consistent room lighting.
- **PASS/FAIL criteria:**
  - PASS: USB-Blaster detects the JTAG chain and programs the device; each theme renders its
    expected colours; at least one I2C transaction observed on the exposed pins matching the
    expected address/data with correct ACK behaviour.
  - CONDITIONAL: firmware builds not yet available - mark DEFERRED, keep the board-design
    requirements (JTAG header + I2C header bank) as the actionable output.
  - FAIL: JTAG chain not detected with a known-good cable/header, programming error on a known-good
    image, theme renders wrong colours, or I2C bus stuck/malformed on a known-good build.
- **Result sheet:** RS-PST-11 (Sec. 5).

## 3. Instrument inventory, acquisition list and assumptions

### 3.1 Confirmed inventory (owner answer, 2026-12-20)

| Instrument | Status | Used by |
| :--- | :--- | :--- |
| IR thermal camera | AVAILABLE | PST-05 (resolves A-3) |
| Oscilloscope, 4-channel, up to 100 MHz, FFT-capable (owner believes; confirm at first use) | AVAILABLE | PST-02/03/04/08/09/10 (resolves A-5) |
| 4x scope probes | AVAILABLE | Voltage probes for all electrical tests |
| DMM | 3x AVAILABLE | Rail/load/ambient verification |
| Calipers | AVAILABLE | PST-01 |
| Bench supplies, up to 30 A each, current-limited | 2x AVAILABLE | PST-02/04/05/08 |
| Digital loads | 2x AVAILABLE | PST-04 dynamic steps; PST-05 constant-current soak |
| Altera USB-Blaster + Quartus host | AVAILABLE (owner-stated) | PST-11 |
| Logic analyzer | AVAILABLE - 8 channels (may be 12; owner to confirm channel count after the new year) | PST-11 I2C decode (optional-but-recommended framing kept) |

### 3.2 Instruments to acquire (owner to source; functional specs only, no MPNs)

Specs below are functional capability ranges only - instrument sourcing and any part-number choice
are the owner's, per the component-lookup rule.

**Status (2026-12-20): pending owner inventory check.** The owner suspects one of his DMMs may
already have LCR/ESR functions built in; he will check and order the extra tools (LCR meter with
DC-bias capability, current clamp probe) only if needed. Items 1-2 are therefore unconfirmed
gaps, not confirmed absences.

1. **LCR meter** - plainly: an instrument that measures Inductance (L), Capacitance (C) and
   Resistance (R) of a component by applying an AC test signal. Needed for **PST-06** (effective
   capacitance under bias/temperature) and **PST-07** (ESR cross-check).
   Minimum capability: capacitance measurement at 100-120 kHz (covering the datasheet's 120 Hz
   reference and 100 kHz ESR test frequency); ESR/impedance measurement at 100 kHz; resolution
   suitable for a 10 uF part and sub-100-milliohm ESR (0.1 milliohm resolution preferred).
   DC-bias capability (built-in or via an external bias fixture/tee) is needed for the under-bias
   portion of PST-06; without it that portion stays DEFERRED per assumption A-2.
2. **ESR meter** - plainly: a dedicated meter that measures equivalent-series-resistance, often a
   function built into an LCR meter, or available as a low-cost standalone unit. Same tests as the
   LCR meter (PST-06/PST-07); buying the LCR meter (item 1) usually covers it, so a separate ESR
   meter is only needed if the owner prefers a cheap standalone for quick checks.
3. **Current clamp probe** - plainly: a clip-around probe that measures the current flowing in a
   conductor (wire) by sensing its magnetic field, without cutting the circuit. Needed for the
   preferred branch-current method in **PST-03**. Minimum capability: RMS and AC-coupled current
   measurement covering at least 0-5 A RMS with resolution around 10 mA, bandwidth to at least
   100 kHz-1 MHz (ripple is in the 100 kHz region). Fallbacks remain documented in PST-03
   (sense-resistor method, interim primary; supply-readout cross-check; impedance estimate,
   last resort).

### 3.3 Assumption status

| ID | Assumption | Status / fallback |
| :--- | :--- | :--- |
| A-1 | Current clamp probe for PST-03 branch current | **PENDING OWNER INVENTORY CHECK** - Sec. 3.2 item 3; order only if the check shows no coverage; interim sense-resistor method is primary until a clamp exists; results marked SENSE-METHOD/ESTIMATE |
| A-2 | LCR meter with DC-bias capability for PST-06 | **PENDING OWNER INVENTORY CHECK** - Sec. 3.2 items 1-2; an owned DMM may already cover LCR/ESR; if not, order per spec, else PST-06 bias portion stays DEFERRED; 0 V-only measurement is the partial fallback |
| A-3 | IR thermal camera or Type-K thermocouple for PST-05 | **RESOLVED** - IR thermal camera owned; thermocouple optional cross-check |
| A-4 | PST-05 thermal criteria (owner-set 2026-12-21): logging-based 20-30 deg C expectation band as primary; owner-provided absolute-max figures (77 deg C plastic TS1 / 60-70 deg C aluminium brief-touch / TS2 = +10 K) are assumed public details pending verification against any accessible public summary; 85 deg C component gate is the certification-headroom figure (secondary) | No action stalls testing; verify figures if an accessible public summary becomes available |
| A-5 | Scope with FFT and >= 100 MHz bandwidth | **RESOLVED** - owner scope is 4-channel, up to 100 MHz, FFT believed available; confirm FFT at first use; if absent, record time-domain captures and note FFT DEFERRED |

## 4. Evidence rules

1. **What counts as evidence per test:**
   - PST-01: annotated photo of the assembled board (polarity + gaps), caliper readings recorded on
     the result sheet.
   - PST-02/04/09/10: scope capture (screen PNG of the full display plus the raw .csv/.wfm export
     where the scope supports it) and the recorded PSU setting/limit; for PST-04 also the digital
     load programmed levels/slew/repetition rate.
   - PST-03: ripple capture(s), FFT capture, sense-resistor or clamp readings (method and any
     estimate basis noted).
   - PST-05: thermal image with the scale/legend visible, plus ambient and the digital-load
     constant-current setpoint.
   - PST-06/07: meter readings photographed or exported, with fixture/compensation method noted.
   - PST-08: step-table readings on the result sheet plus one representative capture.
   - PST-11: Quartus Programmer result screenshot (chain detected + program result), theme photos
     per theme, and logic-analyzer/scope captures of the I2C transaction with decode visible.
2. **Naming convention:**
   `PST-<id>_run<NN>_<short-desc>_<YYYYMMDD>.<ext>`
   Examples: `PST-02_run01_vin-startup_20270115.png`, `PST-05_run01_kocap-body_thermal_20270115.jpg`.
3. **Storage location:** create `bench-evidence/` under
   `.copilot/discussions/keyboard-led-poc-discussion/` at bench start. All captures and photos go
   there. Use repo-relative paths only when referencing files in committed documents (no machine
   absolute paths, per repo-state sanitisation rules).
4. **Where results live:** the result sheets in Sec. 5 of this file are the working record until the DEC
   is written. The DEC evidence package (Sec. 6) then assembles pointers to them; this plan file itself
   is updated with `Last Updated` only per document rules - measured values live in the sheets.

## 5. Result sheets (blank, fillable)

Fill one row set per run. `Verdict` values: PASS / CONDITIONAL / FAIL / PARTIAL / DEFERRED.
Verdicts are recorded by the owner; the recorder transcribes.

### RS-PST-01 - Pre-power inspection

| Run | Measurement(s) | Setting actually used | Date | Operator | Verdict | Notes |
| :-- | :------------- | :-------------------- | :--- | :------- | :------ | :---- |
| 1 | Worst neighbour gap (mm); courtyard clear Y/N; polarity Y/N; mark access Y/N; height fits Y/N | Board serial; camera used | | | | |
| 2 | | | | | | |

### RS-PST-02 - Connected-first startup

| Run | Measured value(s): VIN peak (V), hub peak (V), settling (ms/timebase), ringing Y/N | Setting actually used: PSU V, limit (A), probe point, 20 MHz Y/N | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 | | | | | | |
| 2 | | | | | | |
| 3 | | | | | | |
| 4 (max load) | | | | | | |

### RS-PST-03 - Ripple spectrum and current sharing

| Run | Measured value(s): hub ripple Vpp, FFT peak freq(s), KO-CAP ripple RMS (A), total RMS (A), method (clamp/sense/estimate) | Setting actually used: coupling, BW, soak time, ambient (deg C) | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 | | | | | | |
| 2 | | | | | | |

### RS-PST-04 - Load-step droop and recovery

| Run | Measured value(s): VIN droop min (V), recovery (ms), step size (A) | Setting actually used: load type, PSU limit (A), BW | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 | | | | | | |
| 2 | | | | | | |
| 3 | | | | | | |

### RS-PST-05 - Thermal

| Run | Measured value(s): hottest touchable surface (deg C) + location, KO-CAP body (deg C), ambient (deg C), self-consistency check Y/N | Setting actually used: method (IR/TC), emissivity/tape, soak (min), digital-load current (A) | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 (steady) | | | | | | |
| 2 (post load-step) | | | | | | |

### RS-PST-06 - Effective capacitance

| Run | Measured value(s): C at 0 V (uF), C at 5.5 V bias (uF), C at raised temp (uF), test freq/Hz | Setting actually used: meter, bias fixture, compensation, part temp (deg C) | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 (baseline) | | | | | | |
| 2 (biased) | | | | | | |
| 3 (hot, optional) | | | | | | |

### RS-PST-07 - ESR cross-check

| Run | Measured value(s): ESR (milliohm), sample ID | Setting actually used: 100 kHz Y/N, off-board/in-circuit, compensation | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 1 | | | | | | |
| 2 | | | | | | |
| 3 | | | | | | |

### RS-PST-08 - Input setting compliance

| Run | Measured value(s): PSU setting (V), hub DC (V), VIN DC (V), VIN peak over 10 s (V), load | Setting actually used: lead length (mm), sense point, settle (s) | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| 5.0 V step | | | | | | |
| next step | | | | | | |
| max setting | | | | | | |

### RS-PST-09 - 3V3 observed values (related, record-only)

| Run | Measured value(s): 3V3 at regulator (V), 3V3 at module (V), ramp time (ms), parent test ID | Setting actually used: probe point, coupling | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| | | | | | | |

### RS-PST-10 - Lead-length sensitivity (related, record-only)

| Run | Measured value(s): lead length (m), VIN peak (V), settling (ms), hub ripple (Vpp) | Setting actually used: parent test, PSU setting | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| short-lead 1 | | | | | | |
| short-lead 2 | | | | | | |
| long-lead 1 | | | | | | |
| long-lead 2 | | | | | | |

### RS-PST-11 - Firmware/JTAG exercise: themes and I2C (related)

| Run | Measured value(s): JTAG chain detected Y/N, image file programmed, themes rendered correctly Y/N (per theme), I2C transaction observed Y/N (address/data/ACK) | Setting actually used: Blaster cable, Quartus version, probe point, analyzer/scope decode, board PSU setting | Date | Operator | Verdict | Notes |
| :-- | :----------- | :----------- | :--- | :------- | :------ | :---- |
| baseline program | | | | | | |
| theme 1 | | | | | | |
| theme 2 (or more) | | | | | | |
| I2C check | | | | | | |

## 6. Process

1. **Recording during testing:** the operator (owner or delegate) runs the test; a recorder
   (squad scribe session or the owner) transcribes measured values, settings and verdicts into the
   matching result sheet **in the same session as the run**. No value is entered from memory later.
2. **Who records:** results entry is the recorder; verdicts and any CONDITIONAL dispositions are the
   owner's. The recorder never marks PASS unilaterally where the criteria are ambiguous - it marks
   PARTIAL and flags the ambiguity.
3. **Partial or failed runs:** never delete or overwrite. Mark verdict `PARTIAL` with a reason in
   Notes (e.g. wrong probe point, PSU glitch), keep the evidence files, and re-run as a new row.
   A `FAIL` row stays in the sheet permanently; the fix-and-re-run produces a new run row.
4. **Environment capture:** every run records ambient temperature and humidity at start; the
   recorder confirms the Sec. 2 common configuration lines were actually applied (BW limit, coupling,
   compensation).
5. **Plan changes:** if a procedure step proves unworkable, the fix is proposed in the Notes column
   and applied to this file as a new version bump with `Last Updated` only - prior run rows keep the
   settings actually used.

## 7. DEC evidence package (assemble at test conclusion)

To support the DEC entry created at conclusion (new `design/Design_Log/DEC-NNN_*.md` plus an
`index.md` row; existing DEC files untouched, per TERTIARY):

1. All completed result-sheet rows for PST-01 through PST-11, with verdicts (PST-11 rows may be
   DEFERRED if firmware builds or the I2C header bank are not ready; that deferral is itself part
   of the package).
2. The evidence files listed in Sec. 4, referenced by their `bench-evidence/` relative paths.
3. A deviations log: every PARTIAL run, any skipped/DEFERRED sub-item (e.g. PST-06 bias portion if
   assumption A-2 fails), and any settings that differed from Sec. 2.
4. The owner's verdict statement on SRC-01: accept `T521B106M016ATE100` as the SRC-01 centre
   input-star capacitor, with any conditions attached.
5. Instrument list actually used, and which assumptions (Sec. 3) fell through or held.
6. Explicit out-of-scope statement: key mechanics, debounce, LED optics, SRC-09 jacks, TPS757
   output-network qualification and TEMPEST are not decided by this package.

## 8. References

- [KEM_T2076_T52X-530_Datasheet.md](KEM_T2076_T52X-530_Datasheet.md) - gap-filled datasheet,
  including the Entry 40 T521 qualification and comparison section (pp. 3/9/25/33/34/36-37/39/44).
- [owner-input-log.md](owner-input-log.md) - Entry 40 (T521 proposal, codes, engineering
  comparison) and Entry 39 (T520 history).
- [clarifications-r9.md](clarifications-r9.md) - Sec. 3 open SRC-01 row.
- [poc-capture-readiness-r9.md](poc-capture-readiness-r9.md) - Sec. 5.6.1 (input-star circuit and
  sourcing table), Sec. 5.6.2 (startup posture), Sec. 5.6.3 (lab stability work, TPS757 limits).
- [README.md](README.md) - sourcing register, SRC-01 rows.
- Pre-verification report: Morgan session output, 2026-12-20, verdict PASS with deferred bench
  items (not committed as a file; QUINARY read-only constraint applied to that task).
- `design/Datasheets/tps757-datasheet.md` - TPS757 5.5 V recommended / 6 V absolute VIN limits
  cited by R9 Sec. 5.6.3.
