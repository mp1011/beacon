---
status: Done
subtask_of: plans/december_2026/background_tile_layers/tile_sheet.md
---

# Int tiles drawn from the tile sheet (text levels)

## Goal
`level01.txt` is drawn with tile AH from `tiles.pixels.png`, and collision follows the tile's type from `tiles.pixels.json`.

## Context
- Parent: `tile_sheet.md`. Depends on `tile_sheet_json_skill.md` (needs `tiles.pixels.json`).
- Read `agent_docs/deep_dives/tile_regions.md` and `tile_collision_and_movement.md` first.
- Decisions: tiles are stored as `int` (0 = empty, 1 = AA, 2 = AB, ... ; AH = 8). Each `TileRegion` carries a sheet name (e.g. `"tiles"`); level parsers assign the single sheet to every region; level files gain no new syntax. A tile id with no JSON entry is an **error**. Text characters map to tiles in **C#** (`#` -> AH).
- Outside every region stays Solid, and `DrawTiles` keeps drawing the outside as solid tiles.

## Requirements
1. `TileRegion.Tiles` becomes `int[,]` (indexed `[x, y]`); `FindTileType` resolves the type through the region's sheet JSON (0 -> Empty).
2. `TileRegion` has a sheet name; the sheet JSON is loaded once and embedded/available to Core without breaking platform-freedom.
3. `ParseLevelMap` maps `#` to AH (8); `.` to 0; spawn/beacon markers behave as before.
4. `DrawTiles` draws each tile from its sheet cell (AA = top-left, row-major).
5. Unknown tile id (no JSON entry) throws a clear error at load.
6. Existing tests and `ShippedLevelTests` pass; `TestTileMaps` helpers updated.

## Implementation Plan
Introduce a tile-sheet model (cell id -> type/tags) in Core, a command to parse the JSON, and thread the sheet name through `PlaceTileRegions`/`SplitIntoTileRegions`. Update `agent_docs/deep_dives/tile_regions.md` and the level-files section.

## Testing Plan
- Parsing a text level with `#` yields tile id 8 at those cells and 0 at `.`; `FindTileType` returns Solid/Empty accordingly (observed via `TileMap`).
- A sheet JSON missing the entry for a used id makes loading throw.
- Actor collision/light tests still behave identically on `#` walls.
- Drawing: a draw-command test with a fake renderer asserts the source rectangle for id 8 is the AH cell (column 7, row 0 -> x=112, y=0 at 16 px).

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`, `scripts/work_dot_bat/run-checks.sh --skip-tests`. User runs the game, presses 1, and sees level 1 drawn with the AH tile.
