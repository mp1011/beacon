# Continous World

The world of Beacon is a single interconnected map with no transitions. It will be made of distinct areas, but there are no screen transitions.

This will be accomplished by dynamically loading new segments of the map as the player travels.

This implies we'll need a sparse storage mechanism for maps as we don't want to have a Integer.Max x Integer.Max array.