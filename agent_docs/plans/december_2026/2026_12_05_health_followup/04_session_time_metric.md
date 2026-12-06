---
status: Done
subtask_of: plans/december_2026/2026_12_05_health_followup/plan.md
---

# Measure active session time

## Goal
Health assessments report how long agents actually worked, not how long a terminal stayed open.

## Context
- From `agent_docs/project_health/project_health_2026_12_5.md` §4. The ledger's `endedAt − startedAt` for the 17 sessions after 2026-12-03 20:30 is 2,206 min; the time with activity in their transcripts is about 181 min. `tile_regions` ran 1,473 min with its last activity 23 hours before it ended (exit 1). Both exit-1 sessions were idle terminals, not failures.
- The 2026-12-05 report measured active time ad hoc: sum the gaps between consecutive transcript timestamps, capping each gap at 5 minutes.
- `agent_docs/instructions/high_trust/project-health-assessment.md` item 5 holds the metric table. It is not work_dot_bat-managed (see `2026_12_03_health_followup/04_csharp_health_metrics.md`).

## Requirements
1. The metric table gains "Active / wall agent time since the last assessment", with the measurement rule above and where transcripts live (Claude rows: `~/.claude/projects/<slug>/<sessionId>.jsonl`; agy/codex rows: `.work_dot_bat/logs`).
2. The table says a non-zero exit with long idle time before `endedAt` is an abandoned terminal, to be checked in the transcript before it is reported as a failure.
3. A small script under `agent_docs/` or `scripts/` (not `scripts/work_dot_bat/`, which is managed) prints, per ledger row since a given date: wall minutes, active minutes, exit code and plan. It reads only the ledger and the transcripts. If the user prefers no script, the table gives the procedure in prose instead.

## Implementation Plan
Python run with `-I`, or a .NET file-based app; prefer whatever the repo already uses for scripts. Keep it under 80 lines.

## Testing Plan
Run the script for sessions since 2026-12-03 20:30. It reports about 2,206 wall and about 181 active minutes in total, and about 29 active minutes for the `tile_regions` session. A ledger row whose transcript is missing is listed as missing, not counted as zero.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes. The script output for the range above matches the report's figures.
