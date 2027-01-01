# Rowan follow-up — bandit-reel evaluation + Settings proposals (2027-01-01, read-only)

## 1. Bandit-reel centred-selection ("rotating list") evaluation

Owner's idea: selection window fixed at the vertical middle; on selection change the list
scrolls/rotates so the chosen row lands centre — reel-like.

**Interaction model — two variants, only one sane:**
- *Click-to-centre* (recommended): clicking a row selects it, then the list eases so that row
  centres. Selection follows the click; centre-rotation is the confirmation flourish.
- *Momentum-centre* (REJECT): selection snapping to whatever row passes the middle band during
  scroll — disorienting, makes precise selection nearly impossible, unusable for dense lists.

**Fit with rotor language:** excellent — the behavioural completion of the ambient rotor look.
Keep orthogonal: ambient chrome = look; centre-on-select = behaviour.

**Accessibility:** fine if (a) selection never forced by scroll, (b) ease ≤200ms and suppressed
under reduce-motion, (c) keyboard ScrollIntoView semantics still centre with the same easing.
Screen readers unaffected (presentation only).

**CM5 perf:** one-shot animated ScrollToOffset/TranslateTransform ease — cheap on software GL if
implemented as a scroll offset animation, not per-row transforms. No idle cost. Headless tests
unaffected (deterministic, skipped under reduce-motion via RotorMotion.Enabled gate).

**Risk:** motion noise if applied everywhere — scope to short navigation-class lists (menu, entity
drawers, Settings list); OFF for dense/utility lists (citations, plugin list, socket grids).

**Recommendation (approve-blank):**
> Adopt click-to-centre as an opt-in-per-list behaviour: ON by default for navigation-class
> RotorLists (menu, entity drawers, Settings list), OFF in Dense mode; momentum-follows-scroll
> variant REJECTED; all centring eased ≤200ms and suppressed under reduce-motion/headless.

Defer only the literal reel reading (rows rotating around a curved surface) — rendering stunt with
real CM5 cost, no usability gain; the offset-ease sells the metaphor at near-zero cost.

## 2. Settings entries — prioritised proposals

All per-user (%LOCALAPPDATA%\Enigmatic\ JSON store); app-settings.json stays deployment-owned.

1. **Text-scale presets (75/100/125/150% + fine slider)** — supersedes raw font size; shell already
   has text-scale plumbing; 150% is the accessibility stress point.
2. **Reduce motion (on/off/auto)** — gates rotor-step easing/centring/animations anyway (also
   headless); first-class switch.
3. **Reset layout to defaults** — essential escape hatch once docking is user-arrangeable.
4. **Demo/kiosk mode toggle (password-gated)** — first-class mode for CM5 deployment.
5. **Dark/light theme toggle (CONDITIONAL)** — owner floated it; BLOCKED by R2 theme-convergence;
   blueprint now, implement after; default = current camo theme.
6. **Sound on/off + volume (when Taylor's sound work lands)** — pair setting with feature.
7. Status-bar diagnostics verbosity — defer unless requested.

Suggested initial shipped set: **1–4 now; 5–6 designed-now/implemented-later.**