namespace Beacon.Core.Models.Actors;

/// <summary>The template of each enemy type by name, filled at startup from <see cref="EnemyTypeRegistry"/>.</summary>
public sealed class EnemyTemplates
{
    public Dictionary<string, IEnemyTemplate> ByType { get; } = [];

    public IEnemyTemplate Find(string type) =>
        ByType.TryGetValue(key: type, value: out var template)
            ? template
            : throw new InvalidOperationException($"No enemy type '{type}' has been loaded.");
}
