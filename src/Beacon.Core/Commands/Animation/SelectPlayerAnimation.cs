namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Plays Walk while the player is moving horizontally and Idle otherwise. A change starts the new animation on its
/// first frame. Run it after the physics, which zeroes the velocity of a player stopped by a wall.
/// </summary>
public sealed class SelectPlayerAnimation(Player player, ActorSprite sprite)
{
    public void Execute()
    {
        var animation = player.Velocity.X != 0 ? PlayerAnimations.Walk : PlayerAnimations.Idle;
        if (sprite.Animation == animation)
        {
            return;
        }

        sprite.Animation = animation;
        sprite.Frame = 0;
        sprite.StepsOnFrame = 0;
    }
}
