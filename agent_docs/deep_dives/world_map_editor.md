# World Map Editor

`tools/Beacon.WorldMapEditor` is a WinForms tool (Windows only, `net10.0-windows`) that generates the whole world from `src/Content/Config/world_generation.json`, shows it, marks out named regions of it, draws or erases its tiles and places Beacons and enemies. Run it with `dotnet run --project tools/Beacon.WorldMapEditor`; it finds `src/Content` by walking up from the build output to `Beacon.slnx`. Plan: `agent_docs/plans/december_2026/initial_world_map/plan.md`. The game starts in the saved world (see "Loading in the game").

## Using it
- The world opens fitted to the window, and stays fitted on resize until you pan or zoom.
- Drag with the middle button (or, in Regions, Beacons and Object Placement modes, the right), or use the arrow keys, to pan.
- The mouse wheel zooms about the cursor, from the whole-world fit to 64 px per tile. Zooming all the way out re-centres the world, which is the way back after panning it off screen.
- A dotted rectangle in the middle of the map marks what one gameplay screen holds (`Camera.ViewWidth` x `ViewHeight`, the view below the HUD), in every mode.
- The status line shows the tile under the cursor (x from 0, y down with sea level at 0) and the zoom.

## Modes
The **Mode** menu chooses what the left and right buttons edit: **Regions** (the default), **SecondaryRegions**, **Tiles** or **Beacons**; **Object Placement** adds, moves and deletes enemies (see below); **View Light Levels** edits only the Dark Level bounds (see below). `NameEditorMode` gives each menu label.

## Tiles
- **Invariant:** a region lists every set its tiles use. `AddUsedTileSets` appends the missing sets (marking the document unsaved) when a region drag ends, a region is added, the world is rebuilt (`GenerateWorld`) and a paint stroke ends (so erasing to water in a region without `tiles` adds `tiles`).
- The right panel shows **each tile set of the selected region, stacked** and scrolling: the set's name, a **Remove** button and a grid of all its tiles laid out as in its sheet. Clicking a tile of any set selects it (`PickPaletteTile`): one tile across all sets, outlined in its own grid, `SelectedTile` being a catalog-slot number. Selecting a region that does not list the selected tile's set selects the first tile of its first set (`KeepSelectedTileListed`, also run when a set is removed). `LocateTileArt` resolves a tile number to its set's picture and cell (through `TileSheet.SourceRegion`), for `DrawWorldView` and `DrawSecondaryTiles`; zoomed out, `RenderWorldOverview.ColorOf` keeps water and paints everything else as ground. **Add Tile Set** lists the sets of `src/Content` the region does not list (disabled when none). Both mark the document unsaved and work on main and secondary regions alike (`AddTileSet`, `RemoveTileSet`, `ListAddableTileSets`).
- **Remove** is refused, with a message giving the number of tiles using the set, while any tile inside the region's bounds uses it (`CountTileSetUse`: for a main region every non-empty tile of the world there, so `tiles` stays while generated ground or water does; tiles outside the bounds do not count). The last set of a region cannot be removed.
- **The catalog** (`LoadTileSetCatalog`, `EditorState.TileSetNames` / `TileSets`, `WorldImages.TileSetImages`): a tile set is a `<name>.pixels.json` directly in `src/Content` whose cells are all two capital letters (at least one) with its `<name>.pixels.png`; sprite and HUD sheets, a JSON without its picture and broken files are not offered. `tiles` is always slot 0. The editor's tile numbers (the world, `SecondaryTiles`, `SelectedTile`) use slots of this catalog; `TileSlots` translates to and from each file's own list on save and open, so removing a set never renumbers drawn tiles. `WorldRegion.TileSets` carries a region's list (null means just `tiles`), read from its `.region`/`.secondary` file; `regions.json` does not hold it.
- A region file that lists a set that is not in the catalog stops the launch with the file's path and the set's name.
- Hold the left button to draw the selected tile, one tile wide, and the right button to erase. Erasing leaves water (CB) from sea level (y >= 0) down and nothing above.
- Drawing is kept when the world is saved, in the region files. **Tiles outside every region are not saved**; the status line counts them until a region covers them.
- Every setting and **New seed** rebuild the world, which erases what was drawn, so the editor asks first. Refusing keeps the old value.

### Auto tiles
Plans: `agent_docs/plans/december_2026/tools/auto_tile/plan.md`, reworked in `agent_docs/plans/december_2026/tools/tile_maker/auto_tile_rework/plan.md`.

- **Enable Auto Tiles** in the palette panel (`EditorState.AutoTiles`, off at launch, never saved) lets `ChooseAutoTile` pick each tile drawn, in main and secondary regions. Erasing is unaffected.
- An **auto region** is a rectangle of a set's cells that repeats as one pattern. Its upper left cell holds its size in the set's JSON, `auto_tiles_x` and `auto_tiles_y`, edited in Tile Maker. `ParseTileSheet` maps every tile of a region to it in `TileSheet.AutoTiles`. It skips a region that leaves the sheet, holds a cell the JSON does not describe, or overlaps an earlier one (reading order of the upper left cells). The game ignores them.
- Each of the four neighbors of the same set and region asks for the tile that continues the pattern from it, wrapping around at the region's edges. The tile asked for by the **most** neighbors is drawn, one of them at random on a tie. The pattern follows the neighbors, not a fixed world grid, because drawn areas start at any offset.
- Along a side one tile long there is no pattern, so a 2x1 region ignores the neighbors above and below. The selected tile, which can be any tile of the region, is drawn as it is when it is in no region or no neighbor asks for a tile. Neighbors are never changed.
- Pressing on a tile that is already one of several tied choices swaps it for another. A drag keeps such tiles: `PaintTiles` repaints the previous tile on every mouse move, so it rerolls only the first tile of a stroke.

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

- In Secondary Regions mode the rectangle gestures of Regions work on a second list, the Secondary Regions: draw, select, move, resize, rename (F2) and delete. They are drawn dashed and light blue, in every mode, and they **may overlap** each other and the main regions, never shown red. The name rules apply, but not the size limits: each side is 1 to 65535 tiles (`CheckWorldRegionPlacement.MaxSecondarySize`), so a small repeating pattern can cover a huge area. Instead the rectangle around a region's **painted tiles** is at most `TileRegion.MaxSize` (256) on a side; names are unique within the list (a main region may share one, as the files differ).
- The panel on the right (Regions and Secondary Regions modes) shows the selected region's name. For a Secondary Region it also holds Order (never 0, default -1: negative is behind the Main Layer), Parallax X and Y (default 1) and Repeat X and Y. A parallax that is not a number is marked and not applied. Edits apply at once and mark the document unsaved.
- State: `EditorState.SecondaryRegions` / `SelectedSecondary`; `ActiveRegions` / `ActiveSelected` pick the list for the mode, so the region Commands serve both. A Secondary Region is a `WorldRegion` whose `Layer` (`SecondaryLayer`) is set. `SetRegionLayer` applies the panel's edits. `SecondaryTiles` keeps each region's tiles by world position, so that saving writes back what was read (drawing them is a later subtask).

### Secondary region files
`src/Content/World/Regions/<name>.secondary`, one per Secondary Region, beside the `.region` files and following the same folder rules (a `.secondary` file that matches no region is removed, others are left alone; temp file then move). A broken file is refused at launch with its path. Files are read in file-name order.

Format (version 4), little-endian; `n` is the length of the name. **Versions 1 to 3** are still read. Version 3 differs only in its mask (below). Versions 1 and 2 have one sheet name (u8 length, UTF-8) where later ones have the list and no mask flag: the version tells whether a mask follows (2) or not (1). Writers write only version 4:

| Content | Type |
|---|---|
| magic `BWSR` | 4 ASCII |
| format version, `4` | u16 |
| `n`, then the region name | u8, UTF-8 |
| Order (never 0) | i32 |
| Parallax X, Parallax Y | f64, f64 |
| repeat flags: bit 0 X, bit 1 Y | u8 |
| bounds: x, y | i32, i32 |
| bounds: width, height | u16, u16 |
| `c`, then `c` tile sheet names, different, in slot order (see the `.region` format for the tile number) | u8, then u8 length + UTF-8 each |
| 1 if a mask follows the tiles, else 0 | u8 |
| stored tiles' top-left x, y (world tiles) | i32, i32 |
| stored tiles' width and height | u16, u16 |
| the stored tile numbers, row-major | u16 each |

The stored tiles are the smallest rectangle holding the painted tiles of the bounds (0 x 0, at the bounds' corner, when there are none), at most 256 on a side. `ReadSecondaryRegion` returns that rectangle and its `TileOrigin`, never a map of the whole bounds, and rejects another magic or version, Order 0, stored tiles outside the bounds or over 256 on a side, a masked tile outside the bounds, and a short or overlong file. `WriteSecondaryRegion` and `ReadSecondaryRegion` are in `Beacon.Core/Commands/World/`, for the game to read.

**Mask.** A region may have a binary mask, to keep its tiles from showing "outside" (an interior). A file whose mask flag is 1 (a region with at least one masked tile) appends, after the stored tiles, an i32 count and that many masked tiles, each a u16 x and u16 y from the bounds' corner, ordered by row then column. Versions 2 and 3 instead hold one bit per tile of the bounds, row-major, low bit first. Nothing is saved for a region with no masked tile. **Every tile outside the region's bounds is always masked**; that is implied, never stored.

**In the game** `ParseWorldSecondaryRegions` gives each layer a `LayerMask` (the region's bounds and its masked tiles, so its outside is hidden even with none). `PlaceLayerTiles` already cuts a layer's tiles at the Main Layer's tile borders, so it drops the pieces whose Main Layer tile (`LightTile`) is masked or outside the mask's extent: the mask scrolls with the Main Layer while the tiles scroll with their parallax.

**In the editor**, Secondary Regions mode has an **Edit Mask** button in the properties panel (it toggles `EditorState.EditingMask`; leaving the mode ends it). While editing, masked tiles of the selected region, and everything outside its bounds, show purple (`DrawSecondaryMask`), left-drag masks and right-drag unmasks (`PaintTiles` -> `SetSecondaryMask`, the single mutator of `EditorState.SecondaryMasks`); middle-drag pans. Renaming and deleting a region carry its mask along.

## Drawing into Secondary Regions
- In Tiles mode the region list holds the main regions, then the Secondary Regions (labelled "(secondary)", so equal names differ), from `ListRegionEntries`; `PickRegionEntry` applies a pick and keeps at most one selected. The selected region is the one drawn in: `EditorState.DrawTarget` is derived from it (the selected Secondary Region's name, else null for the Main Layer), so there is no Draw on dropdown. Entering Tiles mode runs `NarrowSelectionToOne`, keeping the selection of the mode just left. Selecting never modifies the document.
- `PaintTiles` changes only tiles inside the selected region's bounds (main or secondary); with nothing selected it does nothing and the palette panel says to select a region. `ActiveIsSecondary` / `ActiveRegions` / `ActiveSelected` follow the selected kind in Tiles mode, so Rename, Delete and Escape work on either kind.
- With a Secondary Region as the target, `PaintTiles` sends left-drag (selected tile) and right-drag (erase to 0) to `SetSecondaryTile`, the single mutator of `EditorState.SecondaryTiles` while painting; tiles outside the region's bounds are ignored, as is a new tile that would stretch the painted rectangle past 256 on a side. `DrawSecondaryTiles` shows the Secondary Regions' tiles on the map (see Layer visibility).
- Tiles are kept at world positions, so moving or resizing a region leaves them in place; `EndRegionDrag` drops those that no longer fit inside. Renaming a Secondary Region carries its tiles and target along. Saving trims them as in the file format above.

## Layer visibility
- Tiles mode has a **Show** dropdown in the palette panel (`EditorState.LayerVisibility`, a view setting never saved and never marking the document unsaved, set by `SetLayerVisibility`): Show All Regions (default), Show Other Regions Faded, Show Active Region Only. The active layer is the selected region's (the Main Layer when a main region or none is selected); the Main Layer follows the same rule as the Secondary Regions (`ResolveLayerOpacity`: 1, `Faded` 0.3 or 0).
- `DrawMainLayerFade` fades or hides the Main Layer by covering the drawn map with the background color at the matching alpha. `DrawSecondaryTiles` then draws every visible Secondary Region by ascending Order, with a color matrix (art) or alpha brush (flat colors), and only the tiles in view. Limitation: all Secondary Regions draw in front of the Main Layer, whatever their Order, as the Main Layer's bitmap is opaque.

## Beacons
- **Add Beacon**, in the menu bar in this mode only, puts one on the tile at the centre of the view.
- Each is drawn as the first frame of each of its parts in `beacon.pixels.json` (read at launch), at their size and place in the game against the tiles (`LevelBeacon` holds the offsets). Zoomed out too far to see that, a dot marks it.
- Left-drag a Beacon by its sprite or tile to move it; this selects it. Where several are under the cursor, the one whose tile is nearest is grabbed.
- The **Beacons** list below the regions shows them in file order, the first marked as the start, in every mode. Picking one switches to Beacons mode and centres the view on it.
- **Remove** (the button, or the Delete key from the list or in Beacons mode) deletes the selected one; Escape deselects. Removing the first moves the start to the next. The game needs at least one.
- Each has a yellow circle of its reach: the bound where the last, unbounded Dark Level starts in `dark_level_bands.json` (read at launch, changed by the sliders of View Light Levels). Tile shading has its own, separate `LightMap.FalloffRadius`.
- Beacons also show in Tiles mode, without circles or the selection outline; Regions mode hides them. In both modes the solid tiles (ground and water) are drawn in front of the sprite, as in the game. Rebuilding the world keeps them.
- They are saved to `src/Content/World/beacons.json`: `{ "beacons": [ "X,Y" ] }` in tiles, one a line, in the order they were added. A missing file means none; a broken one is refused at launch like a broken `regions.json`. The game places them all and starts the player at the first one, the only one lit; test levels 1-3 keep the Beacons of their level files.

## Object Placement
Plan: `agent_docs/plans/december_2026/enemy_placement/plan.md`.

- The region list holds the main regions only. Picking one, also when it is already selected, selects it and centres the view on it (`CenterViewOnRegion`), keeping the zoom. The map does not edit regions in this mode (`FindRegionHandle` finds nothing), and the Delete key removes the selected region only while the region list has focus.
- The panel on the right, in this mode only (`ObjectsPanel`), has a dropdown of the enemy types in the order of `Config/enemies.json`, read at launch into Core's `EnemyTypeRegistry`, and **Add**, which puts one on the tile at the centre of the view (`AddWorldEnemy`), selects it and marks the document unsaved.
- Click an enemy, by its sprite or tile, to select it, which outlines it; a click on empty map deselects. Left-drag it to move it by whole tiles, across region borders too. Where several are under the cursor, the one whose tile is nearest is taken (`FindWorldEnemy`, `BeginEnemyDrag`, `ContinueEnemyDrag`).
- **Snap to floor** (`EditorState.SnapToFloor`, off at launch, never saved) makes an enemy fall when it is added or when a drag ends (`EndEnemyDrag`), whatever its type. A click, ticking the box or editing tiles moves none. `FindFloorTile` finds the first tile at or below its own that does not collide solidly and has ground (solid, window or platform) directly beneath. Outside the main regions counts as solid, so an enemy lands on a region's bottom row unless another region continues there. With no such tile, or outside every region, it stays where it was put.
- **Delete** removes the selected enemy (`DeleteWorldEnemy`) while the map or the right panel has focus, and does nothing with none selected. Escape deselects; while the dropdown is open it closes that instead.
- `EditorState.Enemies` is one list of Core's `EnemySpawn` in world tiles. Enemies belong to no region until `ExportRegionTileMaps` writes each into the file of the main region covering its tile, so moving, resizing or deleting a region, or rebuilding the world, leaves them in place. **Those outside every region are not saved**; the status line counts them (`DescribeUnsavedEnemies`).
- Each is drawn in this mode only, in front of the tiles, as the first frame of the animation its kind starts in (`EnemyKinds.StartAnimation`; art loaded by `LoadEnemyArt`), at game size and standing where the game's `PlaceOnTile` stands it (`LocateEnemyArt`). Zoomed out too far to see that, a dot marks it. Beacons show as in Tiles mode.
- A region file with an enemy type that `enemies.json` does not have stops the launch, naming the file and the type.
- The game spawns them once it is rebuilt (see "Loading in the game").

## View Light Levels
Plan: `agent_docs/plans/december_2026/light_viewer/plan.md`.

- Shows each tile's Dark Level (`FindDarkLevel` over the bands of `dark_level_bands.json`) from the **checked** Beacons: level 0 white, 1 green, 2 yellow, 3 orange, 4 red, 5 black (`RenderLightLevels.LevelColors`). Only the Main Layer's solid and window tiles are drawn (flat color zoomed out, art from `ArtScale` up); every other tile, platforms, background and empty ones included, shows its level color. Secondary Regions are not drawn. Beacons show as in Tiles mode. Every mouse button pans; the map is not edited.
- The Beacons list gets a checkbox per Beacon (`BeaconsPanel` swaps its list for a `CheckedListBox`). `EditorState.LitBeacons` holds the checked Beacons' tiles, a view setting never saved (`SetBeaconLit`). Opening the world checks only the first Beacon, the one the game lights. Moving a Beacon keeps its check, deleting it drops it.
- **The light is traced live**, not read from `beacons.light` (stale after any edit): `LightEditorBeacons` runs Core's `TraceLightWindow` and `SpreadLightWindow` (tuned by `Config/light_spread.json`, read by `OpenWorld` when present) on each checked Beacon and sets the editor's `LightMap`. `EditorBeaconLight` keeps each Beacon's solid window and light, so a Beacon is retraced only when its solid window changes.
- **What blocks light**, as in the game (`BuildEditorSolidWindow`): a tile outside every main region is solid, since the game stores nothing there; inside, a tile is solid when its type is `Solid` (water `CB` is typed solid in `tiles`). A region's tiles outside the generated world are empty. A Beacon outside every region is in solid and lights nothing.
- `EditorForm.ShowState` runs `RefreshLightLevels` in this mode (entering it, a check, a slider, a setting edit), which renders `WorldImages.LightLevels`, one pixel per tile of the whole world; `DrawWorldView` draws it in place of the overview. Measured on the shipped world (2026-12-21, Debug): about 0.8 s the first time (one trace), about 170 ms when nothing needs tracing (the render). Panning and zooming only redraw.
- **Up to Distance sliders** (`DarkBandsPanel`, on the right in this mode only; plan: `light_viewer/light_band_editor.md`): one per bounded Dark Level, 0 to 4, setting its `upToDistance` in whole tiles; level 5 has no bound. The arrow keys move a focused slider by one tile. `SetDarkBandBound` changes the shared `DarkLevelBands`, so the colors and the Beacons' reach circles follow at once. A slider stops one tile short of its neighbours, and level 0 stays past `killDistance`, because `ParseDarkLevelBands` refuses anything else: to raise several, start from the last.
- Saving writes `dark_level_bands.json` only if a slider changed a bound (`EditorState.DarkBandsEdited`). `SaveDarkLevelBands` replaces just the `upToDistance` values in the file as it is on disk, so other values edited by hand meanwhile are kept, but bounds edited by hand meanwhile are overwritten. The bands are global: they change the game's enemies, not only this view.

## Tuning
- The panel on the right has one box per setting, grouped as World bounds, Mountains, Roughness and Limits. Each keystroke regenerates the world (about 20 ms at the default size) and keeps the pan and zoom.
- A value that is not a number or breaks a rule is shaded, marked, and explained under the boxes. It is not applied, so the last valid world stays. It is applied by itself once other edits make it valid: a minimum can be raised past its maximum before the maximum is.
- **New seed** picks a random seed.
- **Save** (Ctrl+S) writes the regions, the Beacons, any edited Dark Level bounds, the settings in use (never a rejected value) and each region's tile map, then says in the status line how many tile map files it wrote and removed. `*` in the title marks unsaved changes, and closing with them asks to save, discard or cancel.
- **Broken slopes block saving.** A slanted tile in a main region whose line breaks off partway up a side (see "Slanted tiles" in `tile_collision_and_movement.md`) is outlined in red (`DrawBrokenSlants`) and named in the status line, and Save writes nothing until every one is joined (`RefuseBrokenSlants`, which throws `FormatException`). Choosing Save when closing then keeps the editor open. `EditorForm.ShowState` finds them again after each change (`FindBrokenWorldSlants`).
- The arrow keys move the caret while a box has focus, move a Dark Level slider that has it, and choose a region or Beacon while its list has it. Move the mouse over the map to pan with them again.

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

### Format (version 3)
Little-endian. `c` is the number of tile sheets, `n` the total size of their names with their length bytes, `w` and `h` the size in tiles. Writers write only version 3. Older files are still read, with no enemies: **version 2** ends after the tiles, and **version 1** also has one sheet name (a u8 length then UTF-8) where version 2 has the list.

| Offset | Bytes | Type | Content |
|---|---|---|---|
| 0 | 4 | ASCII | magic `BWRG` |
| 4 | 2 | u16 | format version, `3` |
| 6 | 1 | u8 | `c`, 1 to 64 |
| 7 | `n` | u8 length + UTF-8, `c` times | tile sheet names, different, in slot order |
| 7 + `n` | 4 | i32 | origin x, in tiles |
| 11 + `n` | 4 | i32 | origin y, in tiles (down is positive, sea level 0) |
| 15 + `n` | 2 | u16 | `w` |
| 17 + `n` | 2 | u16 | `h` |
| 19 + `n` | `w` x `h` x 2 | u16 each | tile numbers, row-major: the tile `x` right and `y` down of the origin is number `y * w + x` |
| then | 2 | u16 | the number of enemies |
| then | varies | u8 length + UTF-8, u16, u16, for each enemy | its type's name in `enemies.json`, and its tile's x and y from the origin (less than `w` and `h`) |

- A **tile number** is `slot * 1024 + cell` (`TileId`, the only place that does the arithmetic): the cell is the id in the sheet (1 to 676; 0 is empty) and the slot indexes the file's own list of sheets. Slot 0 keeps the old ids, 1 is ground (AA) and 18 water (CB) of `tiles`. A sheet may be listed without any tile using it; `ReadRegionTileMap` rejects a tile whose slot is past the list and an empty cell in a slot above 0.
- Tiles of a region that reach outside the generated world are empty.
- `WriteRegionTileMap` and `ReadRegionTileMap` are the whole format and are in `Beacon.Core/Commands/World/`. `ReadRegionTileMap` returns a `TileRegion` (indexed `[x, y]`) and rejects another magic or version, a file shorter or longer than its header and enemy count say, and an enemy outside the region. It checks that the tiles fit in the file before allocating them, as a damaged header can ask for billions. `TileRegion.Enemies` holds the enemies in world tiles, in file order.

## Loading in the game
- The game loads `tiles` and every other tile set a region file's tiles use (`ListWorldTileSets` in Core collects the names from the `.region` and `.secondary` files; `LoadTileSheet` in the web host and `BakeWorldLight` in the baker load them). `Beacon.Web.csproj` embeds every `src/Content/*.pixels.json` and `*.pixels.png` by pattern, so a set made in Tile Maker works after a rebuild with no project edit. A set that is used but missing or broken fails the load (and the bake), naming it.
- `Beacon.Web.csproj` embeds `src/Content/World/*.json` `Regions/*.region` `Regions/*.secondary` and `beacons.light`, so a save shows up in the game after the game is rebuilt; the build first rebakes the light of the Beacons the edit changed (see "Light cache" in `beacon_light.md`).
- `LoadWorld` (at launch, and on key 0) reads them; `ParseWorld` reads every region, places those near the spawn (see "Streaming" in `tile_regions.md`) and places every Beacon; `LoadLightCache` then takes each Beacon's light from `beacons.light` (see "Light cache" in `beacon_light.md`). The player spawns on the first Beacon's tile and falls to the ground below. `ParseWorldSecondaryRegions` then turns every embedded `.secondary` file into a tile layer (see "Secondary Regions" in `tile_layers.md`). The enemies in the region files spawn on their tiles, each in play only while its regions are loaded (see "Streaming the world" in `tile_regions.md`); a type that `enemies.json` does not have fails the load, and the build's light bake before it, naming the file and the type.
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
- Below 8 px per tile `DrawWorldView` scales a one-pixel-per-tile overview bitmap. From 8 up it draws each tile with `DrawImage` and nearest-neighbor scaling. Do not go back to a scaled `TextureBrush`: it ignores `InterpolationMode` and blurs the art. `LoadTileImage` makes the sheets premultiplied, which roughly halves the time (about 65 ms for a full 1920x1080 at 8 px, 6 ms at 16).
- Magenta (`TileSheet.TransparentColor`) in a tile picture is transparent: `LoadTileImage` clears it here, `HideTransparentColor` in the game.
- `ChooseDeleteTarget` decides whether the Delete key acts on a region, a Beacon or an enemy, by the focused list and then the mode. In Object Placement mode a region is normally selected, so a wrong choice there deletes it.
- `Views/` only wires input to Commands and is not unit tested.
- `DrawWorldView`, `DrawWorldBeacons` and `WorldCanvas` branch on `EditorMode.ViewLightLevels`, and `FindRegionHandle`, `NarrowSelectionToOne`, `ChooseDeleteTarget` and `WorldCanvas` on `ObjectPlacement`; a new mode must decide what each of them does.
