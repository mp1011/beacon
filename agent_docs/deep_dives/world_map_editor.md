# World Map Editor

`tools/Beacon.WorldMapEditor` is a WinForms tool (Windows only, `net10.0-windows`) that generates the whole world from `src/Content/Config/world_generation.json`, shows it, and marks out named regions of it. Run it with `dotnet run --project tools/Beacon.WorldMapEditor`; it finds `src/Content` by walking up from the build output to `Beacon.slnx`. Plan: `agent_docs/plans/december_2026/initial_world_map/plan.md`. The game does not use the world yet.

## Using it
- The world opens fitted to the window, and stays fitted on resize until you pan or zoom.
- Drag with the middle or right button, or use the arrow keys, to pan.
- The mouse wheel zooms about the cursor, from the whole-world fit to 64 px per tile. Zooming all the way out re-centres the world, which is the way back after panning it off screen.
- The status line shows the tile under the cursor (x from 0, y down with sea level at 0) and the zoom.

## Regions
- A region is a named rectangle of tiles, drawn over the map as an outline with its name. The list on the left holds them all.
- Left-drag from empty world to draw one; releasing asks for its name, and cancelling discards it.
- Click a region, or its name in the list, to select it. Drag inside to move it, or a corner handle to resize it.
- **Rename** (F2, the button, or a double-click in the list) and **Delete** (the key or the button) act on the selected region. Escape deselects.
- Each side is `TileRegion.MinSize` to `TileRegion.MaxSize` tiles (the Core constants), regions never overlap (touching is fine), and names are unique and use only lowercase letters, digits and `_`, as they become file names. Windows device names (`con`, `prn`, `aux`, `nul`, `com0`-`com9`, `lpt0`-`lpt9`) are refused for the same reason.
- A rectangle that breaks the overlap rule shows in red. A new one is then not created; a moved or resized region stays at its last valid bounds.

## Tuning
- The panel on the right has one box per setting, grouped as World bounds, Mountains, Roughness and Limits. Each keystroke regenerates the world (about 20 ms at the default size) and keeps the pan and zoom.
- A value that is not a number or breaks a rule is shaded, marked, and explained under the boxes. It is not applied, so the last valid world stays. It is applied by itself once other edits make it valid: a minimum can be raised past its maximum before the maximum is.
- **New seed** picks a random seed.
- **Save** (Ctrl+S) writes the regions, the settings in use (never a rejected value) and each region's tile map, then says in the status line how many tile map files it wrote and removed. `*` in the title marks unsaved changes, and closing with them asks to save, discard or cancel.
- The arrow keys move the caret while a box has focus, and choose a region while the list has it. Move the mouse over the map to pan with them again.

## Generation
- The settings and their meanings are in the parent plan's "Generation settings" table. `ValidateWorldGenerationSettings` holds the rules for the file and the panel. It also rejects negative spacing, heights, amplitude or `maxStep`, a sharpness or wavelength that is not positive, and sizes too large to generate (its `Max*` constants), since a mistyped digit is applied at once. `ParseWorldGenerationSettings` also rejects fractions for whole-number fields.
- One `System.Random(seed)` draws the mountains first, then each noise octave's lattice. Changing the order changes every world.
- Peak centers are whole columns. A center too close to an earlier peak is redrawn up to 100 times, then that mountain is left out, so a crowded config yields fewer than `mountainCount`.
- Noise octaves with a wavelength under one tile are skipped.
- `maxStep` is applied after the clamp, so it cannot push a column out of the surface range.

## Region file
- `src/Content/World/regions.json`: `{ "regions": { "name": "X,Y,Width,Height" } }` in tiles, one region a line, in the order they were added. Save keeps the file's line endings and creates the folder.
- A missing file means no regions. A file that breaks a rule, or holds anything else, is refused at launch with its path and the reason, and the editor does not open, so a save cannot overwrite it.
- Regions are not tied to the world's bounds: a drag can reach past them, and tuning can shrink the world from under a region.

## Region tile maps
`src/Content/World/Regions/<name>.region` holds one region's tiles, cut from the generated world. The game does not load these yet.

### Folder rules
- Every save rewrites a file for every region; the generator is the source of truth, so hand edits are lost.
- A `.region` file that matches no region (deleted or renamed) is removed. Anything else in the folder is left alone.
- Each file is written under a temporary `.tmp` name and moved into place, so a failed save leaves no half-written `.region`.
- A file that cannot be written or removed stops the save with an error naming it, and the document stays unsaved. Files handled before it keep their new content; saving again finishes the job.

### Format (version 1)
Little-endian. `n` is the length of the sheet name, `w` and `h` the size in tiles.

| Offset | Bytes | Type | Content |
|---|---|---|---|
| 0 | 4 | ASCII | magic `BWRG` |
| 4 | 2 | u16 | format version, `1` |
| 6 | 1 | u8 | `n` |
| 7 | `n` | UTF-8 | tile sheet name, `tiles` |
| 7 + `n` | 4 | i32 | origin x, in tiles |
| 11 + `n` | 4 | i32 | origin y, in tiles (down is positive, sea level 0) |
| 15 + `n` | 2 | u16 | `w` |
| 17 + `n` | 2 | u16 | `h` |
| 19 + `n` | `w` x `h` x 2 | u16 each | tile ids, row-major: the tile `x` right and `y` down of the origin is number `y * w + x` |

- With the `tiles` sheet the header is 24 bytes. Ids are 0 empty, 1 ground (AA) and 18 water (CB).
- Tiles of a region that reach outside the generated world are empty.
- `WriteRegionTileMap` and `ReadRegionTileMap` are the whole format and use no WinForms, so a Core reader can be ported from the latter. It returns Core's `TileRegion` (indexed `[x, y]`) and rejects another magic or version, and a file shorter or longer than its header says.

## Design notes
- `SaveWorld` writes the regions, then the settings, then the tile maps. The settings save clears the unsaved flag, so `SaveWorld` sets it again until the tile maps are written.
- A press that travels under `ContinueRegionDrag.ClickDistance` screen pixels is a click: zoomed out, one pixel is several tiles.
- Corners are grabbed within `FindRegionHandle.GrabDistance` pixels, less from inside a small region so that it can still be moved.
- The drag conventions are copied from the Region Editor; no code is shared.
- `SettingFields` lists every setting in the file's order; the formatter, the panel and `ApplySettingEdit` all read it. A new setting goes there, in `WorldGenerationSettings`, in the parser and in the validation.
- Save writes the file's own layout (`peakSharpness` keeps its `.0`) and keeps its line endings, so saving unedited settings changes no byte.
- The save and close conventions are copied from the Region Editor; no code is shared.
- `GenerateWorld` (settings → world and overview) is the entry point for changing settings at runtime; `OpenWorld` only reads the files and calls it.
- Below 8 px per tile `DrawWorldView` scales a one-pixel-per-tile overview bitmap. From 8 up it fills runs of each tile kind with a texture brush of the tile's art; drawing tile by tile would be too slow.
- `Views/` only wires input to Commands and is not unit tested.
