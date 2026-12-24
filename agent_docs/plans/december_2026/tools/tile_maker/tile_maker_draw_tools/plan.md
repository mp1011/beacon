---
status: Ready for Review
---

# GOAL
Allow for simple hand editing of tiles in the Tile Maker

# Acceptance Criteria
1. When no tile is currently being shown on the left, clicking on a tile displays that tile in the left side
    - if the tile has Auto Tiles X and Auto Tiles Y set, then the whole group is shown in the left
2. When a tile is being shown on the left, a "color palette" appears above it with all colors appearing in that tile, plus a color for transparency.
3. The user can click a color to change the mouse cursor to a pen. Clicking a pixel will draw that color, and also change the tiling preview.
4. The user can right click to select the color under the cursor.

# Decisions (user interview, 2026-12-23)
- Drawing changes a working copy. The sheet changes only through Insert into Tile Set, at the selected cell.
- While anything is shown on the left, clicking the sheet only selects a cell. A Clear button empties the left side.
- Clicking any tile of an auto region opens the whole region and moves the selection to its upper left, so Insert puts it back in place. A second click selects a single cell, for its type and tags.
- Insert does not ask about overwriting when the tile goes back to the cells it was opened from. Anywhere else it still asks.
- Clear and Generate discard drawing that was not inserted, without asking.
- Colors painted out stay in the palette until the tile is cleared.
- Included: dragging draws a continuous line, and a pixel grid. Left out: undo/redo, adding a new color.

Assumed by the implementer:
- A fully transparent tile is not opened: its palette would hold only transparency, so nothing could be drawn.
- Generated art gets the palette and pen too.
- An auto region that leaves the sheet is ignored, and the clicked tile opens alone.

# Implementation Plan
- `Models/Drawing`: `TileCanvas` (bitmap, palette, pen, source) and `TileSource` (sheet and cells it was opened from).
- `Commands/Drawing`: `CollectPalette`, `OpenTile`, `DrawStroke`, `PickColor`, `FindOverwrittenCells`. `Commands/Tilesets/FindTileGroup`.
- `Views`: `TileEditor` (palette, Clear, canvas, repeated preview), `PaletteBar`, `TileCanvasView`, `PreviewLayout` (shared fit and pixel mapping).

# Testing Plan
- Commands: hand-built sheets and bitmaps in, pixels, palette and selection out.
- `PreviewLayout`: mouse position in, pixel out, including just outside each edge.
- `TileEditor`: real mouse messages sent to its controls; observe the pixels, the pen and the cursor.
