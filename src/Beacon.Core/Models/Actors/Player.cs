namespace Beacon.Core.Models.Actors;

/// <summary>
/// Position is the player's origin (its sprite frame's origin, between the feet) in pixels; the box is the shown frame's
/// hitbox (see <see cref="ActorSprite.BodyBox"/>). Velocity is in subpixels per fixed step.
/// </summary>
public sealed class Player : IWalker, IJumper, IAnimated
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

    /// <summary>Whether the latest attack started on the ground: the player brakes for the swing.</summary>
    public bool AttackedFromGround { get; set; }

    /// <summary>The enemies, of any kind, the current attack has already hurt, so one swing hits each once. Cleared when an attack starts.</summary>
    public HashSet<IEnemy> EnemiesHitBySwing { get; } = [];

    /// <summary>Hitpoints one of the player's attacks deducts. Their own hitpoints are in <see cref="PlayerVitals"/>.</summary>
    public int DamageStrength => 10;

    /// <summary>The box while the sprite has no frame to show: its bottom-centre is on the position.</summary>
    private static readonly PixelRect DefaultBox = new(X: -6, Y: -24, Width: 12, Height: 24);

    private PixelRect Box => Sprite.BodyBox(facingLeft: FacingLeft, fallback: DefaultBox);
    public int Width => Box.Width;
    public int Height => Box.Height;
    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);

    /// <summary>The sprite art faces right, so facing left mirrors it.</summary>
    public bool FacingLeft { get; set; }

    /// <summary>A change of facing that the animation has not consumed yet.</summary>
    public bool TurnPending { get; set; }

    int IWalker.WalkSpeed => MoveSpeed;
    int IJumper.JumpHeight => JumpHeight;

    public ActorSprite Sprite { get; } = new();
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
