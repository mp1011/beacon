---
status: Cancelled
---

# Fill in the build and test steps in prepare-for-push

## Goal
`agent_docs/instructions/low_trust/prepare-for-push.md` runs the project's build and light tests.

## Context
- Steps 3 and 4 say "(none configured)", but `agent_docs/00_start_here.md` ("How to run things") lists `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx`.
- Found while finishing `plans/december_2026/2026_12_03_health_followup/01_clear_duplication_gate.md`.

## Requirements
1. Steps 3 and 4 name the configured commands. If the file is generated from work_dot_bat configuration, the user fixes it at the source.

# CANCELLED
Justification: already done
