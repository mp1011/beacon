---
status: In Progress
---

# GOAL
Create the "Beacon" mechanic

# Acceptance Criteria
1. The file `src\Content\beacon.png` is converted to a sprite sheet using the pixel snap tool. 
    - two animations: "idle" and "glowing"
    - first frame is "idle", the other three loop for the "glowing"
    - the origin is at the center of the crystal
    - the hitbox is the bounding box 
2. Show Beacons in the game, replacing the placeholder light sources
    - beacons draw below any sprite and foreground tile but above any background layer
    - no gravity, beacons just stay where they are. Don't worry about exactly where the beacon is positioned
3. The player has a "Light Charge" counter, which is currently shown in the HUD. This now needs to be implemented properly.
4. The existing beacons start as "active" which means they emit light and run the "glowing" animation.
5. In the "Light Test Map" (map 3), create a second beacon further to the right, but not so far as to be in total darkness.
6. If the player has an "Light Charges" left, upon reaching the beacon (overlapping its bounding box), they are prompted to light the beacon by holding the attack button for three seconds.
    - once lit, one light charge is added, the beacon switches to the "glowing" animation, and it becomes a new light source, which means the level light will need to be recalculated