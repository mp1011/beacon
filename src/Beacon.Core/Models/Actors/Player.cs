namespace Beacon.Core.Models.Actors;

/// <summary>
/// Position is the player's origin (its sprite frame's origin, between the feet) in pixels; the hitbox hangs from it by
/// <see cref="BoxOffset"/>. Velocity is in subpixels per fixed step.
/// </summary>
public sealed class Player : IWalker, IJumper
{
    // The tuning properties below are set from player.stats.json (ParsePlayerStats); the initial values only stand in until it is loaded.

    /// <summary>Subpixels per fixed step: about 1.5 px, or 90 px per second.</summary>
    public int MoveSpeed { get; set; } = 383;

    /// <summary>Apex of a jump above the ground, in pixels. Clears a four-tile step.</summary>
    public int JumpHeight { get; set; } = 68;

    /// <summary>Subpixels per fixed step, gained each step while a direction is held: full speed in 8 steps.</summary>
    public int Acceleration { get; set; } = 48;

    /// <summary>Subpixels per fixed step, lost each step while stopping or turning around: 6 steps from full speed.</summary>
    public int Deceleration { get; set; } = 64;

    /// <summary>
    /// The fastest the player keeps rising once the jump key is up, in subpixels per fixed step. A tapped jump rises
    /// about 17 px, which still clears a one-tile step.
    /// </summary>
    public int ReleasedJumpSpeed { get; set; } = 768;

    /// <summary>Fixed steps after leaving the ground in which a jump is still accepted.</summary>
    public int CoyoteSteps { get; set; } = 6;

    /// <summary>Fixed steps before landing in which a jump press is still remembered.</summary>
    public int JumpBufferSteps { get; set; } = 6;

    /// <summary>Subpixels per fixed step, each way, of the bounce off a stomped enemy: about 30 px up.</summary>
    public int StompBounceSpeed { get; set; } = 1024;

    /// <summary>Hitpoints landing on an enemy deducts.</summary>
    public int StompDamage { get; set; } = 1;

    /// <summary>
    /// Which way a bounce off a stomped enemy is carrying the player (-1 left, 1 right), or 0 when not bouncing. It lasts
    /// until they land.
    /// </summary>
    public int StompBounceDirection { get; set; }

    /// <summary>Steps left in which an airborne player may still jump, having walked off the ground.</summary>
    public int CoyoteStepsLeft { get; set; }

    /// <summary>Steps left in which a jump press that could not be used yet is still remembered.</summary>
    public int JumpBufferStepsLeft { get; set; }

    /// <summary>Crouching players cannot walk or jump, but can turn.</summary>
    public bool IsCrouching { get; set; }

    /// <summary>Whether the current attack has already hurt the orc, so one swing hits once. Cleared when an attack starts.</summary>
    public bool AttackHitRegistered { get; set; }

    /// <summary>As <see cref="AttackHitRegistered"/>, for the JawBat, so that one swing can hit both enemies.</summary>
    public bool AttackHitJawBatRegistered { get; set; }

    /// <summary>Hitpoints one of the player's attacks deducts. Their own hitpoints are in <see cref="PlayerVitals"/>.</summary>
    public int DamageStrength => 10;

    public int Width => 12;
    public int Height => 24;

    /// <summary>Before a sprite sheet sets it: the box's bottom-centre is on the position.</summary>
    public static readonly PixelPoint DefaultBoxOffset = new(X: -6, Y: -24);

    /// <summary>The box offset while facing right. Set from the sprite sheet's hitbox and origin when the sheet loads.</summary>
    public PixelPoint RightFacingBoxOffset { get; set; } = DefaultBoxOffset;

    /// <summary>The sprite art faces right, so facing left mirrors it.</summary>
    public bool FacingLeft { get; set; }

    /// <summary>A change of facing that the animation has not consumed yet.</summary>
    public bool TurnPending { get; set; }

    /// <summary><see cref="RightFacingBoxOffset"/>, mirrored about the position while facing left.</summary>
    public PixelPoint BoxOffset => FacingLeft
        ? RightFacingBoxOffset with { X = -(RightFacingBoxOffset.X + Width) }
        : RightFacingBoxOffset;
    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();

    /// <summary>
    /// Bounces up and away from the centre of a stomped enemy (backwards if dead centre), or the other way if already
    /// bouncing, so a wall cannot keep them there.
    /// </summary>
    public void BounceOffStomped(int enemyCentreX)
    {
        StompBounceDirection = BounceDirection(enemyCentreX);
        Motion.Velocity.X = StompBounceDirection * MoveSpeed;
        Motion.Velocity.Y = -StompBounceSpeed;
        Collision.IsGrounded = false;
        CoyoteStepsLeft = 0;
    }

    private int BounceDirection(int enemyCentreX)
    {
        if (StompBounceDirection != 0)
        {
            return -StompBounceDirection;
        }

        var away = Math.Sign(((IBounded)this).BoxCentreX - enemyCentreX);
        return away != 0 ? away : FacingLeft ? 1 : -1;
    }
}
