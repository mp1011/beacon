---
status: Done
subtask_of: plans/december_2026/2026_12_03_health_followup/plan.md
---

# Correct tech-stack doc drift

## Goal
The tech stack doc describes the project as it is, so agents do not plan against CI that does not exist.

## Context
- From `agent_docs/project_health/project_health_2026_12_3.md` §4. `agent_docs/documentation/tech_stack/readme.md` lists "CI | GitHub Actions: core tests + web publish". There is no `.github/` directory. `initial_project/plan.md` Decisions dropped the workflow: "local checks only for now".
- `agent_docs/plans/agent_suggestions/verify_web_toolchain.md` is stale (the toolchain is verified). Only the user can cancel it, so this plan only confirms it is flagged.

## Requirements
1. The CI row says local checks only (the pre-push hook runs `scripts/work_dot_bat/run-checks.sh`) and that GitHub Actions is deferred, citing the decision.
2. Scan `00_start_here.md`, `02_project_structure.md` and the tech stack doc for other statements contradicted by the repo. Fix them, or list them here.

## Implementation Plan
Edit the docs only. Follow `agent_docs/instructions/low_trust/documentation-sync.md`.

## Testing Plan
No code changes, so no tests. Correctness is checked by comparing each corrected statement with the repo (for example, `.github/` is absent).

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes, including the Plan Drift check.

## Outcome
Everything found was fixed; nothing is left to list.

- Tech stack doc: CI row; Tests row and project layout now include `Beacon.Web.Tests`; Core's loop entry points (there is no `Update(dt)`); the "Toolchain unproven" risk; published size labelled as an earlier measurement (not re-measured).
- `00_start_here.md`: the mechanical gate line no longer mentions CI (the managed `run-checks.sh` header still does and was not edited); also the "(none configured)" dev server in Critical Rule 1.
- `02_project_structure.md`: no change; the file summaries match the source.
- `verify_web_toolchain.md` is flagged as stale in the health report (§2) and the parent plan. Only the user can cancel it.
