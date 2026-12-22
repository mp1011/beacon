namespace Beacon.Core.Tests.Commands.Animation;

public class SelectBeaconAnimationsTests
{
    private const int FrameCount = 4;

    private readonly TileMap _map = new();

    /// <summary>The crystal frames the only Beacon shows over this many steps, on a sheet of one step per frame.</summary>
    private List<int> CrystalFrames(int steps)
    {
        var sprite = _map.Beacons[0].Crystal.Sprite;
        var frames = TestSpriteSheets.Idle(FrameCount).Animations[PlayerAnimations.Idle][0];
        var quick = frames.Select(f => f with { Duration = 1 }).ToArray();
        sprite.Sheets = [TestSpriteSheets.Of(BeaconAnimations.Crystal, frames: quick)];
        var shown = new List<int>();
        for (var i = 0; i < steps; i++)
        {
            new SelectBeaconAnimations(_map).Execute();
            new AdvanceBeaconAnimation(_map).Execute();
            shown.Add(sprite.Frame);
        }

        return shown;
    }

    [Fact]
    public void AnUnlitBeaconsCrystalStaysOnItsFirstFrame()
    {
        _map.SetBeacon(x: 0, y: 0, active: false);

        Assert.Equal(expected: [0], actual: CrystalFrames(steps: 3 * FrameCount).Distinct());
    }

    [Fact]
    public void ALitBeaconsCrystalLoopsItsBrightFramesAndNeverShowsTheDullOne()
    {
        _map.SetBeacon(x: 0, y: 0);

        Assert.Equal(expected: [1, 2, 3, 1, 2, 3, 1], actual: CrystalFrames(steps: 7));
    }

    [Fact]
    public void LightingABeaconStartsItsCrystalFromTheFirstBrightFrame()
    {
        _map.SetBeacon(x: 0, y: 0, active: false);
        CrystalFrames(steps: 3);

        _map.Beacons[0].Active = true;

        Assert.Equal(expected: [1, 2, 3, 1], actual: CrystalFrames(steps: 4));
    }

    [Fact]
    public void ABeaconThatGoesOutReturnsToTheDullFrame()
    {
        _map.SetBeacon(x: 0, y: 0);
        CrystalFrames(steps: 3);

        _map.Beacons[0].Active = false;

        Assert.Equal(expected: [0, 0, 0], actual: CrystalFrames(steps: 3));
    }
}
