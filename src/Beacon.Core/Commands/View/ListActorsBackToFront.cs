namespace Beacon.Core.Commands.View;

/// <summary>
/// The actors in drawing order, each one over those before it: living enemies, the player, defeated enemies, then projectiles.
/// </summary>
public sealed class ListActorsBackToFront(Player player, EnemyRoster roster)
{
    public IReadOnlyList<IBounded> Execute()
    {
        var enemies = roster.All.ToList();
        return [.. enemies.Where(enemy => !enemy.IsDead()), player, .. enemies.Where(enemy => enemy.IsDead()), .. roster.Projectiles];
    }
}
