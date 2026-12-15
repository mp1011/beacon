namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads the knockback JSON (<c>{ "speed": 383, "steps": 8 }</c>) into <see cref="KnockbackSettings"/>. Throws
/// <see cref="FormatException"/> for a speed or step count below 1.
/// </summary>
public sealed class ParseKnockbackSettings(KnockbackSettings knockbackSettings)
{
    public void Execute(string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var speed = StatsJson.ReadInt(root: root, owner: "Knockback", name: "speed", min: 1);
        var steps = StatsJson.ReadInt(root: root, owner: "Knockback", name: "steps", min: 1);

        knockbackSettings.Speed = speed;
        knockbackSettings.Steps = steps;
    }
}
