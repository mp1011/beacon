---
status: Ready for Review
---

# GOAL
Specify how we want to use dependency injection. Update existing code as well as agent documentation.

# Primary Issue
Top-level classes may start to accumulate so many dependencies that the list itself becomes difficult to read.

Avoid having more than FOUR dependencies. This is a soft limit, use your judgement to decide if exceeding the limit makes sense.

If a class requires more dependencies, try one of the following:
1. Group similar dependencies together
2. See if there is a common interface that applies to multiple dependencies and whether or not it makes sense to include every implementation of that interface as an array

## Context
- `src/Beacon.Core/Commands/Simulation/StepSimulation.cs` — 6 dependencies (Player + five commands). Over the limit.
- `src/Beacon.Web/Commands/Rendering/DrawFrame.cs` — 5 dependencies (TileMap, Player, Camera, VirtualScreen, FitViewToWindow). Over the limit.
- Every other class has 1–4 dependencies (`RunFrame` has exactly 4).
- `agent_docs/03_coding_guidelines.md` has no DI section yet.
- Microsoft.Extensions.DependencyInjection resolves `IEnumerable<T>` as every registration of `T`, in registration order — so an injected collection hides ordering in the composition root.

## Research
- `StepSimulation`'s dependencies fall into three phases: player input (`SetPlayerHorizontalVelocity`, `StartPlayerJump`), player physics (`ApplyGravity` + `MoveWithTileCollision`, both applied to `Player`), and view (`FollowPlayerWithCamera`). Grouping by phase gives `StepSimulation` three dependencies and keeps the call order explicit in code.
- A common-interface collection (option 2 of the issue) does not fit the simulation step: order matters (gravity before movement, movement before camera follow), and an `IEnumerable<ISimulationStep>` would move that order into registration. It fits where implementations are interchangeable or order-insensitive (none exist yet).
- `DrawFrame` already has two private halves, `DrawWorld` and `DrawToWindow`. Extracting each into its own command gives `DrawWorld` (TileMap, Player, Camera, VirtualScreen = 4) and `DrawToWindow` (VirtualScreen, FitViewToWindow = 2); `DrawFrame` then has 2.

## Implementation Plan
1. Core: add `Commands/Movement/ApplyPlayerInput` (SetPlayerHorizontalVelocity, StartPlayerJump) and `Commands/Movement/MovePlayer` (Player, ApplyGravity, MoveWithTileCollision). `StepSimulation` becomes (ApplyPlayerInput, MovePlayer, FollowPlayerWithCamera). Register both.
2. Web: extract `Commands/Rendering/DrawWorld` and `Commands/Rendering/DrawToWindow`; `DrawFrame` becomes (DrawWorld, DrawToWindow). Register both in `Program.cs`.
3. Docs: add a "Dependency Injection" section to `03_coding_guidelines.md` (soft limit of four, grouping by phase into a composing command, when an interface collection is appropriate, ordering caveat); write a deep dive `agent_docs/deep_dives/dependency_injection.md` and route it from `00_start_here.md`.

## Testing Plan
- `ApplyPlayerInputTests`: given `InputState` with RightHeld and JumpPressed and a grounded `Player`, after `Execute` the player's VelocityX is `MoveSpeed`, VelocityY is negative, and JumpPressed is consumed.
- `MovePlayerTests`: a player in open air gains `Gravity` of downward velocity and is not grounded; a player resting on a floor stays grounded with Y unchanged; a player falling onto a floor ends flush and grounded.
- Existing `StepSimulationTests` and `BeaconCoreRegistrationTests` lock in that the regrouped pipeline behaves identically (they pass before and must pass after).
- `DrawFrame`/`DrawWorld`/`DrawToWindow` call Raylib directly and Beacon.Web has no test project; the split is a pure structural refactor with no behavior change, verified by `dotnet build Beacon.slnx` (DI resolution of `RunFrame` is exercised at startup only).

## Verification Plan
`dotnet build Beacon.slnx` and `dotnet test tests/Beacon.Core.Tests` are green; no constructor in `src/` exceeds four dependencies.
