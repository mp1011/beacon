namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// One fixed step of an enemy's stamina: its true limit is the lower of its native maximum and the Stamina Limit of the
/// tile under its box's centre. It loses any stamina above that limit and recovers toward it at its rate per second.
/// </summary>
public sealed class RegulateEnemyStamina(FindStaminaLimit findStaminaLimit)
{
    public void Execute(IEnemy enemy)
    {
        var tile = new TileCoordinate(X: TileAt(enemy.BoxCentreX), Y: TileAt(enemy.BoxCentreY));
        var limit = Math.Min(enemy.MaxStamina, findStaminaLimit.Execute(tile));
        enemy.StaminaLimit = limit;

        if (enemy.Stamina >= limit)
        {
            enemy.Stamina = limit;
            enemy.StaminaRecoveryProgress = 0;
            return;
        }

        var progress = enemy.StaminaRecoveryProgress + enemy.StaminaRecoveryPerSecond;
        enemy.Stamina = Math.Min(limit, enemy.Stamina + progress / FixedStepAccumulator.StepsPerSecond);
        enemy.StaminaRecoveryProgress = enemy.Stamina == limit ? 0 : progress % FixedStepAccumulator.StepsPerSecond;
    }

    private static int TileAt(int pixel) => (int)Math.Floor(pixel / (double)TileMap.TileSize);
}
