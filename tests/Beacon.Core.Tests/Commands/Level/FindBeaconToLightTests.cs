namespace Beacon.Core.Tests.Commands.Level;

public class FindBeaconToLightTests
{
    [Fact]
    public void TouchingOnlyAnEdgeIsNotOverlapping()
    {
        var map = TestTileMaps.Open();
        map.SetBeacon(x: 3, y: 0, active: false);
        var frame = new SpriteFrame(
            Region: new PixelRect(X: 0, Y: 0, Width: 20, Height: 22),
            Hitbox: new PixelRect(X: 2, Y: 1, Width: 17, Height: 20),
            Origin: new PixelPoint(X: 10, Y: 7)
        );
        var sheets = new BeaconSheets { Sheets = [TestSpriteSheets.Of(BeaconAnimations.Idle, frame)] };
        new PlaceBeaconsOnTiles(tileMap: map, beaconSheets: sheets).Execute();
        map.Beacons[0].Sprite.Animation = BeaconAnimations.Idle;
        var player = new Player();
        var find = new FindBeaconToLight(tileMap: map, player, new PlayerVitals());

        player.BoxLeft = map.Beacons[0].BoxRight;
        player.BoxTop = map.Beacons[0].BoxTop;
        Assert.Null(find.Execute());

        player.BoxLeft = map.Beacons[0].BoxRight - 1;
        Assert.Same(expected: map.Beacons[0], actual: find.Execute());
    }
}
