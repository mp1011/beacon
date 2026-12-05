---
status: Not Started
---

# Select the Hero's Animation From What They Are Doing

## Goal
The hero walks, jumps and attacks on screen with the matching rows of `hero.png`, and faces the way they last moved, instead of looping Idle.

## Context
- `hero.pixels.json` already holds frames for `idle`, `walk`, `jump` and `attack`, but only idle has been checked in game (`agent_docs/deep_dives/sprite_animation.md`). The jump frames' hitboxes are anchored on the feet, so the art's own bounce is cancelled; check that this looks right.
- Idle and Walk selection is done (`SelectPlayerAnimation`, see `plans/december_2026/sprite_animation/walk_animation.md`); jump and facing remain. Facing is also planned in `sprite_flip.md` beside that plan.
- Every animation is a list of variants (`"idle": [[...]]`) whose meaning was never decided; only variant 0 is read. Facing could be a variant or a horizontal flip of the frame (mirroring the origin within the region).
- The player has no facing direction or attack state yet.

## Requirements
1. Grounded and still: idle. Grounded and moving: walk. Airborne: jump. Attack is out of scope until there is an attack.
2. Switching animation starts the new one at its first frame.
3. The sprite faces the last horizontal direction moved.

## Implementation Plan
A Core command chooses the animation name from the player's motion and collision before `AdvancePlayerAnimation`; `PlaceSpriteFrame` mirrors the origin when flipped and `DrawPlayerSprite` draws a negative-width source rectangle.

## Testing Plan
Command tests over hand-built `Player`/`PlayerSprite`: the chosen animation for still, walking and airborne bodies; the frame reset on a change; mirrored placement for a left-facing body.

## Verification Plan
`dotnet test Beacon.slnx` green; in the browser the hero walks, jumps and turns around.
