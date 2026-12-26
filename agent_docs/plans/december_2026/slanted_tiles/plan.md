# GOAL
Add support for slanted tiles.

# Acceptance Criteria
1. New tile types are available: 
    - slant_floor
    - slant_ceiling
    - slant_floor_platform
2. If any of these modes are selected, two new tile properties are available: left_y and right_y.
    - these are values from 1.0 (top) to 0.0 (bottom)
3. for a "slant_floor" tile or "slant_floor_platform" tile , the two positions indicate the position of the "floor" on the left and right edge, which is interpolated for the rest of the X axis
    - the "slant_ceiling" behaves in a similar way except the positions represent the location of the ceiling
4. slant_floor_platform also acts like the "platform" tile type, meaning the player can jump up from under it, and jump down from it by pressing down and jump