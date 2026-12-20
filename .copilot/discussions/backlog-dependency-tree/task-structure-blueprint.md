# Task Structure Blueprint (owner direction, 2026-12-20)

> Input for the planned full task/dependency review and GitHub Issues migration. Captured
> verbatim-in-substance from the owner; not yet implemented in the todo list.

## Confirmed structural facts (2026-12-20)

- `encoder-module-poc-board` is a DISTINCT parent task.
- `encoder-module-pin-agnostic-redesign-review` is its SUB-TASK, currently in progress.
- RELATED (non-blocking) link: `encoder-module-pin-agnostic-redesign-review` <->
  `poc-board-design` (both design/create PoC boards).
- If the encoder design works as expected in the PoC, it becomes the official final v1 encoder
  module board.
- Parent-task rule: a task is only complete when all of its sub-tasks are complete.

## Envisioned full structure (for the detailed review + GitHub Issues)

All boards are children of a main `Enigma-NG Device` task containing a top-level `design`
sub-task (in progress), with per-board sub-tasks linked to their top-level tasks.

Per-board stage sub-tasks (same pattern for each board):

| Stage | Description |
| :--- | :--- |
| `electronics-design` | Already in progress for all boards |
| `electronics-design-review` | Owner review plus a deep consistency review by AI model |
| `schematics-capture` | Circuit creation and PCB layout in KiCAD |
| `poc-board-manufacture` | Initial small quantity with testing breakoff tabs; proves features and provides evidence |
| `poc-review` | Submitting PoC evidence; may mark previous stages back to in-progress if changes are needed |
| `mechanical-design` | Enclosures and assembly documentation |
| `mechanical-poc` | 3D-printed versions for basic testing |
| `mechanical-manufacturing` | Outsourced manufacturing of real parts |

Top-level `design` sub-tasks (device level):

| Sub-task | Description |
| :--- | :--- |
| `main-enclosure-review` | Review of all components for missing mechanical components |
| `assembly-review` | Full device assembly review; assembly documentation calling out per-board/component assembly documents |
| `Firmware-alpha` | Initial firmware images per component, using CM5 for testing |
| `software-alpha` | Initial full application to configure and use the device |
| `os-system-build` | Yocto-based system image build with firmware and software app deployed |
| `updates-system` | Implementation of the system updates process |
| `secure-boot` | Implementation and testing of secure boot for OS and applications |
| `prototype-testing` | Full system testing/validation; may include EMC, environmental, TEMPEST performed externally |
| `final-review` | Final full system review and updates based on testing results |
| `acceptance-testing` | Factory-Acceptance-Testing and System-Acceptance-Testing as official final accreditation before CE marking |
| `certifications` | Security, TEMPEST, CE and UKCA certifications |
| `final-manufacture` | Final manufacture |
| `finalise-v1-release` | Finalise final v1 release |

## Pending owner decision (recorded, NOT applied — 2026-12-20)

- ~~`cpld-production-replacement` relates to `encoder-module-poc-board`.~~ APPLIED 2026-12-20:
  `cpld-production-replacement` now depends on `encoder-module-poc-board` (the encoder module uses
  the MAX 10 FPGA, the replacement candidate under consideration).
- ~~`interim-electronics-review-1` should be a blocker for `review-pass-11`.~~ APPLIED 2026-12-20,
  then superseded by the cycle resolution below.
- **Cycle resolution (owner direction 2026-12-20):** the dependency direction between IER-1 and
  consolidation had been inverted. Corrected chain: `interim-electronics-review-1` ->
  `consolidate-design-spec-content` -> `merge-final-review` ->
  `post-merge-final-design-bom-sweep` -> `deep-design-review-process` ->
  `interim-electronics-review-2`, which then leads into the mechanical design sub-tasks per
  component (at that point electronics design is done and PCB layouts are ready for prototype
  manufacture). Applied to session DB, `index.md` and `deps.sql`; verified acyclic.
- ~~Review-process consolidation.~~ APPLIED 2026-12-20: `review-pass-11` + `review-pass-12` +
  `review-clean-passes-gate` replaced by the single `deep-design-review-process` task (pending,
  gated on IER-1; recurring review-fix-review until two consecutive clean full runs). Detail files
  archived to `.recycle-bin/merged-tasks-20261220/`; `consolidate-design-spec-content` gate
  re-pointed to the new task. Historical passes 7-10 remain as done todos.
- ~~`design-docs-current-only-sweep` should be placed with a requirements-definitions review
  task.~~ APPLIED 2026-12-20 (owner accepted): `requirements-definition-review` created (pending)
  and both it and `design-docs-current-only-sweep` now depend on `merge-consistency-review`.
  Investigation record: no standalone requirements-review task existed; substance was split
  between `todo-clean-up-requirement-details` (FR/DR table hygiene) and the deep review cycle
  (FR/DR coverage checks), with `consolidate-design-spec-content` covering redundancy only.

## Follow-on (owner-stated)

Once the current local backlog/tree is settled: review the full task and dependency list in
ecruciating detail and create GitHub Issues with relevant tags, feature groupings and links so
work can be monitored properly within the repository.