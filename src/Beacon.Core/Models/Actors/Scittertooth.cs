namespace Beacon.Core.Models.Actors;

/// <summary>
/// A ground enemy. Position is its origin (its sprite frame's origin, between the feet) in pixels; the box is the shown
/// frame's hitbox (see <see cref="ActorSprite.BodyBox"/>). Its body is solid to the player and can be stomped. Only a hit on
/// its weak spot makes it recoil. It stands and paces, chases a player it can see, bites one up close, and is hurt and dies.
/// </summary>
public sealed class Scittertooth : IEnemy<Scittertooth>
{
    // The tuning properties below are set from scittertooth.stats.json (ParseScittertoothStats); the initial values only
    // stand in until it is loaded.

    /// <summary>Notices the player 10 tiles to each side.</summary>
    public int SightRangeX { get; set; } = 10 * TileMap.TileSize;

    /// <summary>Notices the player about 3 tiles above or below.</summary>
    public int SightRangeY { get; set; } = 3 * TileMap.TileSize;

    public int Health { get; set; } = 40;
    public int MaxHealth { get; set; } = 40;

    /// <summary>Hitpoints its bite deducts; set from <c>scittertooth.stats.json</c>.</summary>
    public int BiteDamage { get; set; } = 5;

    /// <summary>Hitpoints its fireball deducts; set from <c>scittertooth.stats.json</c>.</summary>
    public int FireballDamage { get; set; } = 4;

    /// <summary>It bites when the player's centre is this close (pixels, centre to centre); set from <c>scittertooth.stats.json</c>.</summary>
    public int BiteDistance { get; set; } = 28;

    /// <summary>Fixed steps it waits between the end of one bite and the start of the next; set from <c>scittertooth.stats.json</c>.</summary>
    public int BiteCooldownSteps { get; set; } = 60;

    /// <summary>Subpixels per fixed step its fireball flies at; set from <c>scittertooth.stats.json</c>.</summary>
    public int FireballSpeed { get; set; } = 1;

    /// <summary>Pixels above its feet the fireball flies at (its origin); set from <c>scittertooth.stats.json</c>.</summary>
    public int FireballHeight { get; set; }

    /// <summary>It shoots only when the player's centre is at least this far away (pixels, centre to centre); not scaled by the Dark Level.</summary>
    public int FireballMinDistance { get; set; } = 5 * TileMap.TileSize;

    /// <summary>It shoots only when the player's centre is at most this far away (pixels); not scaled by the Dark Level.</summary>
    public int FireballMaxDistance { get; set; } = 10 * TileMap.TileSize;

    /// <summary>Extra fixed steps it holds on the last frame before the open jaw, before the fireball leaves.</summary>
    public int FireballWindupSteps { get; set; }

    /// <summary>Fixed steps it waits after a shot before it may bite or shoot again.</summary>
    public int FireballCooldownSteps { get; set; }

    /// <summary>The fireball's sprite sheets, which each fireball it shoots carries.</summary>
    public IReadOnlyList<SpriteSheet> FireballSheets { get; set; } = [];

    /// <summary>Fixed steps of the windup's hold left; counted down by its Fireball state.</summary>
    public int FireballWindupStepsLeft { get; set; }

    /// <summary>Whether the current shot has already left its mouth, so a shot is shot once.</summary>
    public bool FireballReleased { get; set; }

    bool ICollidable.CollidesWithActors => !this.IsDead();

    /// <summary>The box while the sprite has no frame to show.</summary>
    private static readonly PixelRect DefaultBox = new(X: -9, Y: -28, Width: 18, Height: 28);

    private PixelRect Box => Sprite.BodyBox(facingLeft: FacingLeft, fallback: DefaultBox);
    public int Width => Box.Width;
    public int Height => Box.Height;
    public PixelPoint BoxOffset => new(X: Box.X, Y: Box.Y);

    /// <summary>Subpixels per fixed step; set from <c>scittertooth.stats.json</c>. Nil until it is loaded.</summary>
    public int MoveSpeed { get; set; }

    /// <summary>Subpixels per step its speed changes by, speeding up, slowing down and turning round.</summary>
    public int Acceleration { get; set; } = 1;

    /// <summary>The fewest and most fixed steps it stands for between paces.</summary>
    public int StandStepsMin { get; set; } = 60;
    public int StandStepsMax { get; set; } = 120;

    /// <summary>The fewest and most fixed steps it paces for.</summary>
    public int PaceStepsMin { get; set; } = 60;
    public int PaceStepsMax { get; set; } = 180;

    /// <summary>The way it is pacing (-1 left, 1 right), or 0 while it stands.</summary>
    public int PaceDirection { get; set; }

    /// <summary>Fixed steps left of the current stand or pace.</summary>
    public int PaceStepsLeft { get; set; }

    int IWalker.WalkSpeed => this.ScaleSpeed(MoveSpeed);

    // Only a weak spot hit hurts it into recoil: there is no pain chance.
    public double PainChance { get; set; }
    int IEnemy.AttackCooldownSteps => BiteCooldownSteps;

    public EnemyBehaviorState<Scittertooth>? CurrentState { get; set; }

    public EnemyBehaviorState<Scittertooth>? InitialState { get; set; }

    public void StepBehavior(RunBehavior runBehavior) => runBehavior.Execute(
        enemy: this,
        initial: InitialState ?? throw new InvalidOperationException("This Scittertooth has no state machine: its template gives it one.")
    );

    public void Revive()
    {
        CurrentState = null;
        PaceDirection = 0;
        PaceStepsLeft = 0;
        FireballWindupStepsLeft = 0;
        FireballReleased = false;
        this.ReviveAs(EnemyAnimations.Idle);
    }

    public void Respawn() => Revive();

    /// <summary>Stamina tuning is read from <c>scittertooth.stats.json</c>; until then it has none and every action is free.</summary>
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
    public float SpeedMultiplier { get; set; } = 1;
    public float SightMultiplier { get; set; } = 1;

    /// <summary>Sight multipliers by Dark Level that replace the shared ones; set from <c>scittertooth.stats.json</c>.</summary>
    public Dictionary<int, float> SightMultiplierByLevel { get; } = [];

    IReadOnlyDictionary<int, float> IEnemy.SightMultiplierByLevel => SightMultiplierByLevel;
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
