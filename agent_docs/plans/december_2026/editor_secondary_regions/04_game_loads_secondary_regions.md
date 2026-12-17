---
status: Ready for Review
subtask_of: plans/december_2026/editor_secondary_regions/plan.md
---

# Game loads secondary regions

## Goal
After saving in the editor and rebuilding, the game starts with each secondary region's tiles visible as a parallax layer, with the saved Order, parallax and repeat settings.

## Context
- Parent: `plan.md` (AC 7). Depends on `01_secondary_region_mode.md` (file format and Core reader); can run in parallel with `03`.
- Layers are `TileMap.Layers` (see `agent_docs/deep_dives/tile_layers.md`); `ParseTileLayers` fills them and must run after the level/world parse. The layer model has `order`, `parallaxX/Y`, `originX/Y`, `worldWidth/Height` and a repeating tile pattern; Repeat X/Y flags are new (a non-repeating layer draws its tiles once at its position). Editor Y: down is positive with sea level 0 — convert as the main layer loading does.
- `Beacon.Web.csproj` embeds `Regions/*.region`; add the secondary files too (`LoadWorld`, `ParseWorld` are where main regions are loaded).
- Layers are decoration: no collision, no effect on light (keep it that way).

## Requirements
1. Every saved secondary region file is embedded and loaded at launch (and on key 0 / `LoadWorld`).
2. Each becomes a `TileMap` layer at the region's position, using the full region dimensions and the stored trimmed tiles, with its Order, parallax and repeat flags honored; Repeat off in an axis draws the content once in that axis, on repeats it across the world.
3. Layers draw in Order relative to the Main Layer, behind for negative and in front for positive.
4. A missing secondary folder means none; a broken file fails the load naming the file.
5. World with no secondary regions behaves exactly as before.

## Implementation Plan
Extend layer model with repeat flags (defaulting to the existing repeating behavior so level01 is unchanged). Add a `ParseWorldSecondaryRegions` command in Core and call from `ParseWorld`. Update csproj embed and docs (`tile_layers.md`, `world_map_editor.md` "Loading in the game", which currently says there are no tile layers).

## Testing Plan
- Parse a secondary region (built in the test via the Core writer, not from content files) with trimmed tiles: the resulting layer has the expected order, parallax, origin (region top-left in tiles) and tile at the right cell.
- Two layers with Orders -2 and 1 appear in `TileMap.Layers` back to front around the Main Layer.
- Repeat X off: `PlaceLayerTiles` returns no pieces for a camera range left or right of the layer; on: pieces repeat. Same for Y.
- Level01 layers still parse and place identically (existing tests pass).
- A truncated file makes the load fail with the file name in the message.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`; `dotnet build Beacon.slnx`; `run-checks.sh --skip-tests`. Manual (user): save a secondary region in the editor, rebuild, and see it in the game.
