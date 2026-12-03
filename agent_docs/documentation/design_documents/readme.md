# Beacon
- game which gets more difficult the further a player is from a lit Beacon
- players light Beacons to make more of the world safe to traverse
- fully interconnected 2D Platformer world
- skill-gates only. Unlike a typical metroidvania, there aren't special items that unlock more of the map. Instead, further areas may be too difficult for the player to handle until they find a nearby Beacon to lower the difficulty

## Core Gameplay Loop
1. Player starts at a lit Beacon. They are safe here.
2. Player ventures away from the Beacon. They face monsters and other obstacles, but they are easy to fight. Along the way they may find and collect crystals.
3. As the player gets further and further from the Beacon, enemies become more difficult. Eventually the player may find another Beacon. As long as the player has a Light Charge, they can light the Beacon which turns that area safe and greatly lowers the difficulty of the surrounding area.
4. Beacons (even unlit) point the way toward the nearest undefeated Boss. If the player finds and defeats the Boss, they earn one or more additional Light Charges which they can use to light more Beacons.

## Gameplay Concepts
1. Beacons
    - these illuminate an area of the world and lessen the difficulty in that area. The player's goal is to light these Beacons using Light Charges, which are earned by defeating Bosses
2. Light Rays
    - the world is lit, tile by tile, according to the length of the *shortest* light ray from a Beacon to that tile
3. Monster Difficulty Scaling
    - monsters can become more, or less, difficult depending on the light reaching its current tile


