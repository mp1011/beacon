namespace Beacon.Core.Models.Actors;

/// <summary>
/// What every Scittertooth of the level starts as: the stats and sprite sheet loaded at startup (see
/// <see cref="ParseScittertoothStats"/>). <see cref="SpawnActors"/> asks it for each one, so the sheet is parsed and the texture loaded once.
/// </summary>
public sealed class ScittertoothTemplate : IEnemyTemplate
{
    /// <summary>The Scittertooth the loaders write onto. It is never in the level.</summary>
    public Scittertooth Prototype { get; } = new();

    public IReadOnlyList<SpriteSheet> Sheets => [.. Prototype.Sprite.Sheets, .. Prototype.FireballSheets];

    public void Spawn(EnemyRoster roster, TileCoordinate tile, PlaceOnTile placeOnTile)
    {
        var scittertooth = Create();
        placeOnTile.Execute(body: scittertooth, tile);
        scittertooth.Stamina = scittertooth.MaxStamina;
        roster.Scittertooths.Add(scittertooth);
    }

    /// <summary>A new Scittertooth with the prototype's stats, sprite sheet and state machine, at full health, with nothing under way.</summary>
    public Scittertooth Create()
    {
        var source = Prototype;
        var scittertooth = new Scittertooth
        {
            SightRangeX = source.SightRangeX,
            SightRangeY = source.SightRangeY,
            MaxHealth = source.MaxHealth,
            Health = source.MaxHealth,
            BiteDamage = source.BiteDamage,
            FireballDamage = source.FireballDamage,
            BiteDistance = source.BiteDistance,
            BiteLungeSpeed = source.BiteLungeSpeed,
            BiteCooldownSteps = source.BiteCooldownSteps,
            FireballSpeed = source.FireballSpeed,
            FireballMinDistance = source.FireballMinDistance,
            FireballMaxDistance = source.FireballMaxDistance,
            FireballRangeY = source.FireballRangeY,
            FireballRise = source.FireballRise,
            FireballWindupSteps = source.FireballWindupSteps,
            FireballCooldownSteps = source.FireballCooldownSteps,
            FireballSheets = source.FireballSheets,
            MoveSpeed = source.MoveSpeed,
            Acceleration = source.Acceleration,
            StandStepsMin = source.StandStepsMin,
            StandStepsMax = source.StandStepsMax,
            PaceStepsMin = source.PaceStepsMin,
            PaceStepsMax = source.PaceStepsMax,
            MaxStamina = source.MaxStamina,
            StaminaRecoveryPerSecond = source.StaminaRecoveryPerSecond,
            InitialState = source.InitialState,
        };
        foreach (var (level, multiplier) in source.SightMultiplierByLevel)
        {
            scittertooth.SightMultiplierByLevel[level] = multiplier;
        }

        foreach (var (action, cost) in source.StaminaCosts)
        {
            scittertooth.StaminaCosts[action] = cost;
        }

        scittertooth.Sprite.Sheets = source.Sprite.Sheets;
        scittertooth.Sprite.Animation = EnemyAnimations.Idle;
        return scittertooth;
    }
}
