---
status: Ready for Review
subtask_of: plans/december_2026/basic_enemy/plan.md
---

# Orc reacts to player attacks

## Goal
When the player's attack hitbox touches the orc's main hitbox, the orc plays its `hurt` animation and is knocked back a short distance, away from the player. Merely touching bodies does nothing.

## Context
- Parent: `plan.md` (Milestone 2). Depends on `01_orc_in_level.md`.
- Player attack boxes are each frame's `secondary_hitbox`, placed by `PlaceSecondaryHitbox` (`Beacon.Core/Commands/Animation`). Only attack box vs. the other actor's *main* hitbox matters; main vs main is ignored.
- One swing must hurt the orc once, not every overlapping frame: remember "already hit" for the current attack and reset it when the attack ends/restarts.
- No hitpoints; the orc never dies.
- Kickback should use the existing motion/collision so it cannot push the orc through tiles.

## Requirements
1. When the player's secondary hitbox overlaps the orc's main hitbox, the orc switches to `hurt` and plays it to the end, then returns to `idle`.
2. The orc is pushed back horizontally away from the player (small, tunable constant), stopping at walls.
3. A single swing triggers the reaction once; a new swing can trigger it again.
4. Player and orc main hitboxes overlapping, with no attack, does nothing.
5. An orc already in `hurt` that is hit by a new swing restarts the reaction.

## Implementation Plan
Add a hit-detection command run each step (player attack box vs orc box, using existing overlap helpers), orc animation/state selection analogous to `SelectPlayerAnimation`, and a kickback velocity applied via `Motion`. Keep the "hit already registered" flag on the player's attack state.

## Testing Plan
- Core test: player in an attack frame with secondary box overlapping the orc → orc animation becomes `hurt` and its X changes in the direction away from the player after a few steps.
- Core test: player idle, bodies overlapping → orc animation remains `idle`, X unchanged.
- Core test: one attack spanning several overlapping steps triggers exactly one kickback (X displacement equals one kickback, not several).
- Core test: kickback next to a wall leaves the orc's X at the wall.
- Core test: after `hurt` finishes, orc animation is `idle` again.
- Manual (user): swing at the orc in game and watch the reaction.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `dotnet test Beacon.slnx`, then `scripts/work_dot_bat/run-checks.sh --skip-tests`.
