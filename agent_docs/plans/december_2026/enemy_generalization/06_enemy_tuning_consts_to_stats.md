---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Orc and JawBat tuning constants into stats files

## Goal
Orc and jawbat tuning values (speeds, aggro ranges, cooldowns, flap/drift/chase/bite/bump values) come from their stats files.

## Context
Depends on 01 and 02. JawBat FlapFrame, BiteFrameDuration, BiteHoldFrame stay in code (sprite-frame indices). Spawned from `03_research_other_hardcoded_config.md`.

## Requirements
1. Orc: MoveSpeed, AggroRangeX/Y, AttackDistance, SwingCooldownSteps, DefaultPainChance move to `orc.stats.json`.
2. JawBat flap, drift, chase, bite, bump and recover values move to `jawbat.stats.json`.

## Implementation Plan
Follow the loader/parsing pattern from `01_move_config_and_orc_stats.md`; delete the replaced constants.

## Testing Plan
Inline JSON drives the behavior; assert observable behavior only, never values from the shipped content JSON.

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
