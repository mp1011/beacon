---
status: Done
subtask_of: plans/december_2026/layer_tilesets/plan.md
---

# Draw with tiles from any of a region's tile sets

## Goal
The user clicks a tile in any of the selected region's tile sets and draws with it. The map shows the right art, and it survives saving and reopening.

## Context
- Parent: `plan.md`, "Shared design". Depends on `02_region_tile_set_list.md` (catalog, packing, formats, stacked palette).
- `DrawWorldView` and `DrawSecondaryTiles` cut art from the one `WorldImages.TileSheet`, taking its columns from the image's width. `TileSheet.SourceRegion` takes them from the JSON; use it everywhere so the palette, map and game agree.
- `RenderWorldOverview.ColorOf` colors by id: empty, water or ground.
- `DrawWorldBeacons` draws the solid tiles again in front of the sprite, so it depends on tile types as well.
- The main grid is shared by all main regions and is in world positions, so moving a region changes which tiles it covers.
- Until subtask 04, a world saved with tiles of another set does not load in the game.

## Requirements
1. Clicking a tile in any shown set selects it. One tile is selected across all sets, outlined in its own grid, with its type shown.
2. Selecting a region that does not list the selected tile's set selects the first tile of that region's first set, so a tile of an unlisted set is never drawn.
3. Drawn tiles show their own set's art on the map, on the Main Layer and in secondary regions, at every zoom that shows art. Zoomed out, water keeps its color and other tiles keep the ground's.
4. Beacons still appear behind solid tiles of every set.
5. Save and reopen restore every tile, whatever the order of sets in each region and after unused sets are removed.
6. The invariant in "Shared design" holds after drawing, moving or resizing a region, rebuilding the world, and erasing to water.
7. Panning and zooming a world that uses several sets stays as smooth as with one.

## Implementation Plan
Make the selected tile a packed number in the catalog's slots, and resolve sheet and image through the catalog in the palette and map drawing. Keep the one-brush-per-tile-number fill in `DrawWorldView`. Put the invariant in one Command, called where a drag ends, a region is added, the world is rebuilt and a stroke ends. Update `world_map_editor.md`.

## Testing Plan
- Picking a point in the second set's grid selects that set's tile; a point in a blank cell or between grids selects nothing.
- Switching to a region without the selected set changes the selection as in requirement 2; switching to one that has it keeps it.
- Drawing a world with two one-color test sheets: the pixels of a tile from the second set have that sheet's color, on the Main Layer and in a secondary region.
- Two main regions list the same two sets in opposite orders: after save and open in a temp folder, each tile shows the same set and cell as before.
- Removing an unused set listed before a used one, then saving and opening, keeps the drawn tiles.
- Moving a region over tiles of a set it lacks adds that set; erasing to water in a region without `tiles` adds `tiles`; a move over tiles of listed sets leaves the list alone.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests` and `scripts/work_dot_bat/run-checks.sh --skip-tests`. Manual: draw `rock` and `tiles` side by side in a main region and `temple` in a secondary one, zoom through the range, save, reopen and compare. Do this on a copy of `src/Content/World`, or restore it afterwards, unless subtask 04 is done.
