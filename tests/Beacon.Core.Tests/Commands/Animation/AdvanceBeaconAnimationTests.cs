namespace Beacon.Core.Tests.Commands.Animation;

public class AdvanceBeaconAnimationTests
{
    private readonly TileMap _map = new();

    private static SpriteFrame[] Frames(int count) =>
        TestSpriteSheets.Idle(count).Animations[PlayerAnimations.Idle][0].Select(f => f with { Duration = 2 }).ToArray();

    [Fact]
    public void AnAnimationOfThreeFramesLoopsAtTheFrameDuration()
    {
        _map.SetBeacon(x: 0, y: 0);
        var sprite = _map.Beacons[0].Crystal.Sprite;
        sprite.Sheets = [TestSpriteSheets.Of(BeaconAnimations.Crystal, Frames(3))];
        var advance = new AdvanceBeaconAnimation(_map);

        var shown = new List<int>();
        for (var i = 0; i < 8; i++)
        {
            advance.Execute();
            shown.Add(sprite.Frame);
        }

        Assert.Equal(expected: [0, 0, 1, 1, 2, 2, 0, 0], actual: shown);
    }

    [Fact]
    public void EveryBeaconAdvancesOnItsOwn()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: 4, y: 0);
        foreach (var beacon in _map.Beacons)
        {
            beacon.Crystal.Sprite.Sheets = [TestSpriteSheets.Of(BeaconAnimations.Crystal, Frames(3))];
        }

        _map.Beacons[1].Crystal.Sprite.Frame = 1;
        for (var i = 0; i < 3; i++)
        {
            new AdvanceBeaconAnimation(_map).Execute();
        }

        Assert.Equal(expected: [1, 2], actual: _map.Beacons.Select(b => b.Crystal.Sprite.Frame).ToArray());
    }

    [Fact]
    public void EveryPartOfABeaconAdvances()
    {
        _map.SetBeacon(x: 0, y: 0);
        var beacon = _map.Beacons[0];
        beacon.Base.Sprite.Sheets = [TestSpriteSheets.Of(BeaconAnimations.Base, Frames(2))];
        beacon.Crystal.Sprite.Sheets = [TestSpriteSheets.Of(BeaconAnimations.Crystal, Frames(3))];

        for (var i = 0; i < 3; i++)
        {
            new AdvanceBeaconAnimation(_map).Execute();
        }

        Assert.Equal(expected: [1, 1], actual: beacon.Parts.Select(part => part.Sprite.Frame).ToArray());
    }

    [Fact]
    public void WithNoBeaconsOrSheetsNothingHappens()
    {
        new AdvanceBeaconAnimation(_map).Execute();
        _map.SetBeacon(x: 0, y: 0);

        new AdvanceBeaconAnimation(_map).Execute();

        Assert.Equal(expected: 0, actual: _map.Beacons[0].Crystal.Sprite.Frame);
    }
}
