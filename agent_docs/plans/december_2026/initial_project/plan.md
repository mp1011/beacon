---
status: Ready for Review
plan_order:
  - plans/december_2026/initial_project/01_toolchain_skeleton.md
  - plans/december_2026/initial_project/02_ground_and_jump.md
  - plans/december_2026/initial_project/03_camera_follow.md
---

# GOAL
Create a bare-minimum playable level, using placeholder graphics. This establishes the core game loop and will let us agree on the overall architecture.

# Context
- agent_docs\documentation\tech_stack\readme.md

# Acceptance Criteria
1. There is a player character
2. The player can move left and right with the arrow keys and jump with space
3. The player collides with a "ground" of solid tiles
4. The screen scrolls to follow the player.

# Out of Scope
1. No title screen, go immediately to gameplay
2. All graphics are bare minimum placeholders
3. No light mechanic yet.
4. No parallax layers, only the Main Layer
5. No triangular tile collision
6. No level segment chunking.
7. We don't need to handle the player reaching the maximum bounds of the Main Layer
8. No sound or music
# Decisions (2026-12-02, user interview)
- **Absorbs `agent_suggestions/raylib_wasm_spike.md`.** Subtask 1 proves the toolchain. The spike is to be cancelled by the user. Of the spike's scope, these are dropped: the shader proof (wait for the light plan) and the GitHub Actions workflow (local checks only for now).
- **Host:** Web only (`Beacon.Web`, browser-wasm + Raylib-cs). No desktop host yet.
- **Level data:** an ASCII text map (`#` solid, `.` empty) loaded into a sparse tile store keyed by integer tile coordinates. No chunking.
- **Timestep:** Core simulates at a fixed 60 Hz. The host feeds it real frame time through an accumulator.
- **Movement feel:** minimal. Constant horizontal speed while an arrow key is held (no acceleration), fixed-height jump, gravity, capped fall speed. No coyote time, jump buffering or variable jump height.
- **Player hitbox:** 12x24 px (tiles are 16x16).
- **View:** a 320x180 virtual render target scaled up by an integer factor. The camera follows the player with a deadzone and smoothing.
- **DI:** Microsoft.Extensions.DependencyInjection. Models and Commands follow `agent_docs/03_coding_guidelines.md`.

# Subtasks
1. `01_toolchain_skeleton.md`: solution, browser-wasm build, fixed-step loop, a box moving left/right
2. `02_ground_and_jump.md`: ASCII map, sparse tiles, gravity, tile collision, jump
3. `03_camera_follow.md`: virtual resolution and camera that follows with a deadzone

# Verification Notes (2026-12-03)
All three subtasks are implemented. `dotnet test Beacon.slnx` (79 passed), `dotnet publish src/Beacon.Web -c Release` and `scripts/work_dot_bat/run-checks.sh` succeed.

| Acceptance criterion | Evidence |
|---|---|
| 1 Player character | `Player` Model, drawn by `DrawFrame` |
| 2 Arrows move, Space jumps | Core behavior tested; key reading (`ReadKeyboardInput`) is untested |
| 3 Collides with solid ground tiles | Tested (`MoveWithTileCollision`, shipped level parsed) |
| 4 Screen follows the player | Camera tested; drawing (`DrawFrame`) is untested |

**Not verified:** the game has not been run in a browser by an agent.

# Manual Verification
Publish and serve (see `agent_docs/00_start_here.md`), then follow the manual steps in subtasks 02 and 03, plus the Left/Right check in Chrome, Firefox and Safari from subtask 01.
