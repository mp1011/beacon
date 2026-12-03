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