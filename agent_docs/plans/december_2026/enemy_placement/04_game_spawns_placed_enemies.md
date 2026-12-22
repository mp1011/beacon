---
status: Ready for Review
subtask_of: plans/december_2026/enemy_placement/plan.md
---

# The game spawns placed enemies

## Goal
After saving in the editor and rebuilding, the player meets the placed enemies in the game's world, where they were put.

## Context
- Parent: `plan.md`, Decisions. Depends on `01_place_and_save_enemies.md` only. Docs: `agent_docs/deep_dives/tile_regions.md` (Streaming) and `enemy_behavior.md`.
- `ParseWorld` sets `TileMap.EnemySpawns` to none. `SpawnActors` makes one enemy per spawn into `EnemyRoster`.
- **Unloaded regions are solid.** An enemy simulated in one would be embedded in solid and pushed about by `PushOutOfTiles`, so it must not be in play while its region is unloaded.
- `StartLevel` spawns the actors before it places the regions near the player. `StepSimulation` streams the regions after the actors move.
- `RespawnDeadEnemies` decides by Dark Level whether a dead enemy comes back. Making enemies afresh whenever a region loads would bypass it.

## Requirements
1. `ParseWorld` takes the enemies from the region files. A type the game does not know fails the load, naming the region file and the type.
2. An enemy is in play only while every world region its box touches is loaded. Otherwise it is set aside: not moved, drawn, able to hit or be hit.
3. An enemy set aside returns as it was: position, health, home position, and dead if it was dead. The existing respawn rule then applies to it.
4. No enemy is simulated for even one step against an unloaded region, at the start of the world or when a region unloads.
5. The player's death, and key 0, bring back every enemy fresh at its placed tile, and leave none over from before. Warping to a test level leaves no world enemies.
6. Test levels behave as before.

## Implementation Plan
Keep the enemies set aside beside the roster, and add a Command that moves enemies between the two by the loaded regions, doing nothing while streaming is off. Run it after the regions are placed in `StartLevel`, and after `StreamWorldRegions` in each step. `SpawnActors` clears both. Update `tile_regions.md`, `enemy_behavior.md`, `world_map_editor.md` ("There are no enemies") and "Current state" in `01_overview.md`.

## Testing Plan
Build worlds in the tests, as `TestWorlds` does.
- Parse a world with enemies in two regions, then start it near one: only that region's enemy is in the roster, on its tile.
- Walk the player to the far region: its enemy enters the roster at its tile, and the first one leaves once its region unloads.
- Hurt an enemy, let its region unload and load again: same position and health. A dead one comes back dead, and stays dead where the band's respawn limit forbids it.
- An enemy across the border of a loaded and an unloaded region is not in play until both are loaded.
- Many steps with the enemy's region unloaded leave its position unchanged.
- Restart after the player's death: one fresh enemy per spawn, none doubled.
- Parse a test level after the world: only the level's own enemies.
- An unknown type: the error names the region file and the type.

## Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh --skip-tests` pass. Manual (user): place an orc a short walk from the first Beacon, but outside its Dark Level 0 (where enemies are pushed away or die), save, rebuild, and meet it in the game.
