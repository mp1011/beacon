namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the JawBat's stats JSON (<c>{ "hitpoints": 20, "biteDamage": 4, "stamina": { ... } }</c>) onto it: full health,
/// its bite damage, the stamina section through <see cref="ParseEnemyStamina"/>, and its flap, drift, chase, bite, bump
/// and recover tuning (<c>flapBoost</c>, <c>minFlapDuration</c>, <c>hoverFlapDuration</c>, <c>maxFlapDuration</c>,
/// <c>pixelsPerFlapStep</c>, <c>driftSpeed</c>, <c>driftRange</c>, <c>chasingSpeed</c>, <c>heightAbovePlayer</c>,
/// <c>offsetBesidePlayer</c>, <c>aggroRangeX</c>, <c>aggroRangeY</c>, <c>biteRange</c>, <c>biteHop</c>, <c>bitingSpeed</c>,
/// <c>bumpBounce</c>, <c>recoverHeight</c>). Throws <see cref="FormatException"/> for a hitpoints value below 1, a negative
/// bite damage or tuning value, a flap duration or step below 1, or a minimum flap duration above the maximum.
/// </summary>
public sealed class ParseJawBatStats(ParseEnemyStamina parseEnemyStamina)
{
    public void Execute(JawBat jawBat, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var hitpoints = root.GetProperty("hitpoints").GetInt32();
        var damage = root.GetProperty("biteDamage").GetInt32();
        if (hitpoints < 1)
        {
            throw new FormatException($"JawBat 'hitpoints' must be at least 1 ({hitpoints}).");
        }

        if (damage < 0)
        {
            throw new FormatException($"JawBat 'biteDamage' cannot be negative ({damage}).");
        }

        var flapBoost = StatsJson.ReadInt(root: root, owner: "JawBat", name: "flapBoost", min: 0);
        var minFlapDuration = StatsJson.ReadInt(root: root, owner: "JawBat", name: "minFlapDuration", min: 1);
        var hoverFlapDuration = StatsJson.ReadInt(root: root, owner: "JawBat", name: "hoverFlapDuration", min: 1);
        var maxFlapDuration = StatsJson.ReadInt(root: root, owner: "JawBat", name: "maxFlapDuration", min: 1);
        var pixelsPerFlapStep = StatsJson.ReadInt(root: root, owner: "JawBat", name: "pixelsPerFlapStep", min: 1);
        var driftSpeed = StatsJson.ReadInt(root: root, owner: "JawBat", name: "driftSpeed", min: 0);
        var driftRange = StatsJson.ReadInt(root: root, owner: "JawBat", name: "driftRange", min: 0);
        var chasingSpeed = StatsJson.ReadInt(root: root, owner: "JawBat", name: "chasingSpeed", min: 0);
        var heightAbovePlayer = StatsJson.ReadInt(root: root, owner: "JawBat", name: "heightAbovePlayer", min: 0);
        var offsetBesidePlayer = StatsJson.ReadInt(root: root, owner: "JawBat", name: "offsetBesidePlayer", min: 0);
        var aggroRangeX = StatsJson.ReadInt(root: root, owner: "JawBat", name: "aggroRangeX", min: 0);
        var aggroRangeY = StatsJson.ReadInt(root: root, owner: "JawBat", name: "aggroRangeY", min: 0);
        var biteRange = StatsJson.ReadInt(root: root, owner: "JawBat", name: "biteRange", min: 0);
        var biteHop = StatsJson.ReadInt(root: root, owner: "JawBat", name: "biteHop", min: 0);
        var bitingSpeed = StatsJson.ReadInt(root: root, owner: "JawBat", name: "bitingSpeed", min: 0);
        var bumpBounce = StatsJson.ReadInt(root: root, owner: "JawBat", name: "bumpBounce", min: 0);
        var recoverHeight = StatsJson.ReadInt(root: root, owner: "JawBat", name: "recoverHeight", min: 0);
        if (minFlapDuration > maxFlapDuration)
        {
            throw new FormatException($"JawBat 'minFlapDuration' ({minFlapDuration}) cannot exceed 'maxFlapDuration' ({maxFlapDuration}).");
        }

        parseEnemyStamina.Execute(enemy: jawBat, json: root.GetProperty("stamina").GetRawText());

        jawBat.MaxHealth = hitpoints;
        jawBat.Health = hitpoints;
        jawBat.BiteDamage = damage;
        jawBat.FlapBoost = flapBoost;
        jawBat.MinFlapDuration = minFlapDuration;
        jawBat.HoverFlapDuration = hoverFlapDuration;
        jawBat.MaxFlapDuration = maxFlapDuration;
        jawBat.PixelsPerFlapStep = pixelsPerFlapStep;
        jawBat.DriftSpeed = driftSpeed;
        jawBat.DriftRange = driftRange;
        jawBat.ChasingSpeed = chasingSpeed;
        jawBat.HeightAbovePlayer = heightAbovePlayer;
        jawBat.OffsetBesidePlayer = offsetBesidePlayer;
        jawBat.AggroRangeX = aggroRangeX;
        jawBat.AggroRangeY = aggroRangeY;
        jawBat.BiteRange = biteRange;
        jawBat.BiteHop = biteHop;
        jawBat.BitingSpeed = bitingSpeed;
        jawBat.BumpBounce = bumpBounce;
        jawBat.RecoverHeight = recoverHeight;
    }
}
