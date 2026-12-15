---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat Bite

## Goal
When chasing and close to the player with a clear line of sight, the JawBat hops, then dives at the player jaws-first, steering left or right to connect. A hit hurts the player.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (state 3 Bite). Depends on subtasks 01 (damage box on `attack` frame 3) and 04 (Chase).
- Entry: from Chase, when the player is within a bite distance and a straight line from the bat to the player crosses no solid tile. Line-of-sight helpers may exist in the light tracing code (`agent_docs/deep_dives/beacon_light.md`); reuse one if it fits, otherwise write a small tile ray cast.
- On entry: a small upward boost, then no more flapping (gravity takes over). It plays `attack` and holds on frame 3 (`ActorSprite.HoldFrame`) for the rest of the dive. Horizontal steering continues towards the player.
- Exit: contact with the player (damage dealt) or with the ground. Bumping into the ground is subtask 06. Until then, landing may go straight back to Chase or Idle. Contact with the player also goes back to Chase for now. Subtask 06 adds the bounce.
- Damage follows `HurtPlayerWithOrcAttack`: the damage box of the shown frame overlapping the player's hitbox, once per bite, respecting the player's hurt flash. Hard-code a separate `HurtPlayerWithJawBatBite` (no generalizing). The amount is a constant on `JawBat`.
- The bat may need a stamina cost like the orc's attack. Leave it free unless that's simple.

## Requirements
1. Chase → Bite when within bite distance and line of sight is clear. A wall between them prevents it.
2. Bite starts with one small upward boost, then stops flapping and falls, steering towards the player horizontally.
3. `attack` plays to frame 3 and holds there until the bite ends.
4. When the frame-3 damage box overlaps the player, the player takes the bite damage once and plays Hurt with the flash.
5. Bite ends on contact with the player or ground, and returns to Chase/Idle (to be replaced by Bump/Recover in subtask 06).

## Implementation Plan
Add a Bite behavior and its transitions to the bat's graph. Add a line-of-sight query. Add the bite damage command to `ResolveAttacks` next to the orc's.

## Research
- The light tracer's ray walk (`TraceBeaconLight`) is private and built around reflections, so line of sight is its own small command, `CheckLineOfSight`.
- A bite ends while the two boxes still overlap. Entry therefore also requires the bat to be clear of the player and above their head; without that it re-bites on the next step and stays stuck to them.
- Checked headlessly against the shipped sheets and all three levels: the bat bites and connects. A player who stands still is bitten about every 35 fixed steps (0.6 s).

## Testing Plan
- Line of sight: clear across empty tiles; blocked by one solid tile between the bat and the player.
- State machine: in Chase, close, with a clear line → Bite. Close but with a wall between → stays in Chase.
- Bite entry gives an upward velocity; afterwards no flap boosts occur while the animation holds frame 3.
- Simulation: with the bat above and beside a standing player, entering Bite leads to the player losing the bite damage exactly once.
- A player still flashing from an earlier hit takes no bite damage.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: let the bat approach. It swoops down jaws-open and the player is hurt. Standing behind a wall, it does not swoop.
