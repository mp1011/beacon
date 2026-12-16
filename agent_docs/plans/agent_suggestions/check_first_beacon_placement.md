---
status: Not Started
---

# Check the First Beacon's Placement

The game spawns the player on the first Beacon of `src/Content/World/beacons.json`. Neither the World Map Editor nor the game checks that tile: if it is outside every region, or inside ground, the player starts stuck in solid.

Suggestion: have the editor warn on save (or `ParseWorld` refuse at load) when the first Beacon's tile, and the one above it, are not empty tiles inside a region.
