---
status: Done
subtask_of: plans/december_2026/tools/tile_maker/tileset_builder/plan.md
---

# Open an existing tileset

## Goal
Load a PNG from the content directory into the editable grid.

## Context
Use the grid from subtask 1. Existing asset pairs include src/Content/rock.pixels.png and rock.pixels.json.

## Requirements
1. File → Open starts in src/Content and filters for PNGs.
2. Display the loaded pixels at the correct tile positions and associate each companion JSON entry with its cell.
3. Allow a PNG without a sidecar to open with empty metadata.

## Implementation Plan
Resolve the sidecar by replacing the final extension. Decode and validate the sheet before replacing the current document. Use the existing tile-key convention.

## Testing Plan
Open an asymmetric sheet with distinguishable corner tiles and known metadata. Check grid dimensions, pixels and entry positions. Open a PNG alone, cancel the picker, and attempt to open an unreadable PNG. Check the active document after each operation.

## Verification Plan
Run `dotnet test tests/Beacon.TileMaker.Tests` and confirm the behavior tests pass. Launch `dotnet run --project tools/Beacon.TileMaker` on Windows and exercise the workflow above through the form.
