---
status: Not Started
---

# GOAL
Add an optional binary mask layer to a secondary region to control where tiles are drawn. It's use case is for interiors, to prevent the tiles from showing "outside"

# Acceptance Criteria
1. Secondary regions support an optional "mask", which is a binary grid at the size of the region. If a mask is not required, nothing is saved.
2. In "Secondary Region" mode, a button appears on the right: Edit Mask
3. When clicked, the mask shows in the editor - masked tiles show in purple.
4. the user can left click to mask tiles and right click to unmask
5. In the game, secondary tiles under a mask are not drawn. The mask itself does honor parallax and scrolls with the main layer.