# Stamina Mechanic

Stamina is a monster property (including a current and maximum value) which determines what actions the monster can perform.

Any monster action costs Stamina and cannot be done unless the monster has enough. 

Monster stamina increases over time according to the `Stamina Recovery` property of the tile, and is effectively capped according to the `Stamina Limit` property of the tile.

## Stamina Limit vs True Limit
Monsters intrinsically have their own maximum stamina, but the value actually used in gameplay calculations may change depending on where the monster is.

Example:
1. Monster natively has 100 max stamina and currently has 100/100 stamina available.
2. Monster travels onto a tile with a Stamina Limit of 25
3. The monster LOSES stamina, now having 25/25 stamina available
4. The monster travels onto a tile with a Stamina Limit of 200
5. The monster starts to recover stamina, but only up to a limit of 100, its native maximum