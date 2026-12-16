namespace Beacon.Core.Commands.Level;

/// <summary>
/// Brings back each dead enemy that has come to rest, is weak enough for the Dark Level band it lies in (its maximum
/// health is below the band's <see cref="DarkLevelBand.RespawnHpLimit"/>) and lies outside the camera's view widened by
/// one view on every side.
/// </summary>
public sealed class RespawnDeadEnemies(
    EnemyRoster roster,
    Camera camera,
    FindEnemyDarkBand findEnemyDarkBand,
    RegulateEnemyStamina regulateEnemyStamina)
{
    public void Execute()
    {
        foreach (var enemy in roster.All)
        {
            if (!enemy.IsDead() || !enemy.Collision.IsGrounded || IsNearTheView(enemy.Position))
            {
                continue;
            }

            if (enemy.MaxHealth < (findEnemyDarkBand.Execute(enemy)?.RespawnHpLimit ?? 0))
            {
                enemy.Respawn();
                regulateEnemyStamina.Execute(enemy);
            }
        }
    }

    /// <summary>Whether a point is within the camera's view widened by one view on every side.</summary>
    private bool IsNearTheView(IntVector point)
    {
        var x = point.X - camera.Position.X;
        var y = point.Y - camera.Position.Y;
        return x >= -Camera.ViewWidth && x < 2 * Camera.ViewWidth && y >= -Camera.ViewHeight && y < 2 * Camera.ViewHeight;
    }
}
