namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Picks the player's animation. An attack, started by the attack key, plays through once. Otherwise: in the air, Jump
/// (from its first frame after a jump, held on frame 3/4 after walking off an edge or reaching the top); on landing,
/// the last Jump frame once; on the ground, Walk while moving horizontally and Idle otherwise. A change starts the new
/// animation on its first frame. Run it after the physics, which zeroes the velocity of a player stopped by a wall.
/// </summary>
public sealed class SelectPlayerAnimation(Player player, ActorSprite sprite, InputState input)
{
    /// <summary>The Jump frame shown in the air: 3/4.</summary>
    public const int AirborneFrame = 2;

    /// <summary>The Jump frame shown on landing: 4/4.</summary>
    public const int LandingFrame = 3;

    public void Execute()
    {
        var attackPressed = input.AttackPressed;
        input.AttackPressed = false;

        if (sprite.Animation == PlayerAnimations.Attack)
        {
            if (!sprite.Finished)
            {
                return;
            }
        }
        else if (attackPressed)
        {
            Play(PlayerAnimations.Attack, loops: false);
            return;
        }

        if (!player.Collision.IsGrounded)
        {
            SelectAirborne();
        }
        else
        {
            SelectGrounded();
        }
    }

    private void SelectAirborne()
    {
        if (sprite.Animation == PlayerAnimations.Jump && sprite.HoldFrame is not null)
        {
            return;
        }

        // Rising means a jump just launched; otherwise the player walked off an edge, or fell out of an attack.
        var rising = player.Velocity.Y < 0;
        Play(PlayerAnimations.Jump, loops: false, holdFrame: AirborneFrame, frame: rising ? 0 : AirborneFrame);
    }

    private void SelectGrounded()
    {
        var walking = player.Velocity.X != 0;
        if (sprite.Animation == PlayerAnimations.Jump)
        {
            if (sprite.HoldFrame is not null)
            {
                Play(PlayerAnimations.Jump, loops: false, frame: LandingFrame);
                return;
            }

            // The landing frame plays out, unless the player walks on.
            if (!sprite.Finished && !walking)
            {
                return;
            }
        }

        Play(walking ? PlayerAnimations.Walk : PlayerAnimations.Idle);
    }

    private void Play(string animation, bool loops = true, int? holdFrame = null, int frame = 0)
    {
        if (sprite.Animation == animation && sprite.Loops && loops && holdFrame is null)
        {
            return;
        }

        sprite.Animation = animation;
        sprite.Frame = frame;
        sprite.StepsOnFrame = 0;
        sprite.Loops = loops;
        sprite.HoldFrame = holdFrame;
        sprite.Finished = false;
    }
}
