---
status: Ready for Review
subtask_of: plans/december_2026/jawbat_enemy/plan.md
---

# JawBat flight and Idle

## Goal
The JawBat flies. Each flap boosts it upward, and its flapping speeds up or slows down to hold a target height. While idle it hovers near where it spawned, drifting slowly back and forth.

## Context
- Parent: `plans/december_2026/jawbat_enemy/plan.md` ("Internal Properties", "Flying Mechanic", state 1 Idle). Depends on subtask 02.
- **Target points must not be tied to the JawBat.** Other enemies will use them. Put `HomePosition` and `TargetPosition` behind a small interface or model (for example `ITargetSeeker` with a `PixelPoint` home and target) that any enemy could implement, and keep steering commands working on that interface. Pathfinding is out of scope.
- `HomePosition` is set once, when the bat is placed by `SpawnActors` (and by reset).
- Flying keeps gravity. Whenever the `flying` animation shows frame 3 (index 2), the bat gets one upward boost. That is once per entry into the frame, not every step on it.
- Height control: the bat changes its `flying` frame duration, so it flaps faster when below `TargetPosition.Y` and slower when above, clamped to a minimum and maximum. See `ActorSprite.FrameDuration` / `AdvanceActorAnimation` and `plans/december_2026/configurable_frame_duration`. Choose the boost strength, minimum and maximum durations so that with the slowest flap it sinks and with the fastest it climbs. Document the numbers.
- The bat's behavior uses the existing state machine (`agent_docs/deep_dives/enemy_behavior.md`). Write `BuildJawBatBehavior` / `RunJawBatBehavior` like the orc's. Only Idle is needed here. Later subtasks add states.

## Research
- The bat spawns 2-3 tiles above the floor in the text levels, so home is simply its spawn position. About 32 px of air below it limits how far it may bob.
- `RunBehavior` runs on `IEnemy`, so `JawBat` implements it, with inert values (no sight, no costs) for what later subtasks own.
- A boost added to the velocity, with control on height only, oscillates without damping. Setting the upward speed instead makes each flap independent, and the height settles.
- The animation advances after the physics (`UpdateView`), so the flight command sees the frame reached on the step before.

## Requirements
1. A reusable target-point abstraction with `HomePosition` and `TargetPosition`. The JawBat implements it.
2. `HomePosition` is set at spawn and reset.
3. The boost is applied once each time `flying` enters frame 3.
4. The flap rate is adjusted each step towards holding `TargetPosition.Y`, within a min/max frame duration.
5. Idle sets `TargetPosition` around `HomePosition` and moves the bat slowly left and right within a small range of it, facing its direction of travel.
6. With no other input the bat hovers stably near home and does not drift away or fall to the floor.
7. Update `enemy_behavior.md` with the target points and the flight mechanic.

## Implementation Plan
Add a flight command run each step before physics: check for a frame-3 entry and apply the boost, then set the frame duration from the height error. Add an Idle behavior for the bat (or reuse `IdleBehavior` if it fits) that drifts around home. Keep the tuning numbers as constants on `JawBat` for now. The centralized stats plan will move them.

## Testing Plan
- Stepping the `flying` animation into frame 3 applies exactly one upward boost; staying on frame 3 for more steps applies no more.
- A bat below its target gets a shorter frame duration than one above it; both are clamped to the min/max.
- Simulation: a bat placed at home with no player nearby, stepped for ~10 seconds, stays within a small vertical band of `HomePosition.Y` and a small horizontal range of `HomePosition.X`, and never touches the floor.
- A bat started well below its target climbs towards it; one started well above sinks towards it.

## Verification Plan
- `scripts/work_dot_bat/run-checks.sh --skip-tests` and `dotnet test Beacon.slnx` pass.
- Manual: in each level the JawBat rises from its spawn, hovers there flapping, and drifts slowly back and forth.
