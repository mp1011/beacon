---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/plan.md
---

# Make compiler warnings fail the build

## Goal
A compiler warning stops the gate on the day it appears.

## Context
- From `agent_docs/project_health/project_health_2026_12_19.md` §1. `dotnet build Beacon.slnx --no-incremental` gives 3 warnings. The gate builds incrementally, so it shows none.
- `src/Beacon.Core/Commands/Light/MeasureLightDistance.cs:8`: `tileMap` and `findTileType` are unread (CS9113) since commit `e7aa5c7`. Reading only the light map is the intended behavior (`deep_dives/beacon_light.md`).
- `tools/Beacon.TileMaker/TilesetPanel.cs:25`: `Layout()` hides `Control.Layout` (CS0108).
- `ParseLightSpreadTuning` is the one Core parser no test names.

## Requirements
1. The two unused dependencies are removed and `Layout()` is renamed, with no behavior change.
2. Warnings are errors in every project of `Beacon.slnx`, set in the root `Directory.Build.props`.
3. The Release publish of `src/Beacon.Web` still succeeds. If the WASM toolchain or trimming gives warnings outside our control, exempt those codes by name, with the reason in a comment.
4. `ParseLightSpreadTuning` has a direct test.

## Implementation Plan
`TreatWarningsAsErrors` in the root `Directory.Build.props`. Consider leaving NuGet audit warnings (NU19xx) as warnings, so that a newly published advisory does not break an offline build.

## Testing Plan
- Existing tests pass, with only constructor calls updated.
- `ParseLightSpreadTuningTests`: hand-written JSON gives the matching tuning values, and a missing field fails. It must not read or pin the shipped `light_spread.json`.
- Add an unread constructor parameter to a Command: the build fails naming it. Show the error, then revert.

## Verification Plan
`dotnet build Beacon.slnx --no-incremental` reports 0 warnings, `dotnet publish src/Beacon.Web -c Release` succeeds, and `scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0.
