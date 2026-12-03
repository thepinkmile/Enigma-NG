# Squad Replies to Owner Questions 4 and 8

**From:** Morgan (Senior Electronics Engineer), 2026-11-26
**Status:** Recommendations and explanations only. No decision is made and no design file was
changed. Part data tagged [V] comes from local datasheets; [T] is training knowledge, unverified.
Findings below were produced by Morgan from the design documents and have not been independently
re-verified by the squad.

## Part 1 - Q4: theme-colour delivery options

### 1. The current mechanism

- U1 is the USM colour store ("exact device TBD", reserved at I2C `0x39`), holding four
  CM5-written styles (USM `Design_Spec.md` FR-USM-01/02/03, DR-USM-05/07/08).
- It drives `RED/GREEN/BLUE/ILLUMINATION_DRIVE_{1-4}_N` (16 signals) to both HID-facing
  connectors J3 and J4 (DEC-107). Pin map: `User_Settings_Module/Board_Layout.md` section 3.
- **No pin is free** on those connectors: 8 `3V3` + 4 I2C + 16 colour + 10 JTAG/reset + 12 GND = 50.
- The Encoder-module CPLD has no colour role; the ENC connectors carry no colour pins.
- Cypher-Input drives LEDs through shared banks (U5/U6/U7 SQ2319ADS P-MOSFETs from `5V_MAIN`, U8
  BSS138 low-side illumination), so every key shows the same colour. Worst case 1.26 A
  (42 x 3 x 10 mA, `Power_Budgets.md`). Which style drives the bank is an open item.
- Cypher-Output uses the same topology (worst case 0.03 A); no I2C connected.
- RV1 is a Bourns 3310P-001-503L 50k pot on the USM; its interaction with the four styles is
  undefined and the USM has no ADC, so it has no defined consumer yet.
- Whether the 16 lines are PWM or static is undefined. DEC-087 (2026-08-14) did record an
  RV1-controlled 555 gating U8 on Cypher-Input; the current documents no longer match it.

### 2. The 555 astable + RV1 idea

Not a rubbish idea: it is the architecture DEC-087 recorded.

**What it achieves:** a global multiplicative dimmer (555 duty ANDed with the colour drive) with
no ADC, no I2C and no CM5; RV1 keeps working when software is dead. MIC1555 data [V]: 2.7-18 V,
about 1 uA static, astable period 1.4 x R x C, duty adjustable with two diodes and a variable
resistor.

**Problems:**

1. Beat artifacts: two asynchronous PWMs ANDed together beat at |f1 - f2|; at low colour duty
   each period holds 0 or 1 chopper pulse, so brightness jitters - worst at the very-low levels
   wanted here.
2. One global line: per-key colour must be made in the MAX10 anyway.
3. No digital visibility: the CM5 cannot read the dimmer; no software floor or default.
4. Duty range about 1-99% [V]; true "off" unverified; a linear pot is poor at the low end (log
   law needed) [T]; "never off by default" needs a minimum-duty floor.
5. About 6 parts (555, C, 2 diodes, 1-2 R, RV1); new RefDes need approval.
6. Needs a connector pin and none are free.

**Salvageable:** use the 555 as an RV1-to-PWM converter that produces data, not an analogue
combiner. It drives one `DIMMER_PWM` line to the HID MAX10, which measures the duty with a counter
and scales its own PWM digitally and synchronously. That removes the beat problem and gives the HID
one pin, no comms and a digital value. The PoC can test both "analogue AND" and "capture as data".

### 3. Delivery options

Pin counts are taken from the 16 colour pins ("reassigned"), since none are free.

- **(a) Static index.** USM supplies `THEME_ID[2:0]` (8 themes x 4 styles) plus a static
  `DIM[2:0]`; the HID holds the RGB table. 6 pins (reassigned), frees 10. MAX10 table lookup, then
  its own phase-staggered PWM. Theme changes at run time by rewriting the table over JTAG
  (DEC-089 precedent: UFM write via the FT232H; MAX10 flash equivalent [T]), by gateware, or via
  option (e). Fit with Q7: excellent (static pins, no bus; pulls give a default theme if the USM is
  unplugged). Very-low-brightness quality: excellent (local resolution). Standby: near zero.
  Complexity: low.
- **(b) 16 PWM lines (as today).** 16 pins (existing). Pass-through to the gates (A) or the MAX10
  captures duty and re-synthesises (A+, B, C, D). Full run-time change via U1 over I2C. Quality
  depends on the undefined USM PWM resolution; all colours in phase give worst-case 1.26 A steps
  (cannot stagger without a MAX10). Complexity: low (A), medium (others).
- **(c) Analogue levels** (DAC or filtered PWM per channel on the USM). 12-16 analogue pins.
  Poor at low levels: R/G/B turn on at different voltages so hue shifts and Vf spread hurts
  uniformity [T]; 12-16 DAC channels; a 10M04SC-class part probably has no ADC [T]. Complexity:
  high. Not recommended; test one channel only to quantify hue shift.
- **(d) Shared dimmer + index.** One `DIMMER` line (PWM from 555 + RV1, or CM5-set PWM) plus
  `THEME_ID[2:0]`. 4 pins, frees 12. MAX10 measures duty and scales digitally. Excellent if
  captured digitally; a 555 analogue-AND is poor (beat). Complexity: low-medium.
- **(e) Serial stream.** Unidirectional one-wire or CLK+DATA(+LATCH) frame (about 100 bits,
  repeated) carrying four styles of RGB plus dimmer. 1-3 pins. MAX10 deserialises into registers,
  then PWM. Excellent for Q7 (no I2C); a CRC and a default table cover a lost USM. Full run-time
  change with no local table, but the USM generator must be a small programmable device (U1 TBD).
  Complexity: medium.
- **(f) I2C** (HID reads U1 at 0x39 as master, or CM5 writes a MAX10 slave). 0 new pins. Conflicts
  with Q7; needs multi-master arbitration with the CM5; HID depends on bus health. Included for
  completeness.
- **(g) Where the dimmer lives.** (g1) a digital scale applied to every PWM duty in the HID logic:
  best quality, zero extra cost, no extra pins beyond (a)/(d). (g2) an analogue reference setting
  LED current in a constant-current stage: colour shift and spread as (c), needs an analogue pin,
  reference IC; A/A+ only.
- **(h) Others.** h1 reuse `ILLUMINATION_DRIVE_{2-4}` pins as dimmer/strobe/data; h2 table in HID
  flash plus (e) for updates; h3 phase-staggered local PWM; h4 failsafe defaults when the USM is
  absent; h5 a local LED rail (Q11) - not needed for any option and would need full layer, shield
  and decoupling review.

**Practical note:** adopting (a), (d) or (e) frees 10-15 of the 16 colour pins, the only realistic
source of "unallocated pins" for a production signal set (Q3).

### 4. Round 1 LED option fit

- (a) static index: A on Output only (Input is shared-bank); A+ works; B natural (table as 24-bit
  pixels); C works; D natural.
- (b) 16 PWM: A native; A+ via MAX10; B/C/D need duty capture first, so no gain over (a).
- (c) analogue: A/A+ feasible but poor at low levels; pointless for B/C/D.
- (d) dimmer + index: works with all five (8-bit pixel resolution at low levels is poor in B [T]).
- (e) serial stream: works with all five.
- (f) I2C: natural for C; others work with the MAX10 as master.
- (g) logic dimmer: A+, B, C, D and A on Output; hardware dimmer: A/A+ only.
- (h) failsafe defaults and phase staggering apply to all.

### 5. Recommended PoC theme-source section

A mode selector (DIP or firmware) with all 16 lines broken out to test headers:

1. Static index (a)/(d), dimmer as DIP bits or PWM.
2. Per-colour PWM (b), pass-through and capture.
3. 555 + RV1 dimmer (d): AND with the MAX10 PWM, and capture as data.
4. Serial stream (e), from the FT232H or a MAX10 loopback.
5. I2C read (f), for completeness.

The MAX10 applies the Q5 colour-role logic plus the global scale (g1). Measure for each: lowest
usable level, beat/flicker, standby current and peak current.

Cross-cutting: pulls at the HID inputs so an open or unpowered USM gives a dim default (Q2);
phase-staggered local R/G/B PWM to cut the 1.26 A steps; a flicker-free PWM frequency [T].

## Part 2 - Q8: what "key state" and "tapping switches" mean

**What the backlight needs to know:** which single key is down, and whether Shift is held. That
gives Colour 1 (idle), 2 (key pressed), 3 (Shift held, idle) and 4 (Shift held, key pressed).

**How keys are wired today (64-Character):**

- Each key has its own wire (one-hot, no scan matrix): PB[0:25] letters, PB[26:35] digits,
  PB[36:37] `+` `/`, PB[38:39] the two Shift keys; PB[40:63] spare
  (`Cypher_Input_64_Char_Design.md` section 3).
- The ENC CPLD debounces them (`Encoder_Logic.md` section 5), consumes Shift as a modifier
  (section 6.4) and emits a 6-bit `ENC_DATA` plus `ENC_ACTIVE_N`, LOW only for a debounced
  printable event.
- Space and Enter are not on the PB bus; they go to U4 (PCA9534A, 0x38, I2C2)
  (`Cypher-Input/Design_Spec.md` section 3a), so the encoder never sees them.
- 26-Character and 10-Numeric have no Shift. Only 64-Character does. (Space/Enter on 26-Character
  not found; to verify.)
- Cypher-Output has no keys: it gets only the decoded code plus `ENC_ACTIVE_OUTPUT_N`.

**Two ways to get key state:**

1. **Read the encoded result** (6-bit code + active flag + Shift sense): about 9 pins on a separate
   controller. Limits: a/A merge into one code, one event at a time, Shift visible only for
   letters, and Shift/Space/Enter never raise `ENC_ACTIVE_N`.
2. **"Tap" every switch:** take each key's own wire into the colour logic. On a separate
   controller that is 42 input pins (40 PB + Space + Enter) plus routing and a duplicate debounce.
   It gives per-key position, native Shift, independent keys and Space/Enter.

**On the PoC MAX10:** because it combines encoder and colour logic (Q3), PB[0:39] and the Shift
keys are already inside the chip with the debounced one-hot bank, so "tapping" costs no pins.
Space/Enter would need 2 extra inputs (for example on spare PB lines, which would need a DEC) and
would remove U4 and its I2C use (Q7).

**Worked example (64-Character): press A while Shift is held**

| Step | Shift PB[38] | A PB[0] | ENC_ACTIVE_N | Lamps |
| :--- | :--- | :--- | :--- | :--- |
| Idle | 0 | 0 | HIGH | All Colour 1 |
| Shift held | 1 | 0 | HIGH (consumed) | All Colour 3 |
| A pressed | 1 | 1 | LOW, `ENC_DATA` = uppercase A | A = Colour 4, others Colour 3 |
| A released | 1 | 0 | HIGH | Back to Colour 3 |
| Shift released | 0 | 0 | HIGH | Back to Colour 1 |

Without Shift, pressing A gives Colour 2 on that key and Colour 1 elsewhere.

**Cypher-Output caveat:** it sees uppercase only for letters, so Colour 4 can only follow shifted
letters unless an extra case signal is added (and assumes the cipher preserves the case class,
not yet checked).

**Recommendation:** use the internal debounced one-hot bank plus the Shift keys inside the combined
MAX10; bring Space/Enter into the MAX10; keep `ENC_DATA`/`ENC_ACTIVE_N` for Cypher-Output and as a
fallback if the logic is ever a separate device (then use the 9-pin read plus Shift sense and
accept the Space/Enter and multi-key limits).

**Question for the owner:** should a pressed Shift key itself show Colour 4?

## Conflicts flagged (not resolved)

1. DEC-087 records RV1, the 555, a `74HC157` mux and a `SHIFT_ACTIVE_N` network on Cypher-Input;
   current documents put RV1 on the USM and say Cypher-Input has no local colour-selection
   circuit. No later DEC amends DEC-087 (next number DEC-110).
2. Stale text: `Encoder_Module/Board_Layout.md` section 1b (555 `BRIGHTNESS_PWM` feeding GCLK0) and
   `Cypher-Output/Design_Spec.md` section 4 (Cypher-Input generating colour via a local I2C GPIO
   expander).
3. Q3 says the MAX10 receives the theme signals, but the ENC connectors carry no colour pins, no
   spare I/O is claimed (`Encoder_Module/Board_Layout.md` section 4.2), DEC-087 and
   `Cypher-Input/Design_Spec.md` section 3 reserve all 64 PB lines, and the USM connector has 0
   free pins; any change amends DEC-107 and DEC-104.
4. Q5 defines Colour 4 as shifted + pressed; USM `Design_Spec.md` section 2 and DEC-107 treat it as
   reserved/not consumed.
5. 26-Character and 10-Numeric have no Shift, so only Colours 1 and 2 apply there.
6. Q7 asks to reduce I2C, but Cypher-Input uses U4 on I2C2 for Space/Enter and U1 is an I2C slave
   at 0x39.
7. Q3 says "MAX II"; the Encoder spec is an EPM570T100I5N, while `Certification_Evidence.md` lists
   a 10M02SCE144C8G (round 1 section 9). Q12's `10M04SCE144I7G` datasheet was not checked.
8. `Encoder_Logic.md` section 6.4 lists the extra symbols as `+` and `=`;
   `Cypher_Input_64_Char_Design.md` section 2 says `+` and `/`.
9. Q10 versus DEC-102 (FT232H self-powered on 3V3 VREGIN; 5V_USB net retired) - from an earlier
   read, not re-checked in this pass.
10. Q11 local LED rail would be a new rail; `Power_Budgets.md` shows 88.3% utilisation.
11. Q6 says "based on my answer to question 4"; read as Q5 (owner to confirm).

## What the new answers change in round 1

- Q3: the "9 pins instead of 42" assumption no longer applies; the key lines are inside the chip.
- Q7: the I2C options (MAX10-emulated USM at 0x39, I2C read, CM5 write) become "for completeness";
  PCA9685 remains only a candidate for U1.
- Option C (I2C driver) is no longer first-ranked unless a board-local bus is accepted.
- Q5/Q6: per-key colour on Input is firm, so plain Option A is out for Input; only A+, B, C or D
  remain. The Output "style mux keyed on uppercase" becomes Colour 2 versus Colour 4.
- Q2: baseline-off and idle-timeout-to-off are rejected; an automatic fall to a lower dim level is
  still to be confirmed.
- Entry 1: LED on the south edge overrides the north-LED assumption; Q14 (TEMPEST) is closed.
- Option B's ~1 mA per-pixel standby matters more given the low default current.
- PoC power input becomes a bench supply (about 15 V / 30 A) with USB for JTAG, rather than 5 V.
- Entry 1 additions: Cypher JTAG components, a 6-LED binary key display, bulk-cap store and
  banana sockets.

## Not verified by Morgan

- Bourns 3310 datasheet; Cypher-Output 26-Character and 10-Numeric files; `Cypher/Board_Layout.md`
  section 4; the Encoder debounce time.
- No MAX10 datasheet analysis (excluded). MAX10 ADC availability and flash write access are [T].
- Generic LED statements (hue shift at reduced voltage, flicker thresholds) are [T].
