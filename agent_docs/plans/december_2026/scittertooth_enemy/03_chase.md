---
status: Done
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# Scittertooth chase

## Goal
From Dark Level 2 up, the Scittertooth comes after a player it can see and waits at the ledge if it can't reach them. At level 1 it ignores them.

## Context
- Parent: `plans/december_2026/scittertooth_enemy/plan.md`. Depends on 02 (gradual walk and ledge check).
- `SensePlayer` scales both sight ranges by `SightMultiplier`, which `ScaleEnemyToDarkBand` sets from the shared bands (0.5 at levels 0 and 1).
- The user chose a per-enemy override so that the Orc and JawBat do not change.
- The vertical range is scaled too. At about 0.1 it is only a few pixels, so check that a player on the same floor is still seen.

## Requirements
1. It goes from Idle to Chase when the player is in sight, and back when they are not.
2. Chase moves toward the player with the gradual walk, so it overshoots a little when they jump over it.
3. At a ledge between it and the player it stops and waits, facing them. It moves again when the player is on the other side.
4. An enemy's stats file may list sight multipliers per Dark Level. A listed level replaces the shared value; the others use the shared one.
5. The Scittertooth's level 1 override cuts its sight to its bite range (about 0.1), so it does not chase there.

## Implementation Plan
- Parse the override as an optional section, rejecting negative numbers and unknown levels as the other stats parsers do.
- `ScaleEnemyToDarkBand` uses the enemy's override when there is one.
- Chase should not flicker between walking and waiting at a ledge.

## Testing Plan
- A player within sight is approached; one beyond it is not, and leaving its sight ends a chase.
- With a gap between them it stops on the platform, stays there for several seconds, and leaves when the player moves to its other side.
- With an override for one level, its sight changes on that level only, and an enemy without overrides is unaffected.
- With sight cut to bite range, a player just outside it is not chased.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- In `/enemy_test/Scittertooth`, the user sees the level 1 enemy ignore them and the level 2 enemy chase and stop at its edge.
