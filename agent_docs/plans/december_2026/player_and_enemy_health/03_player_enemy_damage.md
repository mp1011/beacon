---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
Allow the player and enemy to hurt eachother.

# Out of Scope
- the player death sequence is not implemented: if the player dies, the level immediately restarts

# Acceptance Criteria
1. The player and the enemy have hitpoints (maximum and current)
    - the orc enemy will have 50 hitpoints
2. Give each actor a DamageStrength property, indicating how many hitpoints are deducted on an attack
    Orc: 6
    Player: 10
3. While an actor is displaying their sprite flash (agent_docs\plans\december_2026\sprite_flash.md), they cannot take additional damage.
4. Hitpoints for all actors can't go below 0 or above their maximum.
5. If the orc's hitpoints falls to zero, it goes into a death state and remains inert for the remainder of the level.
    - a death animation is already provided
    - once dead, an actor no longer collides with other actors, but they will collide with the background

# Research
- The player's hitpoints already exist: `PlayerVitals.Health` / `MaxHealth` (30), shown by the HUD. The orc has none.
- `ResolveAttacks` runs before the orc's state machine in the same step, so a killing hit enters the death state at once.
- The orc sheet's `dead` animation plays once and stops on its last frame.
- `SpawnActors` does not reset health or behavior, so a revived orc (restart, level warp) needs its own reset.

# Decisions (unattended run, recommended options)
- A hit on a flashing actor is ignored entirely: no damage, no hurt state, no kickback, no flash restart. This also matches subtask 05.
- The same swing may still land if its damage frame outlasts the flash.
- A dead orc neither hurts nor can be hit, and does not block or carry the player.
- A level restart and a level change both restore full health and revive the orc. Lights are kept.

# Context
- `src/Beacon.Core/Commands/Animation/HitOrcWithPlayerAttack.cs`, `HurtPlayerWithOrcAttack.cs`
- `src/Beacon.Core/Commands/Behavior/BuildOrcBehavior.cs`
- `src/Beacon.Core/Commands/Movement/MoveBodiesWithoutOverlap.cs`
- `src/Beacon.Core/Commands/Level/StartLevel.cs`

# Implementation Plan
1. `IHitpoints` interface (health, maximum, clamped change, `IsDead`) on `PlayerVitals` and `Orc` (50); `DamageStrength` on `Player` (10) and `Orc` (6).
2. Both hit commands deal damage, skipping a flashing or dead victim.
3. `DeathBehavior` state, reachable from every orc state at top priority, with no way out.
4. `ICollidable.CollidesWithActors`, false for a dead orc.
5. `ResetActors` in `StartLevel`; `RestartLevelOnPlayerDeath` in `ResolveAttacks`.

# Testing Plan
- Core unit tests for each rule above, over hand-built sheets and the real services (`StepSimulationFixture`).

# Still to check by eye
Not seen in the browser (agents do not start the server). A fight with the shipped sheets and level 1 was run headless: five hits kill the orc, five kill the player and restart the level. Publish, serve and confirm the death animation, walking through the dead orc, the hearts losing 6 per hit and the restart.
