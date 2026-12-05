---
status: Done
subtask_of: plans/december_2026/sprite_animation/plan.md
---

# GOAL
Support both the Idle and Walking animation depending on whether the player is moving.

# Acceptance Criteria
1. When the player is not moving, the "Idle" animation plays.
2. When the player is moving, the "Walk" animation plays.

# Additional Updates
- the class "src\Beacon.Core\Models\Animation\PlayerSprite.cs" mentions the Player, but it should be more abstract. Use the term "Actor" to refer to characters in general
- you can create a separate class to identify the animation names of the Player specifically


# Decisions
- "Moving" means a non-zero horizontal velocity after the step's physics. Pushing into a wall is Idle (collision zeroes the velocity). A straight jump or fall is Idle; one that drifts sideways is Walk. There is no jump animation yet.
- Switching animation starts the new one at its first frame.

# Research
- `PlayerSprite.Animation` is a constant `"idle"`. `hero.pixels.json` already has four `walk` frames.
- Walk art ends at cell row 44, idle art at row 46. With origin `16,48` on both, the walking hero floated 2 px (seen in game by the user). See Review Fixes.
- The player's box must keep coming from the first Idle frame, whichever animation is playing.

# Context
- `src/Beacon.Core/Commands/View/UpdateView.cs`, `src/Beacon.Web/Commands/Content/LoadPlayerSprite.cs`
- `agent_docs/deep_dives/sprite_animation.md`

# Implementation Plan
- Rename `PlayerSprite` to `ActorSprite` (it gains a current `Animation` name) and `AdvancePlayerAnimation` to `AdvanceActorAnimation`. Commands that take the `Player` keep "Player" in their names.
- `PlayerAnimations`: the Player's animation names.
- `SelectPlayerAnimation`: Walk or Idle from the player's velocity; resets the frame on a change. `UpdateView` runs it before `AdvanceActorAnimation`.
- `LoadPlayerSprite` starts on Idle.

# Testing Plan
- `SelectPlayerAnimationTests`: chosen animation for still and moving players; frame reset on a change, progress kept otherwise.
- `StepSimulationTests`: holding a direction plays Walk, releasing it or pushing into a wall plays Idle.
- `FitPlayerBoxToSpriteTests`: the box comes from the Idle frame while Walk is playing.
- `LoadPlayerSpriteTests`: the loaded sprite starts on Idle.
- `ShippedSpriteSheetTests`: the hero has four Walk frames along the second row.

# Verification Plan
- `dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh` pass.
- User serves the build: the hero idles when still and walks when moving.

# Review Fixes
- The walking hero floated above the floor. The walk origins in `hero.pixels.json` are now `16,46` (were `16,48`), so walk feet sit as far from the origin as idle feet. This replaces the earlier rule of one origin for every frame. `ShippedSpriteSheetTests` checks the feet height for idle and walk.
