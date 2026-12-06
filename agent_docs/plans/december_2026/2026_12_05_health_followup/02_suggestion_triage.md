---
status: Done
subtask_of: plans/december_2026/2026_12_05_health_followup/plan.md
---

# Triage the parked suggestions

## Goal
The parked-suggestion list holds only live items, each describing work that still remains, and the user's actions from health reports are tracked instead of living in a dated report.

## Context
- From `agent_docs/project_health/project_health_2026_12_5.md` §0 and §2. 13 suggestions are parked (`plan-status.sh list Suggestion`).
- Stale, for the user to cancel: `verify_web_toolchain.md`, `validate_di_registrations.md` (both flagged on 2026-12-03 and not cancelled), `use_snapped_hero_sheet.md` (`Beacon.Web` already embeds `hero.pixels.png` and `hero.pixels.json`).
- Partly stale: `hero_animation_selection.md`. Idle and walk (`SelectPlayerAnimation`) and facing (`TurnPlayer`) are done. Only "airborne → jump" remains, and its Implementation Plan still describes the flip.
- Agents cannot set `Cancelled`.

## Requirements
1. `hero_animation_selection.md` is rewritten to the remaining work only: play Jump while airborne, start it at frame 0, and settle how its frames sit against `walk_frames_float.md` (link it). Drop the parts that are done. Keep its status.
2. Read each other parked suggestion against the code. Any newly found to be stale or done is added to the checklist below, with the evidence.
3. This plan ends with a "User actions" checklist: the cancellations above, `"cleanupPeriodDays": 365` in `~/.claude/settings.json` (before 2027-01-01), serving the build once for `light_trace_wasm_cost.md`, and the decisions in `sprite_hitbox_drives_body_size.md` and `mirror_cross_cutting_tests.md`. The plan goes to "Ready for Review" with the checklist open; the user ticks it.

## Implementation Plan
Docs only. Do not edit code to "finish" a suggestion here.

## Testing Plan
No code changes, so no tests. Each staleness claim cites the file and symbol that shows the work is done.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes. `plan-status.sh list Suggestion` matches the reviewed list.

## User actions
- [ ] Cancel `plans/agent_suggestions/verify_web_toolchain.md`
- [ ] Cancel `plans/agent_suggestions/validate_di_registrations.md`
- [ ] Cancel `plans/agent_suggestions/use_snapped_hero_sheet.md`
- [ ] Cancel `plans/agent_suggestions/prepare_for_push_commands.md` once `01_doc_drift.md` is Done
- [ ] Add `"cleanupPeriodDays": 365` to `~/.claude/settings.json`
- [ ] Serve the Release build once for `light_trace_wasm_cost.md`
- [ ] Decide `sprite_hitbox_drives_body_size.md` and `mirror_cross_cutting_tests.md`

## Triage findings
Read against the code on 2026-12-06:
- `hero_animation_selection.md`: rewritten to the jump work only (`SelectPlayerAnimation` has no `IsGrounded` branch; `PlayerAnimations` has only Idle and Walk).
- Still live, no code does the work: `add_web_browser_test.md` (no Chrome/Playwright test in `tests/` or `tools/`), `level_spawn_headroom_validation.md` (no headroom check in the parsers), `light_per_pixel_solid_shading.md` (no shader in `src`), `light_trace_wasm_cost.md` (no `Stopwatch` in `src`), `pixel_snap_per_cell_grid.md` (no `--cell` option in `tools`), `walk_frames_float.md` (jump/attack origins are the user's art call).
- `prepare_for_push_commands.md`: steps 3 and 4 of `prepare-for-push.md` now name the commands (uncommitted working-tree edit), so it is done once that edit lands with `01_doc_drift.md`.
- No further suggestions found stale. `check_web_view_scaling.md` is already Done and is not parked.
