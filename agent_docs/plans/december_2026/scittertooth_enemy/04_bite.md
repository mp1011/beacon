---
status: Done
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# Scittertooth bite

## Goal
When the player is close, the Scittertooth stops and bites, hurting them. This works from Dark Level 1 up.

## Context
- Parent: `plans/december_2026/scittertooth_enemy/plan.md`. Depends on 03.
- The Orc's attack, cooldown and `HurtPlayerWithOrcAttack` are the model.
- The `attack` damage hitboxes reach only a pixel or two past where the two solid bodies touch, so bites may miss. If so, they need widening in the sheet.
- Level 1 caps stamina at 40, and level 0 at 0.

## Requirements
1. It bites when the player is within bite range, from Idle or Chase, if it has the stamina. The bite costs stamina set in its stats file.
2. It faces the player and stands still for the whole bite. Any remaining slide must not carry it off a ledge.
3. The bite's damage hitbox hurts the player once per bite, and not while they are flashing from an earlier hit.
4. A cooldown separates bites.
5. A weak spot hit interrupts the bite, and an interrupted bite deals no damage.
6. It bites at level 1 without chasing. At level 0 it does not bite.

## Implementation Plan
- Reuse `MeleeAttackBehavior` and `CooldownBehavior`, with the shared stamina action `attack`.
- Check bite range against the real sheet, with the bodies touching.

## Testing Plan
- A standing player touching it loses the bite damage exactly once per bite.
- With the stamina limit below the cost, it never bites.
- Its position does not change between the start and end of a bite begun at rest.
- Hit on the weak spot before its jaws close, it recoils and the player loses no health.
- The shipped sheet's bite can reach a player touching it on either side.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- The user gets bitten by the level 1 enemy in `/enemy_test/Scittertooth`, and checks that the bite's reach looks fair.
