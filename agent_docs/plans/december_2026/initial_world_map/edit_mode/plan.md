---
status: Done
---

# GOAL
Add the ability to draw and erase tiles in the World Map Editor

# Acceptance Criteria
1. The World Map Editor has a "Mode" menu with two options
    - Regions
    - Tiles
2. The existing behavior of the World Map Editor is "Regions" mode, which should be the default
3. In "Tiles" mode, the user can hold down the left mouse button to draw ground (AA) tiles under the mouse.
    - the user can hold down the right mouse button to "erase" tiles. This means replacing the tile with either empty, or the water tile, depending on the Y position.
4. When the map is saved, the new drawn tiles are saved to the map as well.
5. When the World Map Editor is loaded, it reads from the saved regions
6. If the user changes any of the seed options, it will erase all of their changes.
    - show the user a confirmation prompt if they change a seed option and they've drawn custom tiles

## Research
- A save already cuts every region file from the in-memory world, so painting that world satisfies criterion 4.
- Nothing reads `.region` files back at launch yet (`OpenWorld`), which criterion 5 needs.
- Right-drag pans today, so in Tiles mode right means erase and only the middle button pans.
- Below 8 px a tile the map is drawn from the overview bitmap, which painting has to update too.

## Implementation Plan
- `EditorState` gets `Mode` and `Painted` (tiles differing from the generated world, with the generated id).
- `SetWorldTile` changes one tile, `Painted` and the overview pixel. `PaintTiles` applies it along a stroke.
- `ReadRegionTileMaps` and `ApplyRegionTileMaps` lay the saved files over the generated world at launch.
- `ApplySettingEdit` and `RollNewSeed` ask before regenerating over painted tiles.

## Decisions (change if wrong)
- "Seed options" means every generation setting and New seed, as all of them rebuild the world.
- Painting is allowed anywhere. Only tiles inside a region are saved; the status line counts the others.

## Testing Plan
- Stroke: given a view and screen points, the world holds ground along the line; erasing gives water at y >= 0 and empty above.
- Save then open again: the painted tiles are in the reopened world.
- Declined confirmation: settings, world and painted tiles are unchanged. Accepted: the world is rebuilt.
- Status text: counts painted tiles outside every region.
