namespace Beacon.Core.Models.Actors;

/// <summary>
/// A flying enemy. Position is its origin, the centre of its body, in pixels; the hitbox hangs from it by
/// <see cref="BoxOffset"/>. It flies: gravity pulls it down and its flaps push it up (<c>FlapJawBat</c>). It chases the
/// player and bites them, recoils from tiles it flies into and from hits, and dies when its health runs out. It owns its sprite, and its box is fitted to the sprite when it loads.
/// </summary>
public sealed class JawBat : IEnemy, ITargetSeeker
{
    /// <summary>Index of the Flying frame on which a flap lifts it.</summary>
    public const int FlapFrame = 2;

    /// <summary>
    /// The upward speed a flap gives it, in subpixels per fixed step (about 128 px per second): it rises about 9 px.
    /// It replaces the vertical speed rather than adding to it. A flap cycle of 4 frames then holds its height at 4
    /// steps a frame, sinks at more (about 60 px per second at the slowest) and climbs at fewer (about the same at the
    /// fastest).
    /// </summary>
    public const int FlapBoost = 544;

    /// <summary>Fixed steps per Flying frame: at its fastest flap, level with its target, and at its slowest.</summary>
    public const int MinFlapDuration = 2;
    public const int HoverFlapDuration = 4;
    public const int MaxFlapDuration = 6;

    /// <summary>Each this many pixels below (above) its target shortens (lengthens) a Flying frame by one step.</summary>
    public const int PixelsPerFlapStep = 4;

    /// <summary>Its sideways speed in subpixels per fixed step (15 px per second).</summary>
    public const int DriftSpeed = 64;

    /// <summary>How far to each side of home it drifts while idle: 1.5 tiles.</summary>
    public const int DriftRange = TileMap.TileSize * 3 / 2;

    /// <summary>Its sideways speed while chasing, in subpixels per fixed step (60 px per second).</summary>
    public const int ChasingSpeed = 256;

    /// <summary>While chasing it flies this far above the player's position (their feet): 2.5 tiles.</summary>
    public const int HeightAbovePlayer = TileMap.TileSize * 5 / 2;

    /// <summary>While chasing it aims at most this far to the player's side: 1.5 tiles.</summary>
    public const int OffsetBesidePlayer = TileMap.TileSize * 3 / 2;

    /// <summary>Notices the player 7 tiles to each side.</summary>
    public const int AggroRangeX = 7 * TileMap.TileSize;

    /// <summary>Notices the player 5 tiles above or below, so that hovering over them stays well within it.</summary>
    public const int AggroRangeY = 5 * TileMap.TileSize;

    /// <summary>Hitpoints it spawns with, and can hold.</summary>
    public const int Hitpoints = 20;

    /// <summary>It bites from within this distance of the middle of the player's box: 3 tiles.</summary>
    public const int BiteRange = TileMap.TileSize * 3;

    /// <summary>The upward speed it starts a bite with, in subpixels per fixed step: it hops about 8 px.</summary>
    public const int BiteHop = 512;

    /// <summary>Its sideways speed while biting, in subpixels per fixed step (90 px per second).</summary>
    public const int BitingSpeed = 384;

    /// <summary>Fixed steps per Attack frame, short so that the jaws are open early in the dive.</summary>
    public const int BiteFrameDuration = 4;

    /// <summary>Index of the Attack frame it holds for the dive.</summary>
    public const int BiteHoldFrame = 2;

    /// <summary>Hitpoints a bite deducts.</summary>
    public const int BiteDamage = 4;

    /// <summary>The upward speed a bump bounces it with, in subpixels per fixed step: it rises about 18 px.</summary>
    public const int BumpBounce = 768;

    /// <summary>Recovering from a bump or a bite, it climbs until it is this far above the ground: 3 tiles.</summary>
    public const int RecoverHeight = TileMap.TileSize * 3;

    public PixelPoint HomePosition { get; set; }
    public PixelPoint TargetPosition { get; set; }
    int ITargetSeeker.IdleDriftRange => DriftRange;
    int ITargetSeeker.ChaseHeight => HeightAbovePlayer;
    int ITargetSeeker.ChaseReach => OffsetBesidePlayer;
    int ITargetSeeker.ChaseSpeed => ChasingSpeed;
    int IWalker.WalkSpeed => DriftSpeed;

    /// <summary>Whether the current showing of <see cref="FlapFrame"/> has already lifted it.</summary>
    public bool HasFlapped { get; set; }

    public EnemyBehaviorState? CurrentState { get; set; }

    public int Health { get; set; } = Hitpoints;
    public int MaxHealth => Hitpoints;

    int IEnemy.SightRangeX => AggroRangeX;
    int IEnemy.SightRangeY => AggroRangeY;

    // Every hit hurts it and the bounce is straight up, so it has no pain chance or kickback; its bite has no cooldown,
    // and no action of its costs stamina.
    int IEnemy.AttackCooldownSteps => 0;
    public double PainChance { get; set; }
    public int PendingKnockbackDirection { get; set; }
    public int KnockbackStepsLeft { get; set; }
    public int AttackCooldownStepsLeft { get; set; }
    public bool AttackHitRegistered { get; set; }
    public int MaxStamina { get; set; }
    public int StaminaRecoveryPerSecond { get; set; }
    public Dictionary<string, int> StaminaCosts { get; } = [];
    public int Stamina { get; set; }
    public int StaminaLimit { get; set; }
    public int StaminaRecoveryProgress { get; set; }

    /// <summary>It passes through the other actors, and they through it.</summary>
    bool ICollidable.CollidesWithActors => false;

    /// <summary>Before a sprite sheet sets them: a 12x12 box around the position.</summary>
    public int Width { get; set; } = 12;
    public int Height { get; set; } = 12;
    public PixelPoint BoxOffset { get; set; } = new(X: -6, Y: -6);

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
