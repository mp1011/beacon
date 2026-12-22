---
status: Ready for Review
subtask_of: plans/december_2026/enemy_placement/plan.md
---

# Place and save enemies

## Goal
In the World Map Editor the user can switch to a new Object Placement mode, pick a main region, choose an enemy type and add it to the middle of the view. The enemy shows on the map, and is still there after saving and reopening.

## Context
- Parent: `plan.md` (criteria 1, 2, 6; read its Decisions). Docs: `agent_docs/deep_dives/world_map_editor.md`.
- The Beacons code is the closest pattern: `AddWorldBeacon`, `DrawWorldBeacons`, `LoadBeaconArt`. Views only wire input to Commands.
- Enemy types are the `name`s in `src/Content/Config/enemies.json`, read by Core's `ParseEnemyTypes` into `EnemyTypeRegistry`. Core already has `EnemySpawn(Type, Tile)`.
- `.region` files are version 2 (`WriteRegionTileMap` / `ReadRegionTileMap` in Core). The game, the light baker and the editor all read them through `ReadRegionTileMap`. It demands an exact file length, checked before the tiles are allocated because a damaged header can ask for billions; keep that protection.
- Several branches on `EditorMode` treat "any other mode" as a region mode, notably in `WorldCanvas` (a left press begins a region drag). Check each one for the new mode.
- The light cache key covers only the solid tiles around a Beacon, so enemies in a region file do not stale it.

## Requirements
1. The Mode menu offers **Object Placement**. In it the list on the left holds the main regions only.
2. Picking a region there selects it and centres the view on it, so that Add lands in it. Region gestures on the map do nothing in this mode.
3. A panel on the right, shown in this mode only, has a dropdown of the enemy types in file order (the first selected) and an **Add** button. Add puts an enemy of that type on the tile at the centre of the view, and marks the document unsaved.
4. Each enemy is drawn as the first frame of the animation it starts with in the game (`flying` for a JawBat, else `idle`), at game size, standing on its tile as `PlaceOnTile` stands it (hitbox centred, its bottom on the tile's bottom edge). Zoomed out too far to see that, a dot marks it. Enemies show in Object Placement mode; the other modes stay as they are.
5. Saving writes each enemy into the file of the main region covering its tile; opening reads them back in the same order within a region. Rebuilding the world keeps them.
6. Enemies outside every region are not saved, and the status line counts them, as it does for drawn tiles.
7. The `.region` format becomes version 3: version 2, then after the tiles a u16 count and, for each enemy, its type name (u8 length + UTF-8) and its x and y from the region's origin (u16 each). Versions 1 and 2 still load, with no enemies. Writers write only version 3.
8. The reader refuses a short or overlong file and an enemy outside the region. The editor refuses, at launch, a file with a type `enemies.json` does not have, naming the file and the type.
9. The game and the light baker still load the world, and ignore the enemies until subtask 04.

## Implementation Plan
- Core: give `TileRegion` a list of `EnemySpawn`s in world tiles, empty by default so existing callers stand, and extend the writer and reader.
- Editor: hold the enemies in `EditorState` as one list in world tiles, grouped into regions only by `ExportRegionTileMaps`. Load the types and their art in `OpenWorld`.
- Docs: the new mode and the version 3 table in `world_map_editor.md`.

## Testing Plan
Build region files and enemy types in the tests; never pin values from the content JSON files.
- Writer then reader: enemies with different types and corner tiles come back equal and in order; none gives an empty list.
- A version 2 file, built byte by byte, loads its tiles with no enemies.
- Refused with `FormatException`: a file cut inside the enemies, one with an extra byte, one with an enemy outside the bounds.
- Add: with a panned and zoomed view, the state gains the chosen type at the centre tile and is unsaved.
- Save then open in a temporary folder with two regions: each file holds only its own enemies, and an enemy outside both is absent.
- After a region's bounds change to cover another enemy, the save puts that enemy in its file.
- Open with an unknown type: the error names the file and the type.
- The status text counts none, one and several enemies outside.
- Drawing onto a bitmap: pixels change at the enemy's place in this mode, and not in Regions mode.
- In Object Placement mode the region entries are the main regions only.

## Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh --skip-tests` pass. Manual (user): add an enemy, save, reopen the editor and see it.
