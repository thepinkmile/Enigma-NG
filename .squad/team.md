# Squad Team

> Enigma-NG

## Coordinator

| Name   | Role        | Notes                                                  |
| ------ | ----------- | ------------------------------------------------------ |
| Squad  | Coordinator | Routes work, enforces handoffs and reviewer gates.     |

## Members

| Name                         | Role                                  | Charter                                                 | Status |
| ---------------------------- | ------------------------------------- | ------------------------------------------------------- | ------ |
| Alex   | Systems Integration Engineer / Lead | `.squad/agents/systems-integration-engineer/charter.md` | Active |
| Sam    | Junior Electronics Engineer         | `.squad/agents/junior-electronics-engineer/charter.md`  | Active |
| Morgan | Senior Electronics Engineer         | `.squad/agents/senior-electronics-engineer/charter.md`  | Active |
| Riley  | Mechanical Engineer                 | `.squad/agents/mechanical-engineer/charter.md`          | Active |
| Casey  | Hardware Tester                     | `.squad/agents/hardware-tester/charter.md`              | Active |
| Jamie  | Junior Software Engineer            | `.squad/agents/junior-software-engineer/charter.md`     | Active |
| Jordan | Senior Software Engineer            | `.squad/agents/senior-software-engineer/charter.md`     | Active |
| Taylor | Firmware Engineer                   | `.squad/agents/firmware-engineer/charter.md`            | Active |
| Quinn  | Security Officer                    | `.squad/agents/security-officer/charter.md`             | Active |
| Avery  | Software Tester                     | `.squad/agents/software-tester/charter.md`              | Active |
| Rowan  | UI/UX Designer                      | `.squad/agents/ui-ux-designer/charter.md`               | Active |
| Scribe                       | Decision Merger                       | `.squad/agents/scribe/charter.md`                       | Active |
| Ralph                        | Work Monitor                          | `.squad/agents/ralph/charter.md`                        | Active |
| Rai                          | RAI Reviewer                          | `.squad/agents/Rai/charter.md`                          | Active |
| Fact Checker                 | Devil's Advocate & Verification Agent | `.squad/agents/fact-checker/charter.md`                 | Active |

## Coding Agent

<!-- copilot-auto-assign: true -->

| Name      | Role          | Charter | Status          |
| --------- | ------------- | ------- | --------------- |
| @copilot  | Coding Agent  | —       | 🤖 Coding Agent |

### Capabilities

**🟢 Good fit — auto-route when enabled:**

- Bug fixes with clear reproduction steps
- Test coverage (adding missing tests, fixing flaky tests)
- Lint/format fixes and code style cleanup
- Dependency updates and version bumps
- Small isolated features with clear specs
- Boilerplate/scaffolding generation
- Documentation fixes and README updates

**🟡 Needs review — route to @copilot but flag for squad member PR review:**

- Medium features with clear specs and acceptance criteria
- Refactoring with existing test coverage
- API endpoint additions following established patterns
- Migration scripts with well-defined schemas

**🔴 Not suitable — route to squad member instead:**

- Architecture decisions and system design
- Multi-system integration requiring coordination
- Ambiguous requirements needing clarification
- Security-critical changes (auth, encryption, access control)
- Performance-critical paths requiring benchmarking
- Changes requiring cross-team discussion

## Project Context

- **Project:** Enigma-NG
- **Created:** 2026-11-04
- **Requester:** Izzy
- **Product owner:** Izzy (Product Manager and primary stakeholder; has final decision authority).
- **Description:** A modular, museum-grade electronic recreation of the Enigma machine. It combines a
  configurable rotor mini-stack, Cypher backplane and HID/plugboard boards, a CM5-based Controller,
  a multi-input Power Module, an Encoder Module, a User Settings Module, embedded software, and a
  cross-platform GUI.
- **Technology:** KiCad 10; VHDL and Quartus Prime; Raspberry Pi OS/Linux on CM5; .NET/Avalonia GUI;
  custom electronics, enclosure, and wiring-loom design.
- **Current focus:** Hardware design and implementation from approved board specifications, with
  coordinated mechanical, firmware, software, security, and verification work.
- **Documentation rule:** Top-level architecture stays high-level; implementation and component
  details belong in board-specific design documents, except where cross-board addresses,
  connector allocations, or interface contracts must be explicit.
- **Decision rule:** Run proposed ideas or design changes past Izzy unless they are already agreed
  and part of the existing intended Enigma-NG design. Raise needed clarifications immediately.

## Human Members

| Name | Role | Participation |
| --- | --- | --- |
| Izzy | Product Manager / Primary Stakeholder | Final decision authority; clarifications and approvals |
| Kevin | Senior Software Engineer | Occasional GUI contributor: modelling, user interactions, styling, testing, and Velopack installer packaging |

## Issue Source

- **Repository:** `thepinkmile/Enigma-NG`
- **Configured:** 2026-11-04 (user-confirmed source; issues not queried in this setup step)
- **Filter:** Only issues tagged `auto-squad`; no additional label or text filters.
- **Auto-assignment:** Enabled for eligible `auto-squad` issues.
