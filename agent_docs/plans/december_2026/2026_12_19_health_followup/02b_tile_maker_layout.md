---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/02_tile_maker_conventions.md
---

# TileMaker uses the Commands / Models / Views / Composition layout

## Goal
TileMaker looks and behaves exactly as before, but is organised like the other editors and held to the same architecture rules.

## Context
- Parent: `02_tile_maker_conventions.md` (requirements 1 and 3). See `deep_dives/tile_maker.md`, `deep_dives/architecture_tests.md`.
- 12 flat files. `TilesetSheet.cs` (291 lines) mixes model, metadata, editing and file I/O. `tools/Beacon.RegionEditor` is the layout model.
- `TileMakerForm.cs` workflow and validation are handled in 02c and 02d; do not extract them here beyond moving files.

## Requirements
1. Files live in Commands / Models / Views / Composition folders; `TilesetSheet` is split so model, metadata, editing and file I/O are separate.
2. What the user sees and the files the tool writes are unchanged.
3. `Beacon.TileMaker.Tests` has a guidelines class running the architecture rules; a rule that does not fit is omitted with a one-line reason.
4. The existing 41 tests keep their assertions; only construction changes.

## Implementation Plan
Add the guidelines class first and let its failures guide the split. Move code in small steps with the existing `Tileset*Tests` green throughout.

## Testing Plan
- The existing `Tileset*Tests`, `ReferenceImageTests`, `SnapMegatileTests` pass with unchanged assertions.
- Load a sheet, save it, and compare the written JSON/PNG bytes with the pre-refactor output (existing save tests cover this; add one round-trip if absent).
- The architecture rules run and pass for TileMaker.

## Verification Plan
`dotnet test tests/Beacon.TileMaker.Tests` passes; `run-checks.sh --no-tighten` exits 0. The user opens the tool, inserts a tile and saves the sheet.
