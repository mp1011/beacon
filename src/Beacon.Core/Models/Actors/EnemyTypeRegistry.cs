namespace Beacon.Core.Models.Actors;

/// <summary>The enemy types the game knows, filled by <see cref="ParseEnemyTypes"/> from <c>enemies.json</c>. Empty until then.</summary>
public sealed class EnemyTypeRegistry
{
    public IReadOnlyList<EnemyTypeDefinition> Types { get; set; } = [];

    public EnemyTypeDefinition? FindByMarker(char marker) => Types.FirstOrDefault(type => type.Marker == marker);

    public EnemyTypeDefinition? FindByColour(int colour) => Types.FirstOrDefault(type => type.Colour == colour);
}
