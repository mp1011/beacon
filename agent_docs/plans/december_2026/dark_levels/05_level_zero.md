---
status: Done
subtask_of: plans/december_2026/dark_levels/plan.md
---

# Dark Level 0: Beacon Kill Radius and Repulsion

## Goal
Enemies cannot reach a lit Beacon. Very close to it they die instantly. Elsewhere in Dark Level 0 they are pushed away from it and cannot attack.

## Context
- Depends on `01_dark_level_bands_and_hud.md`. Level 0's band has `staminaLimit: 0`, which already locks stamina at 0 through the existing stamina regulation, so the enemy can't attack.
- The interview chose a separate `killDistance`, a light distance smaller than level 0's `upToDistance`. Put it in `dark_level_bands.json` at the top level, beside `bands`.
- Death must go through each enemy's normal death path (the JawBat falls). A respawn from `04_respawn.md` uses the band at the death spot; level 0 should have `respawnHpLimit` 0.
- "Away from the Beacon" needs a direction:
  - Option A: from the nearest lit Beacon's position to the enemy.
  - Option B: towards neighbouring tiles with a greater light distance (`MeasureLightDistance`), which respects walls.
  - Prefer B if it is cheap. Otherwise use A and document the choice.

## Requirements
1. The parser reads and validates `killDistance` (≥ 0 and below level 0's bound).
2. An enemy whose centre tile has a light distance of `killDistance` or less dies at once, whatever its hitpoints and however damage is scaled.
3. An enemy elsewhere in level 0 gets a push velocity away from the Beacon every step, as long as it stays in level 0. It cannot attack because its stamina stays at 0.
4. An enemy outside level 0 gets no push.
5. The design readme describes the kill radius and the repulsion, and so does the "Current state" paragraph of `01_overview.md`.

## Implementation Plan
- Add a per-step Core command for level 0 effects, run for each enemy before its behavior.
- Make the push strength a config value. It should be strong enough to beat the enemy's own walking or flying speed.

## Testing Plan
All tests use hand-built test bands, a test light map and a test `killDistance`.
- Kill radius:
  - An orc at full HP placed within `killDistance` is dead after one step.
  - A JawBat there starts its death fall.
  - An enemy just outside `killDistance` is alive.
- Repulsion:
  - An orc in level 0, outside the kill radius and walking toward the Beacon, ends a few steps further from the Beacon (greater light distance) than it started.
  - An orc in level 1 gets no push.
- Attack lock: an orc in level 0 next to the player never starts an attack over N steps.
- Parser: a `killDistance` that is negative or not below level 0's bound throws `FormatException`.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: lure the orc toward the Beacon, and it is pushed back or dies at the Beacon's edge.

## Implementation Notes
- Direction is option B (neighbouring tile with the greater light distance), per axis. A walker is pushed sideways only and is held still when neither side leads away.
- The push runs *after* each enemy's behavior, not before as planned: behaviors overwrite `Velocity.X` every step. The kill still runs before it.
- Shipped values: `killDistance` 4, `pushSpeed` 384. Neither has been tuned in play.
- A JawBat in level 0 has no stamina to flap, so it drops into Rest and is pushed along the ground.
- The push also overrides kickback in level 0.
- Manual verification (lure the orc toward the Beacon) has not been done.
