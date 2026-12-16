---
status: Done
subtask_of: plans/december_2026/initial_world_map/plan.md
---

# World Map Editor: Define Regions

## Goal
On the world map the user draws named rectangles that mark out game regions. They can select, move, resize by the corners, rename and delete them. The editor enforces the game's region rules. Regions are saved to `src/Content/World/regions.json` and appear again the next time the editor opens.

## Context
- Parent: `plan.md` (**Interview Decisions**, **Defaults chosen**). Depends on `01_generate_and_view.md`. Saving goes through the same Save (Ctrl+S) and unsaved marker as `02_tune_generation.md`. Whichever of 02 and 03 lands second wires them into one document state.
- Rules match the game's `TileRegion` (`src/Beacon.Core/Models/Level/TileRegion.cs`): each axis is `MinSize` (16) to `MaxSize` (256) tiles, regions never overlap, and names are unique, not blank, and use only lowercase letters, digits and `_` (they become file names in 04). Use the Core constants rather than copying the numbers, if the tool can reference `Beacon.Core` cleanly. Otherwise copy them and say so in the deep dive.
- Regions are in tile coordinates, snapped to whole tiles, and may cover any part of the world (sky, sea, ground).
- The Region Editor already solved draw, select, drag, rename and validation for pixel regions (`tools/Beacon.RegionEditor/Commands/Editing`). Copy its approach; do not share code.
- The region file's location and shape are new. The plan's default is `src/Content/World/regions.json`, for example `{ "regions": { "island_temple": "X,Y,Width,Height" } }`, the same shape as the sheet JSONs. Keep file order on save, as the Region Editor does.

## Requirements
1. Left-dragging on space outside every region draws a new rectangle, snapped to tiles. Releasing asks for a name. Cancelling the name dialog discards the rectangle.
2. While drawing or resizing, the size is clamped to 16..256 on each axis. A rectangle that would overlap another region shows as invalid and is not committed.
3. Clicking a region selects it, and clicking its name in a side list does too. The selected region shows corner handles. Dragging any of the four corners resizes it, under the same size and overlap rules.
4. Dragging inside the selected region moves it. A move into an overlap is refused: the region stays at its last valid position.
5. Rename with F2, a button, or a double-click in the list. Names are checked as above.
6. Delete removes the selected region (the Delete key or a button).
7. Each region is drawn as an outline with its name, over the map, at every zoom level.
8. Save writes `regions.json` together with the generation settings (same Save, same dirty state). On launch, the regions load and are checked. A file that breaks the rules is refused with a clear message and not half-loaded.
9. The deep dive `world_map_editor.md` covers regions.

## Research
- 02 landed first: `EditorState` holds the dirty flag and Save lives in `SaveWorldGenerationSettings`. A composing `SaveWorld` writes regions and settings; only the settings save clears the flag, so a failed write leaves it set.
- The tool already references `Beacon.Core`, so the size limits are `TileRegion.MinSize`/`MaxSize` themselves.
- Regions are not bound to the world: tuning can shrink the world under them, so a load cannot refuse that. 04 has to handle tiles outside it.
- A press that travels under 4 screen pixels is a click: at the whole-world fit one pixel is about two tiles.

## Research
- 02 landed first: `EditorState` holds the dirty flag and Save lives in `SaveWorldGenerationSettings`. A composing `SaveWorld` writes regions then settings; only the settings save clears the flag, so a failed write leaves it set.
- The tool already references `Beacon.Core`, so the size limits are `TileRegion.MinSize`/`MaxSize` themselves.
- Regions are not bound to the world: tuning can shrink the world under them, so a load cannot refuse that. 04 has to handle tiles outside it.
- A press that travels under 4 screen pixels is a click: at the whole-world fit one pixel is about two tiles.

## Implementation Plan
- A `WorldRegion` model (name, x, y, width, height in tiles). Commands like the Region Editor's: `AddWorldRegion`, `FindRegionHandle` (corners and inside), `BeginRegionDrag`/`ContinueRegionDrag`/`EndRegionDrag`, `RenameWorldRegion`, `DeleteWorldRegion`, `CheckWorldRegionName`, `CheckWorldRegionPlacement` (size + overlap).
- `ParseWorldRegions` / `FormatWorldRegions` for the JSON file.
- The overlap check is a plain O(n) scan, which is enough for tens of regions.

## Testing Plan
- `CheckWorldRegionPlacementTests`:
  - 16x16 and 256x256 are accepted, and 15 and 257 on either axis are refused.
  - A region touching an edge of another is accepted. One tile of overlap is refused.
  - When moving or resizing, the region does not overlap itself.
- Corner-drag tests: dragging each of the four corners resizes from the opposite corner, clamped to the size limits, and an overlap leaves the last valid rectangle.
- Move tests: moving by a tile delta shifts the origin, and a move into an overlap keeps the last valid position.
- `CheckWorldRegionNameTests`: blank, duplicate, uppercase and `a-b` are refused, and `island_temple_2` is accepted.
- Delete and rename change the region list and mark the document dirty.
- `ParseWorldRegions` / `FormatWorldRegions`:
  - A round trip keeps names, rectangles and order.
  - Overlapping or wrong-size regions in a file throw `FormatException`.

## Verification Plan
- `dotnet test Beacon.slnx` passes.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual:
  - Draw three regions, try to overlap one with another (refused), and resize by each corner.
  - Rename one, delete one, save, restart, and see the remaining regions as they were.
