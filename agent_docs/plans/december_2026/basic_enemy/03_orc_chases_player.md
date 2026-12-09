---
status: Ready for Review
subtask_of: plans/december_2026/basic_enemy/plan.md
---

# Orc stays idle until the player is near, then walks toward them

## Goal
The orc idles until the player comes within aggro range, then plays `walk` and moves toward the player, facing them. If the player leaves the range, it goes back to idle.

## Context
- Parent: `plan.md` (Milestone 3). Depends on `01_orc_in_level.md`. This behavior will likely be rewritten later: keep it a small, single command; do not build a state-machine framework.
- Range is tile-based, with named tunable constants: aggro ≈ 6 tiles horizontally, within roughly the same vertical band (about 2 tiles). Record the final values in the code comments.
- No line-of-sight check. The orc should not walk off ledges needlessly: it just stops when blocked by a wall (no pathfinding).
- Reuse `DriveDummyTestNPC` as a style reference for per-step driving of a walker.
- An orc in `hurt` (from `02`) is not driven until the animation ends.

## Requirements
1. With the player farther than the aggro range, the orc stays in `idle` and does not move.
2. Within the range, the orc plays `walk`, moves horizontally toward the player, and faces them (mirrors the sprite).
3. It stops moving when it reaches the attack distance (handed over to `04`) or is blocked by a wall.
4. Leaving the range returns it to `idle`.

## Implementation Plan
A `DriveOrc` command called from `StepSimulation`, computing the horizontal delta to the player and setting the orc's walk direction and animation. Range constants on the `Orc` model.

## Testing Plan
- Core test: player 10 tiles away over many steps → orc X unchanged, animation `idle`.
- Core test: player 4 tiles away → after steps orc X moves toward the player, animation `walk`, facing set toward the player (test both sides).
- Core test: player moves out of range after chasing → orc returns to `idle` and stops.
- Core test: a wall between orc and player → orc X stops at the wall.
- Manual (user): approach the orc in game.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `dotnet test Beacon.slnx`, then `scripts/work_dot_bat/run-checks.sh --skip-tests`.
