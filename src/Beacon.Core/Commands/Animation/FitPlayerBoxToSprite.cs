namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Hangs the player's box from its position the way the sprite's first frame hangs its hitbox from its origin, scaled
/// to world pixels. One box for every frame, so the animation never moves the body into a wall.
/// </summary>
public sealed class FitPlayerBoxToSprite(Player player, PlayerSprite sprite)
{
    public void Execute()
    {
        if (sprite.Frames.Count == 0)
        {
            return;
        }

        var frame = sprite.Frames[0];
        player.BoxOffset = new PixelPoint(
            (int)Math.Round((double)(frame.Hitbox.X - frame.Origin.X) * player.Width / frame.Hitbox.Width),
            (int)Math.Round((double)(frame.Hitbox.Y - frame.Origin.Y) * player.Height / frame.Hitbox.Height));
    }
}
