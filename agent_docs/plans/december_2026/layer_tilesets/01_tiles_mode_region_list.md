---
status: Done
subtask_of: plans/december_2026/layer_tilesets/plan.md
---

# Choose the region to draw in from the list

## Goal
In Tiles mode the list on the left shows the Main Layer regions and the secondary regions together. Selecting one makes it the place tiles are drawn, replacing the "Draw on" dropdown.

## Context
- Parent: `plan.md` (AC 2), "Decisions".
- `RegionsPanel` shows `EditorState.ActiveRegions`, which in Tiles mode is the main regions only. `ActiveSelected`, rename, delete and Escape all work through the same pair.
- `EditorState.DrawTarget` is a secondary region's name, or null for the Main Layer. It is read by `PaintTiles`, `DrawMainLayerFade`, `DrawSecondaryTiles`, `RenameWorldRegion` and `DeleteWorldRegion`, and set by `LayerControls` and `ListDrawTargets`.
- A main and a secondary region may share a name, so a name alone does not identify a region.
- Behavior change: the Main Layer can currently be painted anywhere, including outside every region (counted by `DescribeUnsavedTiles`). It becomes limited to the selected main region. Tiles left outside by moving or deleting a region still exist, so that count stays.

## Requirements
1. In Tiles mode the list holds the main regions, then the secondary regions, with the two groups told apart even when names match. The other modes' lists are unchanged.
2. At most one region is selected in Tiles mode. The "Draw on" dropdown and `ListDrawTargets` are gone; "Show" stays.
3. Painting and erasing affect only tiles inside the selected region's bounds. Erasing keeps its rules: water from sea level down on the Main Layer, empty in a secondary region.
4. With nothing selected, painting does nothing and the panel says to select a region.
5. The selected region is outlined as selected on the map in Tiles mode.
6. Rename, Delete and Escape act on the selected region of either kind in Tiles mode, carrying tiles and mask along as they do today.
7. "Show" treats the selected region's layer as the active one; with nothing selected, the Main Layer.
8. Entering Tiles mode keeps the selection of the mode just left, where there is one. Selecting never marks the document unsaved.

## Implementation Plan
Derive the draw target from the selection instead of storing `DrawTarget`, so the two cannot disagree. Give the panel one Command that returns the list's entries (kind, index, label) and one that applies a pick. Make the rename and delete Commands depend on the selected region's kind, not on the mode. Update `world_map_editor.md`.

## Testing Plan
- The entries in Tiles mode are the main regions then the secondary ones, in order; a main and a secondary region with the same name give two distinguishable entries; Regions and Secondary Regions modes list only their own.
- Picking each kind selects that region and clears the other kind; the document's unsaved flag is unchanged.
- A stroke crossing the edge of the selected main region changes only the tiles inside; the same for a secondary region.
- With nothing selected, a stroke changes no tile and leaves the unsaved flag alone.
- Renaming or deleting a secondary region in Tiles mode renames or removes it, with its tiles and mask, and leaves a main region of the same name untouched.
- Layer opacity: with a secondary region selected the Main Layer is faded or hidden by "Show"; with a main region or nothing selected it is fully shown.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests` and `scripts/work_dot_bat/run-checks.sh --skip-tests`. Manual: in Tiles mode select a main and then a secondary region, drag across each one's edge, and confirm only the selected region changes.
