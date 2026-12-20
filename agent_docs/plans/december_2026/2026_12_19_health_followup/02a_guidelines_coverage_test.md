---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/02_tile_maker_conventions.md
---

# Every tool project must have a coding guidelines class

## Goal
Adding a project under `src/` or `tools/` without a coding guidelines class in its test project fails the test run, naming the project. LightBaker gets the architecture rules.

## Context
- Parent: `02_tile_maker_conventions.md` (requirements 3 and 4). See `deep_dives/architecture_tests.md`.
- Editors share `ToolCodingGuidelines.cs`; `tools/Beacon.RegionEditor` and `tests/Beacon.RegionEditor.Tests/Architecture` are the model. `tests/Beacon.LightBaker.Tests` has no `Architecture` folder.
- `Beacon.Analyzers` is the expected exemption.

## Requirements
1. `Beacon.LightBaker.Tests` runs the architecture rules; any rule that does not fit is omitted with a one-line reason.
2. A test fails when a project under `src/` or `tools/` has no coding guidelines class in its test project, unless listed with a reason; the failure names the project.
3. The exemption list contains `Beacon.Analyzers` with a reason, and nothing else unless justified.

## Implementation Plan
Add LightBaker's guidelines class first and fix what it flags. Then add the coverage test, using the same discovery approach as the existing architecture tests. Fail early if the repo root cannot be found.

## Testing Plan
- With all guidelines classes present the coverage test passes.
- Temporarily delete one guidelines class: the test fails and its message names that project. Show the failure, then revert.
- A listed exemption without a reason is rejected by the test.

## Verification Plan
`dotnet test tests/Beacon.LightBaker.Tests` and the coverage test pass; `scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0.
