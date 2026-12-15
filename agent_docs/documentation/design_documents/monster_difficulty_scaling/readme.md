# Monster Difficulty Scaling

Each tile in the game world has a light value which is the length of the shortest light ray that would reach that tile from any lit Beacon. A monster's difficulty scales according to the tile their center currently occupies.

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


# Dark Levels
- scaling is not continuous but happens in discrete bands called "Darkness Levels"
- these display in the HUD as a collection of lit or unlit gems, the number of unlit gems is the Dark Level, starting at no unlit close to the beacon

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
