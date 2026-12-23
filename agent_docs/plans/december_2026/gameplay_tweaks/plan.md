---
status: Done
---

# GOAL
Misc gameplay tweaks.

## Player
- The player should brake when attacking from the ground
    - but not when attacking from the air
- remap jump to "S"

## JawBat
- current behavior has the jawbat go into the hurt animation when it touches the background. Remove this behavior, replacing it with the next rule.

- when the JawBat attacks, it performs an upward thrust and hurls itself toward the player. It will remain in the "bite" animation frame until it either hits the player, or misses and hits the ground
    - if it hits the ground, only then does it go into the "hurt" animation (although it does not take damage)

## ScitterTooth
- the fireball needs to originate from the enemy's jaw
- during frame 4/6 of its attack animation, have the jawbat slightly lunge forward so its bite connects with a nearby player
    - this lunge doesn't occur when the scittertooth is shooting a fireball
- allow the scittertooth to use its fireball attack even when it doesn't have a direct line of sight to the player


# DECISIONS (user, 2026-12-23)
- Not broken into subtasks: eight small edits in separate places, done in one pass.
- JawBat dive: commits to where the player was when it started; no homing.
- JawBat hitting tiles while diving: a wall hurts it like the ground does; a ceiling does not.
- Fireball: neither the line of sight nor the level (height) check; the player must be in sight range and at the fireball's distance. Fireballs still fly flat and burst on walls.
- Player: brakes at the normal deceleration, held directions ignored until the swing ends; can still jump.
- "have the jawbat slightly lunge" under ScitterTooth is read as the Scittertooth.

# IMPLEMENTATION PLAN
- `ReadMovementKeys`: jump on S instead of Space (and the hint in `wwwroot/main.js`).
- `Player.AttackedFromGround`, set by `SelectPlayerAnimation` as a swing starts; `SetPlayerHorizontalVelocity` treats no direction as held while such a swing plays on the ground.
- `BuildJawBatBehavior`: no floor transition from Hover and FlyingChase; the bite's is floor or wall.
- `JawBatBiteBehavior`: sideways speed set once, so that the fall lands on the player's middle, at most `BitingSpeed`.
- `ShootFireball`: height is the middle of the open jaw's damage hitbox, so the `fireballHeight` stat goes.
- `CanFireball`: in sight and within the distances.
- `ScittertoothBiteBehavior`: `MeleeAttackBehavior` plus a lunge (`biteLungeSpeed`) on the first open-jaw frame, 4/6, that stops short of a ledge.

# TESTING PLAN
Played through the simulation: a running player's speed during ground and air swings; whether a dive hits a still player and misses one who moved, and what state each contact leads to; how far a bite moves the Scittertooth and whom it reaches; where fireballs appear and when they are shot past walls, heights and sight.

# PLAYTEST FEEDBACK (2026-12-23)
- Bites that never connect: the lunge was slowed by the Dark Level and `biteDistance` was at the edge of its reach. The lunge is no longer scaled, and `biteDistance` is 24 (was 28).
- Fireball over a crouching player: new `fireballRise` (6 px above the middle of the jaws).
- Fireball at other heights: new `fireballRangeY` (96 px, 6 tiles) apart from sight, also from Idle; the minimum distance no longer applies to a player on another level.
