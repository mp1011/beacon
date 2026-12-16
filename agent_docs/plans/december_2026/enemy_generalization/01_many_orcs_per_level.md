---
status: Done
subtask_of: plans/december_2026/enemy_generalization/enemy_generalization.md
---

# Many orcs per level

## Goal
A level designer can put the orc marker in a level more than once (`N` in ASCII levels, colour `0x000080` in bitmap levels), and each one spawns its own orc in game. Each orc chases, swings, takes hits, gets stomped, rests on stamina, dies and animates on its own. With the hitbox view on, every orc shows its own box, hitboxes and `stamina/limit` label.

## Context
- Parent: `enemy_generalization.md`. Decisions from the user interview (2026-12-15): a level can hold **many instances of each enemy type**. Types stay **C# kinds** (class + behavior graph), and a data registry comes later (subtask 03). This subtask covers the orc only. The JawBat joins the same roster in subtask 02.
- This subtask absorbs the orc half of the sibling plan `enemy_stamina_show.md` (stamina labels for every enemy). The user chose to fold that plan into 01/02.
- Today `Orc` is a DI singleton (`BeaconCoreRegistration.cs`), injected directly into about 20 commands. Each of them must instead act on every orc in a runtime collection, the **enemy roster**:
  - Spawning and reset: `SpawnActors`, `ResetActors`, `TileMap.NpcSpawn`, `ParseLevelMap`, `ParseBitmapLevelMap` (the latter two keep only the first `N`).
  - Per step: `RunOrcBehavior` (builds its graph once; one graph can be shared, because state lives on the enemy), `MoveActors` (`moveBodies.Execute(first: player, second: orc)`), `StompEnemy`, `HitOrcWithPlayerAttack`, `HurtPlayerWithOrcAttack`, `AdvanceOrcAnimation`, `FitOrcBoxToSprite`.
  - View: `ListActorsBackToFront` (living enemies, player, dead enemies), `DrawActors` / `DrawOrcSprite`, `ListHitboxViewBoxes`, `ListHitboxViewLabels` (orc only today).
  - Loading: `LoadOrcStats` / `ParseOrcStats` and `LoadOrcSprite` write onto the singleton. They need to produce a per-type template (stats plus parsed sheet) that each spawned orc copies from. The texture stays loaded once.
- `Player.AttackHitRegistered` means "this swing already hit the orc". With many enemies, one swing may hit each enemy once, so it becomes a per-swing set of enemies already hit, cleared where `SelectPlayerAnimation` clears it today. `AttackHitJawBatRegistered` stays until subtask 02.
- Orcs collide with each other and with the player (`ICollidable.CollidesWithActors`). Decide how `MoveBodiesWithoutOverlap` handles several bodies. Pairwise against the player is the minimum; separating orcs from each other is optional, but say which you chose.
- `ExceedsDependencyLimit` attributes should shrink as per-orc injections go away. Don't add new ones to work around the roster.
- Tests must not pin values from content JSON. Feed stats and sheets inline (see `OrcTuning.cs`, `TestOrcBehaviors.cs`, `TestTileMaps.cs`).

## Requirements
1. ASCII and bitmap levels accept any number of orc markers; each spawns one orc on its tile. A level with none spawns no orc. Today's "default to the player's spawn" fallback is dropped. Update the parser doc comments to match.
2. Every orc runs its own state machine, stamina, cooldown, knockback, health, hurt flash and animation. Hitting, stomping or killing one leaves the others untouched.
3. One player swing can hit several orcs, each at most once.
4. Any orc's swing can hurt the player, under the same rules as today.
5. Draw order: living enemies, then the player, then dead enemies, for any number of orcs.
6. The hitbox view draws boxes for every orc and a `stamina/limit` label above each one.
7. Restarting the level (`ResetActors` / `SpawnActors`) rebuilds the roster from the level's markers with fresh stats.
8. `Orc` is no longer registered as a DI singleton.
9. `agent_docs/deep_dives/enemy_behavior.md` and `agent_docs/02_project_structure.md` describe the roster.

## Implementation Plan
- Add an enemy roster model (singleton) holding the spawned enemies (`IReadOnlyList<IEnemy>`, or a typed list per kind if that keeps the generic `EnemyBehaviorState<TSelf>` simple; the implementer decides). `SpawnActors` fills it from `TileMap`'s orc spawn list.
- Change `TileMap.NpcSpawn` to a list of orc spawn tiles. Subtask 03 generalises it to typed spawns.
- Turn the orc stats and sheet loaders into a per-kind template that `SpawnActors` applies to each new `Orc`.
- Convert each per-orc command to take the orc as a parameter (or loop over the roster) instead of injecting it.

## Testing Plan
- Level parsing: an ASCII map with three `N` yields three orc spawn tiles at the right coordinates. The same applies to a bitmap with three `0x000080` pixels. A map with no `N` yields none.
- Spawning: after `SpawnActors` on a two-orc map, the roster holds two distinct orcs at those tiles, both with full health and stamina taken from the inline template.
- Independence: in an integration test with two orcs, hitting one with a player attack lowers only that orc's health. Killing one leaves the other chasing.
- Multi-hit: one swing whose damage hitbox overlaps two orcs lowers both healths once, even when it overlaps for several steps.
- Player damage: an attack frame from either orc hurts the player.
- Draw order: with one orc dead, `ListActorsBackToFront` returns the living orc, the player, then the dead orc.
- Hitbox view: `ListHitboxViewLabels` returns one label per orc, each anchored above its own box, showing its own stamina.
- Reset: after damaging the orcs and restarting, the roster again holds full-health orcs on their spawn tiles.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual (user): add a second `N` to `level01.txt`, publish and serve. Two orcs appear and fight independently, and the hitbox view (diagnostics toggle) labels both.
