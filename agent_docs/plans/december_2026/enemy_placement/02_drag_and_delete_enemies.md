---
status: Ready for Review
subtask_of: plans/december_2026/enemy_placement/plan.md
---

# Drag and delete enemies

## Goal
In Object Placement mode the user can click an enemy to select it, drag it somewhere else, and press Delete to remove it.

## Context
- Parent: `plan.md` (criteria 3, 5). Depends on `01_place_and_save_enemies.md`.
- Follow the Beacon drag: `BeginBeaconDrag`, `ContinueBeaconDrag`, `FindWorldBeacon`, `DeleteWorldBeacon`, including `ContinueRegionDrag.ClickDistance`, under which a press is a click.
- `EditorForm.ProcessCmdKey` sends Delete to `Delete()`, which **deletes the selected region**, in every mode but Beacons. In this mode a region is normally selected, so a missed case here loses a region.

## Requirements
1. A left press on an enemy's sprite or tile selects it and outlines it. Where several are under the cursor, the one whose tile is nearest is taken. A press on empty map clears the enemy selection.
2. Dragging moves the enemy by whole tiles, across region borders too, and marks the document unsaved. A click alone does not move it or mark anything unsaved.
3. A newly added enemy becomes the selected one.
4. Delete removes the selected enemy. In Object Placement mode it never deletes a region from the map or the right panel; with no enemy selected it does nothing. With the region list focused it acts on the region, as in Beacons mode.
5. Escape clears the enemy selection. The middle and right buttons pan, as in Beacons mode.
6. Opening a world clears the selection and any drag.

## Implementation Plan
Add the selected index and the drag to `EditorState`, with Commands mirroring the Beacon ones. Put the choice of what Delete acts on in a Command, so it can be tested. Update `world_map_editor.md`.

## Testing Plan
- Press on an enemy: it is selected. Press on empty map: nothing is selected.
- Two overlapping enemies: the nearer tile's one is found.
- Drag past the click distance: the tile changes by the cursor's movement in tiles, including when grabbed off-centre, and the state is unsaved. Under the distance: neither changes.
- Drag into another region, then save: the enemy is in the second region's file only.
- Delete removes only the selected enemy, clears the selection and leaves the regions unchanged; with none selected nothing changes.
- The Delete choice: enemy when the map or the right panel has focus, region when the region list has it.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests` and `scripts/work_dot_bat/run-checks.sh --skip-tests` pass. Manual (user): drag an enemy, delete another, save and reopen.
