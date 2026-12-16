namespace Beacon.Core.Models.Actors;

/// <summary>
/// A flying enemy. Position is its origin, the centre of its body, in pixels; the box is the shown frame's
/// hitbox (see <see cref="ActorSprite.BodyBox"/>). It flies: gravity pulls it down and its flaps push it up (<see cref="FlapWings"/>). It chases the
/// player and bites them, recoils from tiles it flies into and from hits, and dies when its health runs out.
/// </summary>
public sealed class JawBat : IEnemy<JawBat>, IFlyer
{
    // The tuning properties below are set from jawbat.stats.json (ParseJawBatStats); the initial values only stand in until
    // it is loaded. The frame indices stay constants: they belong to the sprite sheet.

    /// <summary>Index of the Flying frame on which a flap lifts it.</summary>
    public const int FlapFrame = 2;

    /// <summary>
    /// The upward speed a flap gives it, in subpixels per fixed step (about 128 px per second): it rises about 9 px.
    /// It replaces the vertical speed rather than adding to it. A flap cycle of 4 frames then holds its height at 4
    /// steps a frame, sinks at more (about 60 px per second at the slowest) and climbs at fewer (about the same at the
    /// fastest).
    /// </summary>
    public int FlapBoost { get; set; } = 544;

    /// <summary>Fixed steps per Flying frame: at its fastest flap, level with its target, and at its slowest.</summary>
    public int MinFlapDuration { get; set; } = 2;
    public int HoverFlapDuration { get; set; } = 4;
    public int MaxFlapDuration { get; set; } = 6;

    /// <summary>Each this many pixels below (above) its target shortens (lengthens) a Flying frame by one step.</summary>
    public int PixelsPerFlapStep { get; set; } = 4;

    /// <summary>Its sideways speed in subpixels per fixed step (15 px per second).</summary>
    public int DriftSpeed { get; set; } = 64;

    /// <summary>How far to each side of home it drifts while idle: 1.5 tiles.</summary>
    public int DriftRange { get; set; } = TileMap.TileSize * 3 / 2;

    /// <summary>Its sideways speed while chasing, in subpixels per fixed step (60 px per second).</summary>
    public int ChasingSpeed { get; set; } = 256;

    /// <summary>While chasing it flies this far above the player's position (their feet): 2.5 tiles.</summary>
    public int HeightAbovePlayer { get; set; } = TileMap.TileSize * 5 / 2;

    /// <summary>While chasing it aims at most this far to the player's side: 1.5 tiles.</summary>
    public int OffsetBesidePlayer { get; set; } = TileMap.TileSize * 3 / 2;

    /// <summary>Notices the player 7 tiles to each side.</summary>
    public int AggroRangeX { get; set; } = 7 * TileMap.TileSize;

    /// <summary>Notices the player 5 tiles above or below, so that hovering over them stays well within it.</summary>
    public int AggroRangeY { get; set; } = 5 * TileMap.TileSize;

    /// <summary>It bites from within this distance of the middle of the player's box: 3 tiles.</summary>
    public int BiteRange { get; set; } = TileMap.TileSize * 3;

    /// <summary>The upward speed it starts a bite with, in subpixels per fixed step: it hops about 8 px.</summary>
    public int BiteHop { get; set; } = 512;

    /// <summary>Its sideways speed while biting, in subpixels per fixed step (90 px per second).</summary>
    public int BitingSpeed { get; set; } = 384;

    /// <summary>Fixed steps per Attack frame, short so that the jaws are open early in the dive.</summary>
    public const int BiteFrameDuration = 4;

    /// <summary>Index of the Attack frame it holds for the dive.</summary>
    public const int BiteHoldFrame = 2;

    /// <summary>The upward speed a bump bounces it with, in subpixels per fixed step: it rises about 18 px.</summary>
    public int BumpBounce { get; set; } = 768;

    /// <summary>Recovering from a bump or a bite, it climbs until it is this far above the ground: 3 tiles.</summary>
    public int RecoverHeight { get; set; } = TileMap.TileSize * 3;

    public PixelPoint HomePosition { get; set; }
    public PixelPoint TargetPosition { get; set; }
    int ITargetSeeker.IdleDriftRange => DriftRange;
    int ITargetSeeker.ChaseHeight => HeightAbovePlayer;
    int ITargetSeeker.ChaseReach => OffsetBesidePlayer;
    int ITargetSeeker.ChaseSpeed => this.ScaleSpeed(ChasingSpeed);
    int IWalker.WalkSpeed => this.ScaleSpeed(DriftSpeed);
    int IFlyer.FlapFrame => FlapFrame;

    /// <summary>Whether the current showing of <see cref="FlapFrame"/> has already lifted it.</summary>
    public bool HasFlapped { get; set; }

    public EnemyBehaviorState<JawBat>? CurrentState { get; set; }

    public EnemyBehaviorState<JawBat>? InitialState { get; set; }

    public void StepBehavior(RunBehavior runBehavior) => runBehavior.Execute(
        enemy: this,
        initial: InitialState ?? throw new InvalidOperationException("This JawBat has no state machine: its template gives it one.")
    );

    public void Revive()
    {
        CurrentState = null;
        HasFlapped = false;
        this.ReviveAs(EnemyAnimations.Flying);
    }

    /// <summary>
    /// It died lying on the ground, where it cannot hover: it takes off with a flap, and its home becomes the spot
    /// <see cref="RecoverHeight"/> above.
    /// </summary>
    public void Respawn()
    {
        Revive();
        HomePosition = new PixelPoint(X: Position.X, Y: Position.Y - RecoverHeight);
        TargetPosition = HomePosition;
        this.Velocity.Y = -FlapBoost;
    }

    /// <summary>Set from <c>jawbat.stats.json</c> (<c>ParseJawBatStats</c>); the initial values only stand in until it is loaded.</summary>
    public int Health { get; set; } = 20;
    public int MaxHealth { get; set; } = 20;

    /// <summary>Hitpoints a bite deducts; set from <c>jawbat.stats.json</c>.</summary>
    public int BiteDamage { get; set; } = 4;

    bool IEnemy.Flies => true;
    int IEnemy.SightRangeX => AggroRangeX;
    int IEnemy.SightRangeY => AggroRangeY;

    // Every hit hurts it and the bounce is straight up, so it has no pain chance or kickback; its bite has no cooldown,
    // and its stamina tuning comes from jawbat.stats.json.
    int IEnemy.AttackCooldownSteps => 0;
    public double PainChance { get; set; }
    public int PendingKnockbackDirection { get; set; }
    public int KnockbackStepsLeft { get; set; }
    public int AttackCooldownStepsLeft { get; set; }
    public bool AttackHitRegistered { get; set; }
    public float SpeedMultiplier { get; set; } = 1;
    public float SightMultiplier { get; set; } = 1;
    public int MaxStamina { get; set; }
    public int StaminaRecoveryPerSecond { get; set; }
    public Dictionary<string, int> StaminaCosts { get; } = [];
    public int Stamina { get; set; }
    public int StaminaLimit { get; set; }
    public int StaminaRecoveryProgress { get; set; }

    /// <summary>It passes through the other actors, and they through it.</summary>
    bool ICollidable.CollidesWithActors => false;

    /// <summary>The box while the sprite has no frame to show: 12x12 around the position.</summary>
    private static readonly PixelRect DefaultBox = new(X: -6, Y: -6, Width: 12, Height: 12);

    private PixelRect Box => Sprite.BodyBox(facingLeft: FacingLeft, fallback: DefaultBox);
    public int Width => Box.Width;
    public int Height => Box.Height;
    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
