# World Map Editor

`tools/Beacon.WorldMapEditor` is a WinForms tool (Windows only, `net10.0-windows`) that generates the whole world from `src/Content/Config/world_generation.json`, shows it, marks out named regions of it, draws or erases its tiles and places Beacons. Run it with `dotnet run --project tools/Beacon.WorldMapEditor`; it finds `src/Content` by walking up from the build output to `Beacon.slnx`. Plan: `agent_docs/plans/december_2026/initial_world_map/plan.md`. The game starts in the saved world (see "Loading in the game").

## Using it
- The world opens fitted to the window, and stays fitted on resize until you pan or zoom.
- Drag with the middle button (or, in Regions and Beacons modes, the right), or use the arrow keys, to pan.
- The mouse wheel zooms about the cursor, from the whole-world fit to 64 px per tile. Zooming all the way out re-centres the world, which is the way back after panning it off screen.
- A dotted rectangle in the middle of the map marks what one gameplay screen holds (`Camera.ViewWidth` x `ViewHeight`, the view below the HUD), in every mode.
- The status line shows the tile under the cursor (x from 0, y down with sea level at 0) and the zoom.

## Modes
The **Mode** menu chooses what the left and right buttons edit: **Regions** (the default), **SecondaryRegions**, **Tiles** or **Beacons**.

## Tiles
- A grid of every tile in `tiles.pixels.json`, laid out as in the sheet, replaces the settings panel in this mode. Click one to select it (ground, AA, at launch).
- Hold the left button to draw the selected tile, one tile wide, and the right button to erase. Erasing leaves water (CB) from sea level (y >= 0) down and nothing above.
- Drawing is kept when the world is saved, in the region files. **Tiles outside every region are not saved**; the status line counts them until a region covers them.
- Every setting and **New seed** rebuild the world, which erases what was drawn, so the editor asks first. Refusing keeps the old value.

## Regions
These apply in Regions mode, apart from the list and its buttons, which always work.

- A region is a named rectangle of tiles, drawn over the map as an outline with its name. The list on the left holds them all.
- Left-drag from empty world to draw one; releasing asks for its name, and cancelling discards it.
- Click a region, or its name in the list, to select it. Drag inside to move it, or a corner handle to resize it.
- **Rename** (F2, the button, or a double-click in the list) and **Delete** (the key or the button) act on the selected region. Escape deselects.
- Each side is `TileRegion.MinSize` to `TileRegion.MaxSize` tiles (the Core constants), regions never overlap (touching is fine), and names are unique and use only lowercase letters, digits and `_`, as they become file names. Windows device names (`con`, `prn`, `aux`, `nul`, `com0`-`com9`, `lpt0`-`lpt9`) are refused for the same reason.
- A rectangle that breaks the overlap rule shows in red. A new one is then not created; a moved or resized region stays at its last valid bounds.

## Secondary Regions
Plan: `agent_docs/plans/december_2026/editor_secondary_regions/plan.md`.

- In Secondary Regions mode the rectangle gestures of Regions work on a second list, the Secondary Regions: draw, select, move, resize, rename (F2) and delete. They are drawn dashed and light blue, in every mode, and they **may overlap** each other and the main regions, never shown red. `TileRegion.MinSize`/`MaxSize` and the name rules still apply; names are unique within the list (a main region may share one, as the files differ).
- The panel on the right (Regions and Secondary Regions modes) shows the selected region's name. For a Secondary Region it also holds Order (never 0, default -1: negative is behind the Main Layer), Parallax X and Y (default 1) and Repeat X and Y. A parallax that is not a number is marked and not applied. Edits apply at once and mark the document unsaved.
- State: `EditorState.SecondaryRegions` / `SelectedSecondary`; `ActiveRegions` / `ActiveSelected` pick the list for the mode, so the region Commands serve both. A Secondary Region is a `WorldRegion` whose `Layer` (`SecondaryLayer`) is set. `SetRegionLayer` applies the panel's edits. `SecondaryTiles` keeps each region's tiles by world position, so that saving writes back what was read (drawing them is a later subtask).

### Secondary region files
`src/Content/World/Regions/<name>.secondary`, one per Secondary Region, beside the `.region` files and following the same folder rules (a `.secondary` file that matches no region is removed, others are left alone; temp file then move). A broken file is refused at launch with its path. Files are read in file-name order.

Format (version 1), little-endian; `n` and `m` are the lengths of the name and the sheet name:

| Content | Type |
|---|---|
| magic `BWSR` | 4 ASCII |
| format version, `1` | u16 |
| `n`, then the region name | u8, UTF-8 |
| Order (never 0) | i32 |
| Parallax X, Parallax Y | f64, f64 |
| repeat flags: bit 0 X, bit 1 Y | u8 |
| bounds: x, y | i32, i32 |
| bounds: width, height | u16, u16 |
| `m`, then the tile sheet name | u8, UTF-8 |
| stored tiles' top-left x, y (world tiles) | i32, i32 |
| stored tiles' width and height | u16, u16 |
| the stored tile ids, row-major | u16 each |

The stored tiles are the smallest rectangle holding the non-empty tiles of the bounds (0 x 0, at the bounds' corner, when all are empty), so a mostly empty region is small. `ReadSecondaryRegion` rebuilds a full-size map and rejects another magic or version, Order 0, stored tiles outside the bounds, and a short or overlong file. `WriteSecondaryRegion` and `ReadSecondaryRegion` are in `Beacon.Core/Commands/World/`, for the game to read.

**Mask (version 2).** A region may have a binary mask over its full bounds, to keep its tiles from showing "outside" (an interior). A file without a mask stays version 1; one with at least one masked tile is version 2 and appends, after the stored tiles, `ceil(width * height / 8)` bytes: one bit per tile of the bounds, row-major, low bit first, set = masked. Nothing is saved for a region with no masked tile. **Every tile outside the region's bounds is always masked**; that is implied, never stored.

**In the game** `ParseWorldSecondaryRegions` passes the mask to `TileLayer.Mask` (anchored at the bounds' corner; a region with no stored mask gets an all-clear one, so its outside is still hidden). `PlaceLayerTiles` already cuts a layer's tiles at the Main Layer's tile borders, so it drops the pieces whose Main Layer tile (`LightTile`) is masked or outside the mask's extent: the mask scrolls with the Main Layer while the tiles scroll with their parallax.

**In the editor**, Secondary Regions mode has an **Edit Mask** button in the properties panel (it toggles `EditorState.EditingMask`; leaving the mode ends it). While editing, masked tiles of the selected region, and everything outside its bounds, show purple (`DrawSecondaryMask`), left-drag masks and right-drag unmasks (`PaintTiles` -> `SetSecondaryMask`, the single mutator of `EditorState.SecondaryMasks`); middle-drag pans. Renaming and deleting a region carry its mask along.

## Drawing into Secondary Regions
- Tiles mode has a **Draw on** dropdown above the palette: **Main Layer** (default, `EditorState.DrawTarget` null) or a Secondary Region by name. The list is read (`ListDrawTargets`) whenever the panel is shown or opened; a target whose region is gone reverts to the Main Layer. Changing it never modifies the document.
- With a Secondary Region as the target, `PaintTiles` sends left-drag (selected tile) and right-drag (erase to 0) to `SetSecondaryTile`, the single mutator of `EditorState.SecondaryTiles` while painting; tiles outside the region's bounds are ignored. `DrawSecondaryTiles` shows the Secondary Regions' tiles on the map (see Layer visibility).
- Tiles are kept at world positions, so moving or resizing a region leaves them in place; `EndRegionDrag` drops those that no longer fit inside. Renaming a Secondary Region carries its tiles and target along. Saving trims them as in the file format above.

## Layer visibility
- Tiles mode has a **Show** dropdown under **Draw on** (`EditorState.LayerVisibility`, a view setting never saved and never marking the document unsaved, set by `SetLayerVisibility`): Show All Regions (default), Show Other Regions Faded, Show Active Region Only. The active layer is the Draw on choice; the Main Layer follows the same rule as the Secondary Regions (`ResolveLayerOpacity`: 1, `Faded` 0.3 or 0).
- `DrawMainLayerFade` fades or hides the Main Layer by covering the drawn map with the background color at the matching alpha. `DrawSecondaryTiles` then draws every visible Secondary Region by ascending Order, with a color matrix (art) or alpha brush (flat colors), and only the tiles in view. Limitation: all Secondary Regions draw in front of the Main Layer, whatever their Order, as the Main Layer's bitmap is opaque.

## Beacons
- **Add Beacon**, in the menu bar in this mode only, puts one on the tile at the centre of the view.
- Each is drawn as the first idle frame of `beacon.pixels.json` (read at launch), at its size in the game against the tiles, its origin on the centre of its tile. Zoomed out too far to see that, a dot marks it.
- Left-drag a Beacon by its sprite or tile to move it; this selects it. Where several are under the cursor, the one whose tile is nearest is grabbed.
- The **Beacons** list below the regions shows them in file order, the first marked as the start, in every mode. Picking one switches to Beacons mode and centres the view on it.
- **Remove** (the button, or the Delete key from the list or in Beacons mode) deletes the selected one; Escape deselects. Removing the first moves the start to the next. The game needs at least one.
- Each has a yellow circle of its reach: the bound where the last, unbounded Dark Level starts in `dark_level_bands.json` (read at launch). Tile shading has its own, separate `LightMap.FalloffRadius`.
- Beacons also show in Tiles mode, without circles or the selection outline; Regions mode hides them. In both modes the solid tiles (ground and water) are drawn in front of the sprite, as in the game. Rebuilding the world keeps them.
- They are saved to `src/Content/World/beacons.json`: `{ "beacons": [ "X,Y" ] }` in tiles, one a line, in the order they were added. A missing file means none; a broken one is refused at launch like a broken `regions.json`. The game places them all and starts the player at the first one, the only one lit; test levels 1-3 keep the Beacons of their level files.

## Tuning
- The panel on the right has one box per setting, grouped as World bounds, Mountains, Roughness and Limits. Each keystroke regenerates the world (about 20 ms at the default size) and keeps the pan and zoom.
- A value that is not a number or breaks a rule is shaded, marked, and explained under the boxes. It is not applied, so the last valid world stays. It is applied by itself once other edits make it valid: a minimum can be raised past its maximum before the maximum is.
- **New seed** picks a random seed.
- **Save** (Ctrl+S) writes the regions, the Beacons, the settings in use (never a rejected value) and each region's tile map, then says in the status line how many tile map files it wrote and removed. `*` in the title marks unsaved changes, and closing with them asks to save, discard or cancel.
- The arrow keys move the caret while a box has focus, and choose a region or Beacon while its list has it. Move the mouse over the map to pan with them again.

## Generation
- `ValidateWorldGenerationSettings` holds the rules for the file and the panel, including sizes too large to generate (its `Max*` constants), since a mistyped digit is applied at once. `ParseWorldGenerationSettings` also rejects fractions for whole-number fields.
- Settings (the parent plan's "Generation settings" table is out of date). Lengths are tiles, Y is down, sea level is 0:
  - `seed`, `width`, `topY` / `bottomY`: the random source and the world bounds.
  - `highestY` / `lowestY`: the range the ground stays in (`highestY` is the smaller number). Lower `lowestY` (a larger number) for more water.
  - `mountainWidthMin` / `Max`: width from valley to valley.
  - `peakSharpness`: at least 1; higher pulls the slopes in under the peak.
  - `roughness`: 0 to 1, how far the fractal detail strays from the smooth curve. 0 is the bare curve.
  - `maxStep`: the largest step between neighbouring columns, 0 for none.
- One `System.Random(seed)` draws the mountains first, then each mountain's displacement from left to right. Changing the order changes every world.
- There is no flat ground and no mountain count: mountains are laid end to end across the width, each a raised cosine from valley to peak to valley. Peaks come from the top 40% of the range and valleys from the bottom 40%.
- Each mountain is then broken up by midpoint displacement (`GenerateWorldSurface.Displace`), its two ends held still. `Ruggedness` sets how bump height shrinks with bump length.
- Ground pushed out of the range is folded back in, not clamped, which would cut plateaus.
- A mountain steeper than the step limit allows is widened, up to `mountainWidthMax`; otherwise `maxStep` shaves it into a straight-sided triangle. Narrow limits (a low `mountainWidthMax` or `maxStep`) can still do that.
- `maxStep` only moves a column toward its neighbour, so it cannot push one out of the range.

## Region file
- `src/Content/World/regions.json`: `{ "regions": { "name": "X,Y,Width,Height" } }` in tiles, one region a line, in the order they were added. Save keeps the file's line endings and creates the folder.
- A missing file means no regions. A file that breaks a rule, or holds anything else, is refused at launch with its path and the reason, and the editor does not open, so a save cannot overwrite it.
- Regions are not tied to the world's bounds: a drag can reach past them, and tuning can shrink the world from under a region.

## Region tile maps
`src/Content/World/Regions/<name>.region` holds one region's tiles, cut from the world as shown: generated, with what was drawn. The game loads them (see "Loading in the game").

At launch the editor generates the world and lays each region's file over it, so drawn tiles come back. A broken file is refused like a broken `regions.json`. Tiles that differ from the generated ones count as drawn, including any left by editing `world_generation.json` outside the editor: the saved files win until a setting is changed in the editor.

### Folder rules
- Every save rewrites a file for every region from the world in the editor.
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
- `WriteRegionTileMap` and `ReadRegionTileMap` are the whole format and are in `Beacon.Core/Commands/World/`. `ReadRegionTileMap` returns a `TileRegion` (indexed `[x, y]`) and rejects another magic or version, and a file shorter or longer than its header says.

## Loading in the game
- `Beacon.Web.csproj` embeds `src/Content/World/*.json` `Regions/*.region` `Regions/*.secondary` and `beacons.light`, so a save shows up in the game after the game is rebuilt; the build first rebakes the light of the Beacons the edit changed (see "Light cache" in `beacon_light.md`).
- `LoadWorld` (at launch, and on key 0) reads them; `ParseWorld` reads every region, places those near the spawn (see "Streaming" in `tile_regions.md`) and places every Beacon; `LoadLightCache` then takes each Beacon's light from `beacons.light` (see "Light cache" in `beacon_light.md`). The player spawns on the first Beacon's tile and falls to the ground below. `ParseWorldSecondaryRegions` then turns every embedded `.secondary` file into a tile layer (see "Secondary Regions" in `tile_layers.md`). There are no enemies.
- The load fails, naming the file, for a missing or broken file, a `beacons.json` with no Beacons, a `.region` file that does not cover its `regions.json` bounds, or a `beacons.light` that lacks a Beacon or is out of date for one (the editor does not rebake it; building the game does).
- The editor does not check where the first Beacon is: outside every region, or inside ground, the player starts stuck in solid.
- The readers and region rules (`ParseWorldRegions`, `ParseWorldBeacons`, `ReadRegionTileMap`, `WriteRegionTileMap`, `CheckWorldRegionName`, `CheckWorldRegionPlacement`) and `WorldRegion` live in Core, shared by the game and the editor.

## Design notes
- `EditorState.Painted` holds only the tiles that differ from the generated world. `SetWorldTile` is the one place that changes a tile: it keeps `Painted`, the overview bitmap and the unsaved flag in step.
- `SaveWorld` writes the regions, then the Beacons, then the settings, then the tile maps. The settings save clears the unsaved flag, so `SaveWorld` sets it again until the tile maps are written.
- A press that travels under `ContinueRegionDrag.ClickDistance` screen pixels is a click: zoomed out, one pixel is several tiles.
- Corners are grabbed within `FindRegionHandle.GrabDistance` pixels, less from inside a small region so that it can still be moved.
- The drag conventions are copied from the Region Editor; no code is shared.
- `SettingFields` lists every setting in the file's order; the formatter, the panel and `ApplySettingEdit` all read it. A new setting goes there, in `WorldGenerationSettings`, in the parser and in the validation.
- Save writes the file's own layout (`peakSharpness` keeps its `.0`) and keeps its line endings, so saving unedited settings changes no byte.
- The save and close conventions are copied from the Region Editor; no code is shared.
- `GenerateWorld` (settings → world and overview) is the entry point for changing settings at runtime; `OpenWorld` only reads the files and calls it.
- Zoomed out, every tile but water has the ground's flat color.
- Below 8 px per tile `DrawWorldView` scales a one-pixel-per-tile overview bitmap. From 8 up it fills runs of each tile id with a texture brush of the tile's art; drawing tile by tile would be too slow.
- `Views/` only wires input to Commands and is not unit tested.
