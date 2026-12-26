---
status: Ready for Review
---

# GOAL
Add support for slanted tiles.

# Acceptance Criteria
1. New tile types are available: 
    - slant_floor
    - slant_ceiling
    - slant_floor_platform
2. If any of these modes are selected, two new tile properties are available: left_y and right_y.
    - these are values from 1.0 (top) to 0.0 (bottom)
3. for a "slant_floor" tile or "slant_floor_platform" tile , the two positions indicate the position of the "floor" on the left and right edge, which is interpolated for the rest of the X axis
    - the "slant_ceiling" behaves in a similar way except the positions represent the location of the ceiling
4. slant_floor_platform also acts like the "platform" tile type, meaning the player can jump up from under it, and jump down from it by pressing down and jump

# Decisions and Implementation Plan
From the planning interview (2026-12-26).

## Behaviour
- **Types:** `slant_floor`, `slant_ceiling` and `slant_floor_platform`, each with `left_y` and `right_y` from 0.0 (bottom) to 1.0 (top). The game rejects a sheet where either is missing or out of range.
- **Standing:** the actor's origin sits on the slanted line, at the origin's X. The box's corners may dip into the slope. The JawBat's origin is mid-body, so it uses its box bottom at that X.
- **Walking:** horizontal speed is unchanged. Actors stick to the surface downhill and never slide when still.
- **Flat backs are solid:** a jump into the underside of a `slant_floor` is stopped, and the top of a `slant_ceiling` can be stood on.
- **Ceilings:** the head point (box top at the origin's X) stops at the line when rising. Walking to where the ceiling is too low stops the actor like a wall.
- **Slant platforms:** jump up through them; down and jump drops through.
- **Light and sight:** no slanted type blocks them, so there is no tracer or light version change.
- **Fireballs** (not discussed in the interview): they explode on the filled part of a slanted floor or ceiling and pass through slant platforms.

## Broken slopes are an error (all three types)
Changed in review (2026-12-26); this replaces the first rule, that every raised side must be covered.
- A side at 0.0 or 1.0 is always allowed, whatever is beside it.
- Any other height must meet a slant of the same kind (floor or ceiling) at the same height.
- A full-height side left open is a wall on `slant_floor` and `slant_ceiling`, and passable on `slant_floor_platform`.
- The game refuses to load the world and names the tile. The light baker loads the world too, so the web build also fails.
- The World Map Editor marks these tiles on the map and refuses to save anything until they are fixed. Choosing Save when closing keeps the editor open; discarding still works.

## Steps
1. **Core data:** add the types to `TileType`, the edge heights to `TileSheet` and reading to `ParseTileSheet`, plus one Command that gives a slant's surface Y at a pixel X.
2. **Core movement:** update `MoveWithTileCollision`, `PushOutOfTiles`, `SeparateBodies`, `DropThroughPlatform`, `IsLedgeAhead`, `FindGroundBelow` and `MoveProjectiles`.
   - Main risk: where a slope meets flat ground, the box's corner overlaps the next solid tile, which must not act as a wall.
3. **Broken-slope check:** one shared rule in Core, used by `ParseWorld` and by the editor's marking and `SaveWorld`.
4. **Tile Maker:** the three types in the list; `left_y` and `right_y` boxes shown only for them, starting at 0 and 1; the slanted line drawn over the selected tile. Changing to another type removes both fields.
5. **Docs:** the collision, Tile Maker and World Map Editor deep dives, and the structure doc.

## Tests (written first at each step)
- Walk up, down and over peaks and valleys, and between slopes and flats, with no stop, hop or airborne step, for the player and an orc, facing both ways.
- Land, jump, drop through, bump the head, stop at a low ceiling, and enemies not treating a downhill slope as a ledge.
- Broken slopes: each type and side, across region borders, and a refused save that leaves the files untouched.
- Tile Maker fields survive save and reload. Then `dotnet test Beacon.slnx` and `run-checks.sh`.

## Not included
- Slanted tile art, a slope test level, enemy snap-to-floor on slants in the World Map Editor, and light bouncing off slants.
