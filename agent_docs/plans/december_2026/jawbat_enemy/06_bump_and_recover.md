---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat Bump and Recover

## Goal
When the JawBat hits a solid tile, for example by diving into the floor, it recoils (playing `hurt` without losing health), bounces up, then climbs back to a safe height and resumes idling.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (states 4 Bump and 6 Recover). Depends on subtask 05 (Bite).
- Tile contact is reported by the movement code on `Collision` (see `tile_collision_and_movement.md`). Bump is entered from any flying state (Idle, Chase, Bite) when the bat touches a solid tile, with Bite into the ground the common case. Decide whether merely brushing a wall while chasing counts. The plan says "hits a solid tile".
- Bump: play `hurt` (no damage, no flash), get an upward bounce, then go to Recover once the animation ends.
- Recover: `TargetPosition` is set to some distance above the ground below the bat. No obstacle avoidance. The bat plays `flying` and climbs. When it reaches that height it goes to Idle.
- Also replace subtask 05's temporary Bite exits: hitting the ground → Bump, and biting the player → Recover. Confirm against the parent plan; it only states the ground case, so Recover after a successful bite is a sensible default.
- Subtask 07 (Hurt) reuses this bounce-then-Recover sequence, so keep it shareable.

## Requirements
1. Touching a solid tile while flying or biting enters Bump.
2. Bump plays `hurt`, deals no damage and shows no flash, and bounces the bat upward.
3. When Bump ends, the bat enters Recover.
4. Recover targets a fixed height above the ground beneath the bat, plays `flying`, and goes to Idle on reaching it.
5. A bite that lands on the player leads to Recover rather than straight back to Chase.

## Research
- **Brushing walls:** does not count while hovering or chasing; only the floor bumps it then. Any tile bumps it during a bite. Counting walls in Hover would loop: it drifts into the wall, bumps, recovers and drifts into it again. This narrows Requirement 1 ("touching a solid tile while flying") for walls and ceilings.
- **Bite exits:** ground (or wall, ceiling) goes to Bump; a landed bite, or running into a still-flashing player, goes to Recover.
- **Ceilings:** Recover also ends on hitting one, or a low ceiling would hold the bat in Recover for good.
- **Pits:** everything outside the map's regions is solid, so the ground search ends at the map bottom with no special case.
- **Timing:** the bounce lasts about 24 steps and the shipped `hurt` about 40, so it rests on the floor briefly before climbing. `JawBat.BumpBounce` tunes it.

## Implementation Plan
Add Bump and Recover behaviors and their transitions. Add a small command finding the ground height below a point (the first solid tile downwards) for Recover's target.

## Testing Plan
- A bat in Bite stepped until it reaches the floor enters Bump, its health is unchanged, and it has upward velocity.
- When Bump's animation finishes, the state is Recover. Recover's target Y is the ground below minus the recover height.
- Simulation: from Recover near the floor, after enough steps the bat is at about the target height and in Idle.
- Ground finder: returns the top of the first solid tile below a point. With no solid tile below (a pit), it falls back sensibly, for example to the map bottom.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: dodge a bite so the bat hits the floor. It flinches, bounces, climbs back up and resumes hovering. After a successful bite it also climbs away.
