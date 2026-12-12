namespace Beacon.Core.Tests.Models.Level;

public class TileMapTests
{
    private static TileLayer Layer(int order) => new(
        order,
        ParallaxX: 1,
        ParallaxY: 1,
        Origin: default,
        WorldWidth: 1,
        WorldHeight: 1,
        Tiles: new int[1, 1]
    );

    [Theory]
    [InlineData(-1, true)]
    [InlineData(1, false)]
    public void HasLayersBehindOnlyWithANegativeOrder(int order, bool behind)
    {
        var map = new TileMap { Layers = [Layer(order)] };

        Assert.Equal(expected: behind, actual: map.HasLayersBehind);
    }
}
