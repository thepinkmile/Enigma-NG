# DEC-110 - Keyboard LED PoC Board Input-Protection Chain Rejected

|Field|Value|
|:---|:---|
|**Decision ID**|DEC-110|
|**Status**|Decided|
|**Date**|2026-12-21|
|**Author**|Izzyonstage & GitHub Copilot|
|**Amends**|-|
|**Related**|-|

## Context

The Keyboard LED PoC (`.copilot/discussions/keyboard-led-poc-discussion/`) carries a five-capacitor
5 V entry star fed from hand-fitted banana jacks. The readiness package had inherited an
input-protection candidate chain from the production design record - an LM74700-class ideal-diode
stage with an external N-FET, a resettable PTC, and an SMBJ-class TVS - listed as SRC-15 candidates
under the OPT-PROTECT option. The owner challenged the need for any of it on a PoC test board: the
board is powered from current-limited lab supplies during all testing, and the protection chain was
never required by the input-star measurements the PoC exists to take.

Evaluation findings (Morgan, 2026-12-21):

1. **Overcurrent:** the chosen 2.0 A bench-supply current limit acts first and below every board
   fault concern; the PTC adds nothing during PoC testing.
2. **Overvoltage:** a lab supply cannot exceed its own setting; the SMBJ-class TVS never conducts
   at 5 V and clamps far above the TPS757 6 V absolute maximum, so it was never voltage protection
   for the 5 V domain in the first place.
3. **Reverse polarity:** the only non-redundant function, and the residual risk accepted by this
   decision (see below).
4. **Measurement purity:** the PTC plus ideal-diode FET would sit ~60 milliohm between the jacks
   and the star, slightly confounding the startup/ripple/load-step measurements the PoC exists to
   log.

## Decision

**The input-protection chain is REJECTED for the Keyboard LED PoC board. No protection components
(ideal-diode controller, external N-FET, PTC, or TVS) are populated on this board. This is not a
missing or deferred item - do not add them.**

Inputs to the star are: banana jacks -> `5V_PROTECTED` node (direct; the net name is legacy and
carries no protection circuit) -> entry star. Bench-side protections that remain:

- Lab-supply current limit of 2.0 A at the 5.0 V setting (first power-up 0.5 A), the sole
  overcurrent defence.
- Colour-coded red-positive / black-negative leads.
- A mandatory DMM polarity check across the jacks before first power-up (bench test plan PST-01).

**Scope:** this decision applies to the PoC board only. If a future production board wants input
protection, that is a fresh decision at production fold-in time; nothing is pre-defined or carried
forward by this entry.

## Rationale

- Colour-coded leads prevent miswiring at the point of connection; three test boards are expected
  due to MOQ, so breaking one board is an acceptable loss.
- The current-limited lab supply is the protection during all PoC testing; the chain's other
  functions are redundant or non-functional at 5 V (see Context).
- The extra component cost and board complexity buy zero benefit on a bench-only board.
- Removing the chain eliminates the ~60 milliohm series confound between the jacks and the entry
  star, keeping the startup/ripple/load-step measurements clean.

## Impact

- Residual risk accepted: reverse polarity is unprotected on the PoC board, mitigated by the
  colour discipline, the mandatory PST-01 polarity check, and the 3-board quantity.
- PoC readiness package updated (2026-12-21): R9 Section 5.6.4 records the rejection; OPT-PROTECT
  and the SRC-15 register row are marked REJECTED; the `5V_PROTECTED` net label is documented as
  legacy. The bench test plan (PST-01/PST-02) reflects the sole-protection setup.
- No production design files are changed by this decision.
