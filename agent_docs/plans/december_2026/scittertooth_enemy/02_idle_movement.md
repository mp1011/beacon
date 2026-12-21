---
status: Done
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# Scittertooth idle movement

## Goal
Left alone, the Scittertooth alternates between standing and pacing around its platform, with visible weight when it changes direction, and never walks off the edge.

## Context
- Parent: `plans/december_2026/scittertooth_enemy/plan.md`. Depends on 01.
- `IWalker.Walk` sets the sideways speed at once, and no enemy checks for ledges yet. Both gradual speed and the ledge check are new.
- Speed is scaled by the Dark Level (up to 1.25), which lengthens the stopping distance.
- Knockback and `RepelEnemyFromBeacon` set the speed themselves and must keep doing so.

## Requirements
1. Idle alternates between standing (`idle`) and pacing (`walk`) for random lengths of time and in random directions.
2. Its speed changes gradually, by an acceleration in its stats file. To reverse it slows to a stop, then speeds up the other way.
3. It brakes in time to stop before a ledge, at every speed multiplier, then pauses or turns around.
4. It turns around at a wall.
5. Ledge avoidance does not stop recoil or the Beacon's push from moving it over an edge.
6. After falling, it paces on the ground where it lands.

## Implementation Plan
- Make the gradual walk and the ledge check separate, reusable commands that do not depend on the Scittertooth.
- The ledge check looks ahead by the distance needed to stop from the current speed, plus a small margin.
- Take randomness from the injected `Random`, as `HitOrcWithPlayerAttack` does. State lives on the enemy, and whatever changes during play is cleared by `Revive`.
- `IdleBehavior` is shared with the Orc, so add a new behavior instead of changing it.

## Testing Plan
- Simulated for several minutes on a platform, with several random seeds and every speed multiplier in use, its feet never leave the platform.
- When reversing, its speed passes through zero over several steps and never jumps from one direction to the other.
- Over a long run it both stands and paces, in both directions.
- Beside a wall it turns and walks away.
- Knocked back at an edge, it falls.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- The user watches it pace in `/enemy_test/Scittertooth` and checks that the sliding looks right.
