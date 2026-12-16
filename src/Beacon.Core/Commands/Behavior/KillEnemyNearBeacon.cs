namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Takes all the health of an enemy whose box's centre is within <see cref="DarkLevelBands.KillDistance"/> of the light,
/// however damage is scaled there. Its state machine then takes its usual way to Dead.
/// </summary>
public sealed class KillEnemyNearBeacon(DarkLevelBands darkLevelBands, MeasureLightDistance measureLightDistance)
{
    public void Execute(IEnemy enemy)
    {
        if (darkLevelBands.KillDistance is { } killDistance
            && !enemy.IsDead()
            && measureLightDistance.Execute(enemy.CentreTile) <= killDistance)
        {
            enemy.ChangeHealth(-enemy.Health);
        }
    }
}
