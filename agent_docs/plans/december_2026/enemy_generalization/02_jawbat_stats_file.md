---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# JawBat stats file

## Goal
A designer edits `src/Content/Config/jawbat.stats.json` to change the jawbat's hitpoints, bite damage and stamina, and sees the change in game.

## Context
- Depends on `01_move_config_and_orc_stats.md` (shared `EnemyStats` model and loader).
- Hard-coded today: `JawBat.Hitpoints = 20`, `JawBat.BiteDamage = 4`. Stamina for the jawbat is introduced by `jawbat_enemy/08_rest_phase.md` (flight cost 1) — coordinate so that plan reads its flight cost from this file rather than adding a second one.

## Requirements
1. `jawbat.stats.json` exists in `src/Content/Config/`, embedded and loaded at startup.
2. The jawbat's max health and bite damage come from it; the constants are removed.
3. The file holds a stamina section (max, recovery, costs) in the same shape as the orc's.

## Implementation Plan
Add a `LoadJawBatStats` next to the orc loader using the shared parser; `ResetActors` and the bite command read the loaded values.

## Testing Plan
- Inline stats with hitpoints 8 give a jawbat that dies after the player's hit exceeds 8 (observed via `IsDead`).
- Inline stats with bite damage 2 make a bite reduce the player's health by 2 (observed on `PlayerVitals`).

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
