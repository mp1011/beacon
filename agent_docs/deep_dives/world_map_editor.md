# World Map Editor

`tools/Beacon.WorldMapEditor` is a WinForms tool (Windows only, `net10.0-windows`) that generates the whole world from `src/Content/Config/world_generation.json`, shows it, marks out named regions of it, draws or erases its tiles and places Beacons. Run it with `dotnet run --project tools/Beacon.WorldMapEditor`; it finds `src/Content` by walking up from the build output to `Beacon.slnx`. Plan: `agent_docs/plans/december_2026/initial_world_map/plan.md`. The game starts in the saved world (see "Loading in the game").

## Using it
- The world opens fitted to the window, and stays fitted on resize until you pan or zoom.
- Drag with the middle button (or, in Regions and Beacons modes, the right), or use the arrow keys, to pan.
- The mouse wheel zooms about the cursor, from the whole-world fit to 64 px per tile. Zooming all the way out re-centres the world, which is the way back after panning it off screen.
- A dotted rectangle in the middle of the map marks what one gameplay screen holds (`Camera.ViewWidth` x `ViewHeight`, the view below the HUD), in every mode.
- The status line shows the tile under the cursor (x from 0, y down with sea level at 0) and the zoom.

## Modes
The **Mode** menu chooses what the left and right buttons edit: **Regions** (the default), **Tiles** or **Beacons**.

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
- `Beacon.Web.csproj` embeds `src/Content/World/*.json` `Regions/*.region` and `beacons.light`, so a save shows up in the game after the game is rebuilt; the build first rebakes the light of the Beacons the edit changed (see "Light cache" in `beacon_light.md`).
- `LoadWorld` (at launch, and on key 0) reads them; `ParseWorld` reads every region, places those near the spawn (see "Streaming" in `tile_regions.md`) and places every Beacon; `LoadLightCache` then takes each Beacon's light from `beacons.light` (see "Light cache" in `beacon_light.md`). The player spawns on the first Beacon's tile and falls to the ground below. There are no enemies or tile layers.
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
