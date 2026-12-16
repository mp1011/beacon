---
status: Done
subtask_of: plans/december_2026/dark_levels/plan.md
---

# Dark Level Speed and Sight

## Goal
Near a lit Beacon, enemies move slowly and only notice the player up close. Further into the dark they move faster and spot the player from about a screen away or more.

## Context
- Depends on `01_dark_level_bands_and_hud.md`, whose bands carry `speedMultiplier` and `sightMultiplier`.
- Use the enemy-band lookup added in `02_defense_and_stamina_recovery.md` if it exists. Otherwise add it here; whichever subtask lands first owns it.
- Speeds:
  - Orc: `MoveSpeed`.
  - JawBat: `ChasingSpeed`, drift speed, biting speed and flap boost, as relevant.
- Sight: each enemy's `aggroRangeX` and `aggroRangeY`, checked through `SensePlayer` and the behavior builders.
- Multipliers apply to each enemy's own stats, which stay the baseline. Level 2 is ×1.0.

## Requirements
1. Each enemy's horizontal travel speed each step is its base speed × its current band's `speedMultiplier`.
2. An enemy senses the player only within its aggro ranges × its band's `sightMultiplier`.
3. The multiplied values come from the enemy's current tile every step, so an enemy that walks into a darker band speeds up.
4. Knockback, recoil and bounce velocities are not scaled.
5. The design readme says how speed and sight scale.

## Implementation Plan
Scale at the point of use, in the movement and sensing code, rather than mutating the stored stats, so the base values are never lost.

## Testing Plan
All tests use hand-built test bands.
- Orc behavior: on a band with `speedMultiplier` 0.5, a chasing orc's velocity is half its `MoveSpeed`, and with 2 it is double.
- JawBat: a chasing JawBat's speed scales the same way.
- Sensing: the player is placed just inside the base aggro range.
  - With `sightMultiplier` 0.5 the enemy stays idle.
  - With 1 it aggroes.
  - With 2 it aggroes at 1.5× the base range.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: the orc near the Beacon reacts late and moves slowly.
