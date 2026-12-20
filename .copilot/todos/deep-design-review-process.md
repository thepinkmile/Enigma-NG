# Deep Design Review Process

**ID:** deep-design-review-process
**Status:** pending
**Category:** Process / Review
**Source:** Owner direction 2026-12-20 (backlog tree review)
**Blocked by:** post-merge-final-design-bom-sweep

---

## Description

Single recurring deep full-design review process, tracked as one execution: a review-fix-review
recursion until everything is fully defined, requiring TWO consecutive clean full runs before
moving on. Replaces the numbered `review-pass-11` / `review-pass-12` / `review-clean-passes-gate`
todos (consolidated 2026-12-20; detail files archived to
`.recycle-bin/merged-tasks-20261220/`). The pass numbering existed only because pass 10 predated
the side-design-discussion merge; the process itself is recurring, not numbered.

## Notes

- Review cycle rules per `.copilot/directives/quinary.md` (read-only review agents, GRS-first,
  two consecutive clean passes, fix agent between passes).
- Chain position (owner direction 2026-12-20, cycle resolution): `interim-electronics-review-1`
  -> `consolidate-design-spec-content` -> `merge-final-review` ->
  `post-merge-final-design-bom-sweep` -> `deep-design-review-process` ->
  `interim-electronics-review-2`, which then leads into the mechanical design sub-tasks per
  component (electronics design done, PCB layouts ready for prototype manufacture).
- Historical passes 7-10 remain as done todos; pass 11+ are this process.
- `rerun-deep-reviews` (final pre-V1 cycle, gated on prototype manufacture) is a SEPARATE later
  task and is unaffected.