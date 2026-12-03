# MAX10 Encoder_Module - Open Questions R4

**Status:** Proposal only, nothing approved. Round 4, for owner review.

**Goes with:** [module-pinout-proposal-r4.md](module-pinout-proposal-r4.md) and the drawing `module-pinout-r4.drawio`
(PNG pages `module-pinout-r4-p1.png` to `module-pinout-r4-p4.png`).

**How to answer:** reply by item label (for example "O4-1: (a)"). Labels are fixed text and are never renumbered. Each
item has a recommended default, and **the default will be used unless the owner objects**.

**Scope:** this is the complete list of remaining open module items after
[owner-input-log.md](../keyboard-led-poc-discussion/owner-input-log.md) Entry 22 (OIL lines 836-881). Entry 22 closes
M3-1 to M3-4 and answers the VCCA ferrite and BOM:178 questions: see proposal Section 1 (changes since R3) and Section 2
(closures). Citations use the aliases of proposal Section 3 (`alias:line`).

Two owner items remain, and both are about part numbers: O4-1 confirms the supplier PNs of the three candidate MPNs that
R4 uses as drawn, and O4-2 is the BOM:178 correction for the next lock-in. Nothing else needs an owner answer before the
TEMPEST discussion. Vendor facts that are still open need no owner action and are listed separately.

## Open Items

### Item O4-1 - Supplier-PN confirmation for three candidate MPNs

**Context:**

- Entry 22 approved the 22 ohm TDO resistor "assuming it is a part already in existing BOMs and not a made-up assumed part
  number" (OIL:850), approved the 68 ohm TCK resistor if it is better (OIL:851; it is, slightly, proposal Section 13.2),
  and the M3-1 default (b) needs a QTS terminal without guide posts for carrier J2 and J3 (OIL:849; proposal Section 17).
- **None of the three parts is in any repo BOM.** Plainly: the approval assumed the 22 ohm part was, and it is not.
- They are not guessed numbers either. Each is built from a series the BOM already uses and the manufacturer's own value or
  ordering code. Stock, price and supplier PNs are unchecked (no web access). The owner confirms supplier PNs, as he did for
  `USB3076-30-A` (OIL:847).
- R4 uses all three as drawn, so the module and carrier are complete either way: each has a fallback.

**Facts:**

| Candidate | Where used | Basis | Fallback if not confirmed |
| --- | --- | --- | --- |
| `ERJ-2RKF22R0X`, 22 ohm 1% 0402 | Module TDO series resistor, fitted (proposal Section 13.1) | ERJ-2RK series in the BOM from 10 ohm (BOM:87, 175) through 33 ohm (BOM:174) and 75 ohm (BOM:141) to 10 kohm (BOM:80); value code, "Decimal point is expressed by R" (ERJD:280-285) | `ERA-2AKD220X` (the owner's part, OIL:853): 22 ohm is inside the ERA-2AKD range of 10 to 46.4 ohm (ERA:407); same 0402 footprint |
| `ERJ-2RKF68R0X`, 68 ohm 1% 0402 | Module TCK termination resistor, fitted (proposal Section 13.2) | As above | `ERJ-2RKF75R0X` (BOM:141), the R3 default: first step 2.47 V instead of 2.37 V, both clean; same footprint |
| `QTS-025-01-L-D-A-K-TR` | Carrier J2 and J3, without guide posts (proposal Section 17) | The BOM:248 part without the -GP option; ordering code QTSD:176-180; footprint `SAMTEC_QTS-025-01-L-D-A` already in the library (LIB) | `QTS-025-01-L-D-A-GP-K-TR` (BOM:248) on all four carrier connectors: then eight posts must line up within about 0.19 mm of each other, the tighter option (proposal Section 17.1) |

- The two resistor fallbacks fit the same 0402 pads, so the module layout does not change. The QTS fallback changes only
  the carrier J2 and J3 footprints, to the GP footprint.
- Mating a non-GP terminal with a GP socket is an inference from the drawings, which say "DIFFERENT AS SHOWN, OTHERWISE
  SAME AS FIG 1" for both halves (QTSD:315, QSSD:339). Confirm it with Samtec when ordering.
- Between the two 22 ohm parts, `ERJ-2RKF22R0X` is recommended: thick film, and the TDO net reaches a connector, where the
  thin-film ERA cautions on impact and pulse loads matter more than its tighter tolerance (ERA:66, 118, 800-804; proposal
  Section 13.1).

**Options:**

| Option | Parts | For | Against |
| --- | --- | --- | --- |
| (a) Confirm all three | As drawn in R4 | The recommended parts everywhere | Three new supplier PNs to check |
| (b) Confirm some | The confirmed ones as drawn; the fallback from the table for the rest | No new part where the owner cannot source one | Mixed series on the module if the ERA part is used |
| (c) Fallbacks only | `ERA-2AKD220X`, `ERJ-2RKF75R0X` (BOM:141), `QTS-025-01-L-D-A-GP-K-TR` (BOM:248) on all four | Only one part (the owner's ERA) outside the BOM | 75 ohm reflects slightly more; eight posts to line up on the carrier |

**Recommended default: (a).** If a supplier PN cannot be found for one part, the fallback in the table applies to that
part only, which is option (b), with no module layout change.

### Item O4-2 - BOM:178 (Cypher R50) correction at the next lock-in

**Context:**

- BOM:178 (Cypher R50) is described as 22 ohm 1% 0603, but its code `ERJ-3EKF2200V` reads 220 ohm by Panasonic's value code
  (ERJD:280-283). The owner asked whether `ERA-2AKD220X` would suffice (OIL:853). The full answer is proposal Section 24.1.
- Report only: no production file is changed in this discussion. This is a change candidate for the next lock-in.

**Facts:**

- 22 ohm is the intent: FR-REF-04 and DR-REF-04 (CDS:58, 92), the TTD_RETURN path (CDS:556, 593-594) and the repo
  end-of-chain damping value (JTI:437, 452, 477).
- The same code also appears at CDS:92, CDS:593, CDS:880 and in `src/Electronics/Library/LIBRARY_NOTES.md` line 183
  (footprint `RESC1608X55N`, 0603). They would change together.
- `ERA-2AKD220X` is electrically suitable (22 ohm, +/-0.5 %, +/-100 ppm/K, 0.063 W; ERA:54, 407) but is 0402 (ERA:604), so
  it is not a drop-in on the 0603 R50 footprint. It is thin film, with impact and pulse-load cautions (ERA:66, 118,
  800-804).
- `ERJ-3EKF22R0V` (candidate, not in BOM) is the like-for-like correction: the same 0603 ERJ-3EK series and "V" packaging
  as the present code and BOM:131-132, with "22R0" = 22.0 ohm (ERJD:284). The ERJ-3EK resistance range is not legible
  locally (ERJD:395-430), so 22 ohm availability is part of confirming it.
- R50 stays whatever the module does: it is the only damping on the rotor-stack TDO return, which has no resistor at its
  source (JTI:90-92; CDS:556). The module's own 22 ohm terminates a different net (proposal Section 13.1).

**Options:**

| Option | Part | For | Against |
| --- | --- | --- | --- |
| (a) Like-for-like correction | `ERJ-3EKF22R0V` (candidate) | Same 0603 footprint, series and thick-film construction; only the part code changes (BOM:178, CDS:92, 593, 880, LIBRARY_NOTES.md) | New supplier PN; 22 ohm availability in ERJ-3EK to confirm |
| (b) The owner's part | `ERA-2AKD220X` | The owner's choice; 22 ohm in range | 0402 footprint and DR-REF-04 change on the Cypher; thin film on a connector-fed net |
| (c) Leave as is | `ERJ-3EKF2200V` | No change | The fitted part reads 220 ohm, not the 22 ohm that FR-REF-04 and DR-REF-04 specify |

**Recommended default: (a), at the next lock-in.** Nothing changes until then.

## Open Vendor Facts (No Owner Action)

These are facts that are not in local sources. The design is arranged so that each one changes, at most, a fitted part, a
fabrication note or a Quartus setting. Sam closes the Intel facts when the Intel guides are reachable; the Samtec,
Panasonic and fabricator facts are confirmed at ordering.

| Vendor fact | How R4 covers it | Source |
| --- | --- | --- |
| JTAGEN active level and JTAG pin sharing | 10 kohm pull-up fitted, pull-down footprint not fitted; swapping the fit sets the other level (proposal Section 14.3) | DSM:824-826, 892 |
| Release of nSTATUS, CONF_DONE, DEV_CLRn, DEV_OE, CONFIG_SEL and CRC_ERROR to user I/O, and the Quartus settings | Configuration pins are not counted as user I/O and reach no connector; DEV_CLRn, DEV_OE and CRC_ERROR are on contacts either way (proposal Sections 14.2 and 14.4) | DSM:834-838, 896-897 |
| E144 package drawing: outline, pin-1 marker, land pattern, exposed-pad size | Drawings use an estimated outline; the KiCad footprint waits for the drawing | DSM:907, 920-922 |
| MSL, reflow, thermal resistance and ESD rating | Assembly notes only; no pinout effect | DSM:908 |
| VCCA filter value, tie topology and VCCA current | One filtered net: ferrite fitted with a parallel 0 ohm bypass position, so the owner can compare on one board (proposal Section 10.2) | DSM:899, 917-919 |
| Intel value for the configuration pull-ups | 10 kohm fitted (M3-4 closed); only the fitted value would change | DSM:844-846, 894 |
| Whether nSTATUS and CONF_DONE are open-drain | The pull-ups suit either case | DSM:806 |
| CONFIG_SEL function and level | 10 kohm pull-down fitted, pull-up footprint not fitted (proposal Section 14.3) | DSM:807 |
| MAX 10 TDO output impedance | 22 ohm series per XJTAG and the repo end-of-chain value (proposal Section 13.1) | Not in local sources |
| QTS guide-post diameter and fit in the QSS hole | Read as a 3.18 mm post in a 3.556 mm hole, about 0.19 mm float; with that figure the J1 and J4 posts keep J2 and J3 inside capture (proposal Section 17.1) | QTSD:295, QSSD:330 (figure text not fully legible) |
| Fabricator hole-position tolerance | Fabrication note asks for the tightest offered (proposal Section 17.2) | JLC:158 gives only the minimum drill |
| ERJ-3EK resistance range (22 ohm) | Part of Item O4-2 | ERJD:395-430 (not legible) |

## Decisions Applied Without a Question

These are applied in R4 because the owner's Entry 22 answers or the facts support them. They are listed so the owner can
object; no answer is needed.

| Decision | Where | Reason in one line |
| --- | --- | --- |
| Carrier J1 and J4 with guide posts (BOM:248), J2 and J3 without (candidate, Item O4-1); module QSS-GP on all four sockets | Proposal Section 17 | M3-1 (OIL:849): the owner's logic is verified. Two opposite GP connectors keep J2 and J3 within about 0.37 mm, inside the 0.43 mm capture; one GP connector alone allows about 0.80 mm at J4 |
| Tolerance mitigations: one CAD placement block, drilled -A peg holes with a fab note, same fab for both boards, bare-module jig for hand soldering, clamping-only screws, first-article seat check | Proposal Section 17.2; CR-13 (Section 20) | M3-1: the owner asked for the best mitigation; the contacts, not the posts, set the final tolerance |
| TDO 22 ohm series resistor within 2 mm of FPGA pin 20 on every module; the carrier adds no TDO series resistor | Proposal Section 13.1; CR-7 (Section 20) | M3-2 approved (OIL:850); source termination belongs at the driving pin (JTI:441-443; XJTAG, OIL:792-795) |
| TCK 68 ohm + 100 pF, both fitted | Proposal Section 13.2 | M3-3 approved if better (OIL:851): 15 % instead of 20 % reflection, first step 2.37 V with 0.67 V over VIH min, no DC current |
| Configuration pull-ups stay 10 kohm `ERJ-2RKF1002X` (BOM:80) | Proposal Section 14.2 | M3-4 agreed (OIL:852) |
| VCCA ferrite fitted; 0402 0 ohm bypass in parallel, not fitted; rework spacing; existing 3V3_ENIG and VCCA_FILT test pads either side | Proposal Section 10.2 | Owner OIL:854: test with the filter first, then without |
| Cypher R50 not redundant with the module TDO resistor | Proposal Section 13.1 | Different net: the rotor-stack TDO has no resistor at its source (JTI:90-92) |

The R3 decisions (open-questions-r3.md, Decisions Applied Without a Question) still hold, except the TCK termination row
(now 68 ohm, above) and the VCCA row (the 0 ohm is now a bypass, above).

## Not Asked Here

- **TEMPEST items T-1 to T-9:** deferred by the owner until the other items are finished (OIL:735); they are the next
  discussion. TEMPEST review pending (Quinn); the departures from Quinn's grouping are listed in proposal Section 22.
- **LED PoC items** from Entry 22 (R6-1 tantalum polymer, R6-2 micro-B part, OA-1 switch dimensions; OIL:846-848) and the
  PoC TCK topology are handled in LED PoC Round 7 (in preparation). The module rules for the PoC are CR-7 and CR-13
  (proposal Section 20).

## Answer Sheet

| Item | Recommended default | Owner answer |
| --- | --- | --- |
| O4-1 Supplier PNs for `ERJ-2RKF22R0X`, `ERJ-2RKF68R0X`, `QTS-025-01-L-D-A-K-TR` | (a) confirm all three; per-part fallback from the table if one cannot be sourced | |
| O4-2 BOM:178 (Cypher R50) correction at the next lock-in | (a) like-for-like `ERJ-3EKF22R0V` (candidate) | |
