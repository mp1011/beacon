---
status: In Progress
subtask_of: plans/december_2026/editor_secondary_regions/plan.md
---

# Secondary region: painted tiles repeat as a pattern, anchored at the region

## Goal
In the game, a secondary region's rectangle is where its tiles are drawn, and the painted (trimmed) tiles are the pattern that fills it. With Repeat on, the pattern tiles across the region; with it off, it is drawn once. The layer lines up with the Main Layer at the region's top-left corner.

## Context
- Parent: `plan.md` (AC 2, 4, 7). Fixes `04_game_loads_secondary_regions.md`, which repeats the whole region (empty space included) and measures parallax from world (0,0).
- Found with `first_area_bg.secondary`: region 39x83 at (371,-80), a 2x2 painted block, Repeat X and Y on. In game that gave one 2x2 block per 39x83 tiles, off screen at the spawn, and the layer drifted ~77 tiles from the Main Layer at x=388 (parallax 0.8).
- `ParseWorldSecondaryRegions` (Core) builds a `TileLayer` from the region's full-size tiles and `Axis` extends it `RepeatReach` past the region. `PlaceLayerTiles` shifts by `camera - floor(camera * parallax)`.

## Requirements
1. The repeating unit is the stored (trimmed) tile rectangle, not the region. Repeat X repeats it across the region's width, Repeat Y across its height; an axis without Repeat draws it once at its stored position.
2. Tiles are drawn only within the Region Bounds as shifted by parallax (there is no separate clip). Partial pattern copies at the right and bottom edges end at the Region Bounds.
3. Anchor: with the camera's top-left at the region's top-left, the layer sits exactly on the Main Layer; parallax shifts it relative to that point (shift = (camera - anchor) - floor((camera - anchor) * parallax)). Level layers keep anchor (0,0), so level01 is unchanged.
4. Layers remain decoration: no collision, no effect on light.
5. An empty region (nothing painted) draws nothing and does not fail the load.

## Terms
- **Region Bounds**: the rectangle of the region itself, as drawn in the editor.
- **Tile Bounds**: the rectangle where tiles are defined (the stored, trimmed tiles); a sub-rectangle of the Region Bounds.

## Parallax and extent (decided)
Parallax scrolling applies to the Region Bounds as a whole: with the camera at the region's upper-left, the region sits at its own world position, and as the camera moves the region is shifted by the parallax factor. There is no separate clip: where the shifted Region Bounds fall is where tiles are drawn, and nothing is drawn outside them.

## Implementation Plan
Give `TileLayer` an anchor (the region's top-left) and make its Region Bounds the extent over which the Tile Bounds pattern repeats (default anchor (0,0), as today for level layers). `ParseWorldSecondaryRegions` passes the stored tiles with their stored origin and the region bounds; the `RepeatReach` extension goes away. `PlaceLayerTiles` counts pattern copies modulo the Tile Bounds size, limited to the Region Bounds, and measures the shift from the anchor. Update `tile_layers.md` and `world_map_editor.md`.

## Testing Plan
- 2x2 pattern in a 6x4 region, Repeat both: tiles at every 2 across the region, none outside it.
- Repeat X only: pattern repeated across, once vertically.
- Repeat off: drawn once at its stored position.
- Camera at the region's top-left: layer pieces equal the Main Layer positions regardless of parallax; camera moved by N: shift matches the formula.
- Partial copy at the edge is cut.
- Empty region loads and draws nothing; level01 layers place identically.
- Built in tests via the Core writer, not from content files.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests`; `dotnet build Beacon.slnx`; `run-checks.sh --skip-tests`. Manual (user): rebuild and see `first_area_bg` repeat its 2x2 block across the region near the spawn.
