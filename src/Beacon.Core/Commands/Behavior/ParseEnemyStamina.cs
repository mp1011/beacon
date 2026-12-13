namespace Beacon.Core.Commands.Behavior;

/// <summary>
/// Reads an enemy's stamina JSON (<c>{ "maxStamina": 100, "recoveryPerSecond": 20, "costs": { "attack": 40 } }</c>)
/// onto it and fills it up. The costs replace any it had; an action left out costs nothing. Throws
/// <see cref="FormatException"/> for a negative number or an action not in <see cref="EnemyActions"/>.
/// </summary>
public sealed class ParseEnemyStamina
{
    public void Execute(IEnemy enemy, string json)
    {
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var max = ReadNonNegative(parent: root, name: "maxStamina");
        var recovery = ReadNonNegative(parent: root, name: "recoveryPerSecond");

        var costs = new Dictionary<string, int>();
        var costsElement = root.GetProperty("costs");
        foreach (var cost in costsElement.EnumerateObject())
        {
            if (!EnemyActions.All.Contains(cost.Name))
            {
                var known = string.Join(separator: ", ", values: EnemyActions.All);
                throw new FormatException($"'{cost.Name}' is not an enemy action; use one of: {known}.");
            }

            costs[cost.Name] = ReadNonNegative(parent: costsElement, name: cost.Name);
        }

        enemy.MaxStamina = max;
        enemy.StaminaRecoveryPerSecond = recovery;
        enemy.StaminaCosts.Clear();
        foreach (var (action, cost) in costs)
        {
            enemy.StaminaCosts[action] = cost;
        }

        enemy.Stamina = max;
        enemy.StaminaLimit = max;
        enemy.StaminaRecoveryProgress = 0;
    }

    private static int ReadNonNegative(JsonElement parent, string name)
    {
        var value = parent.GetProperty(name).GetInt32();
        return value >= 0 ? value : throw new FormatException($"Enemy stamina '{name}' cannot be negative ({value}).");
    }
}
