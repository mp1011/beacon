---
status: Ready for Review
subtask_of: plans/december_2026/basic_enemy/plan.md
---

# Player reacts to orc attacks

## Goal
When the orc's attack hitbox touches the player's main hitbox, the player plays the `hurt` animation (from `hero2`). Nothing else happens: no HP, no death.

## Context
- Parent: `plan.md` (Milestone 4). Depends on `04_orc_attacks_player.md`.
- Mirror of `02`: only the orc's secondary hitbox vs the player's main hitbox counts; one swing hurts once.
- The player's `hurt` animation is in `hero2.pixels.json`; see `SelectPlayerAnimation` and `PlayerAnimations` for how animations are chosen and how input is handled during uninterruptible animations.
- Decide in implementation whether the player is briefly input-locked while `hurt` plays; keep it short and do not add kickback unless trivial (not required).

## Requirements
1. An orc attack frame whose secondary box overlaps the player's main hitbox puts the player in `hurt`, played through to the end, then the player returns to normal animation selection.
2. One orc swing hurts the player once.
3. Orc and player bodies overlapping without an attack does nothing.
4. No health is tracked or displayed.

## Implementation Plan
Generalise the attack-vs-body overlap check from `02` so it works in both directions, add a `hurt` branch to player animation selection, and the "already hit this swing" flag on the orc's attack state.

## Testing Plan
- Core test: orc in an attack frame with its box overlapping the player → player animation becomes `hurt`, and after its frames elapse returns to idle.
- Core test: a single swing across several overlapping steps triggers `hurt` once (animation start is not restarted).
- Core test: bodies overlapping while the orc is idle → player animation unchanged.
- Core test: orc attack whose box misses the player → no `hurt`.
- Manual (user): let the orc hit you and see the hurt animation.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `dotnet test Beacon.slnx`, then `scripts/work_dot_bat/run-checks.sh --skip-tests`.
