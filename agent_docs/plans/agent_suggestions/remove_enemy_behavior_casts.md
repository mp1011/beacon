---
status: Ready for Review
---

# Remove the enemy behavior casts

## Goal
Enemy behaviors and behavior-building commands no longer downcast `IEnemy`, so `agent_docs/cast_exceptions.json` loses its enemy entries and the BEA003 rule (see `03_coding_guidelines.md`, "No Runtime Casts") holds for all enemy code.

## Context
- Found while adding BEA003 (`agent_docs/plans/december_2026/object_casting_rule/plan.md`). Every existing violation in `src/` was allow-listed rather than refactored.
- Casts to `JawBat` / `Orc` (tuning values such as `BumpBounce`, `BitingSpeed`, `RecoverHeight`, `BiteRange`, `AttackDistance`): `BumpBehavior`, `JawBatBiteBehavior`, `RecoverBehavior`, `CanJawBatBite`, `BuildOrcBehavior.ShouldChase`.
- Casts to `ITargetSeeker`: `FlyingChaseBehavior`, `HoverBehavior`, `RecoverBehavior`, `BuildJawBatBehavior.Recovered`.
- Related: the `enemy_generalization` plans move enemy tuning into stats files, which may give these values a common home.

## Requirements
1. No entry for `Beacon.Core.Behaviors.*` or `Beacon.Core.Commands.Behavior.*` remains in `agent_docs/cast_exceptions.json`.
2. `dotnet build Beacon.slnx` passes.

## Implementation Plan
Options, per the coding guideline: move the needed members onto an interface the behavior already receives (e.g. a stats object on `IEnemy`), or make the state type-aware (`IBehaviorState<TEnemy>` built per enemy) so a JawBat behavior receives a `JawBat`/`ITargetSeeker` at compile time.

## Testing Plan
Existing behavior tests keep passing; the build (BEA003) is the check that the casts are gone.

## Verification Plan
`dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass with the entries removed.
