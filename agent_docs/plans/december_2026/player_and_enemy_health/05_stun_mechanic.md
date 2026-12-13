---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
Control whether or not an enemy goes into the "hurt" state when they take damage.

# Acceptance Criteria
1. An actor will still take damage and flash when they take damage even if they don't go into their "hurt" state
2. The player always goes into the "hurt" state when attacked
3. When the player attacks an enemy, there is a percent chance the hit will cause the actor to enter the "hurt" state
    - if the enemy is flashing due to having already been hit, the chance is 0
    - the base probability is determined by a new actor property: "Pain Chance". On the orc, it defaults to 0.2
    - if the player hits the enemy's weak spot, the enemy will ALWAYS go into its hurt state

# Research
- A flashing actor already ignores hits entirely (subtask 03), which covers "the chance is 0 while flashing".
- The player already enters `hurt` on every hit.
- A dead orc is reached by its own transition, so a killing hit needs no pain.

# Decisions (unattended run, recommended options)
- A hit on the weak spot counts even where it reaches past the main hitbox.
- `PainChance` is a property on `IEnemy`; the player has none, as they always enter `hurt`.
- An orc that feels no pain carries on with what it was doing, so its swing can still land.

# Context
- `src/Beacon.Core/Commands/Animation/HitOrcWithPlayerAttack.cs`

# Implementation Plan
1. `IEnemy.PainChance`, 0.2 on `Orc`; register `Random.Shared`.
2. `HitOrcWithPlayerAttack` tests the weak spot as well as the body, and sets the knockback only on a weak spot hit or a passed roll.

# Testing Plan
- Red-green over hand-built frames in `HitOrcWithPlayerAttackTests`, with a fixed `Random` for the roll's threshold.

# Still to check by eye
Not seen in the browser (agents do not start the server). Publish, serve and confirm that most body hits only flash the orc and that head hits always stagger it.
