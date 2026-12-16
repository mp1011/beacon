---
status: Done
subtask_of: plans/december_2026/precomputed_light/plan.md
---

# World-Wide Light Trace

## Goal
Walking between world regions no longer pauses the game, and a Beacon's light no longer depends on where the player
stands: light is traced against every region of the world, loaded or not.

## Context
- `StreamWorldRegions` re-runs `TraceBeaconLight` whenever streaming changes the placed regions. Unloaded regions are
  solid to light today (`tile_regions.md`, "Streaming the world"), with a 20-tile load radius against a 240-tile
  falloff.
- `TraceBeaconLight.Trace` builds its solid window with one `FindTileType` call per tile (485x485 = 235k calls), about
  two thirds of a trace's cost on the shipped world.
- `WorldStreaming.Regions` already holds every decoded region. While a test level is loaded, `TileMap.Regions` is the
  level and there is no streaming.
- Subtasks 2 and 3 reuse the solid window built here to compute each Beacon's cache key, so it should be reachable on
  its own (e.g. a separate Command that returns the window's solid bitmask for a Beacon).

## Requirements
1. In the world, a Beacon's light is traced against every region in `WorldStreaming.Regions`; in a test level, against
   the level's regions, as today.
2. The solid window is built by filling it solid and copying in the overlap of each region that intersects it, with
   tile types looked up per distinct id (not per tile). The traced light is identical to today's for a level.
3. `StreamWorldRegions` no longer traces light; it only places regions.
4. `tile_regions.md` and `beacon_light.md` describe the new behaviour (drop "An unloaded region is solid to light").

## Research
- `ParseWorld` sets `WorldStreaming.Loaded` to the list the tile map holds; a level parse places a new list. So
  `ReferenceEquals(tileMap.Regions, world.Loaded)` tells the world from a test level (the check
  `PlaceNearbyRegions` already makes).
- `PlaceTileRegions` rejects ids with no sheet type, and `ParseWorld` places every world region once, so a per-sheet
  table of solid ids is safe for unplaced regions too.

## Implementation Plan
Extract the solid-window build into its own Command, taking the regions to read and the window's origin and size.
`TraceBeaconLight` picks the world's regions when streaming is active (`WorldStreaming.Loaded` is the placed list),
otherwise the tile map's. Remove the trace from `StreamWorldRegions`; streaming still runs.

## Testing Plan
- A window over two regions and the void between them: each cell is solid exactly where `FindTileType` says it is
  (compare against the per-tile lookup on the same map), including cells of a region whose origin lies outside the window.
- In a world whose second region is not placed, a Beacon near it lights tiles inside that region (it is empty there).
- Moving the player so streaming loads/unloads a region leaves `LightMap.Windows` unchanged (same instances and values).
- An existing level's traced light is unchanged (existing `TraceBeaconLight` tests stay green).

## Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh` pass. Manual: publish and serve, walk across
the world from the first Beacon; no pause at region boundaries, and the light does not change as you walk.
