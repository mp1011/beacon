---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Knockback constants into config

## Goal
KnockbackSpeed and KnockbackSteps come from config rather than code.

## Context
Shared by actors in KnockbackBehavior; per-actor values can follow later. Spawned from `03_research_other_hardcoded_config.md`.

## Requirements
1. Values load from a Config JSON.
2. Constants removed from KnockbackBehavior.

## Implementation Plan
Follow the loader/parsing pattern from `01_move_config_and_orc_stats.md`; delete the replaced constants.

## Testing Plan
Inline JSON drives the behavior; assert observable behavior only, never values from the shipped content JSON.

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
