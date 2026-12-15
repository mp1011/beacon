---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Move level01.layers.json into Content

## Goal
Level data lives under src/Content with the other content, and the game still loads it.

## Context
`src/Beacon.Web/Levels/level01.layers.json` sits outside Content. Spawned from `03_research_other_hardcoded_config.md`.

## Requirements
1. Move the file under `src/Content/` (e.g. `Levels/`).
2. Update embedding and loader paths.

## Implementation Plan
Follow the loader/parsing pattern from `01_move_config_and_orc_stats.md`; delete the replaced constants.

## Testing Plan
Inline JSON drives the behavior; assert observable behavior only, never values from the shipped content JSON.

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
