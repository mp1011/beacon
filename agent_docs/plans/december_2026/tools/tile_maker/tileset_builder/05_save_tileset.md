---
status: Done
subtask_of: plans/december_2026/tools/tile_maker/tileset_builder/plan.md
---

# Save the tileset and metadata

## Goal
Save an edited sheet as a PNG and companion JSON that Tile Maker can reopen.

## Context
Use the name from New or the path from Open, and the pixel and metadata edits from subtasks 3 and 4.

## Requirements
1. File → Save writes the sheet at its current tile dimensions and writes the matching JSON sidecar.
2. Empty cells have transparent pixels. Selection borders and grid lines appear only in the editor.
3. Preserve each tile’s metadata under its corresponding key.

## Implementation Plan
Serialize the in-memory document, keeping display overlays separate. Handle write failures so the user can retry with their edits intact and avoid leaving a mismatched file pair.

## Testing Plan
Save a new sheet containing transparent cells and a generated block. Decode the PNG and compare dimensions, alpha and inserted pixels. Reopen the pair and check edited metadata at the original positions. Modify an opened sheet, save again and verify the same pair updates. Exercise a write failure followed by a retry.

## Verification Plan
Run `dotnet test tests/Beacon.TileMaker.Tests` and confirm the behavior tests pass. Launch `dotnet run --project tools/Beacon.TileMaker` on Windows and exercise the workflow above through the form.
