namespace Beacon.Core.Commands.Movement;

/// <summary>
/// Advances every projectile one fixed step. A flying one moves by its velocity and explodes flush against the first
/// solid tile it meets, or on the slanted floor or ceiling it flies into; one whose middle or leading edge has left the loaded tiles is removed, as is one whose impact has played out.
/// </summary>
public sealed class MoveProjectiles(
    EnemyRoster roster,
    FindSolidTiles findSolidTiles,
    FindTileCell findTileCell,
    TouchesSlant touchesSlant)
{
    public void Execute()
    {
        for (var i = roster.Projectiles.Count - 1; i >= 0; i--)
        {
            var projectile = roster.Projectiles[i];
            if (projectile.IsExploding ? projectile.Sprite.Finished : Fly(projectile) is false)
            {
                roster.Projectiles.RemoveAt(i);
            }
        }
    }

    /// <summary>Moves it; false if it has left the loaded tiles.</summary>
    private bool Fly(Projectile projectile)
    {
        projectile.AddSubpixels(amountX: projectile.Velocity.X, amountY: 0);

        // Beyond the loaded tiles is solid to the tile lookup, but a fireball there has not hit anything: it is gone.
        var leadingEdge = projectile.FacingLeft ? projectile.BoxLeft : projectile.BoxRight - 1;
        var leadingTile = new TileCoordinate(
            X: (int)Math.Floor(leadingEdge / (double)TileMap.TileSize),
            Y: projectile.CentreTile.Y
        );
        if (findTileCell.Execute(projectile.CentreTile) is null || findTileCell.Execute(leadingTile) is null)
        {
            return false;
        }

        var hits = findSolidTiles.Execute(
            projectile.BoxLeft,
            projectile.BoxTop,
            projectile.Width,
            projectile.Height
        );
        if (hits.Count > 0)
        {
            projectile.BoxLeft = projectile.FacingLeft
                ? (hits.Max(tile => tile.X) + 1) * TileMap.TileSize
                : hits.Min(tile => tile.X) * TileMap.TileSize - projectile.Width;
            projectile.Explode();
        }
        else if (touchesSlant.Execute(projectile.WorldBox))
        {
            projectile.Explode();
        }

        return true;
    }
}
