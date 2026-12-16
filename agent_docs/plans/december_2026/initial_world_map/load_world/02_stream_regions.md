---
status: Done
subtask_of: plans/december_2026/initial_world_map/load_world/plan.md
---

# Stream World Regions Near the Player

## Goal
As the player walks through the world, regions near them load and distant ones unload. Walking back and forth across the boundary never makes a region load and unload repeatedly.

## Context
- Depends on `01_start_in_world.md`, which loads the world (every region at once) from embedded files at launch.
- The parent plan's **Decisions** section holds the interview answers: distance with hysteresis. A region loads when the player is within L tiles of its rectangle and unloads only beyond U > L tiles. L is about one screen width and U about two. Beacons stay in the world whether their region is loaded or not.
- `PlaceTileRegions` is the only writer of `TileMap.Regions`. It replaces the whole set and rebuilds `RegionsByCell`, so a change to the loaded set is one call with the new list. Decoding a region's bytes on every change is waste: keep the decoded `TileRegion`s (or their bytes) for the whole world, and choose which of them are placed.
- Light is traced from the loaded tiles (`TraceBeaconLight`), and an unloaded area reads as solid. Re-trace light when the loaded set changes, but not every frame.
- The screen size in tiles comes from `ScreenLayout` (Web) and `TileMap.TileSize`. Put L and U in a config file (as with `dark_level_bands.json`), or as named constants if that is simpler. Tests must not pin shipped config values.
- The game loop's steps run through `RunFrame` and `RunDueSteps` (Web). The streaming check belongs with the per-step actor update in Core, so it can be tested without raylib.

## Requirements
1. Only regions within L tiles of the player (by distance to the region's rectangle) are loaded at launch.
2. When the player comes within L tiles of an unloaded region, it is loaded that step.
3. A loaded region is unloaded only when the player is more than U tiles away, with U > L.
4. Between L and U a region keeps its current state, so pacing across one boundary causes no repeated load and unload.
5. The region the player stands in is always loaded.
6. Light is re-traced after the loaded set changes, and not otherwise.

## Implementation Plan
- Core: a world model holding every region of the world (decoded) and the names or indices of the loaded ones. A command, e.g. `StreamWorldRegions`, takes the player's tile, works out the new loaded set by the hysteresis rule, and calls `PlaceTileRegions` and `TraceBeaconLight` only when the set changed. Run it from the per-step update while the world (not a test level) is loaded.
- `ParseWorld` from subtask 01 stores the full world and places only the regions near the spawn.
- Distance: the Chebyshev or Euclidean distance in tiles from the player's tile to the closest tile of the rectangle, 0 inside. Choose one and document it.

## Testing Plan
Core tests with a world built by the test (small regions, small L and U):
- At launch, a region within L of the spawn is loaded (its tiles read through `FindTileType`) and one beyond L reads Solid.
- Moving the player to L − 1 tiles from an unloaded region loads it.
- A region loaded and then left at a distance between L and U stays loaded. Moved beyond U, it reads Solid again.
- Hysteresis: the player alternates between distance L + 1 and L − 1 from a region, many steps. The region loads once and is never unloaded. The test counts `PlaceTileRegions` calls, or the loaded-set changes, through the model.
- Light: a step that changes the set re-traces light, and a step that does not change it leaves the light map untouched.
- With a test level loaded (not the world), streaming does nothing.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass. `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- After publishing, the user walks from `test_area` into `test_area3` and back across the seam. The next region's tiles appear before they come on screen, and the hitbox or debug view shows no load/unload flicker.

## Research
- Distance: Chebyshev, in tiles, from the player's centre tile to the rectangle's closest tile (0 inside). Load at `<= L`, unload at `> U`.
- L and U are properties of the `WorldStreaming` model, defaulting to one and two screen widths, so tests can set their own.
- "The world is loaded" means `TileMap.Regions` is still the list streaming placed. Every level parse places a new list, so the parsers need no change.
- A restart (`RestartLevelOnPlayerDeath` to `StartLevel`) can put the player back in an unloaded region, so `StartLevel` places the nearby regions before tracing light.
- `ParseWorld` still places every region once, so a bad region fails at load and not mid-walk.

## Context (files)
- `src/Beacon.Core/Commands/World/ParseWorld.cs`, `Commands/Level/StartLevel.cs`, `Commands/Simulation/StepSimulation.cs`
