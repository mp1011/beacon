---
status: Ready for Review
---

# GOAL
The Player and NPC share a lot of properties due to implementing the same interfaces.

We don't want to use base classes nor do we want to completely extract the interface properties into their own class, but there's a few adjustments we can make.

# Acceptance Criteria
- Motion related properties are extracted to their own model
- Collision related properties (at present only IsGrounded) are extracted to their own model
- create a IntVector and SByteVector to encapsulate X and Y (so you'd write player.Subpixel.X instead of player.SubpixelX)
    - put the X and Y positions themselves in a Position property (player.Position.X instead player.X)
- the duplication check no longer triggers. If it still does, block and await user input

# Class vs Struct for Vector Models
- they should be classes, but we should forbid assigning the entire vector
- so: player.Position = npc.Position is invalid, but player.Position.X = npc.Position.X is fine

# Research
- Baseline `run-checks.sh --no-tighten`: only the Duplication Check fails (4 blocks, `Player` <-> `DummyTestNPC`).
- `Camera` also implements `IPositioned`, so it gets `Position` too.
- `plans/december_2026/2026_12_03_health_followup/01_clear_duplication_gate.md` targets the same failure but proposes a base class, which this plan rules out.

# Context
- `Interfaces/Spatial/*`, `Models/Actors/*`, `Models/View/Camera.cs`
- `agent_docs/deep_dives/tile_collision_and_movement.md`

# Implementation Plan
- New Models in `Models/Spatial/`: `IntVector`, `SByteVector`, `Motion` (`Subpixel`, `Velocity`), `Collision` (`IsGrounded`).
- `IPositioned.Position`, `IMovable.Motion`, `ICollidable.Collision`. All are get-only, so a whole vector (or the model holding it) cannot be assigned.
- `IMovable.cs` adds `Subpixel` and `Velocity` extension properties, so `player.Subpixel.X` reads as the acceptance criteria describe without each actor forwarding them.

# Testing Plan
- Existing Command tests, mechanically migrated to the new names, cover behavior.
- One new test: no property exposing a vector, `Motion` or `Collision` has a setter.

# Outcome
- `run-checks.sh --no-tighten` passes: duplication 0 (baseline 0), build with no warnings, 118 light tests.
- Not verified in a browser: the dev server is the user's to run. The Web changes are member renames in `DrawActors` and `DrawWorld`, checked by the build only.
- Heavy tests: none configured.
- For review: actor paths are `Position.X`, `Subpixel.X`, `Velocity.X` (shorthand for `Motion.*`) and `Collision.IsGrounded`.
