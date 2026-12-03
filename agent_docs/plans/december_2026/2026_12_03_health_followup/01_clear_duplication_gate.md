---
status: Done
subtask_of: plans/december_2026/2026_12_03_health_followup/plan.md
---

# Clear the duplication gate

## Goal
`scripts/work_dot_bat/run-checks.sh` passes at HEAD, so the next push is not blocked and the gate runs the tests again. A new actor type no longer needs a copy of the body state.

## Context
- From `agent_docs/project_health/project_health_2026_12_3.md` §1. `check-duplication.sh check` reports 4 duplicated 8-line blocks, all between `src/Beacon.Core/Models/Actors/Player.cs` and `DummyTestNPC.cs` (baseline 0). Commit `ef4c25d` introduced them.
- Both classes re-declare `Width`, `Height`, `X`, `Y`, `SubpixelX`, `SubpixelY`, `VelocityX`, `VelocityY` and `IsGrounded`, plus the explicit `IWalker.WalkSpeed`/`IJumper.JumpHeight` mappings.
- Monsters are next on the design roadmap (`agent_docs/documentation/design_documents/`), so the copying would grow with each one.
- `player_entity_abstraction.md` was marked Done with the gate red. Nothing in the completion flow ran the gate.

## Requirements
1. `scripts/work_dot_bat/check-duplication.sh check` passes without raising the baseline. If the user prefers to accept the duplication instead, record the reason in this plan and update the baseline with `check-duplication.sh update --allow-regression`.
2. The body state is declared once, for example in an abstract base Model that `Player` and `DummyTestNPC` derive from. Each subclass keeps only what differs: its speeds, its jump height and the NPC's `StepsUntilJump`.
3. No behavior changes: all existing tests pass unchanged, apart from mechanical renames.
4. Add a line to `agent_docs/instructions/low_trust/prepare-for-push.md` or the done-criteria docs (whichever the do-work flow reads before moving a plan to "Ready for Review") saying that `run-checks.sh --skip-tests` must pass before a plan is marked ready. If those files are work_dot_bat-managed, record the gap here for the user instead of editing them.

## Implementation Plan
Extract the shared state into one Model in `Models/Actors/`. This is consistent with `03_coding_guidelines.md`: Models still hold the state, and the Interfaces still describe behavior. Check `agent_docs/deep_dives/tile_collision_and_movement.md` for anything that names the classes.

## Testing Plan
The existing `MoveActorsTests`, `DriveDummyTestNPCTests`, `ShippedLevelTests` and `StepSimulationTests` already observe player and NPC motion through Commands. They must pass unchanged. No new tests are needed unless a computed property is added to the base Model.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0 with every check passing, including the light tests.

## Outcome (2026-12-03)
- **Actor duplication:** removed by `plans/december_2026/duplication_cleanup.md`, which moved body state into the `IntVector`, `Motion` and `Collision` Models. That plan rules out a base class, so it replaces the example in requirement 2. Each actor still declares its own `Position`, `Motion`, `Collision`, hitbox size and interface mappings.
- **Baseline:** deliberately raised from 0 to 1 (the user's decision). The one remaining block is the `global using` list shared by `src/Beacon.Core/GlobalUsings.cs` and `tests/Beacon.Core.Tests/GlobalUsings.cs`, introduced by commit `16afff6`.
- **Requirement 4:** Critical Rule 3 in `agent_docs/00_start_here.md` now requires `run-checks.sh --skip-tests` to pass before "Ready for Review".
- **Verification:** `run-checks.sh --no-tighten` exits 0, with 118 light tests passing.
- `Player` and `DummyTestNPC` share 7 consecutive non-blank lines, one short of the 8-line window, so another shared member next to them could trip the gate.
