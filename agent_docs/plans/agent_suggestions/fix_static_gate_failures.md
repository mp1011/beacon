---
status: Not Started
---

# Make the static checks pass again

## Goal
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes, so finished plans can be marked Ready for Review and pushes are not blocked.

## Context
Two checks fail on committed files. Found while finishing `plans/agent_suggestions/mirror_cross_cutting_tests.md`.

- **Plan Drift Check:** `plans/editor_improvments/plan.md` has no status frontmatter, and the subtasks there and in `plans/light_render_enhancements/` lack a matching `subtask_of`.
- **Duplication Check:** 18 duplicated 8-line blocks (baseline 0) between `AnimationEditorCodingGuidelines.cs` and `RegionEditorCodingGuidelines.cs` under `tests/`.

## Requirements
1. Both checks pass.
2. Plan frontmatter is changed only through `scripts/work_dot_bat/plan-status.sh`.

## Implementation Plan
For the duplication, either share the common rules as `ArchitectureRules.cs` is shared, or accept it in the baseline. Accepting it is the user's decision.

## Testing Plan
The existing architecture tests in both editor test projects still pass.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh` passes.
