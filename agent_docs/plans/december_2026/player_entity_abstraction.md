---
status: Done
---

# GOAL
The initial project instructions had only the player as a moveable entity, so some logic pertaining to motion was added to Player directly.

Refactor the code to separate the idea of a moving entity from the player specifically.

# Acceptance Criteria
1. There is a NPC character, of similar size to the player, using placeholder graphics
2. The NPC has collision and is influenced by gravity just like the player.
3. The NPC's behavior is to move horizontally in the direction of the player and jump once every three seconds

# Code Design Requirements
- motion logic common to both the Player and NPC is expressed using the interfaces they share
- name the NPC class DummyTestNPC

# Out of Scope
- no interaction is needed between the player and npc other than the player being used to determine the npcs movement direction

# Research
- `ApplyGravity` (`IMovable`) and `MoveWithTileCollision` (`ICollidable`) are already actor-agnostic.
- Still tied to `Player`: `MovePlayer`, the jump launch in `StartPlayerJump`, walking in `SetPlayerHorizontalVelocity`, and placement in `SpawnPlayer`.
- `DrawWorld` has four dependencies, so drawing a second actor means splitting it.

# Decisions (agent's recommended answers to open points)
- The NPC is 12x24 like the player, drawn as an orange rectangle.
- It walks slower than the player (191 subpixels per step, 45 px/s) so it can be outrun. Under 1 px per step also means it cannot overshoot and jitter when level with the player.
- "In the direction of the player" compares hitbox centres; when they are equal it stands still.
- It jumps as high as the player. The first jump is 180 fixed steps (3 s) after start. A jump falling due while airborne is skipped, not deferred.
- The level map gains an optional `N` marker (at most one). Without it the NPC starts on the player's spawn.

# Context
- `src/Beacon.Core/Commands/{Movement,Level,Simulation}/`, `Interfaces/Spatial/`, `Models/Actors/`
- `src/Beacon.Web/Commands/Rendering/`, `Program.cs`, `Levels/level01.txt`

# Implementation Plan
1. Interfaces: `IWalker : IMovable` (with a `Walk(direction)` extension) and `IJumper : ICollidable`, implemented by `Player` and `DummyTestNPC`.
2. Shared commands: `MoveBody` (replaces `MovePlayer`), `StartJump`, `PlaceOnTile`.
3. Composing commands: `MoveActors`, `SpawnActors` (replaces `SpawnPlayer`).
4. `DriveDummyTestNPC` holds the NPC behavior and runs in `StepSimulation`.
5. Web: split `DrawWorld` into `DrawTiles` and `DrawActors`; add `N` to the level.

# Testing Plan
xUnit in `Beacon.Core.Tests`, observing Model state after a command or `StepSimulation`:
- `Walk` sets horizontal velocity from the walker's own speed.
- `StartJump` launches only a grounded body; `MoveBody` applies gravity then collision to any `ICollidable`.
- `DriveDummyTestNPC`: velocity points at the player, zero when level; jumps on step 180 and 360 and not between.
- Through `StepSimulation`: the NPC falls to rest on tiles, is stopped by walls, closes on the player without jitter, and reaches the jump apex.
- `ParseLevelMap` reads `N`; `SpawnActors` places both; the shipped map puts both on the ground.

Drawing has no unit-test seam; verify it with a screenshot of the published build.

# Verification (2026-12-03)
- `scripts/work_dot_bat/run-checks.sh --no-tighten` passed: build with 0 warnings, 117/117 tests.
- The Release publish, loaded in headless Chrome, showed the orange NPC on the ground, walking to the player, jumping at about 3 s and, once landed, hidden behind the player. No console errors.
- Not exercised in the browser: keyboard input, so the NPC chasing a moving player is covered only by unit tests.
- The view drew unscaled there, as it also does at `a86eb2a`: see `agent_docs/plans/agent_suggestions/check_web_view_scaling.md`.
