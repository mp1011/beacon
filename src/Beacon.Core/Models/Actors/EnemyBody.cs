namespace Beacon.Core.Models.Actors;

/// <summary>
/// The state every enemy kind carries as it plays, whatever its tuning and behavior: what <see cref="IEnemy"/> reads and
/// writes, and where it is and what it shows.
/// </summary>
public abstract class EnemyBody
{
    /// <summary>Stamina tuning is read from the kind's stats file; until then it has none and every action is free.</summary>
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

    /// <summary>Whether it faces left (its art is drawn facing right, mirrored when this is set).</summary>
    public bool FacingLeft { get; set; }

    public ActorSprite Sprite { get; } = new();
    public IntVector Position { get; } = new();
    public Motion Motion { get; } = new();
    public Collision Collision { get; } = new();
}
