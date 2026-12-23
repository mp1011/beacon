# Enemy behavior

Enemies are finite state machines, following `documentation/design_documents/monster_behavior/readme.md`.

## The parts

| Part | Where | Role |
|---|---|---|
| `IBehaviorState<TEnemy>` | `Interfaces/Behavior` | enter / update / exit; stateless. Contravariant: an `IBehaviorState<IEnemy>` fits any enemy's machine, one that needs an enemy's own tuning names it (`<JawBat>`, `<ITargetSeeker>`), so no cast is needed |
| `IEnemy` | `Interfaces/Behavior` | the enemy's state: sprite (`IAnimated`), timers, pending hit; `StepBehavior` steps its own machine |
| `IEnemy<TSelf>` | `Interfaces/Behavior` | an enemy that holds its current and initial `EnemyBehaviorState<TSelf>` |
| `EnemyBehaviorState<TEnemy>`, `BehaviorTransition<TEnemy>` | `Models/Behavior` | the graph: behavior, stamina cost; next state, condition, priority |
| Idle, Chase, MeleeAttack, ScittertoothBite, Knockback, Cooldown, Death, Hover, FlyingChase, JawBatBite, Bump, Recover, Rest | `Behaviors/` | the implementations |
| `RunBehavior` | `Commands/Behavior` | one step of any machine |
| `RunEnemyBehavior` | `Commands/Behavior` | every enemy's step, whatever its kind: `ApplyDarkLevelToEnemy` (kill radius, scaling, stamina), `IEnemy.StepBehavior`, then `RepelEnemyFromBeacon`; run by `MoveActors` before the physics |
| `BuildOrcBehavior`, `BuildJawBatBehavior` | `Commands/Behavior` | each kind's graph, built by `CreateEnemyTemplate` and handed to every enemy of the type as its `InitialState` |
| `ITargetSeeker` | `Interfaces/Behavior` | home and target points, for any enemy that steers to a point |
| `IFlyer` | `Interfaces/Behavior` | an `ITargetSeeker` with wings: the flap tuning that `FlapWings` reads |

## One step

`RunBehavior` updates the current state, then takes the highest-priority transition whose condition is true and whose state the enemy has the stamina for.

- At most one transition per step. A state is entered, not updated, on its first step; Idle and Chase therefore call their own update from `OnStateEnter`, and keep an animation that is already playing.
- A transition from a state to itself exits and re-enters it. This is how a hit during Hurt restarts Hurt.
- Events from outside the machine are recorded on the enemy and picked up by a transition. A painful hit (weak spot, or a `PainChance` roll) sets `PendingKnockbackDirection`; Knockback clears it on entry. `HurtPlayerWithOrcAttack` also checks it, so a swing hit on the same step does not land.

The orc and the `JawBat` (`Models/Actors/JawBat.cs`) are hard-coded beside each other. The JawBat's machine has eight states, Hover, FlyingChase, JawBatBite, Bump, Recover, Rest, Hurt and Dead. It has no pain chance, kickback or cooldown, so those `IEnemy` members are inert (see `plans/december_2026/jawbat_enemy/plan.md`).

## The roster

A level holds any number of enemies of any number of types. **Kinds** stay in code (`EnemyKinds`: `orc`, `jawbat` and `scittertooth`, each a C# class plus its behavior graph); **types** are content. `src/Content/Config/enemies.json` (embedded) lists them: `{ "types": [ { "name", "kind", "stats", "sheet", "image", "marker", "colour" } ] }`, the colour as six hex digits (RRGGBB). `ParseEnemyTypes` fills `EnemyTypeRegistry` and rejects an unknown kind, a repeated name, and a marker or colour already taken by another type or reserved (`# . P B b`; the wall, empty, player and Beacon colours), naming the entry.

At startup `LoadEnemyTypes` (Web) reads the registry, then for each type builds an `IEnemyTemplate` through `CreateEnemyTemplate` (the kind's template with the type's stats parsed and its sheet) into `EnemyTemplates`. The level parsers look markers up in the registry and store typed `EnemySpawn`s (`TileMap.EnemySpawns`; an unknown character still throws the same `FormatException`). `SpawnActors` rebuilds `EnemyRoster` (`Orcs`, `JawBats`, `Scittertooths`, and `All` for every kind): for each spawn it asks the type's template to `Spawn` (create, place, stamina, and for the JawBat its home). Two types of one kind (e.g. `orc` and a tougher `brute`) coexist, each from its own stats. The sheets are shared and each texture is loaded once (`LoadSpriteTextures` goes over every template's sheets). Neither `Orc` nor `JawBat` is a DI service.

**In the world**, the spawns come from the region files (placed in the World Map Editor), and `ParseWorld` refuses a type the registry lacks, naming the file. The roster holds only the enemies in play; those standing in regions that are not loaded wait, unchanged, in `EnemiesSetAside` (see "Streaming the world" in `tile_regions.md`). A dead one waits dead, and the respawn rule applies once it is back. `SpawnActors` empties both.

**One enemy, or the group.** A command that acts on an enemy takes that one enemy in `Execute` (`StompEnemy`, `StompJawBat`, `HitOrcWithPlayerAttack`, `HitJawBatWithPlayerAttack`, `HurtPlayerWithOrcAttack`, `HurtPlayerWithJawBatBite`). Only a command that works on the group takes `EnemyRoster`: the step's orchestrators that loop over it (`MoveActors`, `ResolveAttacks`), the kind-blind steps (`RunEnemyBehavior` and `AdvanceEnemyAnimations`, over `roster.All`), and spawning, reset, draw order and the hitbox view. Each type's behavior graph is built once by `CreateEnemyTemplate` and shared by its enemies, since the state lives on each enemy. An enemy dispatches its own step (`StepBehavior` runs `RunBehavior` on itself from its `InitialState`), so one loop steps every kind without a cast. An enemy with no `InitialState` throws when stepped. Orcs are separated from the player (`MoveBodiesWithoutOverlap`) but pass through each other; JawBats pass through everything. The per-kind command pairs are not yet folded behind one per-kind interface (see `plans/agent_suggestions/enemy_kind_interface.md`).

## The orc's graph

Priority: Dead > Hurt > Attack > Chase > Idle. Every state can go to Hurt, and to Dead (no health left), which nothing leaves. Idle and Chase swap with each other and go to Attack. Hurt (once the animation and kickback end) goes to Chase or Idle.

Attack (once the swing ends) goes to cooling Chase or cooling Idle: the same behaviors wrapped in `CooldownBehavior`, which counts the cooldown down. They swap with each other, and lead to Attack, Chase or Idle only once it has run out. Hurt lasts longer than the cooldown, so none carries past it. Timers belong to the states that use them, not to `RunBehavior`.

## The JawBat's graph

Priority: Dead > Hurt > the rest. Every state can go to Hurt, and to Dead (no health left), which nothing leaves.

Hover (its Idle) goes to FlyingChase while `SensePlayer` has the player in range, and back once they leave it. The range is `jawbat.stats.json`'s `aggroRangeX` (7 tiles) by `aggroRangeY` (5 tiles). The vertical distance is between box bottoms, and a chasing bat hovers well above the player, so keep the vertical range comfortably larger than the chase height or it drops the chase on arriving.

FlyingChase goes to JawBatBite while `CanJawBatBite` holds. A bite that `IsJawBatBiteOver` goes to Recover. JawBatBite goes to Bump on touching the floor or a wall; touching tiles does nothing in Hover and FlyingChase. Bump goes to Recover, and Recover to Hover (never straight back to the chase).

### The bite

- **Entry** (`CanJawBatBite`): the sheet has `attack`; the bat's position is within `biteRange` (`jawbat.stats.json`) of the middle of the player's box; it is above the player's head and the two boxes are clear of each other; and `CheckLineOfSight` finds no solid tile between them. The box test matters: a bite ends while the bat is still touching the player, and without it the next bite would start at once, on top of them.
- **Dive** (`JawBatBiteBehavior`): the vertical speed is set to `BiteHop` upward once, then only gravity acts. The sideways speed is also set once, so that the fall lands on where the player's middle was, at most `BitingSpeed` (scaled by the Dark Level). It does not home, so a player who moves away is missed. `attack` plays at `BiteFrameDuration` steps a frame and holds on `BiteHoldFrame`. No flapping: only the flying states flap.
- **Damage** (`HurtPlayerWithJawBatBite`, in `ResolveAttacks` after the orc's): as the orc's swing, with `JawBat.BiteDamage`.
- **End** (`IsJawBatBiteOver`): the bite landed, or its jaws are open and it is touching a player who is still flashing; or it hit the floor or a wall, which is a bump and wins on the same step. Its body merely touching the player must not end it: the shipped body box is far wider than the jaws and meets them first, which used to end most dives without damage. A ceiling only stops the rise.
- There is no cooldown or stamina cost.

`CheckLineOfSight` (`Commands/Level`) walks the tiles under the line between two pixels. It is unrelated to the Beacon's light tracing, which reflects and is bounded by range, and can be reused by other enemies.

### Bump and recover

- **What bumps it:** movement reports contact on `Collision` (`IsGrounded`, `HitWall`, `HitCeiling`), read on the next step. Only the bite reads it: the floor and walls bump it, a ceiling does not.
- **Bump** (`BumpBehavior`): plays `hurt` once, stops it sideways and sets the vertical speed to `BumpBounce` upward. It does no damage or flash itself. It ends with the animation (at once if the sheet has none). The Hurt node is a second node with this same behavior, so Hurt goes on to Recover too.
- **Recover** (`RecoverBehavior`): targets `RecoverHeight` above the ground straight below (`FindGroundBelow`; over a pit, the bottom of the map) and flaps up to it. No obstacle avoidance. It ends on reaching that height, at once if already above it, or on hitting a ceiling.
- **Spawn it in the air:** `PlaceOnTile` puts its box on the spawn tile's bottom edge, so a `J` directly on a floor makes its home the floor and it hovers along it (see `plans/agent_suggestions/jawbat_floor_spawn.md`).

### Rest

- **Cost:** each flap (`FlapWings`, on the boost frame) spends `costs.flap` (1) of the bat's stamina; one it cannot pay for gives no boost. `RunEnemyBehavior` regulates its stamina first, as for every enemy, and `SpawnActors` refills it.
- **Entry** (priority 3, above everything but Hurt and Dead): Hover, FlyingChase and Recover go to Rest when `Stamina` is below the flap cost.
- **Rest** (`RestBehavior`): plays `hurt` once and stops sideways. It is not a flying state, so it does not flap and gravity drops it. No bump on landing.
- **Exit:** stamina has reached `max(flap cost, StaminaLimit)`, then Recover (climbs back to hover height). A hit goes to Hurt as from any state. If a tile's limit is below the flap cost it stays down.

### Hurt and dead

- **A sword hit** (`HitJawBatWithPlayerAttack`, in `ResolveAttacks`): as on the orc, but every hit hurts. It deducts `Player.DamageStrength`, starts the flash and sets `PendingKnockbackDirection` (only its being non-zero matters: the bounce is straight up). Entering Hurt clears it. A flashing bat cannot be hit; a hit after the flash restarts Hurt.
- **Once per swing:** the player remembers the enemies, of any kind, a swing has hit (`EnemiesHitBySwing`, cleared when a swing starts), so one swing hits each enemy once and several in reach all take it.
- **A stomp** (`StompJawBat`, in `MoveActors`; every JawBat): the orc's bounce, damage and flash, without Hurt. Nothing rests on a body that actors pass through, so it looks for the falling player's feet crossing the top of the box during the step, rather than standing on it as `StompEnemy` does.
- **Dead** (`DeathBehavior`, shared with the orc): plays `dead` once and stops moving sideways. It is not a flying state, so it no longer flaps and gravity drops it to the floor. It neither bites nor can be hit or stomped, until `ResetActors` or a respawn brings it back.

## The Scittertooth

A ground enemy (`Models/Actors/Scittertooth.cs`), built up over the subtasks of `plans/december_2026/scittertooth_enemy/plan.md`. The graph is Idle (`PaceBehavior`: stands and paces, see below), Chase (`ScittertoothChaseBehavior`), Bite (`ScittertoothBiteBehavior`, stamina action `attack`), Fireball (`FireballBehavior`, stamina action `fireball`), Hurt (`KnockbackBehavior`) and Dead (`DeathBehavior`); `BuildScittertoothBehavior`. Its stats (`scittertooth.stats.json`, parsed by `ParseScittertoothStats`) hold the damages, the fireball tuning and the stamina costs.

- **Hit** (`HitScittertoothWithPlayerAttack`): as `HitOrcWithPlayerAttack` without the pain roll. Every hit that touches the body or weak spot damages and flashes it; only one on the weak spot sets `PendingKnockbackDirection`, away from the player. Every animation it can be hit in needs a `weakspot_hitbox` per frame, `idle` included (the art faces right, so the head is at the right end, and it mirrors when facing left).
- **Body:** solid to the player while alive (`ICollidable.CollidesWithActors`), included in `MoveActors`' separation with the orcs, and stomped by `StompScittertooth` (as `StompEnemy`).
- **Idle pacing** (`PaceBehavior`, not the Orc's shared `IdleBehavior`): it alternates standing (`idle`) and pacing (`walk`) for random step counts (`standStepsMin/Max`, `paceStepsMin/Max` in its stats) from the injected `Random`, pacing in a random direction. State (`PaceDirection`, `PaceStepsLeft`) lives on the enemy and is cleared by `Revive`. Standing, it faces the player in sight; pacing, the way it goes. It plays `walk` whenever it is moving.
- **Gradual walking:** `AccelerateWalk` (any `IWalker`) moves the speed toward `direction * WalkSpeed` by `acceleration` subpixels a step (`Scittertooth.Acceleration`); against its motion it first slows to a stop, so the speed passes through zero. A Dark Level scaled speed (`ScaleSpeed`) lengthens the stopping distance, never the acceleration.
- **Ledges:** `IsLedgeAhead` (any body) asks whether there is ground under the leading edge a distance ahead; `CalculateStoppingDistance` gives the distance a speed needs to stop at a given deceleration. `WalkShortOfLedge` (shared by pacing and chasing) checks each step, from the speed it is about to have plus two pixels of margin, and if it could not stop short of the edge it brakes instead and returns the direction it was stopped from; `PaceBehavior` turns round if it was heading that way. A wall hit (`Collision.HitWall`) turns it too. Off the ground it only slows, so it paces where it lands. Nothing stops a recoil or the Beacon's push (they set the speed themselves), so a recoiled one can be knocked off and falls under gravity.
- **Chase** (`ScittertoothChaseBehavior`): Idle goes to Chase while `SensePlayer` has the player in sight and back when not (`BuildScittertoothBehavior`). It walks toward the player with `WalkShortOfLedge`, so it overshoots when they jump over it, and at a ledge between them it brakes to a standstill and waits, facing them (it keeps trying each step but the check refuses, so it does not flicker), until they are on the other side. No pathfinding.
- **Bite:** Idle and Chase go to Bite when `IsPlayerInBiteRange` (centre within `biteDistance`, feet within a tile; not scaled by the Dark Level, so level 1 bites without sight) and it has the stamina for `attack`. `ScittertoothBiteBehavior` runs the shared `MeleeAttackBehavior`, which faces the player and stops it dead (speed 0, so no slide can carry it off a ledge), and adds a lunge: while the first open-jaw frame (`Scittertooth.OpenJawFrame`, 4/6) shows, it moves forward at `biteLungeSpeed` (not scaled by the Dark Level, since `biteDistance` is not either), unless that would take it over a ledge. A shot never lunges. Keep `biteDistance` a few pixels under what the jaws and the lunge reach together (the box centre shifts by 1 or 2 px with the walk frame), or a bite at a player standing still misses. `HurtPlayerWithScittertoothBite` (in `ResolveAttacks`) hurts once per bite while the shown `attack` frame's `damage_hitbox` overlaps the player, not while the player flashes or the bite was interrupted. After a finished bite, `CooldownBehavior<Scittertooth>` versions of Idle and Chase wait `biteCooldownSteps`. A weak spot hit leaves a pending knockback, which goes to Hurt from any state, so the bite stops and no longer damages. The sheet's damage boxes must reach past the shifting body edge (`ShippedScittertoothBiteTests` checks both sides).
- **Sight per Dark Level:** an enemy's stats may list `"sightMultipliers": { "<level>": <multiplier> }` (only the Scittertooth parses it so far); `IEnemy.SightMultiplierByLevel` replaces the shared band's multiplier for that level in `ScaleEnemyToDarkBand` (others keep the band's). The Scittertooth lists level 1 at 0.1, which cuts its sight to its bite range, so it does not chase there. The vertical range is scaled too, so a player on its own floor (a difference of 0) is still seen.
- **Fireball** (`FireballBehavior`): Idle, Chase, and the cooling states once cooled down, go to Fireball when `CanFireball` holds and it has the stamina for `fireball`: the player's centre is `fireballMinDistance` to `fireballMaxDistance` away (pixels, 80 to 160, sideways; **not** scaled by the sight multiplier) within its sideways sight, and their feet within `fireballRangeY` of its own (pixels, unscaled, and more than it sees, so it can shoot from Idle). The minimum distance counts only on its own level: a chase ends at a ledge closer than that, where it cannot bite. Walls do not matter, so a shot may burst on one or pass over or under the player. It faces the player and stops dead, like the bite, and plays `attack` with `AttackHitRegistered` set so the bite's damage hitboxes do nothing. The windup holds the animation (`HoldFrame`) on the frame before the open jaw (the first `attack` frame with a damage hitbox) for `fireballWindupSteps` extra steps; on the open-jaw frame it shoots once (`ShootFireball`). A shot played to its end starts a cooldown of `fireballCooldownSteps` in the cooling states. A weak spot hit (pending knockback) goes to Hurt from the state, and a hit on the very step it would release cancels the release. The shot rate comes from stamina, Dark Level and cooldown together: with the shipped numbers level 2 never reaches the cost (limit 80 against 100), level 3 shoots about every 3.3 s (stamina), level 4 shoots a burst a cycle (about 1.3 s) apart that settles to about every 1.7 s, and level 5, which refills at once, is held to a cycle only by the animation and cooldown. Measure it by running the simulation, not in a test that pins the numbers.
- **Projectiles:** a `Projectile` (`Models/Actors/Projectile.cs`) carries its own `Damage`, facing, velocity and sprite sheets (`small_flying`, `small_impact`; the art faces right and mirrors), knowing nothing of its shooter; `EnemyRoster.Projectiles` lists them (cleared by `ResetActors`, so a restart or level change leaves none). `MoveProjectiles` (in `StepSimulation`, after `MoveActors`) moves a flying one by its speed (subpixels a step), explodes it flush against the first solid tile (the box changes to the impact frame's), and removes one whose middle or leading edge is outside the loaded tiles (the lookup treats them as solid, but nothing was hit) or whose impact has finished. `HurtPlayerWithFireball` (in `ResolveAttacks`) explodes one touching the player and hurts them once; a player flashing from an earlier hit loses no health, but it still explodes. An explosion does no damage. Fireballs pass through enemies, nothing in the sword's path looks at them, and the hitbox view shows their box. `AdvanceProjectileAnimations` animates them and `DrawProjectileSprite` draws them last. `Scittertooth.FireballSheets` (loaded by `LoadEnemyTypes` from `fireball.pixels.*`) is what each shot carries. A fireball starts at the front of the open jaw's damage hitbox, `fireballRise` above its middle (`ShootFireball`), so moving that box in the sheet moves the shot. The shipped numbers put its underside exactly at the top of a crouching player's box, so it passes over them and hits a standing one.
- **Test map:** `BuildEnemyTestMap` puts every enemy of any kind on a 5 tile wide platform 2 tiles above the floor, with a drop to both sides the player can jump back up from, and 9 tiles of headroom for jumping and flying. The enemies keep their columns, so they stay in their Dark Level bands.

## Adding to it

- A new state: implement `IBehaviorState<IEnemy>` (or `<YourEnemy>` if it reads that enemy's tuning), register it, and add its node and transitions where the enemy's graph is built. Keep anything it remembers on the enemy.
- A new type of an existing kind (content only): add an entry to `enemies.json` with its own stats file, sheet (JSON and PNG) and an unused marker and colour, and an `EmbeddedResource` line for each new file in `Beacon.Web.csproj`. Placing the marker in a level, or the type in the World Map Editor, spawns it.
- A new kind: implement `IEnemy<TSelf>` (its `Width`, `Height` and `BoxOffset` come from `Sprite.BodyBox` with a default box, so there is nothing to fit at load; it holds its `CurrentState` and `InitialState`; `StepBehavior` is the one line `runBehavior.Execute(enemy: this, initial: …)`), write its `Build…Behavior`, an `IEnemyTemplate` whose `Create` copies the prototype's `InitialState`, a name in `EnemyKinds` and a case in `CreateEnemyTemplate` that builds the graph, plus its lists in `EnemyRoster` and `EnemiesSetAside` (cleared by `SpawnActors`, exchanged by `SetAsideUnloadedEnemies`) and per-kind commands (draw, hit, stomp) and their loops in `MoveActors` and `ResolveAttacks`, until the kind interface suggestion is done. Its behavior and animation are stepped without further code.
- An enemy's sheet uses the names in `EnemyAnimations`. A missing attack animation means it never attacks; a missing hurt animation ends Hurt with the kickback; `dead` plays once and stays on its last frame.

## Target points

`ITargetSeeker` holds `HomePosition` and `TargetPosition` (positions in world pixels) and a drift range. `SettleHere` makes the current position both; `SpawnActors` calls it each time it places a JawBat. States choose the target; steering only reads it: `WalkTowardsTarget` sets the sideways speed (`RushTowardsTarget` at the chase speed), and height is up to the enemy (the JawBat's wings). There is no pathfinding.

Hover (`HoverBehavior`) targets a point at home height, one drift range to a side, and swaps sides on arriving or when a tile stops it. It faces the way it goes. It is also how the bat gets home after a chase.

FlyingChase (`FlyingChaseBehavior`) re-aims every step with `TargetBesidePlayer`: `ChaseHeight` above the player's position (their feet), and on the seeker's own side of them by as far as it already is, up to `ChaseReach`. It faces the player, not the way it goes. Another flying enemy only has to supply those numbers and `ChaseSpeed`.

## Flight

Flapping is part of flying: the flying states (Hover, FlyingChase and Recover, which play `flying`) run `FlapWings` on the step they are entered and on every step after, before the physics. No other state flaps. Gravity always applies. `FlapWings` takes any `IFlyer`, so Hover and FlyingChase fit any flier.

- **Entering a flying state** from another state restarts `flying` at frame 0, so `HasFlapped` is cleared on that step and the next showing of the flap frame lifts it. Between two flying states the animation, and `HasFlapped`, carry on.
- **Order within a step:** a state's update runs before its transitions, so on a step where it leaves Hover or FlyingChase while on the flap frame, the flap (and its stamina) lands first. The bite, bump and hurt states then set the vertical speed themselves; Death does not, so a bat killed on that step keeps the boost.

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
- **True limit:** each step, before the state machine, `RegulateEnemyStamina` sets `StaminaLimit = min(MaxStamina, tile limit)` for the tile under the box's centre. Stamina above it is lost at once. `FindEnemyDarkBand` is the one place that looks up an enemy's band; stamina, damage, speed and sight all use it.
- **Tile limit:** the `staminaLimit` of the band of the tile's Dark Level. `FindDarkLevel` picks the level: the first band whose bound reaches the tile's light distance (`MeasureLightDistance`, the same rule that shades tiles: traced path for empty tiles, +∞ unreached, straight line for solid ones). The bands live in `src/Content/Config/dark_level_bands.json` (embedded in the web build, loaded by `LoadDarkLevelBands` at startup), exactly six of them for levels 0–5: `{ "bands": [ { "upToDistance": <tiles>, "staminaLimit": <n>, "staminaRecoveryMultiplier": <x>, "damageTakenMultiplier": <x>, "speedMultiplier": <x>, "sightMultiplier": <x>, "respawnHpLimit": <n> }, ..., { ... } ] }`. Bounds must ascend, and only the last band may leave out `upToDistance`. Beyond every bound the last band applies; with no bands nothing is limited. `respawnHpLimit` decides respawning (see Respawn). `FindPlayerDarkLevel` gives the HUD the level of the tile under the player's origin (the floor tile when standing). **The limit grows with distance**, so enemies are weaker near a Beacon (this reverses the plan's original wording; the user confirmed it).
- **Knockback:** `KnockbackBehavior` (shared by every enemy) takes its kick from `KnockbackSettings`, read from `src/Content/Config/knockback.json` (`{ "speed": <subpixels per step>, "steps": <fixed steps> }`) by `LoadKnockbackSettings` at startup.
- **Recovery:** `StaminaRecoveryPerSecond` (from the enemy's JSON) times the band's `staminaRecoveryMultiplier`, carried between steps in `StaminaRecoveryProgress` (1/6000ths of a point), so multipliers with two decimals are exact over a second. Nothing is banked while at the limit. A huge multiplier fills to the limit in one step.
- **Damage taken:** all four paths (sword and stomp, on the orc and the JawBat) deduct through `DamageEnemy`: base damage times `damageTakenMultiplier`, rounded halves away from zero. Flash and knockback do not depend on the damage dealt. A new damage path must go through it.
- **Speed and sight:** each step, before the state machine, `ScaleEnemyToDarkBand` sets the enemy's `SpeedMultiplier` and `SightMultiplier` from its band (1 without bands). The stored stats are never changed: `SensePlayer` scales both aggro ranges, and sideways speeds go through `ScaleSpeed` (`WalkSpeed`, `ChaseSpeed` and the bite's `BitingSpeed`). A new travel speed must go through it too. Knockback and vertical speeds (flap, bite hop, bump) are not scaled.
- **Spawn:** `SpawnActors` creates each orc fresh, at its native maximum stamina.
- **Hitbox view:** `ListHitboxViewLabels` puts `current/limit` above the orc's box while the view is on, and `DrawHitboxView` draws it in raylib's default font.

## Dark Level 0

- **Kill** (`KillEnemyNearBeacon`, before the behavior): at `killDistance` or less, health is set to 0 without going through `DamageEnemy`; the machine's Dead transition does the rest on the same step.
- **Push** (`RepelEnemyFromBeacon`, *after* the behavior): behaviors set `Velocity.X` with `Walk` every step, so a push applied before them would be lost. It overwrites the speed with `pushSpeed`, which must beat every travel speed. `IEnemy.Flies` says whether it is pushed vertically too.
- **Direction:** per axis, the neighbouring empty tile with the greater light distance (a tie goes right or down). A walker with no way out sideways is held still.
- Level 0 needs a bound: with a single unbounded band (as some tests use) nothing is pushed. A null `KillDistance` kills nothing.
- A new enemy kind gets both without further code.

## Respawn

`RespawnDeadEnemies` runs at the end of `StepSimulation`, after the camera has moved. It calls `IEnemy.Respawn` on each enemy that is dead, grounded (so a JawBat has finished falling), outside the camera view widened by one view on every side, and whose `MaxHealth` is under the `respawnHpLimit` of its band, then clamps its stamina (`RegulateEnemyStamina`).

- `IEnemy.Revive` clears what an enemy gathers during play; `ResetActors` uses it too. A new per-enemy field that changes during play belongs in `EnemyExtensions.ReviveAs` or the kind's `Revive`.
- `Respawn` is `Revive` plus what the kind needs to stand up where it lies. A JawBat cannot hover on the floor (it would bump), so it takes off with a flap and moves its home `RecoverHeight` above the spot.
- In a test, a JawBat needs a sheet with `Flying` frames or it never flaps.
