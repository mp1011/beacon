---
status: Not Started
---

# JawBat spawned on a floor

## Problem
`PlaceOnTile` puts the JawBat's box on the bottom edge of its spawn tile. A `J` directly above a solid tile makes its home height the floor, so Hover keeps touching it and the bat bumps, recovers and drifts down again, over and over. The shipped text levels leave air below the spawn.

**Update 2026-12-23:** touching the floor while hovering no longer bumps it (`gameplay_tweaks/plan.md`), so the loop above is gone; it only hovers along the floor.

## What to look for in a playtest
- Put a `J` directly above a solid tile in a test level (the shipped text levels leave air below it, so this needs a hand edit) and watch it for a few seconds.
- Does it keep touching the floor, bumping, recovering and drifting down again? If so, it is a bug in practice and the options below apply.
- If you never place a `J` that low in the real world, say so and cancel this suggestion.

## Options
- Place a flying enemy in the middle of its spawn tile.
- Or raise `HomePosition` to a minimum height above the ground (`FindGroundBelow`) when it is spawned.
