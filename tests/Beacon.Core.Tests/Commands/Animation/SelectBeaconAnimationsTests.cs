namespace Beacon.Core.Tests.Commands.Animation;

public class SelectBeaconAnimationsTests
{
    private readonly TileMap _map = new();

    [Fact]
    public void AnActiveBeaconPlaysGlowingAndAnInactiveOneIdle()
    {
        _map.SetBeacon(x: 0, y: 0);
        _map.AddBeacon(x: 5, y: 0, active: false);

        new SelectBeaconAnimations(_map).Execute();

        Assert.Equal(
            expected: [BeaconAnimations.Glowing, BeaconAnimations.Idle],
            actual: _map.Beacons.Select(b => b.Sprite.Animation).ToArray()
        );
    }

    [Fact]
    public void LightingABeaconSwitchesItToGlowingFromItsFirstFrame()
    {
        _map.SetBeacon(x: 0, y: 0, active: false);
        var select = new SelectBeaconAnimations(_map);
        select.Execute();
        _map.Beacons[0].Sprite.Frame = 2;
        _map.Beacons[0].Sprite.StepsOnFrame = 4;

        _map.Beacons[0].Active = true;
        select.Execute();

        Assert.Equal(expected: BeaconAnimations.Glowing, actual: _map.Beacons[0].Sprite.Animation);
        Assert.Equal(expected: 0, actual: _map.Beacons[0].Sprite.Frame);
        Assert.Equal(expected: 0, actual: _map.Beacons[0].Sprite.StepsOnFrame);
    }

    [Fact]
    public void AnAnimationThatAlreadyPlaysIsNotRestarted()
    {
        _map.SetBeacon(x: 0, y: 0);
        var select = new SelectBeaconAnimations(_map);
        select.Execute();
        _map.Beacons[0].Sprite.Frame = 2;

        select.Execute();

        Assert.Equal(expected: 2, actual: _map.Beacons[0].Sprite.Frame);
    }
}
