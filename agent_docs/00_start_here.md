# WELCOME TO THE beacon AGENT DOCS

Beacon is a 2D platformer in C# (.NET 10 + Raylib-cs, web first) where lighting Beacons makes the world safer. These docs are for AI agents and the engineers working with them.

Agents: read the **Critical Rules** and the **Session Startup Protocol** below, then route your task through the **Task Quick Reference** table. Read the specialized guides and deep dives strictly on demand, never as onboarding.

> **CRITICAL RULES FOR ALL AI AGENTS**:
> 1. **Never start long-running servers.** Starting and managing the dev server (the **Serve** command under How to run things) is **always the user's responsibility**.
> 2. **Never commit or push.** Git commits and pushes are made by the user, by hand.
> 3. **Keep plan status in sync.** Every plan file under `agent_docs/plans/` carries its status in a YAML frontmatter block (`---\nstatus: <value>\n---`) at the top. Always change it through `scripts/work_dot_bat/plan-status.sh` — never hand-edit a plan file's frontmatter block.
>    - Starting work on a plan: `scripts/work_dot_bat/plan-status.sh set <path> "In Progress"`.
>    - You believe the work is complete: `scripts/work_dot_bat/run-checks.sh --skip-tests` must pass first (and if the plan closes a feature, check the "Current state" paragraph of `01_overview.md` and the layout lists), then `scripts/work_dot_bat/plan-status.sh set <path> "Ready for Review"` (never `"Done"` — only the user confirms that).
>    - The user agrees it is complete: `scripts/work_dot_bat/plan-status.sh set <path> "Done"`.
>    - Intentionally not finished, declined or abandoned: flag it to the user, who runs `scripts/work_dot_bat/plan-status.sh set <path> "Cancelled" --human`.
>    - Needs a human decision to proceed: `scripts/work_dot_bat/plan-status.sh set <path> "Blocked - User Input Required"`.
>    - Creating a new plan file under `agent_docs/plans/`: `scripts/work_dot_bat/plan-status.sh add <path>` (lands as `"Not Started"`). Start from `agent_docs/plan_template.md`.
>    - Untracked recommendations found in plan files: write each to `agent_docs/plans/agent_suggestions/<name>.md` and register it with `scripts/work_dot_bat/plan-status.sh add <path>`.

## Session Startup Protocol (Agents)

Start every session by reading **only**:

1. The **Critical Rules** above, plus the safety rules in `CLAUDE.md` / `GEMINI.md`.
2. [`01_overview.md`](01_overview.md) — what the project is, in a paragraph.
3. The **Task Quick Reference** table below — find your task's row, read the one or two docs it names, and start.

### Top-Level Repository Layout

- `src/Beacon.Core/`: platform-free game logic (Models, Commands, Interfaces, DI registration).
- `src/Beacon.Web/`: browser-wasm host (input, main loop, rendering).
- `tests/Beacon.Core.Tests/`: xUnit tests, mirroring Core's folder structure.
- `tests/Beacon.Web.Tests/`: xUnit tests for the web host that need no browser (needs `wasm-tools`).
- `tools/`: developer tools (`Beacon.PixelSnap`, see `deep_dives/pixel_snap.md`; `Beacon.SpriteStabilizer`, see `deep_dives/sprite_stabilizer.md`; `Beacon.AnimationEditor`, see `deep_dives/animation_editor.md`; `Beacon.RegionEditor`, see `deep_dives/region_editor.md`; `Beacon.WorldMapEditor`, see `deep_dives/world_map_editor.md`; `Beacon.LightBaker`, which rebuilds the world's light cache, see `deep_dives/beacon_light.md`; `Beacon.DevServer`, which serves the published game and sends it the saved map for Alt+M, see `deep_dives/dev_server.md`; `Beacon.TileMaker`, generates and hand edits tile art, and edits tile sheets and their auto regions, see `deep_dives/tile_maker.md`; `Beacon.Analyzers`, build-time coding rules, see `deep_dives/architecture_tests.md`).
- `tests/Beacon.PixelSnap.Tests/`: xUnit tests for PixelSnap.
- `tests/Beacon.SpriteStabilizer.Tests/`: xUnit tests for the sprite stabilizer.
- `tests/Beacon.Analyzers.Tests/`: xUnit tests for the analyzer.
- `tests/Beacon.AnimationEditor.Tests/`: xUnit tests for the animation editor (Windows only).
- `tests/Beacon.RegionEditor.Tests/`: xUnit tests for the region editor (Windows only).
- `tests/Beacon.WorldMapEditor.Tests/`: xUnit tests for the world map editor (Windows only).
- `tests/Beacon.LightBaker.Tests/`: xUnit tests for the light baker.
- `tests/Beacon.DevServer.Tests/`: xUnit tests for the dev server.
- `tests/Beacon.TileMaker.Tests/`: xUnit tests for the tile maker (Windows only).
- `agent_docs/`: documentation, design documents and plans.
- `scripts/work_dot_bat/`: managed tooling for plan status and checks (do not edit).

### Task Quick Reference

| Task | Read |
|---|---|
| Small change or bug fix | `agent_docs/instructions/low_trust/do-work.md` (interactive) or `high_trust/do-work-yolo.md` (unattended) |
| Break a large task into subtasks | `agent_docs/instructions/high_trust/task-breakdown.md` |
| Work the next subtask of a plan | `agent_docs/instructions/high_trust/next-subtask-yolo.md` |
| Order subtasks for a parent plan | `agent_docs/instructions/high_trust/plan-order.md` |
| Break up an oversized file | `agent_docs/instructions/high_trust/monolith-breakup.md` |
| A behavior is hard to test | `agent_docs/instructions/testability_escalation.md` |
| Before pushing | `agent_docs/instructions/low_trust/prepare-for-push.md` |
| Assess whether a plan is really done | `agent_docs/instructions/high_trust/assess-done.md` |
| Project health review | `agent_docs/instructions/high_trust/project-health-assessment.md` |
| Where is a file / what does it do? | `agent_docs/02_project_structure.md` |
| Writing code or tests | `agent_docs/03_coding_guidelines.md` |
| Tech choices, pinned versions, constraints | `agent_docs/documentation/tech_stack/readme.md` |
| Web host, native link, publish | `agent_docs/deep_dives/web_host_toolchain.md` |
| Tile collision, jumping, level files | `agent_docs/deep_dives/tile_collision_and_movement.md` |
| Tile storage: regions, lookup, level splitting | `agent_docs/deep_dives/tile_regions.md` |
| Parallax layers: layer files, scrolling, shading | `agent_docs/deep_dives/tile_layers.md` |
| Camera, shimmer, window scaling | `agent_docs/deep_dives/camera_and_scaling.md` |
| Beacon light: tracing, shading, Beacon markers | `agent_docs/deep_dives/beacon_light.md` |
| Enemy behavior: state machine, states, adding an enemy | `agent_docs/deep_dives/enemy_behavior.md` |
| Sprite sheets, animation, hitbox view | `agent_docs/deep_dives/sprite_animation.md` |
| Edit a sprite sheet's regions, hitboxes, origins (Animation Editor) | `agent_docs/deep_dives/animation_editor.md` |
| Edit a sheet of named regions such as the HUD (Region Editor) | `agent_docs/deep_dives/region_editor.md` |
| Generate and view the world map, mark regions (World Map Editor) | `agent_docs/deep_dives/world_map_editor.md` |
| Generate or draw tile art, edit a tile sheet and its auto regions (TileMaker) | `agent_docs/deep_dives/tile_maker.md` |
| Turn AI-generated "pixel art" into true pixel art, or add animations to a character at its size (PixelSnap tool) | `agent_docs/deep_dives/pixel_snap.md` |
| Stop a generated animation flickering ("stabilize the orc's idle") | `agent_docs/instructions/high_trust/stabilize-animation.md` |
| Constructor dependencies, DI registration | `agent_docs/deep_dives/dependency_injection.md` |
| Game design (world, tiles, light, monsters) | `agent_docs/documentation/design_documents/readme.md` and its subfolders |

## How to run things

- Install (once, from an **elevated** terminal): `dotnet workload install wasm-tools`. The .NET SDK version is pinned in `global.json`.
- Build and static checks: `dotnet build Beacon.slnx`
- Light tests: `dotnet test Beacon.slnx` (without `wasm-tools`, use `dotnet test tests/Beacon.Core.Tests`)
- Heavy tests: (none configured)
- Publish: `dotnet publish src/Beacon.Web -c Release`
- Serve (user only, see Critical Rule 1): after publishing, `dotnet run --project tools/Beacon.DevServer`, then open http://localhost:8000 (Alt+M in the world loads the saved map, see `deep_dives/dev_server.md`). `./serve.ps1` publishes and then serves in one step
- Mechanical gate (what the pre-push hook runs; there is no CI): `scripts/work_dot_bat/run-checks.sh`
