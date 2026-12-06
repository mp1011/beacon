---
status: Not Started
---

# Play the Jump Animation While the Hero Is Airborne

## Goal
The hero shows the `jump` frames while airborne, instead of idle or walk.

## Context
- Idle/walk selection (`SelectPlayerAnimation`) and facing (`TurnPlayer`) are done. `PlayerAnimations` has only `Idle` and `Walk`, and `SelectPlayerAnimation` never reads `player.Collision.IsGrounded`.
- `hero.pixels.json` (`src/Content`) already holds `jump` frames, but they have never been checked in game. Their origins are still `16,48`, so the feet float; settling that belongs to `walk_frames_float.md`.
- Every animation is a list of variants (`"jump": [[...]]`); only variant 0 is read.
- The player has no attack state yet; attack stays out of scope.

## Requirements
1. Airborne (not `IsGrounded`): jump. Grounded keeps today's idle/walk choice.
2. Entering jump starts it at frame 0 (already how an animation change behaves).
3. Decide with `walk_frames_float.md` whether the jump frames' origins are fixed before or together with this, so the art's bounce is not doubled by the body's own movement.

## Implementation Plan
Add `PlayerAnimations.Jump` and an airborne branch in `SelectPlayerAnimation`.

## Testing Plan
Extend `SelectPlayerAnimationTests`: an airborne body picks jump, and landing returns to idle or walk with the frame reset.

## Verification Plan
`dotnet test Beacon.slnx` green; in the browser the hero visibly jumps and lands without a vertical pop.
