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
            frame: images.BeaconFrame!
        );

        Assert.Equal(expected: new RectangleF(x, y, width, height), actual: rectangle);
    }
}
