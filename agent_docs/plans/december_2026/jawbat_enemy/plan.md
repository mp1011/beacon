---
status: Ready for Review
plan_order:
  - plans/december_2026/jawbat_enemy/01_jawbat_sprite_sheet.md
  - plans/december_2026/jawbat_enemy/02_jawbat_in_levels.md
  - plans/december_2026/jawbat_enemy/03_flight_and_idle.md
  - plans/december_2026/jawbat_enemy/04_chase.md
  - plans/december_2026/jawbat_enemy/05_bite.md
  - plans/december_2026/jawbat_enemy/06_bump_and_recover.md
  - plans/december_2026/jawbat_enemy/07_hurt_and_dead.md
---

# GOAL
Add a new flying enemy, the JawBat.

# Acceptance Criteria
1. The pixelsnap tool is run on `src\Content\jaw_bat.png` to create a sprite sheet
    - expect the sprite to be about as wide as the player and roughly half as tall
    - its four animations are "flying", "attack", "hurt", and "dead"
    - on its attack frame, only frame 3/4 causes damage
2. One such enemy is inserted into each of the three test levels
3. The JawBat flies according to the "Flying Mechanic" section below
4. The JawBat's behaves according to the "States" section below
5. The JawBat collides with background tiles the same way the player and Orc enemy do

# Internal Properties
- this enemy uses a set of points to determine its target position. This concept will be used in other enemies so don't couple it tightly to the JawBat specifically.
- HomePosition: set when the JawBat is first placed in the level. This is the place it will return to.
- TargetPosition: may be set to either HomePosition, or a position relative to the player. This indicates the location the JawBat wants to move to.
    - note that "pathfinding" is out of scope for this task.

# Flying Mechanic
- the jawbat still experiences gravity. To "fly", whenever the jawbat reaches frame 3/4 of its "flying" animation, it gets a small boost upward
- the jawbat adjusts the speed of its animation to maintain at the TargetPosition.Y. You will need to decide on a sensible minimum and maximum as well as a sensisible strength for the upward boost


# States
1. Idle(start)
    - TargetPosition set to HomePosition. 
    - The JawBat will slowly move back and forth but won't get far from HomePosition
2. Chase
    - entered when player is within sensing distance
    - TargetPosition calculated by taking the player's position, moving the Y upward, and moving the X at most a certain number of units in the direction of the JawBat
    - the target is recomputed each frame
3. Bite
    - entered from Chase position when there is a line of sight to the player and the player is close.
    - at the start of this phase, the JawBat gets a slight upward boost and then essentially falls toward the player, steering left or right to try and make contact
    - the animation remains at frame 3/4 until the JawBat either contacts the player or the ground
4. Bump
    - entered if the JawBat hits a solid tile
    - it will enter its "hurt" animation (but won't actually take damage) and bounce upward. 
    - it will then move to "Recover"
5. Hurt
    - entered when struck by the player
    - same behavior as "Bump" except for taking damage and doing the damage flash effect
6. Recover
    - TargetPosition set to some distance above the ground
    - HomePosition is changed to this new TargetPosition
    - out of scope: in this first phase we won't bother with complex obstacle avoidance code
    - JawBat enters "flying" animation
    - phase exits when JawBat reaches desired height, then transitions to "Idle"
7. Dead
    
