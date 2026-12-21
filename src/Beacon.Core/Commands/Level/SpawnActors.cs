namespace Beacon.Core.Commands.Level;

/// <summary>
/// Places the player on its spawn tile and resets the jump allowances it carries, and rebuilds the enemy roster with one fresh
/// enemy per spawn: made from its type's <see cref="IEnemyTemplate"/>, placed on its tile at full stamina.
/// </summary>
[ExceedsDependencyLimit("The map, the player, the roster, the types' templates and the placement.")]
public sealed class SpawnActors(
    TileMap tileMap,
    Player player,
    EnemyRoster roster,
    EnemyTemplates templates,
    PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(body: player, tileMap.Spawn);
        roster.Orcs.Clear();
        roster.JawBats.Clear();
        roster.Scittertooths.Clear();
        foreach (var spawn in tileMap.EnemySpawns)
        {
            templates.Find(spawn.Type).Spawn(roster: roster, tile: spawn.Tile, placeOnTile: placeOnTile);
        }

        player.CoyoteStepsLeft = 0;
        player.JumpBufferStepsLeft = 0;
    }
}
