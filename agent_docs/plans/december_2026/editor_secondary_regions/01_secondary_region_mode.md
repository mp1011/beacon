---
status: Ready for Review
subtask_of: plans/december_2026/editor_secondary_regions/plan.md
---

# Secondary Regions mode: draw, edit and save

## Goal
In the World Map Editor the user picks a new **Secondary Regions** mode, draws overlapping rectangles, sets each one's Order, Parallax X/Y and Repeat X/Y in the right panel, and finds them again after saving and relaunching. Regions mode's right panel shows the selected region's name.

## Context
- Parent: `plan.md` (AC 1, 2, 3, 4). Deep dive: `agent_docs/deep_dives/world_map_editor.md`; parallax layer concepts: `agent_docs/deep_dives/tile_layers.md` (`order` never 0, negative behind, positive in front; the default of -1 is a layer behind the Main Layer).
- Regions mode logic (draw, select, move, resize, delete, `CheckWorldRegionPlacement`, `ContinueRegionDrag`) is the model; secondary regions reuse the rectangle gestures but skip the overlap rule. Size limits `TileRegion.MinSize`/`MaxSize` still apply unless the implementer finds a reason otherwise.
- Core owns the file format (like `WriteRegionTileMap`/`ReadRegionTileMap` in `Beacon.Core/Commands/World/`), so the game can read it in subtask 04.
- Secondary region names: reuse the name rules (`CheckWorldRegionName`); names unique among secondary regions (a name may be shared with a main region only if file names cannot clash — choose a distinct extension, e.g. `Regions/<name>.secondary`).

## Requirements
1. Mode menu has **Secondary Regions**; its rectangles draw, select, move, resize, rename and delete like Regions, but overlap (other secondary and main regions) is allowed and never shown red.
2. Secondary regions are drawn on the map in a style distinct from main regions.
3. The right panel in Regions mode shows the selected region's name; in Secondary Regions mode it shows Name, Order (number picker, default -1, never 0), Parallax X, Parallax Y (floats), Repeat X, Repeat Y (checkboxes). Edits apply immediately and mark the document unsaved.
4. Save writes one binary file per secondary region holding name, Order, Parallax X/Y, Repeat X/Y, the full bounds (x, y, width, height), the position of the top-left stored tile and a tile map trimmed to the smallest rectangle holding the non-empty tiles (zero-sized when all empty). Files for deleted/renamed secondary regions are removed, following the folder rules of main region files (temp file then move).
5. Launching the editor restores the secondary regions with their metadata and bounds; a broken file is refused with its path, as for `regions.json`.
6. The format is versioned, documented in the deep dive, and its reader/writer live in Core.

## Implementation Plan
Core: `SecondaryRegion` model, `WriteSecondaryRegion`/`ReadSecondaryRegion` with trim and reconstruct. Editor: new mode value, state list, panel, drag reuse, save/load wiring. Update `world_map_editor.md` and `02_project_structure.md`.

## Testing Plan
- Core round trip: write then read a secondary region with non-default Order, parallax -0.5/1.25, both repeats; all fields equal.
- Trim: a 10x8 region whose only non-empty tiles are at (3,2) and (5,4) writes a stored tile map of 3x3 with top-left offset (3,2); reading rebuilds a 10x8 map with those tiles at the original positions. An all-empty region writes a 0x0 map and reads back all empty at full size.
- Reader rejects wrong magic, wrong version, truncated and overlong files.
- Editor commands (placement check): two overlapping secondary rectangles are both accepted; a main region overlapping still rejected in Regions mode.
- Editing a property via the panel command changes state and sets the unsaved flag; a save/open cycle in a temp folder restores identical regions.

## Verification Plan
`dotnet test tests/Beacon.Core.Tests` and `tests/Beacon.WorldMapEditor.Tests`; `scripts/work_dot_bat/run-checks.sh --skip-tests`. Manual: draw two overlapping secondary regions, set properties, save, relaunch, confirm they return.
