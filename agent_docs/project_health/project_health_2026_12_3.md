# Project Health Assessment — 2026-12-03

First assessment. There is no previous follow-up folder to audit. The next assessment opens by auditing `agent_docs/plans/december_2026/2026_12_03_health_followup/`.

**Snapshot:** HEAD `ef4c25d`, 5 commits, about 670 lines of Core source and 1,170 lines of tests. One day of development (2026-12-02 to 2026-12-03).

## Summary

The foundation is sound. The architecture follows its own guidelines, the build has zero warnings, and 117 tests run in 51 ms. Every plan is `Done`. The one serious problem is that **the mechanical gate fails at HEAD**: the duplication check reports 4 blocks against a baseline of 0. The pre-push hook will refuse the next push until that is fixed.

| Area | Verdict |
|---|---|
| Build | ✅ 0 warnings, 0 errors, about 3.5 s |
| Light tests | ✅ 117/117 pass, 51 ms run, about 1.5 s total |
| Mechanical gate (`run-checks.sh`) | ❌ Duplication Check fails, so tests are skipped |
| Monoliths | ✅ None (the largest file is a 321-line test) |
| Plan discipline | ✅ Nothing stuck. ⚠️ The backlog is empty and one parked suggestion is stale |
| Test coverage | ✅ Core: every Command has a test. ❌ Web: 0 of 11 files tested |
| Agent onboarding cost | ✅ About 6.6 KB (CLAUDE.md, start_here, overview) |

## 1. Technical debt

### Duplication gate is red (finding)
`scripts/work_dot_bat/check-duplication.sh check` reports **4 duplicated 8-line blocks** between `src/Beacon.Core/Models/Actors/Player.cs` and `DummyTestNPC.cs`. The baseline is 0. Both classes re-declare the same body state: `Width`, `Height`, `X`, `Y`, `SubpixelX`, `SubpixelY`, `VelocityX`, `VelocityY`, `IsGrounded`, plus the explicit `IWalker`/`IJumper` mappings. Commit `ef4c25d` (the player entity abstraction) introduced it.

This matters for two reasons:
- The pre-push hook (`.git/hooks/pre-push` runs `run-checks.sh`) will block the next push. Because the gate stops at the first failure, **the test suite is skipped in the gate** until this is resolved.
- Monsters are next on the design roadmap. Each new actor would copy the same nine members again.

→ Follow-up `01_clear_duplication_gate.md`.

### Code quality (healthy)
- Models, Commands and Interfaces follow `03_coding_guidelines.md`. Commands use primary constructors, have one `Execute` method and no more than 3 dependencies. Interfaces form a hierarchy (`IPositioned` → `IBounded` → `IMovable` → `IWalker`/`IJumper`).
- `Nullable` is enabled in all three projects. Core has no Raylib reference.
- Motion uses integer subpixels, so the simulation is deterministic.
- No `Directory.Build.props` or `.editorconfig`. That is fine at this size. Consider one when a fourth project appears.

### Tooling that does not apply to C#
`check-structural-duplication.sh` and `check-source-assertions.sh` are TypeScript-only (they need the `typescript` npm package and crash here). `run-checks.sh` correctly leaves them out, and their baselines are inert. The project therefore has **no source-text-assertion guard for C# tests**. A manual scan found none: the only file read in tests is `ShippedLevelTests`, which parses the shipped level data rather than asserting on source text. → Follow-up `04_csharp_health_metrics.md` records this, so future assessments do not try to run those scripts.

## 2. Plan discipline

- `plan-status.sh check`: all frontmatter valid. `list-tasks`: **no open tasks**.
- 10 plans `Done`, including the 3 `initial_project` subtasks, `di_guidelines`, `integer_motion_with_subpixels`, `player_entity_abstraction` and `check_web_view_scaling`. I spot-checked each `Done` deliverable and found it present in code (subpixels, the NPC and the walker/jumper interfaces, the DI section and its deep dive, `FitViewToWindow` and the `Resize` fix).
- **`player_entity_abstraction` was marked Done while the gate was red.** The duplication it introduced was never caught, so whatever confirmed completion did not run `run-checks.sh`. → `01_clear_duplication_gate.md` covers this.
- Parked suggestions (3 marked `Suggestion`):
  - `verify_web_toolchain.md` is **stale**. Its premise ("`wasm-tools` was not installed... never natively linked or run") is no longer true: the tech stack doc records a verified native link and published sizes, and `check_web_view_scaling` ran the Release publish in Chrome. **The user should cancel it** (`plan-status.sh set ... "Cancelled" --human`).
  - `validate_di_registrations.md` is still valid and cheap → promoted as `02_validate_di_registrations.md`. Once 02 is done, the user should cancel the suggestion.
  - `add_web_browser_test.md` is valid but heavier (it needs a headless browser harness). It stays parked; see Mode below.
- An empty backlog is not itself a problem after a finished milestone. The next feature plan (light and Beacons, which exist only as design docs) has not been written yet.

## 3. Test health

- **Speed:** excellent, 117 tests in 51 ms. No flakiness seen. All tests are pure Core logic.
- **Core coverage:** every Command in `src/Beacon.Core/Commands` has a mirrored test file. Untested files are Models without computed properties and Interfaces, which the guidelines allow. Interface extensions are tested (`MovableExtensionsTests`, `WalkerExtensionsTests`).
- **Web coverage: zero.** `Beacon.Web` has 11 `.cs` files (input, the frame loop, 5 draw commands, the DI root in `Program.cs`) and no test project. Most of that is Raylib calls, which is acceptable for a thin host. The risks that can be tested cheaply:
  - A missing DI registration in `Program.cs` fails only in a browser → `02`.
  - The `Program.Resize` Emscripten workaround has no automated guard. The user waived one, and `add_web_browser_test.md` stays parked.
- **Composing-command test:** `StepSimulationTests` (321 lines) is the largest file in the repo. It is still well below the 500-line monolith threshold, but watch it as more actors join the step.

## 4. Agentic development technique

### Onboarding token cost (healthy)
CLAUDE.md (590 B) + `00_start_here.md` (5.1 KB) + `01_overview.md` (1 KB) is about 6.6 KB, roughly 1.7k tokens. The other ~95 KB of `agent_docs` is routed on demand through the Task Quick Reference. No change needed.

### Session efficiency (from `.work_dot_bat/session_ledger.json`)
16 sessions, all exit 0, about 6 hours of agent time in total.

| Plan | Sessions | Agent time | Notes |
|---|---|---|---|
| tech_stack_decision | 1 (Opus) | 27 min | interview |
| initial_project (+3 subtasks) | 9 (Opus, Sonnet, Gemini) | about 85 min | 50 min of that was one Gemini session on the toolchain |
| di_guidelines | 1 (Opus) | **95 min** | the longest session; a doc plus a small refactor |
| integer_motion_with_subpixels | 1 (Sonnet) | 48 min | |
| player_entity_abstraction | 1 (Sonnet) | 24 min | left the gate red |
| check_web_view_scaling | 2 (Sonnet) | 44 min | headless-browser investigation |
| immediate | 1 (Sonnet) | 6 min | |

Findings:
- **5 sessions ended in under a minute** (0.2, 0.4, 0.6, 1.0 and 1.0 min), all of them `_attempt-N` retries. Exit 0 does not tell us whether they did work or bailed out.
- **Only 1 of 16 session logs is kept** in `.work_dot_bat/logs`, so the short sessions and the 95-minute `di_guidelines` session cannot be diagnosed after the fact.
- Model mix looks deliberate: Opus for interviews and design, Sonnet for implementation, plus one Gemini run. No change recommended until logs exist to compare.

### Checks and balances
- ✅ `git commit`/`git push` are denied in `.claude/settings.json`, and the `work_dot_bat safety-hook` guards every shell call.
- ✅ The pre-push hook runs the full gate. Plan Drift and Skill Tree Integrity checks pass.
- ❌ **Nothing runs the gate before a plan is marked done.** The red gate at HEAD shows this.
- ⚠️ No CI. This was deliberate ("local checks only for now", in `initial_project/plan.md` Decisions), but `documentation/tech_stack/readme.md` still lists "CI: GitHub Actions: core tests + web publish". That is doc drift → `03_doc_drift.md`.
- ℹ️ The local `main` tracks `origin/main`, but the remote branch does not exist yet (`[gone]`), so nothing has been pushed. The first push will be the first time the pre-push gate actually runs.

## 5. Project-specific metrics (baseline for trend lines)

| Metric | 2026-12-03 |
|---|---|
| Core source files / lines | 34 / 673 |
| Light tests / run time | 117 / 51 ms |
| Web files with no automated test | 11 of 11 |
| Duplicated 8-line blocks (baseline) | 4 (0) |
| Largest file | 321 lines (`StepSimulationTests.cs`) |
| Open plans / parked suggestions | 0 / 3 (1 stale) |
| Agent sessions / sub-minute sessions | 16 / 5 |
| Onboarding read size | ~6.6 KB |

## Mode recommendation

**Rapid Development, after a short stabilization pass.**

The codebase is small, clean, fast to test and follows its own rules. Nothing calls for a Tech Debt Paydown or Agent Harness Review phase yet. The game's defining mechanics (light, Beacons, monsters) are still design documents, and that is where the value is. First clear the red gate (`01`) and add DI validation (`02`). Both are small, and both protect the rapid phase that follows. Then write the first light and Beacon feature plan.

## Follow-up

`agent_docs/plans/december_2026/2026_12_03_health_followup/plan.md`:
1. `01_clear_duplication_gate.md`: make the gate green and stop new actors copying body state.
2. `02_validate_di_registrations.md`: catch missing Web and Core registrations in `dotnet test` (absorbs the suggestion of the same name).
3. `03_doc_drift.md`: correct the CI row in the tech stack doc.
4. `04_csharp_health_metrics.md`: tailor the health-assessment instructions to this C# repo and keep session logs for diagnosis.

Actions for the user (agents cannot do these):
- Cancel `agent_docs/plans/agent_suggestions/verify_web_toolchain.md` (stale).
- After `02` is done, cancel `agent_docs/plans/agent_suggestions/validate_di_registrations.md`.
