---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/plan.md
---

# Bring TileMaker and LightBaker under the architecture rules

## Goal
Every tool is held to the same coding rules, and a new project cannot be added without them.

## Context
- From `agent_docs/project_health/project_health_2026_12_19.md` §1. See `deep_dives/architecture_tests.md` and `deep_dives/tile_maker.md`.
- `tools/Beacon.TileMaker` has 12 files in one flat folder, with no Commands, Models or composition root. `TilesetSheet.cs` (291 lines) mixes model, metadata, editing and file I/O. `TileMakerForm.cs` (351 lines) holds the Generate workflow and field validation, untested.
- `tools/Beacon.LightBaker` has the right layout but no architecture tests.
- The three editors already share `ToolCodingGuidelines.cs`. `tools/Beacon.RegionEditor` is the closest model for the layout.

## Requirements
1. TileMaker uses the Commands / Models / Views / Composition layout. What the user sees and the files it writes do not change.
2. The Generate workflow (stage files, run the generator, snap, check the size, report the failed stage) and the auto tile field validation run outside the form and are tested. The Codex process sits behind an interface, so tests never launch it.
3. Both test projects run the architecture rules. A rule that does not fit is left out with a one-line reason.
4. A test fails when a project under `src/` or `tools/` has no coding guidelines class in its test project, unless it is listed with a reason (`Beacon.Analyzers` is the expected entry).

## Implementation Plan
Add the rules first and let their failures guide the split. Move code in small steps with the existing `Tileset*Tests` green throughout.

## Testing Plan
- The existing 41 tests keep their assertions; only construction changes.
- Generate, with a fake generator: success publishes the snapped image; a missing `source.png`, a wrong size and a cancelled run each keep the previous image, and failures name the stage; the temporary folder is gone afterwards in every case.
- Validation: a list naming a cell the sheet lacks is reported, and a tile with no type does not accept auto tile rules.
- Remove one guidelines class: the test from requirement 4 names the project. Show the failure, then revert.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0. The user opens the tool, generates a tile, inserts it and saves the sheet.
