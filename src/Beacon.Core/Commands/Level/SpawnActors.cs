namespace Beacon.Core.Commands.Level;

/// <summary>
/// Places the player on its spawn tile and resets the jump allowances it carries, and rebuilds the enemy roster with one fresh
/// enemy per spawn: made from its type's <see cref="IEnemyTemplate"/>, placed on its tile at full stamina.
/// In the world, <see cref="SetAsideUnloadedEnemies"/> must follow, once the regions around the player are loaded.
/// </summary>
[ExceedsDependencyLimit("The map, the player, the enemies in play and set aside, the types' templates and the placement.")]
public sealed class SpawnActors(
    TileMap tileMap,
    Player player,
    EnemyRoster roster,
    EnemiesSetAside setAside,
    EnemyTemplates templates,
    PlaceOnTile placeOnTile)
{
    public void Execute()
    {
        placeOnTile.Execute(body: player, tileMap.Spawn);
        roster.Orcs.Clear();
        roster.JawBats.Clear();
        roster.Scittertooths.Clear();
        setAside.Orcs.Clear();
        setAside.JawBats.Clear();
        setAside.Scittertooths.Clear();
        foreach (var spawn in tileMap.EnemySpawns)
        {
            templates.Find(spawn.Type).Spawn(roster: roster, tile: spawn.Tile, placeOnTile: placeOnTile);
        }

        player.CoyoteStepsLeft = 0;
        player.JumpBufferStepsLeft = 0;
    }
}
