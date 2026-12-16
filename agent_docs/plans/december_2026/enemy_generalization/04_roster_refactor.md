---
status: Done
---

# GOAL
The latest code changes for enemy generalization need significant changes.

# Detail
1. Overuse of EnemyRoster
    - wherever possible, a class responsible for updating an enemy should update a single instance of that enemy, rather than looping through a collection from a roster
    - pass in an EnemyRoster only when we specifically need to operate on the GROUP at once
2. Centralize "AdvanceAnimations" rather than making a separate class for each enemy type
    - this IS a good place to use an Enemy Roster
    - all we need for this is an interface that exposes the actor's Sprite and we can update all animations in one loop
3. Centeralizes "RunBehavior", rather than the separate RunOrcBehavior and RunJawBat behavior
    - behavioral differences are 100% handled by their behavior states, so we only need a single entry point to update all enemy behavior
# Decisions (2026-12-15)
- The JawBat's wings belong to its flying states: Hover, FlyingChase and Recover flap, nothing outside the state machine does.
- Routed as a medium change (`small-enhancement-tdd`).

# Research
- Before: every per-enemy command took `EnemyRoster` and looped over one kind (`Hit…WithPlayerAttack`, `HurtPlayerWith…`, `Stomp…`, `Advance…Animation`, `Run…Behavior`).
- `RunJawBatBehavior` ran `FlapJawBat` after the state machine, and `FlapJawBat` gated itself on the Flying animation. Flying is an animation played by `HoverBehavior`, `FlyingChaseBehavior` and `RecoverBehavior`, not a state.
- `RunBehavior.Execute<TEnemy>` needs the enemy's concrete type and its kind's initial state; `roster.All` yields `IEnemy`. A single loop needs the enemy itself to dispatch, since casts are banned (BEA003).
- `HasFlapped` was reset by `FlapJawBat` on every non-Flying step. With the flap inside the flying states it is reset by the frame check: entering a flying state from a non-flying one restarts Flying at frame 0, which is not `FlapFrame`, and the entry step flaps.
- Order change: all enemies' behavior now runs before any enemy moves (it was orc behavior, orc movement, JawBat behavior, JawBat movement).
- Edge: a flying state now flaps in its update, before the transitions are taken. On a step where it leaves for a bite, bump, hurt or death while on the flap frame, the flap (and its stamina) happens first; the entered state then overrides the vertical speed, except Death.

# Implementation Plan
1. Per-instance: `HitOrcWithPlayerAttack`, `HitJawBatWithPlayerAttack`, `HurtPlayerWithOrcAttack`, `HurtPlayerWithJawBatBite`, `StompEnemy`, `StompJawBat` take the enemy in `Execute` and lose the roster. `ResolveAttacks` and `MoveActors` own the loops.
2. `IAnimated` (`ActorSprite Sprite`), extended by `IEnemy`. `AdvanceEnemyAnimations(EnemyRoster)` replaces `AdvanceOrcAnimation` and `AdvanceJawBatAnimation`.
3. `IEnemy<TSelf>.InitialState`, set on each template's prototype by `CreateEnemyTemplate` (which builds the kind's graph) and copied by `Create`. `IEnemy.StepBehavior(RunBehavior)` runs `RunBehavior` on itself. `RunEnemyBehavior(EnemyRoster, RunBehavior, RegulateEnemyStamina)` replaces `RunOrcBehavior` and `RunJawBatBehavior`.
4. `IFlyer : ITargetSeeker` holds the flap tuning; `FlapJawBat` becomes `FlapWings(IFlyer)` without the animation gate. Hover and FlyingChase (`IBehaviorState<IFlyer>`) and Recover call it on entry and update.

# Testing Plan
- `RunEnemyBehaviorTests`: every enemy of every kind enters its own initial state, with its stamina regulated; an enemy with no initial state throws.
- `AdvanceEnemyAnimationsTests`: an orc's and a JawBat's frames both advance.
- `CreateEnemyTemplateTests`: each kind's spawned enemies carry its graph's initial state.
- Hover, FlyingChase and Recover tests: entering and updating flap; Rest does not.
- Existing per-enemy tests call `Execute(enemy)`; the graph tests move to `BuildOrcBehaviorTests` / `BuildJawBatBehaviorTests`, run through `RunEnemyBehavior`.
