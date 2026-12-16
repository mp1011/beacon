---
status: Not Started
---

# Enemy kind interface

## Goal
Adding a new kind of enemy needs one C# kind implementation and its registration, with no edits to the roster loops, `DrawActors`, `UpdateView`, `ResolveAttacks` or `MoveActors`.

## Context
- Left over from `plans/december_2026/enemy_generalization/03_enemy_type_registry.md` requirement 5. The registry, typed spawns and per-type templates are done; the roster still has an `Orcs` and a `JawBats` list, and the per-kind command pairs (`RunOrcBehavior`/`RunJawBatBehavior`, `Hit…WithPlayerAttack`, `Stomp…`, `Advance…Animation`, `Draw…Sprite`, `DrawActors`' switch, hitbox view loops) are still called one by one.
- Introduce a per-kind abstraction (e.g. `IEnemyKind`) that owns the roster slice, behavior step, hit/stomp rules, animation and drawing hooks, and have the loops iterate registered kinds. `IEnemyTemplate.Spawn` already hides the kind's list from `SpawnActors`.

## Testing Plan
- A test kind registered inline is stepped, hit, drawn and animated without touching the loops; the existing hit, hurt and draw-order tests keep passing.
