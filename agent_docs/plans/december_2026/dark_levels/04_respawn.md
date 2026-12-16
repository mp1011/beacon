---
status: Done
subtask_of: plans/december_2026/dark_levels/plan.md
---

# Dark Level Respawn

## Goal
Weak enemies killed in the dark come back once the player has moved well away, and deeper darkness brings back tougher ones. Enemies killed near a Beacon stay dead.

## Context
- Depends on `01_dark_level_bands_and_hud.md`, whose bands carry `respawnHpLimit`.
- Design: `agent_docs/documentation/design_documents/monster_difficulty_scaling/respawn_mechanic.md`.
- Today the orc and the JawBat die for good; the JawBat falls to the ground first. `RestartLevelOnPlayerDeath` resets a level.
- Decisions from the interview:
  - The band is the one at the **death spot**, not the player's.
  - "Two screens away" means the death spot is outside the camera view **plus a one-screen margin**.
  - The enemy respawns **at its death location**.

## Requirements
1. When an enemy dies, record its death position: where it finally comes to rest, after the JawBat's fall.
2. The enemy respawns when:
   - it is dead,
   - its max HP is **less than** the `respawnHpLimit` of its death tile's band, and
   - its death spot lies outside the camera rectangle expanded by one view width and one view height on each side.
3. A respawned enemy:
   - is placed at its death position,
   - has full hitpoints and full stamina (subject to its band's limit), and
   - starts in its normal idle or start state, with no leftover hurt, knockback or death state.
4. An enemy whose max HP is not below the limit stays dead. A band with `respawnHpLimit` 0 never respawns anything.
5. An enemy can die and respawn any number of times.
6. The design readme, `respawn_mechanic.md` and the "Current state" paragraph of `01_overview.md` describe respawn.

## Implementation Plan
- Add a per-step Core command that checks dead enemies in the roster against the camera.
- Put a reset onto each enemy type, or onto `IEnemy`, so that respawn doesn't duplicate the load-time setup.
- Check how a dead enemy is drawn and collided with, so that it reappears cleanly when it comes back.

## Testing Plan
Tests use hand-built test bands and a test camera.
- An orc is killed on a tile whose band limit is above its max HP:
  - with the camera over the death spot, it stays dead;
  - after the camera moves past the margin, it is alive at the death position, with full HP and in its start state.
- The same orc killed where the limit is at or below its max HP stays dead after the camera moves away.
- The death spot is just inside the margin, then just outside it: the enemy is dead in the first case and alive in the second.
- A JawBat that dies mid-air respawns where it landed, not where it was hit.
- An enemy respawns, is killed again and respawns again.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: kill the JawBat far from the Beacon, walk a few screens off and back, and the JawBat is there again.

## Research
- A dead enemy stays in the roster and keeps being simulated, so where it lies is its death position; `Collision.IsGrounded` says it has come to rest. No separate record is needed.
- `FindEnemyDarkBand` already gives the band under an enemy's box centre.
- `ResetActors` resets enemies field by field; `SpawnActors` then replaces them.
- A JawBat's home is where it was spawned. Hovering at a home on the floor would make it bump the floor over and over.

### Decisions
- The "death spot" tested against the camera is the enemy's origin.
- A respawned JawBat takes off with one flap, and its new home is `recoverHeight` above the death spot.

### Design
- `IEnemy.Revive()` clears everything an enemy gathered since it spawned (shared with `ResetActors`); `IEnemy.Respawn()` revives it where it lies and settles it the way its kind needs.
- `RespawnDeadEnemies` (Core, `Commands/Level`) runs at the end of `StepSimulation`, after the camera has moved.
