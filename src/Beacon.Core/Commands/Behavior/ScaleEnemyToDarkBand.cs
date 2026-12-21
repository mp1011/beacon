namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Gives an enemy the speed and sight multipliers of the Dark Level band it is in (see <see cref="FindDarkLevel"/>),
/// or 1 without bands. An enemy's own sight multiplier for that level (<see cref="IEnemy.SightMultiplierByLevel"/>)
/// replaces the band's. Its base stats are left alone: movement and sensing scale them where they use them.
/// </summary>
public sealed class ScaleEnemyToDarkBand(FindDarkLevel findDarkLevel)
{
    public void Execute(IEnemy enemy)
    {
        var (level, band) = findDarkLevel.Execute(enemy.CentreTile);
        enemy.SpeedMultiplier = band?.SpeedMultiplier ?? 1;
        enemy.SightMultiplier = enemy.SightMultiplierByLevel.TryGetValue(key: level, value: out var own)
            ? own
            : band?.SightMultiplier ?? 1;
    }
}
