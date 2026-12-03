# MAX10 Encoder_Module - Open Questions R3

**Status:** Proposal only, nothing approved. Round 3, for owner review.

**Goes with:** [module-pinout-proposal-r3.md](module-pinout-proposal-r3.md) and the drawing `module-pinout-r3.drawio`
(PNG pages `module-pinout-r3-p1.png` to `module-pinout-r3-p4.png`).

**How to answer:** reply by item label (for example "M3-1: (b)"). Labels are fixed text and are never renumbered. Each
item has a recommended default, and **the default will be used unless the owner objects**. A default that adds a new MPN
is applied only after the owner approves that MPN; until then the module stays as drawn in R3.

**Scope:** this is the updated complete list of remaining open module items after
[owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entry 20 (OIL lines 763-808) and Entry 21 (OIL
lines 810-834). Everything else from Entries 19-21 is applied or closed: see proposal Section 1 (changes since R2) and
Section 2 (closure table). Citations use the aliases of proposal Section 3 (`alias:line`); ERJD is the Panasonic ERJ
datasheet, `design/Datasheets/Panasonic-ERJ-datasheet.md`.

Four owner items remain. M3-1 is M2-1 carried unchanged in substance; M3-2 to M3-4 are the part numbers that the Entry 20
JTAG and configuration answers leave open. Vendor facts that are still open need no owner action and are listed
separately.

## Open Items

### Item M3-1 - Carrier J2 and J3: QTS with or without guide posts (carried from M2-1)

**Context:**

- Not answered in Entry 20, so carried from R2 with the same default.
- The owner wants guide posts on the carrier and holes in the module, on the top and bottom connectors if two are used
  (M-11, OIL:728). R3 applies this (proposal Section 17):
  - Module: 4 identical `QSS-025-01-L-D-A-GP-K` sockets (BOM:164), each with two guide-post holes.
  - Carrier J1 and J4: `QTS-025-01-L-D-A-GP-K-TR` terminals (BOM:248), each with two guide posts.
- Carrier J2 and J3 also need a vertical QTS-025 terminal. The repo BOM has only one vertical QTS-025, the -GP part
  (BOM:248). The other QTS-025 in the BOM, `QTS-025-01-L-D-RA-P` (BOM:161), is right-angle and cannot be used for a
  parallel-board stack.
- So J2 and J3 either reuse the -GP part (more posts than the owner asked for) or need a non-GP part, which would be a new
  MPN and needs owner approval.

**Facts:**

- QTS ordering code `QTS-XXX-XX-XXX-D-XX-X-XX` (QTSD:180): -A alignment pins (QTSD:176-177); -GP guide post, "AVAILABLE ON
  STYLE -01 ONLY" (QTSD:178-179); -K polyimide pick-and-place pad (QTSD:170-172); -TR tape and reel (QTSD:163).
- From that code, the non-GP equivalent of the BOM:248 part is `QTS-025-01-L-D-A-K-TR`. **Candidate, owner approval
  needed.** The code is built from the local ordering table only; its stock and price were not checked (no web access).
- The library already has a non-GP footprint, `SAMTEC_QTS-025-01-L-D-A` (LIB), with the same numbered pad positions as
  the GP footprint. The module maps and the contact n over contact n check (proposal Section 18) therefore hold for either
  option.
- The -GP drawings say "DIFFERENT AS SHOWN, OTHERWISE SAME AS FIG 1" for both halves (QTSD:315, QSSD:339): only the posts
  and holes differ. A non-GP terminal should therefore mate with a GP socket and simply leave its holes empty. This is an
  inference from the drawings: confirm it with Samtec when ordering.
- Posts on J1 and J4 already locate the module (proposal Section 17). If 3.18 mm (QTSD:295) is the post diameter, each
  post floats about 0.19 mm in its 3.556 mm hole (QSSD:330). Every connector that carries posts must be placed on the
  carrier within that float of the others.

**Options:**

| Option | Carrier J2 and J3 | For | Against |
| --- | --- | --- | --- |
| (a) GP on all four | `QTS-025-01-L-D-A-GP-K-TR` (BOM:248), same as J1 and J4 | One carrier connector part; no new MPN | 8 posts in 8 holes: all four connectors must be placed within the post float of each other, which adds tolerance risk for no locating gain; more posts than the owner asked for (OIL:728) |
| (b) Non-GP on J2 and J3 | Candidate `QTS-025-01-L-D-A-K-TR` (new MPN, owner approval needed) | Exactly the owner's arrangement (posts top and bottom only); only J1 and J4 are tolerance-critical | One new carrier MPN; GP socket to non-GP terminal mating to be confirmed with Samtec at order |

**Recommended default: (b).** It matches the owner's M-11 answer and keeps the tolerance chain to two connectors. If the
owner prefers not to add an MPN, (a) also works: it uses only existing parts but needs tighter placement of J2 and J3 on
the carrier. The module design is the same in both cases.

### Item M3-2 - TDO series resistor: the 22 ohm part

**Context:**

- Entry 20 asks for the XJTAG guidance: on TDO a 10 kohm pull-up plus 22 ohm in series close to the pin (OIL:792-795).
  Fit by default (M-4, OIL:721).
- R3 places a 0402 series position next to FPGA pin 20, with the 0 ohm `ERJ-2GE0R00X` (BOM:242) fitted and the position
  marked "22 ohm per XJTAG" (proposal Section 13.1). The 10 kohm TDO pull-up is fitted and needs no new part.
- The layout is the same for every option below; only the fitted part changes.

**Facts:**

- The BOM has no 22 ohm 0402. BOM:178 describes `ERJ-3EKF2200V` (0603) as 22 ohm, but by the Panasonic value code ("the
  first three digits are significant ... the last one denotes number of zeros", ERJD:205, 280-285) that code reads
  220 ohm, as the sibling rows BOM:131-132 (`...1500V` 150 ohm, `...1000V` 100 ohm) do. It is therefore not offered here.
  The BOM row is reported, not changed.
- The nearest existing 0402 is the 33 ohm `ERJ-2RKF33R0X` (BOM:174), the repo's JTAG board-to-board series value.
- From the same value code, a 22 ohm part in the 0402 family already used in the BOM (`ERJ-2RKF1002X`, BOM:80;
  `ERJ-2RKF33R0X`, BOM:174) would be `ERJ-2RKF22R0X`. **Candidate, owner approval needed.** It is built from the local
  value code only. 22 ohm is below the lowest ERJ-2RK value in the BOM (33 ohm), and the ERJD ratings table did not
  extract cleanly, so the range, stock and price are unconfirmed (no web access).
- No Intel TDO series value exists in local sources (DSM:827-830). The MAX 10 TDO driver impedance is not in local
  sources either, so 22 ohm versus 33 ohm cannot be computed here; 22 ohm is the XJTAG value.

**Options:**

| Option | Fitted part | For | Against |
| --- | --- | --- | --- |
| (a) 22 ohm 0402 | Candidate `ERJ-2RKF22R0X` (new MPN, owner approval needed) | Exactly the XJTAG value the owner asked for | One new MPN; range and stock to be confirmed |
| (b) 33 ohm 0402 | `ERJ-2RKF33R0X` (BOM:174) | No new MPN; the repo's JTAG series value | 50% above the XJTAG value; whether it suits the MAX 10 TDO driver is not in local sources |
| (c) 0 ohm | `ERJ-2GE0R00X` (BOM:242), as fitted in R3 now | No change | No series damping on TDO |

**Recommended default: (a).** It is the value the owner adopted through the XJTAG guidance. Until the MPN is approved
the R3 interim stays: 0 ohm fitted. If the owner prefers no new MPN, (b) is the fallback.

### Item M3-3 - TCK termination resistor: keep 75 ohm or approve a new 68 ohm MPN

**Context:**

- Entry 20 M-6 asks for the XJTAG TCK termination: 68 ohm in series with 100 pF to GND, at TCK close to the last device
  (OIL:778, 792-795). Fit by default (M-4, OIL:721).
- R3 now fits the existing 75 ohm `ERJ-2RKF75R0X` (BOM:141) in series with the 100 pF `C0402C101K3RACAUTO` (BOM:46),
  both fitted by default; the resistor footprint is marked "68 ohm per XJTAG" (proposal Section 13.2). This is default
  (b) applied: it needs no new MPN, so it does not wait for an answer.
- LED PoC Round 6 defaults to 0 ohm TCK branches with this network fitted on both modules (R6:741-752); R3 as drawn meets
  it. The Round 6 alternative, 33 ohm branches, removes the termination resistor on every module (R6:753).
- The only open choice is whether to approve a new 68 ohm MPN to match the XJTAG value exactly.

**Facts:**

- The BOM has no 68 ohm part. The nearest 0402 values are 75 ohm `ERJ-2RKF75R0X` (BOM:141) and 100 ohm `ERJ-2RKF1000X`
  (BOM:176).
- The repo already uses 75 ohm on TCK: the Stator TCK series resistors (JTI:449, 473).
- From the value code (ERJD:205, 280-285), a 68 ohm part in the same 0402 family would be `ERJ-2RKF68R0X`. **Candidate,
  owner approval needed.** It lies within the span of ERJ-2RK values already in the BOM (33 ohm to 10 kohm); stock and
  price were not checked (no web access).
- No Intel termination network exists in local sources (DSM:827-830, 893).
- The network works when its resistor is close to the trace impedance (proposal Section 13.2). With Round 6's assumptions
  (Z0 about 50 ohm, 2.06 V incident step on a 0 ohm branch; R6:752, 757-760), the first step at the module pin is about
  2.06 x (1 + (68 - 50) / (68 + 50)) = 2.37 V with 68 ohm and 2.06 x (1 + (75 - 50) / (75 + 50)) = 2.47 V with 75 ohm.
  Both cross VIH min 1.7 V (DSM:699) once and cleanly. (Computed here from Round 6's assumptions.)
- The time constant changes from 6.8 ns (68 ohm x 100 pF) to 7.5 ns (75 ohm x 100 pF); the 100 pF is unchanged.

**Options:**

| Option | Fitted part | For | Against |
| --- | --- | --- | --- |
| (a) Approve 68 ohm and swap | Candidate `ERJ-2RKF68R0X` (new MPN, owner approval needed) | Exactly the XJTAG value | One new MPN; no measurable gain (2.37 V against 2.47 V first step) |
| (b) Keep 75 ohm | `ERJ-2RKF75R0X` (BOM:141), as fitted in R3 | No new MPN; about 10% above 68 ohm; the repo already uses 75 ohm on TCK (JTI:449, 473) | Not the exact XJTAG value |
| (c) Not fitted | None | One part fewer | No end termination; the PoC must then use its Round 6 alternative (33 ohm TCK branches, R6:753) |

**Recommended default: (b), already applied in R3.** It needs no new MPN, its first step at the pin is as clean as with
68 ohm, and it matches the repo's TCK value. The "68 ohm per XJTAG" note stays on the footprint, so (a) changes only the
fitted part.

### Item M3-4 - nCONFIG, nSTATUS and CONF_DONE pull-ups: 10 kohm or 2.7 kohm

**Context:**

- Entry 20 removes the three configuration pins from the connectors; each keeps a pull-up to 3V3_ENIG and an L1 test
  pad (OIL:777, 804-805; proposal Section 14.2). R3 uses 10 kohm `ERJ-2RKF1002X` (BOM:80).
- Sam's datasheet asks the owner to confirm 2.7 kohm pull-ups on these three pins, matching third-party practice
  (DSM:914-916).

**Facts:**

- The Intel value is not in local sources (DSM:844-846, 894). The third-party MaxProLogic 10M04SA board uses 2.7 kohm on
  all three and on DEV_CLRn (DSM:840-843, 873); that is board practice, not an Intel requirement.
- With 10 kohm: input leakage 10 uA max (DSM:639) drops at most 0.1 V, so the pin sits at 3.0 V or more (3.135 V supply
  minimum, DSM:597-600), far above VIH min 1.7 V (DSM:699). The rise time (about 0.1 us with an assumed 10 pF) is far
  shorter than the 182.8 us minimum from CONF_DONE high to user mode (DSM:781).
- Whether nSTATUS and CONF_DONE are open-drain is not in local sources (DSM:806); either value suits either case.
- The BOM has no 2.7 kohm part. From the value code (ERJD:205, 280-285) a 0402 candidate would be `ERJ-2RKF2701X`.
  **Candidate, owner approval needed;** stock and price were not checked (no web access).

**Options:**

| Option | Fitted part | For | Against |
| --- | --- | --- | --- |
| (a) 10 kohm | `ERJ-2RKF1002X` (BOM:80), as in R3 | No new MPN; meets the leakage and timing checks above; the same part as every other module pull | Differs from the third-party board's value |
| (b) 2.7 kohm | Candidate `ERJ-2RKF2701X` (new MPN, owner approval needed) | Matches the third-party board; stiffer against noise | One new MPN; 1.2 mA per pin while the device holds nSTATUS or CONF_DONE low; no local fact requires it |

**Recommended default: (a).** No local fact needs a stronger pull, and it adds no part. Only the fitted value would change
if the owner picks (b); the layout is the same. DEV_CLRn stays 10 kohm in both cases (proposal Section 14.4).

## Open Vendor Facts (No Owner Action)

These are facts Sam could not retrieve from Intel sources. The module is designed so that each one changes, at most, a
fitted part or a Quartus setting. Sam closes them when the Intel guides are reachable.

| Vendor fact | How R3 covers it | Source |
| --- | --- | --- |
| JTAGEN active level and JTAG pin sharing | 10 kohm pull-up fitted, pull-down footprint not fitted; swapping the fit sets the other level (proposal Section 14.3) | DSM:824-826, 892 |
| Release of nSTATUS, CONF_DONE, DEV_CLRn, DEV_OE, CONFIG_SEL and CRC_ERROR to user I/O, and the Quartus settings | Configuration pins are not counted as user I/O and reach no connector; DEV_CLRn, DEV_OE and CRC_ERROR are on contacts either way (proposal Sections 14.2 and 14.4) | DSM:834-838, 896-897 |
| E144 package drawing: outline, pin-1 marker, land pattern, exposed-pad size | Drawings use an estimated outline; the KiCad footprint waits for the drawing | DSM:907, 920-922 |
| MSL, reflow, thermal resistance and ESD rating | Assembly notes only; no pinout effect | DSM:908 |
| VCCA filter value and tie topology | One filtered net: ferrite fitted, parallel 0 ohm not fitted, so the PoC can test both (proposal Section 10.2) | DSM:899, 917-919 |
| Intel value for the configuration pull-ups | Item M3-4 | DSM:844-846, 894 |
| Whether nSTATUS and CONF_DONE are open-drain | The pull-ups suit either case | DSM:806 |
| CONFIG_SEL function and level | 10 kohm pull-down fitted, pull-up footprint not fitted (proposal Section 14.3) | DSM:807 |

## Decisions Applied Without a Question

These are applied in R3 because the owner's answers or the facts support them. They are listed so the owner can object;
no answer is needed.

| Decision | Where | Reason in one line |
| --- | --- | --- |
| nCONFIG, nSTATUS and CONF_DONE not exposed: 10 kohm pull-ups and L1 test pads; the three R2 0 ohm links removed | Proposal Sections 7.1 and 14.2 | Owner Entry 20 (OIL:777); the Squad note applies it to nSTATUS and CONF_DONE (OIL:804-805) |
| Freed J1 contacts: J1-21 and J1-23 become 3V3_ENIG, J1-27 becomes GND | Proposal Section 7.1 | M-3 prefers power on several edges (OIL:720) and J1 is the PoC power-in edge; J1-27 GND flanks DEV_OE (J1-29) |
| 16 x 3V3_ENIG (6 on J1, 4 on J2, 2 on J3, 4 on J4) and 88 GND; 0 RSVD | Proposal Sections 10.1 and 11 | Owner M-3 and M-8 (OIL:720, 725); Quinn's power/GND points (TR:75, 97) |
| TCK 10 kohm pull-down (not pull-up); TMS and TDI 10 kohm pull-ups | Proposal Section 13 | IEEE 1149.1 and repo convention DR-SOUT-05 (SOUT:60); the third-party TCK pull-up (DSM:864-865) is board practice, not Intel (DSM:818-821). Answers the JTAG half of DSM:914-916 |
| TDO 10 kohm pull-up, fitted | Proposal Section 13.1 | XJTAG guidance (OIL:792-795); M-4 fit by default (OIL:721) |
| TCK termination: 75 ohm `ERJ-2RKF75R0X` (BOM:141) and 100 pF, both fitted, next to pin 18; footprint marked "68 ohm per XJTAG" | Proposal Section 13.2 | M-6 (OIL:778); M-4 fit by default (OIL:721); M3-3 default (b), no new MPN; a 68 ohm swap is Item M3-3 |
| VCCA: one filtered net, ferrite `BMC-Q2AY0600M` (BOM:59) fitted, parallel 0 ohm not fitted | Proposal Section 10.2 | Table 6 note 1 requires a filter (DSM:347, 616); the tie-together note is withdrawn (DSM:351, 373-375); one net is third-party practice (DSM:375-376). Answers owner Item 17 |
| DEV_CLRn pull-up (reset), DEV_OE pull-down (carrier drives it high), CRC_ERROR plain user I/O | Proposal Section 14.4 | Owner M-13 (OIL:730) |
| PoC baseline: DEV_CLRn and DEV_OE wired, 90 user I/O used on the HID, 2 spare | Proposal Section 21 | Owner M-13 (OIL:730); R5:614; R6:840-842 |
| Four ID labels (ID0-ID3) on J1; the PoC straps ID0-ID2 | Proposal Section 7.1 | HID boards use `BOARD_ROLE_ID[3:0]`; Item 46 (b) (OIL:709) |
| Carrier parts under the module 4.4 mm tall or less | Proposal Section 16 | FPGA-up (Entry 21): the 5.00 mm gap (QSPEC:392) holds only the connector bodies, less 0.6 mm for connector and board tolerances |
| No EEPROM, temperature sensor or LED on the module | Proposal Section 12 | Role-agnostic reuse; no ADC on the SC device (DSM:86, 96); owner M-9 |

## Not Asked Here

- **TEMPEST items T-1 to T-9:** deferred by the owner until the other items are finished (OIL:735). TEMPEST review
  pending (Quinn); R3's departures from Quinn's grouping are listed in proposal Section 22.
- **PoC TCK topology (0 ohm star or 33 ohm branches):** a carrier choice made in LED PoC Round 6 (R6:741-755). The module
  rule is CR-7 (proposal Section 20).

## Answer Sheet

| Item | Recommended default | Owner answer |
| --- | --- | --- |
| M3-1 Carrier J2 and J3 guide posts | (b) non-GP QTS on J2 and J3 (candidate MPN) | |
| M3-2 TDO series 22 ohm part | (a) candidate `ERJ-2RKF22R0X` (new MPN); 0 ohm fitted until approved | |
| M3-3 TCK termination resistor | (b) keep 75 ohm `ERJ-2RKF75R0X` (fitted in R3) | |
| M3-4 Configuration pull-up value | (a) keep 10 kohm `ERJ-2RKF1002X` | |
