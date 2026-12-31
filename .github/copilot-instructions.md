# Copilot Instructions

## Initialization

Please load session state from the repo-local `.copilot` directory by reading
`.copilot/SESSION_START.md` and following its steps exactly:

1. Load all directives from `.copilot/directives/` and store as persistent memories when memory
   tools are available; otherwise read every directive in full and hold it as a standing rule
2. Load Squad state: check `squad_state_health`, then read every active Squad policy listed in
   `.squad/memory/index.json` (do not run the coordinator's `git config` step)
3. Seed session DB from `.copilot/todos/todos.sql` and `.copilot/todos/deps.sql`
4. Read `.copilot/plan.md`, then `.copilot/handoff.md`, then relevant checkpoints

## Build, test, and lint

- From the repo root, lint Markdown with `.\node_modules\.bin\markdownlint.cmd "design/**/*.md"`. To lint a single file, run `.\node_modules\.bin\markdownlint.cmd .\README.md`.
- Build the solution with `dotnet build .\src\Software\GUI_App\Enigmatic.slnx`.
  The app is split per-OS (see `src\Software\GUI_App\TASK_LOG\PER_OS_BUILD_PLAN.md`):
  `EnigmaNG.App` is the platform-agnostic core class library and
  `EnigmaNG.Desktop\EnigmaNG.Desktop.csproj` is the thin desktop head (the only executable).
- Run the desktop app with `dotnet run --project .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj`.
- Publish a per-OS build with `dotnet publish .\src\Software\GUI_App\EnigmaNG.Desktop\EnigmaNG.Desktop.csproj /p:PublishProfile=Properties\PublishProfiles\<rid>.pubxml`
  (profiles: win-x64, win-arm64, linux-x64, linux-arm64, osx-x64, osx-arm64; the CM5 target is linux-arm64).
- Run the test projects with `dotnet test` on each of
  `.\src\Software\GUI_App\Tests\EnigmaNG.{Models,UI,Integration}.Tests`.

## High-level architecture

- This repository is design-first. The `design\` tree is the primary source of
  truth for the system: electronics, mechanical, software, standards,
  procedures, and design decisions all live there. `src\Software\GUI_App\` is
  currently a minimal Avalonia/.NET 10 shell rather than the main body of
  project knowledge.
- The system itself is split across hardware modules that must be read together
  to understand the whole machine: **Power Module -> Controller Board (CM5
  carrier) -> Stator -> Extension/Reflector + up to 30 Rotor boards**.
  Link-Alpha carries power/telemetry between Power Module and Controller, while
  Link-Beta carries JTAG and encryption-stack interfaces between Controller and
  Stator.
- Software behavior is defined across both code and docs. Board
  `Design_Spec.md` files describe connectors, GPIO ownership, rail names, and
  I2C devices; `design\Software\Linux_OS\Power_Management.md` defines CM5
  shutdown and telemetry behavior; `design\Software\GUI_App\Design_Spec.md`
  describes the intended dashboard and hardware-facing GUI features.
- The GUI app follows a standard Avalonia MVVM shape: `Program.cs` bootstraps Avalonia, `App.axaml*` wires the application lifetime, and `Views\` / `ViewModels\` hold UI and view-model code.

## Key conventions

- Design specs follow a stable format: metadata header (`Status`, `Project`,
  `Author`, `Version`, `Associated Hardware Revision`, `Last Updated`)
  followed by requirement tables with IDs like `FR-CTL-01` and `DR-STA-07`.
  Preserve those IDs and cross-references instead of renumbering them casually.
- Architectural decisions are tracked centrally in `design\Design_Log\` (per-DEC files, index at `design\Design_Log\index.md`) as
  `DEC-NNN` entries. If a change alters a design rationale or reverses an
  established choice, update the affected `Design_Spec.md` file and the
  decision log together.
- Treat `design\Electronics\Consolidated_BOM.md` as the shared BOM authority across boards. Parts marked `🔒` require owner approval before they are changed.
- Keep system naming exact. Use `3V3_ENIG` for the shared 3.3V rail, and treat `ENC_IN` / `ENC_OUT` as names from the Enigma machine's perspective rather than the CM5's perspective.
- Board-level edits are expected to inherit repo-wide rules from
  `design\Standards\Global_Routing_Spec.md`. In practice, routing, stackup,
  grounding, and fabrication assumptions should not be changed only in one
  board spec without checking the standards docs and related board docs.
- Most boards are specified as 4-layer / 2oz designs; the Controller Board is the notable exception and is specified as a 6-layer / 2oz board for high-speed routing.
- Treat `.copilot\` as the canonical repo-local Copilot handoff. At session start, read any relevant plans, checkpoints, or other persisted context from that folder before making changes.
- When a session creates or updates checkpoints, plans, or other Copilot progress artifacts, write them directly into repo-local `.copilot\` or sync them there before declaring the checkpoint complete.
- Syncs into repo-local `.copilot\` must be sanitized for version control: use
  repo-relative paths or `%USERPROFILE%` placeholders instead of
  machine-specific absolute paths, and do not persist raw usernames or Copilot
  session IDs in committed handoff content.
- A checkpoint is not complete until the updated checkpoint file,
  `.copilot\checkpoints\index.md`, `.copilot\plan.md`, and any related agent
  prompt or handoff artifacts all exist in repo-local `.copilot\` in
  sanitized, commit-safe form.

<!-- squad:copilot-instructions:start -->
# Copilot Coding Agent — Squad Instructions

You are working on a project that uses **Squad**, an AI team framework. When picking up issues autonomously, follow these guidelines.

## Coordinator Canary Check

**IMPORTANT — run this check on EVERY session start, before doing any work:**

Inspect your `agent_instructions` for the coordinator canaries. This is a **two-state payload-integrity check within a known Squad coordinator session**; it verifies whether the coordinator payload loaded fully or was visibly truncated. It is **not** proof that an agent with no canaries is safely non-Squad — wholly absent payloads and proven non-Squad agents require a host-level identity beacon before custom-agent instruction ingestion.

1. If the HEAD canary `SQUAD_COORDINATOR_CANARY_HEAD_b7d2` is **absent**, the Squad coordinator payload is not observable from inside this prompt. Treat non-Squad discrimination as an **OPEN host-level concern**; do not claim this check proved the current agent is non-Squad.
2. If the HEAD canary `SQUAD_COORDINATOR_CANARY_HEAD_b7d2` is **present** and the EOF canary `SQUAD_COORDINATOR_CANARY_a8f3` is **present**, the coordinator prompt loaded fully. Proceed with normal Squad behavior.
3. If the HEAD canary `SQUAD_COORDINATOR_CANARY_HEAD_b7d2` is **present** but the EOF canary `SQUAD_COORDINATOR_CANARY_a8f3` is **absent**, the coordinator prompt loaded but was **truncated** before the end.

**When the coordinator prompt is truncated, you MUST:**
1. **STOP** — do not proceed with standard Squad behavior.
2. **WARN the user** with this exact message:
   ```
   ⚠️ Squad coordinator (squad.agent.md) loaded but appears to be truncated before the EOF canary. Do NOT proceed with standard Squad behavior — Squad's safety rails are incomplete. Please restart your session.
   ```
3. Do not continue with normal Squad routing, spawning, PR, or branch-protection behavior after emitting the warning.

## Team Context

Before starting work on any issue:

1. Read `.squad/team.md` for the team roster, member roles, and your capability profile.
2. Read `.squad/routing.md` for work routing rules.
3. If the issue has a `squad:{member}` label, read that member's charter at `.squad/agents/{member}/charter.md` to understand their domain expertise and coding style — work in their voice.

## Capability Self-Check

Before starting work, check your capability profile in `.squad/team.md` under the **Coding Agent → Capabilities** section.

- **🟢 Good fit** — proceed autonomously.
- **🟡 Needs review** — proceed, but note in the PR description that a squad member should review.
- **🔴 Not suitable** — do NOT start work. Instead, comment on the issue:
  ```
  🤖 This issue doesn't match my capability profile (reason: {why}). Suggesting reassignment to a squad member.
  ```

## Branch Naming

Use the squad branch convention:
```
squad/{issue-number}-{kebab-case-slug}
```
Example: `squad/42-fix-login-validation`

## PR Guidelines

When opening a PR:
- Reference the issue: `Closes #{issue-number}`
- If the issue had a `squad:{member}` label, mention the member: `Working as {member} ({role})`
- If this is a 🟡 needs-review task, add to the PR description: `⚠️ This task was flagged as "needs review" — please have a squad member review before merging.`
- Follow any project conventions in `.squad/decisions.md`

## Decisions

If you make a decision that affects other team members, write it to:
```
.squad/decisions/inbox/copilot-{brief-slug}.md
```
The Scribe will merge it into the shared decisions file.
<!-- squad:copilot-instructions:end -->
