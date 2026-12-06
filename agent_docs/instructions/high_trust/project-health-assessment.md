# GOAL
Identify what is healthy and unhealthy in the current state of the project. Consult past health assessments in `agent_docs/project_health/` for guidelines, plus the rules below.

## Specific Areas to Measure
1. Technical debt — monoliths (`scripts/work_dot_bat/check-monolith.sh`), excessive repetition (`check-duplication.sh`; not `check-structural-duplication.sh`, see below), deviations from best practices.
2. Plan discipline — continually ignored plans (`scripts/work_dot_bat/plan-status.sh list-tasks`, plans stuck `In Progress` or `Not Started`).
3. Test health — flaky or slow tests, untested modules, source-text assertions (scan C# tests by hand, see below).
4. Agentic development technique:
   - Are we wasting tokens on onboarding docs?
   - Are we using agents to their full potential?
   - Do we have proper checks and balances?
5. Add project-specific metrics here as they become relevant (trend lines against prior assessments).

### C# metrics to trend
The baseline is the §5 table of `agent_docs/project_health/project_health_2026_12_3.md`.

| Metric | How to measure |
|---|---|
| Light test count and run time | `dotnet test Beacon.slnx`: sum the totals and durations of the test projects |
| Web files without tests | `.cs` files under `src/Beacon.Web` (not `bin/`, `obj/`) that no test in `tests/` exercises, as "n of total" |
| Duplicated blocks | `scripts/work_dot_bat/check-duplication.sh check`; report the count and the baseline |
| Largest file | line count of the longest `.cs` file under `src/` and `tests/` (not `bin/`, `obj/`) |
| Open plans / parked suggestions | `scripts/work_dot_bat/plan-status.sh list-tasks`; plans with `status: Suggestion` under `agent_docs/plans/`, noting stale ones |
| Agent sessions / sub-minute sessions | rows in `.work_dot_bat/session_ledger.json`; those with `endedAt` less than 60 s after `startedAt` |
| Active / wall agent time since the last assessment | `python -I scripts/health/session_time.py <ISO start, e.g. 2026-12-03T20:30+00:00>` (ledger times are UTC). Wall = `endedAt − startedAt`. Active = sum of gaps between consecutive transcript timestamps, each gap capped at 5 min. Transcripts: `claude` rows `~/.claude/projects/<slug>/<sessionId>.jsonl`; `agy`/`codex` rows `.work_dot_bat/logs/<sessionName>.log`. A row with no transcript prints `missing` (likely cleaned up), not 0. A non-zero exit with long idle time before `endedAt` is an abandoned terminal: check the transcript before reporting it as a failure. |

The 2026-12-03 baseline reports 5 sub-minute sessions, but one of them ran 61 s. By the rule above it is 4 of 16.

`check-structural-duplication.sh` and `check-source-assertions.sh` do **not** apply: they are TypeScript-only and crash here.

### Session logs
Where a session's log is depends on the `reader` field of its ledger row:

- `claude`: Claude Code's own transcript, `~/.claude/projects/<repo-path-slug>/<sessionId>.jsonl`. work_dot_bat writes nothing to `.work_dot_bat/logs` for these, and `work_dot_bat analyze_session` shows no log content for them.
- `agy`, `codex`: `.work_dot_bat/logs/<sessionName>.log` (the row's `logFile`).

Explain each sub-minute session from its log; exit code 0 does not show whether it did any work.

Claude Code deletes transcripts older than `cleanupPeriodDays` (default 30). To keep them longer, the user adds it to `~/.claude/settings.json`, for example `"cleanupPeriodDays": 365`. A missing transcript for an old session most likely means it was cleaned up.

## "Mode" Recommendation
Give your judgement on which development mode would be most fruitful:
1. Rapid Development (trying new ideas)
2. Stabilization (ensure what we have works)
3. UX Tuning (works, but make it feel right)
4. Performance Tuning (works and feels right, make it perform)
5. Tech Debt Paydown (works outside, mess inside?)
6. Agent Harness Review (improve our use of AI)

## Required Output
1. Write the assessment to `agent_docs/project_health/project_health_<YYYY>_<M>_<D>.md`.
2. Create a followup plan folder at `agent_docs/plans/<month>_<year>/<date>_health_followup/` containing a `plan.md` index plus one subtask file per recommendation, each registered with `scripts/work_dot_bat/plan-status.sh add` (lands as `Not Started`).
3. In the next assessment, open by auditing the previous followup folder — report each item's status and treat any still `Not Started` as a finding. Check each item against the recommendation in the prior health report that generated it, not only the plan file's own text (which may have been rewritten to match what was built). Treat a `Done` item whose deliverable does not exist as a finding. Step 3 closes the loop — without it, recommendations live only in a dated report nothing reads again.
