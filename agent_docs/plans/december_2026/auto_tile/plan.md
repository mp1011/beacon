---
status: Done
---

# GOAL
Allow tile selection to be chosen automatically based on neighboring tiles, according to specific rules. 


# Acceptance Criteria
1. the tile set json file has additional, optional properties per tile.
    - auto_group: string
    - auto_left: string array
    - auto_top: string array
    - auto_bottom: string array
    - auto_right: string array
2. In the Tile Maker, these properties can be set in the editor
    - if blank, the property is not written to the json at all
3. In the World Editor in Tile mode, there is a checkbox "Enable Auto Tiles" on the right panel. If unchecked, then use the existing tile placement logic
4. If "Enable Auto Tiles" is checked, when the user draws a tile, and that tile has an "auto_group" set, then the tile drawn may change according to the auto tile logic (see below)
5. When a tile image is loaded, the color (255,0,255) is treated as transparent
6. In the world map editor, use a scaling method that doesn't anti alias, so the tiles look the same as they would in the game

# Auto Tile Logic
- can replace a tile with a different kind that has the same "auto_group"
- this is based on the auto_(side) properties of the tile
    - for example, "auto-right" describes tiles that can be placed to the right of that tile
    - if multiple tiles are given for one of these properties, one is chosen randomly
- the change applies only to the tile being drawn
- if there are no existing neighbors of the same auto-group, the tile is drawn normally
- if there are multiple choices for a tile, the user can click again to choose another option. This will randomly pick another tile EXCEPT the one already chosen

# Decisions (from the user, 2026-12-19)
- **Conflicting neighbours:** best match. Pick randomly among the tiles allowed by the most neighbours.
- **Which rule counts:** only the existing neighbour's list facing the cell (the left neighbour's `auto_right`, and so on). A blank facing list adds no restriction.
- **Re-roll:** only the cell the button is pressed on re-rolls. Cells a drag passes over keep their tile if it is already a valid choice.
- **Tile Maker and magenta:** converted to real transparency on load, so the next save writes it.

Defaults chosen without asking:
- Lists hold cell names of the same sheet (`"AB"`). Neighbours from another tile set are ignored, and a listed tile must share the `auto_group`.
- If no same-group neighbour restricts the cell, the selected tile is drawn.
- The only valid choice stays put when clicked again.
- `ParseTileSheet` skips listed names that are not cells of the sheet, so a half-typed name cannot stop the game loading. Tile Maker marks them.

# Research
- The blur comes from `DrawWorldView.DrawArt`: a scaled GDI+ `TextureBrush` ignores `InterpolationMode` (measured: every pixel blended). `DrawImage` honours it. `DrawSecondaryTiles` and the palette already use `DrawImage`.
- Full screen at 1920x1080, `DrawImage` per tile on a premultiplied bitmap against the brush: 49 ms / 34 ms at 8 px, 26 / 32 at 12 px, 11 / 30 at 16 px.
- `PaintTiles` repaints the previous cell on each mouse move, so a drag must not re-roll.
- A cell needs a `type` to be valid JSON for the game, so the auto fields need one too.

# Implementation Plan
1. Core: `AutoTileRule`, `TileSheet.AutoTiles`, `TileSheet.TransparentColor`, parsing in `ParseTileSheet`.
2. Tile Maker: `TilesetSheet.SetAutoTiles` and readers, five fields in the form, magenta cleared in `Load`.
3. World Map Editor: `ChooseAutoTile` used by `PaintTiles`, `EditorState.AutoTiles` set by `SetAutoTiles`, the checkbox in `LayerControls`.
4. World Map Editor: `LoadTileImage` (magenta, premultiplied) for both sheet loaders; `DrawWorldView` draws with `DrawImage`.
5. Game: `HideTransparentColor` applied to tile sheets in `LoadSpriteTextures`.

# Testing Plan
- Unit tests for each Command and for `TilesetSheet`, with sheets made in the tests.
- `DrawWorldView`: a two-colour checkerboard scaled up shows only its two colours.
- Manual: the checkbox and the Tile Maker fields, which are `Views/` wiring.
