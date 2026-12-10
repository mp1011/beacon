# Enemy behavior

Enemies are finite state machines, following `documentation/design_documents/monster_behavior/readme.md`.

## The parts

| Part | Where | Role |
|---|---|---|
| `IBehaviorState` | `Interfaces/Behavior` | enter / update / exit; stateless, works on any `IEnemy` |
| `IEnemy` | `Interfaces/Behavior` | the enemy's state: current node, sprite, timers, pending hit |
| `EnemyBehaviorState`, `BehaviorTransition` | `Models/Behavior` | the graph: behavior, stamina cost; next state, condition, priority |
| Idle, Chase, MeleeAttack, Knockback, Cooldown | `Behaviors/` | the implementations |
| `RunBehavior` | `Commands/Behavior` | one step of any machine |
| `BuildOrcBehavior`, `RunOrcBehavior` | `Commands/Behavior` | the orc's graph and its step, run by `MoveActors` before the physics |

## One step

`RunBehavior` updates the current state, then takes the highest-priority transition whose condition is true and whose state the enemy has the stamina for.

- At most one transition per step. A state is entered, not updated, on its first step; Idle and Chase therefore call their own update from `OnStateEnter`, and keep an animation that is already playing.
- A transition from a state to itself exits and re-enters it. This is how a hit during Hurt restarts Hurt.
- Events from outside the machine are recorded on the enemy and picked up by a transition. A hit sets `PendingKnockbackDirection`; Knockback clears it on entry. `HurtPlayerWithOrcAttack` also checks it, so a swing hit on the same step does not land.

## The orc's graph

Priority: Hurt > Attack > Chase > Idle. Every state can go to Hurt. Idle and Chase swap with each other and go to Attack. Hurt (once the animation and kickback end) goes to Chase or Idle.

Attack (once the swing ends) goes to cooling Chase or cooling Idle: the same behaviors wrapped in `CooldownBehavior`, which counts the cooldown down. They swap with each other, and lead to Attack, Chase or Idle only once it has run out. Hurt lasts longer than the cooldown, so none carries past it. Timers belong to the states that use them, not to `RunBehavior`.

## Adding to it

- A new state: implement `IBehaviorState`, register it, and add its node and transitions where the enemy's graph is built. Keep anything it remembers on the enemy.
- A new enemy: implement `IEnemy`, write its `Build…Behavior` and `Run…Behavior`.
- An enemy's sheet uses the names in `EnemyAnimations`. A missing attack animation means it never attacks; a missing hurt animation ends Hurt with the kickback.

## Stamina

Only the gate exists: a state's `StaminaCost` against `IEnemy.Stamina`. Every cost is 0, and nothing spends or restores stamina.
