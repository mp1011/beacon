# Dependency Injection

## Container
- Microsoft.Extensions.DependencyInjection. Everything is a singleton: there is one game.
- Composition roots: `BeaconCoreRegistration.AddBeaconCore` (Core Models and Commands), then `Program.Main` (Web Commands and Models). A Command missing from registration fails only when something resolves it — for Web, at startup in the browser.

## The four-dependency soft limit
A constructor with more than four parameters is hard to read and usually means the class does several jobs. Exceeding four is allowed when splitting would be artificial; document why.

### Option 1: group by phase into a composing Command (preferred)
Find the natural phases in what the class does and give each its own Command. Current examples:

| Composing Command | Dependencies | Replaces |
|---|---|---|
| `StepSimulation` | `ApplyPlayerInput`, `DriveDummyTestNPC`, `MoveActors`, `FollowPlayerWithCamera` | |
| `ApplyPlayerInput` | `SetPlayerHorizontalVelocity`, `StartPlayerJump` | |
| `MoveActors` | `Player`, `DummyTestNPC`, `MoveBody` | |
| `MoveBody` | `ApplyGravity`, `MoveWithTileCollision` | |
| `DrawFrame` (Web) | `DrawWorld`, `DrawToWindow` | five dependencies |
| `DrawWorld` (Web) | `DrawTiles`, `DrawActors`, `Camera`, `VirtualScreen` | five dependencies |

The sequence stays visible in `Execute`, which matters wherever order is behavior (the jump apex depends on gravity running before movement; the camera must follow after the player moves).

### Option 2: inject a collection of a common interface
`IEnumerable<T>` resolves every registration of `T`, in registration order. Use it only when the implementations are interchangeable or order-insensitive. If order matters, a collection hides it in the composition root, where a reordered `AddSingleton` line silently changes behavior — prefer option 1. No Beacon class uses a collection yet.

## Testing composing Commands
Build them from real sub-commands over hand-built Models (see `MoveBodyTests`, `ApplyPlayerInputTests`) and assert on the combined effect. Whole-pipeline behavior through the container is covered by `StepSimulationTests`.
