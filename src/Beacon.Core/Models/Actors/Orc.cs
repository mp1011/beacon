namespace Beacon.Core.Models.Actors;

/// <summary>
/// The first enemy. Position is its origin (its sprite frame's origin, between the feet) in pixels; the hitbox hangs from
/// it by <see cref="BoxOffset"/>. Unlike the player it owns its sprite, and its box is fitted to the sprite when it loads.
/// </summary>
public sealed class Orc : IEnemy
{
    /// <summary>Subpixels per fixed step (45 px per second).</summary>
    public const int MoveSpeed = 191;

    /// <summary>Notices the player 6 tiles to each side.</summary>
    public const int AggroRangeX = 6 * TileMap.TileSize;

    /// <summary>Notices the player about 2 tiles above or below.</summary>
    public const int AggroRangeY = 2 * TileMap.TileSize;

    /// <summary>Stops chasing and swings this close (centre to centre): 1.5 tiles.</summary>
    public const int AttackDistance = TileMap.TileSize * 3 / 2;

    /// <summary>Fixed steps it waits between the end of one swing and the start of the next.</summary>
    public const int SwingCooldownSteps = 15;

    /// <summary>Hitpoints it spawns with, and can hold.</summary>
    public const int Hitpoints = 50;

    /// <summary>The <see cref="PainChance"/> it spawns with.</summary>
    public const double DefaultPainChance = 0.2;

    public double PainChance { get; set; } = DefaultPainChance;

    public int Health { get; set; } = Hitpoints;
    public int MaxHealth => Hitpoints;

    /// <summary>Hitpoints one of its swings deducts.</summary>
    public int DamageStrength => 6;

    /// <summary>Before a sprite sheet sets them: the idle frame's hitbox.</summary>
    bool ICollidable.CollidesWithActors => !this.IsDead();

    public int Width { get; set; } = 20;
    public int Height { get; set; } = 38;
    public PixelPoint BoxOffset { get; set; } = new(X: -10, Y: -38);
    int IWalker.WalkSpeed => MoveSpeed;

    int IEnemy.SightRangeX => AggroRangeX;
    int IEnemy.SightRangeY => AggroRangeY;
    int IEnemy.AttackCooldownSteps => SwingCooldownSteps;

    public EnemyBehaviorState? CurrentState { get; set; }

    /// <summary>Stamina tuning is read from <c>orc.stamina.json</c> (<c>ParseEnemyStamina</c>); until then it has none and every action is free.</summary>
    public int MaxStamina { get; set; }
    public int StaminaRecoveryPerSecond { get; set; }
    public Dictionary<string, int> StaminaCosts { get; } = [];
    public int Stamina { get; set; }
    public int StaminaLimit { get; set; }
    public int StaminaRecoveryProgress { get; set; }

    public int PendingKnockbackDirection { get; set; }
    public int KnockbackStepsLeft { get; set; }
    public int AttackCooldownStepsLeft { get; set; }
    public bool AttackHitRegistered { get; set; }
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
