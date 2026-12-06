---
status: Done
subtask_of: plans/december_2026/2026_12_05_health_followup/plan.md
---

# Bring the onboarding and structure docs up to date

## Goal
An agent starting a session reads a true description of the project, and this stays true as feature plans close.

## Context
- From `agent_docs/project_health/project_health_2026_12_5.md` §4. Found drift:
  - `agent_docs/01_overview.md` "Current state": "an animated (idle-only) hero sprite" (the hero walks and turns, `SelectPlayerAnimation`, `TurnPlayer`) and "loaded from an ASCII map" (bitmap levels exist, `ParseBitmapLevelMap`).
  - `agent_docs/00_start_here.md` "Top-Level Repository Layout" omits `tools/` (`Beacon.PixelSnap`) and `tests/Beacon.PixelSnap.Tests/`.
  - `agent_docs/02_project_structure.md` does not mention PixelSnap.
  - `agent_docs/instructions/low_trust/prepare-for-push.md` steps 3–4 say "(none configured)"; the commands are `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx`. This absorbs `agent_suggestions/prepare_for_push_commands.md`; the user cancels that once this is done.
- The previous follow-up (`2026_12_03_health_followup/03_doc_drift.md`) fixed drift once. Nothing stops it recurring.

## Requirements
1. Each statement above is corrected. Scan the rest of `00_start_here.md`, `01_overview.md`, `02_project_structure.md` and `documentation/tech_stack/readme.md` for other statements the repo contradicts, and fix them.
2. If `prepare-for-push.md` is generated from work_dot_bat configuration (check for a DO-NOT-EDIT header or a `sync` manifest entry), do not edit it; record the source the user must change.
3. Add one line to the done-criteria an agent reads before "Ready for Review" (Critical Rule 3 in `00_start_here.md`, or `agent_docs/instructions/low_trust/documentation-sync.md` if that is where the flow points): when a feature plan closes, check the "Current state" paragraph of `01_overview.md` and the layout lists.
4. `00_start_here.md` stays roughly its current size (about 5.7 KB): one sentence per new folder, no new sections.

## Implementation Plan
Docs only. Follow `agent_docs/instructions/low_trust/documentation-sync.md`.

## Testing Plan
No code changes, so no tests. Each corrected statement is checked against the repo (for example, `src/Beacon.Web/Commands/Content/LoadSpriteTextures.cs` loads `hero.pixels.png`; `tools/Beacon.PixelSnap` exists).

## Verification Plan
`scripts/work_dot_bat/run-checks.sh --skip-tests` passes, including Plan Drift.
