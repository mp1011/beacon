---
status: Done
subtask_of: plans/december_2026/sprite_animation/plan.md
---

# GOAL
When the player is facing left, flip the sprite image, as well as adjusting the hitboxes so they appear in the correct position.

# Scope
- Only left/right mirroring needs to be supported at this time.
- It's safe to hard code the assumption that the source images have the character facing right.

# Research
- The player has no facing direction yet. Its collision box is one box for all frames, `Player.BoxOffset`, set from the first Idle frame by `FitPlayerBoxToSprite`. The hitbox view draws that box, so mirroring the offset moves the view too.
- Velocity cannot decide facing: collision zeroes it, so a player turning while against a wall would not turn. Facing follows the input's walk velocity before the physics runs.
- Mirroring an off-centre box about the origin would move the box on a turn, possibly into a wall, and `MoveWithTileCollision` assumes no existing overlap.
- The hero's box is centred on its origin (offset -6, width 12), so mirroring it changes nothing for the shipped sheet.
- raylib's `DrawTexturePro` mirrors an image when the source rectangle's width is negative.

# Decisions
- Facing changes only while one direction is held; releasing, or holding both, keeps it.
- On a turn the box stays where it is in the world and `Position` (the origin) moves to the mirrored side of it. The sprite and box stay mirrored images of each other, and a turn can never push the box into a wall. For the hero, `Position` does not move.
- The NPC has no sprite and gets no facing.

# Implementation Plan
- `Player`: `FacingLeft`; `RightFacingBoxOffset` (set from the sheet); `BoxOffset` computed from both.
- `Commands/Movement/TurnPlayer`, run by `ApplyPlayerInput` after `SetPlayerHorizontalVelocity`.
- `PlaceSpriteFrame` takes `mirrored` and mirrors the frame about the origin.
- `SpriteFrame.SourceRegion(mirrored)`: the region, with negative width when mirrored; used by `DrawPlayerSprite`.

# Testing Plan
- `PlayerTests`: a left-facing box offset is the mirror of the right-facing one.
- `TurnPlayerTests`: left and right velocity set facing; zero keeps it; an off-centre box does not move on a turn.
- `ApplyPlayerInputTests`: holding left turns the player.
- `StepSimulationTests`: pressing left against a wall turns the player.
- `PlaceSpriteFrameTests`: a mirrored off-centre frame is placed about the origin.
- `SpriteFrameTests`: the mirrored source region has negative width.
- The `DrawTexturePro` call itself is checked by eye in the browser.

## Blocked — Needs User Input
The implementation and its tests are complete (`dotnet test Beacon.slnx` and the web publish pass). Only the status is blocked: `run-checks.sh --skip-tests` must pass before `Ready for Review`, and its Plan Drift Check fails because the parent `plans/december_2026/sprite_animation/plan.md` is `Done` while this subtask is open. That was already so before this work.

Options:
- Reopen the parent (`plan-status.sh set plans/december_2026/sprite_animation/plan.md "In Progress"`), then set this plan to `Ready for Review`.
- Review this work as it stands and mark this plan `Done`, which also clears the drift.

Still to check by eye in the browser: the hero mirrors when walking left, stays facing left when stopped, and the hitbox view (Alt + H) stays on the body.
