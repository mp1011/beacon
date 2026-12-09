---
status: Ready for Review
subtask_of: plans/december_2026/basic_enemy/plan.md
---

# Orc plays its attack animation when near the player

## Goal
When the orc is close enough to the player, it stops walking and plays its `attack` animation (with its weapon hitbox visible in the hitbox view), repeating while the player stays close.

## Context
- Parent: `plan.md` (Milestone 3, last bullet). Depends on `03_orc_chases_player.md`.
- `orc.pixels.json` `attack` frames already carry `secondary_hitbox`es. This subtask only triggers and plays the animation; damage reaction on the player is `05`.
- Attack range ≈ 1.5 tiles horizontally, same vertical band; tunable constant. The attack is not interrupted by the player leaving mid-swing, and has a short cooldown (a few steps in `idle`) so it does not chain with zero gap.
- No stamina mechanic.

## Requirements
1. Within attack range of the player, the orc plays `attack` once through and faces the player at the start of the swing.
2. After the swing it re-evaluates: still in range → attacks again after a short cooldown; otherwise chases or idles per `03`.
3. While attacking the orc does not move.
4. The attack hitbox is shown in the hitbox view on the right frames.

## Implementation Plan
Extend the orc driving command with an attack state (a simple enum on the orc), reusing the animation playback used by the player. Cooldown measured in fixed steps.

## Testing Plan
- Core test: player within attack range → orc animation becomes `attack`, orc X unchanged during the swing.
- Core test: after the swing finishes with the player still in range, orc re-attacks after the cooldown and not before.
- Core test: player leaves range after the swing → orc switches to `walk`/`idle`.
- Core test: at the frames with a secondary hitbox, `PlaceSecondaryHitbox` for the orc returns a box on the facing side (mirrored when facing left).
- Manual (user): stand near the orc and watch it swing.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `dotnet test Beacon.slnx`, then `scripts/work_dot_bat/run-checks.sh --skip-tests`.
