---
status: Done
subtask_of: plans/december_2026/tools/tile_maker/tileset_builder/plan.md
---

# Create and select tiles

## Goal
Start a named tileset and choose where to work in it.

## Context
Tile Maker generates artwork in units of 16 × 16 pixels. The generated preview and the editable sheet have separate dimensions.

## Requirements
1. File → New prompts for a name and positive width and height in tiles.
2. Show the new sheet on the right with editable Tiles X and Tiles Y controls.
3. Clicking any cell draws a border around it. Keep selection within bounds after resizing.

## Implementation Plan
Add the in-memory sheet and wire the New dialog, size controls, grid drawing and hit testing to it. Preserve cells in the overlapping area on resize.

## Testing Plan
Create a 3 × 2 sheet and select its empty bottom-right cell. Check that the border moves there. Grow the sheet and verify existing cells retain their positions. Shrink below the selection and verify no out-of-bounds selection remains. Cancel New and verify the current sheet survives.

## Verification Plan
Run `dotnet test tests/Beacon.TileMaker.Tests` and confirm the behavior tests pass. Launch `dotnet run --project tools/Beacon.TileMaker` on Windows and exercise the workflow above through the form.
