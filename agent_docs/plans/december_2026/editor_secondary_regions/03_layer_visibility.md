---
status: Ready for Review
subtask_of: plans/december_2026/editor_secondary_regions/plan.md
---

# Layer visibility in Tiles mode

## Goal
In Tiles mode a dropdown lets the user show all regions' tiles, fade every layer except the active one, or show only the active layer, so overlapping secondary regions can be worked on.

## Context
- Parent: `plan.md` (AC 6). Depends on `02_secondary_region_tiles.md` (active layer, secondary tile store).
- The active layer is the "Draw on" choice: Main Layer or one secondary region. "Other layers" are the Main Layer and the remaining secondary regions.
- `DrawWorldView` draws the Main Layer by scaled overview bitmap (< 8 px/tile) or texture-brush runs (>= 8 px/tile); secondary tiles must follow the same zoom behavior without becoming slow.
- Drawing order should follow each region's Order (behind negative, in front positive) with the Main Layer between, as in the game.

## Requirements
1. A dropdown in Tiles mode with exactly: Show All Regions (default), Show Other Regions Faded, Show Active Region Only.
2. Show All Regions: every layer drawn opaque.
3. Show Other Regions Faded: active layer opaque, all other layers semitransparent.
4. Show Active Region Only: only the active layer drawn.
5. Changing the dropdown or the active layer redraws immediately and does not mark the document unsaved.
6. Drawing performance stays usable zoomed in and out on the default world.

## Implementation Plan
Add a `LayerVisibility` enum to editor models and a pure command that, given the active layer and mode, returns per-layer opacity (or hidden). `DrawWorldView` consumes it. Update deep dive.

## Testing Plan
- The pure command: for each of the three modes, with Main Layer active and with a secondary active, assert the opacity of the active and each other layer (1 / reduced / hidden), and that the Main Layer follows the same rule as secondary ones.
- Default mode is Show All Regions.
- Changing visibility mode through the command leaves the unsaved flag unchanged.

## Verification Plan
`dotnet test tests/Beacon.WorldMapEditor.Tests`; `run-checks.sh --skip-tests`. Manual: with tiles in two overlapping regions, cycle the three modes and confirm the views.
