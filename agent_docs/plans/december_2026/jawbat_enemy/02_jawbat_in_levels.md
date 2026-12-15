---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat appears in every test level

## Goal
Each of the three test levels has one JawBat, drawn with its sprite and playing `flying`. It does not fly yet: it falls under gravity, lands on the floor and is stopped by walls exactly as the player and orc are.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (acceptance criteria 2 and 5). Depends on subtask 01 (the sheet).
- **Decision: do not generalize enemies.** Hard-code the JawBat alongside the `Orc`, as a second singleton model (`Models/Actors/JawBat.cs`) with its own commands where the orc has orc-specific ones. A later plan will generalize.
- **Decision: level markers.** In text maps (`level01.txt`, `level03.txt`), `J` marks the JawBat spawn. In bitmap maps (`level02.bmp`), the colour `(0,128,128)` marks it. `(0,128,0)` is already the player spawn. At most one per level, and without one the bat spawns with the player, mirroring `N` / `NpcSpawn`. Update the doc comments of `ParseLevelMap` and `ParseBitmapLevelMap`.
- Orc touch points to mirror: `SpawnActors`, `ResetActors`, `MoveActors` (currently `moveBodies.Execute(first: player, second: orc)`), `ListActorsBackToFront`, `LoadOrcSprite`, `LoadSpriteTextures`, `DrawOrcSprite`/`DrawActors`, `FitOrcBoxToSprite`, `AdvanceOrcAnimation`, `ListHitboxViewBoxes`, and both DI registrations. Read `agent_docs/deep_dives/tile_collision_and_movement.md` and `dependency_injection.md`.
- Body-vs-body blocking: leave it to the implementer whether the bat blocks the player like the orc does. Tile collision must match the player and orc exactly (criterion 5).
- `level02.bmp` has uncommitted user edits. Add one teal pixel on an empty tile and change nothing else.

## Requirements
1. `J` in a text map and `(0,128,128)` in a bitmap map set the JawBat's spawn tile. A second one is rejected or ignored in the same way as a second `N`.
2. `level01.txt`, `level02.bmp` and `level03.txt` each place one JawBat somewhere the player can reach.
3. The JawBat spawns on its tile at level start and after the player's death restarts the level.
4. It is drawn with `jaw_bat.pixels.png` playing `flying`, facing the player's side or a fixed side.
5. It falls under gravity and collides with solid tiles through the same movement code as the player and orc.
6. Its box shows in the hitbox view.
7. Update `01_overview.md` ("Current state") and `enemy_behavior.md` / `sprite_animation.md` where they say there is one enemy.

## Implementation Plan
Add the spawn field to `TileMap` and to both parsers. Add the `JawBat` model (implementing whatever physics interfaces the orc implements, but no behavior yet). Add loading, drawing and animation advancing by following the orc. Extend the movement step so the bat is moved and collided.

## Testing Plan
- Parsing a text map with `J` at (x,y) yields that spawn tile; a map without `J` yields the player's spawn. The same applies to a synthetic bitmap with a `(0,128,128)` pixel.
- After `SpawnActors`, the bat's position is on its spawn tile.
- A bat placed in the air above a solid floor and stepped N times comes to rest on the floor (its box bottom equals the floor's top). A bat moved into a wall stops at the wall.
- After `ResetActors`, the bat is back at full state.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: in each of the three levels, a JawBat is visible, plays `flying`, falls to the floor and stays there. Its box appears in the hitbox view.
