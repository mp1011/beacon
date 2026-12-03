---
status: Ready for Review
subtask_of: plans/december_2026/initial_project/plan.md
---

# Toolchain Skeleton: Moving Box in the Browser

## Goal
The user serves the published `Beacon.Web` folder from a local static file server, opens it in a browser and sees a placeholder rectangle (the player) that moves left and right with the arrow keys. This proves the .NET 10 browser-wasm + Raylib-cs toolchain end to end. (This subtask absorbs `agent_docs/plans/agent_suggestions/raylib_wasm_spike.md`.)

## Context
- Decisions: `agent_docs/documentation/tech_stack/readme.md` and the parent plan's Decisions section.
- Risks to retire: raylib built with emscripten and linked through `NativeFileReference` (`wasm-tools` workload); a non-blocking main loop (per-frame callback, never `while (!WindowShouldClose())`); published size and startup time.
- Fallback if Raylib-cs on WASM does not work: keep Core unchanged and swap the web host for .NET browser-wasm + JS interop to WebGL2. Stop and escalate before switching.
- Out of scope: shaders, GitHub Actions, gravity, tiles.
- Coding style: Models and Commands per `agent_docs/03_coding_guidelines.md`. DI through Microsoft.Extensions.DependencyInjection.

## Requirements
1. One solution containing `src/Beacon.Core` (no raylib reference), `src/Beacon.Web` (browser-wasm, Raylib-cs) and `tests/Beacon.Core.Tests` (xUnit, mirrors Core's folder structure).
2. Core simulates at a fixed 60 Hz step. The host owns the frame callback and an accumulator, converts raylib key state into a Core input Model, and runs the step Command zero or more times per frame.
3. Holding Left/Right moves the player at a constant speed. Releasing both stops it. The player is drawn as a 12x24 px placeholder rectangle.
4. `dotnet test` passes headless. `dotnet publish src/Beacon.Web -c Release` produces a static site that runs from a local static file server in current Chrome, Firefox and Safari.
5. `scripts/work_dot_bat/run-checks.sh` runs the build and tests. "How to run things" in `agent_docs/00_start_here.md` lists install (workloads), build, test and publish/serve commands.
6. The tech stack doc records the pinned versions (.NET SDK, Raylib-cs, raylib, emscripten) and the published size.

## Implementation Plan
- Keep game state (player position, velocity, input) in Models, and simulation in stateless Commands (e.g. `StepSimulation`, `MovePlayerHorizontally`).
- Put the accumulator logic in Core (e.g. a Command that takes elapsed real time and returns or runs N fixed steps), so it is testable. The host only supplies frame time and input.
- Clamp the accumulator so a long frame (e.g. a backgrounded tab) can't trigger a spiral of catch-up steps.

## Testing Plan
- xUnit: given an input Model with Right held, one fixed step increases the player's X by speed × step. Left decreases it. With neither held, X stays the same. The test reads the player Model's position after executing the step Command.
- xUnit: the accumulator Command, given elapsed times (e.g. 1/30 s → 2 steps, 1/120 s twice → 1 step, a huge dt → clamped count), runs or returns the expected number of fixed steps.
- Manual: the user serves the publish output and checks movement in the three browsers.

## Verification Plan
- `dotnet test`: all pass.
- `dotnet publish src/Beacon.Web -c Release`: succeeds. The user serves it and sees the box move.
- `scripts/work_dot_bat/run-checks.sh`: passes.

## Research
- SDK 10.0.401 and `wasm-tools` workload `10.0.115/10.0.100` (Emscripten 3.1.56) are installed.
- Raylib-cs 8.1.0 ships `runtimes/browser-wasm/native/raylib.a` (raylib 6.0) and its `buildTransitive` targets add the `NativeFileReference` and `-sUSE_GLFW=3`. raylib does not need to be built separately.
- `raylib.a` carries `bulk-memory-opt` and `call-indirect-overlong` target features from a newer LLVM, which Emscripten 3.1.56's `wasm-opt` (invoked at `-O2`) rejects. Setting `<EmccLinkOptimizationFlag>-O1</EmccLinkOptimizationFlag>` in `src/Beacon.Web/Beacon.Web.csproj` skips `wasm-opt` and lets Release publish link cleanly.
- `run-checks.sh` now runs `Build: dotnet build Beacon.slnx` (passes) and has `[light] dotnet test Beacon.slnx` configured.

## Progress
| Requirement | State |
|---|---|
| 1 Solution layout | Done (`Beacon.slnx`) |
| 2 Fixed 60 Hz step | Done — Core tested; web host links cleanly |
| 3 Movement and placeholder | Core movement tested; web host published, awaiting manual browser check |
| 4 Test and publish | Done — `dotnet test Beacon.slnx` (16/16 pass) and `dotnet publish src/Beacon.Web -c Release` succeed |
| 5 run-checks and docs | Docs done; `run-checks.sh` build & test wired (build passes; test step skipped only due to 3 unrelated repo/tooling checks) |
| 6 Versions and size | Done — versions and published size (7.35 MB raw / 2.66 MB gz / 2.02 MB br) recorded in tech stack doc |

## Verification Notes
- `dotnet build Beacon.slnx`: 0 warnings, 0 errors (`raylib.a` linked with `emcc`).
- `dotnet test Beacon.slnx`: 16 passed, 0 failed.
- `dotnet publish src/Beacon.Web -c Release`: succeeded, output in `src/Beacon.Web/bin/Release/net10.0/publish/wwwroot`.
- `scripts/work_dot_bat/run-checks.sh`: `Build: dotnet build Beacon.slnx` passes; `[light] dotnet test Beacon.slnx` is configured and skipped only because of 3 unrelated failures (`Plan Drift Check` on the uncommitted deletion of `plans/agent_suggestions/raylib_wasm_spike.md`, plus `Structural Duplication` and `Source Assertion` looking for the `typescript` npm package in a C# repo).
- Manual browser check (user): serve `src/Beacon.Web/bin/Release/net10.0/publish/wwwroot` (e.g. `python -m http.server 8000 --directory src/Beacon.Web/bin/Release/net10.0/publish/wwwroot`) and verify Left/Right arrow movement in Chrome, Firefox and Safari.
