namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Pushes a living enemy in Dark Level 0 away from the light, at <see cref="DarkLevelBands.PushSpeed"/>. Away is toward
/// the neighbouring tile with the greater light distance, so it follows the light around walls; solid tiles are no way
/// out. It replaces the speed the enemy's behavior chose, so run it after the behavior and before the physics. A walker
/// is pushed sideways only, and held still when neither side leads away. A flyer is pushed up or down as well.
/// <para>Level 0 must have a bound: a band that covers every distance pushes nothing.</para>
/// </summary>
public sealed class RepelEnemyFromBeacon(
    DarkLevelBands darkLevelBands,
    MeasureLightDistance measureLightDistance,
    FindTileType findTileType
)
{
    public void Execute(IEnemy enemy)
    {
        if (enemy.IsDead() || darkLevelBands.Bands is not [{ UpToDistance: { } bound }, ..])
        {
            return;
        }

        var tile = enemy.CentreTile;
        var distance = measureLightDistance.Execute(tile);
        if (distance > bound)
        {
            return;
        }

        var sideways = Away(
            distance,
            back: tile with { X = tile.X - 1 },
            forward: tile with { X = tile.X + 1 }
        );
        enemy.Velocity.X = sideways * darkLevelBands.PushSpeed;

        if (!enemy.Flies)
        {
            return;
        }

        var vertical = Away(
            distance,
            back: tile with { Y = tile.Y - 1 },
            forward: tile with { Y = tile.Y + 1 }
        );

        // With no way up or down, gravity and its flaps are left to act.
        if (vertical != 0)
        {
            enemy.Velocity.Y = vertical * darkLevelBands.PushSpeed;
        }
    }

    /// <summary>
    /// Which of two neighbours leads further from the light: -1 for <paramref name="back"/>, 1 for
    /// <paramref name="forward"/> (also when they are equal), or 0 when neither is further than here.
    /// </summary>
    private int Away(float distance, TileCoordinate back, TileCoordinate forward)
    {
        var backDistance = DistanceOfOpen(back);
        var forwardDistance = DistanceOfOpen(forward);
        if (Math.Max(val1: backDistance, val2: forwardDistance) <= distance)
        {
            return 0;
        }

        return backDistance > forwardDistance ? -1 : 1;
    }

    /// <summary>An empty tile's light distance; a solid one counts as no distance, so it is never chosen.</summary>
    private float DistanceOfOpen(TileCoordinate tile) =>
        findTileType.Execute(tile) == TileType.Solid ? float.NegativeInfinity : measureLightDistance.Execute(tile);
}
