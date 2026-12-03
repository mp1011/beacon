# PROJECT STRUCTURE

This is a practical map of the repository. Summaries are intentionally brief.

<!-- BEGIN GENERATED FILE LISTING - do not edit by hand; run scripts/work_dot_bat/update-project-structure.sh -->

- `src\`
  - `Beacon.Core\`
    - `Beacon.Core.csproj` - platform-free .NET 10 game library (no raylib reference)
    - `Commands\`
      - `Simulation\`
        - `AccumulateFixedSteps.cs` - banks real frame time and returns how many fixed steps are due (clamped)
        - `StepSimulation.cs` - advances the game by exactly one fixed step (input, physics, camera); entry point for per-step game logic
      - `Level\`
        - `FindSolidTiles.cs` - returns the solid tiles overlapping a rectangle in world pixels
        - `ParseLevelMap.cs` - loads an ASCII level into `TileMap`, including the spawn tile
        - `SpawnPlayer.cs` - places the player at rest on the spawn tile
      - `Movement\`
        - `ApplyGravity.cs` - accelerates an `IMovable` downward, up to the maximum fall speed
        - `MoveWithTileCollision.cs` - moves an `ICollidable` X then Y, stopping flush on solid tiles and setting grounded
        - `SetPlayerHorizontalVelocity.cs` - sets the player's horizontal velocity from held keys
        - `StartPlayerJump.cs` - consumes a jump press and launches the player if grounded
      - `View\`
        - `CenterCameraOnPlayer.cs` - jumps the camera to centre the player (used after spawning)
        - `FitViewToWindow.cs` - largest integer scale and letterbox offsets for a window size
        - `FollowPlayerWithCamera.cs` - one fixed step of smoothed camera motion that keeps the player in the deadzone
    - `Composition\`
      - `BeaconCoreRegistration.cs` - `AddBeaconCore()` registers Core Models and Commands as DI singletons
    - `Interfaces\`
      - `Spatial\`
        - `IBounded.cs` - positioned object with a width and height in pixels
        - `IMovable.cs` - positioned object with subpixels and a velocity, plus the `AddSubpixels` extension
        - `IPositioned.cs` - object with a 2D position in whole world pixels
        - `ICollidable.cs` - moving box that solid tiles stop, with a grounded flag
    - `Models\`
      - `Actors\`
        - `Player.cs` - player state: position, velocity, grounded, hitbox size, move speed and jump height
      - `Input\`
        - `InputState.cs` - held arrow keys and the pending jump press, written by the host
      - `Time\`
        - `FixedStepAccumulator.cs` - unsimulated real time, plus the step length and per-frame step cap
      - `Level\`
        - `TileCoordinate.cs` - integer address of a tile
        - `TileMap.cs` - sparse tile store, tile size and spawn tile
        - `TileType.cs` - empty or solid (enum, so slopes can be added)
      - `View\`
        - `Camera.cs` - whole-pixel view position, and view, deadzone and follow constants
        - `ViewPlacement.cs` - integer scale and window offset of the scaled view
  - `Beacon.Web\`
    - `Beacon.Web.csproj` - browser-wasm host project: Raylib-cs and native link settings
    - `Commands\`
      - `Input\`
        - `ReadKeyboardInput.cs` - copies raylib key state into `InputState`
      - `Loop\`
        - `RunFrame.cs` - one animation frame: read input, run due steps, draw
      - `Rendering\`
        - `DrawFrame.cs` - one frame of drawing: `DrawWorld`, then `DrawToWindow`
        - `CreateVirtualScreen.cs` - loads the point-filtered 320x180 render texture
    - `Program.cs` - host entry point: builds DI, opens the window, exports `Frame` and `Resize` to JS
    - `Properties\`
      - `AssemblyInfo.cs` - marks the web assembly as browser-only
    - `wwwroot\`
      - `index.html` - page holding the full-window game canvas and load status
      - `main.js` - boots the .NET runtime, reports the window size and drives `Frame` from `requestAnimationFrame`
    - `Levels\`
      - `level01.txt` - ASCII map of the first level, embedded in the web build
    - `Models\`
      - `Rendering\`
        - `VirtualScreen.cs` - holds the render texture the world is drawn to
<!-- END GENERATED FILE LISTING -->
