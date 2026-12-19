---
status: Done
subtask_of: plans/december_2026/layer_tilesets/plan.md
---

# Show, add, remove and save a region's tile sets

## Goal
Selecting a region in Tiles mode shows each of its tile sets. The user can add another or remove one that is not in use, and the list is still there after saving and reopening.

## Context
- Parent: `plan.md` (AC 1, 3, 4, 5, 6), "Shared design". Depends on `01_tiles_mode_region_list.md`.
- `TileRegion.Sheet` and the `.region` and `.secondary` formats each hold one sheet name. `ExportRegionTileMaps` and `ExportSecondaryRegions` always write `tiles`, and `OpenWorld` ignores the name it reads.
- `PlaceTileRegions` and `ParseWorldSecondaryRegions` refuse a region whose sheet is not loaded. The game and the light baker load only `tiles`, so a set that is listed but unused must not stop them.
- `EditorState.TileSheet` and `WorldImages.TileSheet` hold the single sheet and its image. Sheets may be wider than the 8 columns of `tiles`.
- Tile Maker saves new sets to the naming scheme in "Shared design". No test may pin values from the content JSON files.

## Requirements
1. `TileRegion` holds an array of tile set names, at least one, without duplicates. `WorldRegion` carries the list in the editor. A new region starts with `tiles`.
2. The right panel in Tiles mode shows every set of the selected region, stacked, each with its name, all its tiles and a Remove button. The panel scrolls.
3. "Add Tile Set" offers the sets in `src/Content` that the region does not list, by name. It is disabled when there are none.
4. Remove is refused, with the number of tiles using the set, while any tile in the region does. The last set of a region cannot be removed.
5. Adding and removing mark the document unsaved, and apply to main and secondary regions alike.
6. Save writes every listed set, used or not, in order. Reopening restores the lists.
7. Files of the older versions still open, with the one set they name. Damaged files are refused with the file's name, as now.
8. A sheet in the folder that is not a valid tile set is not offered. A set a region lists but whose files are missing or broken stops the editor at launch, naming the set and the region file.
9. The game and the light baker read the new files, and load a world whose regions list sets no tile uses.
10. Only tiles of `tiles` can be picked for drawing until subtask 03; the others are shown but cannot be selected.

## Implementation Plan
- Add the packing type and `TileRegion.Sheets` in Core, and resolve a tile through its slot in every reader of `Sheet`: `FindTileCell`, `PlaceTileRegions`, `BuildSolidWindow`, `TileLayer`, `PlaceLayerTiles`, `ParseWorldSecondaryRegions` and `DrawTileLayers`. Require a sheet to be loaded only when a tile uses it.
- Formats: `.region` version 2 and `.secondary` version 3 replace the one sheet name with a u8 count and that many names (u8 length, UTF-8). `.secondary` 3 also needs a flag for whether a mask follows, as versions 1 and 2 tell that apart by version. Writers write only the new versions; readers accept all. Reject a tile whose slot is past the list, or whose cell is 0 in a slot above 0.
- In the editor, a Command lists and loads the catalog of sets and their images, and Commands add and remove a set. `SaveWorld` and `OpenWorld` translate catalog slots to file slots and back.
- Document the formats and panel in `world_map_editor.md`, and the model in `tile_regions.md`.

## Testing Plan
- Write then read a region with three sets, one unused: the names, their order and every tile come back; the same for a secondary region with and without a mask.
- Bytes in the version 1 `.region` and version 1 and 2 `.secondary` layouts, built in the test, read back with one set and the same tiles and mask.
- A tile with a slot past the list, a truncated name list, and an unknown version are each refused.
- Catalog, from a temp folder holding a tile set, a sprite sheet, a HUD-style sheet and a JSON without its image: only the tile set is offered.
- Adding a set appends it and marks the document unsaved; adding one already listed changes nothing.
- Removing an unused set drops it; removing a used one leaves the list alone and reports the number of tiles; tiles of that set outside the region's bounds do not count; the last set stays.
- Save then open in a temp folder restores the lists of a main and a secondary region. Opening a world whose region lists a missing set fails naming it.
- Core: a world with a listed, unused, unloaded set is placed; one with a tile of an unloaded set is refused naming the set.

## Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh --skip-tests`. Manual: add `rock` to `start_island` and `temple` to a secondary region, save, reopen and see both listed; try to remove `tiles` from `start_island` and see the refusal; build the game and see the world unchanged.
