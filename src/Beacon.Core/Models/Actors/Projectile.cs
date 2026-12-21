namespace Beacon.Core.Models.Actors;

/// <summary>
/// Something shot that flies straight until it hits a solid tile or the player, then plays its impact animation once and is
/// removed. It knows nothing of who shot it: it carries its own speed, damage and sheet. Position is its sprite frame's
/// origin in pixels; the box is the shown frame's hitbox (see <see cref="ActorSprite.BodyBox"/>). It passes through enemies.
/// </summary>
public sealed class Projectile : IBounded, IMovable, IAnimated
{
    /// <summary>The box while the sprite has no frame to show.</summary>
    private static readonly PixelRect DefaultBox = new(X: -4, Y: -4, Width: 8, Height: 8);

    /// <summary>Hitpoints it deducts from the player it hits.</summary>
    public int Damage { get; init; }

    /// <summary>Whether it flies left (its art faces right, mirrored when this is set).</summary>
    public bool FacingLeft { get; init; }

    /// <summary>Whether it has hit something and is playing its impact: it no longer moves, hurts or collides.</summary>
    public bool IsExploding { get; private set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();

    private PixelRect Box => Sprite.BodyBox(facingLeft: FacingLeft, fallback: DefaultBox);
    public int Width => Box.Width;
    public int Height => Box.Height;
    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);

    /// <summary>Starts flying: the flying animation, looping, at <paramref name="speed"/> subpixels per step the way it faces.</summary>
    public void Launch(int speed)
    {
        Motion.Velocity.X = FacingLeft ? -speed : speed;
        Motion.Velocity.Y = 0;
        Start(ProjectileAnimations.Flying, loops: true);
    }

    /// <summary>Stops where it is and plays its impact once. Does nothing if it already has.</summary>
    public void Explode()
    {
        if (IsExploding)
        {
            return;
        }

        IsExploding = true;
        Motion.Velocity.X = 0;
        Motion.Velocity.Y = 0;
        Start(ProjectileAnimations.Impact, loops: false);
    }

    private void Start(string animation, bool loops)
    {
        Sprite.Animation = animation;
        Sprite.Frame = 0;
        Sprite.StepsOnFrame = 0;
        Sprite.Loops = loops;
        Sprite.HoldFrame = null;
        Sprite.Finished = false;
    }
}
