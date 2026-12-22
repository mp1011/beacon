# Tile Regions

How the Main Layer stores tiles. Plan: `agent_docs/plans/december_2026/tile_regions/plan.md`.

## Model
- `TileMap.Regions`: non-overlapping `TileRegion`s. Each region has an `Origin` (upper left tile) and a dense `int[,] Tiles` of tile ids indexed **`[x, y]`** relative to that origin. Each axis is 16 to 256 tiles (`TileRegion.MinSize` / `MaxSize`).
- **Outside every region is Solid.** Light stops there and actors cannot leave the authored area. A level's padding and the void beyond it read the same.
- `TileMap.RegionsByCell` maps each 256x256 world cell, keyed `(x >> 8, y >> 8)`, to the regions overlapping it. A region spans at most 2x2 cells, so a lookup checks at most four regions. `>>` is floor division for negative ints too.
- Spawn, NpcSpawn and Beacons are still on `TileMap`. **Where they should live is an open decision for the user**; do not move them without asking.

## Tile sheets
- A tile id is a cell of a tile sheet, numbered row-major from 1 (AA = 1, AB = 2, ... AH = 8); **0 is empty**. Each region lists its sheets (`TileRegion.Sheets`, at least one, default just `"tiles"`) and a tile in it is a **tile number** `slot * 1024 + cell` (`TileId`; slot 0 is the old id) whose slot indexes that list, so a region can draw from several sheets; `TileMap.Sheets` holds the parsed `TileSheet`s (`src/Content/<name>.pixels.json`, read by `ParseTileSheet`, which needs each sheet a tile uses loaded before the level or world is placed; the web host and the baker load `tiles` plus the sets `ListWorldTileSets` finds in the world's region files). `TileSheet.WallTile` (8, AH) is what `#` and the bitmap's red pixels become.
- `PlaceTileRegions` throws if a tile's slot is past the region's list, a tile uses a sheet that is not loaded, or a non-zero cell has no JSON entry, so a bad level fails at load. A listed sheet that no tile uses need not be loaded (the game and the light baker load only `tiles`).
- `FindTileCell` returns `(Sheet, Id)` (the slot resolved to the sheet name, the cell as the id) or null outside every region; `FindTileType` maps it to a `TileType` through the sheet. `DrawTiles` draws each id from `TileSheet.SourceRegion(id)` and still draws the outside as blue tiles.

## Commands
- `PlaceTileRegions`: the only writer. It validates sizes, the int range and overlap (`ArgumentException`, map unchanged), then replaces the regions and rebuilds the index. Overlaps are found through the index, since two overlapping regions share a cell.
- `FindTileType`: the reader of single tiles. `FindSolidTiles`, `MeasureTileBrightness` and `DrawTiles` all go through it. `BuildSolidWindow` (the light trace's window) copies whole regions instead.
- `SplitIntoTileRegions`: a dense level grid becomes regions with origins from (0,0). An axis over 256 is cut into the fewest even pieces (1024 → 4×256, 257 → 128+129), so no piece is ever under 16. An axis under 16 is padded with `TileSheet.WallTile`.
- `ParseWorld` reads the saved world's regions into `WorldStreaming` and places those near the spawn (see `world_map_editor.md` "Loading in the game" and "Streaming" below).
- The parsers (`ParseLevelMap`, `ParseBitmapLevelMap`) build a dense grid, then split and place it. A text level's short rows end in Empty tiles, and a final line break does not add a row.

## Streaming the world
- `WorldStreaming` holds every decoded region of the world, the list streaming last placed (`Loaded`), and the two distances (L, one screen width; U, two).
- `PlaceNearbyRegions` loads a region within L tiles of a tile and unloads it beyond U. The distance is Chebyshev, to the region's rectangle. It places only when the set changes.
- It runs only while `TileMap.Regions` is the very list in `Loaded`. A level parse places a new list, which turns streaming off with no flag to reset.
- `StreamWorldRegions` (each step, after the actors move) uses the player's centre tile. It only places regions and never traces light. `StartLevel` places the nearby regions too, since a restart can be far from where the player died.
- **Enemies follow the regions.** An enemy whose box touches a world region that is not loaded would be stuck in solid, so `SetAsideUnloadedEnemies` moves it out of `EnemyRoster` into `EnemiesSetAside`, untouched, and back once all its regions are loaded. It runs straight after the regions change, in `StartLevel` and in each step, and only while streaming is on. Space outside every region never loads and does not count.
- `ParseWorld` places every region once before streaming, so a bad region fails at load rather than mid-walk.
- Light ignores streaming: the light cache is traced against every region in `WorldStreaming.Regions`, loaded or not, so a Beacon's light does not depend on where the player stands. Everything else (collision, drawing, `FindTileType`) sees only the loaded regions.

## Gotchas
- An actor is 24 px tall, and `PlaceOnTile` stands it on the bottom of its spawn tile, so it reaches into the tile above. A spawn on a level's top row is now inside the solid outside. Leave an empty row above spawns.
- `DrawTiles` draws everything outside the level as solid tiles.
- Tests: an empty `TileMap` is solid everywhere. Use `TestTileMaps.Open()` (Core tests, root namespace) for open space (400x400 from (-200,-200), split into regions), and `SetSolid(x, y)` to place walls inside it.
