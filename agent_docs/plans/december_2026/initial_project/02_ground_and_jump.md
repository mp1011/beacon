---
status: Ready for Review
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

## Research
- Medium-sized change: followed `agent_docs/instructions/high_trust/small-enhancement-tdd.md`.
- Baseline before the change: 18 tests and `run-checks.sh` passing; `wasm-tools` installed.
- `ApplyMotion` integrates both axes at once, so it can't serve axis-separated collision. `MoveWithTileCollision` replaces it.
- `MovePlayerHorizontally` becomes `SetPlayerHorizontalVelocity`: it no longer moves anything itself.
- A key *press* can land on a frame that runs zero fixed steps (displays above 60 Hz). The host latches `InputState.JumpPressed` and the step consumes it.
- The map ships as an embedded resource of `Beacon.Web`; the test project links the same file so the shipped level is parsed in tests.
- Until `03_camera_follow.md`, the 640x360 window shows only the left 40 tiles of the map.

## Verification Notes
- `dotnet test Beacon.slnx`: 51 passed, 0 failed. The new tests failed with `NotImplementedException` before implementation.
- `dotnet publish src/Beacon.Web -c Release`: succeeded; `level01.txt` is embedded in the published assembly.
- A temporary search over walk/jump inputs (not kept) landed on all 82 surface tiles of `level01.txt`.
- No heavy test: the project has no heavy suite configured.
- **Not verified:** nothing was run in a browser (agents don't start servers). Tile drawing and reading Space (`DrawFrame`, `ReadKeyboardInput`, `Program`) have no automated test.

## Manual Verification
1. `dotnet publish src/Beacon.Web -c Release`
2. `python -m http.server 8000 --directory src/Beacon.Web/bin/Release/net10.0/publish/wwwroot`, then open http://localhost:8000 (hard-refresh to drop cached files).
3. Grey tiles appear and the player stands on the ground at the left.
4. Walking left is stopped by the end wall; the steps block walking until jumped.
5. Space jumps onto the steps and platforms. Pressing it mid-air does nothing, and holding it does not repeat the jump.
6. The player can walk off the right side of the screen: scrolling is `03_camera_follow.md`.
