# Project Health Assessment — 2026-12-05

Second assessment. The previous one is `project_health_2026_12_3.md`.

**Snapshot:** HEAD `589a71f` ("static analysis"), 15 commits, a clean working tree, 7 commits ahead of `origin/main`. Since the last report: 10 commits in 2 days, about 6,900 inserted lines on 2026-12-05 alone (light, PixelSnap, animation, mirroring, motion, architecture tests).

## Summary

The project is healthy and moving fast. The gate is green, the codebase has more than doubled with no monoliths and no duplication, and 394 tests run in under a second. Every recommendation from the last report was carried out, and the architecture tests added since then now enforce most of the coding guidelines mechanically. The problems are small and mostly about **bookkeeping that has not kept pace with the feature work**: onboarding and structure docs that describe the project of two days ago, a parked-suggestion pile that grew from 3 to 13 (3 of them stale), and a session ledger whose times are dominated by idle terminals.

| Area | 2026-12-03 | 2026-12-05 |
|---|---|---|
| Build | ✅ 0 warnings | ✅ 0 warnings, about 2.6 s |
| Light tests | ✅ 117 / 51 ms | ✅ 394 / about 0.93 s (3 projects) |
| Mechanical gate (`run-checks.sh`) | ❌ duplication | ✅ all checks pass, 6.9 s |
| Monoliths | ✅ | ✅ (one caught by the gate and split the same day) |
| Plan discipline | ✅ nothing stuck | ✅ nothing stuck. ⚠️ 13 parked suggestions, 3 stale |
| Test coverage | ❌ Web 0 of 11 | ✅ Core. ⚠️ Web 10 of 29 behaviour-tested. ⚠️ PixelSnap outside the guideline checks |
| Onboarding cost | ✅ 6.6 KB | ✅ 7.4 KB, ⚠️ but `01_overview.md` is out of date |

## 0. Audit of the 2026-12-03 follow-up

Folder: `agent_docs/plans/december_2026/2026_12_03_health_followup/`. All five files are `Done`. Each was checked against the recommendation in the 2026-12-03 report, not only against its own text.

| Item | Status | Deliverable exists? | Notes |
|---|---|---|---|
| `01_clear_duplication_gate` | Done | ✅ | The gate is green at HEAD with a baseline of **0** (the plan's outcome recorded 1; a later `immediate` session found it lowered to 0 when the checker learned to ignore files). The recommendation's second goal, "a new actor no longer copies body state", was met differently than suggested (`Motion`/`Collision` Models, not a base class); the plan records why. Critical Rule 3 now requires `run-checks.sh --skip-tests` before "Ready for Review". It has worked: the gate is green at HEAD after 10 more commits, and the one monolith (`StepSimulationTests`, 513 lines) was caught and split the same day. |
| `02_validate_di_registrations` | Done | ✅ | `AddBeaconWeb()` in `src/Beacon.Web/Composition/BeaconWebRegistration.cs`, `tests/Beacon.Web.Tests` in the solution. Since then the architecture tests' `EveryCommandAndModelIsRegistered` rule generalised it to both projects. |
| `03_doc_drift` | Done | ✅ | The CI row of the tech stack doc now says "None: local checks only". But new drift has appeared since (§4). |
| `04_csharp_health_metrics` | Done | ✅ | The metrics table and session-log notes are in `project-health-assessment.md` item 5; this report uses them. |
| `plan.md` | Done | ✅ | |

**Findings from the audit:**
- **The user actions from the last report were not taken.** `agent_suggestions/verify_web_toolchain.md` (stale) and `agent_suggestions/validate_di_registrations.md` (done by 02) are still parked. Neither the ledger nor any plan reminds anyone; the only reminder was a sentence in a dated report. → user actions below, and `02_suggestion_triage.md`.
- **`cleanupPeriodDays` is still unset** in `~/.claude/settings.json`. The 2026-12-02 transcripts will be deleted around 2027-01-01, after which the earliest sessions cannot be explained. → user action below.

## 1. Technical debt

- **Monoliths:** none. Largest file 299 lines (`StepSimulationTests.cs`, down from 321 after the split); largest source file `TraceBeaconLight.cs` at 238 lines.
- **Duplication:** 0 blocks, baseline 0.
- **Static analysis (new, healthy):** commit `589a71f` added `.editorconfig` (namespace must match folder, as a build error), `src/Directory.Build.props` (`EnforceCodeStyleInBuild`) and architecture tests in both test projects. These check, by reflection, that Commands have only `Execute`, hold no state, stay within 4 constructor dependencies (`ExceedsDependencyLimitAttribute` is the documented escape hatch, unused so far), that there are no `*Service` classes, that extension classes sit with their interface, that every Command and Model is registered, that source files have no local `using`s, and that each test class mirrors a type.
- **Coverage of that analysis has gaps:**
  - `src/Directory.Build.props` applies to `src/` only, so `tools/Beacon.PixelSnap` and the three test projects do not enforce the namespace rule at build.
  - `tools/Beacon.PixelSnap` (29 files, 990 lines) has no architecture tests, although it follows the same Commands/Models layout.
  - The mirroring rule runs one way: a test class must have a matching type, but a Command need not have a test. Two Core Commands have none: `LaunchJump` (non-trivial jump-height-to-speed arithmetic, covered only through `StartJumpTests` and friends) and `UpdateView` (pure composition, covered by `StepSimulationTests`). PixelSnap's four `Cli`/`Images` Commands have no test either (file I/O, acceptable).
  - → `03_static_analysis_coverage.md`.
- **Source-text reads in tests:** `ArchitectureRules` reads `src/**/*.cs` for two rules (using directives and extension-class placement). These are lint rules over the source, not behaviour assertions disguised as tests, so they are acceptable. `ShippedLevelTests` and `ShippedSpriteSheetTests` parse shipped content, which is also fine.
- Nullable is enabled in all six projects. Warnings are not errors, but the build has 0 warnings, so this costs nothing yet.

## 2. Plan discipline

- `plan-status.sh check`: valid. `list-tasks`: **no open tasks**; every feature plan is `Done` (light phase 1, tile regions, bitmap levels, pixel images, sprite animation and its two subtasks, smooth motion, architecture tests, the monolith breakup).
- The bitmap test map plan went Blocked → unblocked → Done cleanly, and the light and tile-region plans were driven by interviews ("interview me first"). The workflow is being used as designed.
- **Parked suggestions grew from 3 to 13.** Nothing is wrong with parking, but the list is now long enough that stale items hide live ones:

| Suggestion | State |
|---|---|
| `verify_web_toolchain` | **Stale** (flagged 12-03; the toolchain has been verified for days) |
| `validate_di_registrations` | **Stale** (done by the 12-03 follow-up 02) |
| `use_snapped_hero_sheet` | **Stale**: `Beacon.Web` already embeds and draws `hero.pixels.png` / `hero.pixels.json` |
| `hero_animation_selection` | **Partly stale**: idle, walk and facing are done; only "airborne → jump" remains, and its Implementation Plan still describes the flip |
| `prepare_for_push_commands` | Valid, cheap and 2 days old: `prepare-for-push.md` steps 3–4 still say "(none configured)" → promoted into `01_doc_drift.md` |
| `sprite_hitbox_drives_body_size`, `mirror_cross_cutting_tests` | Valid, need a user decision |
| `light_trace_wasm_cost` | Valid, needs the user to serve the build. The highest-value parked item: a level load that stalls in WASM would undercut the light work |
| `level_spawn_headroom_validation`, `walk_frames_float`, `light_per_pixel_solid_shading`, `pixel_snap_per_cell_grid`, `add_web_browser_test` | Valid, not urgent |
| `check_web_view_scaling` | Done (kept in the folder) |

## 3. Test health

- **394 tests, all green**: Core 307 (338 ms), Web 31 (318 ms), PixelSnap 56 (272 ms). The whole gate, build included, takes 6.9 s. The slowest single area is the light trace (about 25 ms per trace on desktop, per `light_trace_wasm_cost`). No flakiness seen.
- **Web is no longer untested.** Of 29 files, 10 have behaviour tests (input, level loading and warping, `RunDueSteps`, `ShadeColor`, `LoadPlayerSprite`, the registration), 4 more are resolved by the DI test only (`RunFrame`, `CreateVirtualScreen`, `LoadSpriteTextures`, `Program`), and 15 are referenced by no test. The 15 are Raylib draw calls, `ReadKeyboardInput`, `OpenEmbeddedResource`, two texture/screen Models and the two assembly-level files. This is the right split for a thin host.
- Core: every Command but `LaunchJump` and `UpdateView` has a mirrored test (§1).

## 4. Agentic development technique

### Onboarding cost and doc drift
CLAUDE.md (590 B) + `00_start_here.md` (5.7 KB) + `01_overview.md` (1.1 KB) is 7.4 KB, about 1.9k tokens; `agent_docs` holds about 225 KB of Markdown routed on demand. The cost is fine. **The content has drifted:**
- `01_overview.md` "Current state" says "an animated (idle-only) hero sprite" and "loaded from an ASCII map". The hero now walks and turns, and levels also load from bitmaps. Every session reads this paragraph first.
- `00_start_here.md` "Top-Level Repository Layout" lists neither `tools/` nor `tests/Beacon.PixelSnap.Tests/`.
- `02_project_structure.md` does not mention PixelSnap at all (29 source and 13 test files).
- `prepare-for-push.md` steps 3–4 (above).
- → `01_doc_drift.md`. The last drift fix was a one-off; this one adds a standing check so the overview is reviewed when a feature plan closes.

### Session ledger
36 sessions (20 since the last report), all of them Claude except one Gemini run. 2 exited with code 1.

| | Wall time (ledger) | Active time (transcript, gaps capped at 5 min) |
|---|---|---|
| 17 sessions since 2026-12-03 20:30 | 2,206 min | about 181 min |
| `tile_regions` (exit 1) | 1,473 min | 29 min (last activity 23 h before the session ended) |
| `bitmap_based_test_map` 2nd run (exit 1) | 175 min | 4 min |
| `sprite_animation__walk_animation` | 208 min | 12 min |
| `light_mechanic_phase1` | 147 min | 15 min |

- **The ledger's times measure idle terminals, not work.** Both exit-1 sessions finished their work and were then left open until killed. "Agent time" from `endedAt − startedAt` overstates work about twelvefold. The active figure is a lower bound (it ignores longer user think time), but it is the more honest number. → `04_session_time_metric.md`.
- **Sub-minute sessions: 7, none a failure.** Read from their transcripts: three are `/plan-order` or parent-plan `do-work-yolo` runs that found the subtasks done and only set status (13–37 s), one is an `immediate` run that found the gate already green (58 s), and the three from 12-02/12-03 were `_attempt-N` retries reviewed last time. A short session here means a cheap no-op, which is what we want.
- **No subagents.** In the 8 largest recent sessions, there were 0 `Agent` calls; work is one plan per session, in sequence. That suits a codebase this small with a 7 s gate. Parallelism, if wanted, belongs at the plan level (independent parked suggestions in separate worktrees), not inside sessions.
- **Model mix:** Opus for interview-driven feature plans (light, tile regions, sprite animation, pixel images), Sonnet for the rest. Deliberate and working.

### Checks and balances
- ✅ The gate before "Ready for Review" (added by the last follow-up) has held: green at HEAD, and the monolith check forced a split on the day it tripped.
- ✅ Architecture tests turn the coding guidelines into failing tests instead of review comments.
- ✅ `git commit`/`push` denied for agents; the pre-push hook runs the gate. 7 local commits have not passed through it yet.
- ⚠️ Recommendations addressed to the user (cancel a suggestion, set `cleanupPeriodDays`) have no tracking and were dropped. This report repeats them; `02_suggestion_triage.md` makes them a checklist the user ticks off.

## 5. Metrics (trend)

| Metric | 2026-12-03 | 2026-12-05 |
|---|---|---|
| Core source files / lines | 34 / 673 | 65 / 1,728 |
| Web / tools source files / lines | 11 / – | 29 / 532, 29 / 990 |
| Test files / lines | – / 1,170 | 76 / 4,241 |
| Light tests / run time | 117 / 51 ms | 394 / ~928 ms (338 + 318 + 272) |
| Web files without tests | 11 of 11 | 15 of 29 referenced by no test (19 without a behaviour test) |
| Duplicated 8-line blocks (baseline) | 4 (0) | 0 (0) |
| Largest file | 321 (`StepSimulationTests.cs`) | 299 (`StepSimulationTests.cs`) |
| Open plans / parked suggestions | 0 / 3 (1 stale) | 0 / 13 (3 stale, 1 partly) |
| Agent sessions / sub-minute sessions | 16 / 4 | 36 / 7 (all explained, none failed) |
| Active / wall time, sessions since last report | – | ~181 min / 2,206 min |
| Onboarding read size | ~6.6 KB | ~7.4 KB |

## Mode recommendation

**Rapid Development — keep going.**

Everything that normally argues for a pause is healthy: the gate is green, tests are fast and growing with the code, the guidelines are enforced mechanically, and nothing is stuck. The four follow-ups are small housekeeping that one Sonnet session each can finish in minutes. The game's next defining mechanics (spending Light Charges on Beacons, distance-based difficulty, monsters) are still only design documents, and that is where the value is.

One measurement should come before more light work: `light_trace_wasm_cost`. It needs the user to serve the published build once, and it decides whether the light design survives contact with interpreted WASM.

## Follow-up

`agent_docs/plans/december_2026/2026_12_05_health_followup/plan.md`:
1. `01_doc_drift.md`: bring the overview, start-here layout, project structure and prepare-for-push up to date, and make overview review part of closing a feature plan (absorbs `prepare_for_push_commands`).
2. `02_suggestion_triage.md`: rewrite `hero_animation_selection` to the jump that remains, and keep a checklist of the user's actions.
3. `03_static_analysis_coverage.md`: extend the build-time style rules and the architecture tests to `tools/` and the tests, and give `LaunchJump` a direct test.
4. `04_session_time_metric.md`: measure active session time instead of ledger wall time in future assessments.

Actions for the user (agents cannot do these):
- Cancel the stale suggestions: `verify_web_toolchain.md`, `validate_di_registrations.md`, `use_snapped_hero_sheet.md` (`plan-status.sh set <path> "Cancelled" --human`). After `01` is done, also `prepare_for_push_commands.md`.
- Add `"cleanupPeriodDays": 365` to `~/.claude/settings.json` before 2027-01-01, or accept losing the first transcripts.
- Close terminals when a session finishes, so the ledger's end time means something.
- Serve the Release build once to measure `light_trace_wasm_cost`.
- Decide `sprite_hitbox_drives_body_size` and `mirror_cross_cutting_tests` when convenient.
