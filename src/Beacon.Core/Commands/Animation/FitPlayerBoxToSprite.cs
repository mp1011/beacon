namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Hangs the player's box from its position the way the sprite's first Idle frame hangs its hitbox from its origin, scaled
/// to world pixels. One box for every frame, so the animation never moves the body into a wall.
/// </summary>
public sealed class FitPlayerBoxToSprite(Player player, ActorSprite sprite)
{
    public void Execute()
    {
        var idle = sprite.FramesOf(PlayerAnimations.Idle);
        if (idle.Count == 0)
        {
            return;
        }

        var frame = idle[0];
        player.RightFacingBoxOffset = new PixelPoint(
            X: (int)Math.Round((double)(frame.Hitbox.X - frame.Origin.X) * player.Width / frame.Hitbox.Width),
            Y: (int)Math.Round((double)(frame.Hitbox.Y - frame.Origin.Y) * player.Height / frame.Hitbox.Height)
        );
    }
}
