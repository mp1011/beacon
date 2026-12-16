namespace Beacon.WorldMapEditor.Tests.Commands.Files;

public class ApplyRegionTileMapsTests
{
    [Fact]
    public void LaysTheSavedTilesOverTheWorldAsPaintedAndUnchangedSinceSaving()
    {
        using var images = new WorldImages();
        var state = TestEditing.State(images);
        // One tile of sky saved as ground, partly off the world's left edge.
        var tiles = new int[,] { { WorldTiles.Ground }, { WorldTiles.Ground } };
        var map = new TileRegion(origin: new TileCoordinate(X: -1, Y: -100), tiles);

        new ApplyRegionTileMaps(TestEditing.SetTile(images)).Execute(state, maps: [map]);

        Assert.Equal(expected: [new TileCoordinate(X: 0, Y: -100)], actual: state.Painted.Keys);
        Assert.Equal(expected: WorldTiles.Ground, actual: state.World!.At(x: 0, y: -100));
        Assert.False(state.Dirty);
    }
}
