namespace Beacon.Core.Models.Actors;

/// <summary>
/// The first enemy. Position is its origin (its sprite frame's origin, between the feet) in pixels; the hitbox hangs from
/// it by <see cref="BoxOffset"/>. Unlike the player it owns its sprite, and its box is fitted to the sprite when it loads.
/// </summary>
public sealed class Orc : IEnemy<Orc>
{
    // The tuning properties below are set from orc.stats.json (ParseOrcStats); the initial values only stand in until it is loaded.

    /// <summary>Subpixels per fixed step (45 px per second).</summary>
    public int MoveSpeed { get; set; } = 191;

    /// <summary>Notices the player 6 tiles to each side.</summary>
    public int AggroRangeX { get; set; } = 6 * TileMap.TileSize;

    /// <summary>Notices the player about 2 tiles above or below.</summary>
    public int AggroRangeY { get; set; } = 2 * TileMap.TileSize;

    /// <summary>Stops chasing and swings this close (centre to centre): 1.5 tiles.</summary>
    public int AttackDistance { get; set; } = TileMap.TileSize * 3 / 2;

    /// <summary>Fixed steps it waits between the end of one swing and the start of the next.</summary>
    public int SwingCooldownSteps { get; set; } = 15;

    public double PainChance { get; set; } = 0.2;

    /// <summary>Set from <c>orc.stats.json</c> (<c>ParseOrcStats</c>); the initial values only stand in until it is loaded.</summary>
    public int Health { get; set; } = 50;
    public int MaxHealth { get; set; } = 50;

    /// <summary>Hitpoints one of its swings deducts; set from <c>orc.stats.json</c>.</summary>
    public int DamageStrength { get; set; } = 6;

    /// <summary>Before a sprite sheet sets them: the idle frame's hitbox.</summary>
    bool ICollidable.CollidesWithActors => !this.IsDead();

    public int Width { get; set; } = 20;
    public int Height { get; set; } = 38;
    public PixelPoint BoxOffset { get; set; } = new(X: -10, Y: -38);
    int IWalker.WalkSpeed => MoveSpeed;

    int IEnemy.SightRangeX => AggroRangeX;
    int IEnemy.SightRangeY => AggroRangeY;
    int IEnemy.AttackCooldownSteps => SwingCooldownSteps;

    public EnemyBehaviorState<Orc>? CurrentState { get; set; }

    /// <summary>Stamina tuning is read from <c>orc.stats.json</c> (<c>ParseOrcStats</c>); until then it has none and every action is free.</summary>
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
