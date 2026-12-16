---
status: Done
subtask_of: plans/december_2026/enemy_generalization/enemy_generalization.md
---

# Many JawBats per level

## Goal
A level designer can put the JawBat marker in a level more than once (`J` in ASCII levels, colour `0x008080` in bitmap levels), and each one spawns its own JawBat. Each JawBat drifts around its own home, chases, bites, bumps, recovers, rests and dies on its own. JawBats and orcs share one enemy roster, so with the hitbox view on, every enemy shows its boxes and `stamina/limit` label.

## Context
- Parent: `enemy_generalization.md`. Depends on `01_many_orcs_per_level.md`, which introduces the enemy roster, per-type templates and the per-swing "enemies already hit" set.
- This subtask absorbs the JawBat half of the sibling plan `enemy_stamina_show.md` (stamina labels for every enemy).
- `JawBat` is a DI singleton injected into: `SpawnActors` (`SettleHere` sets its home), `ResetActors`, `RunJawBatBehavior` / `BuildJawBatBehavior`, `FlapJawBat`, `CanJawBatBite`, `IsJawBatBiteOver`, `JawBatBiteBehavior`, `BumpBehavior` / `RecoverBehavior` / `RestBehavior` (check which read the singleton and which receive the enemy), `StompJawBat`, `HitJawBatWithPlayerAttack`, `HurtPlayerWithJawBatBite`, `AdvanceJawBatAnimation`, `FitJawBatBoxToSprite`, `MoveActors`, `ListActorsBackToFront`, `UpdateView`, and in Web: `LoadJawBatStats`, `LoadJawBatSprite`, `DrawJawBatSprite`, `DrawActors`, `ListHitboxViewBoxes`, `LoadSpriteTextures`.
- `Player.AttackHitJawBatRegistered` exists so that one swing can hit both enemies. Subtask 01's per-swing set replaces it.
- JawBats pass through other actors (`CollidesWithActors => false`) and are moved with `MoveBody`, not the overlap resolver.
- `TileMap.JawBatSpawn` and both level parsers' single-`J` rule change the same way the orc's did in subtask 01.
- Tests must not pin values from content JSON (see `JawBatTuning.cs`, `TestJawBatBehaviors.cs`).

## Requirements
1. ASCII and bitmap levels accept any number of JawBat markers; each spawns one JawBat on its tile with that tile as its home. A level with none spawns no JawBat.
2. Every JawBat has its own state machine, flap timing (`HasFlapped`), target, home, stamina, health and animation.
3. JawBats live in the same roster as orcs. Behavior, movement, stomp, both attack directions, animation, draw order, drawing, hitbox boxes and stamina labels all treat every roster enemy alike, whatever its kind.
4. `Player.AttackHitJawBatRegistered` is removed. One swing hits each enemy of any kind at most once.
5. `JawBat` is no longer registered as a DI singleton.
6. `agent_docs/deep_dives/enemy_behavior.md` reflects the shared roster.

## Implementation Plan
- Extend subtask 01's roster and template approach to the JawBat kind.
- Where a command still exists in an Orc and a JawBat version only to name the singleton (hit, hurt, stomp, animate, draw, fit box), let the roster loop dispatch on kind. Folding pairs into one command is welcome, but not required here; subtask 03 finishes the per-kind dispatch.

## Testing Plan
- Level parsing: an ASCII map with two `J` yields two JawBat spawn tiles. The same applies to a bitmap with two `0x008080` pixels.
- Spawning: each spawned JawBat's home equals its own spawn tile.
- Independence: with two JawBats, biting or bumping one doesn't change the other's state. Killing one leaves the other flying.
- Mixed swing: one swing overlapping an orc and a JawBat damages each once over several steps.
- Draw order: with a dead JawBat and a living orc, `ListActorsBackToFront` returns the living orc, the player, then the dead JawBat.
- Hitbox view: `ListHitboxViewLabels` returns one label per roster enemy (orcs and JawBats).
- Reset: restarting restores every JawBat to its spawn and home with full health.

## Verification Plan
- `dotnet build Beacon.slnx` and `dotnet test Beacon.slnx` pass.
- `scripts/work_dot_bat/run-checks.sh --skip-tests` passes.
- Manual (user): add a second `J` to `level01.txt`, publish and serve. Two JawBats hover around their own homes and attack independently, and the hitbox view labels every enemy.
