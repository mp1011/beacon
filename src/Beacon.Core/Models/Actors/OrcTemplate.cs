namespace Beacon.Core.Models.Actors;

/// <summary>
/// What every orc of the level starts as: the stats and sprite sheets loaded at startup (see <see cref="ParseOrcStats"/>).
/// <see cref="SpawnActors"/> asks it for each orc, so the sheet is parsed and the texture loaded once.
/// </summary>
public sealed class OrcTemplate : IEnemyTemplate
{
    /// <summary>The orc the loaders write onto. It is never in the level.</summary>
    public Orc Prototype { get; } = new();

    public IReadOnlyList<SpriteSheet> Sheets => Prototype.Sprite.Sheets;

    public void Spawn(EnemyRoster roster, TileCoordinate tile, PlaceOnTile placeOnTile)
    {
        var orc = Create();
        placeOnTile.Execute(body: orc, tile);
        orc.Stamina = orc.MaxStamina;
        roster.Orcs.Add(orc);
    }

    /// <summary>A new orc with the prototype's stats, sprite sheets and state machine, at full health, with nothing under way.</summary>
    public Orc Create()
    {
        var source = Prototype;
        var orc = new Orc
        {
            MoveSpeed = source.MoveSpeed,
            AggroRangeX = source.AggroRangeX,
            AggroRangeY = source.AggroRangeY,
            AttackDistance = source.AttackDistance,
            SwingCooldownSteps = source.SwingCooldownSteps,
            PainChance = source.PainChance,
            MaxHealth = source.MaxHealth,
            Health = source.MaxHealth,
            DamageStrength = source.DamageStrength,
            MaxStamina = source.MaxStamina,
            StaminaRecoveryPerSecond = source.StaminaRecoveryPerSecond,
            InitialState = source.InitialState,
        };
        foreach (var (action, cost) in source.StaminaCosts)
        {
            orc.StaminaCosts[action] = cost;
        }

        orc.Sprite.Sheets = source.Sprite.Sheets;
        orc.Sprite.Animation = EnemyAnimations.Idle;
        return orc;
    }
}
