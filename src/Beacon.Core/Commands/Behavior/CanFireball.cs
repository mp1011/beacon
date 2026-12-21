namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether a Scittertooth would shoot the player now: its sheet has an <c>attack</c>, their centre is between
/// <see cref="Scittertooth.FireballMinDistance"/> and <see cref="Scittertooth.FireballMaxDistance"/> away, their feet are
/// about level with its own (within a tile), and <see cref="CheckLineOfSight"/> finds no solid tile between its mouth and them.
/// The range is not scaled by the Dark Level. Stamina is not checked here: the machine's node costs it.
/// </summary>
public sealed class CanFireball(Player player, CheckLineOfSight checkLineOfSight)
{
    public bool Execute(Scittertooth enemy)
    {
        var distance = Math.Abs(player.BoxCentreX - enemy.BoxCentreX);
        return enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0
            && distance >= enemy.FireballMinDistance
            && distance <= enemy.FireballMaxDistance
            && Math.Abs(player.BoxBottom - enemy.BoxBottom) <= TileMap.TileSize
            && checkLineOfSight.Execute(
                from: new PixelPoint(X: enemy.BoxCentreX, Y: enemy.BoxBottom - enemy.FireballHeight),
                to: new PixelPoint(X: player.BoxCentreX, Y: player.BoxCentreY)
            );
    }
}
