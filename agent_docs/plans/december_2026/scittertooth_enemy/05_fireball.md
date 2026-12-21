---
status: Done
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# Scittertooth fireball

## Goal
From Dark Level 3 up, a Scittertooth that sees the player from afar shoots a fireball that flies straight and explodes on what it hits. At level 4 it does so often.

## Context
- Parent: `plans/december_2026/scittertooth_enemy/plan.md`. Depends on 04.
- This is the game's first projectile, so its model, movement, drawing and cleanup are all new.
- `CheckLineOfSight` (`Commands/Level`) finds solid tiles between two points.
- The damage hitboxes on the `attack` frames must do nothing during a shot.
- The crouching player's hitbox is 24px tall and the mouth is lower than that. The user will adjust the height in game, so crouching is not expected to work with the first value.
- Level 5 refills stamina at once, so stamina alone does not limit the rate there.

## Requirements
1. From Chase, including while waiting at a ledge, it shoots when the player is 5-10 tiles away, roughly level, with no solid tile between, and it has the stamina. The 10 tile limit does not grow with the level's sight multiplier.
2. It faces the player, stands still, and plays `attack` with a longer windup than the bite. The fireball leaves on the open-jaw frame.
3. A weak spot hit during the windup cancels the shot.
4. The fireball flies horizontally at a constant speed, playing `small_flying` and facing the way it goes.
5. On a solid tile or the player it stops and plays `small_impact` once, then disappears. The explosion itself does no damage.
6. It damages the player once. A player still flashing from an earlier hit loses no health, but it still explodes.
7. It passes through enemies, and the sword does nothing to it.
8. Fireballs are removed when the level restarts or changes, and when they leave the loaded tiles.
9. Fireball cost, damage, speed, height, range, windup and cooldown are in the stats file.
10. Level 2 never shoots. Level 3 shoots about every 3.5 seconds. Level 4 shoots twice quickly, then about every 1.5 seconds.

## Implementation Plan
- Keep the projectile free of Scittertooth details: it carries its own speed, damage and sheet.
- Add a `fireball` action to `EnemyActions`.
- Show the fireball's hitbox in the hitbox view, which the user needs for adjusting its height.
- Measure the shot rate against the shipped config by running it, not in a test that pins its values.
- Update `enemy_behavior.md` (graph, projectiles, sight override), the current state paragraph of `01_overview.md`, and `02_project_structure.md`.

## Testing Plan
- A player far away and level is shot at; one closer than the minimum, behind a wall, or well above is not.
- With the stamina limit below the cost it never shoots. With a higher limit and recovery it shoots more often than with a lower one.
- The fireball hurts a player in its path once and explodes; a player whose hitbox is below its path is missed.
- It explodes on a wall, and passes another enemy without effect.
- A player touching the enemy during a shot is not hurt by the bite hitbox.
- Restarting the level leaves no fireballs.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- The user compares levels 2, 3 and 4 in `/enemy_test/Scittertooth`, then adjusts the fireball height until crouching avoids it and standing does not.
