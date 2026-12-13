---
status: Not Started
---

# Stamina Recovery by tile

## Goal
Enemies recover stamina at a rate that depends on the tile they stand on, as `stamina_mechanic.md` describes ("Stamina Recovery" property of the tile).

## Context
`enemy_stamina_system` (December 2026) shipped a flat per-enemy rate (`IEnemy.StaminaRecoveryPerSecond`, applied by `RegulateEnemyStamina`) and the tile Stamina Limit as stepped bands in `src/Content/stamina_bands.json`. See the Stamina section of `agent_docs/deep_dives/enemy_behavior.md`.

## Requirements
1. Recovery per second depends on the tile's light distance, configured alongside the stamina bands so it can be tuned in JSON.
2. The design does not say whether the rate replaces or scales the enemy's own rate; decide with the user.

## Implementation Plan
Likely a `recovery` field per band, combined with the enemy's rate in `RegulateEnemyStamina`.

## Testing Plan
`RegulateEnemyStaminaTests`: recovery over one second differs between a near and a far band, with hand-built bands.

## Verification Plan
`dotnet test Beacon.slnx`.
