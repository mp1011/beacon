---
status: Not Started
---

# Validate Spawn Headroom in Level Files

## Goal
A level whose player or NPC spawn has no empty tile above it is rejected at load with a clear `FormatException`, instead of the actor spawning half inside solid tiles.

## Context
- Since tile regions (`agent_docs/deep_dives/tile_regions.md`), everything outside a level is Solid. Actors are 24 px tall and `PlaceOnTile` stands them on the bottom of the spawn tile, so they reach into the tile above.
- A spawn on a level's top row, or under a solid tile, now starts inside a wall. `StepSimulationTests.ASpawnedPlayerStandsWhereTheMapPutsThem` had to gain an empty top row.

## Requirements
1. `ParseLevelMap` and `ParseBitmapLevelMap` reject a P/N spawn whose tile above is solid or outside the level.

## Implementation Plan
Check after placing regions, through `FindTileType`, using each actor's height in tiles.

## Testing Plan
Parser tests: "P\n#" and "#\nP\n#" throw `FormatException`; ".\nP\n#" parses.

## Verification Plan
`dotnet test` green.
