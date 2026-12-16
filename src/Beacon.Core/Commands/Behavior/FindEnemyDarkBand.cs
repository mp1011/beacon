namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// The Dark Level band an enemy is in: that of the tile under its box's centre (see <see cref="FindDarkLevel"/>).
/// Null without bands.
/// </summary>
public sealed class FindEnemyDarkBand(FindDarkLevel findDarkLevel)
{
    public DarkLevelBand? Execute(IEnemy enemy) => findDarkLevel.Execute(enemy.CentreTile).Band;
}
