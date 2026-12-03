# Light Reflection and Refraction

Light from a Beacon will reflect off any solid tile in the `Main Layer` according to its collision shape (agent_docs\documentation\design_documents\tiles_and_light\collision.md)

In addition, it may reflect off obstacles. An obstacle will always have a convex polygon hitbox, but it may be rotated at any orientation.

Obstacles may also refract, rather than reflect, light, according to a `refraction index`. This can either concentrate or spread out light beams, which the player can potentially use to get light into specific areas.