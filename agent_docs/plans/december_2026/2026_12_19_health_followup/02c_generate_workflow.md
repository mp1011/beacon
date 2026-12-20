---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/02_tile_maker_conventions.md
---

# Generate runs outside the form, with the Codex process behind an interface

## Goal
Generating a tile behaves as before, and a failure reports which stage failed while keeping the previous image.

## Context
- Parent: `02_tile_maker_conventions.md` (requirement 2). Do after 02b. See `deep_dives/tile_maker.md`.
- `TileMakerForm.cs` currently stages files, runs the generator, snaps, checks size and reports failures, untested. `CodexImage.cs` launches the process.

## Requirements
1. A command runs the Generate workflow: stage files, run the generator, snap, check the size, publish; the form only calls it and shows the result.
2. The Codex process sits behind an interface; tests never launch it.
3. Failures name the stage, and the previous image is kept.
4. The temporary folder is removed in every case.

## Implementation Plan
Introduce the generator interface and register it in the composition root, move the workflow into a command, then slim the form.

## Testing Plan
With a fake generator:
- success publishes the snapped image;
- a missing `source.png` keeps the previous image and names the stage;
- a wrong size keeps the previous image and names the stage;
- a cancelled run keeps the previous image;
- the temporary folder is gone afterwards in each case (checked via the folder path passed to the fake).

## Verification Plan
`dotnet test tests/Beacon.TileMaker.Tests` passes; `run-checks.sh --no-tighten` exits 0. The user generates a tile, inserts it and saves.
