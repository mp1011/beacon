namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// One fixed step of an enemy's stamina: its true limit is the lower of its native maximum and the Stamina Limit of the
/// tile under its box's centre. It loses any stamina above that limit and recovers toward it at its rate per second,
/// scaled by that tile's recovery multiplier (see <see cref="FindEnemyDarkBand"/>).
/// </summary>
public sealed class RegulateEnemyStamina(FindEnemyDarkBand findEnemyDarkBand)
{
    /// <summary>Progress is counted in hundredths too, so a fractional multiplier stays exact over a second.</summary>
    private const int UnitsPerPoint = FixedStepAccumulator.StepsPerSecond * 100;

    public void Execute(IEnemy enemy)
    {
        var band = findEnemyDarkBand.Execute(enemy);
        var limit = Math.Min(enemy.MaxStamina, band?.StaminaLimit ?? int.MaxValue);
        enemy.StaminaLimit = limit;

        if (enemy.Stamina >= limit)
        {
            enemy.Stamina = limit;
            enemy.StaminaRecoveryProgress = 0;
            return;
        }

        var multiplier = band?.StaminaRecoveryMultiplier ?? 1;
        var gain = Math.Round(enemy.StaminaRecoveryPerSecond * (double)multiplier * 100);
        var progress = enemy.StaminaRecoveryProgress + gain;
        enemy.Stamina = (int)Math.Min(limit, enemy.Stamina + Math.Floor(progress / UnitsPerPoint));
        enemy.StaminaRecoveryProgress = enemy.Stamina == limit ? 0 : (int)(progress % UnitsPerPoint);
    }
}
