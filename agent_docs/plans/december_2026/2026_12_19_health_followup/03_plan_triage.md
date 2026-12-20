---
status: Done
subtask_of: plans/december_2026/2026_12_19_health_followup/plan.md
---

# Correct outdated plans

## Goal
Everything `plan-status.sh list-tasks` shows is real work, described as the code stands now.

## Context
- From `agent_docs/project_health/project_health_2026_12_19.md` §2. Agents cannot set `Cancelled`; the cancellations are the user's, listed in `plan.md`.
- `light_improve` (2026-12-17) gave solid tiles spread light in place of straight-line distance, and `precomputed_light` moved the world's light into a cache file.

## Requirements
1. In `plans/light_render_enhancements/`:
   - `light_per_pixel_solid_shading.md` and `light_behind_solid_tile_transparency.md` are rewritten against spread light. If nothing worthwhile remains, say so in the file and add it to the "User actions" list in `plan.md`.
   - `light_trace_wasm_cost.md` is narrowed to test levels 1 to 3 and to reading the cache in the browser.
2. `editor_improvments/plan.md` and `light_render_enhancements/plan.md` state a goal and list their subtasks, in place of "Plan unfinished".
3. The other open plans (`pixel_snap_sprite_sheets.md`, the rest of `editor_improvments/`) are read against the code and corrected where it has moved on.
4. The three JawBat suggestions each say what to look for in a playtest, so that the user can settle them in one sitting.

## Implementation Plan
Docs only. Frontmatter changes go through `plan-status.sh`.

## Testing Plan
No code changes, so no tests. Each claim that something is done or overtaken cites the file or symbol that shows it.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
