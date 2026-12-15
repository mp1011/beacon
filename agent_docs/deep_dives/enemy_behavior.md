# Enemy behavior

Enemies are finite state machines, following `documentation/design_documents/monster_behavior/readme.md`.

## The parts

| Part | Where | Role |
|---|---|---|
| `IBehaviorState<TEnemy>` | `Interfaces/Behavior` | enter / update / exit; stateless. Contravariant: an `IBehaviorState<IEnemy>` fits any enemy's machine, one that needs an enemy's own tuning names it (`<JawBat>`, `<ITargetSeeker>`), so no cast is needed |
| `IEnemy` | `Interfaces/Behavior` | the enemy's state: sprite, timers, pending hit |
| `IEnemy<TSelf>` | `Interfaces/Behavior` | an enemy that holds its current `EnemyBehaviorState<TSelf>` |
| `EnemyBehaviorState<TEnemy>`, `BehaviorTransition<TEnemy>` | `Models/Behavior` | the graph: behavior, stamina cost; next state, condition, priority |
| Idle, Chase, MeleeAttack, Knockback, Cooldown, Death, Hover, FlyingChase, JawBatBite, Bump, Recover | `Behaviors/` | the implementations |
| `RunBehavior` | `Commands/Behavior` | one step of any machine |
| `BuildOrcBehavior`, `RunOrcBehavior` | `Commands/Behavior` | the orc's graph and its step, run by `MoveActors` before the physics |
| `BuildJawBatBehavior`, `RunJawBatBehavior` | `Commands/Behavior` | the same for the JawBat; its step also flaps (`FlapJawBat`) |
| `ITargetSeeker` | `Interfaces/Behavior` | home and target points, for any enemy that steers to a point |

## One step

`RunBehavior` updates the current state, then takes the highest-priority transition whose condition is true and whose state the enemy has the stamina for.

- At most one transition per step. A state is entered, not updated, on its first step; Idle and Chase therefore call their own update from `OnStateEnter`, and keep an animation that is already playing.
- A transition from a state to itself exits and re-enters it. This is how a hit during Hurt restarts Hurt.
- Events from outside the machine are recorded on the enemy and picked up by a transition. A painful hit (weak spot, or a `PainChance` roll) sets `PendingKnockbackDirection`; Knockback clears it on entry. `HurtPlayerWithOrcAttack` also checks it, so a swing hit on the same step does not land.

The orc and the `JawBat` (`Models/Actors/JawBat.cs`) are hard-coded beside each other. The JawBat's machine has seven states, Hover, FlyingChase, JawBatBite, Bump, Recover, Hurt and Dead. It has no pain chance, kickback, cooldown or stamina, so those `IEnemy` members are inert (see `plans/december_2026/jawbat_enemy/plan.md`).

## The orc's graph

Priority: Dead > Hurt > Attack > Chase > Idle. Every state can go to Hurt, and to Dead (no health left), which nothing leaves. Idle and Chase swap with each other and go to Attack. Hurt (once the animation and kickback end) goes to Chase or Idle.

Attack (once the swing ends) goes to cooling Chase or cooling Idle: the same behaviors wrapped in `CooldownBehavior`, which counts the cooldown down. They swap with each other, and lead to Attack, Chase or Idle only once it has run out. Hurt lasts longer than the cooldown, so none carries past it. Timers belong to the states that use them, not to `RunBehavior`.

## The JawBat's graph

Priority: Dead > Hurt > the rest. Every state can go to Hurt, and to Dead (no health left), which nothing leaves.

Hover (its Idle) goes to FlyingChase while `SensePlayer` has the player in range, and back once they leave it. The range is `jawbat.stats.json`'s `aggroRangeX` (7 tiles) by `aggroRangeY` (5 tiles). The vertical distance is between box bottoms, and a chasing bat hovers well above the player, so keep the vertical range comfortably larger than the chase height or it drops the chase on arriving.

FlyingChase goes to JawBatBite while `CanJawBatBite` holds. A bite that `IsJawBatBiteOver` goes to Recover. Hover and FlyingChase go to Bump on touching the floor, and JawBatBite on touching any tile; Bump goes to Recover, and Recover to Hover (never straight back to the chase).

### The bite

- **Entry** (`CanJawBatBite`): the sheet has `attack`; the bat's position is within `biteRange` (`jawbat.stats.json`) of the middle of the player's box; it is above the player's head and the two boxes are clear of each other; and `CheckLineOfSight` finds no solid tile between them. The box test matters: a bite ends while the bat is still touching the player, and without it the next bite would start at once, on top of them.
- **Dive** (`JawBatBiteBehavior`): the vertical speed is set to `BiteHop` upward once, then only gravity acts; sideways it steers at the player at `BitingSpeed`. `attack` plays at `BiteFrameDuration` steps a frame and holds on `BiteHoldFrame`. No flapping, since `FlapJawBat` only works during `flying`.
- **Damage** (`HurtPlayerWithJawBatBite`, in `ResolveAttacks` after the orc's): as the orc's swing, with `JawBat.BiteDamage`.
- **End:** the bite landed, or its jaws are open and it is touching the player (who was still flashing), both `IsJawBatBiteOver`; or it hit a tile, which is a bump and wins on the same step.
- There is no cooldown or stamina cost.

`CheckLineOfSight` (`Commands/Level`) walks the tiles under the line between two pixels. It is unrelated to the Beacon's light tracing, which reflects and is bounded by range, and can be reused by other enemies.

### Bump and recover

- **What bumps it:** movement reports contact on `Collision` (`IsGrounded`, `HitWall`, `HitCeiling`), read on the next step. The floor bumps it in Hover, FlyingChase and the bite; walls and ceilings only in the bite. A brush while flying must not count: Hover turns round on a wall, and after recovering it drifts the same way again, so it would bump the same wall forever.
- **Bump** (`BumpBehavior`): plays `hurt` once, stops it sideways and sets the vertical speed to `BumpBounce` upward. It does no damage or flash itself. It ends with the animation (at once if the sheet has none). The Hurt node is a second node with this same behavior, so Hurt goes on to Recover too.
- **Recover** (`RecoverBehavior`): targets `RecoverHeight` above the ground straight below (`FindGroundBelow`; over a pit, the bottom of the map) and flaps up to it. No obstacle avoidance. It ends on reaching that height, at once if already above it, or on hitting a ceiling.
- **Spawn it in the air:** `PlaceOnTile` puts its box on the spawn tile's bottom edge, so a `J` directly on a floor makes its home the floor, and it bumps over and over (see `plans/agent_suggestions/jawbat_floor_spawn.md`).

### Hurt and dead

- **A sword hit** (`HitJawBatWithPlayerAttack`, in `ResolveAttacks`): as on the orc, but every hit hurts. It deducts `Player.DamageStrength`, starts the flash and sets `PendingKnockbackDirection` (only its being non-zero matters: the bounce is straight up). Entering Hurt clears it. A flashing bat cannot be hit; a hit after the flash restarts Hurt.
- **Once per swing:** the player remembers the two enemies separately (`AttackHitRegistered` for the orc, `AttackHitJawBatRegistered`), so one swing can hit both.
- **A stomp** (`StompJawBat`, in `MoveActors`): the orc's bounce, damage and flash, without Hurt. Nothing rests on a body that actors pass through, so it looks for the falling player's feet crossing the top of the box during the step, rather than standing on it as `StompEnemy` does.
- **Dead** (`DeathBehavior`, shared with the orc): plays `dead` once and stops moving sideways. It no longer flaps, since `FlapJawBat` only works during `flying`, so gravity drops it to the floor. It neither bites nor can be hit or stomped, until `ResetActors` brings it back.

## Adding to it

- A new state: implement `IBehaviorState<IEnemy>` (or `<YourEnemy>` if it reads that enemy's tuning), register it, and add its node and transitions where the enemy's graph is built. Keep anything it remembers on the enemy.
- A new enemy: implement `IEnemy<TSelf>` (which holds its `CurrentState`), write its `Build…Behavior` and `Run…Behavior`.
- An enemy's sheet uses the names in `EnemyAnimations`. A missing attack animation means it never attacks; a missing hurt animation ends Hurt with the kickback; `dead` plays once and stays on its last frame.

## Target points

`ITargetSeeker` holds `HomePosition` and `TargetPosition` (positions in world pixels) and a drift range. `SettleHere` makes the current position both; `SpawnActors` calls it each time it places the JawBat. States choose the target; steering only reads it: `WalkTowardsTarget` sets the sideways speed (`RushTowardsTarget` at the chase speed), and height is up to the enemy (the JawBat's wings). There is no pathfinding.

Hover (`HoverBehavior`) targets a point at home height, one drift range to a side, and swaps sides on arriving or when a tile stops it. It faces the way it goes. It is also how the bat gets home after a chase.

FlyingChase (`FlyingChaseBehavior`) re-aims every step with `TargetBesidePlayer`: `ChaseHeight` above the player's position (their feet), and on the seeker's own side of them by as far as it already is, up to `ChaseReach`. It faces the player, not the way it goes. Another flying enemy only has to supply those numbers and `ChaseSpeed`.

## Flight

`RunJawBatBehavior` runs the state machine, then `FlapJawBat`, both before the physics. Gravity always applies. `FlapJawBat` does nothing unless `flying` is playing.

- **Boost:** once each time the animation reaches frame index 2 (`JawBat.FlapFrame`), the vertical speed is *set* to `FlapBoost` upward. Setting, not adding, makes each flap independent of the last, so the height settles instead of oscillating. `HasFlapped` keeps it to once per showing of the frame.
- **Height control:** every step it sets `ActorSprite.FrameDurationOverride` to `HoverFlapDuration - (pixels below the target) / PixelsPerFlapStep`, clamped to the minimum and maximum. Starting another animation (`Play`) or a reset clears the override.

| Constant on `JawBat` | Value | Meaning |
|---|---|---|
| `FlapBoost` | 544 subpixels per step | about 128 px per second upward; a flap rises about 9 px |
| `MinFlapDuration` | 2 steps a frame | climbs about 60 px per second |
| `HoverFlapDuration` | 4 steps a frame | holds height |
| `MaxFlapDuration` | 6 steps a frame | sinks about 60 px per second |
| `PixelsPerFlapStep` | 4 px | height error per step of frame duration |
| `DriftSpeed` | 64 subpixels per step | 15 px per second sideways |
| `DriftRange` | 24 px | to each side of home |
| `ChasingSpeed` | 256 subpixels per step | 60 px per second sideways, slower than the player |
| `HeightAbovePlayer` | 40 px | chase height over the player's feet |
| `OffsetBesidePlayer` | 24 px | the most it aims to the player's side |

With these it stays between 3 px above and 6 px below home once settled (9 px below on the first drop). The frame durations in `jaw_bat.pixels.json` have no effect while `flying`.

## Stamina

Design: `documentation/design_documents/monster_difficulty_scaling/stamina_mechanic.md`. Plan and interview decisions: `plans/december_2026/enemy_stamina_system/plan.md`.

- **Gate and spend:** a node names the action it costs (`EnemyBehaviorState.StaminaAction`, one of `EnemyActions`); the amount is the enemy's own (`IEnemy.StaminaCosts`, looked up by `StaminaCostOf`; an unlisted action is free). A transition is open only if the enemy has that much. `RunBehavior` deducts it once, when it enters the state, including the initial state. The orc's Attack node is `EnemyActions.Attack`; its other states cost nothing.
- **Tuning data:** an enemy's maximum, recovery rate and costs come from its stamina JSON, e.g. the `stamina` section of `src/Content/Config/orc.stats.json` (embedded, loaded by `LoadOrcStats` at startup through `ParseOrcStats` and `ParseEnemyStamina`): `{ "maxStamina": 100, "recoveryPerSecond": 20, "costs": { "attack": 40 } }`. Negative numbers and unknown action names are rejected. Until it is loaded the orc has no stamina and every action is free. A new costed action needs a name in `EnemyActions`.
- **Player tuning:** the player's move speed, jump height, acceleration, deceleration, released-jump cap, coyote and jump-buffer steps, and stomp bounce speed and damage are properties of `Player`, set from `src/Content/Config/player.stats.json` (embedded, loaded by `LoadPlayerStats` through `ParsePlayerStats`). The property initialisers only stand in until it loads; tests needing a constant in an attribute use `PlayerTuning`, never the JSON.
- **True limit:** each step, before the state machine, `RegulateEnemyStamina` sets `StaminaLimit = min(MaxStamina, tile limit)` for the tile under the box's centre. Stamina above it is lost at once.
- **Tile limit:** `FindStaminaLimit` uses stepped bands by the tile's light distance (`MeasureLightDistance`, the same rule that shades tiles: traced path for empty tiles, +∞ unreached, straight line for solid ones). The bands live in `src/Content/Config/stamina_bands.json` (embedded in the web build, loaded by `LoadStaminaBands` at startup): `{ "bands": [ { "upToDistance": <tiles>, "limit": <n> }, ..., { "limit": <n> } ] }`. Bounds must ascend, and only the last band may leave out `upToDistance`. Beyond every bound the last band applies; with no bands nothing is limited. **The limit grows with distance**, so enemies are weaker near a Beacon (this reverses the plan's original wording; the user confirmed it).
- **Knockback:** `KnockbackBehavior` (shared by every enemy) takes its kick from `KnockbackSettings`, read from `src/Content/Config/knockback.json` (`{ "speed": <subpixels per step>, "steps": <fixed steps> }`) by `LoadKnockbackSettings` at startup.
- **Recovery:** a flat `StaminaRecoveryPerSecond` per enemy (from its JSON), carried between steps in `StaminaRecoveryProgress` (1/60ths of a point), so any integer rate is exact over a second. Nothing is banked while at the limit. Per-tile Stamina Recovery is not implemented yet.
- **Spawn:** `SpawnActors` refills the orc to its native maximum.
- **Hitbox view:** `ListHitboxViewLabels` puts `current/limit` above the orc's box while the view is on, and `DrawHitboxView` draws it in raylib's default font.
