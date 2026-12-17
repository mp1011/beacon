---
status: Ready for Review
subtask_of: plans/december_2026/editor_secondary_regions/plan.md
---

# Draw tiles into a chosen layer

## Goal
In Tiles mode the user picks, in a right-hand dropdown, where tiles go: the Main Layer (default) or any secondary region. Drawing into a secondary region paints only inside that region, and the tiles survive save and relaunch.

## Context
- Parent: `plan.md` (AC 5, and the tile part of AC 4). Depends on `01_secondary_region_mode.md` (model, file format, trim).
- Today `EditorState.Painted` and `SetWorldTile` are the single place the Main Layer changes (keeps overlay bitmap and unsaved flag in step). Secondary tiles need their own store per region; the generated world is not involved (a new secondary region starts empty, id 0).
- Main Layer behavior is unchanged: tiles go to whichever main region covers them.
- Right panel in Tiles mode currently shows the tile palette; the dropdown must fit alongside it.

## Requirements
1. Tiles mode shows a "Draw on" dropdown with "Main Layer" (default) then one entry per secondary region (by name); the list updates when regions are added, renamed or deleted; a deleted active target reverts to Main Layer.
2. With a secondary region selected, left-drag paints the selected tile and right-drag erases (to empty, 0) only on tiles inside that region; strokes outside do nothing.
3. Secondary tiles are shown on the map in Tiles mode (at least when that region is active; full visibility rules come in `03`).
4. Moving/resizing a secondary region (subtask 01) keeps tiles in place relative to the world where they still fit inside; tiles pushed outside are dropped.
5. Save writes the tiles via the trimmed format; relaunch restores them exactly.
6. Changing the dropdown never modifies the document.

## Implementation Plan
Add per-region tile storage to editor state with a single `SetSecondaryTile` mutator mirroring `SetWorldTile`. Add dropdown to `TilePalettePanel` or a sibling panel. Update docs.

## Testing Plan
- `SetSecondaryTile` inside the region stores the id and flags unsaved; outside the region leaves state and flag unchanged.
- Painting a stroke of tiles half inside, half outside a region changes only the inside ones.
- Erase sets tiles to 0 inside the region only.
- Resize shrinking a region drops tiles outside the new bounds and keeps the rest.
- Save then open in a temp folder: tiles in a region equal what was painted, including a region with a single tile and an empty region.
- The target list command returns "Main Layer" plus names in order, and falls back to Main Layer when the chosen name no longer exists.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests` and Core tests; `run-checks.sh --skip-tests`. Manual: draw in two overlapping regions, switch targets, confirm only the active one changes; save and relaunch.
