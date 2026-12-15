---
status: Ready for Review
subtask_of: plans/december_2026/enemy_generalization/centralized_enemy_stats.md
---

# Research: remaining hard-coded constants and stray JSON

## Goal
The developer has a decided list of which other hard-coded game constants and non-Content JSON files move into `src/Content/Config`, and which stay.

## Context
Candidates seen: enemy tuning consts on `Orc` (`MoveSpeed`, `AggroRangeX/Y`, `AttackDistance`, `SwingCooldownSteps`, `DefaultPainChance`) and `JawBat` (flap, drift, chase, bite and bump values), `Player` movement and `StompDamage`/`DamageStrength`, and `src/Beacon.Web/Levels/level01.layers.json` (not a sprite sheet, outside Content). The goal file says to decide these with the developer, so this is a research-and-decide task.

## Requirements
1. Produce a written inventory (appended to this file) of every non-sprite-sheet JSON file outside `src/Content` and every tunable game constant, with a recommendation each.
2. Ask the developer to choose for each; record the decisions.
3. Register one follow-up plan per accepted move (`plan-status.sh add`).

## Implementation Plan
Grep for `const`/`static readonly` numeric values in Core models and for `*.json` outside Content; group by actor; propose.

## Testing Plan
No code changes; the deliverable is the decision record and follow-up plans.

## Verification Plan
Follow-up plans exist and are registered; developer sign-off recorded in this file.

## Inventory (research, unattended run)

### Non-sprite-sheet JSON outside `src/Content`
| File | Kind | Recommendation |
|---|---|---|
| `src/Beacon.Web/Levels/level01.layers.json` | Level data (tile layers) | **Move** to `src/Content/Levels/` (or similar) so all content lives under Content; low risk, loader path change only. |
| `.claude/settings.json`, `global.json` | Tooling config | Stay. |
| `agent_docs/*_baseline.json` | Tooling baselines | Stay. |

### Tunable constants
| Actor / file | Constants | Recommendation |
|---|---|---|
| `Orc` | `MoveSpeed`, `AggroRangeX/Y`, `AttackDistance`, `SwingCooldownSteps`, `DefaultPainChance` | **Move** to `orc.stats.json` (stamina/stats file exists; extend it). |
| `JawBat` | `FlapBoost`, flap durations, `PixelsPerFlapStep`, `DriftSpeed/Range`, `ChasingSpeed`, `HeightAbovePlayer`, `OffsetBesidePlayer`, `AggroRangeX/Y`, `BiteRange/Hop`, `BitingSpeed`, `BumpBounce`, `RecoverHeight` | **Move** to `jawbat.stats.json` (covered by plan 02). **Stay** as code: `FlapFrame`, `BiteFrameDuration`, `BiteHoldFrame` (sprite-frame indices tied to the sheet; consider sprite JSON instead). |
| `Player` | `MoveSpeed`, `JumpHeight`, `Acceleration`, `Deceleration`, `ReleasedJumpSpeed`, `CoyoteSteps`, `JumpBufferSteps`, `StompBounceSpeed`, `StompDamage` | **Move** to `player.stats.json` (feel-tuning benefits most from data-driven iteration). |
| `PlayerVitals` | `MaxLightCharges`, `HitpointsPerHeart` | Optional move to `player.stats.json`; `HitpointsPerHeart` is a HUD/unit constant → **stay**. |
| `KnockbackBehavior` | `KnockbackSpeed`, `KnockbackSteps` | **Move** (shared; per-actor stats later). |
| `ActorSprite` | `HurtFlash*` | Stay (rendering). |
| `DummyTestNPC` | all | Stay (test fixture). |
| `BeaconLighting.StepsRequired`, `LightMap.FalloffRadius` | lighting | Optional `Config/lighting.json`; recommend **stay** for now. |
| `Camera` deadzone/follow, `ScreenLayout`, `TileMap`, `TileRegion`, `TileSheet`, `FixedStepAccumulator`, `SpriteSheet.DefaultFrameDuration` | engine invariants | **Stay**. |


## Decisions (unattended run — recommendations adopted provisionally; developer sign-off pending at review)
- level01.layers.json → move: plan `04_move_level_json_to_content.md`
- Player stats → move: plan `05_player_stats_file.md`
- Orc/JawBat tuning consts → move: plan `06_enemy_tuning_consts_to_stats.md`
- KnockbackBehavior consts → move: plan `07_knockback_consts_to_config.md`
- Lighting consts, Camera/engine invariants, ActorSprite HurtFlash, DummyTestNPC, HitpointsPerHeart, JawBat frame indices → stay in code.
Reject or adjust any of these at review; unwanted plans can be cancelled.
