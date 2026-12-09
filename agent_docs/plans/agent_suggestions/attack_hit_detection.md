---
status: Not Started
---

# Attacks hit things with the secondary hitbox

## Goal
The player's sword damages or knocks back what it touches.

## Context
- `PlaceSecondaryHitbox` already gives the sword box in world pixels for the shown frame; only the hitbox view uses it. See `deep_dives/sprite_animation.md`.
- Only the dummy test NPC exists to be hit; monsters are design documents only.

## Requirements
1. Decide what a hit does and whether one swing can hit the same target twice.
2. Test the sword box against actor boxes each fixed step of an attack.
