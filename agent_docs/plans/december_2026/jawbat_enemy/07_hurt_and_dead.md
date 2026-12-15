---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat Hurt and Dead

## Goal
The player can fight the JawBat. Each hit flashes it, knocks it upward and makes it recover before returning, and enough hits kill it. It falls, plays `dead` and stays dead until the level restarts.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (states 5 Hurt and 7 Dead). Depends on subtask 06 (the bounce-then-Recover sequence).
- Player attacks on the orc are resolved by `HitOrcWithPlayerAttack` (in `ResolveAttacks`); stomps by `StompEnemy`. Hard-code a `HitJawBatWithPlayerAttack` alongside it (no generalizing). Decide whether a stomp should also hurt the bat. Matching the orc is the default.
- Hurt is the same as Bump (`hurt` animation, upward bounce, then Recover) plus losing health and the hurt flash (`ActorSprite.HurtFlashStepsLeft`). A hit during Hurt restarts Hurt, as for the orc.
- Dead: no health left. It plays `dead` once and stays on its last frame (see `enemy_behavior.md`). It keeps falling under gravity and stops flapping. It deals no damage and is not hit again. It does not respawn until the level restarts (`ResetActors`).
- Hitpoints and the per-hit damage it takes use the existing player attack damage. The bat's max health is a constant on `JawBat`. The separate centralized-stats plan will move it later.

## Requirements
1. A player attack whose damage box overlaps the bat's hitbox deals damage once per swing, flashes the bat and enters Hurt.
2. Hurt bounces the bat upward, plays `hurt`, then goes to Recover and on to Idle.
3. At zero health the bat enters Dead from any state: it plays `dead`, falls to the ground and stays there.
4. A dead bat neither bites nor collides with the player's attacks.
5. Restarting the level restores the bat alive at full health at its spawn.
6. Update `01_overview.md` ("Current state") and `enemy_behavior.md` to describe the JawBat's graph.

## Implementation Plan
Add the hit command, and the Hurt and Dead nodes and transitions (Dead highest priority, then Hurt). Reuse the Bump bounce and the existing `DeathBehavior` if they fit.

## Testing Plan
- A player attack frame overlapping the bat reduces its health by the attack's damage once, sets the hurt flash and enters Hurt. A swing overlapping for several steps hits once.
- From Hurt, after the animation, the state is Recover.
- Hitting it until health reaches zero enters Dead. Further steps keep it in Dead, it falls to the floor, and a later bite or hit has no effect.
- After `ResetActors`, the bat is alive at full health in Idle.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: hit the bat. It flashes, bounces up and returns. Keep hitting it and it dies and falls. Die as the player and the level restarts with the bat alive.

## Decisions made during implementation
- A stomp hurts the bat as it does the orc (bounce, damage, flash, no Hurt). The bat passes through actors, so `StompJawBat` detects the falling player's feet crossing the top of its box.
- One swing can hit both the orc and the bat: the player tracks each separately.
- The Hurt node reuses `BumpBehavior`, and Dead reuses `DeathBehavior`.
- The manual check in the Verification Plan has not been run (the dev server is the user's to start).
