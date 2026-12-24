---
status: Done
subtask_of: plans/december_2026/tools/tile_maker/tileset_builder/plan.md
---

# Insert generated artwork into the tileset

## Goal
Place a generated single tile or megatile at the selected cell.

## Context
Use the current snapped bitmap from the generation preview and the editable grid from subtask 1.

## Requirements
1. Replace Copy with Insert into Tile Set.
2. Enable insertion only when artwork, selection and sheet exist and the full rectangle fits.
3. Ask before overwriting any occupied destination cell. Cancellation preserves the sheet.

## Implementation Plan
Calculate the destination rectangle in tile coordinates. Check occupancy across the whole rectangle before modifying it. Copy native-resolution pixels and refresh the grid after confirmation.

## Testing Plan
Insert a 2 × 2 image flush with the bottom and right edges and check all four tiles and surrounding pixels. Move the selection one cell past each fit boundary and verify insertion is disabled. Occupy only the last destination cell and exercise both cancel and confirm.

## Verification Plan
Run `dotnet test tests/Beacon.TileMaker.Tests` and confirm the behavior tests pass. Launch `dotnet run --project tools/Beacon.TileMaker` on Windows and exercise the workflow above through the form.
