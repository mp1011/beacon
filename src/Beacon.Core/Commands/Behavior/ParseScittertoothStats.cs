namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the Scittertooth's stats JSON (<c>{ "hitpoints": 40, "biteDamage": 5, "fireballDamage": 4, "biteDistance": 28, "biteLungeSpeed": 512, "biteCooldownSteps": 60, "sightRangeX": 160,
/// "sightRangeY": 48, "fireballSpeed": 600, "fireballMinDistance": 80, "fireballMaxDistance": 160, "fireballRangeY": 96, "fireballRise": 6, "fireballWindupSteps": 30, "fireballCooldownSteps": 60, "walkSpeed": 150,
/// "acceleration": 8, "standStepsMin": 60, "standStepsMax": 150, "paceStepsMin": 90, "paceStepsMax": 240, "stamina": { ... } }</c>, and optionally <c>"sightMultipliers": { "1": 0.1 }</c>, a sight multiplier per Dark Level that replaces the shared one) onto it: full health, its damage, its sight in pixels, its pacing (speed and acceleration in subpixels per step, the stand and pace lengths in steps) and the stamina
/// section through <see cref="ParseEnemyStamina"/>. Throws <see cref="FormatException"/> for a hitpoints value below 1 or
/// a negative damage, bite distance, lunge speed or cooldown, a fireball speed below 1, a negative fireball range, rise, windup or cooldown or a longest range shorter than its shortest, sight or walk speed, an acceleration or step count below 1, a negative or unknown-level sight multiplier, or a longest stand or pace shorter than its shortest.
/// </summary>
public sealed class ParseScittertoothStats(ParseEnemyStamina parseEnemyStamina)
{
    public void Execute(Scittertooth scittertooth, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var hitpoints = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "hitpoints", min: 1);
        var biteDamage = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "biteDamage", min: 0);
        var fireballDamage = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "fireballDamage", min: 0);
        var biteDistance = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "biteDistance", min: 0);
        var biteLungeSpeed = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "biteLungeSpeed", min: 0);
        var biteCooldownSteps = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "biteCooldownSteps", min: 0);
        var sightRangeX = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "sightRangeX", min: 0);
        var sightRangeY = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "sightRangeY", min: 0);

        var walkSpeed = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "walkSpeed", min: 0);
        var acceleration = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "acceleration", min: 1);
        var standStepsMin = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "standStepsMin", min: 1);
        var standStepsMax = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "standStepsMax",
            min: standStepsMin
        );
        var paceStepsMin = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "paceStepsMin", min: 1);
        var paceStepsMax = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "paceStepsMax",
            min: paceStepsMin
        );

        var fireballSpeed = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "fireballSpeed", min: 1);
        var fireballMinDistance = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "fireballMinDistance",
            min: 0
        );
        var fireballMaxDistance = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "fireballMaxDistance",
            min: fireballMinDistance
        );
        var fireballRangeY = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "fireballRangeY", min: 0);
        var fireballRise = StatsJson.ReadInt(root: root, owner: "Scittertooth", name: "fireballRise", min: 0);
        var fireballWindupSteps = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "fireballWindupSteps",
            min: 0
        );
        var fireballCooldownSteps = StatsJson.ReadInt(
            root: root,
            owner: "Scittertooth",
            name: "fireballCooldownSteps",
            min: 0
        );

        var sightMultipliers = ReadSightMultipliers(root);

        parseEnemyStamina.Execute(enemy: scittertooth, json: root.GetProperty("stamina").GetRawText());

        scittertooth.MaxHealth = hitpoints;
        scittertooth.Health = hitpoints;
        scittertooth.BiteDamage = biteDamage;
        scittertooth.FireballDamage = fireballDamage;
        scittertooth.FireballSpeed = fireballSpeed;
        scittertooth.FireballMinDistance = fireballMinDistance;
        scittertooth.FireballMaxDistance = fireballMaxDistance;
        scittertooth.FireballRangeY = fireballRangeY;
        scittertooth.FireballRise = fireballRise;
        scittertooth.FireballWindupSteps = fireballWindupSteps;
        scittertooth.FireballCooldownSteps = fireballCooldownSteps;
        scittertooth.BiteDistance = biteDistance;
        scittertooth.BiteLungeSpeed = biteLungeSpeed;
        scittertooth.BiteCooldownSteps = biteCooldownSteps;
        scittertooth.SightRangeX = sightRangeX;
        scittertooth.SightRangeY = sightRangeY;
        scittertooth.MoveSpeed = walkSpeed;
        scittertooth.Acceleration = acceleration;
        scittertooth.StandStepsMin = standStepsMin;
        scittertooth.StandStepsMax = standStepsMax;
        scittertooth.PaceStepsMin = paceStepsMin;
        scittertooth.PaceStepsMax = paceStepsMax;
        scittertooth.SightMultiplierByLevel.Clear();
        foreach (var (level, multiplier) in sightMultipliers)
        {
            scittertooth.SightMultiplierByLevel[level] = multiplier;
        }
    }

    private static Dictionary<int, float> ReadSightMultipliers(JsonElement root)
    {
        var multipliers = new Dictionary<int, float>();
        if (!root.TryGetProperty(propertyName: "sightMultipliers", value: out var section))
        {
            return multipliers;
        }

        foreach (var entry in section.EnumerateObject())
        {
            if (!int.TryParse(s: entry.Name, result: out var level) || level < 0 || level > DarkLevelBands.MaxLevel)
            {
                throw new FormatException(
                    $"Scittertooth 'sightMultipliers' level '{entry.Name}' is not a Dark Level from 0 to {DarkLevelBands.MaxLevel}."
                );
            }

            var multiplier = entry.Value.GetSingle();
            if (multiplier < 0)
            {
                throw new FormatException($"Scittertooth 'sightMultipliers' for level {level} must not be negative ({multiplier}).");
            }

            multipliers[level] = multiplier;
        }

        return multipliers;
    }
}
