---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/plan.md
---

# Keep the structure docs current

## Goal
An agent can find any file from the docs, and the docs cannot fall behind without something failing.

## Context
- From `agent_docs/project_health/project_health_2026_12_19.md` §4. `scripts/work_dot_bat/update-project-structure.sh --check` fails: 6 files missing, 6 bullets for deleted files, 99 `TODO: summarize` placeholders (0 on 2026-12-05).
- `small-enhancement-tdd.md` step 9 already asks agents to fill them in, but `run-checks.sh` does not run the check.
- The script rewrites the doc on any argument other than `--check`, including `--help`.
- `Beacon.TileMaker` is missing from `00_start_here.md` (layout list and task table) and `02_project_structure.md`. `Beacon.LightBaker` is missing from `02`.
- `01_overview.md` "Current state" is one 2.5 KB paragraph and omits tile sets, secondary regions and auto tiles.

## Requirements
1. `update-project-structure.sh --check` exits 0, with each summary written after reading the file.
2. Every project in `Beacon.slnx` is in the layout list of `00_start_here.md` and named in the introduction of `02_project_structure.md`. TileMaker has a row in the task table.
3. "Current state" is a short bullet list grouped by area, no longer than it is now, and covers what is missing.
4. The gate fails on structure drift. Either add `--check` to the gate if work_dot_bat's configuration allows it (the user's decision, since that tool is managed), or add a test beside the architecture tests that reports files of `src/` missing from the doc, bullets for deleted files, leftover placeholders, and solution projects missing from the layout list.

## Implementation Plan
Start with requirement 4, so the work is measured by the check. Follow `agent_docs/instructions/low_trust/documentation-sync.md`.

## Testing Plan
The check runs over hand-built doc text and file lists: a missing file, a bullet for a deleted file, a leftover placeholder and an unlisted project are each reported by name, and a matching pair passes. One test applies it to the real repository.

## Verification Plan
`update-project-structure.sh --check` and `scripts/work_dot_bat/run-checks.sh --no-tighten` both exit 0.
