---
status: Done
subtask_of: plans/december_2026/initial_world_map/plan.md
---

# World Map Editor: Generate and View

## Goal
Running `dotnet run --project tools/Beacon.WorldMapEditor` opens a window that shows the whole procedurally generated world: ground, water and sky, generated from `src/Content/Config/world_generation.json`. The user can pan and zoom around the map.

## Context
- Parent: `plan.md`. Read its **Interview Decisions**, **Defaults chosen** and **Generation settings** sections. The algorithm and the setting names are decided there.
- A Python prototype of the algorithm was used to settle the settings: `worldgen_prototype.py` in this folder (run `python worldgen_prototype.py <outdir>` for PNG previews). The parent plan is authoritative where they differ. The minimum peak spacing (`mountainMinSpacing`) was **not** in the prototype; place peaks so that no two centers are closer than it. For example, reject a drawn center that is too close and draw again, with a bounded number of retries.
- Model the tool on `tools/Beacon.RegionEditor` (`agent_docs/deep_dives/region_editor.md`): WinForms, `net10.0-windows`, Commands/Models/Views folders, DI registration, and `Views/` only wiring input to Commands. Copy its view-mapping code; do not share code with it. Find the content folder by walking up to `Beacon.slnx`, as `LocateHudSheet` does.
- Tile ids: ground = AA = 1, water = AC = 3, and 0 = empty (`agent_docs/deep_dives/tile_regions.md`). Draw each tile with its art from `src/Content/tiles.pixels.png` once zoomed in far enough to see it. At low zoom a flat color per tile kind is fine.
- Y is down and sea level is y = 0. The world spans x = 0..width-1 and y = topY..bottomY-1.
- Do not pin values from content JSON files in tests (project rule). Tests build their own settings.

## Requirements
1. New projects `tools/Beacon.WorldMapEditor` and `tests/Beacon.WorldMapEditor.Tests`, both added to `Beacon.slnx`, both Windows only like the Region Editor's.
2. `src/Content/Config/world_generation.json` exists with the parent plan's starting values. A parser reads it into a settings model and rejects any field that is missing or not a number, and any setting that breaks the plan's validation rules.
3. A pure generator command turns the settings into the world's tiles: the surface heights, then ground, water or empty per cell, following the three passes in the parent plan. The same settings always give the same world.
4. On launch the editor loads the config, generates the world, and shows it fitted to the window.
5. Pan: drag with the middle (or right) mouse button, or use arrow keys. Zoom: the mouse wheel, centered on the cursor, between a whole-world fit and at least 8 screen px per tile.
6. A status line shows the tile coordinate under the cursor and the zoom.
7. Drawing a 2048 x 448 world stays responsive while panning and zooming. For example, render the map to a bitmap once per generation and draw only the visible part.
8. `agent_docs/deep_dives/world_map_editor.md` describes how to run and use the tool. `00_start_here.md` (layout list and Task Quick Reference) and `02_project_structure.md` mention it.

## Implementation Plan
- `ParseWorldGenerationSettings` → `WorldGenerationSettings` record.
- `GenerateWorldSurface` (settings → `int[] surface`) and `GenerateWorldTiles` (settings → tile grid, or a lookup over the surface). Keep the random source seeded from `seed` alone (`System.Random(seed)` is deterministic within a .NET version). Draw the mountain list and the noise lattice values in a fixed order, so the result never depends on anything but the settings.
- View model: offset and scale; `PanView`, `ZoomView` (keep the tile under the cursor fixed), `FitWorldView`, `MapScreenToTile`.
- Leave a seam for the later subtasks: the canvas will draw regions over the map (03), and the settings will change at runtime (02).

## Testing Plan
- `ParseWorldGenerationSettingsTests`: valid JSON yields every field. A missing field, a non-number, min > max, and `topY >= minSurfaceY` each throw `FormatException`.
- `GenerateWorldSurfaceTests` use hand-built settings:
  - The same settings give identical surfaces twice, and a different seed gives a different surface.
  - With `mountainCount` 0 and roughness amplitude 0, every column equals `seaFloorY`.
  - Every column lies within `minSurfaceY..maxSurfaceY`.
  - With `maxStep` = N > 0, no two neighbouring columns differ by more than N.
  - With one mountain whose height range is fixed and no roughness, the highest point is `seaFloorY - height` (clamped).
  - No two peak centers are closer than `mountainMinSpacing` (expose the drawn mountains or test them through the surface).
- `GenerateWorldTilesTests`: for a hand-made surface, a cell at or below the surface is ground (1), a cell above the surface with y >= 0 is water (3), and a cell above the surface with y < 0 is empty (0).
- View tests (`PanView`, `ZoomView`, `MapScreenToTile`): zooming at a screen point keeps the same tile under it, and zoom is clamped to its limits.
- An architecture test as in `tests/Beacon.RegionEditor.Tests/Architecture`, if that project has one to mirror.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual: `dotnet run --project tools/Beacon.WorldMapEditor`. The world appears with mountains, sea and sky. The wheel zooms toward the cursor until single tiles show their art, and dragging pans.

## Research
- Tile ids are row-major from 1 with the row letter first (`TileSheet`), so AC = 3 is row A, column C.
- Developer tools share the architecture tests through `ToolCodingGuidelines.cs`.

## Open question for the user
**The water tile looks wrong.** This plan says water = AC = 3, and it is implemented that way, but cell AC of `tiles.pixels.png` is grass. The water tiles are in row C: CA (id 17, with a surface line) and CB (id 18). "AC" was probably meant as column A, row C, which is CA here. If so, change `WorldTiles.Water` to 17, before subtask 04 writes ids to files.

## Implementation notes
- Behaviour and extra validation rules are in `agent_docs/deep_dives/world_map_editor.md`.
