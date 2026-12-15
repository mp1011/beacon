---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Move stamina bands into Config and rework the orc stats file

## Goal
A designer edits one file, `src/Content/Config/orc.stats.json`, to change the orc's hitpoints, damage, stamina maximum, recovery and action costs, and sees the change in game. The stamina bands file lives beside it in `src/Content/Config/`.

## Context
- `src/Content/stamina_bands.json` moves to `src/Content/Config/stamina_bands.json`.
- `src/Content/orc.stamina.json` is renamed and moved to `src/Content/Config/orc.stats.json`; stamina becomes one section of it (e.g. `"stamina": { maxStamina, recoveryPerSecond, costs }`) next to `hitpoints` and `damageStrength`.
- Hard-coded today: `Orc.Hitpoints = 50`, `Orc.DamageStrength => 6`. Loaders: `LoadOrcStamina`, `LoadStaminaBands`, `ParseEnemyStamina`; embedded resources in `src/Beacon.Web/Beacon.Web.csproj`. Docs mentioning the old paths: `agent_docs/02_project_structure.md`, `agent_docs/deep_dives/enemy_behavior.md`.
- `src/Content/Config` already exists and is empty.
- Tests must not pin values from content JSON (see memory: tests ignore content JSON values); feed test JSON inline.

## Requirements
1. Both files live under `src/Content/Config/` and are embedded from there.
2. `orc.stats.json` carries hitpoints, damage strength and the stamina section; `Orc.Hitpoints` / `DamageStrength` constants are removed and the values come from the file.
3. `LoadOrcStamina` becomes a general orc stats loader; behavior is otherwise unchanged.
4. Docs updated to the new paths.

## Implementation Plan
Parse a stats document into an `EnemyStats` model (hitpoints, damage, stamina); apply it to the enemy at startup. Reuse `ParseEnemyStamina` for the stamina section. Keep Core platform-free (the parsing stays in Core, resource loading in Web).

## Testing Plan
- Parsing inline JSON with hitpoints 30 and damage 3 sets an orc's `MaxHealth` to 30 and `DamageStrength` to 3 (observed on the `Orc` model).
- The existing stamina parse tests, fed the nested stamina section, still yield the same maximum, recovery and costs.
- A hit from the player reduces an orc configured with the inline stats by the player's damage, and the orc dies at 0 (observed via `IsDead`).

## Verification Plan
`dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
