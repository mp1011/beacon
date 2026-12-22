namespace Beacon.Core.Tests.Commands.Level;

public class PlaceBeaconsOnTilesTests
{
    private static readonly SpriteFrame Frame = new(
        Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 22),
        Hitbox: new PixelRect(X: 2, Y: 1, Width: 17, Height: 20),
        Origin: new PixelPoint(X: 10, Y: 7)
    );

    private readonly TileMap _map = new();
    private readonly BeaconSheets _sheets = new() { Sheets = [TestSpriteSheets.Of(BeaconAnimations.Base, Frame)] };

    private void Place() => new PlaceBeaconsOnTiles(tileMap: _map, beaconSheets: _sheets).Execute();

    [Fact]
    public void EachBeaconsFootIsAtItsPlaceFromTheCentreOfItsTile()
    {
        _map.SetBeacon(x: 5, y: 3);
        _map.AddBeacon(x: 9, y: 4, active: false);

        Place();

        Assert.Equal(
            expected: [(5 * 16 + 8, 3 * 16 + 8), (9 * 16 + 8, 4 * 16 + 8)],
            actual: _map.Beacons.Select(b => (
                b.Position.X - LevelBeacon.FootFromTileCentre.X,
                b.Position.Y - LevelBeacon.FootFromTileCentre.Y
            )).ToArray()
        );
    }

    [Fact]
    public void EachPartOfABeaconGetsTheSharedSheets()
    {
        _map.SetBeacon(x: 1, y: 1);

        Place();

        Assert.All(
            collection: _map.Beacons[0].Parts,
            action: part => Assert.Same(expected: _sheets.Sheets, actual: part.Sprite.Sheets)
        );
    }

    [Fact]
    public void TheDrawnFramePutsItsOriginOnThatPoint()
    {
        _map.SetBeacon(x: 5, y: 3);
        Place();
        var beacon = _map.Beacons[0];

        var art = new PlaceSpriteFrame().Execute(body: beacon, Frame);

        Assert.Equal(expected: beacon.Position.X, actual: art.X + Frame.Origin.X);
        Assert.Equal(expected: beacon.Position.Y, actual: art.Y + Frame.Origin.Y);
    }

    [Fact]
    public void TheBeaconsBoxIsTheShownFramesHitboxPlacedAroundItsOrigin()
    {
        _map.SetBeacon(x: 1, y: 1);
        Place();
        var beacon = _map.Beacons[0];

        Assert.Equal(expected: beacon.Position.X - 8, actual: beacon.BoxLeft);
        Assert.Equal(expected: beacon.Position.Y - 6, actual: beacon.BoxTop);
        Assert.Equal(expected: 17, actual: beacon.Width);
        Assert.Equal(expected: 20, actual: beacon.Height);
    }
}
