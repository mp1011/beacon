# Tile Maker

Run `dotnet run --project tools/Beacon.TileMaker` on Windows. Enter a description, choose the tile counts, and click Generate. Copy puts the current single megatile on the clipboard at native size.

The app runs a signed-in local Codex CLI in a per-request temporary directory. It looks for codex.exe on PATH, then in the Codex Desktop daemon releases. Set BEACON_CODEX_EXE to the full native executable path to select another installation. Codex needs image generation enabled and must deliver source.png to that directory.

PixelSnap samples the entire source on a grid of 16 × Tiles X by 16 × Tiles Y pixels, then quantizes the palette once. The continuous image has no internal separators. The previews share the last successfully validated bitmap and repeat it edge to edge. Inspect the repeated preview to judge how well the generated edges match.

Edit Reference Images accepts up to five absolute image paths with per-image directions and previews. After generating a tile, Use Existing Image as Context can fill the first unused slot with the current snapped tile. The generator receives PNG snapshots and their directions in slot order. Each request cleans up its snapshots along with source.png.

File → New prompts for a name and Tiles X/Y (1–64) and starts an in-memory `TilesetSheet`: a transparent bitmap of 16 px cells plus the selected cell. The right-hand `TilesetPanel` draws it at an integer scale with a grid; clicking a cell outlines it. The Tiles X/Y boxes above it resize the sheet, keeping cells in the overlapping area and clearing a selection that falls outside. Cancelling New keeps the current sheet.

**Type** is a pick-only list: with it focused, pressing the first letter of an option selects it, and pressing it again moves to the next option with that letter. A type the list lacks is added when a tile that has it is selected.

Below the type and tags, **Auto Group** and **Auto Left / Top / Right / Bottom** set the selected tile's auto tile rules (see "Auto tiles" in `world_map_editor.md`). Each side takes comma-separated cell names of the same sheet (`AB, BA`), saved in capitals. A blank field is left out of the JSON. They need a type first, as the game rejects a cell without one. A list naming a cell the sheet lacks is shaded; it is saved, and skipped when the sheet is read.

Opening a tileset turns magenta (255,0,255) into real transparency, so the next save writes a transparent PNG.

## Code layout
Laid out like the other editors and held to the same architecture rules (`tests/Beacon.TileMaker.Tests/Architecture`, see `architecture_tests.md`):
- `Models/Tilesets`: `TilesetSheet` (bitmap, selection, sidecar metadata, the queries) and `AutoSide`. `Models/References`: `ReferenceImage`.
- `Commands/Tilesets`: loading and saving (`LoadTileset`, `SaveTileset`), inserting and extracting (`FindInsertArea`, `InsertArtwork`, `ExtractTiles`, `FindOccupiedCells`) and metadata editing (`SetTileMetadata`, `SetAutoGroup`, `SetAutoTiles`) and `ValidateAutoTileFields` (the messages the form shows for the auto fields). `Commands/Generation`: `RunGenerateWorkflow` (stage files, generate, snap, size check, clean up; returns a `GenerateOutcome` that names a failed stage), `GenerateCodexImage` (launches Codex behind `Interfaces/ICodexGenerator`, so tests use a fake), `SnapMegatile`, `CheckMegatileSize`.
- `Views`: the forms, `TilesetPanel` and `PatternPreview`. `Composition/TileMakerRegistration`: the composition root, used by `Program`.
