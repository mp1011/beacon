---
status: Done
---

# GOAL
Implement the "Stamina" system to control what actions an enemy can perform.

# Reference
- agent_docs\documentation\design_documents\monster_difficulty_scaling\stamina_mechanic.md


# Acceptance Criteria
1. The existing Orc enemy now has a stamina cost for its attack, and cannot attack if it lacks stamina
2. When hitboxes are displayed via Right Alt+H, show enemy current and max stamina as numbers floating above
3. Total stamina increases with distance to the light source, according to the design document
# Decisions (user interview, 2026-12-12)
- **Direction:** the Stamina Limit **increases** with distance from the Beacon (acceptance criterion 3 was worded backwards). Near the Beacon an enemy is capped low; in the dark it reaches its native maximum. This matches the core loop: harder further from light.
- **Limit curve:** stepped bands by light distance, read from a JSON file (`src/Content/stamina_bands.json`) so they can be tweaked without code changes.
- **Spend:** the state's cost is deducted once, when the state is entered.
- **Recovery:** a flat per-enemy rate for now. Per-tile Stamina Recovery is not part of this pass.
- **Orc numbers (placeholders):** native max 100, attack costs 40, recovers 20 per second.
- **Follow-up:** the orc's stamina numbers (max, recovery, per-action costs) live in `src/Content/orc.stamina.json` rather than constants, for easier tweaking. State nodes name an action (`EnemyActions`); the cost is looked up on the enemy.

## Context
- `RunBehavior` already gates transitions on `StaminaCost`; nothing spends or restores it (`agent_docs/deep_dives/enemy_behavior.md`).
- A tile's "light value" (distance) follows `MeasureTileBrightness`: an empty tile uses its traced light path (`LightMap.PathLengthAt`, +∞ when unreached), and a solid tile uses its straight-line distance to the Beacon. That rule moves into `MeasureLightDistance` so the brightness and stamina code share it.
- The hitbox view is `DiagnosticsState.ShowHitboxes`, drawn by `DrawHitboxView` with the boxes from `ListHitboxViewBoxes`.

## Implementation Plan
1. `MeasureLightDistance` (Core, Commands/Light): the tile distance rule above. `MeasureTileBrightness` uses it.
2. `StaminaBands` model (Models/Behavior) holds a list of `StaminaBand(float? UpToDistance, int Limit)`. `ParseStaminaBands` reads `{ "bands": [ { "upToDistance": 20, "limit": 40 }, ..., { "limit": 200 } ] }`. Bounds must ascend, and only the last band may leave out `upToDistance`; otherwise it throws `FormatException`.
3. `FindStaminaLimit`: a tile's Stamina Limit is the first band whose bound is at least the tile's light distance (or that has no bound). Beyond every bound, the last band applies. With no bands, there is no limit (`int.MaxValue`).
4. `IEnemy` gains `Stamina` (settable), `MaxStamina` (native), `StaminaLimit` (true limit where it stands), `StaminaRecoveryPerSecond` and `StaminaRecoveryProgress`.
5. `RegulateEnemyStamina`: finds the tile under the enemy's box centre and sets `StaminaLimit = min(MaxStamina, tile limit)`. It recovers `StaminaRecoveryPerSecond` spread over the 60 fixed steps of a second, never above the limit, and cuts stamina down to the limit. `RunOrcBehavior` runs it before the state machine.
6. `RunBehavior` deducts a state's cost when entering it. The orc's Attack node costs `Orc.AttackStaminaCost`.
7. The orc starts, and respawns (`SpawnActors`), at full native stamina.
8. Web: `LoadStaminaBands` reads the embedded `stamina_bands.json` at startup. `ListHitboxViewLabels` lists `"current/limit"` above the orc's box while the hitbox view is on, and `DrawHitboxView` draws it.

## Testing Plan
- `MeasureLightDistanceTests`: the path length for an empty tile, straight-line for solid, +∞ for an unreached empty tile.
- `ParseStaminaBandsTests`: bands in order; rejects descending bounds and an open band that isn't last.
- `FindStaminaLimitTests`: band picked by distance at and past a bound, an unreached tile gets the far band, and no bands means no limit.
- `RegulateEnemyStaminaTests`: the limit is the lower of native and tile values; stamina is lost when the limit drops; recovery of N per second over 60 steps; no recovery past the limit.
- `RunBehaviorTests`: entering a state spends its cost.
- `RunOrcBehaviorTests`: an orc without enough stamina does not swing; with enough, one swing spends the attack cost.
- `SpawnActorsTests`: spawning refills the orc's stamina.
- Web `ListHitboxViewLabelsTests`: the label text and position above the orc; nothing while the view is off. `LoadStaminaBandsTests`: the embedded file parses.
- No test pins the shipped band values or the orc's tuning numbers; tests build their own bands and derive from constants.

## Verification Plan
- `dotnet build Beacon.slnx`, `dotnet test Beacon.slnx`, `scripts/work_dot_bat/run-checks.sh --skip-tests`.
- Manual (user): Serve, press Alt+H, and watch the orc's `current/limit` label. It swings once near the Beacon, then waits to recover.
