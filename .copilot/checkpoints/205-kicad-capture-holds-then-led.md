# Checkpoint 205 - Resolve two KiCad capture holds, then review the status LED

**Recorded:** 2026-12-07  
**State:** Paused at the owner's request. This checkpoint records the new inputs; neither
download was inspected or imported, no connector model was changed, and no LED was selected.

## Resume in this order

1. **Resolve `3034TR` and `7499111121A` in the private KiCad 10 library.** The owner has
   downloaded a symbol, footprint and 3D model for each. Start with those packages, not a new
   sourcing request. Read `src\Electronics\Library\LIBRARY_NOTES.md` under "Capture holds and
   owner choices" and `.copilot\directives\nonary.md` before editing.

   | Part | What to verify against the new vendor data |
   | --- | --- |
   | `3034TR` | The symbol and legacy footprint use terminals 1/2/3; the modern footprint repeats 1 and has no 3. Establish which physical contact each numbered pad represents before changing either format. |
   | `7499111121A` | The symbol and local datasheet show contacts 1-14, including LED pins 11-14. The installed footprint has 1-10 and 17/18, with unplated holes at the LED positions. Check the new footprint's contacts, plated pads and orientation against the vendor drawing. |

   Verify each corrected pair in modern and legacy formats, check the selected 3D model and
   update `LIBRARY_NOTES.md`. Close a hold only on verified terminal-to-pad correspondence;
   a clean file-load check alone is not enough. Keep this licensed library out of Git. If it
   is missing, ask the owner to restore it from their private backup only.
2. **Then review the owner's LED candidate**, if supplied. The owner is sourcing it independently;
   if it is not ready, leave the review pending. Use
   `.copilot\discussions\max10-encoder-module-discussion\part-requirements-r5.md` section 2:
   top-view, two-terminal inverse-parallel bicolour LED, both colours visible at 0.2-1 mA
   (about 0.59 mA nominal with 2.2 kohm). Check both dies' forward voltages and the package
   polarity marking. This is the module status LED, not the keyboard RGB LED.

## Settled context

- **Samtec QTS/QSS `-K`:** the owner confirms the suffix denotes a polyimide pick-and-place
  dot, not a functional connector difference. This is not a capture hold or an outstanding
  owner decision. Leave existing footprint/model selections alone.
- The previous KiCad 10 audit loaded 156 symbols and 133 footprints in each format; the
  validation rerun reported no file changes. The new MAX 10 `10M04SCE144I7G` symbol matched
  all 145 footprint pad identifiers, including exposed pad 145 (GND). The two holds above
  are about physical pin mapping, not KiCad file compatibility.
- The 10 MHz `SIT1602AI-22-33E-10.000000D` oscillator passed sourcing review; the exact
  supplier details are recorded in section 1.9 of the same requirements file.
- Production fold-in waits until the PoC has been designed, manufactured and tested.
  No production edit, schematic capture, layout or merge is part of this checkpoint.
