---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat Chase

## Goal
When the player comes within sensing distance, the JawBat flies after them, staying above and to their side, and returns to idling near home when they leave.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` (state 2 Chase). Depends on subtask 03 (flight, target points, Idle).
- Target, recomputed every step: take the player's position, move Y up by a fixed amount, and move X towards the bat's side of the player by at most a fixed number of pixels. For example, the bat 40 px right of the player with a 24 px cap gives a target 24 px right of the player; 10 px right gives 10 px right.
- Horizontal motion steers towards `TargetPosition.X`. Vertical motion is the flap control from subtask 03. No pathfinding: it may get stuck behind walls.
- The orc's sensing uses `SightRangeX`/`SightRangeY` on `IEnemy`. Use the same mechanism with the bat's own ranges. Leaving range returns to Idle, and `TargetPosition` goes back to `HomePosition`.

## Requirements
1. Idle → Chase when the player is within the bat's sensing range. Chase → Idle when they leave it.
2. In Chase, `TargetPosition` is recomputed every step by the rule above. The height offset and X cap are named constants.
3. The bat steers horizontally towards the target, faces the player, and holds the target height by flapping.
4. Back in Idle it returns towards `HomePosition`.

## Implementation Plan
Add the Chase node and transitions to `BuildJawBatBehavior`. Put the target computation in a small command working on the reusable target-point abstraction, so other enemies can use it.

## Testing Plan
- The target command: with the player at P and the bat far to the right, the target is P + (cap, −height). With the bat slightly right (less than the cap), the target X is the bat's own offset. This is mirrored on the left.
- State machine: the player out of range keeps Idle; the player moved into range switches to Chase; moved out again switches back to Idle.
- Simulation: with the player standing still in range, after ~3 seconds the bat is within a few pixels of the computed target.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: walk near the bat. It follows the player, hovering above and to the side. Walk away and it drifts back home.

## Research
- `RunJawBatBehavior` runs the state machine, then `FlapJawBat`; flapping already holds any `TargetPosition.Y`, so Chase only has to set the target.
- `SensePlayer` compares box centres sideways and box bottoms vertically. The bat hovers well above the player, so its vertical range must be comfortably larger than the chase height.
- Player `Position` is between the feet; the bat's is its body centre. The height offset is measured from the player's feet.
- The only bat speed was `DriftSpeed` (15 px/s), far too slow to follow a player (90 px/s), so chasing needs its own speed. Idle keeps the drift speed for the way home.
- `HoverBehavior` already brings the bat home from anywhere: its target is home height, one drift range to a side.

## Relevant Files
- `Commands/Behavior/BuildJawBatBehavior.cs`, `Interfaces/Behavior/ITargetSeeker.cs`, `Models/Actors/JawBat.cs`
- `tests/Beacon.Core.Tests/TestJawBatBehaviors.cs` (needs the player once the bat can sense)

## Design
- `ITargetSeeker` gains `ChaseHeight`, `ChaseReach` (the X cap) and `ChaseSpeed`, so another enemy only has to supply numbers.
- `TargetBesidePlayer` (command) writes the target; `FlyingChaseBehavior` calls it each step, steers and faces the player.
- JawBat values: height 40 px, reach 24 px, chase speed 60 px/s, sight 7 tiles sideways and 5 up or down.

## Testing
- `TargetBesidePlayerTests`, `FlyingChaseBehaviorTests`, `RunJawBatBehaviorTests` (Idle/Chase transitions), `JawBatFlightTests` (settles at the chase target; returns home).
