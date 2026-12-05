---
status: Ready for Review
---

# GOAL
Implement a system to define distinct tile regions in the Main Layer.

# Context
- agent_docs\documentation\design_documents\tiles_and_light
- agent_docs\documentation\design_documents\continuous_world\readme.md
- the Main Layer is an "infinite" tile plane limited only by the min and max of an integer
- however we don't want a huge (max int x max int) array

# Out of Scope
- we're not implementing dynamic loading of tile regions
- for these tests, all tile regions are loaded at game start

# Model
- TileRegion
    - location of upper left tile in the Main Layer
    - two dimensional array of TileType
- replace the existing TileMap class with an array TileRegion

# Rules
- two tile regions can't overlap
- tile regions have a size minimum of 16 and a maximum of 256 in either axis

# Interview Decisions (2026-12-04)
- **Level files are auto-split** into a grid of regions (at most 256 per axis). Each axis is split as evenly as possible, so a piece is never under 16 when the axis is over 256. An axis under 16 is padded with Solid tiles up to 16 (identical to being outside every region, see next).
- **Outside every region is Solid.** Light and actors cannot leave the authored area.
- **Lookup is indexed by 256-tile cell**: `TileMap.RegionsByCell` maps each 256x256 world cell (`x >> 8`, `y >> 8`) to the regions overlapping it (at most four, since a region is at most 256 wide).
- **Open item for the user — where Spawn, NpcSpawn and BeaconTile live.** The user will plan this; it was not decided here. Until then they stay on `TileMap` unchanged, and `TileMap` keeps its name, now holding `Regions` instead of the `Tiles` dictionary.

# Research
- Readers of `TileMap.Tiles`: `FindSolidTiles`, `MeasureTileBrightness`, `TraceBeaconLight` (Core) and `DrawTiles` (Web). Writers: `ParseLevelMap`, `ParseBitmapLevelMap`.
- `level01.txt` is 64x22 (fits one region); `level02.bmp` is 1024x1024 (splits into 4x4 regions of 256).
- With outside = Solid, any test that used an empty `TileMap` as open space now needs an explicit Empty region. Tests share a helper for that.
- `x >> 8` is floor division by 256 for negative ints too, so cell keys need no special case.

# Implementation Plan
- `Models/Level/TileRegion`: `Origin` (upper-left tile), `TileType[,] Tiles` indexed `[x, y]` relative to the origin, `Width`/`Height`, `MinSize = 16`, `MaxSize = 256`.
- `TileMap`: `Tiles` dictionary → `Regions` + `RegionsByCell`. Markers unchanged.
- `PlaceTileRegions(TileMap)`: validates sizes, int-range fit and no overlap (`ArgumentException`), then replaces the regions and rebuilds the cell index.
- `FindTileType(TileMap)`: the tile at a coordinate; Solid outside every region.
- `SplitIntoTileRegions`: a dense level grid → regions at (0,0), padded/split per the decisions above.
- Parsers build a dense grid, then split and place it. `FindSolidTiles`, `MeasureTileBrightness`, `TraceBeaconLight`, `DrawTiles` read through `FindTileType`.

# Testing Plan
- `PlaceTileRegionsTests`: a region under 16 or over 256 on either axis is rejected; overlapping regions (including across a cell boundary and at negative coordinates) are rejected and leave the map unchanged; touching regions are accepted; placing replaces previous regions.
- `FindTileTypeTests`: reads tiles inside regions at positive, negative and cell-straddling coordinates; returns Solid in gaps and far away.
- `SplitIntoTileRegionsTests`: 1024x1024 → 16 regions of 256 tiling the grid; 257 → 128 + 129; a 3x3 grid is padded to 16x16 with Solid; every source tile reads back identically through `FindTileType`.
- Parser tests: assert through `FindTileType` (solids, markers on Empty, outside the authored area is Solid); reparsing replaces regions.
- Existing movement/light tests: open an Empty region via the shared helper; behavior unchanged.

# Verification Plan
`scripts/work_dot_bat/run-checks.sh` passes; `dotnet test` green for both test projects.
