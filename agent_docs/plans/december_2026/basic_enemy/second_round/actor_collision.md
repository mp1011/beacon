---
status: Done
---

# GOAL
Block Actors from overlapping eachother.

# Acceptance Criteria
1. Two actors cannot overlap their primary hitboxes.
2. Each actor will lose speed in proportion to their relative size in the motion axis (so larger actors can push smaller ones)

# Research
- The live actors are `Player` (12x24) and `Orc` (box fitted to its sprite, about 20x38). `MoveActors` moves them one after the other; nothing compared their boxes. `DummyTestNPC` is not moved or drawn.
- "Primary hitbox" is the `IBounded` box. Attack (secondary) hitboxes are untouched.
- The player's velocity accumulates (acceleration); the orc's is set afresh each step by `DriveOrc`. Writing the reduced speed back to velocity would compound for the player only (a push would settle near 7 px/s).

# Context
- `src/Beacon.Core/Commands/Movement/MoveActors.cs`
- `agent_docs/deep_dives/tile_collision_and_movement.md`

# Implementation Plan
Interpretation: "size in the motion axis" is box width sideways, height vertically. "Lose speed" is applied to the distance moved while in contact, not to the stored velocity (sideways).

1. `MoveBodiesWithoutOverlap(a, b)`: note both boxes, `MoveBody` each, then `SeparateBodies`.
2. `SeparateBodies`:
   - Sideways: each body gives back the overlap in proportion to the other's width, so the pair moves like two masses (the wider one wins). A body blocked by a tile leaves the rest to the other.
   - Vertically: if the lower body is grounded, the upper one stands on it (grounded, no fall speed). Otherwise both take the height-weighted velocity.
   - A body resting exactly on a grounded one stays grounded, as on a floor.
3. `MoveActors` uses `MoveBodiesWithoutOverlap` for the player and orc.

# Testing Plan
Observable: positions, velocities and `IsGrounded` of hand-built bodies after one command, over a `TileMap`. Plus whole-step tests through `StepSimulation`: the boxes never overlap while the player walks or jumps into the orc.

## Review Notes
- The duplication check was failing on `DrawOrcSprite`/`DrawPlayerSprite`; their shared drawing now lives in `DrawSpriteFrame`.
- Not yet checked by eye in the browser: collision, and that both sprites still draw (including mirrored).
- After the new files are tracked, run `scripts/work_dot_bat/update-project-structure.sh` and summarize them (15 older files also lack summaries).
