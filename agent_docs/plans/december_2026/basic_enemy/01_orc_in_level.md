---
status: Ready for Review
subtask_of: plans/december_2026/basic_enemy/plan.md
---

# Orc enemy appears in the level

## Goal
One orc stands in the level, animating its idle loop, standing on the ground under gravity and blocked by tiles like the player. The placeholder DummyTestNPC no longer appears in the game.

## Context
- Parent: `plan.md` (Milestone 1 and Context item 1).
- `src/Content/orc.pixels.json` / `orc.pixels.png` already hold the `idle`, `walk`, `attack`, `hurt` and `dead` animations, with hitboxes, origins and (on `attack`) `secondary_hitbox`es. Read `agent_docs/deep_dives/sprite_animation.md` and `tile_collision_and_movement.md`.
- `DummyTestNPC` (`src/Beacon.Core/Models/Actors/DummyTestNPC.cs`) is spawned by `SpawnActors` from `tileMap.NpcSpawn`, driven by `DriveDummyTestNPC`, stepped in `StepSimulation`/`MoveActors` and drawn in `Beacon.Web/Commands/Rendering/DrawActors.cs`. Keep the class for unit tests; stop spawning, driving and drawing it in the game.
- Player sprite loading is `Beacon.Web/Commands/Content/LoadPlayerSprite.cs`; see `player_entity_abstraction.md` for how actors share motion/collision.
- No hitpoints, no death: the orc never dies.

## Requirements
1. A new `Orc` actor (Core model) with a main hitbox taken from its current sprite frame, position/motion/collision like the player, gravity applied and tile collision enabled.
2. The orc's `orc.pixels` sheet is embedded, loaded and drawn (idle loop playing), honoring frame origin and hitbox like the player.
3. Exactly one orc is placed at the level's NPC spawn tile when a level starts; the orc settles on the ground and does not fall through or walk through tiles.
4. DummyTestNPC is neither spawned, driven nor drawn in the running game; its existing unit tests still pass.
5. The hitbox debug view shows the orc's hitbox.

## Implementation Plan
Generalise as little as needed: add `Orc` alongside `Player`, reuse the existing movement/collision commands via the `IWalker`-style interfaces. Register in `BeaconCoreRegistration`; swap the spawn in `SpawnActors`. Update `02_project_structure.md` / `dependency_injection.md` for the new actor.

## Testing Plan
- Core test: after `StartLevel`, the orc's position equals its placed spawn tile bottom-centre, and after N `StepSimulation` steps the orc's `Collision` reports grounded with its Y above the floor tile (observed through the actor's public position/collision state).
- Core test: a step with the orc standing against a wall tile does not change its X.
- Core test: `SpawnActors` no longer touches the dummy NPC's position in a started level (dummy stays at its default).
- Web test (no browser): the orc sheet loads and exposes `idle`, `walk`, `attack`, `hurt` frame lists with non-empty counts.
- Manual (user): run the game, see the orc idling on the floor with the hitbox view on.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `dotnet test Beacon.slnx`, then `scripts/work_dot_bat/run-checks.sh --skip-tests`.
