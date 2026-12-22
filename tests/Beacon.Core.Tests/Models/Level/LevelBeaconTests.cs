namespace Beacon.Core.Tests.Models.Level;

public class LevelBeaconTests
{
    private readonly LevelBeacon _beacon = new(new TileCoordinate(X: 0, Y: 0), active: false);

    [Fact]
    public void TheCrystalIsDrawnOverTheBase() =>
        Assert.Equal(expected: [_beacon.Base, _beacon.Crystal], actual: _beacon.Parts);

    [Fact]
    public void TheBoxEnclosesBothParts()
    {
        _beacon.Base.Sprite.Wear(TestSpriteSheets.Boxed(width: 200, height: 10), BeaconAnimations.Base);
        _beacon.Crystal.Sprite.Wear(TestSpriteSheets.Boxed(width: 10, height: 20), BeaconAnimations.Crystal);

        Assert.Equal(expected: 200, actual: _beacon.Width);
        Assert.Equal(expected: _beacon.Position.X - 100, actual: _beacon.BoxLeft);
        Assert.Equal(expected: _beacon.Position.Y + _beacon.Crystal.Offset.Y - 20, actual: _beacon.BoxTop);
        Assert.Equal(expected: _beacon.Position.Y, actual: _beacon.BoxBottom);
    }
}
