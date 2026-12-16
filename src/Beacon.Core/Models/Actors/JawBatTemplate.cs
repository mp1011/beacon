namespace Beacon.Core.Models.Actors;

/// <summary>
/// What every JawBat of the level starts as: the stats and sprite sheet loaded at startup (see <see cref="ParseJawBatStats"/>).
/// <see cref="SpawnActors"/> asks it for each JawBat, so the sheet is parsed and the texture loaded once.
/// </summary>
public sealed class JawBatTemplate : IEnemyTemplate
{
    /// <summary>The JawBat the loaders write onto. It is never in the level.</summary>
    public JawBat Prototype { get; } = new();

    public IReadOnlyList<SpriteSheet> Sheets => Prototype.Sprite.Sheets;

    public void Spawn(EnemyRoster roster, TileCoordinate tile, PlaceOnTile placeOnTile)
    {
        var jawBat = Create();
        placeOnTile.Execute(body: jawBat, tile);
        jawBat.SettleHere();
        jawBat.Stamina = jawBat.MaxStamina;
        roster.JawBats.Add(jawBat);
    }

    /// <summary>A new JawBat with the prototype's stats, sprite sheet and state machine, at full health, with nothing under way.</summary>
    public JawBat Create()
    {
        var source = Prototype;
        var jawBat = new JawBat
        {
            FlapBoost = source.FlapBoost,
            MinFlapDuration = source.MinFlapDuration,
            HoverFlapDuration = source.HoverFlapDuration,
            MaxFlapDuration = source.MaxFlapDuration,
            PixelsPerFlapStep = source.PixelsPerFlapStep,
            DriftSpeed = source.DriftSpeed,
            DriftRange = source.DriftRange,
            ChasingSpeed = source.ChasingSpeed,
            HeightAbovePlayer = source.HeightAbovePlayer,
            OffsetBesidePlayer = source.OffsetBesidePlayer,
            AggroRangeX = source.AggroRangeX,
            AggroRangeY = source.AggroRangeY,
            BiteRange = source.BiteRange,
            BiteHop = source.BiteHop,
            BitingSpeed = source.BitingSpeed,
            BumpBounce = source.BumpBounce,
            RecoverHeight = source.RecoverHeight,
            MaxHealth = source.MaxHealth,
            Health = source.MaxHealth,
            BiteDamage = source.BiteDamage,
            PainChance = source.PainChance,
            MaxStamina = source.MaxStamina,
            StaminaRecoveryPerSecond = source.StaminaRecoveryPerSecond,
            InitialState = source.InitialState,
        };
        foreach (var (action, cost) in source.StaminaCosts)
        {
            jawBat.StaminaCosts[action] = cost;
        }

        jawBat.Sprite.Sheets = source.Sprite.Sheets;
        jawBat.Sprite.Animation = EnemyAnimations.Flying;
        return jawBat;
    }
}
