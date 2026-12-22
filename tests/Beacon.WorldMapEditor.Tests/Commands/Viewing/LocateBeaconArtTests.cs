namespace Beacon.WorldMapEditor.Tests.Commands.Viewing;

public sealed class LocateBeaconArtTests
{
    [Theory]
    [InlineData(16, 168, 152, 64, 96)]
    [InlineData(8, 84, 76, 32, 48)]
    public void KeepsItsGameSizeAgainstTheTilesWithTheOriginOnTheTileCentre(
        double scale,
        float x,
        float y,
        float width,
        float height)
    {
        using var images = TestEditing.BeaconImages();

        var rectangle = new LocateBeaconArt().Execute(
            TestEditing.View(scale),
            beacon: new TileCoordinate(X: 12, Y: 10),
            part: images.BeaconParts[0]
        );

        Assert.Equal(expected: new RectangleF(x, y, width, height), actual: rectangle);
    }

    [Fact]
    public void APartIsMovedByItsPlaceFromTheTileCentreAtTheViewsScale()
    {
        using var images = TestEditing.BeaconImages();
        var centred = images.BeaconParts[0];
        var moved = centred with { FromTileCentre = new PixelPoint(X: 6, Y: -20) };
        var view = TestEditing.View(scale: 8);
        var tile = new TileCoordinate(X: 12, Y: 10);

        var from = new LocateBeaconArt().Execute(view, beacon: tile, part: centred);
        var to = new LocateBeaconArt().Execute(view, beacon: tile, part: moved);

        // Half size: 8 screen pixels to a tile of 16.
        Assert.Equal(expected: (3f, -10f), actual: (to.X - from.X, to.Y - from.Y));
    }
}
