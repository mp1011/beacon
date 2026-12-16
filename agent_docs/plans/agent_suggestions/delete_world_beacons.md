---
status: Not Started
---

# GOAL
Let the user delete a Beacon in the World Map Editor. Today the only way is to remove its line from `src/Content/World/beacons.json`.

# Suggested approach
In Beacons mode, a click selects a Beacon and the Delete key removes it. Today Delete removes the selected region in every mode, so it must be routed by mode.
