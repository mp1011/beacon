---
status: Done
---

# GOAL
Polish the control of the user to improve gameplay feel.

The task will require rounds of feedback from the developer in order to specify exactly how the player's motion should be.

# Specifics
1. Add acceleration to motion and to stopping.
2. Jump height depends on how long jump button is pressed.
3. Accept a jump command even if the player presses it too early (before they hit the ground) or too late (a few frames after they walk off an edge).

# Research
- Velocity is integer subpixels per 60 Hz step (255 = 1 px). Walking sets it outright (`SetPlayerHorizontalVelocity`).
- Only the player's control changes. The NPC keeps instant walking and fixed-height jumps.
- A velocity under half a pixel does not change the pixel, so a player accelerating into a wall would not be stopped until a later step. The velocity would alternate between 0 and 48, flickering Walk/Idle. `MoveWithTileCollision` therefore needs to detect a body resting against a wall, as it already does for floors.
- `ReadKeyboardInput` calls raylib directly, so the held-key mapping moves into a Command that takes the key queries, to be testable.

# Implementation Plan
First-pass values, all constants on `Player`, to be tuned from feedback (steps are 1/60 s):

| Constant | Value | Effect |
|---|---|---|
| `Acceleration` | 48 | full speed in 8 steps |
| `Deceleration` | 64 | stops, or begins a turn, in 6 steps |
| `ReleasedJumpSpeed` | 768 | a tapped jump rises about 17 px (full: 68 px) |
| `CoyoteSteps` | 6 | jump still accepted this long after leaving ground |
| `JumpBufferSteps` | 6 | early press remembered this long before landing |

- Same acceleration on the ground and in the air.
- Releasing jump while rising faster than `ReleasedJumpSpeed` caps the speed to it (`CutPlayerJump`).
- `LaunchJump` is split out of `StartJump` so a coyote jump can launch an airborne player.
- Spawning clears the jump timers.
- Facing follows the held direction at once, even while still sliding the other way.

# Testing Plan
Observables are Model state after running Commands: player velocity, position and grounded flag after `StepSimulation` steps; `InputState` after the key-reading Command.
- Velocity ramps up, ramps down, and passes through zero on reversal.
- A held jump peaks at `JumpHeight`; a tapped one peaks much lower but still clears a one-tile step.
- A press within the buffer window before landing jumps on landing; an older one does not.
- A press within the coyote window after leaving a ledge jumps; a later one does not; one press never jumps twice.
- Pushing into a wall holds velocity at zero on every step; a four-tile step is climbable.
- Space held and pressed reach `InputState`.

# Feedback, round 1
1. Longer jump wanted, to try the feel: `JumpHeight` 52 -> 68. Control otherwise seems OK.
2. The sprite flips immediately, even though the velocity takes a few steps to follow.
3. Walk animation while sliding to a stop: keep.
4. A buffered jump released before landing gives the short hop: leave as is for now.
5. Tap jump height: good for now.

# Verification Plan
`dotnet test Beacon.slnx` and `scripts/work_dot_bat/run-checks.sh` pass. Game feel needs the developer to play it (publish, then serve).
