namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Deducts from an enemy the damage of one of the player's attacks, scaled by the damage taken multiplier where it
/// stands (see <see cref="FindEnemyDarkBand"/>) and rounded to the nearest hitpoint, halves away from zero. Without
/// bands the damage is unscaled.
/// </summary>
public sealed class DamageEnemy(FindEnemyDarkBand findEnemyDarkBand)
{
    public void Execute(IEnemy enemy, int baseDamage)
    {
        var multiplier = findEnemyDarkBand.Execute(enemy)?.DamageTakenMultiplier ?? 1;
        var scaled = baseDamage * (double)multiplier;
        var damage = (int)Math.Round(value: scaled, mode: MidpointRounding.AwayFromZero);
        enemy.ChangeHealth(-damage);
    }
}
