namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the orc's stats JSON (<c>{ "hitpoints": 50, "damageStrength": 6, "stamina": { ... } }</c>) onto it: full health,
/// its damage, the stamina section through <see cref="ParseEnemyStamina"/>, and its tuning: <c>moveSpeed</c>,
/// <c>aggroRangeX</c>, <c>aggroRangeY</c>, <c>attackDistance</c>, <c>swingCooldownSteps</c> and <c>painChance</c> (0 to 1).
/// Throws <see cref="FormatException"/> for a hitpoints value below 1, a negative damage or tuning value, or a speed below 1.
/// </summary>
public sealed class ParseOrcStats(ParseEnemyStamina parseEnemyStamina)
{
    public void Execute(Orc orc, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var hitpoints = root.GetProperty("hitpoints").GetInt32();
        var damage = root.GetProperty("damageStrength").GetInt32();
        if (hitpoints < 1)
        {
            throw new FormatException($"Orc 'hitpoints' must be at least 1 ({hitpoints}).");
        }

        if (damage < 0)
        {
            throw new FormatException($"Orc 'damageStrength' cannot be negative ({damage}).");
        }

        var moveSpeed = StatsJson.ReadInt(root: root, owner: "Orc", name: "moveSpeed", min: 1);
        var aggroRangeX = StatsJson.ReadInt(root: root, owner: "Orc", name: "aggroRangeX", min: 0);
        var aggroRangeY = StatsJson.ReadInt(root: root, owner: "Orc", name: "aggroRangeY", min: 0);
        var attackDistance = StatsJson.ReadInt(root: root, owner: "Orc", name: "attackDistance", min: 0);
        var swingCooldownSteps = StatsJson.ReadInt(root: root, owner: "Orc", name: "swingCooldownSteps", min: 0);
        var painChance = root.GetProperty("painChance").GetDouble();
        if (painChance is < 0 or > 1)
        {
            throw new FormatException($"Orc 'painChance' must be from 0 to 1 ({painChance}).");
        }

        parseEnemyStamina.Execute(enemy: orc, json: root.GetProperty("stamina").GetRawText());

        orc.MaxHealth = hitpoints;
        orc.Health = hitpoints;
        orc.DamageStrength = damage;
        orc.MoveSpeed = moveSpeed;
        orc.AggroRangeX = aggroRangeX;
        orc.AggroRangeY = aggroRangeY;
        orc.AttackDistance = attackDistance;
        orc.SwingCooldownSteps = swingCooldownSteps;
        orc.PainChance = painChance;
    }
}
