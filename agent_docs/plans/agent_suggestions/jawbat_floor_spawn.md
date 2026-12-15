---
status: Not Started
---

# JawBat spawned on a floor

## Problem
`PlaceOnTile` puts the JawBat's box on the bottom edge of its spawn tile. A `J` directly above a solid tile makes its home height the floor, so Hover keeps touching it and the bat bumps, recovers and drifts down again, over and over. The shipped text levels leave air below the spawn.

## Options
- Place a flying enemy in the middle of its spawn tile.
- Or raise `HomePosition` to a minimum height above the ground (`FindGroundBelow`) when it is spawned.
