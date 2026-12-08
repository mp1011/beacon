# Dependency Injection

## Container
- Microsoft.Extensions.DependencyInjection. Everything is a singleton: there is one game.
- Composition roots: `BeaconCoreRegistration.AddBeaconCore` (Core Models and Commands) and `BeaconWebRegistration.AddBeaconWeb` (Web Commands and Models). `Program.Main` calls both.

## Catching a missing registration
`BeaconWebRegistrationTests` builds the Core + Web provider with `ValidateOnBuild` and `ValidateScopes`, so `dotnet test` catches a missing registration without a browser.
- `ValidateOnBuild` checks the constructor dependencies of registered classes. It cannot see a class that only `Program.Main` asks for, so the test resolves those by name. When `Main` starts resolving another class, add it to the test.
- `ValidateOnBuild` also cannot see a Command or Model that nothing registers and nothing depends on. The architecture tests (`architecture_tests.md`) check that every one is registered.
- The test only runs constructors. Keep raylib calls out of them, or the test will call native code that a desktop host does not have.
- The test project references the browser-wasm host, so building it needs the `wasm-tools` workload. It suppresses CA1416 (browser-only API) for that reason.

## The four-dependency soft limit
A constructor with more than four parameters is hard to read and usually means the class does several jobs. Exceeding four is allowed when splitting would be artificial; mark the class `[ExceedsDependencyLimit("why")]` (`Beacon.Core.Composition`). The architecture tests fail a public constructor with more than four parameters and no non-blank reason. No class uses the attribute yet.

### Option 1: group by phase into a composing Command (preferred)
Find the natural phases in what the class does and give each its own Command. Current examples:

| Composing Command | Dependencies | Replaces |
|---|---|---|
| `StepSimulation` | `ApplyPlayerInput`, `DriveDummyTestNPC`, `MoveActors`, `UpdateView` | |
| `UpdateView` | `FollowPlayerWithCamera`, `SelectPlayerAnimation`, `AdvanceActorAnimation` | five dependencies in `StepSimulation` |
| `ApplyPlayerInput` | `SetPlayerCrouch`, `SetPlayerHorizontalVelocity`, `TurnPlayer`, `ApplyPlayerJump` | |
| `ApplyPlayerJump` | `StartPlayerJump`, `CutPlayerJump` | |
| `MoveActors` | `Player`, `DummyTestNPC`, `MoveBody` | |
| `MoveBody` | `ApplyGravity`, `MoveWithTileCollision` | |
| `RunDueSteps` (Web) | `AccumulateFixedSteps`, `StepSimulation` | made room in `RunFrame` for level warping |
| `DrawFrame` (Web) | `DrawWorld`, `DrawToWindow` | five dependencies |
| `DrawWorld` (Web) | `DrawLevel`, `DrawActors`, `Camera`, `VirtualScreen` | five dependencies |
| `DrawLevel` (Web) | `DrawTiles`, `DrawBeacon` | five dependencies in `DrawWorld` |
| `DrawActors` (Web) | `DummyTestNPC`, `DrawPlayerSprite`, `DrawHitboxView` | |
| `StartLevel` | `SpawnActors`, `CenterCameraOnPlayer`, `TraceBeaconLight` | five dependencies in `LoadLevel` |

The sequence stays visible in `Execute`, which matters wherever order is behavior (the jump apex depends on gravity running before movement; the camera must follow after the player moves).

### Option 2: inject a collection of a common interface
`IEnumerable<T>` resolves every registration of `T`, in registration order. Use it only when the implementations are interchangeable or order-insensitive. If order matters, a collection hides it in the composition root, where a reordered `AddSingleton` line silently changes behavior — prefer option 1. No Beacon class uses a collection yet.

## Testing composing Commands
Build them from real sub-commands over hand-built Models (see `MoveBodyTests`, `ApplyPlayerInputTests`) and assert on the combined effect. Whole-pipeline behavior through the container is covered by `StepSimulationTests`; registrations are covered by `BeaconWebRegistrationTests` (above).
