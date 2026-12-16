namespace Beacon.Core.Models.Level;

/// <summary>A level's marker for one enemy: the name of its type (see <see cref="EnemyTypeDefinition"/>) and its tile.</summary>
public sealed record EnemySpawn(string Type, TileCoordinate Tile);
