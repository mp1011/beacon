namespace Beacon.Core.Commands.World;

/// <summary>
/// Takes out of play each enemy whose box touches a world region that is not loaded, as it would be stuck in what reads as
/// solid, and brings back, just as it was, each whose regions are all loaded again. Space outside every region never
/// loads, so touching it does not count. Does nothing while the tile map holds a level. Run it whenever the loaded
/// regions may have changed, before anything moves.
/// </summary>
public sealed class SetAsideUnloadedEnemies(
    TileMap tileMap,
    WorldStreaming world,
    EnemyRoster roster,
    EnemiesSetAside setAside)
{
    public void Execute()
    {
        if (!ReferenceEquals(objA: tileMap.Regions, objB: world.Loaded))
        {
            return;
        }

        var unloaded = world.Regions.Where(region => !tileMap.Regions.Contains(region)).Select(BoxOf).ToList();
        Exchange(inPlay: roster.Orcs, aside: setAside.Orcs, unloaded);
        Exchange(inPlay: roster.JawBats, aside: setAside.JawBats, unloaded);
        Exchange(inPlay: roster.Scittertooths, aside: setAside.Scittertooths, unloaded);
    }

    private static void Exchange<TEnemy>(List<TEnemy> inPlay, List<TEnemy> aside, List<PixelRect> unloaded)
        where TEnemy : IEnemy
    {
        bool IsOutOfPlay(TEnemy enemy) => unloaded.Exists(region => enemy.Overlaps(region));

        var leaving = inPlay.FindAll(IsOutOfPlay);
        inPlay.RemoveAll(IsOutOfPlay);
        inPlay.AddRange(aside.Where(enemy => !IsOutOfPlay(enemy)));
        aside.RemoveAll(enemy => !IsOutOfPlay(enemy));
        aside.AddRange(leaving);
    }

    private static PixelRect BoxOf(TileRegion region) => new(
        X: region.Origin.X * TileMap.TileSize,
        Y: region.Origin.Y * TileMap.TileSize,
        Width: region.Width * TileMap.TileSize,
        Height: region.Height * TileMap.TileSize
    );
}
