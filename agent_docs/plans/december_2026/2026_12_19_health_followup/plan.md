---
status: Done
plan_order:
  - plans/december_2026/2026_12_19_health_followup/01_warnings_as_errors.md
  - plans/december_2026/2026_12_19_health_followup/02_tile_maker_conventions.md
  - plans/december_2026/2026_12_19_health_followup/03_plan_triage.md
  - plans/december_2026/2026_12_19_health_followup/04_doc_currency.md
---

# Health follow-up — 2026-12-19

## Goal
Act on the recommendations of `agent_docs/project_health/project_health_2026_12_19.md`: bring the things the gate does not watch (compiler warnings, new tools, the structure doc) under a mechanical check, and prune outdated plans.

## Context
- The report recommends **Rapid Development** on the game loop. These items are housekeeping; none blocks feature work.
- Rules that are checked mechanically have held across three reports, and rules that are only written down have drifted. Each item therefore ends in a check where one is possible.
- `scripts/work_dot_bat/` is managed by work_dot_bat and must not be edited, so new checks go into the build or the tests.
- The next health assessment opens by auditing this folder.

## Subtasks
1. `01_warnings_as_errors.md`
2. `02_tile_maker_conventions.md` (after 01, which fixes a warning in the same tool)
3. `03_plan_triage.md`
4. `04_doc_currency.md` (after 02, which moves files the structure doc names)

## User actions
- [ ] Cancel `plans/agent_suggestions/fix_static_gate_failures.md`
- [ ] Cancel `plans/agent_suggestions/delete_world_beacons.md`
- [ ] Cancel `plans/agent_suggestions/stamina_recovery_by_tile.md`
- [ ] Cancel `plans/agent_suggestions/light_from_unloaded_beacons.md`
- [ ] Cancel `plans/light_render_enhancements/light_behind_solid_tile_transparency.md` (overtaken by the spread light)
- [ ] Look at the dimmest rooms in the web build; if no one-tile steps in wall shading bother you, cancel `plans/light_render_enhancements/light_per_pixel_solid_shading.md` and drop the matching "Not yet done" line in `deep_dives/beacon_light.md`
- [ ] Playtest settles `jawbat_near_beacon_sight`, `jawbat_bite_cooldown`, `jawbat_floor_spawn` (each file says what to look for)
- [ ] Add `"cleanupPeriodDays": 365` to `~/.claude/settings.json` before 2027-01-01
- [ ] Find out why work_dot_bat writes no log for Codex sessions

## Verification Plan
Every subtask is Done, and `scripts/work_dot_bat/run-checks.sh --no-tighten` exits 0.
