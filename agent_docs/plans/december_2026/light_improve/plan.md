---
status: Done
plan_order:
  - plans/december_2026/light_improve/01_spread_light_through_empty_space.md
  - plans/december_2026/light_improve/02_solid_tiles_take_spread_light.md
---

# GOAL
The first iteration of the light algorithm computed the shortest distance between a tile and a beacon, but this doesn't fully illuminate rooms. We need an approach where light spreads out, so that the light level in a particular enclosed area is roughly the same and rooms become darker as they get further from the light source.

# DECISIONS
- Model: diffusion. Even light inside a room is meant to fall out of the diffusion, not to be forced by a room or portal graph.
- The spread value is the new canonical light value of a tile. Shading, the dark-level bands, the kill radius and repulsion all read it, and the shortest-path field is no longer a separate gameplay value.
- Solid tiles take part too: a solid tile's light comes from the spread light of its empty neighbours, not from the straight-line distance to the Beacon. So walls in a dark room are dark, and a solid tile with no empty neighbour is dark. This closes the gap in the original design.
- `dark_level_bands.json` stays as it is. The user will retune the bands by feel afterwards, and no test pins its values.
- The per_pixel_lighting plan is disregarded.

# APPROACH
Keep the ray tracer for direct light. It seeds each tile with an intensity. Then run a damped diffusion pass over the empty tiles of each Beacon's window: each tile moves toward the average of its empty neighbours, minus a small absorption term, and walls don't pass light. A narrow doorway lets through only a little light, so the room beyond comes out dimmer and nearly even inside, and the result still rises toward the light, which repulsion needs. Turn the intensity back into an "equivalent distance" in tiles, so the bands, kill radius, brightness and the cache format all stay in tile units.

Alternatives rejected: (a) accumulate ray energy per tile (radiosity-like), which is noisy and needs many more bounces; (b) split the map into rooms and portals with one flat level per room, which has hard steps at doors and gives repulsion no gradient.

# STEPS
1. Design docs: in `tiles_and_light/readme.md` and `monster_difficulty_scaling/readme.md`, replace "light value = shortest path" and "solid pixels shaded by straight-line distance" with the spread model, which covers solid tiles too.
2. Core: add a `SpreadLightWindow` diffusion pass after `TraceLightWindow`, on the same dense window, that also fills in the window's solid tiles from their empty neighbours. Put its tuning (absorption, iterations or tolerance, intensity→distance curve) in config.
3. Change `MeasureLightDistance` to read the spread field for every tile and drop its straight-line branch for solid tiles. Its callers (`MeasureTileBrightness`, `FindDarkLevel`, `KillEnemyNearBeacon`, `RepelEnemyFromBeacon`) keep their interface.
4. Tests, on synthetic levels only: a closed room is near-uniform; a room through a doorway is darker than the Beacon's room; chained rooms get darker in order; no light crosses a wall; values rise toward the Beacon; a wall in a dark room is dark; a buried solid tile is dark. Update the existing tests that rely on the exact Euclidean or mirror-image lengths, or on solid tiles using straight-line distance.
5. Raise `ComputeBeaconLightKey.LightVersion` and rebake `beacons.light`. Check the file size and bake time.
6. Measure the runtime cost in test levels (diffusion over a 485² window may need multigrid or a smaller bound).
7. Update `deep_dives/beacon_light.md`.

# OPEN QUESTIONS
1. Is diffusion the model you have in mind, or is one flat light level per room (portal graph) closer to what you want?
   - Answer: diffusion. when i said a room should have roughly even light, i meant that as a consquence of diffusion, not that i wanted portal graph based lighting
2. Should the dark-level bands and monster difficulty use the new spread value, or keep the shortest-path distance (one field for looks, one for gameplay)?
   - Answer: this is the new, canonical calculation for the brightness of a tile and should be used in gameplay as well
3. Solid tiles use straight-line distance to the Beacon now. Should they take the spread light of their empty neighbours, so walls in a dark room look dark?
   - Answer: yes, lets include solid tiles as well. This was a gap from the original design that i wanted to tackle, but i think your solution will work for solid tiles as well.
4. Can the `dark_level_bands.json` bounds be retuned after the change, or must the existing bounds keep their meaning?
   - Answer: the bands were not tuned to begin with, leave them as is and I will adjust the bands based on what feels right for gameplay
5. Should the deleted per_pixel_lighting plan be folded into this one, or stay out of scope?
   - Answer: disregard that plan.

