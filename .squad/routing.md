# Work Routing

How to decide who handles what.

## Routing Table

| Work Type | Route To | Examples |
| --- | --- | --- |
| Cross-domain architecture, interfaces, traceability | Alex | System architecture, contracts, integration planning |
| Detailed electronics, PCB manufacturing, EMC/TEMPEST/SI | Morgan | Circuit design, stackups, manufacturing review |
| Approved electronics implementation | Sam | KiCad schematic/layout from approved specifications |
| Enclosures, wiring looms, assembly, aesthetics | Riley | Enclosure, harness routing, assembly |
| Hardware verification and validation | Casey | Board/system test plans and acceptance evidence |
| GUI and Raspberry Pi OS application services | Jamie | Avalonia GUI and CM5 application services |
| Linux drivers, OS images, software architecture/docs | Jordan | Drivers, Raspberry Pi OS integration, architecture |
| Programmable-logic firmware | Taylor | VHDL, Quartus Prime, simulation |
| Product and communications security | Quinn | Threat modeling, secure updates, defensive review |
| Software quality and Factory Acceptance Testing | Avery | Automated tests, manual tests, FAT |
| UI/UX usability, layout best practices, flow reviews, usability tests | Rowan | Usability audits, wireframe fidelity, interaction design, end-user devil's advocate |

Preset installation adds concrete routes for the configured team. Add or edit rows
here only when their agent names also exist in the casting registry.

## Issue Routing

| Label | Action | Who |
| --- | --- | --- |
| `auto-squad` | Eligible for backlog; triage and assign `squad:{member}` label | Alex |
| `squad:{name}` | Pick up issue and complete the work | Named member |

### How Issue Assignment Works

1. Only issues tagged `auto-squad` enter this team's issue backlog. **Alex** triages them —
   analyzing content, assigning the right `squad:{member}` label, and
   commenting with triage notes.
2. When a `squad:{member}` label is applied, that member picks up the issue in their next session.
3. Members can reassign by removing their label and adding another member's label.
4. The `auto-squad` label is the source filter; `squad:{member}` labels track assignment after triage.

## Rules

1. **One accountable owner by default.** Route each task to the specialist whose domain is primary.
2. **Bounded collaboration only.** Add a reviewer or contributor for an explicit, necessary subtask; fan out only for independently deliverable outcomes.
3. **No speculative downstream work.** Do not start testing, implementation, or documentation tasks before their inputs are ready unless explicitly requested.
4. **Quick facts → coordinator answers directly.** Don't spawn an agent for a simple factual question.
5. **"Team, ..." → select one accountable owner.** Split only independent outcomes with distinct owners; otherwise the owner may request bounded input.
6. **Scribe runs only when accepted durable decisions need merging.** Scribe does not routinely run after every substantial task.
7. **Issue-labeled work** — when a `squad:{member}` label is applied to an issue, route to that member. Alex handles all `auto-squad` issue triage.
