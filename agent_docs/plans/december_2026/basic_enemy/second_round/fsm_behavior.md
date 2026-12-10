---
status: Ready for Review
---

# GOAL
Replace the Orc's behavior with a Finite State Machine implementation.

# Context
- design guidelines: agent_docs\documentation\design_documents\monster_behavior\readme.md

# Research
- Behavior today is `DriveOrc` (+ `ApplyOrcKnockback`, `SelectOrcAnimation`), using the playing animation as an implicit state. `HitOrcWithPlayerAttack` sets the hurt animation and kickback from outside.
- The design guidelines define `BehaviorState` (enter/update/exit), `EnemyBehaviorState` (behavior, stamina cost, transitions) and transitions (next state, condition, priority).
- The stamina mechanic (spending, recovery, tile limits) is not implemented anywhere.

# Decisions
- Behavior is unchanged: idle, chase, swing with cooldown, hurt with kickback.
- The stamina *gate* is modelled; all costs are 0 and nothing spends or recovers it.
- Being hit is recorded on the enemy; the Hurt state (not the hit command) starts the animation and kickback. A hit during Hurt is a self-transition.
- Priority: Hurt, then Attack, then Chase, then Idle. At most one transition per step; no update on the step a state is entered.

# Context
- `src/Beacon.Core/Commands/Movement/{DriveOrc,ApplyOrcKnockback,MoveActors}.cs`
- `src/Beacon.Core/Commands/Animation/{HitOrcWithPlayerAttack,HurtPlayerWithOrcAttack,SelectOrcAnimation}.cs`

# Implementation Plan
1. `IBehaviorState`, `IEnemy` (Interfaces/Behavior); `EnemyBehaviorState`, `BehaviorTransition` (Models/Behavior).
2. Generic states in `Behaviors/`: Idle, Chase, MeleeAttack, Knockback.
3. `RunBehavior` (the loop), `BuildOrcBehavior` (the graph), `RunOrcBehavior`, `SensePlayer` (Commands/Behavior).
4. Remove `DriveOrc`, `ApplyOrcKnockback`, `SelectOrcAnimation`.

# Testing Plan
- `RunBehavior` with recording states: enter/update/exit order, highest priority wins, condition and stamina gates, self-transition.
- The `DriveOrc` behavior tests, ported to `RunOrcBehavior`, plus hurt-state cases: observable is the orc's position, facing, animation.
- Existing whole-step hit/hurt tests must still pass.

## Review Notes
- `dotnet test Beacon.slnx` and `run-checks.sh --skip-tests` pass.
- Not checked in the browser: only the user starts the dev server. No heavy test suite is configured.
- `OrcAnimations` is now `EnemyAnimations`.
- After the new files are tracked, run `scripts/work_dot_bat/update-project-structure.sh` and summarize them.
