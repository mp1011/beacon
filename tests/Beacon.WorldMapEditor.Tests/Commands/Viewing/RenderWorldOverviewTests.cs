namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public class RenderWorldOverviewTests
{
    [Fact]
    public void ColorsOnePixelPerTileByItsKind()
    {
        var world = TestWorlds.Empty(width: 3, height: 2, topY: -1);
        world.Tiles[1, 0] = WorldTiles.Ground;
        world.Tiles[2, 1] = WorldTiles.Water;
        world.Tiles[0, 1] = 7;

        using var overview = new RenderWorldOverview().Execute(world);

        Assert.Equal(expected: new Size(width: 3, height: 2), actual: overview.Size);
        Assert.Equal(expected: RenderWorldOverview.EmptyColor, actual: overview.GetPixel(x: 0, y: 0));
        Assert.Equal(expected: RenderWorldOverview.GroundColor, actual: overview.GetPixel(x: 1, y: 0));
        Assert.Equal(expected: RenderWorldOverview.WaterColor, actual: overview.GetPixel(x: 2, y: 1));
        // Every other tile is drawn as ground.
        Assert.Equal(expected: RenderWorldOverview.GroundColor, actual: overview.GetPixel(x: 0, y: 1));
    }
}
