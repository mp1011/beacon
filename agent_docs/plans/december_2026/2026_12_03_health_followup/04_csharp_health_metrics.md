---
status: Done
subtask_of: plans/december_2026/2026_12_03_health_followup/plan.md
---

# Tailor health metrics to C# and keep session logs

## Goal
The next health assessment measures what applies to this C# repo, and can explain agent sessions from their logs.

## Context
- From `agent_docs/project_health/project_health_2026_12_3.md` §1 and §4.
- `check-structural-duplication.sh` and `check-source-assertions.sh` are TypeScript-only and crash here, but `agent_docs/instructions/high_trust/project-health-assessment.md` tells assessors to run them.
- That instruction file's item 5 says "Add project-specific metrics here as they become relevant". The first report's §5 table is the baseline.
- `.work_dot_bat/logs` holds 1 log for 16 ledger sessions. Five `_attempt-N` sessions ended in under a minute, and the 95-minute `di_guidelines` session cannot be inspected.

## Requirements
1. Under item 5 of `project-health-assessment.md`, list the C# metrics to trend: light test count and run time, Web files without tests, duplicated blocks, the largest file, open plans and parked suggestions, agent sessions and sub-minute sessions. Note that the two TypeScript checks do not apply. If the file is work_dot_bat-managed (it has a DO-NOT-EDIT header), put the list in a non-managed doc it links to instead, or record the gap for the user.
2. Find out why only one session log was kept: retention, a setting, or logs written elsewhere. Either enable keeping logs for every ledger session, or document for the user how to do it.

## Implementation Plan
Read the work_dot_bat config or help (`work_dot_bat --help`) for log retention. Do not edit `scripts/work_dot_bat/`.

## Testing Plan
No code changes, so no tests. For requirement 2, the evidence is a fresh short session whose log appears in `.work_dot_bat/logs`, or the user's confirmation of the documented setting.

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes. The instruction file (or the doc it links to) lists the metrics.

## Outcome (2026-12-03)
- Metrics and session-log notes are under item 5 of `project-health-assessment.md` (no DO-NOT-EDIT header, not in the `sync` manifest).
- No logs were lost. work_dot_bat writes `.work_dot_bat/logs` only for agy and codex agents; Claude sessions are in `~/.claude/projects/`. All 22 Claude rows in the ledger had a transcript when checked.
- **For the user to confirm:** the documented location and retention setting. Without `cleanupPeriodDays`, Claude Code deletes transcripts after 30 days. No settings were changed.
