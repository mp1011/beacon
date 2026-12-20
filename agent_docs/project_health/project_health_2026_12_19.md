# Project Health Assessment — 2026-12-19

Third assessment. The previous one is `project_health_2026_12_5.md`.

**Snapshot:** HEAD `98ffd33` ("dupe fix"), 52 commits, a clean working tree, level with `origin/main`. Since the last report's HEAD (`589a71f`): 37 commits over two weeks, adding enemies with a behavior state machine, stamina, Dark Levels, health and damage, Beacons the player can light, a streamed world, cached world light, parallax and secondary layers, and four more tools.

## Summary

The code is healthy. Source code has grown about sixfold, tools included, with no monoliths, no duplication and no stuck plans, and all 2,059 tests pass. The weak spots are at the edges the gate does not watch: the structure doc has 99 unwritten summaries, the newest tool sits outside the architecture rules, and compiler warnings have started to appear without anything reporting them.

The larger point is about direction. The systems are well ahead of the game: **the world the game starts in has one region, no enemies, no way to earn a Light Charge, and two of its three Beacons lie outside any region.** The mechanics exist but do not yet meet in a playable loop.

| Area | 2026-12-05 | 2026-12-19 |
|---|---|---|
| Build | ✅ 0 warnings | ⚠️ 3 warnings on a full rebuild, hidden by incremental builds |
| Light tests | ✅ 394 / 0.93 s | ✅ 2,059, all pass. Whole gate 13 s |
| Mechanical gate | ✅ | ✅ |
| Monoliths / duplication | ✅ / ✅ | ✅ none over 500 lines / ✅ 0 blocks |
| Plan discipline | ⚠️ 13 parked, 3 stale | ⚠️ 9 parked, 4 stale. 10 not started, two of them unfinished stubs |
| Architecture rules | ⚠️ PixelSnap uncovered | ⚠️ TileMaker and LightBaker uncovered |
| Onboarding docs | ⚠️ overview out of date | ⚠️ structure doc drifted, TileMaker unlisted |

## 0. Audit of the 2026-12-05 follow-up

Folder: `agent_docs/plans/december_2026/2026_12_05_health_followup/`. All five files are `Done`. Each was checked against the recommendation in the 2026-12-05 report.

| Item | Deliverable exists? | Notes |
|---|---|---|
| `01_doc_drift` | ✅ then, ⚠️ now | The fixes landed and Critical Rule 3 gained the "check the overview and layout lists" step. The step has not held: TileMaker's plans closed without it being added to the layout lists (§4). |
| `02_suggestion_triage` | ✅ | The four cancellations were made and `mirror_cross_cutting_tests` was decided and built. The plan is `Done` with every box in its "User actions" list still unticked, so the list does not show what is left. |
| `03_static_analysis_coverage` | ✅ | The rules are in the root `Directory.Build.props`; PixelSnap and the three editors now run architecture tests; `LaunchJumpTests` exists. Two tools added since are not covered (§1). |
| `04_session_time_metric` | ✅ | `scripts/health/session_time.py` works and was used here. |

**Still open from that report's user actions:**
- `cleanupPeriodDays` is not set in `~/.claude/settings.json`. This is the third report to ask. Transcripts from 2026-12-02 start being deleted around 2027-01-01.
- The light trace has not been timed in a browser. It matters less now: the world reads cached light, so only test levels 1 to 3 trace at load.

## 1. Technical debt

- **Monoliths:** none. The largest file is `BuildJawBatBehaviorTests.cs` (439 lines); the largest non-test file is `WorldMapEditor/Views/EditorForm.cs` (403); the largest game source file is `SpreadLightWindow.cs` (285).
- **Duplication:** 0 blocks, baseline 0. Two commits since the last report exist only to clear duplication (`bded135`, `98ffd33`), both in test setup code. The check is doing its job.
- **Compiler warnings (new).** `dotnet build Beacon.slnx --no-incremental` gives 3. The gate builds incrementally, so it prints none of them and passes:
  - `MeasureLightDistance.cs:8`: `tileMap` and `findTileType` are never read (CS9113). They were left behind when commit `e7aa5c7` reduced the Command to one lookup in the light map. The behavior is intended and documented; the dependencies are dead.
  - `TilesetPanel.cs:25`: `Layout()` hides `Control.Layout` (CS0108).
  - → `01_warnings_as_errors.md`.
- **`tools/Beacon.TileMaker` does not follow the project's conventions.** It was started by Codex, later Claude sessions built on the same flat layout, and it is the only tool with a UI that has no architecture tests:
  - 12 files in one flat folder: no Commands, Models or composition root.
  - `TilesetSheet.cs` (291 lines) holds the model, JSON metadata, editing and file I/O together.
  - `TileMakerForm.cs` (351 lines) holds the Generate workflow and field validation, none of it tested. `CodexImage.cs`, which finds and launches the CLI, is also untested.
  - `TilesetSheet` itself is well tested (41 tests in the project).
  - → `02_tile_maker_conventions.md`, which also adds `Beacon.LightBaker` to the rules.
- **Dependency limit:** 39 `[ExceedsDependencyLimit]` uses, up from 0: 15 Core Commands, 9 Web Commands, 7 editor views, 4 tool Commands and 4 data records, whose parameters are not dependencies. Each has a reason, and the reasons are sound (composing steps, state machine graphs, window wiring). Count them again next time: if it grows faster than the code, the limit has stopped meaning anything.
- **Adding an enemy kind is still costly.** The orc and JawBat each have their own roster list and their own hit, stomp, animate and draw commands. `agent_suggestions/enemy_kind_interface.md` describes the fix. It is worth doing just before a third enemy, not earlier.

## 2. Plan discipline

149 plans `Done`, 5 `Cancelled`, 19 `Not Started`, none `In Progress` or `Blocked`. Nothing is stuck.

**Parked suggestions: 9, of which 4 are already done or overtaken:**

| Suggestion | State |
|---|---|
| `fix_static_gate_failures` | **Stale**: both checks it describes pass |
| `delete_world_beacons` | **Stale**: built (`DeleteWorldBeacon`, the Beacons panel, the Delete key) |
| `stamina_recovery_by_tile` | **Stale**: built as `staminaRecoveryMultiplier` in `dark_level_bands.json`, read by `RegulateEnemyStamina` |
| `light_from_unloaded_beacons` | **Stale**: the light cache is traced against every region, loaded or not |
| `jawbat_near_beacon_sight` | Live: the shipped values still give a 40 px sight range against a 40 px chase height in Dark Levels 0 and 1. Needs a playtest |
| `jawbat_bite_cooldown`, `jawbat_floor_spawn` | Live. Playtest items |
| `check_first_beacon_placement` | Live |
| `enemy_kind_interface` | Live (§1) |

**Not started: 10.**
- `editor_improvments/plan.md` and `light_render_enhancements/plan.md` say only "Plan unfinished". They are folders for loose ideas, but they show in `list-tasks` as work ready to start.
- `light_per_pixel_solid_shading` and `light_behind_solid_tile_transparency` describe straight-line shading of solid tiles. `light_improve` replaced that on 2026-12-17, so both need rewriting or cancelling.
- `light_trace_wasm_cost` predates the light cache; its scope is now the test levels.
- → `03_plan_triage.md`.

## 3. Test health

- **2,059 tests, all green**: Core 1,201, WorldMapEditor 382, AnimationEditor 117, Web 93, PixelSnap 88, RegionEditor 74, Analyzers 56, TileMaker 41, LightBaker 7. No skipped tests and no sleeps. No flakiness seen over two runs.
- **Run time:** the projects' own durations sum to about 18 s, against 0.93 s. They run in parallel, so the whole gate takes 13 s (6.9 s before). That is still fast enough to run before every handoff. The cost sits where expected: Roslyn compilations in the analyzer tests, light baking, and `LoadLevelTests`. No action.
- **Web:** 21 of 52 files are referenced by no test. Nearly all are Raylib draw calls, plus `ReadKeyboardInput`, two sprite or resource loaders and two Models. Still the right split for a thin host.
- **Core:** 9 of 123 Commands have no mirrored test. `ApplyDarkLevelToEnemy`, `SensePlayer`, `LightBeacon` and `TraceLightWindow` are exercised through other tests; `ParseLightSpreadTuning` is not named in any test and parses a hand-tuned file, so it is the one worth a direct test (folded into `01`).
- **What tests cannot see:** several sessions ended with "I haven't seen this in a browser". How the enemies feel, and whether the world looks right, rests on the user's playtesting.

## 4. Agentic development technique

### Docs
- **Onboarding cost is fine:** CLAUDE.md, `00_start_here.md` and `01_overview.md` total 11.1 KB (7.4 KB before). The growth is mostly the overview's "Current state", now one 2.5 KB paragraph that is hard to scan.
- **`02_project_structure.md` has drifted.** `update-project-structure.sh --check` fails: 6 files missing, 6 bullets for deleted files, and **99 `TODO: summarize` placeholders, up from 0**. A third of the point of that doc is the summaries. The instructions do tell agents to fill them in (`small-enhancement-tdd.md` step 9), but `run-checks.sh` does not run this check, so nothing fails when they don't.
- **`Beacon.TileMaker` is missing** from the layout list and task table in `00_start_here.md` and from `02_project_structure.md`, although it has a deep dive. `Beacon.LightBaker` is missing from `02`.
- `01_overview.md` does not mention tile sets, secondary regions or auto tiles.
- → `04_doc_currency.md`.
- The pattern across three reports: rules that are checked mechanically hold, and rules that are only written down drift. All the follow-ups lean on that.

### Sessions
- 219 sessions in the ledger, 183 of them new. Mostly Sonnet, with Opus for 16 and Codex for 3.
- **Active time about 15 hours** (906 min) against 185 hours of wall time. The gap is idle terminals, as before.
- **7 non-zero exits, no failures.** Each transcript ends with the work reported finished; the windows were closed or killed later.
- **53 sub-minute sessions, none a failed run.** The largest group is parent plans: writing `plan_order`, or finding the subtasks finished and setting the status. The rest are small fixes and doc edits. `centralized_enemy_stats.md` alone was run 7 times in under a minute each, mostly with nothing to do, because a parent plan routes to "task breakdown" and stops. Running a subtask, or `/next-subtask-yolo`, avoids that.
- **The 3 Codex sessions left no log.** The ledger names log files that do not exist, so their work cannot be reviewed or timed. They laid out TileMaker, the tool that strays furthest from the conventions.
- **Context use is moderate:** the median session peaks at about 82k tokens, the largest at 231k. Subtask-sized plans are working.
- **Subagents:** 1 call in 181 readable sessions. One plan per session still suits this project.

### Checks and balances
- ✅ The gate, architecture tests and two Roslyn analyzers (named arguments, runtime casts) enforce most of the guidelines.
- ✅ Commits and pushes stay with the user.
- ⚠️ Three things the gate does not check have all drifted: compiler warnings, the structure doc, and architecture rules for new tools. A new project gets no architecture tests unless someone remembers to add them.

## 5. Metrics (trend)

| Metric | 2026-12-03 | 2026-12-05 | 2026-12-19 |
|---|---|---|---|
| Core source files / lines | 34 / 673 | 65 / 1,728 | 211 / 8,280 |
| Web source files / lines | 11 / – | 29 / 532 | 52 / 1,558 |
| Tools source files / lines | – | 29 / 990 | 240 / 11,064 |
| Test files / lines | – / 1,170 | 76 / 4,241 | 350 / 25,219 |
| Light tests / summed run time | 117 / 51 ms | 394 / 928 ms | 2,059 / ~18 s |
| Full gate, wall time | – | 6.9 s | 13 s |
| Compiler warnings, full rebuild | 0 | 0 | 3 |
| Web files referenced by no test | 11 of 11 | 15 of 29 | 21 of 52 |
| Duplicated 8-line blocks (baseline) | 4 (0) | 0 (0) | 0 (0) |
| Largest file | 321 | 299 | 439 (`BuildJawBatBehaviorTests.cs`) |
| `[ExceedsDependencyLimit]` uses | – | 0 | 39 |
| `TODO: summarize` in the structure doc | – | 0 | 99 |
| Open plans / parked suggestions | 0 / 3 (1 stale) | 0 / 13 (3 stale) | 10 / 9 (4 stale) |
| Agent sessions / sub-minute (cumulative) | 16 / 4 | 36 / 7 | 219 / 60 |
| Active / wall time since last report | – | ~181 / 2,206 min | ~906 / 11,124 min |
| Onboarding read size | ~6.6 KB | ~7.4 KB | ~11.1 KB |

The tools are now larger than the game: 11,064 lines against 9,838 in Core and Web. That is a reasonable investment if the next stretch uses them to make content.

## Mode recommendation

**Rapid Development, aimed at the game loop and not at more tools or systems.**

The technical base can carry it. What is missing is the game described in the first paragraph of the overview: defeat a boss, earn a Light Charge, light the next Beacon, go further. Today:
- `start_island` is the only region (x 358 to 425). The other two Beacons, at x 820 and 1198, are outside every region and cannot be reached.
- The world has no enemies; they exist only in the test levels.
- The player starts with 3 Light Charges, and `PlayerVitals.GainLightCharge` is called only by tests. There are no bosses.

A good next milestone is the smallest complete loop: a second region reachable on foot, enemies placed along the way, one way to earn a charge, and a second Beacon to light. It would also answer the open questions of world scale and Beacon reach (`plans/notes.txt`) by playing, and it is the natural time to settle the JawBat playtest items.

**UX Tuning** should follow straight after, once there is a loop to tune.

## Follow-up

`agent_docs/plans/december_2026/2026_12_19_health_followup/plan.md`:
1. `01_warnings_as_errors.md`: clear the 3 warnings and make new ones fail the build.
2. `02_tile_maker_conventions.md`: bring TileMaker and LightBaker under the architecture rules, and make a new project without them fail.
3. `03_plan_triage.md`: correct the outdated light plans and list what the user should cancel.
4. `04_doc_currency.md`: refresh the structure doc and layout lists, and make structure drift fail a test.

Actions for the user (agents cannot do these):
- Cancel the 4 stale suggestions in §2 (`plan-status.sh set <path> "Cancelled" --human`).
- Add `"cleanupPeriodDays": 365` to `~/.claude/settings.json` before 2027-01-01, or accept losing the first transcripts.
- Find out why work_dot_bat writes no log for Codex sessions. The scripts here are managed by that tool, so the fix belongs there.
