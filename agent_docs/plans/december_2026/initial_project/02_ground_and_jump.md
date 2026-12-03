---
status: Not Started
subtask_of: plans/december_2026/initial_project/plan.md
---

# Ground Tiles, Gravity and Jump

## Goal
The level from an ASCII map appears as solid placeholder tiles. The player falls under gravity, lands and stands on the ground, can't walk through walls, and jumps with Space.

## Context
- Builds on `01_toolchain_skeleton.md`.
- Tiles are 16x16 px. Only full-solid and empty tiles. No triangular tiles (out of scope), but keep the tile type an enum so slopes can be added later (`agent_docs/documentation/design_documents/tiles_and_light/collision.md`).
- The Main Layer is conceptually infinite: use sparse storage keyed by integer tile coordinates (e.g. a dictionary). No chunking yet.
- Movement feel is minimal: fixed-height jump, gravity, capped fall speed, constant horizontal speed.
- Player hitbox 12x24 px.

## Requirements
1. An ASCII map (`#` solid, `.` empty, plus a marker such as `P` for the player spawn) ships with the web build and is parsed by Core into the sparse tile store. The map is wider than one screen (at least ~60 tiles), with some platforms and steps to jump onto.
2. Solid tiles are drawn as placeholder rectangles.
3. Gravity accelerates the player downward up to a capped fall speed.
4. Axis-separated AABB-vs-tile collision: the player can't pass through solid tiles horizontally or vertically, and lands flush on top of the ground.
5. Pressing Space while grounded starts a jump of fixed height. Pressing it in the air does nothing. Hitting a ceiling stops upward motion.
6. Tile lookups outside the map return empty (no crash). Falling off the world needs no handling (out of scope).

## Implementation Plan
- Parsing the map, querying tiles in a rectangle, and resolving collision are separate Commands. The tile store and player state are Models.
- Resolve X then Y movement each fixed step against the tiles the swept AABB overlaps. The speed cap and the 60 Hz step keep per-step movement under one tile, which avoids tunneling.
- Derive "grounded" from the Y resolution (a downward move was blocked).

## Testing Plan
- xUnit: parsing a small ASCII map gives solid tiles at the expected coordinates, empty tiles elsewhere (including far out of bounds), and the expected spawn position.
- xUnit: a player above a floor, stepped N times, comes to rest with its bottom edge exactly on the floor's top edge and grounded = true.
- xUnit: a player moving right into a wall stops flush against it, and X never overlaps the wall.
- xUnit: a grounded player with Jump pressed gets upward velocity. An airborne player with Jump pressed doesn't. The jump apex height matches the configured height within a tolerance.
- xUnit: a jumping player under a ceiling stops at the ceiling and starts falling.
- Manual: in the browser the player stands on the ground, jumps onto platforms and is blocked by walls.

## Verification Plan
- `dotnet test`: all pass.
- `scripts/work_dot_bat/run-checks.sh`: passes.
- The user publishes, serves and plays the map.
