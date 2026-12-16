---
status: Done
subtask_of: plans/december_2026/dark_levels/plan.md
---

# Dark Level Defense and Stamina Recovery

## Goal
Enemies near a lit Beacon take extra damage and regain stamina slowly. Deep in the dark they shrug off hits and recover fast, and at Dark Level 5 they cannot be killed and always have full stamina.

## Context
- Depends on `01_dark_level_bands_and_hud.md`, whose bands carry `damageTakenMultiplier` and `staminaRecoveryMultiplier`.
- An enemy's level comes from the tile under its box's centre, the same tile `RegulateEnemyStamina` uses today.
- Damage is dealt in `HitOrcWithPlayerAttack`, `HitJawBatWithPlayerAttack`, `StompEnemy` and `StompJawBat`. Look for any other path that deducts enemy hitpoints, too.
- Stamina recovery is applied in `RegulateEnemyStamina` from `enemy.StaminaRecoveryPerSecond`.
- Level 5 is expressed through numbers, not flags: `damageTakenMultiplier` 0 means no damage, and a huge recovery multiplier refills stamina at once.

## Requirements
1. Every player-to-enemy damage path deducts `round(baseDamage × damageTakenMultiplier)` for the enemy's current level. Choose and document a rounding rule. A multiplier of 0 deals 0 damage, so the enemy can't die from it.
2. Hit feedback, such as the hurt flash and knockback, still plays when the damage rounds to 0, so the player can see the hit was absorbed.
3. Stamina recovers at `StaminaRecoveryPerSecond × staminaRecoveryMultiplier` per second, still capped by the true limit. A very large multiplier fills stamina to the limit within one step.
4. The design readme says how defense and recovery scale.

## Implementation Plan
Add one Core command that gives an enemy's current band, built on `FindDarkLevel` and the enemy's box centre, and share it across the damage paths and `RegulateEnemyStamina` rather than duplicating the tile lookup.

Done as `FindEnemyDarkBand` (the shared lookup) and `DamageEnemy` (scaling for all four damage paths). `FindStaminaLimit` had no other caller and was removed, its band tests moving to `FindDarkLevelTests`. Rounding is to the nearest hitpoint, halves away from zero. No other path deducts enemy hitpoints.

## Testing Plan
All tests use hand-built test bands, never values from the content JSON.
- For each damage path (sword hit and stomp, on the orc and on the JawBat), place the enemy on tiles whose bands have multipliers 2, 0.5 and 0. The enemy's hitpoints drop by the scaled amount. With 0, an enemy on 1 HP survives the hit and the hurt flash still starts.
- `RegulateEnemyStaminaTests`:
  - With a recovery multiplier of 2, stamina after one second is twice what multiplier 1 gives.
  - With a huge multiplier, stamina reaches the limit after a single step.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: the orc takes fewer sword hits to kill near the Beacon than far from it.
