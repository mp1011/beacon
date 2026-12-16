---
status: Done
plan_order:
  - plans/december_2026/initial_world_map/01_generate_and_view.md
  - plans/december_2026/initial_world_map/02_tune_generation.md
  - plans/december_2026/initial_world_map/03_define_regions.md
  - plans/december_2026/initial_world_map/04_export_region_tile_maps.md
---

# GOAL
Procedurally generate the initial full game map, create a new tool to view it, and allow the user to define game regions to save as binary tile maps

# Scope
The full game map is not yet playable. The new tool is the only way to view the world map.

# Tile Info
In this first pass there are only two kinds of tiles to draw (plus empty):
- Ground = AA
- Water = CB

# Computing the world map
- initially, all tiles below Y=0 are water and all tiles above are empty
- procedurally generate "mountains" of the ground tile, going both above and below, within a fix ranged (determined by a config file)

# Components
1. a new standalone editor, World Map editor
    - tweak the procedural generation parameters (which will be saved to the config file) until the world shape looks right
    - pan and zoom ability
2. binary map format
    - not one file for the whole map. we'll have different files for different regions


# World Map Region Definitions
1. in the editor, the user can draw rectangles on the world map to specify tile regions
    - max 256x256
    - cannot overlap another region
2. the user can click a region to select it, and can then drag any of the corners to resize the region
3. the user can give a name to the region

# Saving the World Map
1. the world map is first saved once the user defines regions from the procedurally generated basis
2. each region is then extracted as a tile map and saved in a binary format
     - in this task, assume all tile regions use tiles.pixels as their tile map. 

# Interview Decisions (2026-12-15)
- **Coordinates are Y-down.** Sea level is y = 0: water fills y >= 0 and air is y < 0, before terrain.
- **Terrain is a heightmap**: one surface height per column. Ground (AA) fills everything from the surface down to the bottom of the world. Where the surface is below sea level, water (CB) fills the gap up to y = 0, and peaks above sea level have air over them. No caves or overhangs in this pass.
- **Generation is seeded and bounded**: the config holds the world bounds (width, top and bottom y) and a seed, so the same config always gives the same map. The editor can pick a new random seed.
- **The generator is the source of truth for now.** Every save re-extracts every region from the current generated map and overwrites its file. Region files that belong to no region anymore (deleted or renamed) are removed. Hand-editing region tiles is a later task.
- **Region rules match the game's `TileRegion`**: 16 to 256 tiles on each axis (`TileRegion.MinSize`/`MaxSize`), no overlap, a unique name that is not blank.
- **Region editing extras**: delete a region, and move a region by dragging its inside, along with corner-resize.
- **The game does not load the binary files yet.** Reading and writing the format live in the editor. Loading in-game comes with dynamic map loading (`continuous_world/readme.md`).

# Defaults chosen (change any of these before subtasks start)
- **Tool**: `tools/Beacon.WorldMapEditor`, WinForms on `net10.0-windows`, like `Beacon.RegionEditor` (copy its view-mapping and file Commands; do not share code), tests in `tests/Beacon.WorldMapEditor.Tests`.
- **Files**:
  - generation config: `src/Content/Config/world_generation.json`
  - region definitions (name + rectangle): `src/Content/World/regions.json`
  - one binary tile map per region: `src/Content/World/Regions/<name>.region`
- **Region names** are file-name safe: lowercase letters, digits and `_`.
- **Water stays `solid`** in `tiles.pixels.json`. The map is not playable yet, so how water behaves is out of scope.
- **Binary layout** (little-endian): magic `BWRG`, format version (u16), sheet name (u8 length + UTF-8, `"tiles"`), origin x and y (i32), width and height (u16), then width x height tile ids (u16, row-major by y then x; 0 = empty).

# Generation settings (proposed 2026-12-15, prototyped)
The surface is built in three passes. All y values are tiles, with sea level at 0.
1. **Mountains**: `mountainCount` smooth bumps (a raised cosine) lift the ground above `seaFloorY`. Each bump draws its center, width (`mountainWidthMin..Max`) and height (`mountainHeightMin..Max`) from the seed. Overlapping bumps take the higher value, not the sum, so peaks don't stack into spires. Peaks are spaced out (`mountainMinSpacing`), not placed uniformly at random, which clumps them and leaves long empty stretches. `peakSharpness` is the bump's exponent: 1 is a round hill, and higher values are pointier.
2. **Roughness**: `roughnessOctaves` layers of seeded 1D value noise, starting at `roughnessAmplitude` / `roughnessWavelength`. Each layer has half the amplitude and half the wavelength of the one before. This gives small lumps on the slopes and the sea floor.
3. **Clamp and walkability**: the surface is clamped to `minSurfaceY..maxSurfaceY`, the plan's "fixed range". The step between neighbouring columns is then limited to `maxStep` (0 means off). Player `jumpHeight` is 68 px, about 4 tiles, so `maxStep` = 4 keeps every slope climbable in principle. On tall, narrow peaks it turns them into straight-sided triangles, so tuning is a trade-off.

| Setting | Starting value | Meaning |
|---|---|---|
| `seed` | 1 | same seed + settings = same world |
| `width` | 2048 | world width in tiles, from x = 0 |
| `topY` / `bottomY` | -320 / 128 | vertical bounds of the world |
| `minSurfaceY` / `maxSurfaceY` | -300 / 96 | highest peak / deepest sea floor |
| `seaFloorY` | 60 | ground level where no mountain is |
| `mountainCount` | 10 | |
| `mountainMinSpacing` | 120 | minimum distance between peak centers |
| `mountainWidthMin` / `Max` | 80 / 500 | width at the foot |
| `mountainHeightMin` / `Max` | 40 / 320 | lift above `seaFloorY` |
| `peakSharpness` | 1.0 | |
| `roughnessAmplitude` / `Wavelength` / `Octaves` | 10 / 64 / 3 | |
| `maxStep` | 4 | |

The tuning panel (subtask 2) exposes every row. Validation: each min must be at or below its max, `topY < minSurfaceY`, `maxSurfaceY < bottomY`, and counts and widths must be positive.

# Subtasks
1. `01_generate_and_view.md`: the editor opens, generates the world from the config and shows it with pan and zoom.
2. `02_tune_generation.md`: a parameter panel to change values, regenerate, roll a new seed, and save the config.
3. `03_define_regions.md`: draw, select, move, corner-resize, name and delete regions, with the rules enforced, saved to and loaded from `regions.json`.
4. `04_export_region_tile_maps.md`: Save also writes each region's binary tile map and removes stale ones.