---
status: Done
subtask_of: plans/december_2026/initial_world_map/plan.md
---

# World Map Editor: Export Region Tile Maps

## Goal
When the user saves in the World Map Editor, each region's tiles are cut out of the generated world and written as its own binary tile map in `src/Content/World/Regions/<name>.region`. Files for regions that no longer exist are removed. The folder always matches the regions on screen.

## Context
- Parent: `plan.md`. The **Binary layout** and file locations are under **Defaults chosen**. The generator is the source of truth: every save rewrites every region file. Depends on `01_generate_and_view.md` and `03_define_regions.md`.
- The game does **not** load these files in this task (parent decision). Reading and writing both live in the editor. Write the format so a later Core reader can be a direct port: keep it in one pair of commands with no WinForms dependency.
- Layout, little-endian:
  - magic `BWRG` (4 bytes) and format version `1` (u16)
  - sheet name: u8 length, then UTF-8 (`"tiles"`)
  - origin x and y (i32 each), width and height (u16 each)
  - width x height tile ids (u16 each), row-major by y then x
  - Ids are 0 = empty, 1 = ground (AA), 18 = water (CB).
- The game's `TileRegion` indexes tiles `[x, y]` (`agent_docs/deep_dives/tile_regions.md`), which is only how they sit in memory. The file order above is fixed by the parent plan.
- A region may reach outside the generated world (03 does not bound them, and tuning can shrink the world under one). `WorldTiles.At` throws there, so decide what those tiles are; empty is the natural choice.
- A valid region name can still be a reserved Windows device name (`con`, `nul`), which may not work as a file name.
- Only files ending in `.region` in that folder are managed. Leave anything else alone.

## Requirements
1. Save writes one `<name>.region` per region, holding exactly that rectangle's tiles from the current generated world, in the layout above.
2. Save deletes every `.region` file in the folder that has no matching region, for example after a rename or delete.
3. If the save fails partway (for example a file is locked), the user sees an error naming the file, and the document stays marked unsaved.
4. A status message after save says how many region files were written and how many removed.
5. The deep dive `world_map_editor.md` documents the format, byte by byte, and the folder rules.

## Research
- `SaveWorldGenerationSettings` clears `Dirty`, so `SaveWorld` sets it again until the export succeeds.
- The reader returns Core's `TileRegion` (origin, tiles, sheet), so a later Core port needs no new type.
- Tiles outside the generated world are written as empty.
- Reserved Windows device names are refused by `CheckWorldRegionName`, since names become file names.
- The status line is overwritten on every mouse move, so the save message gets a label of its own.

## Implementation Plan
- `WriteRegionTileMap` (origin, size, sheet, tile lookup → bytes) and `ReadRegionTileMap` (bytes → the same data; for tests now, and a template for the game later). Use `BinaryWriter`/`BinaryReader` over a stream.
- `ExportRegionTileMaps` (regions + world + folder → files written and removed) is called from Save after the JSON files are written. Write each file to a temp name and move it into place, so a failed save never leaves a half-written `.region`.

## Testing Plan
- `WriteRegionTileMapTests`:
  - A 16x16 region over a hand-made world writes exactly 4 + 2 + (1 + 5) + 8 + 4 + 16·16·2 bytes, starting with `BWRG`.
  - Reading it back gives the same origin, size, sheet and tile ids.
  - A non-square region (16 x 40) checks the row-major order: the tile at (x, y) is at offset header + (y·width + x)·2.
  - A negative origin round-trips.
- `ReadRegionTileMapTests`: a bad magic, an unknown version, or a truncated body throws `FormatException`.
- `ExportRegionTileMapsTests` (temp folder):
  - Two regions write two files whose tiles match the generated world at those rectangles.
  - A stale `old.region` is removed, and an unrelated `notes.txt` is kept.
  - A rename removes the old file and writes the new one.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual:
  - Define two regions, one on a mountain and one on the coast, and save. `src/Content/World/Regions/` holds two `.region` files of the expected size.
  - Delete one and save, and its file is gone.
