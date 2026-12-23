namespace Beacon.Core.Commands.Animation;

/// <summary>
/// Picks the player's animation. Hurt (see <see cref="HurtPlayerWithOrcAttack"/>) plays through once first, dropping any attack press. An attack, started by the attack key, plays through once: CrouchAttack if crouching,
/// Attack otherwise. Failing that: in the air, Jump (from its first frame after a jump, held on frame 3/4 after walking
/// off an edge or reaching the top). On the ground: Turn, once, whenever the facing changes; then Crouch, held on frame
/// 3/4, while crouching; otherwise Walk while moving horizontally and Idle. Landing and standing up show the last Jump or
/// Crouch frame once. A change starts the new animation on its first frame. Run it after the physics, which
/// zeroes the velocity of a player stopped by a wall.
/// </summary>
public sealed class SelectPlayerAnimation(Player player, ActorSprite sprite, InputState input)
{
    /// <summary>The Jump frame shown in the air: 3/4.</summary>
    public const int AirborneFrame = 2;

    /// <summary>The Jump frame shown on landing: 4/4.</summary>
    public const int LandingFrame = 3;

    /// <summary>The Crouch frame held while crouched: 3/4.</summary>
    public const int CrouchedFrame = 2;

    /// <summary>The Crouch frame shown on standing up: 4/4.</summary>
    public const int StandingUpFrame = 3;

    public void Execute()
    {
        var attackPressed = input.AttackPressed;
        input.AttackPressed = false;
        var turned = player.TurnPending;
        player.TurnPending = false;

        if (sprite.Animation == PlayerAnimations.Hurt && !sprite.Finished)
        {
            // Hurt plays through; a key pressed meanwhile is dropped.
            return;
        }

        if (sprite.Animation is PlayerAnimations.Attack or PlayerAnimations.CrouchAttack)
        {
            if (!sprite.Finished)
            {
                return;
            }
        }
        else if (attackPressed)
        {
            player.EnemiesHitBySwing.Clear();
            player.AttackedFromGround = player.Collision.IsGrounded;
            Play(animation: player.IsCrouching ? PlayerAnimations.CrouchAttack : PlayerAnimations.Attack, loops: false);
            return;
        }

        if (!player.Collision.IsGrounded)
        {
            SelectAirborne();
        }
        else if (turned)
        {
            Play(PlayerAnimations.Turn, loops: false);
            sprite.MirrorOverride = !player.FacingLeft;
        }
        else if (sprite.Animation == PlayerAnimations.Turn && !sprite.Finished)
        {
            return;
        }
        else if (player.IsCrouching)
        {
            SelectCrouching();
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

    private void SelectCrouching()
    {
        if (sprite.Animation == PlayerAnimations.Crouch && sprite.HoldFrame is not null)
        {
            return;
        }

        // After a crouch attack the player is already down.
        var alreadyDown = sprite.Animation == PlayerAnimations.CrouchAttack;
        Play(PlayerAnimations.Crouch, loops: false, holdFrame: CrouchedFrame, frame: alreadyDown ? CrouchedFrame : 0);
    }

    private void SelectGrounded()
    {
        var walking = player.Velocity.X != 0;

        if (sprite.Animation == PlayerAnimations.Jump && sprite.HoldFrame is not null)
        {
            Play(PlayerAnimations.Jump, loops: false, frame: LandingFrame);
            return;
        }

        if (sprite.Animation == PlayerAnimations.Crouch && sprite.HoldFrame is not null)
        {
            Play(PlayerAnimations.Crouch, loops: false, frame: StandingUpFrame);
            return;
        }

        // The landing or standing-up frame plays out, unless the player walks on.
        if (sprite.Animation is PlayerAnimations.Jump or PlayerAnimations.Crouch && !sprite.Finished && !walking)
        {
            return;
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
        sprite.MirrorOverride = null;
    }
}
