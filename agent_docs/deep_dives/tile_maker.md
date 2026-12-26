# Tile Maker

Run `dotnet run --project tools/Beacon.TileMaker` on Windows. Enter a description, choose the tile counts, and click Generate. Copy puts the current single megatile on the clipboard at native size.

The app runs a signed-in local Codex CLI in a per-request temporary directory. It looks for codex.exe on PATH, then in the Codex Desktop daemon releases. Set BEACON_CODEX_EXE to the full native executable path to select another installation. Codex needs image generation enabled and must deliver source.png to that directory.

PixelSnap samples the entire source on a grid of 16 × Tiles X by 16 × Tiles Y pixels, then quantizes the palette once. The continuous image has no internal separators. The previews share the last successfully validated bitmap and repeat it edge to edge. Inspect the repeated preview to judge how well the generated edges match.

## Drawing
With the left side empty, clicking a drawn tile in the sheet opens a copy of it there, or of its whole auto region, and selects the upper left cell of what was opened so that Insert puts it back in place. While something is shown, generated art included, a click on the sheet only selects; Clear empties the left side. A fully transparent tile does not open.

The palette above holds the colors the picture had when it was opened, transparency first (white with a red line), and keeps them when they are painted out. Clicking a swatch, or right-clicking a pixel, chooses the pen; the left button then draws, dragging draws a line, and the repeated preview follows. The sheet changes only on Insert, which does not ask about overwriting when the tile goes back to the cells it came from. Clear and Generate drop drawing that was not inserted, without asking.

`PenCursor` relies on Windows using the middle of an icon as its hotspot, so the pen's tip is at the middle of its picture.

## References and the sheet
Edit Reference Images accepts up to five absolute image paths with per-image directions and previews. After generating a tile, Use Existing Image as Context can fill the first unused slot with the current snapped tile. The generator receives PNG snapshots and their directions in slot order. Each request cleans up its snapshots along with source.png.

File → New prompts for a name and Tiles X/Y (1–64) and starts an in-memory `TilesetSheet`: a transparent bitmap of 16 px cells plus the selected cell. The right-hand `TilesetPanel` draws it at an integer scale with a grid; clicking a cell outlines it. The Tiles X/Y boxes above it resize the sheet, keeping cells in the overlapping area and clearing a selection that falls outside. Cancelling New keeps the current sheet.

**Type** is a pick-only list: with it focused, pressing the first letter of an option selects it, and pressing it again moves to the next option with that letter. A type the list lacks is added when a tile that has it is selected.

A slanted type (`slant_floor`, `slant_ceiling`, `slant_floor_platform`) shows **Left Y** and **Right Y**: the height of the line at the tile's edges, 0 at the bottom to 1 at the top, written as `left_y` and `right_y`. They start at 0 and 1, the arrows move by one pixel, and choosing another type removes them. The line is drawn over the selected tile on the sheet (`TilesetPanel`). Both are written as they are typed; a height out of range is not written.

Below the type and tags, **Auto Tiles X** and **Auto Tiles Y** make the selected tile the upper left of an auto region of that many tiles (see "Auto tiles" in `world_map_editor.md`). Leave them blank on every other tile. Both are filled or both are blank: typing a count beside a blank box sets that one to 1, and leaving a box blank clears the other. They need a type first, as the game rejects a cell without one. A region that leaves the sheet, holds a tile with no type or overlaps another is shaded with a message; it is saved, and skipped when the sheet is read.

`OptionalCountBox` is a `NumericUpDown` that can be blank, shown for a value of 0. The form writes counts as they are typed, from the text, because `Value` only changes once the box is left and Ctrl+S or a click on the sheet does not leave it.

Opening a tileset turns magenta (255,0,255) into real transparency, so the next save writes a transparent PNG.

## Code layout
Laid out like the other editors and held to the same architecture rules (`tests/Beacon.TileMaker.Tests/Architecture`, see `architecture_tests.md`):
- `Models/Tilesets`: `TilesetSheet` (bitmap, selection, sidecar metadata, the queries). `Models/References`: `ReferenceImage`. `Models/Drawing`: `TileCanvas` (the copy being edited, its palette, pen and source).
- `Commands/Tilesets`: loading and saving (`LoadTileset`, `SaveTileset`), inserting and extracting (`FindInsertArea`, `InsertArtwork`, `ExtractTiles`, `FindOccupiedCells`) and metadata editing (`SetTileMetadata`, `SetSlant`, `SetAutoTiles`) and `ValidateAutoRegion` (the messages the form shows for an auto region). `Commands/Drawing`: `OpenTile` (with `FindTileGroup` for the auto region a cell is in), `CollectPalette`, `DrawStroke`, `PickColor`, `FindOverwrittenCells`. `Commands/Generation`: `RunGenerateWorkflow` (stage files, generate, snap, size check, clean up; returns a `GenerateOutcome` that names a failed stage), `GenerateCodexImage` (launches Codex behind `Interfaces/ICodexGenerator`, so tests use a fake), `SnapMegatile`, `CheckMegatileSize`.
- `Views`: the forms, `TilesetPanel`, `TileEditor` (the left side: `PaletteBar`, `TileCanvasView` and the repeated `PatternPreview`, the last two placed by `PreviewLayout`) `SlantFields` and `AutoTileFields` (two `OptionalCountBox`es). `Composition/TileMakerRegistration`: the composition root, used by `Program`.
