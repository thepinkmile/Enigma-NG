# Checkpoint 203 - Encoder_Module R4 and PoC r7 accepted; owner Entries 23-24 noted

**Recorded:** 2026-12-01T19:10:00+00:00
**State:** Paused for shutdown. Module Round 4 and PoC Round 7 are accepted proposals. The owner's
latest replies (Entries 23 and 24) are logged but deliberately **not yet applied** (owner: "note
this response only, do not act on it"). Nothing is approved for capture, layout or production.

## Resume here

Follow `.copilot\SESSION_START.md`, then read this checkpoint, the current sections of
`.copilot\plan.md` and `.copilot\handoff.md`, and these discussion files (the owner has explicitly
authorised both discussion folders and the local MAX10 reference folder):

- `.copilot\discussions\keyboard-led-poc-discussion\README.md`, `owner-input-log.md` (Entries
  15-24; later entries control earlier ones), `poc-capture-readiness-r7.md`, `clarifications-r7.md`
- `.copilot\discussions\max10-encoder-module-discussion\README.md`,
  `module-pinout-proposal-r4.md`, `open-questions-r4.md`, `module-pinout-r4.drawio` (pages 1-4),
  `tempest-readiness-r1.md`
- `.copilot\discussions\max-10-fpga-details\10M04SCE144I7G-datasheet.md` (local MAX10 datasheet)

Start with the queued work under "Next actions" below; it comes from Entries 23 and 24.

## Completed since checkpoint 202

- **Owner input:** Entries 15-24 logged in `owner-input-log.md`. Highlights: Round 3 floorplan
  accepted; the role-agnostic MAX10 Encoder_Module (`10M04SCE144I7G`, E144, passives only, Samtec
  Q Strip) added and tracked in its own discussion; two identical modules on the PoC (USM stand-in
  and shared HID); `ENC_ACTIVE_N` is firmware-defined (a plain trace between module user I/O);
  12+ bare lens LEDs driven from a 6 x 3 code header; through-hole 6-bit bar displays; 3 ID straps;
  pull-select headers on every routed module user I/O (the PoC tests the "no external pulls" rule);
  Micro-B programmer port `USB3076-30-A` approved with supplier numbers; no wet electrolytic
  capacitors (a KEMET KO-CAP polymer tantalum is acceptable); FPGA-up module mounting; the PoC is
  not bound by the GRS, DR or DEC rules; Squad gives facts and recommendations rather than asking.
- **PoC (Morgan):** Rounds 4-7 of the capture-readiness package and clarifications. r7 is current.
- **Encoder_Module (Morgan):** pinout proposals R1-R4 with draw.io drawings (4 pages each, page 4
  panel A = page 1 with pin 1 top-left, panel B = turned 90 deg clockwise with pin 1 top-right).
  R4 is current: 4 x 50-contact Q Strip; guide posts on carrier J1/J4 only (owner logic verified,
  ranked tolerance mitigations in Section 17.2); JTAG with TCK 68 ohm + 100 pF end termination and
  10 kohm pull-down, TMS/TDI 10 kohm pull-ups, TDO 10 kohm pull-up plus a 22 ohm series resistor
  within 2 mm of FPGA pin 20 on every module; nCONFIG/nSTATUS/CONF_DONE pulled up and not exposed;
  VCCA ferrite fitted with a parallel 0402 0 ohm bypass (not fitted) and rework spacing.
- **Quinn:** informational TEMPEST-readiness briefing `tempest-readiness-r1.md` (Entry 18);
  items T-1 to T-9 deferred until the non-TEMPEST items are closed.
- **Sam:** gap-filled the local MAX10 datasheet (M-17; Intel PDF routes returned HTTP 403, remaining
  gaps listed in its Section 8).
- **This session's close:** module R4 and PoC r7 verified and accepted (cycle 1); both discussion
  READMEs updated for R4/r7 (Entries 20-22 added to the PoC decision log); Entries 23 and 24 logged.
  All touched files pass markdownlint, ASCII-only, LF.

## Owner input not yet applied (Entries 23-24)

- **Bulk-cap star (Entry 24, correction):** all bulk capacitors the same value; **only the centre
  capacitor of the star is the tantalum** (KEMET KO-CAP polymer). The owner stated this before
  (Entry 17 item 4, Entry 19 #4). PoC r7 got it wrong: OPT-STORE is a 5 x 10 uF X7R 1206 star with
  no tantalum, plus a separate hot-plug damping leg OPT-STORE-DAMP (position A 8 x 47 uF 2220
  behind 0.12 ohm; position B the KO-CAP behind its own series R). The coordinator should have
  caught this at acceptance.
- **Part-size rule (Entry 24):** smallest fit-for-purpose part; larger parts **only** where the
  owner will change them by hand. There is no board yet, so "rework" is not a reason to upsize.
- **`ERJ-2RKF22R0X` (0402, module TDO 22 ohm):** owner supplier numbers DigiKey `P22.0LCT-ND`,
  Mouser `667-ERJ-2RKF22R0X`, JLCPCB `C413049`. The TDO resistor is confirmed on the module. The
  Entry 23 Squad suggestion to use a 0603 part there is withdrawn.
- **M3-3 (TCK 68 ohm):** owner happy.
- **README sourcing table (Entry 23):** add a table to the README with full requirements of every
  other part the owner must source; the owner researches and reports back.
- **Close-out notes (Entry 23):** keep the Power_Module C23 role conflict for the PoC fold-in
  (`design\Electronics\Power_Module\Design_Spec.md` line 72 calls C23 the TPS75733 LDO stability
  capacitor; lines 327, 468 and 783 call it the 1 uF MIC1555 timing capacitor). Also note
  `Consolidated_BOM.md` line 175 labels an ERJ (thick-film) part "Thin-Film".
- **BOM line 178 (CYP R50):** description says 22 ohm, but MPN `ERJ-3EKF2200V` and its DigiKey
  `P220HCT-ND` / Mouser numbers are the 220 ohm part (0603). Correct at the next lock-in. Under the
  Entry 24 size rule, the replacement may be the same 0402 `ERJ-2RKF22R0X` (owner supplier numbers
  above) if R50 is not hand-changed, which needs a Cypher-Input footprint change; Round 4's
  like-for-like 0603 suggestion was `ERJ-3EKF22R0V`. Confirm at lock-in.

## Next actions

1. Dispatch Morgan (PoC) for Round 8: rework OPT-STORE to equal-value capacitors with the KO-CAP at
   the star centre; remove OPT-STORE-DAMP (positions A and B, `STORE_DAMP_A/B`, `TP-P-DAMP-A/B`)
   everywhere in the package; re-check the banana hot-plug peak against the 6 V input limit of
   `TPS75733KTTRG3` for that arrangement and report facts with a recommendation. Apply the size
   rule.
2. Dispatch Morgan (module) to record the `ERJ-2RKF22R0X` supplier numbers and close that part of
   O4-1; apply the size rule.
3. Add the sourcing-requirements table to the README (owner's request): every part not in the BOM
   or without supplier numbers, with value, tolerance, package, ratings and the constraints that
   matter. Known: `ERJ-2RKF68R0X` (68 ohm 0402, TCK), `QTS-025-01-L-D-A-K-TR` (carrier J2/J3,
   non-guide-post), the KO-CAP polymer tantalum for the star centre (value equal to the other star
   capacitors, voltage rating with derating), plus anything else r7/R4 list as candidates.
4. Add the C23 conflict and the BOM:175 label to the PoC README close-out changeset.
5. Owner action OA-1: caliper check of the MX switch (owner planned it for 2026-12-02) against
   `clarifications-r7.md` Section 2.
6. Then the TEMPEST discussion (T-1 to T-9).

## Rules carried forward

- Everything is a proposal. No production design, BOM, DEC or todo edits, no new RefDes/MPN/BOM
  rows, and no commits until the owner says "Let's lock this in" or "Save state".
- Give the owner facts, options and a recommended default; list only genuinely open items, each
  with full context (say exactly what a "position" or item is). Do not treat GRS/DR/DEC as binding
  on the PoC.
- Verify every sub-agent deliverable against the owner's own stated patterns before accepting.
- Component data: local markdown, then local PDF, then ask the owner; no web (the M-17 datasheet
  task was the one authorised exception). Murata is banned. ASCII-only discussion files.
- Lint from the repo root: `.\node_modules\.bin\markdownlint.cmd <file>`.

## State

Canonical todo totals unchanged: 161 todos / 216 dependencies; 41 pending, 3 in progress, 113
done, 4 blocked. `cypher-input-led-independent-rgb-pwm-review` remains in progress.

Git: nothing committed and no commit authorised. The changeset (checkpoints 200-203, plan,
handoff, the three discussion folders, todo files and Squad memory files) is currently staged in
the git index; Squad did not stage it.

Highest checkpoint is 203; next is 204.
