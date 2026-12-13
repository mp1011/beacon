---
status: Done
subtask_of: plans/december_2026/player_and_enemy_health/plan.md
---

# GOAL
If the player lands on top of an enemy, they should not be able to stand their. Have them bounce off and cause a small amount of damage.

# Detail
- "stomping" on an enemy does only a single hitpoint of damage and never causes the enemy to enter its Hurt state
- the player should bounce off such that they cannot continue to bounce on the same enemy

# Research
- `SeparateBodies` already leaves a player who came down on the orc resting on its head (`BoxBottom == BoxTop`), so a stomp is that resting contact after the bodies have moved.
- Player horizontal velocity is rewritten from input every step, and a released jump key caps rising speed, so the bounce must be exempt from both.
- A dead orc does not collide with actors, so it cannot be stomped.

# Decisions (unattended run, recommended options)
- The bounce goes up and away from the orc's centre (backwards if dead centre). Horizontal input is ignored until the player lands.
- Landing on the orc again before touching the floor (a wall behind the player) bounces the other way, over the orc.
- A stomp deducts 1 hitpoint and flashes the orc like any hit (subtask 05). A flashing orc still bounces the player but takes nothing.

# Context
- `src/Beacon.Core/Commands/Movement/MoveActors.cs`, `SetPlayerHorizontalVelocity.cs`, `CutPlayerJump.cs`
- `src/Beacon.Core/Commands/Level/ResetActors.cs`

# Implementation Plan
1. `Player.StompBounceDirection` (0 when not bouncing), `StompBounceSpeed`, `StompDamage`.
2. `StompEnemy` Command, run by `MoveActors` after the bodies move.
3. Horizontal velocity and jump cut respect the bounce; `ResetActors` clears it.

# Testing Plan
- Core unit tests per rule, plus a `StepSimulation` test that drops the player onto the orc while steering into it.

# Still to check by eye
Not seen in the browser (agents do not start the server). Stomps were played out headless through `StepSimulation`, including with a wall behind the player. Publish, serve and confirm that the bounce height and distance feel right and that the orc only flashes.
