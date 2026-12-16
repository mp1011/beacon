namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Gives an enemy the speed and sight multipliers of the Dark Level band it is in (see <see cref="FindEnemyDarkBand"/>),
/// or 1 without bands. Its base stats are left alone: movement and sensing scale them where they use them.
/// </summary>
public sealed class ScaleEnemyToDarkBand(FindEnemyDarkBand findEnemyDarkBand)
{
    public void Execute(IEnemy enemy)
    {
        var band = findEnemyDarkBand.Execute(enemy);
        enemy.SpeedMultiplier = band?.SpeedMultiplier ?? 1;
        enemy.SightMultiplier = band?.SightMultiplier ?? 1;
    }
}
