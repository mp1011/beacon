---
status: Ready for Review
---

# GOAL
`tests/Beacon.Core.Tests/Commands/Simulation/StepSimulationTests.cs` is 513 lines, over the monolith threshold enforced by `work_dot_bat check-monolith check`.

# Context
- Flagged automatically by the monolith check on 2026-12-05.
- See `agent_docs/instructions/high_trust/monolith-breakup.md` for how to analyze and break up this file.

# Research
The file mixed two things: game-wide step behaviour, and how the player's walking, turning and jumping feel.

# Implementation Plan
Done with the `smooth_player_motion` work that pushed it over: player control tests moved to `PlayerControlStepTests`, shared setup to `StepSimulationFixture`. The files are now 299, 184 and 40 lines.

# Testing Plan
Test-only move: the Core suite passes (282 tests) and the monolith check passes.
