# Monster Difficulty Scaling

Each tile in the game world has a light value which is the equivalent distance, in tiles, of the light that spreads through the empty tiles from any lit Beacon to that tile (see the tiles and light design). A monster's difficulty scales according to the tile their center currently occupies.

## Scaling Factors
1. Defense Modifier
    - close to a light source, an enemy might take double damage from a player's attacks
    - far from a light source, they may take half damage or even less
    - very far from the light source and they may absorb nearly all of a player's attacks
2. Speed Limit
    - the maximum speed the monster can travel
3. Stamina Recovery [agent_docs\plans\design_documents\monster_difficulty_scaling\stamina_mechanic.md]
4. Stamina Limit [agent_docs\plans\design_documents\monster_difficulty_scaling\stamina_mechanic.md]
5. Respawn Limit [agent_docs\plans\design_documents\monster_difficulty_scaling\respawn_mechanic.md]
6. Player Sight Distance
    - how close the enemy must be to the player before they know their position

## Additional, non-scaling factors
1. Instant Enemy Death radius - enemies very close to a beacon will be instantly killed
2. Enemy Repulsion radius - enemies close to a beacon will have their stamina locked at zero and will be pushed away from the beacon


## How the kill radius and repulsion work
Both use the light distance of the tile under the enemy's centre, read every step. Their values are beside `bands` in `dark_level_bands.json`.

- **Kill radius:** at `killDistance` tiles or less an enemy loses all its health, whatever its hitpoints and however damage is scaled, and dies as it does from any blow (a JawBat falls). `killDistance` must be below Level 0's bound.
- **Repulsion:** elsewhere in Level 0 a living enemy is pushed at `pushSpeed` away from the light, overriding its walking, flying and kickback speeds. "Away" is toward the neighbouring empty tile with the greater light distance, so it follows the light around walls. The orc is pushed sideways only, and is held still if neither side leads away; the JawBat is also pushed up or down.
- **No attacks:** Level 0's `staminaLimit` is 0. A JawBat cannot flap without stamina, so it drops and rests, and is pushed along the ground.

## How speed and sight scale
Both use the band of the Dark Level under the enemy's centre, read every step, so an enemy that walks into a darker band speeds up. Each multiplies the enemy's own stats; a multiplier of 1 (Level 2) leaves them as they are.

- **Speed:** every sideways travel speed `× speedMultiplier`: the orc's walk, and the JawBat's drift, chase and bite. Knockback, stomp bounce, the bump and bite hops and the wing flap are not scaled.
- **Sight:** both aggro ranges `× sightMultiplier`. An enemy beyond its scaled range does not notice the player, and gives up a chase.

## Respawn
See [respawn_mechanic.md](respawn_mechanic.md): a dead enemy whose maximum health is under the `respawnHpLimit` of the band it lies in comes back there once the camera is well away.

## How defense and stamina recovery scale
Both use the band of the Dark Level under the enemy's centre.

- **Defense:** each sword hit or stomp deducts `base damage × damageTakenMultiplier`, rounded to the nearest hitpoint with halves going up. So 1 damage at 0.5 still deals 1, and at 0.25 deals 0. A hit that deals 0 still flashes and knocks back as any hit does. A multiplier of 0 means the enemy cannot be killed.
- **Stamina recovery:** the enemy's own recovery per second `× staminaRecoveryMultiplier`, never above its true limit. A huge multiplier refills it in one step, which is how Level 5 keeps enemies at full stamina.

# Dark Levels
- scaling is not continuous but happens in discrete bands called "Darkness Levels"
- these display in the HUD as a collection of lit or unlit gems, the number of unlit gems is the Dark Level, starting at no unlit close to the beacon
- the HUD has five gems at its right end; they go dark one at a time from the right. The level shown is that of the tile under the player's origin
- each level's distance bound and scaling values are in `src/Content/Config/dark_level_bands.json`

## Level 0 
    - extremely close to Beacon
    - enemies are either killed instantly or pushed away
    - if an enemy does manage to survive, their stamina is locked at 0 so they cannot attack

## Level 1
    - Beacon no longer onscreen
    - No enemy respawn
    - Limited enemy stamina and regen
    - Enemies won't react to player until player is close
    - enemies have lower defense and take extra damage from player attacks
    - enemies move more slowly

## Level 2
    - weak enemies respawn
    - increased enemy stamin and regen
    - enemies react to player at about a screen's distance
    - normal enemy defense
    - normal enemy speed

## Level 3
    - mid tier enemies respawn
    - increased enemy stamina and regen
    - enemies have slightly more defense

## Level 4
    - all enemies respawn
    - increased enemy speed
    - increased enemy defense
    - very high enemy stamina and regen 

## Level 5
(total darkness, the game is intentionally unplayable)
    - enemies cannot be killed
    - enemies have full stamina at all times
