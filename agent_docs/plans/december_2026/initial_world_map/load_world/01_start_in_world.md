---
status: Done
subtask_of: plans/december_2026/initial_world_map/load_world/plan.md
---

# Start in the World

## Goal
The game launches into the real world map saved by the World Map Editor, instead of test level 1. The player stands at the first saved Beacon, which is lit, and every other saved Beacon is in place, unlit. Keys 1, 2 and 3 still warp to the test levels, and key 0 returns to the world at the first Beacon.

## Context
- The parent plan's **Decisions** section holds the interview answers. Do not reopen them.
- World files: `src/Content/World/regions.json` (`{ "regions": { "name": "X,Y,W,H" } }`), `beacons.json` (`{ "beacons": [ "X,Y" ] }`, in tiles, in file order) and `Regions/<name>.region` (binary `BWRG` v1, format in `agent_docs/deep_dives/world_map_editor.md` "Region file"). Every coordinate is in tiles, y down, with sea level at 0.
- The readers exist only in the editor: `tools/Beacon.WorldMapEditor/Commands/Files/ReadRegionTileMap.cs`, `ParseWorldBeacons.cs` and `ParseWorldRegions.cs`. The game needs them in `Beacon.Core`. Move them there and have the editor reference Core, which it already does, rather than copying them. The editor's tests then follow them, or Core tests cover them.
- Loading today: `src/Beacon.Web/Commands/Level/LoadLevel.cs` (a switch over 1–3, then `StartLevel`), `WarpToRequestedLevel`, `RequestLevelFromKeys` (keys 1–3 set `InputState.RequestedLevel`) and `Program.Main` (`LoadLevel.Execute(1)`). Embedded resources are listed in `src/Beacon.Web/Beacon.Web.csproj`.
- `TileMap.Spawn`, `TileMap.Beacons` (`LevelBeacon(tile, active)`) and `PlaceTileRegions` (the only writer of regions) are what a level parser fills. `StartLevel` then spawns the actors, centres the camera, places the Beacons and traces light. `agent_docs/deep_dives/tile_regions.md` covers it: outside every region is solid, and the gaps between world regions read as walls.
- A `.region` file names its tile sheet. `PlaceTileRegions` throws if that sheet is not loaded, so load `tiles` first, as `LoadLevel` does.
- Tests must not pin values from the shipped content JSON. Build the world files in the test.

## Requirements
1. With no key pressed, the game starts in the world built from the embedded `regions.json` and `.region` files. Every region is loaded in this subtask; streaming is subtask 02.
2. The player spawns on the first Beacon's tile from `beacons.json`.
3. Every Beacon in `beacons.json` is placed. The first is active (lit); the others are inactive.
4. The world has no enemies.
5. Keys 1, 2 and 3 load test levels 1, 2 and 3, as they do today. Key 0 loads the world again, with the player at the first Beacon.
6. A missing or broken world file fails at load with a clear message. A `beacons.json` with no Beacons is an error, since the spawn needs one.

## Implementation Plan
- Core: move the three readers into `Beacon.Core` (e.g. `Commands/World/`). Add a command, e.g. `ParseWorld`, that takes the region list, the region files' bytes and the Beacon list. It places the regions through `PlaceTileRegions`, sets `Spawn` to the first Beacon, sets `Beacons` (first active), clears `EnemySpawns` and clears the tile layers, as a level parse does.
- Web: embed `World/regions.json`, `World/beacons.json` and `World/Regions/*.region` (a wildcard `EmbeddedResource` with a stable `LogicalName`, e.g. `World/%(Filename)%(Extension)`). Add a "world" target to `LoadLevel`, or a sibling `LoadWorld` sharing the tile sheet load and `StartLevel`. `Program.Main` loads the world. `RequestLevelFromKeys` maps key 0 to the world. Model the request so "world" is not a magic level number, if that stays simple.
- Update `world_map_editor.md`, which says "The game does not load these yet", and `01_overview.md`'s current state.

## Testing Plan
- Core, `ParseWorld`, with region bytes and JSON built by the test:
  - The tile at a region's origin plus (x, y) reads back through `FindTileType` as the id written there; a tile outside every region reads Solid.
  - `Spawn` equals the first Beacon's tile; `Beacons` lists every Beacon in file order, with only the first active.
  - `EnemySpawns` is empty, even after a level with enemies was loaded first.
  - An empty Beacon list throws a `FormatException` (or the chosen exception) whose message names the problem; the tile map is unchanged.
- Readers (moved): the existing editor tests keep passing from their new home. A round trip through `WriteRegionTileMap` and `ReadRegionTileMap` gives the same region.
- Web: `RequestLevelFromKeys` with key 0 pressed requests the world; with 1–3, the same levels as before.
- End to end in Core: after `ParseWorld` then `StartLevel`, the player's tile is the first Beacon's tile and the first Beacon's light is traced (a nearby open tile is brighter than in an all-dark run).

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass. `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- `dotnet publish src/Beacon.Web -c Release`, then the user serves it. The game opens on the world at the first Beacon, which glows. 1, 2 and 3 warp to the test levels, and 0 returns to the first Beacon.
