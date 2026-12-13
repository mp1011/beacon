# Enemy behavior

Enemies are finite state machines, following `documentation/design_documents/monster_behavior/readme.md`.

## The parts

| Part | Where | Role |
|---|---|---|
| `IBehaviorState` | `Interfaces/Behavior` | enter / update / exit; stateless, works on any `IEnemy` |
| `IEnemy` | `Interfaces/Behavior` | the enemy's state: current node, sprite, timers, pending hit |
| `EnemyBehaviorState`, `BehaviorTransition` | `Models/Behavior` | the graph: behavior, stamina cost; next state, condition, priority |
| Idle, Chase, MeleeAttack, Knockback, Cooldown, Death | `Behaviors/` | the implementations |
| `RunBehavior` | `Commands/Behavior` | one step of any machine |
| `BuildOrcBehavior`, `RunOrcBehavior` | `Commands/Behavior` | the orc's graph and its step, run by `MoveActors` before the physics |

## One step

`RunBehavior` updates the current state, then takes the highest-priority transition whose condition is true and whose state the enemy has the stamina for.

- At most one transition per step. A state is entered, not updated, on its first step; Idle and Chase therefore call their own update from `OnStateEnter`, and keep an animation that is already playing.
- A transition from a state to itself exits and re-enters it. This is how a hit during Hurt restarts Hurt.
- Events from outside the machine are recorded on the enemy and picked up by a transition. A painful hit (weak spot, or a `PainChance` roll) sets `PendingKnockbackDirection`; Knockback clears it on entry. `HurtPlayerWithOrcAttack` also checks it, so a swing hit on the same step does not land.

## The orc's graph

Priority: Dead > Hurt > Attack > Chase > Idle. Every state can go to Hurt, and to Dead (no health left), which nothing leaves. Idle and Chase swap with each other and go to Attack. Hurt (once the animation and kickback end) goes to Chase or Idle.

Attack (once the swing ends) goes to cooling Chase or cooling Idle: the same behaviors wrapped in `CooldownBehavior`, which counts the cooldown down. They swap with each other, and lead to Attack, Chase or Idle only once it has run out. Hurt lasts longer than the cooldown, so none carries past it. Timers belong to the states that use them, not to `RunBehavior`.

## Adding to it

- A new state: implement `IBehaviorState`, register it, and add its node and transitions where the enemy's graph is built. Keep anything it remembers on the enemy.
- A new enemy: implement `IEnemy`, write its `Build…Behavior` and `Run…Behavior`.
- An enemy's sheet uses the names in `EnemyAnimations`. A missing attack animation means it never attacks; a missing hurt animation ends Hurt with the kickback; `dead` plays once and stays on its last frame.

## Stamina

Design: `documentation/design_documents/monster_difficulty_scaling/stamina_mechanic.md`. Plan and interview decisions: `plans/december_2026/enemy_stamina_system/plan.md`.

- **Gate and spend:** a node names the action it costs (`EnemyBehaviorState.StaminaAction`, one of `EnemyActions`); the amount is the enemy's own (`IEnemy.StaminaCosts`, looked up by `StaminaCostOf`; an unlisted action is free). A transition is open only if the enemy has that much. `RunBehavior` deducts it once, when it enters the state, including the initial state. The orc's Attack node is `EnemyActions.Attack`; its other states cost nothing.
- **Tuning data:** an enemy's maximum, recovery rate and costs come from its stamina JSON, e.g. `src/Content/orc.stamina.json` (embedded, loaded by `LoadOrcStamina` at startup through `ParseEnemyStamina`): `{ "maxStamina": 100, "recoveryPerSecond": 20, "costs": { "attack": 40 } }`. Negative numbers and unknown action names are rejected. Until it is loaded the orc has no stamina and every action is free. A new costed action needs a name in `EnemyActions`.
- **True limit:** each step, before the state machine, `RegulateEnemyStamina` sets `StaminaLimit = min(MaxStamina, tile limit)` for the tile under the box's centre. Stamina above it is lost at once.
- **Tile limit:** `FindStaminaLimit` uses stepped bands by the tile's light distance (`MeasureLightDistance`, the same rule that shades tiles: traced path for empty tiles, +∞ unreached, straight line for solid ones). The bands live in `src/Content/stamina_bands.json` (embedded in the web build, loaded by `LoadStaminaBands` at startup): `{ "bands": [ { "upToDistance": <tiles>, "limit": <n> }, ..., { "limit": <n> } ] }`. Bounds must ascend, and only the last band may leave out `upToDistance`. Beyond every bound the last band applies; with no bands nothing is limited. **The limit grows with distance**, so enemies are weaker near a Beacon (this reverses the plan's original wording; the user confirmed it).
- **Recovery:** a flat `StaminaRecoveryPerSecond` per enemy (from its JSON), carried between steps in `StaminaRecoveryProgress` (1/60ths of a point), so any integer rate is exact over a second. Nothing is banked while at the limit. Per-tile Stamina Recovery is not implemented yet.
- **Spawn:** `SpawnActors` refills the orc to its native maximum.
- **Hitbox view:** `ListHitboxViewLabels` puts `current/limit` above the orc's box while the view is on, and `DrawHitboxView` draws it in raylib's default font.
