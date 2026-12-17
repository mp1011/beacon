---
status: Done
subtask_of: plans/december_2026/light_improve/plan.md
---

# Solid Tiles Take the Spread Light

## Goal
Walls, floors and ceilings are lit like the space beside them. In a dark room they are dark, and in a lit room they match the room. A solid tile is no longer lit just because it is close to a Beacon in a straight line, through rock it cannot see past.

## Context
- Parent plan: `agent_docs/plans/december_2026/light_improve/plan.md` (see DECISIONS). This closes a gap in the original design.
- Depends on `01_spread_light_through_empty_space.md`, which adds `SpreadLightWindow` and the spread empty-tile values this subtask builds on.
- Today `MeasureLightDistance` gives a solid tile its straight-line distance to the nearest active Beacon, and `tiles_and_light/readme.md` ("Tile Shading") says solid pixels shade by straight-line distance. Both change here.
- `RepelEnemyFromBeacon` treats solid neighbours as no way out (`float.NegativeInfinity`) itself, so giving solid tiles a value does not change repulsion.
- Tests must not pin values from content JSON files.

## Requirements
1. Each solid tile in a Beacon's window gets its light from its empty 8-neighbours: the nearest (smallest) of their spread distances.
2. A solid tile with no empty neighbour reached by light is dark (+∞).
3. `MeasureLightDistance` reads the light map for every tile and no longer has a straight-line branch. With several active Beacons it still takes the minimum over them.
4. `ComputeBeaconLightKey.LightVersion` is raised and `beacons.light` is rebaked.
5. The "Tile Shading" section of `tiles_and_light/readme.md` and `deep_dives/beacon_light.md` (including its "Not yet done" note on solid shading) describe the new rule.

## Implementation Plan
- After the spread pass, fill the window's solid cells from their empty neighbours, so the cache and `LightMap.PathLengthAt` serve solid tiles as well. This keeps the lookup a single path for every tile.
- Remove the straight-line code and its doc comment from `MeasureLightDistance`.
- Check the cache size again, since solid cells next to empty space are now stored as reached.

## Testing Plan
Synthetic text levels, relative expectations:
- Dark room: a wall tile lining a room far from the Beacon has a greater light distance than a wall tile lining the Beacon's room, and `MeasureTileBrightness` gives it a lower brightness.
- Buried: a solid tile surrounded only by solid tiles is +∞ (brightness 0), even when it is a straight-line neighbour of the Beacon.
- Shared wall: a one-tile wall between a lit room and a dark room takes the lit side's value.
- Hidden near rock: a solid tile two tiles from the Beacon on the far side of a thick wall, whose only empty neighbours are unlit, is dark. Before this change it was bright.
- Rewrite the existing `MeasureLightDistanceTests` and `MeasureTileBrightnessTests` cases that expect straight-line distance for solid tiles.

## Verification Plan
- `dotnet build Beacon.slnx` (rebakes `beacons.light`).
- `dotnet test Beacon.slnx`: all pass.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- The user serves the web build and checks by eye that walls in far rooms are dark and walls follow the room they face.
