---
status: Done
subtask_of: plans/december_2026/tools/tile_maker/tileset_builder/plan.md
---

# Edit selected tile metadata

## Goal
Inspect and change the metadata for an individual tile below the grid.

## Context
The content sidecars use tile keys such as AA and AB. Entries include type and tags. Use the data loaded in subtask 2.

## Requirements
1. Show the selected cell’s metadata below the sheet.
2. Bind edits to that cell, including a cell with no prior entry.
3. Preserve unrelated fields and entries when applying edits.

## Implementation Plan
Inspect existing sidecars for supported fields and values. Bind the editor to the selected tile key and commit valid edits before changing selection.

## Testing Plan
Select tiles with different metadata and confirm the fields follow selection. Edit type and tags, switch away and back, and check the edited values and the neighboring entry. Select a cell without an entry and give it metadata.

## Verification Plan
Run `dotnet test tests/Beacon.TileMaker.Tests` and confirm the behavior tests pass. Launch `dotnet run --project tools/Beacon.TileMaker` on Windows and exercise the workflow above through the form.
