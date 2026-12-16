namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// What the light where an enemy stands does to it before it acts: kills it close to a Beacon, then scales its speed and
/// sight and regulates its stamina.
/// </summary>
public sealed class ApplyDarkLevelToEnemy(
    KillEnemyNearBeacon killEnemyNearBeacon,
    ScaleEnemyToDarkBand scaleEnemyToDarkBand,
    RegulateEnemyStamina regulateEnemyStamina
)
{
    public void Execute(IEnemy enemy)
    {
        killEnemyNearBeacon.Execute(enemy);
        scaleEnemyToDarkBand.Execute(enemy);
        regulateEnemyStamina.Execute(enemy);
    }
}
