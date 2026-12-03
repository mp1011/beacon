---
status: Not Started
---

# Raylib-cs WASM Spike

## Goal
Prove the chosen stack end to end: a .NET 10 solution where a raylib-free `Beacon.Core` is unit-tested by xUnit, and a `Beacon.Web` host built for browser-wasm with Raylib-cs draws a moving sprite and a tile shaded by a GLSL ES shader, running at 60 fps in Chrome, Firefox and Safari.

## Context
- Decisions: `agent_docs/documentation/tech_stack/readme.md`.
- Risks to retire: emscripten-built raylib linked through `NativeFileReference`, a non-blocking main loop, GLSL ES shader loading, published size and startup time.
- Fallback if it does not work: .NET browser-wasm + JS interop to WebGL2 (Core unchanged).

## Requirements
1. `src/Beacon.Core`, `src/Beacon.Web`, `tests/Beacon.Core.Tests` exist in one solution; Core has no raylib reference.
2. `dotnet test` passes headless.
3. `dotnet publish` of Beacon.Web produces a static site that runs from a local static file server.
4. The page shows keyboard-controlled movement driven by `Core.Update(dt)` and one shader-darkened tile.
5. GitHub Actions workflow runs tests and the web publish.
6. Record the published size and pinned toolchain versions (raylib, emscripten, Raylib-cs) in the tech stack doc.
7. `scripts/work_dot_bat/run-checks.sh` and "How to run things" in `00_start_here.md` are wired to the new commands.

## Testing Plan
- xUnit: a player-movement test in Core — given an input state and `dt`, `Update` moves the position by the expected amount (observes the returned/queried position).
- Manual: the published page runs in the three browsers (the user runs the static server).

## Verification Plan
- `dotnet test` → all pass.
- `dotnet publish src/Beacon.Web -c Release` → succeeds; the CI workflow is green.
