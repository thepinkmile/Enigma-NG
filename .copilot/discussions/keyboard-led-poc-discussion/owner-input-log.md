# Product Owner Input Log

**Status:** Owner responses complete through Entry 8 (2026-11-27) informed
`options-analysis-r2.md`, a proposal only. Entries 9 to 13 are the owner's review feedback on Round 2
(layout partitioning, active-low convention, Shift handling, power-up LED behaviour, wake key).
Entry 14 closes that feedback and starts Round 3. `options-analysis-r3.md` and
`poc-capture-readiness-r3.md` reflect Entries 9 to 14 and supersede Round 2 where they differ.
Entry 15 is the owner's Round 3 feedback (floorplan accepted, USM-firmware timeout and activity
link, and the MAX10 Encoder_Module board added to the PoC scope). Entries 16 and 17 are the
first and second batches of answers to `clarifications-r3.md`. None of Entries 15 to 17 is yet
reflected in the Round 3 files.
No production design file has been changed from these inputs; schematic capture, PCB layout, and
design-file updates still require the owner's approval.

Entries are verbatim intent, lightly structured. Figures marked *(owner-supplied, from a web
search)* have not been verified against a manufacturer drawing.

## Entry 1 (2026-11-26) - Cherry-MX geometry, MAX10 scope, PoC test aims

### A. Cherry-MX switch geometry *(owner-supplied, from a web search)*

| Item | Value |
| :--- | :--- |
| Switch housing footprint | 15.63 mm x 15.63 mm |
| Total switch height | 18.5 mm (15.2 mm above the PCB surface to the top of the stem) |
| LED centre offset | Standard MX RGB SMD LEDs sit 5.08 mm (0.200 in) north (or south) of the stem mount post (X = 0, Y = +5.08 mm) |
| Maximum SMD LED package clearance | Base recess takes compact SMD packages (1616 or 0606 class) up to about 1.6 x 1.7 x 0.6 mm, or reverse-mount LEDs shining up through a PCB cutout |
| Larger packages | Standard 3528 (PLCC-4) and 5050 collide with the bottom housing unless reverse-mounted through a hole in the PCB |

Owner requirements and notes:

- **LED position is SOUTH (bottom edge) of each switch.** The owner's keycaps have their
  illumination light path at the bottom, so switches must be mounted with the LED on the south
  edge. This overrides the north-facing reverse-mount assumption in round 1 (relevant to open
  question 1 and the LED mounting face follow-on).
- Cherry-MX datasheets do not describe this alignment properly. The squad may be able to
  extrapolate the LED/cutout alignment from the **schematic footprint already added to the KiCAD
  library**. Not yet examined.

### B. MAX10 scope on the PoC

- In the real keyboard the MAX10 controls the logic for each key or lamp, so the PoC should use
  **only pins that are not already allocated** on the production design, unless absolutely
  necessary.
- If a second MAX10 proves necessary on the keyboard and lightboard, that would effectively mean
  **two Encoder_Modules** on those boards. This is only to be raised if the pin budget forces it;
  it is not a goal.

### C. Additional PoC requirements

1. **Cypher Board JTAG components on the PoC.** The owner is considering the PoC as an
   opportunity to test the JTAG components from the Cypher Board as well.
2. **Power and PC connection.** Main power via standard **banana sockets/cables**; a **USB
   connector** to attach a PC for JTAG connectivity (i.e. the FT232H-style JTAG path).
3. **6-LED binary key-state display.** A cluster of 6 LEDs near a board edge showing the binary
   representation of the depressed key, to replicate the main system's FPGA logic
   (`ENC_DATA[5:0]`).
4. **Bulk-cap store.** The same bulk-capacitor store as the real system, placed near the banana
   connectors to mimic a real setup, so the owner can probe it for detailed power-budget
   information.

### Squad notes (not decisions; for when responses are complete)

- Item C.1 touches JTAG chain ownership (USM §4) and the Cypher JTAG Hub; the PoC would exercise
  a stand-in for the Cypher-side JTAG components, not change the chain mapping.
- Item B interacts with open questions 3 (production controller location), 8 (key state source)
  and 12 (MAX10 variant); item C.2 with 9, 10 (power input, uA meter) and 12.
- Item C.3 duplicates the key-state source in open question 8 as a visible output.
- Cherry-MX geometry (A) feeds open questions 1 and 13 (light path, PCB thickness/cutouts) and
  the hot-swap socket (CPG151101S11) orientation.
- None of this has been analysed or reconciled with round 1 yet.

## Entry 2 (2026-11-26) - Answers to open questions 1 and 2

### Q1 - Keycap / light path

- Current keycaps are believed to have **shine-through legends** (owner "believes"; not yet
  confirmed against the actual keycaps).
- The **USM will have a dimmer**, so the user can adjust brightness - for example when the keys
  are used for a halo effect.
- **Design rule: design for the worst-case lighting option** (the case needing the most light
  through the legend / light path), not the typical one.

### Q2 - Brightness target and battery behaviour

- Target brightness is **not high**: just enough that keys can be identified easily in a dark
  space. The machine replicates an old wartime computer, so it should be **as dim as possible
  while remaining useful**.
- **Battery operation: dim, not off.** Off must not be a default or automatic state. The user can
  turn the lighting off with the USM dimmer control.

### Squad notes (not decisions; for when responses are complete)

- Q1 "worst case" and Q2 "as dim as possible" pull in opposite directions: the worst-case light
  path sets the **maximum drive capability** the LED circuit must provide, while the default
  brightness and the battery level sit well below it. Round 2 will need to state both the
  worst-case LED current used for sizing and the default/battery current used for the power
  budget.
- Q2 rules out auto-off or idle-timeout-to-off as a default or battery behaviour. It leaves
  open whether an automatic reduction to a lower dim level (never off) is acceptable; to be
  confirmed with the owner when responses are complete.
- Q2 implies a very low default LED current, which makes fixed overhead (SK6812-class standby of
  about 1 mA per pixel, driver-IC quiescent current) a *larger* share of the total at the default
  and battery levels, and makes low-current dimming resolution and linearity important. This
  favours options with no per-key standby cost; to be quantified in round 2.
- The USM dimmer is taken from the owner's statement; how it reaches each HID board (analog
  level, PWM or I2C) has not been checked here and belongs with open questions 4 and 7.
- Still recorded only; nothing analysed, reconciled with round 1, or applied to design files.

## Entry 3 (2026-11-26) - Answers to open questions 3 to 14

### Owner answers

| Q | Owner answer (recorded as given) |
| :--- | :--- |
| 3 | The "LED controller" is the MAX10 FPGA. In the current design this is a MAX II CPLD on the Encoder_Module. The owner is looking at a move to MAX10 (more logic; basic security features for CE marking). The PoC MAX10 is a combination of the encoder/decoder logic and the USM colour-theme signals. Those signals may need to be redefined depending on the LED option chosen after PoC testing. |
| 4 | Theme signals are currently expected to be PWM, but the PoC exists to test alternatives, so it must cater for any other option that may be better. The owner expected the CPLD output to be mixed with an astable 555 timer controlled by RV1, but accepts that may be a poor idea. **The owner asks the squad for options for the theme-colour delivery mechanism.** |
| 5 | Colour 4 is currently undefined (future use). For the PoC: **Colour 1** = normal backlight; **Colour 2** = backlight of the single key being pressed; **Colour 3** = shifted backlight; **Colour 4** = shifted and pressed (single pressed key). Likely the direction for the final design. |
| 6 | Not concerned about Cypher-Output circuitry: only one LED is ever lit at a time and it is Colour 2 or Colour 4 (owner wrote "based on my answer to question 4"; read as question 5, to be confirmed). Whatever is easiest and cheapest. |
| 7 | HID controllers should take the theme signals as inputs and do the rest locally. No communications if possible; the owner wants to reduce I2C usage. |
| 8 | Owner does not understand the question and asks what "key state" and "tapping switches" mean. **The owner asks the squad to elaborate.** |
| 9 | Size is not important for the PoC. Clear areas for easy testing and probing. Roughly a numberpad-sized area for each option under test, to give a good feel for usage. |
| 10 | Board powered from a bench supply (owner believes up to 15 V / 30 A). The JTAG IC should be powered from USB if possible (owner believes the PC, not the PoC board, powers it). Owner has several decent multimeters and a load that can be used to test the power rails and bulk caps at extremes. |
| 11 | Main rails are 3V3 and 5V. A more local HID rail is acceptable, perhaps generated on the USM; it would need a full review of board layers, shielding and inter-board decoupling. |
| 12 | PoC MAX10 part is likely the Altera `10M04SCE144I7G`. The owner believes its datasheet is now in `.copilot\discussions\max-10-fpga-details\` (not yet checked by the squad). |
| 13 | PCB thickness depends on the number and type of layers. Use `Global_Routing_Spec.md`, which holds the JLCPCB stack-ups the owner is currently considering. |
| 14 | TEMPEST rules do not really apply: these are the keyboard and lampboard, where being able to know the data is exactly the purpose of the HID components. |

### Squad notes (not decisions; for when responses are complete)

- **Q5/Q6 consequence for Option A:** Colours 2 and 4 give the pressed key a different colour
  from every other key, so per-key colour selection is now a firm requirement on Cypher-Input.
  Round 1 found that the existing analog drive (Option A) cannot do per-key colour without the
  A+ variant. To be re-ranked in round 2.
- **Q5 and the 26-Character variant:** Shift sensing exists on the 64-Character variant only, so
  the 26-Character board would only use Colours 1 and 2. To be confirmed with the owner.
- **Q7 versus Option C:** the I2C scanned-matrix driver ranked first in round 1 is configured over
  I2C. If the driver sits on a board-local bus between the HID MAX10/CPLD and the driver, it does
  not use the system I2C. To be confirmed with the owner whether a board-local bus is acceptable.
- **Q10 and DEC-102:** production moved the FT232H to 3.3 V VREGIN self-powered operation and
  retired the 5V_USB net (checkpoint 191, DEC-102). A USB-powered JTAG IC on the PoC would
  differ from that configuration, and the JTAG IC's I/O supply and drive into an unpowered PoC
  need defining. To be raised in round 2. The banana-socket supply voltage(s) are also still to
  be defined.
- **Q12:** `10M04SCE144I7G` is an industrial-grade part, relevant to the grade finding in
  `Certification_Evidence.md` (feeds `cpld-production-replacement`, deferred). Datasheet location
  not yet checked.
- **Q11:** a local HID LED rail would be a new production rail; flagged as needing a full review
  per the owner's note.
- **Q14:** TEMPEST not applicable per owner; closes the question.
- Squad replies to the owner's Q4 and Q8 requests are in `squad-replies-q4-q8.md`, including
  eleven flagged conflicts with existing documents. Nothing has been actioned.

## Entry 4 (2026-11-27) - Follow-up on Q4, Q8, Q3, Q5, Q6, Q7 and Q10

Given in response to the squad's Q4/Q8 replies. Some answers span several questions; the owner
marks which question each part answers.

### Owner answers

| Q | Owner answer (recorded as given) |
| :--- | :--- |
| 4 | The 555 only converts RV1 into a PWM signal (the owner's original thinking). The MAX10 **on the USM** then mixes that with the RGB values of each colour theme. The MAX10 output is 4 colours x 3 PWM signals = **12 pins to each HID board**. Each HID board uses those signals locally to determine the colour to apply. The keyboard is the biggest issue, as all keys are illuminated at all times while on. **New idea, posed as a question:** a timeout on the keyboard illumination, plus an extra "wakeup" key on the USM that only re-activates the illumination and supplies no data into the cypher system. |
| 8 | Key entry down-selects the theme colours by Shift: **not shifted, Colours 1 and 2 are available to the keys; shifted, only Colours 3 and 4.** Each key then chooses between its normal colour (1 or 3) and its pressed colour (2 or 4), purely from its own key press: "a sort of 3-bit selector mux at each LED based on if the key is pressed or not". **The Shift key itself shows Colour 4 when depressed, and the non-shifted theme colour when not depressed.** The owner's text wrote "shifted (colour 2 or 4) or the normal (colour 1 or 3)"; read as pressed (2 or 4) versus normal (1 or 3), to match Q5. |
| 3 | Theme colours are set in the USM MAX10 **by its JTAG**: programmed into the USM at startup and re-programmed only when the user chooses, from the CM5 via the JTAG programmer on the Cypher Board. In a future update the owner expects custom communications with all Encoder_Modules over an I2C-like connection (a separate discussion). So **only the output theme signals and the input PWM signal** should be required on the USM. |
| 5 | The current spec treats Colour 4 as reserved, but the owner has now decided the four colours are used as described in this discussion. |
| 6 | The owner is not sure why the squad read it wrongly: all responses are prefixed with the question identifier, and some questions overlap, so an answer can relate to more than one question (for example the Q8 answer here refers to part of the Q4 answer). The owner asks to be told if something looks wrong. |
| 7 | 26-Character and 10-Numeric variants use **Colours 1 and 2 only**. Space and Enter should just be signals back to the USM, which relays them to the CM5 over its comms (JTAG now, later I2C), as for Q3. |
| 10 | Build the PoC JTAG circuitry **the same way as the main design defines it**, as a way to prove the design. If it does not work, change it later. |

### Squad notes (not decisions; for when responses are complete)

- **Q10 supersedes the Entry 3 wish for a USB-powered JTAG IC.** The PoC follows the production
  JTAG circuit, so the DEC-102 conflict is resolved in favour of the production design. The
  PoC then needs its own 3V3 source for that circuit; the banana-socket supply voltage(s) and
  how the 3V3 is made are still open.
- **Q3/Q4 put a MAX10 on the USM.** Today U1 is the USM colour store (device TBD, reserved at
  I2C 0x39), written by the CM5 over I2C. Theme data would instead be loaded through JTAG. To
  be examined later: where a USM MAX10 sits in the JTAG chain agreed this session, the future
  of the I2C 0x39 role, and RV1's consumer (the PWM input to this MAX10).
- **Q4 changes the pin count.** 12 PWM lines replace the current 16 (RGB plus ILLUMINATION per
  colour). The owner did not say whether the four ILLUMINATION_DRIVE lines go away. Whether the
  freed USM-to-HID pins carry the Space, Enter and wake signals is open.
- **PoC scope question:** Entry 3 Q3 said the PoC MAX10 combines the encoder logic and the USM
  colour-theme signals. With Q3/Q4 now describing a theme MAX10 on the USM and per-key logic in
  the Encoder_Module, it is to be confirmed whether the PoC's single MAX10 stands in for both,
  or whether two devices are wanted. Pin counts to be checked against the datasheet in round 2.
- **Q4 timeout and wake key are a question, not a decision.** Q2 said the lighting is dim and
  never off by default, with off available only through the USM dimmer. A timeout that turns the
  illumination off and a wake key would conflict with that, unless the timeout only drops to a
  lower dim level. To be settled: whether the timeout is optional or default, what level it
  drops to, and where the wake key and its input pin live.
- **Q8 is a two-stage selection:** Shift picks the colour pair (1 and 2, or 3 and 4), then each
  key picks within the pair from its own switch. Where the Shift stage sits and how many lines
  reach each key is a round 2 design item. The "3-bit selector" wording is to be confirmed (for
  example one 2:1 select per R, G and B channel). Both Shift keys (PB[38:39] on the 64-Character
  variant) are assumed to behave the same; to be confirmed.
- **Q7 moves Space and Enter.** They are on U4 (PCA9534A, 0x38, I2C2) on Cypher-Input today.
  Sending them to the USM needs USM pin(s) and removes U4's role for those keys. Their own
  backlight would still be selected locally from their own switch.
- **Q6:** the squad did not misread the identifier. The Q6 text said "based on my answer to
  question 4", but the Colour 2 and Colour 4 roles are defined in Q5, so the squad read it as
  Q5 and flagged it for confirmation rather than assuming. With Q8 clarified, Cypher-Output
  would show Colour 2 (not shifted) or Colour 4 (shifted), so it needs a shift/case signal.
  To be confirmed.
- **Q5:** the USM spec and DEC-107 describe Colour 4 as reserved. An amending DEC (next is
  DEC-110) would be needed at close-out; not actioned.
- Still recorded only; nothing reconciled with round 1 or applied to design files.

## Entry 5 (2026-11-27) - Answers to the eight follow-up questions

The numbers below are the numbers of the squad's eight follow-up questions at the end of
Entry 4, not the original open-question numbers.

### Owner answers

| Follow-up | Owner answer (recorded as given) |
| :--- | :--- |
| 1 - ILLUMINATION_DRIVE lines | In the owner's mind the ILLUMINATION_DRIVE lines were meant to be the various PWM signals; they were never fully defined as such. This PoC will lead that definition. The owner expects the current pin allocations will need updating once the exact circuitry is known and the final decision is made. |
| 2 - Number of PoC MAX10 devices | **Two devices:** one replicating the USM setup, the other acting as the keyboard/lightboard Encoder_Module. |
| 3 - Timeout and wake key | The owner said Q2 originally, but now wonders whether a timeout could be useful. It is only a thought for now; it might be a feature to add so it can be tested on the PoC board. |
| 4 - Cypher-Output shift information | Cypher-Output receives the final cypher-data, which includes the exact character being encoded, so it intrinsically carries whether the character is upper or lower case, and therefore whether shift is required. **This shift information is not from the keyboard; it is the final state of the cypher-data.** |
| 5 - Shift keys | Yes: all Shift keys are treated as a **single key**, as they all activate the same functionality. |
| 6 - Per-key selector | Correct: the owner was thinking of a **standard 4-bit 2:1 mux chip per LED**, with the selector pin connected to the key output: select set A if not depressed, set B if pressed. |
| 7 - PoC supply | The PoC replicates the real board: **nominal 5 V input**, and a **stable 3V3 generated locally** from it. |
| 8 - JTAG chain | Yes, the USM MAX10 is in the chain. Mimic the complete HID chain: **USM first, then Cypher-Input, then Cypher-Output.** For the PoC, merge the Cypher-Input and Cypher-Output logic into a **single MAX10** for simplicity, as the logic is much the same on both boards. |

### Squad notes (not decisions; for when responses are complete)

- **Follow-up 2 and 8 together give a two-device PoC chain:** (1) USM MAX10, (2) a merged
  Input-and-Output MAX10. The earlier "single MAX10" PoC scope question from Entry 4 is
  answered. The Cypher-Board JTAG components remain in scope from Entry 1.
- **Follow-up 1:** the 12-line working number stands for now. Whether any of the four
  ILLUMINATION_DRIVE lines survive as separate signals is left to the final decision after PoC
  testing; USM-to-HID pin allocations will be amended then (DEC-104 and DEC-107 are affected).
- **Follow-up 3:** the timeout is an optional PoC test feature, not a requirement. Q2 (dim,
  never off by default) still governs the default behaviour. Timeout length, level and wake-key
  location are PoC test parameters to be defined in round 2.
- **Follow-up 4:** the shift state for Cypher-Output comes from the cypher result. Whether that
  can be derived from the existing 6-bit `ENC_DATA` coding has **not been checked**; to be
  verified in round 2. This also removes the need for a keyboard-sourced case signal to
  Cypher-Output.
- **Follow-up 6:** a 4-channel 2:1 mux covers R, G and B with one channel over; the use of the
  fourth channel is not stated. A logic-level mux cannot drive LED current, so each PoC lighting
  option still needs its own drive stage after the mux. The squad should confirm this with
  Morgan in round 2.
- **Follow-up 7 supersedes** the 15 V bench-supply input assumed from Entry 3 Q10: the PoC
  input is nominal 5 V (the bench supply is simply set to 5 V). The local 3V3 should follow the
  repository rail naming (`3V3_ENIG`); regulator choice and the production-equivalent source are
  round 2 items.
- **Follow-up 8 and the chain:** USM, then Cypher-Input, then Cypher-Output is the chain order
  to mimic. The USM-forwarding topology closed this session must now include the USM MAX10 as
  a chain device; to be worked out in round 2 and, later, in the USM and Cypher design specs.
- Still recorded only; nothing reconciled with round 1 or applied to design files.

## Entry 6 (2026-11-27) - Theme-input muxes, unused mux bit and ENC_DATA coding

Corrects an omission in the squad's Entry 5 summary and answers the squad's open items 1 to 3.

### Owner answers

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Theme-input muxes | The squad did not call out that the PoC needs **two other muxes at the theme input**, for selecting between the normal and shifted colours. These limit the four colours to **two possible colours** going to the LEDs. The choice between those two colours is then made by the per-LED 4-bit 2:1 muxes. |
| LED drive | The muxes only pass signals and do not drive the LEDs. The drive circuitry still has to be determined to complete the colour-selection system. |
| Spare mux bit | The owner is happy to leave one of the four mux bits unused for now, **unless Morgan has a better idea to reduce component count or power.** |
| `ENC_DATA` coding | The 6-bit `ENC_DATA` is essentially the binary value of the relevant character. On the 64-Character variant it covers uppercase and lowercase characters; the **uppercase characters identify that a shift state is present**, as on a standard keyboard. |

### Squad notes (not decisions; for when responses are complete)

- **The omission is accepted.** The squad's Entry 4 note described a two-stage selection, but the
  Entry 5 summary did not list the two theme-input muxes. The recorded structure is now: two
  theme-input muxes (shift picks the colour pair: normal 1 or 3, pressed 2 or 4), then one
  4-bit 2:1 mux per LED (its own key switch picks normal or pressed). Our reading, to be
  confirmed in round 2: each theme-input mux carries R, G and B for one pair member, so six PWM
  lines reach the keys instead of twelve.
- **Mux count and power:** the spare fourth bit on every per-key mux is a component-count and
  power question for Morgan in round 2, as the owner invited. It is also a round 2 item to size
  the LED drive stage that follows the muxes.
- **`ENC_DATA`:** the owner confirmed the coding. Uppercase codes mean shifted, so Cypher-Output
  shows Colour 4 for an uppercase result and Colour 2 for the others. The squad has **not yet
  checked** the code table in the design documents against this; the earlier note that the
  symbols are `+` `=` in one place and `+` `/` in another is still open and belongs with that
  check. Closes Entry 5 follow-up 4 except for that document check.
- Still recorded only; nothing reconciled with round 1 or applied to design files.

## Entry 7 (2026-11-27) - The two extra base64 characters

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Extra base64 characters | The owner wrote that "`=` and `/`" are the two extra characters of the base-64 character set. They are normal keys and **never have a shifted state**, the same as digits (an uppercase number does not exist). The owner did not understand why the squad put a `+` before them. The idea of the 64-Character variant is that **all RFC-defined base64 characters are used**, so binary data can be base64-encoded into ASCII and then encrypted, as images are embedded in HTML. |

### Squad notes (not decisions; for when responses are complete)

- **No prefix was intended.** The squad's earlier note listed two *pairs*: `+` with `=` in
  some documents, and `+` with `/` in others. It was reporting a mismatch between documents.
- **Only `+` and `/` are alphabet characters.** In RFC 4648 the base64 alphabet is `A-Z`,
  `a-z`, `0-9`, `+` and `/` (64 values), and `=` is the padding character, not an alphabet
  value. The owner's text names `=` and `/`; the squad reads it as `+` and `/` and will ask
  for confirmation rather than assume. If a physical `=` key is wanted, it would be a 65th
  character and is not in the 64-value code space.
- **Which documents say what (read-only check, nothing edited):**
  - `+` and `/`, matching RFC 4648: `Cypher-Input/Design_Spec.md` (line 33),
    `Cypher_Input_64_Char_Design.md` (lines 16 and 61), `Cypher_Output_64_Char_Design.md`
    (line 62), and `Cypher/Design_Spec.md` (line 410).
  - `+` and `=`, which disagree: `Software/CPLD_Logic/Encoder_Logic.md` (line 218),
    `Cypher-Input/TEMP_Key_Mapping_Review.md` (lines 38 and 59), and
    `DEC-035` (lines 28 and 33). DEC-035 is append-only, so correcting it would need an
    amending DEC; the other two would be edited at close-out.
- **Owner's rule is consistent with the documents:** digits and the two extra symbols are
  case-invariant, and only the 26 letters change with Shift. This is the same shift rule that
  Entry 6 recorded for `ENC_DATA`.
- Still recorded only; nothing reconciled with round 1 or applied to design files.

## Entry 8 (2026-11-27) - Base64 extra characters confirmed as `+` and `/`

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Extra base64 characters | Confirmed: the two extra characters are the official RFC 4648 base64 characters, **`+` and `/`**. The `=` most likely came from the owner's own early mistake. It **should be fixed** so the characters used are the official RFC ones. |

### Squad notes (not decisions; for when responses are complete)

- Closes the Entry 7 question and the `+` `=` versus `+` `/` conflict flagged in
  `squad-replies-q4-q8.md`. Keycaps and lamp legends are `+` and `/`; both never shift.
- This fix is a document correction, separate from the PoC design. A read-only search found
  `=` as a key in these places (nothing edited yet; awaiting the owner's go-ahead):
  - `design/Software/CPLD_Logic/Encoder_Logic.md` lines 212 and 218
  - `design/Mechanical/Keyboard_Assembly/Design_Spec.md` line 46 (`[a-z0-9+=]`)
  - `design/Mechanical/Lightboard_Assembly/Design_Spec.md` line 27 (`[a-z0-9+=]`)
  - `README.md` line 142 (`[a-z0-9+=]`)
  - `design/Electronics/Cypher-Input/TEMP_Key_Mapping_Review.md` lines 36, 38 and 59 (a
    non-authoritative holding file)
  - `DEC-035` lines 12, 28 and 33: append-only, so it needs a new amending DEC (DEC-110) and a
    row in `design/Design_Log/index.md`, not an in-place edit.
- **Owner instruction on timing (2026-11-27):** do **not** apply now. Add this fix to the PoC
  close-out changeset, so it is applied together with all the other design-file updates once
  the final PoC is complete. When applied, it must be its **own independent DEC** that amends
  DEC-035, not folded into the PoC or LED DECs.

## Entry 9 (2026-11-27) - Round 2 review feedback

Owner feedback on `options-analysis-r2.md`. Recorded as given, grouped by topic. Nothing here
has been applied to the proposal or any design file; Round 2 is unrevised.

### Owner answers

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Signal polarity | **All signals should be active-low.** The FPGA is easier to configure with an internal weak pull-up, so no other components are needed on the board for this. |
| Theme-selection location | Theme selection belongs in the area of **each HID board**, not in the USM area. The keyboard or the decoded `ENC_DATA` defines what "shifted" means, so the USM cannot be responsible for that selection. |
| Shift keys (Section 3.3 item 1) | Shift keys differ from ordinary keys: their local key mux is fed **only from Colour 1 and Colour 4**. Colour 1 is not-pressed/not-shifted; Colour 4 is pressed/shifted. These are the only two valid states for the physical Shift keys. All Shift keys can probably be driven from a **single mux output** rather than duplicated key-specific mux components. |
| Output colour selection (Section 3.3 item 2) | Correct: Cypher-Output does not share Cypher-Input's theme-colour selection configuration. |
| Board partitioning | The PoC has a dedicated area representing the **Cypher-Output LED lens** configuration (probably top-left), a dedicated area for the **keyboard illumination LED options** (probably bottom-left), and the **USM** on the right to mimic the HID board layout. **Power and JTAG** are in a final dedicated section on the farthest right edge. |
| Boundary signals | **Only** the shared signal traces that exist in the real system cross section boundaries. Test points on **all** boundary traces, including GND and the relevant power rails. Each HID section generates whatever theme-colour signals it needs for its own responsibility. **No signal sharing** except signals exposed by the USM section for HID consumption. |
| Keys where Shift is invalid | For numbers and special characters, both illumination signals **when shifted** map to the **baseline colour**, because pressing those keys with Shift held is invalid. Validation and buzzer feedback are firmware matters. *(Superseded by Entry 12: these keys now use the same Shift colour mapping as other keys.)* |
| Shared HID MAX10 placement | The HID MAX10 is shared, so it sits on the **boundary** between the Output and Input sections: top pins mapped to the Output section, bottom pins to the Input section. |
| Dimmer range (Section 3.4) | The PoC should allow the **full possible range** with a sensible default (technical brightness value is 0-255). The board should also allow **manual customisation**, for example large easy solder pads to change passives during tests, to fine-tune the range. The owner suspects a range closer to 15%-70% may be used but defers that until the difference can be seen. |
| Encoding evidence (Section 4.4) | `ENC_DATA` cannot be directly related to a keyboard character: the FPGA logic decides the representation (pressing `r` could yield `Z`, and after the cipher and mini-stacks it could become `7`). **Disregard the actual data values**; the owner's FPGA logic knows what they are. From the HID boards' perspective, all that matters is that the **correct colour is used for the correct character on the key or lens**. The rest sits in the FPGA and is **out of scope** for this board design discussion. |
| Open questions | The owner did not pick up any open questions in Round 2; apparent ambiguities stem from decisions the owner cannot make until the PoC board exists to probe and test. The board is a test vehicle for **many options per sub-system**: selectable with jumpers or replaceable big resistors/capacitors, with **full documentation** for executing and recording the tests so every option has a complete picture. The owner will make the final decision per sub-system after testing. |

### Squad notes (not decisions; pending Morgan's reconciliation)

- Supersedes the Round 2 statement (Sections 3.3 and 10.1, as corrected this session) that digits
  and `+`/`/` take C3/C4 globally under Shift. The owner now wants those keys to use the baseline
  colour in both Shift states.
- Settles the Round 2 alternatives for Shift indication: a single logical Shift state, C1/C4
  only, shared across all Shift keys.
- Supersedes the Round 2 abstract active-high signal notation (Section 3.1) and the
  recommendation about where theme selection lives (Section 3.2).
- Narrows scope: the numerical character-table gate (Section 4.4) is out of scope for the board.

## Entry 10 (2026-11-27) - Space/Enter when Shift is held

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Space/Enter with Shift held | **Baseline colour for both Shift states**, the same rule as digits and `+`/`/`. *(Superseded by Entry 12.)* |
| Round 3 timing | **Not yet.** The owner has more Round 2 feedback to give; do not draft Round 3 until told. |

### Squad notes (not decisions)

- Entries 9 to 13 remain unreflected in `options-analysis-r2.md`. The wake-key
  behaviour under Shift was not answered here; Entry 12 resolves it (the wake key has no
  illumination).

## Entry 11 (2026-11-27) - Power-up LED state with active-low signals

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Power-up LED state | The owner is **happy for LEDs to be active during power-up** and then be turned off by the FPGA when the relevant pull-ups take effect, so it is **possibly not an issue**. |
| PoC option request | Can this be an **optional configuration on the PoC board, selected by a jumper**, so the owner can switch it during testing and experience each configuration from a user's perspective? |

### Squad notes (not decisions)

- Round 3 is still on hold (Entry 10). Morgan's read-only analysis is summarised below for the
  eventual Round 3 draft; nothing here has been applied to `options-analysis-r2.md`.
- **Wording to confirm at Round 3:** the MAX10 weak pull-ups are specified as active before and
  during configuration (Intel datasheet Table 17, 7 / 12 / 34 kOhm min / typ / max at 3.3 V
  +/-5%), not only after it. An active-low line therefore sits HIGH (inactive) during
  configuration. "LEDs active at power-up" only follows if the driver stage treats
  pulled-high as lit; "LEDs dark at power-up" follows if it treats pulled-high as off. The
  driver-stage polarity decides, not the pull-up. Both behaviours are to be offered.
- **Jumper-selectable options, simplest first (Morgan, not verified by Squad):**
  1. Default-bias selector (resistor to rail or GND, accessible passive).
  2. Driver enable / default-state selector (enabled-at-start versus disabled-at-start).
  3. Polarity-select path (direct versus inverted control).
  4. Readiness-gated enable (bypass versus wait-for-ready). The `10M04SCE144I7G` status-pin
     availability and application-ready behaviour are not established by the local sources.
- **Risks to design out:** indeterminate state during the supply ramp, uncontended driver
  inputs (never jumper an FPGA output directly to a rail), unlimited LED current when the
  driver is on while FPGA pins float, and silently changing the settled dim-not-off default.
  Change jumpers with power removed. Matrix and addressable options have no verified startup
  colour, so they need their documented startup behaviour or a separate controlled test path.
- **Test outline:** a startup-comparison worksheet per section. It records jumper and passive
  configuration, then compares dark-first, lit-first, dim-first where supported and optionally
  readiness-gated starts across cold starts and reconfiguration. Observations are flash or
  glitch visibility, startup brightness, time to dark or dim, and LED-branch current and rail
  voltage using the shunt and bulk-cap arrangement. Subjective preference is recorded
  alongside measured traces with no invented thresholds.
- Blocking questions from Morgan: none. Open item carried forward: the wake key's behaviour
  under Shift was unanswered at this point; Entry 12 closes it (no illumination).

## Entry 12 (2026-11-27) - Invalid-with-Shift keys keep the standard mapping; wake key is unlit

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Invalid characters when Shift is held | The owner is now thinking of **keeping them the same as other keys**. Software will **ignore** those key presses and **activate the buzzer** to notify the user of an invalid key press. This keeps the system simple. |
| Wake key | It should have **no illumination**. It will likely be a **simple tactile button**, not a standard keyboard / Cherry-MX key, for simplicity. |

### Squad notes (not decisions)

- **Supersedes Entry 9 ("Keys where Shift is invalid") and Entry 10 (Space/Enter).** Digits,
  `+`/`/`, Space and Enter no longer need a baseline-when-shifted mapping. They follow the same
  Shift colour selection as the letter keys (normal pair C1/C2 unshifted, C3/C4 shifted).
  Read this way, Round 2's original global C3/C4 treatment stands. The wording "same as other
  keys" is the owner's; please correct this if a different reading was intended.
- Effect on Morgan's reconciliation: the class-specific colour selection for shift-invalid keys
  is no longer needed, so letters and the remaining keys can share the same selected lines.
  Shift keys remain C1/C4 only (Entry 9, unchanged).
- Invalid-key detection, buzzer feedback and ignoring the press are firmware matters and out of
  scope for the board.
- Wake key: no LED, no colour mux and no theme pins. It needs only an input path and its
  signal to the USM. Its debounce and USM pin are answered in Entry 13. The timeout itself
  was only a thought (Entry 5).

## Entry 13 (2026-11-27) - Wake-key debounce and USM pin

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Entry 12 reading | The owner says it **"looks about right"**: invalid-with-Shift keys follow the standard mapping, and the wake key is unlit. |
| Wake-key debounce | **Add a component to debounce** the tactile button. |
| Wake-key FPGA pin | The owner does not mind which pin. It will be a **USM MAX10 pin**, because that is where the main PWM signal is generated and where the owner would put the logic for **any timeout dimming**. The owner is "pretty sure" there are plenty of spare pins. |

### Squad notes (not decisions)

- Confirms the Entry 12 reading, so the earlier "tell me if you meant something different"
  point is closed.
- Debounce type is not chosen. Round 3 can offer selectable alternatives, in line with the
  PoC aim of many options per sub-system. No part numbers are proposed here.
- The wake button's input and any timeout-dimming logic therefore sit in the USM section. The
  timeout remains an optional experiment (Entry 5); its duration and dim level are undefined,
  and the dim-not-off default recorded in Entry 5 still applies.
- The spare-pin belief is the owner's and is not verified. Round 3 should include a USM MAX10
  pin budget. With the active-low convention (Entry 9) a press would read low, to be confirmed
  at Round 3.

## Entry 14 (2026-11-27) - Round 2 feedback closed; Round 3 started

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Round 2 feedback | The owner believes **that is everything for this round**. |
| Round 3 | **Start Round 3** and try to **identify as much as possible so the work is ready to move into schematic capture and PCB layouts**. |
| Checkpoint | Once Morgan has completed Round 3, **create a checkpoint**, as the owner is packing up for the weekend. |

### Squad notes (not decisions)

- Round 3 is still a proposal. The standing rule (README Scope item 6) is that schematic capture
  and PCB layout wait until the owner confirms the PoC design. "Ready to move into" is read as:
  Round 3 should leave nothing avoidable open, so the owner can confirm quickly and then
  authorise capture and layout separately.
- Round 3 reflects Entries 9 to 13 and supersedes `options-analysis-r2.md` where they differ.

## Entry 15 (2026-11-30) - Round 3 feedback: floorplan accepted, USM timeout, Encoder_Module board

### Owner answer

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Board floorplan | The Round 3 board floorplan **looks good**. |
| Illumination timeout | The timeout will likely be done in the **firmware of the USM MAX10**, as that is where the colour themes come from. |
| HID-to-USM activity link | There will be a **link between the HID MAX10 and the USM MAX10** so the USM can determine that a button has been pressed. The USM MAX10 can then **dim or turn off** the illumination after a given timeout. |
| Wake key | The wake key will also be **connected to the USM** and will trigger a **wake-up key press**: a key press that does **not** trigger any ENC_DATA transmission, similar to the Space and Enter keys. |
| Encoder_Module board (new PoC scope) | Design the **Encoder_Module board** as part of this PoC: essentially an **FPGA-with-passives-only** board, which would allow a future swap to a different FPGA IC. It uses the **MAX10 instead of the current MAX II CPLD**. This both completes the design and implementation of that real board and gives a **reusable interconnect for the system's programmable-logic ICs** for this and future PoCs ("killing 2 birds with a single stone"), opening opportunities for further PoC boards to test other areas before committing to final designs. |
| Encoder_Module connectors | Expose the relevant pins in the relevant places for all the boards: **power, JTAG and 2 user I/O pins** (for future I2C work) on the **Samtec connectors with the GND bar along the top edge**; the relevant **clock pins shared on the topmost pins of the side-edge Samtec connectors**; the **remaining user I/O** dispersed on the remaining side-connector pins and **another bottom connector**. |
| Encoder_Module pin separation | All **clock pins separated from I/O pins by at least 1 row of GND pins**. All I/O pin columns have **no more than 2 user I/O pins without a GND pin separation**, mapping pins as though they could be differential-pair signals. |
| Encoder_Module bypass capacitors | All the relevant **bypass capacitors are on the Encoder_Module** board. |
| Encoder_Module use on the PoC | Connect **only the module pins that are required**; unused pins are **NC** (not connected) unless a pin must not be left floating. |
| Remaining questions | If this does not answer all remaining Round 3 questions, provide the **list of remaining clarifications/questions** so the owner can answer them directly and the work can proceed. |

### Squad notes (not decisions)

- The floorplan acceptance covers the Round 3 partition (`options-analysis-r3.md` section 4).
  The other Round 3 G1 decisions (capacity, startup, protocol/bias exceptions, storage, dimmer
  endpoints, assembly face) and the G2 data were not addressed and stay open.
- Timeout: this confirms Entry 13 (timeout logic in the USM MAX10) and makes it a firmware
  matter. The new HID-to-USM activity link is a shared signal crossing the HID/USM boundary, so
  it needs a boundary test point (Entry 9) and active-low polarity (Entry 9). Its name and form
  are for Morgan. The dim-not-off default (Entry 5) still applies; the timeout duration and the
  dim-or-off choice are firmware settings.
- The wake key now produces a "wake-up key press" with no ENC_DATA, handled like the Space and
  Enter returns to the USM (Entries 4 and 10). Its hardware debounce (Entry 13) is unchanged.
- The current production `design/Electronics/Encoder_Module/Design_Spec.md` (Status In Review)
  specifies an Intel MAX II EPM570T100I5N and three Hirose DF40C board-to-board plugs (J1 90-pin
  left edge, J2 24-pin bottom-right, J3 10-pin power top-right), not Samtec. The layout described
  here is a different interface. The repository uses Samtec ERM8/ERF8 and QTS/QSS families; the
  "GND bar" wording matches the QTS/QSS centre ground bar, but which family the owner means is
  not confirmed. Adopting it in production would need a DEC and matching carrier-board changes.
- Earlier records defer the production MAX10 replacement until after the PoC/LED decisions and
  the Cypher merge. This entry brings the MAX10 Encoder_Module design into the PoC; whether the
  production documents change now or at PoC close-out is to be confirmed.
- No production design file is changed by this entry.

## Entry 16 (2026-11-30) - Answers to `clarifications-r3.md` (first batch)

### Owner answer

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| 15 Connector family | The current design did call for Hirose connectors. The owner has seen the Samtec ones and, because of the GND bar, feels they would be better for signal integrity, so **agrees to make the PoC design with the Samtec connectors instead**. |
| 16-18 Connector layout | The owner asked for these to be **expanded**: which connectors are in question, the **Encoder_Module** ones or the **PoC board** ones? |
| 19 Clocks | **Correct**: if oscillators are required on the clock pins, it is the **carrier board** that provides them. |
| 23 Six-role universality | If read correctly, **NO**. The Encoder_Module simply provides a **known pinout for the required pins of a programmable logic device**. This is the first version, with the MAX10 FPGA in mind; a future version may use a different FPGA (for obsolescence or features). The module should **not care about the roles** of the system it is used in. |
| 23 ID pins (addition) | The owner forgot that a few I/O pins may be wanted as **"ID" pins** (like I2C address pins). It is the **carrier board** that determines which pins these use for its implementation of the Encoder_Module. |
| 26 HID module orientation | The **90-degree rotation is a good idea**: the power connectors are then on the right, nearest the board's power input, and there is a clear input side and output side for the user I/O pins, for easy trace mapping. |
| 30 MAX10 documents | There are no good symbols/footprints for this IC yet (the owner will try to get one created). The owner has downloaded what they believe are the **Altera pin map files**, in `.copilot/discussions/max-10-fpga-details/10m04sc_with_OBL/` as an Excel file and a PDF. **Use only the E144 pins.** It might be worth Morgan attempting to **create our own markdown datasheet** with all the relevant information from all the files in the `max-10-fpga-details` directory. The earlier generation script is in `.copilot/agent-scripts/`; the owner is unsure how it will handle the Altera files. |

### Squad notes (not decisions)

- Answered: items 15, 19, 23, 26 and 30 (data supplied). Items 16-18 are returned for a fuller
  explanation. Items 1-14, 20-22, 24, 25, 27-29 and 31-33 are not yet answered; their
  `clarifications-r3.md` defaults (NON-BLOCKING items) stand until the owner says otherwise.
- Item 15: the owner's wording is "our PoC design". The production Encoder_Module documents keep
  Hirose DF40C until close-out (the item 27 default); adopting Samtec in production would need a
  DEC and carrier changes then.
- Item 19: read as accepting the recommendation as presented (no oscillator on the module; the
  dedicated clock pins on the side connectors); any oscillator sits on the carrier.
- Item 23: "NO" rejects designing the module around system roles, but it is not option (b) (a
  PoC-only module). It is read as a role-agnostic, device-generic module whose connector pinout is
  intended to survive a future FPGA change, with the carrier deciding how pins are used. This
  is consistent with the item 24 recommendation (expose every available user I/O). Its effect on
  which device-specific configuration pins reach the connector (item 18) is to be confirmed.
- ID pins are ordinary user I/O on the module. The carrier chooses and biases them, which fits
  the Entry 15 rule that unused pins are NC unless they must not float.
- Item 26: the HID module is rotated 90 degrees clockwise on the O/I boundary: the top
  (power/JTAG) connector faces right towards the power/JTAG strip, and the two side connectors
  face Output and Input.
- Item 30: found `10m04sc_with_OBL/10m04sc.xlsx` and `10m04sc.pdf`, and
  `.copilot/agent-scripts/generate_markdown_datasheets.py`. That script writes to
  `design/Datasheets/` with pdfplumber/pypdf, and the family datasheet PDF has no text layer
  (`clarifications-r3.md` item 30). The datasheet location and the approach are to be confirmed.
- No production design file is changed by this entry.

## Entry 17 (2026-11-30) - Answers to the full open-item list (second batch)

The owner answered the full open-item list that Squad posted in chat on 2026-11-30. In that
list, Markdown renumbered section C, so the owner's #23 to #27 are `clarifications-r3.md` items
24, 25, 27, 28 and 29. This entry uses the `clarifications-r3.md` numbers and shows the owner's
number where it differs.

### Owner answer

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| 1 Experiment capacity | Space and Enter need not be added for each illumination option. They have the same functionality, defined in firmware; the PoC only needs to show the theme colours on them, using the same standard as normal keys. **Option (a)**: a bank of inputs for each option to illuminate the keys. For the Output side there are no other good options (unless Squad can convince the owner otherwise), so a **single example set of lenses** shows all the themes from a **6-bit binary input** supplied by owner firmware and visible on the binary LED bank. |
| 2 Startup experiments | The owner wonders whether **option (b)** is best, with a jumper for each pin giving **pull-up, pull-down or none** for manual testing, probably via a **2x2 2.54 mm pin header** per option. Asks whether that is possible. |
| 3 Exceptions | **Option (a).** The active-low definitions apply **only to the user I/O pins allocated for each PoC test**. All other general control signals follow their role's standard implementation, not a global active-low rule. |
| 4 Bulk-cap store | A **copy of the per-board bulk capacitors defined for the power entry of every board**, NOT the Power Module UPS. The owner recalls a "star" pattern with a tantalum in the centre. |
| 5 Dimmer | The **MIC1555 1-99% duty is fine**. After testing, the owner doubts anything below 15% or above about 70% will be wanted; the widest range is only for the PoC, to confirm the theory visually. |
| 6 Assembly face | The owner thinks this is not technically true: whichever side the parts are mounted on is L1 for manufacturing, regardless of the orientation in use, so it may be a non-issue. Happy for Squad to suggest otherwise. |
| 7 Production pins | The Encoder_Module is just the module board for a "Programmable Logic IC" (here a MAX10). **Previous design specs are irrelevant**: the PoC designs and manufactures a few for testing, and if successful that will be the design going forward. **For this PoC, ignore anything about MAX II devices.** |
| 8 / heading B | The owner quoted "Timeout and activity link" and asked what it is: the words are understood but not what is being asked. Asked for elaboration. |
| 9 Link form | Not sure what is being asked; asked for elaboration. |
| 10 Activity keys | Not sure what is being asked; asked for elaboration. |
| 11 Activity net | The activity net will be the **`ENC_ACTIVE_N`** signal. As long as the owner knows which pins connect the two MAX10 devices for this, the logic is mapped in firmware. |
| 12 Link break | Which link is being broken? More detail required. The owner's initial thought: any link on the **PoC board uses a jumper**; on the **Encoder_Module, a 0 ohm part**. |
| 13 Wake | **Agreed.** Wake is a button for the USM to re-activate the keyboard illumination if or when it times out, controlled in USM MAX10 firmware. |
| 16 GND bar and spacing | The connector type has a **central GND bar**, connected using the central row of pins; that is what the owner meant. **ALL connectors are the same family**; only their locations key the module as a whole on the carrier. For a given column (for example the 100-pin connector used elsewhere), the left column would have **pin 25 as the GND bar** and **pins 1 and 50 as GND** at the extreme ends. Between those, pins follow either **GND, IO, IO, GND** or **GND, IO, GND**, so at most 2 I/O are directly next to each other without a GND pin. Asked "Does this make sense?" |
| 17 Connector count | Do not limit the design to exactly the owner's example; it is only the basics. The **top connector** must have **3V3 power and GND, JTAG, the dedicated pins that "could" be used for I2C, and maybe 3 more I/O for "address selection"**. Extra positions can carry other pin mappings (possibly even the clock pins). Squad should **put something together and create a visual representation for review** instead of deferring everything to the owner. |
| 18 Top connector | Largely answered by item 17: assign whatever pins should be exposed, other than general user I/O, on the top connector. The owner is unsure what nCONFIG, nSTATUS, CONF_DONE and JTAGEN are for and expects they **do not need to be exposed**. JTAGEN looks like a JTAG enable; it should probably be **local to the module, using a 0 ohm resistor** so it can be connected or not, depending on the use case. |
| 20 Power | All banks run from the **same supply**: a VCC from the carrier board, which here will only ever be 3V3_ENIG. |
| 21 Bias parts | "Pull resistors for what? And what status LED?" The owner does not recall specifying these and asked for expansion. |
| 22 Mechanics | **Mostly agrees with option (a).** Asks whether there are **known TEMPEST issues**, since the module should ideally be designed as if it will be the final part. |
| 24 (owner #23) I/O exposure | **Expose all pins** if possible, grouped as previously stated. The owner wants to be able to use any or all pins on any future carrier board design. |
| 25 (owner #24) Module use | **Definitely option (a)**: the PoC uses **2 identical Encoder_Module boards**, testing both the PoC options and the module design. |
| 27 (owner #25) Production docs and DEC | **Correct**, but **more than one DEC** may be needed: a DEC ideally covers a single decision, and the PoC may result in several. |
| 28 (owner #26) Other densities | As far as the owner knows, all `10M02SCE144` family parts are the same except for temperature ratings and other statistics that do not change the layout, so the module should already support all of that family. A non-issue. |
| 29 (owner #27) Tracking | It would be good to **track the Encoder_Module separately**. However, the module and this PoC are closely related, as one requires the other. |
| 30 MAX10 documents | Happy with the datasheet. As long as the owner knows what is missing, they will try to find suitable text datasheets. |
| 31 Samtec data | The owner believes this is wrong: **suitable KiCad footprints, symbols and 3D models should already exist**. If not, tell the owner, who will download them again. |
| 33 Option-circuit data | Most of the components should already be defined in the existing design; **look at the BOMs of all boards**. The owner has the key switches and can measure them if told what to measure (in a future prompt, as the parts and tools are not to hand until tomorrow). **Keycap data is not needed**: keycaps are not mounted on the PoC board. |
| Request | Review, provide the extra details asked for, have Morgan review and apply all changes from these answers, then list any remaining open questions in full. |

### Squad notes (not decisions)

- Not answered: item 8 (test stimuli; the owner's #8 reply addressed the section B heading),
  item 14 (timeout firmware settings) and item 32 (closed in effect by the item 19 answer).
  Items 9, 10, 12 and 21 are returned for elaboration.
- Item 11 differs from the `clarifications-r3.md` recommendation (a dedicated `KEY_ACTIVITY_N`).
  On the PoC, the Entry 15 activity link is the `ENC_ACTIVE_N` net between the two MAX10s, with
  its meaning defined by owner firmware.
- Items 7 and 28: the module is a new generic programmable-logic module, and MAX II production
  specifications do not constrain it. The local sources cover only the 10M04SC E144 pinout;
  pin compatibility of other densities is not verified locally.
- Item 4: the "star" pattern with a centre tantalum is the owner's recollection; its existing
  definition is to be located.
- Item 16: the owner's message included a stray pasted fragment ("Pin Information for MAX 10
  10M04SC Device") before the pin pattern; it is omitted from the answer text above. The "pin 25
  as the GND bar" reading is to be checked against the Samtec drawings and the existing repo
  connector maps.
- Item 22: the TEMPEST question is routed to Quinn (Security Officer) for a read-only review.
- Item 31: the presence of the KiCad symbol, footprint and 3D model is to be checked.
- No production design file is changed by this entry.

## Entry 18 (2026-11-30) - TEMPEST readiness of the Encoder_Module (informational)

### Owner answer

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| 22 TEMPEST follow-up | The owner understands the repo sets no TEMPEST requirements, but would still like to know what, if anything, could or should be done so the **Encoder_Module can be used in other projects that will have TEMPEST requirements**. This is **informational input, not a design requirement**, unless the owner specifies it at a later date. |
| Answer quality | "Just saying there is no requirement when I ask a question is not a valid answer." The owner may ask about things that are not required in order to judge whether they are viable as requirements. |

### Squad notes (not decisions)

- Quinn's first item 22 reply led with "no repo requirement". Quinn is preparing a substantive
  TEMPEST-readiness briefing (tiered module provisions, cost, verification and owner decisions).
- TEMPEST is not adopted as a requirement by this entry. No production design file is changed.

## Entry 19 (2026-11-30) - Answers to the Round 4 open-item list (PoC r4 and module Round 1)

The owner answered the elaborations and open items Squad posted in chat on 2026-11-30. Labels as
posted: "#N" is an Entry 17 item re-raised for elaboration (Part 1); "Item N" is
`clarifications-r4.md` (Part 2); "R3-28" and "M-N" are
`../max10-encoder-module-discussion/open-questions-r1.md` (Part 3). The TEMPEST decisions T-1 to
T-9 (Part 4) are deferred.

### General feedback

- Squad keeps asking the owner to make every decision. The owner asked for suggestions and
  recommendations, not open questions.
- Do not treat the current design rules (GRS and others) as gospel for the PoC. Give facts and
  real options, not "(a) do nothing because a rule exists" plus an alternative unrelated to the
  question asked.
- Every question needs its context; Items 37 and 42 were posted without any.
- List only OPEN items; Item 21 was already decided.
- Do not ask for irrelevant information (Item 30, R3-28, a switch MPN or datasheet), or for
  anything Squad can calculate itself (M-10).
- TEMPEST is left until the other items are finished, to avoid confusing contexts. Nothing is set
  in stone until the design is complete.

### Owner answer - Part 1 (elaborations)

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| #8 Timeout and activity link | The hardware does not care how wake works. The key-pressed signal is **`ENC_ACTIVE_N`**, connected to the USM. USM MAX10 firmware controls timeout and wake by enabling or disabling the theme colour PWM signals. How the wire behaves is also firmware defined: the HID MAX10 generates it for the USM MAX10 to consume. For context it is **active-low**, so for the pull-up testing it is possibly the only thing the hardware cares about (unless decided otherwise). |
| #12 Link break | **NO.** `ENC_ACTIVE_N` is firmware defined and irrelevant from the point of view of the Encoder_Module and the PoC board. It is just a signal between the two MAX10 devices, used by their firmware. |
| #21 Bias parts | The JTAG signal pull resistors **go on the Encoder_Module**. Remove or ignore the debug LED: it is not required, and if applicable it would be on the carrier board (not on the PoC board). |
| #2 Bias header | Happy with the **1x3 header** suggested by Morgan. |
| #4 Bulk caps | The owner's memory may come from a similar discussion on another project, where at least one bulk capacitor was made a **tantalum** to eliminate a form of power-related noise (ESR or ESL related). **Check the Power_Module**, as the pattern may be used there, and **check best practice** to confirm one way or the other. |
| #6 Assembly face | That the key switches sit on L4 is irrelevant: the **Kailh hot-swap sockets are on L1** and the switches are placed by hand after manufacture (hence hot-swap), so the owner and other users can change them to suit their own mechanical preference. |
| #16-#18 Connectors | Correct. The PoC board mirrors the connections so the module can be mounted on it, and the **PoC board carries the corner standoffs**. For #18, the owner thinks `nCONFIG` is essentially the design's reset signal (resetting the FPGA, or the current MAX II), but thought reset was mapped to `DEV_CLRn`; unless these signals are part of JTAG, as the owner would only ever program the devices through the JTAG chain. |
| Module diagrams | Fairly close to what was expected. On **p4 the FPGA pin-1 dot should be top-right**, not top-left, if the module has been rotated 90 degrees. **TMS should not be next to TDI.** TDI and TDO are real signal wires and should be shielded if possible; TCK and TMS can be particularly chatty; no signal-integrity issues are wanted. With so many unused pins, is there anything else useful to put on the module with the FPGA? The **"ID" user-I/O pins are not visible on J1** for the I2C-like FPGA configuration protocol the owner is working on: **at least 3 pins** (see the HID boards). |

### Owner answer - Part 2 (`clarifications-r4.md`)

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| 8 Stimulus | **No signal-generator header**: all test signals come from the FPGA programming. Test points will be added around the PoC board, so digital probes can read and replay signals. Assume any signal to be tested is generated inside the MAX10 devices. |
| 9 Link form | How it behaves is irrelevant to the hardware, but it will be **option (a)**. |
| 10 Activity keys | **Option (a)**, but all key signals go to the MAX10s, where the logic is defined. **All key outputs must map to a user I/O pin on the Encoder_Module**, as that is how the MAX10 determines the 6-bit codes between input and output. This is firmware, not hardware; the owner will write most of the firmware. |
| 12 Activity link | `ENC_ACTIVE_N` is for firmware, not hardware. **No 0 ohm link, no jumper**: a straight trace from a user I/O pin on the HID Encoder_Module directly to a user I/O pin on the USM Encoder_Module. |
| 14 Timeout settings | Irrelevant to the hardware: 100% firmware, with static signals between the two Encoder_Modules. |
| 39 Production conflict | Disagrees. The hardware does not create this signal: all keys map to the Encoder_Module, and the FPGA programming (firmware only) triggers `ENC_ACTIVE_N` to the USM. This is effectively the intent of the current design and always has been: the decision must be made in logic so that the system can mimic every version of the Enigma machine. Hard-wiring these definitions breaks that idea. |
| 33 Switch geometry | Recheck the KiCad library for the footprints; the details should be in any MX switch footprint or the Kailh hot-swap socket one. **Stop requesting a datasheet or MPN**: Squad has everything available for this part. It is technically incomplete, and the owner will fill the blanks by measuring a physical part tomorrow. |
| 34 Space and Enter | Assuming R-A is the first Input illumination test region, Enter and Space go **only in that one test area**. |
| 35 Output design | Both options rejected. Want **12 or more "lenses"** (bare LEDs on the PoC), **controlled by the HID MAX10**, which determines which one is on at what time from a **6-bit input**. The input is a **6 x 3 2.54 mm pin header** so it can be injected with jumpers, like the pull-up/down selection headers. **All 4 theme colours** are to be tested on this single setup. |
| 36 6-bit display | A **6-bit display (bar LED part)** along the **right input edge of both HID areas**. The Input (keyboard) generates a 6-bit value from the key pressed; the Output (lightboard) consumes a 6-bit value selected manually with jumpers. |
| 37 Bias header pins | Asked which pins on WHAT need bias headers. Context is needed, given the several recent topics. |
| 38 Bulk-cap centre part | It is a PoC board for testing; what the GRS currently says does not matter. Give **facts and options**, not "(a) do nothing because a rule exists" and "(b) something with no link to the question". Do not hold the current design rules as gospel. (The owner apologised for the language; the frustration is with being asked to make every decision.) |
| 40 USM orientation | Does not care how it is rotated: whatever is easiest for the required traces. Assumes **yes**, so power comes in on the right-hand side. |
| 41 Per-key LED mounting | This is precisely an option this board is meant to test; the answer is not known until all the options have been tried. New parts will be sourced once it is known what will be built. Get the basics done first. |
| 42 Entry 9 exception | Asked what bias headers, what Entry 9 and what test exception. No context was given. |
| 43 Bench-part face | The 6-bit display is a **through-hole part** (like those in most DIY electronics kits), so **option (a)**, with the display fitted on L4 after manufacture. |
| 44 Layer naming | Does not care how Cypher-Input names the layers. Design, build and test the PoC first; confirm the layer naming later. L1 and L4 (or L6 on 6 layers) are effectively the same, as both are outer layers, unless Squad can show a difference other than the name. |
| 45 USB connector | The board plugs into the owner's laptop, which is the host for the local JTAG programmer, so the **Type-A** one is probably correct. Asks why it would be anything else. |
| 46 ID straps | **3 pins** allocated specifically for this. The owner will run a firmware test where each of the 3 pins is configured as 3V3 or GND, so **option (b)**. |
| 21 | If this is decided, why is it in the list? Only OPEN items were asked for. |
| 30 MAX10 documents | Not needed. Squad has a good idea of what the chip looks like and what the pins are. The `OBL` in the zip and folder names is just how the files were downloaded and has no meaning. |

### Owner answer - Part 3 (module `open-questions-r1.md`)

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| R3-28 Other packages | Only the specifically defined package matters; information on other packages is not needed. |
| M-1 Connector count | Does not care. Samtec's reasoning is about tolerances when using multiple connectors; as long as these are defined properly there should be no issue. |
| M-2 | **Option (a)**, as shown in the draw.io diagrams. |
| M-3 Unused contacts | A similar question was asked earlier in this reply: provide options, as the owner dislikes unused pins. As a last resort they become **3V3 or GND** (possibly 3V3, giving power along multiple edges for a good power plane). |
| M-4 Configuration links | **Option (a)**: fit them, as removing them is easier as a starting point, **except where 0 ohm links are mutually exclusive**. |
| M-5 JTAGEN and CONFIG_SEL | Ideally sort them out **on the module**; do not expose them unless absolutely required. |
| M-6 TCK pull | Use whatever pull direction is the JTAG default for TCK. The owner believes it is a pull-up but could be wrong; check the relevant standard. |
| M-7 HID pin shortfall | This is a PoC, so using some of the Output-facing pins is fine: **option (c)**. |
| M-8 3V3 contacts | Happy with the current 4, but with so many unused pins more may be useful. Refer to Quinn's TEMPEST report for options that might improve a possible TEMPEST rating. |
| M-9 LED | Does not want one: **option (a), none**. |
| M-10 Stack height | Stack height of what? It depends on which side of the connector: one side tends to be static and the other sets the height. Squad can calculate the height and gap needed: **state it, do not ask**. |
| M-11 Guide posts | Ideally at least 1, possibly 2, carrier connectors with guide posts; the owner believes the module connectors have the holes (not certain). If two, the **top and bottom** connectors. |
| M-12 Clock contacts | Originally the topmost positions of J2 and J3, but given the signal type they should be on contacts **as close to the FPGA clock pins as possible**, so they do not affect other signals. |
| M-13 Dual-purpose pins | **`DEV_CLRn`** stays the reset pin, as in the current design. **`DEV_OE`** is also used, triggered by the CM5 being stably powered up. **`CRC_ERROR`**: purpose unknown to the owner, so user I/O unless Squad can convince otherwise. |
| M-14 | **Option (a)**; the owner will say if it needs to change before PoC manufacture is confirmed. |
| M-15 Contact mapping | **Option (a)** as recommended; double-check the contact mappings. |
| M-16 | The wording is correct and matches the existing design files. **Close it.** |
| M-17 VCCA filter | Asked what guidelines. The owner knows of no VCCA filter: the only power filtering on the board is bulk and bypass capacitors. What else is being attempted? |
| T-1 to T-9 TEMPEST | Left for later, after the other items are finished. Nothing is set in stone until the design is complete. |

### Process clarification

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Edit scope (SENARY) | Squad may **create and edit files in the discussions directory**, as that is what the area is for. The no-editing rule refers to the actual design spec files. Once the final options have been tested and verified and the owner has decided, they are merged into the design as a guided process. |
| Approval | Log this entry and have Morgan apply everything. |

### Squad notes (not decisions)

- Closed by this entry: Items 8 (no stimulus header), 9, 10, 12, 14, 21, 30, 34, 39, 40, 43, 44
  (no difference beyond the name for the PoC) and 46 (b); R3-28, M-1, M-2, M-4, M-5, M-7, M-9,
  M-14, M-15 and M-16; #2, #6, #12, #16-#17 and #21.
- For Squad to answer with facts and a recommendation, not to ask: #4 and Item 38 (bulk-cap
  damping best practice and the Power_Module check), #18 and M-13 (`nCONFIG` versus `DEV_CLRn`,
  and `CRC_ERROR`), M-6 (what IEEE 1149.1 and vendor practice say for TCK), M-10 (stack height),
  M-17 (where the VCCA filter comes from), Item 45 (USB host and device roles), Items 37 and 42
  (context), M-3 and M-8 (options for the spare contacts) and Item 33 (KiCad library check).
- Item 41: the PoC supports several per-key LED mounting options, without blocking on a part.
- Item 8: the `OPT-DIM-STIM` external dimmer PWM input may conflict with "all test signals come
  from the MAX10"; to be flagged, not decided.
- Item 46 and the module-diagram note are read as the same 3 ID pins: shown on module J1, and
  each selectable 3V3 or GND on the PoC carrier.
- Morgan applies these answers in PoC Round 5 and module Round 2; the Round 4 and Round 1 files
  stay as the record.
- No production design file is changed by this entry.

## Entry 20 (2026-12-01) - Replies to the Entry 19 fact answers and the PoC Round 5 open items

The owner replied in chat to Squad's fact answers given after Entry 19 (Items 45, 37 and 42, M-17,
`nCONFIG` versus `DEV_CLRn`, M-6 and the tantalum note) and to the PoC Round 5 open items R5-1 to
R5-3 (`clarifications-r5.md` Section 3).

### Answers

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| Item 45 Programmer USB | The owner believes the host/device concern is wrong: there are many USB A-to-A cables, specifically for connecting devices like this. In the real system the JTAG programmer is embedded, uses the system power domain and connects only D+ and D- to the CM5 on the Controller board. If it really is an issue, use a **Micro-USB** connector: the owner has that cable for an old programming jig. The owner does not mind which connector is used, as long as it can be used. |
| Item 37 Bias headers | Should apply to **all user I/O pins of the new Encoder_Module on the PoC board**: the pull resistors are carrier-defined, not module-defined. |
| Item 42 External pulls rule | The rule mentioned is what is currently stated, but the PoC exists to verify that decision. If external pull resistors turn out to be needed, the design is fixed on facts, not assumptions. |
| M-17 Datasheet | See whether Morgan can access the online datasheet information to fully populate a local markdown datasheet: Altera/Intel are notoriously bad at useful datasheets and refer to web pages with thousands of sections covering a whole chip generation. A junior model could sift the online datasheet on the Altera site to create a dedicated local datasheet with only the information needed. Include what is already local first and **go to the internet only for what is not local**. |
| `nCONFIG` versus `DEV_CLRn` | Then `nCONFIG` should **not be exposed**; just ensure it is tied correctly so it does not affect anything electrically. As it is active-low, the owner assumes it should be pulled up. |
| M-6 TCK termination | According to the images at `https://www.xjtag.com/de/about-jtag/design-for-test-guidelines/`, TCK should probably have an "R66" followed by a 100 pF capacitor to GND, terminating TCK at the last device in the chain. The owner assumes this is the electrical way to make sure the pulse reaches the end of the chain and does not lag for later devices. |
| Tantalum | Glad not to be going mad. The owner believes the **only outright deny for capacitors is electrolytic**, as those are not allowed in the environments this device may be exposed to. |
| R5-1 Switch measurements | The owner believes MX2A is exactly the same as standard MX, using the **RGB-variant dimensions** (the one with the LED cut-out). The owner will still measure the switch on the desk with calipers tomorrow. |
| R5-2 Programmer USB connector | Prefer **Micro-USB** to USB-C: this is a PoC and that cable is to hand. For a production board the owner would agree to USB-C. |
| R5-3 Damping leg | Morgan suggested an electrolytic capacitor, which the owner believes is outlawed by the global design rules for a very good reason. Use something better if possible. |

### Approval

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Approval | Review and apply these answers, then provide the updated complete list of remaining open items. |

### Squad notes (not decisions)

- The XJTAG page (read 2026-12-01) gives 68 ohm and 100 pF in series to GND on TCK, as close as
  possible to where TCK enters the last device in the chain; 10 kohm pull-ups on TDI and TMS; and
  on TDO a 10 kohm pull-up plus a 22 ohm series resistor close to the pin. "R66" is read as the
  68 ohm resistor.
- Repo capacitor facts to raise with the owner: `design/Standards/Certification_Evidence.md` line
  368 says electrolytic capacitors are not used (all ceramic and film); Controller DR-CTL-19
  (`design/Electronics/Controller/Design_Spec.md` line 77) says no electrolytics or tantalum,
  ceramic X7R only, per the project certification standard; DEC-030 lines 42-43 rejected an MnO2
  tantalum (ESR budget and short-circuit failure mode). Solid tantalum is itself an electrolytic
  type (`design/Datasheets/tps757-datasheet.md` line 1930).
- Items 45 and R5-2 resolve to a Micro-USB (Micro-B receptacle) programmer port on the PoC.
- Item 37 is read as every module user I/O that the PoC carrier routes, on both modules.
- `nCONFIG` not exposed; Squad applies the same to `nSTATUS` and `CONF_DONE`, matching the owner's
  Entry 17 #18 expectation that none of them need exposing.
- M-17: Sam (Junior Electronics Engineer) fills the gaps in the local MAX 10 datasheet; the owner
  authorises internet use for this task only, local sources first.
- No production design file is changed by this entry.

## Entry 21 (2026-12-01) - Module R2 drawing page 4 orientation

The owner reviewed the module R2 drawings (`../max10-encoder-module-discussion/module-pinout-r2-p1.png`
to `-p4.png`) after the Section 21 figure update.

### Answers

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| R2 drawings | Much better. The only comment is the page 4 pin-1 dot. |
| Page 4 panel A (left) | The pin-1 dot does not match the original page 1 image. The left image should **match page 1 exactly**: the dot is **top-left**. |
| Page 4 panel B (right) | Because of panel A, the rotated image also has the dot in the wrong place. It should be **that exact same image rotated 90 deg clockwise**, which puts the pin-1 dot **top-right**. |
| Approval | Update R2 page 4 so it is consistent. |

### Squad notes (not decisions)

- Page 1 is the module L1 (parts-side) view. The R2 text mounted the module parts-side down, which
  mirrors what the carrier sees (pin 1 top-right in panel A, bottom-right in panel B).
- The owner's page 4 is the physical carrier view only if the module mounts FPGA-up, with the
  Samtec QSS sockets on module L4. Squad applies FPGA-up as the default so the drawings and the
  text agree; the owner may reverse this.
- With page 1 turned 90 deg clockwise, the PoC shared HID has J1 right (power and JTAG strip), J2
  up (Output-facing), J3 down (Input-facing) and J4 left (Input overflow).
- Morgan updates module R2 in place (drawing and text) and PoC Round 6 follows the same
  orientation. No production design file is changed by this entry.

## Entry 22 (2026-12-01) - Answers to PoC R6-1, R6-2, OA-1 and module M3-1 to M3-4

The owner replied in chat to the complete open-items list given after module Round 3 and PoC
Round 6 were accepted (PoC `clarifications-r6.md`; module `open-questions-r3.md`), and to the
BOM:178 finding and the fact answers.

### Answers

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| R6-1 Tantalum | The owner was actually thinking of a **tantalum polymer**, which the owner believes is NOT an electrolytic variant. Specifically the **KEMET KO-CAP (T520 / T530 Series)**. |
| R6-2 Micro-B part | **Approved** `USB3076-30-A`; available from all the owner's suppliers. DigiKey = `2073-USB3076-30-ACT-ND`, Mouser = `640-USB3076-30-A`, JLCPCB = `C6007475`. |
| OA-1 Switch dimensions | The owner has copied a webp file into the discussion folder (`cherry-mx-exact-dimensions-with-smd.webp`), the only online copy of the MX switch dimensions the owner can find. See whether it is useful as an initial document for calculating the switch dimensions needed; the owner confirms them with calipers and the switch tomorrow. |
| M3-1 Guide posts | The reason for not putting guide posts on all connectors is that the tolerance warning is being disregarded. Only enough guide posts to ensure the module is fitted correctly, not so many that tolerances become an issue. With guides on the top and bottom connectors only, they should match up better, and with no guide posts on the side connectors there should not be much of a tolerance issue; but the owner could be wrong. **Verify this logic and suggest the best approach to mitigate tolerance issues.** |
| M3-2 TDO series resistor | The owner assumes the TDO series resistor is placed at the last device in the chain, or would it be closer to the JTAG TDI IC pin as that is the end of the TDO chain? Either way the owner **approves the new part**, assuming it is a part already in existing BOMs and not a made-up assumed part number. |
| M3-3 TCK resistor | **Approve the new part if it is better for the use case.** The only difference the owner sees is a voltage difference. Is that lower voltage a good thing (longevity and any other potential issues)? |
| M3-4 Config pull-ups | Agreed, if that is what is needed so they are always in the correct state and do not need exposing on the module connectors. |
| BOM:178 discrepancy | If it really is a 22 ohm resistor that is needed, would `ERA-2AKD220X` suffice? |
| Other fact answers | Happy with them. The owner assumes the **ferrite bead is fitted initially** to test filtering and can then be replaced with a 0 ohm link to test without. **Ensure good spacing around it** so it is easy to remove and replace. |

### Approval

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Approval | Apply these responses. Then: are there any other outstanding items before moving onto the TEMPEST discussion? |

### Squad notes (not decisions)

- BOM:178 (CYP R50) describes the part as "22 ohm 1% 0603 ... TTD_RETURN end-of-chain series
  damping (J4 to FT232H U17 TDO)", so the description and the function agree on 22 ohm; only the
  MPN value code (`2200` = 220 ohm) disagrees. Its footprint is 0603.
- Not in the BOM: `ERJ-2RKF22R0X`, `ERJ-2RKF68R0X`, `ERA-2AKD220X` and any KEMET T520 or T530 part.
  The two ERJ codes are built from Panasonic's value code in a series the BOM already uses; their
  stock was not checked (no web access). Local sources include
  `design/Datasheets/Panasonic-ERA-datasheet.md` and `Panasonic-ERJ-datasheet.md`; there is no
  local KEMET datasheet.
- The webp is Cherry drawing "MX1A-xxNA / MX1A-xxNB", Sheet 2 of 2, Rev. 00: switch side views,
  PCB layout (drilling) from direction A with the SMD-LED position, and a keep-out area. A PNG copy
  for viewing is kept outside the repo.
- The project tantalum statements are DR-CTL-19 (C20 only, "no electrolytics or tantalum"),
  `Certification_Evidence.md` line 368 (electrolytics not used) and DEC-030 lines 42-43 (an MnO2
  tantalum rejected for ESR and its short-circuit failure mode).
- M3-1 "top and bottom" is read as module J1 and J4, as drawn in R3 (top and bottom in the page 1
  module view).
- Morgan applies these answers in module Round 4 and PoC Round 7; the Round 3 and Round 6 files
  stay as the record. No production design file is changed by this entry.

## Entry 23 (2026-12-01) - Replies on module R4 and PoC r7 outstanding items (noted only)

The owner replied in chat to the answers and outstanding list given after module Round 4 and PoC
Round 7 were accepted (module `open-questions-r4.md`; PoC `clarifications-r7.md`). The owner asked
for this response to be **noted only, not acted on**, for now.

### Answers

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| M3-2 TDO resistor | `ERJ-2RKF22R0X` appears to be a valid 22 ohm resistor. Is it not the one the owner gave details of? Otherwise the owner is happy with this now. The TDO resistor **definitely should be added to the module board**. |
| M3-3 TCK resistor | Happy with this also. |
| R50 footprint | Which footprint is R50's, and does it really matter to have such a large footprint? Component decisions should **not be defined on size**, but on whether the part is fit for purpose, **unless the owner may need to remove or re-fit it, in which case the bigger the better**. |
| R7-1 | What is "Position B"? The owner says Squad is again failing to detail things explicitly. |
| O4-1 Supplier PNs | The owner believes Squad already has a 22 ohm resistor for which the owner provided supplier part numbers. **Add a table to the README with full details of the requirements of all other parts** the owner needs to source; the owner will research them and update Squad later. |
| O4-2 BOM:178 | The owner believes this is the 22 ohm part referred to above. |
| OA-1 Calipers | Will be done tomorrow. |
| Power_Module inaccuracies | The noted inaccuracies in the Power_Module design (C23 role conflict) should be **noted**, as they will be relevant when the PoC output is folded into the design and these sorts of errors are fixed. |

### Approval

| Topic | Owner answer (recorded as given) |
| :--- | :--- |
| Approval | Note this response only. **Do not act on it** yet. |

### Squad notes (not decisions)

- The only 22 ohm resistor row with supplier part numbers is BOM:178 (CYP R50, 0603): `ERJ-3EKF2200V`,
  DigiKey `P220HCT-ND`, Mouser `667-ERJ-3EKF2200V`, JLCPCB `C403073`. Its description says 22 ohm,
  but the MPN value code `2200` is 220 ohm and the DigiKey and Mouser numbers follow that MPN; the
  JLCPCB number could not be checked locally. That row is O4-2. The owner gave no supplier part
  numbers for `ERJ-2RKF22R0X` (Entry 22 gave supplier numbers only for `USB3076-30-A`).
- R50 is on the Cypher-Input board: TTD_RETURN end-of-chain series damping (J4 to FT232H U17 TDO).
  Its footprint is 0603. The size point raised in Round 4 was footprint fit, not preference:
  `ERA-2AKD220X` is 0402 and would need a footprint change on that board; the like-for-like 0603
  correction is `ERJ-3EKF22R0V`.
- To raise when work resumes: the module TDO resistor could use the same 0603 22 ohm part as the
  corrected R50 instead of the 0402 `ERJ-2RKF22R0X`, giving one part number for both and an easier
  rework size, in line with the owner's size rule.
- "Position B" is the second, optional capacitor footprint of the PoC hot-plug damping leg at the
  bulk-store hub (`BULK_STORE_NODE`), in the P (power) section (r7 R5.6). The leg stops the banana
  input ringing on plug-in (simulated 7.85-9.28 V peak with no leg on a 5 V step, above the
  `TPS75733KTTRG3` 6 V input maximum). Position A (fitted) is 8 x 47 uF X7R 2220 ceramics behind one
  0.12 ohm 2512 resistor. Position B is one EIA 7343 KEMET KO-CAP polymer tantalum behind its own
  1206 series resistor (about 0.12 ohm minus the capacitor ESR). A and B are parallel options; R7-1
  asks which KO-CAP part to fit at B.
- When work resumes: add the requested sourcing-requirements table to the README, and add the
  Power_Module C23 role conflict (Design_Spec line 72 versus lines 327, 468 and 783) and the BOM:175
  "Thin-Film" label on an ERJ (thick-film) part to the close-out changeset.
- No file other than this log is changed by this entry, and no production design file is changed.

## Entry 24 (2026-12-01) - ERJ-2RKF22R0X supplier numbers, part-size rule, bulk-cap star correction (noted only)

The owner replied in chat to the Entry 23 answers. Recorded as a note only, as for Entry 23.

### Answers

| Item | Owner answer (recorded as given) |
| :--- | :--- |
| `ERJ-2RKF22R0X` supplier numbers | DigiKey = `P22.0LCT-ND`, Mouser = `667-ERJ-2RKF22R0X`, JLCPCB = `C413049`. |
| Resistor sizes | There is no board yet, so there is no rework. If a resistor can be smaller because the owner does not have to remove it, make it smaller. **Only components the owner will need to change manually should be bigger parts.** |
| Position B / bulk caps | The owner objects to the change to the bulk-cap design: **all the capacitors should be the same value, and only the central one of the star pattern should be the tantalum**. The owner was very clear about this before. |

### Squad notes (not decisions)

- The owner's earlier statements: Entry 17 item 4 ("star" pattern with a tantalum in the centre),
  Entry 19 #4 (at least one bulk capacitor a tantalum) and Entry 22 R6-1 (KEMET KO-CAP polymer).
- PoC r7 departs from this: OPT-STORE is a 5 x 10 uF X7R 1206 star with no tantalum, and r7 adds a
  separate hot-plug damping leg OPT-STORE-DAMP (position A: 8 x 47 uF 2220 behind 0.12 ohm;
  position B: the KO-CAP behind its own series R). The coordinator should have caught this when
  accepting r7. When work resumes: rework OPT-STORE to equal-value parts with the KO-CAP at the
  star centre, remove the separate damping leg and positions A and B, and re-check the hot-plug
  peak against the 6 V `TPS75733KTTRG3` input limit for that arrangement, reporting facts and a
  recommendation.
- `ERJ-2RKF22R0X` (0402) stays as the module TDO resistor. The Entry 23 note suggesting the 0603
  part for it is withdrawn. Its supplier numbers close the 22 ohm part of module O4-1; the 68 ohm
  `ERJ-2RKF68R0X` and `QTS-025-01-L-D-A-K-TR` remain.
- The size rule applies when work resumes: smallest fit-for-purpose part, larger only for parts
  meant to be changed by hand (for example, the bypass and selection positions the owner swaps
  during PoC testing).
- No file other than this log is changed by this entry, and no production design file is changed.

## Entry 25 (2026-12-02) - OA-1 switch caliper results and footprint fit

The owner measured the switches on the desk with calipers (OA-1, `clarifications-r7.md` Section 2)
and did the printed footprint fit check (M5). Recorded as given. The owner asked for these to be
taken before the Entry 23-24 work starts, so they feed the same next round.

### Measurements

Directions as in OA-1: switch underside facing the owner, pins toward the owner, LED opening at
the bottom (south). "Post" is the large round centre post.

| Item | Owner reading (recorded as given) |
| :--- | :--- |
| M1 first pass | Opening left-to-right 2.4 mm; post edge to near opening edge 2.0 mm; post edge to far opening edge 4.5 mm; post diameter 3.85 mm. |
| M1 second pass (with better light) | Opening north-south roughly 2.0 mm and left-to-right 2.4 mm; post edge to near edge 2.2 mm; post centre to opening centre roughly 4.95 mm measured directly. |
| M1 final (average of 3 readings per switch on 5 switches) | Post edge to near opening edge about 2.0 mm; post edge to far opening edge about 4.0 mm; the opening is definitely 2.0 mm north-south. |
| M1 centring | The opening is perfectly centred on the post centre line (east-west). |
| M2 | No other holes exist (no separate LED lead holes or slots). |
| M3 | Recess depth 4.2 mm (from the flat base into the hole); top of the centre post to the flat base 3.2 mm. The recess has no obstruction at any point of key travel; the key mechanism does not encroach on this opening. |
| M4 | Contact length 3.4 mm, slightly longer than the centre post. |
| M5 | Footprint fit good. The KiCad `Button_Switch_Keyboard:SW_Cherry_MX_1.00u_Plate` footprint matches the switch more closely; `SW_Cherry_MX_1.00u_PCB` has 2 extra posts that the owner's switches do not have. |
| Footprint choice | Keep the PCB footprint (with the two locating-peg holes): it allows other key switches that do have the extra posts/legs to be used. |

### Squad notes (not decisions)

- The final M1 readings supersede the earlier passes. Working opening: 2.4 mm east-west x 2.0 mm
  north-south, centred east-west on the post, centre about 4.93 mm south of the post centre
  (3.85 / 2 + (2.0 + 4.0) / 2 = 4.925 mm), consistent with the direct reading of about 4.95 mm.
  Opening edges about 3.93 mm and 5.93 mm south of the post centre.
- Against the owner's Cherry drawing (r7 R5.5.1): drawing LED centre 5.05 +/-0.1 mm; measured
  opening centre about 4.93 mm. The drawing's SMD-LED envelope (1.6 x 1.7 mm centred at 5.05 mm,
  spanning 4.20-5.90 mm south and +/-0.8 mm east-west) lies inside the measured opening
  (3.93-5.93 mm south, +/-1.2 mm east-west).
- Measured post 3.85 mm against the 4.0 mm footprint hole (drawing 4 +0.1/0): 0.15 mm clearance.
- The `SW_Cherry_MX_1.00u_Plate` footprint has the 4.0 mm centre hole and the two 1.5 mm contact
  holes only; `SW_Cherry_MX_1.00u_PCB` adds two 1.7 mm locating-peg NPTHs at (-5.08, 0) and
  (+5.08, 0) from the centre. The local MX2A datasheet (page 2) lists `MX2A-71NA` as "without pins -
  faceplate mount (3 Pins)" and `MX2A-71NB` as "with pin - PCB mount (5 Pins)". The owner's
  switches have no pegs, so they are the 3-pin faceplate-mount type. Cypher-Input DR-CYPI-05
  (`Design_Spec.md` line 133) and r7 R5.5 specify `MX2A-71NB` (5-pin); r7 R5.5 therefore assumed
  the peg holes were needed.
- For the next PoC round (with Entries 23-24): Morgan to apply the measured opening to the column
  1 aperture and column 2 top-mount envelope (the 4.2 mm unobstructed recess bears on the r7
  column 2 0.6 mm height limit), apply the r7 R5.4 rule for no lead openings to column 3, keep the
  `SW_Cherry_MX_1.00u_PCB` pattern with the 1.7 mm peg NPTHs (owner's choice above; accepts both
  3-pin and 5-pin switches), and give facts on how a 3-pin switch is held with no plate.
- Close-out note for the production fold-in: production specifies `MX2A-71NB` (5-pin PCB mount)
  while the owner's switches are the 3-pin type; the production variant is a fold-in item.
- This entry is summarized in the discussion README. No production design file is changed.

## Entry 26 (2026-12-02) - Connector clarification, TCK supplier numbers and further PoC test ideas

The owner supplied the following after OA-1 closed, before the next revision round. Connector
terminology and the new test ideas require clarification; they are not silently applied as
design changes.

### Owner input

| Topic | Owner statement or question (recorded as given) |
| :--- | :--- |
| Carrier connector | The owner identifies `QTS-025-01-L-D-K-TR` as the version without guide holes, rather than `QTS-025-01-L-D-A-K-TR`, and says the extra `-A` defines those holes. Check the mating connector too and confirm this is the 50-pin header. This records the owner's interpretation pending comparison with the manufacturer's ordering options. |
| `ERJ-2RKF68R0X` supplier numbers | DigiKey = `P68.0LCT-ND`, Mouser = `667-ERJ-2RKF68R0X`, JLCPCB = `C413060`. |
| Hot-plug scope | Why is hot-plug behaviour being assessed? The PoC will be powered from a lab supply to test the other circuits; the bulk-cap area is for measuring basic power stability. Explain the reason rather than assuming hot-plug qualification is required. |
| Space, Enter and Shift | These keys may each need three MX switches for their implementation. Additional measurements may be needed to place them correctly for testing. The switch count and placement are not yet confirmed. |
| Hardware debounce comparison | Consider adding debounce circuitry to one set of MX switches so its behaviour can be compared with the owner's FPGA-logic debounce implementation. No circuit topology or component choice is specified yet. |

### Follow-up scope

- Morgan is checking QTS and QSS ordering options and mating geometry, distinguishing PCB
  alignment features from connector-to-connector guidance and confirming the contact count.
- Explain the existing hot-plug analysis against the stated lab-supply use; distinguish ordinary
  startup/stability checks from deliberate live-connection testing.
- Propose only the additional keycap measurements needed for the possible multi-switch keys and
  a hardware-versus-firmware debounce comparison arrangement. Do not invent keycap stem spacing
  or treat the tentative ideas as approval of a new layout.
- The supplier numbers above are owner-provided, not independently checked supplier listings.
  The 68 ohm supplier-number portion of module O4-1 is now answered.
- This entry records input for clarification and the next proposal round. No production design,
  BOM, footprint or schematic is changed.

### Squad clarification (Morgan; recommendations, not implementation approval)

- **Connector options:** the local Samtec drawings independently identify `-A` as PCB alignment
  pins and `-GP` as mating guidance: posts on QTS and receiving holes on QSS. Omitting `-A`
  removes the two PCB alignment pins and the need for their board holes, not an inter-mating
  guide feature. R4's side connectors already omit `-GP`; removing `-A` is a further, separate
  assembly-location change.
- R4 pairs module `QSS-025-01-L-D-A-GP-K` with carrier
  `QTS-025-01-L-D-A-GP-K-TR` at J1/J4 and `QTS-025-01-L-D-A-K-TR` at J2/J3. The owner's proposed
  `QTS-025-01-L-D-K-TR` omits both alignment pins and mating guide posts. Omitting the carrier's
  alignment pins does not require changing the module's alignment pins: each locates its own
  connector on its own PCB. No replacement MPN has been applied.
- **Contact count:** `025` is 25 positions per row and `-D` is two rows, giving 50 numbered
  contacts. The separate centre ground structure has four G1-G4 PCB terminations; these are not
  four additional numbered signal contacts. Omitting `-A` does not change the contacts or the
  nominal 5.00 mm stack of the selected `-01` halves.
- Local drawing geometry supports the non-GP QTS / GP QSS mating arrangement, but does not
  explicitly qualify that exact option combination. Samtec confirmation remains an ordering
  check. Neither the nominal geometry nor removal of alignment pins proves that all four
  connectors will mate within accumulated assembly tolerances.
- Sources: `design/Datasheets/Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md` lines 176-179,
  312-316; `Samtec-qss-xxx-xx-xxx-d-xxx-x-xx-mkt-datasheet.md` in the same folder, lines 117-125,
  330-340; `Samtec-qss-qts-product-specification.md` lines 298-299, 385-397; the corresponding
  QTS/QSS footprints in `src/Electronics/Library/SamacSys_Parts.pretty/`.
- **Power scope:** r5 introduced already-live lab-lead connection as an engineering example;
  r6/r7 expanded that into a separate damping arrangement. The r7 peaks are simulations using
  assumed lead impedance and an ideal voltage step, not measurements of this PoC or its actual
  lab supply. They cannot establish the corrected star's behaviour.
- Recommendation for the stated use: no dedicated hot-plug campaign or separate A/B damping
  leg. Keep the requested equal-value star with only its centre capacitor a KO-CAP; assess
  ordinary startup peak/settling, steady ripple and representative load changes. Connect leads
  with power disabled and use short paired leads and an appropriate current limit. Output-enable
  and current limiting do not themselves guarantee absence of startup transients. Address any
  observed problem proportionately rather than presupposing extra circuitry.
- Live insertion/removal of an Encoder_Module is a different contact-sequencing issue and is
  not justified by the capacitor simulation. Fit or remove modules unpowered.
- Power sources: `clarifications-r5.md` lines 49-91, `poc-capture-readiness-r7.md` lines 688-744,
  and the owner's correction in Entry 24. The local `design/Datasheets/tps757-datasheet.md`
  distinguishes the 5.5 V recommended maximum input from the 6 V absolute maximum; the latter
  is a stress ceiling, not the normal operating target.
- **Multi-switch keys:** measure the actual keycaps' underside mounting-centre X/Y offsets,
  orientation, outer envelope and relevant underside clearance/seating geometry. Identify active
  MX switch positions versus passive stabilizer supports. The 19.05 mm neighbouring-key grid
  does not specify mounting-socket spacing within a wide cap. Do not repeat Entry 25's switch
  measurements. Three sprung switches can add operating force and require matched placement
  and travel; they remain an option to evaluate.
- Preserve Space/Enter in R-A and firmware-defined logical grouping. Three independently routed
  active switches replacing one require two additional FPGA inputs; passive supports require
  none. Morgan must reconcile the count against the existing USM/HID allocations once the
  physical arrangements are known, rather than silently wiring contacts in parallel.
- **Hardware debounce:** recommend an optional RC-plus-Schmitt comparison on a representative
  key in an existing bank initially, with observable raw and conditioned signals and a true
  bypass. Keep the timing network from altering the raw baseline when bypassed. Selecting raw
  OR conditioned into the existing FPGA input needs no extra input; observing both in FPGA
  logic on the same actuation needs one extra input per compared key.
- Account for the selectable pull headers, a defined released level when the raw node is no
  longer connected to an FPGA pull-up, press/release latency, 3.3 V thresholds and startup state.
  Do not short raw and driven conditioned sources together or leave an original parallel trace
  bypassing the selector. R-A also has a raw illumination-mux path, so an R-B key is the simpler
  initial comparison. Final scope, topology, values and parts remain proposals.

## Entry 27 (2026-12-02) - Keycap source, connector guidance and single-input key testing

The owner supplied the keycap source and clarified the intended wiring and debounce comparison.
These answers supersede the corresponding suggestions in Entry 26; they do not authorize
production edits or schematic/layout work.

### Owner input

| Topic | Owner statement or decision |
| :--- | :--- |
| Keycaps | The Seaweed-coloured keycaps at the XVX product link below are the ones being used. Determine mounting spacing from that page if possible; otherwise take the necessary keycap measurements. |
| Carrier alignment pins | Retain the `-A` alignment pins to help locate the SMD connectors. The owner believes `QTS-025-01-L-D-A-K-TR` is the correct non-guided carrier part after distinguishing alignment pins from `-GP` guide posts. |
| Module receiving holes | The owner suggests guide-receiving holes on all module QSS connectors so each carrier can choose where to fit guided QTS connectors. The proposed ordinary QSS equivalent is `QSS-025-01-L-D-A-K-TR`; whether guide-receiving holes require a different option must be checked. |
| Number of guided connectors | The owner leans toward only one guided carrier connector for main alignment and describes QTS guide posts as non-standard, unlike the QSS holes. Check the actual ordering options rather than treating that description as verified availability information. |
| Multiple switches per key | All switches under one keycap act in parallel into one FPGA input. The owner does not want independently routed FPGA inputs for these contacts. |
| Hardware debounce selection | A jumper selects raw or hardware-debounced input into one FPGA pin per logical key. No extra per-key FPGA observation input is wanted. |
| Manual testing | Ask Casey to propose manual torture tests comparing the hardware-debounce and owner-written FPGA-logic options. |

Owner-supplied source:
<https://www.xvxchannel.com/en-gb/products/xvx-gray-gradient-side-printed-oem-profile-keycap?variant=44206007746797>

### Follow-up boundaries

- The independent-contact input-count recommendation in Entry 26 is superseded. The parallel
  contacts form one active-low logical-key node upstream of any key-level debounce: any closed
  contact asserts it; it releases when all contacts open. Preserve one FPGA input per key.
- The raw/debounced jumper must select alternatives, not connect a driven conditioned output
  directly to the raw contact node. Probe points may observe signals without consuming another
  per-key FPGA input. No circuit values or component MPNs are selected by this entry.
- Morgan is checking QSS guide-hole options and the one-guided-carrier proposal. Casey is
  preparing a read-only manual comparison proposal, not executing tests or designing circuitry.
- The coordinator attempted to read the supplied XVX URL twice; both requests returned HTTP
  429. Product-page dimensions and any underside drawings remain unverified. Do not infer stem
  spacing from the product name, nominal key width or keyboard grid.

### Connector clarification (Morgan; proposal for owner consideration)

- Retain `-A` PCB alignment pins on all connectors. They aid registration to each connector's
  own PCB; hole clearance, registration and assembly tolerances still require checking.
- QTS `-GP` is a documented catalogue option, not evidence of stock or special-order status.
  **QSS receiving holes also require `-GP`.** The proposed ordinary
  `QSS-025-01-L-D-A-K-TR` does not retain those holes.
- Keep the module's existing `QSS-025-01-L-D-A-GP-K` sockets on all four edges to preserve the
  proposed choice of guided carrier positions. `-TR` denotes tape-and-reel packaging, not
  different mating geometry; omission denotes tray packaging in the local drawing. No
  packaging or MPN substitution has been applied.
- Recommend one guided carrier connector, J1 (TOP in module naming), as the next proposal's
  alignment datum. Use the existing guided QTS variant there and the `-A`, non-GP variant at
  the other three positions. One guided connector has two separated posts; it reduces redundant
  guide constraints compared with guided J1 and J4, but supplies less far-edge insertion
  guidance. This recommendation is not proof of four-connector fit or power-first sequencing.
- Derive placements from one common module coordinate reference, assess the combined connector/
  PCB/assembly tolerance stack, mate boards parallel and seat connectors before tightening
  mounting screws. Do not use screws to force engagement.
- R4's earlier numerical claim that one guided connector is insufficient rests on an unvalidated
  clearance assumption and must not be carried forward as a verified result.
- Samtec confirmation remains necessary for the exact non-GP QTS / GP QSS mating combination
  and the applicable alignment limits for this four-connector, single-guided arrangement.
- Sources: `design/Datasheets/Samtec-qts-xxx-xx-xxx-d-xx-x-xx-mkt-datasheet.md` lines 161-179;
  `Samtec-qss-xxx-xx-xxx-d-xxx-x-xx-mkt-datasheet.md` in the same folder, lines 117-125, 151-159,
  330-340; `Samtec-qss-qts-product-specification.md` lines 298-299; module R4 lines 1117-1125;
  and the GP/non-GP QSS footprints in `src/Electronics/Library/SamacSys_Parts.pretty/`.

### Manual debounce comparison (Casey's proposal; not executed)

Use selector-equipped keys in the existing test banks, not a new region. The parallel contacts
under one cap remain one logical-key node and one FPGA input in every comparison mode.

| Mode | Jumper selection | FPGA debounce | Purpose |
| :--- | :--- | :--- | :--- |
| A | Raw | Disabled | Observe the unfiltered reference; contact-bounce transitions are expected, not a failure of this mode |
| B | Raw | Enabled | Evaluate the owner's FPGA debounce |
| C | Hardware-conditioned | Disabled | Evaluate hardware debounce independently |
| D (optional) | Hardware-conditioned | Enabled | Deliberately assess double filtering, separately labelled |

#### Prerequisites and observation

- Verify a true raw bypass, including isolation of timing-network loading; active-low polarity;
  and a defined released level. The selector must not connect a driven HIGH output to the
  grounded raw switch node.
- Provide raw-node, conditioned-output and selected-input probe access with nearby ground.
  These are test points, not extra per-key FPGA inputs.
- Support the plate-mount switches mechanically. Use the actual wide caps once their mounting
  geometry is established; separate contact-overlap tests do not establish cap mechanics.
- Use the lab supply and preferably an oscilloscope; a logic analyser can extend captures.
  Keep probe loading and wiring consistent.
- Observe accepted FPGA key state/events through available internal JTAG capture or existing
  debug facilities if the owner chooses. No existing firmware feature or spare external GPIO
  is assumed. Without event observation, report only electrical and visible behaviour: a clean
  voltage trace or steadily lit LED cannot prove that duplicate FPGA events did not occur.
  R-A's raw-controlled illumination is not sufficient event evidence by itself.

#### Suggested test matrix

Counts are optional starting points for representative configurations, not new requirements.

| Exercise | Suggested stimulus | Evidence and expected distinction |
| :--- | :--- | :--- |
| Ordinary press/release | 50 clearly separated cycles, gentle and firm; record dwell and release intervals | B/C: one accepted press and release per settled cycle, no misses/extras. A: record raw bounce rather than failing it for multiple transitions. |
| Slow threshold actuation | 10 slow presses/releases; cautiously hover around make/break | Capture raw chatter, conditioned transitions and accepted events. Genuine repeated crossings are characterization until the intended recognition rule is chosen. |
| Feathering and rapid taps | Three bursts of 20 taps at increasing speed, including quick repress after release | Find merged, missed or extra events; measure actual pulse widths/gaps rather than finger timing. No universal minimum tap duration is imposed. |
| Long holds | Three approximately 60-second holds followed by full release | No unintended release/repress sequence or stuck final state. Record application repeat separately from contact-state events. |
| Wide caps and parallel handover | 10 centre, edge and rocking cycles per available cap; overlap contacts in different orders | While the aggregate raw node remains LOW, no release/new press. Release only after the last contact opens. If all briefly open during rocking, capture the gap and characterize rejection. |
| Startup | Five starts released and five with a key held, then release/repress | Fixed wiring; capture rail, input and accepted state. Held-key event policy is characterization until owner-defined; subsequent normal operation must recover without unexplained stuck state. |
| Multiple keys and Shift | 20 varied overlap and release sequences, Shift-before-key, key-before-Shift and two Shifts overlapping | Record physical-key and logical-modifier states separately; detect lost releases and unrelated-key events. Event ordering and repeat remain characterization until selected. |
| Supply/load disturbance | Ten representative load changes each with keys released and held, including normal LED activity and startup | Within intended ratings, detect false events, state loss and delayed recovery. Record rail excursions, ripple and current-limit operation. No live plugging or module insertion. |

#### Evidence, fairness and acceptance

- Record switch/site, parallel-contact count, mode, hardware settings, firmware build/settings,
  internal/external pull configuration, supply conditions, LED workload and instrument settings.
- Record intended actuations, accepted press/release counts, extra/missing/wrong-key events,
  final state, any stuck-state duration, raw bounce duration and press AND release latency.
  Keep representative clean captures and every anomalous capture.
- Reference latency to the first aggregate raw transition and also mark its final settled
  transition. Correlate accepted-event timestamps to the capture; if clocks cannot be
  correlated, do not claim measured FPGA acceptance latency.
- Keep the switch, pulls and workload matched where possible; change one setting at a time.
  Repeat the ordinary reference and worst observed cases for alternative configurations rather
  than every possible combination. Document any necessary bias differences between modes.
- Proposed B/C functional target: zero extra/missed events in clearly settled intentional
  cycles, correct final state and no unrelated-key events. Report sample counts and observation
  windows; zero observed failures is not a reliability guarantee.
- Maximum acceptable latency, minimum accepted tap/gap and ambiguous-threshold behaviour are
  not yet chosen pass limits. Do not count host auto-repeat as contact bounce.
- Change jumpers, wiring and modules with power removed and stored charge discharged, allowing
  for possible USB/JTAG backfeeding. Avoid excessive force/travel or injection into unpowered
  inputs.
- Manual testing cannot reproduce identical bounce across modes. Optional later deterministic
  replay could improve repeatability with a safe isolated/open-drain arrangement; it is not an
  added PoC requirement or a new signal-generator header.
- No bench tests, firmware changes, circuit implementation or production changes were performed
  as part of this proposal.

## Entry 28 (2026-12-02) - Saved XVX keycap page reviewed

The owner saved the browser page and its assets in `XVX-Keycaps-Page` for local review, noting
that no proper sizing details were apparent. This resolves access to the saved product
information, but not the missing wide-key mounting dimensions.

### Findings from the saved copy

- The product is identified as the XVX Gradient Series, Seaweed / Green Gradient variant,
  136-key, side-printed OEM-profile PBT set. The Specifications section states double-shot
  construction, "Keycap Thickness: 1.2mm", and compatibility with MX switches and MX-style clones.
  The images advertise shine-through legends.
- Source: `XVX-Keycaps-Page/XVX Gradient Series 136-Key Side-Printed OEM Profile Keycap.html`,
  Specifications/Compatibility, lines 7423-7436. These are manufacturer product-page claims,
  not independently measured dimensions of the owner's caps.
- The saved Seaweed overview image
  `4_6cd50092-606f-4cc5-914d-af9490eec771.jpg` labels optional Shift caps as 1.5U, 1.75U and 2.0U
  and shows OEM row assignments R1-R4. These labels do not establish underside mounting-socket
  coordinates, outer dimensions in millimetres or clearance for full switch housings.
- The product text and five retained product/description images inspected do not provide a
  dimensioned underside drawing or wide-key socket spacing. Some gallery images remain remote
  references in the HTML, so this finding is limited to the saved material, not a claim that
  every online image or manufacturer document has been inspected.
- The retained description images are `20230812170819_2048x2048.jpg`,
  `15_fcb08938-8d62-4309-924b-6f6ed4242347_2048x2048.jpg`,
  `16_b09f9721-cd5e-42c3-8a0c-c55812c4a8c1_2048x2048.jpg` and
  `20230816172620_2048x2048.jpg`, all in the saved page's `_files` directory. They show legends,
  construction/profile illustrations and assembled keyboards, not dimensional mounting data.
- For the actual Space, Enter and Shift caps chosen for the PoC, the remaining data are
  underside socket-centre positions relative to a reference socket, front/back orientation,
  outer envelope and relevant clearance for additional switch housings. Do not infer this
  geometry from the nominal U labels or the perspective photographs. Entry 25's individual
  switch measurements remain complete and need not be repeated.
- Only static HTML and saved images were inspected; page scripts were not executed. No keycap
  geometry, component, footprint or production design was changed.

## Entry 29 (2026-12-02) - Next revision round authorized; keycap measurements to follow

The owner asked Squad to start the next revision round and apply all feedback so far while the
owner attends a meeting. This authorizes updating the discussion proposals; it is not production
design approval, schematic/layout authorization or a commit trigger.

### Scope and deferred inputs

- Produce Encoder_Module Round 5 and PoC Round 8, applying Entries 23-28 together. Preserve the
  previous rounds as the historical record and update both discussion READMEs for the new work.
- Incorporate the corrected equal-value bulk-cap star, lab-supply stability scope rather than a
  dedicated hot-plug campaign, supplier confirmations, component-size rule, connector guidance,
  completed switch measurements, parallel-contact key wiring and single-input debounce selector.
  Include Casey's manual comparison proposal and the requested sourcing-requirements table.
- The owner will measure the actual keycaps after returning. Leave their socket spacing and
  dependent multi-switch placement explicitly provisional; do not invent coordinates or repeat
  the completed switch-body measurements.
- The owner will also supply a file from a keyboard-design tool, potentially useful for the
  final design fold-in to establish all key positions and sizes. Its format and contents are
  not yet supplied; do not assume a particular tool or treat it as an approved layout.
- Record the Power_Module C23 conflict, resistor value/description corrections and other
  agreed production close-out items without applying them to production files.
- TEMPEST remains an informational discussion to follow, not newly approved design requirements.
- Existing user-staged and uncommitted work must be preserved. No staging, unstaging, commits,
  production BOM/spec/DEC/library edits or schematic/PCB layout work are authorized.

### Revision outcome

Morgan delivered the coordinated module R5 and PoC R8 discussion packages, including the module
four-page drawing/PNGs, open-item sheets and both READMEs. The sourcing requirements are in the
PoC README; R8 Section 5.13 contains Casey's manual comparison plan. Earlier rounds are unchanged.

Coordinator consistency checks are complete: owner-input traceability, unchanged 200-contact
maps and 144-pin dispositions, drawing structure/geometry and all four rendered pages, local
links, sourcing confirmations and cross-package resource accounting. A bounded follow-up fixed
stale module/section references, separated the two DEV contacts from the two HID spares, and
made test-part selection and pending mixed-connector qualification explicit. Markdown lint passes.

Both packages are **ready for owner review**, not approved for capture/layout/manufacture.
Keycap measurements, remaining part selections and engineering/vendor evidence remain open.
In particular, the five-capacitor input star does not qualify the TPS757 output-C/ESR network,
and the inherited protection candidates are not a verified regulator-input clamp.
Debounce timing and actual mechanical/connector fit still need qualification; no bench tests ran.
The later keyboard-tool file and TEMPEST discussion retain their deferred scope.
Current plan/handoff are updated; no production files, canonical todo status or Git state changed.

## Entry 30 (2026-12-02) - Space keycap measurements and initial key-style scope

The owner supplied measurements of the actual Space keycap. These are approximate sample
measurements, not manufacturing dimensions/tolerances or approval of a completed mechanical fit.

| Property | Owner measurement / observation |
| :--- | :--- |
| Left-to-right width | 117.9-118.0 mm reported range |
| Front-to-back depth | 18.32 mm |
| Keycap height | 10.65 mm; not the assembled switch/PCB stack height |
| Middle stem location | Centred width-wise; about 9.16 mm to both front and rear edges |
| Outer-to-outer stem spacing | About 100 mm centre-to-centre along the width, measured in the follow-up |
| Middle-to-outer stem spacing | About 50 mm to each outer stem, the owner's revised working value |
| Socket type | Owner reports the sockets are all the same and believes none uses stabilizers |

The initial middle-to-outer reading was about 50.5 mm. After checking the two outer stems
directly, the owner reported about 100 mm overall and revised the working half-spacing to
about 50 mm. The initial 50.5 mm is superseded, not a second fit option.
Do not silently substitute nominal key-unit spacing or treat the approximate half-spacing as
a qualified symmetric manufacturing tolerance. Actual three-switch fit, housing clearance,
travel and return-force checks remain engineering/physical work.

**Initial scope:** this PoC iteration and the initial Enigma-NG version use the keycaps already
selected and available to the owner. Stabilizer-based key variants are a **future expansion
goal** for supporting more key styles, not a requirement for this initial version.
No stabilizer hardware, footprint variants or sourcing work is added now.

Enter and the intended Shift variants still need their own measurements; the Space values do
not apply to them automatically. The later keyboard-design-tool file remains a separate
production fold-in input. This entry records post-R8 input for the next scoped incorporation;
it does not revise the published R5/R8 proposals or authorize capture/layout or production edits.

## Entry 31 (2026-12-02) - Wide Enter selected; KLE layout files received

The owner selected the wide rectangular Enter keycap, not the alternative described as a
180-degree-rotated L shape. Measurements refer to the selected physical cap, not a nominal
editor key size.

| Property | Owner measurement / observation |
| :--- | :--- |
| Width, left to right | 42.0 mm |
| Depth, front to back | 18.2 mm |
| Stem row | All sockets centred front-to-back |
| Middle socket | Centred horizontally |
| Outer-to-outer socket spacing | 23.8 mm centre-to-centre, evenly spaced around the middle socket |
| Middle-to-each-outer spacing | 11.9 mm, calculated as 23.8 / 2 |

Using the middle socket as (0, 0), the reported socket positions are (-11.9, 0), (0, 0) and
(+11.9, 0) mm. These describe socket centres, not approved switch placements. Morgan's completed
bounded housing-spacing check is recorded below.
Contacts under one logical key remain parallel into one input; no stabilizer hardware is added.

### Height clarification

The owner clarified that the current keycaps all have the same height as the recorded Space
cap (10.65 mm). Height was provided once for reference and is irrelevant to the present
footprint/spacing work. Do not request it again for Enter or each Shift variant, or make it a
current input blocker.

### Supplied layout sources

The owner supplied these files from Keyboard Layout Editor, <https://www.keyboard-layout-editor.com/#/>:

| File | Role |
| :--- | :--- |
| `enigma-ng-keyboard.json` | Rough intended layout; valid JSON inspected locally |
| `enigma-ng-keyboard.png` | Matching visual reference inspected locally |

The JSON contains four rows, 42 non-decorative key entries and one decorative SHIFT-indicator
entry. The decorative entry is not an additional switch input or automatic authorization for
new indicator hardware. Nominal editor widths are Space 6.25U, Enter 2.5U, left Shift 1.25U,
right Shift 2U and keypad 0 2U; the + key is 2U high.

These are relative layout units, not measured cap bodies or mounting-socket coordinates.
Keep the editor's 2.5U Enter width distinct from the measured 42.0 mm until final layout
reconciliation; neither is silently rewritten. Editor switch/mount presets are not a new
production MPN or footprint approval. Both source files remain unchanged.

The previously promised keyboard-tool input has now arrived. It remains a rough reference for
later final-design fold-in, not capture/layout approval. Actual Shift measurements are still
pending; Space/Enter physical fit is not qualified by the JSON or render. R5/R8 remain published
as before; this entry is post-revision input awaiting scoped incorporation.

### Morgan's bounded Enter fit check

The supplied `cherry-mx-exact-dimensions-with-smd.webp`, MX1A-xxNA/xxNB sheet 2, shows a
15.6 mm overall switch envelope. This is a reference drawing, not a measured tolerance for the
on-hand MX2A samples. The installed KiCad `Button_Switch_Keyboard.pretty` footprint
`SW_Cherry_MX_1.00u_PCB.kicad_mod` lines 179-215 models a smaller 12.7 mm F.Fab outline;
that is not the full component envelope, and even it exceeds the 11.9 mm adjacent spacing.

| Arrangement | Bounded assessment |
| :--- | :--- |
| Three switches at -11.9, 0, +11.9 mm | Do not plan this: 15.6 - 11.9 = 3.7 mm nominal housing overlap between neighbours |
| Two outer switches, centre unused | Recommended initial physical trial; 23.8 - 15.6 = 8.2 mm nominal housing separation and 39.4 mm total span |
| One centre switch | Lighter-force comparison without switch-to-switch interference, but less support against end pressing/rocking |

The two-switch span being less than the 42.0 mm external cap width does not qualify internal
clearance. The minimal next check is the actual cap on two actual switches, supported level:
both stems seat without force/spreading, and centre/end presses travel and return without
binding, rubbing or excessive rocking. Two switches combine their spring forces.
This is a recommendation, not an owner-approved fit or changed switch-count requirement.
Keep contacts parallel into one Enter input; no stabilizers, extra GPIO or firmware work.
Height is recorded reference data, not a blocker.

## Entry 32 (2026-12-02) - KLE unit interpretation and minimum inter-key gap

The owner clarified that the KLE drawing sizes larger keys relative to a normal letter key
as **1 x 1**. Use these units to derive approximate key sizes and positions rather than
discarding the source as non-dimensional. JSON row offsets were decoded locally; the following
are nominal top-left positions and cell sizes, before physical-clearance adjustment:

| Key | X (U) | Y (U) | Width (U) | Depth (U) |
| :--- | :--- | :--- | :--- | :--- |
| Space (`------` label) | 0.85 | 3 | 6.25 | 1 |
| Enter | 7.1 | 3 | 2.5 | 1 |
| Left Shift | 0 | 2 | 1.25 | 1 |
| Right Shift | 8.25 | 2 | 2 | 1 |
| Keypad 0 | 11.75 | 3 | 2 | 1 |
| Keypad + | 13.75 | 1 | 1 | 2 |

The non-decorative layout bounds are X = 0 to 14.75 U, Y = 0 to 4 U; these are not PCB or
enclosure bounds. The existing 19.05 mm pitch can be used as an explicitly provisional
millimetre conversion, not as measured cap-body size or a guarantee of inter-key clearance.
Actual body and socket measurements control physical fit; keycap height is not part of this
two-dimensional unit calculation.

**Owner-requested clearance:** when extrapolating the physical layout, leave **at least 1 mm
edge-to-edge between neighbouring keycaps**, allowing for tolerances. Apply this to actual cap
envelopes and adjust derived key positions where needed; touching nominal KLE cells do not
prove the physical gap. Do not equate 1 mm with 1 KLE unit, add it to stem spacings, or claim a
qualified tolerance budget from the rough drawing. The minimum applies between different keys,
not between switch housings beneath the same cap.

Preserve the supplied JSON/PNG as source inputs. Their use for approximate layout and the new
clearance requirement do not authorize a new schematic/PCB layout, production changes or
additional PoC regions.

## Entry 33 (2026-12-02) - Two outer Enter switches confirmed

The owner confirms the Enter spacing conclusion and selects **two active MX switches in the
outer sockets**, leaving the centre socket unused, for the current non-stabilized arrangement.
This closes the switch-count choice left as a recommendation in Entry 31.

- Switch centres are 23.8 mm apart, at about -11.9 and +11.9 mm relative to the cap centre,
  both on its front-to-back centreline.
- Wire both normally-open contacts in parallel to the existing single `ENTER_N` input.
  Any contact closing means pressed; release occurs when both contacts open.
- Do not add a centre switch, stabilizers, another input or a new firmware interface.
- In a conventional stabilized arrangement the centre socket takes the single active switch,
  while the outer sockets take stabilizer supports. Here the two outer active switches replace
  that arrangement, and the centre remains unused.

The two-switch arrangement is now owner-confirmed; this does not claim separately completed
travel, return-force or final assembly-clearance testing. Shift measurements remain the next
physical input. R5/R8 and the supplied KLE files remain unchanged pending scoped incorporation.

## Entry 34 (2026-12-02) - Normal 1U keycap reference measurements

The owner supplied the following measurements for a normal letter key, in response to a request
for its widest outer envelope rather than just its top face:

| Item | Owner measurement |
| :--- | :--- |
| Width, left-to-right | 18.2 mm |
| Depth, front-to-back | 18.25 mm |
| Mounting socket | Centred in both directions |

Use this as the measured normal-key reference alongside the rough KLE 1 x 1 units.
For adjacent, aligned caps of these dimensions with centred sockets, the Entry 32 minimum
1 mm edge-to-edge gap implies nominal centre spacings of at least **19.2 mm horizontally**
and **19.25 mm vertically** (cap dimension plus 1 mm). At 19.05 mm pitch the corresponding
nominal gaps would be only 0.85 mm and 0.80 mm, so that provisional pitch does not meet the
requested minimum for this sample.

These are geometric lower bounds, not a selected final pitch or a qualified tolerance budget.
Allow for measurement, part and placement tolerances when deriving the layout, and check the
other measured cap envelopes separately. Do not resize or rewrite the supplied KLE source.
Height remains shared reference data and is not requested again.

Next physical inputs are the intended left and right Shift caps: width, depth, socket count,
socket centre spacings and centring/offsets. R5/R8 remain unchanged; this entry is post-revision
input for the next scoped incorporation, not capture/layout or production-edit approval.

## Entry 35 (2026-12-02) - Nominal square 1U reference and common key depth

The owner clarified that the normal key's width is probably the same as its depth; the
18.2 versus 18.25 mm difference is attributed to measurement difficulty on the tapered sides.
Use **18.25 x 18.25 mm as the nominal 1U keycap-body reference**, rather than treating that
difference as intentional rectangular geometry. Assume **18.25 mm nominal depth for 1U-deep
keys** in the current layout.

For this owner-authored rough KLE source:

- Convert unit dimensions using `nominal width = w * 18.25 mm` and
  `nominal depth = h * 18.25 mm`. Use the same scale for initial coordinate conversion.
- Preserve explicit multi-unit dimensions: a 2U-tall key has a 36.5 mm nominal depth estimate,
  not 18.25 mm. This does not change the supplied JSON.
- Keep the required minimum 1 mm physical inter-key gap separate from the body-size unit.
  Adjust derived positions and check neighbouring cap envelopes; merely scaling the JSON
  does not add clearance.
- Adjacent normal keys therefore need at least **19.25 mm nominal centre spacing in both
  directions**, before tolerance allowance. This supersedes Entry 34's unequal lower bounds;
  it does not select a final pitch or qualify manufacturing tolerances.
- Keep measured wide-cap widths and socket spacings as specific fit inputs. Approximate
  unit-scaled estimates do not overwrite those measurements.

Earlier raw measurements remain the historical record; this entry controls the nominal
layout assumption. For the next Shift intake, obtain widths and socket count/spacing/centring;
use the common nominal depth rather than requesting depth or height again.
R5/R8, KLE source files and production files remain unchanged pending scoped incorporation.

## Entry 36 (2026-12-02) - Measured left and right Shift caps; PH-1 answered

The owner supplied the outstanding Shift measurements:

> So I have 2 shift keys of different widths. in the json they are 1.25U and 2U width respectivley.
> The smaller one is: 23.0mm wide with single key socket in the centre.
> The medium sized one is: 32.5mm width also with a single central key socket.

| Cap | Original rough KLE width | Actual owner-measured width | Socket geometry | Current depth assumption |
| :--- | :--- | :--- | :--- | :--- |
| Left Shift (smaller) | 1.25U; 22.8125 mm source estimate at 18.25 mm/U | 23.0 mm | ONE centred switch socket, cap-relative (0, 0) | 18.25 mm nominal, Entry 35; not a new depth measurement |
| Right Shift (medium) | 2U; 36.5 mm source estimate at 18.25 mm/U | 32.5 mm | ONE centred switch socket, cap-relative (0, 0) | 18.25 mm nominal, Entry 35; not a new depth measurement |

This answers PH-1. Each Shift retains its existing single logical input and one centred switch;
no additional hardware, stabilizer, GPIO or firmware interface is introduced. No depth or height
question remains. These are sample measurements, not manufactured fit/tolerance qualification.

Apply the measured widths to the separate `enigma-ng-keyboard-clearance-preview.json`:
left 23.0/18.25 = 1.260273973U and right 32.5/18.25 = 1.780821918U, outward-rounded to nine
decimal places. Retain the current decoded top-left positions and compensate the following
row-relative offsets. The original owner JSON/PNG and their 1.25U/2U source values remain unchanged.

The focused follow-up updates current R9/CL9, README and current plan/handoff, not a new round.
Nominal preview clearance is checked computationally; no new seating, travel, return, LED-clearance
or other physical test is claimed. Engineering fit/tolerance gates and existing source/stock
questions remain open; they are not prerequisites to discussing TEMPEST.

## Entry 37 (2026-12-02) - Preview indicator removal and third-row left alignment

The owner likes the separate KLE preview and requests two focused tweaks:

1. Remove the icon/text SHIFT decal underneath the keypad. It represents the old design's
   dedicated shifted-status LED; the current design indicates state through four theme colours.
   Neither physical Shift key is removed.
2. Align the left edge of the third row's physical left Shift with the left edge of Q.
   Move the alphabetic block through right Shift together, retaining its internal spacing and
   leaving keypad 1/2/3 and the tall + at their existing positions.

Apply these only to `enigma-ng-keyboard-clearance-preview.json`. The nine-key alphabetic block
moves right by 0.26375U (4.8134375 mm); left Shift and Q both start at X = 0.26375U.
The relative offset before keypad 1 becomes 0.592928082U so the keypad does not move.
Removing the decal leaves exactly 42 physical keys and zero decals in the preview.

Keypad 0 remains at (12.39625, 3.165) U by using a 2.604380136U relative offset after Enter.
Retain its original colour, alignment/font and `sm: "cherry"` metadata explicitly, including
the existing font-state transition; it must not inherit Enter's empty switch-mount value.
Both physical Shift widths and their one-centred-socket arrangements from Entry 36 remain unchanged.

All 861 nominal physical-cap pairs are checked, including diagonal neighbours and the tall +:
minimum clearance remains 1.00375 mm and right Shift to keypad 1 is 10.82093749650 mm.
These are nominal visualization checks, not physical tests or manufacturing tolerance qualification.
The original JSON/PNG and Entries 1-36 remain unchanged. This follow-up updates only the preview,
its README explanation and this appended entry; no R9/CL9, plan/handoff, module or production edits.

## Entry 38 (2026-12-02) - Keyboard template accepted and renders received

The owner accepts the tweaked layout: "perfect. lets keep that as our design template."
Use `enigma-ng-keyboard-clearance-preview.json`, including Entry 37's removed indicator and
third-row alignment, as the accepted keyboard-layout template for subsequent design work.
Keep its existing filename and preserve the original `enigma-ng-keyboard.json` and PNG.

The owner also supplied the exported `enigma-ng-keyboard-clearance-preview.png` and
`enigma-ng-keyboard-clearance-preview.svg`. Both files are present in this discussion folder
and linked from the README. They are owner-supplied visual references; the JSON is the editable
layout template. None of these files is altered by recording this acceptance.

This accepts the layout template, not a manufactured tolerance budget, schematic/PCB layout,
or the complete R9/module R5 proposals. Physical switch/cap/LED fit and engineering gates remain.
It does not change the PoC's experimental regions or authorize production edits.

The owner requests the complete sourcing details for the required tantalum capacitor and any
remaining owner inputs apart from supplier codes. This refers to the centre-only 10 uF KO-CAP
in the input star, not the removed damping leg or the separate regulator-output network.
No exact capacitor MPN or new supplier part number is approved in this entry.

## Entry 39 (2026-12-02) - Centre KO-CAP and banana-socket candidates, sources and datasheets

### Owner input (verbatim)

```text
For the banana sockets I am looking at the FCR7350B (black) and FCR7350R (red). Supplier details: DigiKey = 4654-FCR7350B-ND (black) & 4654-FCR7350R-ND (red), Mouser = Not Available, JLCPCB = C6555263 (black) & C6041087 (red) both require pre-order. As a note, these will likely be ordered and I will assemble them myself after the boards arrive as they are large through-hole components.
For the Tant I am looking at T520B106M016ATE100 which should be the 16V version to ensure derating constraint fully. Supplier details: DigiKey = 399-5483-1-ND, Mouser = 80-T520B106M16ATE100, JLCPCB = C2158076.
Datasheets for both have been put in the keyboard-led-poc-discussion directory.
```

### Sources received and scope closed

- `KEM_T2076_T52X-530_Datasheet.pdf`: KEMET T52X/T530; generated companion
  `KEM_T2076_T52X-530_Datasheet.md` includes a page-cited "Gap-filled from PDF" section.
- `S16NPC-datasheet_FCR7350.pdf`: CLIFF S16N-PC/FCR7350; generated companion
  `S16NPC-datasheet_FCR7350.md` includes the otherwise missing drawing values and explicit unknowns.
- SRC-01 and SRC-09 **owner-held identity, local datasheet and supplier-code inputs are answered**.
  The exact MPNs/codes above are owner confirmations, not independently checked supplier listings.
  SRC-05 non-GP QTS supplier codes remain the only missing owner-held sourcing data.
- Both banana sockets are **owner hand-fit after board delivery**, excluded from fabricator
  assembly population. Both JLCPCB jack codes require pre-order; Mouser is Not Available.

### Engineering qualification, not manufactured or bench-tested approval

- **SRC-01: voltage/value/technology pass; overall conditional candidate.**
  `T520B106M016ATE100` is 10 uF +/-20%, 16 V, B-case KO-CAP polymer tantalum.
  KEMET PDF page 25 identifies derating category 4; page 32 recommends 80% of rating through
  105 deg C: 12.8 V. At 5.5 V, utilization is 34.375%; even the previous conservative 50%
  starting target allows 8 V. The owner's voltage-derating claim holds, but does not close
  ripple, startup, thermal or assembly qualification.
- The exact row is **blue / not recommended for new designs**, PDF page 25. This lifecycle
  caveat needs owner review before ordering; it is not an electrical rating failure and no
  different MPN is substituted or proposed here. R9 Section 5.6.1 and the gap-filled Markdown
  retain exact ratings, dimensions, assembly limits and the sourcing reservation.
- **SRC-09: voltage/interface pass; overall conditional candidate.** CLIFF page 1 specifies
  4 mm shrouded, gold-plated, PCB through-hole sockets, 24 A / 1 kV CAT III, accepting shrouded
  or unshrouded plugs. They are not nut-and-solder-tag fittings. Hole/keep-out details are
  transcribed in the companion Markdown; contact resistance, maximum PCB/panel thickness and
  mounting torque are not specified.
- R9 Section 3 OPT-PROTECT and Section 5.6.3 do **not** define a numerical chosen bench-current
  limit. Engineering must close that budget/protection comparison, actual lead fit, pad/net
  mapping and mechanical support; do not infer a limit from a fuse MPN or ask the owner to calculate it.
- The five equal nominal 10 uF positions remain: four `CL31B106KBK6PJE`, centre only the
  supplied KO-CAP candidate. No damping branch, hot-plug campaign or TPS757 output-capacitor
  substitution is introduced. Accepted key geometry/template and module R5 are unchanged.

## Entry 40 (2026-12-02) - Proposed T521 replacement, QTS source codes and inventory acceptance

### Owner input (verbatim)

```text
For the NRND should we then go for the T521B106M016ATE100 instead? Supplier details: DigiKey = 399-16631-1-ND, mouser = 80-T521B106M16ATE100, JLCPCB = C2158705. I was also able to download the symbol, footprint and 3d model for this too.
For QTS-025-01-L-D-A-K-TR the supplier details are: Digikey = SAM14279CT-ND, mouser = 200-QTS02501LDAKTR, JLCPCB = C7330986. I have also downloaded the symbol, footprint and 3d model for this connector too.
I saw that datasheet index addition and accepted it. That file is there, and may be removed later depending on this discussion as that was for the RGB addressable LED I was looking at I believe.
```

### Engineering answer and current status

- **Recommend `T521B106M016ATE100` as the replacement SRC-01 candidate, pending owner selection
  confirmation.** This is an answer to the owner's question, not an already-approved part substitution.
  The Entry 39 T520 candidate and all its codes remain historical, superseded by this recommendation.
- The [T521 gap fill and comparison](KEM_T2076_T52X-530_Datasheet.md#entry-40-t521-qualification-and-comparison)
  cites PDF pp. 3/9/25/33/34/37/39/44. Page 25 confirms 10 uF +/-20%, 16 V, B/3528-20,
  DCL 16 uA max at 25 deg C/5 min, DF 8% max at 25 deg C/120 Hz, ESR 100 milliohm max
  at 25 deg C/100 kHz, ripple 1.410 A RMS at 45 deg C/100 kHz, 2,000-hour qualification
  endurance, MSL 3, 125 deg C maximum and derating category 5.
- PDF text colour is black `(0.0, 0.0, 0.0)` for the exact T521 row, versus blue
  `(0.0, 0.681, 0.938)` for T520. T521 is **not marked NRND in this supplied datasheet**.
  This does not claim independent stock or lifecycle verification.
- Category 5 recommends 90% of rating through 105 deg C (14.4 V), declining to 60% at
  125 deg C (9.6 V). 5.5/16 = 34.375%, below both endpoints: voltage derating **PASS**.
  The shared B-case body/land drawing is nominally footprint-compatible, max body height 2.0 mm.
  Overall candidate verdict remains **CONDITIONAL** on owner confirmation and normal engineering/
  bench qualification; no hot-plug campaign or regulator-output-capacitor substitution.
- **SRC-05 owner-held source codes are answered by Entry 40.** All supplied codes above are
  recorded verbatim in the README, without independent supplier validation. Mixed QTS/QSS
  mating and four-connector tolerance/application checks remain open; allocation is unchanged.
- Owner holds symbol, footprint and 3D-model downloads for both the proposed T521 and specified
  QTS connector. Location was not stated; assets were **not searched for or inspected**.
  Any later import requires separate authorization, datasheet/geometry review and the NONARY
  synchronized-library/3D completeness gate. No library or model is imported now.
- Existing owner-held sourcing-code/data questions are closed. The remaining present owner
  decision is confirmation of T521 selection; engineering-first/conditional test-part work remains separate.
- Owner accepts the datasheet-inventory addition associated with the addressable RGB LED discussion.
  The SK6812MINI-E PDF/index entry is left untouched, neither converted nor removed; possible later
  removal is not an instruction to act now.

## Entry 41 (2026-12-03) - TEMPEST-readiness answers T-1 to T-9

### Owner input (verbatim)

```text
1: For now I don't think TEMPEST should be a requirement, but we should still do everything we can to ensure the module does as much as possible to be TEMPEST-Ready so it can be used in a device that does require TEMPEST. As such we should aim for the best level possible and document this to evidence in devices that use the module.
2: Given we are designing this board from scratch, what would be the best option. Note: saying it cannot be changed later is only true AFTER manufacturing the board. While we are designing it and doing schematics and PCB layout we can change anything we like. However, for this type of a module I think 6-layers would give us the best chance of satisfying as many TEMPEST requirements as possible.
3: The current module design stipulates the components be on the underside (with the BtB Samtec Connectors). This is also driven by the JLCPCB single-sided Assembly requirement. However, given this is a small and integral part of the system, I would be happy using PCBWay double-sided assembly for manufacturing these module and as such I think we can minimise the stacking height with only smaller passives on the bottom and have the larger FPGA on the top and design points to enable attaching a shield fence/can for extra protection.
4: Can you predict the future of a generic module? I know I can't therefore if it is required we should add those resistors to ALL User I/O and Clock pins. It will be the firmware on them that will dictate which pins are input and output. However, I would prefer not having this on the module but as a carrier board requirement specific for those pins that require them based on their intended usage.
5: This is a module so the mounting holes should be bonded to GND I think as these are not expected to be external facing components and therefore share the GND of the carrier board.
6: That is not the responsibility of the module. That is the responsibility of the carrier and usage of the module. As long as we have some User IO pins on each edge connector then it is down to the firmware to map the relevant pins accordingly.
7: I am wondering if we should include one on-module oscillator anyway connected to one of the clock inputs? Maybe even 2 different ones and only expose the remaining clock traces externally. However, would we then want a USER IO for each to be able to switch between on-module and external clock inputs for maximum flexibility?
8: I think we could add a status LED if it was limited to the nominal 3V3 rail available only. I would also always fit it and if usage requires it can be removed.
9: Not sure what you mean by this. Please explain.
```

### Squad notes (not decisions)

- These are the owner's answers to Quinn's informational T-1 to T-9 briefing requested in Entry 18.
- Morgan's interpretation, engineering advice, conflicts and remaining owner-held questions are in
  [TEMPEST-readiness R2](../max10-encoder-module-discussion/tempest-readiness-r2.md).
- This entry authorizes no schematic capture, PCB layout, ordering, production specification,
  BOM or DEC changes. Earlier entries remain unchanged.

## Entry 42 (2026-12-03) - TEMPEST R2 follow-up and generic module direction

### Owner input (verbatim)

```text
My response then for T-9: I don't think this is something we need to determine at this stage as it is more about the device as a whole. But we should note that as far as I am aware you have RED and BLACK the wrong way around. RED is usually considered sensitive data (i.e. encrypted) and Black is non-sensitive (i.e. unencrypted).
1: Please suggest a few commonly useful frequencies and I will select from them. I expect a 1MHz and maybe a 10MHz as those can be used easily to create PLL for other clocks internally.
2: Not sure what existing precedence you are citing, but We should go with what ever the best option is. Bear in mind we may wish to ensure some of the User IO traces are impedence matched for proper differential pair signal integrity uses. I don't believe that is a requirement for this project, but just so we have a module that could be used in other projects/scenarios.

Regarding my previous typo, please correct that as my experience is things like that will trip us up in the future. it should be "User IO".
T-3: We should denote that to use this module any carrier board will require an exclusion zone under the module to ensure nothing is fitted there due to small clearance.
T-5: We may want to revisit the GRS as I believe with the new updated design we should specify all modules that require a carrier board are NOT chassis connected and therefore will bond to GND. Only module (e.g. USM) that are external components with bond to Chassis-GND as they are external and that is where the return path should be.
T-7: As i requested in question 1, do no't assume this module is ONLY used in this project. Therefore my current use is not a good guide for the ocillator(s). Technically this is a stand-alone module that just gives me a common connection and pinout for any potential current and future programmable ICs. Today it is MAX10, tomorrow it could be anything. Basically we are making a standard SoM type of module for our initial use here but could be reused in any other projects.
T-8: Not sure a "power present" LED is useful. I was expecting an actual "I am up and running" sort of status LED. If it is just power to the board then it is pretty useless as I can test that with a probe on some test-points instead.
```

### Squad notes (not decisions)

- At the owner's explicit request, Entry 41 answer 6 has only "Uer IO" corrected to "User IO".
  Every other character of the earlier record is preserved.
- The message above is otherwise verbatim, including its other typos and RED/BLACK wording.
  Morgan's evidence-based response is in
  [TEMPEST-readiness R3](../max10-encoder-module-discussion/tempest-readiness-r3.md).
- This entry authorizes discussion records only, not schematic capture, PCB layout, ordering,
  production specification, BOM, GRS or DEC changes.

## Entry 43 (2026-12-03) - Dual clock sources and user-selectable status LED

### Owner input (verbatim)

```text
For the Frequency then, maybe we look at a 10MHz and a 100MHz? Thos could be very useful for generating many closk needed by all the applications I might have so far.
Can we make the Status LED a user option? So it uses a User IO pin by default, but maybe a dip switch to change it to external pin usable instead?
```

### Squad notes (not decisions)

- The owner proposes 10 MHz and 100 MHz sources and selectable LED loading of one User IO pin.
  Engineering options, consequences and recommendations are in
  [TEMPEST-readiness R4](../max10-encoder-module-discussion/tempest-readiness-r4.md).
- This entry authorizes discussion records only, not schematic capture, PCB layout, ordering,
  production specification, BOM, GRS or DEC changes.

## Entry 44 (2026-12-04) - Single clock, carrier controls and User IO accounting

### Owner input (verbatim)

```text
I think maybe we should just stick with the single 10MHz clock and leave the others exposed on module pins. I also wonder if we can use one of the extra GND pins as an external clock enable pin for the 10MHz clock. that way it is disabbled by default unless user activates it. I expect that will want a weak pull-up on the module so the consumer just needs to pull that pin to GND to enable it. This then gets rid of any switches.
For the Status LED, can we attach it to one of the User IO pins on the top connector and maybe use one of the extra GND pins as a way for the carrier board to activate it by terminating the other side of the LED? Possibly usefull to have one of those 2-way 2 colour LEDs for that.
I thought you said there were 92 User IO pins? why is the LED isolated say 90 pins and then a comment about being 2 pins less if using DEV_CLRn? DEV_OE should always be tied locally on the module, DEV_CLRn is our reset pin which we do need. With the way I suggest to attach the LED I think we then don't loose any User IO pins as the carrier is in control of enabling it in various ways.
I have Quartus installed locally, so tell me how to confirm PLL details for the MAX10 IC and I will do that now.
We probably can look at the signal integrity details, but mechanical fit i think is irrelevant for now as this is just a PoC and doesn't need to mechanically fit into anything. Or have I missunderstood that?
```

### Squad notes (not decisions)

- The owner proposes one carrier-enabled 10 MHz source, carrier-terminated two-colour LED
  loading, local DEV_OE handling and retained DEV_CLRn reset. Pin accounting, SI and the
  narrower mechanical scope are addressed in
  [TEMPEST-readiness R5](../max10-encoder-module-discussion/tempest-readiness-r5.md).
- Quartus evidence is pending owner execution; no result is assumed here.
- This entry authorizes discussion records only, not schematic capture, PCB layout, ordering,
  production specification, BOM, GRS, DEC or library changes.

## Entry 45 (2026-12-04) - Active-high clock enable without extra switching devices

### Owner input (verbatim)

```text
If the oscillator requires a positive enable then we just switch to being a pull-down to GND and the carrier does the needed 3V3 contact bond to activate it. NO FET needed.
```

### Squad notes (not decisions)

- This supersedes Entry 44's proposed clock-enable polarity: R5 uses active-high oscillator
  OE, a module pull-down and a carrier bond to 3V3_ENIG, without a FET, inverter or supply gating.
- This entry authorizes discussion records only; all other scope restrictions remain unchanged.

## Entry 46 (2026-12-04) - User IO terminology, simplest enable and carrier-mounted shield

### Owner input (verbatim)

```text
I think we might be getting confused here (at least I am). When I talk about User IO pins, I am talking about the MAX10 IC, when I say exposed pins I mean our module connector pins.
For the oscillator, why would they come with a pull that makes them active by default? That seems a stupid thing to do. At the end of the day, what ever is esiest to implement and doesn't cost a bomb is what we should go for.
As for mechanical, I agree the only sizing requirements would be for components on the bottom. However, I don't understand the can idea. If we need to shield this we would do that via a shield border around the mounting stand-offs to completely encase the module and therefore would not impact on the available underside spacing.
```

### Squad notes (not decisions)

- R5 now distinguishes MAX10 User IO pads from module exposed pins, recommends the single
  pull-down enable baseline, and uses a carrier-mounted shield around the module and stand-offs.
- A fitted shield lid needs a defined light path if the LED is to be visible with the lid on.
- These are discussion updates only; no design, BOM, DEC, standards, library, capture, layout
  or procurement changes are authorized.

## Entry 47 (2026-12-04) - Default-on oscillator, clock-local control and closed GND shell

### Owner input (verbatim)

```text
Maybe then what we want to do is use a default oscillator and assume it will be on by default, but allow the carrier to disable it via the exposed pin? Also, if this clock input is close to the J1-29 freed by DEV_OE then lets assign it to the clock. If there is a better pin that we should use the DEV_OE one for the status LED.
I know what you meant by "can", what I was saying is that actually it would be a fence around the mounting stand-offs and NOT a "can". As this would complete a GND shield around the edge of the module and the module would complete the shell on the top layer only using a "can". Full shield of GND to meet requirements without wasing space under the module itself. The exclusion zone for the module should include this fully fenced courtyard.
```

### Squad notes (not decisions)

- Entry 47 supersedes Entries 45-46 on the clock default and clarifies the shell:
  module-top can, carrier-mounted fence around the stand-offs and carrier GND floor.
- R5 assesses connector placement; only discussion proposals are authorized to change.

## Entry 48 (2026-12-04) - Proposal-revision terminology

### Owner input (verbatim)

```text
Stop calling them former GND pins. There are NO modules in existence yet. so there is no former anything
```

### Squad notes (not decisions)

- M5 and R5 are successive proposals. Use R5-proposed function names and explicit
  proposal-revision comparisons; do not imply that module hardware exists.

## Entry 49 (2026-12-04) - Published pinout, real issues only

### Owner input (verbatim)

```text
What I am saying is you keep warning me about anyone who has connected former GND pins. This CANNOT be possible as we have not even design the fucking thing yet. DO NOT keep giving me spurious issues where there are NONE.
```

### Squad notes (not decisions)

- Carriers follow the published module pinout; omit compatibility scenarios for nonexistent hardware.
- Define the clock-disable function once, plainly, and raise only real proposed-module issues.

## Entry 50 (2026-12-04) - In-progress allocations until owner-declared production readiness

### Owner input (verbatim)

```text
Thank you. Until I have a `v1.0` or later tag on this repo (or a respective design spec file) then consider this as in-progress and NO issues should arrise due to chaning pin allocations as nothing is set in stone until I deem we are ready for final production.
```

### Squad notes (not decisions)

- Until the owner declares production readiness through v1.0 or later on the repository or
  respective design spec, allocations remain in progress. Allocation changes are not issues,
  risks or evidence gaps.

## Entry 51 (2026-12-07) - Settled items, PoC-first fold-in, part requirements

### Owner input (verbatim)

```text
1: `QTS-025-01-L-D-A-K-TR` supplier numbers I am pretty sure I provided already: DigiKey = SAM14279CT-ND, Mouser = 200-QTS02501LDAKTR, JLCPCB = C7330986
2: The merge will not occur until after the PoC has been completed. So not sure why you have suggested this. Please stop trying to rush this through. I need the PoC board designed, manufactured and tested before we can fold the design in as I need to choose the various options for the final design don't I?
3: For the parts I have not selected I will need the full requirements so I can locate the relevant components. Just telling me we need to find them doesn't help me do that.

`Settings for the configuration pins: JTAGEN, CONFIG_SEL, nSTATUS, CONF_DONE, DEV_OE and DEV_CLRn, plus whether DEV_CLRn resets the PLL.`: I was pretty sure I had already defined these? DEV_CLRn is our interal reset signal and YES it will reset everything. DEV_OE should be always held in the Enable state.

`VCCA filter value, and I/O bank current limits for the LED.`: I believe we said NO FILTER for VCCA? Or is this something else we are being pedantic about? Not sure what we mean by I/O bank current limits, please explain so I can fill in the gaps.

`Exact E144 package and land-pattern data (outline, exposed pad, reflow).`: How can you not know the details required here? We have the KiCAD symbol for it as far as I am aware, and we don't really care about the specifics of the reflow as that will be done by the PCB Assembly we get done by PCBWay or JLCPCB for the relevant boards.

`Confirm with Samtec that the QTS (no guide post) mates with the QSS (with guide post), and work out the stacking tolerances.`: this is NOT a squad thing. I have ordered some samples so I can confirm the details we need. But yes the "no guide posts" WILL mate with the QSS with guide posts. The only difference on the connector is that it has the ears for the guide posts to use. It is exactly the same mating connector otherwise.

`Confirm the 6-layer 1 oz stack-up with PCBWay (quote and impedance).`: I will not do this until we have done the schematic capture and just before we start to look at the PCB layout as I will use their immpedance calculator with the relevant PCB stackup they have that we will use.

I have downloaded (again!) the footprint and 3d model for the MAX10 10M04SCE144I7G component. There is no symbol available for it, so we should probably create our own based on all the details we have about the component from the datasheet. I don't think we have any issues with the E144 package and land-pattern at all. I am sure I have provided this before and this just needs to be processed fully. Not sure why the squad seems to refuse to fuylly complete all work when I have already defined these things. Am I not making myself clear? Or is there a valid reason why this is apparently left outstanding?

`QTS-025-01-L-D-A-K-TR` footprint, symbol and 3d model are downloaded in the keyboard-led-poc-discussion folder. Why has this not been imported? I have also downloaded `QSS-025-01-L-D-A-GP-K-TR` and `QSS-025-01-L-D-A-K-TR` files too.

I believe the only outstanding components are the oscillator and the new 2-way dual colour LED. Please give me full details so I can locate parts, datasheets and KiCAD library components now.
```

### Squad notes (not decisions)

Follow-up (verbatim):

```text
Don't forget we are using KiCAD 10. No longer the KiCAD 9 version (although the library we have created should contain both old and new style formats).
```

- The QTS supplier codes were already given in Entry 40; asking for them again was a squad error.
  Module O5-1 is closed with those codes.
- No fold-in to design files before the PoC is designed, built and tested; the PoC results choose
  the final options.
- The two unselected module parts (10 MHz oscillator, two-lead bicolour LED) now have full sourcing
  requirements, KiCad 10 library matches and search terms in
  [part-requirements-r5.md](../max10-encoder-module-discussion/part-requirements-r5.md).
- DEV_CLRn is the internal reset and resets everything, including the PLL: the HDL drives PLL areset
  from that reset. DEV_OE is held enabled.
- VCCA keeps the Entry 22 arrangement: ferrite fitted first, 0 ohm swap to test without (OIL:854).
  No further value check.
- I/O bank current is explained and closed in part-requirements-r5.md Section 3: the LED's 0.86 mA
  maximum is below the 2 mA at which the 3.3 V LVCMOS output levels are guaranteed. Nothing to fill in.
- E144: the owner-downloaded footprint (pad 145 = exposed pad) and STEP are in
  `../max-10-fpga-details/10M04SCE144I7G.zip`. Only a symbol must be created, from the local
  datasheet pin table.
- Samtec mating is owner-verified with ordered samples: non-GP QTS mates GP QSS; only the guide-post
  ears differ. Stacking tolerances are part of that owner sample check.
- Fab stack-up/impedance is owner-run with PCBWay's calculator after schematic capture, before layout.
  Reflow belongs to the assembler (PCBWay/JLCPCB).
- Library import was held only by the squad's own Entry 40 note (OIL:1686-1689), awaiting the owner's
  go-ahead, not by any technical issue.
- The project uses KiCad 10; the project library should hold both old- and new-style formats.
