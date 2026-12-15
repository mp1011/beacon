---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Player stats file

## Goal
A designer edits `src/Content/Config/player.stats.json` to tune player movement and stomp and sees it in game.

## Context
Player consts: MoveSpeed, JumpHeight, Acceleration, Deceleration, ReleasedJumpSpeed, CoyoteSteps, JumpBufferSteps, StompBounceSpeed, StompDamage. PlayerVitals.HitpointsPerHeart stays in code (HUD unit). Spawned from `03_research_other_hardcoded_config.md`.

## Requirements
1. `player.stats.json` is embedded and loaded.
2. Listed constants are read from it and removed from code.

## Implementation Plan
Follow the loader/parsing pattern from `01_move_config_and_orc_stats.md`; delete the replaced constants.

## Testing Plan
Inline JSON drives the behavior; assert observable behavior only, never values from the shipped content JSON.

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
