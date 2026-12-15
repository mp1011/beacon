namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Whether the JawBat may start a bite: its sheet has an Attack, it is within <see cref="JawBat.BiteRange"/> of the middle
/// of the player's box, its centre is above their head and its box is clear of theirs (so a bite that just connected does
/// not restart on top of them), and no solid tile is in the way.
/// </summary>
public sealed class CanJawBatBite(Player player, CheckLineOfSight checkLineOfSight)
{
    public bool Execute(IEnemy enemy)
    {
        var biteRange = ((JawBat)enemy).BiteRange;
        var target = new PixelPoint(player.BoxCentreX, player.BoxCentreY);
        var from = new PixelPoint(enemy.Position.X, enemy.Position.Y);
        var (across, down) = (target.X - from.X, target.Y - from.Y);

        return enemy.Sprite.FramesOf(EnemyAnimations.Attack).Count > 0
            && across * across + down * down <= biteRange * biteRange
            && from.Y < player.BoxTop
            && !enemy.Overlaps(player)
            && checkLineOfSight.Execute(from, to: target);
    }
}
