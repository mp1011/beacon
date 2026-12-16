# Monster Respawn Mechanic

Monster respawn is governed by the `Monster Respawn HP Limit` variable which scales according to the distance to the nearest Beacon.

Any monster who has LESS than this amount of Max HP will respawn from their death location once the player travels 2 screens away.

This means that weaker monsters may respawn closer to a Beacon but stronger monsters will stay defeated. However if the player ventures further from the Beacon, they may find that stronger enemies start respawning.

## How it works
- The limit is `respawnHpLimit` of the Dark Level band under the **dead enemy's** centre, not the player's. A limit of 0 respawns nothing.
- "2 screens away" means where it lies is outside the camera view widened by one view width and height on every side.
- An enemy comes back only once it has come to rest, so a JawBat returns where it landed, not where it was hit.
- It returns at full health, with full stamina up to the band's limit, and nothing left over from before. It can die and respawn any number of times.
- A JawBat takes off again and hovers 3 tiles (its `recoverHeight`) above the spot, which becomes its new home.
