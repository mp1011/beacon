---
status: Done
subtask_of: plans/december_2026/scittertooth_enemy/plan.md
---

# Scittertooth in the test map

## Goal
Opening `/enemy_test/Scittertooth` shows one Scittertooth per Dark Level band, standing on raised platforms. The player can hit, stomp, recoil and kill them, and knock them off a ledge.

## Context
- Parent: `plans/december_2026/scittertooth_enemy/plan.md`.
- Follow "A new kind" in `agent_docs/deep_dives/enemy_behavior.md`; the Orc is the closest model.
- The kind interface in `plans/agent_suggestions/enemy_kind_interface.md` is not built, so per-kind commands and their loops are expected. Reuse the Orc's commands where that needs little change.
- `BuildEnemyTestMap` currently builds a flat hallway shared by all enemies. The user chose to add ledges for every enemy, so it will no longer look exactly like Test Map #3.
- The test URL is served from a static page per enemy under `src/Beacon.Web/wwwroot/enemy_test/`.

## Requirements
1. A `scittertooth` kind and type exist, with a stats file, an unused marker and colour, and embedded content.
2. It is drawn with its sheet, stands still playing `idle`, and shows in the hitbox view.
3. Sword hits and stomps damage it and flash it. Stomps bounce the player, and its body is solid to the player.
4. A weak spot hit recoils it away from the player; any other hit does not. The recoil can carry it off a ledge, and it then falls.
5. Each `idle` frame in `scittertooth.pixels.json` has a weak spot on the head, in line with the `walk` frames.
6. With no health left it plays `dead` and stays down. It respawns under the existing rules.
7. `/enemy_test/Scittertooth` loads its test map, and right alt + R restarts it.
8. In every enemy's test map, each enemy starts on a platform with a drop on both sides. The player can climb back up from every drop, and each enemy is still in its own Dark Level band.

## Implementation Plan
- Build the graph with standing Idle, Hurt and Dead only; later subtasks add the rest.
- Leave enough headroom over the platforms for the JawBat to hover and for the player to jump (68px).
- Update `02_project_structure.md` for new files, and the test map paragraph wherever it is described.

## Testing Plan
- A sword hit on the weak spot lowers its health and moves it away from the player; a hit elsewhere lowers its health and leaves it in place.
- Recoiled beside a ledge, it ends up below the platform.
- A falling player who lands on it bounces and damages it.
- At zero health it stays dead and takes no more hits.
- The built test map has one enemy per band, each standing on ground with a drop to both sides within its platform's width.
- Tests set their own tuning; none pins a value from the content JSON.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh` passes.
- The user publishes, opens `/enemy_test/Scittertooth`, and knocks one off its platform. They also check that the Orc and JawBat maps still play well.
